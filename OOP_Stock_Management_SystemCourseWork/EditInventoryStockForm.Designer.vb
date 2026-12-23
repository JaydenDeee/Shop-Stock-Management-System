<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditInventoryStockForm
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
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.EditWarehouseStockConfirmButton = New System.Windows.Forms.Button()
        Me.EditStockLocationBox = New System.Windows.Forms.TextBox()
        Me.EditProdPriceBox = New System.Windows.Forms.TextBox()
        Me.EditQuantityBox = New System.Windows.Forms.TextBox()
        Me.EditProdNameBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EditProdIDBox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(17, 181)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 13)
        Me.Label5.TabIndex = 51
        Me.Label5.Text = "Stock Location"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(25, 140)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 50
        Me.Label4.Text = "Product Price"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(50, 100)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 13)
        Me.Label3.TabIndex = 49
        Me.Label3.Text = "Quantity"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(21, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 48
        Me.Label2.Text = "Product Name"
        '
        'EditWarehouseStockConfirmButton
        '
        Me.EditWarehouseStockConfirmButton.Location = New System.Drawing.Point(67, 227)
        Me.EditWarehouseStockConfirmButton.Name = "EditWarehouseStockConfirmButton"
        Me.EditWarehouseStockConfirmButton.Size = New System.Drawing.Size(106, 38)
        Me.EditWarehouseStockConfirmButton.TabIndex = 47
        Me.EditWarehouseStockConfirmButton.Text = "Confirm"
        Me.EditWarehouseStockConfirmButton.UseVisualStyleBackColor = True
        '
        'EditStockLocationBox
        '
        Me.EditStockLocationBox.Location = New System.Drawing.Point(102, 178)
        Me.EditStockLocationBox.Name = "EditStockLocationBox"
        Me.EditStockLocationBox.Size = New System.Drawing.Size(116, 20)
        Me.EditStockLocationBox.TabIndex = 46
        '
        'EditProdPriceBox
        '
        Me.EditProdPriceBox.Location = New System.Drawing.Point(102, 137)
        Me.EditProdPriceBox.Name = "EditProdPriceBox"
        Me.EditProdPriceBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdPriceBox.TabIndex = 45
        '
        'EditQuantityBox
        '
        Me.EditQuantityBox.Location = New System.Drawing.Point(102, 97)
        Me.EditQuantityBox.Name = "EditQuantityBox"
        Me.EditQuantityBox.Size = New System.Drawing.Size(116, 20)
        Me.EditQuantityBox.TabIndex = 44
        '
        'EditProdNameBox
        '
        Me.EditProdNameBox.Location = New System.Drawing.Point(102, 58)
        Me.EditProdNameBox.Name = "EditProdNameBox"
        Me.EditProdNameBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdNameBox.TabIndex = 43
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(38, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Product ID"
        '
        'EditProdIDBox
        '
        Me.EditProdIDBox.Location = New System.Drawing.Point(102, 23)
        Me.EditProdIDBox.Name = "EditProdIDBox"
        Me.EditProdIDBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdIDBox.TabIndex = 41
        '
        'EditWarehouseStockForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(234, 289)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.EditWarehouseStockConfirmButton)
        Me.Controls.Add(Me.EditStockLocationBox)
        Me.Controls.Add(Me.EditProdPriceBox)
        Me.Controls.Add(Me.EditQuantityBox)
        Me.Controls.Add(Me.EditProdNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.EditProdIDBox)
        Me.Name = "EditWarehouseStockForm"
        Me.Text = "EditWarehouseStockForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents EditWarehouseStockConfirmButton As System.Windows.Forms.Button
    Friend WithEvents EditStockLocationBox As System.Windows.Forms.TextBox
    Friend WithEvents EditProdPriceBox As System.Windows.Forms.TextBox
    Friend WithEvents EditQuantityBox As System.Windows.Forms.TextBox
    Friend WithEvents EditProdNameBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EditProdIDBox As System.Windows.Forms.TextBox
End Class
