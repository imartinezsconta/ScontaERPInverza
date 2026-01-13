Imports System.IO
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.Utils
Imports System.ComponentModel

Partial Public Class xfRFDetalleFacturacion

    Dim objnFG As New nFuncionesGenerales
    Dim objnBancos As New nDocumentosBancos
    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 3
        'CargarFechas(ModuloAccesado, dePeriodo.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Try

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  IdFactura,
                                                                IdAsientoContable,
                                                                NoFactura,
                                                                [Tipo Factura],
                                                                Fecha,
                                                                [Razon Social],
                                                                ROUND([Sub Total],2) AS [Sub Total],
                                                                ROUND(IVA,2) AS IVA,
                                                                ROUND([Total Factura],2) AS [Total Factura]
                                                        From fReporteFiscalDetalleFacturacion({0},{1},{2},'{3}') 
                                                        ORDER BY [Fecha]", IdEmpresa,
                                                                                              Year(dePeriodo.EditValue),
                                                                                              Month(dePeriodo.EditValue),
                                                                                              Usuario), "DF")
            If dsm.Tables("DF").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("DF")

                gvRegistros.Columns("IdFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdAsientoContable").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Tipo Factura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Razon Social").OptionsColumn.AllowEdit = False
                gvRegistros.Columns.Item("Razon Social").Width = 150
                gvRegistros.Columns("Sub Total").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IVA").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Total Factura").OptionsColumn.AllowEdit = False
                'gvRegistros.Columns("Pagada").OptionsColumn.AllowEdit = False
                'gvRegistros.Columns("IdEntrada").OptionsColumn.AllowEdit = False
                'gvRegistros.Columns("Seleccionada").OptionsColumn.AllowEdit = True

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "Sub Total: {0:n2}")
                gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "Total: {0:n2}")
                gvRegistros.Columns.Item("Total Factura").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Factura", "Total Factura: {0:n2}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDeclaraciones()
        Dim dsm As New DataSet
        Try
            gcDetalleDeclarado.DataSource = Nothing
            gvDetalleDeclarado.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SELECT [id_empresa]
                                                              ,[Año]
                                                              ,[Mes]
                                                              ,[Alcaldia]
                                                              ,[Otros Ingresos]
                                                              ,[Alcaldia Uno Porciento]
                                                              ,[Servicio Basura]
                                                              ,[Total Impuestos]
                                                              ,[Retenciones Municipales]
                                                              ,[Sub Total]
                                                              ,[Ingresos Gravados]
                                                              ,[Ingresos Excentos]
                                                              ,[Debito Fiscal]
                                                              ,[Credito Fiscal]
                                                              ,[Saldo Favor Mes Anterior]
                                                              ,[Saldo IVA]
                                                              ,[Ingresos Anticipos]
                                                              ,[Anticipos Uno Porciento]
                                                              ,[Anticipos Saldo Mes Anterior]
                                                              ,[Retencion POS]
                                                              ,[Retencion Anticipada]
                                                              ,[Saldo Anticipos]
                                                              ,[Retenciones Clientes]
                                                              ,[Retencion POS Clientes]
                                                              ,[Saldo Retenciones Clientes]
                                                              ,[CxP Anticipos]
                                                              ,[CxP Retenciones]
                                                              ,[CxP IVA]
                                                              ,[CxP Alcaldia Local]
                                                              ,[CxP Saldo]
                                                              ,[Total DGI]
                                                              ,[Declarado]
                                                              ,[Asiento IVA Acreditable]
                                                              ,[Asiento Anticipo IR]
                                                              ,[Asiento Impuestos Municipales]
                                                              ,[uc]
                                                              ,[um]
                                                              ,[fc]
                                                              ,[fm]
                                                          FROM [dbo].[rfDetalleRubrosDeclaracion]
                                                          WHERE id_empresa = {0}
                                                          ORDER BY id_empresa,Año,Mes;", IdEmpresa), "DF")
            If dsm.Tables("DF").Rows.Count > 0 Then
                gcDetalleDeclarado.DataSource = dsm.Tables("DF")

                'gvRegistros.GroupSummary.Add()
                'gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "Sub Total: {0:n2}")
                'gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "Total: {0:n2}")
                'gvRegistros.Columns.Item("Total Factura").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Factura", "Total Factura: {0:n2}")

                gvDetalleDeclarado.OptionsView.ColumnAutoWidth = False
                gvDetalleDeclarado.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        tAlcaldia.EditValue = 0.00
        tOtrosIngresos.EditValue = 0.00
        tUnporCiento.EditValue = 0.00
        tBasura.EditValue = 0.00
        tTotalImpuesto.EditValue = 0.00
        tRetencionMunicipales.EditValue = 0.00
        tSubtotalAlcaldia.EditValue = 0.00
        tIngresosGravados.EditValue = 0.00
        tIngresosExento.EditValue = 0.00
        tDebidoFiscal.EditValue = 0.00
        tCreditoFiscal.EditValue = 0.00
        tSalvoafavormesantIVA.EditValue = 0.00
        tSaldoaPagar.EditValue = 0.00
        tIngresos.EditValue = 0.00
        tUnPorCientoAnticipos.EditValue = 0.00
        tSalvoafavormesanterior.EditValue = 0.00
        tRetencionPOS.EditValue = 0.00
        tRetencionAnticipada.EditValue = 0.00
        tSaldoaPagarAnticipo.EditValue = 0.00
        tRetencionClientes.EditValue = 0.00
        tPOS.EditValue = 0.00
        tSumaRetencionClientes.EditValue = 0.00
        tAnticiposCXP.EditValue = 0.00
        tRetencionesCXP.EditValue = 0.00
        tIvaCXP.EditValue = 0.00
        tAlcaldiaLocal.EditValue = 0.00
        tSumaCXP.EditValue = 0.00
        tTotalDGI.EditValue = 0.00
    End Sub


    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim dt As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim SubTotal As Double
            Dim IVA As Double
            Dim Total As Double
            Dim Periodo As Integer = 0

            Select Case tag
                Case "Cargar"
                    ActualizarAP()
                    dt = Nothing
                    dt = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                        SELECT Año
	                                                        FROM [rfDetalleRubrosDeclaracion]
	                                                        WHERE id_empresa = {0}	
                                                        )
                                                        BEGIN 
	                                                        SELECT 'SIN REGISTROS', -2
                                                        END
                                                        ELSE
                                                        BEGIN
	                                                        IF NOT EXISTS (
		                                                        SELECT Año
		                                                        FROM [rfDetalleRubrosDeclaracion]
		                                                        WHERE id_empresa = {0} AND Año = {1} AND Mes = {2}		
	                                                        )
	                                                        BEGIN
		                                                        SELECT 'SIN PERIODO', -1
	                                                        END
	                                                        ELSE
	                                                        BEGIN
		                                                        SELECT 'CON DATOS' , COALESCE([Debito Fiscal],0) - COALESCE([Credito Fiscal],0) - COALESCE([Saldo Favor Mes Anterior],0)
		                                                        FROM [rfDetalleRubrosDeclaracion]
		                                                        WHERE id_empresa = {0} AND Año = {1} AND Mes = {2}	
	                                                        END
                                                        END",
                                                IdEmpresa,
                                                IIf(Month(deFF.EditValue) = 1, (Year(deFI.EditValue) - 1), Year(deFI.EditValue)),
                                                IIf(Month(deFF.EditValue) = 1, 12, (Month(deFF.EditValue) - 1))), "ED")
                    If dt.Tables(0).Rows(0).Item(0) = "SIN REGISTROS" Then
                        tSalvoafavormesantIVA.Properties.ReadOnly = False
                        tSalvoafavormesantIVA.Enabled = True
                        tSalvoafavormesanterior.Properties.ReadOnly = False
                        tSalvoafavormesanterior.Enabled = True
                    ElseIf dt.Tables(0).Rows(0).Item(0) = "SIN PERIODO" Then
                        tSalvoafavormesantIVA.Properties.ReadOnly = False
                        tSalvoafavormesantIVA.Enabled = True
                        If Month(deFF.EditValue) = 1 Then
                            tSalvoafavormesanterior.Properties.ReadOnly = True
                            tSalvoafavormesanterior.Enabled = False
                        Else
                            tSalvoafavormesanterior.Properties.ReadOnly = False
                            tSalvoafavormesanterior.Enabled = True
                        End If
                    ElseIf dt.Tables(0).Rows(0).Item(0) = "CON DATOS" Then
                        tSalvoafavormesanterior.Properties.ReadOnly = True
                        tSalvoafavormesanterior.Enabled = False
                        tSalvoafavormesantIVA.Properties.ReadOnly = True
                        tSalvoafavormesantIVA.Enabled = False
                    End If
                    ModuloAccesado = 3
                Case "Retencion x Cliente"
                    Dim RetetencionCliente As Form = New xfConsultaDetalleRetencionxCliente()
                    RetetencionCliente.ShowDialog()
                Case "Calcular"
                    Try
                        ActualizarAP()
                        tIvaCXP.EditValue = Val(tSaldoaPagar.EditValue)

                        SubTotal = gvRegistros.Columns("Sub Total").SummaryItem.SummaryValue
                        IVA = gvRegistros.Columns("IVA").SummaryItem.SummaryValue
                        Total = gvRegistros.Columns("Total Factura").SummaryItem.SummaryValue
                        'Calcular Ingresos Excentos
                        tIngresosExento.EditValue = Math.Round((SubTotal - (IVA / 0.15)), 2)
                        tIngresosGravados.EditValue = Math.Round((SubTotal - Val(tIngresosExento.EditValue)), 2)
                        tDebidoFiscal.EditValue = Math.Round((Val(tIngresosGravados.EditValue) * 0.15), 2)
                        'Calcular Alcaldía
                        tAlcaldia.EditValue = Val(tIngresosGravados.EditValue) + Val(tIngresosExento.EditValue)
                        'Calcular Anticipos - Ingresos'
                        tIngresos.EditValue = Val(tIngresosGravados.EditValue) + Val(tIngresosExento.EditValue)
                        'Calcular Anticipo 1%'
                        tUnPorCientoAnticipos.EditValue = Val(tIngresos.EditValue) * 0.01
                        'Calculo IVA Detalle Cuenta por pagar'
                        'tIvaCXP.EditValue = Val(tDebidoFiscal.EditValue) - Val(tCreditoFiscal.EditValue) - Val(tSalvoafavormesantIVA.EditValue)
                        'Calculo Alcaldia Local'
                        tAlcaldiaLocal.EditValue = Val(tSubtotalAlcaldia.EditValue)
                        'Retencion POS'
                        tRetencionPOS.EditValue = Val(tPOS.EditValue)
                        'IVA Cuenta por Pagar'
                        ' tIvaCXP.EditValue = Val(tSaldoaPagar.EditValue)
                        'Calcular Suma Retenciones Clientee'
                        tSumaRetencionClientes.Text = Val(tRetencionClientes.EditValue) + Val(tPOS.EditValue)
                        'Total Suma Cuenta por pagar'
                        tSumaCXP.EditValue = Val(tAnticiposCXP.EditValue) + Val(tRetencionesCXP.EditValue) + Val(tIvaCXP.EditValue) + Val(tAlcaldiaLocal.EditValue)
                        'Total DGI Detalle de Cuenta por Pagar'
                        tTotalDGI.EditValue = Val(tAnticiposCXP.EditValue) + Val(tRetencionesCXP.EditValue) + Val(tIvaCXP.EditValue)
                        'Total saldo a pagar anticipos'
                        tSaldoaPagarAnticipo.EditValue = Val(tUnPorCientoAnticipos.EditValue) - Val(tRetencionPOS.EditValue) - Val(tRetencionAnticipada.EditValue)
                        'Total Anticipo Detalle cuenta por pagar
                        tAnticiposCXP.EditValue = Val(tSaldoaPagarAnticipo.EditValue)

                        dt = objnFG.Consultas(String.Format("Select	COALESCE(SUM(cad.DebeCOR),0)
                                                            FROM cAsientoMaestro AS cam
                                                            INNER JOIN cAsientoDetalle AS cad ON 
	                                                            cam.id_empresa = cad.id_empresa AND 
	                                                            cam.IdAsiento = cad.IdAsiento
                                                            WHERE cad.[Fecha Emision] >= '{0}' 
                                                            And cad.[Fecha Emision] <= '{1}' 
                                                            And cam.id_empresa = {2}
                                                            AND cad.DebeCOR <> 0.00 
                                                            AND cad.Cuenta IN (
	                                                            SELECT	fr.[Cuenta Contable]
	                                                            FROM faRetenciones AS fr
	                                                            WHERE fr.id_empresa = {2} AND 
	                                                            fr.Efectuadas = 1	
                                                            )", Format(deFI.EditValue, "yyyy/MM/dd"),
                                                               Format(deFF.EditValue, "yyyy/MM/dd"),
                                                               IdEmpresa), "ED")

                        tRetencionClientes.EditValue = dt.Tables(0).Rows(0).Item(0)

                        dt = Nothing
                        dt = objnFG.Consultas(String.Format("Select	COALESCE(SUM(cad.HaberCOR),0)
                                                            FROM cAsientoMaestro AS cam
                                                            INNER JOIN cAsientoDetalle AS cad ON 
	                                                            cam.id_empresa = cad.id_empresa AND 
	                                                            cam.IdAsiento = cad.IdAsiento
                                                            WHERE cad.[Fecha Emision] >= '{0}' 
                                                            And cad.[Fecha Emision] <= '{1}' 
                                                            And cam.id_empresa = {2}
                                                            AND cad.HaberCOR <> 0.00 
                                                            AND cad.Cuenta IN (
	                                                            SELECT	fr.[Cuenta Contable]
	                                                            FROM faRetenciones AS fr
	                                                            WHERE fr.id_empresa = {2} AND 
	                                                            fr.Efectuadas = 0	
                                                            )", Format(deFI.EditValue, "yyyy/MM/dd"),
                                                               Format(deFF.EditValue, "yyyy/MM/dd"),
                                                               IdEmpresa), "ED")

                        tRetencionesCXP.EditValue = dt.Tables(0).Rows(0).Item(0)

                        dt = Nothing
                        dt = objnFG.Consultas(String.Format("Select	COALESCE(SUM(cad.DebeCOR),0)
                                                            FROM cAsientoMaestro AS cam
                                                            INNER JOIN cAsientoDetalle AS cad ON 
	                                                            cam.id_empresa = cad.id_empresa AND 
	                                                            cam.IdAsiento = cad.IdAsiento
                                                            WHERE cad.[Fecha Emision] >= '{0}' 
                                                            And cad.[Fecha Emision] <= '{1}' 
                                                            And cam.id_empresa = {2}
                                                            AND cad.DebeCOR <> 0.00 
                                                            AND cad.Cuenta IN (
	                                                            SELECT	mc.Cuenta
	                                                            FROM mseConfiguracion AS mc
	                                                            WHERE mc.id_empresa = {2} AND 
	                                                            mc.Id = 15
                                                            )", Format(deFI.EditValue, "yyyy/MM/dd"),
                                                               Format(deFF.EditValue, "yyyy/MM/dd"),
                                                               IdEmpresa), "ED")

                        tPOS.EditValue = dt.Tables(0).Rows(0).Item(0)

                        If SubTotal <= 25000 Then
                            tBasura.EditValue = 75.0
                        ElseIf SubTotal > 25000 And SubTotal <= 150000 Then
                            tBasura.EditValue = 250.0
                        ElseIf SubTotal > 150000 And SubTotal <= 300000 Then
                            tBasura.EditValue = 500.0
                        Else
                            tBasura.EditValue = 750.0
                        End If

                        dt = Nothing
                        dt = objnFG.Consultas(String.Format("Select	COALESCE(SUM([IVA Trasladado]),0)
                                                             FROM rfCreditoFiscal
                                                             WHERE id_empresa = {0} 
                                                             And Año = {1} 
                                                             And Mes = {2};",
                                                            IdEmpresa, Year(deFI.EditValue), Month(deFF.EditValue)), "ED")

                        tCreditoFiscal.EditValue = dt.Tables(0).Rows(0).Item(0)

                        dt = Nothing
                        dt = objnFG.Consultas(String.Format("   IF NOT EXISTS (
	                                                                SELECT Año
	                                                                FROM [rfDetalleRubrosDeclaracion]
	                                                                WHERE id_empresa = {0}	
                                                                )
                                                                BEGIN 
	                                                                SELECT 'SIN REGISTROS', -2, -2
                                                                END
                                                                ELSE
                                                                BEGIN
	                                                                IF NOT EXISTS (
		                                                                SELECT Año
		                                                                FROM [rfDetalleRubrosDeclaracion]
		                                                                WHERE id_empresa = {0} AND Año = {1} AND Mes = {2}		
	                                                                )
	                                                                BEGIN
		                                                                SELECT 'SIN PERIODO', -1, -1
	                                                                END
	                                                                ELSE
	                                                                BEGIN
		                                                                SELECT  'CON DATOS' , 
                                                                                (COALESCE([Debito Fiscal],0) - COALESCE([Credito Fiscal],0) - COALESCE([Saldo Favor Mes Anterior],0)),
                                                                                (COALESCE([Anticipos Uno Porciento],0) - COALESCE([Anticipos Saldo Mes Anterior],0) - COALESCE([Retencion POS],0) - COALESCE([Retencion Anticipada],0))
		                                                                FROM [rfDetalleRubrosDeclaracion]
		                                                                WHERE id_empresa = {0} AND Año = {1} AND Mes = {2}	
	                                                                END
                                                                END
                                                             ",
                                                            IdEmpresa,
                                                            IIf(Month(deFF.EditValue) = 1, (Year(deFI.EditValue) - 1), Year(deFI.EditValue)),
                                                            IIf(Month(deFF.EditValue) = 1, 12, (Month(deFF.EditValue) - 1))), "ED")

                        If dt.Tables(0).Rows(0).Item(0) = "SIN REGISTROS" Or dt.Tables(0).Rows(0).Item(0) = "SIN PERIODO" Then
                            tSalvoafavormesantIVA.EditValue = 0.0000
                            tSalvoafavormesanterior.EditValue = 0.000
                            If Month(deFI.EditValue) = 1 Then
                                tSalvoafavormesanterior.Properties.ReadOnly = True
                                tSalvoafavormesanterior.Enabled = False
                            Else
                                tSalvoafavormesanterior.Properties.ReadOnly = False
                                tSalvoafavormesanterior.Enabled = True
                            End If
                        Else
                            tSalvoafavormesantIVA.EditValue = dt.Tables(0).Rows(0).Item(1)
                            If Month(deFI.EditValue) = 1 Then
                                tSalvoafavormesanterior.Properties.ReadOnly = True
                                tSalvoafavormesanterior.Enabled = False
                                tSalvoafavormesanterior.EditValue = 0.00
                            Else
                                tSalvoafavormesanterior.Properties.ReadOnly = True
                                tSalvoafavormesanterior.Enabled = False
                                tSalvoafavormesanterior.EditValue = Math.Abs(dt.Tables(0).Rows(0).Item(2))
                            End If

                        End If

                        'Etiqueta del Saldo a Pagar o Saldo a Favor
                        If (Val(tDebidoFiscal.EditValue) - (tCreditoFiscal.EditValue) - (tSalvoafavormesanterior.EditValue)) > 0 Then
                            LayoutControlItem45.Text = "Saldo a Pagar:"
                        Else
                            LayoutControlItem45.Text = "Saldo a Favor:"
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Try
                        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                        Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                        Dim Informe As New xrDetalleFacturacion() With {.DataSource = Nothing}

                        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"), Format(Month(deFI.EditValue), "00"), Format(Year(deFI.EditValue), "0000"))

                        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"), Format(Month(deFF.EditValue), "00"), Format(Year(deFF.EditValue), "0000"))

                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fReporteFDetalleFacturacion({0},'{1}','{2}')", IdEmpresa, Fi, Ff), "Detalle de Facturacion")

                        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Fi, Ff)


                        If tAlcaldia.Text = 0.00 Then
                            Informe.xralcaldia.Text = 0.00
                        Else
                            Informe.xralcaldia.Text = String.Format(tAlcaldia.Text)
                        End If

                        If tOtrosIngresos.Text = 0.00 Then
                            Informe.xrotrosingresos.Text = 0.00
                        Else
                            Informe.xrotrosingresos.Text = String.Format(tOtrosIngresos.Text)
                        End If

                        If tUnporCiento.Text = 0.00 Then
                            Informe.xrunporciertoalc.Text = 0.00
                        Else
                            Informe.xrunporciertoalc.Text = String.Format(tUnporCiento.Text)
                        End If

                        If tBasura.Text = 0.00 Then
                            Informe.xrserviciobasura.Text = 0.00
                        Else
                            Informe.xrserviciobasura.Text = String.Format(tBasura.Text)
                        End If

                        If tTotalImpuesto.Text = 0.00 Then
                            Informe.xrtotalimpuestoalc.Text = 0.00
                        Else
                            Informe.xrtotalimpuestoalc.Text = String.Format(tTotalImpuesto.Text)
                        End If

                        If tRetencionMunicipales.Text = 0.00 Then
                            Informe.xrretencionmunic.Text = 0.00
                        Else
                            Informe.xrretencionmunic.Text = String.Format(tRetencionMunicipales.Text)
                        End If

                        If tSubtotalAlcaldia.Text = 0.00 Then
                            Informe.xrsubtotalalc.Text = 0.00
                        Else
                            Informe.xrsubtotalalc.Text = String.Format(tSubtotalAlcaldia.Text)
                        End If

                        If tIngresosGravados.Text = 0.00 Then
                            Informe.xringresosgravados.Text = 0.00
                        Else
                            Informe.xringresosgravados.Text = String.Format(tIngresosGravados.Text)
                        End If

                        If tIngresosGravados.Text = 0.00 Then
                            Informe.xringresosgravados.Text = 0.00
                        Else
                            Informe.xringresosgravados.Text = String.Format(tIngresosGravados.Text)
                        End If

                        If tIngresosExento.Text = 0.00 Then
                            Informe.xringresoexentos.Text = 0.00
                        Else
                            Informe.xringresoexentos.Text = String.Format(tIngresosExento.Text)
                        End If

                        If tDebidoFiscal.Text = 0.00 Then
                            Informe.xrdebitofiscal.Text = 0.00
                        Else
                            Informe.xrdebitofiscal.Text = String.Format(tDebidoFiscal.Text)
                        End If

                        If tCreditoFiscal.Text = 0.00 Then
                            Informe.xrcreditofiscal.Text = 0.00
                        Else
                            Informe.xrcreditofiscal.Text = String.Format(tCreditoFiscal.Text)
                        End If

                        If tSalvoafavormesantIVA.Text = 0.00 Then
                            Informe.xrsaldoafavorm.Text = 0.00
                        Else
                            Informe.xrsaldoafavorm.Text = String.Format(tSalvoafavormesantIVA.Text)
                        End If

                        If tSaldoaPagar.Text = 0.00 Then
                            Informe.xrsaldoapagarIVA.Text = 0.00
                        Else
                            Informe.xrsaldoapagarIVA.Text = String.Format(tSaldoaPagar.Text)
                        End If

                        If tIngresos.Text = 0.00 Then
                            Informe.xringresoAnticipo.Text = 0.00
                        Else
                            Informe.xringresoAnticipo.Text = String.Format(tIngresos.Text)
                        End If

                        If tUnPorCientoAnticipos.Text = 0.00 Then
                            Informe.xrunporcientoant.Text = 0.00
                        Else
                            Informe.xrunporcientoant.Text = String.Format(tUnPorCientoAnticipos.Text)
                        End If

                        If tSalvoafavormesanterior.Text = 0.00 Then
                            Informe.xrsaldoafavormesant.Text = 0.00
                        Else
                            Informe.xrsaldoafavormesant.Text = String.Format(tSalvoafavormesanterior.Text)
                        End If

                        If tRetencionPOS.Text = 0.00 Then
                            Informe.xrretencionPOS.Text = 0.00
                        Else
                            Informe.xrretencionPOS.Text = String.Format(tRetencionPOS.Text)
                        End If

                        If tRetencionAnticipada.Text = 0.00 Then
                            Informe.xrretencionanticipada.Text = 0.00
                        Else
                            Informe.xrretencionanticipada.Text = String.Format(tRetencionAnticipada.Text)
                        End If

                        If tSaldoaPagarAnticipo.Text = 0.00 Then
                            Informe.xrsaldoapagarantc.Text = 0.00
                        Else
                            Informe.xrsaldoapagarantc.Text = String.Format(tSaldoaPagarAnticipo.Text)
                        End If

                        If tRetencionClientes.Text = 0.00 Then
                            Informe.xrretencionc.Text = 0.00
                        Else
                            Informe.xrretencionc.Text = String.Format(tRetencionClientes.Text)
                        End If

                        If tPOS.Text = 0.00 Then
                            Informe.xrposbac.Text = 0.00
                        Else
                            Informe.xrposbac.Text = String.Format(tPOS.Text)
                        End If

                        If tSumaRetencionClientes.Text = 0.00 Then
                            Informe.xrsumaretencionesc.Text = 0.00
                        Else
                            Informe.xrsumaretencionesc.Text = String.Format(tSumaRetencionClientes.Text)
                        End If

                        If tAnticiposCXP.Text = 0.00 Then
                            Informe.xranticipocuentaap.Text = 0.00
                        Else
                            Informe.xranticipocuentaap.Text = String.Format(tAnticiposCXP.Text)
                        End If

                        If tRetencionesCXP.Text = 0.00 Then
                            Informe.xretencionescp.Text = 0.00
                        Else
                            Informe.xretencionescp.Text = String.Format(tRetencionesCXP.Text)
                        End If

                        If tIvaCXP.Text = 0.00 Then
                            Informe.xrivacp.Text = 0.00
                        Else
                            Informe.xrivacp.Text = String.Format(tIvaCXP.Text)
                        End If

                        If tAlcaldiaLocal.Text = 0.00 Then
                            Informe.xralcaldialocal.Text = 0.00
                        Else
                            Informe.xralcaldialocal.Text = String.Format(tAlcaldiaLocal.Text)
                        End If


                        If tSumaCXP.Text = 0.00 Then
                            Informe.xrsumacp.Text = 0.00
                        Else
                            Informe.xrsumacp.Text = String.Format(tSumaCXP.Text)
                        End If



                        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                            Informe.xrLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xrLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        If Informe.RowCount > 0 Then
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Informe.xrlEmpresa.Text = RazonSocial
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.ShowDialog()
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Declarado"
                    dt = objnFG.Consultas(String.Format("IF NOT EXISTS(
                                                            SELECT  Cuenta
                                                            FROM mseConfiguracion
                                                            WHERE id_empresa = {0} AND
                                                            (Cuenta = '' OR Cuenta IS NULL) AND
                                                            [Reportes Fiscales] = 1
                                                        )
                                                        BEGIN
                                                            SELECT 1
                                                        END
                                                        ELSE
                                                        BEGIN
                                                            SELECT 0
                                                        END;", IdEmpresa), "VALIDACION")

                    If dt.Tables(0).Rows(0).Item(0) = 0 Then
                        MsgBox("Existen cuentas contables vacías en la Configuración General de la empresa, vaya al módulo de Contabilidad y verifique para continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MsgBox("¿Esta seguro de registrar la Declaración?, recuerde que al hacer esto enllavaría la información relacionada", vbYesNo, "Elija su opción") = vbYes Then
                        GuardarDeclaracion()
                        Periodo = (Year(deFF.EditValue) * 100) + (Month(deFF.EditValue))

                        For i = 0 To gvRegistros.DataRowCount - 1
                            objnFG.EjecutarComando(String.Format("
                                DECLARE @Error      NVARCHAR(4000)

                                BEGIN TRAN
                                BEGIN TRY
                                    UPDATE faFacturas
                                    SET
                                        Declarado = 1,
                                        Periodo = {2}
                                    WHERE id_empresa = {0} And
                                    IdFactura = '{1}'
                                    
                                    COMMIT TRAN
                                END TRY
                                BEGIN CATCH
                                    SET @Error = ERROR_MESSAGE()
                                    RAISERROR(@Error,16,1)
                                    ROLLBACK TRAN
                                END CATCH
                            ", IdEmpresa,
                               gvRegistros.GetRowCellValue(i, "IdFactura"),
                               Periodo))
                        Next i
                    End If
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Advertencia")
                    CargarAP()
                    Limpiar()
                    CargarDeclaraciones()
                    ActualizarAP()
                Case "Liberar"
                    Periodo = (Year(deFF.EditValue) * 100) + (Month(deFF.EditValue))

                    If MesCerrado(gvDetalleDeclarado.GetFocusedRowCellValue("Año"), gvDetalleDeclarado.GetFocusedRowCellValue("Mes")) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MsgBox(String.Format("¿Esta seguro que desea Liberar la declaración del Período: {0} - {1}", gvDetalleDeclarado.GetFocusedRowCellValue("Año"), gvDetalleDeclarado.GetFocusedRowCellValue("Mes")), vbYesNo, "Elija su opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                            DECLARE @Error              NVARCHAR(4000),
                                    @IdEmpresa          INT = {0},
                                    @Año                INT = {1},
                                    @Mes                INT = {2},
                                    @AsientoIVA         VARCHAR(50),
                                    @AsientoIR          VARCHAR(50),
                                    @AsientoALC         VARCHAR(50);

                            BEGIN TRAN
                            BEGIN TRY
                                Select  @AsientoIVA = COALESCE([Asiento IVA Acreditable],''),
                                        @AsientoIR = COALESCE([Asiento Anticipo IR],''),
                                        @AsientoALC = COALESCE([Asiento Impuestos Municipales],'')
                                From rfDetalleRubrosDeclaracion
                                Where id_empresa = @IdEmpresa And
                                Año = @Año And
                                Mes = @Mes
                                
                                IF @AsientoIVA <> ''
                                BEGIN
                                    DELETE FROM cAsientoDetalle WHERE id_empresa = @IdEmpresa And IdAsiento = @AsientoIVA
                                    DELETE FROM cAsientoMaestro WHERE id_empresa = @IdEmpresa And IdAsiento = @AsientoIVA
                                END

                                IF @AsientoIR <> ''
                                BEGIN
                                    DELETE FROM cAsientoDetalle WHERE id_empresa = @IdEmpresa And IdAsiento = @AsientoIR
                                    DELETE FROM cAsientoMaestro WHERE id_empresa = @IdEmpresa And IdAsiento = @AsientoIR
                                END

                                IF @AsientoALC <> ''
                                BEGIN
                                    DELETE FROM cAsientoDetalle WHERE id_empresa = @IdEmpresa And IdAsiento = @AsientoALC
                                    DELETE FROM cAsientoMaestro WHERE id_empresa = @IdEmpresa And IdAsiento = @AsientoALC
                                END

                                DELETE FROM rfDetalleRubrosDeclaracion WHERE id_empresa = @IdEmpresa And
                                Año = @Año And
                                Mes = @Mes

                                UPDATE faFacturas
                                SET
                                    Declarado = 0,
                                    Periodo = 0
                                WHERE id_empresa = @IdEmpresa And
                                Declarado = 1 And
                                Periodo = {3}

                                COMMIT TRAN
                            END TRY
                            BEGIN CATCH 
                                SET @Error = ERROR_MESSAGE()
                                RAISERROR(@Error,16,1)
                                ROLLBACK TRAN
                            END CATCH
                        ", IdEmpresa,
                           gvDetalleDeclarado.GetFocusedRowCellValue("Año"),
                           gvDetalleDeclarado.GetFocusedRowCellValue("Mes"),
                           Periodo))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Advertencia")
                    End If
                    CargarDeclaraciones()
                    ActualizarAP()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub GuardarDeclaracion()
        Try
            Dim GeneraAIVA As Boolean
            Dim GeneraAIR As Boolean

            If (Val(tDebidoFiscal.EditValue) > (Val(tCreditoFiscal.EditValue) + Val(tSalvoafavormesantIVA.EditValue))) Then
                GeneraAIVA = True
            Else
                GeneraAIVA = False
            End If
            If (Val(tSaldoaPagarAnticipo.EditValue) > 0) Then
                GeneraAIR = True
            Else
                GeneraAIR = False
            End If

            objnFG.EjecutarComando(String.Format("
            DECLARE @Error              NVARCHAR(4000),
                    @AsientoIVA         VARCHAR(50),
                    @AsientoIR          VARCHAR(50),
                    @AsientoAlcaldia    VARCHAR(50),
                    @RetMunicipal       NUMERIC(18,4) = {5},
                    @Descripcion		NVARCHAR(300),
                    @Cuenta				VARCHAR(50),
                    @ValorDolares		NUMERIC(18,4),
                    @TC                 NUMERIC(18,4),
                    @GenerarAsientoIVA  BIT = {33},
                    @GenerarAsientoIR   BIT = {34};

            SET DATEFORMAT DMY;
            BEGIN TRAN
            BEGIN TRY
                SELECT @TC = ctc.ValorOficial 
		        FROM cTasaCambio AS ctc 
		        WHERE ctc.Fecha = '{1}';

                SET @Descripcion = CONCAT('APLICACIÓN IVA ACREDITABLE VS IVA RETENIDO POR PAGAR PERIODO: ',DATENAME(MONTH,'{1}'),' ',CONVERT(VARCHAR,YEAR('{1}')))
				SELECT @Cuenta = (
		                SELECT	mc.Cuenta
		                FROM mseConfiguracion AS mc
		                WHERE mc.id_empresa = {0} AND 
		                mc.Id = 1	
				)
				SET @ValorDolares = ({2} / @TC)

                ---ASIENTO IVA
                IF @GenerarAsientoIVA = 1
                BEGIN
                    EXECUTE spAsientos
	                    {0},					
	                    @AsientoIVA OUTPUT,		
	                    '{1}',					
	                    @Descripcion,
	                    2,
	                    1,
	                    @TC,
	                    0,
	                    @Cuenta,
	                    '',
	                    '',
	                    '',
	                    NULL, 
	                    0,
	                    NULL,
	                    {2},
	                    @ValorDolares,
	                    0.00,
	                    0.00,
	                    '{3}',					
	                    NULL,
	                    1,
	                    0,
                        0;
                
                    SET @Descripcion = CONCAT('APLICACIÓN IVA ACREDITABLE VS IVA RETENIDO POR PAGAR PERIODO: ',DATENAME(MONTH,'{1}'),' ',CONVERT(VARCHAR,YEAR('{1}')))
				    SELECT @Cuenta = (
		                    SELECT	mc.Cuenta
		                    FROM mseConfiguracion AS mc
		                    WHERE mc.id_empresa = {0} AND 
		                    mc.Id = 2		
				    )
				    SET @ValorDolares = ({2} / @TC)

                    EXECUTE spAsientos
	                    {0},					
	                    @AsientoIVA,		    
	                    '{1}',					
	                    @Descripcion,
	                    2,
	                    1,
	                    @TC,
	                    0,
	                    @Cuenta,
	                    '',
	                    '',
	                    '',
	                    NULL, 
	                    0,
	                    NULL,
	                    0.00,
	                    0.00,
	                    {2},
	                    @ValorDolares,
	                    '{3}',					
	                    NULL,
	                    1,
	                    0,
                        0;
                END
                -------------------------------------------------

                ---ASIENTO ANTICIPO IR
                IF @GenerarAsientoIR = 1
                BEGIN
                    SET @Descripcion = CONCAT('PROVISION DE ANTICIPO IR POR PAGAR PERIODO: ',DATENAME(MONTH,'{1}'),' ',CONVERT(VARCHAR,YEAR('{1}')))
				    SELECT @Cuenta = (
		                    SELECT	mc.Cuenta
		                    FROM mseConfiguracion AS mc
		                    WHERE mc.id_empresa = {0} AND 
		                    mc.Id = 16		
				    )
				    SET @ValorDolares = ({4} / @TC)

                    EXECUTE spAsientos
	                    {0},					
	                    @AsientoIR OUTPUT,		
	                    '{1}',					
	                    @Descripcion,
	                    2,
	                    1,
	                    @TC,
	                    0,
	                    @Cuenta,
	                    '',
	                    '',
	                    '',
	                    NULL, 
	                    0,
	                    NULL,
	                    {4},                    
	                    @ValorDolares,
	                    0.00,
	                    0.00,
	                    '{3}',					
	                    NULL,
	                    1,
	                    0,
                        0;
                
                    SELECT @Cuenta = (
		                    SELECT	mc.Cuenta
		                    FROM mseConfiguracion AS mc
		                    WHERE mc.id_empresa = {0} AND 
		                    mc.Id = 17	
				    )

                    EXECUTE spAsientos
	                    {0},					
	                    @AsientoIR,		        
	                    '{1}',					
	                    @Descripcion,
	                    2,
	                    1,
	                    @TC,
	                    0,
	                    @Cuenta,
	                    '',
	                    '',
	                    '',
	                    NULL, 
	                    0,
	                    NULL,
	                    0.00,
	                    0.00,
	                    {4},
	                    @ValorDolares,
	                    '{3}',					
	                    NULL,
	                    1,
	                    0,
                        0;
                END
                -------------------------------------------------

                ---ASIENTO ALCALDIA
                SET @Descripcion = CONCAT('PROVISION DE IMPUESTOS MUNICIPALES POR PAGAR PERIODO: ',DATENAME(MONTH,'{1}'),' ',CONVERT(VARCHAR,YEAR('{1}')))
				SELECT @Cuenta = (
		                SELECT	mc.Cuenta
		                FROM mseConfiguracion AS mc
		                WHERE mc.id_empresa = {0} AND 
		                mc.Id = 20
	            )
				SET @ValorDolares = ({6} / @TC)
                
                EXECUTE spAsientos
	                {0},					    
	                @AsientoAlcaldia OUTPUT,	
	                '{1}',					   
	                @Descripcion,
	                2,
	                1,
	                @TC,
	                0,
	                @Cuenta,
	                '',
	                '',
	                '',
	                NULL, 
	                0,
	                NULL,
	                {6},                    
	                @ValorDolares,
	                0.00,
	                0.00,
	                '{3}',					
	                NULL,
	                1,
	                0,
                    0;
                
                IF @RetMunicipal > 0
                BEGIN
                    SELECT @Cuenta = (
		                    SELECT	mc.Cuenta
		                    FROM mseConfiguracion AS mc
		                    WHERE mc.id_empresa = {0} AND 
		                    mc.Id = 18	
	                )
				    SET @ValorDolares = ({7} / @TC)
                    
                    EXECUTE spAsientos
	                    {0},					
	                    @AsientoAlcaldia,       
	                    '{1}',					
	                    @Descripcion,
	                    2,
	                    1,
	                    @TC,
	                    0,
	                    @Cuenta,
	                    '',
	                    '',
	                    '',
	                    NULL, 
	                    0,
	                    NULL,
	                    0.00,
	                    0.00,
	                    {7},
	                    @ValorDolares,
	                    '{3}',					--Usuario
	                    NULL,
	                    1,
	                    0,
                        0;
                END
                SELECT @Cuenta = (
		                SELECT	mc.Cuenta
		                FROM mseConfiguracion AS mc
		                WHERE mc.id_empresa = {0} AND 
		                mc.Id = 19
	            )
				SET @ValorDolares = ({8} / @TC)

                EXECUTE spAsientos
	                {0},					--IdEmpresa
	                @AsientoAlcaldia,	    --AsientoIVA
	                '{1}',					--Fecha
	                @Descripcion,
	                2,
	                1,
	                @TC,
	                0,
	                @Cuenta,
	                '',
	                '',
	                '',
	                NULL, 
	                0,
	                NULL,
	                0.00,
	                0.00,
	                {8},
	                @ValorDolares,
	                '{3}',					--Usuario
	                NULL,
	                1,
	                0,
                    0;
                
                -------------------------------------------------

                INSERT INTO [dbo].[rfDetalleRubrosDeclaracion]
                (
                    [id_empresa]
                    ,[Año]
                    ,[Mes]
                    ,[Alcaldia]
                    ,[Otros Ingresos]
                    ,[Alcaldia Uno Porciento]
                    ,[Servicio Basura]
                    ,[Total Impuestos]
                    ,[Retenciones Municipales]
                    ,[Sub Total]
                    ,[Ingresos Gravados]
                    ,[Ingresos Excentos]
                    ,[Debito Fiscal]
                    ,[Credito Fiscal]
                    ,[Saldo Favor Mes Anterior]
                    ,[Saldo IVA]
                    ,[Ingresos Anticipos]
                    ,[Anticipos Uno Porciento]
                    ,[Anticipos Saldo Mes Anterior]
                    ,[Retencion POS]
                    ,[Retencion Anticipada]
                    ,[Saldo Anticipos]
                    ,[Retenciones Clientes]
                    ,[Retencion POS Clientes]
                    ,[Saldo Retenciones Clientes]
                    ,[CxP Anticipos]
                    ,[CxP Retenciones]
                    ,[CxP IVA]
                    ,[CxP Alcaldia Local]
                    ,[CxP Saldo]
                    ,[Total DGI]
                    ,[Declarado]
                    ,[CC IVA]
                    ,[CC IVA x PAGAR]
                    ,[Asiento IVA Acreditable]
                    ,[Asiento Anticipo IR]
                    ,[Asiento Impuestos Municipales]
                    ,[uc]
                    ,[um]
                    ,[fc]
                    ,[fm]
                )
                VALUES
                (
                    {0}
                    ,YEAR('{1}')
                    ,MONTH('{1}')
                    ,{9}
                    ,{10}
                    ,{11}
                    ,{12}
                    ,{6}
                    ,{5}
                    ,{8}
                    ,{13}
                    ,{14}
                    ,{15}
                    ,{16}
                    ,{17}
                    ,{18}
                    ,{19}
                    ,{20}
                    ,{21}
                    ,{22}
                    ,{23}
                    ,{4}
                    ,{24}
                    ,{25}
                    ,{26}
                    ,{27}
                    ,{28}
                    ,{29}
                    ,{30}
                    ,{31}
                    ,{32}
                    ,1
                    ,''
                    ,''
                    ,@AsientoIVA
                    ,@AsientoIR
                    ,@AsientoAlcaldia
                    ,'{3}'
                    ,NULL
                    ,GETDATE()
                    ,NULL
                )
                
                COMMIT TRAN
            END TRY
            BEGIN CATCH
                SET @Error = Error_Message()
                Raiserror(@Error,16,1)
                ROLLBACK TRAN
            END CATCH
        ", IdEmpresa,
           Format(deFF.EditValue, "yyyy/MM/dd"),
           IIf((Val(tDebidoFiscal.EditValue) > Val(tCreditoFiscal.EditValue)), Val(tCreditoFiscal.EditValue), Val(tDebidoFiscal.EditValue)),
           Usuario,
           Val(tSaldoaPagarAnticipo.EditValue),
           Val(tRetencionMunicipales.EditValue),
           Val(tTotalImpuesto.EditValue),
           Val(tRetencionMunicipales.EditValue),
           Val(tSubtotalAlcaldia.EditValue),
           Val(tAlcaldia.EditValue),
           Val(tOtrosIngresos.EditValue),
           Val(tUnporCiento.EditValue),
           Val(tBasura.EditValue),
           Val(tIngresosGravados.EditValue),
           Val(tIngresosExento.EditValue),
           Val(tDebidoFiscal.EditValue),
           Val(tCreditoFiscal.EditValue),
           Val(tSalvoafavormesantIVA.EditValue),
           Val(tSaldoaPagar.EditValue),
           Val(tIngresos.EditValue),
           Val(tUnPorCientoAnticipos.EditValue),
           Val(tSalvoafavormesanterior.EditValue),
           Val(tRetencionPOS.EditValue),
           Val(tRetencionAnticipada.EditValue),
           Val(tRetencionClientes.EditValue),
           Val(tPOS.EditValue),
           Val(tSumaRetencionClientes.EditValue),
           Val(tAnticiposCXP.EditValue),
           Val(tRetencionesCXP.EditValue),
           Val(tIvaCXP.EditValue),
           Val(tAlcaldiaLocal.EditValue),
           Val(tSumaCXP.EditValue),
           Val(tTotalDGI.EditValue),
           IIf(GeneraAIVA, 1, 0),
           IIf(GeneraAIR, 1, 0)))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfRFDetalleFacturacion_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarAP()
            Limpiar()
            CargarDeclaraciones()
            ActualizarAP()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#Region "Calculos"
    '/////////////////////////// Alcaldia /////////////////////////////////////////////////'
    Private Sub tAlcaldia_EditValueChanged(sender As Object, e As EventArgs) Handles tAlcaldia.EditValueChanged
        tUnporCiento.EditValue = Math.Round(((Val(tIngresosGravados.EditValue) + Val(tIngresosExento.EditValue) + Val(tOtrosIngresos.EditValue)) * 0.01), 2)
    End Sub

    '/////////////////////////// Otros Ingresos //////////////////////////////////////////'
    Private Sub tOtrosIngresos_EditValueChanged(sender As Object, e As EventArgs) Handles tOtrosIngresos.EditValueChanged
        tUnporCiento.EditValue = Math.Round(((Val(tIngresosGravados.EditValue) + Val(tIngresosExento.EditValue) + Val(tOtrosIngresos.EditValue)) * 0.01), 2)
    End Sub

    '/////////////////////////// 1% Alcaldia //////////////////////////////////////////'
    Private Sub tUnporCiento_EditValueChanged(sender As Object, e As EventArgs) Handles tUnporCiento.EditValueChanged
        tTotalImpuesto.EditValue = Val(tUnporCiento.EditValue) + Val(tBasura.EditValue)
    End Sub

    '/////////////////////////// Basura Alcaldia //////////////////////////////////////////'
    Private Sub tBasura_EditValueChanged(sender As Object, e As EventArgs) Handles tBasura.EditValueChanged
        tTotalImpuesto.EditValue = Val(tUnporCiento.EditValue) + Val(tBasura.EditValue)
    End Sub

    '/////////////////////////// Total Impuesto Alcaldia///////////////////////////////////'
    Private Sub tTotalImpuesto_EditValueChanged(sender As Object, e As EventArgs) Handles tTotalImpuesto.EditValueChanged
        tSubtotalAlcaldia.EditValue = Val(tRetencionMunicipales.EditValue) + Val(tTotalImpuesto.EditValue)
    End Sub

    '/////////////////////////// Retencion Municipales///////////////////////////////////'
    Private Sub tRetencionMunicipales_EditValueChanged(sender As Object, e As EventArgs) Handles tRetencionMunicipales.EditValueChanged
        tSubtotalAlcaldia.EditValue = Val(tTotalImpuesto.EditValue) - Val(tRetencionMunicipales.EditValue)
    End Sub

    '//////////////////////////// Debito Fiscal//////////////////////////////////////////////'
    Private Sub tDebidoFiscal_EditValueChanged(sender As Object, e As EventArgs) Handles tDebidoFiscal.EditValueChanged
        If Val(tDebidoFiscal.EditValue) > 0 Then
            tSaldoaPagar.EditValue = Val(tDebidoFiscal.EditValue) - Val(tCreditoFiscal.EditValue) - Val(tSalvoafavormesantIVA.EditValue)
        End If
    End Sub

    '//////////////////////////// Credito Fiscal//////////////////////////////////////////////'
    Private Sub tCreditoFiscal_EditValueChanged(sender As Object, e As EventArgs) Handles tCreditoFiscal.EditValueChanged
        tSaldoaPagar.EditValue = Val(tDebidoFiscal.EditValue) - Val(tCreditoFiscal.EditValue) - Val(tSalvoafavormesantIVA.EditValue)
        tIvaCXP.EditValue = tSaldoaPagar.EditValue
    End Sub

    '//////////////////////////// Saldo a Favor Mes IVA//////////////////////////////////////////////'
    Private Sub tSalvoafavormesant_EditValueChanged(sender As Object, e As EventArgs) Handles tSalvoafavormesantIVA.EditValueChanged
        tSaldoaPagar.EditValue = Val(tDebidoFiscal.EditValue) - Val(tCreditoFiscal.EditValue) - Val(tSalvoafavormesantIVA.EditValue)
        If tSaldoaPagar.EditValue < 0 Then
            LayoutControlItem45.Text = "Saldo a Favor:"
            tSaldoaPagar.EditValue = Math.Abs(tSaldoaPagar.EditValue)
        Else
            LayoutControlItem45.Text = "Saldo a Pagar:"
        End If
    End Sub

    Private Sub tPOS_EditValueChanged(sender As Object, e As EventArgs) Handles tPOS.EditValueChanged
        tRetencionPOS.EditValue = Val(tPOS.EditValue)
        tSumaRetencionClientes.EditValue = Val(tRetencionClientes.EditValue) + Val(tPOS.EditValue)
    End Sub

    Private Sub tRetencionesCXP_EditValueChanged(sender As Object, e As EventArgs) Handles tRetencionesCXP.EditValueChanged
        tTotalDGI.EditValue = Val(tAnticiposCXP.EditValue) + Val(tRetencionesCXP.EditValue) + Val(tIvaCXP.EditValue)
    End Sub

    Private Sub tRetencionClientes_EditValueChanged(sender As Object, e As EventArgs) Handles tRetencionClientes.EditValueChanged
        tSumaRetencionClientes.EditValue = Val(tRetencionClientes.EditValue) + Val(tPOS.EditValue)
    End Sub

    Private Sub tRetencionAnticipada_EditValueChanged(sender As Object, e As EventArgs) Handles tRetencionAnticipada.EditValueChanged
        tSaldoaPagarAnticipo.EditValue = (Val(tSalvoafavormesanterior.EditValue) + Val(tRetencionPOS.EditValue) + Val(tRetencionAnticipada.EditValue)) - Val(tUnPorCientoAnticipos.EditValue)
    End Sub

    Private Sub tIvaCXP_EditValueChanged(sender As Object, e As EventArgs) Handles tIvaCXP.EditValueChanged
        tIvaCXP.EditValue = Val(tSaldoaPagar.EditValue)

    End Sub

    Private Sub tSalvoafavormesanterior_EditValueChanged(sender As Object, e As EventArgs) Handles tSalvoafavormesanterior.EditValueChanged
        tSaldoaPagarAnticipo.EditValue = (Val(tSalvoafavormesanterior.EditValue) + Val(tRetencionPOS.EditValue) + Val(tRetencionAnticipada.EditValue)) - Val(tUnPorCientoAnticipos.EditValue)
    End Sub

    Private Sub tRetencionMunicipales_Validating(sender As Object, e As CancelEventArgs) Handles tRetencionMunicipales.Validating
        If Val(tRetencionMunicipales.EditValue) > Val(tUnporCiento.EditValue) Then
            tRetencionMunicipales.EditValue = 0
            MsgBox("El monto por retenciones municipales no puede ser mayor que el campo del 1% calculado, por favor verifique", vbOKOnly, "Advertencia")
            e.Cancel = True
        Else
            e.Cancel = False
        End If
    End Sub

#End Region
End Class
