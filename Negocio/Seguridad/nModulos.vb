Imports Datos
Imports Entidades

Public Class nModulos
    Implements IDisposable
    Dim objnModulos As New dModulos

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnModulos IsNot Nothing Then
            objnModulos.Dispose()
            objnModulos = Nothing
        End If
    End Sub

    Public Sub spModulos(objeModulos As cModulos)
        objnModulos.spModulos(objeModulos)
    End Sub
End Class
