Public Class Verification_Box

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles YesButton.Click
        If Form1.save = True Then
            If Form1.MySession.ShelfShown = True Then
                Form1.MySession.SaveShelfTable()
                MsgBox("Shelf stock table has been saved")
            End If

            If Form1.MySession.OrderShown = True Then
                Form1.MySession.SaveOrderTable()
                MsgBox("Ordered Stock table has been saved")
            End If

            If Form1.MySession.InventoryShown = True Then
                Form1.MySession.SaveInventoryTable()
                MsgBox("Inventory stock table has been saved")
            End If

            If Form1.MySession.SoldOutShown = True Then
                Form1.MySession.SaveSoldOutTable()
                MsgBox("Sold out stock table has been saved")
            End If
            Form1.save = False
        End If

        If Form1.saveall = True Then
            Form1.MySession.SaveShelfTable()
            Form1.MySession.SaveOrderTable()
            Form1.MySession.SaveInventoryTable()
            Form1.MySession.SaveSoldOutTable()
            MsgBox("All tables have been saved")
            Form1.saveall = False
        End If

        If Form1.delprod = True Then
            If Form1.MySession.ShelfShown = True Then
                Form1.MySession.DeleteShelfStock(Form1.DeleteProdCombo.SelectedIndex)
            End If

            If Form1.MySession.OrderShown = True Then
                Form1.MySession.DeleteOrder(Form1.DeleteProdCombo.SelectedIndex)
            End If

            If Form1.MySession.InventoryShown = True Then
                Form1.MySession.DeleteInventoryStock(Form1.DeleteProdCombo.SelectedIndex)
            End If

            If Form1.MySession.SoldOutShown = True Then
                Form1.MySession.DeleteSoldOutStock(Form1.DeleteProdCombo.SelectedIndex)
            End If

            If Form1.MySession.QuantShown = True Then
                Form1.ReloadQuantChart()
            ElseIf Form1.MySession.PriceShown = True Then
                Form1.ReloadPriceChart()
            End If
            Form1.MySession.FillDeleteProdCombo()
        End If
        Me.Close()
    End Sub
    Private Sub NoButton_Click(sender As System.Object, e As System.EventArgs) Handles NoButton.Click
        Form1.saveall = False
        Form1.save = False
        Form1.delprod = False
        Me.Close()
    End Sub
End Class