Public Class Products
    'Private theShelfProduct As Products
    Private ProdID As String
    Private ProdName As String
    Private ProdAmount As Integer
    Private ProdPrice As Decimal
    Private ProdIsle As Integer


    '---------------Setters----------------
    Public Sub SetProdID(ByVal inProduct As String)
        Me.ProdID = inProduct
    End Sub
    Public Sub SetProdName(ByVal inProduct As String)
        Me.ProdName = inProduct
    End Sub
    Public Sub SetProdAmount(ByVal inProduct As Integer)
        Me.ProdAmount = inProduct
    End Sub
    Public Sub SetProdPrice(ByVal inProduct As Decimal)
        Me.ProdPrice = inProduct
    End Sub
    Public Sub SetProdIsle(ByVal inIsle As Integer)
        Me.ProdIsle = inIsle
    End Sub


    '---------------Getters-------------------
    'Public Function GetTheShelfProduct() As Products
    '    Return Me.theShelfProduct
    'End Function
    Public Function GetProdID() As String
        Return Me.ProdID
    End Function
    Public Function GetProdName() As String
        Return Me.ProdName
    End Function
    Public Function GetProdAmount() As Integer
        Return Me.ProdAmount
    End Function
    Public Function GetProdPrice() As Decimal
        Return Me.ProdPrice
    End Function
    Public Function GetProdIsle() As Integer
        Return Me.ProdIsle
    End Function
End Class
