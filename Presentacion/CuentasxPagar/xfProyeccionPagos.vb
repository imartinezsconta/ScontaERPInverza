Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.IO

Public Class xfProyeccionPagos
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

            If rgOpcion.SelectedIndex = 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format(" /*SET DATEFORMAT DMY; Select  FC.id_empresa,
                                                                Convert(varchar, fc.Fecha, 103) As Fecha,
                                                                fc.NoFactura,
                                                                fc.[Tipo Compra],
                                                                cpc.TipoProveedor,        
                                                                cp.[Razon Social],
                                                                fc.[Tasa Cambio],
                                                                CASE WHEN fc.Moneda = 'USD$' THEN 
                                                                   fc.[Sub Total Dolares]
                                                                   Else 0 
                                                                End As [Sub Total Dolares],
                                                                fc.[Sub Total] AS [Sub Total C$],
                                                               fc.IVA,
                                                               fc.uc,
                                                               fc.fc,
                                                               fc.um,
                                                               fc.fm
                                                        FROM faCompras AS fc
                                                        INNER JOIN ciProveedoresClasificacion AS cpc ON fc.id_empresa = cpc.id_empresa AND fc.IdProveedor = cpc.TipoProveedor
                                                        INNER JOIN ciProveedores AS cp ON cpc.id_empresa = cp.id_empresa AND cpc.IdProveedor = cp.IdProveedor
                                                        INNER JOIN ciTipoProveedor AS Q3 ON Q3.id_empresa = cp.id_Empresa  AND Q3.IdTipoProveedor = cpc.IdTipoProveedor 
                                                        Where fc.Fecha >= '{0}' And fc.Fecha <= '{1}' And fc.id_empresa = {2} Order By fc.Fecha*/
                                                        SELECT *
                                                        FROM dbo.[fProyeccionPagosCxPDetalle]({2},'{0}','{1}','{3}')
                                                        ORDER BY [Fecha Vencimiento];
                                                        ", Fi, Ff, IdEmpresa, True), "DetalleCxP")
            Else
                objnFG.ConsultaEspecial(dsm, String.Format(" SELECT *
                                                        FROM dbo.[fProyeccionPagosCxPDetalle]({2},'{0}','{1}','{3}')
                                                        ORDER BY [Fecha Vencimiento];
                                                        ", Fi, Ff, IdEmpresa, False), "DetalleCxP")
            End If

            If dsm.Tables("DetalleCxP").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleCxP")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")
                gvRegistros.Columns.Item("Tasa Cambio").Visible = True
                gvRegistros.Columns.Item("Tasa Cambio").Width = 80
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfProyeccionPagos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            deFf.Text = Date.Now
            deFi.Text = Date.Now
            CargarAP()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
            Dim dt As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
            Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Visualizar"
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    ActualizarAP()
                    ModuloAccesado = 9
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrProyeccionPagosDetalle() With {.DataSource = Nothing}

                    If rgOpcion.SelectedIndex = 0 Then
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT *
                                                        FROM dbo.[fProyeccionPagosCxPDetalle]({0},'{1}','{2}','{3}')
                                                       ORDER BY [Fecha Vencimiento];", IdEmpresa, Fi, Ff, True), "DetalleCxP")
                        Informe.xrlMoneda.Text = "(EXPRESADO EN CORDOBAS)"
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT *
                                                        FROM dbo.[fProyeccionPagosCxPDetalle]({0},'{1}','{2}','{3}')
                                                       ORDER BY [Fecha Vencimiento];", IdEmpresa, Fi, Ff, False), "DetalleCxP")
                        Informe.xrlMoneda.Text = "(EXPRESADO EN DOLARES)"
                    End If

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    'Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Format(deFi.EditValue, "dd/MM/yyyy"), Format(deFf.EditValue, "dd/MM/yyyy"))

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
                        Informe.xlPeriodoBC.Text = RazonSocial
                        Informe.xrlPeriodo.Text = String.Format("Período del: {0} al: {1}", Format(deFi.EditValue, "dd/MM/yyyy"), Format(deFf.EditValue, "dd/MM/yyyy"))
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.ShowDialog()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Grafico"
                    Colores = 0
                    Dim tabla As String = "fcProyeccionPagos" & Usuario
                    'Dim ds As New DataSet

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrProyeccionPagoCxP

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    objnFG.EjecutarComando(String.Format("Execute spProyeccionPagosCxP {0},'{1}','{2}','{3}'",
                                                                            IdEmpresa,
                                                                            Fi,
                                                                            Ff,
                                                                            Usuario))
                    dt = objnFG.Consultas(String.Format("   SELECT	c.COLUMN_NAME
                                                            FROM INFORMATION_SCHEMA.[COLUMNS] AS c
                                                            WHERE c.TABLE_NAME = '{0}'", tabla), "T")

                    Try
                        'For i = 0 To dt.Tables(0).Rows.Count - 1
                        '    Dim serie As New Series(dt.Tables(0).Rows(i).Item(0).ToString, ViewType.Bar)
                        '    serie.ArgumentDataMember = String.Format("{0}.{1}", tabla, dt.Tables(0).Rows(i).Item(0).ToString)
                        '    serie.ColorDataMember = String.Format("{0}.{1}", tabla, dt.Tables(0).Rows(i).Item(0).ToString)
                        '    serie.ValueDataMembers.AddRange(New String() {String.Format("{0}.{1}", tabla, dt.Tables(0).Rows(i).Item(0).ToString)})
                        '    serie.Name = dt.Tables(0).Rows(i).Item(0).ToString
                        '    Informe.XrChart1.Series.Add(serie)
                        'Next i

                        Informe.DataSource = Nothing
                        'Informe.DataSource = objnFG.Consultas(String.Format("Select * From {0}", tabla), "PP")
                        If rgOpcion.SelectedIndex = 0 Then
                            Informe.DataSource = objnFG.Consultas(String.Format("Select * From fProyeccionPagosCxP({0},'{1}','{2}','{3}')",
                                                                            IdEmpresa, Fi, Ff, True), "PP")
                            Informe.xrlMoneda.Text = "(EXPRESADO EN CORDOBAS)"
                        Else
                            Informe.DataSource = objnFG.Consultas(String.Format("Select * From fProyeccionPagosCxP({0},'{1}','{2}','{3}')",
                                                                            IdEmpresa, Fi, Ff, False), "PP")
                            Informe.xrlMoneda.Text = "(EXPRESADO EN DOLARES)"
                        End If
                        'Informe.DataSource = objnFG.Consultas(String.Format("Select * From fProyeccionPagosCxP({0},'{1}','{2}')",
                        '                                                    IdEmpresa, Fi, Ff), "PP")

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
                            Informe.xlPeriodoBC.Text = RazonSocial
                            Informe.xrlPeriodo.Text = String.Format("Período del: {0} al: {1}", Format(deFi.EditValue, "dd/MM/yyyy"), Format(deFf.EditValue, "dd/MM/yyyy"))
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
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class