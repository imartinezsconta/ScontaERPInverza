Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.Drawing.Printing
Imports System.IO
Imports DevExpress.XtraEditors

Public Class xfcaEgresosPago
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeROC As New ecaEgresosPago
    Dim objnROC As New NcaEgresos
    Dim Crear As Boolean = False
    Dim objnAC As New nAsientos
    Dim Fi As String
    Dim Ff As String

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
                                                        Select  Q1.IdEgreso,
                                                                Q1.IdCaja,
                                                                Q1.IdFormaPago,
                                                                Q4.Descripcion As [Forma Pago],
                                                                Q1.Fecha,
                                                                Q1.Moneda,
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares],
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralela],
                                                                Q1.IdAsientoContable,
                                                                Q1.Contabilizado,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                        From caEgresosPago As Q1 
                                                        Inner Join caFormasPago As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.IdFormaPago = Q4.IdFormaPago
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And
                                                        Q1.id_empresa = {2} Order By Q1.Fecha", Fi, Ff, IdEmpresa), "EgresosPago")
            If dsm.Tables("EgresosPago").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("EgresosPago")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")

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
            ds = objnFG.Consultas(String.Format("Select IdFormaPago, 
                                                        Descripcion 
                                                 From caFormasPago
                                                 Where id_empresa = {0} And [CC Egreso] <> '' And [CC Egreso] Is Not NUll;", IdEmpresa), "FormasPago")
            gluevFormaPago.Columns.Clear()
            glueFormaPago.Properties.DataSource = ds.Tables(0)
            glueFormaPago.Properties.ValueMember = "IdFormaPago"
            glueFormaPago.Properties.DisplayMember = "Descripcion"
            gluevFormaPago.OptionsView.ColumnAutoWidth = False
            gluevFormaPago.BestFitColumns()
            glueFormaPago.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarCajas()
        Dim ds As New DataSet

        Try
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
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And
                                                    Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Inner Join faPuntoVenta As Q3 On 
                                                    Q1.id_empresa = Q3.id_empresa And 
                                                    Q1.IdPuntoVenta = Q3.IdPuntoVenta
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0 And Q1.Moneda = '{1}'", IdEmpresa, Moneda), "Cajas")
            gluevCaja.Columns.Clear()
            glueCaja.Properties.DataSource = ds.Tables(0)
            glueCaja.Properties.ValueMember = "Id Caja"
            glueCaja.Properties.DisplayMember = "Usuario"
            gluevCaja.OptionsView.ColumnAutoWidth = False
            gluevCaja.BestFitColumns()
            glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueFormaPago.EditValue = -1 Then
                MsgBox("Debe seleccionar la Forma de Pago para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueFormaPago.Select()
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
            ElseIf Val(tTCP.EditValue) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio paralelo para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTCP.Select()
            ElseIf Val(tMC.Text) <= 0 Then
                MsgBox("El valor del monto en Córdobas y su equivalente en dólares debe ser mayor que 0, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tMC.Select()
            ElseIf tROC.EditValue = "" Or tROC.EditValue = vbNullString Then
                MsgBox("Debe de Ingresar el # de ROC de esta Transacción para Continuar", vbOKOnly, "Advertencia")
                Validar = False
                tROC.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function ValidacionPrevia() As Boolean
        ValidacionPrevia = True
        Try
            If glueFormaPago.EditValue = -1 Then
                MsgBox("Debe seleccionar la Forma de Pago para poder continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                glueFormaPago.Focus()
            ElseIf glueCaja.EditValue = -1 Then
                MsgBox("Debe seleccionar la Caja asociada al ROC para poder continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                glueCaja.Focus()
            ElseIf tROC.EditValue = "" Or tROC.EditValue = vbNullString Then
                MsgBox("Debe de Ingresar el # de ROC de esta Transacción para Continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                tROC.Focus()
            ElseIf Val(tTC.EditValue) <= 0 Then
                MsgBox("El Tipo de Cambio para la fecha seleccionada no puede ser cero, por favor corrija", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                tTC.Focus()
            ElseIf Val(tTCP.EditValue) <= 0 Then
                MsgBox("El Tipo de Cambio Päralelo para la fecha seleccionada no puede ser cero, por favor corrija", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                tTCP.Focus()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                ValidacionPrevia = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            glueFormaPago.EditValue = -1
            deFecha.EditValue = Now
            tROC.Text = String.Empty
            glueFormaPago.EditValue = -1
            glueCaja.EditValue = -1
            tDescripcion.Text = String.Empty
            tTC.EditValue = "0.0000"
            tMC.EditValue = "0.00"
            tROC.EditValue = ""
            glueFormaPago.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaEgresosPago_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        CargarAuxiliares()

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueFormaPago.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Then
                MsgBox("Este ROC no puede ser modificado porque puede estar Contabilizado o Anulado")
                Exit Sub
            End If
            Habilitar(False)
            Limpiar()
            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            Crear = False
            Moneda = gvRegistros.GetFocusedRowCellValue("Moneda")
            If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
                tMC.EditValue = gvRegistros.GetFocusedRowCellValue("Valor Cordobas")
            Else
                tMC.EditValue = gvRegistros.GetFocusedRowCellValue("Valor Dolares")
            End If
            tID.Text = gvRegistros.GetFocusedRowCellValue("IdROC")
            tROC.EditValue = gvRegistros.GetFocusedRowCellValue("Moneda")
            glueCaja.EditValue = gvRegistros.GetFocusedRowCellValue("IdCaja")
            glueFormaPago.EditValue = gvRegistros.GetFocusedRowCellValue("IdFormaPago")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
            tTC.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio")
            tTCP.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio Paralelo")
            If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
                LayoutControlItem18.Text = "Total Pago C$"
            Else
                LayoutControlItem18.Text = "Total Pago USD$"
            End If

            tROC.Properties.ReadOnly = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            If deFecha.EditValue <> Nothing Then
                deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
                Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
            Else
                Return 0
            End If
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
                    CargarAuxiliares()
                Case "Egreso C$"
                    Moneda = "C$"
                    CargarCajas()
                    tROC.EditValue = "C$"
                    LayoutControlItem18.Text = "Total Pago C$"
                    CrearROC()
                Case "Egreso USD$"
                    Moneda = "USD$"
                    CargarCajas()
                    tROC.EditValue = "USD$"
                    LayoutControlItem18.Text = "Total Pago USD$"
                    CrearROC()
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        deFecha.Focus()
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizado") Then
                        MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If MsgBox("¿Esta seguro que desea Borrar el ROC?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                            objnFG.EjecutarComando(String.Format("Delete From caEgresosPago Where id_empresa = {0} And IdEgreso = {1} And IdCaja = {2};",
                                                                 IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdEgreso"),
                                                gvRegistros.GetFocusedRowCellValue("IdCaja")))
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

    Private Sub CrearROC()
        Habilitar(False)
        'Limpiar()
        If Moneda = "C$" Then
            tROC.EditValue = "C$"
        Else
            tROC.EditValue = "USD$"
        End If
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.EditValue = Now
        deFecha.Focus()
        tID.Text = ""
        Crear = True
        deFecha.Enabled = True
        deFecha.Properties.ReadOnly = False
        tROC.Properties.ReadOnly = False
        tROC.Enabled = True
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim ds As New DataSet

            Select Case tag
                Case "Guardar"
                    If Validar() Then
                        objeROC.IdEmpresa = IdEmpresa
                        objeROC.IdEgreso = IIf(tID.Text = "", 0, Val(tID.EditValue))
                        objeROC.IdCaja = glueCaja.EditValue
                        objeROC.IdFormaPago = glueFormaPago.EditValue
                        objeROC.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeROC.Concepto = tDescripcion.Text
                        objeROC.Moneda = Moneda
                        objeROC.TasaCambio = Val(tTC.EditValue)
                        objeROC.TasaCambioParalela = Val(tTCP.EditValue)
                        If Moneda = "C$" Then
                            objeROC.ValorCordobas = Val(tMC.EditValue)
                            objeROC.ValorDolares = Val(tMC.EditValue) / Val(tTCP.EditValue)
                        Else
                            objeROC.ValorCordobas = Val(tMC.EditValue) * Val(tTCP.EditValue)
                            objeROC.ValorDolares = Val(tMC.EditValue)
                        End If
                        objeROC.Uc = Usuario
                        objnROC.CaEgresos(objeROC)

                        objnFG.EjecutarComando(String.Format("  DECLARE @IdAsiento VARCHAR(50)
                                                                EXECUTE [spContabilizarEgresosCaja]
                                                                          {0},
                                                                          {1},
                                                                          {2},
                                                                          @IdAsiento OUTPUT,
                                                                          '{3}';",
                                                             IdEmpresa,
                                                             objeROC.IdEgreso,
                                                             objeROC.IdCaja,
                                                             Usuario))
                        ds = objnFG.Consultas(String.Format("Select Coalesce(IdAsientoContable,'') From caEgresosPago
                                                             Where id_empresa = {0} And IdEgreso = {1} And IdCaja = {2};", IdEmpresa,
                                                                                                                           objeROC.IdEgreso,
                                                                                                                            objeROC.IdCaja), "ACE")
                        ImprimirAsiento(ds.Tables(0).Rows(0).Item(0))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)

                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        ReiniciarVariablesCaja()
                    End If
                Case "Regresar"
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()
                    ReiniciarVariablesCaja()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub ImprimirAsiento(IdAsiento As String)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Margins(50, 50, 50, 50)
        Dim Informe As New xrAsientos() With {.DataSource = Nothing}

        Fi = Format(Year(deFecha.EditValue), "0000") & "/" & Format(Month(deFecha.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")
        Ff = Format(Year(deFecha.EditValue), "0000") & "/" & Format(Month(deFecha.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")

        Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, IdAsiento, Fi, Ff)

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.xrTitulo.Text = "Impresión de Asientos Contables"
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.Show(Me)
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub imprimir(idFactura As Integer)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim reporteConfigurado As New xfConfiguraReporteCk
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select idReporte From bcReporte Where id_empresa = {0} and archivo = 'xrFacturaDetalle' ", IdEmpresa), "Logo")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                MsgBox("La empresa no tiene un registro de factura asignado")
            Else
                Dim idReporte
                idReporte = ds.Tables(0).Rows(0).Item(0)

                Dim informe As New xrFacturaDetalle()

                informe = reporteConfigurado.configuraReporte(informe, IdEmpresa, idReporte)
                informe.DataSource = Nothing
                If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                    informe.unitPrice.TextFormatString = "{0:C$0.00}"
                    informe.lineTotal.TextFormatString = "{0:C$0.00}"
                    informe.total.TextFormatString = "{0:C$0.00}"

                    informe.DataSource = objnFG.Consultas(String.Format("
                            select em.ruc,
	                        fac.NoFactura, 	
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        fac.[Dias Credito] as diaCredito,
	                        fac.Fecha,
	                        cli.[Razon Social] as cliente,
                            cli.[Direccion],
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario] + coalesce(q1.[IVA], 0) as precioUnitario,
	                        q1.[Total Factura] as totalProducto,
	                        SUM(q1.[Total Factura]) total
                        from faFacturasDetalle AS Q1 
                        INNER JOIN faFacturas fac
	                        on fac.IdFactura = q1.IdFactura and fac.id_empresa = {1}
                        INNER JOIN ciCatalogoEP AS cce 
	                        ON Q1.IdEquipoProducto = cce.IdEquipoProducto AND cce.id_empresa = {1}
                        INNER JOIN mseEmpresas em
	                        on em.id_empresa = fac.id_empresa
                        INNER JOIN faClientes cli
	                        on cli.IdCliente = fac.IdCliente and cli.id_empresa = fac.id_empresa
                        Where Q1.IdFactura = {0} AND Q1.id_empresa = {1}
                        group by em.ruc,
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        cli.[Razon Social],
                            cli.[Direccion],
	                        fac.[Dias Credito],
	                        fac.Fecha,
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario],
                            q1.[IVA],
	                        q1.[Total Factura],
	                        fac.NoFactura", idFactura, IdEmpresa), "fac")
                Else
                    informe.unitPrice.TextFormatString = "{0:$0.00}"
                    informe.lineTotal.TextFormatString = "{0:$0.00}"
                    informe.total.TextFormatString = "{0:$0.00}"

                    informe.DataSource = objnFG.Consultas(String.Format("
                            select em.ruc,
	                        fac.NoFactura, 	
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        fac.[Dias Credito] as diaCredito,
	                        fac.Fecha,
	                        cli.[Razon Social] as cliente,
                            cli.[Direccion],
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario USD] + coalesce(q1.[IVA USD], 0) as precioUnitario,
	                        q1.[Total Factura USD] as totalProducto,
	                        SUM(q1.[Total Factura USD]) total
                        from faFacturasDetalle AS Q1 
                        INNER JOIN faFacturas fac
	                        on fac.IdFactura = q1.IdFactura and fac.id_empresa = {1}
                        INNER JOIN ciCatalogoEP AS cce 
	                        ON Q1.IdEquipoProducto = cce.IdEquipoProducto AND cce.id_empresa = {1}
                        INNER JOIN mseEmpresas em
	                        on em.id_empresa = fac.id_empresa
                        INNER JOIN faClientes cli
	                        on cli.IdCliente = fac.IdCliente and cli.id_empresa = fac.id_empresa
                        Where Q1.IdFactura = {0} AND Q1.id_empresa = {1}
                        group by em.ruc,
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        cli.[Razon Social],
                            cli.[Direccion],
	                        fac.[Dias Credito],
	                        fac.Fecha,
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario USD],
                            q1.[IVA USD],
	                        q1.[Total Factura USD],
	                        fac.NoFactura", idFactura, IdEmpresa), "fac")
                End If
                If informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    Reporte.PrintControl1.PrintingSystem = informe.PrintingSystem
                    informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.ShowDialog()
                Else
                    DialogodeEspera.Close()
                    MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                End If
            End If
            DialogodeEspera.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            DialogodeEspera.Close()
        End Try
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = Val(tTC.EditValue)
    End Sub

    Private Sub glueCaja_Popup(sender As Object, e As EventArgs) Handles glueCaja.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueFormaPago_Popup(sender As Object, e As EventArgs) Handles glueFormaPago.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueIdTipoROC_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit2_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    'Private Sub cbTROC_SelectedIndexChanged(sender As Object, e As EventArgs)
    '    If cbTROC.Text = "ROC x Anticipo" Then
    '        glueIdTipoROC.Properties.ReadOnly = True
    '        glueIdTipoROC.EditValue = 18
    '    Else
    '        glueIdTipoROC.Properties.ReadOnly = False
    '    End If
    'End Sub

    'Private Sub tROC_LostFocus(sender As Object, e As EventArgs) Handles tROC.LostFocus
    '    Dim ds As New DataSet

    '    ds = objnFG.Consultas(String.Format("
    '                                        IF NOT EXISTS(Select ROC From caROC Where id_empresa = {0} And ROC = '{1}')
    '                                        BEGIN
    '                                            SELECT 1
    '                                        END
    '                                        ELSE
    '                                        BEGIN
    '                                            SELECT 0
    '                                        END
    '                                    ", IdEmpresa, tROC.Text), "ValidaROC")
    '    If ds.Tables(0).Rows(0).Item(0) = 1 Then
    '        Exit Sub
    '    Else
    '        MsgBox("El ROC que intenta Ingresar ya esta registrado en el sistema, por favor verifique", vbOKOnly, "Advertencia")
    '        tROC.Select()
    '    End If
    'End Sub
End Class