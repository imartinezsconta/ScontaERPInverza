Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.Utils

Public Class xfContabilizarSalidas
    Dim objnFG As New nFuncionesGenerales
    Dim objnAsientos As New nAsientos

    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; Select  Q1.IdSalida,
                                                                Q1.IdAsientoContable,
                                                                Q1.Contabilizada,
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.[Tipo Salida],
                                                                (Select CONVERT(NUMERIC(18, 2),SUM([Total Salida])) From ciSalidasDetalle Where id_empresa = Q1.id_empresa And IdSalida = Q1.IdSalida) As [Total Salida],
                                                                Q1.IdRequisa, 
                                                                Q1.Aplicada,
                                                                Q1.IdBodega,
                                                                Q4.Descripcion As Bodega, 
                                                                Q1.[Cuenta Contable],
                                                                Q2.Descripcion As [Nombre Cuenta Contable] 
                                                        From ciSalidas As Q1 
                                                        Inner Join ciBodegas As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.IdBodega = Q4.IdBodega 
                                                        Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Aplicada = 1 And Q1.Anulada = 0 And Q1.id_empresa = {2}", Fi, Ff, IdEmpresa), "Salidas")
            If dsm.Tables("Salidas").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Salidas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Total Salida").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Salida", "{0:n2}")
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfContabilizarSalidas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        My.Settings.FechaInicial = deFi.EditValue.ToString
        My.Settings.FechaFinal = deFf.EditValue.ToString
        My.Settings.Save()
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrAsientos() With {.DataSource = Nothing}

        If gvRegistros.GetFocusedRowCellValue("IdAsientoContable") = Nothing Then
            MsgBox("Debe seleccionar una Entrada ya contabilizada", MsgBoxStyle.OkOnly, "Por favor verifique")
            DialogodeEspera.Close()
            Exit Sub
        Else
            Informe.DataSource = objnAsientos.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsientoContable"), "", "")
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
                    objnAsientos.spContabilizarSalidas(IdEmpresa, FilaSeleccionada.Item(0).ToString, IdAsiento, Usuario)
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
                If FilaSeleccionada.Item("IdAsientoContable") <> vbNullString And FilaSeleccionada.Item("Contabilizada") = True Then
                    objnFG.EjecutarComando(String.Format("Execute spDescontabilizarSalidas {0},'{1}','{2}','{3}'", IdEmpresa,
                                                         FilaSeleccionada.Item(0).ToString,
                                                         FilaSeleccionada.Item(1).ToString,
                                                         Usuario))
                    IdAsiento = vbNullString
                End If
            Next
            ActualizarAP()
        Else
            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
        End If
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        Dim Informe As New xrConsultaEntradas

        Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        Informe.xlTitulo.Text = "Consulta y Contabilización de Transacciones por Salidas de Bodega"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreviewDialog()
    End Sub
End Class