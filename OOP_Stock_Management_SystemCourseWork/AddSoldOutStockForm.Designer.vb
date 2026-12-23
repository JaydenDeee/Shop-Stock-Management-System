<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddSoldOutStockForm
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
        Me.ConfirmNewSoldoutStockButton = New System.Windows.Forms.Button()
        Me.SupplierBox = New System.Windows.Forms.TextBox()
        Me.RestockAmount = New System.Windows.Forms.TextBox()
        Me.RestockCostBox = New System.Windows.Forms.TextBox()
        Me.ProductNameBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProductIDBox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(44, 185)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 13)
        Me.Label5.TabIndex = 51
        Me.Label5.Text = "Supplier"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(5, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(86, 13)
        Me.Label4.TabIndex = 50
        Me.Label4.Text = "Restock Amount"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 103)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 49
        Me.Label3.Text = "Restock Cost"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 66)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 48
        Me.Label2.Text = "Product Name"
        '
        'ConfirmNewSoldoutStockButton
        '
        Me.ConfirmNewSoldoutStockButton.Location = New System.Drawing.Point(61, 230)
        Me.ConfirmNewSoldoutStockButton.Name = "ConfirmNewSoldoutStockButton"
        Me.ConfirmNewSoldoutStockButton.Size = New System.Drawing.Size(106, 38)
        Me.ConfirmNewSoldoutStockButton.TabIndex = 47
        Me.ConfirmNewSoldoutStockButton.Text = "Confirm"
        Me.ConfirmNewSoldoutStockButton.UseVisualStyleBackColor = True
        '
        'SupplierBox
        '
        Me.SupplierBox.Location = New System.Drawing.Point(96, 181)
        Me.SupplierBox.Name = "SupplierBox"
        Me.SupplierBox.Size = New System.Drawing.Size(116, 20)
        Me.SupplierBox.TabIndex = 46
        '
        'RestockAmount
        '
        Me.RestockAmount.Location = New System.Drawing.Point(96, 141)
        Me.RestockAmount.Name = "RestockAmount"
        Me.RestockAmount.Size = New System.Drawing.Size(116, 20)
        Me.RestockAmount.TabIndex = 45
        '
        'RestockCostBox
        '
        Me.RestockCostBox.Location = New System.Drawing.Point(96, 100)
        Me.RestockCostBox.Name = "RestockCostBox"
        Me.RestockCostBox.Size = New System.Drawing.Size(116, 20)
        Me.RestockCostBox.TabIndex = 44
        '
        'ProductNameBox
        '
        Me.ProductNameBox.Location = New System.Drawing.Point(96, 61)
        Me.ProductNameBox.Name = "ProductNameBox"
        Me.ProductNameBox.Size = New System.Drawing.Size(116, 20)
        Me.ProductNameBox.TabIndex = 43
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(32, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Product ID"
        '
        'ProductIDBox
        '
        Me.ProductIDBox.Location = New System.Drawing.Point(96, 26)
        Me.ProductIDBox.Name = "ProductIDBox"
        Me.ProductIDBox.Size = New System.Drawing.Size(116, 20)
        Me.ProductIDBox.TabIndex = 41
        '
        'AddSoldOutStockForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(234, 287)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ConfirmNewSoldoutStockButton)
        Me.Controls.Add(Me.SupplierBox)
        Me.Controls.Add(Me.RestockAmount)
        Me.Controls.Add(Me.RestockCostBox)
        Me.Controls.Add(Me.ProductNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ProductIDBox)
        Me.Name = "AddSoldOutStockForm"
        Me.Text = "AddSoldOutStockForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ConfirmNewSoldoutStockButton As System.Windows.Forms.Button
    Friend WithEvents SupplierBox As System.Windows.Forms.TextBox
    Friend WithEvents RestockAmount As System.Windows.Forms.TextBox
    Friend WithEvents RestockCostBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductNameBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ProductIDBox As System.Windows.Forms.TextBox
End Class
