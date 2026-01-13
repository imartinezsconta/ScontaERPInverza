Imports System.ComponentModel
Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.Parameters
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors

Public Class xfGenerarPlanillasAguinaldo
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegNH As New N_NominaHistorico
    Dim objEntNH As New E_Planillas

    Private Sub CargarNominas()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   IdNomina,
                                                        Descripcion,
                                                        [No Patronal],
                                                        [Planillas Generadas] 
                                               From dhNominas 
                                               Where Activa = 1 And id_empresa = {0}", IdEmpresa), "Nominas")
        gluevNomina.Columns.Clear()
        glueNomina.Properties.DataSource = ds.Tables(0)
        glueNomina.Properties.ValueMember = "IdNomina"
        glueNomina.Properties.DisplayMember = "Descripcion"
        glueNomina.Properties.PopupFormSize = New Size(550, 200)
        glueNomina.Properties.View.OptionsView.ColumnAutoWidth = False
        gluevNomina.BestFitColumns()
    End Sub

    Private Sub xfGenerarPlanillasAguinaldo_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            deFP.EditValue = Format(Now(), "dd/MM/yyyy")
            CargarNominas()

            With Me.glueNomina.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub CargarPlanillasGeneradas()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select * From dhPlanillasAguinaldo Where IdNomina = {0} And id_empresa = {1}
                                               Order by IdAguinaldo",
                                              gluevNomina.GetFocusedRowCellValue("IdNomina"),
                                              IdEmpresa), "Planillas")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarNominaNeto(IdN As Integer, IdA As Integer)
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   Q1.IdAguinaldo,Q1.IdNomina,
                                                        Q1.Año,Q1.IdEmpleado,Q2.[Nombre Completo],
                                                        Q1.[Fecha Ingreso],Q1.[Dias a Pagar],
                                                        Q1.[Salario Mes],Q1.[Salario Diario],
                                                        Q1.[Deducciones],Q1.[Neto] 
                                              From dhPlanillasAguinaldoxColaborador As Q1
                                              Inner Join dhColaborador As Q2 On Q1.IdEmpleado = Q2.IdEmpleado And Q1.id_empresa = Q2.id_empresa 
                                              Where Q1.IdAguinaldo = {0} And Q1.IdNomina = {1} And Q1.id_empresa = {2}
                                              And Q1.Año = {3}",
                                              IdA, IdN, IdEmpresa, Year(deFP.EditValue)), "CNN")
        gvNN.Columns.Clear()
        gcNN.DataSource = ds.Tables(0)
        gvNN.OptionsView.ColumnAutoWidth = False
        gvNN.BestFitColumns()
        gvNN.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast
    End Sub

    Private Sub CargarNND(IdN As Integer, IdA As Integer)
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   Q1.IdAguinaldo,
                                                        Q1.IdNomina,
                                                        Q1.Año,
                                                        Q1.IdEmpleado,
                                                        Q3.[Nombre Completo],
                                                        Q1.Linea,
                                                        Q1.IdDeduccion,
                                                        Q2.Descripcion As Deduccion,
                                                        Q1.Monto,
                                                        Q1.IdAP,
                                                        Q1.[Fecha Accion] 
                                            From dhPlanillasAguinaldoxColaboradorDeducciones As Q1 
                                            Inner Join dhDeducciones As Q2 On 
                                                Q1.IdDeduccion = Q2.IdDeduccion 
                                                And Q2.id_empresa = {2} 
                                            Inner Join dhColaborador As Q3 On 
                                                Q1.IdEmpleado = Q3.IdEmpleado And 
                                                Q3.id_empresa = {2} 
                                            Where Q1.IdAguinaldo = {0} And 
                                            Q1.IdNomina = {1} And 
                                            Q1.id_empresa = {2} And 
                                            Q1.Año = {3} 
                                            Order By
                                            Q1.IdNomina, 
                                            Q1.IdEmpleado, Q1.IdDeduccion",
                                            IdA, IdN, IdEmpresa, Year(deFP.EditValue)), "CNNE")
        gvNND.Columns.Clear()
        gcNND.DataSource = ds.Tables(0)
        gvNND.OptionsView.ColumnAutoWidth = False
        gvNND.BestFitColumns()
        gvNND.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast
    End Sub

    Private Sub sbPlanillaBanco_Click(sender As Object, e As EventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrPlanillaBancos  'xrPlanillaPago

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla")
            DialogodeEspera.Close()
            Exit Sub
        End If

        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vPlanillaBancos Where IdNomina = {0} And IdPlanilla = {1} and id_empresa = {2}  Order By IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDPB")

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub

    Private Sub tiRecibos_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiRecibos.ItemClick
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 30)
        Dim InformeM As New xrRecibosdePagoAguinaldo
        Dim Rotulo As String = String.Format("{0}, Periodo: {1}/{2}", gvDatos.GetFocusedRowCellValue("Nombre Nomina"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "0000"))

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdAguinaldo") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla", vbOKOnly, "Advertencia")
            DialogodeEspera.Close()
            Exit Sub
        End If

        InformeM.DataSource = Nothing
        InformeM.DataSource = objNegFG.Consultas(String.Format("Select * From dbo.fImprimirRecibosPlanillaAguinaldo({0},{1},{2},{3}) Order By IdDepartamento",
                                                               IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                               gvDatos.GetFocusedRowCellValue("IdAguinaldo"),
                                                               Year(deFP.EditValue)), "VDPP")

        If InformeM.RowCount > 0 Then
            Dim Reporte As New xfReportes
            InformeM.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = InformeM.PrintingSystem
            InformeM.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub CrearSubReport(ByRef Informe As XtraReport, ByVal Moneda As String)
        'Create a Subreport
        Dim subreport As New XRSubreport()
        Dim gfBand As GroupFooterBand = TryCast(Informe.Bands(BandKind.GroupFooter), GroupFooterBand)
        gfBand.Controls.Add(subreport)

        If Moneda = "C$" Then
            subreport.LocationF = New PointF(0, 35)
        Else
            subreport.LocationF = New PointF(0, 70)
        End If
        subreport.WidthF = Informe.PageWidth - Informe.Margins.Right - Informe.Margins.Left

        'Create a detail Report
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format(IIf(Moneda = "C$", "EXECUTE [spReporteSaldoPrestamoDinamico] {0}",
                                                  "EXECUTE [spReporteSaldoPrestamoDinamicoDolares] {0}"), IdEmpresa), "SaldoPrestamos")
        Dim detailReport As New XtraReport() With {.DataSource = ds}
        InitStyles(detailReport)

        subreport.ReportSource = detailReport
        'Create bands
        'CreateReportHeader(detailReport, "Orders", Color.Gold, 16)

        Dim header As New ReportHeaderBand()
        detailReport.Bands.Add(header)
        header.HeightF = 0

        'Dim label As New XRLabel()
        'header.Controls.Add(label)

        'label.BackColor = labelColor
        'Label.Font = New Font("Arial", 8, FontStyle.Bold)
        'label.Text = caption
        'label.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        'label.LocationF = New PointF(0, 0)

        Dim rep As XtraReport = detailReport.RootReport
        'Label.WidthF = rep.PageWidth - rep.Margins.Right - rep.Margins.Left

        Dim detail As New DetailBand()
        detailReport.Bands.Add(detail)
        detail.HeightF = 0

        ' Creating Header and Detail Tables
        Dim headerTable As New XRTable()
        detailReport.Bands(BandKind.ReportHeader).Controls.Add(headerTable)

        Dim detailTable As New XRTable()
        detail.Controls.Add(detailTable)

        detailTable.BeginInit()
        headerTable.BeginInit()

        Dim headerRow As New XRTableRow()
        headerTable.Rows.Add(headerRow)

        Dim detailRow As New XRTableRow()
        detailTable.Rows.Add(detailRow)

        Dim colCount As Integer = ds.Tables(0).Columns.Count 'templateTable.Columns.Count
        Dim rootReport As XtraReport = detailReport.RootReport
        Dim pageWidth As Integer = (rootReport.PageWidth - (rootReport.Margins.Left + rootReport.Margins.Right))
        Dim colWidth As Single = pageWidth \ colCount
        'Creating an XRTableCell for each column in the corresponding DataTable
        For i As Integer = 0 To colCount - 1
            Dim headerCell As New XRTableCell()
            headerRow.Cells.Add(headerCell)
            'headerCell.WidthF = colWidth
            'headerCell.Text = templateTable.Columns(i).Caption
            headerCell.Borders = DevExpress.XtraPrinting.BorderSide.All
            headerCell.ForeColor = Color.Navy

            Dim detailCell As New XRTableCell()
            detailRow.Cells.Add(detailCell)
            detailCell.Font = New Font("Arial", 8.0, FontStyle.Bold, GraphicsUnit.Pixel)
            detailCell.ForeColor = Color.Navy
            detailCell.WidthF = colWidth
            Select Case ds.Tables(0).Columns(i).DataType.ToString
                Case "System.Int32"
                    headerCell.WidthF = 160
                    headerCell.Text = ds.Tables(0).Columns(i).Caption
                    headerCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    headerCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                    detailCell.WidthF = 160
                    detailCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    detailCell.TextFormatString = "{0:n0}"
                    detailCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                Case "System.String"
                    headerCell.WidthF = 160
                    headerCell.Text = ds.Tables(0).Columns(i).Caption
                    headerCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
                    headerCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                    detailCell.WidthF = 160
                    detailCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    detailCell.TextFormatString = "{0:n2}"
                    detailCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                Case "Datetime"
                Case "System.Decimal"
                    headerCell.WidthF = 200
                    headerCell.Text = ds.Tables(0).Columns(i).Caption
                    headerCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    headerCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                    detailCell.WidthF = 200
                    detailCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    detailCell.TextFormatString = "{0:n2}"
                    detailCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
            End Select
            'detailCell.WidthF = colWidth


            Dim actualDM As String = String.Empty
            'If dataMember = String.Empty Then
            'actualDM = ds.Tables(0).Columns(i).Caption
            'Else
            actualDM = String.Format("{0}", ds.Tables(0).Columns(i).Caption.ToString)
            'End If
            detailCell.DataBindings.Add("Text", ds.Tables(0), actualDM)
            detailCell.Borders = DevExpress.XtraPrinting.BorderSide.All
        Next i

        headerTable.EndInit()
        detailTable.EndInit()

        headerTable.LocationF = New PointF(0, detailReport.Bands(BandKind.ReportHeader).HeightF)
        headerTable.WidthF = pageWidth
        headerTable.Font = New Font("Arial", 8, FontStyle.Bold, GraphicsUnit.Pixel)

        detailTable.LocationF = New PointF(0, 0)
        detailTable.WidthF = pageWidth
        detailTable.BackColor = BackColor
        'Applying styles if necessary
        'If useStyles Then
        detailTable.EvenStyleName = "EvenStyle"
        detailTable.OddStyleName = "OddStyle"
        'End If

        'Add a parameter for filtering
        Dim param As New Parameter() With {.Name = "IdEmpleado", .Type = GetType(String), .Visible = False, .Value = String.Empty}

        detailReport.Parameters.Add(param)
        detailReport.FilterString = "[IdEmpleado]==?IdEmpleado"

        'Handle the Subreport.BeforePrint event for filtering details dynamically
        AddHandler subreport.BeforePrint, AddressOf subreport_BeforePrint
    End Sub

    Private Sub subreport_BeforePrint(ByVal sender As Object, ByVal e As CancelEventArgs)
        Dim subreport As XRSubreport = TryCast(sender, XRSubreport)
        Dim mainReport As XtraReport = TryCast(subreport.Report, XtraReport)

        'Obtain the current CustomerID value for filtering the detail report
        Dim currentCustID As Integer = Val(mainReport.GetCurrentColumnValue("IdEmpleado"))
        subreport.ReportSource.Parameters("IdEmpleado").Value = currentCustID
    End Sub

    Public Shared Sub InitStyles(ByVal rep As XtraReportBase)
        ' Create different odd and even styles
        Dim oddStyle As New XRControlStyle()
        Dim evenStyle As New XRControlStyle()

        ' Specify the odd style appearance
        oddStyle.BackColor = Color.LightBlue
        oddStyle.StyleUsing.UseBackColor = True
        oddStyle.StyleUsing.UseBorders = False
        oddStyle.Name = "OddStyle"

        ' Specify the even style appearance
        evenStyle.BackColor = Color.Transparent 'Color.LightPink
        evenStyle.StyleUsing.UseBackColor = True
        evenStyle.StyleUsing.UseBorders = False
        evenStyle.Name = "EvenStyle"

        ' Add styles to report's style sheet
        rep.RootReport.StyleSheet.AddRange(New XRControlStyle() {oddStyle, evenStyle})
    End Sub

    Private Sub tiImprimirBanco_ItemClick(sender As Object, e As TileItemEventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrPlanillaBancos  'xrPlanillaPago

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla", vbOKOnly, "Advertencia")
            DialogodeEspera.Close()
            Exit Sub
        End If

        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vPlanillaBancos Where IdNomina = {0} And IdPlanilla = {1} and id_empresa = {2}  Order By IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDPBC")

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub

    Private Sub glueNomina_EditValueChanged(sender As Object, e As EventArgs) Handles glueNomina.EditValueChanged
        CargarPlanillasGeneradas()
    End Sub

    Private Sub glueNomina_QueryPopUp(sender As Object, e As CancelEventArgs) Handles glueNomina.QueryPopUp
        gluevNomina.Columns.Item("IdNomina").Width = 80
        gluevNomina.Columns.Item("Descripcion").Width = 200
        gluevNomina.Columns.Item("No Patronal").Width = 120
        gluevNomina.Columns.Item("Planillas Generadas").Width = 100
    End Sub

    Private Sub tiGenerarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiGenerarPlanilla.ItemClick
        Dim ds As New DataSet
        Dim msg As String = ""

        If glueNomina.EditValue = Nothing Or glueNomina.EditValue = -1 Then
            MsgBox("Debe elegir la nómina padre para poder generar una nueva planilla, por favor verifique", MsgBoxStyle.OkOnly, "Advertencia")
            Exit Sub
        End If

        Try
            Dim Fi As String = Year(deFP.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFP.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFP.EditValue).ToString.PadLeft(2, "0")
            If gvDatos.GetFocusedRowCellValue("IdAguinaldo") Is Nothing Then
                objNegFG.EjecutarComando(String.Format("Execute dbo.spGeneraryCalcularAguinaldo {0},{1},'{2}',{3},'{4}'", IdEmpresa,
                                                        0, Fi, glueNomina.EditValue, Usuario))
            Else
                objNegFG.EjecutarComando(String.Format("Execute dbo.spGeneraryCalcularAguinaldo {0},{1},'{2}',{3},'{4}'", IdEmpresa,
                                                        gvDatos.GetFocusedRowCellValue("IdAguinaldo"), Fi, gvDatos.GetFocusedRowCellValue("IdNomina"), Usuario))
            End If
            MsgBox("Operación Realizada con Éxito - Planilla de Aguinaldo Generada correctamente ", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
            CargarPlanillasGeneradas()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tiAprobarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiAprobarPlanilla.ItemClick
        Dim Fi As String = Year(deFP.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFP.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFP.EditValue).ToString.PadLeft(2, "0")

        If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo")) Then
            If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdAguinaldo") <> 0 Then
                Try
                    objNegFG.EjecutarComando(String.Format("Update dhPlanillasAguinaldo Set Aprobado = 1, [Fecha Aprobacion] = '{0}', um = '{5}', fm = GETDATE() " &
                                                           "Where id_empresa = {1} And IdAguinaldo = {2} And IdNomina = {3} And Año = {4} ",
                                                           Fi, IdEmpresa, gvDatos.GetFocusedRowCellValue("IdAguinaldo"), gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                           Year(deFP.EditValue), Usuario))
                    CargarPlanillasGeneradas()
                    MsgBox("Operación Realizada con Exito, la Planilla por Décimo Tercer Mes, ha sido aprobada!!!")
                    ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo"))
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        Else
            MsgBox("La Planilla no ha sido Calculada, no se puede Aprobar así", vbInformation + vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Function VerificarPlanillaCalculada(IdN As Integer, IdA As Integer) As Boolean
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Case When SUM(Neto) Is Null Then 0 Else SUM(Neto) End From dhPlanillasAguinaldoxColaborador " &
                                              "Where id_empresa = {0} And IdNomina = {1} And IdAguinaldo = {2} And Año = {3}",
                                              IdEmpresa, IdN, IdA, Year(deFP.EditValue)), "AguinaldoCalculado")
        If ds.Tables(0).Rows(0).Item(0) > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub tiImprimirPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiImprimirPlanilla.ItemClick
        Dim Margenes As New Printing.Margins(30, 30, 30, 30)
        Dim ds As New DataSet
        Dim dsFirmas As New DataSet
        Dim dsData As New DataSet
        Dim sFecha As String = Year(deFP.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFP.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFP.EditValue).ToString.PadLeft(2, "0")

        ds = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdAguinaldo") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        If cePreliminar.Checked Then
            Dim Informe As New xrPlanillaAguinaldoPreliminar

            dsData = objNegFG.Consultas(String.Format("
                EXECUTE [spGeneraryCalcularAguinaldoPreliminar]
	                {0},
	                0,
	                '{1}',
	                {2},
	                '{3}';",
            IdEmpresa,
            sFecha,
            gvDatos.GetFocusedRowCellValue("IdNomina"),
            Usuario), "AP")

            Informe.DataSource = Nothing
            Informe.DataSource = dsData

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

            If Informe.RowCount > 0 Then
                dsFirmas = objNegFG.Consultas(String.Format("Select Elabora,Revisa,Autoriza From dhNominas Where id_empresa = {0} And " &
                                                            "IdNomina = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina")), "Firmas")

                CrearEtiquetasGH(Informe, dsData)

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")

                Dim Reporte As New xfReportes

                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xrlElaboro.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(0)), "", dsFirmas.Tables(0).Rows(0).Item(0))
                Informe.xrlReviso.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(1)), "", dsFirmas.Tables(0).Rows(0).Item(1))
                Informe.xrlAutorizo.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(2)), "", dsFirmas.Tables(0).Rows(0).Item(2))

                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.ShowDialog()
            Else
                MsgBox("No hay datos que imprimir")
            End If
        Else
            Dim Informe As New xrPlanillaAguinaldo

            dsData = objNegFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirPlanillaAguinaldo({0},{1},{2},'{3}')",
                IdEmpresa,
                gvDatos.GetFocusedRowCellValue("IdAguinaldo"),
                gvDatos.GetFocusedRowCellValue("IdNomina"),
                Year(deFP.EditValue)), "VDET")

            Informe.DataSource = Nothing
            Informe.DataSource = dsData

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

            If Informe.RowCount > 0 Then
                dsFirmas = objNegFG.Consultas(String.Format("Select Elabora,Revisa,Autoriza From dhNominas Where id_empresa = {0} And " &
                                                            "IdNomina = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina")), "Firmas")

                CrearEtiquetasGH(Informe, dsData)

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")

                Dim Reporte As New xfReportes

                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xrlElaboro.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(0)), "", dsFirmas.Tables(0).Rows(0).Item(0))
                Informe.xrlReviso.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(1)), "", dsFirmas.Tables(0).Rows(0).Item(1))
                Informe.xrlAutorizo.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(2)), "", dsFirmas.Tables(0).Rows(0).Item(2))

                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.ShowDialog()
            Else
                MsgBox("No hay datos que imprimir")
            End If
        End If
    End Sub

    Private Sub CrearEtiquetasGH(reporte As XtraReportBase, ds As DataSet)
        Dim ghDepartamento As New ReportHeaderBand
        Debug.Print(reporte.Bands.Item(0).Name.ToString)
    End Sub

    Private Sub ActualizarDetallePlanilla(IdN As Integer, IdA As Integer)
        Try
            CargarNominaNeto(IdN, IdA)
            'CargarNNI(IdN, IdP)
            CargarNND(IdN, IdA)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_Click(sender As Object, e As EventArgs) Handles gvDatos.Click
        Try
            CargarNominaNeto(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo"))
            'CargarNNI(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
            CargarNND(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo"))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tiReporteBancos_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiReporteBancos.ItemClick
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrPlanillaBancosAguinaldo

        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdAguinaldo") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimir el reporte", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("SELECT * FROM dbo.fPlanillaBancosAguinaldo({0},{1},{2},{3})",
                                                              IdEmpresa,
                                                              gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                              gvDatos.GetFocusedRowCellValue("IdAguinaldo"),
                                                              Year(deFP.EditValue)), "VDET")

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

        If Informe.RowCount > 0 Then
            Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")

            Dim Reporte As New xfReportes

            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.xrRazonSocial.Text = RazonSocial

            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            MsgBox("No hay datos que imprimir")
        End If
    End Sub

    Private Sub glueNomina_Popup(sender As Object, e As EventArgs) Handles glueNomina.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub tiDesaprobarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiDesaprobarPlanilla.ItemClick
        Dim Fi As String = Year(deFP.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFP.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFP.EditValue).ToString.PadLeft(2, "0")

        'If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo")) Then
        If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdAguinaldo") <> 0 Then
            Try
                objNegFG.EjecutarComando(String.Format("Update dhPlanillasAguinaldo Set Aprobado = 0, [Fecha Aprobacion] = NULL, um = '{4}', fm = GETDATE() " &
                                                        "Where id_empresa = {0} And IdAguinaldo = {1} And IdNomina = {2} And Año = {3} ",
                                                        IdEmpresa, gvDatos.GetFocusedRowCellValue("IdAguinaldo"), gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                        Year(deFP.EditValue), Usuario))
                CargarPlanillasGeneradas()
                MsgBox("Operación Realizada con Exito, la Planilla por Décimo Tercer Mes, ha sido Desaprobada!!!")
                ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo"))
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else
            MsgBox("Debe seleccionar la planilla de aguinaldo a Desaprobar primero, por favor verifique", vbOKOnly, "Advertencia")
        End If
        'Else
        '    MsgBox("La Planilla no ha sido Calculada, no se puede Aprobar así", vbInformation + vbOKOnly, "Advertencia")
        'End If
    End Sub

    Private Sub tiPagar_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiPagar.ItemClick
        Dim dsm As New DataSet

        If gvDatos.GetFocusedRowCellValue("Aprobado") Then
            If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo")) Then
                If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdAguinaldo") <> 0 Then
                    Try
                        objNegFG.EjecutarComando(String.Format("IF NOT EXISTS(
                                                                    Select  IdAguinaldo
                                                                    From dhPlanillasxColaboradorExcluidosAguinaldo
                                                                    Where id_empresa = {0} And
                                                                    IdNomina = {1} And
                                                                    IdAguinaldo = {2} And 
                                                                    [Año] = {3}
                                                                )
                                                                BEGIN
                                                                    INSERT INTO dhPlanillasxColaboradorExcluidosAguinaldo
                                                                    (
                                                                     id_empresa,
                                                                     IdNomina,
                                                                     IdAguinaldo,
                                                                     [Año],
                                                                     IdEmpleado,
                                                                     [Nombre Completo],
                                                                     Cargo,
                                                                     [Neto a Recibir],
                                                                     [Neto a Pagar],
                                                                     Excluido,
                                                                     uc,
                                                                     um,
                                                                     fc,
                                                                     fm
                                                                    )
                                                                    SELECT
                                                                     dpc.id_empresa,
                                                                     dpc.IdNomina,
                                                                     dpc.IdAguinaldo,
                                                                     dpc.[Año],
                                                                     dpc.IdEmpleado,
                                                                     dc.[Nombre Completo],
                                                                     dp.Descripcion,
                                                                     dpc.[Neto],
                                                                     dpc.[Neto],
                                                                     0,
                                                                     dpc.uc,
                                                                     NULL,
                                                                     GETDATE(),
                                                                     NULL	
                                                                    FROM dhPlanillasAguinaldoxColaborador AS dpc
                                                                    INNER JOIN dhPlanillasAguinaldo AS dpa ON
                                                                     dpa.id_empresa = dpc.id_empresa AND
                                                                     dpa.IdNomina = dpc.IdNomina AND
                                                                     dpa.IdAguinaldo = dpc.IdAguinaldo AND
                                                                     dpa.[Año] = dpc.[Año]
                                                                    INNER JOIN dhColaborador AS dc ON 
                                                                     dc.id_empresa = dpc.id_empresa AND 
                                                                     dc.IdNomina = dpc.IdNomina AND 
                                                                     dc.IdEmpleado = dpc.IdEmpleado
                                                                    INNER JOIN dhPuestos AS dp ON 
                                                                     dp.id_empresa = dc.id_empresa AND 
                                                                     dp.IdPuesto = dc.IdPuesto
                                                                    WHERE dpc.id_empresa = {0} AND
                                                                    dpc.IdNomina = {1} AND
                                                                    dpc.IdAguinaldo = {2} AND 
                                                                    (dpa.Pagado = 0 Or dpa.Pagado Is Null) AND 
                                                                    dpc.[Año] = {3}
                                                                END;", IdEmpresa,
                                                                gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                                gvDatos.GetFocusedRowCellValue("IdAguinaldo"),
                                                                gvDatos.GetFocusedRowCellValue("Año")))
                        Dim fPago As New xfSelectBancoPagoPlanillaAguinaldo

                        dsm = objNegFG.Consultas(String.Format("SELECT	ctc.ValorOficial
                                                            FROM cTasaCambio AS ctc
                                                            WHERE ctc.Fecha = EOMONTH('{0}')", deFP.EditValue), "TCFM")
                        If dsm.Tables(0).Rows.Count = 0 Then
                            fPago.tasaCambioFM = 0.0000
                        Else
                            fPago.tasaCambioFM = dsm.Tables(0).Rows(0).Item(0)
                        End If

                        fPago.teIdNomina.EditValue = gvDatos.GetFocusedRowCellValue("IdNomina")
                        fPago.teIdPlanilla.EditValue = gvDatos.GetFocusedRowCellValue("IdAguinaldo")
                        fPago.deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Fin")
                        fPago.deFecha.Properties.ReadOnly = True
                        fPago.Show()

                        ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo"))
                        gvDatos.MoveLast()
                        CargarPlanillasGeneradas()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        gvDatos.MoveLast()
                    End Try
                End If
            Else
                MsgBox("La Planilla no ha sido Calculada, no se puede Aprobar así", vbInformation + vbOKOnly, "Advertencia")
            End If
        Else
            MsgBox("No se puede marcar como Pagada la Planilla pues no esta Aprobada, por favor verifique", vbInformation + vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub tiRevertirPago_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiRevertirPago.ItemClick
        Dim dsm As New DataSet

        Try
            If PermisoAdministrador = False Then
                MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), Month(gvDatos.GetFocusedRowCellValue("Fecha Fin"))) Then
                MsgBox("No se puede eliminar el pago esta Planilla de Aguinaldo porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvDatos.GetFocusedRowCellValue("Aprobado") Then
                If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo")) Then
                    If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdAguinaldo") <> 0 Then
                        Try
                            Dim fEliminarPago As New xfEliminarPagoAguinaldo

                            fEliminarPago.IdNomina = gvDatos.GetFocusedRowCellValue("IdNomina")
                            fEliminarPago.IdAguinaldo = gvDatos.GetFocusedRowCellValue("IdAguinaldo")
                            fEliminarPago.Show()

                            ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdAguinaldo"))
                            CargarPlanillasGeneradas()
                            gvDatos.MoveLast()
                        Catch ex As Exception
                            MsgBox(ex.Message)
                            gvDatos.MoveLast()
                        End Try
                    End If
                Else
                    MsgBox("La Planilla de Aguinaldo no ha sido Calculada, no se puede Aprobar así", vbInformation + vbOKOnly, "Advertencia")
                End If
            Else
                MsgBox("No se puede marcar como Pagada la Planilla de Aguinaldo pues no esta Aprobada, por favor verifique", vbInformation + vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class