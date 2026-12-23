Public Class AllTablesForm
    ' Dim MySession As New Session
    Private Sub dgvSoldOutStock_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvSoldOutStock.CellContentClick

    End Sub

    Private Sub ShelfStockSearchBar_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ShelfStockSearchBar.TextChanged
        Form1.MySession.SearchShelfStockName()
    End Sub

    Private Sub OrdersSearchBar_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OrdersSearchBar.TextChanged
        Form1.MySession.SearchOrdersName()
    End Sub

    Private Sub InventorySearchBar_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InventorySearchBar.TextChanged
        Form1.MySession.SearchInventoryStockName()
    End Sub

    Private Sub SoldOutSearchBar_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SoldOutSearchBar.TextChanged
        Form1.MySession.SearchSoldOutStockName()
    End Sub
End Class