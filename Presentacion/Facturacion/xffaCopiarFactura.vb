Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio

Public Class xffaCopiarFactura
    Dim objnFG As New nFuncionesGenerales
    Dim objeFac As New efaFacturas
    Dim objeFacD As New efaFacturasDetalle
    Dim objnFac As New nfaFacturas

    Dim Fi As String
    Dim Ff As String

    Private Sub xffaCopiarFactura_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ModuloAccesado = 6
        'CargarDetalle()
        CargarAuxiliares()
    End Sub

    Public Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
            Select  Q1.IdCliente,
                    Q1.[RUC-Cedula],
                    Q1.[Razon Social],
                    COALESCE(Q1.[Dias Credito],0) AS [Dias Credito],
                    Q1.Celular,
                    Q1.[Cuenta Contable]
            From faClientes As Q1 
            Where Q1.id_empresa = {0} And (Q1.Activo = 1 Or Q1.Activo IS NULL);", IdEmpresa), "Clientes")

            glueClientes.Properties.DataSource = ds.Tables(0)
            glueClientes.Properties.ValueMember = "IdCliente"
            glueClientes.Properties.DisplayMember = "Razon Social"
            gluevClientes.OptionsView.ColumnAutoWidth = False
            gluevClientes.BestFitColumns()
            glueClientes.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select * From faVendedores Where id_empresa = {0}", IdEmpresa), "Vendedores")
            gluevVendedor.Columns.Clear()
            glueVendedor.Properties.DataSource = ds.Tables(0)
            glueVendedor.Properties.ValueMember = "IdVendedor"
            glueVendedor.Properties.DisplayMember = "Nombre Completo"
            gluevVendedor.OptionsView.ColumnAutoWidth = False
            gluevVendedor.BestFitColumns()
            glueVendedor.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("
            DECLARE @Moneda		VARCHAR(50) = 'Cordobas',
		            @TC			NUMERIC(18,4) = 0.0000;
            
            SELECT @TC = COALESCE([ValorOficial],0) FROM cTasaCambio Where Fecha= '{2}';
            
            SELECT
	            T.IdEquipoProducto, 
	            T.[Nombre Producto], 
	            T.Indice, 
	            T.Cantidad,
	            T.[Unidad Medida], 
	            T.[Precio Unitario],
	            T.[Excento IVA], 
	            T.[Descuento %], 
	            ((T.[Precio Unitario] * T.Cantidad) * T.[Descuento %]) AS [Descuento Valor],
	            (((T.[Precio Unitario] * T.Cantidad) - ((T.[Precio Unitario] * T.Cantidad) * T.[Descuento %])) * 0.15) AS IVA,
	            (
		            (T.Cantidad * T.[Precio Unitario]) -
		            ((T.[Precio Unitario] * T.Cantidad) * T.[Descuento %]) +
		            (((T.[Precio Unitario] * T.Cantidad) - ((T.[Precio Unitario] * T.Cantidad) * T.[Descuento %])) * 0.15)	
	            ) AS [Total Factura],
	            T.[Precio Unitario USD], 
	            (T.[Precio Unitario USD] * T.[Descuento %]) AS [Descuento Valor USD],
	            (((T.[Precio Unitario USD] * T.Cantidad) - ((T.[Precio Unitario USD] * T.Cantidad) * T.[Descuento %])) * 0.15) AS [IVA USD],
	            (
		            (T.Cantidad * T.[Precio Unitario USD]) -
		            ((T.[Precio Unitario USD] * T.Cantidad) * T.[Descuento %]) +
		            (((T.[Precio Unitario USD] * T.Cantidad) - ((T.[Precio Unitario USD] * T.Cantidad) * T.[Descuento %])) * 0.15)	
	            ) AS [Total Factura USD],
	            T.[Tipo Cambio], 
	            T.Moneda, 
	            T.Regalia, 
	            T.Combo,
	            T.ComboDinamico, 
	            T.uc, 
	            T.Exportacion, 
	            T.Gravado, 
	            T.Exonerado, 
	            T.IdCentroCosto,
	            T.Existencia,
                T.Servicio
            FROM
            (	
	            SELECT
		            ffd.IdEquipoProducto,
		            ffd.[Nombre Producto], 
		            ffd.Indice, ffd.Cantidad,
		            ffd.[Unidad Medida], 
		            IIF(@Moneda = 'Cordobas',IIF(cce.[Precio Dolarizado] = 1,(cce.[Precio Venta] * @TC),cce.[Precio Venta]),cce.[Precio Venta]) AS [Precio Unitario], 
		            ffd.[Descuento %],
		            ffd.[Excento IVA], 
		            IIF(@Moneda = 'Cordobas',IIF(cce.[Precio Dolarizado] = 1,cce.[Precio Venta],(cce.[Precio Venta] / @TC)),cce.[Precio Venta]) AS [Precio Unitario USD],
		            0 AS [Tipo Cambio],
		            ff.Moneda,
		            ffd.Regalia AS Regalia,
		            0 AS Combo,
		            0 AS ComboDinamico,
		            ffd.uc,
		            ff.Exportacion,
		            ff.Gravado,
		            ff.Exonerado,
		            ffd.IdCentroCosto,
		            COALESCE((
      		            SELECT	unidadesSaldoFinal 
      		            FROM dbo.fExistenciaInventarioxRangoFechaMovimientos(ffd.id_empresa,ffd.IdEquipoProducto,'{2}','{2}',ffd.IdBodega,'','')
		            ),0) AS Existencia,
                    cce.Servicio
	            FROM faFacturasDetalle AS ffd
	            INNER JOIN faFacturas AS ff ON 
		            ff.id_empresa = ffd.id_empresa AND 
		            ff.IdFactura = ffd.IdFactura
	            INNER JOIN ciCatalogoEP AS cce ON 
		            cce.id_empresa = ffd.id_empresa AND 
		            cce.IdEquipoProducto = ffd.IdEquipoProducto
	            WHERE ffd.id_empresa = {0} AND ffd.IdFactura = '{1}'
            ) AS T;",
            IdEmpresa,
            teIdF.EditValue,
            Format(deFA.EditValue, "yyyy/MM/dd")), "DatosCot")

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
                Case "Cargar Detalle"
                    If deFA.EditValue < deFf.EditValue Then
                        MsgBox("La fecha de la nueva factura no puede ser menor que la fecha original", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    CargarDetalle()
                Case "Generar Factura"
                    Dim ds As New DataSet
                    Dim dt As New DataSet

                    Dim dTotalCotizacion As Double = 0
                    Dim dAntiguedadSaldos As Double = 0

                    If gvRegistros.RowCount <= 0 Then
                        MsgBox("No se puede generar factura porque no hay detalle alguno cargado, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MesCerrado(Year(deFA.EditValue), Month(deFA.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MsgBox("Al copiar la factura solo se generarán productos de acuerdo a la existencia disponible, ¿está seguro de continuar?", vbYesNo, "Por favor elija") = vbNo Then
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
                    ", IdEmpresa, glueClientes.EditValue), "Valida")

                    If ds.Tables(0).Rows(0).Item(0) > 0 Then
                        dt = objnFG.Consultas(String.Format("
                            SELECT	COALESCE(fascm.Saldo,0)
                            FROM dbo.fAntiguedadSaldosClientesMN({0},'{1}') AS fascm
                            WHERE fascm.IdCliente = {2}
                        ", IdEmpresa,
                           Format(deFA.EditValue, "yyyy/MM/dd"),
                           Val(glueClientes.EditValue)), "Valida")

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
                    Dim tc As New DataSet

                    dc = objnFG.Consultas(String.Format("
                                Select *
                                From faFacturas
                                Where id_empresa = {0} And IdFactura = '{1}';

                                Select  Coalesce([ValorOficial],0)
                                From cTasaCambio
                                Where Fecha = '{2}';
                            ", IdEmpresa,
                               teIdF.EditValue,
                               Format(deFA.EditValue, "yyyy/MM/dd")), "Cot")

                    tc = objnFG.Consultas(String.Format("
                                Select  Coalesce([ValorOficial],0) As ValorOficial
                                From cTasaCambio
                                Where Fecha = '{0}';
                            ", Format(deFA.EditValue, "yyyy/MM/dd")), "TC")

                    For i = 0 To gvRegistros.DataRowCount - 1
                        If (gvRegistros.GetRowCellValue(i, "Existencia") >= gvRegistros.GetRowCellValue(i, "Cantidad")) Or (gvRegistros.GetRowCellValue(i, "Existencia") = 0 And gvRegistros.GetRowCellValue(i, "Servicio") = True) Then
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
                            objeFac.IdVendedor = glueVendedor.EditValue
                            objeFac.Descripcion = teDescripcion.EditValue
                            objeFac.Fecha = sFecha
                            objeFac.Credito = IIf(dc.Tables(0).Rows(0).Item("Dias Credito") = 0, False, True)
                            objeFac.DiasCredito = dc.Tables(0).Rows(0).Item("Dias Credito")
                            objeFac.IdCliente = glueClientes.EditValue
                            objeFac.ClienteContado = teNombreCompleto.EditValue
                            objeFac.IdBodega = dc.Tables(0).Rows(0).Item("IdBodega")
                            objeFac.TipoFactura = IIf(dc.Tables(0).Rows(0).Item("Dias Credito") = 0, "Contado", "Crédito")
                            objeFac.Moneda = teMoneda.EditValue
                            objeFac.TipoCambio = tc.Tables(0).Rows(0).Item("ValorOficial")
                            objeFac.Exportacion = dc.Tables(0).Rows(0).Item("Exportacion")
                            objeFac.Gravado = dc.Tables(0).Rows(0).Item("Gravado")
                            objeFac.Excento = dc.Tables(0).Rows(0).Item("Excento")
                            objeFac.Exonerado = dc.Tables(0).Rows(0).Item("Exonerado")

                            objeFacD.IdEquipoProducto = gvRegistros.GetRowCellValue(i, "IdEquipoProducto")
                            objeFacD.NombreProducto = gvRegistros.GetRowCellValue(i, "Nombre Producto")
                            objeFacD.Indice = 0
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
                        End If
                    Next
                    objnFG.EjecutarComando(String.Format("
                        Update faFacturas
                        Set
                            IdCotizacion = '{2}'
                        Where id_empresa = {0} And IdFactura = '{1}';",
                       IdEmpresa,
                       teIdFactura.EditValue,
                       teIdF.EditValue))
                    MsgBox("Operación Realizada con éxito", vbOKOnly, "Advertencia")
                    Close()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueClientes_EditValueChanged(sender As Object, e As EventArgs) Handles glueClientes.EditValueChanged
        If glueClientes.EditValue <= 0 Then
            MsgBox("Debe seleccionar un Cliente para cargar su nombre completo, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        teNombreCompleto.EditValue = glueClientes.GetSelectedDataRow("Razon Social")
    End Sub

    Private Sub glueVendedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueVendedor.EditValueChanged
        If glueVendedor.EditValue <= 0 Then
            MsgBox("Debe seleccionar un Proveedor para cargar su razón social, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        teVendedor.EditValue = glueVendedor.GetSelectedDataRow("Nombre Completo")
    End Sub
End Class