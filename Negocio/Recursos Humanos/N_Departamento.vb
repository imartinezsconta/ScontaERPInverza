Imports Datos
Imports Entidades

Public Class N_Departamento
    Dim objNegDepartamento As New D_Departamento

    Public Sub abDepartamento(ByVal objEntDepartamento As E_Departamento)
        objNegDepartamento.abDepartamento(objEntDepartamento)
    End Sub

    Public Function ListarDatos() As DataSet
        Return objNegDepartamento.ListarDatos
    End Function

End Class
