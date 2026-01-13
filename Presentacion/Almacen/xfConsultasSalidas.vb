Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI

Public Class xfConsultasSalidas
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; Select  Q1.IdSalida," &
                                                                "Q1.Fecha,Q1.IdAsientoContable,Q1.Anulada," &
                                                                "Q1.Descripcion," &
                                                                "/*Q1.[Tipo Salida],*/" &
                                                                "Q1.IdRequisa," &
                                                                "Q1.Aplicada," &
                                                                "/*Q1.Anulada," &
                                                                "Q1.[Anulada Por],*/" &
                                                                "Q2.Codigo," &
                                                                "Q2.Id," &
                                                                "Q5.Descripcion As Articulo," &
                                                                "Q2.[Unidad Medida]," &
                                                                "CONVERT(NUMERIC(18,6),Q2.Cantidad) As Cantidad," &
                                                                "CONVERT(NUMERIC(18,6),Q2.Costo) As Costo," &
                                                                "CONVERT(NUMERIC(18,6),Q2.[Total Salida]) As [Total Salida]," &
                                                                "Q1.IdBodega," &
                                                                "Q4.Descripcion As Bodega," &
                                                                "Q1.[Recibido Por]," &
                                                                "Q1.[Entregado Por], " &
                                                                "Q1.uc As [Usuario Creador], " &
                                                                "Q1.um As [Usuario Modificador], " &
                                                                "Q1.fc As [Fecha Creacion], " &
                                                                "Q1.fm As [Fecha Modificacion] " &
                                                        "From ciSalidas As Q1 " &
                                                        "Inner Join ciSalidasDetalle As Q2 On Q1.IdSalida = Q2.IdSalida and Q1.id_empresa = Q2.id_empresa  " &
                                                        "Inner Join ciBodegas As Q4 On Q2.IdBodega = Q4.IdBodega and Q2.id_empresa = Q4.id_empresa " &
                                                        "Inner Join ciCatalogoEP As Q5 On Q2.Id = Q5.IdEquipoProducto and Q2.id_empresa = Q5.id_empresa  " &
                                                        "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 0
                                                        and Q1.id_empresa = {2}", Fi, Ff, IdEmpresa), "Salidas")
            If dsm.Tables("Salidas").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Salidas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                ritCantidad.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritCantidad.Mask.EditMask = "n2"
                ritCosto.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritCosto.Mask.EditMask = "n2"
                ritTE.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritTE.Mask.EditMask = "n2"

                gvRegistros.Columns("Cantidad").ColumnEdit = ritCantidad
                gvRegistros.Columns("Costo").ColumnEdit = ritCosto
                gvRegistros.Columns("Total Salida").ColumnEdit = ritTE
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad", "{0:n4}")
                gvRegistros.Columns.Item("Costo").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Costo", "{0:n6}")
                gvRegistros.Columns.Item("Total Salida").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Salida", "{0:n6}")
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
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim Informe As New xrConsultaEntradas

        Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        Informe.xlEmpresa.Text = RazonSocial
        Informe.xlTitulo.Text = "Consulta e Impresión de Transacciones por Salidas de Bodega"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreviewDialog()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub
End Class