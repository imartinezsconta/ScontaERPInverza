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

Public Class xfConsultaListadodeFacturas
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarEncargado()
        Dim ds As New DataSet
        ' ds = objnFG.Consultas(String.Format("select DISTINCT Case When Q2.[Razon Social] = 'CLIENTE CONTADO' THEN Q1.[Cliente Contado] ELSE Q2.[Razon Social] END AS [Razon Social] from faFacturas as Q1 Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q1.id_empresa = Q2.id_empresa Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")

        ds = objnFG.Consultas(String.Format("SELECT                                  fe.IdEncargado,
                                                                                     fe.Encargado,
                                                                                     fe.Fecha_Inicio,
                                                                                     fe.FondoAsignado,
                                                                                     fe.CtaContableActivo,
                                                                                     cc.Descripcion AS  [Nombre Cuenta Activo],
                                                                                     fe.CtaContablePasivo,
                                                                                     cc2.Descripcion AS  [Nombre Cuenta Pasivo],
                                                                                     fe.CtaContableCxC,
                                                                                     cc2.Descripcion AS  [Nombre Cuenta x Cobrar]
                                                                   FROM              faEncargado AS fe
                                                                   INNER JOIN cCatalogoContable AS cc 
                                                                                     ON   fe.id_empresa = cc.id_empresa 
                                                                                     AND fe.CtaContableActivo = cc.Cuenta
                                                                   INNER JOIN cCatalogoContable AS cc2 
                                                                                     ON   fe.id_empresa = cc2.id_empresa 
                                                                                     AND fe.CtaContablePasivo = cc2.Cuenta
                                                                   INNER JOIN cCatalogoContable AS cc3 
                                                                                     ON   fe.id_empresa = cc3.id_empresa 
                                                                                     AND fe.CtaContableCxC = cc3.Cuenta
                                                                   WHERE       fe.id_empresa = {0}", IdEmpresa), "Encargado")
        gluevEncargado.Columns.Clear()
        glueEncargado.Properties.DataSource = ds.Tables(0)
        glueEncargado.Properties.ValueMember = "IdCliente"
        glueEncargado.Properties.DisplayMember = "Encargado"
        gluevEncargado.OptionsView.ColumnAutoWidth = False
        gluevEncargado.BestFitColumns()
        glueEncargado.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarProveedor()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT        Q2.TipoProveedor,
                                                                                       Q1.RUC,
                                                                                       Q1.[Razon Social],
                                                                                       Q1.[Pago Retenciones],
                                                                                       Q1.[Gran Contribuyente],
                                                                                       Q1.Telefono,
                                                                                       Q1.Celular,
                                                                                       Q1.Direccion,
                                                                                       Q3.[Cuenta Contable],
                                                                                       Q4.Descripcion As [Nombre Cuenta] 
                                                                     FROM          ciProveedoresClasificacion AS Q2 
                                                                     INNER JOIN ciProveedores AS Q1 
                                                                                       ON Q1.id_empresa = Q2.id_Empresa 
                                                                                       AND Q1.IdProveedor = Q2.IdProveedor 
                                                                     INNER JOIN ciTipoProveedor AS Q3 
                                                                                       ON Q3.id_empresa = Q2.id_Empresa 
                                                                                       AND Q3.IdTipoProveedor = Q2.IdTipoProveedor 
                                                                     INNER JOIN cCatalogoContable AS Q4 
                                                                                       ON Q4.id_empresa = Q3.id_empresa 
                                                                                       AND Q4.Cuenta = Q3.[Cuenta Contable]
                                                                     WHERE       Q2.id_empresa = {0} 
                                                                     ORDER BY   Q2.TipoProveedor", IdEmpresa), "Proveedores")
        gluevProveedores.Columns.Clear()
        glueProveedores.Properties.DataSource = ds.Tables(0)
        glueProveedores.Properties.ValueMember = "TipoProveedor"
        glueProveedores.Properties.DisplayMember = "Razon Social"
        gluevProveedores.OptionsView.ColumnAutoWidth = False
        gluevProveedores.BestFitColumns()
        glueProveedores.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub ActualizarAPEncargado()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("        SET DATEFORMAT DMY; Select DISTINCT
                                                                fcd.NoFactura AS [N° Documento],
                                                                fcd.Moneda,
                                                                Convert(varchar, fcd.Fecha, 103) As [Fecha Ingreso],
                                                                fcd.[Fecha Emision],
                                                                fe.Encargado,
                                                                fcd2.[Sub Total] AS Total,
                                                                fcd.[Tasa Cambio],
                                                                fcd.[Sub Total] AS [Total Nacional]                                                                
                                                                fcd.uc,
                                                                fcd.fc,
                                                                fcd.um,
                                                                fcd.fm
                                                        FROM faCompras AS fcd
                                                        INNER JOIN faComprasDetalle AS fcd2 ON fcd2.id_empresa =  fcd.id_empresa AND fcd.IdCompra =  fcd2.IdCompra
                                                        INNER JOIN faEncargado AS fe ON fe.id_empresa = fcd.id_empresa AND fe.IdEncargado =  fcd.IdEncargado
                                                        Where fcd.Fecha >= '{0}' And fcd.Fecha <= '{1}' And fcd.id_empresa = {2}", Fi, Ff, IdEmpresa), "DetalleListadoFacturaxEncargado")

            If dsm.Tables("DetalleListadoFacturaxEncargado").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleListadoFacturaxEncargado")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Total").Summary.Add(Data.SummaryItemType.Sum, "Total", "{0:n2}")
                gvRegistros.Columns.Item("Total Nacional").Summary.Add(Data.SummaryItemType.Sum, "Total Nacional", "{0:n2}")
                gvRegistros.Columns.Item("Tasa Cambio").Visible = True
                gvRegistros.Columns.Item("Tasa Cambio").Width = 80
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub ActualizarAPProveedor()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("        SET DATEFORMAT DMY; Select DISTINCT
                                                                fcd.NoFactura AS [N° Documento],
                                                                fcd.Moneda,
                                                                Convert(varchar, fcd.Fecha, 103) As [Fecha Ingreso],
                                                                fcd.[Fecha Emision],
                                                                pro.[Razon Social] AS  [Proveedor],
                                                                fcd2.[Sub Total] AS Total,
                                                                fcd.[Tasa Cambio],
                                                                fcd.[Sub Total] AS [Total Nacional]                                                                
                                                                fcd.uc,
                                                                fcd.fc,
                                                                fcd.um,
                                                                fcd.fm
                                                        FROM faCompras AS fcd
                                                        INNER JOIN faComprasDetalle AS fcd2 ON fcd2.id_empresa =  fcd.id_empresa AND fcd.IdCompra =  fcd2.IdCompra
                                                        INNER JOIN ciProveedores AS pro ON pro.id_empresa = fcd.id_empresa AND pro.IdProveedor =  fcd.IdProveedor
                                                        Where fcd.Fecha >= '{0}' And fcd.Fecha <= '{1}' And fcd.id_empresa = {2}", Fi, Ff, IdEmpresa), "DetalleListadoFacturaxProveedor")

            If dsm.Tables("DetalleListadoFacturaxProveedor").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleListadoFacturaxProveedor")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Total").Summary.Add(Data.SummaryItemType.Sum, "Total", "{0:n2}")
                gvRegistros.Columns.Item("Total Nacional").Summary.Add(Data.SummaryItemType.Sum, "Total Nacional", "{0:n2}")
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

    Private Sub xfConsultaListadodeFacturas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim FechaI As Date = deFf.EditValue
        Dim FechaF As Date = deFi.EditValue

        chkCajaChica.Checked = True
        chkdescripcion.Checked = True

        FechaI.ToString("dd-MM-yyyy")
        FechaF.ToString("dd-MM-yyyy")

        CargarEncargado()
        CargarProveedor()
        CargarAP()
        'ActualizarAPEncargado()
        glueEncargado.Enabled = True

        With Me.glueEncargado.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProveedores.Properties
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
                    If chkCajaChica.Checked = True Then
                        ActualizarAPEncargado()
                    ElseIf chkCajaChica.Checked = False Then
                        ActualizarAPProveedor()
                    End If

                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)

                    If chkCajaChica.Checked = True Then
                        If chkdescripcion.Checked = True Then
                            Dim Informe As New xrListadodeFacturaxEncargado() With {.DataSource = Nothing}
                            Informe.XrLabel10.Visible = True
                            Informe.XrTableCell6.Visible = True

                            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))
                            Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirListadodeFacturasxEncargados ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueEncargado.Text), "DetalleListadoFacturaxEncargado")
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
                        ElseIf chkCajaChica.Checked = True Then
                            If chkdescripcion.Checked = False Then
                                Dim Informe As New xrListadodeFacturaxEncargado() With {.DataSource = Nothing}
                                Informe.XrLabel10.Visible = False
                                Informe.XrTableCell6.Visible = False
                                Informe.XrTableCell8.WidthF = 428
                                Informe.XrLabel6.WidthF = 428
                                Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                                Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))
                                Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirListadodeFacturasxEncargados ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueEncargado.Text), "DetalleListadoFacturaxEncargado")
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
                        End If
                    End If
                    If chkCajaChica.Checked = False Then
                        If chkdescripcion.Checked = True Then
                            Dim Informe As New xrListadoFacturaxProveedor() With {.DataSource = Nothing}
                            Informe.XrTableCell6.Visible = True
                            Informe.XrLabel10.Visible = True

                            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))
                            Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirListadodeFacturasxProveedor ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueProveedores.Text), "DetalleListadoFacturaxProveedor")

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

                        ElseIf chkCajaChica.Checked = False Then
                            If chkdescripcion.Checked = False Then
                                Dim Informe As New xrListadoFacturaxProveedor() With {.DataSource = Nothing}
                                Informe.XrTableCell6.Visible = False
                                Informe.XrLabel10.Visible = False
                                Informe.XrTableCell8.WidthF = 445
                                Informe.XrLabel6.WidthF = 445

                                Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                                Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))
                                Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirListadodeFacturasxProveedor ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueProveedores.Text), "DetalleListadoFacturaxProveedor")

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
                        End If
                    End If
                    '//// chkdescripcion
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub chkProveedor_CheckedChanged(sender As Object, e As EventArgs) Handles chkxSeleccion.CheckedChanged

        If chkxSeleccion.Checked = False Then
            glueEncargado.Enabled = False
            glueEncargado.EditValue = -1
        ElseIf chkxSeleccion.Checked = True Then
            glueEncargado.Enabled = True
        End If

    End Sub

    Private Sub chkCajaChica_CheckedChanged(sender As Object, e As EventArgs) Handles chkCajaChica.CheckedChanged
        If chkCajaChica.Checked = True Then
            lbltitulo.Text = "Encargado"
            glueEncargado.Visible = True
            glueEncargado.Enabled = True
            chkxSeleccion.Text = "Por Encargado"
            glueProveedores.Enabled = False
            glueProveedores.Visible = False
        ElseIf chkCajaChica.Checked = False Then
            lbltitulo.Text = "Proveedor"
            glueProveedores.Enabled = True
            glueProveedores.Visible = True
            chkxSeleccion.Text = "Por Proveedor"
            glueEncargado.Visible = False
            glueEncargado.Enabled = False
        End If
    End Sub

    Private Sub chkdescripcion_CheckedChanged(sender As Object, e As EventArgs) Handles chkdescripcion.CheckedChanged
        If chkdescripcion.Checked = True Then
            chkdescripcion.Text = "Con Descripcion"
        ElseIf chkdescripcion.Checked = False Then
            chkdescripcion.Text = "Sin Descripcion"
        End If
    End Sub
End Class