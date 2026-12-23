Public Class AddInventoryStockForm
    Private NewInventoryStock As InventoryStock
    Private Sub AddWarehouseStockConfirmButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddWarehouseStockConfirmButton.Click
        Dim numCount As Integer = 0
        Dim PriceCount As Integer = 0

        For looper = 0 To QuantityBox.Text.Length - 1
            If InStr("1234567890", QuantityBox.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To ProdPriceBox.Text.Length - 1
            If InStr("1234567890.", ProdPriceBox.Text(looper)) > 0 Then
                PriceCount += 1
            End If
        Next

        If ProdIDBox.Text.Length > 5 Or ProdIDBox.Text.Length < 3 Then
            MsgBox("Invalid Product ID, Length must be < 5 and > 3")
        ElseIf numCount <> QuantityBox.Text.Length Or QuantityBox.Text.Length = 0 Then
            MsgBox("Invalid Quantity, must only include numbers")
        ElseIf PriceCount <> ProdPriceBox.Text.Length Or ProdPriceBox.Text.Length = 0 Then
            MsgBox("Invalid Price, must only include numbers")
        ElseIf StockLocationBox.Text.Length <> 3 Then
            MsgBox("Invalid Stock Location, must be 3 characters long")
        Else
            Dim count As Integer = 0
            For looper = 0 To ProdIDBox.Text.Length - 1
                If InStr("`¬!£$%^&*()_+=-{}[]:@;'~~<>,.?/\|", ProdIDBox.Text(looper)) > 0 Then
                    count += 1
                End If
            Next
            If count > 0 Then
                MsgBox("Invalid Product ID, Must not include special characters")
            Else
                Form1.MySession.AddNewInventoryStock(ProdIDBox.Text, ProdNameBox.Text, QuantityBox.Text, ProdPriceBox.Text, StockLocationBox.Text)
                If Form1.MySession.QuantShown = True Then
                    Form1.ReloadQuantChart()
                ElseIf Form1.MySession.PriceShown = True Then
                    Form1.ReloadPriceChart()
                End If
                Form1.MySession.FillDeleteProdCombo()
            End If
        End If


    End Sub
    Private Function ConfirmNewInventoryStock() As InventoryStock
        Return NewInventoryStock
    End Function

    Private Sub AddWarehouseStockForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class