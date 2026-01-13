Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Partial Public Class xfInformeAltaBajas
    Dim objnFG As New nFuncionesGenerales
    Public idDepartamento As Integer
    Public departamento As String

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Function validaFecha(fecha As DateEdit, inicio As Boolean) As String
        Dim dt As Date = Date.Now()
        Dim startDt As New Date(dt.Year, dt.Month, 1)
        Dim endDt As New Date(dt.Year, dt.Month, Date.DaysInMonth(dt.Year, dt.Month))

        If (fecha.EditValue = Nothing) Then
            If (inicio) Then
                Return startDt.ToString("yyyyMMdd")
            Else
                Return endDt.ToString("yyyyMMdd")
            End If
        Else
            Return Convert.ToDateTime(fecha.EditValue).ToString("yyyyMMdd")
        End If
    End Function


    Private Sub cargarDatosAlta()
        Try

            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                            select [Nombre Completo],
	                            [No Cedula],
	                            [No INSS],
	                            p.Descripcion as Puesto,
                                [Fecha Ingreso]
                            from dhColaborador c
                            inner join dhPuestos p
	                            on c.IdPuesto = p.IdPuesto
                            where [Fecha Ingreso] between '{0}' and '{1}'
                            and c.id_empresa = {2} and p.id_empresa = {2}", validaFecha(deFechaInicio, True), validaFecha(deFechaFin, False), IdEmpresa), "Cat")
            gcvAltasBajas.Columns.Clear()
            gcAltasBajas.DataSource = ds.Tables(0)
            gcvAltasBajas.BestFitColumns()
            gcvAltasBajas.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub cargarDatosBajas()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                            select [Nombre Completo],
	                            [No Cedula],
	                            [No INSS],
	                            p.Descripcion as Puesto,
                                [Fecha Salida]
                            from dhColaborador c
                            inner join dhPuestos p
	                            on c.IdPuesto = p.IdPuesto
                            where [Fecha Salida] between '{0}' and '{1}'
                            and c.id_empresa = {2} and p.id_empresa = {2}", validaFecha(deFechaInicio, True), validaFecha(deFechaFin, False), IdEmpresa), "Cat")
            gcvAltasBajas.Columns.Clear()
            gcAltasBajas.DataSource = ds.Tables(0)
            gcvAltasBajas.BestFitColumns()
            gcvAltasBajas.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub CargarColaboradores()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT	dc.IdEmpleado,
                                                        dc.[Nombre Completo],
			                                            dc.[No Cedula],
			                                            me.razon_social,
			                                            dc.[No Cuenta],
			                                            dc.Banco,
			                                            CASE WHEN dc.[Salario USD$] = 1
				                                            THEN 'Dólares'
				                                            ELSE 'Córdobas'
			                                            END AS Moneda
	                                            FROM dhColaborador AS dc
	                                            INNER JOIN mseEmpresas AS me ON me.id_empresa = dc.id_empresa
	                                            WHERE dc.id_empresa = {0} AND dc.[Estado Empleado] IN (1,2,3);",
                                                IdEmpresa), "Emp")
            gcvAltasBajas.Columns.Clear()
            gcAltasBajas.DataSource = ds.Tables(0)
            gcvAltasBajas.BestFitColumns()
            gcvAltasBajas.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub CargarColaboradoresActivos()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT	dc.IdEmpleado,
                                                        dc.[Nombre Completo],
			                                            dc.[No Cedula],
			                                            me.razon_social,
			                                            dc.[No Cuenta],
			                                            dc.Banco,
			                                            CASE WHEN dc.[Salario USD$] = 1
				                                            THEN 'Dólares'
				                                            ELSE 'Córdobas'
			                                            END AS Moneda
	                                            FROM dhColaborador AS dc
	                                            INNER JOIN mseEmpresas AS me ON me.id_empresa = dc.id_empresa
	                                            WHERE dc.id_empresa = {0} AND dc.[Estado Empleado] IN (1,2,3);",
                                                IdEmpresa), "Emp")
            gcvAltasBajas.Columns.Clear()
            gcAltasBajas.DataSource = ds.Tables(0)
            gcvAltasBajas.BestFitColumns()
            gcvAltasBajas.OptionsBehavior.Editable = False
        Catch ex As Exception
            MsgBox("Ha ocurrido un error inesperado", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Error")
        End Try
    End Sub

    Private Sub CargarColaboradoresInactivos()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT	dc.IdEmpleado,
                                                        dc.[Nombre Completo],
			                                            dc.[No Cedula],
			                                            me.razon_social,
			                                            dc.[No Cuenta],
			                                            dc.Banco,
			                                            CASE WHEN dc.[Salario USD$] = 1
				                                            THEN 'Dólares'
				                                            ELSE 'Córdobas'
			                                            END AS Moneda
	                                            FROM dhColaborador AS dc
	                                            INNER JOIN mseEmpresas AS me ON me.id_empresa = dc.id_empresa
	                                            WHERE dc.id_empresa = {0} AND dc.[Estado Empleado] NOT IN (1,2,3);",
                                                IdEmpresa), "Emp")
            gcvAltasBajas.Columns.Clear()
            gcAltasBajas.DataSource = ds.Tables(0)
            gcvAltasBajas.BestFitColumns()
            gcvAltasBajas.OptionsBehavior.Editable = False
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
            gcvAltasBajas.PostEditor() 'save the cell value to a data source
            gcvAltasBajas.UpdateCurrentRow() 'update the row and raise the RowUpdated event
            Close()
        End If
    End Sub

    Private Sub cbTipoOperacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTipoOperacion.SelectedIndexChanged
        buscar()
    End Sub

    Private Sub buscar()
        Dim value As String = cbTipoOperacion.Text

        If cbTipoOperacion.SelectedIndex <> -1 Then
            If value = "Altas" Then
                cargarDatosAlta()
                lcFechaFinal.ContentVisible = True
                lcFechaInicial.ContentVisible = True
            ElseIf value = "Bajas" Then
                cargarDatosBajas()
                lcFechaFinal.ContentVisible = True
                lcFechaInicial.ContentVisible = True
            ElseIf value = "Autorización de Pago" Then
                CargarColaboradores()
                lcFechaFinal.ContentVisible = False
                lcFechaInicial.ContentVisible = False
            ElseIf value = "Constancia de Colaborador Activo" Then
                CargarColaboradoresActivos()
                lcFechaFinal.ContentVisible = False
                lcFechaInicial.ContentVisible = True
                lcFechaInicial.Text = "Fecha Constancia"
            ElseIf value = "Constancia de Colaborador Inactivo" Then
                CargarColaboradoresInactivos()
                lcFechaFinal.ContentVisible = False
                lcFechaInicial.ContentVisible = True
                lcFechaInicial.Text = "Fecha Constancia"
            End If
        End If
    End Sub

    Private Sub imprimir()
        Colores = 0
        Dim ds As New DataSet
        Dim Texto As String = String.Empty

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)

        Dim value As String = cbTipoOperacion.Text

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            'Informe.DataSource = Nothing

            If cbTipoOperacion.SelectedIndex <> -1 Then
                If value = "Altas" Then
                    Dim Informe As New xrAltasBajas
                    Informe.DataSource = objnFG.Consultas(String.Format("
                            select [Nombre Completo],
	                            [No Cedula],
	                            [No INSS],
	                            p.Descripcion as Puesto,
                                [Fecha Ingreso] as Fecha
                            from dhColaborador c
                            inner join dhPuestos p
	                            on c.IdPuesto = p.IdPuesto
                            where [Fecha Ingreso] between '{0}' and '{1}'
                            and c.id_empresa = {2} and p.id_empresa = {2}", validaFecha(deFechaInicio, True), validaFecha(deFechaFin, False), IdEmpresa), "Cat")
                    Informe.xlPeriodoBG.Text = "INFORME DE ALTAS DE COLABORADORES"
                    Informe.xrlFecha.Text = "Fecha Alta"
                    Informe.xrlRangoFecha.Text = String.Format("Período del {0} al {1}",
                                                               Format(deFechaInicio.EditValue, "dd/MM/yyyy"),
                                                               Format(deFechaFin.EditValue, "dd/MM/yyyy"))
                    Informe.xrlConteo.Text = "Total de Altas:"

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.xlPeriodoBC.Text = RazonSocial
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                ElseIf value = "Bajas" Then
                    Dim Informe As New xrAltasBajas
                    Informe.DataSource = objnFG.Consultas(String.Format("
                            select [Nombre Completo],
	                            [No Cedula],
	                            [No INSS],
	                            p.Descripcion as Puesto,
                                [Fecha Salida] as Fecha
                            from dhColaborador c
                            inner join dhPuestos p
	                            on c.IdPuesto = p.IdPuesto
                            where [Fecha Salida] between '{0}' and '{1}'
                            and c.id_empresa = {2} and p.id_empresa = {2}", validaFecha(deFechaInicio, True), validaFecha(deFechaFin, False), IdEmpresa), "Cat")
                    Informe.xlPeriodoBG.Text = "INFORME DE BAJAS DE COLABORADORES"
                    Informe.xrlFecha.Text = "Fecha Baja"
                    Informe.xrlRangoFecha.Text = String.Format("Período del {0} al {1}",
                                                               Format(deFechaInicio.EditValue, "dd/MM/yyyy"),
                                                               Format(deFechaFin.EditValue, "dd/MM/yyyy"))
                    Informe.xrlConteo.Text = "Total de Bajas:"

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.xlPeriodoBC.Text = RazonSocial
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                ElseIf value = "Autorización de Pago" Then
                    Dim Informe = New xrAutorizacionPago
                    Dim dt As New DataSet

                    Texto = Informe.XrRichText1.Rtf

                    dt = objnFG.Consultas(String.Format("
                            Select * From dbo.fImprimirAutorizacionPago({0},{1});", IdEmpresa, gcvAltasBajas.GetFocusedRowCellValue("IdEmpleado")), "Cat")

                    If dt.Tables(0).Rows.Count > 0 Then
                        Dim Reporte As New xfReportes

                        Texto = Replace(Texto, "[Nombre Completo]", dt.Tables(0).Rows(0).Item(0))
                        Texto = Replace(Texto, "[Cedula]", dt.Tables(0).Rows(0).Item(1))
                        Texto = Replace(Texto, "[Razon Social]", dt.Tables(0).Rows(0).Item(2))
                        Texto = Replace(Texto, "[Puesto]", dt.Tables(0).Rows(0).Item(7))
                        Texto = Replace(Texto, "[No Cuenta]", dt.Tables(0).Rows(0).Item(3))
                        Texto = Replace(Texto, "[Moneda]", dt.Tables(0).Rows(0).Item(5))
                        Texto = Replace(Texto, "[Banco]", IIf(IsDBNull(dt.Tables(0).Rows(0).Item(4)), "", dt.Tables(0).Rows(0).Item(4)))

                        Informe.XrRichText1.Rtf = Texto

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
                ElseIf value = "Constancia de Colaborador Activo" Then
                    Dim Informe = New xrConstanciaEmpleadoActivo
                    Dim dt As New DataSet

                    Texto = Informe.XrRichText1.Rtf

                    dt = objnFG.Consultas(String.Format("
                            Select * From dbo.fImprimirConstanciaEmpleadoActivo({0},{1},'{2}');",
                                                        IdEmpresa, gcvAltasBajas.GetFocusedRowCellValue("IdEmpleado"),
                                                        deFechaInicio.EditValue), "Cat")

                    If dt.Tables(0).Rows.Count > 0 Then
                        Dim Reporte As New xfReportes

                        Texto = Replace(Texto, "[Razon Social]", dt.Tables(0).Rows(0).Item("razon_social"))
                        Texto = Replace(Texto, "[Nombre Completo]", dt.Tables(0).Rows(0).Item("Nombre Completo"))
                        Texto = Replace(Texto, "[Fecha Larga]", dt.Tables(0).Rows(0).Item("Fecha Larga"))
                        Texto = Replace(Texto, "[Cargo]", dt.Tables(0).Rows(0).Item("Cargo"))
                        Texto = Replace(Texto, "[Salario Letras]", dt.Tables(0).Rows(0).Item("Salario Letras"))
                        Texto = Replace(Texto, "[INSS]", dt.Tables(0).Rows(0).Item("INSS"))
                        Texto = Replace(Texto, "[IdEmpleado]", dt.Tables(0).Rows(0).Item("IdEmpleado"))
                        Texto = Replace(Texto, "[Cedula]", dt.Tables(0).Rows(0).Item("Cedula"))
                        Texto = Replace(Texto, "[Dia Letras]", dt.Tables(0).Rows(0).Item("Dia Letras"))
                        Texto = Replace(Texto, "[Nombre Mes]", dt.Tables(0).Rows(0).Item("Nombre Mes"))
                        Texto = Replace(Texto, "[Ano]", dt.Tables(0).Rows(0).Item("Ano"))


                        Informe.XrRichText1.Rtf = Texto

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
                ElseIf value = "Constancia de Colaborador Inactivo" Then
                    Dim Informe = New xrConstanciaEmpleadoInactivo
                    Dim dt As New DataSet

                    Texto = Informe.XrRichText1.Rtf

                    dt = objnFG.Consultas(String.Format("
                            Select * From dbo.fImprimirConstanciaEmpleadoInactivo({0},{1},'{2}');",
                                                        IdEmpresa, gcvAltasBajas.GetFocusedRowCellValue("IdEmpleado"),
                                                        deFechaInicio.EditValue), "Cat")

                    If dt.Tables(0).Rows.Count > 0 Then
                        Dim Reporte As New xfReportes

                        Texto = Replace(Texto, "[Razon Social]", dt.Tables(0).Rows(0).Item("razon_social"))
                        Texto = Replace(Texto, "[Nombre Completo]", dt.Tables(0).Rows(0).Item("Nombre Completo"))
                        Texto = Replace(Texto, "[Fecha Larga Ingreso]", dt.Tables(0).Rows(0).Item("Fecha Larga Ingreso"))
                        Texto = Replace(Texto, "[Fecha Larga Salida]", dt.Tables(0).Rows(0).Item("Fecha Larga Salida"))
                        Texto = Replace(Texto, "[Cargo]", dt.Tables(0).Rows(0).Item("Cargo"))
                        Texto = Replace(Texto, "[Salario Letras]", dt.Tables(0).Rows(0).Item("Salario Letras"))
                        Texto = Replace(Texto, "[INSS]", dt.Tables(0).Rows(0).Item("INSS"))
                        Texto = Replace(Texto, "[IdEmpleado]", dt.Tables(0).Rows(0).Item("IdEmpleado"))
                        Texto = Replace(Texto, "[Cedula]", dt.Tables(0).Rows(0).Item("Cedula"))
                        Texto = Replace(Texto, "[Dia Letras]", dt.Tables(0).Rows(0).Item("Dia Letras"))
                        Texto = Replace(Texto, "[Nombre Mes]", dt.Tables(0).Rows(0).Item("Nombre Mes"))
                        Texto = Replace(Texto, "[Ano]", dt.Tables(0).Rows(0).Item("Ano"))


                        Informe.XrRichText1.Rtf = Texto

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
                ElseIf value = "Reporte de Colaboradores Activos" Then
                    Dim Informe As New xrReporteColaboradoresActivos

                    Informe.DataSource = objnFG.Consultas(String.Format("
                            SELECT	*
                            FROM dbo.fImprimirConstanciaEmpleadoActivo({1},0,'{0}') AS ficea;",
                                validaFecha(deFechaFin, False),
                                IdEmpresa), "Cat")
                    Informe.xlPeriodoBG.Text = "REPORTE DE COLABORADORES ACTIVOS"
                    'Informe.xrlFecha.Text = "Fecha Alta"
                    'Informe.xrlRangoFecha.Text = String.Format("Período del {0} al {1}",
                    '                                           Format(deFechaInicio.EditValue, "dd/MM/yyyy"),
                    '                                           Format(deFechaFin.EditValue, "dd/MM/yyyy"))
                    'Informe.xrlConteo.Text = "Conteo general de acciones:"
                    'Informe.xrlConteoGrupo.Text = "Conteo de acciones por tipo:"

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.XrLabel1.Text = RazonSocial
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                ElseIf value = "Reporte de Colaboradores Inactivos" Then
                    Dim Informe As New xrReporteColaboradoresInactivos

                    Informe.DataSource = objnFG.Consultas(String.Format("
                            SELECT	*
                            FROM dbo.fImprimirConstanciaEmpleadoInactivo({1},0,'{0}') AS ficea;",
                                validaFecha(deFechaFin, False),
                                IdEmpresa), "Cat")
                    Informe.xlPeriodoBG.Text = "REPORTE DE COLABORADORES INACTIVOS"
                    'Informe.xrlFecha.Text = "Fecha Alta"
                    'Informe.xrlRangoFecha.Text = String.Format("Período del {0} al {1}",
                    '                                           Format(deFechaInicio.EditValue, "dd/MM/yyyy"),
                    '                                           Format(deFechaFin.EditValue, "dd/MM/yyyy"))
                    'Informe.xrlConteo.Text = "Conteo general de acciones:"
                    'Informe.xrlConteoGrupo.Text = "Conteo de acciones por tipo:"

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.XrLabel1.Text = RazonSocial
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                ElseIf value = "Acciones de Personal" Then
                    Dim Informe As New xrAccionesPersonal
                    Informe.DataSource = objnFG.Consultas(String.Format("
                            SELECT	dap.IdAP, 
		                            dap.IdEmpleado, 
		                            dc.[Nombre Completo],
		                            dap.IdTA, 
		                            dta.Descripcion,
		                            dta.Clasificacion,
		                            dap.[Fecha Accion],
      	                            COALESCE(dap.Cantidad,0) AS Cantidad, 
      	                            COALESCE(dap.Monto,0) AS Monto, 
      	                            dap.Comentarios, 
      	                            COALESCE(dap.Aprobada,0) AS Aprobada
                            FROM dhAccionesPersonal AS dap
                            INNER JOIN dhColaborador AS dc ON 
	                            dc.id_empresa = dap.id_empresa AND 
	                            dc.IdEmpleado = dap.IdEmpleado
                            INNER JOIN dhTipoAP AS dta ON 
	                            dap.id_empresa = dta.id_empresa AND
	                            dap.IdTA = dta.IdTA
                            WHERE dap.id_empresa = {2} AND 
                            dap.[Fecha Accion] BETWEEN '{0}' AND '{1}'
                            ORDER BY dap.[Fecha Accion];",
                                validaFecha(deFechaInicio, True),
                                validaFecha(deFechaFin, False),
                                IdEmpresa), "Cat")
                    Informe.xlPeriodoBG.Text = "INFORME DE ACCIONES DE PERSONAL"
                    'Informe.xrlFecha.Text = "Fecha Alta"
                    Informe.xrlRangoFecha.Text = String.Format("Período del {0} al {1}",
                                                               Format(deFechaInicio.EditValue, "dd/MM/yyyy"),
                                                               Format(deFechaFin.EditValue, "dd/MM/yyyy"))
                    Informe.xrlConteo.Text = "Conteo general de acciones:"
                    Informe.xrlConteoGrupo.Text = "Conteo de acciones por tipo:"

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.xlPeriodoBC.Text = RazonSocial
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                End If
            End If
            CargarFechas(2, deFechaInicio.EditValue, deFechaFin.EditValue, True)
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub xfInformeAltaBajas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarFechas(2, deFechaInicio.EditValue, deFechaFin.EditValue, False)
    End Sub
End Class
