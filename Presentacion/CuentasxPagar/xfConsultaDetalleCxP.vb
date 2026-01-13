Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors

Public Class xfConsultaDetalleCxP
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarProveedor()

        Dim ds As New DataSet
        '//// Catalogo de Proveedor////
        ds = objnFG.Consultas(String.Format("   SELECT     Q2.TipoProveedor,
                                                           Q1.[Razon Social]
                                                FROM ciProveedoresClasificacion AS Q2 
                                                INNER JOIN ciProveedores AS Q1 
                                                    ON Q1.id_empresa = Q2.id_Empresa AND Q1.IdProveedor = Q2.IdProveedor 
                                                INNER JOIN ciTipoProveedor AS Q3 ON Q3.id_empresa = Q2.id_Empresa 
                                                    AND Q3.IdTipoProveedor = Q2.IdTipoProveedor 
                                                INNER JOIN cCatalogoContable AS Q4 ON Q4.id_empresa = Q3.id_empresa 
                                                    AND Q4.Cuenta = Q3.[Cuenta Contable] 
                                                WHERE Q2.id_empresa = {0} And
                                                Q3.Activo = 1
                                                ORDER BY Q2.TipoProveedor ;", IdEmpresa), "Proveedores")
        gluevProveedor.Columns.Clear()
        glueProveedor.Properties.DataSource = ds.Tables(0)
        glueProveedor.Properties.ValueMember = "TipoProveedor"
        glueProveedor.Properties.DisplayMember = "Razon Social"
        gluevProveedor.OptionsView.ColumnAutoWidth = False
        gluevProveedor.BestFitColumns()
        glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))


        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format(" SET DATEFORMAT DMY; Select  FC.id_empresa,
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
                                                        Where fc.Fecha >= '{0}' And fc.Fecha <= '{1}' And fc.id_empresa = {2} Order By fc.Fecha", Fi, Ff, IdEmpresa), "DetalleCxP")

            If dsm.Tables("DetalleCxP").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleCxP")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Sub Total Dolares").Summary.Add(Data.SummaryItemType.Sum, "Sub Total Dolares", "{0:n2}")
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

    Private Sub xfConsultaDetalleCxP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            With Me.glueProveedor.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            deFf.Text = Date.Now
            deFi.Text = Date.Now
            CargarProveedor()
            CargarAP()
            ActualizarAP()
            glueProveedor.Enabled = True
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
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Visualizar"
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    ActualizarAP()
                    ModuloAccesado = 11
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrDetalleCuentaxPagar() With {.DataSource = Nothing}
                    Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                    Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirDetalleCXP ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueProveedor.Text), "DetalleCxP")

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

    Private Sub chkProveedor_CheckedChanged(sender As Object, e As EventArgs) Handles chkProveedor.CheckedChanged

        If chkProveedor.Checked = False Then
            glueProveedor.Enabled = False
            glueProveedor.EditValue = -1
        ElseIf chkProveedor.Checked = True Then
            glueProveedor.Enabled = True
        End If

    End Sub
End Class