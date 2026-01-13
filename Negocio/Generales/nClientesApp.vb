Imports Datos
Imports Entidades

Public Class nClientesApp
    Implements IDisposable
    Public objnCxR As New dClientesApp

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnCxR IsNot Nothing Then
            objnCxR.Dispose()
            objnCxR = Nothing
        End If
    End Sub

    Public Sub spClientesRentas(objeCxR As eClientesApp)
        objnCxR.spClientesRentas(objeCxR)
    End Sub
End Class
