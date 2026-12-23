Public Class AddOrderForm
    Private NewOrder As Ordered_Products
    Private Sub AddOrderConfirmButton_Click(sender As System.Object, e As System.EventArgs) Handles AddOrderConfirmButton.Click
        Dim numCount As Integer = 0
        Dim PriceCount As Integer = 0
        Dim IsleCount As Integer = 0
        Dim parsedDate As Date
        Dim validdate As Boolean = False

        For looper = 0 To QuantOrderedBox.Text.Length - 1
            If InStr("1234567890", QuantOrderedBox.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To OrderCostBox.Text.Length - 1
            If InStr("1234567890.", OrderCostBox.Text(looper)) > 0 Then
                PriceCount += 1
            End If
        Next

        If OrderIDBox.Text.Length > 5 Or OrderIDBox.Text.Length < 3 Then
            MsgBox("Invalid Order ID, Length must be < 5 and > 3")
        ElseIf numCount <> QuantOrderedBox.Text.Length Or QuantOrderedBox.Text.Length = 0 Then
            MsgBox("Invalid Quantity, must only include numbers")
        ElseIf PriceCount <> OrderCostBox.Text.Length Or OrderCostBox.Text.Length = 0 Then
            MsgBox("Invalid Order Cost, must only include numbers")
        Else
            If DateTime.TryParseExact(ArrivalDateBox.Text,
                             "dd/MM/yy",
                             Globalization.CultureInfo.InvariantCulture,
                             Globalization.DateTimeStyles.None,
                             parsedDate) Then

                validdate = True

            Else

                MsgBox("Please enter a date in dd/mm/yy format.")
            End If
            Dim count As Integer = 0
            For looper = 0 To OrderIDBox.Text.Length - 1
                If InStr("`¬!£$%^&*()_+=-{}[]:@;'~~<>,.?/\|", OrderIDBox.Text(looper)) > 0 Then
                    count += 1
                End If
            Next
            If count > 0 Then
                MsgBox("Invalid Product ID, Must not include special characters")
            Else
                If validdate = True Then
                    Form1.MySession.AddNewOrder(OrderIDBox.Text, ProductNameBox.Text, QuantOrderedBox.Text, OrderCostBox.Text, ArrivalDateBox.Text)
                    If Form1.MySession.QuantShown = True Then
                        Form1.ReloadQuantChart()
                    ElseIf Form1.MySession.PriceShown = True Then
                        Form1.ReloadPriceChart()
                    End If
                End If
            End If
        End If
        Form1.MySession.FillDeleteProdCombo()
    End Sub
    Private Function ConfirmNewOrder() As Ordered_Products
        Return NewOrder
    End Function
End Class