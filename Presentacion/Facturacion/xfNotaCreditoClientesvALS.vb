Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Public Class xfNotaCreditoClientesvALS
    Dim objnFG As New nFuncionesGenerales

#Region "Metodos"

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcDatos.DataSource = Nothing
            gvDatos.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdPago,
                                                                Q1.IdFactura,
                                                                Q1.NoFactura,
                                                                Q1.Referencia,
                                                                Q1.IdEquipoProducto,
                                                                Q3.Descripcion Producto,    
                                                                Q1.Fecha,
                                                                Q1.IdCliente,
                                                                Q2.[Razon Social],
                                                                Q1.[Tipo Pago],
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares],
                                                                Q1.IdCentroCosto
                                                       From faFacturasPagos As Q1 
                                                       Inner Join faClientes As Q2 On 
                                                            Q1.IdCliente = Q2.IdCliente And 
                                                            Q1.id_empresa = Q2.id_empresa
                                                       Inner Join ciCatalogoEP Q3 On 
                                                            Q1.IdEquipoProducto = Q3.IdEquipoProducto And 
                                                            Q1.id_empresa = Q3.id_empresa
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And 
                                                       Q1.id_empresa = {2} And [Tipo Pago] = 'Nota de Crédito'
                                                       Order By Q1.Fecha", Fi, Ff, IdEmpresa), "PagosClientes")
            If dsm.Tables("PagosClientes").Rows.Count > 0 Then
                gcDatos.DataSource = dsm.Tables("PagosClientes")
                gvDatos.OptionsView.ColumnAutoWidth = False
                gvDatos.BestFitColumns()
                gvDatos.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarCombos()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select	Q1.IdCliente,
                                                        Q1.[RUC-Cedula],
                                                        Q1.[Razon Social],
                                                        Q1.Estado,
                                                        Q1.Correo,
                                                        Q1.[Cuenta Contable], 
                                                        Q2.Descripcion, 
                                                        Q1.[Dias Credito]
                                                From faClientes As Q1
                                                Inner Join cCatalogoContable As Q2 
                                                    On Q1.[Cuenta Contable] = Q2.Cuenta And 
                                                    Q1.id_empresa = Q2.id_empresa
                                                Where Q1.id_empresa = {0} ", IdEmpresa), "Clientes")
            gluevCliente.Columns.Clear()
            glueCliente.Properties.DataSource = ds.Tables(0)
            glueCliente.Properties.ValueMember = "IdCliente"
            glueCliente.Properties.DisplayMember = "Razon Social"
            gluevCliente.OptionsView.ColumnAutoWidth = False
            gluevCliente.BestFitColumns()
            glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        glueCliente.EditValue = -1
        tNoNC.EditValue = String.Empty
        gcDatos.DataSource = Nothing
    End Sub

    Private Function Validar() As Boolean
        Try
            Validar = True
            If tNoNC.EditValue = vbNullString Or tNoNC.EditValue = "" Then
                MsgBox("Se debe de digitar el Número de Nota de Crédito para esta transacción", vbOKOnly, "Advertencia")
                Validar = False
                tNoNC.Focus()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub HabilitarFormulario(ByVal Estado As Boolean)
        xtcFormulario.TabPages.Item(0).PageEnabled = Not Estado
        xtcFormulario.TabPages.Item(1).PageEnabled = Estado
    End Sub

    Private Sub CargarFacturas(ByVal IdCliente As Integer)
        Dim ds As New DataSet

        Dim editNumerico As New RepositoryItemTextEdit()
        editNumerico.Mask.MaskType = Mask.MaskType.Numeric
        editNumerico.Mask.EditMask = "n2"
        editNumerico.DisplayFormat.FormatType = FormatType.Numeric
        editNumerico.DisplayFormat.FormatString = "n2"
        editNumerico.EditFormat.FormatType = FormatType.Numeric
        editNumerico.EditFormat.FormatString = "n2"

        ds = objnFG.Consultas(String.Format("SELECT [IdFactura]
                                                   ,[NoFactura]
                                                   ,[Descripcion]
                                                   ,[Fecha]
                                                   ,[Dias Credito]
                                                   ,[Fecha Vencimiento]
                                                   ,[IdCliente]
                                                   ,[Moneda]
                                                   ,[Tipo Cambio]
	                                               ,IIF(Moneda = 'C$', [Sub Total], [Sub Total USD]) [Sub Total]
	                                               ,IIF(Moneda = 'C$', [Descuento], [Descuento USD]) [Descuento]
	                                               ,IIF(Moneda = 'C$', [IVA], [IVA USD]) [IVA]
	                                               ,IIF(Moneda = 'C$', [Total Factura], [Total Factura USD]) [Total Factura]
	                                               ,IIF(Moneda = 'C$', [Total Factura Pagada], [Total Factura USD Pagada]) [Total Factura Pagada]
                                                   ,[Contabilizada]
                                                   ,[Pagada]
	                                               ,[Anulada]
                                             FROM [dbo].[faFacturas]
                                             WHERE Pagada = 0 AND Anulada = 0 AND IdCliente = {0} AND
                                             id_empresa = {1}", IdCliente, IdEmpresa), "Facturas")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.Columns("IdFactura").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("IdFactura").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("IdFactura").Width = 90
        gvRegistros.Columns("IdFactura").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
        gvRegistros.Columns("IdFactura").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

        gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("NoFactura").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("NoFactura").Width = 90
        gvRegistros.Columns("NoFactura").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
        gvRegistros.Columns("NoFactura").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

        gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Descripcion").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Descripcion").Width = 300
        gvRegistros.Columns("Descripcion").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
        gvRegistros.Columns("Descripcion").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

        gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Fecha").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Fecha").Width = 80
        gvRegistros.Columns("Fecha").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
        gvRegistros.Columns("Fecha").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

        gvRegistros.Columns("Dias Credito").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Dias Credito").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Dias Credito").Width = 70
        gvRegistros.Columns("Dias Credito").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
        gvRegistros.Columns("Dias Credito").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

        gvRegistros.Columns("Fecha Vencimiento").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Fecha Vencimiento").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Fecha Vencimiento").Width = 100
        gvRegistros.Columns("Fecha Vencimiento").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
        gvRegistros.Columns("Fecha Vencimiento").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

        gvRegistros.Columns("IdCliente").Visible = False

        gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Moneda").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Moneda").Width = 60
        gvRegistros.Columns("Moneda").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
        gvRegistros.Columns("Moneda").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near
        gvRegistros.Columns("Tipo Cambio").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Tipo Cambio").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Tipo Cambio").Width = 80
        gvRegistros.Columns("Tipo Cambio").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
        gvRegistros.Columns("Tipo Cambio").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

        gvRegistros.Columns("Sub Total").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Sub Total").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Sub Total").ColumnEdit = editNumerico
        gvRegistros.Columns("Sub Total").Width = 80
        gvRegistros.Columns("Sub Total").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
        gvRegistros.Columns("Sub Total").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

        gvRegistros.Columns("Descuento").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Descuento").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Descuento").ColumnEdit = editNumerico
        gvRegistros.Columns("Descuento").Width = 80
        gvRegistros.Columns("Descuento").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
        gvRegistros.Columns("Descuento").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

        gvRegistros.Columns("IVA").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("IVA").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("IVA").ColumnEdit = editNumerico
        gvRegistros.Columns("IVA").Width = 80
        gvRegistros.Columns("IVA").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
        gvRegistros.Columns("IVA").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

        gvRegistros.Columns("Total Factura").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Total Factura").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Total Factura").ColumnEdit = editNumerico
        gvRegistros.Columns("Total Factura").Width = 80
        gvRegistros.Columns("Total Factura").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
        gvRegistros.Columns("Total Factura").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

        gvRegistros.Columns("Total Factura Pagada").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Total Factura Pagada").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Total Factura Pagada").ColumnEdit = editNumerico
        gvRegistros.Columns("Total Factura Pagada").Width = 110
        gvRegistros.Columns("Total Factura Pagada").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
        gvRegistros.Columns("Total Factura Pagada").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

        gvRegistros.Columns("Contabilizada").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Contabilizada").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Contabilizada").Width = 80
        gvRegistros.Columns("Contabilizada").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
        gvRegistros.Columns("Contabilizada").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

        gvRegistros.Columns("Pagada").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Pagada").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Pagada").Width = 60
        gvRegistros.Columns("Pagada").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
        gvRegistros.Columns("Pagada").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

        gvRegistros.Columns("Anulada").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Anulada").OptionsColumn.AllowFocus = False
        gvRegistros.Columns("Anulada").Width = 60
        gvRegistros.Columns("Anulada").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
        gvRegistros.Columns("Anulada").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

        gvRegistros.OptionsView.ColumnAutoWidth = False
    End Sub

#End Region

#Region "Acciones"

    Private Sub xfNotaCreditoClientesvALS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ModuloAccesado = 4
            CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
            HabilitarFormulario(False)
            ActualizarAP()
            tEmpresa.EditValue = IdEmpresa
            teRazonSocial.EditValue = RazonSocial

            With Me.glueCliente.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCliente_EditValueChanged(sender As Object, e As EventArgs) Handles glueCliente.EditValueChanged
        Try
            If glueCliente.EditValue Is Nothing Then
                Exit Sub
            Else
                If glueCliente.EditValue = -1 Then
                    Exit Sub
                End If
            End If
            CargarFacturas(Convert.ToInt32(glueCliente.EditValue))
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs) Handles glueCliente.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Crear"
                    Limpiar()
                    CargarCombos()
                    HabilitarFormulario(True)
                    xtcFormulario.SelectedTabPageIndex = 1
                    deFecha.Enabled = True
                Case "Eliminar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizado") Then
                        MsgBox("No se puede Borrar el registro porque esta Contabilizado", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf gvRegistros.GetFocusedRowCellValue("Anulado") Then
                        MsgBox("No se puede Borrar el registro porque esta Anulado", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                            objnFG.EjecutarComando(String.Format("Delete From faFacturasPagos Where id_empresa = {0} And IdFactura = '{1}' And " &
                                                             "NoFactura = '{2}' And IdPago = {3}; ", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdFactura"),
                                                            gvDatos.GetFocusedRowCellValue("NoFactura"), gvDatos.GetFocusedRowCellValue("IdPago")))
                            MessageBox.Show("Registro eliminado con éxito.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            ActualizarAP()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Imprimir"

                Case "Regresar"
                    Me.Close()
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Ver Detalle"
                    Dim _IdFacturas As String = gvRegistros.GetFocusedRowCellValue("IdFactura")
                    Dim _NoFactura As String = gvRegistros.GetFocusedRowCellValue("NoFactura")
                    Dim _IdCliente As Integer = glueCliente.EditValue
                    Dim _Fecha = Format(deFecha.EditValue, "yyyy/MM/dd")
                    Dim _NoNC = tNoNC.EditValue
                    Dim _Moneda As String = gvRegistros.GetFocusedRowCellValue("Moneda")
                    Dim _TipoCambio = gvRegistros.GetFocusedRowCellValue("Tipo Cambio")

                    If (_IdFacturas <> String.Empty And _IdFacturas <> "" And Not String.IsNullOrEmpty(_Moneda)) Then
                        Dim instancia As New xfDetalleFactura
                        instancia.IdFactura = _IdFacturas
                        instancia.Moneda = _Moneda
                        instancia.NoFactura = _NoFactura
                        instancia.IdCliente = _IdCliente
                        instancia.Fecha = _Fecha
                        instancia.NoNC = _NoNC
                        instancia.TipoCambio = _TipoCambio
                        instancia.ShowDialog()
                        CargarFacturas(glueCliente.EditValue)
                    Else
                        MessageBox.Show("Debe seleccionar un registro.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Case "Cancelar"
                    Limpiar()
                    CargarCombos()
                    HabilitarFormulario(False)
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

End Class