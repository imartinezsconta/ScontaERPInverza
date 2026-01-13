Imports Datos
Imports Entidades

Public Class N_Bancos
    Implements IDisposable
    Dim objNegBancos As New D_Banco

    Public Sub Dispose() Implements IDisposable.Dispose
        If objNegBancos IsNot Nothing Then
            objNegBancos.Dispose()
            objNegBancos = Nothing
        End If
    End Sub

    Public Sub abBanco(ByVal objEntBanco As E_Banco)
        objNegBancos.abBanco(objEntBanco)
    End Sub

End Class
