Imports Datos
Imports Entidades

Public Class N_Nomina
    Dim objNegNomina As New D_Nomina

    Public Sub abNomina(ByVal objEntNomina As E_Nomina)
        objNegNomina.abNomina(objEntNomina)
    End Sub

    Public Function ListarDatos() As DataSet
        Return objNegNomina.ListarDatos
    End Function
End Class
