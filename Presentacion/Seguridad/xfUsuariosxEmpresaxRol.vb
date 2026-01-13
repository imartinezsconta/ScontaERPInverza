Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfUsuariosxEmpresaxRol
    Dim objnFG As New nFuncionesGenerales
    Dim objnUxR As New nUsuariosxRol
    Dim objeUxR As New eUsuariosxRol

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas("Select   Q1.id_empresa,
                                        Q2.razon_social,
                                        Q1.IdUsuario,
                                        Q3.NombreCompleto,
                                        Q1.id_rol,
                                        Q4.descripcion,
                                        Q1.fecha,
                                        Q1.activo,
                                        Q1.uc,
                                        Q1.um,
                                        Q1.fc,
                                        Q1.fm 
                              From mseUsuariosxEmpresa As Q1
                              Inner Join mseEmpresas As Q2 On Q1.id_empresa = Q2.id_empresa
                              Inner Join mseUsuarios As Q3 On Q1.IdUsuario = Q3.IdUsuario
                              Inner Join mseRoles As Q4 On Q1.id_rol = Q4.id_rol
                              Order By Q1.id_empresa,Q1.IdUsuario,Q1.id_rol", "Opciones")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Not Opc
        wuiBotones.Buttons(3).Properties.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        glueEmpresas.EditValue = -1
        glueUsuarios.EditValue = -1
        glueRoles.EditValue = -1
        ceActivo.Checked = False
        glueEmpresas.EditValue = -1
    End Sub

    Private Sub xfOpciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)

            With Me.glueEmpresas.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueRoles.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueUsuarios.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        objeUxR.IdEmpresa = glueEmpresas.EditValue
        objeUxR.IdUsuario = glueUsuarios.EditValue
        objeUxR.IdRol = glueRoles.EditValue
        objeUxR.Fecha = String.Format("{2}/{1}/{0}", Microsoft.VisualBasic.Right(Format(Now(), "yyyy/MM/dd"), 2), Microsoft.VisualBasic.Mid(Format(Now(), "yyyy/MM/dd"), 6, 2), Microsoft.VisualBasic.Left(Format(Now(), "yyyy/MM/dd"), 4))
        objeUxR.Activo = ceActivo.Checked
        objeUxR.Uc = Usuario
        objeUxR.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueEmpresas.EditValue = -1 Then
            Validar = False
            MsgBox("Por favor seleccione la Empresa para poder continuar", vbInformation + vbOKOnly, "Advertencia")
            glueEmpresas.Focus()
        ElseIf glueUsuarios.EditValue = -1 Then
            Validar = False
            MsgBox("Por favor seleccione el Usuario para poder continuar", vbInformation + vbOKOnly, "Advertencia")
            glueUsuarios.Focus()
        ElseIf glueRoles.EditValue = -1 Then
            Validar = False
            MsgBox("Por favor seleccione el Rol asociado al Usuario para poder continuar", vbInformation + vbOKOnly, "Advertencia")
            glueRoles.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Limpiar()
        Habilitar(False)
        glueEmpresas.EditValue = gvRegistros.GetFocusedRowCellValue("id_empresa")
        glueUsuarios.EditValue = gvRegistros.GetFocusedRowCellValue("IdUsuario")
        glueRoles.EditValue = gvRegistros.GetFocusedRowCellValue("id_rol")
        ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("activo")
        glueEmpresas.Focus()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas("Select id_empresa,razon_social,direccion,telefono,gerente_general From mseEmpresas Where activa = 1", "Empresas")
        gluevEmpresas.Columns.Clear()
        gluevEmpresas.OptionsView.ColumnAutoWidth = False
        glueEmpresas.Properties.DataSource = ds.Tables(0)
        glueEmpresas.Properties.ValueMember = "id_empresa"
        glueEmpresas.Properties.DisplayMember = "razon_social"
        glueEmpresas.Properties.PopupFormSize = New Size(800, 300)
        gluevEmpresas.OptionsView.ColumnAutoWidth = True

        ds = Nothing
        ds = objnFG.Consultas("Select IdUsuario,NombreCompleto,Login From mseUsuarios Where Activo = 1", "Usuarios")
        gluevUsuarios.Columns.Clear()
        gluevUsuarios.OptionsView.ColumnAutoWidth = False
        glueUsuarios.Properties.DataSource = ds.Tables(0)
        glueUsuarios.Properties.ValueMember = "IdUsuario"
        glueUsuarios.Properties.DisplayMember = "NombreCompleto"
        glueUsuarios.Properties.PopupFormSize = New Size(800, 300)
        gluevUsuarios.OptionsView.ColumnAutoWidth = True

        ds = Nothing
        ds = objnFG.Consultas("Select id_rol,descripcion,activo From mseRoles Where Activo = 1", "Roles")
        gluevRoles.Columns.Clear()
        gluevRoles.OptionsView.ColumnAutoWidth = False
        glueRoles.Properties.DataSource = ds.Tables(0)
        glueRoles.Properties.ValueMember = "id_rol"
        glueRoles.Properties.DisplayMember = "descripcion"
        glueRoles.Properties.PopupFormSize = New Size(800, 300)
        gluevRoles.OptionsView.ColumnAutoWidth = True
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub glueEmpresas_Popup(sender As Object, e As EventArgs) Handles glueEmpresas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRoles_Popup(sender As Object, e As EventArgs) Handles glueRoles.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueUsuarios_Popup(sender As Object, e As EventArgs) Handles glueUsuarios.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarDatos()
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    glueEmpresas.Focus()
                Case "Guardar"
                    If Validar() Then
                        CargarObjeto()
                        objnUxR.spUsuariosxRol(objeUxR)
                        MsgBox("Operación Realizada con Exito", vbOKOnly + vbInformation, "Felicidades")
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Salir"
                    Close()
                Case "Borrar"
                    If MsgBox("¿Esta seguro de Borrar este rol?", vbYesNo + vbQuestion, "Elija Si o No") = vbYes Then

                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class