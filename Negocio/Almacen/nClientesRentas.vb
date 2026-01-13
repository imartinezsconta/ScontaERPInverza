Imports Datos
Imports Entidades

Public Class nClientesRentas
    Implements IDisposable
    Public objnCxR As New dClientesRentas

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnCxR IsNot Nothing Then
            objnCxR.Dispose()
            objnCxR = Nothing
        End If
    End Sub

    Public Sub spClientesRentas(objeCxR As eClientesRentas)
        objnCxR.spClientesRentas(objeCxR)
    End Sub
End Class
