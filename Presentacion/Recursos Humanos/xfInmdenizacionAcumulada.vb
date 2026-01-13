Imports System.IO
Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfInmdenizacionAcumulada
    Dim objnFG As New nFuncionesGenerales

    Private Sub xfInmdenizacionAcumulada_Load(sender As Object, e As EventArgs) Handles Me.Load
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        deFecha.EditValue = Now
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
                    Dim Margenes As New Printing.Margins(35, 35, 35, 35)

                    Dim Informe = New xrIndemnizacionAcumulada

                    dl = objnFG.Consultas(String.Format("Select Logo,ruc From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    ds = objnFG.Consultas(String.Format("   SET DATEFORMAT DMY;
                                                            --Select * From dbo.fImprimirIndemnizacion({0},'{1}') Order By IdDepartamento,IdPuesto
                                                            EXECUTE spImprimirIndemnizacion {0},'{1}';",
                                                        IdEmpresa, deFecha.EditValue), "II")

                    Try
                        Informe.DataSource = Nothing
                        Informe.DataSource = ds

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
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xrTitulo.Text = "INFORME DE INDEMNIZACION ACUMULADA " & " AL " & Format(deFecha.EditValue, "dd/MM/yyyy")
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

    Private Sub glueIngresos_Paint(sender As Object, e As PaintEventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
