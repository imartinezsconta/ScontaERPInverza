Imports Datos
Imports Entidades

Public Class N_ColaboradorIngresos
    Dim objNCI As New D_ColaboradorIngresos

    Public Sub spColaboradorIngresos(ByVal objeCI As E_ColaboradorIngresos, ByVal objeCID As E_ColaboradorIngresosDetalle)
        objNCI.spColaboradorIngresos(objeCI, objeCID)
    End Sub
End Class
