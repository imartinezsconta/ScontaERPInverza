Imports DevExpress.Utils
Imports Entidades
Imports Negocio

Public Class xfPeriodoFiscal
    Dim objnFG As New nFuncionesGenerales
    Dim objePF As New e_cPeriodoFiscal
    Dim objnPF As New nPeriodoFiscal

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select id_empresa,Año,Mes,ComprobantesAplicados,Cerrado,Declarado From cPeriodoFiscal Where id_empresa = '{0}'", IdEmpresa), "Empresas")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.BestFitColumns()
    End Sub

    Private Sub sbGP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbGP.Click
        If deAño.EditValue = Nothing Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar un año adecuado, por favor verifique")
        Else
            Try
                objePF.IdEmpresa = IdEmpresa
                objePF.Año = Year(deAño.EditValue)
                objePF.Uc = Usuario
                objePF.Um = Usuario
                objnPF.ac_PeriodoFiscal(objePF)
                acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con éxito")
                CargarDatos()
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
        End If
    End Sub

    Private Sub xfPeriodoFiscal_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
    End Sub

    Private Sub sbImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrPeriodosFiscales With {
            .DataSource = Nothing
        }
        Informe.DataSource = objnPF.ImprimirPF(IdEmpresa)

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
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub
End Class