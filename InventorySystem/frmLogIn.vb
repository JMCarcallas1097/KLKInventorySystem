Imports System.Data.SqlClient

Public Class frmLogIn

    Private Const ConnStr As String = "Server=DESKTOP-HAHHDDI;Database=InventorySystem;Trusted_Connection=True;TrustServerCertificate=True;"
    Private Sub btnLogIn_Click(sender As Object, e As EventArgs) Handles btnLogIn.Click
        If String.IsNullOrWhiteSpace(txtUserName.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please Enter Credentials.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim Query As String = "SELECT COUNT(1) FROM LogIn WHERE Username = @Username AND Password = @Password"

        Try
            Using conn As New SqlConnection(ConnStr)
                Using cmd As New SqlCommand(Query, conn)

                    cmd.Parameters.AddWithValue("@Username", txtUserName.Text.Trim())
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text)
                    conn.Open()


                    Dim userExists As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If userExists = 1 Then
                        MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        CurrentUsername = txtUserName.Text.Trim().ToUpper() ' store it globally
                        frmMain.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txtPassword.Clear()
                        txtUserName.Focus()
                    End If
                End Using
            End Using
        Catch ex As SqlException
            MessageBox.Show("Database connection error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
End Class