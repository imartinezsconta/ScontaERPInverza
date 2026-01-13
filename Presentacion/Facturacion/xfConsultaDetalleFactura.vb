Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports System.IO

Public Class xfConsultaDetalleFactura
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarCliente()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("select DISTINCT Case When Q2.[Razon Social] = 'CLIENTE CONTADO' THEN Q1.[Cliente Contado] ELSE Q2.[Razon Social] END AS [Razon Social] from faFacturas as Q1 Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q1.id_empresa = Q2.id_empresa Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
        gluevCliente.Columns.Clear()
        glueCliente.Properties.DataSource = ds.Tables(0)
        glueCliente.Properties.ValueMember = "IdCliente"
        glueCliente.Properties.DisplayMember = "Razon Social"
        gluevCliente.OptionsView.ColumnAutoWidth = False
        gluevCliente.BestFitColumns()
        glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet


        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))


        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY;
                                                        SELECT * 
                                                        FROM fImprimirDetalleFacturacionxCliente ({0},'{1}','{2}','{3}')
                                                        ORDER BY [Nº Documento];",
                                                        IdEmpresa,
                                                        Fi,
                                                        Ff,
                                                        glueCliente.Text), "DetalleFacturas")

            If dsm.Tables("DetalleFacturas").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleFacturas")
                gvRegistros.OptionsView.ColumnAutoWidth = False

                ritCosto.Mask.EditMask = "n2"
                ritCosto.DisplayFormat.FormatType = FormatType.Numeric
                ritCosto.DisplayFormat.FormatString = "n2"

                ritTE.Mask.EditMask = "n2"
                ritTE.DisplayFormat.FormatType = FormatType.Numeric
                ritTE.DisplayFormat.FormatString = "n2"

                gvRegistros.Columns("Sub Total USD$").ColumnEdit = ritCosto
                gvRegistros.Columns("Sub Total C$").ColumnEdit = ritTE

                gvRegistros.Columns.Item("Sub Total USD$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total USD$", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total C$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total C$", "{0:n2}")
                gvRegistros.Columns.Item("Tipo Cambio").Visible = True
                gvRegistros.Columns.Item("Tipo Cambio").Width = 80
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarDetalleAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY;
                                                        SELECT * 
                                                        FROM fImprimirDetalleFacturacionxClienteconProductos({0},'{1}','{2}','{3}')
                                                        ORDER BY [Nº Documento];",
                                                        IdEmpresa,
                                                        Fi,
                                                        Ff,
                                                        glueCliente.Text), "DetalleFactura")
            gcRegistros.DataSource = dsm.Tables("DetalleFactura")

            If dsm.Tables("DetalleFactura").Rows.Count > 0 Then
                gvRegistros.Columns.Item("Cantidad").Summary.Add(Data.SummaryItemType.Sum, "Cantidad", "{0:n2}")
                gvRegistros.Columns.Item("Total Neto U$").Summary.Add(Data.SummaryItemType.Sum, "Total Neto U$", "{0:n2}")
                gvRegistros.Columns.Item("Total Neto C$").Summary.Add(Data.SummaryItemType.Sum, "Total Neto C$", "{0:n2}")
                gvRegistros.Columns.Item("Impuesto U$").Summary.Add(Data.SummaryItemType.Sum, "Impuesto U$", "{0:n2}")
                gvRegistros.Columns.Item("Impuesto C$").Summary.Add(Data.SummaryItemType.Sum, "Impuesto C$", "{0:n2}")
                gvRegistros.Columns.Item("Venta + Impuesto U$").Summary.Add(Data.SummaryItemType.Sum, "Venta + Impuesto U$", "{0:n2}")
                gvRegistros.Columns.Item("Venta + Impuesto C$").Summary.Add(Data.SummaryItemType.Sum, "Venta + Impuesto C$", "{0:n2}")

                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfConsultaDetalleFactura_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        deFf.Text = Date.Now
        deFi.Text = Date.Now
        CargarCliente()
        CargarAP()
        'ActualizarAP()
        glueCliente.Enabled = True

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub WindowsUIButtonPanel1_ButtonClick(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")

        Try
            Dim ds As New DataSet
            Dim dsm As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Visualizar"
                    ActualizarAP()
                    DialogodeEspera.Close()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Imprimir"

                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrFacturacionCliente() With {.DataSource = Nothing}
                    Dim str As String = String.Empty

                    If gvRegistros.RowCount <= 0 Then
                        MsgBox("No hay datos que imprimir, por favor utilice los botones de visualizar para cargarlos y continuar", vbOKOnly, "Advertencia")
                        DialogodeEspera.Close()
                        Exit Sub
                    End If

                    Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                    Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                    Informe.DataSource = gvRegistros.DataSource
                    Informe.FilterString = gvRegistros.ActiveFilterString
                    If Informe.FilterString <> "" Then
                        Str = Microsoft.VisualBasic.Replace(gvRegistros.ActiveFilter.Criteria.ToString, "[", "{", 1)  'UCase(gvRegistros.GetFilterDisplayText(gvRegistros.ActiveFilter))
                        Informe.xrlFiltro.Text = Microsoft.VisualBasic.Replace(Str, "]", "}", 1)
                    End If

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Format(deFi.EditValue, "dd/MM/yyyy"), Format(deFf.EditValue, "dd/MM/yyyy"))
                    If Moneda = "Dolares" Then
                        Informe.XrTableCell3.Visible = False
                    End If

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
                Case "VisualizarDetalle"
                    ActualizarDetalleAP()
                    DialogodeEspera.Close()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "DetalleFacturacion"
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrDetalleFacturaProductos() With {.DataSource = Nothing}
                    Dim str As String = String.Empty

                    If gvRegistros.RowCount <= 0 Then
                        MsgBox("No hay datos que imprimir, por favor utilice los botones de visualizar para cargarlos y continuar", vbOKOnly, "Advertencia")
                        DialogodeEspera.Close()
                        Exit Sub
                    End If

                    Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                    Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                    Informe.DataSource = gvRegistros.DataSource
                    Informe.FilterString = gvRegistros.ActiveFilterString
                    If Informe.FilterString <> "" Then
                        str = Microsoft.VisualBasic.Replace(gvRegistros.ActiveFilter.Criteria.ToString, "[", "{", 1)  'UCase(gvRegistros.GetFilterDisplayText(gvRegistros.ActiveFilter))
                        Informe.xrlFiltro.Text = Microsoft.VisualBasic.Replace(str, "]", "}", 1)
                    End If

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Format(deFi.EditValue, "dd/MM/yyyy"), Format(deFf.EditValue, "dd/MM/yyyy"))
                    If Moneda = "Dolares" Then
                        Informe.XrTableCell3.Visible = False
                    End If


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
            DialogodeEspera.Close()
        End Try
        DialogodeEspera.Close()
    End Sub

    Private Sub chkCliente_CheckedChanged(sender As Object, e As EventArgs) Handles chkCliente.CheckedChanged
        If chkCliente.Checked = False Then
            glueCliente.Enabled = False
            glueCliente.EditValue = -1
        ElseIf chkCliente.Checked = True Then
            glueCliente.Enabled = True
        End If
    End Sub
End Class