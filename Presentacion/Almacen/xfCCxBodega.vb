
Imports DevExpress.XtraGrid.Views.Base
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfCCxBodega
    Dim objNegFG As New N_FuncionesGenerales
    Public Bodega As Integer

    Private Sub CargarDetalleCtasxProyecto(IdProy As Integer)
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = '{0}' Order By Cuenta", IdEmpresa))
        riglueCC.View.Columns.Clear()
        riglueCC.DataSource = ds.Tables(0)
        riglueCC.ValueMember = "Cuenta"
        riglueCC.DisplayMember = "Cuenta"
        riglueCC.View.OptionsView.ColumnAutoWidth = False
        riglueCC.PopupFormSize = New Size(800, 300)
        riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objNegFG.Consultas(String.Format("Select IdBodega, IdEquipoProducto, [CC Debe], [CC Debe Gasto] From ciBodegaCuentas Where IdBodega = {0} and id_empresa = {1}", IdProy, IdEmpresa))
        gvCtasxProyecto.Columns.Clear()
        gcCtasxProyecto.DataSource = ds.Tables(0)
        gvCtasxProyecto.OptionsView.ColumnAutoWidth = False
        gvCtasxProyecto.Columns("CC Debe").ColumnEdit = riglueCC
        gvCtasxProyecto.Columns("CC Debe Gasto").ColumnEdit = riglueCC
        gvCtasxProyecto.BestFitColumns()
    End Sub

    Private Sub xfCCxBodega_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDetalleCtasxProyecto(Bodega)
    End Sub

    Private Sub gvCtasxProyecto_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvCtasxProyecto.RowUpdated
        objNegFG.EjecutarComando(String.Format("Update ciBodegaCuentas Set [CC Debe] = '{0}', [CC Debe Gasto] = '{3}' Where IdBodega = {1} And IdEquipoProducto = '{2}' and idEmpresa = {4}", gvCtasxProyecto.GetFocusedRowCellValue("CC Debe"), gvCtasxProyecto.GetFocusedRowCellValue("IdBodega"), gvCtasxProyecto.GetFocusedRowCellValue("IdEquipoProducto"), gvCtasxProyecto.GetFocusedRowCellValue("CC Debe Gasto"), IdEmpresa))
        CargarDetalleCtasxProyecto(Bodega)
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
