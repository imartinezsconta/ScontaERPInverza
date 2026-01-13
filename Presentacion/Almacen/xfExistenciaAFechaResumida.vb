Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports.UI
Imports Negocio

Partial Public Class xfExistenciaAFechaResumida
    Dim objnFG As New nFuncionesGenerales
    Public idDepartamento As Integer
    Public departamento As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("  Select   Q1.[Codigo Alterno],
                                                        Q1.IdEquipoProducto,
                                                        Q1.Descripcion,
                                                        Q1.IdInventario,
                                                        Q1.IdVenta,
                                                        Q2.Descripcion As Bodega 
							                    From ciCatalogoEP As Q1 
							                    Inner Join ciBodegas as Q2 on 
                                                    Q1.IdBodegaPermanente = Q2.IdBodega And 
                                                    Q1.id_empresa = Q2.id_empresa 
							                    Where Q1.id_empresa = {0} and Q1.Activa = 1 and Q1.Transaccional = 1  And Q1.EsActivo = 0
                                                And Q1.Servicio = 0", IdEmpresa), "Equipos")
        gluevProductos.Columns.Clear()
        glueProductos.Properties.DataSource = ds.Tables(0)
        glueProductos.Properties.ValueMember = "IdEquipoProducto"
        glueProductos.Properties.DisplayMember = "Descripcion"
        gluevProductos.OptionsView.ColumnAutoWidth = False
        gluevProductos.BestFitColumns()
        glueProductos.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select * From ciBodegas Where Activa = 1 and id_empresa = {0};", IdEmpresa), "Bodegas")
        gluevBodegas.Columns.Clear()
        glueBodegas.Properties.DataSource = ds.Tables(0)
        glueBodegas.Properties.ValueMember = "IdBodega"
        glueBodegas.Properties.DisplayMember = "Descripcion"
        gluevBodegas.OptionsView.ColumnAutoWidth = False
        gluevBodegas.BestFitColumns()
        glueBodegas.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Function validaFecha(fecha As DateEdit, inicio As Boolean) As String
        Dim dt As Date = Date.Now()
        Dim startDt As New Date(dt.Year, dt.Month, 1)
        Dim endDt As New Date(dt.Year, dt.Month, Date.DaysInMonth(dt.Year, dt.Month))

        If (fecha.EditValue = Nothing) Then
            If (inicio) Then
                Return startDt.ToString("yyyy/MM/dd")
            Else
                Return endDt.ToString("yyyy/MM/dd")
            End If
        Else
            Return Convert.ToDateTime(fecha.EditValue).ToString("yyyy/MM/dd")
        End If
    End Function

    Private Function validaFechaInicialValuacion(fecha As DateEdit, inicio As Boolean) As String
        Dim dt As Date = deFechaInicio.EditValue
        Dim startDt As New Date(dt.Year, dt.Month, 1)

        If inicio Then
            Return Convert.ToDateTime(fecha.EditValue).ToString("yyyy/MM/dd")
        Else
            Return startDt.ToString("yyyy/MM/dd")
        End If
    End Function

    Private Function fechaReporte(fecha As DateEdit) As String
        Dim dt As Date = Date.Now()
        Dim startDt As New Date(dt.Year, dt.Month, 1)

        If (fecha.EditValue = Nothing) Then
            Return startDt.ToString("dd/MM/yyyy")
        Else
            Return Convert.ToDateTime(fecha.EditValue).ToString("dd/MM/yyyy")
        End If
    End Function

    Private Sub cargarDatosExistenciaFecha()
        Try

            Dim ds As New DataSet

            If Vercosto Then
                ds = objnFG.Consultas(String.Format("
                SELECT  --IdEmpresa,
	                    Linea,
	                    [Nombre Linea],
	                    IdBodega,
	                    Bodega,
	                    IdGrupo,
	                    Grupo,
	                    IdSubGrupo,
	                    SubGrupo,
	                    --Id,
	                    [Codigo Alterno],
	                    --Nivel,
	                    [Nombre Producto],
	                    [Unidad Medida],
	                    --IdMarca,
	                    Marca,
	                    --[Saldo Inicial],
	                    --montoInicial,
	                    --Costo,
	                    --unidadesIngresos,
	                    --montoIngreso,
	                    --unidadesEgresos,
	                    --montoSalida,
	                    [unidadesSaldoFinal],
	                    [montoSaldoFinal],
	                    [Costo Promedio],
                        [Precio Venta]
                FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
                WHERE unidadesSaldoFinal > 0 ORDER BY [Nombre Producto];",
                                                IdEmpresa,
                                                IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                validaFecha(deFechaInicio, True),
                                                validaFecha(deFechaFin, False),
                                                IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
            Else
                ds = objnFG.Consultas(String.Format("
                SELECT  --IdEmpresa,
	                    Linea,
	                    [Nombre Linea],
	                    IdBodega,
	                    Bodega,
	                    IdGrupo,
	                    Grupo,
	                    IdSubGrupo,
	                    SubGrupo,
	                    --Id,
	                    [Codigo Alterno],
	                    --Nivel,
	                    [Nombre Producto],
	                    [Unidad Medida],
	                    --IdMarca,
	                    Marca,
	                    --[Saldo Inicial],
	                    --0 As montoInicial,
	                    --0 As Costo,
	                    --unidadesIngresos,
	                    --0 As montoIngreso,
	                    --unidadesEgresos,
	                    --0 As montoSalida,
	                    [unidadesSaldoFinal],
	                    --0 As [montoSaldoFinal],
	                    --0 As [Costo Promedio],
                        [Precio Venta]
                FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
                WHERE unidadesSaldoFinal > 0 ORDER BY [Nombre Producto];",
                                                IdEmpresa,
                                                IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                validaFecha(deFechaInicio, True),
                                                validaFecha(deFechaFin, False),
                                                IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
            End If

            gcvExistenciaResumida.Columns.Clear()
            gcExistenciaResumida.DataSource = ds.Tables(0)
            gcvExistenciaResumida.OptionsView.ColumnAutoWidth = False
            gcvExistenciaResumida.BestFitColumns()
            gcvExistenciaResumida.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarDatosExistenciaFechaResumida()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                SELECT
                    T.Id,
                    T.IdGrupo,
                    T.Grupo,
                    T.[Codigo Alterno],
	                T.[Nombre Producto],
	                T.[Unidad Medida],
	                T.Marca,
	                T.[unidadesSaldoFinal],
	                T.[montoSaldoFinal],
	                T.[Precio Venta]
                FROM
                (
                    SELECT  Id,
                            IdGrupo,
                            Grupo,
                            [Codigo Alterno],
	                        [Nombre Producto],
	                        [Unidad Medida],
	                        Marca,
	                        SUM([unidadesSaldoFinal]) AS [unidadesSaldoFinal],
	                        SUM([montoSaldoFinal]) AS [montoSaldoFinal],
	                        [Precio Venta]
                    FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
                    GROUP BY    Id,
                                IdGrupo,
                                Grupo,
                                [Codigo Alterno],
                                [Nombre Producto],
                                [Unidad Medida],
                                Marca,
                                [Precio Venta]
                ) AS T
                WHERE (T.unidadesSaldoFinal > 0 AND T.[montoSaldoFinal] <> 0) OR 
                (T.unidadesSaldoFinal = 0 AND T.[montoSaldoFinal] <> 0)
                ORDER BY T.[Nombre Producto];",
            IdEmpresa,
            IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
            validaFecha(deFechaInicio, True),
            validaFecha(deFechaFin, False),
            IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")

            gcvExistenciaResumida.Columns.Clear()
            gcExistenciaResumida.DataSource = ds.Tables(0)
            gcvExistenciaResumida.OptionsView.ColumnAutoWidth = False
            gcvExistenciaResumida.BestFitColumns()
            gcvExistenciaResumida.OptionsBehavior.Editable = False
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
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Imprimir Grupo") Then
            imprimirxgrupo()
        Else
            gcvExistenciaResumida.PostEditor() 'save the cell value to a data source
            gcvExistenciaResumida.UpdateCurrentRow() 'update the row and raise the RowUpdated event
            Close()
        End If
    End Sub

    Private Sub ConfigurarControles()
        Try

            If UCase(OpcionReportesAlmacen) = UCase("Existencia a fecha") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Existencia a fecha Resumida") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub buscar()
        cargarDatosExistenciaFechaResumida()
    End Sub

    Private Function CargaExistenciasImprimir(ds As DataSet) As XtraReport
        Dim InformeResumido As New xrExistenciaAfechaResumida With {
            .DataSource = Nothing
        }

        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If

        InformeResumido.DataSource = gcvExistenciaResumida.DataSource

        InformeResumido.xlPeriodoBG.Text = UCase(String.Format("Existencia resumida del Inventario al {0}", fechaReporte(deFechaFin)))
        InformeResumido.FilterString = gcvExistenciaResumida.ActiveFilterString
        InformeResumido.xrlUsuario.Text = Usuario
        InformeResumido.xrlFiltro.Text = UCase(gcvExistenciaResumida.GetFilterDisplayText(gcvExistenciaResumida.ActiveFilter))
        InformeResumido.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeResumido.xrpbLogo.Image = cargaImagenInforme(ds)

        If Month(deFechaFin.EditValue) = 12 Then
            InformeResumido.ReportFooter.HeightF = 156.083176
            InformeResumido.xrsRectangulo.Visible = True
            InformeResumido.lblPeriodoFiscal.Visible = True
            InformeResumido.xrlMes.Visible = True
            InformeResumido.xrlMes.Text = "Diciembre"
            InformeResumido.lblAno.Visible = True
            InformeResumido.xrlAno.Visible = True
            InformeResumido.xrlAno.Text = Year(deFechaFin.EditValue)
            InformeResumido.lblNoItem.Visible = True
            InformeResumido.xrlTotalUnidades.Visible = True
            InformeResumido.xrlCostoTotal.Visible = True
            InformeResumido.lblCostoTotal.Visible = True
        Else
            InformeResumido.ReportFooter.HeightF = 56
            InformeResumido.xrsRectangulo.Visible = False
            InformeResumido.lblPeriodoFiscal.Visible = False
            InformeResumido.xrlMes.Visible = False
            InformeResumido.xrlMes.Text = "Diciembre"
            InformeResumido.lblAno.Visible = False
            InformeResumido.xrlAno.Visible = False
            InformeResumido.xrlAno.Text = Year(deFechaFin.EditValue)
            InformeResumido.lblNoItem.Visible = False
            InformeResumido.xrlTotalUnidades.Visible = False
            InformeResumido.xrlCostoTotal.Visible = False
            InformeResumido.lblCostoTotal.Visible = False
        End If

        If InformeResumido.RowCount > 0 Then
            InformeResumido.xlPeriodoBC.Text = RazonSocial
        End If

        Return InformeResumido
    End Function

    Private Function CargaExistenciasImprimirxGrupo(ds As DataSet) As XtraReport
        Dim InformeResumido As New xrExistenciaAfechaResumidaxGrupo With {
            .DataSource = Nothing
        }

        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If

        InformeResumido.DataSource = gcvExistenciaResumida.DataSource

        InformeResumido.xlPeriodoBG.Text = UCase(String.Format("Existencia resumida del Inventario al {0}", fechaReporte(deFechaFin)))
        InformeResumido.FilterString = gcvExistenciaResumida.ActiveFilterString
        InformeResumido.xrlUsuario.Text = Usuario
        InformeResumido.xrlFiltro.Text = UCase(gcvExistenciaResumida.GetFilterDisplayText(gcvExistenciaResumida.ActiveFilter))
        InformeResumido.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeResumido.xrpbLogo.Image = cargaImagenInforme(ds)

        If Month(deFechaFin.EditValue) = 12 Then
            InformeResumido.ReportFooter.HeightF = 156.083176
            InformeResumido.xrsRectangulo.Visible = True
            InformeResumido.lblPeriodoFiscal.Visible = True
            InformeResumido.xrlMes.Visible = True
            InformeResumido.xrlMes.Text = "Diciembre"
            InformeResumido.lblAno.Visible = True
            InformeResumido.xrlAno.Visible = True
            InformeResumido.xrlAno.Text = Year(deFechaFin.EditValue)
            InformeResumido.lblNoItem.Visible = True
            InformeResumido.xrlTotalUnidades.Visible = True
            InformeResumido.xrlCostoTotal.Visible = True
            InformeResumido.lblCostoTotal.Visible = True
        Else
            InformeResumido.ReportFooter.HeightF = 56
            InformeResumido.xrsRectangulo.Visible = False
            InformeResumido.lblPeriodoFiscal.Visible = False
            InformeResumido.xrlMes.Visible = False
            InformeResumido.xrlMes.Text = "Diciembre"
            InformeResumido.lblAno.Visible = False
            InformeResumido.xrlAno.Visible = False
            InformeResumido.xrlAno.Text = Year(deFechaFin.EditValue)
            InformeResumido.lblNoItem.Visible = False
            InformeResumido.xrlTotalUnidades.Visible = False
            InformeResumido.xrlCostoTotal.Visible = False
            InformeResumido.lblCostoTotal.Visible = False
        End If

        If InformeResumido.RowCount > 0 Then
            InformeResumido.xlPeriodoBC.Text = RazonSocial
        End If

        Return InformeResumido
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
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)
        Dim Informe = Nothing

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            If gcvExistenciaResumida.RowCount > 0 Then
                Informe = CargaExistenciasImprimir(ds)
            Else
                MsgBox("No hay datos que imprimir, por favor primero cargue los datos con el botón Buscar y luego imprima o aplique algún filtro", vbOKOnly, "Advertencia")
            End If

            'If value = "Utilidad por Producto Análisis U$" Or value = "Utilidad por Producto Análisis C$" Then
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

    Private Sub imprimirxgrupo()
        Colores = 0
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)
        Dim Informe = Nothing

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            If gcvExistenciaResumida.RowCount > 0 Then
                Informe = CargaExistenciasImprimirxGrupo(ds)
            Else
                MsgBox("No hay datos que imprimir, por favor primero cargue los datos con el botón Buscar y luego imprima o aplique algún filtro", vbOKOnly, "Advertencia")
            End If

            'If value = "Utilidad por Producto Análisis U$" Or value = "Utilidad por Producto Análisis C$" Then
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

    Private Sub xfExistenciaAFechaResumida_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAuxiliares()
        ConfigurarControles()
        lcTitulo.Text = OpcionReportesAlmacen
    End Sub

    Private Sub glueBodegas_Popup(sender As Object, e As EventArgs) Handles glueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProductos_Popup(sender As Object, e As EventArgs) Handles glueProductos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
