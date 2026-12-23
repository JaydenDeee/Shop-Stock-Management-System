Public Class Session
    '                                                               CHECK LIST
    '-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

    '-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    Public allShelfProducts As New List(Of Products)
    Public allOrderedProducts As New List(Of Ordered_Products)
    Public allInventoryStock As New List(Of InventoryStock)
    Public allSoldOutStock As New List(Of SoldOutStock)
    Public EmployeeID As New List(Of String)

    Public ShelfShown As Boolean = False
    Public OrderShown As Boolean = False
    Public InventoryShown As Boolean = False
    Public SoldOutShown As Boolean = False
    Public PriceShown As Boolean = False
    Public QuantShown As Boolean = True
    Public currentUser As String


    Public Function GetShelfTotalQuant() As Integer

        Dim temp As Integer = 0
        For looper = 0 To allShelfProducts.Count - 1
            temp = temp + allShelfProducts(looper).GetProdAmount
        Next
        Return temp
    End Function
    Public Function GetOrderTotalQuant() As Integer
        Dim temp As Integer = 0
        For looper = 0 To allOrderedProducts.Count - 1
            temp = temp + allOrderedProducts(looper).GetOrderQuant
        Next
        Return temp
    End Function
    Public Function GetInventoryTotalQuant() As Integer
        Dim temp As Integer = 0
        For looper = 0 To allInventoryStock.Count - 1
            temp = temp + allInventoryStock(looper).GetQuantity
        Next
        Return temp
    End Function
    Public Function GetSoldOutTotalQuant()
        Dim temp As Integer = 0
        For looper = 0 To allSoldOutStock.Count - 1
            temp = temp + allSoldOutStock(looper).GetRestockAmount
        Next
        Return temp
    End Function

    Public Function GetShelfTotalPrice() As Decimal
        Dim tempPrice As Decimal
        For looper = 0 To allShelfProducts.Count - 1
            tempPrice += (allShelfProducts(looper).GetProdPrice * allShelfProducts(looper).GetProdAmount)
        Next
        Return tempPrice
    End Function
    Public Function GetOrderTotalPrice() As Decimal
        Dim tempPrice As Decimal
        For looper = 0 To allOrderedProducts.Count - 1
            tempPrice += allOrderedProducts(looper).GetOrderCost
        Next
        Return tempPrice
    End Function
    Public Function GetInventoryTotalPrice() As Decimal
        Dim tempPrice As Decimal
        For looper = 0 To allInventoryStock.Count - 1
            tempPrice += (allInventoryStock(looper).GetPrice * allInventoryStock(looper).GetQuantity)
        Next
        Return tempPrice
    End Function
    Public Function GetSoldOutTotalPrice() As Decimal
        Dim tempPrice As Decimal
        For looper = 0 To allSoldOutStock.Count - 1
            tempPrice += allSoldOutStock(looper).GetRestockCost

        Next
        Return tempPrice
    End Function

    Public Function GetShelfProd(ByVal inIndex)
        Return allShelfProducts(inIndex)
    End Function
    Public Function GetOrder(ByVal inIndex)
        Return allOrderedProducts(inIndex)
    End Function
    Public Function GetInventoryStock(ByVal inIndex)
        Return allInventoryStock(inIndex)
    End Function
    Public Function GetSoldOutStock(ByVal inindex)
        Return allSoldOutStock(inindex)
    End Function

    Public Sub LoadSoldOutStock()
        FileOpen(15, "C:\Users\jayde\OneDrive\Documents\Sold Out Stock.txt", OpenMode.Input)

        Do Until EOF(15)
            Dim WholeLine As String = LineInput(15)
            Dim tempSplit() As String = Split(WholeLine, ",")

            Dim tempSoldOutStock As New SoldOutStock
            tempSoldOutStock.SetProdID(tempSplit(0))
            tempSoldOutStock.SetProdName(tempSplit(1))
            tempSoldOutStock.SetRestockPrice(tempSplit(2))
            tempSoldOutStock.SetRestockAmount(tempSplit(3))
            tempSoldOutStock.SetSupplier(tempSplit(4))

            allSoldOutStock.Add(tempSoldOutStock)
        Loop
        FileClose(15)
    End Sub
    Public Sub LoadInventoryStock()
        FileOpen(7, "C:\Users\jayde\OneDrive\Documents\Warehouse Stock.txt", OpenMode.Input)

        Do Until EOF(7)
            Dim wholeLine As String = LineInput(7)
            Dim tempSplit() As String = Split(wholeLine, ",")

            Dim tempInventoryStock As New InventoryStock
            tempInventoryStock.SetProdID(tempSplit(0))
            tempInventoryStock.SetProdName(tempSplit(1))
            tempInventoryStock.SetProdQuant(tempSplit(2))
            tempInventoryStock.SetProdPrice(tempSplit(3))
            tempInventoryStock.SetStockLocation(tempSplit(4))

            allInventoryStock.Add(tempInventoryStock)
        Loop
        FileClose(7)
    End Sub
    Public Sub LoadShelfProducts()

        FileOpen(2, "C:\Users\jayde\OneDrive\Documents\Shelf Stock.txt", OpenMode.Input)

        Do Until EOF(2)

            Dim counter As Integer = 0
            Dim wholeline As String = LineInput(2)
            Dim tempSplit() As String = Split(wholeline, ",")

            Dim tempShelfProducts As New Products
            tempShelfProducts.SetProdID(tempSplit(0))
            tempShelfProducts.SetProdName(tempSplit(1))
            tempShelfProducts.SetProdAmount(tempSplit(2))
            tempShelfProducts.SetProdPrice(tempSplit(3))
            tempShelfProducts.SetProdIsle(tempSplit(4))

            allShelfProducts.Add(tempShelfProducts)
        Loop
        FileClose(2)
    End Sub
    Public Sub LoadOrderedStock()
        FileOpen(13, "C:\Users\jayde\OneDrive\Documents\Ordered Stock.txt", OpenMode.Input)

        Do Until EOF(13)
            Dim WholeLine As String = LineInput(13)
            Dim tempSplit() As String = Split(WholeLine, ",")

            Dim tempOrderedStock As New Ordered_Products
            tempOrderedStock.SetOrderID(tempSplit(0))
            tempOrderedStock.SetProdName(tempSplit(1))
            tempOrderedStock.SetProdQuant(tempSplit(2))
            tempOrderedStock.SetOrderCost(tempSplit(3))
            tempOrderedStock.SetOrderArrivalDate(tempSplit(4))

            allOrderedProducts.Add(tempOrderedStock)
        Loop
        FileClose(13)
    End Sub

    Public Sub LoadEmployeeIDs()
        FileOpen(1, "C:\Users\jayde\OneDrive\Documents\Employee IDs.txt", OpenMode.Input)

        Do Until EOF(1)
            Dim WholeLine As String = LineInput(1)

            Dim tempID As String
            tempID = WholeLine

            EmployeeID.Add(tempID)
        Loop
    End Sub

    Public Sub SaveShelfTable()

        FileOpen(10, "C:\Users\jayde\OneDrive\Documents\Shelf Stock.txt", OpenMode.Output)

        For Looper = 0 To allShelfProducts.Count - 1
            Dim LineToPrint As String
            LineToPrint = allShelfProducts(Looper).GetProdID & "," & allShelfProducts(Looper).GetProdName & "," & allShelfProducts(Looper).GetProdAmount & "," & allShelfProducts(Looper).GetProdPrice & "," & allShelfProducts(Looper).GetProdIsle
            PrintLine(10, LineToPrint)
        Next
        FileClose(10)


        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Shelf Table Saved"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Public Sub SaveOrderTable()

        FileOpen(3, "C:\Users\jayde\OneDrive\Documents\Ordered Stock.txt", OpenMode.Output)

        For looper = 0 To allOrderedProducts.Count - 1
            Dim LinetoPrint As String
            LinetoPrint = allOrderedProducts(looper).GetOrderID & "," & allOrderedProducts(looper).GetProdName & "," & allOrderedProducts(looper).GetOrderQuant & "," & allOrderedProducts(looper).GetOrderCost & "," & allOrderedProducts(looper).GetArrivalDate
            PrintLine(3, LinetoPrint)
        Next
        FileClose(3)

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Orders Table Saved"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Public Sub SaveInventoryTable()
        FileOpen(4, "C:\Users\jayde\OneDrive\Documents\Warehouse Stock.txt", OpenMode.Output)

        For looper = 0 To allInventoryStock.Count - 1
            Dim LinetoPrint As String
            LinetoPrint = allInventoryStock(looper).GetProdID & "," & allInventoryStock(looper).GetProdName & "," & allInventoryStock(looper).GetQuantity & "," & allInventoryStock(looper).GetPrice & "," & allInventoryStock(looper).GetStockLocation
            PrintLine(4, LinetoPrint)
        Next
        FileClose(4)
        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Inventory Table Saved"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Public Sub SaveSoldOutTable()
        FileOpen(19, "C:\Users\jayde\OneDrive\Documents\Sold Out Stock.txt", OpenMode.Output)

        For looper = 0 To allSoldOutStock.Count - 1
            Dim LinetoPrint As String
            LinetoPrint = allSoldOutStock(looper).GetProdID & "," & allSoldOutStock(looper).GetProdName & "," & allSoldOutStock(looper).GetRestockCost & "," & allSoldOutStock(looper).GetRestockAmount & "," & allSoldOutStock(looper).GetSupplier
            PrintLine(19, LinetoPrint)
        Next
        FileClose(19)

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Inventory Table Saved"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub

    Sub FillDeleteProdCombo()

        Form1.DeleteProdCombo.Items.Clear()

        If ShelfShown = True Then
            For Looper = 0 To allShelfProducts.Count - 1
                Form1.DeleteProdCombo.Items.Add(allShelfProducts(Looper).GetProdName)
            Next
        ElseIf OrderShown = True Then
            For Looper = 0 To allOrderedProducts.Count - 1
                Form1.DeleteProdCombo.Items.Add(allOrderedProducts(Looper).GetProdName)
            Next
        ElseIf InventoryShown = True Then
            For Looper = 0 To allInventoryStock.Count - 1
                Form1.DeleteProdCombo.Items.Add(allInventoryStock(Looper).GetProdName)
            Next
        ElseIf SoldOutShown = True Then
            For Looper = 0 To allSoldOutStock.Count - 1
                Form1.DeleteProdCombo.Items.Add(allSoldOutStock(Looper).GetProdName)
            Next
        End If
    End Sub
    Sub DeleteShelfStock(ByVal prodToDelete As String)

        For looper = 0 To allShelfProducts.Count - 1
            If looper = prodToDelete Then
                allShelfProducts.RemoveAt(looper)
            End If
        Next
        Form1.dgvCurrentStock.Rows.Clear()
        FillShelfTable()

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Shelf Product Deleted"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Sub DeleteOrder(ByVal orderToDelete)
        For looper = 0 To allOrderedProducts.Count - 1
            If looper = orderToDelete Then
                allOrderedProducts.RemoveAt(looper)
            End If
        Next
        Form1.dgvCurrentStock.Rows.Clear()
        FillOrderedProductsTable()

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Order Deleted"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Sub DeleteInventoryStock(ByVal InventoryStockToDelete)
        For looper = 0 To allInventoryStock.Count - 1
            If looper = InventoryStockToDelete Then
                allInventoryStock.RemoveAt(looper)
            End If
        Next
        Form1.dgvCurrentStock.Rows.Clear()
        FillInventoryTable()

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Inventory Product Deleted"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Sub DeleteSoldOutStock(ByVal SoldOutStockToDelete)
        For looper = 0 To allSoldOutStock.Count - 1
            If looper = SoldOutStockToDelete Then
                allSoldOutStock.RemoveAt(looper)
            End If
        Next
        Form1.dgvCurrentStock.Rows.Clear()
        FillSoldOutStock()

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Sold OutProduct Deleted"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub

    Public Sub AddNewShelfStock(ByVal InID As String,
                                ByVal inName As String,
                                ByVal inQuant As Integer,
                                ByVal inPrice As Decimal,
                                ByVal inIsle As Integer)
        If ShelfShown = True Then
            Dim tempSheflProd As New Products
            tempSheflProd.SetProdID(InID)
            tempSheflProd.SetProdName(inName)
            tempSheflProd.SetProdAmount(inQuant)
            tempSheflProd.SetProdPrice(inPrice)
            tempSheflProd.SetProdIsle(inIsle)

            allShelfProducts.Add(tempSheflProd)
            Form1.dgvCurrentStock.Rows.Clear()
            FillShelfTable()
        End If

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Shelf Product Added"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Public Sub AddNewOrder(ByVal InID As String,
                                   ByVal inName As String,
                                   ByVal inQuant As Integer,
                                   ByVal inCost As Decimal,
                                   ByVal inArrival As String)

        If OrderShown = True Then
            Dim tempOrder As New Ordered_Products
            tempOrder.SetOrderID(InID)
            tempOrder.SetProdName(inName)
            tempOrder.SetProdQuant(inQuant)
            tempOrder.SetOrderCost(inCost)
            tempOrder.SetOrderArrivalDate(inArrival)

            allOrderedProducts.Add(tempOrder)
            Form1.dgvCurrentStock.Rows.Clear()
            FillOrderedProductsTable()
        End If

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Order Added"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Public Sub AddNewInventoryStock(ByVal inID As String,
                                    ByVal inName As String,
                                    ByVal inQuant As Integer,
                                    ByVal inPrice As Decimal,
                                    ByVal inLocation As String)
        If InventoryShown = True Then
            Dim tempInventoryStock As New InventoryStock
            tempInventoryStock.SetProdID(inID)
            tempInventoryStock.SetProdName(inName)
            tempInventoryStock.SetProdQuant(inQuant)
            tempInventoryStock.SetProdPrice(inPrice)
            tempInventoryStock.SetStockLocation(inLocation)

            allInventoryStock.Add(tempInventoryStock)
            Form1.dgvCurrentStock.Rows.Clear()
            FillInventoryTable()
        End If

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Inventory Product Added"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub
    Public Sub AddNewSoldOutStock(ByVal inID As String, ByVal inName As String, ByVal inRestockCost As Decimal, ByVal inRestockAmount As String, ByVal inSupplier As String)
        If SoldOutShown = True Then
            Dim tempSoldOutStock As New SoldOutStock
            tempSoldOutStock.SetProdID(inID)
            tempSoldOutStock.SetProdName(inName)
            tempSoldOutStock.SetRestockPrice(inRestockCost)
            tempSoldOutStock.SetRestockAmount(inRestockAmount)
            tempSoldOutStock.SetSupplier(inSupplier)

            allSoldOutStock.Add(tempSoldOutStock)
            Form1.dgvCurrentStock.Rows.Clear()
            FillSoldOutStock()
        End If

        Dim Print As String
        Print = currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Inventory Product Added"
        IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

    End Sub

    Public Sub FillShelfTable()
        For looper = 0 To allShelfProducts.Count - 1
            Form1.dgvCurrentStock.Rows.Add()
            Form1.dgvCurrentStock.Item(0, looper).Value = allShelfProducts(looper).GetProdID
            Form1.dgvCurrentStock.Item(1, looper).Value = allShelfProducts(looper).GetProdName
            Form1.dgvCurrentStock.Item(2, looper).Value = allShelfProducts(looper).GetProdAmount
            Form1.dgvCurrentStock.Item(3, looper).Value = ("£" & allShelfProducts(looper).GetProdPrice)
            Form1.dgvCurrentStock.Item(4, looper).Value = allShelfProducts(looper).GetProdIsle
        Next

        ShelfShown = True
        OrderShown = False
        InventoryShown = False
        SoldOutShown = False

    End Sub
    Public Sub FillOrderedProductsTable()
        For looper = 0 To allOrderedProducts.Count - 1
            Form1.dgvCurrentStock.Rows.Add()
            Form1.dgvCurrentStock.Item(0, looper).Value = allOrderedProducts(looper).GetOrderID
            Form1.dgvCurrentStock.Item(1, looper).Value = allOrderedProducts(looper).GetProdName
            Form1.dgvCurrentStock.Item(2, looper).Value = allOrderedProducts(looper).GetOrderQuant
            Form1.dgvCurrentStock.Item(3, looper).Value = ("£" & allOrderedProducts(looper).GetOrderCost)
            Form1.dgvCurrentStock.Item(4, looper).Value = allOrderedProducts(looper).GetArrivalDate

            ShelfShown = False
            OrderShown = True
            InventoryShown = False
            SoldOutShown = False

        Next
    End Sub
    Public Sub FillInventoryTable()
        For looper = 0 To allInventoryStock.Count - 1
            Form1.dgvCurrentStock.Rows.Add()
            Form1.dgvCurrentStock.Item(0, looper).Value = allInventoryStock(looper).GetProdID
            Form1.dgvCurrentStock.Item(1, looper).Value = allInventoryStock(looper).GetProdName
            Form1.dgvCurrentStock.Item(2, looper).Value = allInventoryStock(looper).GetQuantity
            Form1.dgvCurrentStock.Item(3, looper).Value = ("£" & allInventoryStock(looper).GetPrice)
            Form1.dgvCurrentStock.Item(4, looper).Value = allInventoryStock(looper).GetStockLocation

            ShelfShown = False
            OrderShown = False
            InventoryShown = True
            SoldOutShown = False

        Next
    End Sub
    Public Sub FillSoldOutStock()
        For looper = 0 To allSoldOutStock.Count - 1
            Form1.dgvCurrentStock.Rows.Add()
            Form1.dgvCurrentStock.Item(0, looper).Value = allSoldOutStock(looper).GetProdID
            Form1.dgvCurrentStock.Item(1, looper).Value = allSoldOutStock(looper).GetProdName
            Form1.dgvCurrentStock.Item(2, looper).Value = ("£" & allSoldOutStock(looper).GetRestockCost)
            Form1.dgvCurrentStock.Item(3, looper).Value = allSoldOutStock(looper).GetRestockAmount
            Form1.dgvCurrentStock.Item(4, looper).Value = allSoldOutStock(looper).GetSupplier

            ShelfShown = False
            OrderShown = False
            InventoryShown = False
            SoldOutShown = True

        Next
    End Sub

    Public Sub FillAlltblShelfStock()
        For looper = 0 To allShelfProducts.Count - 1
            AllTablesForm.dgvShelfStock.Rows.Add()
            AllTablesForm.dgvShelfStock.Item(0, looper).Value = allShelfProducts(looper).GetProdID
            AllTablesForm.dgvShelfStock.Item(1, looper).Value = allShelfProducts(looper).GetProdName
            AllTablesForm.dgvShelfStock.Item(2, looper).Value = allShelfProducts(looper).GetProdAmount
            AllTablesForm.dgvShelfStock.Item(3, looper).Value = ("£" & allShelfProducts(looper).GetProdPrice)
            AllTablesForm.dgvShelfStock.Item(4, looper).Value = allShelfProducts(looper).GetProdIsle

        Next
    End Sub
    Public Sub FillAlltblOrderedStock()
        For looper = 0 To allOrderedProducts.Count - 1
            AllTablesForm.dgvOrderedStock.Rows.Add()
            AllTablesForm.dgvOrderedStock.Item(0, looper).Value = allOrderedProducts(looper).GetOrderID
            AllTablesForm.dgvOrderedStock.Item(1, looper).Value = allOrderedProducts(looper).GetProdName
            AllTablesForm.dgvOrderedStock.Item(2, looper).Value = allOrderedProducts(looper).GetOrderQuant
            AllTablesForm.dgvOrderedStock.Item(3, looper).Value = ("£" & allOrderedProducts(looper).GetOrderCost)
            AllTablesForm.dgvOrderedStock.Item(4, looper).Value = allOrderedProducts(looper).GetArrivalDate
        Next
    End Sub
    Public Sub FillAlltblInventoryStock()
        For looper = 0 To allInventoryStock.Count - 1
            AllTablesForm.dgvInventoryStock.Rows.Add()
            AllTablesForm.dgvInventoryStock.Item(0, looper).Value = allInventoryStock(looper).GetProdID
            AllTablesForm.dgvInventoryStock.Item(1, looper).Value = allInventoryStock(looper).GetProdName
            AllTablesForm.dgvInventoryStock.Item(2, looper).Value = allInventoryStock(looper).GetQuantity
            AllTablesForm.dgvInventoryStock.Item(3, looper).Value = ("£" & allInventoryStock(looper).GetPrice)
            AllTablesForm.dgvInventoryStock.Item(4, looper).Value = allInventoryStock(looper).GetStockLocation
        Next
    End Sub
    Public Sub FillAlltblSoldOutStock()
        For looper = 0 To allSoldOutStock.Count - 1
            AllTablesForm.dgvSoldOutStock.Rows.Add()
            AllTablesForm.dgvSoldOutStock.Item(0, looper).Value = allSoldOutStock(looper).GetProdID
            AllTablesForm.dgvSoldOutStock.Item(1, looper).Value = allSoldOutStock(looper).GetProdName
            AllTablesForm.dgvSoldOutStock.Item(2, looper).Value = ("£" & allSoldOutStock(looper).GetRestockCost)
            AllTablesForm.dgvSoldOutStock.Item(3, looper).Value = allSoldOutStock(looper).GetRestockAmount
            AllTablesForm.dgvSoldOutStock.Item(4, looper).Value = allSoldOutStock(looper).GetSupplier
        Next
    End Sub
    Public Sub FillOrderByCombo()
        Form1.OrderByCombo.Items.Clear()

        If ShelfShown = True Then
            Form1.OrderByCombo.Items.Add("Product Name")
            Form1.OrderByCombo.Items.Add("Quantity")
            Form1.OrderByCombo.Items.Add("Price")
            Form1.OrderByCombo.Items.Add("Isle")
        End If

        If OrderShown = True Then
            Form1.OrderByCombo.Items.Add("Product Name")
            Form1.OrderByCombo.Items.Add("Order Cost")
            Form1.OrderByCombo.Items.Add("Order Quantity")
            Form1.OrderByCombo.Items.Add("Arrival Date")
        End If

        If InventoryShown = True Then
            Form1.OrderByCombo.Items.Add("Product Name")
            Form1.OrderByCombo.Items.Add("Quantity")
            Form1.OrderByCombo.Items.Add("Price")
            Form1.OrderByCombo.Items.Add("Stock Location")
        End If

        If SoldOutShown = True Then
            Form1.OrderByCombo.Items.Add("Product Name")
            Form1.OrderByCombo.Items.Add("Restock Cost")
            Form1.OrderByCombo.Items.Add("Restock Amount")
            Form1.OrderByCombo.Items.Add("Supplier")
        End If
    End Sub
    'Order By Ascending
    Public Sub AscShelfTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdName > allShelfProducts(looper2 + 1).GetProdName Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Quantity" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdAmount > allShelfProducts(looper2 + 1).GetProdAmount Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Price" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdPrice > allShelfProducts(looper2 + 1).GetProdPrice Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Isle" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdIsle > allShelfProducts(looper2 + 1).GetProdIsle Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        End If
    End Sub
    Public Sub AscOrdersTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If allOrderedProducts(looper2).GetProdName > allOrderedProducts(looper2 + 1).GetProdName Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Order Cost" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If allOrderedProducts(looper2).GetOrderCost > allOrderedProducts(looper2 + 1).GetOrderCost Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Order Quantity" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If allOrderedProducts(looper2).GetOrderQuant > allOrderedProducts(looper2 + 1).GetOrderQuant Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Arrival Date" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If Date.Parse(allOrderedProducts(looper2).GetArrivalDate) > Date.Parse(allOrderedProducts(looper2 + 1).GetArrivalDate) Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        End If

    End Sub
    Public Sub AscInventoryTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetProdName > allInventoryStock(looper2 + 1).GetProdName Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Price" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetPrice > allInventoryStock(looper2 + 1).GetPrice Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Quantity" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetQuantity > allInventoryStock(looper2 + 1).GetQuantity Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Stock Location" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetStockLocation > allInventoryStock(looper2 + 1).GetStockLocation Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        End If

    End Sub
    Public Sub AscSoldOutTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetProdName > allSoldOutStock(looper2 + 1).GetProdName Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Restock Amount" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetRestockAmount > allSoldOutStock(looper2 + 1).GetRestockAmount Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Restock Cost" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetRestockCost > allSoldOutStock(looper2 + 1).GetRestockCost Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Supplier" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetSupplier > allSoldOutStock(looper2 + 1).GetSupplier Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        End If
    End Sub
    'Order By Descending
    Public Sub DescShelfTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdName < allShelfProducts(looper2 + 1).GetProdName Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Quantity" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdAmount < allShelfProducts(looper2 + 1).GetProdAmount Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Price" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdPrice < allShelfProducts(looper2 + 1).GetProdPrice Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Isle" Then
            For looper1 = 0 To allShelfProducts.Count - 2
                For looper2 = 0 To allShelfProducts.Count - 2
                    If allShelfProducts(looper2).GetProdIsle < allShelfProducts(looper2 + 1).GetProdIsle Then

                        temp = allShelfProducts(looper2 + 1).GetProdName
                        allShelfProducts(looper2 + 1).SetProdName(allShelfProducts(looper2).GetProdName)
                        allShelfProducts(looper2).SetProdName(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdID
                        allShelfProducts(looper2 + 1).SetProdID(allShelfProducts(looper2).GetProdID)
                        allShelfProducts(looper2).SetProdID(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdIsle
                        allShelfProducts(looper2 + 1).SetProdIsle(allShelfProducts(looper2).GetProdIsle)
                        allShelfProducts(looper2).SetProdIsle(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdAmount
                        allShelfProducts(looper2 + 1).SetProdAmount(allShelfProducts(looper2).GetProdAmount)
                        allShelfProducts(looper2).SetProdAmount(temp)

                        temp = allShelfProducts(looper2 + 1).GetProdPrice
                        allShelfProducts(looper2 + 1).SetProdPrice(allShelfProducts(looper2).GetProdPrice)
                        allShelfProducts(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillShelfTable()
                    End If
                Next
            Next
        End If
    End Sub
    Public Sub DescOrdersTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If allOrderedProducts(looper2).GetProdName < allOrderedProducts(looper2 + 1).GetProdName Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Order Cost" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If allOrderedProducts(looper2).GetOrderCost < allOrderedProducts(looper2 + 1).GetOrderCost Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Order Quantity" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If allOrderedProducts(looper2).GetOrderQuant < allOrderedProducts(looper2 + 1).GetOrderQuant Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Arrival Date" Then
            For looper1 = 0 To allOrderedProducts.Count - 2
                For looper2 = 0 To allOrderedProducts.Count - 2
                    If Date.Parse(allOrderedProducts(looper2).GetArrivalDate) < Date.Parse(allOrderedProducts(looper2 + 1).GetArrivalDate) Then

                        temp = allOrderedProducts(looper2 + 1).GetProdName
                        allOrderedProducts(looper2 + 1).SetProdName(allOrderedProducts(looper2).GetProdName)
                        allOrderedProducts(looper2).SetProdName(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderID
                        allOrderedProducts(looper2 + 1).SetOrderID(allOrderedProducts(looper2).GetOrderID)
                        allOrderedProducts(looper2).SetOrderID(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderQuant
                        allOrderedProducts(looper2 + 1).SetProdQuant(allOrderedProducts(looper2).GetOrderQuant)
                        allOrderedProducts(looper2).SetProdQuant(temp)

                        temp = allOrderedProducts(looper2 + 1).GetOrderCost
                        allOrderedProducts(looper2 + 1).SetOrderCost(allOrderedProducts(looper2).GetOrderCost)
                        allOrderedProducts(looper2).SetOrderCost(temp)

                        temp = allOrderedProducts(looper2 + 1).GetArrivalDate
                        allOrderedProducts(looper2 + 1).SetOrderArrivalDate(allOrderedProducts(looper2).GetArrivalDate)
                        allOrderedProducts(looper2).SetOrderArrivalDate(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillOrderedProductsTable()
                    End If
                Next
            Next
        End If
    End Sub
    Public Sub DescInventoryTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetProdName < allInventoryStock(looper2 + 1).GetProdName Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Price" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetPrice < allInventoryStock(looper2 + 1).GetPrice Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Quantity" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetQuantity < allInventoryStock(looper2 + 1).GetQuantity Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Stock Location" Then
            For looper1 = 0 To allInventoryStock.Count - 2
                For looper2 = 0 To allInventoryStock.Count - 2
                    If allInventoryStock(looper2).GetStockLocation < allInventoryStock(looper2 + 1).GetStockLocation Then

                        temp = allInventoryStock(looper2 + 1).GetProdName
                        allInventoryStock(looper2 + 1).SetProdName(allInventoryStock(looper2).GetProdName)
                        allInventoryStock(looper2).SetProdName(temp)

                        temp = allInventoryStock(looper2 + 1).GetProdID
                        allInventoryStock(looper2 + 1).SetProdID(allInventoryStock(looper2).GetProdID)
                        allInventoryStock(looper2).SetProdID(temp)

                        temp = allInventoryStock(looper2 + 1).GetQuantity
                        allInventoryStock(looper2 + 1).SetProdQuant(allInventoryStock(looper2).GetQuantity)
                        allInventoryStock(looper2).SetProdQuant(temp)

                        temp = allInventoryStock(looper2 + 1).GetStockLocation
                        allInventoryStock(looper2 + 1).SetStockLocation(allInventoryStock(looper2).GetStockLocation)
                        allInventoryStock(looper2).SetStockLocation(temp)

                        temp = allInventoryStock(looper2 + 1).GetPrice
                        allInventoryStock(looper2 + 1).SetProdPrice(allInventoryStock(looper2).GetPrice)
                        allInventoryStock(looper2).SetProdPrice(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillInventoryTable()
                    End If
                Next
            Next
        End If
    End Sub
    Public Sub DescSoldOutTable()
        Dim temp As String
        If Form1.OrderByCombo.SelectedItem = "Product Name" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetProdName < allSoldOutStock(looper2 + 1).GetProdName Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Restock Amount" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetRestockAmount < allSoldOutStock(looper2 + 1).GetRestockAmount Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Restock Cost" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetRestockCost < allSoldOutStock(looper2 + 1).GetRestockCost Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        ElseIf Form1.OrderByCombo.SelectedItem = "Supplier" Then
            For looper1 = 0 To allSoldOutStock.Count - 2
                For looper2 = 0 To allSoldOutStock.Count - 2
                    If allSoldOutStock(looper2).GetSupplier < allSoldOutStock(looper2 + 1).GetSupplier Then

                        temp = allSoldOutStock(looper2 + 1).GetProdName
                        allSoldOutStock(looper2 + 1).SetProdName(allSoldOutStock(looper2).GetProdName)
                        allSoldOutStock(looper2).SetProdName(temp)

                        temp = allSoldOutStock(looper2 + 1).GetProdID
                        allSoldOutStock(looper2 + 1).SetProdID(allSoldOutStock(looper2).GetProdID)
                        allSoldOutStock(looper2).SetProdID(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockAmount
                        allSoldOutStock(looper2 + 1).SetRestockAmount(allSoldOutStock(looper2).GetRestockAmount)
                        allSoldOutStock(looper2).SetRestockAmount(temp)

                        temp = allSoldOutStock(looper2 + 1).GetRestockCost
                        allSoldOutStock(looper2 + 1).SetRestockPrice(allSoldOutStock(looper2).GetRestockCost)
                        allSoldOutStock(looper2).SetRestockPrice(temp)

                        temp = allSoldOutStock(looper2 + 1).GetSupplier
                        allSoldOutStock(looper2 + 1).SetSupplier(allSoldOutStock(looper2).GetSupplier)
                        allSoldOutStock(looper2).SetSupplier(temp)

                        Form1.dgvCurrentStock.Rows.Clear()
                        FillSoldOutStock()
                    End If
                Next
            Next
        End If
    End Sub

    Public Sub SearchShelfStockName()
        Dim searchText As String = AllTablesForm.ShelfStockSearchBar.Text.Trim().ToLower
        AllTablesForm.dgvShelfStock.Rows.Clear()

        If searchText = "" Then
            For looper = 0 To allShelfProducts.Count - 1
                AllTablesForm.dgvShelfStock.Rows.Add()
                AllTablesForm.dgvShelfStock.Item(0, looper).Value = allShelfProducts(looper).GetProdID
                AllTablesForm.dgvShelfStock.Item(1, looper).Value = allShelfProducts(looper).GetProdName
                AllTablesForm.dgvShelfStock.Item(2, looper).Value = allShelfProducts(looper).GetProdAmount
                AllTablesForm.dgvShelfStock.Item(3, looper).Value = allShelfProducts(looper).GetProdPrice
                AllTablesForm.dgvShelfStock.Item(4, looper).Value = allShelfProducts(looper).GetProdIsle
            Next
            Exit Sub
        End If

        Dim rowIndex As Integer = 0
        For Each shelfProd In allShelfProducts
            If shelfProd.GetProdName.ToLower().Contains(searchText) Then
                AllTablesForm.dgvShelfStock.Rows.Add()
                AllTablesForm.dgvShelfStock.Item(0, rowIndex).Value = shelfProd.GetProdID
                AllTablesForm.dgvShelfStock.Item(1, rowIndex).Value = shelfProd.GetProdName
                AllTablesForm.dgvShelfStock.Item(2, rowIndex).Value = shelfProd.GetProdAmount
                AllTablesForm.dgvShelfStock.Item(3, rowIndex).Value = "£" & shelfProd.GetProdPrice
                AllTablesForm.dgvShelfStock.Item(4, rowIndex).Value = shelfProd.GetProdIsle
                rowIndex += 1
            End If
        Next
    End Sub
    Public Sub SearchOrdersName()
        Dim searchText As String = AllTablesForm.OrdersSearchBar.Text.Trim().ToLower
        AllTablesForm.dgvOrderedStock.Rows.Clear()

        If searchText = "" Then
            For looper = 0 To allOrderedProducts.Count - 1
                AllTablesForm.dgvOrderedStock.Rows.Add()
                AllTablesForm.dgvOrderedStock.Item(0, looper).Value = allOrderedProducts(looper).GetOrderID
                AllTablesForm.dgvOrderedStock.Item(1, looper).Value = allOrderedProducts(looper).GetProdName
                AllTablesForm.dgvOrderedStock.Item(2, looper).Value = allOrderedProducts(looper).GetOrderQuant
                AllTablesForm.dgvOrderedStock.Item(3, looper).Value = allOrderedProducts(looper).GetOrderCost
                AllTablesForm.dgvOrderedStock.Item(4, looper).Value = allOrderedProducts(looper).GetArrivalDate
            Next
            Exit Sub
        End If

        Dim rowIndex As Integer = 0
        For Each order In allOrderedProducts
            If order.GetProdName.ToLower().Contains(searchText) Then
                AllTablesForm.dgvOrderedStock.Rows.Add()
                AllTablesForm.dgvOrderedStock.Item(0, rowIndex).Value = order.GetOrderID
                AllTablesForm.dgvOrderedStock.Item(1, rowIndex).Value = order.GetProdName
                AllTablesForm.dgvOrderedStock.Item(2, rowIndex).Value = order.GetOrderQuant
                AllTablesForm.dgvOrderedStock.Item(3, rowIndex).Value = "£" & order.GetOrderCost
                AllTablesForm.dgvOrderedStock.Item(4, rowIndex).Value = order.GetArrivalDate
                rowIndex += 1
            End If
        Next
    End Sub
    Public Sub SearchInventoryStockName()
        Dim searchText As String = AllTablesForm.InventorySearchBar.Text.Trim().ToLower
        AllTablesForm.dgvInventoryStock.Rows.Clear()

        If searchText = "" Then
            For looper = 0 To allInventoryStock.Count - 1
                AllTablesForm.dgvInventoryStock.Rows.Add()
                AllTablesForm.dgvInventoryStock.Item(0, looper).Value = allInventoryStock(looper).GetProdID
                AllTablesForm.dgvInventoryStock.Item(1, looper).Value = allInventoryStock(looper).GetProdName
                AllTablesForm.dgvInventoryStock.Item(2, looper).Value = allInventoryStock(looper).GetQuantity
                AllTablesForm.dgvInventoryStock.Item(3, looper).Value = allInventoryStock(looper).GetPrice
                AllTablesForm.dgvInventoryStock.Item(4, looper).Value = allInventoryStock(looper).GetStockLocation
            Next
            Exit Sub
        End If

        Dim rowIndex As Integer = 0
        For Each inventoryprod In allInventoryStock
            If inventoryprod.GetProdName.ToLower().Contains(searchText) Then
                AllTablesForm.dgvInventoryStock.Rows.Add()
                AllTablesForm.dgvInventoryStock.Item(0, rowIndex).Value = inventoryprod.GetProdID
                AllTablesForm.dgvInventoryStock.Item(1, rowIndex).Value = inventoryprod.GetProdName
                AllTablesForm.dgvInventoryStock.Item(2, rowIndex).Value = inventoryprod.GetQuantity
                AllTablesForm.dgvInventoryStock.Item(3, rowIndex).Value = "£" & inventoryprod.GetPrice
                AllTablesForm.dgvInventoryStock.Item(4, rowIndex).Value = inventoryprod.GetStockLocation
                rowIndex += 1
            End If
        Next
    End Sub
    Public Sub SearchSoldOutStockName()
        Dim searchText As String = AllTablesForm.SoldOutSearchBar.Text.Trim().ToLower
        AllTablesForm.dgvSoldOutStock.Rows.Clear()

        If searchText = "" Then
            For looper = 0 To allSoldOutStock.Count - 1
                AllTablesForm.dgvSoldOutStock.Rows.Add()
                AllTablesForm.dgvSoldOutStock.Item(0, looper).Value = allSoldOutStock(looper).GetProdID
                AllTablesForm.dgvSoldOutStock.Item(0, looper).Value = allSoldOutStock(looper).GetProdName
                AllTablesForm.dgvSoldOutStock.Item(0, looper).Value = allSoldOutStock(looper).GetRestockAmount
                AllTablesForm.dgvSoldOutStock.Item(0, looper).Value = allSoldOutStock(looper).GetRestockCost
                AllTablesForm.dgvSoldOutStock.Item(0, looper).Value = allSoldOutStock(looper).GetSupplier
            Next
            Exit Sub
        End If

        Dim rowIndex As Integer = 0
        For Each soldoutprod In allSoldOutStock
            If soldoutprod.GetProdName.ToLower().Contains(searchText) Then
                AllTablesForm.dgvSoldOutStock.Rows.Add()
                AllTablesForm.dgvSoldOutStock.Item(0, rowIndex).Value = soldoutprod.GetProdID
                AllTablesForm.dgvSoldOutStock.Item(1, rowIndex).Value = soldoutprod.GetProdName
                AllTablesForm.dgvSoldOutStock.Item(2, rowIndex).Value = soldoutprod.GetRestockAmount
                AllTablesForm.dgvSoldOutStock.Item(3, rowIndex).Value = "£" & soldoutprod.GetRestockCost
                AllTablesForm.dgvSoldOutStock.Item(4, rowIndex).Value = soldoutprod.GetSupplier
                rowIndex += 1
            End If
        Next
    End Sub
End Class

