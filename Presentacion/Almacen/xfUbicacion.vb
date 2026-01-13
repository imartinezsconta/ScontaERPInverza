Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraEditors

Public Class xfUbicacion
    Dim objNegFG As New nFuncionesGenerales
    Dim objnFG As New nFuncionesGenerales
    Private Sub xfUbicacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarLue()
        LueBodegas.EditValue = 0
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Me.Close()
    End Sub
    Private Sub cargarLue()
        Dim ds1 As New DataSet

        ds1 = objNegFG.Consultas("select IdEquipoProducto as Codigo, Descripcion from ciCatalogoEP where transaccional= 0 and LEN(idequipoProducto)=5", "Equipos")
        LuevBodegas.Columns.Clear()
        LueBodegas.Properties.DataSource = ds1.Tables(0)
        LueBodegas.Properties.ValueMember = "Codigo"
        LueBodegas.Properties.DisplayMember = "Descripcion"
        'LuevBodegas.Columns("Codigo").Width = 50
        LuevBodegas.OptionsView.ColumnAutoWidth = False
        LuevBodegas.BestFitColumns()
        LueBodegas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

    End Sub

    Private Sub CheckEdit1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckEdit1.CheckedChanged
        If CheckEdit1.Checked = True Then
            LueBodegas.EditValue = 0
            LueBodegas.Enabled = False
        Else
            LueBodegas.Enabled = True

        End If
    End Sub

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        'Dim familia As String
        'If CheckEdit1.Checked = False Then
        '    familia = LueBodegas.EditValue
        'Else
        '    familia = ""
        'End If

        'Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        'Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        'Dim Informe As New xrVPxB With {
        '    .DataSource = Nothing
        '}

        'Informe.DataSource = objNegFG.Consultas(String.Format("SELECT Codigo, Descripcion, Existencias, Ubicacion FROM vExistenciasxProducto WHERE Codigo LIKE '{0}%'", familia), "Equipos")

        'If Informe.RowCount > 0 Then
        '    Dim Reporte As New xfReportes
        '    Informe.Margins = Margenes
        '    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
        '    Informe.CreateDocument()
        '    Reporte.WindowState = FormWindowState.Maximized
        '    DialogodeEspera.Close()
        '    Reporte.ShowDialog()
        'Else
        '    DialogodeEspera.Close()
        '    acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        '    Me.Close()
        'End If
    End Sub

    Private Sub LueBodegas_Popup(sender As Object, e As EventArgs) Handles LueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class