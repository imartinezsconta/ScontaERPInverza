Imports Datos
Imports Entidades

Public Class nProveedores
    Implements IDisposable
    Dim objnProveedores As New dProveedores

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnProveedores IsNot Nothing Then
            objnProveedores.Dispose()
            objnProveedores = Nothing
        End If
    End Sub

    Public Sub acProveedores(objeProveedores As eProveedores)
        objnProveedores.acProveedores(objeProveedores)
    End Sub
End Class
