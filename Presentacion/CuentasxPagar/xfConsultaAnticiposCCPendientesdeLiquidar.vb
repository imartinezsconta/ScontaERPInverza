Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors

Public Class xfConsultaAnticiposCCPendientesdeLiquidar
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub CargarEncargado()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT fe.IdEncargado,
                                                    fe.Encargado,
                                                    fe.Fecha_Inicio,
                                                    fe.FondoAsignado,
                                                    fe.CtaContableActivo,
                                                    cc.Descripcion AS  [Nombre Cuenta Activo],
                                                    fe.CtaContablePasivo,
                                                    cc2.Descripcion AS  [Nombre Cuenta Pasivo],
                                                    fe.CtaContableCxC,
                                                    cc2.Descripcion AS  [Nombre Cuenta x Cobrar]
                                            FROM faEncargado AS fe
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
        ds = objnFG.Consultas(String.Format("SELECT Q2.TipoProveedor,
                                                    Q1.RUC,
                                                    Q1.[Razon Social],
                                                    Q1.[Pago Retenciones],
                                                    Q1.[Gran Contribuyente],
                                                    Q1.Telefono,
                                                    Q1.Celular,
                                                    Q1.Direccion,
                                                    Q3.[Cuenta Contable],
                                                    Q4.Descripcion As [Nombre Cuenta] 
                                            FROM ciProveedoresClasificacion AS Q2 
                                            INNER JOIN ciProveedores AS Q1 
                                                ON Q1.id_empresa = Q2.id_Empresa 
                                                AND Q1.IdProveedor = Q2.IdProveedor 
                                            INNER JOIN ciTipoProveedor AS Q3 
                                                ON Q3.id_empresa = Q2.id_Empresa 
                                                AND Q3.IdTipoProveedor = Q2.IdTipoProveedor 
                                            INNER JOIN cCatalogoContable AS Q4 
                                                ON Q4.id_empresa = Q3.id_empresa 
                                                AND Q4.Cuenta = Q3.[Cuenta Contable]
                                            WHERE Q2.id_empresa = {0} 
                                            ORDER BY Q2.TipoProveedor", IdEmpresa), "Proveedores")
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

            objnFG.ConsultaEspecial(dsm, String.Format(" SET DATEFORMAT DMY; Select DISTINCT
                                                                Convert(varchar, Q4.Fecha, 103) As Fecha,
                                                                Q1.Moneda,
                                                                Q2.Encargado,
                                                                Q3.Banco,
                                                                Q3.NoCuenta,
                                                                Q4.[Tipo Pago],
                                                                Q4.Referencia AS [N°],
                                                                Q1.Descripcion,
                                                                CASE WHEN Q1.Moneda = 'C$'
      		                                                    THEN Q5.[DebeC$]
      		                                                    ELSE Q5.[DebeU$]
                                                                END AS [Total],
                                                                CASE WHEN Q1.Moneda = 'C$'
                                                                THEN (Q1.[Valor Cordobas] - Q1.[Valor Cordobas Pagados]) 
                                                                ELSE (Q1.[Valor Dolares] - Q1.[Valor Dolares Pagados]) 
                                                                END AS [Saldo],
                                                                Q1.uc,
                                                                Q1.fc,
                                                                Q1.um,
                                                                Q1.fm
                                                        FROM  faCompras AS Q1
                                                        INNER JOIN faComprasDetalle AS Q5 ON Q5.id_empresa =  Q1.id_empresa AND Q5.IdCompra =  Q1.IdCompra
                                                        INNER JOIN faEncargado AS Q2 ON Q1.id_empresa =  Q2.id_empresa AND Q1.IdEncargado =  Q2.IdEncargado
                                                        INNER JOIN bcDocumentos AS Q3 ON Q3.id_empresa =  Q1.id_empresa AND Q1.IdEncargado =  Q3.IdEncargado
                                                        INNER JOIN faComprasPagos AS Q4 ON Q4.id_empresa = Q1.id_empresa AND Q1.IdEncargado =  Q4.IdEncargado
                                                        WHERE Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} AND Q5.[DebeC$] <> 0.00 AND Q5.[DebeU$] <> 0.00 Order By Q1.Fecha", Fi, Ff, IdEmpresa), "DetalleAnticipoCCPXEncargado")

            If dsm.Tables("DetalleAnticipoCCPXEncargado").Rows.Count > 0 Then
                gvRegistros.Columns.Clear()
                gcRegistros.DataSource = dsm.Tables("DetalleAnticipoCCPXEncargado")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns.Item("Total").Summary.Add(Data.SummaryItemType.Sum, "Total", "{0:n2}")
                gvRegistros.Columns.Item("Saldo").Summary.Add(Data.SummaryItemType.Sum, "Saldo", "{0:n2}")
                gvRegistros.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfConsultaAnticiposCCPendientesdeLiquidar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim FechaI As Date = deFf.EditValue
        Dim FechaF As Date = deFi.EditValue

        FechaI.ToString("dd-MM-yyyy")
        FechaF.ToString("dd-MM-yyyy")

        CargarEncargado()
        CargarProveedor()
        CargarAP()
        'ActualizarAP()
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

                    End If
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)

                    If chkCajaChica.Checked = True Then
                        Dim Informe As New xrConsultaAnticipoPendientedeLiquidar() With {.DataSource = Nothing}
                        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirAnticipoCCPendientedeLiquidarxEncargado ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueEncargado.Text), "DetalleLiquidacionAnticipoPendientexEncargado")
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
                        Dim Informe As New xrConsultaAnticipoCCPendienteLiquidarxProveedor() With {.DataSource = Nothing}
                        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"), Format(Month(deFi.EditValue), "00"), Format(Year(deFi.EditValue), "0000"))
                        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"), Format(Month(deFf.EditValue), "00"), Format(Year(deFf.EditValue), "0000"))

                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimirAnticipoCCPendientedeLiquidarxProveedor ({0},'{1}','{2}','{3}')", IdEmpresa, Fi, Ff, glueProveedores.Text), "DetalleLiquidacionAnticipoPendientexProveedor")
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
                    End If '// fin de chkcajachica =  true
            End Select

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub chkProveedor_CheckedChanged(sender As Object, e As EventArgs) Handles chkselectEncargado.CheckedChanged

        If chkselectEncargado.Checked = False Then
            glueEncargado.Enabled = False
            glueEncargado.EditValue = -1
        ElseIf chkselectEncargado.Checked = True Then
            glueEncargado.Enabled = True
        End If

    End Sub

    Private Sub estadocheck()
        '///////// Dynamic ChecksBock ///////

        If chkCajaChica.Checked = True Then
            LabelControl3.Text = "Encargado"
            chkselectEncargado.Text = "Por Encargado"
            glueEncargado.Visible = True
            glueEncargado.Enabled = True
            glueProveedores.Visible = False
            glueProveedores.Enabled = False
        ElseIf chkCajaChica.Checked = False Then
            LabelControl3.Text = "Proveedor"
            chkselectEncargado.Text = "Por Proveedor"
            glueEncargado.Visible = False
            glueEncargado.Enabled = False
            glueProveedores.Visible = True
            glueProveedores.Enabled = True
        End If
    End Sub

    Private Sub chkCajaChica_CheckedChanged(sender As Object, e As EventArgs) Handles chkCajaChica.CheckedChanged
        estadocheck()
    End Sub
End Class