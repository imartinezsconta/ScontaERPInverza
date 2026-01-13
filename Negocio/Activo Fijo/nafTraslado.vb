Imports Datos
Imports Entidades
Public Class nafTraslado
    Dim objnafTraslado As New dafTraslado

    Public Sub spafTraslado(ByVal objeafTraslado As eTrasladoAF, ByVal objeafTrasladoDetalle As eTrasladoDetalleAF)
        objnafTraslado.spafTraslado(objeafTraslado, objeafTrasladoDetalle)
    End Sub
End Class
