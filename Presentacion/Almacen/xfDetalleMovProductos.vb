Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraEditors

Public Class xfDetalleMovProductos
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub CargarProductos()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto As Codigo,Descripcion From ciCatalogoEP Where Transaccional = 1 And id_empresa = {0}", IdEmpresa), "Equipos")
        LuevBodegas.Columns.Clear()
        LueBodegas.Properties.DataSource = ds.Tables(0)
        LueBodegas.Properties.ValueMember = "Codigo"
        LueBodegas.Properties.DisplayMember = "Descripcion"
        LuevBodegas.OptionsView.ColumnAutoWidth = False
        LuevBodegas.BestFitColumns()
        LueBodegas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfDetalleMovProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        CargarProductos()
    End Sub

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        'Dim dsm As New DataSet

        'Dim Fis As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        'Dim Ffs As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        'Dim Familia As String
        'If CheckEdit1.Checked = False Then
        '    Familia = LueBodegas.EditValue
        'Else
        '    Familia = ""
        'End If

        'Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        'Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        'Dim Informe As New xrDetalleMovProductos With {
        '    .DataSource = Nothing
        '}
        'Informe.DataSource = objnFG.EjecutarSP(String.Format("Execute spMovimientodeProductos '{0}','{1}','{2}'", Fis, Ffs, Familia))

        'If Informe.RowCount > 0 Then
        '    Dim Reporte As New xfReportes
        '    Informe.Margins = Margenes
        '    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
        '    Informe.xrlPeriodo.Text = String.Format("Período Comprendido entre: {0} y {1}", Fis, Ffs)
        '    Informe.CreateDocument()
        '    Reporte.WindowState = FormWindowState.Maximized
        '    DialogodeEspera.Close()
        '    Reporte.ShowDialog()
        'Else
        '    DialogodeEspera.Close()
        '    acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        'End If
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub LueBodegas_Popup(sender As Object, e As EventArgs) Handles LueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class