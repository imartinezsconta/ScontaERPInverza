Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.Utils

Public Class xfContabilizarAjusteCuentasME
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
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; " &
                                                        "Update bcConciliacion Set Contabilizado = 0, [Asiento Contable] = '' Where id_empresa = {2} " &
                                                        "And [Asiento Contable] Is Null; " &
                                                        "Select  Q1.IdBanco," &
                                                                "Q1.IdCuenta," &
                                                                "Q1.[Asiento Contable]," &
                                                                "Q1.Contabilizado," &
                                                                "Q2.[Nombre Banco]," &
                                                                "Q3.[Nombre de Cuenta]," &
                                                                "Q1.IdConciliacion," &
                                                                "Q1.Fecha," &
                                                                "Q1.NoCuenta," &
                                                                "Q1.Periodo," &
                                                                "Q1.TC," &
                                                                "Q1.SaldoInicialUS," &
                                                                "Q1.IngresosUS," &
                                                                "Q1.EgresosUS," &
                                                                "Q1.IngresosFlotantesUS," &
                                                                "Q1.EgresosFlotantesUS," &
                                                                "Q1.SaldoFinalUS," &
                                                                "Q1.SaldoBancoUS," &
                                                                "Q1.Finalizada " &
                                                        "From bcConciliacion As Q1 " &
                                                        "Inner Join bcBancos As Q2 On Q1.IdBanco = Q2.IdBanco And Q2.id_empresa = {2} " &
                                                        "Inner Join bcBancosDetalles As Q3 On Q1.IdBanco = Q3.IdBanco And Q1.IdCuenta = Q3.IdCuenta And Q3.id_empresa = {2} " &
                                                        "Where Q1.id_empresa = {2} And Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Finalizada = 1 " &
                                                        "And /*(Q1.Contabilizado = 0 Or Q1.Contabilizado Is NULL) And*/ Q3.ME = 1;" &
                                                        "", Fi, Ff, IdEmpresa), "Conciliaciones")
            If dsm.Tables("Conciliaciones").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Conciliaciones")
                gvRegistros.OptionsView.ColumnAutoWidth = False

                gvRegistros.Columns("SaldoInicialUS").ColumnEdit = ritSubTotalC
                gvRegistros.Columns("IngresosUS").ColumnEdit = ritDescuentoC
                gvRegistros.Columns("EgresosUS").ColumnEdit = ritIVAC
                gvRegistros.Columns("IngresosFlotantesUS").ColumnEdit = ritTotalFacturaC

                gvRegistros.Columns("EgresosFlotantesUS").ColumnEdit = ritSubTotalD
                gvRegistros.Columns("SaldoFinalUS").ColumnEdit = ritDescuentoD
                gvRegistros.Columns("SaldoBancoUS").ColumnEdit = ritIVAD

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("SaldoInicialUS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "SaldoInicialUS", "{0:n2}")
                gvRegistros.Columns.Item("IngresosUS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IngresosUS", "{0:n2}")
                gvRegistros.Columns.Item("EgresosUS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "EgresosUS", "{0:n2}")
                gvRegistros.Columns.Item("IngresosFlotantesUS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IngresosFlotantesUS", "{0:n2}")

                gvRegistros.Columns.Item("EgresosFlotantesUS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "EgresosFlotantesUS", "{0:n2}")
                gvRegistros.Columns.Item("SaldoFinalUS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "SaldoFinalUS", "{0:n2}")
                gvRegistros.Columns.Item("SaldoBancoUS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "SaldoBancoUS", "{0:n2}")

                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfContabilizarAjusteCuentasME_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

        If gvRegistros.GetFocusedRowCellValue("Asiento Contable") = Nothing Then
            MsgBox("Debe seleccionar una Conciliación ya contabilizada", MsgBoxStyle.OkOnly, "Por favor verifique")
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
            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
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
            objnFG.EjecutarComando(String.Format("  Begin Tran 
                                                    Update bcConciliacion 
                                                    Set 
                                                        [Asiento Contable] = '', 
                                                        Contabilizado = 0 
                                                    Where id_empresa = {0} And 
                                                    [Asiento Contable] Is NULL Commit Tran", IdEmpresa))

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
                    If FilaSeleccionada.Item("Asiento Contable") = vbNullString And FilaSeleccionada.Item("Contabilizado") = False Then
                        objnFG.EjecutarComando(String.Format("Execute spContabilizarAjusteCambiarioCuentasME {0},{1},{2},{3},'{4}','{5}'", IdEmpresa,
                                                 FilaSeleccionada.Item("IdBanco"), FilaSeleccionada.Item("IdCuenta"), FilaSeleccionada.Item("IdConciliacion"),
                                                 FilaSeleccionada.Item("Asiento Contable"), Usuario))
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
                    If FilaSeleccionada.Item("Asiento Contable") <> vbNullString And FilaSeleccionada.Item("Contabilizado") = True Then
                        objnFG.EjecutarComando(String.Format("Execute spDescontabilizarAjusteCambiarioCuentasME {0},{1},{2},{3}", IdEmpresa,
                                                 FilaSeleccionada.Item("IdBanco"), FilaSeleccionada.Item("IdCuenta"), FilaSeleccionada.Item("IdConciliacion")))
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
        Informe.xlTitulo.Text = "Consulta y Contabilización de Ajustes Cambiarios de Cuentas de Banco Moneda Extranjera"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreviewDialog()
    End Sub
End Class