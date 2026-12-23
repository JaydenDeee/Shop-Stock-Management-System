<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddProdForm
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
        Me.ProdIDBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProdNameBox = New System.Windows.Forms.TextBox()
        Me.ProdQuantityBox = New System.Windows.Forms.TextBox()
        Me.ProdPriceBox = New System.Windows.Forms.TextBox()
        Me.ShopIsleBox = New System.Windows.Forms.TextBox()
        Me.ShelfStockConfirmButton = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ProdIDBox
        '
        Me.ProdIDBox.Location = New System.Drawing.Point(105, 25)
        Me.ProdIDBox.Name = "ProdIDBox"
        Me.ProdIDBox.Size = New System.Drawing.Size(116, 20)
        Me.ProdIDBox.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(41, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 20
        Me.Label1.Text = "Product ID"
        '
        'ProdNameBox
        '
        Me.ProdNameBox.Location = New System.Drawing.Point(105, 60)
        Me.ProdNameBox.Name = "ProdNameBox"
        Me.ProdNameBox.Size = New System.Drawing.Size(116, 20)
        Me.ProdNameBox.TabIndex = 21
        '
        'ProdQuantityBox
        '
        Me.ProdQuantityBox.Location = New System.Drawing.Point(105, 99)
        Me.ProdQuantityBox.Name = "ProdQuantityBox"
        Me.ProdQuantityBox.Size = New System.Drawing.Size(116, 20)
        Me.ProdQuantityBox.TabIndex = 22
        '
        'ProdPriceBox
        '
        Me.ProdPriceBox.Location = New System.Drawing.Point(105, 139)
        Me.ProdPriceBox.Name = "ProdPriceBox"
        Me.ProdPriceBox.Size = New System.Drawing.Size(116, 20)
        Me.ProdPriceBox.TabIndex = 23
        '
        'ShopIsleBox
        '
        Me.ShopIsleBox.Location = New System.Drawing.Point(105, 180)
        Me.ShopIsleBox.Name = "ShopIsleBox"
        Me.ShopIsleBox.Size = New System.Drawing.Size(116, 20)
        Me.ShopIsleBox.TabIndex = 24
        '
        'ShelfStockConfirmButton
        '
        Me.ShelfStockConfirmButton.Location = New System.Drawing.Point(70, 229)
        Me.ShelfStockConfirmButton.Name = "ShelfStockConfirmButton"
        Me.ShelfStockConfirmButton.Size = New System.Drawing.Size(106, 38)
        Me.ShelfStockConfirmButton.TabIndex = 25
        Me.ShelfStockConfirmButton.Text = "Confirm"
        Me.ShelfStockConfirmButton.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = "Product Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(53, 102)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 13)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "Quantity"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(28, 142)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "Product Price"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(28, 183)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(71, 13)
        Me.Label5.TabIndex = 29
        Me.Label5.Text = "Shopping Isle"
        '
        'AddProdForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(235, 283)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ShelfStockConfirmButton)
        Me.Controls.Add(Me.ShopIsleBox)
        Me.Controls.Add(Me.ProdPriceBox)
        Me.Controls.Add(Me.ProdQuantityBox)
        Me.Controls.Add(Me.ProdNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ProdIDBox)
        Me.Name = "AddProdForm"
        Me.Text = "AddProdForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ProdIDBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ProdNameBox As System.Windows.Forms.TextBox
    Friend WithEvents ProdQuantityBox As System.Windows.Forms.TextBox
    Friend WithEvents ProdPriceBox As System.Windows.Forms.TextBox
    Friend WithEvents ShopIsleBox As System.Windows.Forms.TextBox
    Friend WithEvents ShelfStockConfirmButton As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
End Class
