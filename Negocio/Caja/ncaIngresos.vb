Imports Datos
Imports Entidades

Public Class NcaIngresos

    Dim objdcaIngresos As New dcaIngresos

    Public Sub CaIngresos(objecaIngresos As ecaIngresos, objecaIngresosPago As ecaIngresosPago)
        objdcaIngresos.spcaIngresos(objecaIngresos, objecaIngresosPago)
    End Sub

    Public Sub CaIngresosVuelto(objecaIngresos As ecaIngresos, objecaIngresosVuelto As ecaIngresosVuelto)
        objdcaIngresos.spcaIngresosVuelto(objecaIngresos, objecaIngresosVuelto)
    End Sub

    Public Sub caInicializarIngresos(objecaIngresos As ecaIngresos)
        objdcaIngresos.spcaInicializarPagoIngresos(objecaIngresos)
    End Sub

End Class
