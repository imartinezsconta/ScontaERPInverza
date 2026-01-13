Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports System.IO

Public Class xfConsultaDetalleRetencionxCliente
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  cam.id_empresa,
                                                                cad.[Fecha Emision],
                                                                cad.RUC,
                                                                cad.[Razon Social],
                                                                cam.Descripcion,
                                                                cam.TasaCambio,
                                                                cad.Factura,
                                                                cad.DebeCOR
                                                        FROM cAsientoMaestro AS cam
                                                        INNER JOIN cAsientoDetalle AS cad ON 
                                                            cam.id_empresa = cad.id_empresa AND 
                                                            cam.IdAsiento = cad.IdAsiento
                                                        WHERE cad.[Fecha Emision] >= '{0}' 
                                                        And cad.[Fecha Emision] <= '{1}' 
                                                        And cam.id_empresa = {2}
                                                        AND cad.DebeCOR <> 0.00
                                                        AND cad.Cuenta IN (
	                                                        SELECT	fr.[Cuenta Contable]
	                                                        FROM faRetenciones AS fr
	                                                        WHERE fr.id_empresa = cam.id_empresa AND 
	                                                        fr.Efectuadas = 1 AND 
                                                            CHARINDEX('PERIODO',fr.Descripcion,0) = 0 AND 
                                                            CHARINDEX('ANTERIOR',fr.Descripcion,0) = 0
                                                        )", Fi, Ff, IdEmpresa), "RetencionCliente")
            If dsm.Tables("RetencionCliente").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("RetencionCliente")
                gvRegistros.Columns.Item("Descripcion").Width = 80
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("DebeCOR").Summary.Add(Data.SummaryItemType.Sum, "DebeCOR", "{0:n4}")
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

    Private Sub xfConsultaDetalleRetencionxCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()

        With Me.riglueCuenta
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs)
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
                    Dim Margenes As New System.Drawing.Printing.Margins(20, 22, 20, 20)
                    Dim Informe As New xrDetalleRetencionCliente() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{2}/{1}/{0}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))

                    Dim Ff As String = String.Format("{2}/{1}/{0}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fReporteDetalleRetencionesCliente ({0},'{1}','{2}')", IdEmpresa, Fi, Ff), "DetalleRetencionCliente")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Informe.xrRango.Text = String.Format("Consulta correspondiente al período del: {0} al: {1}", Fi, Ff)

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