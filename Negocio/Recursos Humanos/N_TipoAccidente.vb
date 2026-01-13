Imports Datos
Imports Entidades

Public Class N_TipoAccidente
    Dim objNegTipoAccidente As New D_TipoAccidente

    Public Sub abTipoAccidente(ByVal objEntTipoAccidente As E_TipoAccidente)
        objNegTipoAccidente.abTipoAccidente(objEntTipoAccidente)
    End Sub

End Class
