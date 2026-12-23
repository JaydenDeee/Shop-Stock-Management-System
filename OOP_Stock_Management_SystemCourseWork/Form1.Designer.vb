<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim ChartArea3 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend3 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series3 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CurrentStockButton = New System.Windows.Forms.Button()
        Me.OrderedStockButton = New System.Windows.Forms.Button()
        Me.WarehouseStockButton = New System.Windows.Forms.Button()
        Me.SoldOutStockButton = New System.Windows.Forms.Button()
        Me.ShowAllButton = New System.Windows.Forms.Button()
        Me.TableDisplayPanel = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.OrderByCombo = New System.Windows.Forms.ComboBox()
        Me.DescendingOrderButton = New System.Windows.Forms.Button()
        Me.PriceChartButton = New System.Windows.Forms.Button()
        Me.AscedingOrderButton = New System.Windows.Forms.Button()
        Me.QuantityChartButton = New System.Windows.Forms.Button()
        Me.SaveButton = New System.Windows.Forms.Button()
        Me.DeleteProdCombo = New System.Windows.Forms.ComboBox()
        Me.DeleteProdButton = New System.Windows.Forms.Button()
        Me.EditProductButton = New System.Windows.Forms.Button()
        Me.AddProductButton = New System.Windows.Forms.Button()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.dgvCurrentStock = New System.Windows.Forms.DataGridView()
        Me.SaveAllButton = New System.Windows.Forms.Button()
        Me.EnableEditingButton = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.TableDisplayPanel.SuspendLayout()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCurrentStock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(196, 54)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(641, 46)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Shop Stock Management System"
        '
        'CurrentStockButton
        '
        Me.CurrentStockButton.Location = New System.Drawing.Point(9, 138)
        Me.CurrentStockButton.Margin = New System.Windows.Forms.Padding(4)
        Me.CurrentStockButton.Name = "CurrentStockButton"
        Me.CurrentStockButton.Size = New System.Drawing.Size(247, 34)
        Me.CurrentStockButton.TabIndex = 1
        Me.CurrentStockButton.Text = "Show Shelf Stock"
        Me.CurrentStockButton.UseVisualStyleBackColor = True
        '
        'OrderedStockButton
        '
        Me.OrderedStockButton.Location = New System.Drawing.Point(264, 138)
        Me.OrderedStockButton.Margin = New System.Windows.Forms.Padding(4)
        Me.OrderedStockButton.Name = "OrderedStockButton"
        Me.OrderedStockButton.Size = New System.Drawing.Size(247, 34)
        Me.OrderedStockButton.TabIndex = 2
        Me.OrderedStockButton.Text = "Show Ordered Stock"
        Me.OrderedStockButton.UseVisualStyleBackColor = True
        '
        'WarehouseStockButton
        '
        Me.WarehouseStockButton.Location = New System.Drawing.Point(519, 138)
        Me.WarehouseStockButton.Margin = New System.Windows.Forms.Padding(4)
        Me.WarehouseStockButton.Name = "WarehouseStockButton"
        Me.WarehouseStockButton.Size = New System.Drawing.Size(247, 34)
        Me.WarehouseStockButton.TabIndex = 3
        Me.WarehouseStockButton.Text = "Show Warehouse Stock"
        Me.WarehouseStockButton.UseVisualStyleBackColor = True
        '
        'SoldOutStockButton
        '
        Me.SoldOutStockButton.Location = New System.Drawing.Point(773, 138)
        Me.SoldOutStockButton.Margin = New System.Windows.Forms.Padding(4)
        Me.SoldOutStockButton.Name = "SoldOutStockButton"
        Me.SoldOutStockButton.Size = New System.Drawing.Size(247, 34)
        Me.SoldOutStockButton.TabIndex = 4
        Me.SoldOutStockButton.Text = "Show Sold Out Stock"
        Me.SoldOutStockButton.UseVisualStyleBackColor = True
        '
        'ShowAllButton
        '
        Me.ShowAllButton.Location = New System.Drawing.Point(1028, 138)
        Me.ShowAllButton.Margin = New System.Windows.Forms.Padding(4)
        Me.ShowAllButton.Name = "ShowAllButton"
        Me.ShowAllButton.Size = New System.Drawing.Size(247, 34)
        Me.ShowAllButton.TabIndex = 5
        Me.ShowAllButton.Text = "SHOW ALL"
        Me.ShowAllButton.UseVisualStyleBackColor = True
        '
        'TableDisplayPanel
        '
        Me.TableDisplayPanel.Controls.Add(Me.Label2)
        Me.TableDisplayPanel.Controls.Add(Me.OrderByCombo)
        Me.TableDisplayPanel.Controls.Add(Me.DescendingOrderButton)
        Me.TableDisplayPanel.Controls.Add(Me.PriceChartButton)
        Me.TableDisplayPanel.Controls.Add(Me.AscedingOrderButton)
        Me.TableDisplayPanel.Controls.Add(Me.QuantityChartButton)
        Me.TableDisplayPanel.Controls.Add(Me.SaveButton)
        Me.TableDisplayPanel.Controls.Add(Me.DeleteProdCombo)
        Me.TableDisplayPanel.Controls.Add(Me.DeleteProdButton)
        Me.TableDisplayPanel.Controls.Add(Me.EditProductButton)
        Me.TableDisplayPanel.Controls.Add(Me.AddProductButton)
        Me.TableDisplayPanel.Controls.Add(Me.Chart1)
        Me.TableDisplayPanel.Controls.Add(Me.dgvCurrentStock)
        Me.TableDisplayPanel.Location = New System.Drawing.Point(11, 181)
        Me.TableDisplayPanel.Margin = New System.Windows.Forms.Padding(4)
        Me.TableDisplayPanel.Name = "TableDisplayPanel"
        Me.TableDisplayPanel.Size = New System.Drawing.Size(1805, 614)
        Me.TableDisplayPanel.TabIndex = 6
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(60, 18)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 25)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Order By:"
        '
        'OrderByCombo
        '
        Me.OrderByCombo.FormattingEnabled = True
        Me.OrderByCombo.Location = New System.Drawing.Point(25, 47)
        Me.OrderByCombo.Margin = New System.Windows.Forms.Padding(4)
        Me.OrderByCombo.Name = "OrderByCombo"
        Me.OrderByCombo.Size = New System.Drawing.Size(160, 24)
        Me.OrderByCombo.TabIndex = 13
        '
        'DescendingOrderButton
        '
        Me.DescendingOrderButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DescendingOrderButton.Location = New System.Drawing.Point(25, 149)
        Me.DescendingOrderButton.Margin = New System.Windows.Forms.Padding(4)
        Me.DescendingOrderButton.Name = "DescendingOrderButton"
        Me.DescendingOrderButton.Size = New System.Drawing.Size(161, 62)
        Me.DescendingOrderButton.TabIndex = 12
        Me.DescendingOrderButton.Text = "Descending"
        Me.DescendingOrderButton.UseVisualStyleBackColor = True
        '
        'PriceChartButton
        '
        Me.PriceChartButton.Location = New System.Drawing.Point(1617, 130)
        Me.PriceChartButton.Margin = New System.Windows.Forms.Padding(4)
        Me.PriceChartButton.Name = "PriceChartButton"
        Me.PriceChartButton.Size = New System.Drawing.Size(176, 92)
        Me.PriceChartButton.TabIndex = 9
        Me.PriceChartButton.Text = "Price"
        Me.PriceChartButton.UseVisualStyleBackColor = True
        '
        'AscedingOrderButton
        '
        Me.AscedingOrderButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AscedingOrderButton.Location = New System.Drawing.Point(25, 80)
        Me.AscedingOrderButton.Margin = New System.Windows.Forms.Padding(4)
        Me.AscedingOrderButton.Name = "AscedingOrderButton"
        Me.AscedingOrderButton.Size = New System.Drawing.Size(161, 62)
        Me.AscedingOrderButton.TabIndex = 11
        Me.AscedingOrderButton.Text = "Ascending"
        Me.AscedingOrderButton.UseVisualStyleBackColor = True
        '
        'QuantityChartButton
        '
        Me.QuantityChartButton.Location = New System.Drawing.Point(1617, 18)
        Me.QuantityChartButton.Margin = New System.Windows.Forms.Padding(4)
        Me.QuantityChartButton.Name = "QuantityChartButton"
        Me.QuantityChartButton.Size = New System.Drawing.Size(176, 92)
        Me.QuantityChartButton.TabIndex = 8
        Me.QuantityChartButton.Text = "Quantity"
        Me.QuantityChartButton.UseVisualStyleBackColor = True
        '
        'SaveButton
        '
        Me.SaveButton.Location = New System.Drawing.Point(921, 427)
        Me.SaveButton.Margin = New System.Windows.Forms.Padding(4)
        Me.SaveButton.Name = "SaveButton"
        Me.SaveButton.Size = New System.Drawing.Size(76, 92)
        Me.SaveButton.TabIndex = 6
        Me.SaveButton.Text = "SAVE" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "TABLE"
        Me.SaveButton.UseVisualStyleBackColor = True
        '
        'DeleteProdCombo
        '
        Me.DeleteProdCombo.FormattingEnabled = True
        Me.DeleteProdCombo.Location = New System.Drawing.Point(685, 495)
        Me.DeleteProdCombo.Margin = New System.Windows.Forms.Padding(4)
        Me.DeleteProdCombo.Name = "DeleteProdCombo"
        Me.DeleteProdCombo.Size = New System.Drawing.Size(223, 24)
        Me.DeleteProdCombo.TabIndex = 5
        '
        'DeleteProdButton
        '
        Me.DeleteProdButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DeleteProdButton.Location = New System.Drawing.Point(685, 425)
        Me.DeleteProdButton.Margin = New System.Windows.Forms.Padding(4)
        Me.DeleteProdButton.Name = "DeleteProdButton"
        Me.DeleteProdButton.Size = New System.Drawing.Size(228, 63)
        Me.DeleteProdButton.TabIndex = 4
        Me.DeleteProdButton.Text = "Delete Product"
        Me.DeleteProdButton.UseVisualStyleBackColor = True
        '
        'EditProductButton
        '
        Me.EditProductButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EditProductButton.Location = New System.Drawing.Point(431, 425)
        Me.EditProductButton.Margin = New System.Windows.Forms.Padding(4)
        Me.EditProductButton.Name = "EditProductButton"
        Me.EditProductButton.Size = New System.Drawing.Size(247, 96)
        Me.EditProductButton.TabIndex = 3
        Me.EditProductButton.Text = "Edit Product"
        Me.EditProductButton.UseVisualStyleBackColor = True
        '
        'AddProductButton
        '
        Me.AddProductButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddProductButton.Location = New System.Drawing.Point(195, 425)
        Me.AddProductButton.Margin = New System.Windows.Forms.Padding(4)
        Me.AddProductButton.Name = "AddProductButton"
        Me.AddProductButton.Size = New System.Drawing.Size(228, 96)
        Me.AddProductButton.TabIndex = 2
        Me.AddProductButton.Text = "Add Product"
        Me.AddProductButton.UseVisualStyleBackColor = True
        '
        'Chart1
        '
        ChartArea3.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea3)
        Legend3.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend3)
        Me.Chart1.Location = New System.Drawing.Point(956, 15)
        Me.Chart1.Margin = New System.Windows.Forms.Padding(4)
        Me.Chart1.Name = "Chart1"
        Series3.ChartArea = "ChartArea1"
        Series3.Legend = "Legend1"
        Series3.Name = "Series1"
        Me.Chart1.Series.Add(Series3)
        Me.Chart1.Size = New System.Drawing.Size(653, 369)
        Me.Chart1.TabIndex = 1
        Me.Chart1.Text = "Chart1"
        '
        'dgvCurrentStock
        '
        Me.dgvCurrentStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCurrentStock.Location = New System.Drawing.Point(195, 15)
        Me.dgvCurrentStock.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvCurrentStock.Name = "dgvCurrentStock"
        Me.dgvCurrentStock.Size = New System.Drawing.Size(715, 384)
        Me.dgvCurrentStock.TabIndex = 0
        '
        'SaveAllButton
        '
        Me.SaveAllButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SaveAllButton.Location = New System.Drawing.Point(1620, 5)
        Me.SaveAllButton.Margin = New System.Windows.Forms.Padding(4)
        Me.SaveAllButton.Name = "SaveAllButton"
        Me.SaveAllButton.Size = New System.Drawing.Size(208, 95)
        Me.SaveAllButton.TabIndex = 7
        Me.SaveAllButton.Text = "Save All"
        Me.SaveAllButton.UseVisualStyleBackColor = True
        '
        'EnableEditingButton
        '
        Me.EnableEditingButton.Location = New System.Drawing.Point(1485, 5)
        Me.EnableEditingButton.Margin = New System.Windows.Forms.Padding(4)
        Me.EnableEditingButton.Name = "EnableEditingButton"
        Me.EnableEditingButton.Size = New System.Drawing.Size(127, 49)
        Me.EnableEditingButton.TabIndex = 8
        Me.EnableEditingButton.Text = "Enable Editing/Sign In"
        Me.EnableEditingButton.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1485, 54)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(127, 49)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "User History"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1833, 812)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.EnableEditingButton)
        Me.Controls.Add(Me.SaveAllButton)
        Me.Controls.Add(Me.TableDisplayPanel)
        Me.Controls.Add(Me.ShowAllButton)
        Me.Controls.Add(Me.SoldOutStockButton)
        Me.Controls.Add(Me.WarehouseStockButton)
        Me.Controls.Add(Me.OrderedStockButton)
        Me.Controls.Add(Me.CurrentStockButton)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.TableDisplayPanel.ResumeLayout(False)
        Me.TableDisplayPanel.PerformLayout()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCurrentStock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CurrentStockButton As System.Windows.Forms.Button
    Friend WithEvents OrderedStockButton As System.Windows.Forms.Button
    Friend WithEvents WarehouseStockButton As System.Windows.Forms.Button
    Friend WithEvents SoldOutStockButton As System.Windows.Forms.Button
    Friend WithEvents ShowAllButton As System.Windows.Forms.Button
    Friend WithEvents TableDisplayPanel As System.Windows.Forms.Panel
    Friend WithEvents dgvCurrentStock As System.Windows.Forms.DataGridView
    Friend WithEvents Chart1 As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents DeleteProdButton As System.Windows.Forms.Button
    Friend WithEvents EditProductButton As System.Windows.Forms.Button
    Friend WithEvents AddProductButton As System.Windows.Forms.Button
    Friend WithEvents SaveButton As System.Windows.Forms.Button
    Friend WithEvents DeleteProdCombo As System.Windows.Forms.ComboBox
    Friend WithEvents SaveAllButton As System.Windows.Forms.Button
    Friend WithEvents PriceChartButton As System.Windows.Forms.Button
    Friend WithEvents QuantityChartButton As System.Windows.Forms.Button
    Friend WithEvents DescendingOrderButton As System.Windows.Forms.Button
    Friend WithEvents AscedingOrderButton As System.Windows.Forms.Button
    Friend WithEvents OrderByCombo As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents EnableEditingButton As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button

End Class
