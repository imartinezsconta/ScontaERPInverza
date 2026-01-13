Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.Utils

Public Class xfContabilizarROC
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

            ModuloAccesado = 1
            CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; Select  Q1.IdROC," &
                                                                "Q1.ROC," &
                                                                "Q1.[Asiento Contable]," &
                                                                "Q1.Contabilizado," &
                                                                "Q1.[Id Caja]," &
                                                                "Q1.IdCliente," &
                                                                "Q2.[Razon Social]," &
                                                                "Q2.[RUC-Cedula]," &
                                                                "Q1.Fecha," &
                                                                "Q1.IdFormaPago," &
                                                                "Q3.Descripcion," &
                                                                "Q1.[Tasa Cambio]," &
                                                                "Q1.[Tasa Cambio Paralelo]," &
                                                                "Q1.Moneda," &
                                                                "Q1.[Moneda Pago]," &
                                                                "Q1.[Monto C$]," &
                                                                "Q1.[Retenciones C$]," &
                                                                "Q1.[ROC C$]," &
                                                                "Q1.[Monto USD$]," &
                                                                "Q1.[Retenciones USD$]," &
                                                                "Q1.[ROC USD$] " &
                                                        "From caROC  As Q1 " &
                                                        "Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q2.id_empresa = {2} " &
                                                        "Inner Join caFormasPago As Q3 On Q1.IdFormaPago = Q3.IdFormaPago And Q3.id_empresa = {2} " &
                                                        "Where Q1.id_empresa = {2} And Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulado = 0 ", Fi, Ff, IdEmpresa), "ROC")
            If dsm.Tables("ROC").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("ROC")
                gvRegistros.OptionsView.ColumnAutoWidth = False

                gvRegistros.Columns("Monto C$").ColumnEdit = ritSubTotalC
                gvRegistros.Columns("Retenciones C$").ColumnEdit = ritDescuentoC
                gvRegistros.Columns("ROC C$").ColumnEdit = ritTotalFacturaC

                gvRegistros.Columns("Monto USD$").ColumnEdit = ritSubTotalD
                gvRegistros.Columns("Retenciones USD$").ColumnEdit = ritDescuentoD
                gvRegistros.Columns("ROC USD$").ColumnEdit = ritTotalFacturaD

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Monto C$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Monto C$", "{0:n2}")
                gvRegistros.Columns.Item("Retenciones C$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Retenciones C$", "{0:n2}")
                gvRegistros.Columns.Item("ROC C$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "ROC C$", "{0:n2}")

                gvRegistros.Columns.Item("Monto USD$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Monto USD$", "{0:n2}")
                gvRegistros.Columns.Item("Retenciones USD$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Retenciones USD$", "{0:n2}")
                gvRegistros.Columns.Item("ROC USD$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "ROC USD$", "{0:n2}")

                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfContabilizarROC_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrAsientos() With {.DataSource = Nothing}

        If gvRegistros.GetFocusedRowCellValue("Asiento Contable") = Nothing Then
            MsgBox("Debe seleccionar una Entrada ya contabilizada", MsgBoxStyle.OkOnly, "Por favor verifique")
            DialogodeEspera.Close()
            Exit Sub
        Else
            Informe.DataSource = objnAsientos.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("Asiento Contable"), "", "")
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
                    If FilaSeleccionada.Item(2) = vbNullString And FilaSeleccionada.Item(3) = False Then
                        objnAsientos.spContabilizarROC(IdEmpresa, FilaSeleccionada.Item(0), IdAsiento, Usuario)
                        IdAsiento = vbNullString
                    End If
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

            Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows

            If RegistrosSeleccionados.Length > 0 Then
                Dim FilaSeleccionada As DataRow
                Dim IdAsiento As String = ""
                For Each Fila As Integer In RegistrosSeleccionados
                    FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                    If FilaSeleccionada.Item(2) <> vbNullString And FilaSeleccionada.Item(3) = True Then
                        'objnAsientos.spContabilizarFacturasCredito(IdEmpresa, FilaSeleccionada.Item(0).ToString, IdAsiento, Usuario)
                        objnFG.EjecutarComando(String.Format("Execute spDescontabilizarROC {0},{1},'{2}','{3}'", IdEmpresa,
                                                 FilaSeleccionada.Item(0), FilaSeleccionada.Item(2), Usuario))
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

        Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        Informe.xlTitulo.Text = "Consulta y Contabilización de Transacciones por Facturas de Crédito"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreviewDialog()
    End Sub
End Class