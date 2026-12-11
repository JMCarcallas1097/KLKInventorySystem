<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.DropInventory = New System.Windows.Forms.ToolStripDropDownButton()
        Me.StocksToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddStocks = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewInquiryStocks = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.ToolStripDropDownButton2 = New System.Windows.Forms.ToolStripDropDownButton()
        Me.PaymentTelleringToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewCollectionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.PanelMain = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.ToolStrip1.SuspendLayout()
        Me.PanelMain.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DropInventory, Me.ToolStripSeparator1, Me.ToolStripDropDownButton2, Me.ToolStripSeparator2})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(1332, 25)
        Me.ToolStrip1.TabIndex = 1
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'DropInventory
        '
        Me.DropInventory.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StocksToolStripMenuItem, Me.ViewInquiryStocks})
        Me.DropInventory.Image = Global.InventorySystem.My.Resources.Resources._9805578
        Me.DropInventory.ImageAlign = System.Drawing.ContentAlignment.TopLeft
        Me.DropInventory.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.DropInventory.Name = "DropInventory"
        Me.DropInventory.Size = New System.Drawing.Size(98, 22)
        Me.DropInventory.Text = "INVENTORY"
        '
        'StocksToolStripMenuItem
        '
        Me.StocksToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddStocks})
        Me.StocksToolStripMenuItem.Name = "StocksToolStripMenuItem"
        Me.StocksToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.StocksToolStripMenuItem.Text = "Stocks"
        '
        'AddStocks
        '
        Me.AddStocks.Name = "AddStocks"
        Me.AddStocks.Size = New System.Drawing.Size(133, 22)
        Me.AddStocks.Text = "Add Stocks"
        '
        'ViewInquiryStocks
        '
        Me.ViewInquiryStocks.Name = "ViewInquiryStocks"
        Me.ViewInquiryStocks.Size = New System.Drawing.Size(180, 22)
        Me.ViewInquiryStocks.Text = "View/Inquiry Stocks"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'ToolStripDropDownButton2
        '
        Me.ToolStripDropDownButton2.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PaymentTelleringToolStripMenuItem, Me.ViewCollectionToolStripMenuItem})
        Me.ToolStripDropDownButton2.Image = Global.InventorySystem.My.Resources.Resources.images__1_
        Me.ToolStripDropDownButton2.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripDropDownButton2.Name = "ToolStripDropDownButton2"
        Me.ToolStripDropDownButton2.Size = New System.Drawing.Size(88, 22)
        Me.ToolStripDropDownButton2.Text = "PAYMENT"
        '
        'PaymentTelleringToolStripMenuItem
        '
        Me.PaymentTelleringToolStripMenuItem.Name = "PaymentTelleringToolStripMenuItem"
        Me.PaymentTelleringToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.PaymentTelleringToolStripMenuItem.Text = "Payment/Tellering"
        '
        'ViewCollectionToolStripMenuItem
        '
        Me.ViewCollectionToolStripMenuItem.Name = "ViewCollectionToolStripMenuItem"
        Me.ViewCollectionToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ViewCollectionToolStripMenuItem.Text = "View Collection"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'PanelMain
        '
        Me.PanelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelMain.Controls.Add(Me.PictureBox1)
        Me.PanelMain.Location = New System.Drawing.Point(0, 29)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Size = New System.Drawing.Size(1421, 686)
        Me.PanelMain.TabIndex = 2
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.InventorySystem.My.Resources.Resources.WhatsApp_Image_2026_09_25_at_9_12_04_PM
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(1331, 681)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1332, 727)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Font = New System.Drawing.Font("Georgia", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(6, 4, 6, 4)
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "INVENTORY MANAGEMENT SYSTEM"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.PanelMain.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents DropInventory As ToolStripDropDownButton
    Friend WithEvents StocksToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddStocks As ToolStripMenuItem
    Friend WithEvents ViewInquiryStocks As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents ToolStripDropDownButton2 As ToolStripDropDownButton
    Friend WithEvents PaymentTelleringToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewCollectionToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents PanelMain As Panel
    Friend WithEvents PictureBox1 As PictureBox
End Class
