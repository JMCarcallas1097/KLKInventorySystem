Imports System.Data.SqlClient
Imports System.IO
Imports System.Runtime.InteropServices

Public Class frmViewCollection

    ' Replace with your own connection string (or your existing connection module)
    Private connStr As String = "Server=DESKTOP-HAHHDDI\SQLEXPRESS;Database=InventorySystem;Trusted_Connection=True;"

    Private Sub btnViewCollection_Click(sender As Object, e As EventArgs) Handles btnViewCollection.Click
        Try
            Using con As New SqlConnection(connStr)
                con.Open()

                ' 1) Load the list of payments for the selected date
                Dim sql As String =
                "SELECT Payment.PaymentID, PaymentDetails.DetailID, Payment.CustomerName, PaymentDetails.ProdName, " &
                "PaymentDetails.Quantity, PaymentDetails.Price, " &
                "PaymentDetails.Quantity * PaymentDetails.Price AS [Total Amount], " &
                "ISNULL(NULLIF(LTRIM(RTRIM(CONVERT(varchar(20), Payment.GCash))), ''), ' ') AS [GCash Number], " &
                "Payment.Teller " &
                "FROM Payment " &
                "LEFT JOIN PaymentDetails ON Payment.PaymentID = PaymentDetails.PaymentID " &
                "WHERE CONVERT(date, Payment.ORDate) = @date AND PaymentDetails.DateVoided IS NULL"

                Dim dt As New DataTable()
                Using da As New SqlDataAdapter(sql, con)
                    da.SelectCommand.Parameters.Add("@date", SqlDbType.Date).Value = dtpCollectionDate.Value.Date
                    da.Fill(dt)
                End Using
                dgvCollection.DataSource = dt
                dgvCollection.Columns("Price").DefaultCellStyle.Format = "N2"
                dgvCollection.Columns("Total Amount").DefaultCellStyle.Format = "N2"
                dgvCollection.Columns("Quantity").DefaultCellStyle.Format = "N0"
                dgvCollection.Columns("DetailID").Visible = False
                dgvCollection.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                dgvCollection.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgvCollection.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

                ' 2) Total collection: summed from Payment only, so a payment with
                '    several products isn't counted more than once
                Dim totalSql As String =
                    "SELECT ISNULL(SUM(TotalAmount), 0) FROM Payment " &
                    "WHERE CONVERT(date, ORDate) = @date"

                Using cmd As New SqlCommand(totalSql, con)
                    cmd.Parameters.Add("@date", SqlDbType.Date).Value = dtpCollectionDate.Value.Date
                    Dim total As Decimal = Convert.ToDecimal(cmd.ExecuteScalar())
                    lblAmount.Text = "TOTAL COLLECTION:   " & total.ToString("N2")
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading collection: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Function GetCell(row As DataGridViewRow, key As String) As Object
        Dim k As String = key.Replace(" ", "").ToLower()
        For Each c As DataGridViewColumn In dgvCollection.Columns
            If c.Name.Replace(" ", "").ToLower() = k _
           OrElse c.DataPropertyName.Replace(" ", "").ToLower() = k _
           OrElse c.HeaderText.Replace(vbCrLf, "").Replace(vbLf, "").Replace(" ", "").ToLower() = k Then
                Return row.Cells(c.Index).Value
            End If
        Next
        Return Nothing
    End Function
    Private Sub btnVoid_Click(sender As Object, e As EventArgs) Handles btnVoid.Click

        If dgvCollection.CurrentRow Is Nothing Then
            MessageBox.Show("Please select a row to void.", "Void/Refund",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim row As DataGridViewRow = dgvCollection.CurrentRow

        If IsDBNull(row.Cells("ProdName").Value) OrElse row.Cells("ProdName").Value Is Nothing Then
            MessageBox.Show("This row has no product to void.", "Void/Refund",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim paymentID As Integer = Convert.ToInt32(row.Cells("PaymentID").Value)
        Dim prodName As String = Convert.ToString(row.Cells("ProdName").Value)

        If MessageBox.Show("Void '" & prodName & "' from Payment #" & paymentID & "?" & vbCrLf &
                       "The item will be returned to stock and the payment total reduced.",
                       "Confirm Void/Refund", MessageBoxButtons.YesNo,
                       MessageBoxIcon.Warning) = DialogResult.No Then
            Return
        End If

        Using con As New SqlConnection("Data Source=DESKTOP-HAHHDDI\SQLEXPRESS;Initial Catalog=InventorySystem;Integrated Security=True")
            con.Open()
            Dim tran As SqlTransaction = con.BeginTransaction()

            Try
                ' 1) Get the item's price from the sale record
                Dim price As Decimal
                Using cmd As New SqlCommand(
                "SELECT TOP 1 Price FROM PaymentDetails WHERE PaymentID = @id AND ProdName = @name", con, tran)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = paymentID
                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = prodName
                    Dim result As Object = cmd.ExecuteScalar()
                    If result Is Nothing OrElse IsDBNull(result) Then
                        Throw New Exception("The selected item was not found in PaymentDetails.")
                    End If
                    price = Convert.ToDecimal(result)
                End Using

                ' 2) Delete the selected product row from PaymentDetails
                Dim deleted As Integer
                Using cmd As New SqlCommand(
                "DELETE TOP (1) FROM PaymentDetails WHERE PaymentID = @id AND ProdName = @name", con, tran)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = paymentID
                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = prodName
                    deleted = cmd.ExecuteNonQuery()
                End Using
                If deleted = 0 Then Throw New Exception("The selected item no longer exists.")

                ' 3) Return 1 unit to stock
                Using cmd As New SqlCommand(
                "UPDATE Stocks SET Quantity = Quantity + 1 WHERE ProdName = @name", con, tran)
                    cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = prodName
                    cmd.ExecuteNonQuery()
                End Using

                ' 4) Any items left in this payment?
                Dim remaining As Integer
                Using cmd As New SqlCommand(
                "SELECT COUNT(*) FROM PaymentDetails WHERE PaymentID = @id", con, tran)
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = paymentID
                    remaining = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                If remaining = 0 Then
                    ' Last item voided: remove the whole payment
                    Using cmd As New SqlCommand("DELETE FROM Payment WHERE PaymentID = @id", con, tran)
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = paymentID
                        cmd.ExecuteNonQuery()
                    End Using
                Else
                    ' Reduce the payment total by the item's price
                    Using cmd As New SqlCommand(
                    "UPDATE Payment SET TotalAmount = TotalAmount - @price WHERE PaymentID = @id", con, tran)
                        cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = price
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = paymentID
                        cmd.ExecuteNonQuery()
                    End Using
                End If

                tran.Commit()
                MessageBox.Show("Item voided. Refund amount: " & price.ToString("N2"), "Void/Refund",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Refresh grid and total
                btnViewCollection.PerformClick()

            Catch ex As Exception
                tran.Rollback()
                MessageBox.Show("Void failed: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub




    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        ' Real rows only (skip the blank "new row")
        Dim dataRows = dgvCollection.Rows.Cast(Of DataGridViewRow)().Where(Function(r) Not r.IsNewRow).ToList()
        If dataRows.Count = 0 Then
            MessageBox.Show("There is no collection data to export. Click View Collection first.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx"
            sfd.FileName = "Collection_" & dtpCollectionDate.Value.ToString("yyyy-MM-dd")
            If sfd.ShowDialog() <> DialogResult.OK Then Return

            Dim xl As Object = Nothing
            Dim wb As Object = Nothing
            Try
                xl = CreateObject("Excel.Application")
                xl.DisplayAlerts = False
                wb = xl.Workbooks.Add()
                Dim ws As Object = wb.Worksheets(1)
                ws.Name = "Collection"

                Dim cols = dgvCollection.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).OrderBy(Function(c) c.DisplayIndex).ToList()
                Dim colCount As Integer = cols.Count
                Dim headerRow As Integer = 4
                Dim firstData As Integer = headerRow + 1
                Dim lastData As Integer = headerRow + dataRows.Count
                Dim priceCol As Integer = 0

                ' Title
                ws.Cells(1, 1).Value = "DAILY COLLECTION REPORT"
                ws.Range(ws.Cells(1, 1), ws.Cells(1, colCount)).Merge()
                ws.Cells(1, 1).Font.Bold = True
                ws.Cells(1, 1).Font.Size = 16
                ws.Cells(1, 1).HorizontalAlignment = -4108   ' center
                ws.Cells(2, 1).Value = "Collection Date: " & dtpCollectionDate.Value.ToString("dddd, MMMM d, yyyy")
                ws.Range(ws.Cells(2, 1), ws.Cells(2, colCount)).Merge()
                ws.Cells(2, 1).HorizontalAlignment = -4108

                ' Headers
                For i As Integer = 0 To colCount - 1
                    Dim h As String = cols(i).HeaderText.Replace(vbCrLf, " ").Replace(vbLf, " ").Trim()
                    ws.Cells(headerRow, i + 1).Value = h
                    If h.ToLower() = "price" OrElse h.ToLower() = "totalamount" Then priceCol = i + 1
                Next
                With ws.Range(ws.Cells(headerRow, 1), ws.Cells(headerRow, colCount))
                    .Font.Bold = True
                    .Interior.Color = RGB(217, 217, 217)
                End With

                ' Column formats BEFORE writing values (text columns as "@" keeps things like 0912... intact)
                For i As Integer = 0 To colCount - 1
                    Dim rng As Object = ws.Range(ws.Cells(firstData, i + 1), ws.Cells(lastData + 2, i + 1))
                    If (i + 1) = priceCol Then
                        rng.NumberFormat = "#,##0.00"
                    Else
                        rng.NumberFormat = "@"
                    End If
                Next

                ' Data (written as one block = fast)
                Dim arr(dataRows.Count - 1, colCount - 1) As Object
                For r As Integer = 0 To dataRows.Count - 1
                    For c As Integer = 0 To colCount - 1
                        Dim v As Object = dataRows(r).Cells(cols(c).Index).Value
                        If v Is Nothing OrElse IsDBNull(v) Then
                            arr(r, c) = ""
                        ElseIf (c + 1) = priceCol Then
                            Dim d As Decimal
                            If Decimal.TryParse(v.ToString(), d) Then arr(r, c) = d Else arr(r, c) = v.ToString()
                        Else
                            arr(r, c) = v.ToString()
                        End If
                    Next
                Next
                ws.Range(ws.Cells(firstData, 1), ws.Cells(lastData, colCount)).Value = arr

                ' Borders
                ws.Range(ws.Cells(headerRow, 1), ws.Cells(lastData, colCount)).Borders.LineStyle = 1

                ' Total
                If priceCol > 0 Then
                    Dim tr As Integer = lastData + 2
                    ws.Cells(tr, priceCol - 1).Value = "TOTAL COLLECTION:"
                    ws.Cells(tr, priceCol - 1).Font.Bold = True
                    ws.Cells(tr, priceCol - 1).HorizontalAlignment = -4152   ' right
                    Dim L As String = Split(ws.Cells(1, priceCol).Address(True, False), "$")(0)
                    ws.Cells(tr, priceCol).Formula = "=SUM(" & L & firstData & ":" & L & lastData & ")"
                    ws.Cells(tr, priceCol).Font.Bold = True
                End If

                ws.Columns.AutoFit()
                wb.SaveAs(sfd.FileName, 51)   ' 51 = .xlsx
                wb.Close(False)
                xl.Quit()

                If MessageBox.Show("Export successful. Open the file now?", "Export", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Process.Start(sfd.FileName)
                End If

            Catch ex As COMException
                MessageBox.Show("Excel could not be used. Is Microsoft Excel installed?" & vbCrLf & ex.Message, "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show("Export failed: " & ex.Message, "Export", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If wb IsNot Nothing Then Marshal.ReleaseComObject(wb)
                If xl IsNot Nothing Then
                    Try : xl.Quit() : Catch : End Try
                    Marshal.ReleaseComObject(xl)
                End If
                GC.Collect()
                GC.WaitForPendingFinalizers()
            End Try
        End Using
    End Sub

    Private Sub frmViewCollection_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class