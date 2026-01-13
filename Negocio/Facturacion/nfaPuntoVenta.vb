Imports Entidades
Imports Datos

Public Class nfaPuntoVenta
    Dim dcaPuntoVenta As New dfaPuntoVenta

    Public Sub spcaPuntoVenta(objecaPV As efaPuntoVenta)
        dcaPuntoVenta.spcaPuntoVenta(objecaPV)
    End Sub
End Class
