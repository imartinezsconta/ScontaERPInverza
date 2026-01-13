Imports Datos
Imports Entidades

Public Class nEquipos
    Implements IDisposable
    Dim objnEquipos As New dEquipos

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnEquipos IsNot Nothing Then
            objnEquipos.Dispose()
            objnEquipos = Nothing
        End If
    End Sub

    Public Sub spciEquipos(objEquipos As eEquipos)
        objnEquipos.spciEquipos(objEquipos)
    End Sub
End Class
