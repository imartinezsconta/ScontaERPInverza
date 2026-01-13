Imports Datos
Imports Entidades
Public Class nBancos
    Implements IDisposable
    Dim objnBancos As New dbancos

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnBancos IsNot Nothing Then
            objnBancos.Dispose()
            objnBancos = Nothing
        End If
    End Sub

    Public Sub acBancos(objeBancos As eBancos, objeBancosD As eBancosD)
        objnBancos.acBancos(objeBancos, objeBancosD)
    End Sub
End Class
