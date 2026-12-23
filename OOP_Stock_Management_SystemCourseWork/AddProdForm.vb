Public Class AddProdForm
    'Dim MySession As Session
    Private NewShelfProd As Products

    Private Sub ShelfStockConfirmButton_Click(sender As System.Object, e As System.EventArgs) Handles ShelfStockConfirmButton.Click
        'MySession = New Session
        Dim numCount As Integer = 0
        Dim PriceCount As Integer = 0
        Dim IsleCount As Integer = 0

        For looper = 0 To ProdQuantityBox.Text.Length - 1
            If InStr("1234567890", ProdQuantityBox.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To ProdPriceBox.Text.Length - 1
            If InStr("1234567890.", ProdPriceBox.Text(looper)) > 0 Then
                PriceCount += 1
            End If
        Next

        For looper = 0 To ShopIsleBox.Text.Length - 1
            If InStr("1234567890.", ShopIsleBox.Text(looper)) > 0 Then
                IsleCount += 1
            End If
        Next

        If ProdIDBox.Text.Length > 5 Or ProdIDBox.Text.Length < 3 Then
            MsgBox("Invalid Product ID, Length must be < 5 and > 3")
        ElseIf numCount <> ProdQuantityBox.Text.Length Or ProdQuantityBox.Text.Length = 0 Then
            MsgBox("Invalid Quantity, must only include numbers")
        ElseIf PriceCount <> ProdPriceBox.Text.Length Or ProdPriceBox.Text.Length = 0 Then
            MsgBox("Invalid Price, must only include numbers")
        ElseIf IsleCount <> ShopIsleBox.Text.Length Or ShopIsleBox.Text.Length = 0 Then
            MsgBox("Invalid Isle, must only include numbers")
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
                Form1.MySession.AddNewShelfStock(ProdIDBox.Text, ProdNameBox.Text, ProdQuantityBox.Text, ProdPriceBox.Text, ShopIsleBox.Text)
                Form1.MySession.FillDeleteProdCombo()
                If Form1.MySession.QuantShown = True Then
                    Form1.ReloadQuantChart()
                ElseIf Form1.MySession.PriceShown = True Then
                    Form1.ReloadPriceChart()
                End If
            End If
        End If
    End Sub

    Function ConfirmNewProd() As Products
        Return NewShelfProd
    End Function

    Private Sub AddProdForm_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub

End Class