Imports Datos
Imports Entidades

Public Class nSolicitudes
    Implements IDisposable
    Dim objnSolicitudes As New dSolicitudes

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnSolicitudes IsNot Nothing Then
            objnSolicitudes.Dispose()
            objnSolicitudes = Nothing
        End If
    End Sub

    Public Sub acSolicitudes(objeSol As eSolicitudes, objeSolD As eSolicitudesDetalle)
        objnSolicitudes.acSolicitudes(objeSol, objeSolD)
    End Sub
End Class
