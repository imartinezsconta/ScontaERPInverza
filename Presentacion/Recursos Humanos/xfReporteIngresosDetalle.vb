Imports System.IO
Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfReporteIngresosDetalle
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))
    End Sub

    Private Sub CargarProductos()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdIngreso,
                                                    Descripcion,
                                                    Activo,
                                                    [Sujeto INSS],
                                                    [Sujeto IR] 
                                             From dhIngresos 
                                             Where id_empresa = {0}", IdEmpresa), "Ingresos")
        gluevIngresos.Columns.Clear()
        glueIngresos.Properties.DataSource = ds.Tables(0)
        glueIngresos.Properties.ValueMember = "IdIngreso"
        glueIngresos.Properties.DisplayMember = "Descripcion"
        gluevIngresos.OptionsView.ColumnAutoWidth = False
        gluevIngresos.BestFitColumns()
        glueIngresos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfReporteIngresosDetalle_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarAP()
            CargarProductos()
            glueIngresos.EditValue = -1
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            ceDepartamento.Checked = False

            With Me.glueIngresos.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrInformeDetalleIngresos With {.DataSource = Nothing}
                    Dim IngresosxDpto As New xrIngresosxDepartamento With {.DataSource = Nothing}

                    Dim IdIngreso As Integer = glueIngresos.EditValue

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    ModuloAccesado = 2
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

                    If ceDepartamento.Checked = False Then
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirIngresosRH({0},'{1}','{2}',{3})", IdEmpresa, Fi, Ff, IdIngreso), "Entradas")

                        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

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
                            Informe.xrPeriodo.Text = "Período comprendido entre el: " & Format(deFI.EditValue, "dd/MM/yyyy") & " al: " & Format(deFF.EditValue, "dd/MM/yyyy")
                            Informe.xrRazonSocial.Text = RazonSocial
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.ShowDialog()
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Else
                        IngresosxDpto.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirHorasExtrasxDepartamento({0},'{1}','{2}',{3})", IdEmpresa, Fi, Ff, IdIngreso), "IngresosxDpto")

                        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                            IngresosxDpto.xrLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                IngresosxDpto.xrLogo.Sizing = PictureSizeMode.Stretch
                                IngresosxDpto.xrLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        If IngresosxDpto.RowCount > 0 Then
                            Dim Reporte As New xfReportes
                            IngresosxDpto.Margins = Margenes
                            IngresosxDpto.xrTitulo.Text = glueIngresos.GetSelectedDataRow("Descripcion") & " por Departamento"
                            IngresosxDpto.xrPeriodo.Text = "Período comprendido entre el: " & Format(deFI.EditValue, "dd/MM/yyyy") & " al: " & Format(deFF.EditValue, "dd/MM/yyyy")
                            IngresosxDpto.xrRazonSocial.Text = RazonSocial
                            Reporte.PrintControl1.PrintingSystem = IngresosxDpto.PrintingSystem
                            IngresosxDpto.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.ShowDialog()
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueIngresos_Paint(sender As Object, e As PaintEventArgs) Handles glueIngresos.Paint
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
