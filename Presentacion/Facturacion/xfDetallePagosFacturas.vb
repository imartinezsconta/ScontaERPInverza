Imports Negocio
Imports DevExpress.XtraGrid
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Public Class xfDetallePagosFacturas
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub xfDetallePagosFacturas_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarAP()
    End Sub

    Private Sub sbCargar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCargar.Click

        Dim Fi As String
        Dim Ff As String
        Dim ds As New DataSet

        Dim nVC As New GridGroupSummaryItem()
        Dim nVD As New GridGroupSummaryItem()

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

            ds = objnFG.Consultas(String.Format("Select * From dbo.fDetalledePagosClientes({0},'{1}','{2}')", IdEmpresa, Fi, Ff), "DetallePago")

            If ds.Tables(0).Rows.Count > 0 Then
                'nVC.Collection.Clear()
                'nVD.Collection.Clear()

                gcRegistros.DataSource = ds.Tables(0)
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                ritDebe.Mask.EditMask = "n2"
                ritDebe.Mask.UseMaskAsDisplayFormat = True
                ritHaber.Mask.EditMask = "n2"
                ritHaber.Mask.UseMaskAsDisplayFormat = True
                ritTotalFC.Mask.EditMask = "n2"
                ritTotalFC.Mask.UseMaskAsDisplayFormat = True
                ritTotalFD.Mask.EditMask = "n2"
                ritTotalFD.Mask.UseMaskAsDisplayFormat = True

                gvRegistros.Columns.Item("Valor Cordobas").ColumnEdit = ritDebe
                gvRegistros.Columns.Item("Valor Dolares").ColumnEdit = ritHaber
                gvRegistros.Columns.Item("Total Factura").ColumnEdit = ritTotalFC
                gvRegistros.Columns.Item("Total Factura USD").ColumnEdit = ritTotalFD

                gvRegistros.Columns("Razon Social").GroupIndex = 0
                gvRegistros.Columns("NoFactura").GroupIndex = 1

                gvRegistros.ExpandAllGroups()

                nVC.FieldName = "Valor Cordobas"
                nVC.SummaryType = DevExpress.Data.SummaryItemType.Sum
                nVC.ShowInGroupColumnFooter = gvRegistros.Columns("Valor Cordobas")
                nVC.DisplayFormat = "{0:n2}"
                gvRegistros.GroupSummary.Add(nVC)

                nVD.FieldName = "Valor Dolares"
                nVD.SummaryType = DevExpress.Data.SummaryItemType.Sum
                nVD.ShowInGroupColumnFooter = gvRegistros.Columns("Valor Dolares")
                nVD.DisplayFormat = "{0:n2}"
                gvRegistros.GroupSummary.Add(nVD)

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Valor Cordobas").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Valor Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")
            Else
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        'gvRegistros.ShowRibbonPrintPreview()
        Dim Fi As String
        Dim Ff As String
        Dim ds As New DataSet
        Dim dt As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrDetallePagoxClientexFactura

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            dt = objnFG.Consultas(String.Format("Select * From dbo.fDetalledePagosClientes({0},'{1}','{2}')",
                                                IdEmpresa, Fi, Ff), "DetallaPagosxClientexFactura")
            If ds.Tables(0).Rows.Count > 0 Then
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

                Dim Reporte As New xfReportes
                Informe.DataSource = dt.Tables(0)
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xlPeriodoBC.Text = String.Format("Detalle de Pagos x Cientes y Facturas, Período: {0} Al {1}, (C$ y USD$)", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                MsgBox("No hay datos que imprimir")
                DialogodeEspera.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            DialogodeEspera.Close()
        End Try
    End Sub

    Private Sub sbInforme_Click(sender As Object, e As EventArgs)
        'Dim Fi As String
        'Dim Ff As String
        'Dim ds As New DataSet

        'Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        'Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        'Dim Informe As New xrAuxiliarContable

        'Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        'Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        'Try
        '    gcRegistros.DataSource = Nothing
        '    gvRegistros.Columns.Clear()
        '    ds = objnFG.Consultas(String.Format("Select rid,IdAsiento,[No Cheque],Fecha,Descripcion,[Tipo Asiento],[Tipo Documento],Id,Cuenta,[Nombre Cuenta]," &
        '                                        "Documento,SaldoInicial As [Saldo Inicial],DebeCOR AS Debe,HaberCOR As Haber,SaldoFinal As [Saldo Final]," &
        '                                        "Aplicado,Declarado,Revertido,TasaCambio As [Tasa Cambio],Naturaleza  " &
        '                                        "From fLibroAuxiliarContable('{0}','{1}','{2}','{3}','{4}','{5}') Where rid > 0",
        '                                        IdEmpresa, RazonSocial, Usuario, Fi, Ff, gluevCC.GetFocusedRowCellValue("Cuenta")), "LibroAuxiliar")
        '    If ds.Tables(0).Rows.Count > 0 Then
        '        Dim Reporte As New xfReportes
        '        Informe.DataSource = ds.Tables(0)
        '        Informe.Margins = Margenes
        '        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
        '        Informe.xrRazonSocial.Text = RazonSocial
        '        Informe.xlPeriodoBG.Text = String.Format("Libro Auxiliar, Período: {0} Al {1}, (C$)", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
        '        Informe.xlCtaP.Text = String.Format("Cuenta en Análisis: '{0}' : '{1}'", gluevCC.GetFocusedRowCellValue("Cuenta"), gluevCC.GetFocusedRowCellValue("Descripcion"))
        '        Informe.CreateDocument()
        '        Reporte.WindowState = FormWindowState.Maximized
        '        DialogodeEspera.Close()
        '        Reporte.Show(Me)
        '    Else
        '        acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        '        DialogodeEspera.Close()
        '    End If
        'Catch ex As Exception
        '    acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        '    DialogodeEspera.Close()
        'End Try
    End Sub

    Private Sub sbImprimirCliente_Click(sender As Object, e As EventArgs) Handles sbImprimirCliente.Click
        Dim Fi As String
        Dim Ff As String

        Dim ds As New DataSet
        Dim dt As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrDetallePagoxClientexFactura

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            If gvRegistros.RowCount <= 0 Then
                MsgBox("No hay información sobre Clientes en la consulta, por favor haga clic en el botón Cargar", vbOKOnly, "Advertencia")
                DialogodeEspera.Close()
                Exit Sub
            ElseIf gvRegistros.GetFocusedRowCellValue("IdCliente") = Nothing Then
                MsgBox("Debe marcar la fila donde se encuentre el Id del Cliente para continuar", vbOKOnly, "Advertencia")
                DialogodeEspera.Close()
                Exit Sub
            End If
            dt = objnFG.Consultas(String.Format("Select * From dbo.fDetalledePagosClientes({0},'{1}','{2}') Where IdCliente = {3}",
                                                IdEmpresa, Fi, Ff, gvRegistros.GetFocusedRowCellValue("IdCliente")), "DetallaPagosxClientexFactura")
            If ds.Tables(0).Rows.Count > 0 Then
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

                Dim Reporte As New xfReportes
                Informe.DataSource = dt.Tables(0)
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xlPeriodoBC.Text = String.Format("Detalle de Pagos x Ciente y Facturas, Período: {0} Al {1}, (C$ y USD$)", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                MsgBox("No hay datos que imprimir")
                DialogodeEspera.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            DialogodeEspera.Close()
        End Try
    End Sub
End Class