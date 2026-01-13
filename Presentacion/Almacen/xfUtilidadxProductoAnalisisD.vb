Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports.UI
Imports Negocio

Partial Public Class xfUtilidadxProductoAnalisisD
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
	                    --IdGrupo,
	                    --Grupo,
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
	                    --IdGrupo,
	                    --Grupo,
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

            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarDatosExistenciaFechaResumida()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                SELECT  [Codigo Alterno],
	                    [Nombre Producto],
	                    [Unidad Medida],
	                    Marca,
	                    SUM([unidadesSaldoFinal]) AS [unidadesSaldoFinal],
	                    SUM([montoSaldoFinal]) AS [montoSaldoFinal],
	                    [Precio Venta]
                FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
                WHERE unidadesSaldoFinal > 0
                GROUP BY [Codigo Alterno],[Nombre Producto],[Unidad Medida],Marca,[Precio Venta]
                ORDER BY [Nombre Producto];",
            IdEmpresa,
            IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
            validaFecha(deFechaInicio, True),
            validaFecha(deFechaFin, False),
            IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")

            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarValuacion()
        Try
            Dim sFF As String = validaFechaInicialValuacion(deFechaInicio, True)
            Dim sFI As String = validaFechaInicialValuacion(deFechaInicio, False)

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                            SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
                            WHERE montoSaldoFinal <> 0
                            ORDER BY IdBodega,CONVERT(INT,LEFT([IdSubGrupo],2));
                            /*WHERE unidadesSaldoFinal > 0*/;",
                                                            IdEmpresa,
                                                            IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                            validaFecha(deFechaInicio, True),
                                                            validaFecha(deFechaFin, False),
                                                            IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")

            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarMargen()
        Try

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select * From dbo.fMargenUtilidadxFactura({1},'{0}','{2}');",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "MUxFactura")
            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub CargaUtilidadxProductoxFecha()
        Try

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                            SELECT * FROM [dbo].[fUtilidadxProductoxFecha]({1},'{0}','{2}',{3},'{4}','','') ORDER BY IdBodega,Id",
                                                validaFecha(deFechaInicio, True),
                                                IdEmpresa,
                                                validaFecha(deFechaFin, False),
                                                IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue),
                                                IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString)), "Cat")
            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarResumenMovimiento()
        Try

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                            SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','');",
                                                            IdEmpresa,
                                                            IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                            validaFecha(deFechaInicio, True),
                                                            validaFecha(deFechaFin, False),
                                                            IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarResumenMovimientoKardex()
        Try

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                            SELECT  
                                IdEmpresa,
	                            Linea,
	                            [Nombre Linea],
	                            IdBodega,
	                            Bodega,
	                            IdGrupo,
	                            Grupo,
	                            IdSubGrupo,
	                            SubGrupo,
	                            Id,
	                            [Codigo Alterno],
	                            Nivel,
	                            [Nombre Producto],
	                            [Unidad Medida],
	                            IdMarca,
	                            Marca,
	                            [Saldo Inicial],
	                            --montoInicial,
	                            --Costo,
	                            unidadesIngresos,
	                            --montoIngreso,
	                            unidadesEgresos,
	                            --montoSalida,
	                            ROUND([unidadesSaldoFinal],6) AS [unidadesSaldoFinal],
	                            --ROUND([montoSaldoFinal],6) AS [montoSaldoFinal],
	                            --ROUND([Costo Promedio],6) AS [Costo Promedio],
	                            [Precio Venta]
                            FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','');",
                                                            IdEmpresa,
                                                            IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                            validaFecha(deFechaInicio, True),
                                                            validaFecha(deFechaFin, False),
                                                            IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarResumenMovimientoDetalle()
        Try

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("                      
                        SELECT *
                        FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientosResumidosOrigen]({0},'{1}','{2}','{3}',{4},'','');",
                                                IdEmpresa,
                                                IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                validaFecha(deFechaInicio, True),
                                                validaFecha(deFechaFin, False),
                                                IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
            gcvExistencia.OptionsView.ColumnAutoWidth = False
            gcvExistencia.BestFitColumns()
            gcvExistencia.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarResumenMovimientoDetalleKardex()
        Try

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("                      
                        SELECT  
                            IdEmpresa,
		                    Linea,
		                    [Nombre Linea],
		                    IdBodega,
		                    Bodega,
		                    IdGrupo,
		                    Grupo,
		                    IdSubGrupo,
		                    SubGrupo,
		                    Id,
		                    [Codigo Alterno],
		                    Nivel,
		                    [Nombre Producto],
		                    [Unidad Medida],
		                    IdMarca,
		                    Marca,
		                    [Codigo SAC],
		                    Contador,
		                    Documento,
		                    Referencia,
		                    Orden,
		                    IdBodegaOrigen,
		                    movimiento,
		                    [SI Entradas],
		                    Entradas,
		                    [SI Salidas],
		                    Salidas,
		                    [SI TrasladosMas],
		                    TrasladosMas,
		                    [SI TrasladosMen],
		                    TrasladosMen,
		                    [SI Ventas],
		                    Ventas,
		                    fecha,
		                    Acumulado,
		                    Saldo,
		                    UnidadIngreso,
		                    UnidadSalida,
		                    [Saldo Inicial],
		                    --dbo.fCostoPromedioxEmpresaxBodega(IdEmpresa,fecha,IdBodega,Id) AS [Costo Promedio],
		                    Aplicada
                        FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientosResumidosOrigen]({0},'{1}','{2}','{3}',{4},'','');",
                                                IdEmpresa,
                                                IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                validaFecha(deFechaInicio, True),
                                                validaFecha(deFechaFin, False),
                                                IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
            gcvExistencia.Columns.Clear()
            gcExistencia.DataSource = ds.Tables(0)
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
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Existencia para toma física") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Valuación") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Movimientos") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Movimientos Kardex") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos") Then
                lciFechaFin.ContentVisible = True
                lciBodegas.ContentVisible = True
                lciProductos.ContentVisible = True
                glueProductos.EditValue = "-1"
                glueBodegas.EditValue = -1
            ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos Kardex") Then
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
        Dim value As String = cbTipoOperacion.Text

        If UCase(OpcionReportesAlmacen) = "EXISTENCIA A FECHA" Then
            cargarDatosExistenciaFecha()
        ElseIf UCase(OpcionReportesAlmacen) = "EXISTENCIA A FECHA RESUMIDA" Then
            cargarDatosExistenciaFecha()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Existencia para toma física") Then
            cargarDatosExistenciaFecha()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Valuación") Then
            cargarValuacion()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Movimientos") Then
            cargarResumenMovimiento()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Movimientos Kardex") Then
            cargarResumenMovimientoKardex()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos") Then
            cargarResumenMovimientoDetalle()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos Kardex") Then
            cargarResumenMovimientoDetalleKardex()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad") Then
            CargaUtilidadxProductoxFecha()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto") Then
            CargaUtilidadxProductoxFecha()
        ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto Análisis C$") Then

        End If

        'If cbTipoOperacion.SelectedIndex <> -1 Then
        '    If value = "Existencia a fecha" Then
        '        cargarDatosExistenciaFecha()
        '    ElseIf value = "Reporte de existencia para toma física" Then
        '        cargarDatosExistenciaFecha()
        '    ElseIf value = "Valuación" Then
        '        If PermisoAdministrador = False Then
        '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
        '            Exit Sub
        '        End If
        '        cargarValuacion()
        '    ElseIf value = "Utilidad" Then
        '        If PermisoAdministrador = False Then
        '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
        '            Exit Sub
        '        End If
        '        cargarMargen()
        '    ElseIf value = "Utilidad por Producto" Then
        '        If PermisoAdministrador = False Then
        '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
        '            Exit Sub
        '        End If
        '        CargaUtilidadxProductoxFecha()
        '    ElseIf value = "Movimientos" Then
        '        cargarResumenMovimiento()
        '    ElseIf value = "Detalle de Movimiento" Then
        '        cargarResumenMovimientoDetalle()
        '    End If
        'End If
    End Sub

    Private Function CargaExistenciasImprimir(ds As DataSet) As XtraReport
        Dim Informe As New xrExistenciaAfecha With {
            .DataSource = Nothing
        }
        Dim InformeFisico As New xrExistenciaTomaFisica With {
            .DataSource = Nothing
        }
        Dim InformeResumido As New xrExistenciaAfechaResumida With {
            .DataSource = Nothing
        }

        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If

        If OpcionReportesAlmacen = "Existencia para toma física" Then
            'InformeFisico.DataSource = objnFG.Consultas(String.Format("
            '                SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
            '                WHERE unidadesSaldoFinal > 0 ORDER BY [Nombre Producto];",
            '                                                IdEmpresa,
            '                                                IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
            '                                                validaFecha(deFechaInicio, True),
            '                                                validaFecha(deFechaFin, False),
            '                                                IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")

            InformeFisico.DataSource = gcvExistencia.DataSource

            InformeFisico.xlPeriodoBG.Text = UCase(String.Format("Existencia por Bodega del Inventario al {0}", fechaReporte(deFechaFin)))
            InformeFisico.FilterString = gcvExistencia.ActiveFilterString
            InformeFisico.xrlUsuario.Text = Usuario
            InformeFisico.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))
            InformeFisico.xrpbLogo.Sizing = PictureSizeMode.Stretch
            InformeFisico.xrpbLogo.Image = cargaImagenInforme(ds)
            If InformeFisico.RowCount > 0 Then
                InformeFisico.xlPeriodoBC.Text = RazonSocial
            End If

            Return InformeFisico
        ElseIf OpcionReportesAlmacen = "Existencia a Fecha" Then
            Informe.DataSource = objnFG.Consultas(String.Format("
                            SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
                            WHERE unidadesSaldoFinal > 0 /*ORDER BY IdBodega,CONVERT(INT,LEFT([SubGrupo],2))*/;",
                                                            IdEmpresa,
                                                            IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                                            validaFecha(deFechaInicio, True),
                                                            validaFecha(deFechaFin, False),
                                                            IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")

            Informe.DataSource = gcvExistencia.DataSource

            Informe.xlPeriodoBG.Text = UCase(String.Format("Existencia por Bodega del Inventario al {0}", fechaReporte(deFechaFin)))
            Informe.FilterString = gcvExistencia.ActiveFilterString
            Informe.xrlUsuario.Text = Usuario
            Informe.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))
            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
            Informe.xrpbLogo.Image = cargaImagenInforme(ds)
            If Informe.RowCount > 0 Then
                Informe.xlPeriodoBC.Text = RazonSocial
            End If

            Return Informe
        ElseIf OpcionReportesAlmacen = "Existencia a Fecha Resumida" Then
            InformeResumido.DataSource = gcvExistencia.DataSource

            InformeResumido.xlPeriodoBG.Text = UCase(String.Format("Existencia resumida del Inventario al {0}", fechaReporte(deFechaFin)))
            InformeResumido.FilterString = gcvExistencia.ActiveFilterString
            InformeResumido.xrlUsuario.Text = Usuario
            InformeResumido.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))
            InformeResumido.xrpbLogo.Sizing = PictureSizeMode.Stretch
            InformeResumido.xrpbLogo.Image = cargaImagenInforme(ds)
            If InformeResumido.RowCount > 0 Then
                InformeResumido.xlPeriodoBC.Text = RazonSocial
            End If

            Return InformeResumido
        End If
    End Function

    Private Function CargaMovimientosImprimir(ds As DataSet) As XtraReport
        Dim Informe As New xrResumenMovimientoPeriodo With {
            .DataSource = Nothing
        }
        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If
        'Informe.DataSource = objnFG.Consultas(String.Format("
        '                    SELECT * FROM [dbo].[fExistenciaInventarioxRangoFecha]({1},'{0}','{2}',0,'','','')",
        '                                                    validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "Cat")
        'Informe.DataSource = objnFG.Consultas(String.Format("
        '                    SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaResumido]/*[fExistenciaInventarioxRangoFechaResumen]*/({1},'{0}','{2}',{3},'{4}','','')
        '                    /*ORDER BY IdBodega,Id*/",
        '                                                    validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False), IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue),
        '                                        IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString)), "Cat")

        'Informe.DataSource = objnFG.Consultas(String.Format("
        '                    SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
        '                    ORDER BY IdBodega,CONVERT(INT,LEFT([IdSubGrupo],2));",
        '                                                    IdEmpresa,
        '                                                    IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
        '                                                    validaFecha(deFechaInicio, True),
        '                                                    validaFecha(deFechaFin, False),
        '                                                    IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
        'Informe.xlPeriodoBG.Text = String.Format("Resumen por Bodega del Movimiento del Inventario del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))

        Informe.DataSource = gcvExistencia.DataSource

        Informe.xlPeriodoBG.Text = String.Format("Resumen por Bodega del Movimiento del Inventario del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))
        Informe.FilterString = gcvExistencia.ActiveFilterString
        Informe.xrlUsuario.Text = Usuario
        Informe.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

        Return Informe
    End Function

    Private Function CargaMovimientosImprimirKardex(ds As DataSet) As XtraReport
        Dim Informe As New xrResumenMovimientoPeriodoKardex With {
            .DataSource = Nothing
        }
        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If

        Informe.DataSource = gcvExistencia.DataSource

        Informe.xlPeriodoBG.Text = String.Format("Resumen por Bodega del Kardex del Inventario del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))
        Informe.FilterString = gcvExistencia.ActiveFilterString
        Informe.xrlUsuario.Text = Usuario
        Informe.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

        Return Informe
    End Function

    Private Function CargaUtilidadxProductoxFechaImprimir(ds As DataSet) As XtraReport
        Dim Informe As New xrUtilidadxProductoxFecha With {
            .DataSource = Nothing
        }
        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If
        'Informe.DataSource = objnFG.Consultas(String.Format("
        '                    SELECT * FROM [dbo].[fUtilidadxProductoxFecha]({1},'{0}','{2}',{3},'{4}','','') ORDER BY IdBodega,Id",
        '                                                    validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False), IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue),
        '                                        IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString)), "Cat")
        'Informe.xrlPeriodo.Text = String.Format("Período Correspondiente del: {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))

        Informe.DataSource = gcvExistencia.DataSource

        Informe.xlPeriodoBG.Text = String.Format("Período Correspondiente del: {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))
        Informe.FilterString = gcvExistencia.ActiveFilterString
        Informe.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

        Return Informe
    End Function

    Private Function CargaMovimientosDetalleImprimir(ds As DataSet) As XtraReport
        Dim Informe As New xrResumenMovimientoPeriodoDetalle With {
            .DataSource = Nothing
        }
        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If
        'Informe.DataSource = objnFG.Consultas(String.Format("                      
        '                SELECT *
        '                FROM [dbo].[fExistenciaInventarioxRangoFechaDetalle]({1},'{0}','{2}',{3},'{4}','','') Where 
        '                IdBodega Is Not Null And Documento Is Not Null Order By IdBodega,Id,Fecha,Orden ",
        '                                                    validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False), IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue),
        '                                        IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString)), "Cat")
        'Informe.DataSource = objnFG.Consultas(String.Format("                      
        '                SELECT *
        '                FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientosResumidosOrigen]({0},'{1}','{2}','{3}',{4},'','')
        '                ORDER BY IdBodega,CONVERT(INT,LEFT([IdSubGrupo],2));",
        '                                        IdEmpresa,
        '                                        IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
        '                                        validaFecha(deFechaInicio, True),
        '                                        validaFecha(deFechaFin, False),
        '                                        IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")
        'Informe.xlPeriodoBG.Text = String.Format("Detalle del Movimiento del Inventario del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))

        Informe.DataSource = gcvExistencia.DataSource

        Informe.xlPeriodoBG.Text = String.Format("Detalle del Movimiento del Inventario del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))
        Informe.FilterString = gcvExistencia.ActiveFilterString
        Informe.xrlUsuario.Text = Usuario
        Informe.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

        Return Informe
    End Function

    Private Function CargaMovimientosDetalleImprimirKardex(ds As DataSet) As XtraReport
        Dim Informe As New xrResumenMovimientoPeriodoDetalleKardex With {
            .DataSource = Nothing
        }
        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If

        Informe.DataSource = gcvExistencia.DataSource

        Informe.xlPeriodoBG.Text = String.Format("Detalle del Kardex del Inventario del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))
        Informe.FilterString = gcvExistencia.ActiveFilterString
        Informe.xrlUsuario.Text = Usuario
        Informe.xrlFiltro.Text = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

        Return Informe
    End Function

    Private Function CargaValuacionImprimir(ds As DataSet) As XtraReport
        Dim sFF As String = validaFechaInicialValuacion(deFechaFin, True)
        Dim sFI As String = validaFechaInicialValuacion(deFechaInicio, False)

        Dim Informe As New xrValuacionInventarioAFecha With {
            .DataSource = Nothing
        }
        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If

        'Informe.DataSource = objnFG.Consultas(String.Format("
        '                    SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaResumido]/*[fExistenciaInventarioxRangoFechaResumen]*/({1},'{0}','{2}',{3},'{4}','','')  
        '                    /*WHERE unidadesSaldoFinal > 0*/ ORDER BY IdBodega,Id",
        '                                        sFI,
        '                                        IdEmpresa,
        '                                        sFF,
        '                                        IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue),
        '                                        IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString)), "Cat")

        'Informe.DataSource = objnFG.Consultas(String.Format("
        '                    SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
        '                    WHERE unidadesSaldoFinal >= 0
        '                    ORDER BY IdBodega,CONVERT(INT,LEFT([IdSubGrupo],2));
        '                    /*ORDER BY IdBodega,CONVERT(INT,LEFT([IdSubGrupo],2))*/;",
        '                                                    IdEmpresa,
        '                                                    IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
        '                                                    validaFecha(deFechaInicio, True),
        '                                                    validaFecha(deFechaFin, False),
        '                                                    IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")

        Informe.xlPeriodoBG.Text = String.Format("Al día: {0}", sFF)

        Informe.DataSource = gcvExistencia.DataSource
        Informe.xlPeriodoBG.Text = String.Format("Al día: {0}", sFF)
        Informe.FilterString = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

        Return Informe
    End Function

    Private Function CargaMargenImprimir(ds As DataSet) As XtraReport
        Dim Informe As New xrCostoXfactura With {
            .DataSource = Nothing
        }
        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If

        'Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fMargenUtilidadxFactura({1},'{0}','{2}');",
        '                                        validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "MUxFactura")

        'Informe.xlPeriodoBG.Text = String.Format("Margen de Utilidad del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))

        Informe.DataSource = gcvExistencia.DataSource
        Informe.xlPeriodoBG.Text = String.Format("Margen de Utilidad del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))
        Informe.FilterString = UCase(gcvExistencia.GetFilterDisplayText(gcvExistencia.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

        Return Informe
    End Function

    Private Function CargaUtilidadAnalisisImprimir(ds As DataSet) As XtraReport
        'Dim InformeResumenD As New xrResumenUtilidadDescuentoD
        Dim InformeGeneral As New xrUtilidadxProductoxFechaGeneral
        Dim InformeGeneralResumen As New xrResumenUtilidadDescuentoD
        Dim InformeP000D As New xrUtilidadxProductoxFechaP000D
        Dim InformeP100D As New xrUtilidadxProductoxFechaP100D
        Dim InformePD100D As New xrUtilidadxProductoxFechaPD100D

        Dim Informe As New xrUnificacionUPxP With {
            .DataSource = Nothing
        }

        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If
        'InformeGeneral.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoGeneral({1},'{0}','{2}');",
        '                                        validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "General")

        InformeGeneral.DataSource = objnFG.Consultas(String.Format("EXECUTE spImprimirUtilidadxProductoVendidoGeneral {3},{1},'{0}','{2}';",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False), 1), "General")

        InformeGeneral.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido U$").ToUpper
        InformeGeneral.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper

        InformeGeneral.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeGeneral.xrpbLogo.Image = cargaImagenInforme(ds)
        'If InformeGeneral.RowCount > 0 Then
        InformeGeneral.xlPeriodoBC.Text = RazonSocial.ToUpper
        'End If

        InformeGeneralResumen.DataSource = objnFG.Consultas(String.Format("EXECUTE spImprimirUtilidadResumenxPorcentaje {3},{1},'{0}','{2}';",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False), 1), "GeneralResumen")
        InformeGeneralResumen.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformeGeneralResumen.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeGeneralResumen.xrpbLogo.Image = cargaImagenInforme(ds)
        InformeGeneralResumen.xlPeriodoBC.Text = RazonSocial.ToUpper

        'InformeGeneral.xrsResumenUD.ReportSource = InformeGeneralResumen

        InformeP000D.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoP000D({1},'{0}','{2}');",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "P000D")
        InformeP000D.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido sin Descuento U$").ToUpper
        InformeP000D.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformeP000D.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeP000D.xrpbLogo.Image = cargaImagenInforme(ds)
        InformeP000D.xlPeriodoBC.Text = RazonSocial.ToUpper

        'Informe.xrsrGeneral.ReportSource = InformeGeneral

        'Informe.xrsrP000.ReportSource = InformeP000

        InformeP100D.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoP100D({1},'{0}','{2}');",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "General")
        InformeP100D.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido con Descuento del 100% U$").ToUpper
        InformeP100D.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformeP100D.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeP100D.xrpbLogo.Image = cargaImagenInforme(ds)
        InformeP100D.xlPeriodoBC.Text = RazonSocial.ToUpper

        InformePD100D.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoPD100D({1},'{0}','{2}');",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "General")
        InformePD100D.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido con Descuento diferente del 100% U$").ToUpper
        InformePD100D.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformePD100D.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformePD100D.xrpbLogo.Image = cargaImagenInforme(ds)
        InformePD100D.xlPeriodoBC.Text = RazonSocial.ToUpper

        Informe.xrsrResumenD.ReportSource = InformeGeneralResumen
        Informe.xrsrGeneral.ReportSource = InformeGeneral
        Informe.xrsrP000D.ReportSource = InformeP000D
        Informe.xrsrP100D.ReportSource = InformeP100D
        Informe.xrsrPD100D.ReportSource = InformePD100D

        Return Informe
    End Function

    Private Function CargaUtilidadAnalisisImprimirC(ds As DataSet) As XtraReport
        Dim InformeGeneralC As New xrUtilidadxProductoxFechaGeneralC
        Dim InformeGeneralResumenC As New xrResumenUtilidadDescuentoC
        Dim InformeP000C As New xrUtilidadxProductoxFechaP000C
        Dim InformeP100C As New xrUtilidadxProductoxFechaP100C
        Dim InformePD100C As New xrUtilidadxProductoxFechaPD100C

        Dim Informe As New xrUnificacionUPxPC With {
            .DataSource = Nothing
        }

        If glueBodegas.EditValue = Nothing Then
            glueBodegas.EditValue = -1
        End If
        If glueProductos.EditValue Is Nothing Then
            glueProductos.EditValue = "-1"
        End If
        'InformeGeneral.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoGeneral({1},'{0}','{2}');",
        '                                        validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "General")

        InformeGeneralC.DataSource = objnFG.Consultas(String.Format("EXECUTE spImprimirUtilidadxProductoVendidoGeneral {3},{1},'{0}','{2}';",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False), 0), "General")

        InformeGeneralC.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido C$").ToUpper
        InformeGeneralC.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper

        InformeGeneralC.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeGeneralC.xrpbLogo.Image = cargaImagenInforme(ds)
        InformeGeneralC.xlPeriodoBC.Text = RazonSocial.ToUpper

        InformeGeneralResumenC.DataSource = objnFG.Consultas(String.Format("EXECUTE spImprimirUtilidadResumenxPorcentaje {3},{1},'{0}','{2}';",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False), 0), "GeneralResumen")
        InformeGeneralResumenC.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformeGeneralResumenC.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeGeneralResumenC.xrpbLogo.Image = cargaImagenInforme(ds)
        InformeGeneralResumenC.xlPeriodoBC.Text = RazonSocial.ToUpper

        'InformeGeneralC.xrsResumenUC.ReportSource = InformeGeneralResumenC

        InformeP000C.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoP000C({1},'{0}','{2}');",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "P000D")
        InformeP000C.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido sin Descuento C$").ToUpper
        InformeP000C.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformeP000C.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeP000C.xrpbLogo.Image = cargaImagenInforme(ds)
        InformeP000C.xlPeriodoBC.Text = RazonSocial.ToUpper

        'Informe.xrsrGeneral.ReportSource = InformeGeneral

        'Informe.xrsrP000.ReportSource = InformeP000

        InformeP100C.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoP100C({1},'{0}','{2}');",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "General")
        InformeP100C.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido con Descuento del 100% C$").ToUpper
        InformeP100C.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformeP100C.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformeP100C.xrpbLogo.Image = cargaImagenInforme(ds)
        InformeP100C.xlPeriodoBC.Text = RazonSocial.ToUpper

        InformePD100C.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirUtilidadxProductoVendidoPD100C({1},'{0}','{2}');",
                                                validaFecha(deFechaInicio, True), IdEmpresa, validaFecha(deFechaFin, False)), "General")
        InformePD100C.xlPeriodoBG.Text = String.Format("Reporte de Utilidad por Producto Vendido con Descuento diferente del 100% C$").ToUpper
        InformePD100C.xrlPeriodo.Text = String.Format("Desde el: '{0}' hasta el: '{1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin)).ToUpper
        InformePD100C.xrpbLogo.Sizing = PictureSizeMode.Stretch
        InformePD100C.xrpbLogo.Image = cargaImagenInforme(ds)
        InformePD100C.xlPeriodoBC.Text = RazonSocial.ToUpper

        Informe.xrsrResumenC.ReportSource = InformeGeneralResumenC
        Informe.xrsrGeneralC.ReportSource = InformeGeneralC
        Informe.xrsrP000C.ReportSource = InformeP000C
        Informe.xrsrP100C.ReportSource = InformeP100C
        Informe.xrsrPD100C.ReportSource = InformePD100C

        Return Informe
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
            If gcvExistencia.RowCount > 0 Then
                If UCase(OpcionReportesAlmacen) = "EXISTENCIA A FECHA" Or UCase(OpcionReportesAlmacen) = "EXISTENCIA A FECHA RESUMIDA" Or UCase(OpcionReportesAlmacen) = UCase("Existencia para toma física") Then
                    Informe = CargaExistenciasImprimir(ds)
                ElseIf UCase(OpcionReportesAlmacen) = "VALUACIÓN" Then
                    Informe = CargaValuacionImprimir(ds)
                ElseIf UCase(OpcionReportesAlmacen) = "MOVIMIENTOS" Then
                    Informe = CargaMovimientosImprimir(ds)
                ElseIf UCase(OpcionReportesAlmacen) = "MOVIMIENTOS KARDEX" Then
                    Informe = CargaMovimientosImprimirKardex(ds)
                ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos") Then
                    Informe = CargaMovimientosDetalleImprimir(ds)
                ElseIf UCase(OpcionReportesAlmacen) = UCase("Detalle de Movimientos Kardex") Then
                    Informe = CargaMovimientosDetalleImprimirKardex(ds)
                ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad") Then
                    Informe = CargaMargenImprimir(ds)
                ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto") Then
                    Informe = CargaUtilidadxProductoxFechaImprimir(ds)
                ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto Análisis C$") Then
                    Informe = CargaUtilidadAnalisisImprimirC(ds)
                ElseIf UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto Análisis U$") Then
                    Informe = CargaUtilidadAnalisisImprimir(ds)
                End If
            Else
                MsgBox("No hay datos que imprimir, por favor primero cargue los datos con el botón Buscar y luego imprima o aplique algún filtro", vbOKOnly, "Advertencia")
            End If

            'Dim value As String = cbTipoOperacion.Text

            'If cbTipoOperacion.SelectedIndex <> -1 Then
            '    If value = "Existencia a fecha" Then
            '        Informe = CargaExistenciasImprimir(ds)
            '    ElseIf value = "Reporte de existencia para toma física" Then
            '        Informe = CargaExistenciasImprimir(ds)
            '    ElseIf value = "Valuación" Then
            '        If PermisoAdministrador = False Then
            '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            '            Exit Sub
            '        End If
            '        Informe = CargaValuacionImprimir(ds)
            '    ElseIf value = "Utilidad" Then
            '        If PermisoAdministrador = False Then
            '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            '            Exit Sub
            '        End If
            '        Informe = CargaMargenImprimir(ds)
            '    ElseIf value = "Utilidad por Producto" Then
            '        If PermisoAdministrador = False Then
            '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            '            Exit Sub
            '        End If
            '        Informe = CargaUtilidadxProductoxFechaImprimir(ds)
            '    ElseIf value = "Movimientos" Then
            '        If PermisoAdministrador = False Then
            '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            '            Exit Sub
            '        End If
            '        Informe = CargaMovimientosImprimir(ds)
            '    ElseIf value = "Detalle de Movimiento" Then
            '        If PermisoAdministrador = False Then
            '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            '            Exit Sub
            '        End If
            '        Informe = CargaMovimientosDetalleImprimir(ds)
            '    ElseIf value = "Utilidad por Producto Análisis C$" Then
            '        If PermisoAdministrador = False Then
            '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            '            Exit Sub
            '        End If
            '        Informe = CargaUtilidadAnalisisImprimirC(ds)
            '    ElseIf value = "Utilidad por Producto Análisis U$" Then
            '        If PermisoAdministrador = False Then
            '            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            '            Exit Sub
            '        End If
            '        Informe = CargaUtilidadAnalisisImprimir(ds)
            '    Else
            '        Informe = New xrValuacionAfecha With {
            '            .DataSource = Nothing
            '        }
            '    End If
            'End If

            'If value = "Utilidad por Producto Análisis U$" Or value = "Utilidad por Producto Análisis C$" Then
            If UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto Análisis U$") Or UCase(OpcionReportesAlmacen) = UCase("Utilidad por Producto Análisis C$") Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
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
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub xfUtilidadxProductoAnalisisD_Load(sender As Object, e As EventArgs) Handles Me.Load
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
