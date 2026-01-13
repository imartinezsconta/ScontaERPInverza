Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports System.ComponentModel
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Repository
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors
Imports System.IO
Imports DevExpress.XtraReports.UI

Public Class xfConsultaProductosMenorU
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
    End Sub

    Private Sub CargarRegion()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdZonaGeografica, 
                                                    Q1.ZonaGeografica                                                      
                                                From faZonaGeografica As Q1 
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Region")
        gluevRegion.Columns.Clear()
        glueRegion.Properties.DataSource = ds.Tables(0)
        glueRegion.Properties.ValueMember = "IdZonaGeografica"
        glueRegion.Properties.DisplayMember = "ZonaGeografica"
        gluevRegion.OptionsView.ColumnAutoWidth = False
        gluevRegion.BestFitColumns()
        glueRegion.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub ActualizarProductosmayorutilidad()
        Colores = 0
        Dim ds As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFinal.EditValue), "0000"), Format(Month(deFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFinal.EditValue), "00"))
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(35, 35, 35, 35)
        Dim Informe As New xrProductosMenorU
        Informe.xlTitulo.Text = "Listado de Productos con menor utilidad"
        Informe.xrRegion.Text = String.Format("Region : {0}", glueRegion.Text)
        Informe.xrcantidad.Text = String.Format("Cantidad de Productos Mostrados : {0}", Cantidad.Text)
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFinal.EditValue, "dd/MM/yyyy"))
        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
        Try
            Informe.DataSource = Nothing
            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirProductosMenosUtilidad({0},'{1}','{2}',{3},{4}) ORDER BY Utilidad ASC",
                                                                IdEmpresa,
                                                                Fi,
                                                                Ff,
                                                                Val(Cantidad.Value),
                                                                IIf(glueRegion.EditValue < 0, 0, glueRegion.EditValue)), "Detalleproductosmayorutilidad")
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
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfConsultaProductosMenorU_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarFechas(ModuloAccesado, deFI.EditValue, deFinal.EditValue, False)
        CargarRegion()
        CargarAP()
        glueRegion.EditValue = -1
        With Me.glueRegion.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub
    Private Sub WindowsUIButtonPanel1_ButtonClick(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Try

            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    ModuloAccesado = 6
                    ActualizarProductosmayorutilidad()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

End Class