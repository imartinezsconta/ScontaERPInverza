Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.IO

Public Class xfConsultaDetalleNotaCreditoClientes
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format(" SET DATEFORMAT DMY; 
                                                         SELECT	ffp.Fecha,
		                                                        ffp.[Tipo Pago],
		                                                        ftnc.[Revierte IVA],
		                                                        ffp.NoFactura,
		                                                        fc.[Razon Social],
		                                                        ffp.Moneda,
		                                                        IIF(ftnc.[Revierte IVA] = 1,(ffp.[Valor Dolares] / 1.15),ffp.[Valor Dolares]) AS [Sub Total U$],
		                                                        ffp.[Tasa Cambio] AS [Tipo Cambio],
		                                                        IIF(ftnc.[Revierte IVA] = 1,(ffp.[Valor Cordobas] / 1.15),ffp.[Valor Cordobas]) AS [Sub Total C$],
		                                                        (ffp.[Valor Dolares] - IIF(ftnc.[Revierte IVA] = 1,(ffp.[Valor Dolares] / 1.15),ffp.[Valor Dolares])) AS [IVA U$],
		                                                        (ffp.[Valor Cordobas] - IIF(ftnc.[Revierte IVA] = 1,(ffp.[Valor Cordobas] / 1.15),ffp.[Valor Cordobas])) AS [IVA C$],
		                                                        ffp.[Valor Cordobas] As [Total],
		                                                        IIF(ffp.Anulado = 1,'Anulada','Activa') As Estado
                                                        FROM faFacturasPagos AS ffp
                                                        INNER JOIN faClientes AS fc ON 
	                                                        fc.id_empresa = ffp.id_empresa AND 
	                                                        fc.IdCliente = ffp.IdCliente
                                                        INNER JOIN faTiposNotasCredito AS ftnc ON 
	                                                        ftnc.id_empresa = ffp.id_empresa AND 
	                                                        ftnc.IdTipoNC = ffp.IdTipoNC
                                                        WHERE ffp.id_empresa = {2} AND 
                                                        ffp.[Tipo Pago] = 'Nota de Crédito' AND
                                                        ffp.Fecha >= '{0}' And ffp.Fecha <= '{1}' 
                                                        Order By ffp.Fecha", Fi, Ff, IdEmpresa), "DetalleNotaCredito")

            If dsm.Tables("DetalleNotaCredito").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleNotaCredito")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Sub Total U$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total U$", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total C$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total C$", "{0:n2}")
                gvRegistros.Columns.Item("IVA U$").Summary.Add(Data.SummaryItemType.Sum, "IVA U$", "{0:n2}")
                gvRegistros.Columns.Item("IVA C$").Summary.Add(Data.SummaryItemType.Sum, "IVA C$", "{0:n2}")
                gvRegistros.Columns.Item("Total").Summary.Add(Data.SummaryItemType.Sum, "Total", "{0:n2}")
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfConsultaDetalleNotaCreditoClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim FechaI As Date = deFf.EditValue
        Dim FechaF As Date = deFi.EditValue

        FechaI.ToString("dd-MM-yyyy")
        FechaF.ToString("dd-MM-yyyy")

        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub WindowsUIButtonPanel1_ButtonClick(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Visualizar"
                    ActualizarAP()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Imprimir"

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrDetalleNotasCreditoCliente() With {.DataSource = Nothing}
                    Dim Str As String = String.Empty

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                    If gvRegistros.RowCount <= 0 Then
                        MsgBox("No hay datos que imprimir, por favor utilice los botones de visualizar para cargarlos y continuar", vbOKOnly, "Advertencia")
                        DialogodeEspera.Close()
                        Exit Sub
                    End If

                    Informe.DataSource = gvRegistros.DataSource
                    Informe.FilterString = gvRegistros.ActiveFilterString
                    If Informe.FilterString <> "" Then
                        Str = Microsoft.VisualBasic.Replace(gvRegistros.ActiveFilter.Criteria.ToString, "[", "{", 1)
                        Informe.xrlFiltro.Text = Microsoft.VisualBasic.Replace(Str, "]", "}", 1)
                    End If

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Format(deFi.EditValue, "dd/MM/yyyy"), Format(deFf.EditValue, "dd/MM/yyyy"))

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Informe.xrlEmpresa.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
            End Select

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class