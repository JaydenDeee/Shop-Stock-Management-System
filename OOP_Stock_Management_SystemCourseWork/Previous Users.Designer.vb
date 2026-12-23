<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Previous_Users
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
        Me.dgvPreviousUsers = New System.Windows.Forms.DataGridView()
        CType(Me.dgvPreviousUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvPreviousUsers
        '
        Me.dgvPreviousUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPreviousUsers.Location = New System.Drawing.Point(2, -2)
        Me.dgvPreviousUsers.Name = "dgvPreviousUsers"
        Me.dgvPreviousUsers.RowTemplate.Height = 24
        Me.dgvPreviousUsers.Size = New System.Drawing.Size(456, 727)
        Me.dgvPreviousUsers.TabIndex = 0
        '
        'Previous_Users
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(491, 725)
        Me.Controls.Add(Me.dgvPreviousUsers)
        Me.Name = "Previous_Users"
        Me.Text = "Previous_Users"
        CType(Me.dgvPreviousUsers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dgvPreviousUsers As System.Windows.Forms.DataGridView
End Class
