Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports System.ComponentModel
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.Utils

Public Class xffaCompras
    Dim objnFG As New nFuncionesGenerales
    Dim objeCompras As New efaCompras
    Dim objeComprasD As New efaComprasDetalle
    Dim objnCompras As New nCompras
    Dim objnAC As New nAsientos

    Dim TipoCambioEmision As Double = 0
    Dim Crear As Boolean = False
    Dim ColumnaModificada As String = String.Empty
    Dim bER As Boolean
    Dim IdRet As Boolean = False

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

#Region "Habilitar"
    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        wuiBotonesAcciones.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
        wuiBotones.Buttons(4).Properties.Enabled = Opc
        wuiBotones.Buttons(5).Properties.Enabled = Opc
        wuiBotones.Buttons(6).Properties.Enabled = Opc
        wuiBotones.Buttons(7).Properties.Enabled = Opc
    End Sub

#End Region

#Region "Carga"
    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"),
                                                                                    Format(Month(deFi.EditValue), "00"),
                                                                                    Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"),
                                                                                    Format(Month(deFf.EditValue), "00"),
                                                                                    Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SELECT  Q1.IdCompra,
                                                                Q1.NoFactura,
                                                                Q1.Contabilizado,
                                                                Q1.IdAsientoContable,
                                                                Q1.[Tipo Compra],
                                                                Q1.Fecha,
                                                                Q1.[Fecha Emision],
                                                                Q1.Credito,
                                                                Q1.[Dias Credito],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.IdProveedor,
                                                                Q2.[Razon Social],
                                                                Q2.[Gran Contribuyente],
                                                                Q1.Descripcion,
                                                                Q1.[Tasa Cambio],
                                                                Q1.Moneda,
                                                                CASE WHEN Q1.Moneda = 'C$' THEN 
                                                                                    Q1.[Sub Total] 
                                                                                    ELSE 0 
                                                                END AS [Sub Total],
                                                                CASE WHEN Q1.Moneda = 'C$' THEN 
                                                                                    Q1.[IVA] 
                                                                                    ELSE 0 
                                                                END AS [IVA],
                                                                Q1.IdRetencion,
                                                                CASE WHEN Q1.Moneda = 'C$' THEN 
                                                                                    Q1.[Retencion IR] 
                                                                                    ELSE 0 
                                                                END AS [Retencion IR],
                                                                CASE WHEN Q1.Moneda = 'C$' THEN 
                                                                                    Q1.[Retencion Alcaldia] 
                                                                                    ELSE 0 
                                                                END AS [Retencion Alcaldia],
                                                                CASE WHEN Q1.Moneda = 'C$' THEN 
                                                                                    Q1.[Valor Cordobas] 
                                                                                    ELSE 0 
                                                                END AS [Valor Cordobas],
                                                                CASE WHEN Q1.Moneda = 'C$' THEN 
                                                                                    Q1.[Valor Cordobas Pagados] 
                                                                                    ELSE 0 
                                                                END AS [Valor Cordobas Pagados],
                                                                CASE WHEN Q1.Moneda = 'USD$' THEN 
                                                                                    Q1.[Sub Total Dolares] 
                                                                                    ELSE 0 
                                                                END AS [Sub Total Dolares],
                                                                CASE WHEN Q1.Moneda = 'USD$' THEN 
                                                                                    Q1.[IVA Dolares] 
                                                                                    ELSE 0 
                                                                END AS [IVA Dolares],
                                                                CASE WHEN Q1.Moneda = 'USD$' THEN 
                                                                                    Q1.[Retencion IR Dolares] 
                                                                                    ELSE 0 
                                                                END [Retencion IR Dolares],
                                                                CASE WHEN Q1.Moneda = 'USD$' THEN 
                                                                                    Q1.[Retencion Alcaldia Dolares] 
                                                                                    ELSE 0 
                                                                END AS [Retencion Alcaldia Dolares],
                                                                CASE WHEN Q1.Moneda = 'USD$' THEN 
                                                                                    Q1.[Valor Dolares] 
                                                                                    ELSE 0 
                                                                END AS [Valor Dolares],
                                                                CASE WHEN Q1.Moneda = 'USD$' THEN 
                                                                                    Q1.[Valor Dolares Pagados] 
                                                                                    ELSE 0 
                                                                END AS [Valor Dolares Pagados],
                                                                Q1.Pagada, 
                                                                Q1.Anulada, 
                                                                Q1.[Anulada Por], 
                                                                Q1.IdEntrada, 
                                                                Q1.IdLoteActivo,
                                                                Q1.[Numero Referencia],
                                                                Q1.Renglon,
                                                                Q1.Poliza,
                                                                Q1.IdEncargado,
                                                                fe.Encargado,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                FROM         faCompras AS Q1 
                                                LEFT JOIN ciProveedoresClasificacion AS cpc 
                                                    ON cpc.id_empresa = Q1.id_empresa 
                                                    AND cpc.TipoProveedor = Q1.IdProveedor
                                                LEFT JOIN ciProveedores AS Q2 
                                                    ON Q2.IdProveedor = cpc.IdProveedor 
                                                    AND Q2.id_empresa = cpc.id_empresa 
                                                LEFT JOIN faEncargado AS fe 
                                                    ON fe.id_empresa  =  Q1.id_empresa  
                                                    AND  fe.IdEncargado =  Q1.IdEncargado
                                                WHERE Q1.Fecha >= '{0}' 
                                                AND Q1.Fecha <= '{1}' 
                                                AND Q1.id_empresa = {2} 
                                                ORDER BY Q1.Fecha", Fi, Ff, IdEmpresa), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("SELECT  CD.IdCompra,
                                                                    CD.NoFactura,
                                                                    CD.Linea,
                                                                    CD.CuentaContable,
                                                                    CD.NombreCuenta,
                                                                    Coalesce(CD.IdCentroCosto,0) AS IdCentroCosto,
                                                                    Coalesce(CD.IdTipoPoliza,0) AS IdTipoPoliza,
                                                                    CD.Documento,
                                                                    CD.RUC,
                                                                    CD.[Razon Social],
                                                                    CD.Factura,
                                                                    CD.[Sub Total],
                                                                    CD.[Fecha Emision],
                                                                    Coalesce(CD.IdRetencion,0) As IdRetencion,
                                                                    CD.NumeroPoliza,
                                                                    CD.DebeC$,
                                                                    CD.HaberC$,
                                                                    CD.DebeU$,
                                                                    CD.HaberU$      
                                                        FROM faComprasDetalle AS CD
                                                        WHERE CD.id_empresa = {0}", IdEmpresa), "ComprasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Compras").Columns("IdCompra"), dsm.Tables("ComprasDetalle").Columns("IdCompra"), False)
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total").Summary.Add(Data.SummaryItemType.Sum, "Sub Total", "{0:32n2}")
                gvRegistros.Columns.Item("IVA").Summary.Add(Data.SummaryItemType.Sum, "IVA", "{0:n2}")
                gvRegistros.Columns.Item("Retencion IR").Summary.Add(Data.SummaryItemType.Sum, "Retencion IR", "{0:n2}")
                gvRegistros.Columns.Item("Retencion Alcaldia").Summary.Add(Data.SummaryItemType.Sum, "Retencion Alcaldia", "{0:n2}")
                gvRegistros.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Valor Cordobas Pagados").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas Pagados", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total Dolares").Summary.Add(Data.SummaryItemType.Sum, "Sub Total Dolares", "{0:n2}")
                gvRegistros.Columns.Item("IVA Dolares").Summary.Add(Data.SummaryItemType.Sum, "IVA Dolares", "{0:n2}")
                gvRegistros.Columns.Item("Retencion IR Dolares").Summary.Add(Data.SummaryItemType.Sum, "Retencion IR Dolares", "{0:n2}")
                gvRegistros.Columns.Item("Retencion Alcaldia Dolares").Summary.Add(Data.SummaryItemType.Sum, "Retencion Alcaldia Dolares", "{0:n2}")
                gvRegistros.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")
                gvRegistros.Columns.Item("Valor Dolares Pagados").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares Pagados", "{0:n2}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub CargarAuxiliares()
        Dim ds As New DataSet
        Try

#Region "Proveedores"
            ds = objnFG.Consultas(String.Format("SELECT Q2.TipoProveedor,
                                                        Q1.RUC,
                                                        Q1.[Razon Social],
                                                        Q1.[Pago Retenciones],
                                                        Q1.[Gran Contribuyente],
                                                        Q1.[Dias Credito],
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
                                                WHERE Q2.id_empresa = {0} And
                                                Q3.Activo = 1
                                                ORDER BY Q2.TipoProveedor", IdEmpresa), "Proveedores")
            gluevProveedores.Columns.Clear()
            glueProveedores.Properties.DataSource = ds.Tables(0)
            glueProveedores.Properties.ValueMember = "TipoProveedor"
            glueProveedores.Properties.DisplayMember = "Razon Social"
            gluevProveedores.OptionsView.ColumnAutoWidth = False
            gluevProveedores.BestFitColumns()
            glueProveedores.Properties.BestFitMode = BestFitMode.BestFitResizePopup
#End Region
#Region "Catalogo Contable"
            ds = objnFG.Consultas(String.Format("SELECT  Cuenta,
                                                                                 Descripcion,
                                                                                 Transaccional 
                                                                    FROM cCatalogoContable 
                                                                    WHERE id_empresa = {0} 
                                                                    ORDER BY Cuenta", IdEmpresa), "CatalogoContable")
            riglueCC.View.Columns.Clear()
            riglueCC.DataSource = ds.Tables(0)
            riglueCC.ValueMember = "Cuenta"
            riglueCC.DisplayMember = "Descripcion"
            riglueCC.View.OptionsView.ColumnAutoWidth = False
            rigluevCC.BestFitColumns()
            riglueCC.BestFitMode = BestFitMode.BestFitResizePopup
#End Region
#Region "Tipo de Polizas"
            ds = objnFG.Consultas(String.Format("SELECT id_empresa,
                                                         Id,
                                                         Descripcion,
                                                         Activo,
                                                         uc,
                                                         um,
                                                         fc,
                                                         fm 
                                                FROM  ciTipoGastosPoliza 
                                                WHERE id_empresa = {0} 
                                                ORDER BY Descripcion", IdEmpresa), "CatalogoTipoGastosPoliza")
            riglueTipoPoliza.View.Columns.Clear()
            riglueTipoPoliza.DataSource = ds.Tables(0)
            riglueTipoPoliza.ValueMember = "Id"
            riglueTipoPoliza.DisplayMember = "Descripcion"
            riglueTipoPoliza.View.OptionsView.ColumnAutoWidth = False
            rigluevTipoPoliza.BestFitColumns()
            riglueTipoPoliza.BestFitMode = BestFitMode.BestFitResizePopup
#End Region

#Region "Retenciones"
            ds = objnFG.Consultas(String.Format("UPDATE faRetenciones SET Efectuadas = 0 
                                                                    WHERE Efectuadas IS Null;
                                                                    SELECT Q1.IdRetencion,
                                                                                Q1.CodigoDGI,
                                                                                Q1.Descripcion,
                                                                                Q1.Porcentaje,
                                                                                Q1.[Cuenta Contable],
                                                                                Q2.Descripcion,
                                                                                Q1.uc,
                                                                                Q1.um
                                                                    FROM   faRetenciones AS Q1 
                                                                    INNER JOIN cCatalogoContable AS Q2 
                                                                                      ON Q1.[Cuenta Contable] = Q2.Cuenta AND 
                                                                                      Q1.id_empresa = Q2.id_empresa
                                                                    WHERE Q1.id_empresa = {0} AND Q1.Efectuadas = 0", IdEmpresa), "Retenciones")
            gluevIR.Columns.Clear()
            glueIR.Properties.DataSource = ds.Tables(0)
            glueIR.Properties.ValueMember = "IdRetencion"
            glueIR.Properties.DisplayMember = "Descripcion"
            gluevIR.OptionsView.ColumnAutoWidth = False
            gluevIR.BestFitColumns()
            glueIR.Properties.BestFitMode = BestFitMode.BestFitResizePopup
#End Region
#Region "Centro de costo"

            ds = objnFG.Consultas(String.Format("SELECT * 
                                                FROM cCentrosCostos 
                                                WHERE id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
            riglueCentroCosto.View.Columns.Clear()
            riglueCentroCosto.DataSource = ds.Tables(0)
            riglueCentroCosto.ValueMember = "IdCentroCosto"
            riglueCentroCosto.DisplayMember = "Descripcion"
            riglueCentroCosto.View.OptionsView.ColumnAutoWidth = False
            rigluevCentroCosto.BestFitColumns()
            riglueCentroCosto.BestFitMode = BestFitMode.BestFitResizePopup
#End Region
#Region "Encargado"

            ds = objnFG.Consultas(String.Format("SELECT fe.IdEncargado,
                                                        fe.Encargado,
                                                        fe.Fecha_Inicio,
                                                        fe.FondoAsignado,
                                                        fe.CtaContableActivo,
                                                        cc.Descripcion As  [Nombre Cuenta Activo],
                                                        fe.CtaContablePasivo,
                                                        cc2.Descripcion As  [Nombre Cuenta Pasivo],
                                                        fe.CtaContableCxC,
                                                        cc2.Descripcion As  [Nombre Cuenta x Cobrar]
                                                FROM faEncargado AS fe
                                                INNER JOIN cCatalogoContable AS cc 
                                                    ON   fe.id_empresa = cc.id_empresa 
                                                    AND fe.CtaContableActivo = cc.Cuenta
                                                INNER JOIN cCatalogoContable as cc2 
                                                    ON   fe.id_empresa = cc2.id_empresa 
                                                    AND fe.CtaContablePasivo = cc2.Cuenta
                                                INNER JOIN cCatalogoContable as cc3 
                                                    ON   fe.id_empresa = cc3.id_empresa 
                                                    AND fe.CtaContableCxC = cc3.Cuenta
                                                WHERE fe.id_empresa = {0}", IdEmpresa), "Encargado")
            gluevEncargado.Columns.Clear()
            glueEncargado.Properties.DataSource = ds.Tables(0)
            glueEncargado.Properties.ValueMember = "IdEncargado"
            glueEncargado.Properties.DisplayMember = "Encargado"
            gluevEncargado.OptionsView.ColumnAutoWidth = False
            gluevEncargado.BestFitColumns()
            glueEncargado.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select * From faRetenciones Where id_empresa = {0}", IdEmpresa), "CatalogoRet")
            riglueRetenciones.View.Columns.Clear()
            riglueRetenciones.DataSource = ds.Tables(0)
            riglueRetenciones.ValueMember = "IdRetencion"
            riglueRetenciones.DisplayMember = "Descripcion"
            riglueRetenciones.View.OptionsView.ColumnAutoWidth = False
            rigluevRetenciones.BestFitColumns()
            riglueRetenciones.BestFitMode = BestFitMode.BestFitResizePopup

#End Region

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdCompra As String)
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("SELECT   DISTINCT 
                                                            cp.Linea,
                                                            cp.CuentaContable,                                                     
                                                            cp.NombreCuenta,
                                                            cp.NumeroPoliza, 
                                                            Coalesce(cp.IdTipoPoliza,0) As IdTipoPoliza,
                                                            Coalesce(cp.IdCentroCosto,0) As IdCentroCosto,
                                                            cp.Documento,
                                                            cp.DebeC$,
                                                            cp.HaberC$,
                                                            cp.DebeU$,
                                                            cp.HaberU$,
                                                            cp.RUC,
                                                            cp.[Razon Social],
                                                            cp.Factura,
                                                            cp.[Sub Total],
                                                            cp.[Fecha Emision],
                                                            Coalesce(cp.IdRetencion,0) As IdRetencion
                                            FROM        faComprasDetalle AS cp
                                            LEFT JOIN ciTipoGastosPoliza AS c 
                                                            ON c.id_empresa = cp.id_empresa 
                                                            AND c.Id = cp.IdTipoPoliza 
                                            WHERE     cp.id_empresa = {0} 
                                                            AND cp.IdCompra = '{1}'
                                                            AND cp.NoFactura = '{2}' ",
                                                            IdEmpresa,
                                                            IdCompra,
                                                            teFacturaInverza.Text), "ComprasDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            'gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCCC
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCC
            gvDetalleEntrada.Columns("NumeroPoliza").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("IdTipoPoliza").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("IdTipoPoliza").Width = 90
            gvDetalleEntrada.Columns("IdTipoPoliza").ColumnEdit = riglueTipoPoliza
            gvDetalleEntrada.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("IdCentroCosto").Width = 90
            gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

            gvDetalleEntrada.Columns("IdRetencion").ColumnEdit = riglueRetenciones

            ritDebeC.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeC.Mask.EditMask = "n2"
            ritDebeU.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeU.Mask.EditMask = "n2"
            ritHaberC.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberC.Mask.EditMask = "n2"
            ritHaberU.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberU.Mask.EditMask = "n2"

            gvDetalleEntrada.Columns("RUC").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Razon Social").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Factura").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Sub Total").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Fecha Emision").OptionsColumn.AllowEdit = False

            gvDetalleEntrada.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleEntrada.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleEntrada.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleEntrada.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False

            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$")
            gvDetalleEntrada.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$")
            gvDetalleEntrada.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$")
            gvDetalleEntrada.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$")

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
            gvDetalleEntrada.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region
#Region "Limpiar"
    Private Sub Limpiar()
        Try
            tID.Text = "0"
            tIdTGPoliza.EditValue = 0
            teFacturaInverza.Text = String.Empty
            deFecha.EditValue = Now
            deFechaE.EditValue = Now
            deFechaVencimiento.EditValue = Now
            teTC.Text = String.Empty
            tDescripcion.Text = String.Empty
            rgOpc.SelectedIndex = "-1"
            rgRenglon.SelectedIndex = -1
            'rgOpc.EditValue = -1
            rgRenglon.EditValue = -1
            glueProveedores.EditValue = "-1"
            ' glueEncargado.EditValue = -1
            glueIR.EditValue = -1
            seDiasCredito.Value = 0
            teCordobas.EditValue = "0.00"
            teTotalCompra.EditValue = "0.00"
            teIVA.EditValue = "0.00"
            teIR.EditValue = "0.00"
            teRetAlcaldia.EditValue = "0.00"
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            Moneda = ""
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Load"
    Private Sub xffaCompras_Load(sender As Object, e As EventArgs) Handles Me.Load
        If rgOpc.EditValue <> "Efectivo" Or rgOpc.EditValue <> "Crédito" Or rgOpc.EditValue <> "Contado" Or rgOpc.EditValue <> "Trámite CK" Then
            glueEncargado.Enabled = True
            glueEncargado.Enabled = True
            glueIR.Enabled = True
        ElseIf rgOpc.EditValue = "Efectivo" Then
            glueEncargado.Enabled = True
            glueIR.Enabled = True
        End If

        CargarAP()
        CargarAuxiliares()
        ActualizarAP()
        Habilitar(True)
        cePoliza.Checked = False
        tIdTGPoliza.EditValue = 0

        With Me.glueEncargado.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueIR.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProveedores.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = True
        End With

        With Me.riglueCC
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueCentroCosto
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueRetenciones
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueTipoPoliza
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub
#End Region

#Region "gvDetalleEntrada_CellValueChanged"
    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        Try
            Dim dt As New DataSet

            If e.Column.FieldName.ToString = "CuentaContable" Then
                Dim ds As New DataSet
                ds = objnFG.Consultas(String.Format("SELECT  Descripcion,
                                                             ER 
                                                    FROM    cCatalogoContable 
                                                    WHERE  Cuenta = '{0}' 
                                                    AND id_empresa = {1}",
                gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable"), IdEmpresa), "Consulta")
                gvDetalleEntrada.SetFocusedRowCellValue("NombreCuenta", ds.Tables(0).Rows(0).Item(0))
                bER = ds.Tables(0).Rows(0).Item(1)
            End If

            If e.Column.FieldName.ToString = "DebeC$" Then
                ColumnaModificada = "DebeC$"
            End If
            If e.Column.FieldName.ToString = "HaberC$" Then
                ColumnaModificada = "HaberC$"
            End If
            If e.Column.FieldName.ToString = "DebeU$" Then
                ColumnaModificada = "DebeU$"
            End If
            If e.Column.FieldName.ToString = "HaberU$" Then
                ColumnaModificada = "HaberU$"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "gvDetalleEntrada_InitNewRow"
    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NumeroPoliza"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdTipoPoliza"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Factura de Compra de Crédito" & tID.Text)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("RUC"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Razon Social"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Factura"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Emision"), Format(deFechaE.EditValue, "yyyy/MM/dd"))
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdRetencion"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
        deFecha.Enabled = False
    End Sub
#End Region

#Region "gvDetalleEntrada_RowUpdated"
    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If gvDetalleEntrada.GetFocusedRowCellValue("Linea") <> 1 Then
                Try
                    If Validar() Then
                        teTC.EditValue = BuscarTCE()
                        objeCompras.IdEmpresa = IdEmpresa
                        objeCompras.IdCompra = tID.Text
                        objeCompras.NoFactura = teFacturaInverza.EditValue
                        objeCompras.Descripcion = tDescripcion.EditValue
                        objeCompras.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                     Format(Month(deFecha.EditValue), "00"),
                                                                                                     Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeCompras.FechaEmision = String.Format("{0}/{1}/{2}", Format(Year(deFechaE.EditValue), "0000"),
                                                                                                                Format(Month(deFechaE.EditValue), "00"),
                                                                                                                Format(Microsoft.VisualBasic.Day(deFechaE.EditValue), "00"))
                        objeCompras.Credito = False
                        objeCompras.DiasCredito = seDiasCredito.EditValue
                        objeCompras.FechaVencimiento = String.Format("{0}/{1}/{2}", Format(Year(deFechaVencimiento.EditValue), "0000"),
                                                                                                                       Format(Month(deFechaVencimiento.EditValue), "00"),
                                                                                                                       Format(Microsoft.VisualBasic.Day(deFechaVencimiento.EditValue), "00"))
                        objeCompras.IdProveedor = glueProveedores.EditValue
                        objeCompras.IdEncargado = glueEncargado.EditValue
                        objeCompras.IdRetencion = glueIR.EditValue
                        objeCompras.TasaCambio = Val(teTC.EditValue)
                        objeCompras.TipoCompra = rgOpc.EditValue
                        objeCompras.Renglon = rgRenglon.EditValue
                        objeCompras.Poliza = IIf(cePoliza.Checked, "1", "0")

                        If Moneda = "C$" Then
                            objeCompras.Moneda = "C$"
                            objeCompras.SubTotal = Val(teCordobas.EditValue)
                            objeCompras.IVA = Val(teIVA.EditValue)
                            objeCompras.IR = Val(teIR.EditValue)
                            objeCompras.RetencionAlcaldia = Val(teRetAlcaldia.EditValue)
                            objeCompras.ValorCordobas = Val(teTotalCompra.EditValue)
                        Else
                            objeCompras.Moneda = "USD$"
                            objeCompras.SubTotalDolares = Val(teCordobas.EditValue)
                            objeCompras.IVADolares = Val(teIVA.EditValue)
                            objeCompras.IRDolares = Val(teIR.EditValue)
                            objeCompras.RetencionAlcaldiaDolares = Val(teRetAlcaldia.EditValue)
                            objeCompras.ValorDolares = Val(teTotalCompra.EditValue)
                        End If
                        objeCompras.Uc = Usuario
                        objeComprasD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                        objeComprasD.CuentaContable = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                        objeComprasD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")
                        objeComprasD.NumeroPoliza = gvDetalleEntrada.GetFocusedRowCellValue("NumeroPoliza")
                        objeComprasD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")
                        objeComprasD.IdTipoPoliza = gvDetalleEntrada.GetFocusedRowCellValue("IdTipoPoliza")
                        objeComprasD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))

                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                        If gvDetalleEntrada.GetFocusedRowCellValue("Linea") > 0 Then
                            Select Case ColumnaModificada
                                Case "DebeC$"
                                    objeComprasD.DebeCordobas = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                                    objeComprasD.DebeDolares = Math.Round((gvDetalleEntrada.GetFocusedRowCellValue("DebeC$") / Val(teTC.EditValue)), 2)
                                    objeComprasD.HaberCordobas = 0
                                    objeComprasD.HaberDolares = 0
                                Case "DebeU$"
                                    objeComprasD.DebeCordobas = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$") * Val(teTC.EditValue)
                                    objeComprasD.DebeDolares = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")
                                    objeComprasD.HaberCordobas = 0
                                    objeComprasD.HaberDolares = 0
                                Case "HaberC$"
                                    objeComprasD.DebeCordobas = 0
                                    objeComprasD.DebeDolares = 0
                                    objeComprasD.HaberCordobas = gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")
                                    objeComprasD.HaberDolares = Math.Round((gvDetalleEntrada.GetFocusedRowCellValue("HaberC$") / Val(teTC.EditValue)), 2)
                                Case "HaberU$"
                                    objeComprasD.DebeCordobas = 0
                                    objeComprasD.DebeDolares = 0
                                    objeComprasD.HaberCordobas = gvDetalleEntrada.GetFocusedRowCellValue("HaberU$") * Val(teTC.EditValue)
                                    objeComprasD.HaberDolares = gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")
                            End Select
                        Else
                            objeComprasD.DebeCordobas = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                            objeComprasD.DebeDolares = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")
                            objeComprasD.HaberCordobas = gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")
                            objeComprasD.HaberDolares = gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")
                        End If

                        objeComprasD.Documento = gvDetalleEntrada.GetFocusedRowCellValue("Documento")
                        objeComprasD.Um = Usuario

                        If Moneda = "C$" Then
                            objnCompras.spfaCompras(objeCompras, objeComprasD)
                        Else
                            objnCompras.spfaComprasDolares(objeCompras, objeComprasD)
                        End If

                        'objnFG.EjecutarComando(String.Format("Execute spCuadrarDetalleAsiento {0},'{1}',{2},{3}", IdEmpresa, "", objeCompras.IdCompra, 9))

                        tID.Text = objeCompras.IdCompra
                        CargarDetalle(tID.EditValue)
                        CargarAuxiliares()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                    CargarDetalle(tID.Text)
                End Try
            Else
                MsgBox("No se puede modificar el registro de la Cuenta de Banco")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Exit Sub
        End Try
    End Sub
#End Region

#Region "ComprobanteCuadrado"
    Private Function ComprobanteCuadrado(ByRef Mensaje As String) As Boolean
        Dim ds As New DataSet
        If tID.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("SELECT  CASE WHEN Sum(DebeC$) IS NULL 
                                                                                          THEN 0 
                                                                                          ELSE Sum(DebeC$) 
                                                                                 END,
                                                                                 CASE WHEN Sum(HaberC$) IS NULL 
                                                                                          THEN 0 
                                                                                          ELSE Sum(HaberC$) 
                                                                                 END 
                                                                   FROM      faComprasDetalle
                                                                   WHERE    IdCompra = '{0}' 
                                                                                 AND id_empresa = {1}", tID.EditValue, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Mensaje = String.Format("La codificación contable esta cuadrada, con un valor en el debe de: {0} y un valor en el haber de: {1}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1))
                Return True
            Else
                Mensaje = String.Format("La codificación contable esta descuadrada, con un valor en el debe de: {0} y un valor en el haber de: {1}, y una diferencia de: {2}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1), ds.Tables(0).Rows(0).Item(0) - ds.Tables(0).Rows(0).Item(1))
                Return False
            End If
        End If
    End Function
#End Region

#Region "EsTransaccional"
    Private Function EsTransaccional(Cuenta As String) As Boolean
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("SELECT  Transaccional 
                                                                    FROM cCatalogoContable 
                                                                    WHERE Cuenta = '{0}' 
                                                                                AND id_empresa = {1}", Cuenta, IdEmpresa), "CT")
            EsTransaccional = ds.Tables(0).Rows(0).Item(0)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function
#End Region

#Region "gvDetalleEntrada_ValidateRow"
    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)
            Dim cDebeC As GridColumn = Vista.Columns("DebeC$")
            Dim cHaberC As GridColumn = Vista.Columns("HaberC$")
            Dim cDebeU As GridColumn = Vista.Columns("DebeU$")
            Dim cHaberU As GridColumn = Vista.Columns("HaberU$")
            Dim cCuenta As GridColumn = Vista.Columns("CuentaContable")
            Dim Documento As GridColumn = Vista.Columns("Documento")
            Dim cLinea As GridColumn = Vista.Columns("Linea")
            Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")
            Dim cITP As GridColumn = Vista.Columns("IdTipoPoliza")
            Dim cIdRet As GridColumn = Vista.Columns("IdRetencion")
            Dim cNoPoliza As GridColumn = Vista.Columns("NumeroPoliza")

            Dim vDebeC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeC), Double)
            Dim vHaberC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberC), Double)
            Dim vDebeU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeU), Double)
            Dim vHaberU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberU), Double)
            Dim vLinea As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cLinea), Integer)
            Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)
            Dim vcITP As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cITP), Integer)
            Dim vIdRet As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdRet), Integer)
            Dim vNoPoliza As String = CType(Vista.GetRowCellValue(e.RowHandle, cNoPoliza), String)

            Dim dt As New DataSet
            Dim dn As New DataSet

            If cePoliza.Checked Then
                dn = objnFG.Consultas(String.Format("
                    Select  Coalesce(Aplicada,0)
                    From ciMLiquidacionPoliza
                    Where id_empresa = {0} And
                    NumeroPoliza = '{1}';
                ", IdEmpresa, vNoPoliza), "ValidaNoPoliza")
            End If

            dt = objnFG.Consultas(String.Format("   IF EXISTS(
                                                        Select [Cuenta Contable]
                                                        From faRetenciones
                                                        Where id_empresa = {1} And
                                                        [Cuenta Contable] = '{0}' And
                                                        (Efectuadas = 0 Or Efectuadas IS NULL)
                                                    )
                                                    Begin
                                                        Select 1
                                                    End
                                                    Else
                                                    Begin
                                                        Select 0
                                                    End;",
                                                gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable"),
                                                IdEmpresa), "Consulta")
            IdRet = dt.Tables(0).Rows(0).Item(0)

            teTC.EditValue = BuscarTCE()
            Dim Tasa As Double = IIf(teTC.Text = vbNullString, 0, Val(teTC.EditValue))

            If Tasa = 0 Then
                e.Valid = False
                Exit Sub
            End If

            If Vista.GetRowCellValue(e.RowHandle, cLinea) = 0 Then
                Select Case ColumnaModificada
                    Case "DebeC$"
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(teTC.EditValue)), 2))
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                    Case "HaberC$"
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(teTC.EditValue)), 2))
                    Case "DebeU$"
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")) * Val(teTC.EditValue)), 2))
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                    Case "HaberU$"
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(teTC.EditValue)), 2))
                End Select
            End If

            If Val(Vista.GetRowCellValue(e.RowHandle, cDebeC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cDebeU)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cHaberC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cHaberU)) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cDebeC, "El valor debe de ser mayor que cero en al menos el Debe o el Haber, no pueden ser ambos 0")
            ElseIf IsDBNull(Vista.GetRowCellValue(e.RowHandle, cCuenta)) Then
                e.Valid = False
                Vista.SetColumnError(cCuenta, "Debe seleccionar una cuenta contable transaccional")
            ElseIf EsTransaccional(Vista.GetRowCellValue(e.RowHandle, cCuenta)) = False Then
                e.Valid = False
                Vista.SetColumnError(cCuenta, "La Cuenta contable debe ser Transaccional para poder formar parte de este asiento")
            ElseIf (Vista.GetRowCellValue(e.RowHandle, Documento) = vbNullString) Then
                e.Valid = False
                Vista.SetColumnError(Documento, "El Nombre de Documento no  puede ser vacio")
            ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 And bER Then
                e.Valid = False
                Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
            ElseIf IdRet And (vIdRet = 0 Or vIdRet = -1) Then
                e.Valid = False
                Vista.SetColumnError(cIdRet, "La Cuenta Contable utilizada está relacionada con una cuenta de retención, por favor elija el Id de Retención para continuar")
            ElseIf vcITP <= 0 And cePoliza.Checked = True Then
                e.Valid = False
                Vista.SetColumnError(cITP, "Debe seleccionar un tipo de póliza para continuar")
            ElseIf cePoliza.Checked = True Then
                If dn.Tables(0).Rows(0).Item(0) Then
                    e.Valid = False
                    Vista.SetColumnError(cNoPoliza, "El número de Póliza seleccionada ya se encuentra aplicada, por favor desaplique antes de grabar un gasto asociado y recalcular")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "gcRegistros_DoubleClick"
    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Dim ds As New DataSet
        Try
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Anulada") = True Or gvRegistros.GetFocusedRowCellValue("Pagada") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Then
                MsgBox("Esta Factura no puede ser modificado porque puede estar Anulada, Pagada o Contabilizada")
                Exit Sub
            End If

            If Not IsDBNull(gvRegistros.GetFocusedRowCellValue("IdEntrada")) Then
                If gvRegistros.GetFocusedRowCellValue("IdEntrada") <> "" Then
                    MsgBox("La CxP no puede ser editada porque proviene del Módulo de Control de Inventario", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            End If

            Habilitar(False)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            CargarAuxiliares()

            tID.Text = gvRegistros.GetFocusedRowCellValue("IdCompra")
            teFacturaInverza.EditValue = gvRegistros.GetFocusedRowCellValue("NoFactura")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            deFechaE.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Emision")
            teTC.EditValue = BuscarTCE()
            glueProveedores.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdProveedor")), -1, gvRegistros.GetFocusedRowCellValue("IdProveedor"))
            glueEncargado.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdEncargado")), -1, gvRegistros.GetFocusedRowCellValue("IdEncargado"))
            glueIR.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdRetencion")), -1, gvRegistros.GetFocusedRowCellValue("IdRetencion"))
            glueIR.Properties.GetRowByKeyValue(glueIR.EditValue)
            rgOpc.EditValue = gvRegistros.GetFocusedRowCellValue("Tipo Compra")
            cePoliza.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Poliza")), False, gvRegistros.GetFocusedRowCellValue("Poliza"))
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            seDiasCredito.EditValue = gvRegistros.GetFocusedRowCellValue("Dias Credito")
            deFechaVencimiento.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Vencimiento")

            If IsDBNull(gvRegistros.GetFocusedRowCellValue("Renglon")) Then
                rgRenglon.SelectedIndex = 3
            ElseIf gvRegistros.GetFocusedRowCellValue("Renglon") = 0 Then
                rgRenglon.SelectedIndex = 3
            ElseIf gvRegistros.GetFocusedRowCellValue("Renglon") = 11 Then
                rgRenglon.SelectedIndex = 0
            ElseIf gvRegistros.GetFocusedRowCellValue("Renglon") = 12 Then
                rgRenglon.SelectedIndex = 1
            ElseIf gvRegistros.GetFocusedRowCellValue("Renglon") = 13 Then
                rgRenglon.SelectedIndex = 2
            End If

            Moneda = gvRegistros.GetFocusedRowCellValue("Moneda")

            If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
                lblTitulo.Text = "Valores expresados en Córdobas C$"
                teCordobas.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total")
                teIVA.EditValue = gvRegistros.GetFocusedRowCellValue("IVA")
                teIR.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retencion IR")), "0.00", gvRegistros.GetFocusedRowCellValue("Retencion IR"))
                teRetAlcaldia.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retencion Alcaldia")), "0.00", gvRegistros.GetFocusedRowCellValue("Retencion Alcaldia"))
                teTotalCompra.EditValue = gvRegistros.GetFocusedRowCellValue("Valor Cordobas")
            Else
                lblTitulo.Text = "Valores expresados en Dólares USD$"
                teCordobas.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total Dolares")
                teIVA.EditValue = gvRegistros.GetFocusedRowCellValue("IVA Dolares")
                teIR.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retencion IR Dolares")), "0.00", gvRegistros.GetFocusedRowCellValue("Retencion IR Dolares"))
                teRetAlcaldia.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retencion Alcaldia Dolares")), "0.00", gvRegistros.GetFocusedRowCellValue("Retencion Alcaldia Dolares"))
                teTotalCompra.EditValue = gvRegistros.GetFocusedRowCellValue("Valor Dolares")
            End If

            CargarDetalle(gvRegistros.GetFocusedRowCellValue("IdCompra"))
            deFecha.Enabled = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Botones"
    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 9
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    cePoliza.Checked = False
                Case "Soportes"
                    Dim xfAS As New xfComprasSoportes
                    If gvRegistros.GetFocusedRowCellValue("IdCompra") <> vbNullString Then
                        xfAS.tIdAsiento.Text = gvRegistros.GetFocusedRowCellValue("IdCompra")
                        xfAS.tIdSoporte.Text = "0"
                        xfAS.ShowDialog()
                    End If
                    cePoliza.Checked = False
                Case "FC"
                    Try
                        If rgOpc.Text <> "Efectivo" Or rgOpc.Text <> "Crédito" Or rgOpc.Text <> "Contado" Or rgOpc.Text <> "Trámite CK" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = False
                            glueEncargado.Enabled = False
                            glueIR.Enabled = False
                        ElseIf rgOpc.EditValue = "Efectivo" Then
                            glueEncargado.Enabled = True
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                        ElseIf rgOpc.EditValue = "Crédito" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                        ElseIf rgOpc.EditValue = "Contado" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                        ElseIf rgOpc.EditValue = "Trámite CK" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                        End If
                        Limpiar()
                        glueIR.Enabled = False
                        glueIR.ReadOnly = False
                        Moneda = "C$"
                        lblTitulo.Text = "Valores expresados en Córdobas C$"
                        teTC.Text = BuscarTC()
                        Habilitar(False)
                        CargarAuxiliares()
                        xtcPestañas.SelectedTabPageIndex = 1
                        Crear = True
                        deFecha.Enabled = True
                        tID.Text = "0"
                        glueProveedores.EditValue = -1
                        glueEncargado.EditValue = -1
                        glueIR.EditValue = -1
                        glueEncargado.Enabled = False
                        'glueProveedores.Enabled = False
                        glueEncargado.Enabled = False
                        teFacturaInverza.Focus()
                        wuiBotones.Buttons(0).Properties.Enabled = True
                        cePoliza.Checked = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "FD"
                    Try
                        If rgOpc.EditValue <> "Efectivo" Or rgOpc.EditValue <> "Crédito" Or rgOpc.EditValue <> "Contado" Or rgOpc.EditValue <> "Trámite CK" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = False
                            glueEncargado.Enabled = False
                            glueIR.Enabled = False
                        ElseIf rgOpc.EditValue = "Efectivo" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                            glueIR.Enabled = True
                        ElseIf rgOpc.EditValue = "Crédito" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                        ElseIf rgOpc.EditValue = "Contado" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                        ElseIf rgOpc.EditValue = "Trámite CK" Then
                            glueEncargado.Enabled = False
                            'glueProveedores.Enabled = True
                            glueIR.Enabled = True
                        End If
                        Limpiar()
                        glueIR.Enabled = False
                        glueIR.ReadOnly = False
                        Moneda = "USD$"
                        lblTitulo.Text = "Valores expresados en Dólares USD$"
                        teTC.Text = BuscarTC()
                        Habilitar(False)
                        CargarAuxiliares()
                        xtcPestañas.SelectedTabPageIndex = 1
                        Crear = True
                        deFecha.Enabled = True
                        tID.Text = "0"
                        glueProveedores.EditValue = -1
                        glueEncargado.EditValue = -1
                        glueIR.EditValue = -1
                        teFacturaInverza.Focus()
                        wuiBotones.Buttons(0).Properties.Enabled = True
                        cePoliza.Checked = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Borrar"
                    Try
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Then
                            MsgBox("No se puede Borrar el registro porque esta Contabilizado", vbOKOnly, "Advertencia")
                            Exit Sub
                        ElseIf gvRegistros.GetFocusedRowCellValue("Anulada") Then
                            MsgBox("No se puede Borrar el registro porque esta Anulado", vbOKOnly, "Advertencia")
                            Exit Sub
                        ElseIf gvRegistros.GetFocusedRowCellValue("Pagada") Then
                            MsgBox("No se puede Borrar el registro porque esta Pagado", vbOKOnly, "Advertencia")
                            Exit Sub
                        ElseIf gvRegistros.GetFocusedRowCellValue("Valor Cordobas Pagados") > 0 Or gvRegistros.GetFocusedRowCellValue("Valor Dolares Pagados") > 0 Then
                            MsgBox("No se puede Borrar el registro porque tiene Pagos parciales realizados, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If MsgBox("¿Esta seguro que desea Borrar el Documento?: " & gvRegistros.GetFocusedRowCellValue("IdCompra"), vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                                If IsDBNull(gvRegistros.GetFocusedRowCellValue("IdEntrada")) Then
                                    If IsDBNull(gvRegistros.GetFocusedRowCellValue("IdLoteActivo")) Then
                                        objnFG.EjecutarComando(String.Format(" DELETE FROM faComprasSoportes 
                                                                               WHERE  id_empresa = {0} 
                                                                               AND IdCompra = '{1}';

                                                                               DELETE FROM  faComprasDetalle 
                                                                               WHERE id_empresa = {0} 
                                                                               AND IdCompra = '{1}' 
                                                                               /*AND NoFactura = '{2}'*/;

                                                                               DELETE FROM faCompras 
                                                                               WHERE  id_empresa = {0} 
                                                                               AND IdCompra = '{1}' 
                                                                               AND NoFactura = '{2}';",
                                                     IdEmpresa,
                                                     gvRegistros.GetFocusedRowCellValue("IdCompra"),
                                                     gvRegistros.GetFocusedRowCellValue("NoFactura")))
                                        ActualizarAP()
                                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                                        Exit Sub
                                    End If
                                    objnFG.EjecutarComando(String.Format("  DELETE FROM faComprasSoportes 
                                                                            WHERE id_empresa = {0} 
                                                                            AND IdCompra = '{1}';
                                                                            DELETE FROM faComprasDetalle 
                                                                            WHERE id_empresa = {0} 
                                                                            AND IdCompra = '{1}' 
                                                                            AND NoFactura = '{2}';
                                                                            DELETE FROM faCompras 
                                                                            WHERE id_empresa = {0} 
                                                                            AND IdCompra = '{1}' 
                                                                            AND NoFactura = '{2}';
                                                                            UPDATE afActivosFijos 
                                                                            SET 
                                                                            [Id Compra] = '',
                                                                            [Aplicado CxP] = 0
                                                                            WHERE id_empresa = {0} AND IdLoteActivo = {3};",
                                                                            IdEmpresa,
                                                                            gvRegistros.GetFocusedRowCellValue("IdCompra"),
                                                                            gvRegistros.GetFocusedRowCellValue("NoFactura"),
                                                                            gvRegistros.GetFocusedRowCellValue("IdLoteActivo")))
                                Else
                                    objnFG.EjecutarComando(String.Format(" DELETE FROM faComprasSoportes 
                                                                                                                      WHERE id_empresa = {0} 
                                                                                                                                  AND IdCompra = '{1}';
                                                                                                 DELETE FROM faComprasDetalle 
                                                                                                                      WHERE id_empresa = {0} 
                                                                                                                                  AND IdCompra = '{1}'
                                                                                                                                  AND NoFactura = '{2}';
                                                                                                 DELETE FROM faCompras 
                                                                                                                      WHERE  id_empresa = {0} 
                                                                                                                                  AND IdCompra = '{1}' 
                                                                                                                                  AND NoFactura = '{2}';
                                                                                                 UPDATE ciEntradas 
                                                                                                 SET 
                                                                                                 IdCompra = '' 
                                                                                                 WHERE id_empresa = {0} 
                                                                                                            AND IdEntrada = '{3}';",
                                                                                                 IdEmpresa,
                                                                                                 gvRegistros.GetFocusedRowCellValue("IdCompra"),
                                                                                                 gvRegistros.GetFocusedRowCellValue("NoFactura"),
                                                                                                 gvRegistros.GetFocusedRowCellValue("IdEntrada")))
                                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                                End If
                                ActualizarAP()
                            Else
                                Exit Sub
                            End If
                        End If
                        cePoliza.Checked = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Contabilizar Entradas"
                    Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), "0000"),
                                                                                                  Format(Month(gvRegistros.GetFocusedRowCellValue("Fecha")), "00"),
                                                                                                  Format(Microsoft.VisualBasic.Day(gvRegistros.GetFocusedRowCellValue("Fecha")), "00"))
                    Try
                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows
                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                                Fecha = String.Format("{0}/{1}/{2}", Format(Year(FilaSeleccionada.Item("Fecha Emision")), "0000"),
                                                                                         Format(Month(FilaSeleccionada.Item("Fecha Emision")), "00"),
                                                                                         Format(Microsoft.VisualBasic.Day(FilaSeleccionada.Item("Fecha Emision")), "00"))
                                If MesCerrado(Year(FilaSeleccionada.Item("Fecha")), Month(FilaSeleccionada.Item("Fecha"))) Then
                                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If
                                If FilaSeleccionada.Item("IdAsientoContable") = vbNullString And FilaSeleccionada.Item("Contabilizado") = False Then
                                    If IsDBNull(FilaSeleccionada.Item("IdEntrada")) Then
                                        If IsDBNull(FilaSeleccionada.Item("IdLoteActivo")) Then
                                            objnFG.EjecutarComando(String.Format("Execute spfaContabilizarCompra {0},'{1}','{2}','{3}','{4}'", IdEmpresa,
                                                                 FilaSeleccionada.Item("IdCompra"), Fecha, FilaSeleccionada.Item("Descripcion"), Usuario))
                                            MsgBox("Se Contabilizaron los registros Correctamente", vbOKOnly, "Operación Realizada con Exito")
                                            ActualizarAP()
                                            Exit Sub
                                        End If
                                        objnFG.EjecutarComando(String.Format("Execute spfaContabilizarCompra {0},'{1}','{2}','{3}','{4}'", IdEmpresa,
                                                                 FilaSeleccionada.Item("IdCompra"), Fecha, FilaSeleccionada.Item("Descripcion"), Usuario))
                                    Else
                                        If FilaSeleccionada.Item("IdEntrada") <> vbNullString Then
                                            objnFG.EjecutarComando(String.Format("Execute spfaContabilizarCompra {0},'{1}','{2}','{3}','{4}'", IdEmpresa,
                                                                     FilaSeleccionada.Item("IdCompra"), Fecha, FilaSeleccionada.Item("Descripcion"), Usuario))
                                        Else
                                            objnFG.EjecutarComando(String.Format("Execute spfaContabilizarCompra {0},'{1}','{2}','{3}','{4}'", IdEmpresa,
                                                                     FilaSeleccionada.Item("IdCompra"), Fecha, FilaSeleccionada.Item("Descripcion"), Usuario))
                                        End If
                                    End If
                                    IdAsiento = vbNullString
                                End If
                            Next
                            MsgBox("Se Contabilizaron los registros Correctamente", vbOKOnly, "Operación Realizada con Exito")
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Descontabilizar Entradas"
                    Try
                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows
                        Dim i As Integer = 0
                        Dim dt As New DataSet
                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvRegistros.GetDataRow(Fila)

                                If MesCerrado(Year(FilaSeleccionada.Item("Fecha")), Month(FilaSeleccionada.Item("Fecha"))) Then
                                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If

                                If FilaSeleccionada.Item("IdAsientoContable") <> vbNullString And FilaSeleccionada.Item("Contabilizado") = True And FilaSeleccionada.Item("Pagada") = False Then

                                    dt = objnFG.Consultas(String.Format("SELECT 
	                                                                        (SELECT COALESCE(COUNT(*),0) 
	                                                                        FROM faComprasPagos 
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        IdCompra = '{1}' AND 
	                                                                        Anulado = 0) 	
	                                                                        +
	                                                                        (SELECT COALESCE(COUNT(*),0) 
	                                                                        FROM faComprasPagos 
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        IdCompra = '{1}' AND 
	                                                                        Anulado = 1 AND 
	                                                                        CONVERT(DATE,[Fecha Anulado]) > '{2}')",
                                                                        IdEmpresa,
                                                                        FilaSeleccionada.Item("IdCompra"), Format(Now(), "yyyy/MM/dd")), "VDC")

                                    If dt.Tables(0).Rows(0).Item(0) = 0 Then
                                        objnFG.EjecutarComando(String.Format("Execute spDescontabilizarEntradasCxP {0},'{1}','{2}','{3}'", IdEmpresa,
                                                                         FilaSeleccionada.Item("IdCompra"), FilaSeleccionada.Item("IdAsientoContable").ToString, Usuario))
                                        i = i + 1
                                    Else
                                        MsgBox(String.Format("La Compra {0}, no se puede descontabilizar porque tiene pagos efectuados, por favor verifique", FilaSeleccionada.Item("IdCompra")), vbOKOnly, "Advertencia")
                                    End If
                                    dt = Nothing

                                    IdAsiento = vbNullString
                                End If
                            Next
                            If i > 0 Then
                                MsgBox("Se descontabilizaron los registros Seleccionados", vbOKOnly, "Operación Realizada con Exito")
                            Else
                                MsgBox("No se descontabilizó ningún registro, por favor verifique que no esté anulado o pagado", vbOKOnly, "Advertencia")
                            End If

                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Descontabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                        cePoliza.Checked = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Imprimir Asiento"
                    Try
                        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                        'Dim Informe As New xrAsientos() With {.DataSource = Nothing}
                        Dim Informe As New xrAsientosAutorizados With {.DataSource = Nothing}
                        Dim Fi As String
                        Dim Ff As String

                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") = False Then
                            MsgBox("No se puede imprimir el asiento si no está contabilizada la compra, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        ds = objnFG.Consultas(String.Format("Select Coalesce([Elaborado Por],''),
                                                                Coalesce([Elaborado Cargo],''),
                                                                Coalesce([Revisado Por],''),
                                                                Coalesce([Revisado Cargo],''),
                                                                Coalesce([Autorizado Por],''),
                                                                Coalesce([Autorizado Cargo],'')
                                                        From mseFirmas
                                                        Where id_empresa = {0} And IdModulo = 1;", IdEmpresa), "Firmas")

                        Fi = Format(Year(deFi.EditValue), "0000") & "/" & Format(Month(deFi.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00")
                        Ff = Format(Year(deFf.EditValue), "0000") & "/" & Format(Month(deFf.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00")

                        Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsientoContable"), Fi, Ff)
                        Informe.XrLabel2.Text = RazonSocial

                        If ds.Tables(0).Rows.Count > 0 Then
                            If ds.Tables(0).Rows(0).Item(0) = String.Empty Then
                                Informe.xrRotEP.Visible = False
                                Informe.xrEP.Visible = False
                                Informe.xrEC.Visible = False
                            Else
                                Informe.xrRotEP.Visible = True
                                Informe.xrEP.Visible = True
                                Informe.xrEP.Text = ds.Tables(0).Rows(0).Item(0)
                                Informe.xrEC.Visible = True
                                Informe.xrEC.Text = ds.Tables(0).Rows(0).Item(1)
                            End If

                            If ds.Tables(0).Rows(0).Item(2) = String.Empty Then
                                Informe.xrRotRP.Visible = False
                                Informe.xrRP.Visible = False
                                Informe.xrRC.Visible = False
                            Else
                                Informe.xrRotRP.Visible = True
                                Informe.xrRP.Visible = True
                                Informe.xrRP.Text = ds.Tables(0).Rows(0).Item(2)
                                Informe.xrRC.Visible = True
                                Informe.xrRC.Text = ds.Tables(0).Rows(0).Item(3)
                            End If

                            If ds.Tables(0).Rows(0).Item(4) = String.Empty Then
                                Informe.xrRotAP.Visible = False
                                Informe.xrAP.Visible = False
                                Informe.xrAC.Visible = False
                            Else
                                Informe.xrRotAP.Visible = True
                                Informe.xrAP.Visible = True
                                Informe.xrAP.Text = ds.Tables(0).Rows(0).Item(4)
                                Informe.xrAC.Visible = True
                                Informe.xrAC.Text = ds.Tables(0).Rows(0).Item(5)
                            End If
                        Else
                            Informe.xrRotEP.Visible = False
                            Informe.xrEP.Visible = False
                            Informe.xrEC.Visible = False

                            Informe.xrRotRP.Visible = False
                            Informe.xrRP.Visible = False
                            Informe.xrRC.Visible = False

                            Informe.xrRotAP.Visible = False
                            Informe.xrAP.Visible = False
                            Informe.xrAC.Visible = False
                        End If

                        If Informe.RowCount > 0 Then
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xrTitulo.Text = "COMPROBANTE DE DIARIO"
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "BuscarTCE"
    Private Function BuscarTCE() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFechaE.EditValue), "0000"), Format(Month(deFechaE.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaE.EditValue), "00"))
            ds = objnFG.Consultas(String.Format(" SELECT CASE WHEN ValorOficial IS NULL 
                                                                                 THEN 0 
                                                                                 ELSE ValorOficial 
                                                                                 END 
                                                                     FROM    cTasaCambio 
                                                                     WHERE  Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

#Region "Botones"
    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Guardar y Contabilizar"
                    Dim ds As New DataSet
                    Dim da As New DataSet
                    Dim dt As New DataSet

                    If gvDetalleEntrada.DataRowCount = 0 Then
                        MsgBox("No se puede Guardar y Contabilizar esta compra porque no hay detalle reflejado, por favor haga click en Cargar Detalle y verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    Dim frmAnticipo As New xfAplicarAnticiposProveedores

                    dt = objnFG.Consultas(String.Format("SELECT 
                                                            (
	                                                            SELECT	COALESCE(COUNT(*),0)
	                                                            FROM mseConfiguracion AS mc
	                                                            WHERE mc.id_empresa = {0} AND mc.Id IN (10,11) AND 
	                                                            mc.Cuenta <> ''
                                                            )
                                                            +
                                                            (
	                                                            SELECT COALESCE(COUNT(*),0)
	                                                            FROM faConfiguracionCxP
	                                                            WHERE id_empresa = {0} AND 
	                                                            Utilidad = 1 AND Activa = 1
                                                            )
                                                            +
                                                            (
	                                                            SELECT COALESCE(COUNT(*),0)
	                                                            FROM faConfiguracionCxP
	                                                            WHERE id_empresa = {0} AND 
	                                                            Utilidad = 0 AND Activa = 1
                                                            )", IdEmpresa), "Valida")
                    If dt.Tables(0).Rows(0).Item(0) = 0 Or dt.Tables(0).Rows(0).Item(0) = 1 Or dt.Tables(0).Rows(0).Item(0) = 3 Then
                        MsgBox("No se puede Contabilizar esta compra porque la configuración de las cuentas por diferencias cambiarias no está completa, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If cePoliza.Checked = True Then
                        ValidarTipoPoliza()
                    End If
                    If tID.Text <> vbNullString Then
                        ds = objnFG.Consultas(String.Format("SELECT  COALESCE(Sum(DebeC$),0),
                                                                     COALESCE(Sum(HaberC$),0)
                                                            FROM     faComprasDetalle
                                                            WHERE   IdCompra = '{0}' 
                                                            AND id_empresa = {1}", tID.EditValue, IdEmpresa), "SumaDetalle")
                        If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                            Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                          Format(Month(deFecha.EditValue), "00"),
                                                                                                          Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                            If MsgBox("El Documento esta cuadrado, a continuación se va a contabilizar, ¿Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                                objnFG.EjecutarComando(String.Format("Execute spfaContabilizarCompra 
                                                                                            {0},
                                                                                            '{1}',
                                                                                            '{2}',
                                                                                            '{3}',
                                                                                            '{4}'",
                                                                                            IdEmpresa,
                                                                                            tID.EditValue,
                                                                                            Fecha,
                                                                                            tDescripcion.Text,
                                                                                            Usuario))
                                Habilitar(True)
                                Limpiar()
                                CargarDetalle(tID.Text)
                                xtcPestañas.SelectedTabPageIndex = 0
                                CargarAP()
                                ActualizarAP()
                                CargarAuxiliares()
                            End If
                        Else
                            MsgBox("No se puede guardar la Transacción porque el detalle esta descuadrado. Por favor verificar.", MsgBoxStyle.Critical, "Mensaje")
                            Exit Sub
                        End If
                    End If
                Case "Cargar Detalle"
                    If Val(teTC.EditValue) = 0 Then
                        MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        Try
                            Dim ds As New DataSet
                            Dim dsRa As New DataSet

                            ds = objnFG.Consultas(String.Format("SELECT Q1.Cuenta,
                                                                        Q2.Descripcion 
                                                                FROM mseConfiguracion AS Q1 
                                                                INNER JOIN cCatalogoContable AS Q2 
                                                                    ON Q1.Cuenta = Q2.Cuenta 
                                                                    AND Q2.id_empresa = {0} 
                                                                WHERE Q1.id_empresa = {0} 
                                                                AND Q1.Id = {1}", IdEmpresa, 2), "BuscarCuenta")
                            If ds.Tables(0).Rows.Count = 0 Then
                                MsgBox("Debe agregar la Cuenta Contable correspondiente al IVA afectado para poder continuar, vaya a Contabilidad - Pestaña: Configuración, Opción: Configuración", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If

                            If Validar() Then
                                objnFG.EjecutarComando(String.Format("
                                                                    IF EXISTS(
                                                                        SELECT IdCompra 
                                                                        FROM    faCompras 
                                                                        WHERE  id_empresa = {0} 
                                                                        AND IdCompra = '{1}') 
                                                                    BEGIN 
                                                                        DELETE 
                                                                        FROM    faComprasDetalle 
                                                                        WHERE  id_empresa = {0} 
                                                                        AND IdCompra = '{1}';  
                                                                    END",
                                IdEmpresa,
                                tID.EditValue,
                                teFacturaInverza.Text))
                                TipoCambioEmision = BuscarTCE()
                            Else
                                Exit Sub
                            End If

                            If Moneda = "C$" Then
                                objeCompras.IdEmpresa = IdEmpresa
                                objeCompras.IdCompra = tID.Text
                                objeCompras.NoFactura = teFacturaInverza.EditValue
                                objeCompras.Descripcion = tDescripcion.EditValue
                                objeCompras.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                             Format(Month(deFecha.EditValue), "00"),
                                                                                                             Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                                objeCompras.FechaEmision = String.Format("{0}/{1}/{2}", Format(Year(deFechaE.EditValue), "0000"),
                                                                                                                        Format(Month(deFechaE.EditValue), "00"),
                                                                                                                        Format(Microsoft.VisualBasic.Day(deFechaE.EditValue), "00"))
                                objeCompras.Credito = False
                                objeCompras.DiasCredito = seDiasCredito.EditValue
                                objeCompras.FechaVencimiento = String.Format("{0}/{1}/{2}", Format(Year(deFechaVencimiento.EditValue), "0000"),
                                                                                                                               Format(Month(deFechaVencimiento.EditValue), "00"),
                                                                                                                               Format(Microsoft.VisualBasic.Day(deFechaVencimiento.EditValue), "00"))
                                objeCompras.IdProveedor = glueProveedores.EditValue
                                objeCompras.IdEncargado = glueEncargado.EditValue
                                objeCompras.IdRetencion = glueIR.EditValue
                                objeCompras.TasaCambio = Val(teTC.EditValue)
                                objeCompras.TipoCompra = rgOpc.EditValue
                                objeCompras.Renglon = rgRenglon.EditValue
                                objeCompras.Poliza = IIf(cePoliza.Checked, 1, 0)
                                objeCompras.Moneda = "C$"
                                objeCompras.SubTotal = Val(teCordobas.EditValue)
                                objeCompras.IVA = Val(teIVA.EditValue)
                                objeCompras.IR = Val(teIR.EditValue)
                                objeCompras.RetencionAlcaldia = Val(teRetAlcaldia.EditValue)
                                objeCompras.ValorCordobas = Val(teTotalCompra.EditValue)
                                objeCompras.Uc = Usuario


                                If Format(deFecha.EditValue, "yyyy/MM/dd") = Format(deFechaE.EditValue, "yyyy/MM/dd") Then
                                    objeComprasD.Linea = 0
                                    objeComprasD.NumeroPoliza = String.Empty
                                    If rgOpc.EditValue <> "Efectivo" Then
                                        objeComprasD.CuentaContable = glueProveedores.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueProveedores.GetSelectedDataRow("Nombre Cuenta")
                                    ElseIf rgOpc.EditValue = "Efectivo" Then
                                        objeComprasD.CuentaContable = glueEncargado.GetSelectedDataRow("CtaContablePasivo")
                                        objeComprasD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Pasivo")
                                    End If
                                    objeComprasD.IdCentroCosto = 0
                                    objeComprasD.IdTipoPoliza = 0
                                    objeComprasD.IdRetencion = glueIR.EditValue
                                    objeComprasD.DebeCordobas = 0
                                    objeComprasD.DebeDolares = 0
                                    objeComprasD.HaberCordobas = Val(teTotalCompra.EditValue)
                                    objeComprasD.HaberDolares = Math.Round((Val(teTotalCompra.EditValue) / Val(teTC.EditValue)), 2)
                                    objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                    objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                    objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                    objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                    objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                    objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                    objnCompras.spfaCompras(objeCompras, objeComprasD)

                                    If Val(teIVA.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.CuentaContable = ds.Tables(0).Rows(0).Item(0)
                                        objeComprasD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.DebeCordobas = Val(teIVA.EditValue)
                                        objeComprasD.DebeDolares = Math.Round((Val(teIVA.EditValue) / Val(teTC.EditValue)), 2)
                                        objeComprasD.HaberCordobas = 0
                                        objeComprasD.HaberDolares = 0
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaCompras(objeCompras, objeComprasD)
                                    End If

                                    If Val(teRetAlcaldia.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion")
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teRetAlcaldia.EditValue)
                                        objeComprasD.HaberDolares = Math.Round((Val(teRetAlcaldia.EditValue) / Val(teTC.EditValue)), 2)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaCompras(objeCompras, objeComprasD)
                                    End If

                                    If Val(teIR.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty

                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion")

                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teIR.EditValue)
                                        objeComprasD.HaberDolares = Math.Round((Val(teIR.EditValue) / Val(teTC.EditValue)), 2)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaCompras(objeCompras, objeComprasD)
                                    End If
                                End If

                                If Format(deFechaE.EditValue, "yyyy/MM/dd") < Format(deFecha.EditValue, "yyyy/MM/dd") Then
                                    objeComprasD.Linea = 0
                                    objeComprasD.NumeroPoliza = String.Empty
                                    If rgOpc.EditValue <> "Efectivo" Then
                                        objeComprasD.CuentaContable = glueProveedores.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueProveedores.GetSelectedDataRow("Nombre Cuenta")
                                    ElseIf rgOpc.EditValue = "Efectivo" Then
                                        objeComprasD.CuentaContable = glueEncargado.GetSelectedDataRow("CtaContablePasivo")
                                        objeComprasD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Pasivo")
                                    End If
                                    objeComprasD.IdCentroCosto = 0
                                    objeComprasD.IdTipoPoliza = 0
                                    objeComprasD.IdRetencion = glueIR.EditValue
                                    objeComprasD.DebeCordobas = 0
                                    objeComprasD.DebeDolares = 0
                                    objeComprasD.HaberCordobas = Val(teTotalCompra.EditValue)
                                    objeComprasD.HaberDolares = Math.Round((Val(teTotalCompra.EditValue) / TipoCambioEmision), 2)
                                    objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                    objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                    objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                    objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                    objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                    objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                    objnCompras.spfaCompras(objeCompras, objeComprasD)

                                    If Val(teIVA.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.CuentaContable = ds.Tables(0).Rows(0).Item(0)
                                        objeComprasD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.DebeCordobas = Val(teIVA.EditValue)
                                        objeComprasD.DebeDolares = Math.Round((Val(teIVA.EditValue) / TipoCambioEmision), 2)
                                        objeComprasD.HaberCordobas = 0
                                        objeComprasD.HaberDolares = 0
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaCompras(objeCompras, objeComprasD)
                                    End If

                                    If Val(teRetAlcaldia.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable") 'dsRa.Tables(0).Rows(0).Item(0)
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion") 'dsRa.Tables(0).Rows(0).Item(1)
                                        objeComprasD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")
                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teRetAlcaldia.EditValue)
                                        objeComprasD.HaberDolares = Math.Round((Val(teRetAlcaldia.EditValue) / TipoCambioEmision), 2)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaCompras(objeCompras, objeComprasD)
                                    End If

                                    If Val(teIR.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion")
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teIR.EditValue)
                                        objeComprasD.HaberDolares = Math.Round((Val(teIR.EditValue) / TipoCambioEmision), 2)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaCompras(objeCompras, objeComprasD)
                                    End If
                                End If
                            Else
                                objeCompras.IdEmpresa = IdEmpresa
                                objeCompras.IdCompra = tID.Text
                                objeCompras.NoFactura = teFacturaInverza.EditValue
                                objeCompras.Descripcion = tDescripcion.EditValue
                                objeCompras.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                             Format(Month(deFecha.EditValue), "00"),
                                                                                                             Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                                objeCompras.FechaEmision = String.Format("{0}/{1}/{2}", Format(Year(deFechaE.EditValue), "0000"),
                                                                                                                        Format(Month(deFechaE.EditValue), "00"),
                                                                                                                        Format(Microsoft.VisualBasic.Day(deFechaE.EditValue), "00"))
                                objeCompras.Credito = False
                                objeCompras.DiasCredito = seDiasCredito.EditValue
                                objeCompras.FechaVencimiento = String.Format("{0}/{1}/{2}", Format(Year(deFechaVencimiento.EditValue), "0000"),
                                                                                                                               Format(Month(deFechaVencimiento.EditValue), "00"),
                                                                                                                               Format(Microsoft.VisualBasic.Day(deFechaVencimiento.EditValue), "00"))
                                objeCompras.IdProveedor = glueProveedores.EditValue
                                objeCompras.IdEncargado = glueEncargado.EditValue
                                objeCompras.IdRetencion = glueIR.EditValue
                                objeCompras.TasaCambio = Val(teTC.EditValue)
                                objeCompras.TipoCompra = rgOpc.EditValue
                                objeCompras.Renglon = rgRenglon.EditValue
                                objeCompras.Poliza = IIf(cePoliza.Checked, "1", "0")
                                objeCompras.Moneda = "USD$"
                                objeCompras.SubTotalDolares = Val(teCordobas.EditValue)
                                objeCompras.IVADolares = Val(teIVA.EditValue)
                                objeCompras.IRDolares = Val(teIR.EditValue)
                                objeCompras.RetencionAlcaldia = Val(teRetAlcaldia.EditValue)
                                objeCompras.ValorDolares = Val(teTotalCompra.EditValue)
                                objeCompras.Uc = Usuario


                                If Format(deFecha.EditValue, "yyyy/MM/dd") = Format(deFechaE.EditValue, "yyyy/MM/dd") Then
                                    objeComprasD.Linea = 0
                                    objeComprasD.NumeroPoliza = String.Empty
                                    objeComprasD.IdRetencion = glueIR.EditValue
                                    If rgOpc.EditValue <> "Efectivo" Then
                                        objeComprasD.CuentaContable = glueProveedores.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueProveedores.GetSelectedDataRow("Nombre Cuenta")
                                    ElseIf rgOpc.EditValue = "Efectivo" Then
                                        objeComprasD.CuentaContable = glueEncargado.GetSelectedDataRow("CtaContablePasivo")
                                        objeComprasD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Pasivo")
                                    End If
                                    objeComprasD.IdCentroCosto = 0
                                    objeComprasD.IdTipoPoliza = 0
                                    objeComprasD.DebeCordobas = 0
                                    objeComprasD.DebeDolares = 0
                                    objeComprasD.HaberCordobas = Val(teTotalCompra.EditValue) * Val(teTC.EditValue)
                                    objeComprasD.HaberDolares = Val(teTotalCompra.EditValue)
                                    objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                    objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                    objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                    objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                    objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                    objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                    objnCompras.spfaComprasDolares(objeCompras, objeComprasD)

                                    If Val(teIVA.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = ds.Tables(0).Rows(0).Item(0)
                                        objeComprasD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.DebeCordobas = Val(teIVA.EditValue) * Val(teTC.EditValue)
                                        objeComprasD.DebeDolares = Val(teIVA.EditValue)
                                        objeComprasD.HaberCordobas = 0
                                        objeComprasD.HaberDolares = 0
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaComprasDolares(objeCompras, objeComprasD)
                                    End If

                                    If Val(teRetAlcaldia.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion")
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teRetAlcaldia.EditValue) * Val(teTC.EditValue)
                                        objeComprasD.HaberDolares = Val(teRetAlcaldia.EditValue)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaComprasDolares(objeCompras, objeComprasD)
                                    End If

                                    If Val(teIR.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion")
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0

                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teIR.EditValue) * Val(teTC.EditValue)
                                        objeComprasD.HaberDolares = Val(teIR.EditValue)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaComprasDolares(objeCompras, objeComprasD)
                                    End If
                                End If

                                If Format(deFechaE.EditValue, "yyyy/MM/dd") < Format(deFecha.EditValue, "yyyy/MM/dd") Then
                                    objeComprasD.Linea = 0
                                    objeComprasD.NumeroPoliza = String.Empty
                                    objeComprasD.IdRetencion = glueIR.EditValue
                                    objeComprasD.CuentaContable = glueProveedores.GetSelectedDataRow("Cuenta Contable")
                                    objeComprasD.NombreCuenta = glueProveedores.GetSelectedDataRow("Nombre Cuenta")
                                    objeComprasD.IdCentroCosto = 0
                                    objeComprasD.IdTipoPoliza = 0
                                    objeComprasD.DebeCordobas = 0
                                    objeComprasD.DebeDolares = 0
                                    objeComprasD.HaberCordobas = Val(teTotalCompra.EditValue) * TipoCambioEmision
                                    objeComprasD.HaberDolares = Val(teTotalCompra.EditValue)
                                    objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                    objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                    objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                    objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                    objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                    objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                    objnCompras.spfaComprasDolares(objeCompras, objeComprasD)

                                    If Val(teIVA.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = ds.Tables(0).Rows(0).Item(0)
                                        objeComprasD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.DebeCordobas = Val(teIVA.EditValue) * TipoCambioEmision
                                        objeComprasD.DebeDolares = Val(teIVA.EditValue)
                                        objeComprasD.HaberCordobas = 0
                                        objeComprasD.HaberDolares = 0
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaComprasDolares(objeCompras, objeComprasD)
                                    End If

                                    If Val(teRetAlcaldia.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable") 'dsRa.Tables(0).Rows(0).Item(0)
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion") 'dsRa.Tables(0).Rows(0).Item(1)
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teRetAlcaldia.EditValue) * TipoCambioEmision
                                        objeComprasD.HaberDolares = Val(teRetAlcaldia.EditValue)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaComprasDolares(objeCompras, objeComprasD)
                                    End If

                                    If Val(teIR.EditValue) > 0 Then
                                        objeComprasD.Linea = 0
                                        objeComprasD.NumeroPoliza = String.Empty
                                        objeComprasD.IdRetencion = glueIR.EditValue
                                        objeComprasD.CuentaContable = glueIR.GetSelectedDataRow("Cuenta Contable")
                                        objeComprasD.NombreCuenta = glueIR.GetSelectedDataRow("Descripcion")
                                        objeComprasD.IdCentroCosto = 0
                                        objeComprasD.IdTipoPoliza = 0
                                        objeComprasD.DebeCordobas = 0
                                        objeComprasD.DebeDolares = 0
                                        objeComprasD.HaberCordobas = Val(teIR.EditValue) * TipoCambioEmision
                                        objeComprasD.HaberDolares = Val(teIR.EditValue)
                                        objeComprasD.Documento = "Factura de Compra de Crédito: " & tID.Text

                                        objeComprasD.RUC = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("RUC")), "", gvDetalleEntrada.GetFocusedRowCellValue("RUC"))
                                        objeComprasD.RazonSocial = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")), "", gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"))
                                        objeComprasD.Factura = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Factura")), "", gvDetalleEntrada.GetFocusedRowCellValue("Factura"))
                                        objeComprasD.SubTotal = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")), 0.00, gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"))
                                        objeComprasD.FechaEmision = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")), Now(), gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"))

                                        objnCompras.spfaComprasDolares(objeCompras, objeComprasD)
                                    End If
                                End If

                            End If
                            tID.Text = objeCompras.IdCompra
                            CargarDetalle(tID.EditValue)
                            CargarAuxiliares()
                            gcDetalle.Enabled = True

                        Catch ex As Exception
                            MsgBox(ex.Message)
                            CargarDetalle(tID.Text)
                        End Try
                    End If
                Case "Borrar"
                    Try
                        If gvDetalleEntrada.GetFocusedRowCellValue("Contabilizado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Anulado") = False _
                            Or gvDetalleEntrada.GetFocusedRowCellValue("Conciliado") = False Then
                            Try
                                If MsgBox("¿Esta seguro que desea eliminar este detalle?", vbYesNo, "Por favor elija una opción") = vbYes Then
                                    objnFG.EjecutarComando(String.Format("DELETE FROM  faComprasDetalle 
                                                                                                WHERE            id_empresa = {0} 
                                                                                                                      AND IdCompra = '{1}'
                                                                                                                      AND NoFactura = '{2}' 
                                                                                                                      AND Linea= {3}",
                                                                         IdEmpresa, tID.EditValue, teFacturaInverza.Text,
                                                                         gvDetalleEntrada.GetFocusedRowCellValue("Linea")))
                                    CargarDetalle(tID.Text)
                                Else
                                    Exit Sub
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        Else
                            MsgBox("No es posible eliminar este detalle pues la Compra ya fue Contabilizada, Anulado o Conciliado", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Actualizar"
                    CargarAuxiliares()
                    MsgBox("Se ha actualizado los catálogos auxiliares del Formulario", vbOKOnly, "Notificación")
                Case "Regresar"
                    Dim Msj As String = vbNullString
                    If ComprobanteCuadrado(Msj) Then
                        MsgBox(Msj, MsgBoxStyle.OkOnly, "Notificación")
                        Habilitar(True)
                        Limpiar()
                        CargarDetalle(tID.Text)
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                    Else
                        If MsgBox(Msj & "¿Desea finalizar la transacción en otro momento?", vbYesNo, "Advertencia") = vbYes Then
                            Habilitar(True)
                            Limpiar()
                            CargarDetalle(tID.Text)
                            xtcPestañas.SelectedTabPageIndex = 0
                            CargarAP()
                            ActualizarAP()
                        End If
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Validar Tipo Poliza"
    Private Function ValidarTipoPoliza() As Boolean
        Try
            ValidarTipoPoliza = True
            If rigluevTipoPoliza.EditingValue Then
                MsgBox("El tipo de Poliza es un campo obligatorio , por favor seleccion ar el tipo de poliza a usar", vbOKOnly, "Advertencia")
                ValidarTipoPoliza = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function
#End Region

#Region "Validar"
    Private Function Validar() As Boolean
        Try
            Validar = True
            If tDescripcion.Text = vbNullString Then
                MsgBox("La Descripción de la Compra es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
                Validar = False
                tDescripcion.Select()
            ElseIf Val(teTC.EditValue) = 0 Then
                tDescripcion.Select()
                MsgBox("Se debe de registrar la Tasa de Cambio para crear la Compra")
                Validar = False
                teTC.Select()
                If rgOpc.EditValue <> "Efectivo" Then
                    If glueProveedores.EditValue = -1 Then
                        MsgBox("Es necesario Especificar el Proveedor al que pertenece la Compra", vbOKOnly, "Advertencia")
                        Validar = False
                        glueProveedores.Select()
                    End If
                ElseIf glueIR.EditValue = -1 And Not IsDBNull(glueProveedores.GetSelectedDataRow("Gran Contribuyente")) And glueProveedores.GetSelectedDataRow("Pago Retenciones") <> "RETENER AL PAGAR" Then
                    If Not glueProveedores.GetSelectedDataRow("Gran Contribuyente") Then
                        MsgBox("Es necesario Especificar la Retención IR al que pertenece la Compra", vbOKOnly, "Advertencia")
                        Validar = False
                        glueIR.Select()
                    End If
                ElseIf glueProveedores.GetSelectedDataRow("Pago Retenciones") = vbNullString Or glueProveedores.GetSelectedDataRow("Pago Retenciones") = "" Then
                    Validar = False
                    MsgBox("Debe de Indicar en que momento se realizará la Retención al Proveedor, si al Facturar o al Pagar", vbCritical, "Advertencia")
                    glueProveedores.Select()
                End If
            ElseIf teFacturaInverza.Text = vbNullString Then
                MsgBox("No se puede dejar en blanco el número de la Factura del Proveedor, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                tID.Select()
            ElseIf rgOpc.EditValue.ToString = "-1" Then
                MsgBox("Se debe elegir la Condición o Forma de Pago", vbOKOnly, "Advertencia")
                Validar = False
                rgOpc.Select()
            ElseIf rgRenglon.EditValue = -1 Then 'And Val(teIVA.EditValue) > 0 Then
                MsgBox("Se debe de elegir un tipo de Renglón para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                rgRenglon.Select()
            ElseIf Val(teCordobas.EditValue) <= 0 Then
                Validar = False
                MsgBox("El Monto de la Compra no puede ser menor o igual que Cero, por favor verifique", vbOKOnly, "Advertencia")
                teCordobas.Select()
            ElseIf Format(deFechaE.EditValue, "yyyy/MM/dd") > Format(deFecha.EditValue, "yyyy/MM/dd") Then
                Validar = False
                MsgBox("La Fecha de Emisión no puede ser mayor que la Fecha de Registro, por favor verifique", vbOKOnly, "Advertencia")
                deFechaE.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function
#End Region

#Region "CancelarFactura"
    Private Sub CancelarFactura()
        Try
            objnFG.EjecutarComando(String.Format("  DELETE FROM faCompras 
                                                                          WHERE id_empresa = {1} 
                                                                                      AND IdCompra = '{0}' 
                                                                                      AND Anulada = 0 
                                                                                      AND Pagada = 0 
                                                                                      AND Contabilizado = 0;", tID.EditValue, IdEmpresa))
            MsgBox(String.Format("La Compra: {0}, ha sido eliminada por haber cancelado la operación", tID.Text.ToString, vbOKOnly, "Advertencia"))
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
            Crear = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Habilitar(True)
        Limpiar()
        xtcPestañas.SelectedTabPageIndex = 0
        CargarAP()
        ActualizarAP()
        Crear = False
    End Sub
#End Region

#Region "BuscarTC"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                     Format(Month(deFecha.EditValue), "00"),
                                                                     Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN ValorOficial IS NULL 
                                                                                         THEN 0 
                                                                                         ELSE ValorOficial 
                                                                                END
                                                                    FROM    cTasaCambio 
                                                                    WHERE  Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

#Region "ValidarTC"
    Private Sub ValidarTC()
        teTC.Text = BuscarTC()
        If Val(teTC.Text) = 0 Or teTC.Text = vbNullString Then
            MsgBox("El Tipo de Cambio de Compra no ha sido registrada para esta fecha, por favor ingrese el valor antes de intentar grabar la Factura", vbOKOnly, "Advertencia")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
        End If
    End Sub
#End Region

#Region "Operaciones"
    Private Sub rgOpc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpc.SelectedIndexChanged
        If rgOpc.EditValue = "Contado" Then
            glueEncargado.Enabled = False
            seDiasCredito.Enabled = False
            seDiasCredito.EditValue = 0
        ElseIf rgOpc.EditValue = "Efectivo" Then
            glueEncargado.Enabled = True
            seDiasCredito.EditValue = 0
            teRetAlcaldia.EditValue = 0.00
            teRetAlcaldia.Enabled = False
        ElseIf rgOpc.EditValue = "Trámite CK" Then
            seDiasCredito.Enabled = True
            seDiasCredito.EditValue = 8
            glueEncargado.Enabled = False
        ElseIf rgOpc.EditValue = "Crédito" Then
            seDiasCredito.Enabled = True
            seDiasCredito.EditValue = IIf(glueProveedores.GetSelectedDataRow("Dias Credito") = 0, 15, glueProveedores.GetSelectedDataRow("Dias Credito"))
            glueEncargado.Enabled = False
        End If
    End Sub
#End Region

#Region "Cordobas_EditValueChanged"
    Private Sub teCordobas_EditValueChanged(sender As Object, e As EventArgs) Handles teCordobas.EditValueChanged
        Try
            If Val(glueIR.EditValue) > 0 Then
                teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) -
            ((Val(teCordobas.EditValue)) * (glueIR.GetSelectedDataRow("Porcentaje") / 100)) - Val(teRetAlcaldia.EditValue)
                teIR.EditValue = ((Val(teCordobas.EditValue)) * (glueIR.GetSelectedDataRow("Porcentaje") / 100))
            ElseIf Val(glueIR.EditValue) <= 0 Then
                teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) - Val(teRetAlcaldia.EditValue)
                teIR.EditValue = "0.00"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "IVA_EditValueChanged"
    Private Sub teIVA_EditValueChanged(sender As Object, e As EventArgs) Handles teIVA.EditValueChanged
        If Val(glueIR.EditValue) > 0 Then
            teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) -
        ((Val(teCordobas.EditValue)) * (glueIR.GetSelectedDataRow("Porcentaje") / 100)) - Val(teRetAlcaldia.EditValue)
            teIR.EditValue = ((Val(teCordobas.EditValue)) * (glueIR.GetSelectedDataRow("Porcentaje") / 100))
        ElseIf glueIR.EditValue <= 0 Then
            teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) - Val(teRetAlcaldia.EditValue)
            teIR.EditValue = "0.00"
        End If
    End Sub
#End Region

#Region "IR_EditValueChanged"
    Private Sub teIR_EditValueChanged(sender As Object, e As EventArgs) Handles teIR.EditValueChanged
        If Val(glueIR.EditValue) > 0 Then
            teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) -
            Val(teIR.EditValue) - Val(teRetAlcaldia.EditValue)
        ElseIf Val(glueIR.EditValue) <= 0 Then
            teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) - Val(teRetAlcaldia.EditValue)
            teIR.EditValue = "0.00"
        End If
    End Sub
#End Region

#Region "RetAlcaldia_EditValueChanged"
    Private Sub teRetAlcaldia_EditValueChanged(sender As Object, e As EventArgs) Handles teRetAlcaldia.EditValueChanged
        If Val(glueIR.EditValue) > 0 Then
            teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) -
        ((Val(teCordobas.EditValue)) * (glueIR.GetSelectedDataRow("Porcentaje") / 100)) - Val(teRetAlcaldia.EditValue)
            teIR.EditValue = ((Val(teCordobas.EditValue)) * (glueIR.GetSelectedDataRow("Porcentaje") / 100))
        ElseIf Val(glueIR.EditValue) <= 0 Then
            teTotalCompra.EditValue = Val(teCordobas.EditValue) + Val(teIVA.EditValue) - Val(teRetAlcaldia.EditValue)
            teIR.EditValue = "0.00"
            teRetAlcaldia.EditValue = "0.00"
        End If
    End Sub
#End Region

#Region "Validaciones Fechas"
    Private Sub deFechaE_Validating(sender As Object, e As CancelEventArgs) Handles deFechaE.Validating
        Try
            ValidarTC()
            BuscarTCE()
            If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                'CancelarFactura()
                e.Cancel = True
            Else
                e.Cancel = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            e.Cancel = True
        End Try
    End Sub

    Private Sub deFecha_Validating(sender As Object, e As CancelEventArgs) Handles deFecha.Validating
        Try
            ValidarTC()
            If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                'CancelarFactura()
                e.Cancel = True
            Else
                e.Cancel = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


#End Region

#Region "CargarDatosDetalleTipoPoliza"

    Private Sub CargarDatosDetalleTipoPoliza(ByVal IdEmpresa As Integer, ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format(" SELECT    G.id_empresa,
                                                        G.Numeropoliza,
                                                        TP.Descripcion,
                                                        G.uc,
                                                        G.um,
                                                        G.fc,
                                                        G.fm 
                                            FROM ciGastosPoliza AS G 
                                            INNER JOIN ciTipoGastosPoliza AS TP 
                                                 ON G.IdTipoGastosP = TP.Id 
                                            WHERE G.id_empresa = {0} 
                                            AND G.Numeropoliza = '{1}' ", IdEmpresa, NumeroPoliza), "DetalleTipoGastosPoliza")
    End Sub
#End Region

#Region "FacturaInverza_KeyDown"
    Private Sub teFacturaInverza_KeyDown(sender As Object, e As KeyEventArgs) Handles teFacturaInverza.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter : SendKeys.Send("{TAB}") : e.SuppressKeyPress = True
                If teFacturaInverza.Text.Length = 0 Then
                    cePoliza.Checked = False
                    CargarDatosDetalleTipoPoliza(IdEmpresa, teFacturaInverza.Text)
                    teFacturaInverza.Focus()

                ElseIf teFacturaInverza.Text <> " " Then
                    cePoliza.Checked = True
                    CargarDatosDetalleTipoPoliza(IdEmpresa, teFacturaInverza.Text)
                    Poliza_Check(IdEmpresa, teFacturaInverza.Text)
                End If
        End Select
    End Sub
#End Region

#Region "PolizaCheck"
    Private Sub cePoliza_CheckedChanged(sender As Object, e As EventArgs) Handles cePoliza.CheckedChanged
        If cePoliza.Checked = True Then
            objeCompras.Poliza = 1
        ElseIf cePoliza.Checked = False Then
            objeCompras.Poliza = 0
        End If
    End Sub
#End Region

#Region "Proveedores_EditValueChanged"
    Private Sub glueProveedores_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedores.EditValueChanged
        Try
            If Val(glueProveedores.EditValue) > 0 Then
                If IsDBNull(glueProveedores.GetSelectedDataRow("Pago Retenciones")) Then
                    MsgBox("Es necesario espeficicar en qué momento se registrarán las Retenciones para el Proveedor", vbCritical, "Advertencia")
                    Exit Sub
                End If

                If IsDBNull(glueProveedores.GetSelectedDataRow("Gran Contribuyente")) Then
                    teIR.Enabled = True
                    glueIR.Enabled = True
                    Exit Sub
                End If

                If glueProveedores.GetSelectedDataRow("Pago Retenciones") = "RETENER AL PAGAR" Or glueProveedores.GetSelectedDataRow("Gran Contribuyente") Then
                    teIR.EditValue = 0.00
                    teIR.Enabled = False
                    teRetAlcaldia.EditValue = 0.00
                    teRetAlcaldia.Enabled = False
                    glueIR.EditValue = -1
                    glueIR.Enabled = False
                Else
                    teIR.Enabled = True
                    teRetAlcaldia.Enabled = True
                    glueIR.Enabled = True
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "gvRegistros_MasterRowExpanded"
    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub
#End Region

    Private Sub Poliza_Check(ByVal IdEmpresa As Integer, ByVal Npoliza As String)
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub seDiasCredito_EditValueChanged(sender As Object, e As EventArgs) Handles seDiasCredito.EditValueChanged
        deFechaVencimiento.EditValue = DateAdd(DateInterval.Day, seDiasCredito.EditValue, deFecha.EditValue)
    End Sub

    Private Sub glueIR_Popup(sender As Object, e As EventArgs) Handles glueIR.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedores_Popup(sender As Object, e As EventArgs) Handles glueProveedores.Popup
        Try
            Dim ctrl As GridLookUpEdit = sender
            ctrl.Properties.View.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub riglueCCC_Popup(sender As Object, e As EventArgs) Handles riglueCCC.Popup
        Dim ctrl As SearchLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub deFechaE_Enter(sender As Object, e As EventArgs) Handles deFechaE.Enter
        Dim Fec As Date = deFecha.EditValue
        deFecha.EditValue = Fec
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTipoGastosPoliza_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueTipoPoliza_Popup(sender As Object, e As EventArgs) Handles riglueTipoPoliza.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEncargado_Enter(sender As Object, e As EventArgs) Handles glueEncargado.Enter
        CargarAuxiliares()
    End Sub

    Private Sub glueEncargado_Popup(sender As Object, e As EventArgs) Handles glueEncargado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEncargado_EditValueChanged(sender As Object, e As EventArgs) Handles glueEncargado.EditValueChanged
        teIR.EditValue = 0.00
        teIR.Enabled = False
        teRetAlcaldia.EditValue = 0.00
        teRetAlcaldia.Enabled = False
        ' glueIR.Enabled = False
    End Sub

    Private Sub riglueRetenciones_Popup(sender As Object, e As EventArgs) Handles riglueRetenciones.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class