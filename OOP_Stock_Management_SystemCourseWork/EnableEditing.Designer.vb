<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EnableEditing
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PasswordBox = New System.Windows.Forms.TextBox()
        Me.PasswordConfirmButton = New System.Windows.Forms.Button()
        Me.EmployeeIDBox = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(37, 76)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Password"
        '
        'PasswordBox
        '
        Me.PasswordBox.Location = New System.Drawing.Point(152, 78)
        Me.PasswordBox.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PasswordBox.Name = "PasswordBox"
        Me.PasswordBox.Size = New System.Drawing.Size(208, 22)
        Me.PasswordBox.TabIndex = 1
        '
        'PasswordConfirmButton
        '
        Me.PasswordConfirmButton.Location = New System.Drawing.Point(171, 124)
        Me.PasswordConfirmButton.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.PasswordConfirmButton.Name = "PasswordConfirmButton"
        Me.PasswordConfirmButton.Size = New System.Drawing.Size(100, 28)
        Me.PasswordConfirmButton.TabIndex = 2
        Me.PasswordConfirmButton.Text = "Confirm"
        Me.PasswordConfirmButton.UseVisualStyleBackColor = True
        '
        'EmployeeIDBox
        '
        Me.EmployeeIDBox.Location = New System.Drawing.Point(152, 36)
        Me.EmployeeIDBox.Margin = New System.Windows.Forms.Padding(4)
        Me.EmployeeIDBox.Name = "EmployeeIDBox"
        Me.EmployeeIDBox.Size = New System.Drawing.Size(208, 22)
        Me.EmployeeIDBox.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(23, 33)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(123, 25)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Employee ID"
        '
        'EnableEditing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(431, 175)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.EmployeeIDBox)
        Me.Controls.Add(Me.PasswordConfirmButton)
        Me.Controls.Add(Me.PasswordBox)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "EnableEditing"
        Me.Text = "EnableEditing"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PasswordBox As System.Windows.Forms.TextBox
    Friend WithEvents PasswordConfirmButton As System.Windows.Forms.Button
    Friend WithEvents EmployeeIDBox As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
