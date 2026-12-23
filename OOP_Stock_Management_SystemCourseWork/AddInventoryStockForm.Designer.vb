<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddInventoryStockForm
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
        Me.AddWarehouseStockConfirmButton = New System.Windows.Forms.Button()
        Me.StockLocationBox = New System.Windows.Forms.TextBox()
        Me.ProdPriceBox = New System.Windows.Forms.TextBox()
        Me.QuantityBox = New System.Windows.Forms.TextBox()
        Me.ProdNameBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProdIDBox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(15, 179)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 13)
        Me.Label5.TabIndex = 40
        Me.Label5.Text = "Stock Location"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(23, 138)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 39
        Me.Label4.Text = "Product Price"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(48, 98)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 13)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Quantity"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 59)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Product Name"
        '
        'AddWarehouseStockConfirmButton
        '
        Me.AddWarehouseStockConfirmButton.Location = New System.Drawing.Point(65, 225)
        Me.AddWarehouseStockConfirmButton.Name = "AddWarehouseStockConfirmButton"
        Me.AddWarehouseStockConfirmButton.Size = New System.Drawing.Size(106, 38)
        Me.AddWarehouseStockConfirmButton.TabIndex = 36
        Me.AddWarehouseStockConfirmButton.Text = "Confirm"
        Me.AddWarehouseStockConfirmButton.UseVisualStyleBackColor = True
        '
        'StockLocationBox
        '
        Me.StockLocationBox.Location = New System.Drawing.Point(100, 176)
        Me.StockLocationBox.Name = "StockLocationBox"
        Me.StockLocationBox.Size = New System.Drawing.Size(116, 20)
        Me.StockLocationBox.TabIndex = 35
        '
        'ProdPriceBox
        '
        Me.ProdPriceBox.Location = New System.Drawing.Point(100, 135)
        Me.ProdPriceBox.Name = "ProdPriceBox"
        Me.ProdPriceBox.Size = New System.Drawing.Size(116, 20)
        Me.ProdPriceBox.TabIndex = 34
        '
        'QuantityBox
        '
        Me.QuantityBox.Location = New System.Drawing.Point(100, 95)
        Me.QuantityBox.Name = "QuantityBox"
        Me.QuantityBox.Size = New System.Drawing.Size(116, 20)
        Me.QuantityBox.TabIndex = 33
        '
        'ProdNameBox
        '
        Me.ProdNameBox.Location = New System.Drawing.Point(100, 56)
        Me.ProdNameBox.Name = "ProdNameBox"
        Me.ProdNameBox.Size = New System.Drawing.Size(116, 20)
        Me.ProdNameBox.TabIndex = 32
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(36, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 31
        Me.Label1.Text = "Product ID"
        '
        'ProdIDBox
        '
        Me.ProdIDBox.Location = New System.Drawing.Point(100, 21)
        Me.ProdIDBox.Name = "ProdIDBox"
        Me.ProdIDBox.Size = New System.Drawing.Size(116, 20)
        Me.ProdIDBox.TabIndex = 30
        '
        'AddWarehouseStockForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(235, 284)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.AddWarehouseStockConfirmButton)
        Me.Controls.Add(Me.StockLocationBox)
        Me.Controls.Add(Me.ProdPriceBox)
        Me.Controls.Add(Me.QuantityBox)
        Me.Controls.Add(Me.ProdNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ProdIDBox)
        Me.Name = "AddWarehouseStockForm"
        Me.Text = "AddWarehouseStockForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents AddWarehouseStockConfirmButton As System.Windows.Forms.Button
    Friend WithEvents StockLocationBox As System.Windows.Forms.TextBox
    Friend WithEvents ProdPriceBox As System.Windows.Forms.TextBox
    Friend WithEvents QuantityBox As System.Windows.Forms.TextBox
    Friend WithEvents ProdNameBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ProdIDBox As System.Windows.Forms.TextBox
End Class
