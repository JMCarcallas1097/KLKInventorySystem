Imports System.Data.SqlClient
Public Class frmPayment
    Private ConnStr As String = "Server=DESKTOP-HAHHDDI\SQLEXPRESS;Database=InventorySystem;Trusted_Connection=True;"

    Private Sub frmPayment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTeller.Text = CurrentUsername
        Me.KeyPreview = True

        ' GCash textbox starts disabled
        txtGCash.Enabled = False
        txtGCash.ReadOnly = True
        txtGCash.BackColor = SystemColors.Control
        dgvCheckOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        With dgvShowProducts
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With

        LoadProducts("")   ' show all products when the form opens
    End Sub

    Private Sub chkGCash_CheckedChanged(sender As Object, e As EventArgs) Handles chkGCash.CheckedChanged
        txtGCash.Enabled = chkGCash.Checked
        txtGCash.ReadOnly = Not chkGCash.Checked

        If chkGCash.Checked Then
            txtGCash.BackColor = SystemColors.Window   ' white, looks editable
            txtGCash.Focus()
        Else
            txtGCash.Clear()
            txtGCash.BackColor = SystemColors.Control  ' gray, looks locked
        End If
    End Sub
    Private Sub txtGcash_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtGCash.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
    Private Sub frmPayment_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F2 Then
            If Not String.IsNullOrWhiteSpace(txtTotalAmount.Text) Then
                txtCashReceived.Text = txtTotalAmount.Text
                txtCashReceived.Focus()
                txtCashReceived.SelectionStart = txtCashReceived.Text.Length
            End If
            e.Handled = True
        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearchProduct.TextChanged
        LoadProducts(txtSearchProduct.Text.Trim())
    End Sub

    ' ---------- Change = Cash - Total (updates as you type) ----------
    Private Sub txtCashReceived_TextChanged(sender As Object, e As EventArgs) Handles txtCashReceived.TextChanged
        ComputeChange()
    End Sub
    Private Sub txtTotalAmount_TextChanged(sender As Object, e As EventArgs) Handles txtTotalAmount.TextChanged
        ComputeChange()
    End Sub
    Private Sub ComputeChange()
        Dim total As Decimal = 0
        Dim cash As Decimal = 0
        Decimal.TryParse(txtTotalAmount.Text, total)
        Decimal.TryParse(txtCashReceived.Text, cash)

        If txtCashReceived.Text.Trim() = "" Then
            txtChange.Text = ""
        ElseIf cash < total Then
            txtChange.Text = "0.00"
        Else
            txtChange.Text = (cash - total).ToString("N2")
        End If
    End Sub

    Private Function GetNextPaymentID() As Integer
        Dim nextId As Integer = 1

        Using conn As New SqlClient.SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlClient.SqlCommand(
            "SELECT ISNULL(MAX(PaymentID), 0) + 1 FROM Payment", conn)

                nextId = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using

        Return nextId
    End Function
    Private Sub LoadProducts(searchTerm As String)
        Try
            Using conn As New SqlConnection(ConnStr)
                Dim cmd As New SqlCommand(
                "SELECT TOP 10 ProdCode, ProdType, ProdName, Unit, Quantity, StorePrice " &
                "FROM Stocks " &
                "WHERE ProdName LIKE @Search OR ProdCode LIKE @Search OR ProdType LIKE @Search " &
                "ORDER BY TRY_CAST(ProdCode AS INT), ProdCode", conn)

                cmd.Parameters.AddWithValue("@Search", "%" & searchTerm & "%")

                conn.Open()
                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                dgvShowProducts.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message, "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        ' --- Validate ---
        If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
            MessageBox.Show("Please enter the customer name.", "Missing Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCustomerName.Focus()
            Exit Sub
        End If

        Dim totalAmount As Decimal
        If Not Decimal.TryParse(txtTotalAmount.Text, totalAmount) OrElse totalAmount <= 0 Then
            MessageBox.Show("No items selected, or total amount is invalid.", "Invalid Total",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim cashOnHand As Decimal
        If Not Decimal.TryParse(txtCashReceived.Text, cashOnHand) OrElse cashOnHand < 0 Then
            MessageBox.Show("Please enter a valid Cash On Hand amount.", "Invalid Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCashReceived.Focus()
            Exit Sub
        End If

        Dim gcashDigits As String = ""
        If chkGCash.Checked Then
            gcashDigits = txtGCash.Text.Trim()
            If gcashDigits.Length <> 5 OrElse Not gcashDigits.All(AddressOf Char.IsDigit) Then
                MessageBox.Show("Please enter the last 5 digits of the GCash/Online payment.",
                                "Invalid GCash Reference", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtGCash.Focus()
                Exit Sub
            End If
        End If

        If Not chkGCash.Checked AndAlso cashOnHand < totalAmount Then
            MessageBox.Show("Cash On Hand is less than the Total Amount.", "Insufficient Cash",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Collect checked items first, so we can bail out early if there's nothing to sell
        Dim items As New List(Of (ProdCode As String, ProdName As String, Quantity As Integer, Price As Decimal))

        For Each row As DataGridViewRow In dgvCheckOut.Rows
            If row.IsNewRow Then Continue For
            If Not Convert.ToBoolean(row.Cells("colSelected").Value) Then Continue For

            Dim qty As Integer
            If Not Integer.TryParse(Convert.ToString(row.Cells("colQuantity").Value), qty) OrElse qty < 1 Then
                MessageBox.Show("Invalid quantity for " & Convert.ToString(row.Cells("colProdName").Value) & ".",
                                "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            items.Add((
                Convert.ToString(row.Cells("colProdCode").Value).Trim(),
                Convert.ToString(row.Cells("colProdName").Value),
                qty,
       Convert.ToDecimal(row.Cells("colPrice").Value)
            ))
        Next

        If items.Count = 0 Then
            MessageBox.Show("No items are checked for this sale.", "Nothing to Pay",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim changeAmount As Decimal = cashOnHand - totalAmount
        txtChange.Text = changeAmount.ToString("N2")

        ' --- Save to database ---
        Using conn As New SqlClient.SqlConnection(ConnStr)
            conn.Open()
            Dim transaction As SqlClient.SqlTransaction = conn.BeginTransaction()

            Try
                Dim newPaymentId As Integer

                Using cmd As New SqlClient.SqlCommand(
                    "INSERT INTO Payment (ORDate, CustomerName, TotalAmount, CashOnHand, Change, GCash, Teller) " &
                    "VALUES (@ORDate, @CustomerName, @TotalAmount, @CashOnHand, @Change, @GCash, @Teller); " &
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, transaction)

                    cmd.Parameters.AddWithValue("@ORDate", DateTime.Now)
                    cmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text.Trim())
                    cmd.Parameters.AddWithValue("@TotalAmount", totalAmount)
                    cmd.Parameters.AddWithValue("@CashOnHand", cashOnHand)
                    cmd.Parameters.AddWithValue("@Change", changeAmount)
                    cmd.Parameters.AddWithValue("@GCash", If(chkGCash.Checked, gcashDigits, DBNull.Value))
                    cmd.Parameters.AddWithValue("@Teller", CurrentUsername)

                    newPaymentId = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                ' Unit is looked up from Stocks, since the cart no longer holds it
                Using detailCmd As New SqlClient.SqlCommand(
                    "INSERT INTO PaymentDetails (PaymentID, ProdCode, ProdName, Unit, Quantity, Price) " &
                    "VALUES (@PaymentID, @ProdCode, @ProdName, " &
                    "(SELECT Unit FROM Stocks WHERE ProdCode = @ProdCode), @Quantity, @Price)", conn, transaction)

                    detailCmd.Parameters.Add("@PaymentID", SqlDbType.Int)
                    detailCmd.Parameters.Add("@ProdCode", SqlDbType.VarChar, 50)
                    detailCmd.Parameters.Add("@ProdName", SqlDbType.NVarChar, 200)
                    detailCmd.Parameters.Add("@Quantity", SqlDbType.Int)
                    detailCmd.Parameters.Add("@Price", SqlDbType.Decimal)


                    For Each item In items
                        detailCmd.Parameters("@PaymentID").Value = newPaymentId
                        detailCmd.Parameters("@ProdCode").Value = item.ProdCode
                        detailCmd.Parameters("@ProdName").Value = item.ProdName
                        detailCmd.Parameters("@Quantity").Value = item.Quantity
                        detailCmd.Parameters("@Price").Value = item.Price
                        detailCmd.ExecuteNonQuery()
                    Next
                End Using

                ' Deduct the sold quantity from stock (fails safely if stock is not enough)
                ' Deduct the sold quantity from stock (fails safely if stock is not enough)
                Using stockCmd As New SqlClient.SqlCommand(
                     "UPDATE Stocks SET Quantity = Quantity - @Qty " &
                     "WHERE ProdCode = @ProdCode AND Quantity >= @Qty", conn, transaction)
                    stockCmd.Parameters.Add("@ProdCode", SqlDbType.VarChar, 50)
                    stockCmd.Parameters.Add("@Qty", SqlDbType.Int)

                    For Each item In items
                        stockCmd.Parameters("@ProdCode").Value = item.ProdCode
                        stockCmd.Parameters("@Qty").Value = item.Quantity
                        If stockCmd.ExecuteNonQuery() = 0 Then
                            Throw New Exception("Not enough stock for " & item.ProdName & ".")
                        End If
                    Next
                End Using

                transaction.Commit()

                MessageBox.Show("Payment recorded successfully.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)

                ClearPaymentForm()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Error saving payment: " & ex.Message, "Database Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' ================= TOP GRID (products) =================

    ' Real stock = the actual cell value (never modified by the cart)
    Private Function GetBaseStock(row As DataGridViewRow) As Integer
        Dim n As Integer
        Integer.TryParse(Convert.ToString(row.Cells("Quantity").Value), n)
        Return n
    End Function

    ' How many of this product are checked in the cart
    Private Function QtyInCart(code As String) As Integer
        Dim total As Integer = 0
        For Each r As DataGridViewRow In dgvCheckOut.Rows
            If r.IsNewRow Then Continue For
            If Convert.ToString(r.Cells("colProdCode").Value) <> code Then Continue For
            If Not Convert.ToBoolean(r.Cells("colSelected").Value) Then Continue For
            Dim q As Integer
            Integer.TryParse(Convert.ToString(r.Cells("colQuantity").Value), q)
            total += q
        Next
        Return total
    End Function

    ' Display = real stock minus what is in the cart (the data itself is untouched)
    Private Sub dgvShowProducts_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvShowProducts.CellFormatting
        If e.RowIndex < 0 OrElse dgvShowProducts.Columns(e.ColumnIndex).Name <> "Quantity" Then Return
        Dim row As DataGridViewRow = dgvShowProducts.Rows(e.RowIndex)
        If row.IsNewRow Then Return

        Dim real As Integer
        If Not Integer.TryParse(Convert.ToString(row.Cells("Quantity").Value), real) Then Return

        Dim shown As Integer = Math.Max(0, real - QtyInCart(Convert.ToString(row.Cells("ProdCode").Value)))
        e.Value = shown.ToString()          ' must be text
        e.FormattingApplied = True
    End Sub

    Private Sub dgvShowProducts_DoubleClick(sender As Object, e As EventArgs) Handles dgvShowProducts.DoubleClick
        If dgvShowProducts.CurrentRow Is Nothing OrElse dgvShowProducts.CurrentRow.IsNewRow Then Exit Sub

        Dim row As DataGridViewRow = dgvShowProducts.CurrentRow
        Dim code As String = Convert.ToString(row.Cells("ProdCode").Value)

        If GetBaseStock(row) - QtyInCart(code) <= 0 Then
            MessageBox.Show("This product's quantity is low and cannot be added.",
                            "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        AddToCheckOut(row)
    End Sub

    ' ================= CART (dgvCheckOut) =================

    Private Sub AddToCheckOut(src As DataGridViewRow)
        If src Is Nothing OrElse src.IsNewRow Then Return

        Dim code As String = Convert.ToString(src.Cells("ProdCode").Value)
        Dim stock As Integer = GetBaseStock(src)    ' real stock from the database

        ' Already in the cart? Add 1 to its quantity instead of a duplicate row
        For Each r As DataGridViewRow In dgvCheckOut.Rows
            If r.IsNewRow Then Continue For
            If Convert.ToString(r.Cells("colProdCode").Value) = code Then
                Dim q As Integer
                Integer.TryParse(Convert.ToString(r.Cells("colQuantity").Value), q)
                If q + 1 <= stock Then
                    r.Cells("colQuantity").Value = q + 1
                    r.Cells("colSelected").Value = True
                Else
                    MessageBox.Show("Only " & stock & " in stock.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                Return
            End If
        Next

        Dim i As Integer = dgvCheckOut.Rows.Add()
        With dgvCheckOut.Rows(i)
            .Cells("colProdCode").Value = code
            .Cells("colStock").Value = stock
            .Cells("colProdName").Value = Convert.ToString(src.Cells("ProdName").Value)
            .Cells("colPrice").Value = Convert.ToDecimal(src.Cells("StorePrice").Value)
            .Cells("colQuantity").Value = 1
            .Cells("colSelected").Value = True      ' set last so the total counts it
        End With
    End Sub

    Private Sub dgvCheckOut_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles dgvCheckOut.CellValidating
        If e.RowIndex < 0 OrElse dgvCheckOut.Columns(e.ColumnIndex).Name <> "colQuantity" Then Return
        If dgvCheckOut.Rows(e.RowIndex).IsNewRow Then Return

        Dim q As Integer
        If Not Integer.TryParse(Convert.ToString(e.FormattedValue), q) OrElse q < 1 Then
            e.Cancel = True
            MessageBox.Show("Enter a whole number quantity of 1 or more.", "Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim stock As Integer
        Integer.TryParse(Convert.ToString(dgvCheckOut.Rows(e.RowIndex).Cells("colStock").Value), stock)
        If stock > 0 AndAlso q > stock Then
            e.Cancel = True
            MessageBox.Show("Only " & stock & " in stock.", "Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' Double-click the product name to remove a row
    ' (Quantity and Price cells are excluded because double-click is how you edit them)
    Private Sub dgvCheckOut_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles dgvCheckOut.MouseDoubleClick
        Dim hit As DataGridView.HitTestInfo = dgvCheckOut.HitTest(e.X, e.Y)
        If hit.RowIndex < 0 OrElse hit.ColumnIndex < 0 Then Exit Sub
        If dgvCheckOut.Columns(hit.ColumnIndex).Name <> "colProdName" Then Exit Sub
        If dgvCheckOut.Rows(hit.RowIndex).IsNewRow Then Exit Sub

        dgvCheckOut.Rows.RemoveAt(hit.RowIndex)
        UpdateTotal()
        dgvShowProducts.Invalidate()
    End Sub

    Private Sub dgvCheckOut_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCheckOut.CellContentClick
        If e.RowIndex < 0 Then Exit Sub
        If dgvCheckOut.Columns(e.ColumnIndex).Name <> "colSelected" Then Exit Sub

        dgvCheckOut.EndEdit()   ' commit the checkbox click immediately
    End Sub

    ' Any change to quantity, price or the checkbox recomputes the total and the top grid display
    Private Sub dgvCheckOut_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCheckOut.CellValueChanged
        If e.RowIndex < 0 Then Exit Sub
        Dim n As String = dgvCheckOut.Columns(e.ColumnIndex).Name
        If n = "colPrice" OrElse n = "colQuantity" OrElse n = "colSelected" Then
            UpdateTotal()
            dgvShowProducts.Invalidate()
        End If
    End Sub

    ' Commit edits while typing so the total updates live
    Private Sub dgvCheckOut_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvCheckOut.CurrentCellDirtyStateChanged
        If dgvCheckOut.IsCurrentCellDirty AndAlso dgvCheckOut.CurrentCell IsNot Nothing Then
            Dim n As String = dgvCheckOut.Columns(dgvCheckOut.CurrentCell.ColumnIndex).Name
            If n = "colPrice" OrElse n = "colQuantity" OrElse n = "colSelected" Then
                dgvCheckOut.CommitEdit(DataGridViewDataErrorContexts.Commit)
            End If
        End If
    End Sub

    ' Total = sum of (quantity x price) for checked rows
    Private Sub UpdateTotal()
        Dim total As Decimal = 0D

        For Each row As DataGridViewRow In dgvCheckOut.Rows
            If row.IsNewRow Then Continue For
            If Not Convert.ToBoolean(row.Cells("colSelected").Value) Then Continue For

            Dim qty As Decimal = 0D
            Dim price As Decimal = 0D
            Decimal.TryParse(Convert.ToString(row.Cells("colQuantity").Value), qty)
            Decimal.TryParse(Convert.ToString(row.Cells("colPrice").Value), price)

            total += qty * price
        Next

        txtTotalAmount.Text = total.ToString("N2")
    End Sub

    Private Sub ClearPaymentForm()
        dgvCheckOut.Rows.Clear()
        txtCustomerName.Clear()
        txtCashReceived.Clear()
        txtTotalAmount.Clear()
        txtChange.Clear()
        chkGCash.Checked = False
        txtGCash.Clear()
        LoadProducts(txtSearchProduct.Text.Trim())   ' show the new stock from the database
    End Sub
End Class