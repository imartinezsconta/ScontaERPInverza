Imports Datos
Imports Entidades

Public Class NcaEgresos

    Dim objdcaEgresos As New dcaEgresos

    Public Sub CaEgresos(objecaEgresosPago As ecaEgresosPago)
        objdcaEgresos.spcaEgresos(objecaEgresosPago)
    End Sub

    Public Sub CaInicializarEgresos(objecaEgresos As ecaEgresos)
        objdcaEgresos.spcaInicializarPagoEgresos(objecaEgresos)
    End Sub
End Class
