Imports Entidades
Imports Negocio

Public Class xfCambiarPassword
    Dim objnFG As New nFuncionesGenerales
    Dim objeUsuarios As New e_cUsuarios
    Dim objnUsuarios As New nUsuarios

    Private Sub xfCambiarPassword_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tIdUsuario.Text = Usuario
        tNC.Text = NombreCompleto
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tIdUsuario.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe especificar un nombre o login para iniciar sesión en el sistema")
            tIdUsuario.Focus()
        ElseIf tNC.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe ingresar el nombre completo del usuario que tendrá acceso al sistema, por favor ingrese un valor adecuado")
            tNC.Focus()
        ElseIf tPassword.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "El campo Contraseña no puede ser un valor vacío, por favor ingrese un valor adecuado")
            tPassword.Focus()
        ElseIf tPassword.Text <> tCPassword.Text Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe confirmar la Contraseña y esta debe de ser igual, por favor verifique")
            tCPassword.Focus()
        ElseIf tPassword.Text = vbNullString And tCPassword.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "Los campos Contraseña y confirmación de contraseña, no puede ser vacíos")
            tPassword.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            CargarObjeto()
            Try
                objnUsuarios.acgUsuarios(objeUsuarios)
                acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con Exito, el número de Id es: " & objeUsuarios.IdUsuario)
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
        End If
    End Sub

    Private Sub CargarObjeto()
        objeUsuarios.IdUsuario = IdUsuario
        objeUsuarios.NombreCompleto = tNC.Text
        objeUsuarios.Login = tIdUsuario.Text
        objeUsuarios.Password = tPassword.Text
        objeUsuarios.Activo = True
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub
End Class