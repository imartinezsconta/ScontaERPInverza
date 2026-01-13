Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI

Public Class xfConsultasFD
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 6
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
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; Select  Q1.IdFactura," &
                                                                "Q1.IdAsientoContable,Q1.NoFactura,Q1.Fecha," &
                                                                "Q3.[Razon Social]," &
                                                                "Q1.Descripcion," &
                                                                "Q1.[Sub Total USD]," &
                                                                "Q1.[Descuento USD]," &
                                                                "Q1.[IVA USD]," &
                                                                "Q1.[Total Factura USD]," &
                                                                "Q1.[Tipo Cambio], " &
                                                                "Q1.Contabilizada," &
                                                                "/*Q1.Anulada," &
                                                                "Q1.uc As [Usuario Creador], " &
                                                                "Q1.um As [Usuario Modificador],*/ " &
                                                                "Q1.Aplicada," &
                                                                "Q1.[Dias Credito]," &
                                                                "Q1.[Fecha Vencimiento]," &
                                                                "Q1.IdCliente," &
                                                                "Q3.[Razon Social]," &
                                                                "Q1.IdBodega," &
                                                                "Q4.Descripcion As [Nombre Bodega]," &
                                                                "Q2.IdEquipoProducto," &
                                                                "Q5.Descripcion As Articulo," &
                                                                "Q2.[Unidad Medida]," &
                                                                "CONVERT(NUMERIC(18,2),Q2.Cantidad) As Cantidad," &
                                                                "CONVERT(NUMERIC(18,2),Q2.[Precio Unitario]) As [Precio Unitario]," &
                                                                "Q2.[Descuento Valor]," &
                                                                "Q2.[Excento IVA]," &
                                                                "Q2.IVA," &
                                                                "Q2.[Total Factura] AS [Total Detalle]," &
                                                                "Q4.Descripcion As Bodega/*, " &
                                                                "Q1.fc As [Fecha Creacion], " &
                                                                "Q1.fm As [Fecha Modificacion] */" &
                                                        "From faFacturas As Q1 " &
                                                        "Inner Join faFacturasDetalle As Q2 On Q1.IdFactura = Q2.IdFactura And Q1.id_empresa = Q2.id_empresa " &
                                                        "Inner Join faClientes As Q3 On Q1.IdCliente = Q3.IdCliente and Q1.id_empresa = Q3.id_empresa " &
                                                        "Inner Join ciBodegas As Q4 On Q1.IdBodega = Q4.IdBodega and Q2.id_empresa = Q4.id_empresa " &
                                                        "Inner Join ciCatalogoEP As Q5 On Q2.IdEquipoProducto = Q5.IdEquipoProducto and Q2.id_empresa = Q5.id_empresa " &
                                                        "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 0 /*And Q1.Aplicada = 0*/
                                                         And Q1.id_empresa = {2} And Q1.Moneda = 'Dolares'", Fi, Ff, IdEmpresa), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Facturas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                ritCantidad.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritCantidad.Mask.EditMask = "n2"
                ritCosto.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritCosto.Mask.EditMask = "n2"
                ritTE.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritTE.Mask.EditMask = "n2"

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total USD").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total USD", "{0:n2}")
                gvRegistros.Columns.Item("IVA USD").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA USD", "{0:n2}")
                gvRegistros.Columns.Item("Total Factura USD").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Factura USD", "{0:n2}")
                gvRegistros.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad", "{0:n2}")
                gvRegistros.Columns.Item("Total Detalle").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Detalle", "{0:n2}")
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfConsultasFC_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim Informe As New xrConsultaEntradas

        Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        Informe.xlEmpresa.Text = RazonSocial
        Informe.xlTitulo.Text = "Consulta e Impresión de Transacciones por Facturas en Dólares (USD$)"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreview()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub
End Class