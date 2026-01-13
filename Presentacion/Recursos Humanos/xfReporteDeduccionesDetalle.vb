Imports System.IO
Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfReporteDeduccionesDetalle
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))
    End Sub

    Private Sub CargarProductos()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdDeduccion,
                                                    Descripcion,
                                                    Activa,
                                                    Proporcion,
                                                    [Antes INSS],
                                                    [Afecta Aguinaldo],
                                                    [Carga Masiva],
                                                    Clasificacion 
                                            From dhDeducciones 
                                            Where id_empresa = {0}", IdEmpresa), "Deducciones")
        gluevIngresos.Columns.Clear()
        glueIngresos.Properties.DataSource = ds.Tables(0)
        glueIngresos.Properties.ValueMember = "IdDeduccion"
        glueIngresos.Properties.DisplayMember = "Descripcion"
        gluevIngresos.OptionsView.ColumnAutoWidth = False
        gluevIngresos.BestFitColumns()
        glueIngresos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfReporteDeduccionesDetalle_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarAP()
            CargarProductos()
            glueIngresos.EditValue = -1
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial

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
            Dim dl As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrInformeDetalleDeducciones With {.DataSource = Nothing}
                    Dim DeduccionesxMes As New xrInformeDetalleDeducciones With {.DataSource = Nothing}

                    Dim InformeG As New xrIngresosxMes
                    Dim InformeQ As New xrIngresosxMesQ With {.DataSource = Nothing}
                    Dim InformeC As New xrIngresosxMesC With {.DataSource = Nothing}
                    Dim informeM As New xrIngresosxMesM With {.DataSource = Nothing}

                    Dim Reporte As New xfReportes

                    Dim IdDeduccion As Integer = glueIngresos.EditValue

                    Dim Fi As Date = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As Date = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    ModuloAccesado = 2
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

                    dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    If ceMensual.Checked = False Then
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirDeduccionesRH({0},'{1}','{2}',{3})", IdEmpresa, Fi, Ff, IdDeduccion), "Entradas")

                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            Informe.xrLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xrLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        If Informe.RowCount > 0 Then
                            'Dim Reporte As New xfReportes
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
                        ds = objnFG.Consultas(String.Format("Execute spInformexTipoDeduccionxMesC {0},'{1}','{2}',{3};", IdEmpresa, Fi, Ff, IdDeduccion), "TPM")

                        If ds Is Nothing Then
                            InformeG.xrsrIngresosxMesC.Visible = False
                            InformeC.Visible = False
                        Else
                            If ds.Tables(0).Rows.Count = 0 Then
                                InformeG.xrsrIngresosxMesC.Visible = False
                                InformeC.Visible = False
                            Else
                                If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                    InformeC.xrLogo.Image = Nothing
                                Else
                                    Dim Img() As Byte = Nothing
                                    Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                    Try
                                        Dim ms As New MemoryStream(Img)
                                        InformeC.xrLogo.Sizing = PictureSizeMode.Stretch
                                        InformeC.xrLogo.Image = Image.FromStream(ms)
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                    End Try
                                End If

                                InformeC.DataSource = ds
                                InformeC.Margins = Margenes
                                InformeC.xrTitulo.Text = "Deducción: " & glueIngresos.GetSelectedDataRow("Descripcion") & ", por Mes"
                                InformeC.xrPeriodo.Text = "Período comprendido entre el: " & Format(Fi, "dd/MM/yyyy") & " al: " & Format(Ff, "dd/MM/yyyy")
                                InformeC.xrRazonSocial.Text = RazonSocial

                                InformeC.DataSource = ds
                                InformeG.xrsrIngresosxMesC.ReportSource = InformeC
                            End If
                        End If

                        ds = objnFG.Consultas(String.Format("Execute spInformexTipoDeduccionxMesQ {0},'{1}','{2}',{3};", IdEmpresa, Fi, Ff, IdDeduccion), "TPM")

                        If ds Is Nothing Then
                            InformeG.xrsrIngresosxMesQ.Visible = False
                            InformeQ.Visible = False
                        Else
                            If ds.Tables(0).Rows.Count = 0 Then
                                InformeG.xrsrIngresosxMesQ.Visible = False
                                InformeQ.Visible = False
                            Else
                                If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                    InformeQ.xrLogo.Image = Nothing
                                Else
                                    Dim Img() As Byte = Nothing
                                    Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                    Try
                                        Dim ms As New MemoryStream(Img)
                                        InformeQ.xrLogo.Sizing = PictureSizeMode.Stretch
                                        InformeQ.xrLogo.Image = Image.FromStream(ms)
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                    End Try
                                End If

                                InformeQ.DataSource = ds
                                InformeQ.Margins = Margenes
                                InformeQ.xrTitulo.Text = "Deducción: " & glueIngresos.GetSelectedDataRow("Descripcion") & ", por Mes"
                                InformeQ.xrPeriodo.Text = "Período comprendido entre el: " & Format(Fi, "dd/MM/yyyy") & " al: " & Format(Ff, "dd/MM/yyyy")
                                InformeQ.xrRazonSocial.Text = RazonSocial

                                InformeQ.DataSource = ds
                                InformeG.xrsrIngresosxMesQ.ReportSource = InformeQ
                            End If
                        End If

                        ds = objnFG.Consultas(String.Format("Execute spInformexTipoPrestamoxMes {0},'{1}','{2}';", IdEmpresa, Fi, Ff), "TPM")

                        If ds Is Nothing Then
                            InformeG.xrsrIngresosxMesM.Visible = False
                            informeM.Visible = False
                        Else
                            If ds.Tables(0).Rows.Count = 0 Then
                                InformeG.xrsrIngresosxMesM.Visible = False
                                informeM.Visible = False
                            Else
                                If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                    informeM.xrLogo.Image = Nothing
                                Else
                                    Dim Img() As Byte = Nothing
                                    Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                    Try
                                        Dim ms As New MemoryStream(Img)
                                        informeM.xrLogo.Sizing = PictureSizeMode.Stretch
                                        informeM.xrLogo.Image = Image.FromStream(ms)
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                    End Try
                                End If

                                informeM.DataSource = ds
                                informeM.Margins = Margenes
                                informeM.xrTitulo.Text = "Deducción: " & glueIngresos.GetSelectedDataRow("Descripcion") & ", por Mes"
                                informeM.xrPeriodo.Text = "Período comprendido entre el: " & Format(Fi, "dd/MM/yyyy") & " al: " & Format(Ff, "dd/MM/yyyy")
                                informeM.xrRazonSocial.Text = RazonSocial

                                informeM.DataSource = ds
                                InformeG.xrsrIngresosxMesM.ReportSource = informeM
                            End If
                        End If

                        Reporte.PrintControl1.PrintingSystem = InformeG.PrintingSystem
                        InformeG.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueIngresos_Popup(sender As Object, e As EventArgs) Handles glueIngresos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
