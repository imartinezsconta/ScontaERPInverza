Imports Entidades
Imports Datos

Public Class N_TipoAccionPersonal
    Dim objNegTAP As New D_TipoAccionPersonal

    Public Sub abTipoAccionPersonal(ByVal objEntTAP As E_TipoAP)
        objNegTAP.abTipoAccionPersonal(objEntTAP)
    End Sub

    Public Function ListarDatos() As DataSet
        Return objNegTAP.ListarDatos
    End Function
End Class
