Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraReports.UI
Imports DevExpress.Utils

Public Class xfContabilizarEntradas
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

        Try
            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
            Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            'objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; Select  Q1.IdEntrada," &
            '                                            "Q1.IdAsientoContable," &
            '                                            "Q1.Contabilizada," &
            '                                            "Q1.Fecha," &
            '                                            "Q1.[Numero Referencia] As NoFactura," &
            '                                            "Q1.[Orden Compra]," &
            '                                            "Q1.[Contacto Compra], " &
            '                                            "Q1.IdProveedor," &
            '                                            "Q3.[Razon Social]," &
            '                                            "Q1.[Tipo Entrada]," &
            '                                            "Q1.Credito," &
            '                                            "Q1.[Dias Credito]," &
            '                                            "Q1.Aplicada," &
            '                                            "Q1.IVA," &
            '                                            "SUM(Q2.[Total Entrada]) AS [Total Entrada]," &
            '                                            "/*Q1.Anulada," &
            '                                            "Q2.Id," &
            '                                            "Q5.Descripcion As Articulo," &
            '                                            "Q2.[Unidad Medida]," &
            '                                            "CONVERT(NUMERIC(18,4),Q2.Cantidad) As Cantidad," &
            '                                            "CONVERT(NUMERIC(18,6),Q2.Costo) As Costo," &
            '                                            "CONVERT(NUMERIC(18,6),Q2.[Total Entrada]) As [Total Entrada],*/" &
            '                                            "Q1.IdBodega," &
            '                                            "Q4.Descripcion As Bodega " &
            '                                    "From ciEntradas As Q1 " &
            '                                    "Inner Join ciEntradasDetalle As Q2 On Q1.IdEntrada = Q2.IdEntrada And Q1.id_empresa = {2} " &
            '                                    "Inner Join ciProveedores As Q3 On Q1.IdProveedor = Q3.IdProveedor And Q3.id_empresa = {2} " &
            '                                    "Inner Join ciBodegas As Q4 On Q1.IdBodega = Q4.IdBodega And Q4.id_empresa = {2} " &
            '                                    "/*Inner Join ciCatalogoEP As Q5 On Q2.Id = Q5.IdEquipoProducto*/ " &
            '                                    "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} And Q1.Anulada = 0 And Q1.Aplicada = 1 " &
            '                                    "And [Tipo Entrada] = 'ENTRADA POR AJUSTE'" &
            '                                    "GROUP BY q1.IdEntrada,q1.IdAsientoContable,q1.Contabilizada,q1.Fecha,q1.[Numero Referencia],q1.[Orden Compra]," &
            '                                    "q1.[Contacto Compra],q1.IdProveedor,q3.[Razon Social],q1.[Tipo Entrada],q1.Credito,q1.[Dias Credito],q1.Aplicada," &
            '                                    "q1.IVA,q1.IdBodega,q4.Descripcion", Fi, Ff, IdEmpresa), "Entradas")
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  Q1.IdEntrada,
		                                                        Q1.IdAsientoContable,
                                                                Q1.Contabilizada,
                                                                Q1.Fecha,
                                                                Q1.[Numero Referencia] As NoFactura,
		                                                        Q1.[Orden Compra],
                                                                Q1.[Contacto Compra], 
                                                                Q1.IdProveedor,
                                                                Q3.[Razon Social],
		                                                        Q1.[Tipo Entrada],
                                                                Q1.Credito,
                                                                Q1.[Dias Credito],
                                                                Q1.Aplicada,
                                                                Q1.IVA,
		                                                        SUM(Q2.[Total Entrada]) AS [Total Entrada],
		                                                        Q1.IdBodega,
                                                                Q4.Descripcion As Bodega 
                                                        From ciEntradas As Q1 
                                                        Inner Join ciEntradasDetalle As Q2 On Q1.IdEntrada = Q2.IdEntrada And Q1.id_empresa = Q2.id_empresa
                                                        INNER JOIN ciProveedoresClasificacion AS cpc ON Q1.id_empresa = cpc.id_empresa AND Q1.IdProveedor = cpc.TipoProveedor
                                                        Inner Join ciProveedores As Q3 On cpc.IdProveedor = Q3.IdProveedor AND cpc.id_empresa = Q3.id_empresa 
                                                        Inner Join ciBodegas As Q4 On Q1.IdBodega = Q4.IdBodega And Q1.id_empresa = Q4.id_empresa 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} And Q1.Anulada = 0 And Q1.Aplicada = 1 
                                                        And [Tipo Entrada] IN ('ENTRADA POR AJUSTE','ENTRADA POR DEVOLUCION')
                                                        GROUP BY q1.IdEntrada,
			                                                        q1.IdAsientoContable,
			                                                        q1.Contabilizada,
			                                                        q1.Fecha,
			                                                        q1.[Numero Referencia],
			                                                        q1.[Orden Compra],
			                                                        q1.[Contacto Compra],
			                                                        q1.IdProveedor,
			                                                        q3.[Razon Social],q1.[Tipo Entrada],q1.Credito,q1.[Dias Credito],
                                                                    q1.Aplicada,q1.IVA,q1.IdBodega,q4.Descripcion", Fi, Ff, IdEmpresa), "Entradas")
            If dsm.Tables("Entradas").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("Entradas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                ritCosto.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritCosto.Mask.EditMask = "n2"
                ritTE.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
                ritTE.Mask.EditMask = "n2"

                gvRegistros.Columns("IVA").ColumnEdit = ritCosto
                gvRegistros.Columns("Total Entrada").ColumnEdit = ritTE
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "{0:n4}")
                gvRegistros.Columns.Item("Total Entrada").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Entrada", "{0:n4}")
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfContabilizarEntradas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        'Me.Text = Me.Text & " - Empresa: " & IdEmpresa & " - " & RazonSocial
        ActualizarAP()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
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
                    If FilaSeleccionada.Item("IdAsientoContable") = vbNullString And FilaSeleccionada.Item("Contabilizada") = False Then
                        objnAsientos.spContabilizarEntradas(IdEmpresa, FilaSeleccionada.Item("IdEntrada").ToString, IdAsiento, Usuario)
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
            Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows
            If RegistrosSeleccionados.Length > 0 Then
                Dim FilaSeleccionada As DataRow
                Dim IdAsiento As String = ""
                For Each Fila As Integer In RegistrosSeleccionados
                    FilaSeleccionada = gvRegistros.GetDataRow(Fila)

                    If MesCerrado(Year(FilaSeleccionada.Item("Fecha")), Month(FilaSeleccionada.Item("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If FilaSeleccionada.Item("IdAsientoContable") <> vbNullString And FilaSeleccionada.Item("Contabilizada") = True Then
                        'objnAsientos.spContabilizarEntradas(FilaSeleccionada.Item(0).ToString, IdAsiento, Usuario)
                        'objnFG.EjecutarComando(String.Format("Execute spDescontabilizarEntradas '{0}','{1}','{2}'", FilaSeleccionada.Item(0).ToString, FilaSeleccionada.Item(1).ToString, Usuario))
                        objnFG.EjecutarComando(String.Format("Execute spDescontabilizarEntradas {0},'{1}','{2}','{3}'", IdEmpresa,
                                                             FilaSeleccionada.Item("IdEntrada").ToString, FilaSeleccionada.Item("IdAsientoContable").ToString, Usuario))
                        IdAsiento = vbNullString
                    End If
                Next
                ActualizarAP()
            Else
                MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbConsulta_Click(sender As Object, e As EventArgs) Handles sbConsulta.Click
        Dim Informe As New xrConsultaEntradas

        Informe.PrintableComponentContainer1.PrintableComponent = gcRegistros
        Informe.xlTitulo.Text = "Consulta y Contabilización de Transacciones por Entradas de Bodega"
        Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", deFi.EditValue.ToString, deFf.EditValue.ToString)
        Dim ReportingTool As New ReportPrintTool(Informe)
        ReportingTool.ShowPreviewDialog()
    End Sub

    'Private Function ValidarMesCerrado(Fec As Date) As Boolean
    '    Dim ds As New DataSet

    '    Try
    '        ds = objnFG.Consultas(String.Format("Select Cerrado From cPeriodoFiscal Where Año = {0} And Mes = {1} And id_empresa = {2}", Year(Fec), Month(Fec), IdEmpresa), "ValidarCierre")
    '        If ds.Tables(0).Rows(0).Item(0) = 0 Then
    '            Return False
    '        Else
    '            Return True
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try

    'End Function
End Class