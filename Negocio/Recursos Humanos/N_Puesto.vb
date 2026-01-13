Imports Entidades
Imports Datos

Public Class N_Puesto
    Dim objNegPuesto As New D_Puesto

    Public Sub abPuesto(ByVal objEntPuesto As E_Puesto)
        objNegPuesto.abPuesto(objEntPuesto)
    End Sub

End Class
