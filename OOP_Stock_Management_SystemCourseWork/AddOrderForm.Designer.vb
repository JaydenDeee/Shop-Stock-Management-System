<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AddOrderForm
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
        Me.AddOrderConfirmButton = New System.Windows.Forms.Button()
        Me.ArrivalDateBox = New System.Windows.Forms.TextBox()
        Me.OrderCostBox = New System.Windows.Forms.TextBox()
        Me.QuantOrderedBox = New System.Windows.Forms.TextBox()
        Me.ProductNameBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.OrderIDBox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(27, 180)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(62, 13)
        Me.Label5.TabIndex = 40
        Me.Label5.Text = "Arrival Date"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(32, 142)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 13)
        Me.Label4.TabIndex = 39
        Me.Label4.Text = "Order Cost"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(15, 102)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 13)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Order Quantity"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(15, 63)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Product Name"
        '
        'AddOrderConfirmButton
        '
        Me.AddOrderConfirmButton.Location = New System.Drawing.Point(61, 229)
        Me.AddOrderConfirmButton.Name = "AddOrderConfirmButton"
        Me.AddOrderConfirmButton.Size = New System.Drawing.Size(106, 38)
        Me.AddOrderConfirmButton.TabIndex = 36
        Me.AddOrderConfirmButton.Text = "Confirm"
        Me.AddOrderConfirmButton.UseVisualStyleBackColor = True
        '
        'ArrivalDateBox
        '
        Me.ArrivalDateBox.Location = New System.Drawing.Point(96, 180)
        Me.ArrivalDateBox.Name = "ArrivalDateBox"
        Me.ArrivalDateBox.Size = New System.Drawing.Size(116, 20)
        Me.ArrivalDateBox.TabIndex = 35
        '
        'OrderCostBox
        '
        Me.OrderCostBox.Location = New System.Drawing.Point(96, 139)
        Me.OrderCostBox.Name = "OrderCostBox"
        Me.OrderCostBox.Size = New System.Drawing.Size(116, 20)
        Me.OrderCostBox.TabIndex = 34
        '
        'QuantOrderedBox
        '
        Me.QuantOrderedBox.Location = New System.Drawing.Point(96, 99)
        Me.QuantOrderedBox.Name = "QuantOrderedBox"
        Me.QuantOrderedBox.Size = New System.Drawing.Size(116, 20)
        Me.QuantOrderedBox.TabIndex = 33
        '
        'ProductNameBox
        '
        Me.ProductNameBox.Location = New System.Drawing.Point(96, 60)
        Me.ProductNameBox.Name = "ProductNameBox"
        Me.ProductNameBox.Size = New System.Drawing.Size(116, 20)
        Me.ProductNameBox.TabIndex = 32
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(40, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 31
        Me.Label1.Text = "Order ID"
        '
        'OrderIDBox
        '
        Me.OrderIDBox.Location = New System.Drawing.Point(96, 25)
        Me.OrderIDBox.Name = "OrderIDBox"
        Me.OrderIDBox.Size = New System.Drawing.Size(116, 20)
        Me.OrderIDBox.TabIndex = 30
        '
        'AddOrderForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(233, 287)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.AddOrderConfirmButton)
        Me.Controls.Add(Me.ArrivalDateBox)
        Me.Controls.Add(Me.OrderCostBox)
        Me.Controls.Add(Me.QuantOrderedBox)
        Me.Controls.Add(Me.ProductNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.OrderIDBox)
        Me.Name = "AddOrderForm"
        Me.Text = "AddOrderForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents AddOrderConfirmButton As System.Windows.Forms.Button
    Friend WithEvents ArrivalDateBox As System.Windows.Forms.TextBox
    Friend WithEvents OrderCostBox As System.Windows.Forms.TextBox
    Friend WithEvents QuantOrderedBox As System.Windows.Forms.TextBox
    Friend WithEvents ProductNameBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents OrderIDBox As System.Windows.Forms.TextBox
End Class
