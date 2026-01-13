Imports Datos
Imports Entidades

Public Class nfaZonaGeografica
    Implements IDisposable
    Dim objnEP As New dfa_ZonaGeografica

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnEP IsNot Nothing Then
            objnEP.Dispose()
            objnEP = Nothing
        End If
    End Sub

    Public Sub acZonaGeografica(objeEP As efaZonaGeografica)
        objnEP.spcCZonaGeografica(objeEP)
    End Sub
End Class
