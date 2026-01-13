Imports Datos
Imports Entidades

Public Class N_Ocupacion
    Dim objNegOcupacion As New D_Ocupacion

    Public Sub abOcupacion(ByVal objEntOcupacion As E_Ocupacion)
        objNegOcupacion.abOcupacion(objEntOcupacion)
    End Sub

End Class
