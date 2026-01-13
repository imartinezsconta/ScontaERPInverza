Imports DevExpress.Utils
Imports Negocio
Imports DevExpress.XtraGrid
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Public Class xfAntiguedadSaldoCxP
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarDatos(Opc As Integer)
        Dim ds As New DataSet
        Dim nST As New GridGroupSummaryItem()
        Dim nIR As New GridGroupSummaryItem()
        Dim nAL As New GridGroupSummaryItem()
        Dim nIV As New GridGroupSummaryItem()
        Dim nTo As New GridGroupSummaryItem()
        Dim nSa As New GridGroupSummaryItem()
        Dim nCo As New GridGroupSummaryItem()
        Dim nPr As New GridGroupSummaryItem()
        Dim nSe As New GridGroupSummaryItem()
        Dim nTe As New GridGroupSummaryItem()

        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        If deFecha.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFecha.Focus()
        Else
            If Opc = 1 Then
                ds = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosProveedores({0},'{1}') Order By IdProveedor,Fecha ", IdEmpresa, sFecha), "AntiguedadSaldoCxP")
            Else
                ds = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosProveedoresMN({0},'{1}') Order By IdProveedor,Fecha ", IdEmpresa, sFecha), "AntiguedadSaldoCxP")
            End If

            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)

            If Opc = 1 Then
                gvRegistros.Columns("Moneda").GroupIndex = 0
                gvRegistros.ExpandAllGroups()
            End If

            nST.FieldName = "Sub Total"
            nST.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nST.ShowInGroupColumnFooter = gvRegistros.Columns("Sub Total")
            nST.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nST)

            nIV.FieldName = "IVA"
            nIV.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nIV.ShowInGroupColumnFooter = gvRegistros.Columns("IVA")
            nIV.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nIV)

            nIR.FieldName = "Retencion IR"
            nIR.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nIR.ShowInGroupColumnFooter = gvRegistros.Columns("Retencion IR")
            nIR.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nIR)

            nAL.FieldName = "Retencion Alcaldia"
            nAL.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nAL.ShowInGroupColumnFooter = gvRegistros.Columns("Retencion Alcaldia")
            nAL.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nAL)

            nTo.FieldName = "Total"
            nTo.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nTo.ShowInGroupColumnFooter = gvRegistros.Columns("Total")
            nTo.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nTo)

            nSa.FieldName = "Saldo"
            nSa.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nSa.ShowInGroupColumnFooter = gvRegistros.Columns("Saldo")
            nSa.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nSa)

            nCo.FieldName = "Corriente"
            nCo.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nCo.ShowInGroupColumnFooter = gvRegistros.Columns("Corriente")
            nCo.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nCo)

            nPr.FieldName = "1-30 días"
            nPr.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nPr.ShowInGroupColumnFooter = gvRegistros.Columns("1-30 días")
            nPr.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nPr)

            nSe.FieldName = "31-60 días"
            nSe.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nSe.ShowInGroupColumnFooter = gvRegistros.Columns("31-60 días")
            nSe.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nSe)

            nTe.FieldName = "Más de 61 días"
            nTe.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nTe.ShowInGroupColumnFooter = gvRegistros.Columns("Más de 61 días")
            nTe.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nTe)

            If Opc = 0 Then
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "{0:n2}")
                gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "{0:n2}")
                gvRegistros.Columns.Item("Retencion IR").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Retencion IR", "{0:n2}")
                gvRegistros.Columns.Item("Retencion Alcaldia").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Retencion Alcaldia", "{0:n2}")
                gvRegistros.Columns.Item("Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total", "{0:n2}")
                gvRegistros.Columns.Item("Saldo").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Saldo", "{0:n2}")
                gvRegistros.Columns.Item("Corriente").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Corriente", "{0:n2}")
                gvRegistros.Columns.Item("1-30 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "1-30 días", "{0:n2}")
                gvRegistros.Columns.Item("31-60 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "31-60 días", "{0:n2}")
                gvRegistros.Columns.Item("Más de 61 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Más de 61 días", "{0:n2}")
            End If

            gvRegistros.BestFitColumns()
        End If
    End Sub

    Private Sub sbGP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbGP.Click
        Try
            CargarDatos(rgOpcion.SelectedIndex)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfAntiguedadSaldoCxP_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Fec As Date = Now
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, Fec, deFecha.EditValue, False)
    End Sub

    Private Sub sbImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImprimir.Click
        Dim Ff As String
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrAntiguedadSaldoProveedores

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            Informe.DataSource = Nothing
            If rgOpcion.SelectedIndex = 1 Then
                Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosProveedores({0},'{1}') Order By Moneda,IdProveedor,Fecha", IdEmpresa, Ff), "SaldoProveedores")
            Else
                Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosProveedoresMN({0},'{1}') Order By Moneda,IdProveedor,Fecha", IdEmpresa, Ff), "SaldoProveedores")
            End If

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
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xlPeriodo.Text = "(AL: " & Ff & ")"
                If rgOpcion.SelectedIndex = 1 Then
                    Informe.xlPeriodoBG.Text = "Valores Expresados en C$ y USD$"
                    Informe.ghMoneda.Visible = True
                    Informe.gfMoneda.Visible = True
                    Informe.rfAntiguedad.Visible = False
                Else
                    Informe.xlPeriodoBG.Text = "Valores Expresados en C$"
                    Informe.ghMoneda.Visible = False
                    Informe.gfMoneda.Visible = False
                    Informe.rfAntiguedad.Visible = True
                End If
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub sbImprimirCliente_Click(sender As Object, e As EventArgs) Handles sbImprimirCliente.Click
        If gvRegistros.GetFocusedRowCellValue("IdProveedor") = Nothing Then
            MsgBox("Debe Seleccionar un Cliente para Imprimir el Informe", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        Dim Ff As String
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrAntiguedadSaldoProveedores

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            Informe.DataSource = Nothing
            If rgOpcion.SelectedIndex = 1 Then
                Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosProveedores({0},'{1}') Where IdProveedor = {2} Order By Moneda,IdProveedor,Fecha",
                                                                IdEmpresa, Ff, gvRegistros.GetFocusedRowCellValue("IdProveedor")), "SaldoProveedores")
            Else
                Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosProveedoresMN({0},'{1}') Where IdProveedor = {2} Order By Moneda,IdProveedor,Fecha",
                                                                IdEmpresa, Ff, gvRegistros.GetFocusedRowCellValue("IdProveedor")), "SaldoProveedores")
            End If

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
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Informe.gfCliente.Visible = False
                If rgOpcion.SelectedIndex = 1 Then
                    Informe.ghMoneda.Visible = True
                    Informe.gfMoneda.Visible = True
                    Informe.rfAntiguedad.Visible = False
                Else
                    Informe.ghMoneda.Visible = False
                    Informe.gfMoneda.Visible = False
                    Informe.rfAntiguedad.Visible = True
                End If
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xlPeriodo.Text = "(AL: " & Ff & ")"
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub
End Class