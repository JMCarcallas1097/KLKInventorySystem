Public Class frmMain
    Sub Childform(ByVal Panel As Form)
        PanelMain.Controls.Clear()
        Panel.TopLevel = False
        PanelMain.Controls.Add(Panel)
        Panel.Show()

    End Sub

    Private Sub AddStocks_Click(sender As Object, e As EventArgs) Handles AddStocks.Click
        Childform(frmAddStocks)

    End Sub

    Private Sub ViewInquiryStocks_Click(sender As Object, e As EventArgs) Handles ViewInquiryStocks.Click
        Childform(frmViewProducts)
    End Sub

    Private Sub PaymentTelleringToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PaymentTelleringToolStripMenuItem.Click
        Childform(frmPayment)
    End Sub

    Private Sub ViewCollectionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewCollectionToolStripMenuItem.Click
        Childform(frmViewCollection)
    End Sub
End Class