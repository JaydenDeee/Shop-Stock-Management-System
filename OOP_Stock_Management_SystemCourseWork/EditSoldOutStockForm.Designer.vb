<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditSoldOutStockForm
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
        Me.EditSupplierBox = New System.Windows.Forms.TextBox()
        Me.EditRestockAmountBox = New System.Windows.Forms.TextBox()
        Me.EditRestockCostBox = New System.Windows.Forms.TextBox()
        Me.EditProductNameBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EditProductIDBox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(53, 182)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 13)
        Me.Label5.TabIndex = 62
        Me.Label5.Text = "Supplier"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(14, 140)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(86, 13)
        Me.Label4.TabIndex = 61
        Me.Label4.Text = "Restock Amount"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(28, 100)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(71, 13)
        Me.Label3.TabIndex = 60
        Me.Label3.Text = "Restock Cost"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 59
        Me.Label2.Text = "Product Name"
        '
        'ConfirmNewSoldoutStockButton
        '
        Me.ConfirmNewSoldoutStockButton.Location = New System.Drawing.Point(70, 227)
        Me.ConfirmNewSoldoutStockButton.Name = "ConfirmNewSoldoutStockButton"
        Me.ConfirmNewSoldoutStockButton.Size = New System.Drawing.Size(106, 38)
        Me.ConfirmNewSoldoutStockButton.TabIndex = 58
        Me.ConfirmNewSoldoutStockButton.Text = "Confirm"
        Me.ConfirmNewSoldoutStockButton.UseVisualStyleBackColor = True
        '
        'EditSupplierBox
        '
        Me.EditSupplierBox.Location = New System.Drawing.Point(105, 178)
        Me.EditSupplierBox.Name = "EditSupplierBox"
        Me.EditSupplierBox.Size = New System.Drawing.Size(116, 20)
        Me.EditSupplierBox.TabIndex = 57
        '
        'EditRestockAmountBox
        '
        Me.EditRestockAmountBox.Location = New System.Drawing.Point(105, 138)
        Me.EditRestockAmountBox.Name = "EditRestockAmountBox"
        Me.EditRestockAmountBox.Size = New System.Drawing.Size(116, 20)
        Me.EditRestockAmountBox.TabIndex = 56
        '
        'EditRestockCostBox
        '
        Me.EditRestockCostBox.Location = New System.Drawing.Point(105, 97)
        Me.EditRestockCostBox.Name = "EditRestockCostBox"
        Me.EditRestockCostBox.Size = New System.Drawing.Size(116, 20)
        Me.EditRestockCostBox.TabIndex = 55
        '
        'EditProductNameBox
        '
        Me.EditProductNameBox.Location = New System.Drawing.Point(105, 58)
        Me.EditProductNameBox.Name = "EditProductNameBox"
        Me.EditProductNameBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProductNameBox.TabIndex = 54
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(41, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(58, 13)
        Me.Label1.TabIndex = 53
        Me.Label1.Text = "Product ID"
        '
        'EditProductIDBox
        '
        Me.EditProductIDBox.Location = New System.Drawing.Point(105, 23)
        Me.EditProductIDBox.Name = "EditProductIDBox"
        Me.EditProductIDBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProductIDBox.TabIndex = 52
        '
        'EditSoldOutStockForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(234, 289)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ConfirmNewSoldoutStockButton)
        Me.Controls.Add(Me.EditSupplierBox)
        Me.Controls.Add(Me.EditRestockAmountBox)
        Me.Controls.Add(Me.EditRestockCostBox)
        Me.Controls.Add(Me.EditProductNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.EditProductIDBox)
        Me.Name = "EditSoldOutStockForm"
        Me.Text = "EditSoldOutStockForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ConfirmNewSoldoutStockButton As System.Windows.Forms.Button
    Friend WithEvents EditSupplierBox As System.Windows.Forms.TextBox
    Friend WithEvents EditRestockAmountBox As System.Windows.Forms.TextBox
    Friend WithEvents EditRestockCostBox As System.Windows.Forms.TextBox
    Friend WithEvents EditProductNameBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EditProductIDBox As System.Windows.Forms.TextBox
End Class
