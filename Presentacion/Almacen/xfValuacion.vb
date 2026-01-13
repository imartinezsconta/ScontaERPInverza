Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports.UI
Imports Negocio

Partial Public Class xfValuacion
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

    Private Sub cargarValuacion()
        Try
            Dim sFF As String = validaFechaInicialValuacion(deFechaInicio, True)
            Dim sFI As String = validaFechaInicialValuacion(deFechaInicio, False)

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                            SELECT * FROM [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({0},'{1}','{2}','{3}',{4},'','')
                            --WHERE unidadesSaldoFinal <> 0 And montoSaldoFinal <> 0 
                            ORDER BY IdBodega,CONVERT(INT,LEFT([IdSubGrupo],2));",
                                IdEmpresa,
                                IIf(glueProductos.EditValue.ToString = "-1", "", glueProductos.EditValue.ToString),
                                validaFecha(deFechaInicio, True),
                                validaFecha(deFechaFin, False),
                                IIf(glueBodegas.EditValue = -1, 0, glueBodegas.EditValue)), "Cat")

            gcvValuacion.Columns.Clear()
            gcValuacion.DataSource = ds.Tables(0)
            gcvValuacion.OptionsView.ColumnAutoWidth = False
            gcvValuacion.BestFitColumns()
            gcvValuacion.OptionsBehavior.Editable = False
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
            gcvValuacion.PostEditor() 'save the cell value to a data source
            gcvValuacion.UpdateCurrentRow() 'update the row and raise the RowUpdated event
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
        cargarValuacion()
    End Sub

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

        Informe.DataSource = gcvValuacion.DataSource

        Informe.xlPeriodoBG.Text = String.Format("Al día: {0}", sFF)
        Informe.FilterString = gcvValuacion.ActiveFilterString
        Informe.xrlFiltro.Text = UCase(gcvValuacion.GetFilterDisplayText(gcvValuacion.ActiveFilter))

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

        Informe.DataSource = gcvValuacion.DataSource
        Informe.xlPeriodoBG.Text = String.Format("Margen de Utilidad del {0} al {1}", fechaReporte(deFechaInicio), fechaReporte(deFechaFin))
        Informe.FilterString = UCase(gcvValuacion.GetFilterDisplayText(gcvValuacion.ActiveFilter))

        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        Informe.xrpbLogo.Image = cargaImagenInforme(ds)
        If Informe.RowCount > 0 Then
            Informe.xlPeriodoBC.Text = RazonSocial
        End If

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
            If gcvValuacion.RowCount > 0 Then
                Informe = CargaValuacionImprimir(ds)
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

    Private Sub xfValuacion_Load(sender As Object, e As EventArgs) Handles Me.Load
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
