Imports Entidades
Imports Negocio

Public Class xfUsuarios
    Dim objnFG As New nFuncionesGenerales
    Dim objeUsuarios As New e_cUsuarios
    Dim objnUsuarios As New nUsuarios

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas("Select IdUsuario,NombreCompleto,Login,Fecha,Activo From mseUsuarios", "Usuarios")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.OptionsView.ColumnAutoWidth = False
        gvRegistros.BestFitColumns()
    End Sub

    'Private Sub CargarAuxiliares()
    '    Dim ds As New DataSet

    '    ds = objnFG.Consultas("Select * From cRoles Where Activo = 1", "Roles")
    '    'gluevRol.Columns.Clear()
    '    'gluevRol.OptionsView.ColumnAutoWidth = False
    '    'glueRol.Properties.DataSource = ds.Tables(0)
    '    'glueRol.Properties.ValueMember = "IdRol"
    '    'glueRol.Properties.DisplayMember = "Descripcion"
    '    'glueRol.Properties.PopupFormSize = New Size(400, 200)
    '    'glueRol.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    'End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        tId.Text = String.Empty
        tIdUsuario.Text = String.Empty
        tNC.Text = String.Empty
        'cbRol.Text = String.Empty
        'glueRol.EditValue = -1
        tPassword.Text = String.Empty
        tCPassword.Text = String.Empty
        ceActivo.Checked = False
    End Sub

    Private Sub CargarObjeto()
        objeUsuarios.IdUsuario = IIf(tId.Text = vbNullString, 0, Val(tId.Text))
        objeUsuarios.NombreCompleto = tNC.Text
        objeUsuarios.Login = tIdUsuario.Text
        objeUsuarios.Password = tPassword.Text
        objeUsuarios.Activo = ceActivo.Checked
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

    Private Sub xfUsuarios_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CargarDatos()
        'CargarAuxiliares()
        Habilitar(True)
    End Sub

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As EventArgs)
        Limpiar()
        Habilitar(False)
        tId.Text = gvRegistros.GetFocusedRowCellValue("IdUsuario")
        tIdUsuario.Text = gvRegistros.GetFocusedRowCellValue("Login")
        tNC.Text = gvRegistros.GetFocusedRowCellValue("NombreCompleto")
        tPassword.Text = String.Empty
        tCPassword.Text = String.Empty
        ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("Activo")
        tIdUsuario.Focus()
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        tIdUsuario.Focus()
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            CargarObjeto()
            Try
                objnUsuarios.acgUsuarios(objeUsuarios)
                acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con Exito, el número de Id es: " & objeUsuarios.IdUsuario)
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
            CargarDatos()
            Limpiar()
            Habilitar(True)
            sbCrear.Focus()
        End If
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub
End Class