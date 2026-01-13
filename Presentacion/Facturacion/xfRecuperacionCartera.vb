Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports.UI
Imports Negocio

Partial Public Class xfRecuperacionCartera
    Dim objnFG As New nFuncionesGenerales
    Public idDepartamento As Integer
    Public departamento As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFechaInicio.EditValue, deFechaFin.EditValue, False)
    End Sub

    Private Sub cargarDetalleRecuperacion()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                SELECT  * 
                FROM [dbo].[fImprimirRecuperacionCartera]({0},'{1}','{2}')
                ORDER BY [Fecha Pago];",
            IdEmpresa,
            Format(deFechaInicio.EditValue, "yyyy/MM/dd"),
            Format(deFechaFin.EditValue, "yyyy/MM/dd")), "Cat")

            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)

            gcvExistencia.GroupSummary.Add()
            gcvExistencia.Columns.Item("Valor Cordobas").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
            gcvExistencia.Columns.Item("Dias").Summary.Add(DevExpress.Data.SummaryItemType.Average, "Dias", "{0:n2}")

            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarResumenxZona()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                SELECT 
	                ZonaGeografica,
	                [CORRIENTE],
	                [1 A 30 DÍAS],
	                [31 A MAS],
	                COALESCE((
		                [CORRIENTE] +
		                [1 A 30 DÍAS] +
		                [31 A MAS]
	                ),0) AS [TOTAL ZONA]
                FROM 
                (
	                SELECT
		                ZonaGeografica, 
		                Tipo, 
		                COALESCE(SUM([Valor Cordobas]),0) AS [Total Cordobas] 
	                FROM
	                (
		                SELECT	firc.IdPago, 
				                firc.IdFactura, 
				                firc.NoFactura, 
				                firc.IdCliente,
	      		                firc.[Razon Social], 
	      		                firc.IdZonaGeografica, 
	      		                firc.ZonaGeografica,
	      		                firc.Vendedor, 
	      		                firc.[Tipo Pago], 
	      		                firc.Moneda, 
	      		                firc.IdROC, 
	      		                firc.ROC,
	      		                firc.Descripcion, 
	      		                firc.[Valor Cordobas], 
	      		                firc.Fecha,
	      		                firc.[Fecha Vencimiento], 
	      		                firc.[Fecha Pago], 
	      		                firc.Dias, 
	      		                firc.Tipo
		                FROM dbo.fImprimirRecuperacionCartera({0},'{1}','{2}') AS firc
	                ) AS T
	                GROUP BY ZonaGeografica,Tipo
                ) AS ST
                PIVOT(SUM([Total Cordobas]) FOR [Tipo] IN 
                                                (
                                                    [CORRIENTE],
                                                    [1 A 30 DÍAS],
                                                    [31 A MAS])) AS P;",
            IdEmpresa,
            Format(deFechaInicio.EditValue, "yyyy/MM/dd"),
            Format(deFechaFin.EditValue, "yyyy/MM/dd")), "Cat")

            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)

            gcvExistencia.GroupSummary.Add()
            gcvExistencia.Columns.Item("CORRIENTE").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "CORRIENTE", "{0:n2}")
            gcvExistencia.Columns.Item("1 A 30 DÍAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "1 A 30 DÍAS", "{0:n2}")
            gcvExistencia.Columns.Item("31 A MAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "31 A MAS", "{0:n2}")
            gcvExistencia.Columns.Item("TOTAL ZONA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "TOTAL ZONA", "{0:n2}")

            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarResumenxVendedor()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                SELECT 
	                Vendedor,
	                COALESCE([CORRIENTE],0) AS CORRIENTE,
	                COALESCE([1 A 30 DÍAS],0) AS [1 A 30 DÍAS],
	                COALESCE([31 A MAS],0) AS [31 A MAS],
	                COALESCE((
		                COALESCE([CORRIENTE],0) +
		                COALESCE([1 A 30 DÍAS],0) +
		                COALESCE([31 A MAS],0)
	                ),0) AS [TOTAL VENDEDOR]
                FROM 
                (
	                SELECT
		                Vendedor, 
		                Tipo, 
		                COALESCE(SUM([Valor Cordobas]),0) AS [Total Cordobas] 
	                FROM
	                (
		                SELECT	firc.IdPago, 
				                firc.IdFactura, 
				                firc.NoFactura, 
				                firc.IdCliente,
	      		                firc.[Razon Social], 
	      		                firc.IdZonaGeografica, 
	      		                firc.ZonaGeografica,
	      		                firc.Vendedor, 
	      		                firc.[Tipo Pago], 
	      		                firc.Moneda, 
	      		                firc.IdROC, 
	      		                firc.ROC,
	      		                firc.Descripcion, 
	      		                firc.[Valor Cordobas], 
	      		                firc.Fecha,
	      		                firc.[Fecha Vencimiento], 
	      		                firc.[Fecha Pago], 
	      		                firc.Dias, 
	      		                firc.Tipo
		                FROM dbo.fImprimirRecuperacionCartera({0},'{1}','{2}') AS firc
	                ) AS T
	                GROUP BY Vendedor,Tipo
                ) AS ST
                PIVOT(SUM([Total Cordobas]) FOR [Tipo] IN 
                                            (
                                                [CORRIENTE],
                                                [1 A 30 DÍAS],
                                                [31 A MAS]
                )) AS P;",
            IdEmpresa,
            Format(deFechaInicio.EditValue, "yyyy/MM/dd"),
            Format(deFechaFin.EditValue, "yyyy/MM/dd")), "Cat")

            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)

            gcvExistencia.GroupSummary.Add()
            gcvExistencia.Columns.Item("CORRIENTE").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "CORRIENTE", "{0:n2}")
            gcvExistencia.Columns.Item("1 A 30 DÍAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "1 A 30 DÍAS", "{0:n2}")
            gcvExistencia.Columns.Item("31 A MAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "31 A MAS", "{0:n2}")
            gcvExistencia.Columns.Item("TOTAL VENDEDOR").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "TOTAL VENDEDOR", "{0:n2}")

            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("aceptar") Then
            buscar()
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("imprimir") Then
            imprimir()
        Else
            gcvExistencia.PostEditor() 'save the cell value to a data source
            gcvExistencia.UpdateCurrentRow() 'update the row and raise the RowUpdated event
            Close()
        End If
    End Sub

    Private Sub buscar()
        Try
            If UCase(cbTipoOperacion.SelectedItem) = UCase("Detalle de Recuperación") Then
                cargarDetalleRecuperacion()
            ElseIf UCase(cbTipoOperacion.SelectedItem) = UCase("Resumen de Recuperación por zona geográfica") Then
                cargarResumenxZona()
            ElseIf UCase(cbTipoOperacion.SelectedItem) = UCase("Resumen de Recuperación por vendedor") Then
                cargarResumenxVendedor()
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Existencia para toma física") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Valuación") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Movimientos") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Movimientos Kardex") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
                'ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos Kardex") Then
                '    lciFechaFin.ContentVisible = True
                '    lciBodegas.ContentVisible = True
                '    lciProductos.ContentVisible = True
                '    glueProductos.EditValue = "-1"
                '    glueBodegas.EditValue = -1
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function ImprimirDetalleRecuperacion(ds As DataSet) As XtraReport
        Try
            Dim infDRC As New xrDetalleRecuperacionCartera With {
                .DataSource = Nothing
            }

            infDRC.DataSource = gcvExistencia.DataSource

            infDRC.xrlEmpresa.Text = RazonSocial
            infDRC.xrlTitulo.Text = "DETALLE DE RECUPERACIÓN DE CARTERA"
            infDRC.xrlPeriodo.Text = UCase(String.Format("Correspondiente al período {0} al {1}", Format(deFechaInicio.EditValue, "yyyy/MM/dd"), Format(deFechaFin.EditValue, "yyyy/MM/dd")))
            infDRC.FilterString = gcvExistencia.ActiveFilterString
            infDRC.xrlCriterio.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))
            infDRC.xprLogo.Sizing = PictureSizeMode.Stretch
            infDRC.xprLogo.Image = cargaImagenInforme(ds)

            Return infDRC
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function ImprimirResumenZona(ds As DataSet) As XtraReport
        Try
            Dim infDRC As New xrResumenRecuperacionZona With {
                .DataSource = Nothing
            }

            infDRC.DataSource = gcvExistencia.DataSource
            infDRC.xrcZonaCorriente.DataSource = gcvExistencia.DataSource
            infDRC.xrcPastel.DataSource = gcvExistencia.DataSource

            infDRC.xrlEmpresa.Text = RazonSocial
            infDRC.xrlTitulo.Text = "RESUMEN DE RECUPERACIÓN DE CARTERA POR ZONA"
            infDRC.xrlPeriodo.Text = UCase(String.Format("Correspondiente al período {0} al {1}", Format(deFechaInicio.EditValue, "yyyy/MM/dd"), Format(deFechaFin.EditValue, "yyyy/MM/dd")))
            infDRC.FilterString = gcvExistencia.ActiveFilterString
            infDRC.xrlCriterio.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))
            infDRC.xprLogo.Sizing = PictureSizeMode.Stretch
            infDRC.xprLogo.Image = cargaImagenInforme(ds)

            Return infDRC
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function ImprimirResumenVendedor(ds As DataSet) As XtraReport
        Try
            Dim infDRC As New xrResumenRecuperacionVendedor With {
                .DataSource = Nothing
            }

            infDRC.DataSource = gcvExistencia.DataSource
            infDRC.xrcZonaCorriente.DataSource = gcvExistencia.DataSource

            infDRC.xrlEmpresa.Text = RazonSocial
            infDRC.xrlTitulo.Text = "RESUMEN DE RECUPERACIÓN DE CARTERA POR VENDEDOR"
            infDRC.xrlPeriodo.Text = UCase(String.Format("Correspondiente al período {0} al {1}", Format(deFechaInicio.EditValue, "yyyy/MM/dd"), Format(deFechaFin.EditValue, "yyyy/MM/dd")))
            infDRC.FilterString = gcvExistencia.ActiveFilterString
            infDRC.xrlCriterio.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))
            infDRC.xprLogo.Sizing = PictureSizeMode.Stretch
            infDRC.xprLogo.Image = cargaImagenInforme(ds)

            Return infDRC
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function cargaImagenInforme(ds As DataSet) As Image

        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
            Return Nothing
        Else
            Dim Img() As Byte = Nothing
            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
            Try
                Dim ms As New MemoryStream(Img)
                Return Image.FromStream(ms)
            Catch ex As Exception
                MsgBox(ex.Message)
                Return Nothing
            End Try
        End If
    End Function

    Private Sub imprimir()
        Colores = 0
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(30, 30, 30, 30)
        Dim Informe = Nothing

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            If gcvExistencia.RowCount > 0 Then
                If UCase(cbTipoOperacion.SelectedItem) = UCase("Detalle de Recuperación") Then
                    Informe = ImprimirDetalleRecuperacion(ds)
                ElseIf UCase(cbTipoOperacion.SelectedItem) = UCase("Resumen de Recuperación por zona geográfica") Then
                    Informe = ImprimirResumenZona(ds)
                ElseIf UCase(cbTipoOperacion.SelectedItem) = UCase("Resumen de Recuperación por vendedor") Then
                    Informe = ImprimirResumenVendedor(ds)
                End If
            Else
                MsgBox("No hay datos que imprimir, por favor primero cargue los datos con el botón Buscar y luego imprima o aplique algún filtro", vbOKOnly, "Advertencia")
            End If

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub xfRecuperacionCartera_Load(sender As Object, e As EventArgs) Handles Me.Load
        'CargarAuxiliares()
        'ConfigurarControles()
        CargarAP()
    End Sub
End Class
