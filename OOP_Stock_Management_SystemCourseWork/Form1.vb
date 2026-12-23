Imports System.Windows.Forms.DataVisualization.Charting

Public Class Form1
    Public MySession As Session
    Public Password As String = "password123"
    Public editing As Boolean = False
    Public save As Boolean = False
    Public saveall As Boolean = False
    Public delprod As Boolean = False

    Private Sub Form1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        MySession = New Session

        MySession.LoadShelfProducts()
        MySession.LoadOrderedStock()
        MySession.LoadInventoryStock()
        MySession.LoadSoldOutStock()
        MySession.LoadEmployeeIDs()

        ReloadQuantChart()
        '--------------------------Chart 1--------------------------

        'Clearing the chart
        'Chart1.Series.Clear()
        'Chart1.ChartAreas.Clear()
        'Chart1.Titles.Clear()
        'Chart1.Legends.Clear()

        'Dim cArea As New ChartArea("Main")
        'Chart1.ChartAreas.Add(cArea)

        ''Creating a new series (set of data)
        'Dim s As New Series("Stock")
        's.ChartType = SeriesChartType.Column
        's.XValueType = ChartValueType.String
        's.YValueType = ChartValueType.Double

        ''Plotting the Bars
        's.Points.AddXY("Shelf", MySession.GetShelfTotalQuant)
        's.Points.AddXY("Ordered", MySession.GetOrderTotalQuant)
        's.Points.AddXY("Warehouse", MySession.GetWarehouseTotalQuant)
        's.Points.AddXY("Sold Out", MySession.GetSoldOutTotalQuant)

        's.Color = Color.RoyalBlue
        's.BorderWidth = 20
        's.MarkerStyle = MarkerStyle.Circle
        's.MarkerSize = 6


        'Chart1.Titles.Add("Total Stock")
        'Dim lg As New Legend("Legend1")
        'Chart1.Legends.Add(lg)
        'Dim oLg As New Legend("Legend2")
        'Chart1.Legends.Add(oLg)

        'Chart1.ChartAreas("Main").AxisX.Title = "Stock"
        'Chart1.ChartAreas("Main").AxisY.Title = "Quantity"

        'Chart1.Series.Add(s)
        'Chart1.Series.Add(oSeries)

        'MsgBox(MySession.GetShelfTotalQuant)
        '-------------------------------------------------------------
        '--------------------------Chart 2----------------------------

        ''Clearing the chart
        'Chart1.Series.Clear()
        'Chart1.ChartAreas.Clear()
        'Chart1.Titles.Clear()
        'Chart1.Legends.Clear()

        'Dim cArea As New ChartArea("Main")
        'Chart1.ChartAreas.Add(cArea)

        ''Creating a new series (set of data)
        'Dim shelfSeries As New Series("Shelf Stock Quantity")
        'shelfSeries.ChartType = SeriesChartType.Column
        'shelfSeries.XValueType = ChartValueType.String
        'shelfSeries.YValueType = ChartValueType.Double

        'Dim oSeries As New Series("Oredered Stock Quantity")
        'oSeries.ChartType = SeriesChartType.Column
        'oSeries.XValueType = ChartValueType.String
        'oSeries.YValueType = ChartValueType.Double

        'Dim wSeries As New Series("Warehouse Stock Quantity")
        'wSeries.ChartType = SeriesChartType.Column
        'wSeries.XValueType = ChartValueType.String
        'wSeries.YValueType = ChartValueType.Double

        'Dim stoSeries As New Series("Sold Out Restock Quantity")
        'stoSeries.ChartType = SeriesChartType.Column
        'stoSeries.XValueType = ChartValueType.String
        'stoSeries.YValueType = ChartValueType.Double

        ''Plotting the Bars
        'shelfSeries.Points.AddXY("Shelf", MySession.GetShelfTotalQuant)
        'oSeries.Points.AddXY("Ordered", MySession.GetOrderTotalQuant)
        'wSeries.Points.AddXY("Warehouse", MySession.GetWarehouseTotalQuant)
        'stoSeries.Points.AddXY("Sold Out", MySession.GetSoldOutTotalQuant)

        'shelfSeries.Color = Color.RoyalBlue
        'shelfSeries.BorderWidth = 20
        'shelfSeries.MarkerStyle = MarkerStyle.Circle
        'shelfSeries.MarkerSize = 6

        'oSeries.Color = Color.LightGreen
        'oSeries.BorderWidth = 20
        'oSeries.MarkerStyle = MarkerStyle.Circle
        'oSeries.MarkerSize = 6

        'wSeries.Color = Color.Violet
        'wSeries.BorderWidth = 20
        'wSeries.MarkerStyle = MarkerStyle.Circle
        'wSeries.MarkerSize = 6

        'stoSeries.Color = Color.Red
        'stoSeries.BorderWidth = 20
        'stoSeries.MarkerStyle = MarkerStyle.Circle
        'stoSeries.MarkerSize = 6


        'Chart1.Titles.Add("Total Stock Amounts")
        'Dim lg As New Legend("Legend1")
        'Chart1.Legends.Add(lg)
        ''Dim olg As New Legend("legend2")
        ''Chart1.Legends.Add(olg)


        'Chart1.ChartAreas("Main").AxisX.Title = "Stock"
        'Chart1.ChartAreas("Main").AxisY.Title = "Quantity"

        'Chart1.Series.Add(shelfSeries)
        'Chart1.Series.Add(oSeries)
        'Chart1.Series.Add(wSeries)
        'Chart1.Series.Add(stoSeries)
        '' MsgBox(MySession.GetShelfTotalQuant)
        ''------------------------------------------------------------
        '--------------------------Chart 3----------------------------

        'Chart1.Series.Clear()
        'Chart1.ChartAreas.Clear()
        'Chart1.Legends.Clear()

        '' One ChartArea to host all series
        'Dim area = New ChartArea("MainArea")
        'area.AxisX.Title = "Category"
        'area.AxisY.Title = "Value"
        'Chart1.ChartAreas.Add(area)

        '' A legend to display series names
        'Chart1.Legends.Add(New Legend("MainLegend"))

        '' Create 4 series with different chart types and styles
        'Dim s1 As New Series("Series A") With {
        '    .ChartType = SeriesChartType.Column,
        '    .XValueType = ChartValueType.String,
        '    .YValueType = ChartValueType.Double,
        '    .ChartArea = "MainArea",
        '    .Legend = "MainLegend",
        '    .color = Color.SteelBlue
        '}

        'Dim s2 As New Series("Series B") With {
        '    .ChartType = SeriesChartType.Line,
        '    .XValueType = ChartValueType.String,
        '    .YValueType = ChartValueType.Double,
        '    .ChartArea = "MainArea",
        '    .Legend = "MainLegend",
        '    .color = Color.OrangeRed,
        '    .borderWidth = 2
        '}

        'Dim s3 As New Series("Series C") With {
        '    .ChartType = SeriesChartType.Area,
        '    .XValueType = ChartValueType.String,
        '    .YValueType = ChartValueType.Double,
        '    .ChartArea = "MainArea",
        '    .Legend = "MainLegend",
        '    .color = Color.MediumSeaGreen,
        '    .backSecondaryColor = Color.LightGreen,
        '    .backGradientStyle = GradientStyle.TopBottom
        '}

        'Dim s4 As New Series("Series D") With {
        '    .ChartType = SeriesChartType.Point,
        '    .XValueType = ChartValueType.String,
        '    .YValueType = ChartValueType.Double,
        '    .ChartArea = "MainArea",
        '    .Legend = "MainLegend",
        '    .color = Color.MediumPurple,
        '    .markerStyle = MarkerStyle.Circle,
        '    .markerSize = 8
        '}

        '' Add the series to the chart
        'Chart1.Series.Add(s1)
        'Chart1.Series.Add(s2)
        'Chart1.Series.Add(s3)
        'Chart1.Series.Add(s4)

        '' Add data points (same X labels across series)
        '' X values are category names; Y values are numeric
        'Dim categories = New String() {"Q1", "Q2", "Q3", "Q4"}

        '' You can compute/loop values; here are example numbers:
        's1.Points.AddXY(categories(0), 120)
        's1.Points.AddXY(categories(1), 150)
        's1.Points.AddXY(categories(2), 90)
        's1.Points.AddXY(categories(3), 170)

        's2.Points.AddXY(categories(0), 100)
        's2.Points.AddXY(categories(1), 160)
        's2.Points.AddXY(categories(2), 110)
        's2.Points.AddXY(categories(3), 180)

        's3.Points.AddXY(categories(0), 80)
        's3.Points.AddXY(categories(1), 140)
        's3.Points.AddXY(categories(2), 70)
        's3.Points.AddXY(categories(3), 160)

        's4.Points.AddXY(categories(0), 130)
        's4.Points.AddXY(categories(1), 155)
        's4.Points.AddXY(categories(2), 95)
        's4.Points.AddXY(categories(3), 175)

        '' Optional: labels showing values on the chart
        'For Each ser In Chart1.Series
        '    ser.IsValueShownAsLabel = True
        '    ser.LabelFormat = "N0" ' integer format; try "C0" for currency
        'Next

        '' Optional: title and grid formatting
        'Chart1.Titles.Clear()
        'Chart1.Titles.Add("Four-Series Example")
        'area.AxisX.MajorGrid.Enabled = False                      
        'area.AxisY.MajorGrid.LineColor = Color.LightGray
        '-----------------------------------------------Check Box---------------------------------------------------
        'If MySession.ShelfShown = False Then
        'If OrderByCheckBox.GetItemChecked(0) = CheckState.Checked Then
        '    OrderByCheckBox.SetItemChecked(1, False)
        '    OrderByCheckBox.SetItemChecked(2, False)
        '    OrderByCheckBox.SetItemChecked(3, False)
        'ElseIf OrderByCheckBox.GetItemChecked(1) = CheckState.Checked Then
        '    OrderByCheckBox.SetItemChecked(0, False)
        '    OrderByCheckBox.SetItemChecked(2, False)
        '    OrderByCheckBox.SetItemChecked(3, False)
        'ElseIf OrderByCheckBox.GetItemChecked(2) = CheckState.Checked Then
        '    OrderByCheckBox.SetItemChecked(0, False)
        '    OrderByCheckBox.SetItemChecked(1, False)
        '    OrderByCheckBox.SetItemChecked(3, False)
        'ElseIf OrderByCheckBox.GetItemChecked(3) = CheckState.Checked Then
        '    OrderByCheckBox.SetItemChecked(0, False)
        '    OrderByCheckBox.SetItemChecked(2, False)
        '    OrderByCheckBox.SetItemChecked(1, False)
        'End If

    End Sub

    Private Sub FrontShelfStockButton_Click(sender As System.Object, e As System.EventArgs) Handles CurrentStockButton.Click

        MySession.ShelfShown = True
        MySession.OrderShown = False
        MySession.InventoryShown = False
        MySession.SoldOutShown = False

        If MySession.OrderShown = False Then
            AddProductButton.Text = "Add Product"
            EditProductButton.Text = "Edit Product"
            DeleteProdButton.Text = "Delete Product"
        End If

        dgvCurrentStock.Columns.Clear()
        dgvCurrentStock.Rows.Clear()
        dgvCurrentStock.Columns.Add("Column1", "Product ID")
        dgvCurrentStock.Columns.Add("Column2", "Product Name")
        dgvCurrentStock.Columns.Add("Column3", "Quantity")
        dgvCurrentStock.Columns.Add("Column4", "Product Price")
        dgvCurrentStock.Columns.Add("Column5", "Isle")

        MySession.FillShelfTable()
        If MySession.ShelfShown = True Then
            MySession.FillDeleteProdCombo()
        End If
        MySession.FillOrderByCombo()

    End Sub
    Private Sub OrderedStockButton_Click(sender As System.Object, e As System.EventArgs) Handles OrderedStockButton.Click

        MySession.ShelfShown = False
        MySession.OrderShown = True
        MySession.InventoryShown = False
        MySession.SoldOutShown = False

        If MySession.OrderShown = True Then
            AddProductButton.Text = "Add Order"
            EditProductButton.Text = "Edit Order"
            DeleteProdButton.Text = "Delete Order"
        End If

        dgvCurrentStock.Columns.Clear()
        dgvCurrentStock.Rows.Clear()
        dgvCurrentStock.Columns.Add("Column1", "Order ID")
        dgvCurrentStock.Columns.Add("Column2", "Product Name")
        dgvCurrentStock.Columns.Add("Column3", "Quantity")
        dgvCurrentStock.Columns.Add("Column4", "Order Cost")
        dgvCurrentStock.Columns.Add("Column5", "Arrival Date")

        MySession.FillOrderedProductsTable()
        If MySession.OrderShown = True Then
            MySession.FillDeleteProdCombo()
        End If
        MySession.FillOrderByCombo()
    End Sub
    Private Sub WarehouseStockButton_Click(sender As System.Object, e As System.EventArgs) Handles WarehouseStockButton.Click

        MySession.ShelfShown = False
        MySession.OrderShown = False
        MySession.InventoryShown = True
        MySession.SoldOutShown = False

        If MySession.OrderShown = False Then
            AddProductButton.Text = "Add Product"
            EditProductButton.Text = "Edit Product"
            DeleteProdButton.Text = "Delete Product"
        End If

        dgvCurrentStock.Columns.Clear()
        dgvCurrentStock.Rows.Clear()
        dgvCurrentStock.Columns.Add("Column1", "Product ID")
        dgvCurrentStock.Columns.Add("Column2", "Product Name")
        dgvCurrentStock.Columns.Add("Column3", "Quantity")
        dgvCurrentStock.Columns.Add("Column4", "Product Price")
        dgvCurrentStock.Columns.Add("Column5", "Stock Location")

        MySession.FillInventoryTable()
        If MySession.InventoryShown = True Then
            MySession.FillDeleteProdCombo()
        End If
        MySession.FillOrderByCombo()
    End Sub
    Private Sub SoldOutStockButton_Click(sender As System.Object, e As System.EventArgs) Handles SoldOutStockButton.Click

        MySession.ShelfShown = False
        MySession.OrderShown = False
        MySession.InventoryShown = False
        MySession.SoldOutShown = True

        If MySession.OrderShown = False Then
            AddProductButton.Text = "Add Product"
            EditProductButton.Text = "Edit Product"
            DeleteProdButton.Text = "Delete Product"
        End If

        dgvCurrentStock.Columns.Clear()
        dgvCurrentStock.Rows.Clear()
        dgvCurrentStock.Columns.Add("Column1", "Product ID")
        dgvCurrentStock.Columns.Add("Column2", "Product Name")
        dgvCurrentStock.Columns.Add("Column3", "Restock Cost")
        dgvCurrentStock.Columns.Add("Column4", "Restock Amount")
        dgvCurrentStock.Columns.Add("Column5", "Supplier")

        MySession.FillSoldOutStock()
        If MySession.SoldOutShown = True And MySession.ShelfShown = False And MySession.OrderShown = False And MySession.InventoryShown = False Then
            MySession.FillDeleteProdCombo()
        End If
        MySession.FillOrderByCombo()
    End Sub

    Private Sub ShowAllButton_Click(sender As System.Object, e As System.EventArgs) Handles ShowAllButton.Click
        AllTablesForm.Show()
        MySession.FillAlltblShelfStock()
        MySession.FillAlltblOrderedStock()
        MySession.FillAlltblInventoryStock()
        MySession.FillAlltblSoldOutStock()
    End Sub

    Private Sub AddProductButton_Click(sender As System.Object, e As System.EventArgs) Handles AddProductButton.Click
        If editing = True Then
            If MySession.ShelfShown = True Then
                AddProdForm.Show()
            End If
            If MySession.OrderShown = True Then
                AddOrderForm.Show()
            End If
            If MySession.InventoryShown = True Then
                AddInventoryStockForm.Show()
            End If
            If MySession.SoldOutShown = True Then
                AddSoldOutStockForm.Show()
            End If
        End If
    End Sub

    Private Sub DeleteProdButton_Click(sender As System.Object, e As System.EventArgs) Handles DeleteProdButton.Click
        If editing = True Then
            delprod = True
            Verification_Box.Show()
        End If
    End Sub

    Private Sub SaveButton_Click(sender As System.Object, e As System.EventArgs) Handles SaveButton.Click
        If editing = True Then
            save = True
            Verification_Box.Show()
        End If
    End Sub
    Private Sub SaveAllButton_Click(sender As System.Object, e As System.EventArgs) Handles SaveAllButton.Click
        If editing = True Then
            saveall = True
            Verification_Box.Show()
        End If
    End Sub

    Private Sub EditProductButton_Click(sender As System.Object, e As System.EventArgs) Handles EditProductButton.Click
        If editing = True Then
            If MySession.ShelfShown = True Then
                EditProdForm.Show()
                EditProdForm.DisplayEditProdForm(MySession.GetShelfProd(dgvCurrentStock.CurrentRow.Index))
            ElseIf MySession.OrderShown = True Then
                EditOrderForm.Show()
                EditOrderForm.DisplayEditOrderForm(MySession.GetOrder(dgvCurrentStock.CurrentRow.Index))
            ElseIf MySession.InventoryShown = True Then
                EditInventoryStockForm.Show()
                EditInventoryStockForm.DisplayEditWarehouseStockForm(MySession.GetInventoryStock(dgvCurrentStock.CurrentRow.Index))
            ElseIf MySession.SoldOutShown = True Then
                EditSoldOutStockForm.Show()
                EditSoldOutStockForm.DisplayEditSoldOutStockForm(MySession.GetSoldOutStock(dgvCurrentStock.CurrentRow.Index))
            End If
        End If

    End Sub

    Public Sub ReloadQuantChart()
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Chart1.Titles.Clear()
        Chart1.Legends.Clear()

        Dim cArea As New ChartArea("Main")
        Chart1.ChartAreas.Add(cArea)

        'Creating a new series (set of data)
        Dim s As New Series("Stock")
        s.ChartType = SeriesChartType.Column
        s.XValueType = ChartValueType.String
        s.YValueType = ChartValueType.Double

        'Plotting the Bars
        s.Points.AddXY("Shelf", MySession.GetShelfTotalQuant)
        s.Points.AddXY("Ordered", MySession.GetOrderTotalQuant)
        s.Points.AddXY("Inventory", MySession.GetInventoryTotalQuant)
        s.Points.AddXY("Sold Out", MySession.GetSoldOutTotalQuant)

        s.Color = Color.RoyalBlue
        s.BorderWidth = 20
        s.MarkerStyle = MarkerStyle.Circle
        s.MarkerSize = 6


        Chart1.Titles.Add("Total Stock Quantities")
        Dim lg As New Legend("Legend1")
        Chart1.Legends.Add(lg)
        Dim oLg As New Legend("Legend2")
        Chart1.Legends.Add(oLg)

        Chart1.ChartAreas("Main").AxisX.Title = "Stock"
        Chart1.ChartAreas("Main").AxisY.Title = "Quantity"

        Chart1.Series.Add(s)
    End Sub
    Public Sub ReloadPriceChart()
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Chart1.Titles.Clear()
        Chart1.Legends.Clear()

        Dim cArea As New ChartArea("Main")
        Chart1.ChartAreas.Add(cArea)

        'Creating a new series (set of data)
        Dim s As New Series("Stock")
        s.ChartType = SeriesChartType.Column
        s.XValueType = ChartValueType.String
        s.YValueType = ChartValueType.Double

        'Plotting the Bars
        s.Points.AddXY("Shelf", MySession.GetShelfTotalPrice)
        s.Points.AddXY("Ordered", MySession.GetOrderTotalPrice)
        s.Points.AddXY("Inventory", MySession.GetInventoryTotalPrice)
        s.Points.AddXY("Sold Out", MySession.GetSoldOutTotalPrice)

        s.Color = Color.RoyalBlue
        s.BorderWidth = 20
        s.MarkerStyle = MarkerStyle.Circle
        s.MarkerSize = 6


        Chart1.Titles.Add("Total Stock Prices")
        Dim lg As New Legend("Legend1")
        Chart1.Legends.Add(lg)
        Dim oLg As New Legend("Legend2")
        Chart1.Legends.Add(oLg)

        Chart1.ChartAreas("Main").AxisX.Title = "Stock"
        Chart1.ChartAreas("Main").AxisY.Title = "Price"

        Chart1.Series.Add(s)
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles PriceChartButton.Click
        MySession.PriceShown = True
        MySession.QuantShown = False
        ReloadPriceChart()
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles QuantityChartButton.Click
        MySession.PriceShown = False
        MySession.QuantShown = True
        ReloadQuantChart()
    End Sub

    'Private Sub OrderByCheckBox_Click(sender As Object, e As System.EventArgs) Handles OrderByCheckBox.Click

    '    If OrderByCheckBox.GetItemChecked(0) = CheckState.Checked Then
    '        OrderByCheckBox.SetItemChecked(1, False)
    '        OrderByCheckBox.SetItemChecked(2, False)
    '        OrderByCheckBox.SetItemChecked(3, False)
    '    ElseIf OrderByCheckBox.GetItemChecked(1) = CheckState.Checked Then
    '        OrderByCheckBox.SetItemChecked(0, False)
    '        OrderByCheckBox.SetItemChecked(2, False)
    '        OrderByCheckBox.SetItemChecked(3, False)
    '    ElseIf OrderByCheckBox.GetItemChecked(2) = CheckState.Checked Then
    '        OrderByCheckBox.SetItemChecked(0, False)
    '        OrderByCheckBox.SetItemChecked(1, False)
    '        OrderByCheckBox.SetItemChecked(3, False)
    '    ElseIf OrderByCheckBox.GetItemChecked(3) = CheckState.Checked Then
    '        OrderByCheckBox.SetItemChecked(0, False)
    '        OrderByCheckBox.SetItemChecked(2, False)
    '        OrderByCheckBox.SetItemChecked(1, False)
    '    End If
    'End Sub


    Private Sub TableDisplayPanel_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles TableDisplayPanel.Paint

    End Sub

    Private Sub DescendingOrderButton_Click(sender As System.Object, e As System.EventArgs) Handles DescendingOrderButton.Click
        If MySession.ShelfShown = True Then
            MySession.DescShelfTable()
        ElseIf MySession.OrderShown = True Then
            MySession.DescOrdersTable()
        ElseIf MySession.InventoryShown = True Then
            MySession.DescInventoryTable()
        ElseIf MySession.SoldOutShown = True Then
            MySession.DescSoldOutTable()
        End If
    End Sub

    Private Sub AscedingOrderButton_Click(sender As System.Object, e As System.EventArgs) Handles AscedingOrderButton.Click
        If MySession.ShelfShown = True Then
            MySession.AscShelfTable()
        ElseIf MySession.OrderShown = True Then
            MySession.AscOrdersTable()
        ElseIf MySession.InventoryShown = True Then
            MySession.AscInventoryTable()
        ElseIf MySession.SoldOutShown = True Then
            MySession.AscSoldOutTable()
        End If
    End Sub

    Private Sub EnableEditingButton_Click(sender As System.Object, e As System.EventArgs) Handles EnableEditingButton.Click
        EnableEditing.Show()
    End Sub

    Private Sub dgvCurrentStock_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCurrentStock.CellContentClick

    End Sub

    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Previous_Users.Show()
    End Sub
End Class
