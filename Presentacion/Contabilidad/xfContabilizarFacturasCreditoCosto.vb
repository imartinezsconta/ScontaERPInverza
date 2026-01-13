Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Public Class xfContabilizarFacturasCreditoCosto
    Dim objnFG As New nFuncionesGenerales
    Dim objnAsientos As New nAsientos

    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Try
            Dim dsm As New DataSet
            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
            Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; Select DISTINCT Q1.IdFactura,
                                                            Q1.NoFactura,
                                                            Q1.IdAsientoContableCostos,
                                                            Q1.[Contabiliza Costos],
                                                            Q1.Fecha,
                                                            Q1.IdCliente,
                                                            Q3.[Razon Social],
                                                            Q3.[RUC-Cedula],
                                                            Q1.Credito,
                                                            Q1.Aplicada,
                                                            Q1.Pagada,
                                                            Q1.[Sub Total],
                                                            Q1.Descuento,
                                                            Q1.IVA,
                                                            Q1.[Total Factura],
                                                            Q1.[Sub Total USD],
                                                            Q1.[Descuento USD],
                                                            Q1.[IVA USD],
                                                            Q1.[Total Factura USD],
                                                            Q1.IdBodega,
                                                            Q4.Descripcion As Bodega 
                                                    From faFacturas As Q1 
                                                    INNER JOIN faFacturasDetalle AS ffd ON ffd.id_empresa = Q1.id_empresa AND ffd.IdFactura = Q1.IdFactura 
                                                    INNER JOIN ciCatalogoEP AS cce ON cce.id_empresa = ffd.id_empresa AND cce.IdEquipoProducto = ffd.IdEquipoProducto 
                                                    Inner Join faClientes As Q3 On Q1.IdCliente = Q3.IdCliente And Q3.id_empresa = {2} 
                                                    Inner Join ciBodegas As Q4 On Q1.IdBodega = Q4.IdBodega And Q4.id_empresa = {2} 
                                                    Where Q1.id_empresa = {2} And Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' 
                                                    And ffd.Anulada = 0 And cce.Servicio = 0 And Q1.Aplicada = 1;", Fi, Ff, IdEmpresa), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Facturas")
                gvRegistros.OptionsView.ColumnAutoWidth = False

                gvRegistros.Columns("Sub Total").ColumnEdit = ritSubTotalC
                gvRegistros.Columns("Descuento").ColumnEdit = ritDescuentoC
                gvRegistros.Columns("IVA").ColumnEdit = ritIVAC
                gvRegistros.Columns("Total Factura").ColumnEdit = ritTotalFacturaC

                gvRegistros.Columns("Sub Total USD").ColumnEdit = ritSubTotalD
                gvRegistros.Columns("Descuento USD").ColumnEdit = ritDescuentoD
                gvRegistros.Columns("IVA USD").ColumnEdit = ritIVAD
                gvRegistros.Columns("Total Factura USD").ColumnEdit = ritTotalFacturaD

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "{0:n4}")
                gvRegistros.Columns.Item("Descuento").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Descuento", "{0:n4}")
                gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "{0:n4}")
                gvRegistros.Columns.Item("Total Factura").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Factura", "{0:n4}")

                gvRegistros.Columns.Item("Sub Total USD").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total USD", "{0:n4}")
                gvRegistros.Columns.Item("Descuento USD").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Descuento USD", "{0:n4}")
                gvRegistros.Columns.Item("IVA USD").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA USD", "{0:n4}")
                gvRegistros.Columns.Item("Total Factura USD").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Factura USD", "{0:n4}")

                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfContabilizarFacturasCreditoCosto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrAsientos() With {.DataSource = Nothing}

        If gvRegistros.GetFocusedRowCellValue("IdAsientoContableCostos") = Nothing Then
            MsgBox("Debe seleccionar una Entrada ya contabilizada", MsgBoxStyle.OkOnly, "Por favor verifique")
            DialogodeEspera.Close()
            Exit Sub
        Else
            Informe.DataSource = objnAsientos.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsientoContableCostos"), "", "")
        End If

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.xrTitulo.Text = "Comprobantes de Diario"
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.Show(Me)
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir")
        End If
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub sbContabilizar_Click(sender As Object, e As EventArgs) Handles sbContabilizar.Click
        Try
            objnFG.EjecutarComando(String.Format("Update faFacturas Set IdAsientoContableCostos = '' Where id_empresa = {0} And IdAsientoContableCostos Is NULL", IdEmpresa))
            objnFG.EjecutarComando(String.Format("Update faFacturas 
                                                Set 
                                                    [Contabiliza Costos] = 0 
                                                Where id_empresa = {0} And 
                                                ([Contabiliza Costos] Is NULL Or IdAsientoContable = '');", IdEmpresa))

            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows
            If RegistrosSeleccionados.Length > 0 Then
                Dim FilaSeleccionada As DataRow
                Dim IdAsiento As String = ""
                For Each Fila As Integer In RegistrosSeleccionados
                    FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                    If IsDBNull(FilaSeleccionada.Item("Contabiliza Costos")) Then
                        objnAsientos.spContabilizarFacturasCreditoCosto(IdEmpresa, FilaSeleccionada.Item("IdFactura").ToString, IdAsiento, Usuario)
                        IdAsiento = vbNullString
                    Else
                        If FilaSeleccionada.Item("IdAsientoContableCostos") = vbNullString And FilaSeleccionada.Item("Contabiliza Costos") = False Then
                            objnAsientos.spContabilizarFacturasCreditoCosto(IdEmpresa, FilaSeleccionada.Item("IdFactura").ToString, IdAsiento, Usuario)
                            IdAsiento = vbNullString
                        End If
                    End If
                    IdAsiento = ""
                Next
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                ActualizarAP()
            Else
                MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbDescontabilizar_Click(sender As Object, e As EventArgs) Handles sbDescontabilizar.Click
        Try
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            'If gvRegistros.GetFocusedRowCellValue("Pagada") Then
            '    MsgBox("Esta Transacción no se puede descontabilizar porque se encuentra Pagada", MsgBoxStyle.OkOnly, "Advertencia")
            '    Exit Sub
            'End If

            Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows

            If RegistrosSeleccionados.Length > 0 Then
                Dim FilaSeleccionada As DataRow
                Dim IdAsiento As String = ""
                For Each Fila As Integer In RegistrosSeleccionados
                    FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                    If FilaSeleccionada.Item("IdAsientoContableCostos") <> vbNullString And FilaSeleccionada.Item("Contabiliza Costos") = True Then
                        objnFG.EjecutarComando(String.Format("Execute spDescontabilizarFacturasCostos {0},{1},'{2}','{3}'", IdEmpresa,
                                                 FilaSeleccionada.Item("IdFactura"), FilaSeleccionada.Item("IdAsientoContableCostos"), Usuario))
                        IdAsiento = vbNullString
                    End If
                Next
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                ActualizarAP()
            Else
                MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
            End If

            ActualizarAP()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbConsulta_Click(sender As Object, e As EventArgs) Handles sbConsulta.Click
        Dim Informe As New xrConsultaEntradas
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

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

        Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        Informe.xlEmpresa.Text = RazonSocial
        Informe.xlTitulo.Text = "Consulta y Contabilización de Costos de Transacciones por Facturas de Crédito (Costo)"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreviewDialog()
    End Sub

    Private Sub sbRecalcularCP_Click(sender As Object, e As EventArgs) Handles sbRecalcularCP.Click
        Try
            If MesCerrado(Year(deFi.EditValue), Month(deFi.EditValue)) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If MsgBox("Recalcular el Costo Promedio implica modificación de las Salidas, Traslados, Costeo de Facturas por Venta, ¿Esta seguro de Continuar?", vbYesNo, "Por favor elija la Opción que más le convenga") = vbYes Then
                Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
                Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))
                objnFG.EjecutarComando(String.Format("Execute spReconstruirCostosxFecha {0},'{1}','{2}','{3}'", IdEmpresa, Fi, Ff, Usuario))
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class