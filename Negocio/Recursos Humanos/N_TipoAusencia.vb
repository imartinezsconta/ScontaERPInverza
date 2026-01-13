Imports Entidades
Imports Datos

Public Class N_TipoAusencia
    Dim objNegTA As New D_TipoAusencia

    Public Sub abTipoAusencia(ByVal objEntTA As E_TipoAusencia)
        objNegTA.abTipoAusencia(objEntTA)
    End Sub

    Public Function ListarDatos() As DataSet
        Return objNegTA.ListarDatos
    End Function

End Class
