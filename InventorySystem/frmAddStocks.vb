Imports System.Data.SqlClient
Public Class frmAddStocks
    Private Const ConnStr As String = "Server=DESKTOP-HAHHDDI;Database=InventorySystem;Trusted_Connection=True;TrustServerCertificate=True;"
    Private Function GetNextID() As Integer
        Dim nextID As Integer = 1
        Using conn As New SqlConnection(ConnStr)
            Dim cmd As New SqlCommand("SELECT ISNULL(MAX(ProdCode), 0) + 1 FROM dbo.Stocks", conn)
            conn.Open()
            nextID = Convert.ToInt32(cmd.ExecuteScalar())
        End Using
        Return nextID
    End Function


    Private Sub frmAddStocks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtProdCode.Text = GetNextID().ToString()
        LoadLastProdCode()
    End Sub
    Private Sub LoadLastProdCode()
        Try
            Using con As New SqlConnection(ConnStr)
                Using cmd As New SqlCommand("SELECT MAX(TRY_CAST(ProdCode AS INT)) FROM Stocks", con)
                    con.Open()
                    Dim result As Object = cmd.ExecuteScalar()

                    If result Is Nothing OrElse IsDBNull(result) Then
                        txtProdCode.Text = "1"          ' table is empty
                    Else
                        txtProdCode.Text = result.ToString()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error getting last product code: " & ex.Message)
        End Try
    End Sub
    Private Sub btnAddProducts_Click(sender As Object, e As EventArgs) Handles btnAddProducts.Click

        ' Validate inputs first
        If String.IsNullOrWhiteSpace(txtProdCode.Text) OrElse
           cmbProdType.SelectedIndex = -1 OrElse
           String.IsNullOrWhiteSpace(txtProdName.Text) OrElse
           cmbUnit.SelectedIndex = -1 OrElse
           String.IsNullOrWhiteSpace(txtQuantity.Text) OrElse
           String.IsNullOrWhiteSpace(txtPrice.Text) Then

            MessageBox.Show("Please complete all fields before adding.", "Missing Information",
                             MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Validate numeric fields
        If Not IsNumeric(txtQuantity.Text) Then
            MessageBox.Show("Quantity must be a number.", "Invalid Input")
            Exit Sub
        End If

        If Not IsNumeric(txtPrice.Text) Then
            MessageBox.Show("Price must be a number.", "Invalid Input")
            Exit Sub
        End If

        ' Add a NEW row each time (this is what makes it "loop")
        dgvProducts.Rows.Add(
            txtProdCode.Text,
            cmbProdType.Text,
            txtProdName.Text,
            cmbUnit.Text,
            txtQuantity.Text,
            txtPrice.Text,
            txtStorePrice.Text
        )

        ' Clear the inputs and prep the next Product Code
        ClearInputFields()
        Dim currentCode As Integer
        If Integer.TryParse(txtProdCode.Text, currentCode) Then
            txtProdCode.Text = (currentCode + 1).ToString()
        Else
            txtProdCode.Text = GetNextID().ToString()
        End If
        cmbProdType.Focus()

    End Sub

    Private Sub ClearInputFields()
        txtProdName.Clear()
        txtQuantity.Clear()
        txtPrice.Clear()
        txtStorePrice.Clear()
        cmbProdType.SelectedIndex = -1
        cmbUnit.SelectedIndex = -1
    End Sub

    Private Sub btnDeleteProducts_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If dgvProducts.SelectedRows.Count > 0 Then
            Dim confirm = MessageBox.Show("Delete selected row?", "Confirm Delete",
                                           MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                dgvProducts.Rows.Remove(dgvProducts.SelectedRows(0))
                txtProdCode.Text = GetNextIDFromGrid().ToString()
            End If
        Else
            MessageBox.Show("Please select a row to delete.", "No Selection")
        End If

    End Sub
    Private Function GetNextIDFromGrid() As Integer

        Dim maxID As Integer = 0

        For Each row As DataGridViewRow In dgvProducts.Rows
            If Not row.IsNewRow Then
                Dim currentID As Integer
                If Integer.TryParse(row.Cells("ProductCode").Value.ToString(), currentID) Then
                    If currentID > maxID Then
                        maxID = currentID
                    End If
                End If
            End If
        Next

        Return maxID + 1

    End Function

    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If dgvProducts.Rows.Count = 0 OrElse
       (dgvProducts.Rows.Count = 1 AndAlso dgvProducts.Rows(0).IsNewRow) Then
            MessageBox.Show("There are no products to add.", "Empty List",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Using conn As New SqlClient.SqlConnection(ConnStr)
            conn.Open()
            Dim transaction As SqlClient.SqlTransaction = conn.BeginTransaction()

            Try
                Using cmd As New SqlClient.SqlCommand(
                "INSERT INTO Stocks (ProdCode, ProdType, ProdName, Unit, Quantity, PurchasePrice, StorePrice) " &
                "VALUES (@ProdCode, @ProdType, @ProdName, @Unit, @Quantity, @PPrice, @SPrice)",
                conn, transaction)

                    cmd.Parameters.Add("@ProdCode", SqlDbType.Int)
                    cmd.Parameters.Add("@ProdType", SqlDbType.NVarChar, 100)
                    cmd.Parameters.Add("@ProdName", SqlDbType.NVarChar, 200)
                    cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 50)
                    cmd.Parameters.Add("@Quantity", SqlDbType.Int)
                    cmd.Parameters.Add("@PPrice", SqlDbType.Decimal)
                    cmd.Parameters.Add("@SPrice", SqlDbType.Decimal)

                    For Each row As DataGridViewRow In dgvProducts.Rows
                        If Not row.IsNewRow Then
                            cmd.Parameters("@ProdCode").Value = Convert.ToInt32(row.Cells("ProdCode").Value)
                            cmd.Parameters("@ProdType").Value = row.Cells("ProdType").Value.ToString()
                            cmd.Parameters("@ProdName").Value = row.Cells("ProdName").Value.ToString()
                            cmd.Parameters("@Unit").Value = row.Cells("Unit").Value.ToString()
                            cmd.Parameters("@Quantity").Value = Convert.ToInt32(row.Cells("Quantity").Value)
                            cmd.Parameters("@PPrice").Value = Convert.ToDecimal(row.Cells("PurchasePrice").Value)
                            cmd.Parameters("@SPrice").Value = Convert.ToDecimal(row.Cells("StorePrice").Value)
                            cmd.ExecuteNonQuery()
                        End If
                    Next
                End Using

                transaction.Commit()
                MessageBox.Show("Products successfully added to the database.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

                dgvProducts.Rows.Clear()
                txtProdCode.Text = GetNextID().ToString()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Error saving products: " & ex.Message, "Database Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
End Class