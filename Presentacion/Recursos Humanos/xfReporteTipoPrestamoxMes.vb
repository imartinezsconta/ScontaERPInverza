Imports System.IO
Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfReporteTipoPrestamoxMes
    Dim objnFG As New nFuncionesGenerales

    Private Sub xfReporteTipoPrestamoxMes_Load(sender As Object, e As EventArgs) Handles Me.Load
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        seAno.EditValue = Year(Now)
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim dl As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim Fi As Date
            Dim Ff As Date

            Select Case cbeMeses.Text
                Case "ENERO"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "01", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "FEBRERO"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "02", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "MARZO"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "03", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "ABRIL"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "04", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "MAYO"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "05", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "JUNIO"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "06", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "JULIO"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "07", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "AGOSTO"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "08", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "SEPTIEMBRE"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "09", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "OCTUBRE"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "10", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "NOVIEMBRE"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "11", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
                Case "DICIEMBRE"
                    Fi = String.Format("{0}/{1}/{2}", Format(seAno.EditValue, "0000"), "12", "01")
                    Ff = Fi.AddMonths(1).AddDays(-1)
            End Select

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(40, 40, 40, 40)
                    Dim InformeG As New xrTipoPrestamoMensual With {.DataSource = Nothing}
                    Dim InformeC As New xrTipoPrestamoxMesC With {.DataSource = Nothing}
                    Dim InformeQ As New xrTipoPrestamoxMesQ With {.DataSource = Nothing}
                    Dim InformeM As New xrTipoPrestamoxMesM With {.DataSource = Nothing}

                    Dim Reporte As New xfReportes

                    dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    ds = objnFG.Consultas(String.Format("Execute spInformexTipoPrestamoxMesC {0},'{1}','{2}';", IdEmpresa, Fi, Ff), "TPM")

                    If ds Is Nothing Then
                        InformeG.xrsrTipoPrestamoC.Visible = False
                        InformeC.Visible = False
                    Else
                        If ds.Tables(0).Rows.Count = 0 Then
                            InformeG.xrsrTipoPrestamoC.Visible = False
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
                            InformeC.xrPeriodo.Text = "Período comprendido entre el: " & Format(Fi, "dd/MM/yyyy") & " al: " & Format(Ff, "dd/MM/yyyy")
                            InformeC.xrRazonSocial.Text = RazonSocial

                            InformeC.DataSource = ds
                            InformeG.xrsrTipoPrestamoC.ReportSource = InformeC
                        End If
                    End If

                    ds = objnFG.Consultas(String.Format("Execute spInformexTipoPrestamoxMesQ {0},'{1}','{2}';", IdEmpresa, Fi, Ff), "TPM")

                    If ds Is Nothing Then
                        InformeG.xrsrTipoPrestamoQ.Visible = False
                        InformeQ.Visible = False
                    Else
                        If ds.Tables(0).Rows.Count = 0 Then
                            InformeG.xrsrTipoPrestamoQ.Visible = False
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
                            InformeQ.xrPeriodo.Text = "Período comprendido entre el: " & Format(Fi, "dd/MM/yyyy") & " al: " & Format(Ff, "dd/MM/yyyy")
                            InformeQ.xrRazonSocial.Text = RazonSocial

                            InformeQ.DataSource = ds
                            InformeG.xrsrTipoPrestamoQ.ReportSource = InformeQ
                        End If
                    End If

                    ds = objnFG.Consultas(String.Format("Execute spInformexTipoPrestamoxMes {0},'{1}','{2}';", IdEmpresa, Fi, Ff), "TPM")

                    If ds Is Nothing Then
                        InformeG.xrsrTipoPrestamoM.Visible = False
                        InformeM.Visible = False
                    Else
                        If ds.Tables(0).Rows.Count = 0 Then
                            InformeG.xrsrTipoPrestamoM.Visible = False
                            InformeM.Visible = False
                        Else
                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                InformeM.xrLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    InformeM.xrLogo.Sizing = PictureSizeMode.Stretch
                                    InformeM.xrLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            InformeM.DataSource = ds
                            InformeM.Margins = Margenes
                            InformeM.xrPeriodo.Text = "Período comprendido entre el: " & Format(Fi, "dd/MM/yyyy") & " al: " & Format(Ff, "dd/MM/yyyy")
                            InformeM.xrRazonSocial.Text = RazonSocial

                            InformeM.DataSource = ds
                            InformeG.xrsrTipoPrestamoM.ReportSource = InformeM
                        End If
                    End If

                    Reporte.PrintControl1.PrintingSystem = InformeG.PrintingSystem
                    InformeG.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.ShowDialog()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueIngresos_Paint(sender As Object, e As PaintEventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
