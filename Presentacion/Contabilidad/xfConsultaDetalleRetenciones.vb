Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors

Public Class xfConsultaDetalleRetenciones
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarProveedor()
        Dim ds As New DataSet

        '//// Catalogo de Proveedor////
        ds = objnFG.Consultas(String.Format("Select cipc.TipoProveedor ,
                                                    cip.[Razon Social] 
                                            FROM ciProveedoresClasificacion  as cipc  
                                            INNER JOIN ciProveedores AS cip ON 
                                                cip.id_empresa = cipc.id_empresa AND 
                                                cip.IdProveedor = cipc.IdProveedor 
                                            WHERE cip.id_empresa = {0}", IdEmpresa), "Proveedores")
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

        Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("SELECT  RUC,
                                                                [Razon Social],
                                                                [Ingresos Brutos Mensuales],
                                                                [Valor Cotizacion INSS],
                                                                [Valor Fondo Pensiones Ahorro],
                                                                [Numero de Documento],
                                                                [Fecha Documento],
                                                                [Base Imponible],
                                                                [Valor Retenido],
                                                                [Alicuota de Retencion],
                                                                [Codigo de Retencion]
                                                        FROM fReporteDetalleRetenciones ({2},'{0}','{1}',0);", Fi, Ff, IdEmpresa), "DetalleRetencion")

            If dsm.Tables("DetalleRetencion").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleRetencion")
                'gvRegistros.Columns.Item("IdProveedor").Visible = False

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Valor Retenido").Summary.Add(Data.SummaryItemType.Sum, "Valor Retenido", "{0:n4}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfConsultaDetalleRetenciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
        CargarProveedor()
        glueProveedor.Enabled = True

        With Me.glueProveedor.Properties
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
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Visualizar"
                    ActualizarAP()
                    ModuloAccesado = 1
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
                    Dim Informe As New xrDetalleRetenciones() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))

                    Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT RUC,
                                                                                [Razon Social],
                                                                                [Ingresos Brutos Mensuales],
                                                                                [Valor Cotizacion INSS],
                                                                                [Valor Fondo Pensiones Ahorro],
                                                                                [Numero de Documento],
                                                                                [Fecha Documento],
                                                                                [Base Imponible], 
                                                                                [Valor Retenido],
                                                                                [Alicuota de Retencion],
                                                                                [Codigo de Retencion]
                                                                        FROM fReporteDetalleRetenciones ({0},'{1}','{2}','{3}')",
                                                                        IdEmpresa,
                                                                        Fi,
                                                                        Ff,
                                                                        glueProveedor.Text), "DetalleRetencion")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Fi, Ff)

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Informe.xrlEmpresa.Text = RazonSocial
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show()
                    Else
                        DialogodeEspera.Close()
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If

                    ceMostrarTodo.Checked = False
                    CargarProveedor()

            End Select

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub ceMostrarTodo_CheckedChanged(sender As Object, e As EventArgs) Handles ceMostrarTodo.CheckedChanged
        If ceMostrarTodo.Checked = True Then
            glueProveedor.EditValue = -1
            ActualizarAP()

        End If
    End Sub
End Class