Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio

Public Class xffaGenerarFactura
    Dim objnFG As New nFuncionesGenerales
    Dim objeFac As New efaFacturas
    Dim objeFacD As New efaFacturasDetalle
    Dim objnFac As New nfaFacturas

    Dim Fi As String
    Dim Ff As String

    Private Sub xffaAprobarCotizacion_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ModuloAccesado = 6
        CargarDetalle()
    End Sub

    Private Sub CargarDetalle()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("
            UPDATE fcd
            SET
                fcd.[Precio Unitario] = IIF(cce.[Precio Dolarizado] = 0,
		            cce.[Precio Venta],
		            (
			            cce.[Precio Venta] * fc.[Tipo Cambio]
		            )
                ),
                [Precio Unitario USD] = IIF(cce.[Precio Dolarizado] = 0,
    	            (
    		            cce.[Precio Venta] / fc.[Tipo Cambio]	
    	            ),
    	            cce.[Precio Venta]
                )
            FROM faCotizacionDetalle AS fcd
            INNER JOIN faCotizacion AS fc ON 
	            fc.id_empresa = fcd.id_empresa AND 
	            fc.IdCotizacion = fcd.IdCotizacion
            INNER JOIN ciCatalogoEP AS cce ON 
	            cce.id_empresa = fcd.id_empresa AND 
	            cce.IdEquipoProducto = fcd.IdEquipoProducto
            WHERE fcd.id_empresa = {0} AND fcd.IdCotizacion = '{1}';

            SELECT	fcd.IdCotizacion, 
		            fcd.IdEquipoProducto, 
                    (
                        Select  Coalesce(IdCentroCosto,0)
                        From ciCatalogoEP
                        Where id_empresa = fc.id_empresa And
                        Nivel = 1 And IdEquipoProducto = Left(fcd.IdEquipoProducto,2)
                    ) As IdCentroCosto,
		            fcd.Indice, 
		            fcd.[Nombre Producto],
      	            fcd.[Unidad Medida], 
      	            fcd.Cantidad, 
      	            fcd.[Descuento %],
      	            fcd.[Precio Unitario], 
      	            fcd.[Descuento Valor], 
      	            fcd.[Excento IVA], 
      	            fcd.IVA,
      	            fcd.[Total Cotizacion], 
      	            fcd.[Precio Unitario USD],
      	            fcd.[Descuento Valor USD], 
      	            fcd.[IVA USD], 
      	            fcd.[Total Cotizacion USD],
      	            COALESCE((
      		            SELECT	unidadesSaldoFinal 
      		            FROM dbo.fExistenciaInventarioxRangoFechaMovimientos(fc.id_empresa,fcd.IdEquipoProducto,fc.[Fecha Aprobacion],fc.[Fecha Aprobacion],fc.IdBodega,'','')
      	            ),0) AS Existencia,
                    cce.Servicio
            FROM faCotizacion AS fc
            INNER JOIN faCotizacionDetalle AS fcd ON 
	            fcd.id_empresa = fc.id_empresa AND 
	            fcd.IdCotizacion = fc.IdCotizacion
            INNER JOIN ciCatalogoEP AS cce ON
                cce.id_empresa = fcd.id_empresa AND
                cce.IdEquipoProducto = fcd.IdEquipoProducto
            WHERE fcd.id_empresa = {0} And fc.IdCotizacion = '{1}';", IdEmpresa, teIdC.EditValue), "DatosCot")

        gcRegistros.DataSource = Nothing
        gvRegistros.Columns.Clear()

        If ds.Tables(0).Rows.Count > 0 Then
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsView.ColumnAutoWidth = False
            gvRegistros.BestFitColumns()
        Else
            MsgBox("No hay detalles para esta cotización, por favor verifique", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub SbSalir_Click(ByVal sender As Object, ByVal e As EventArgs)
        Close()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Select Case tag
                Case "Generar Factura"
                    Dim ds As New DataSet
                    Dim dt As New DataSet

                    Dim dTotalCotizacion As Double = 0
                    Dim dAntiguedadSaldos As Double = 0

                    If MesCerrado(Year(deFA.EditValue), Month(deFA.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MsgBox("Al generar la factura la cotización queda enllavada y solo se generará de acuerdo a la existencia disponible, ¿está seguro de continuar?", vbYesNo, "Por favor elija") = vbNo Then
                        Exit Sub
                    End If

                    If (teNoFactura.EditValue = "" Or teNoFactura.EditValue = vbNullString) And teNoFactura.Properties.ReadOnly = False Then
                        MsgBox("Por favor digite un número de factura para continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf teDescripcion.EditValue = String.Empty Or teDescripcion.EditValue = "" Then
                        MsgBox("La descripción de la factura no puede ser vacía, por favor digite la información para continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    ds = objnFG.Consultas(String.Format("
                        Select  Coalesce(flc.IdLimiteCredito,0),
                                Coalesce(flc.[Monto Limite C$],0)
                        From faClientes As fc
                        Left Outer Join faLimitedeCredito As flc On
                            flc.id_empresa = fc.id_empresa And
                            flc.IdLimiteCredito = fc.IdLimiteCredito
                        Where fc.id_empresa = {0} And
                        fc.IdCliente = {1};
                    ", IdEmpresa, teIdCliente.EditValue), "Valida")

                    If ds.Tables(0).Rows(0).Item(0) > 0 Then
                        dt = objnFG.Consultas(String.Format("
                            SELECT	COALESCE(fascm.Saldo,0)
                            FROM dbo.fAntiguedadSaldosClientesMN({0},'{1}') AS fascm
                            WHERE fascm.IdCliente = {2}
                        ", IdEmpresa,
                           Format(deFA.EditValue, "yyyy/MM/dd"),
                           Val(teIdCliente.EditValue)), "Valida")

                        If dt.Tables(0).Rows.Count > 0 Then
                            dAntiguedadSaldos = dt.Tables(0).Rows(0).Item(0)
                        Else
                            dAntiguedadSaldos = 0
                        End If

                        For i = 0 To gvRegistros.DataRowCount - 1
                            If gvRegistros.GetRowCellValue(i, "Existencia") >= gvRegistros.GetRowCellValue(i, "Cantidad") Then
                                dTotalCotizacion = dTotalCotizacion + gvRegistros.GetRowCellValue(i, "Total Cotizacion")
                            End If
                        Next

                        If (dAntiguedadSaldos + dTotalCotizacion) > ds.Tables(0).Rows(0).Item(1) Then
                            MsgBox("No se puede generar factura para este cliente ya que el límite de crédito fue superado, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If

                    Dim sFecha As String = String.Format("{0}/{1}/{2} {3}:{4}", Format(Year(deFA.EditValue), "0000"),
                                                 Format(Month(deFA.EditValue), "00"),
                                                 Format(Microsoft.VisualBasic.Day(deFA.EditValue), "00"),
                                                 Format(Microsoft.VisualBasic.Hour(deFA.EditValue), "00"),
                                                 Format(Microsoft.VisualBasic.Minute(deFA.EditValue), "00"))
                    Dim dv As New DataSet
                    Dim dc As New DataSet

                    dc = objnFG.Consultas(String.Format("
                                Select *
                                From faCotizacion
                                Where id_empresa = {0} And IdCotizacion = '{1}';
                            ", IdEmpresa, teIdC.EditValue), "Cot")

                    For i = 0 To gvRegistros.DataRowCount - 1
                        If (gvRegistros.GetRowCellValue(i, "Existencia") >= gvRegistros.GetRowCellValue(i, "Cantidad") And gvRegistros.GetRowCellValue(i, "Servicio") = False) Or (gvRegistros.GetRowCellValue(i, "Existencia") = 0 And gvRegistros.GetRowCellValue(i, "Servicio") = True) Then
                            dv = objnFG.Consultas(String.Format("   
                                                        Select COALESCE([Precio Dolarizado],0) 
                                                        From ciCatalogoEp 
                                                        Where id_empresa = {0} And 
                                                        IdEquipoProducto = '{1}'",
                                                        IdEmpresa,
                                                        gvRegistros.GetRowCellValue(i, "IdEquipoProducto")), "Precio")

                            objeFac.IdEmpresa = IdEmpresa
                            objeFac.IdFactura = IIf(teIdFactura.EditValue = "", "0", teIdFactura.EditValue)
                            objeFac.NoFactura = teNoFactura.EditValue
                            objeFac.IdVendedor = teIdVendedor.EditValue
                            objeFac.Descripcion = teDescripcion.EditValue
                            objeFac.Fecha = sFecha
                            objeFac.Credito = IIf(dc.Tables(0).Rows(0).Item("Validez") = 0, False, True)
                            objeFac.DiasCredito = dc.Tables(0).Rows(0).Item("Validez")
                            objeFac.IdCliente = teIdCliente.EditValue
                            objeFac.ClienteContado = teNombreCompleto.EditValue
                            objeFac.IdBodega = dc.Tables(0).Rows(0).Item("IdBodega")
                            objeFac.TipoFactura = IIf(dc.Tables(0).Rows(0).Item("Validez") = 0, "Contado", "Crédito")
                            objeFac.Moneda = teMoneda.EditValue
                            objeFac.TipoCambio = dc.Tables(0).Rows(0).Item("Tipo Cambio")
                            objeFac.Exportacion = dc.Tables(0).Rows(0).Item("Exportacion")
                            objeFac.Gravado = dc.Tables(0).Rows(0).Item("Gravado")
                            objeFac.Excento = dc.Tables(0).Rows(0).Item("Excento")
                            objeFac.Exonerado = dc.Tables(0).Rows(0).Item("Exonerado")

                            objeFacD.IdEquipoProducto = gvRegistros.GetRowCellValue(i, "IdEquipoProducto")
                            objeFacD.NombreProducto = gvRegistros.GetRowCellValue(i, "Nombre Producto")
                            objeFacD.Indice = 0 'gvRegistros.GetRowCellValue(i, "Indice")
                            objeFacD.Cantidad = gvRegistros.GetRowCellValue(i, "Cantidad")
                            objeFacD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")
                            objeFacD.UnidadMedida = gvRegistros.GetRowCellValue(i, "Unidad Medida")
                            If teMoneda.EditValue = "Cordobas" Then
                                objeFacD.PrecioUnitario = gvRegistros.GetRowCellValue(i, "Precio Unitario")
                            Else
                                objeFacD.PrecioUnitarioUSD = gvRegistros.GetRowCellValue(i, "Precio Unitario USD")
                            End If

                            objeFacD.DescuentoPorcentaje = gvRegistros.GetRowCellValue(i, "Descuento %")
                            objeFacD.Excento = gvRegistros.GetRowCellValue(i, "Excento IVA")
                            objeFacD.Regalia = False
                            objeFacD.Combo = False
                            objeFacD.ComboDinamico = False

                            objeFac.Aplicada = False
                            objeFac.Anulada = False
                            objeFac.AnuladaPor = ""
                            objeFac.Uc = Usuario

                            If teMoneda.EditValue = "Cordobas" Then
                                objnFac.spFacturas(objeFac, objeFacD)
                            Else
                                objnFac.spFacturasD(objeFac, objeFacD)
                            End If
                            teIdFactura.EditValue = objeFac.IdFactura
                            teNoFactura.Text = objeFac.NoFactura
                        Else
                            MsgBox(String.Format("El producto {0}, no tiene existencia y no será incluido en la factura", gvRegistros.GetRowCellValue(i, "IdEquipoProducto")), vbOKOnly, "Advertencia")
                        End If
                    Next
                    objnFG.EjecutarComando(String.Format("
                        Update faCotizacion
                        Set
                            IdFactura = '{1}'
                        Where id_empresa = {0} And IdCotizacion = '{2}';

                        Update faFacturas
                        Set
                            IdCotizacion = '{2}'
                        Where id_empresa = {0} And IdFactura = '{1}';",
                       IdEmpresa,
                       teIdFactura.EditValue,
                       teIdC.EditValue))
                    MsgBox("Operación Realizada con éxito", vbOKOnly, "Advertencia")
                    Close()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class