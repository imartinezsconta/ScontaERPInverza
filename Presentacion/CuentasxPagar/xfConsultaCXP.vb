Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid

Public Class xfConsultaCXP
    Dim objnFG As New nFuncionesGenerales

    Private Sub xfDocumentos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
        Timer1.Start()
    End Sub

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdCompra,
                                                                Q1.NoFactura,
                                                                Q1.[Tipo Compra],
                                                                Q1.Fecha,
                                                                Q1.Credito,
                                                                Q1.[Dias Credito],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.IdProveedor,
                                                                Q2.[Razon Social],
                                                                Q1.Descripcion,
                                                                Q1.[Tasa Cambio],
                                                                Q1.Moneda,
                                                                Q1.[Sub Total],
                                                                Q1.IVA,
                                                                Q1.[Valor Cordobas] As [Total Compra],
                                                                Q1.[Sub Total Dolares],
                                                                Q1.[IVA Dolares],
                                                                Q1.[Valor Dolares] As [Total Compra Dolares],
                                                                Q1.Pagada,
                                                                Q1.Anulada,
                                                                Q1.Contabilizado,
                                                                Q1.[Valor Cordobas Pagados] As [Total Pagado],
                                                                Q1.[Valor Dolares Pagados] As [Total Pagado Dolares],
                                                                Q1.IdAsientoContable,
                                                                Q1.uc As UsuarioCreador,
                                                                Q1.um As UsuarioModificador, 
                                                                Q1.fm as FechaModificacion 
                                                        From faCompras As Q1
                                                        Inner Join ciProveedores As Q2 On 
                                                            Q2.IdProveedor = Q1.IdProveedor And 
                                                            Q1.id_empresa = Q1.id_empresa
                                                        Where Q1.Fecha >= '{0}' And 
                                                        Q1.Fecha <= '{1}' And 
                                                        Q1.id_empresa = {2};", Fi, Ff, IdEmpresa), "Maestro")
            If dsm.Tables("Maestro").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, (String.Format("Select IdCompra,NoFactura,Linea,CuentaContable,NombreCuenta,Documento,DebeC$,DebeU$,HaberC$,HaberU$ " &
                                        "From faComprasDetalle Where id_empresa = {0}", IdEmpresa)), "Detalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Maestro").Columns("IdCompra"), dsm.Tables("Detalle").Columns("IdCompra"), False)
                gcRegistros.DataSource = dsm.Tables("Maestro")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "Total: {0:n4}")
                gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "Total: {0:n4}")
                gvRegistros.Columns.Item("Total Compra").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Compra", "Total: {0:n4}")
                gvRegistros.Columns.Item("Sub Total Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total Dolares", "Total: {0:n4}")
                gvRegistros.Columns.Item("IVA Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA Dolares", "Total: {0:n4}")
                gvRegistros.Columns.Item("Total Compra Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Compra Dolares", "Total: {0:n4}")
                gvRegistros.Columns.Item("Total Pagado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Pagado", "Total: {0:n4}")
                gvRegistros.Columns.Item("Total Pagado Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Pagado Dolares", "Total: {0:n4}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub sbActualizar_Click(sender As Object, e As EventArgs) Handles sbActualizar.Click
        ActualizarAP()
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        ActualizarAP()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub
End Class