Public Class SoldOutStock
    Private ProdID As String
    Private ProdName As String
    Private RestockCost As Decimal
    Private restockAmount As Integer
    Private Supplier As String

    ' -------------Setters--------------
    Sub SetProdID(ByVal inProd As String)
        Me.ProdID = inProd
    End Sub
    Sub SetProdName(ByVal inName As String)
        Me.ProdName = inName
    End Sub
    Sub SetRestockPrice(ByVal restockCost As Decimal)
        Me.RestockCost = restockCost
    End Sub
    Sub SetRestockAmount(ByVal inWhouse As String)
        Me.restockAmount = inWhouse
    End Sub
    Sub SetSupplier(ByVal inSupplier As String)
        Me.Supplier = inSupplier
    End Sub

    '------------------Getters-------------------
    Public Function GetProdID() As String
        Return Me.ProdID
    End Function
    Public Function GetProdName() As String
        Return Me.ProdName
    End Function
    Public Function GetRestockCost() As Decimal
        Return Me.RestockCost
    End Function
    Public Function GetRestockAmount() As Integer
        Return Me.restockAmount
    End Function
    Public Function GetSupplier() As String
        Return Me.Supplier
    End Function
End Class
