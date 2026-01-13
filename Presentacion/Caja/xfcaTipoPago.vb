Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfcaTipoPago
    Dim objnFG As New nFuncionesGenerales
    Dim objnTRL As New ncaTipoROCLocal
    Dim objeTRL As New ecaTipoPago

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdTipoPago, 
                                                    Q1.Descripcion, 
                                                    Q1.[Cuenta Contable], 
                                                    Q2.Descripcion As [Nombre Cuenta], 
                                                    Q1.Activo
                                            from caTipoPago As Q1
                                            Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta
                                            Where Q1.id_empresa = {0}", IdEmpresa), "TRL")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = Not opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
        ceActivo.Checked = False
        glueCC.EditValue = -1
    End Sub

    Private Sub xfcaTipoPago_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeTRL.IdEmpresa = IdEmpresa
        objeTRL.IdTipoPago = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeTRL.Descripcion = tDescripcion.Text
        objeTRL.CuentaContable = glueCC.EditValue
        objeTRL.Activo = ceActivo.Checked
        objeTRL.Uc = Usuario
        objeTRL.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la Descripción del Tipo de Pago ...", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe elegir la Cuenta Contable asociada al Tipo de Pago para poder continuar", vbOKOnly, "Advertencia")
            glueCC.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdTipoPago")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
        tDescripcion.Focus()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                    Descripcion,
                                                    Nivel,
                                                    Transaccional,
                                                    Naturaleza 
                                            From cCatalogoContable Where Transaccional = 1 And id_empresa = {0}", IdEmpresa), "CC")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
                    tDescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnTRL.spcaTipoPago(objeTRL)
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
                Case "Borrar"
                    Dim ds As New DataSet
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            ds = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From caROC where id_empresa = {0} And IdTipoPago = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoPago")), "TRL")
                            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                                MsgBox("No se puede Borrar este registro porque tiene ROC asociados, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            objnFG.EjecutarComando(String.Format("DELETE FROM caTipoPago WHERE id_empresa = {0} And IdTipoPago = {1};", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoPago")))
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

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
