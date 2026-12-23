Public Class Ordered_Products
    'Private theOrderedProduct As Ordered_Products
    Private OrderID As String
    Private ProdName As String
    Private OrderQuantity As Integer
    Private OrderCost As Decimal
    Private OrderArrivalDate As String

    '-----------Setters--------------
    Public Sub SetOrderID(ByVal inOrderID As String)
        Me.OrderID = inOrderID
    End Sub
    Public Sub SetProdName(ByVal inName As String)
        Me.ProdName = inName
    End Sub
    Public Sub SetProdQuant(ByVal inQuant As Integer)
        Me.OrderQuantity = inQuant
    End Sub
    Public Sub SetOrderCost(ByVal inCost As Decimal)
        Me.OrderCost = inCost
    End Sub
    Public Sub SetOrderArrivalDate(ByVal inDate As String)
        Me.OrderArrivalDate = inDate
    End Sub

    '----------Getters--------------

    Public Function GetOrderID()
        Return Me.OrderID
    End Function
    Public Function GetProdName()
        Return Me.ProdName
    End Function
    Public Function GetOrderQuant()
        Return Me.OrderQuantity
    End Function
    Public Function GetOrderCost()
        Return Me.OrderCost
    End Function
    Public Function GetArrivalDate()
        Return Me.OrderArrivalDate
    End Function
End Class
