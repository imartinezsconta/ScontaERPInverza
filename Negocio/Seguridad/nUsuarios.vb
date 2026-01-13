Imports Datos
Imports Entidades

Public Class nUsuarios
    Implements IDisposable
    Dim objnUsuarioas As New dUsuarios

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnUsuarioas IsNot Nothing Then
            objnUsuarioas.Dispose()
            objnUsuarioas = Nothing
        End If
    End Sub

    Public Sub acUsuarios(ByVal objeUsuarios As e_cUsuarios)
        objnUsuarioas.acUsuarios(objeUsuarios)
    End Sub

    Public Sub acgUsuarios(ByRef objeUsuarios As e_cUsuarios)
        objnUsuarioas.acgUsuarios(objeUsuarios)
    End Sub

    Public Function IniciarSesion(ByVal IdEmp As String, ByVal Login As String, ByVal Contraseña As String, ByRef NombreCompleto As String) As Boolean
        Return objnUsuarioas.IniciarSesion(IdEmp, Login, Contraseña, NombreCompleto)
    End Function
End Class
