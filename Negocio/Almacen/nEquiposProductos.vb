Imports Datos
Imports Entidades

Public Class nEquiposProductos
    Implements IDisposable
    Dim objnEP As New dEquiposProductos

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnEP IsNot Nothing Then
            objnEP.Dispose()
            objnEP = Nothing
        End If
    End Sub

    Public Sub acEquiposProductos(objeEP As eEquiposProductos)
        objnEP.acEquiposProductos(objeEP)
    End Sub
End Class
