<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPayment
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
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.txtSearchProduct = New System.Windows.Forms.TextBox()
        Me.txtTotalAmount = New System.Windows.Forms.TextBox()
        Me.txtCashReceived = New System.Windows.Forms.TextBox()
        Me.btnPay = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblTeller = New System.Windows.Forms.Label()
        Me.btnViewCollection = New System.Windows.Forms.Button()
        Me.dgvShowProducts = New System.Windows.Forms.DataGridView()
        Me.dgvCheckOut = New System.Windows.Forms.DataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.chkGCash = New System.Windows.Forms.CheckBox()
        Me.txtGCash = New System.Windows.Forms.TextBox()
        Me.txtChange = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.colProdCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colProdName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStock = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colQuantity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPrice = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSelected = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        CType(Me.dgvShowProducts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCheckOut, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Location = New System.Drawing.Point(22, 33)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(119, 20)
        Me.txtCustomerName.TabIndex = 0
        '
        'txtSearchProduct
        '
        Me.txtSearchProduct.Location = New System.Drawing.Point(12, 27)
        Me.txtSearchProduct.Name = "txtSearchProduct"
        Me.txtSearchProduct.Size = New System.Drawing.Size(253, 20)
        Me.txtSearchProduct.TabIndex = 1
        '
        'txtTotalAmount
        '
        Me.txtTotalAmount.Location = New System.Drawing.Point(25, 125)
        Me.txtTotalAmount.Name = "txtTotalAmount"
        Me.txtTotalAmount.ReadOnly = True
        Me.txtTotalAmount.Size = New System.Drawing.Size(116, 20)
        Me.txtTotalAmount.TabIndex = 3
        '
        'txtCashReceived
        '
        Me.txtCashReceived.Location = New System.Drawing.Point(25, 174)
        Me.txtCashReceived.Name = "txtCashReceived"
        Me.txtCashReceived.Size = New System.Drawing.Size(116, 20)
        Me.txtCashReceived.TabIndex = 4
        '
        'btnPay
        '
        Me.btnPay.Location = New System.Drawing.Point(28, 210)
        Me.btnPay.Name = "btnPay"
        Me.btnPay.Size = New System.Drawing.Size(228, 45)
        Me.btnPay.TabIndex = 5
        Me.btnPay.Text = "PAY"
        Me.btnPay.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(22, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Customer Name"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(86, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Search Products"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(25, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(70, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Total Amount"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(25, 159)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Cash On Hand"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(183, 280)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(89, 15)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Received By:"
        '
        'lblTeller
        '
        Me.lblTeller.AutoSize = True
        Me.lblTeller.Location = New System.Drawing.Point(181, 296)
        Me.lblTeller.Name = "lblTeller"
        Me.lblTeller.Size = New System.Drawing.Size(33, 13)
        Me.lblTeller.TabIndex = 11
        Me.lblTeller.Text = "Teller"
        '
        'btnViewCollection
        '
        Me.btnViewCollection.Location = New System.Drawing.Point(285, 25)
        Me.btnViewCollection.Name = "btnViewCollection"
        Me.btnViewCollection.Size = New System.Drawing.Size(107, 23)
        Me.btnViewCollection.TabIndex = 12
        Me.btnViewCollection.Text = "View Collection"
        Me.btnViewCollection.UseVisualStyleBackColor = True
        '
        'dgvShowProducts
        '
        Me.dgvShowProducts.AllowUserToAddRows = False
        Me.dgvShowProducts.AllowUserToDeleteRows = False
        Me.dgvShowProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvShowProducts.Location = New System.Drawing.Point(12, 53)
        Me.dgvShowProducts.Name = "dgvShowProducts"
        Me.dgvShowProducts.ReadOnly = True
        Me.dgvShowProducts.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders
        Me.dgvShowProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvShowProducts.Size = New System.Drawing.Size(380, 118)
        Me.dgvShowProducts.TabIndex = 13
        '
        'dgvCheckOut
        '
        Me.dgvCheckOut.AllowUserToAddRows = False
        Me.dgvCheckOut.AllowUserToDeleteRows = False
        Me.dgvCheckOut.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
        Me.dgvCheckOut.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells
        Me.dgvCheckOut.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCheckOut.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colProdCode, Me.colProdName, Me.colStock, Me.colQuantity, Me.colPrice, Me.colSelected})
        Me.dgvCheckOut.Location = New System.Drawing.Point(49, 177)
        Me.dgvCheckOut.Name = "dgvCheckOut"
        Me.dgvCheckOut.Size = New System.Drawing.Size(315, 128)
        Me.dgvCheckOut.TabIndex = 14
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.chkGCash)
        Me.Panel1.Controls.Add(Me.txtGCash)
        Me.Panel1.Controls.Add(Me.txtChange)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.txtCustomerName)
        Me.Panel1.Controls.Add(Me.txtTotalAmount)
        Me.Panel1.Controls.Add(Me.txtCashReceived)
        Me.Panel1.Controls.Add(Me.btnPay)
        Me.Panel1.Controls.Add(Me.lblTeller)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(417, 11)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(282, 316)
        Me.Panel1.TabIndex = 15
        '
        'chkGCash
        '
        Me.chkGCash.AutoSize = True
        Me.chkGCash.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkGCash.Location = New System.Drawing.Point(24, 56)
        Me.chkGCash.Name = "chkGCash"
        Me.chkGCash.Size = New System.Drawing.Size(232, 17)
        Me.chkGCash.TabIndex = 15
        Me.chkGCash.Text = "GCash/Online Payment (Enter Last 5 Digits)"
        Me.chkGCash.UseVisualStyleBackColor = True
        '
        'txtGCash
        '
        Me.txtGCash.Font = New System.Drawing.Font("Lucida Sans Typewriter", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGCash.Location = New System.Drawing.Point(31, 76)
        Me.txtGCash.Name = "txtGCash"
        Me.txtGCash.ReadOnly = True
        Me.txtGCash.Size = New System.Drawing.Size(110, 26)
        Me.txtGCash.TabIndex = 14
        '
        'txtChange
        '
        Me.txtChange.Location = New System.Drawing.Point(152, 174)
        Me.txtChange.Name = "txtChange"
        Me.txtChange.ReadOnly = True
        Me.txtChange.Size = New System.Drawing.Size(116, 20)
        Me.txtChange.TabIndex = 12
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(149, 158)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(44, 13)
        Me.Label6.TabIndex = 13
        Me.Label6.Text = "Change"
        '
        'colProdCode
        '
        Me.colProdCode.HeaderText = "ProdCode"
        Me.colProdCode.Name = "colProdCode"
        Me.colProdCode.Visible = False
        Me.colProdCode.Width = 79
        '
        'colProdName
        '
        Me.colProdName.HeaderText = "Product Name"
        Me.colProdName.Name = "colProdName"
        '
        'colStock
        '
        Me.colStock.HeaderText = "Stock"
        Me.colStock.Name = "colStock"
        Me.colStock.Visible = False
        Me.colStock.Width = 60
        '
        'colQuantity
        '
        Me.colQuantity.HeaderText = "Quantity"
        Me.colQuantity.Name = "colQuantity"
        Me.colQuantity.Width = 71
        '
        'colPrice
        '
        Me.colPrice.HeaderText = "Price"
        Me.colPrice.Name = "colPrice"
        Me.colPrice.Width = 56
        '
        'colSelected
        '
        Me.colSelected.HeaderText = "✓"
        Me.colSelected.Name = "colSelected"
        Me.colSelected.Width = 21
        '
        'frmPayment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Yellow
        Me.ClientSize = New System.Drawing.Size(719, 331)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.dgvCheckOut)
        Me.Controls.Add(Me.dgvShowProducts)
        Me.Controls.Add(Me.btnViewCollection)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtSearchProduct)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPayment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Payment"
        CType(Me.dgvShowProducts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCheckOut, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents txtSearchProduct As TextBox
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents txtCashReceived As TextBox
    Friend WithEvents btnPay As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblTeller As Label
    Friend WithEvents btnViewCollection As Button
    Friend WithEvents dgvShowProducts As DataGridView
    Friend WithEvents dgvCheckOut As DataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtChange As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents chkGCash As CheckBox
    Friend WithEvents txtGCash As TextBox
    Friend WithEvents colProdCode As DataGridViewTextBoxColumn
    Friend WithEvents colProdName As DataGridViewTextBoxColumn
    Friend WithEvents colStock As DataGridViewTextBoxColumn
    Friend WithEvents colQuantity As DataGridViewTextBoxColumn
    Friend WithEvents colPrice As DataGridViewTextBoxColumn
    Friend WithEvents colSelected As DataGridViewCheckBoxColumn
End Class
