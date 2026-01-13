Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfRFCreditoFiscal

    Dim objnFG As New nFuncionesGenerales
    Dim objnBancos As New nDocumentosBancos

    Private Sub CargarAP()
        ModuloAccesado = 3
        dePeriodo.EditValue = Format(Now(), "yyyy/MM/dd")
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim ds As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  IdAsiento,
                                                                RUC,
                                                                [Razon Social],
                                                                NoFactura,
                                                                Descripcion,
                                                                [Fecha Emision],
                                                                [Sub Total],
                                                                IVA,
                                                                [Codigo Renglon],
                                                                CONVERT(BIT,0) AS Seleccionado
                                                        From fReporteCreditoFiscal({0},{1},{2},'{3}') 
                                                        ORDER BY [Razon Social],[Fecha Emision]", IdEmpresa,
                                                                                              Year(dePeriodo.EditValue),
                                                                                              Month(dePeriodo.EditValue),
                                                                                              Usuario), "CF")
            If dsm.Tables("CF").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("CF")

                gvRegistros.Columns("IdAsiento").Visible = False
                gvRegistros.Columns("RUC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Razon Social").OptionsColumn.AllowEdit = False
                'gvRegistros.Columns("IdCompra").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha Emision").OptionsColumn.AllowEdit = False
                'gvRegistros.Columns("Mes").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Sub Total").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IVA").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Codigo Renglon").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Seleccionado").OptionsColumn.AllowEdit = True

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "Total: {0:n2}")
                gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "Total: {0:n2}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            End If

            gcCreditoFiscal.DataSource = Nothing
            gvCreditoFiscal.Columns.Clear()

            ds = objnFG.Consultas(String.Format("   Select * 
                                                    From rfCreditoFiscal 
                                                    Where id_empresa = {0} And 
                                                    Año = {1} And 
                                                    Mes = {2};",
                                                IdEmpresa,
                                                Year(dePeriodo.EditValue),
                                                Month(dePeriodo.EditValue)), "RFCF")

            gcCreditoFiscal.DataSource = ds.Tables(0)

            gvCreditoFiscal.GroupSummary.Add()
            gvCreditoFiscal.Columns.Item("Valor Sin Impuesto").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Sin Impuesto", "Total: {0:n2}")
            gvCreditoFiscal.Columns.Item("IVA Trasladado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA Trasladado", "Total: {0:n2}")

            gvCreditoFiscal.OptionsView.ColumnAutoWidth = False
            gvCreditoFiscal.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Cargar"
                    ActualizarAP()
                Case "Marcar Todo"
                    Try
                        For i = 0 To gvRegistros.RowCount - 1
                            gvRegistros.SetRowCellValue(i, "Seleccionado", True)
                        Next
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Desmarcar Todo"
                    Try
                        For i = 0 To gvRegistros.RowCount - 1
                            gvRegistros.SetRowCellValue(i, "Seleccionado", False)
                        Next
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Guardar"
                    Try
                        If MsgBox("¿Está seguro que desea registrar el Crédito Fiscal para este período?", vbYesNo, "Por favor elija su opción") = vbYes Then
                            For i = 0 To gvRegistros.RowCount - 1
                                If gvRegistros.GetRowCellValue(i, "Seleccionado") = True Then
                                    objnFG.EjecutarComando(String.Format("  DECLARE @FechaDeclaracion DATE = GETDATE();

                                                                            Execute sprfCreditoFiscal 
                                                                                    {0},
                                                                                    {1},
                                                                                    {2},
                                                                                    '{3}',
                                                                                    '{4}',
                                                                                    '{5}',
                                                                                    '{6}',
                                                                                    '{7}',
                                                                                    {8},
                                                                                    {9},
                                                                                    {10},
                                                                                    1,
                                                                                    @FechaDeclaracion,
                                                                                    '{11}',
                                                                                    '{12}';

                                                                            Update cAsientoDetalle
                                                                            Set
                                                                                Declarado = 1,
                                                                                Periodo = CONVERT(INT,CONVERT(VARCHAR,{1}) + REPLICATE('0',2 - LEN(CONVERT(VARCHAR,{2}))) + CONVERT(VARCHAR,{2}))
                                                                            Where id_empresa = {0} And IdAsiento = '{12}';",
                                                                                 IdEmpresa,
                                                                                 Year(gvRegistros.GetRowCellValue(i, "Fecha Emision")),
                                                                                 Month(gvRegistros.GetRowCellValue(i, "Fecha Emision")),
                                                                                 gvRegistros.GetRowCellValue(i, "RUC"),
                                                                                 gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                                                 gvRegistros.GetRowCellValue(i, "Razon Social"),
                                                                                 gvRegistros.GetRowCellValue(i, "Descripcion"),
                                                                                 String.Format(gvRegistros.GetRowCellValue(i, "Fecha Emision"), "yyyy/MM/dd"),
                                                                                 gvRegistros.GetRowCellValue(i, "Sub Total"),
                                                                                 gvRegistros.GetRowCellValue(i, "IVA"),
                                                                                 gvRegistros.GetRowCellValue(i, "Codigo Renglon"),
                                                                                 Usuario,
                                                                                 gvRegistros.GetRowCellValue(i, "IdAsiento")))

                                End If
                            Next
                            ActualizarAP()
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")

                            'gcCreditoFiscal.DataSource = Nothing
                            'gvCreditoFiscal.Columns.Clear()

                            'ds = objnFG.Consultas(String.Format("Select * 
                            '                                     From rfCreditoFiscal 
                            '                                     Where id_empresa = {0} And 
                            '                                     Año = {1} And 
                            '                                     Mes = {2};", IdEmpresa, Year(dePeriodo.EditValue), Month(dePeriodo.EditValue)), "RFCF")

                            'gcCreditoFiscal.DataSource = ds.Tables(0)

                            'gvCreditoFiscal.GroupSummary.Add()
                            'gvCreditoFiscal.Columns.Item("Valor Sin Impuesto").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Sin Impuesto", "Total: {0:n2}")
                            'gvCreditoFiscal.Columns.Item("IVA Trasladado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA Trasladado", "Total: {0:n2}")

                            'gvCreditoFiscal.OptionsView.ColumnAutoWidth = False
                            'gvCreditoFiscal.BestFitColumns()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Liberar"
                    If MesCerrado(Year(dePeriodo.EditValue), Month(dePeriodo.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha del crédito fiscal esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MsgBox("¿Está seguro de Liberar el período seleccionado?", vbYesNo, "Por favor elija") = vbYes Then
                        objnFG.EjecutarComando(String.Format("Declare @Error    NVARCHAR(4000);

                                                              Begin Tran
                                                              Begin Try
                                                                Update cad
                                                                Set
                                                                    cad.Declarado = 0,
                                                                    cad.Periodo = 0
                                                                From cAsientoDetalle As cad
                                                                Where cad.id_empresa = {0} And 
                                                                cad.IdAsiento IN (
                                                                    Select IdAsiento
                                                                    From rfCreditoFiscal As crfc
                                                                    Where crfc.id_empresa = cad.id_empresa And
                                                                    Año = {1} And Mes = {2}
                                                                );

                                                                Delete From rfCreditoFiscal
                                                                Where id_empresa = {0} And
                                                                Año = {1} And
                                                                Mes = {2};

                                                                Commit Tran
                                                              End Try
                                                              Begin Catch
                                                                Set @Error = ERROR_MESSAGE()
                                                                RaisError(@Error,16,1)
                                                                Rollback Tran
                                                              End Catch",
                                                             IdEmpresa,
                                                             Year(dePeriodo.EditValue),
                                                             Month(dePeriodo.EditValue)))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        ActualizarAP()
                    Else
                        MsgBox("Operación Cancelada")
                        Exit Sub
                    End If
                Case "Imprimir"
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrCreditoFiscal With {.DataSource = Nothing}

                    Informe.DataSource = objnFG.Consultas(String.Format("   Select  RUC,
                                                                                    [Razon Social],
                                                                                    NoFactura,
                                                                                    Descripcion,
                                                                                    [Fecha Emision],
                                                                                    [Sub Total],
                                                                                    IVA,
                                                                                    [Codigo Renglon],
                                                                                    CONVERT(BIT,0) AS Declarado
                                                                            From fReporteCreditoFiscal({0},{1},{2},'{3}') 
                                                                            ORDER BY [Razon Social],[Fecha Emision]",
                                                                        IdEmpresa,
                                                                        Year(dePeriodo.EditValue),
                                                                        Month(dePeriodo.EditValue),
                                                                        Usuario), "DetalleRetencion")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Informe.xrRango.Text = String.Format("Consulta correspondiente al período: {0}/{1}", Month(dePeriodo.EditValue), Year(dePeriodo.EditValue))

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Informe.xrlEmpresa.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        Reporte.Show()
                    Else
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfRFCreditoFiscal_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        'ActualizarAP()
    End Sub

    Private Sub gvRegistros_DoubleClick(sender As Object, e As EventArgs)
        Try
            Dim formulario As New xfCheques
            'Dim formChequeProv As New xfChequeProveedoresCompras
            Dim formAntiCheque As New xfChequeAnticipoProveedores
            Dim formChequeProvMultiples As New xfChequeProveedoresComprasMultiple

            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Then
                MsgBox("Este Documento no puede modificarse por que ya fue Contabilizado", vbOKOnly, "Advertencia")
            ElseIf gvRegistros.GetFocusedRowCellValue("anulado") = True Then
                MsgBox("Este Documento no puede modificarse por que ya fue Anulado", vbOKOnly, "Advertencia")
            ElseIf gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 1 Then
                ModCheque = True
                Dim ds As New DataSet

                'Banco = gvRegistros.GetFocusedRowCellValue("Banco")
                objnFG.ConsultaEspecial(ds, String.Format("Select IdCuenta, ME, [Nombre de Cuenta], NoCuenta, CuentaContable From bcBancosDetalles " &
                                                          "Where [NoCuenta] = '{0}' And id_empresa = {1}", gvRegistros.GetFocusedRowCellValue("NoCuenta"), IdEmpresa), "Consulta")
                IDBanco = gvRegistros.GetFocusedRowCellValue("IdBanco")
                CuentaC = IDBanco 'ds.Tables(0).Rows(0).Item(0).ToString
                CuentaB = gvRegistros.GetFocusedRowCellValue("NoCuenta") 'ds.Tables(0).Rows(0).Item("NoCuenta").ToString
                NombreCuenta = ds.Tables(0).Rows(0).Item("CuentaContable")
                xfCheques.tEnletras.Text = gvRegistros.GetFocusedRowCellValue("MontoLetras")
                formulario.tid.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
                formulario.tNumeroC.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
                formulario.tBeneficiario.Text = gvRegistros.GetFocusedRowCellValue("Beneficiario")
                formulario.deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                formulario.meConcepto.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
                If ds.Tables(0).Rows(0).Item("ME") = True Then
                    Moneda = "DOLARES"
                    formulario.lbmoneda.Text = "U$"
                    formulario.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoU$")
                Else
                    Moneda = "CORDOBAS"
                    formulario.lbmoneda.Text = "C$"
                    formulario.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoC$")
                End If

                formulario.sbGuardar.Enabled = True
                formulario.sbGuardarTodo.Enabled = True
                formulario.deFecha.Enabled = False

                ds = objnFG.Consultas(String.Format("Select Linea From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}'",
                                                    IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDocumento")), "DetalleCheque")
                If ds.Tables(0).Rows.Count > 0 Then
                    formulario.sbDetalle.Enabled = False
                Else
                    formulario.sbDetalle.Enabled = True
                End If

                formulario.ShowDialog()
            ElseIf gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 7 Then
                Dim ds As New DataSet
                Dim dp As New DataSet

                dp = objnFG.Consultas(String.Format("Select IdProveedor From bcDocumentos Where id_empresa = {0} And IdDocumento = '{1}'", IdEmpresa,
                                                    gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Proveedor")

                objnFG.ConsultaEspecial(ds, String.Format("Select   Q1.IdCuenta, 
                                                                Q1.ME, 
                                                                Q1.[Nombre de Cuenta], 
                                                                Q1.NoCuenta, 
                                                                Q1.CuentaContable, 
                                                                Q2.[Nombre Banco] 
                                                       From bcBancosDetalles As Q1
                                                       Inner Join bcBancos As Q2 On Q1.id_empresa = Q2.id_empresa And Q2.IdBanco = Q1.IdBanco
                                                       Where Q1.[NoCuenta] = '{0}' And Q1.id_empresa = {1}", gvRegistros.GetFocusedRowCellValue("NoCuenta"), IdEmpresa), "Consulta")
                IDBanco = gvRegistros.GetFocusedRowCellValue("IdBanco")
                Banco = ds.Tables(0).Rows(0).Item("Nombre Banco")
                IdCuenta = gvRegistros.GetFocusedRowCellValue("IdCuenta")
                CuentaC = ds.Tables(0).Rows(0).Item(0).ToString
                CuentaB = ds.Tables(0).Rows(0).Item("NoCuenta").ToString
                NombreCuenta = ds.Tables(0).Rows(0).Item("CuentaContable")
                IdProveedor = dp.Tables(0).Rows(0).Item(0)

                formChequeProvMultiples.teCiudadCheque.EditValue = My.Settings.CiudadCheque
                formChequeProvMultiples.tipoDoc = "Edicion"
                formChequeProvMultiples.tEnletras.Text = gvRegistros.GetFocusedRowCellValue("MontoLetras")
                formChequeProvMultiples.tid.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
                formChequeProvMultiples.tNumeroC.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
                formChequeProvMultiples.tBeneficiario.Text = gvRegistros.GetFocusedRowCellValue("Beneficiario")
                formChequeProvMultiples.deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                formChequeProvMultiples.meConcepto.Text = gvRegistros.GetFocusedRowCellValue("Concepto")

                If ds.Tables(0).Rows(0).Item("ME") = True Then
                    Moneda = "DOLARES"
                    formChequeProvMultiples.lbmoneda.Text = "U$"
                    formChequeProvMultiples.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoU$")
                Else
                    Moneda = "CORDOBAS"
                    formChequeProvMultiples.lbmoneda.Text = "C$"
                    formChequeProvMultiples.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoC$")
                End If

                'formChequeProvMultiples.sbGuardar.Enabled = True
                'formChequeProvMultiples.sbCancelar.Enabled = True
                formChequeProvMultiples.deFecha.Enabled = False
                'formChequeProvMultiples.SbImprimir.Enabled = True
                formChequeProvMultiples.CargarDetalle(gvRegistros.GetFocusedRowCellValue("IdDocumento"))

                formChequeProvMultiples.ShowDialog()
            ElseIf gvRegistros.GetFocusedRowCellValue("IdTipoDocumento") = 8 Then
                Dim ds As New DataSet
                Dim dp As New DataSet

                dp = objnFG.Consultas(String.Format("Select IdProveedor From bcDocumentos Where id_empresa = {0} And IdDocumento = '{1}'", IdEmpresa,
                                                    gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Proveedor")

                Banco = gvRegistros.GetFocusedRowCellValue("Banco")
                objnFG.ConsultaEspecial(ds, String.Format("Select IdCuenta, ME, [Nombre de Cuenta], NoCuenta, CuentaContable From bcBancosDetalles " &
                                                          "Where NoCuenta = '{0}' And id_empresa = {1}", gvRegistros.GetFocusedRowCellValue("NoCuenta"), IdEmpresa), "Consulta")
                IDBanco = gvRegistros.GetFocusedRowCellValue("IdBanco")
                CuentaC = ds.Tables(0).Rows(0).Item(0).ToString
                CuentaB = ds.Tables(0).Rows(0).Item("NoCuenta").ToString
                NombreCuenta = ds.Tables(0).Rows(0).Item("CuentaContable")

                formAntiCheque.CargarAuxiliares()
                formAntiCheque.teCiudadCheque.EditValue = My.Settings.CiudadCheque
                formAntiCheque.tipoDoc = "Edicion"
                formAntiCheque.tEnletras.Text = gvRegistros.GetFocusedRowCellValue("MontoLetras")
                formAntiCheque.tid.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
                formAntiCheque.tNumeroC.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
                formAntiCheque.tBeneficiario.Text = gvRegistros.GetFocusedRowCellValue("Beneficiario")
                formAntiCheque.deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                formAntiCheque.meConcepto.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
                formAntiCheque.glueBanco.EditValue = NombreCuenta
                formAntiCheque.glueProveedor.EditValue = dp.Tables(0).Rows(0).Item(0)

                If ds.Tables(0).Rows(0).Item("ME") = True Then
                    Moneda = "DOLARES"
                    formAntiCheque.lbmoneda.Text = "U$"
                    formAntiCheque.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoU$")
                Else
                    Moneda = "CORDOBAS"
                    formAntiCheque.lbmoneda.Text = "C$"
                    formAntiCheque.tNumero.EditValue = gvRegistros.GetFocusedRowCellValue("MontoC$")
                End If

                formAntiCheque.sbGuardar.Enabled = True
                formAntiCheque.deFecha.Enabled = False
                formAntiCheque.SbImprimir.Enabled = True
                formAntiCheque.CargarDetalle(gvRegistros.GetFocusedRowCellValue("IdDocumento"))

                formAntiCheque.ShowDialog()
            Else
                MsgBox("El Tipo de Documento que se puede editar es el Cheque, los demás tipos tienen su propia pantalla", vbOKOnly, "Advertencia")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
