Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfmseUsuarios
    Dim objnFG As New nFuncionesGenerales
    Dim objeUsuarios As New e_cUsuarios
    Dim objnUsuarios As New nUsuarios

    Private Sub CargarDatos()
        Dim ds As New DataSet
        If Usuario = "imartinez" Or Usuario = "kaguilar" Then
            ds = objnFG.Consultas("Select   IdUsuario,
                                        NombreCompleto,
                                        Login,
                                        Fecha,
                                        Activo,
                                        [Crear Combos],
                                        uc,
                                        um,
                                        fc,
                                        fm 
                                From mseUsuarios;", "Usuarios")
        Else
            ds = objnFG.Consultas("Select   IdUsuario,
                                        NombreCompleto,
                                        Login,
                                        Fecha,
                                        Activo,
                                        [Crear Combos],
                                        uc,
                                        um,
                                        fc,
                                        fm 
                                From mseUsuarios Where IdUsuario Not In (999,1000);", "Usuarios")
        End If
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.OptionsView.ColumnAutoWidth = False
        gvRegistros.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Not Opc
        wuiBotones.Buttons(2).Properties.Enabled = Not Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        tId.Text = String.Empty
        tIdUsuario.Text = String.Empty
        tNC.Text = String.Empty
        tPassword.Text = String.Empty
        tCPassword.Text = String.Empty
        ceActivo.Checked = False
        ceCC.Checked = False
    End Sub

    Private Sub CargarObjeto()
        objeUsuarios.IdUsuario = IIf(tId.Text = vbNullString, 0, Val(tId.Text))
        objeUsuarios.NombreCompleto = tNC.Text
        objeUsuarios.Login = tIdUsuario.Text
        objeUsuarios.Password = tPassword.Text
        objeUsuarios.Activo = ceActivo.Checked
        objeUsuarios.CrearCombos = ceCC.Checked
        objeUsuarios.Uc = Usuario
    End Sub

    Private Sub xfmseUsuarios_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            tId.Text = gvRegistros.GetFocusedRowCellValue("IdUsuario")
            tIdUsuario.Text = gvRegistros.GetFocusedRowCellValue("Login")
            tNC.Text = gvRegistros.GetFocusedRowCellValue("NombreCompleto")
            tPassword.Text = String.Empty
            tCPassword.Text = String.Empty
            ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("Activo")
            ceCC.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Crear Combos")), False, gvRegistros.GetFocusedRowCellValue("Crear Combos"))
            tIdUsuario.Select()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tIdUsuario.Focus()
                Case "Guardar"
                    If Validar() Then
                        CargarObjeto()
                        Try
                            objnUsuarios.acgUsuarios(objeUsuarios)
                            MsgBox("Operación Realizada con Exito, el número de Id es: " & objeUsuarios.IdUsuario, vbOKOnly, "Felicidades")
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        'sbCrear.Focus()
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tIdUsuario.Text = vbNullString Then
            Validar = False
            MsgBox("Debe especificar un nombre de Usuario para iniciar sesión en el sistema", vbOKOnly, "Advertencia")
            tIdUsuario.Select()
        ElseIf tNC.Text = vbNullString Then
            Validar = False
            MsgBox("Debe ingresar el nombre completo del usuario que tendrá acceso al sistema, por favor ingrese un valor adecuado", vbOKOnly, "Advertencia")
            tNC.Select()
        ElseIf tPassword.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Contraseña no puede ser un valor vacío, por favor ingrese un valor adecuado", vbOKOnly, "Advertencia")
            tPassword.Select()
        ElseIf tPassword.Text <> tCPassword.Text Then
            Validar = False
            MsgBox("Debe confirmar la Contraseña y esta debe de ser igual, por favor verifique", vbOKOnly, "Advertencia")
            tCPassword.Select()
        ElseIf tPassword.Text = vbNullString And tCPassword.Text = vbNullString Then
            Validar = False
            MsgBox("Los campos Contraseña y confirmación de contraseña, no puede ser vacíos", vbOKOnly, "Advertencia")
            tPassword.Select()
        End If
    End Function
End Class
