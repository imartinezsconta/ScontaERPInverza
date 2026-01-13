Imports Entidades
Imports Datos

Public Class nfaFacturas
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

    Public Sub spFacturasD(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        objnFacturas.spFacturasD(objeFacturas, objeFacturasDetalle)
    End Sub

    Public Sub spFacturasMasivas(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        objnFacturas.spFacturasMasivas(objeFacturas, objeFacturasDetalle)
    End Sub

    Public Sub spFacturasMasivasD(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        objnFacturas.spFacturasMasivasD(objeFacturas, objeFacturasDetalle)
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

    Public Function spfaImprimirFacturasC(IdFactura As Integer) As DataSet
        Return objnFacturas.spfaImprimirFacturasC(IdFactura)
    End Function

    Public Function spfaImprimirFacturasD(IdFactura As Integer) As DataSet
        Return objnFacturas.spfaImprimirFacturasD(IdFactura)
    End Function

End Class
