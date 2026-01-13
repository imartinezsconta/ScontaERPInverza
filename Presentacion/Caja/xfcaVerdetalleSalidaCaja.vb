Imports DevExpress
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Public Class xfcaVerdetalleSalidaCaja
    Public sIdDoc As String
    Public IdSalidaCaja As String
    Dim objnFG As New nFuncionesGenerales

    Public Sub CargarDetalle()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("
                    SELECT	crfp.Linea,
		                    crfp.IdROC, 
		                    crfp.ROC, 
		                    crfp.IdCliente, 
		                    crfp.[Id Caja],
      	                    crfp.IdFormaPago, 
      	                    crfp.Descripcion, 
      	                    crfp.[Tarjeta Habiente],
      	                    crfp.[No Tarjeta], 
      	                    crfp.[Valor Cordobas], 
      	                    crfp.[Valor Dolares],
      	                    crfp.TCOficial, 
      	                    crfp.[TC Venta], 
      	                    crfp.[TC Compra], 
      	                    crfp.Moneda,
      	                    crfp.[Moneda Origen], 
      	                    crfp.Depositado
                    FROM caROCDetalleFormaPago AS crfp
                    WHERE crfp.id_empresa = {0} AND crfp.IdSalidaCaja = {1};",
                                                IdEmpresa,
                                                IdSalidaCaja), "Clientes")

            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables("Clientes")

            gvRegistros.GroupSummary.Add()
            gvRegistros.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
            gvRegistros.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")

            gvRegistros.OptionsView.ColumnAutoWidth = False
            gvRegistros.BestFitColumns()
            gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaVerdetalleSalidaCaja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Limpiar()
        CargarDetalle()
    End Sub

    Private Sub Limpiar()
        teSalidaCaja.EditValue = String.Empty
        deFecha.EditValue = Now()
        teIdAsiento.EditValue = String.Empty
        teIdDocBanco.EditValue = String.Empty
        teIdCaja.EditValue = String.Empty
        teNoCuento.EditValue = String.Empty
    End Sub
End Class