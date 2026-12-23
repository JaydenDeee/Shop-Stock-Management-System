Public Class EditOrderForm
    Private CurrentOrder As Ordered_Products
    Sub DisplayEditOrderForm(ByRef InOrder As Ordered_Products)
        CurrentOrder = InOrder
        EditOrderIDBox.Text = CurrentOrder.GetOrderID
        EditProdNameBox.Text = CurrentOrder.GetProdName
        EditOrderQuantityBox.Text = CurrentOrder.GetOrderQuant
        EditOrderCostBox.Text = CurrentOrder.GetOrderCost
        EditArrivalDateBox.Text = CurrentOrder.GetArrivalDate
    End Sub

    Private Sub OrderedStockConfirmButton_Click(sender As System.Object, e As System.EventArgs) Handles OrderedStockConfirmButton.Click
        Dim numCount As Integer = 0
        Dim PriceCount As Integer = 0
        Dim IsleCount As Integer = 0
        Dim parsedDate As Date
        Dim validdate As Boolean = False

        For looper = 0 To EditOrderQuantityBox.Text.Length - 1
            If InStr("1234567890", EditOrderQuantityBox.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To EditOrderCostBox.Text.Length - 1
            If InStr("1234567890.", EditOrderCostBox.Text(looper)) > 0 Then
                PriceCount += 1
            End If
        Next

        If EditOrderIDBox.Text.Length > 5 Or EditOrderIDBox.Text.Length < 3 Then
            MsgBox("Invalid Order ID, Length must be < 5 and > 3")
        ElseIf numCount <> EditOrderQuantityBox.Text.Length Or EditOrderQuantityBox.Text.Length = 0 Then
            MsgBox("Invalid Quantity, must only include numbers")
        ElseIf PriceCount <> EditOrderCostBox.Text.Length Or EditOrderCostBox.Text.Length = 0 Then
            MsgBox("Invalid Order Cost, must only include numbers")
        Else
            If DateTime.TryParseExact(EditArrivalDateBox.Text,
                             "dd/MM/yy",
                             Globalization.CultureInfo.InvariantCulture,
                             Globalization.DateTimeStyles.None,
                             parsedDate) Then

                validdate = True

            Else

                MsgBox("Please enter a date in dd/mm/yy format.")
            End If
            Dim count As Integer = 0
            For looper = 0 To EditOrderIDBox.Text.Length - 1
                If InStr("`¬!£$%^&*()_+=-{}[]:@;'~~<>,.?/\|", EditOrderIDBox.Text(looper)) > 0 Then
                    count += 1
                End If
            Next
            If count > 0 Then
                MsgBox("Invalid Product ID, Must not include special characters")
            Else
                If validdate = True Then
                    Form1.MySession.FillDeleteProdCombo()
                    CurrentOrder.SetOrderID(EditOrderIDBox.Text)
                    CurrentOrder.SetProdName(EditProdNameBox.Text)
                    CurrentOrder.SetProdQuant(EditOrderQuantityBox.Text)
                    CurrentOrder.SetOrderCost(EditOrderCostBox.Text)
                    CurrentOrder.SetOrderArrivalDate(EditArrivalDateBox.Text)

                    Form1.dgvCurrentStock.Rows.Clear()
                    Form1.MySession.FillOrderedProductsTable()

                    Dim Print As String
                    Print = Form1.MySession.currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Order Edited"
                    IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

                    If Form1.MySession.QuantShown = True Then
                        Form1.ReloadQuantChart()
                    ElseIf Form1.MySession.PriceShown = True Then
                        Form1.ReloadPriceChart()
                    End If
                    Me.Close()
                End If
            End If
        End If

    End Sub
End Class