<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AllTablesForm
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
        Me.dgvShelfStock = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column21 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvOrderedStock = New System.Windows.Forms.DataGridView()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvInventoryStock = New System.Windows.Forms.DataGridView()
        Me.Column10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSoldOutStock = New System.Windows.Forms.DataGridView()
        Me.Column15 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column16 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column18 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column19 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column20 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ShelfStockSearchBar = New System.Windows.Forms.TextBox()
        Me.label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.OrdersSearchBar = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.InventorySearchBar = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.SoldOutSearchBar = New System.Windows.Forms.TextBox()
        CType(Me.dgvShelfStock, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvOrderedStock, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvInventoryStock, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvSoldOutStock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvShelfStock
        '
        Me.dgvShelfStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvShelfStock.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3, Me.Column4, Me.Column21})
        Me.dgvShelfStock.Location = New System.Drawing.Point(38, 120)
        Me.dgvShelfStock.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvShelfStock.Name = "dgvShelfStock"
        Me.dgvShelfStock.Size = New System.Drawing.Size(715, 251)
        Me.dgvShelfStock.TabIndex = 0
        '
        'Column1
        '
        Me.Column1.HeaderText = "Product ID"
        Me.Column1.Name = "Column1"
        '
        'Column2
        '
        Me.Column2.HeaderText = "Product Name"
        Me.Column2.Name = "Column2"
        '
        'Column3
        '
        Me.Column3.HeaderText = "Quantity"
        Me.Column3.Name = "Column3"
        '
        'Column4
        '
        Me.Column4.HeaderText = "Product Price"
        Me.Column4.Name = "Column4"
        '
        'Column21
        '
        Me.Column21.HeaderText = "Isle"
        Me.Column21.Name = "Column21"
        '
        'dgvOrderedStock
        '
        Me.dgvOrderedStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvOrderedStock.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column5, Me.Column6, Me.Column7, Me.Column8, Me.Column9})
        Me.dgvOrderedStock.Location = New System.Drawing.Point(799, 120)
        Me.dgvOrderedStock.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvOrderedStock.Name = "dgvOrderedStock"
        Me.dgvOrderedStock.Size = New System.Drawing.Size(715, 251)
        Me.dgvOrderedStock.TabIndex = 1
        '
        'Column5
        '
        Me.Column5.HeaderText = "Order ID"
        Me.Column5.Name = "Column5"
        '
        'Column6
        '
        Me.Column6.HeaderText = "Product Name"
        Me.Column6.Name = "Column6"
        '
        'Column7
        '
        Me.Column7.HeaderText = "Quantity"
        Me.Column7.Name = "Column7"
        '
        'Column8
        '
        Me.Column8.HeaderText = "Order Cost"
        Me.Column8.Name = "Column8"
        '
        'Column9
        '
        Me.Column9.HeaderText = "Arrival Date"
        Me.Column9.Name = "Column9"
        '
        'dgvInventoryStock
        '
        Me.dgvInventoryStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvInventoryStock.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column10, Me.Column11, Me.Column12, Me.Column13, Me.Column14})
        Me.dgvInventoryStock.Location = New System.Drawing.Point(38, 522)
        Me.dgvInventoryStock.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvInventoryStock.Name = "dgvInventoryStock"
        Me.dgvInventoryStock.Size = New System.Drawing.Size(715, 304)
        Me.dgvInventoryStock.TabIndex = 2
        '
        'Column10
        '
        Me.Column10.HeaderText = "Product ID"
        Me.Column10.Name = "Column10"
        '
        'Column11
        '
        Me.Column11.HeaderText = "Product Name"
        Me.Column11.Name = "Column11"
        '
        'Column12
        '
        Me.Column12.HeaderText = "Quantity"
        Me.Column12.Name = "Column12"
        '
        'Column13
        '
        Me.Column13.HeaderText = "Product Price"
        Me.Column13.Name = "Column13"
        '
        'Column14
        '
        Me.Column14.HeaderText = "Stock Location"
        Me.Column14.Name = "Column14"
        '
        'dgvSoldOutStock
        '
        Me.dgvSoldOutStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSoldOutStock.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column15, Me.Column16, Me.Column18, Me.Column19, Me.Column20})
        Me.dgvSoldOutStock.Location = New System.Drawing.Point(799, 522)
        Me.dgvSoldOutStock.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvSoldOutStock.Name = "dgvSoldOutStock"
        Me.dgvSoldOutStock.Size = New System.Drawing.Size(715, 304)
        Me.dgvSoldOutStock.TabIndex = 3
        '
        'Column15
        '
        Me.Column15.HeaderText = "Product ID"
        Me.Column15.Name = "Column15"
        '
        'Column16
        '
        Me.Column16.HeaderText = "Product Name"
        Me.Column16.Name = "Column16"
        '
        'Column18
        '
        Me.Column18.HeaderText = "Restock Cost"
        Me.Column18.Name = "Column18"
        '
        'Column19
        '
        Me.Column19.HeaderText = "Restock Amount"
        Me.Column19.Name = "Column19"
        '
        'Column20
        '
        Me.Column20.HeaderText = "Supplier"
        Me.Column20.Name = "Column20"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(288, 18)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(189, 39)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Shelf Stock"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(1010, 18)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(235, 39)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "Ordered Stock"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(246, 413)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(251, 39)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Inventory Stock"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(1010, 415)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(243, 39)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Sold Out Stock"
        '
        'ShelfStockSearchBar
        '
        Me.ShelfStockSearchBar.Location = New System.Drawing.Point(583, 91)
        Me.ShelfStockSearchBar.Name = "ShelfStockSearchBar"
        Me.ShelfStockSearchBar.Size = New System.Drawing.Size(170, 22)
        Me.ShelfStockSearchBar.TabIndex = 8
        '
        'label5
        '
        Me.label5.AutoSize = True
        Me.label5.Location = New System.Drawing.Point(437, 94)
        Me.label5.Name = "label5"
        Me.label5.Size = New System.Drawing.Size(142, 17)
        Me.label5.TabIndex = 9
        Me.label5.Text = "Search Shelf Product"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(1168, 92)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(170, 17)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Search Ordered Products"
        '
        'OrdersSearchBar
        '
        Me.OrdersSearchBar.Location = New System.Drawing.Point(1344, 89)
        Me.OrdersSearchBar.Name = "OrdersSearchBar"
        Me.OrdersSearchBar.Size = New System.Drawing.Size(170, 22)
        Me.OrdersSearchBar.TabIndex = 10
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(404, 496)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(175, 17)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Search Inventory Products"
        '
        'InventorySearchBar
        '
        Me.InventorySearchBar.Location = New System.Drawing.Point(583, 493)
        Me.InventorySearchBar.Name = "InventorySearchBar"
        Me.InventorySearchBar.Size = New System.Drawing.Size(170, 22)
        Me.InventorySearchBar.TabIndex = 12
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(1168, 499)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(172, 17)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Search Sold Out Products"
        '
        'SoldOutSearchBar
        '
        Me.SoldOutSearchBar.Location = New System.Drawing.Point(1344, 496)
        Me.SoldOutSearchBar.Name = "SoldOutSearchBar"
        Me.SoldOutSearchBar.Size = New System.Drawing.Size(170, 22)
        Me.SoldOutSearchBar.TabIndex = 14
        '
        'AllTablesForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1738, 849)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.SoldOutSearchBar)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.InventorySearchBar)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.OrdersSearchBar)
        Me.Controls.Add(Me.label5)
        Me.Controls.Add(Me.ShelfStockSearchBar)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvSoldOutStock)
        Me.Controls.Add(Me.dgvInventoryStock)
        Me.Controls.Add(Me.dgvOrderedStock)
        Me.Controls.Add(Me.dgvShelfStock)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "AllTablesForm"
        Me.Text = "AllTablesForm"
        CType(Me.dgvShelfStock, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvOrderedStock, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvInventoryStock, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvSoldOutStock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvShelfStock As System.Windows.Forms.DataGridView
    Friend WithEvents dgvOrderedStock As System.Windows.Forms.DataGridView
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column6 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column7 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column8 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column9 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvInventoryStock As System.Windows.Forms.DataGridView
    Friend WithEvents Column10 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column11 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column12 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column13 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column14 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSoldOutStock As System.Windows.Forms.DataGridView
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column2 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column3 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column4 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column21 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column15 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column16 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column18 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column19 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column20 As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ShelfStockSearchBar As System.Windows.Forms.TextBox
    Friend WithEvents label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents OrdersSearchBar As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents InventorySearchBar As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents SoldOutSearchBar As System.Windows.Forms.TextBox
End Class
