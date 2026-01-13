Imports Entidades
Imports Datos

Public Class nDetalleGastosPoliza
    Dim objNDetalleGastosPoliza As New dDetalleGastosPoliza

    Public Sub abciDetalleGastosPoliza(ByVal objEntDetalleGastosPoliza As eDetalleGastosPoliza)
        objNDetalleGastosPoliza.spciDetalleGastosPoliza(objEntDetalleGastosPoliza)
    End Sub

    Public Sub abciTipoGastos(ByVal objEntDetalleGastosPoliza As eDetalleGastosPoliza)
        objNDetalleGastosPoliza.SPMostrarTipoGasto(objEntDetalleGastosPoliza)
    End Sub
End Class
