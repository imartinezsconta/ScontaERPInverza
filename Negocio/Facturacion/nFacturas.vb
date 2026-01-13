Imports Entidades
Imports Datos

Public Class nFacturas
    Implements IDisposable
    Dim objnFacturas As New dfaFacturas

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnFacturas IsNot Nothing Then
            objnFacturas.Dispose()
            objnFacturas = Nothing
        End If
    End Sub

    Public Sub spFacturas(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        objnFacturas.spFacturas(objeFacturas, objeFacturasDetalle)
    End Sub

    Public Sub spAplicarFacturas(IdEmp As Integer, IdFactura As String, um As String)
        objnFacturas.spAplicarFacturas(IdEmp, IdFactura, um)
    End Sub

    Public Sub AnularFacturas(IdFacturas As String, uc As String, um As String)
        objnFacturas.AnularFacturas(IdFacturas, uc, um)
    End Sub

    Public Sub spDesaplicaFacturas(IdEmp As Integer, IdFactura As String, um As String)
        objnFacturas.spDesaplicaFacturas(IdEmp, IdFactura, um)
    End Sub

End Class
