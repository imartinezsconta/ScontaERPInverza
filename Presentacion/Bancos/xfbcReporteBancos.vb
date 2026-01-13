Imports DevExpress.Utils
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfbcReporteBancos
    Dim objnFG As New nFuncionesGenerales
    Dim objnAC As New nAsientos

    Private Sub xfbcReporteBancos_Load(sender As Object, e As EventArgs) Handles Me.Load
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        deFI.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim Fi As String
                    Dim Ff As String
                    Dim TC As Double = objnFG.BuscarTC(Format(deFF.EditValue, "yyyy/MM/dd"))

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 30, 30)
                    Dim strFechaFinal As String
                    Dim strFechaInicial As String

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    Try
                        Select Case rgOpciones.SelectedIndex
                            Case 0
                                Dim Informe As New xrDisponibilidadBancaria With {.DataSource = Nothing}
                                Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vDisponibilidadBancaria WHERE id_empresa = {0} And Fecha Between '{1}' And '{2}'",
                                                            IdEmpresa, Fi, Ff), "DB")
                                strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                strFechaInicial = Trim(Mid(Format(deFI.EditValue, "D").ToString, Format(deFI.EditValue, "D").ToString.IndexOf(",") + 2))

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

                                    Informe.xrPeriodo.Text = String.Format("DEL: {0} AL: {1}", UCase(strFechaInicial), UCase(strFechaFinal))
                                    Informe.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    DialogodeEspera.Close()
                                    Reporte.Show()
                                Else
                                    DialogodeEspera.Close()
                                    MsgBox("No hay datos que imprimir")
                                End If
                            Case 1
                                Dim Informe As New xrConciliacionBancaria With {.DataSource = Nothing}
                                Dim dt As New DataSet

                                Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fConciliacionBancaria({0},'{1}','{2}') ORDER BY IdBanco,IdCuenta,NoCuenta",
                                                            IdEmpresa, Fi, Ff), "RCB")

                                dt = objnFG.Consultas(String.Format("Select Coalesce([Elaborado Por],''),
                                                                            Coalesce([Elaborado Cargo],'')
                                                                    From mseFirmas
                                                                    Where id_empresa = {0} And IdModulo = 3;", IdEmpresa), "Consulta")

                                strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                strFechaInicial = Trim(Mid(Format(deFI.EditValue, "D").ToString, Format(deFI.EditValue, "D").ToString.IndexOf(",") + 2))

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

                                    Informe.xrPeriodo.Text = String.Format("DEL: {0} AL: {1}", UCase(strFechaInicial), UCase(strFechaFinal))

                                    If dt.Tables(0).Rows.Count > 0 Then
                                        Informe.xrlRotulo.Text = dt.Tables(0).Rows(0).Item(0)
                                        Informe.xrlRotuloCargo.Text = dt.Tables(0).Rows(0).Item(1)
                                    Else
                                        Informe.xrlRotulo.Text = ""
                                        Informe.xrlRotuloCargo.Text = ""
                                    End If

                                    Informe.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    DialogodeEspera.Close()
                                    Reporte.Show()
                                Else
                                    DialogodeEspera.Close()
                                    MsgBox("No hay datos que imprimir")
                                End If
                            Case 2
                                Dim Informe As New xrEstadodeCuentaBancario With {.DataSource = Nothing}
                                Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fEstadoCuentaBancario({0},'{1}','{2}') 
                                                                                     ORDER BY IdBanco,IdCuenta,NoCuenta,Fecha",
                                                            IdEmpresa, Fi, Ff), "ECB")
                                strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                strFechaInicial = Trim(Mid(Format(deFI.EditValue, "D").ToString, Format(deFI.EditValue, "D").ToString.IndexOf(",") + 2))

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
                                    Informe.xrPeriodo.Text = String.Format("DEL: {0} AL: {1}", UCase(strFechaInicial), UCase(strFechaFinal))
                                    Informe.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    DialogodeEspera.Close()
                                    Reporte.Show()
                                Else
                                    DialogodeEspera.Close()
                                    MsgBox("No hay datos que imprimir")
                                End If
                            Case 3
                                Dim Informe As New xrListadoIngresosEgresosBanco With {.DataSource = Nothing}
                                Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fIngresosEgresosBanco({0},'{1}','{2}') 
                                                                                     ORDER BY IdBanco,IdCuenta,NoCuenta,Fecha",
                                                            IdEmpresa, Fi, Ff), "ECB")
                                strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                strFechaInicial = Trim(Mid(Format(deFI.EditValue, "D").ToString, Format(deFI.EditValue, "D").ToString.IndexOf(",") + 2))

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
                                    Informe.xrPeriodo.Text = String.Format("DEL: {0} AL: {1}", UCase(strFechaInicial), UCase(strFechaFinal))
                                    Informe.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    DialogodeEspera.Close()
                                    Reporte.Show()
                                Else
                                    DialogodeEspera.Close()
                                    MsgBox("No hay datos que imprimir")
                                End If
                        End Select
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        DialogodeEspera.Close()
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
