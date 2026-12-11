Public Class frmEditStocks

    Private connString As String = "Server=DESKTOP-HAHHDDI;Database=InventorySystem;Trusted_Connection=True;"
    Private _prodCode As Integer

        Public Sub New(prodCode As Integer, prodName As String, unit As String,
                   quantity As Integer, purchasePrice As Decimal, storePrice As Decimal)

            InitializeComponent()

            _prodCode = prodCode
            txtProdName.Text = prodName
            txtUnit.Text = unit
            txtQuantity.Text = quantity.ToString()
            txtPurchasePrice.Text = purchasePrice.ToString("N2")
            txtStorePrice.Text = storePrice.ToString("N2")
        End Sub

    Private Sub btnSaveEditProduct_Click(sender As Object, e As EventArgs) Handles btnSaveEditProduct.Click
        Dim qty As Integer, pPrice As Decimal, sPrice As Decimal

        If String.IsNullOrWhiteSpace(txtProdName.Text) OrElse
       Not Integer.TryParse(txtQuantity.Text, qty) OrElse
       Not Decimal.TryParse(txtPurchasePrice.Text, pPrice) OrElse
       Not Decimal.TryParse(txtStorePrice.Text, sPrice) Then
            MessageBox.Show("Please enter valid values.", "Invalid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Using conn As New SqlClient.SqlConnection(connString)
                conn.Open()
                Using cmd As New SqlClient.SqlCommand(
                "UPDATE Stocks SET ProdName=@ProdName, Unit=@Unit, Quantity=@Quantity, " &
                "PurchasePrice=@PPrice, StorePrice=@SPrice WHERE ProdCode=@ProdCode", conn)

                    cmd.Parameters.AddWithValue("@ProdName", txtProdName.Text.Trim())
                    cmd.Parameters.AddWithValue("@Unit", txtUnit.Text.Trim())
                    cmd.Parameters.AddWithValue("@Quantity", qty)
                    cmd.Parameters.AddWithValue("@PPrice", pPrice)
                    cmd.Parameters.AddWithValue("@SPrice", sPrice)
                    cmd.Parameters.AddWithValue("@ProdCode", _prodCode)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Product updated.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK   ' closes the form and tells the caller to refresh
        Catch ex As Exception
            MessageBox.Show("Error updating product: " & ex.Message, "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmEditStocks_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
