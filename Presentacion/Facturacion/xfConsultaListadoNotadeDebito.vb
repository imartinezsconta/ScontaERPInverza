Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports System.ComponentModel
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Repository
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors
Imports System.IO
Imports DevExpress.XtraReports.UI

Public Class xfConsultaListadoNotadeDebito
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarCliente()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdCliente, 
                                                        Q1.IdClienteOrigen,
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.[Cuenta Contable] As [Cuenta x Cobrar], 
                                                        Q2.Descripcion
                                                From faClientes As Q1 
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
        gluevCliente.Columns.Clear()
        glueCliente.Properties.DataSource = ds.Tables(0)
        glueCliente.Properties.ValueMember = "IdCliente"
        glueCliente.Properties.DisplayMember = "Razon Social"
        gluevCliente.OptionsView.ColumnAutoWidth = False
        gluevCliente.BestFitColumns()
        glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub ActualizarAPListadoNotadeDebito()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY;
                                                        SELECT DISTINCT
                                                               Q1.Referencia AS [N°],
                                                               Q1.Moneda,
                                                               Q1.Fecha AS [Fecha Ingreso],
                                                               Q2.[Razon Social] AS [Cliente],
                                                        CASE WHEN Q1.Moneda = 'C$'
                                                             THEN Q1.[Valor Cordobas]
                                                             ELSE Q1.[Valor Dolares]
                                                        END AS [Total],   
                                                        Q1.[Tasa Cambio]
                                                        FROM faFacturasPagos AS Q1
                                                        INNER JOIN faClientes AS Q2 ON Q1.id_empresa =  Q2.id_empresa 
	                                                    AND Q1.IdCliente =  Q2.IdCliente                        
	                                                    WHERE Q1.Fecha >= '{0}' AND Q1.Fecha <= '{1}'
                                                        AND Q1.id_empresa = {2} and Q1.[Tipo Pago] = 'Nota de Débito'", Fi, Ff, IdEmpresa), "DetalleListadoNotaDebito")


            'objnFG.ConsultaEspecial(dsm, String.Format("  SET DATEFORMAT DMY; 
            '                                              SELECT DISTINCT
            '                                              RI.Moneda,
            '                                              RI.Fecha As [Fecha Emision],
            '                                              C.[Razon Social] AS [Cliente],
            '                                              CASE WHEN RI.Moneda = 'C$'
            '                                            	   THEN RI.[Retencion C$]
            '                                            	   Else RI.[Retencion USD$]
            '                                              END AS [Total],         
            '                                           RI.[Tasa Cambio],
            '                                           RI.[Fecha Anulacion],
            '                                           CASE WHEN RI.Moneda = 'C$'
            '                                                THEN RI.[Retencion C$] * RI.[Tasa Cambio]
            '                                            	   ELSE RI.[Retencion USD$] / RI.[Tasa Cambio]
            '                                              END AS [Total Nacional]
            '                                           FROM caRetencionIndependiente RI 
            '                                              INNER JOIN faClientes C
            '                                                         ON RI.IdCliente=C.IdCliente 
            '                                                         AND RI.id_empresa=C.id_empresa
            '                                              WHERE RI.Fecha >= '{0}' AND RI.Fecha <= '{1}'
            '                                              AND RI.id_empresa = {2}", Fi, Ff, IdEmpresa), "DetalleListadoRetenciones")

            If dsm.Tables("DetalleListadoNotaDebito").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleListadoNotaDebito")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Total").Summary.Add(Data.SummaryItemType.Sum, "Total", "{0:n2}")
                'gvRegistros.Columns.Item("Total Nacional").Summary.Add(Data.SummaryItemType.Sum, "Total Nacional", "{0:n2}")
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

    Private Sub xfConsultaListadoNotadeDebito_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim FechaI As Date = deFf.EditValue
        Dim FechaF As Date = deFi.EditValue

        FechaI.ToString("dd-MM-yyyy")
        FechaF.ToString("dd-MM-yyyy")

        CargarCliente()
        CargarAP()
        ActualizarAPListadoNotadeDebito()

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
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Visualizar"
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    ActualizarAPListadoNotadeDebito()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(90, 90, 50, 50)

                    If chkxSeleccion.Checked = True Then
                        Dim Informe As New xrListadoNotaDeDebito() With {.DataSource = Nothing}

                        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirListadodeNotasDebitoXCliente ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueCliente.Text), "DetalleListadoRetencion")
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
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

End Class