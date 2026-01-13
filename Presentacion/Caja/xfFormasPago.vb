Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfFormasPago
    Dim objnFG As New nFuncionesGenerales
    Dim objnFormasPago As New ncaFormasPago
    Dim objeFormasPago As New ecaFormasPago


    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select [IdFormaPago]
                                                        ,[Descripcion]
                                                        ,[CC Impuesto]
                                                        ,[Impuesto %]
                                                        ,[CC Comision]
                                                        ,[Comision %]
                                                        ,[CC Ajuste]
                                                        ,[CC Egreso]
                                                        ,[Pago Parcial]
                                                        ,[Tarjeta]
                                                        ,[Egreso Caja]
                                                        ,[Cambio]
                                                        ,[Efectivo]
                                                        ,[Diferencial Cambiario]
                                                        ,[uc]
                                                        ,[um]
                                                        ,[fc]
                                                        ,[fm] 
                                                    from caFormasPago
                                                    Where id_empresa = {0}", IdEmpresa), "FormasPago")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        Try
            'gcControles.Enabled = Not Opc
            'sbCrear.Enabled = Opc
            'sbCancelar.Enabled = Not Opc
            'sbImprimir.Enabled = Opc
            'sbGuardar.Enabled = Not Opc
            'sbSalir.Enabled = Opc

            gcControles.Enabled = Not Opc
            wuiBotones.Buttons(0).Properties.Enabled = Opc
            wuiBotones.Buttons(1).Properties.Enabled = Opc
            wuiBotones.Buttons(2).Properties.Enabled = Not Opc
            wuiBotones.Buttons(3).Properties.Enabled = Not Opc
            wuiBotones.Buttons(4).Properties.Enabled = Opc
            'wuiBotones.Buttons(5).Properties.Enabled = Opc
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            teDescripcion.Text = String.Empty
            glueCCComision.EditValue = "-1"
            glueCCImpuestos.EditValue = "-1"
            glueCCAjuste.EditValue = "-1"
            glueCCEgreso.EditValue = "-1"
            'cbMoneda.EditValue = String.Empty
            teComision.EditValue = "0.00000"
            teImpuestos.EditValue = "0.00000"
            cePagoParcial.Checked = False
            ceTarjeta.Checked = False
            ceEgresoCaja.Checked = False
            ceCambio.Checked = False
            ceEfectivo.Checked = False
            ceDC.Checked = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfFormasPago_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Limpiar()
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)

            With Me.glueCCAjuste.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCComision.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCEgreso.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCImpuestos.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        Try
            objeFormasPago.IdEmpresa = IdEmpresa
            objeFormasPago.IdFormaPago = IIf(tID.Text = String.Empty, 0, tID.Text)
            objeFormasPago.Descripcion = teDescripcion.Text
            objeFormasPago.CCComision = IIf(glueCCComision.EditValue = "-1", "", glueCCComision.EditValue)
            objeFormasPago.PorcentajeCom = Val(teComision.EditValue)
            objeFormasPago.CCImpuesto = IIf(glueCCImpuestos.EditValue = "-1", "", glueCCImpuestos.EditValue)
            objeFormasPago.PorcentajeImp = Val(teImpuestos.EditValue)
            objeFormasPago.CCAjuste = IIf(glueCCAjuste.EditValue = "-1", "", glueCCAjuste.EditValue)
            objeFormasPago.CCEgreso = IIf(glueCCEgreso.EditValue = "-1", "", glueCCEgreso.EditValue)
            objeFormasPago.Moneda = String.Empty
            objeFormasPago.PagoParcial = cePagoParcial.Checked
            objeFormasPago.Tarjeta = ceTarjeta.Checked
            objeFormasPago.EgresoCaja = ceEgresoCaja.Checked
            objeFormasPago.Cambio = ceCambio.Checked
            objeFormasPago.Diferencial = ceDC.Checked
            objeFormasPago.Efectivo = ceEfectivo.Checked
            objeFormasPago.Uc = Usuario
            objeFormasPago.Um = Usuario
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la Descripción de la Forma de Pago", vbOKOnly, "Advertencia")
            teDescripcion.Select()
        ElseIf ceDC.Checked = True And ceEfectivo.Checked = True Then
            Validar = False
            MsgBox("No puede marcar Diferencial Cambiario y Efectivo al mismo tiempo")
            ceEfectivo.Select()
        ElseIf ceDC.Checked = True And ceCambio.Checked = True Then
            Validar = False
            MsgBox("No puede marcar Diferencial Cambiario y Cambio al mismo tiempo")
            ceCambio.Select()
        ElseIf ceDC.Checked = True And (glueCCAjuste.EditValue = "-1" Or glueCCAjuste.EditValue = vbNullString) Then
            Validar = False
            MsgBox("La forma de pago por Diferencial debe llevar una cuenta contable en el campo CC Ajuste, por favor ingreselo para continuar", vbOKOnly, "Advertencia")
            glueCCAjuste.Select()
        ElseIf ceDC.Checked = True And glueCCAjuste.EditValue <> "-1" And glueCCAjuste.EditValue <> vbNullString Then
            If EsTransaccional(glueCCAjuste.EditValue) = False Then
                Validar = False
                MsgBox("El campo CC Ajuste requiere una cuenta contable transaccional, por favor seleccione una cuenta de este tipo para continuar", vbOKOnly, "Advertencia")
                glueCCAjuste.Select()
            End If
        ElseIf glueCCComision.EditValue <> "" And glueCCComision.EditValue <> vbNullString And ceTarjeta.Checked Then
            If EsTransaccional(glueCCComision.EditValue) = False Then
                Validar = False
                MsgBox("El campo CC Comisión requiere una cuenta contable transaccional, por favor seleccione una cuenta de este tipo para continuar", vbOKOnly, "Advertencia")
                glueCCComision.Select()
            End If
        ElseIf glueCCEgreso.EditValue <> "-1" And glueCCEgreso.EditValue <> vbNullString And ceTarjeta.Checked Then
            If EsTransaccional(glueCCEgreso.EditValue) = False Then
                Validar = False
                MsgBox("El campo CC Egreso requiere una cuenta contable transaccional, por favor seleccione una cuenta de este tipo para continuar", vbOKOnly, "Advertencia")
                glueCCEgreso.Select()
            End If
        ElseIf glueCCImpuestos.EditValue <> "-1" And glueCCImpuestos.EditValue <> vbNullString And ceTarjeta.Checked Then
            If EsTransaccional(glueCCImpuestos.EditValue) = False Then
                Validar = False
                MsgBox("El campo CC Impuesto requiere una cuenta contable transaccional, por favor seleccione una cuenta de este tipo para continuar", vbOKOnly, "Advertencia")
                glueCCImpuestos.Select()
            End If
            'ElseIf cbMoneda.EditValue = "" Or cbMoneda.EditValue = String.Empty Then
            '    Validar = False
            '    MsgBox("Debe seleccionar la Moneda correspondiente a la Forma de Pago que quiere grabar o actualizar")
            '    cbMoneda.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            tID.Text = gvDatos.GetFocusedRowCellValue("IdFormaPago")
            teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            glueCCComision.EditValue = gvDatos.GetFocusedRowCellValue("CC Comision")
            teComision.EditValue = gvDatos.GetFocusedRowCellValue("Comision %")
            glueCCImpuestos.EditValue = gvDatos.GetFocusedRowCellValue("CC Impuesto")
            teImpuestos.EditValue = gvDatos.GetFocusedRowCellValue("Impuesto %")
            glueCCAjuste.EditValue = gvDatos.GetFocusedRowCellValue("CC Ajuste")
            glueCCEgreso.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Egreso")), "", gvDatos.GetFocusedRowCellValue("CC Egreso"))
            'cbMoneda.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Moneda")), "", gvDatos.GetFocusedRowCellValue("Moneda"))
            cePagoParcial.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Pago Parcial")), False, gvDatos.GetFocusedRowCellValue("Pago Parcial"))
            ceTarjeta.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Tarjeta")), False, gvDatos.GetFocusedRowCellValue("Tarjeta"))
            ceEgresoCaja.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Egreso Caja")), False, gvDatos.GetFocusedRowCellValue("Egreso Caja"))
            ceCambio.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Cambio")), False, gvDatos.GetFocusedRowCellValue("Cambio"))
            ceEfectivo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Efectivo")), False, gvDatos.GetFocusedRowCellValue("Efectivo"))
            ceDC.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Diferencial Cambiario")), False, gvDatos.GetFocusedRowCellValue("Diferencial Cambiario"))
            teDescripcion.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Naturaleza From cCatalogoContable Where id_empresa = {0}", IdEmpresa), "CC")
            gluevCCComision.Columns.Clear()
            glueCCComision.Properties.DataSource = ds.Tables(0)
            glueCCComision.Properties.ValueMember = "Cuenta"
            glueCCComision.Properties.DisplayMember = "Descripcion"
            gluevCCComision.OptionsView.ColumnAutoWidth = False
            gluevCCComision.BestFitColumns()
            glueCCComision.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            gluevCCImpuestos.Columns.Clear()
            glueCCImpuestos.Properties.DataSource = ds.Tables(0)
            glueCCImpuestos.Properties.ValueMember = "Cuenta"
            glueCCImpuestos.Properties.DisplayMember = "Descripcion"
            gluevCCImpuestos.OptionsView.ColumnAutoWidth = False
            gluevCCImpuestos.BestFitColumns()
            glueCCImpuestos.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            gluevCCAjuste.Columns.Clear()
            glueCCAjuste.Properties.DataSource = ds.Tables(0)
            glueCCAjuste.Properties.ValueMember = "Cuenta"
            glueCCAjuste.Properties.DisplayMember = "Descripcion"
            gluevCCAjuste.OptionsView.ColumnAutoWidth = False
            gluevCCAjuste.BestFitColumns()
            glueCCAjuste.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            gluevCCEgreso.Columns.Clear()
            glueCCEgreso.Properties.DataSource = ds.Tables(0)
            glueCCEgreso.Properties.ValueMember = "Cuenta"
            glueCCEgreso.Properties.DisplayMember = "Descripcion"
            gluevCCEgreso.OptionsView.ColumnAutoWidth = False
            gluevCCEgreso.BestFitColumns()
            glueCCEgreso.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCCAjuste_Popup(sender As Object, e As EventArgs) Handles glueCCAjuste.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCComision_Popup(sender As Object, e As EventArgs) Handles glueCCComision.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCImpuestos_Popup(sender As Object, e As EventArgs) Handles glueCCImpuestos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub



    Private Sub ceTarjeta_CheckedChanged(sender As Object, e As EventArgs) Handles ceTarjeta.CheckedChanged
        If ceTarjeta.Checked Then
            teComision.Properties.ReadOnly = False
            glueCCComision.Properties.ReadOnly = False
            teImpuestos.Properties.ReadOnly = False
            glueCCImpuestos.Properties.ReadOnly = False
            glueCCAjuste.Properties.ReadOnly = False
            glueCCEgreso.Properties.ReadOnly = False
        Else
            teComision.Properties.ReadOnly = True
            teComision.EditValue = 0.00000
            glueCCComision.EditValue = "-1"
            glueCCComision.Properties.ReadOnly = True
            teImpuestos.EditValue = 0.00
            teImpuestos.Properties.ReadOnly = True
            glueCCImpuestos.EditValue = "-1"
            glueCCImpuestos.Properties.ReadOnly = True
            glueCCAjuste.EditValue = "-1"
            glueCCAjuste.Properties.ReadOnly = True
            glueCCEgreso.EditValue = "-1"
            glueCCEgreso.Properties.ReadOnly = True
        End If
    End Sub

    'Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
    '    Try
    '        CargarAuxiliares()
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Sub glueCCEgreso_Popup(sender As Object, e As EventArgs) Handles glueCCEgreso.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarAuxiliares()
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    teDescripcion.Focus()
                Case "Guardar"
                    If Validar() Then
                        CargarObjeto()
                        objnFormasPago.spcaFormasPago(objeFormasPago)
                        CargarDatos()
                        CargarAuxiliares()
                        Limpiar()
                        Habilitar(True)
                        'sbCrear.Focus()
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Salir"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function EsTransaccional(Cuenta As String) As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Transaccional From cCatalogoContable Where Cuenta = '{0}' And id_empresa = {1}", Cuenta, IdEmpresa), "CT")
        EsTransaccional = ds.Tables(0).Rows(0).Item(0)
    End Function
End Class