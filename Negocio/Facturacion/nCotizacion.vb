Imports Entidades
Imports Datos

Public Class nCotizacion
    Implements IDisposable
    Dim objnCotizacion As New dfaCotizacion

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnCotizacion IsNot Nothing Then
            objnCotizacion.Dispose()
            objnCotizacion = Nothing
        End If
    End Sub

    Public Sub spCotizacion(objeCotizacion As efaCotizacion, objeCotizacionDetalle As efaCotizacionDetalle)
        objnCotizacion.spfaCotizacion(objeCotizacion, objeCotizacionDetalle)
    End Sub

    Public Sub spCotizacionD(objeCotizacion As efaCotizacion, objeCotizacionDetalle As efaCotizacionDetalle)
        objnCotizacion.spCotizacionD(objeCotizacion, objeCotizacionDetalle)
    End Sub

    Public Sub spfaCopiarCotizacion(IdEmp As Integer, IdCotizacion As String, IdCotizacionNueva As String, Fecha As Date, uc As String, Descripcion As String)
        objnCotizacion.spfaCopiarCotizacion(IdEmp, IdCotizacion, IdCotizacionNueva, Fecha, uc, Descripcion)
    End Sub

    'Public Sub spAplicarFacturas(IdEmp As Integer, IdFactura As String, um As String)
    '    objnFacturas.spAplicarFacturas(IdEmp, IdFactura, um)
    'End Sub

    'Public Sub AnularFacturas(IdFacturas As String, uc As String, um As String)
    '    objnFacturas.AnularFacturas(IdFacturas, uc, um)
    'End Sub

    'Public Sub spDesaplicaFacturas(IdEmp As Integer, IdFactura As String, um As String)
    '    objnFacturas.spDesaplicaFacturas(IdEmp, IdFactura, um)
    'End Sub

End Class
