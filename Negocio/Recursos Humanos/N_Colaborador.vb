Imports Datos
Imports Entidades

Public Class N_Colaborador
    Dim objNegColaborador As New D_Colaborador

    Public Sub abColaborador(ByVal objEntColaborador As E_Colaborador)
        objNegColaborador.abColaborador(objEntColaborador)
    End Sub

    Public Function ListarDatos() As DataSet
        Return objNegColaborador.ListarDatos
    End Function
End Class
