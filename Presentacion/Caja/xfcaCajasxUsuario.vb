Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfcaCajasxUsuario
    Dim objnFG As New nFuncionesGenerales
    Dim objnUXC As New ncaCajasxUsuario
    Dim objeUXC As New ecaCajasxUsuario

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select Q1.IdUsuario, 
                                                    Q1.IdCaja, 
                                                    Q2.Usuario,
                                                    Q1.Activa,
                                                    Q1.uc,
                                                    Q1.um,
                                                    Q1.fc,
                                                    Q1.fm
                                            from caCajasxUsuario As Q1
                                            Inner Join caCajas As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.IdCaja = Q2.[Id Caja]
                                            Where Q1.id_empresa = {0}", IdEmpresa), "CXU")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        ceActivo.Checked = False
        glueCaja.EditValue = -1
        glueUsuarios.EditValue = "-1"
    End Sub

    Private Sub xfcaCajasxUsuario_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueUsuarios.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeUXC.IdEmpresa = IdEmpresa
        objeUXC.IdUsuario = glueUsuarios.EditValue
        objeUXC.IdCaja = glueCaja.EditValue
        objeUXC.Activa = ceActivo.Checked
        objeUXC.Uc = Usuario
        objeUXC.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueCaja.EditValue = -1 Then
            Validar = False
            MsgBox("Debe elegir la Caja asociada al usuario para poder continuar", vbOKOnly, "Advertencia")
            glueCaja.Select()
        ElseIf glueUsuarios.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe elegir al Usuario que se asociará a la o las Cajas", vbOKOnly, "Advertencia")
            glueUsuarios.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activa")
        glueCaja.EditValue = gvDatos.GetFocusedRowCellValue("IdCaja")
        glueUsuarios.EditValue = gvDatos.GetFocusedRowCellValue("IdUsuario")
        glueCaja.Select()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja],
                                                    Q1.Usuario,
                                                    Q1.[Tipo Caja],
                                                    Q1.[Cuenta Contable],
                                                    Q1.Moneda,
                                                    Q2.Naturaleza 
                                            From caCajas As Q1
                                            Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta 
                                            Where Q2.Transaccional = 1 And Q1.id_empresa = {0} /*And Q1.Activa = 1*/ And Q1.Cerrada = 0", IdEmpresa), "Caja")
        gluevCaja.Columns.Clear()
        glueCaja.Properties.DataSource = ds.Tables(0)
        glueCaja.Properties.ValueMember = "Id Caja"
        glueCaja.Properties.DisplayMember = "Usuario"
        gluevCaja.OptionsView.ColumnAutoWidth = False
        gluevCaja.BestFitColumns()
        glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select Q1.IdUsuario,
                                                    Q2.NombreCompleto,
                                                    Q2.Login,
                                                    Q1.id_rol,
                                                    Q1.fecha,
                                                    Q1.activo 
                                            From mseUsuariosxEmpresa As Q1
                                            Inner Join mseUsuarios As Q2 On Q1.IdUsuario = Q2.IdUsuario 
                                            Where Q1.id_empresa = {0} And Q1.Activo = 1", IdEmpresa), "Usuarios")
        gluevUsuarios.Columns.Clear()
        glueUsuarios.Properties.DataSource = ds.Tables(0)
        glueUsuarios.Properties.ValueMember = "Login"
        glueUsuarios.Properties.DisplayMember = "NombreCompleto"
        gluevUsuarios.OptionsView.ColumnAutoWidth = False
        gluevUsuarios.BestFitColumns()
        glueUsuarios.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    glueCaja.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnUXC.spcaCajasxUsuario(objeUXC)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                'Case "Borrar"
                '    Dim ds As New DataSet
                '    Try
                '        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                '            ds = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From caROC where id_empresa = {0} And IdTipoPago = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoPago")), "TRL")
                '            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                '                MsgBox("No se puede Borrar este registro porque tiene ROC asociados, por favor verifique", vbOKOnly, "Advertencia")
                '                Exit Sub
                '            End If
                '            objnFG.EjecutarComando(String.Format("DELETE FROM caTipoPago WHERE id_empresa = {0} And IdTipoPago = {1};", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoPago")))
                '            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                '            CargarDatos()
                '            CargarAuxiliares()
                '            Limpiar()
                '            Habilitar(True)
                '            wuiBotones.Buttons(1).Properties.Enabled = True
                '        End If
                '    Catch ex As Exception
                '        MsgBox(ex.Message)
                '    End Try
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

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCaja.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    'Private Sub glueCaja_EditValueChanged(sender As Object, e As EventArgs) Handles glueCaja.EditValueChanged
    '    If glueCaja.EditValue Is Nothing Then
    '        Exit Sub
    '    Else
    '        If glueCaja.EditValue = -1 Then
    '            Exit Sub
    '        Else
    '            cbeMoneda.Text = glueCaja.GetSelectedDataRow("Moneda")
    '        End If
    '    End If
    'End Sub
End Class
