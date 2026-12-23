Public Class EditProdForm
    Private CurrentShelfProd As Products


    Sub DisplayEditProdForm(ByRef theProd As Products)
        CurrentShelfProd = theProd
        EditProdIDBox.Text = CurrentShelfProd.GetProdID
        EditProdNameBox.Text = CurrentShelfProd.GetProdName
        EditProdQuantityBox.Text = CurrentShelfProd.GetProdAmount
        EditProdPriceBox.Text = CurrentShelfProd.GetProdPrice
        EditShopIsleBox.Text = CurrentShelfProd.GetProdIsle

    End Sub

    Private Sub ShelfStockConfirmButton_Click(sender As System.Object, e As System.EventArgs) Handles ShelfStockConfirmButton.Click
        
        Form1.dgvCurrentStock.Rows.Clear()
        Form1.MySession.FillShelfTable()

        Dim numCount As Integer = 0
        Dim PriceCount As Integer = 0
        Dim IsleCount As Integer = 0

        For looper = 0 To EditProdQuantityBox.Text.Length - 1
            If InStr("1234567890", EditProdQuantityBox.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To EditProdPriceBox.Text.Length - 1
            If InStr("1234567890.", EditProdPriceBox.Text(looper)) > 0 Then
                PriceCount += 1
            End If
        Next

        For looper = 0 To EditShopIsleBox.Text.Length - 1
            If InStr("1234567890.", EditShopIsleBox.Text(looper)) > 0 Then
                IsleCount += 1
            End If
        Next

        If EditProdIDBox.Text.Length > 5 Or EditProdIDBox.Text.Length < 3 Then
            MsgBox("Invalid Product ID, Length must be < 5 and > 3")

        ElseIf numCount <> EditProdQuantityBox.Text.Length Or EditProdQuantityBox.Text.Length = 0 Then
            MsgBox("Invalid Quantity, must only include numbers")

        ElseIf PriceCount <> EditProdPriceBox.Text.Length Or EditProdPriceBox.Text.Length = 0 Then
            MsgBox("Invalid Price, must only include numbers")

        ElseIf IsleCount <> EditShopIsleBox.Text.Length Or EditShopIsleBox.Text.Length = 0 Then
            MsgBox("Invalid Isle, must only include numbers")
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
                CurrentShelfProd.SetProdID(EditProdIDBox.Text)
                CurrentShelfProd.SetProdName(EditProdNameBox.Text)
                CurrentShelfProd.SetProdAmount(EditProdQuantityBox.Text)
                CurrentShelfProd.SetProdPrice(EditProdPriceBox.Text)
                CurrentShelfProd.SetProdIsle(EditShopIsleBox.Text)

                Form1.dgvCurrentStock.Rows.Clear()
                Form1.MySession.FillShelfTable()
                Form1.MySession.FillDeleteProdCombo()

                Dim Print As String
                Print = Form1.MySession.currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Shelf Product Edited"
                IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

                If Form1.MySession.QuantShown = True Then
                    Form1.ReloadQuantChart()
                ElseIf Form1.MySession.PriceShown = True Then
                    Form1.ReloadPriceChart()
                End If

                Me.Close()
            End If
        End If
    End Sub

End Class