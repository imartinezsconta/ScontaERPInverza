Imports Datos
Imports Entidades

Public Class N_Ingresos
    Dim objNegIngresos As New D_Ingresos

    Public Sub abIngresos(ByVal objEntIngresos As E_Ingresos)
        objNegIngresos.abIngresos(objEntIngresos)
    End Sub

End Class
