Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Partial Public Class xfdhControlVacaciones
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
	                                            WHERE dc.id_empresa = {0} AND (dc.[Fecha Salida] IS NULL OR dc.[Fecha Salida] >= '{1}') /*dc.[Estado Empleado] IN (1,2,3)*/;",
                                                IdEmpresa, Format(deFechaFin.EditValue, "yyyy/MM/dd")), "Emp")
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
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Impresión Global") Then
            imprimirGlobal()
        Else
            gcvAltasBajas.PostEditor() 'save the cell value to a data source
            gcvAltasBajas.UpdateCurrentRow() 'update the row and raise the RowUpdated event
            Close()
        End If
    End Sub

    Private Sub cbTipoOperacion_SelectedIndexChanged(sender As Object, e As EventArgs)
        buscar()
    End Sub

    Private Sub buscar()
        'Dim value As String = cbTipoOperacion.Text

        'CargarColaboradoresActivos()
        CargarColaboradores()
        lcFechaFinal.ContentVisible = True
        lcFechaInicial.ContentVisible = True
        'lcFechaInicial.Text = "Fecha Constancia"
    End Sub

    Private Sub imprimir()
        Colores = 0
        Dim ds As New DataSet
        Dim Texto As String = String.Empty

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            'Informe.DataSource = Nothing

            Dim Informe = New xrControlVacaciones
            Dim dt As New DataSet

            'Texto = Informe.XrRichText1.Rtf

            dt = objnFG.Consultas(String.Format("
                            SELECT * FROM dbo.fImprimirControlVacaciones({0},'{1}','{2}',{3}) 
                            Order By Convert(Date,Fecha)",
                                                        IdEmpresa,
                                                        Format(deFechaInicio.EditValue, "yyyy/MM/dd"),
                                                        Format(deFechaFin.EditValue, "yyyy/MM/dd"),
                                                        gcvAltasBajas.GetFocusedRowCellValue("IdEmpleado")), "Cat")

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

            If dt.Tables(0).Rows.Count > 0 Then
                Dim Reporte As New xfReportes

                Informe.DataSource = dt.Tables(0)
                Informe.xrRazonSocial.Text = RazonSocial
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

    Private Sub imprimirGlobal()
        Colores = 0
        Dim ds As New DataSet
        Dim Texto As String = String.Empty

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(35, 35, 35, 35)

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            Dim Informe = New xrControlVacacionesGlobales
            Dim dt As New DataSet

            dt = objnFG.Consultas(String.Format("
                            SELECT * FROM dbo.fImprimirControlVacacionesGlobales({0},'{1}','{2}')",
                                                        IdEmpresa, Format(deFechaInicio.EditValue, "yyyy/MM/dd"),
                                                        Format(deFechaFin.EditValue, "yyyy/MM/dd")), "Cat")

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

            If dt.Tables(0).Rows.Count > 0 Then
                Dim Reporte As New xfReportes

                Informe.DataSource = dt.Tables(0)
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xrPeriodo.Text = String.Format("Período comprendido entre el {0} y el {1}",
                                                       deFechaInicio.EditValue,
                                                       deFechaFin.EditValue)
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

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub xfdhControlVacaciones_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            ModuloAccesado = 2
            CargarFechas(ModuloAccesado, deFechaInicio.EditValue, deFechaFin.EditValue, False)
            CargarColaboradores()

            With Me.glueCC
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
