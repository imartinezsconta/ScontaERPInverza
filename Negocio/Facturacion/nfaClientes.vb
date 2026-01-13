Imports Datos
Imports Entidades

Public Class nfaClientes
    Implements IDisposable
    Public objnCxR As New dfaClientes

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnCxR IsNot Nothing Then
            objnCxR.Dispose()
            objnCxR = Nothing
        End If
    End Sub

    Public Sub spClientesRentas(objeCxR As efaClientes)
        objnCxR.spfaClientes(objeCxR)
    End Sub
End Class
