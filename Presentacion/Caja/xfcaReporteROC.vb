Imports System.IO
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.Utils

Partial Public Class xfcaReporteROC

    Dim objnFG As New nFuncionesGenerales
    Dim objnBancos As New nDocumentosBancos
    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Try
            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            'gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  IdROC,
                                                                ROC,
                                                                IdCliente,
                                                                [RUC-Cedula],
                                                                [Razon Social],
                                                                Fecha,
                                                                Concepto,
                                                                [Tasa Cambio],
                                                                [Tasa Cambio Paralelo],
                                                                [Monto ROC],
                                                                [Monto Retencion], 
                                                                [Valor ROC],
                                                                [Tipo ROC],
                                                                IdRetencion,
                                                                IdFactura,
                                                                Referencia,
                                                                [Moneda Retencion],
                                                                Anulado
                                                        From dbo.fImprimeROC ({2},'{0}','{1}', 0)
                                                        Order By ROC;", Fi, Ff, IdEmpresa), "Maestro")
            gcRegistros.DataSource = dsm.Tables(0)
            If dsm.Tables("Maestro").Rows.Count > 0 Then
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Monto ROC").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Monto ROC", "Total: {0:n4}")
                gvRegistros.Columns.Item("Monto Retencion").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Monto Retencion", "Total: {0:n4}")
                gvRegistros.Columns.Item("Valor ROC").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor ROC", "Total: {0:n4}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                'gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                'gvDetalle.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 8
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim Fi As String
                    Dim Ff As String
                    Dim TC As Double = objnFG.BuscarTC(Format(deFF.EditValue, "yyyy/MM/dd"))

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(40, 40, 40, 40)
                    Dim Informe As New xrListaROC

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    Try
                        Informe.DataSource = Nothing
                        Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimeROC({2},'{0}','{1}', 0)
                                                                             Where Anulado = 0 Order By ROC;", Fi, Ff, IdEmpresa), "ListaROC")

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
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xrPeriodo.Text = String.Format("Lista de ROC desde '{0}' hasta '{1}'", Fi, Ff)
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
                Case "Anulados"
                    Dim Fi As String
                    Dim Ff As String
                    Dim TC As Double = objnFG.BuscarTC(Format(deFF.EditValue, "yyyy/MM/dd"))

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(40, 40, 40, 40)
                    Dim Informe As New xrListaROC

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    Try
                        Informe.DataSource = Nothing
                        Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimeROC({2},'{0}','{1}', 0)
                                                                             Where Anulado = 1 Order By ROC;", Fi, Ff, IdEmpresa), "ListaROC")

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
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xrPeriodo.Text = String.Format("Lista de ROC Anulados desde '{0}' hasta '{1}'", Fi, Ff)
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
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaReporteROC_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        ActualizarAP()
    End Sub
End Class
