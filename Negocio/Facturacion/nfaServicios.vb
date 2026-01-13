Imports Datos
Imports Entidades

Public Class nfaServicios
    Implements IDisposable
    Dim objnEP As New dfaServicios

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnEP IsNot Nothing Then
            objnEP.Dispose()
            objnEP = Nothing
        End If
    End Sub

    Public Sub acEquiposProductos(objeEP As efaServicios)
        objnEP.spfaServicios(objeEP)
    End Sub
End Class
