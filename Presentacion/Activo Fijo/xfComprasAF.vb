Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfComprasAF
    Dim objnFG As New nFuncionesGenerales

    Private Sub xfComprasAF_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarFechas(ModuloAccesado, deFechaInicio.EditValue, deFechaFin.EditValue, False)
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("imprimir") Then
            Try
                Dim ds As New DataSet
                Dim dm As New DataSet

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                Dim Informe As New xrComprasAF

                Informe.xrRazonSocial.Text = RazonSocial
                Informe.lblFecha.Text = String.Format("PERIODO DEL: {0} AL: {1}",
                                                      Format(deFechaInicio.EditValue, "dd/MM/yyyy"),
                                                      Format(deFechaFin.EditValue, "dd/MM/yyyy"))

                ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                Informe.DataSource = Nothing

                Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicio.EditValue), "0000"), Format(Month(deFechaInicio.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicio.EditValue), "00"))
                Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFin.EditValue), "0000"), Format(Month(deFechaFin.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFin.EditValue), "00"))

                dm = objnFG.Consultas((String.Format("  SELECT * FROM dbo.fActivosFijos({0}) 
                                                                        WHERE [Fecha Ingreso] >= '{1}' And 
                                                                        [Fecha Ingreso] <= '{2}'", IdEmpresa, Fi, Ff)), "fActivosFijos")

                Informe.DataSource = dm.Tables(0)
                Informe.DataMember = dm.Tables(0).TableName

                If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                    Informe.xrpbLogo.Image = Nothing
                Else
                    Dim Img() As Byte = Nothing
                    Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                End If

                If Informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    'Informe.Margins = Margenes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show(Me)
                Else
                    DialogodeEspera.Close()
                    MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

            Catch ex As Exception
                Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
                MsgBox(ex.Message)
            End Try
        Else
            Close()
        End If
    End Sub

End Class