Imports Datos
Imports Entidades

Public Class nBodegas
    Implements IDisposable
    Dim objnBodegas As New dBodegas

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnBodegas IsNot Nothing Then
            objnBodegas.Dispose()
            objnBodegas = Nothing
        End If
    End Sub

    Public Sub acBodegas(objeBodegas As eBodegas)
        objnBodegas.acBodegas(objeBodegas)
    End Sub
End Class
