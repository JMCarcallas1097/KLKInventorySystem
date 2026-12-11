<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmViewCollection
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvCollection = New System.Windows.Forms.DataGridView()
        Me.dtpCollectionDate = New System.Windows.Forms.DateTimePicker()
        Me.btnViewCollection = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.btnVoid = New System.Windows.Forms.Button()
        Me.btnExcel = New System.Windows.Forms.Button()
        CType(Me.dgvCollection, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvCollection
        '
        Me.dgvCollection.AllowUserToAddRows = False
        Me.dgvCollection.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Lucida Sans", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCollection.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvCollection.Location = New System.Drawing.Point(12, 69)
        Me.dgvCollection.Name = "dgvCollection"
        Me.dgvCollection.ReadOnly = True
        Me.dgvCollection.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCollection.Size = New System.Drawing.Size(500, 264)
        Me.dgvCollection.TabIndex = 0
        '
        'dtpCollectionDate
        '
        Me.dtpCollectionDate.Location = New System.Drawing.Point(12, 43)
        Me.dtpCollectionDate.Name = "dtpCollectionDate"
        Me.dtpCollectionDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpCollectionDate.TabIndex = 1
        '
        'btnViewCollection
        '
        Me.btnViewCollection.Location = New System.Drawing.Point(218, 43)
        Me.btnViewCollection.Name = "btnViewCollection"
        Me.btnViewCollection.Size = New System.Drawing.Size(96, 23)
        Me.btnViewCollection.TabIndex = 2
        Me.btnViewCollection.Text = "View Collection"
        Me.btnViewCollection.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(11, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 20)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Collection Date"
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmount.Location = New System.Drawing.Point(351, 336)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(15, 20)
        Me.lblAmount.TabIndex = 5
        Me.lblAmount.Text = "-"
        '
        'btnVoid
        '
        Me.btnVoid.Location = New System.Drawing.Point(314, 43)
        Me.btnVoid.Name = "btnVoid"
        Me.btnVoid.Size = New System.Drawing.Size(84, 24)
        Me.btnVoid.TabIndex = 6
        Me.btnVoid.Text = "Void/Refund"
        Me.btnVoid.UseVisualStyleBackColor = True
        '
        'btnExcel
        '
        Me.btnExcel.Location = New System.Drawing.Point(414, 43)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(98, 24)
        Me.btnExcel.TabIndex = 7
        Me.btnExcel.Text = "Export to Excel"
        Me.btnExcel.UseVisualStyleBackColor = True
        '
        'frmViewCollection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(528, 392)
        Me.Controls.Add(Me.btnExcel)
        Me.Controls.Add(Me.btnVoid)
        Me.Controls.Add(Me.lblAmount)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnViewCollection)
        Me.Controls.Add(Me.dtpCollectionDate)
        Me.Controls.Add(Me.dgvCollection)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmViewCollection"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "View Collection"
        CType(Me.dgvCollection, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvCollection As DataGridView
    Friend WithEvents dtpCollectionDate As DateTimePicker
    Friend WithEvents btnViewCollection As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblAmount As Label
    Friend WithEvents btnVoid As Button
    Friend WithEvents btnExcel As Button
End Class
