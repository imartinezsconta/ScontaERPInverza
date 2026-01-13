Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports System.Drawing.Printing
Imports System.IO
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors

Public Class xfcaRetIndependiente
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeRetIndep As New ecaRetencionIndependiente
    Dim objnRetIndep As New ncaRetencionIndependiente
    Dim Crear As Boolean = False
    Dim MROC As String
    Dim columnaModificada As String

    Private Sub CargarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        wuiBotonesAcciones.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
        wuiBotones.Buttons(4).Properties.Enabled = Opc
        wuiBotones.Buttons(5).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim Fi As String
        Dim dsm As New DataSet
        Dim Ff As String

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Set DateFormat DMY;
                                                       Select Q1.IdDocumento,
                                                              Q1.IdRetencion,
                                                              Q5.Descripcion As Retencion,
                                                              Q1.IdCliente,
                                                              Q2.[Razon Social],
                                                              Q1.[Id Caja],
                                                              Q3.Usuario,
                                                              Q1.Fecha,
                                                              Q1.IdFormaPago,
                                                              Q4.Descripcion,
                                                              Q1.IdFactura,
                                                              Q1.Concepto,
                                                              Q1.[Tasa Cambio],
                                                              Q1.[Tasa Cambio Paralelo],
                                                              CASE WHEN Q1.Moneda = 'C$' THEN  Q1.[Retencion C$] ELSE 0 END AS [Retencion C$],
                                                              CASE WHEN Q1.Moneda = 'USD$' THEN Q1.[Retencion USD$] ELSE 0 END AS [Retencion USD$],
                                                              Q1.Moneda,
                                                              Q1.Referencia,
                                                              Q1.Contabilizado,
                                                              Q1.[Asiento Contable],
                                                              Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                              Q1.Anulado,
                                                              Q1.uc,
                                                              Q1.um,
                                                              Q1.fc,
                                                              Q1.fm
                                                       From caRetencionIndependiente As Q1 
                                                       Inner Join faClientes As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente 
                                                       Inner Join caCajas As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[Id Caja] = Q3.[Id Caja]
                                                       Inner Join caFormasPago As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.IdFormaPago = Q4.IdFormaPago
                                                       Inner Join faRetenciones As Q5 On Q1.id_empresa = Q5.id_empresa And Q1.IdRetencion = Q5.IdRetencion
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And 
                                                       Q1.id_empresa = {2} Order By Q1.Fecha", Fi, Ff, IdEmpresa), "RetencionesIndep")
            If dsm.Tables("RetencionesIndep").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("RetencionesIndep")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Retencion C$").Summary.Add(Data.SummaryItemType.Sum, "Retencion C$", "{0:n2}")
                gvRegistros.Columns.Item("Retencion USD$").Summary.Add(Data.SummaryItemType.Sum, "Retencion USD$", "{0:n2}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Q1.IdCliente, 
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.[Cuenta Contable] As [Cuenta x Cobrar],
                                                        Q2.Descripcion 
                                                From faClientes As Q1 
                                                Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
            gluevCliente.Columns.Clear()
            glueCliente.Properties.DataSource = ds.Tables(0)
            glueCliente.Properties.ValueMember = "IdCliente"
            glueCliente.Properties.DisplayMember = "Razon Social"
            gluevCliente.OptionsView.ColumnAutoWidth = False
            gluevCliente.BestFitColumns()
            glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja], 
                                                        Q1.[Fecha Apertura], 
                                                        Q1.Usuario, 
                                                        Q1.IdPuntoVenta, 
                                                        Q3.Ubicacion, 
                                                        Q1.[Tipo Caja], 
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion, 
                                                        Q1.Moneda 
                                                From caCajas As Q1 
                                                Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Inner Join faPuntoVenta As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdPuntoVenta = Q3.IdPuntoVenta
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0", IdEmpresa), "Cajas")
            gluevCaja.Columns.Clear()
            glueCaja.Properties.DataSource = ds.Tables(0)
            glueCaja.Properties.ValueMember = "Id Caja"
            glueCaja.Properties.DisplayMember = "Usuario"
            gluevCaja.OptionsView.ColumnAutoWidth = False
            gluevCaja.BestFitColumns()
            glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdFormaPago, 
                                                        Descripcion 
                                                 From caFormasPago 
                                                 Where id_empresa = {0}", IdEmpresa), "FormasPago")
            gluevFormaPago.Columns.Clear()
            glueFormaPago.Properties.DataSource = ds.Tables(0)
            glueFormaPago.Properties.ValueMember = "IdFormaPago"
            glueFormaPago.Properties.DisplayMember = "Descripcion"
            gluevFormaPago.OptionsView.ColumnAutoWidth = False
            gluevFormaPago.BestFitColumns()
            glueFormaPago.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdRetencion,
                                                        CodigoDGI,
                                                        Descripcion,
                                                        Porcentaje,
                                                        [Monto Minimo] 
                                                From faRetenciones 
                                                Where id_empresa = {0} And Efectuadas = 1", IdEmpresa), "Ret")
            gluevRet.Columns.Clear()
            gluevRet.OptionsView.ColumnAutoWidth = False
            glueRet.Properties.DataSource = ds.Tables(0)
            glueRet.Properties.ValueMember = "IdRetencion"
            glueRet.Properties.DisplayMember = "Descripcion"
            gluevRet.OptionsView.ColumnAutoWidth = False
            gluevRet.BestFitColumns()
            glueRet.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "IdCentroCosto"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaRetIndependiente_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        CargarAuxiliares()

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueFormaPago.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueRet.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            glueFormaPago.EditValue = -1
            deFecha.EditValue = Now
            glueCliente.EditValue = -1
            tReferencia.Text = String.Empty
            glueFormaPago.EditValue = -1
            glueCaja.EditValue = -1
            tDescripcion.Text = String.Empty
            tTC.EditValue = "0.0000"
            gcDatos.DataSource = Nothing
            teTCP.EditValue = "0.0000"
            tReferencia.EditValue = ""
            glueFormaPago.EditValue = -1
            glueRet.EditValue = -1
            gcRegistros.DataSource = Nothing
            gvDatos.Columns.Clear()
            gcDatos.DataSource = Nothing
            glueCC.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function ValidarDetallePagado() As Boolean
        Dim J As Integer = 0
        For i = 0 To gvRegistros.DataRowCount - 1
            If (gvRegistros.GetRowCellValue(i, "A Pagar C$") <= 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0) Or
                (gvRegistros.GetRowCellValue(i, "A Pagar USD$") <= 0 And gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0) Then
                J = J + 1
            End If
        Next i

        If J = 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueFormaPago.EditValue = -1 Then
                MsgBox("Debe seleccionar la Forma de Pago para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueFormaPago.Select()
            ElseIf glueCliente.EditValue = -1 Then
                MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCliente.Select()
            ElseIf glueCaja.EditValue = -1 Then
                MsgBox("Debe seleccionar la Caja asociada al ROC para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCaja.Select()
            ElseIf tDescripcion.Text = "" Or tDescripcion.Text = vbNullString Then
                MsgBox("El Concepto del ROC no debe ser vacío, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tDescripcion.Select()
            ElseIf Val(tTC.EditValue) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTC.Select()
            ElseIf Val(teTCP.EditValue) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio paralelo para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                teTCP.Select()
            ElseIf tReferencia.EditValue = "" Or tReferencia.EditValue = vbNullString Then
                MsgBox("Debe de Ingresar el # de Documento de Referencia para esta Retención", vbOKOnly, "Advertencia")
                Validar = False
                tReferencia.Select()
            ElseIf Not ValidarDetallePagado() Then
                MsgBox("Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", vbOKOnly, "Error")
                Validar = False
                teTCP.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
            ElseIf glueRet.EditValue = -1 Or glueRet.EditValue = 0 Then
                Validar = False
                MsgBox("Debe seleccionar la Retención que se debe de Aplicar para poder continuar", vbOKOnly, "Advertencia")
                glueRet.Select()
            ElseIf UtilizaCC And glueCC.EditValue = -1 Then
                Validar = False
                MsgBox("Debe seleccionar el Centro de Costo ya que esta empresa tiene habilitado el uso para poder continuar", vbOKOnly, "Advertencia")
                glueCC.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If IsDBNull(ds.Tables(0).Rows.Count) Then
            Return 0
        ElseIf ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 8
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "FC"
                    Moneda = "C$"
                    LabelControl12.Text = "RETENCIONES INDEPENDIENTES EN C$"
                    Try
                        Habilitar(False)
                        Limpiar()
                        CargarAuxiliares()
                        xtcPestañas.SelectedTabPageIndex = 1
                        deFecha.EditValue = Now
                        deFecha.Focus()
                        tID.Text = ""
                        Crear = True
                        deFecha.Enabled = True
                        tReferencia.Properties.ReadOnly = False
                        glueCliente.Properties.ReadOnly = False
                        glueCliente.Enabled = True
                        tReferencia.Enabled = True
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "FD"
                    Moneda = "USD$"
                    LabelControl12.Text = "RETENCIONES INDEPENDIENTES EN USD$"
                    Try
                        Habilitar(False)
                        Limpiar()
                        CargarAuxiliares()
                        xtcPestañas.SelectedTabPageIndex = 1
                        deFecha.EditValue = Now
                        deFecha.Focus()
                        tID.Text = ""
                        Crear = True
                        deFecha.Enabled = True
                        tReferencia.Properties.ReadOnly = False
                        glueCliente.Properties.ReadOnly = False
                        glueCliente.Enabled = True
                        tReferencia.Enabled = True
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        deFecha.Focus()
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                        MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If MsgBox("¿Esta seguro que desea Borrar la Retención?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                            objnFG.EjecutarComando(String.Format("Delete From faFacturasPagos Where id_empresa = {0} And ROC = '{1}';
                                                                  Delete From caRetencionIndependienteDetalle Where id_empresa = {0} And IdDocumento = '{1}';
                                                                  Delete From caRetencionIndependiente Where id_empresa = {0} And IdDocumento = '{1}'; ",
                                                                 IdEmpresa,
                                                                 gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    ds = objnFG.Consultas(String.Format("Select Q1.IdArchivoPlantilla,
                                                                Q2.Voucher 
                                                        From faTipoFactura As Q1
                                                        Inner Join faReporteFactura As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdArchivoPlantilla = Q2.IdArchivo
                                                        Where Q1.id_empresa = {0} And Q1.IdTipoFactura = '{1}'",
                                                          IdEmpresa, gvRegistros.GetFocusedRowCellValue("Tipo Factura")), "Plantilla")
                    Dim dl As New DataSet
                    Dim Informe As New PlantillaFactura
                    Dim InformeV As New PlantillaFacturaVoucher

                    dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Dim fCF As New xfConfigurarPlantillaFactura
                    Dim Margenes As New Margins(0, 0, 0, 0)

                    If ds.Tables(0).Rows.Count > 0 Then

                        If ds.Tables(0).Rows(0).Item(1) = False Then
                            Informe = fCF.ConfigurarFactura(Informe, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            Informe.DataSource = Nothing
                            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},{1})", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFactura")

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                Informe.xpLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    Informe.xpLogo.Sizing = PictureSizeMode.Stretch
                                    Informe.xpLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If

                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                Informe.Margins = Margenes
                                Informe.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                            End If
                        Else
                            InformeV = fCF.ConfigurarFactura(InformeV, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            InformeV.DataSource = Nothing
                            InformeV.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},{1})", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFactura")

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                InformeV.xpLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    InformeV.xpLogo.Sizing = PictureSizeMode.Stretch
                                    InformeV.xpLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If

                            If InformeV.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = InformeV.PrintingSystem
                                InformeV.Margins = Margenes
                                InformeV.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                            End If
                        End If
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim ds As New DataSet

            Select Case tag
                Case "Guardar"
                    'Dim ds As New DataSet
                    Dim IdPago As Integer = 0
                    Dim i As Integer = 0
                    Dim TotalCordobas As Double = gvDatos.Columns("A Pagar C$").SummaryItem.SummaryValue
                    Dim TotalDolares As Double = gvDatos.Columns("A Pagar USD$").SummaryItem.SummaryValue

                    Try
                        If Validar() Then
                            objeRetIndep.IdEmpresa = IdEmpresa
                            objeRetIndep.IdDocumento = Val(tID.EditValue)
                            objeRetIndep.IdRetencion = glueRet.EditValue
                            objeRetIndep.Referencia = tReferencia.EditValue
                            objeRetIndep.IdCliente = glueCliente.EditValue
                            objeRetIndep.IdCaja = glueCaja.EditValue
                            objeRetIndep.IdFactura = ""
                            objeRetIndep.NoFactura = ""
                            objeRetIndep.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                            objeRetIndep.IdFormaPago = glueFormaPago.EditValue
                            objeRetIndep.Concepto = tDescripcion.Text
                            objeRetIndep.TC = Val(tTC.EditValue)
                            objeRetIndep.TCP = Val(teTCP.EditValue)
                            objeRetIndep.RetencionC = TotalCordobas
                            objeRetIndep.RetencionD = TotalDolares
                            objeRetIndep.Moneda = Moneda
                            objeRetIndep.AplicadoBanco = False
                            objeRetIndep.Anulado = False
                            objeRetIndep.Contabilizado = False
                            objeRetIndep.AsientoContable = ""
                            If UtilizaCC Then
                                objeRetIndep.IdCentroCosto = glueCC.EditValue
                            Else
                                objeRetIndep.IdCentroCosto = 0
                            End If
                            objeRetIndep.Uc = Usuario
                            objnRetIndep.spcaRetIndep(objeRetIndep)

                            For i = 0 To gvDatos.DataRowCount - 1
                                If gvDatos.GetRowCellValue(i, "A Pagar C$") > 0 And gvDatos.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                                    objnFG.EjecutarComando(String.Format("  SET DATEFORMAT YMD; 
                                                                            Execute spFacturasPagoRI    {0},
                                                                                                        {1},
                                                                                                        '{2}',
                                                                                                        '{3}',
                                                                                                        '{4}',
                                                                                                        {5},
                                                                                                        '{6}',
                                                                                                        '{7}',
                                                                                                        '{8}',
                                                                                                        '{9}',
                                                                                                        {10},
                                                                                                        {11},
                                                                                                        {12},
                                                                                                        {13},
                                                                                                        '{14}',
                                                                                                        {15},
                                                                                                        {16},
                                                                                                        {17};",
                                                         IdEmpresa,
                                                         IdPago,
                                                         gvDatos.GetRowCellValue(i, "Id"),
                                                         gvDatos.GetRowCellValue(i, "NoFactura"),
                                                         objeRetIndep.IdDocumento,
                                                         glueCliente.EditValue,
                                                         Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                         "Retención Independiente",
                                                         objeRetIndep.Referencia,
                                                         objeRetIndep.Moneda,
                                                         Val(tTC.EditValue),
                                                         Val(teTCP.EditValue),
                                                         gvDatos.GetRowCellValue(i, "A Pagar C$"),
                                                         gvDatos.GetRowCellValue(i, "A Pagar USD$"),
                                                         Usuario,
                                                         glueRet.EditValue,
                                                         objeRetIndep.IdDocumento,
                                                         IIf(UtilizaCC, glueCC.EditValue, 0)))

                                    objnFG.EjecutarComando(String.Format("Execute spcaRetencionIndependienteDetalle 
                                                                {0},{1},{2},{3},{4},'{5}','{6}',{7},{8},'{9}'",
                                                                IdEmpresa,
                                                                objeRetIndep.IdDocumento,
                                                                glueRet.EditValue,
                                                                glueCliente.EditValue,
                                                                glueCaja.EditValue,
                                                                gvDatos.GetRowCellValue(i, "Id"),
                                                                gvDatos.GetRowCellValue(i, "NoFactura"),
                                                                gvDatos.GetRowCellValue(i, "A Pagar C$"),
                                                                gvDatos.GetRowCellValue(i, "A Pagar USD$"),
                                                                Usuario))
                                End If
                            Next i
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)

                            Habilitar(True)
                            Limpiar()
                            xtcPestañas.SelectedTabPageIndex = 0
                            CargarAP()
                            ActualizarAP()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                Case "Regresar"
                    Habilitar(True)
                    Limpiar()
                    CargarAuxiliares()
                    CargarAP()
                    ActualizarAP()
                    xtcPestañas.SelectedTabPageIndex = 0
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalle_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalle.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        teTCP.EditValue = Val(tTC.EditValue)
    End Sub

    Private Sub glueCliente_EditValueChanged(sender As Object, e As EventArgs) Handles glueCliente.EditValueChanged
        Dim dsm As New DataSet

        Try
            If glueCliente.EditValue <> -1 Then
                Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                gcDatos.DataSource = Nothing
                objnFG.ConsultaEspecial(dsm, String.Format("UPDATE faFacturas 
                                                            Set 
                                                                [Total Factura Pagada] = 0, 
                                                                [Total Factura USD Pagada] = 0 
                                                            Where id_empresa = {0} And 
                                                            [Total Factura Pagada] Is NULL;

                                                            UPDATE faFacturas 
                                                            Set 
                                                                [Total Factura USD Pagada] = 0 
                                                            Where id_empresa = {0} And
                                                            [Total Factura USD Pagada] Is NULL;

                                                            Select  Q1.IdFactura As Id,
                                                                    Q1.NoFactura,
                                                                    Q1.[Dias Credito],
                                                                    Q1.[Fecha Vencimiento],
                                                                    Q1.Descripcion,
                                                                    Q1.Moneda,
                                                                    (Q1.[Total Factura] - Q1.[Total Factura Pagada]) As [Saldo Cordobas],
                                                                    (Q1.[Total Factura USD] - Q1.[Total Factura USD Pagada]) As [Saldo Dolares],
                                                                    0.0000 As [A Pagar C$], 
                                                                    0.0000 As [A Pagar USD$]
                                                            From faFacturas As Q1 
                                                            Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q2.id_empresa = {0}
                                                            Where Q1.id_empresa = {0} And Q1.IdCliente = {1} And Q1.Pagada = 0 And Q1.Anulada = 0 
                                                            And Q1.Contabilizada = 1 And Q1.Fecha <= '{2}' Order By Q1.Fecha",
                                                           IdEmpresa, glueCliente.EditValue, sFecha), "Facturas")
                If dsm.Tables("Facturas").Rows.Count > 0 Then
                    gcDatos.DataSource = dsm.Tables("Facturas")
                    gvDatos.OptionsView.ColumnAutoWidth = False
                    gvDatos.BestFitColumns()

                    gvDatos.Columns("Id").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("Id").Width = 40
                    gvDatos.Columns("NoFactura").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("NoFactura").Width = 70
                    gvDatos.Columns("Dias Credito").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("Dias Credito").Width = 100
                    gvDatos.Columns("Fecha Vencimiento").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("Fecha Vencimiento").Width = 100
                    gvDatos.Columns("Descripcion").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("Descripcion").Width = 200
                    gvDatos.Columns("Moneda").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("Moneda").Width = 55
                    gvDatos.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("Saldo Cordobas").Width = 90
                    gvDatos.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                    gvDatos.Columns("Saldo Dolares").Width = 90

                    ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualC.Mask.EditMask = "n2"
                    ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualC.DisplayFormat.FormatString = "n2"

                    ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualD.DisplayFormat.FormatString = "n2"
                    ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualD.Mask.EditMask = "n2"

                    gvDatos.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvDatos.Columns("A Pagar C$").Width = 90
                    gvDatos.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvDatos.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvDatos.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvDatos.Columns("A Pagar USD$").Width = 90

                    gvDatos.GroupSummary.Add()

                    gvDatos.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                    gvDatos.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                    gvDatos.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                    gvDatos.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
                Else
                    MsgBox("No hay registros de Facturas para el Cliente: " & glueCliente.GetSelectedDataRow("Razon Social"), vbOKOnly, "Advertencia")
                    glueCliente.Focus()
                    gcDatos.DataSource = Nothing
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDatos.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)

            Dim cMoneda As GridColumn = Vista.Columns("Moneda")
            Dim cSaldoPagarC As GridColumn = Vista.Columns("A Pagar C$")
            Dim cSaldoPagarD As GridColumn = Vista.Columns("A Pagar USD$")
            Dim cSaldoC As GridColumn = Vista.Columns("Saldo Cordobas")
            Dim cSaldoD As GridColumn = Vista.Columns("Saldo Dolares")

            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vSaldoPagarC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarC), Double)
            Dim vSaldoPagarD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarD), Double)
            Dim vSaldoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoC), Double)
            Dim vSaldoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoD), Double)

            Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.EditValue))

            If columnaModificada = "A Pagar USD$" Then
                Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", Math.Round((vSaldoPagarD * Val(teTCP.EditValue)), 2))
                If vMoneda = "C$" And Math.Round((vSaldoPagarD * Val(teTCP.EditValue)), 2) > vSaldoC Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "El valor a pagar digitado en CORDOBAS es mayor que el Saldo pendiente por pagar, por favor verifique")
                End If
            ElseIf columnaModificada = "A Pagar C$" Then
                Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", Math.Round((vSaldoPagarC / Val(teTCP.EditValue)), 2))
                If vMoneda = "USD$" And Math.Round((vSaldoPagarC / Val(teTCP.EditValue)), 2) > vSaldoD Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarD, "El valor a pagar digitado en DOLARES es mayor que el Saldo pendiente por pagar, por favor verifique")
                End If
            End If

            If vMoneda = "Dolares" And vSaldoPagarD > vSaldoD Then
                e.Valid = False
                Vista.SetColumnError(cSaldoPagarD, "El valor a pagar digitado en DOLARES es mayor que el Saldo pendiente por pagar, por favor verifique")
            ElseIf vMoneda = "Cordobas" And vSaldoPagarC > vSaldoC Then
                e.Valid = False
                Vista.SetColumnError(cSaldoPagarC, "El valor a pagar digitado en CORDOBAS es mayor que el Saldo pendiente por pagar, por favor verifique")
            End If

            If Tasa = 0 Then
                e.Valid = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDatos.CellValueChanged
        Try
            If Val(teTCP.EditValue) <= 0 Then
                MsgBox("No se puede Actualizar el Pago porque no hay Tasa de Cambio Paralelo, por favor verifique para continuar", vbOKOnly, "Error")
                teTCP.Focus()
                Return
            End If

            If e.Column.FieldName.ToString = "A Pagar C$" Then
                columnaModificada = "A Pagar C$"
            ElseIf e.Column.FieldName.ToString = "A Pagar USD$" Then
                columnaModificada = "A Pagar USD$"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCaja_Popup(sender As Object, e As EventArgs) Handles glueCaja.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs) Handles glueCliente.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueFormaPago_Popup(sender As Object, e As EventArgs) Handles glueFormaPago.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class