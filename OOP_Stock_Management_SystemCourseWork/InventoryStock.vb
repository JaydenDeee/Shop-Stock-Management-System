Public Class InventoryStock
    Private ProdID As String
    Private ProdName As String
    Private ProdQuantity As Integer
    Private ProdPrice As Decimal
    Private StockLocation As String

    '----------------Setters------------------

    Public Sub SetProdID(ByVal inID As String)
        Me.ProdID = inID
    End Sub
    Public Sub SetProdName(ByVal inName As String)
        Me.ProdName = inName
    End Sub
    Public Sub SetProdQuant(ByVal inQuant As Integer)
        Me.ProdQuantity = inQuant
    End Sub
    Public Sub SetProdPrice(ByVal inPrice As Decimal)
        Me.ProdPrice = inPrice
    End Sub
    Public Sub SetStockLocation(ByVal inLocation As String)
        Me.StockLocation = inLocation
    End Sub
    '-----------------Getters----------------
    Public Function GetProdID() As String
        Return Me.ProdID
    End Function
    Public Function GetProdName() As String
        Return Me.ProdName
    End Function
    Public Function GetQuantity() As Integer
        Return Me.ProdQuantity
    End Function
    Public Function GetPrice() As Decimal
        Return Me.ProdPrice
    End Function
    Public Function GetStockLocation() As String
        Return Me.StockLocation
    End Function

End Class
