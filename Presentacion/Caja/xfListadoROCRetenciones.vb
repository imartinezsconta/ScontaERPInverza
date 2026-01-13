Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfListadoROCRetenciones
    Dim objnFG As New nFuncionesGenerales

#Region "Metodos"
    Private Sub CargarComboClientes()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.IdCliente, 
                                                        Q1.IdClienteOrigen,
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.[Cuenta Contable] As [Cuenta x Cobrar], 
                                                        Q2.Descripcion,
                                                        Q1.Direccion,
                                                        Q1.Correo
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
#End Region

    Private Sub xfListadoROCRetenciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        CargarComboClientes()

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub WuiBotones_Click(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Imprimir") Then
            Try
                Dim ds As New DataSet
                Dim dt As New DataSet

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")

                Dim Informe As New xrListadoROCRetenciones
                Dim InformeRet As New xrListadoRetencionesenROC

                'Informe.xrRazonSocial.Text = RazonSocial
                'ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                'Informe.DataSource = Nothing

                Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                Dim FF As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                Dim rangoInicio As String = String.Format("{2}/{1}/{0}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                Dim rangoFin As String = String.Format("{2}/{1}/{0}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                'Informe.lblRango.Text = String.Concat("Del ", rangoInicio, " Al ", rangoFin)
                'ROC
                If rgOpcion.SelectedIndex = 0 Then
                    Informe.xrRazonSocial.Text = RazonSocial
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Informe.lblTitulo.Text = "Listado de Recibos"
                    Informe.lblRango.Text = String.Concat("Del ", rangoInicio, " Al ", rangoFin)

                    If Val(glueCliente.EditValue) <= 0 Then
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT 
                                                                                R.IdCliente,
                                                                                R.id_empresa,
	                                                                            R.ROC NumROC,
	                                                                            R.Fecha,
	                                                                            C.[Razon Social],
	                                                                            RDFP.[TC Venta] TipoCambio,
	                                                                            RDFP.[Valor Cordobas],
	                                                                            RDFP.[Valor Dolares],
	                                                                            R.[Fecha Anulacion]
                                                                            FROM caROC R 
                                                                            INNER JOIN caROCDetalleFormaPago RDFP
                                                                                ON R.IdROC = RDFP.IdROC AND R.id_empresa = RDFP.id_empresa 
                                                                            INNER JOIN faClientes C
                                                                                ON R.IdCliente = C.IdCliente AND R.id_empresa = C.id_empresa 
                                                                            WHERE R.id_empresa = {0} AND (Fecha >= '{1}' AND Fecha <= '{2}')
                                                                            ORDER BY  R.Fecha ASC", IdEmpresa, Fi, FF), "ROC")
                    Else
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT 
                                                                                R.IdCliente,
                                                                                R.id_empresa,
	                                                                            R.ROC NumROC,
	                                                                            R.Fecha,
	                                                                            C.[Razon Social],
	                                                                            RDFP.[TC Venta] TipoCambio,
	                                                                            RDFP.[Valor Cordobas],
	                                                                            RDFP.[Valor Dolares],
	                                                                            R.[Fecha Anulacion]
                                                                            FROM caROC R 
                                                                            INNER JOIN caROCDetalleFormaPago RDFP
                                                                                ON R.IdROC = RDFP.IdROC AND R.id_empresa = RDFP.id_empresa 
                                                                            INNER JOIN faClientes C
                                                                                ON R.IdCliente = C.IdCliente AND R.id_empresa = C.id_empresa 
                                                                            WHERE R.id_empresa = {0} AND (Fecha >= '{1}' AND Fecha <= '{2}') AND R.IdCliente = {3}
                                                                            ORDER BY  R.Fecha ASC", IdEmpresa, Fi, FF, glueCliente.EditValue), "ROC")
                    End If
                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                        Dim ms As New MemoryStream(Img)
                        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xrpbLogo.Image = Image.FromStream(ms)
                    End If

                    Dim Reporte As New xfReportes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show(Me)
                Else
                    'RETENCIONES
                    InformeRet.xrRazonSocial.Text = RazonSocial
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    InformeRet.DataSource = Nothing

                    InformeRet.lblTitulo.Text = "Listado de Retenciones"
                    InformeRet.lblRango.Text = String.Concat("Del ", rangoInicio, " Al ", rangoFin)

                    If Val(glueCliente.EditValue) <= 0 Then
                        InformeRet.DataSource = objnFG.Consultas(String.Format("SELECT
                                                                            *
                                                                            FROM(
                                                                            SELECT
                                                                                R.IdCliente,
                                                                                RR.id_empresa,
	                                                                            RR.ROC NumROC,
	                                                                            R.Fecha,
	                                                                            C.[Razon Social],
	                                                                            RR.[Tasa Cambio] TipoCambio,
	                                                                            RR.[Monto C$] [Valor Cordobas],
	                                                                            RR.[Monto USD$] [Valor Dolares],
	                                                                            R.[Fecha Anulacion],
                                                                                RR.IdRetencion,
                                                                                far.CodigoDGI,
                                                                                far.Descripcion As Retencion,
                                                                                Coalesce((
                                                                                    Select  NoFactura
                                                                                    From faFacturas
                                                                                    Where id_empresa = RR.id_empresa And
                                                                                    IdFactura = RR.IdFactura
                                                                                ),'') As NoFactura
                                                                            FROM caROCRetenciones RR 
                                                                            INNER JOIN faRetenciones far ON
                                                                                far.id_empresa = RR.id_empresa and
                                                                                far.IdRetencion = RR.IdRetencion
                                                                            INNER JOIN caROC R ON 
                                                                                RR.IdROC = R.IdROC AND 
                                                                                RR.id_empresa = R.id_empresa
                                                                            INNER JOIN faClientes C ON 
                                                                                R.IdCliente = C.IdCliente AND 
                                                                                R.id_empresa = C.id_empresa
                                                                            WHERE RR.id_empresa = {0} 

                                                                            UNION ALL

                                                                            SELECT
                                                                                RI.IdCliente,
                                                                                RI.id_empresa,
	                                                                            '' NumROC,
	                                                                            RI.Fecha,
	                                                                            C.[Razon Social],
	                                                                            RI.[Tasa Cambio] TipoCambio,
	                                                                            RI.[Retencion C$] [Valor Cordobas],
	                                                                            RI.[Retencion USD$] [Valor Dolares],
	                                                                            RI.[Fecha Anulacion],
                                                                                RI.IdRetencion,
                                                                                far.CodigoDGI,
                                                                                far.Descripcion As Retencion,
                                                                                Coalesce((
                                                                                    Select NoFactura
                                                                                    From faFacturasPagos
                                                                                    Where id_empresa = RI.id_empresa And
                                                                                    IdFactura IN (
                                                                                        Select  cri.IdFactura
                                                                                        From caRetencionIndependienteDetalle As cri
                                                                                        Where cri.id_empresa = RI.id_empresa
                                                                                    )
                                                                                ),'') As NoFactura
                                                                            FROM caRetencionIndependiente RI 
                                                                            INNER JOIN faRetenciones far ON
                                                                                far.id_empresa = RI.id_empresa and
                                                                                far.IdRetencion = RI.IdRetencion
                                                                            INNER JOIN faClientes C
                                                                            ON RI.IdCliente = C.IdCliente AND RI.id_empresa = C.id_empresa
                                                                            WHERE RI.id_empresa = {0}
                                                                            ) RETENCIONES 
                                                                        WHERE id_empresa = {0} AND (Fecha >= '{1}' AND Fecha <= '{2}')
                                                                        ORDER BY Fecha ASC", IdEmpresa, Fi, FF, glueCliente.EditValue), "Retenciones")
                    Else
                        InformeRet.DataSource = objnFG.Consultas(String.Format("SELECT
                                                                            *
                                                                            FROM(
                                                                            SELECT
                                                                                R.IdCliente,
                                                                                RR.id_empresa,
	                                                                            RR.ROC NumROC,
	                                                                            R.Fecha,
	                                                                            C.[Razon Social],
	                                                                            RR.[Tasa Cambio] TipoCambio,
	                                                                            RR.[Monto C$] [Valor Cordobas],
	                                                                            RR.[Monto USD$] [Valor Dolares],
	                                                                            R.[Fecha Anulacion],
                                                                                RR.IdRetencion,
                                                                                far.CodigoDGI,
                                                                                far.Descripcion As Retencion,
                                                                                Coalesce((
                                                                                    Select  NoFactura
                                                                                    From faFacturas
                                                                                    Where id_empresa = RR.id_empresa And
                                                                                    IdFactura = RR.IdFactura
                                                                                ),'') As NoFactura
                                                                            FROM caROCRetenciones RR 
                                                                            INNER JOIN faRetenciones far ON
                                                                                far.id_empresa = RR.id_empresa and
                                                                                far.IdRetencion = RR.IdRetencion
                                                                            INNER JOIN caROC R ON 
                                                                                RR.IdROC = R.IdROC AND 
                                                                                RR.id_empresa = R.id_empresa
                                                                            INNER JOIN faClientes C ON 
                                                                                R.IdCliente = C.IdCliente AND 
                                                                                R.id_empresa = C.id_empresa
                                                                            WHERE id_empresa = {0} AND (Fecha >= '{1}' AND Fecha <= '{2}') AND
                                                                            R.IdCliente = {3}

                                                                            UNION ALL

                                                                            SELECT
                                                                                RI.IdCliente,
                                                                                RI.id_empresa,
	                                                                            '' NumROC,
	                                                                            RI.Fecha,
	                                                                            C.[Razon Social],
	                                                                            RI.[Tasa Cambio] TipoCambio,
	                                                                            RI.[Retencion C$] [Valor Cordobas],
	                                                                            RI.[Retencion USD$] [Valor Dolares],
	                                                                            RI.[Fecha Anulacion],
                                                                                RR.IdRetencion,
                                                                                far.CodigoDGI,
                                                                                far.Descripcion As Retencion,
                                                                                Coalesce((
                                                                                    Select NoFactura
                                                                                    From faFacturasPagos
                                                                                    Where id_empresa = RI.id_empresa And
                                                                                    IdFactura IN (
                                                                                        Select  cri.IdFactura
                                                                                        From caRetencionIndependienteDetalle As cri
                                                                                        Where cri.id_empresa = RI.id_empresa
                                                                                    )
                                                                                ),'') As NoFactura
                                                                            FROM caRetencionIndependiente RI 
                                                                            INNER JOIN faRetenciones far ON
                                                                                far.id_empresa = RI.id_empresa and
                                                                                far.IdRetencion = RI.IdRetencion
                                                                            INNER JOIN faClientes C
                                                                            ON RI.IdCliente = C.IdCliente AND RI.id_empresa = C.id_empresa
                                                                            WHERE RI.id_empresa = {0} AND 
                                                                            RI.Fecha BETWEEN RI.Fecha BETWEEN '{1}' AND '{2}' AND
                                                                            RI.IdCliente = {3}
                                                                            ) RETENCIONES 
                                                                        --WHERE id_empresa = {0} AND (Fecha >= '{1}' AND Fecha <= '{2}') AND IdCliente = {3}
                                                                        ORDER BY Fecha ASC", IdEmpresa, Fi, FF, glueCliente.EditValue), "Retenciones")
                    End If
                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        InformeRet.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                        Dim ms As New MemoryStream(Img)
                        InformeRet.xrpbLogo.Sizing = PictureSizeMode.Stretch
                        InformeRet.xrpbLogo.Image = Image.FromStream(ms)
                    End If

                    Dim Reporte As New xfReportes
                    Reporte.PrintControl1.PrintingSystem = InformeRet.PrintingSystem
                    InformeRet.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show(Me)
                End If
            Catch ex As Exception
                Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
                MsgBox(ex.Message)
            End Try
        Else
            Close()
        End If
    End Sub
End Class