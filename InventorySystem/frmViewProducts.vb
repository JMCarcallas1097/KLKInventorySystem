Imports System.Data.SqlClient
Public Class frmViewProducts
    Private connString As String = "Server=DESKTOP-HAHHDDI;Database=InventorySystem;Trusted_Connection=True;"

    Private Sub frmViewProducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProducts()
    End Sub

    Private Sub LoadProducts()
        Try
            Dim sql As String = "SELECT ProdCode, ProdType, ProdName, Unit, Quantity, InitialPrice, StorePrice FROM Stocks"

            Dim search As String = txtSearchProduct.Text.Trim()
            If search <> "" Then
                sql &= " WHERE ProdName LIKE @s OR ProdCode LIKE @s OR ProdType LIKE @s"
            End If

            sql &= " ORDER BY TRY_CAST(ProdCode AS INT), ProdCode"   ' must stay last

            Using con As New SqlConnection(connString)
                Using cmd As New SqlCommand(sql, con)
                    If search <> "" Then cmd.Parameters.AddWithValue("@s", "%" & search & "%")
                    Dim dt As New DataTable()
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                    dgvSearchProduct.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        End Try
    End Sub


    ''Private Sub LoadProducts(Optional searchTerm As String = "")
    ''    Try
    ''        Using conn As New SqlConnection(connString)
    ''            Dim query As String = "SELECT ProdCode, ProdType, ProdName, Unit, Quantity,PurchasePrice,StorePrice FROM Stocks ORDER BY TRY_CAST(ProdCode AS INT), ProdCode ASC"
    ''
    ''            If Not String.IsNullOrWhiteSpace(searchTerm) Then
    ''                query &= " WHERE ProdCode LIKE @search OR ProdName LIKE @search"
    ''            End If
    ''
    ''            Using cmd As New SqlCommand(query, conn)
    ''                If Not String.IsNullOrWhiteSpace(searchTerm) Then
    ''                    cmd.Parameters.AddWithValue("@search", "%" & searchTerm & "%")
    ''                End If
    ''
    ''                Dim adapter As New SqlDataAdapter(cmd)
    ''                Dim dt As New DataTable()
    ''                adapter.Fill(dt)
    ''
    ''                dgvSearchProduct.DataSource = dt
    ''            End Using
    ''        End Using
    ''    Catch ex As Exception
    ''        MessageBox.Show("Error loading products: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    ''    End Try
    ''End Sub
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearchProduct.TextChanged
        LoadProducts()
    End Sub

    Private Sub btnEditStock_Click(sender As Object, e As EventArgs) Handles btnEditStock.Click
        If dgvSearchProduct.CurrentRow Is Nothing OrElse dgvSearchProduct.CurrentRow.IsNewRow Then
            MessageBox.Show("Please select a product to edit.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim row As DataGridViewRow = dgvSearchProduct.CurrentRow

        Using frm As New frmEditStocks(
            Convert.ToInt32(row.Cells("ProdCode").Value),
            row.Cells("ProdName").Value.ToString(),
            row.Cells("Unit").Value.ToString(),
            Convert.ToInt32(row.Cells("Quantity").Value),
            Convert.ToDecimal(row.Cells("PurchasePrice").Value),
            Convert.ToDecimal(row.Cells("StorePrice").Value))

            If frm.ShowDialog() = DialogResult.OK Then
                LoadProducts()
            End If
        End Using
    End Sub
End Class