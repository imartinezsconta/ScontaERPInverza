Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports System.IO

Public Class xfConsultaDetalleNotaCredito
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarCliente()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT	cpc.TipoProveedor AS IdProveedor,
		                                            cp.RUC, 
		                                            cp.[Razon Social], 
		                                            cp.[Gran Contribuyente], 
		                                            cp.[Pago Retenciones],
		                                            cp.Contacto, 
		                                            cp.[CC Credito], 
		                                            cp.[Dias Credito],
		                                            cpc.IdTipoProveedor,
		                                            ctp.Descripcion,
		                                            ctp.[Cuenta Contable]
                                            FROM ciProveedores AS cp
                                            INNER JOIN ciProveedoresClasificacion AS cpc ON	 
	                                            cpc.id_empresa = cp.id_empresa AND 
	                                            cpc.IdProveedor = cp.IdProveedor
                                            INNER JOIN ciTipoProveedor AS ctp ON 
	                                            ctp.id_empresa = cpc.id_empresa AND 
	                                            ctp.IdTipoProveedor = cpc.IdTipoProveedor
                                            WHERE cp.id_empresa = {0};", IdEmpresa), "Clientes")
        gluevCliente.Columns.Clear()
        glueCliente.Properties.DataSource = ds.Tables(0)
        glueCliente.Properties.ValueMember = "IdProveedor"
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

            If Val(glueCliente.EditValue) <= 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format(" SET DATEFORMAT DMY; 
                                                         SELECT	fcp.IdPago, 
		                                                        fcp.IdCompra, 
		                                                        fcp.NoFactura,
      	                                                        fcp.IdProveedor, 
      	                                                        cp.[Razon Social],
      	                                                        Coalesce(fcp.IdEncargado,0) AS IdEncargado, 
      	                                                        fcp.Fecha, 
      	                                                        fcp.[Tipo Pago], 
      	                                                        fcp.IdTipoNC,
      	                                                        fcp.Referencia, 
      	                                                        fcp.Moneda, 
      	                                                        fcp.[Tasa Cambio], 
      	                                                        fcp.[Tasa Cambio Paralelo],
      	                                                        fcp.[Valor Cordobas], 
      	                                                        fcp.[Valor Dolares], 
      	                                                        fcp.Anulado,
      	                                                        --fcp.[Fecha Anulado], 
      	                                                        fcp.Contabilizado, 
      	                                                        fcp.AsientoContable,
      	                                                        Coalesce(fcp.IdCentroCosto,0) AS IdCentroCosto,
      	                                                        Coalesce(ccc.Descripcion,'') AS [Centro Costo]
                                                        FROM faComprasPagos AS fcp
                                                        INNER JOIN ciProveedoresClasificacion AS cpc ON 
	                                                        cpc.id_empresa = fcp.id_empresa AND 
	                                                        cpc.TipoProveedor = fcp.IdProveedor
                                                        INNER JOIN ciProveedores AS cp ON 
	                                                        cp.id_empresa = cpc.id_empresa AND 
	                                                        cp.IdProveedor = cpc.IdProveedor
                                                        LEFT OUTER JOIN cCentrosCostos AS ccc ON 
	                                                        ccc.id_empresa = fcp.id_empresa AND 
	                                                        ccc.IdCentroCosto = fcp.IdCentroCosto
                                                        WHERE fcp.id_empresa = {2} AND
                                                        fcp.[Tipo Pago] = 'Nota de Crédito' AND
                                                        fcp.Fecha >= '{0}' And fcp.Fecha <= '{1}' Order By fcp.Fecha", Fi, Ff, IdEmpresa), "DetalleNotaCredito")
            Else
                objnFG.ConsultaEspecial(dsm, String.Format(" SET DATEFORMAT DMY; 
                                                         SELECT	fcp.IdPago, 
		                                                        fcp.IdCompra, 
		                                                        fcp.NoFactura,
      	                                                        fcp.IdProveedor, 
      	                                                        cp.[Razon Social],
      	                                                        Coalesce(fcp.IdEncargado,0) AS IdEncargado, 
      	                                                        fcp.Fecha, 
      	                                                        fcp.[Tipo Pago], 
      	                                                        fcp.IdTipoNC,
      	                                                        fcp.Referencia, 
      	                                                        fcp.Moneda, 
      	                                                        fcp.[Tasa Cambio], 
      	                                                        fcp.[Tasa Cambio Paralelo],
      	                                                        fcp.[Valor Cordobas], 
      	                                                        fcp.[Valor Dolares], 
      	                                                        fcp.Anulado,
      	                                                        --fcp.[Fecha Anulado], 
      	                                                        fcp.Contabilizado, 
      	                                                        fcp.AsientoContable,
      	                                                        Coalesce(fcp.IdCentroCosto,0) AS IdCentroCosto,
      	                                                        Coalesce(ccc.Descripcion,'') AS [Centro Costo]
                                                        FROM faComprasPagos AS fcp
                                                        INNER JOIN ciProveedoresClasificacion AS cpc ON 
	                                                        cpc.id_empresa = fcp.id_empresa AND 
	                                                        cpc.TipoProveedor = fcp.IdProveedor
                                                        INNER JOIN ciProveedores AS cp ON 
	                                                        cp.id_empresa = cpc.id_empresa AND 
	                                                        cp.IdProveedor = cpc.IdProveedor
                                                        LEFT OUTER JOIN cCentrosCostos AS ccc ON 
	                                                        ccc.id_empresa = fcp.id_empresa AND 
	                                                        ccc.IdCentroCosto = fcp.IdCentroCosto
                                                        WHERE fcp.id_empresa = {2} AND
                                                        fcp.[Tipo Pago] = 'Nota de Crédito' AND
                                                        fcp.Fecha >= '{0}' And fcp.Fecha <= '{1}' AND
                                                        fcp.IdProveedor = {3} 
                                                        Order By fcp.Fecha", Fi, Ff, IdEmpresa, glueCliente.EditValue), "DetalleNotaCredito")
            End If

            If dsm.Tables("DetalleNotaCredito").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleNotaCredito")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")
                'gvRegistros.Columns.Item("Tasa Cambio").Visible = True
                'gvRegistros.Columns.Item("Tasa Cambio").Width = 80
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfConsultaDetalleNotaCredito_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim FechaI As Date = deFf.EditValue
        Dim FechaF As Date = deFi.EditValue

        FechaI.ToString("dd-MM-yyyy")
        FechaF.ToString("dd-MM-yyyy")

        CargarCliente()
        CargarAP()
        ActualizarAP()
        glueCliente.Enabled = True
        glueCliente.EditValue = -1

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
                    ActualizarAP()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Imprimir"

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrDetalleNotadeCredito() With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                    If Val(glueCliente.EditValue) <= 0 Then
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM [fImprimirDetalleNotaCreditoCxP]({0},'{1}','{2}',{3})", IdEmpresa, Fi, Ff, 0), "DetalleNC")
                        Informe.xrGrupo.Text = "Lista todos los Proveedores"
                    Else
                        Informe.xrGrupo.Text = String.Format("Lista por Proveedor: {0}", glueCliente.Text)
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM [fImprimirDetalleNotaCreditoCxP]({0},'{1}','{2}',{3})", IdEmpresa, Fi, Ff, glueCliente.EditValue), "DetalleNC")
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

    'Private Sub chkProveedor_CheckedChanged(sender As Object, e As EventArgs)
    '    If chkProveedor.Checked = False Then
    '        glueCliente.Enabled = False
    '        glueCliente.EditValue = -1
    '    ElseIf chkProveedor.Checked = True Then
    '        glueCliente.Enabled = True
    '    End If
    'End Sub
End Class