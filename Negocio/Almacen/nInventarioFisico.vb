Imports Datos
Imports Entidades

Public Class nInventarioFisico
    Dim objnIF As New dInventarioFisico

    Public Sub spciInventarioFisico(objIF As eInventarioFisico, objIFD As eInventarioFisicoDetalle)
        objnIF.spciInventarioFisico(objIF, objIFD)
    End Sub
End Class
