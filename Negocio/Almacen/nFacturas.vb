Imports Entidades
Imports Datos

Public Class nFacturas
    Implements IDisposable
    Dim objnFacturas As New dFacturas

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnFacturas IsNot Nothing Then
            objnFacturas.Dispose()
            objnFacturas = Nothing
        End If
    End Sub

    Public Sub spFacturas(objeFacturas As eFacturas, objeFacturasDetalle As eFacturasDetalle)
        objnFacturas.spFacturas(objeFacturas, objeFacturasDetalle)
    End Sub

    Public Sub spAplicarFacturas(IdFactura As String, um As String)
        objnFacturas.spAplicarFacturas(IdFactura, um)
    End Sub

    Public Sub AnularFacturas(IdFacturas As String, uc As String, um As String)
        objnFacturas.AnularFacturas(IdFacturas, uc, um)
    End Sub

    Public Sub spDesaplicaFacturas(IdFactura As String, um As String)
        objnFacturas.spDesaplicaFacturas(IdFactura, um)
    End Sub

End Class
