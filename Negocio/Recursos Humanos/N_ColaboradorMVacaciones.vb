Imports Datos
Imports Entidades

Public Class N_ColaboradorMVacaciones
    Dim objNegColaboradorMVacaciones As New D_ColaboradorMVacaciones

    Public Sub abColaboradorMVacaciones(ByVal objEntCVacaciones As E_ColaboradorMovVacaciones)
        objNegColaboradorMVacaciones.abColaboradorMVacaciones(objEntCVacaciones)
    End Sub

End Class
