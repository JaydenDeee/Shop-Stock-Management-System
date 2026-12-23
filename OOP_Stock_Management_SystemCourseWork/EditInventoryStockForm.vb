Public Class EditInventoryStockForm
    Private CurrentInventoryStock As InventoryStock

    Sub DisplayEditWarehouseStockForm(ByRef inProd As InventoryStock)
        CurrentInventoryStock = inProd
        EditProdIDBox.Text = CurrentInventoryStock.GetProdID
        EditProdNameBox.Text = CurrentInventoryStock.GetProdName
        EditProdPriceBox.Text = CurrentInventoryStock.GetPrice
        EditQuantityBox.Text = CurrentInventoryStock.GetQuantity
        EditStockLocationBox.Text = CurrentInventoryStock.GetStockLocation
    End Sub
    Private Sub EditWarehouseStockConfirmButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditWarehouseStockConfirmButton.Click


        Dim numCount As Integer = 0
        Dim PriceCount As Integer = 0

        For looper = 0 To EditQuantityBox.Text.Length - 1
            If InStr("1234567890", EditQuantityBox.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To EditProdPriceBox.Text.Length - 1
            If InStr("1234567890.", EditProdPriceBox.Text(looper)) > 0 Then
                PriceCount += 1
            End If
        Next

        If EditProdIDBox.Text.Length > 5 Or EditProdIDBox.Text.Length < 3 Then
            MsgBox("Invalid Product ID, Length must be < 5 and > 3")
        ElseIf numCount <> EditQuantityBox.Text.Length Or EditQuantityBox.Text.Length = 0 Then
            MsgBox("Invalid Quantity, must only include numbers")
        ElseIf PriceCount <> EditProdPriceBox.Text.Length Or EditProdPriceBox.Text.Length = 0 Then
            MsgBox("Invalid Price, must only include numbers")
        ElseIf EditStockLocationBox.Text.Length <> 3 Then
            MsgBox("Invalid Stock Location, must be 3 characters long")
        Else
            Dim count As Integer = 0
            For looper = 0 To EditProdIDBox.Text.Length - 1
                If InStr("`¬!£$%^&*()_+=-{}[]:@;'~~<>,.?/\|", EditProdIDBox.Text(looper)) > 0 Then
                    count += 1
                End If
            Next

            If count > 0 Then
                MsgBox("Invalid Product ID, Must not include special characters")
            Else
                CurrentInventoryStock.SetProdID(EditProdIDBox.Text)
                CurrentInventoryStock.SetProdName(EditProdNameBox.Text)
                CurrentInventoryStock.SetProdQuant(EditQuantityBox.Text)
                CurrentInventoryStock.SetProdPrice(EditProdPriceBox.Text)
                CurrentInventoryStock.SetStockLocation(EditStockLocationBox.Text)

                Dim Print As String
                Print = Form1.MySession.currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Inventory Product Edited"
                IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

                Form1.dgvCurrentStock.Rows.Clear()
                Form1.MySession.FillInventoryTable()

                If Form1.MySession.QuantShown = True Then
                    Form1.ReloadQuantChart()
                ElseIf Form1.MySession.PriceShown = True Then
                    Form1.ReloadPriceChart()
                End If
                Form1.MySession.FillDeleteProdCombo()
                Me.Close()

            End If
        End If


    End Sub
End Class