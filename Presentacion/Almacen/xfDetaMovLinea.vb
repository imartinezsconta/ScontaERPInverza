Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Public Class xfDetaMovLinea
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdBodega,Descripcion,Responsable From ciBodegas Where Activa = 1 and id_empresa = {0}", IdEmpresa), "Bodegas")
        LuevBodegas.Columns.Clear()
        LueBodegas.Properties.DataSource = ds.Tables(0)
        LueBodegas.Properties.ValueMember = "IdBodega"
        LueBodegas.Properties.DisplayMember = "Descripcion"
        LuevBodegas.OptionsView.ColumnAutoWidth = False
        LuevBodegas.BestFitColumns()
        LueBodegas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        'LueBodegas.Properties.PopupFormSize = New Size(400, 200)

        ds = objnFG.Consultas(String.Format("Select IdEquipoProducto As Id,[Codigo Anterior],Descripcion,[Unidad Medida] 
                               From ciCatalogoEP Where Activa = 1 And Transaccional = 1 and id_empresa = {0}", IdEmpresa), "Productos")
        gluevProductos.Columns.Clear()
        glueProductos.Properties.DataSource = ds.Tables(0)
        glueProductos.Properties.ValueMember = "Id"
        glueProductos.Properties.DisplayMember = "Descripcion"
        gluevProductos.OptionsView.ColumnAutoWidth = False
        gluevProductos.BestFitColumns()
        glueProductos.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        'glueProductos.Properties.PopupFormSize = New Size(600, 200)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Execute spExistenciasxFechaxBodega {3},'{0}','{1}',{2}", Fi, Ff, LueBodegas.EditValue, IdEmpresa), "Movimientos")
            If dsm.Tables("Movimientos").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Movimientos")
                gvRegistros.Columns(0).GroupIndex = 1
                gvRegistros.Columns(1).GroupIndex = 2
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfEntradas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me.glueProductos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.LueBodegas.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
        CargarAP()
        ActualizarAP()
        CargarAuxiliares()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        'If glueProductos.EditValue.ToString = "-1" Then
        '    MsgBox("Debe elegir el Artículo que quiere consultar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '    glueProductos.Focus()
        'Else
        If LueBodegas.EditValue = -1 Then
            MsgBox("Debe elegir la bodega donde se quiere consultar el Artículo", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            LueBodegas.Focus()
        Else
            ActualizarAP()
        End If
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        'Dim Informe As New xrDetaMovProd

        'Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        'Informe.xlEmpresa.Text = RazonSocial
        'Informe.xlTitulo.Text = "Consulta e Impresión de Resumen de Movimientos por Bodega"
        'Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        'Informe.xlBodega.Text = String.Format("Bodega: {0} -- {1} -- {2}", LueBodegas.EditValue, LuevBodegas.GetFocusedRowCellValue("Descripcion"), LuevBodegas.GetFocusedRowCellValue("Responsable"))
        ''Informe.xlProducto.Text = String.Format("Artículo: {0} -- {1} -- ({2})", glueProductos.EditValue, gluevProductos.GetFocusedRowCellValue("Descripcion"), gluevProductos.GetFocusedRowCellValue("Unidad Medida"))
        'Dim ReportingTool As New ReportPrintTool(Informe)
        'ReportingTool.ShowPreviewDialog()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub glueProductos_Popup(sender As Object, e As EventArgs) Handles glueProductos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub LueBodegas_Popup(sender As Object, e As EventArgs) Handles LueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class