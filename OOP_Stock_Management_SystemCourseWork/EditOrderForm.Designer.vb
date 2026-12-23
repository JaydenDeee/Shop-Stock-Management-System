<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditOrderForm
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
        Me.OrderedStockConfirmButton = New System.Windows.Forms.Button()
        Me.EditArrivalDateBox = New System.Windows.Forms.TextBox()
        Me.EditOrderCostBox = New System.Windows.Forms.TextBox()
        Me.EditOrderQuantityBox = New System.Windows.Forms.TextBox()
        Me.EditProdNameBox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.EditOrderIDBox = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(33, 181)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(62, 13)
        Me.Label5.TabIndex = 51
        Me.Label5.Text = "Arrvial Date"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(38, 140)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 13)
        Me.Label4.TabIndex = 50
        Me.Label4.Text = "Order Cost"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(20, 100)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 13)
        Me.Label3.TabIndex = 49
        Me.Label3.Text = "Order Quantity"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(20, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(75, 13)
        Me.Label2.TabIndex = 48
        Me.Label2.Text = "Product Name"
        '
        'OrderedStockConfirmButton
        '
        Me.OrderedStockConfirmButton.Location = New System.Drawing.Point(66, 227)
        Me.OrderedStockConfirmButton.Name = "OrderedStockConfirmButton"
        Me.OrderedStockConfirmButton.Size = New System.Drawing.Size(106, 38)
        Me.OrderedStockConfirmButton.TabIndex = 47
        Me.OrderedStockConfirmButton.Text = "Confirm"
        Me.OrderedStockConfirmButton.UseVisualStyleBackColor = True
        '
        'EditArrivalDateBox
        '
        Me.EditArrivalDateBox.Location = New System.Drawing.Point(101, 178)
        Me.EditArrivalDateBox.Name = "EditArrivalDateBox"
        Me.EditArrivalDateBox.Size = New System.Drawing.Size(116, 20)
        Me.EditArrivalDateBox.TabIndex = 46
        '
        'EditOrderCostBox
        '
        Me.EditOrderCostBox.Location = New System.Drawing.Point(101, 137)
        Me.EditOrderCostBox.Name = "EditOrderCostBox"
        Me.EditOrderCostBox.Size = New System.Drawing.Size(116, 20)
        Me.EditOrderCostBox.TabIndex = 45
        '
        'EditOrderQuantityBox
        '
        Me.EditOrderQuantityBox.Location = New System.Drawing.Point(101, 97)
        Me.EditOrderQuantityBox.Name = "EditOrderQuantityBox"
        Me.EditOrderQuantityBox.Size = New System.Drawing.Size(116, 20)
        Me.EditOrderQuantityBox.TabIndex = 44
        '
        'EditProdNameBox
        '
        Me.EditProdNameBox.Location = New System.Drawing.Point(101, 58)
        Me.EditProdNameBox.Name = "EditProdNameBox"
        Me.EditProdNameBox.Size = New System.Drawing.Size(116, 20)
        Me.EditProdNameBox.TabIndex = 43
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(48, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Order ID"
        '
        'EditOrderIDBox
        '
        Me.EditOrderIDBox.Location = New System.Drawing.Point(101, 23)
        Me.EditOrderIDBox.Name = "EditOrderIDBox"
        Me.EditOrderIDBox.Size = New System.Drawing.Size(116, 20)
        Me.EditOrderIDBox.TabIndex = 41
        '
        'EditOrderForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(234, 289)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.OrderedStockConfirmButton)
        Me.Controls.Add(Me.EditArrivalDateBox)
        Me.Controls.Add(Me.EditOrderCostBox)
        Me.Controls.Add(Me.EditOrderQuantityBox)
        Me.Controls.Add(Me.EditProdNameBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.EditOrderIDBox)
        Me.Name = "EditOrderForm"
        Me.Text = "EditOrderForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents OrderedStockConfirmButton As System.Windows.Forms.Button
    Friend WithEvents EditArrivalDateBox As System.Windows.Forms.TextBox
    Friend WithEvents EditOrderCostBox As System.Windows.Forms.TextBox
    Friend WithEvents EditOrderQuantityBox As System.Windows.Forms.TextBox
    Friend WithEvents EditProdNameBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EditOrderIDBox As System.Windows.Forms.TextBox
End Class
