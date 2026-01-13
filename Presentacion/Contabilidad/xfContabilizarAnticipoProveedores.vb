Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.Utils

Public Class xfContabilizarAnticipoProveedores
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
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Update faComprasPagos 
                                                        Set 
                                                            AsientoContable = '',
                                                            Contabilizado = 0 
                                                        Where id_empresa = {2} And 
                                                        AsientoContable Is Null;

                                                        Update faComprasPagos Set IdTipoNC = 0 Where id_empresa = {2} And IdTipoNC Is Null; 
                                                        Select  Q1.IdPago,
                                                                Q1.AsientoContable,
                                                                Q1.Contabilizado,
                                                                Q1.IdCompra,
                                                                Q1.NoFactura,
                                                                Q1.IdDocumentoBanco,
                                                                Q1.Fecha,
                                                                Q1.IdProveedor,
                                                                Q2.[Razon Social],
                                                                Q1.[Tipo Pago],
                                                                Q1.IdTipoNC,
                                                                Q1.Referencia,
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares]
                                                       From faComprasPagos As Q1 
                                                       Inner Join ciProveedoresClasificacion As Q3 On 
                                                            Q1.IdProveedor = Q3.TipoProveedor And 
                                                            Q3.id_empresa = Q1.id_empresa                                                                         
                                                       Inner Join ciProveedores As Q2 On 
                                                            Q3.IdProveedor = Q2.IdProveedor And 
                                                            Q3.id_empresa = Q2.id_empresa 
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And 
                                                       Q1.id_empresa = {2} And [Tipo Pago] = 'Aplicación de Anticipo'
                                                       Order By Q1.Fecha", Fi, Ff, IdEmpresa), "AnticiposProveedores")
            If dsm.Tables("AnticiposProveedores").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("AnticiposProveedores")
                gvRegistros.OptionsView.ColumnAutoWidth = False

                gvRegistros.Columns("Valor Cordobas").ColumnEdit = ritDescuentoC

                gvRegistros.Columns("Valor Dolares").ColumnEdit = ritDescuentoD

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Valor Cordobas").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Valor Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")

                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfContabilizarAnticipoProveedores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

        If gvRegistros.GetFocusedRowCellValue("AsientoContable") = Nothing Then
            MsgBox("Debe seleccionar una Nota de Crédito ya contabilizada", MsgBoxStyle.OkOnly, "Por favor verifique")
            DialogodeEspera.Close()
            Exit Sub
        Else
            Informe.DataSource = objnAsientos.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("AsientoContable"), "", "")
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
                    If FilaSeleccionada.Item("AsientoContable") = vbNullString And FilaSeleccionada.Item("Contabilizado") = False Then
                        objnAsientos.spContabilizarAnticiposAplicadosProveedores(IdEmpresa,
                                                         FilaSeleccionada.Item("IdPago"),
                                                         FilaSeleccionada.Item("IdCompra"),
                                                         FilaSeleccionada.Item("NoFactura"),
                                                         FilaSeleccionada.Item("IdProveedor"),
                                                         FilaSeleccionada.Item("Tipo Pago"),
                                                         FilaSeleccionada.Item("Referencia"),
                                                         FilaSeleccionada.Item("Moneda"),
                                                         FilaSeleccionada.Item("Tasa Cambio"),
                                                         FilaSeleccionada.Item("Tasa Cambio Paralelo"),
                                                         FilaSeleccionada.Item("Valor Cordobas"),
                                                         FilaSeleccionada.Item("Valor Dolares"),
                                                         IdAsiento,
                                                         Usuario)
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
                    If FilaSeleccionada.Item("AsientoContable") <> vbNullString And FilaSeleccionada.Item("Contabilizado") = True Then
                        objnFG.EjecutarComando(String.Format("Execute [spDescontabilizarAnticipoCxP] {0},{1},'{2}','{3}'", IdEmpresa,
                                                 FilaSeleccionada.Item("IdPago"), FilaSeleccionada.Item("AsientoContable"), Usuario))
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
        Informe.xlTitulo.Text = "Consulta y Contabilización de Anticipos Aplicados a Proveedores, Cuentas x Pagar"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreviewDialog()
    End Sub
End Class