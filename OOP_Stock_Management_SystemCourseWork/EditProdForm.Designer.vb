<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditProdForm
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
        Me.ShelfStockConfirmButton = New System.Windows.Forms.Button()
        Me.EditShopIsleBox = New System.Windows.Forms.TextBox()
        Me.EditProdPriceBox = New System.Windows.Forms.TextBox()
        Me.EditProdQuantityBox = New System.Windows.Forms.TextBox()
        Me.EditProdNameBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EditProdIDBox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(23, 181)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(71, 13)
        Me.Label5.TabIndex = 40
        Me.Label5.Text = "Shopping Isle"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(23, 140)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 39
        Me.Label4.Text = "Product Price"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(48, 100)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(46, 13)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Quantity"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(19, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Product Name"
        '
        'ShelfStockConfirmButton
        '
        Me.ShelfStockConfirmButton.Location = New System.Drawing.Point(65, 227)
        Me.ShelfStockConfirmButton.Name = "ShelfStockConfirmButton"
        Me.ShelfStockConfirmButton.Size = New System.Drawing.Size(106, 38)
        Me.ShelfStockConfirmButton.TabIndex = 36
        Me.ShelfStockConfirmButton.Text = "Confirm"
        Me.ShelfStockConfirmButton.UseVisualStyleBackColor = True
        '
        'EditShopIsleBox
        '
        Me.EditShopIsleBox.Location = New System.Drawing.Point(100, 178)
        Me.EditShopIsleBox.Name = "EditShopIsleBox"
        Me.EditShopIsleBox.Size = New System.Drawing.Size(116, 20)
        Me.EditShopIsleBox.TabIndex = 35
        '
        'EditProdPriceBox
        '
        Me.EditProdPriceBox.Location = New System.Drawing.Point(100, 137)
        Me.EditProdPriceBox.Name = "EditProdPriceBox"
        Me.EditProdPriceBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdPriceBox.TabIndex = 34
        '
        'EditProdQuantityBox
        '
        Me.EditProdQuantityBox.Location = New System.Drawing.Point(100, 97)
        Me.EditProdQuantityBox.Name = "EditProdQuantityBox"
        Me.EditProdQuantityBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdQuantityBox.TabIndex = 33
        '
        'EditProdNameBox
        '
        Me.EditProdNameBox.Location = New System.Drawing.Point(100, 58)
        Me.EditProdNameBox.Name = "EditProdNameBox"
        Me.EditProdNameBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdNameBox.TabIndex = 32
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(36, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 31
        Me.Label1.Text = "Product ID"
        '
        'EditProdIDBox
        '
        Me.EditProdIDBox.Location = New System.Drawing.Point(100, 23)
        Me.EditProdIDBox.Name = "EditProdIDBox"
        Me.EditProdIDBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdIDBox.TabIndex = 30
        '
        'EditProdForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(234, 289)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ShelfStockConfirmButton)
        Me.Controls.Add(Me.EditShopIsleBox)
        Me.Controls.Add(Me.EditProdPriceBox)
        Me.Controls.Add(Me.EditProdQuantityBox)
        Me.Controls.Add(Me.EditProdNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.EditProdIDBox)
        Me.Name = "EditProdForm"
        Me.Text = "EditProdForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ShelfStockConfirmButton As System.Windows.Forms.Button
    Friend WithEvents EditShopIsleBox As System.Windows.Forms.TextBox
    Friend WithEvents EditProdPriceBox As System.Windows.Forms.TextBox
    Friend WithEvents EditProdQuantityBox As System.Windows.Forms.TextBox
    Friend WithEvents EditProdNameBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EditProdIDBox As System.Windows.Forms.TextBox
End Class
