Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors
Imports System.IO
Imports System.ComponentModel

Public Class xfTransaccionesEgresosBAntiProveedores
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeD As New eDocumentos
    Dim objeDD As New eDocumentosD
    Dim objnD As New nDocumentosBancos
    Dim Crear As Boolean = False
    Dim IdRet As Boolean = False

    Dim ColumnaModificad As String = String.Empty
    Dim bER As Boolean

    Dim nIdBanco As Integer
    Dim nIdCuenta As Integer
    Dim sNoCuenta As String
    Dim sBanco As String
    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

#Region "Load"
    Private Sub xfTransaccionesEgresosBAntiProveedores_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        With Me.glueCuentasBancos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueEncargado.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProveedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueCC
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueRetenciones
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.riglueCentroCosto
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        If ceCajaChica.Checked = True Then
            TipoMovimientoEncargado()
        ElseIf ceCajaChica.Checked = False Then
            TipoMovimiento()
        End If

        If ceCajaChica.Checked = True Then
            ActualizarAPEncargado()
        ElseIf ceCajaChica.Checked = False Then
            ActualizarAP()
        End If

        CargarAP()
        ActualizarAP()
        Habilitar(True)
    End Sub

#End Region

#Region "Habilitar"
    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbImprimir.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub
#End Region

#Region "Cargar"
    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        If chkcajachica.Checked = True Then
            ActualizarAPEncargado()
        ElseIf chkcajachica.Checked = False Then
            ActualizarAP()
        End If
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
    End Sub
#End Region

#Region "ActualizarAP"
    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"),
                                                           Format(Month(deFi.EditValue), "00"),
                                                           Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"),
                                                           Format(Month(deFf.EditValue), "00"),
                                                           Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DateFormat DMY;
                                                        SELECT      Q1.IdDocumento,
                                                                    Q1.Contabilizado,
                                                                    Q1.AsientoContable,
                                                                    Q1.Fecha,
                                                                    Q1.NoCuenta,
                                                                    Q1.NoDocumento,
                                                                    Q1.Beneficiario,
                                                                    Q1.Concepto,
                                                                    Q1.MontoC$,
                                                                    Q1.MontoU$,
                                                                    Q1.TC,
                                                                    Q1.TCParalelo,
                                                                    Q1.Conciliado,
                                                                    Q1.FechaConciliacion,
                                                                    Q1.Anulado,
                                                                    Q1.Moneda,
                                                                    Q1.IdTipoDocumento,
                                                                    Q1.IdBanco,
                                                                    Q1.Banco,
                                                                    Q1.IdCuenta,
                                                                    Q2.[Nombre de Cuenta],
                                                                    Q1.IdProveedor,
                                                                    Q1.IdFactura,
                                                                    Coalesce(Q1.IdEncargado,0) As IdEncargado,
                                                                    CONVERT(BIT,Coalesce(Q1.[Caja Chica],0)) As [Caja Chica],
                                                                    Coalesce(Q1.Encargado,'') As Encargado,
                                                                    Q1.FechaAnulacion,                                                                                                                                 Q1.uc,
                                                                    Q1.um,
                                                                    Q1.fc,
                                                                    Q1.fm
                                                    FROM          bcDocumentos AS Q1 
                                                    INNER JOIN bcBancosDetalles AS Q2 ON   
                                                        Q1.id_empresa = Q2.id_empresa 
                                                        AND Q1.IdBanco = Q2.IdBanco 
                                                        AND Q1.IdCuenta = Q2.IdCuenta 
                                                        AND Q1.NoCuenta = Q2.NoCuenta
                                                    WHERE Q1.Fecha >= '{0}' 
                                                    AND Q1.Fecha <= '{1}' 
                                                    AND Q1.id_empresa = {2} 
                                                    AND Q1.IdTipoDocumento = 10 
                                                    AND Q1.Transaccion = 0 
                                                    AND (Q1.[Caja Chica] = 0 OR Q1.[Caja Chica] IS NULL)
                                                    ORDER BY  Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("SELECT  IdBanco, 
                                                                    IdCuenta,
                                                                    IdDocumento,
                                                                    Linea,
                                                                    CuentaContable,
                                                                    NombreCuenta,
                                                                    Coalesce(IdCentroCosto,0) AS IdCentroCosto,
                                                                    Documento,
                                                                    RUC,
                                                                    [Razon Social],
                                                                    Factura,
                                                                    [Sub Total],
                                                                    [Fecha Emision],
                                                                    Coalesce(IdRetencion,0) As IdRetencion,
                                                                    Coalesce([Numero Retencion],'') As [Numero Retencion],
                                                                    DebeC$,
                                                                    DebeU$,
                                                                    HaberC$,
                                                                    HaberU$
                                                        FROM bcDocumentosDetalle 
                                                        WHERE id_empresa = {0}", IdEmpresa), "TransaccionesDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Transacciones").Columns("IdDocumento"), dsm.Tables("TransaccionesDetalle").Columns("IdDocumento"), False)
                gcRegistros.DataSource = dsm.Tables("Transacciones")
                gvRegistros.Columns("MontoC$").ColumnEdit = ritteMontoC
                gvRegistros.Columns("MontoU$").ColumnEdit = ritteMontoD
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarAPEncargado()
        Dim dsm As New DataSet

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"),
                                                           Format(Month(deFi.EditValue), "00"),
                                                           Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"),
                                                           Format(Month(deFf.EditValue), "00"),
                                                           Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DateFormat DMY;
                                                        SELECT      Q1.IdBanco,
                                                                    Q1.Contabilizado,
                                                                    Q1.AsientoContable,
                                                                    Q1.IdCuenta,
                                                                    Q1.IdDocumento,
                                                                    Q1.NoCuenta,
                                                                    Q2.[Nombre de Cuenta],
                                                                    Q1.Fecha,
                                                                    Q1.IdTipoDocumento,
                                                                    Q1.Banco,
                                                                    Q1.NoDocumento,
                                                                    Q1.IdEncargado,
                                                                    Q1.IdFactura,
                                                                    --Q3.Factura,
                                                                    --Q3.[Fecha Emision],
                                                                    --Q3.[Sub Total],
                                                                    --Q3.RUC,
                                                                    Q1.Beneficiario,
                                                                    Q1.Concepto,
                                                                    Q1.Moneda,
                                                                    Q1.MontoC$,
                                                                    Q1.MontoU$,
                                                                    Q1.TC,
                                                                    Q1.TCParalelo,
                                                                    Q1.Conciliado,
                                                                    Q1.FechaConciliacion,
                                                                    Q1.Anulado,
                                                                    Q1.FechaAnulacion,   
                                                                    Coalesce(Q1.IdEncargado,0) As IdEncargado,
                                                                    CONVERT(BIT,Coalesce(Q1.[Caja Chica],0)) As [Caja Chica],
                                                                    Coalesce(Q1.Encargado,'') As Encargado,                                                                                                                                 Q1.uc,
                                                                    Q1.um,
                                                                    Q1.fc,
                                                                    Q1.fm
                                                    FROM bcDocumentos AS Q1 
                                                    /*INNER JOIN bcDocumentosDetalle as Q3 
                                                        ON Q3.id_empresa =  Q1.id_empresa 
                                                        AND Q1.IdDocumento = Q3.IdDocumento*/
                                                    INNER JOIN bcBancosDetalles AS Q2 
                                                        ON Q1.id_empresa = Q2.id_empresa 
                                                        AND Q1.IdBanco = Q2.IdBanco 
                                                        AND Q1.IdCuenta = Q2.IdCuenta 
                                                        AND Q1.NoCuenta = Q2.NoCuenta
                                                    WHERE Q1.Fecha >= '{0}' 
                                                    AND Q1.Fecha <= '{1}' 
                                                    AND Q1.id_empresa = {2} 
                                                    AND Q1.IdTipoDocumento = 18 
                                                    AND Q1.Transaccion = 0 
                                                    AND Q1.[Caja Chica] = 1
                                                    --AND Q3.Factura <> ''
                                                    ORDER BY  Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("SELECT  IdBanco, 
                                                                    IdCuenta,
                                                                    IdDocumento,
                                                                    Linea,
                                                                    CuentaContable,
                                                                    NombreCuenta,
                                                                    Coalesce(IdCentroCosto,0) AS IdCentroCosto,
                                                                    Documento,
                                                                    Factura,
                                                                    [Sub Total],
                                                                    [Fecha Emision],
                                                                    Coalesce(IdRetencion,0) As IdRetencion,
                                                                    Coalesce([Numero Retencion],'') As [Numero Retencion],
                                                                    DebeC$,
                                                                    DebeU$,
                                                                    HaberC$,
                                                                    HaberU$
                                                            FROM bcDocumentosDetalle 
                                                            WHERE id_empresa = {0}", IdEmpresa), "TransaccionesDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Transacciones").Columns("IdDocumento"), dsm.Tables("TransaccionesDetalle").Columns("IdDocumento"), False)
                gcRegistros.DataSource = dsm.Tables("Transacciones")
                gvRegistros.Columns("MontoC$").ColumnEdit = ritteMontoC
                gvRegistros.Columns("MontoU$").ColumnEdit = ritteMontoD
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "TipoMovimiento"
    Private Sub TipoMovimiento()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT IdTipoDocumento,
                                                    Descripcion,
                                                    Activo,
                                                    Ingreso 
                                            FROM bcTipoDocumento
                                            WHERE id_empresa = {0} 
                                            AND IdTipoDocumento = 10 
                                            AND Ingreso = 0", IdEmpresa), "TipoDocumentos")

        gluevTM.Columns.Clear()
        glueTM.Properties.DataSource = ds.Tables(0)
        glueTM.Properties.ValueMember = "IdTipoDocumento"
        glueTM.Properties.DisplayMember = "Descripcion"
        gluevTM.OptionsView.ColumnAutoWidth = False
        gluevTM.BestFitColumns()
        glueTM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub

    Private Sub TipoMovimientoEncargado()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT IdTipoDocumento,
                                                    Descripcion,
                                                    Activo,
                                                    Ingreso 
                                        FROM bcTipoDocumento
                                        WHERE id_empresa = {0} 
                                        AND IdTipoDocumento = 18 
                                        AND Ingreso = 0", IdEmpresa), "TipoDocumentosEncargado")

        gluevTM.Columns.Clear()
        glueTM.Properties.DataSource = ds.Tables(0)
        glueTM.Properties.ValueMember = "IdTipoDocumento"
        glueTM.Properties.DisplayMember = "Descripcion"
        gluevTM.OptionsView.ColumnAutoWidth = False
        gluevTM.BestFitColumns()
        glueTM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub
#End Region

#Region "CargarAuxiliares"
    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("SELECT Cuenta,
                                                        Descripcion,
                                                        Transaccional 
                                                FROM cCatalogoContable 
                                                WHERE id_empresa = {0} 
                                                ORDER BY Cuenta", IdEmpresa), "CatalogoContable")
            riglueCCC.View.Columns.Clear()
            riglueCCC.DataSource = ds.Tables(0)
            riglueCCC.ValueMember = "Cuenta"
            riglueCCC.DisplayMember = "Descripcion"
            riglueCCC.View.OptionsView.ColumnAutoWidth = False
            riglueCCC.View.BestFitColumns()
            riglueCCC.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("SELECT Q1.IdBanco,
                                                        Q2.[Nombre Banco],
                                                        Q1.IdCuenta,
                                                        Q1.NoCuenta,
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion,
                                                        Q1.ME 
                                                FROM bcBancosDetalles AS Q1 
                                                INNER JOIN bcBancos AS Q2 
                                                    ON Q1.id_empresa = Q2.id_empresa
                                                    AND Q1.IdBanco = Q2.IdBanco 
                                                INNER JOIN cCatalogoContable AS Q3 
                                                    ON Q1.CuentaContable = Q3.Cuenta 
                                                    AND Q3.id_empresa = {0}
                                                WHERE Q1.Activa = 1 
                                                AND Q1.id_empresa = {0}", IdEmpresa), "CuentasBancos")
            gluevCuentasBancos.Columns.Clear()
            glueCuentasBancos.Properties.DataSource = ds.Tables(0)
            glueCuentasBancos.Properties.ValueMember = "NoCuenta"
            glueCuentasBancos.Properties.DisplayMember = "Nombre de Cuenta"
            gluevCuentasBancos.OptionsView.ColumnAutoWidth = False
            gluevCuentasBancos.BestFitColumns()
            glueCuentasBancos.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("SELECT IdTipoDocumento,
                                                        Descripcion,
                                                        Activo,
                                                        Ingreso 
                                                FROM    bcTipoDocumento
                                                WHERE  id_empresa = {0} 
                                                AND IdTipoDocumento = 10 
                                                AND Ingreso = 0", IdEmpresa), "TipoDocumentos")

            gluevTM.Columns.Clear()
            glueTM.Properties.DataSource = ds.Tables(0)
            glueTM.Properties.ValueMember = "IdTipoDocumento"
            glueTM.Properties.DisplayMember = "Descripcion"
            gluevTM.OptionsView.ColumnAutoWidth = False


            ds = objnFG.Consultas(String.Format("SELECT Q3.TipoProveedor, 
                                                        Q3.IdProveedor, 
                                                        Q1.RUC, 
                                                        Q1.[Razon Social], 
                                                        Q1.[Gran Contribuyente],
                                                        Q1.Contacto AS Beneficiario, 
                                                        Q4.[Cuenta Contable] AS [Cuenta Pasivo],
                                                        Q2.Descripcion AS [Nombre Cuenta] 
                                                FROM ciProveedoresClasificacion AS Q3
                                                INNER JOIN ciProveedores AS Q1 
                                                    ON   Q3.id_empresa = Q1.id_empresa 
                                                    AND Q3.IdProveedor = Q1.IdProveedor
                                                INNER JOIN ciTipoProveedor AS Q4 
                                                    ON   Q3.id_empresa = Q4.id_empresa 
                                                    AND Q3.IdTipoProveedor = Q4.IdTipoProveedor
                                                INNER JOIN cCatalogoContable AS Q2 
                                                    ON   Q4.id_empresa = Q2.id_empresa 
                                                    AND Q4.[Cuenta Contable] = Q2.Cuenta
                                                WHERE Q3.id_empresa = {0}", IdEmpresa), "Proveedores")
            gluevProveedor.Columns.Clear()
            glueProveedor.Properties.DataSource = ds.Tables(0)
            glueProveedor.Properties.ValueMember = "TipoProveedor"
            glueProveedor.Properties.DisplayMember = "Razon Social"
            gluevProveedor.OptionsView.ColumnAutoWidth = False
            gluevProveedor.BestFitColumns()
            glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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

            ds = objnFG.Consultas(String.Format("Select * From faRetenciones Where id_empresa = {0}", IdEmpresa), "CatalogoRet")
            riglueRetenciones.View.Columns.Clear()
            riglueRetenciones.DataSource = ds.Tables(0)
            riglueRetenciones.ValueMember = "IdRetencion"
            riglueRetenciones.DisplayMember = "Descripcion"
            riglueRetenciones.View.OptionsView.ColumnAutoWidth = False
            rigluevRetenciones.BestFitColumns()
            riglueRetenciones.BestFitMode = BestFitMode.BestFitResizePopup
#Region "Encargado"
            ds = objnFG.Consultas(String.Format("SELECT fe.IdEncargado,
                                                        fe.Encargado,
                                                        fe.Fecha_Inicio,
                                                        fe.FondoAsignado,
                                                        fe.CtaContableActivo,
                                                        cc.Descripcion   AS  [Nombre Cuenta Activo],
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
                                                WHERE fe.id_empresa = {0}", IdEmpresa), "Encargado")
            gluevEncargado.Columns.Clear()
            glueEncargado.Properties.DataSource = ds.Tables(0)
            glueEncargado.Properties.ValueMember = "IdEncargado"
            glueEncargado.Properties.DisplayMember = "Encargado"
            gluevEncargado.OptionsView.ColumnAutoWidth = False
            gluevEncargado.BestFitColumns()
            glueEncargado.Properties.BestFitMode = BestFitMode.BestFitResizePopup

#End Region

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Crear"
    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click

        glueEncargado.Enabled = False
        glueEncargado.EditValue = 0

        Try
            Habilitar(False)
            If ceCajaChica.Checked Then
                TipoMovimientoEncargado()
            ElseIf ceCajaChica.Checked = False Then
                TipoMovimiento()
            End If

            Limpiar()
            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.EditValue = Now
            deFecha.Focus()
            tEmpresa.Text = IdEmpresa
            teRUC.Text = RUC
            teRazonSocial.Text = RazonSocial
            If ceCajaChica.Checked = True Then
                glueTM.EditValue = 18
            ElseIf ceCajaChica.Checked = False Then
                glueTM.EditValue = 10
            End If

            glueTM.ReadOnly = True

            teRUC.EditValue = vbNullString
            teRazonSocial.EditValue = vbNullString
            teNoFactura.EditValue = vbNullString
            teST.EditValue = 0.00
            deFechaEmision.EditValue = Nothing

            tID.Text = ""
            Crear = True
            CargarDetalle(tID.Text)
            deFecha.Enabled = True
            ceME.Checked = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Limpiar"
    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            glueCuentasBancos.EditValue = "-1"
            deFecha.EditValue = Now

            If ceCajaChica.Checked = True Then
                glueTM.EditValue = 18
            ElseIf ceCajaChica.Checked = False Then
                glueTM.EditValue = 10
            End If


            tNoDocumento.Text = String.Empty
            glueProveedor.EditValue = -1
            tDescripcion.Text = String.Empty
            tTC.Text = "0.0000"
            teTCP.Text = "0.0000"
            tMC.Text = "0.00"
            tMontoD.Text = "0.00"
            teRUC.EditValue = vbNullString
            teRazonSocial.EditValue = vbNullString
            teNoFactura.EditValue = vbNullString
            teST.EditValue = 0.00

            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueCuentasBancos.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Cargar Detalle"

    Private Sub CargarDetalle(ByVal Documento As String)
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("SELECT Linea, 
                                                        CuentaContable, 
                                                        NombreCuenta, 
                                                        Coalesce(IdCentroCosto,0) AS IdCentroCosto,
                                                        Documento, 
                                                        DebeC$, 
                                                        HaberC$, 
                                                        DebeU$, 
                                                        HaberU$,
                                                        RUC,
                                                        [Razon Social],
                                                        Factura,
                                                        [Sub Total],
                                                        [Fecha Emision],
                                                        Coalesce(IdRetencion,0) As IdRetencion,
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion]
                                            FROM bcDocumentosDetalle 
                                            WHERE id_empresa = {0} 
                                            AND IdDocumento = '{1}' ", IdEmpresa, tID.Text), "DocumentosDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCCC
            gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
            gvDetalleEntrada.Columns("IdRetencion").ColumnEdit = riglueRetenciones

            gvDetalleEntrada.Columns("RUC").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Razon Social").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Factura").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Sub Total").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Fecha Emision").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Numero Retencion").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("Numero Retencion").Width = 150

            ritDebeC.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeC.Mask.EditMask = "n2"
            ritDebeU.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeU.Mask.EditMask = "n2"
            ritHaberC.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberC.Mask.EditMask = "n2"
            ritHaberU.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberU.Mask.EditMask = "n2"

            gvDetalleEntrada.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleEntrada.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleEntrada.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleEntrada.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
            gvDetalleEntrada.BestFitColumns()

            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "{0:n2}")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalleEncargado(ByVal Documento As String)
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("SELECT d.Linea, 
                                                        d.CuentaContable, 
                                                        d.NombreCuenta, 
                                                        Coalesce(d.IdCentroCosto,0) AS IdCentroCosto,
                                                        d.Documento, 
                                                        d.DebeC$, 
                                                        d.HaberC$, 
                                                        d.DebeU$, 
                                                        d.HaberU$,
                                                        bc.IdEncargado,
                                                        bc.Encargado,
                                                        d.Factura,
                                                        d.[Sub Total],
                                                        d.[Fecha Emision],  
                                                        Coalesce(d.IdRetencion,0) As IdRetencion,
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion]
                                            FROM bcDocumentosDetalle  as d
                                            INNER JOIN bcDocumentos as bc ON 
                                                bc.id_empresa =  d.id_empresa AND 
                                                bc.IdDocumento =  d.IdDocumento
                                            WHERE   d.id_empresa = {0} 
                                            AND d.IdDocumento = '{1}' ", IdEmpresa, tID.Text), "DocumentosDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCCC
            gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
            gvDetalleEntrada.Columns("IdRetencion").ColumnEdit = riglueRetenciones
            gvDetalleEntrada.Columns("Numero Retencion").OptionsColumn.AllowEdit = True
            gvDetalleEntrada.Columns("Numero Retencion").Width = 150

            gvDetalleEntrada.Columns("Factura").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Sub Total").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Fecha Emision").OptionsColumn.AllowEdit = False

            ritDebeC.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeC.Mask.EditMask = "n2"
            ritDebeU.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeU.Mask.EditMask = "n2"
            ritHaberC.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberC.Mask.EditMask = "n2"
            ritHaberU.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberU.Mask.EditMask = "n2"

            gvDetalleEntrada.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleEntrada.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleEntrada.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleEntrada.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
            gvDetalleEntrada.BestFitColumns()

            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "{0:n2}")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Finalizar"
    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Dim ds As New DataSet
        If tID.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Sum(DebeC$) IS NULL 
                                                        THEN 0 
                                                        ELSE Sum(DebeC$) 
                                                        END,
                                                        CASE WHEN Sum(HaberC$) IS NULL THEN 
                                                        0 ELSE Sum(HaberC$) 
                                                        END 
                                            FROM    bcDocumentosDetalle 
                                            WHERE IdDocumento = '{0}' 
                                                        AND id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                              Format(Month(deFecha.EditValue), "00"),
                                                                                              Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                If MsgBox("El Documento esta cuadrado, a continuación se va a contabilizar, ¿Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                    objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK 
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
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    If ceCajaChica.Checked = True Then
                        ActualizarAPEncargado()
                    ElseIf ceCajaChica.Checked = False Then
                        ActualizarAP()
                    End If
                End If
            Else
                MsgBox("No se puede guardar la Transacción porque el detalle esta descuadrado. Por favor verificar.", MsgBoxStyle.Critical, "Mensaje")
                Exit Sub
            End If
        End If
    End Sub
#End Region

#Region "gvDetalleEntrada_CellValueChanged"
    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        If e.Column.FieldName.ToString = "CuentaContable" Then
            Dim ds As New DataSet
            Dim dt As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT Descripcion,
                                                        ER 
                                                FROM   cCatalogoContable 
                                                WHERE Cuenta = '{0}' 
                                                AND id_empresa = {1}",
            gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable"), IdEmpresa), "Consulta")
            gvDetalleEntrada.SetFocusedRowCellValue("NombreCuenta", ds.Tables(0).Rows(0).Item(0))
            bER = ds.Tables(0).Rows(0).Item(1)
        End If

        If e.Column.FieldName.ToString = "DebeC$" Then
            ColumnaModificad = "DebeC$"
        End If
        If e.Column.FieldName.ToString = "HaberC$" Then
            ColumnaModificad = "HaberC$"
        End If
        If e.Column.FieldName.ToString = "DebeU$" Then
            ColumnaModificad = "DebeU$"
        End If
        If e.Column.FieldName.ToString = "HaberU$" Then
            ColumnaModificad = "HaberU$"
        End If
    End Sub
#End Region

#Region "gvDetalleEntrada_InitNewRow"
    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Anticipo x Transf: " & tID.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("RUC"), teRUC.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Razon Social"), teRazonSocial.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Factura"), teNoFactura.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total"), Val(teST.EditValue))
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Emision"), Format(deFechaEmision.EditValue, "yyyy/MM/dd"))
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdRetencion"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Numero Retencion"), "")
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
                        objeD.IdEmpresa = IdEmpresa
                        objeD.IdBanco = nIdBanco
                        objeD.IdCuenta = nIdCuenta
                        objeD.NoCuenta = sNoCuenta
                        objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                        objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                           Format(Month(deFecha.EditValue), "00"),
                                                                                           Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                        If ceCajaChica.Checked = True Then
                            objeD.IdTipoMovimiento = 18
                        ElseIf ceCajaChica.Checked = False Then
                            objeD.IdTipoMovimiento = 10
                        End If

                        objeD.Banco = sBanco
                        objeD.NoDocumento = tNoDocumento.Text
                        objeD.IdFactura = 0
                        objeD.Transaccion = False
                        objeD.Beneficiario = glueProveedor.GetSelectedDataRow("Beneficiario")
                        objeD.IdProveedor = glueProveedor.EditValue
                        objeD.IdEncargado = glueEncargado.EditValue
                        objeD.Encargado = glueEncargado.GetSelectedDataRow("Encargado")
                        objeD.CajaChica = ceCajaChica.Checked
                        objeD.Concepto = tDescripcion.Text
                        objeD.MontoC = Val(tMC.Text)
                        objeD.MontoU = Val(tMontoD.Text)
                        objeD.TC = Val(tTC.EditValue)
                        objeD.TCP = Val(teTCP.EditValue)
                        objeD.MontoLetras = ""
                        objeD.Contabilizado = 0
                        objeD.AsientoContable = ""
                        objeD.Conciliado = False
                        objeD.FechaConciliacion = ""
                        objeD.Anulado = False
                        objeD.Comentario = ""
                        objeD.Uc = Usuario
                        objeD.Um = Usuario

                        objeDD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                        objeDD.Documento = gvDetalleEntrada.GetFocusedRowCellValue("Documento")

                        objeDD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                        objeDD.RazonSocial = IIf(teRazonSocial.EditValue = "", "", teRazonSocial.EditValue)
                        objeDD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                        objeDD.SubTotal = Val(teST.EditValue)
                        objeDD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objeDD.CuentaC = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                        objeDD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")
                        objeDD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")

                        If gvDetalleEntrada.GetFocusedRowCellValue("Linea") > 0 Then
                            Select Case ColumnaModificad
                                Case "DebeC$"
                                    objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Math.Round(Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(teTCP.EditValue), 2)
                                    objeDD.HaberU = 0
                                Case "HaberC$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$"))
                                    objeDD.DebeU = 0
                                    objeDD.HaberU = Math.Round(Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(teTCP.EditValue), 2)
                                Case "DebeU$"
                                    objeDD.DebeC = Math.Round(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$") * Val(teTCP.EditValue), 2)
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$"))
                                    objeDD.HaberU = 0
                                Case "HaberU$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Math.Round(Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(teTCP.EditValue), 2)
                                    objeDD.DebeU = 0
                                    objeDD.HaberU = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$"))
                                Case Else
                                    objeDD.DebeC = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$"))
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$"))
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$"))
                                    objeDD.HaberU = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$"))
                            End Select
                        Else
                            objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                            objeDD.HaberC = gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")
                            objeDD.DebeU = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")
                            objeDD.HaberU = gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")
                        End If

                        objeDD.Um = Usuario
                        objeD.Moneda = IIf(ceME.Checked = False, "Cordobas", "Dolares")
                        If ceCajaChica.Checked = True Then
                            objeD.CajaChica = 1
                        ElseIf ceCajaChica.Checked = False Then
                            objeD.CajaChica = 0
                        End If

                        objnD.acDocumentosAnticiposProveedores(objeD, objeDD)
                        tID.Text = objeD.IdDocumento
                        CargarDetalle(tID.Text)
                        CargarAuxiliares()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                    CargarDetalle(tID.Text)
                End Try
            Else
                CargarDetalle(tID.Text)
                CargarAuxiliares()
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
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Sum(DebeC$) IS NULL THEN 
                                                                                0 
                                                                                ELSE Sum(DebeC$) 
                                                                                END, 
                                                                                CASE WHEN Sum(HaberC$) IS NULL THEN 
                                                                                0 
                                                                                ELSE Sum(HaberC$) 
                                                                                END 
                                                                   FROM     bcDocumentosDetalle 
                                                                   WHERE   IdDocumento = '{0}' 
                                                                                AND id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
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

#Region " gvDetalleEntrada_ValidateRow"
    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim cDebeC As GridColumn = Vista.Columns("DebeC$")
        Dim cHaberC As GridColumn = Vista.Columns("HaberC$")
        Dim cDebeU As GridColumn = Vista.Columns("DebeU$")
        Dim cHaberU As GridColumn = Vista.Columns("HaberU$")
        Dim cCuenta As GridColumn = Vista.Columns("CuentaContable")
        Dim Documento As GridColumn = Vista.Columns("Documento")
        Dim cLinea As GridColumn = Vista.Columns("Linea")
        Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")
        Dim cIdRet As GridColumn = Vista.Columns("IdRetencion")
        Dim cNumeroRet As GridColumn = Vista.Columns("Numero Retencion")

        Dim vDebeC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeC), Double)
        Dim vHaberC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberC), Double)
        Dim vDebeU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDebeU), Double)
        Dim vHaberU As Double = CType(Vista.GetRowCellValue(e.RowHandle, cHaberU), Double)
        Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)
        Dim vIdRet As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdRet), Integer)
        Dim vNumeroRet As String = CType(Vista.GetRowCellValue(e.RowHandle, cNumeroRet), String)

        Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.Text))
        Dim dt As New DataSet

        If Tasa = 0 Then
            e.Valid = False
            Exit Sub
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

        If Vista.GetRowCellValue(e.RowHandle, cLinea) = 0 Then
            Select Case ColumnaModificad
                Case "DebeC$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(teTCP.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberC$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(teTCP.EditValue)), 2))
                Case "DebeU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")) * Val(teTCP.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(teTCP.EditValue)), 2))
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
        ElseIf IdRet And vIdRet <> 0 And vNumeroRet = "" Then
            e.Valid = False
            Vista.SetColumnError(cNumeroRet, "Debe especificar el número de retención para continuar")
        End If
    End Sub
#End Region

#Region "Validar"
    Private Function Validar() As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Cuenta IS NULL THEN 
                                                                            '' 
                                                                            ELSE Cuenta 
                                                                            END 
                                                                FROM mseConfiguracion 
                                                                WHERE id_empresa = {0} 
                                                                           AND Id = 12", IdEmpresa), "CuentadeAnticipo")
        Validar = True
        Try
            If glueCuentasBancos.EditValue.ToString = "-1" Then
                MsgBox("Debe seleccionar la Cuenta de Banco para poder continuar", vbRetry, "Advertencia")
                Validar = False
                glueCuentasBancos.Focus()
            ElseIf tDescripcion.Text = "" Or tDescripcion.Text = vbNullString Then
                MsgBox("El Concepto del ingreso no debe ser vacío, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tDescripcion.Focus()
            ElseIf Val(tTC.Text) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTC.Focus()
            ElseIf Val(tMC.Text) <= 0 And Val(tMontoD.Text) <= 0 Then
                MsgBox("El valor del monto en Córdobas y su equivalente en dólares debe ser mayor que 0, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tMC.Focus()
            ElseIf ds.Tables(0).Rows(0).Item(0) = vbNullString Or ds.Tables(0).Rows(0).Item(0) = "" Then
                MsgBox("Para poder continuar debe de Configurar la Cuenta Contable para Anticipos a Proveedores en la Opcion Configuración del Módulo de Contabilidad", vbOKOnly, "Advertencia")
                Validar = False
                tDescripcion.Focus()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function
#End Region

#Region "gcRegistros_DoubleClick"
    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Or
            gvRegistros.GetFocusedRowCellValue("Conciliado") = True Then
            MsgBox("Este documento no puede ser modificado porque puede estar Contabilizado, Conciliado o Anulado", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.Focus()
        Crear = False
        tEmpresa.Text = IdEmpresa
        teRazonSocial.Text = RazonSocial
        teRUC.Text = RUC
        tID.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
        glueCuentasBancos.EditValue = gvRegistros.GetFocusedRowCellValue("NoCuenta")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        glueTM.EditValue = gvRegistros.GetFocusedRowCellValue("IdTipoDocumento")

        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
        tTC.Text = gvRegistros.GetFocusedRowCellValue("TC")
        teTCP.Text = gvRegistros.GetFocusedRowCellValue("TCParalelo")
        ceME.Checked = IIf(gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas", False, True)
        If ceME.Checked Then
            tMontoD.Enabled = True
            tMC.Enabled = False
        Else
            tMontoD.Enabled = False
            tMC.Enabled = True
        End If
        tMC.Text = gvRegistros.GetFocusedRowCellValue("Numero Referencia")
        tMC.Text = gvRegistros.GetFocusedRowCellValue("MontoC$")
        tMontoD.Text = gvRegistros.GetFocusedRowCellValue("MontoU$")
        tNoDocumento.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
        teNoFactura.Text = gvRegistros.GetFocusedRowCellValue("Factura")
        deFechaEmision.Text = gvRegistros.GetFocusedRowCellValue("Fecha Emision")
        teST.Text = gvRegistros.GetFocusedRowCellValue("Sub Total")
        ceCajaChica.Checked = IIf(gvRegistros.GetFocusedRowCellValue("Caja Chica") = 1, True, False)
        If ceCajaChica.Checked Then
            glueEncargado.EditValue = gvRegistros.GetFocusedRowCellValue("IdEncargado")
            glueProveedor.EditValue = -1
            CargarDetalleEncargado(tID.Text)
        ElseIf ceCajaChica.Checked = False Then
            glueProveedor.EditValue = gvRegistros.GetFocusedRowCellValue("IdProveedor")
            glueEncargado.EditValue = -1
            CargarDetalle(tID.Text)
        End If
        ' CargarDetalle(tID.Text)
    End Sub
#End Region

#Region "EliminarDAC"
    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
        If gvDetalleEntrada.GetFocusedRowCellValue("Contabilizado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Anulado") = False _
            Or gvDetalleEntrada.GetFocusedRowCellValue("Conciliado") = False Then
            Try
                If MsgBox("¿Esta seguro que desea eliminar este detalle?", vbYesNo, "Por favor elija una opción") = vbYes Then
                    objnFG.EjecutarComando(String.Format("DELETE FROM bcDocumentosDetalle 
                                                        WHERE  id_empresa = {0} 
                                                                    AND IdBanco = {1} 
                                                                    AND IdCuenta = {2} 
                                                                    AND IdDocumento = '{3}' 
                                                                    AND Linea = {4}",
                                                        IdEmpresa,
                                                        glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                        glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                        tID.Text,
                                                        gvDetalleEntrada.GetFocusedRowCellValue("Linea")))
                    CargarDetalle(tID.Text)
                Else
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else
            MsgBox("No es posible eliminar este detalle pues el Documento ya fue Contabilizado, Anulado o Conciliado", vbOKOnly, "Advertencia")
        End If
    End Sub
#End Region

#Region "BuscarTC"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN ValorOficial IS NULL THEN 
                                                            0 
                                                            ELSE 
                                                            ValorOficial 
                                                            END 
                                                FROM cTasaCambio 
                                                WHERE Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If IsDBNull(ds.Tables(0).Rows.Count) Then
            Return 0
        ElseIf ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

#Region "Aplicar"
    Private Sub sbAplicar_Click(sender As Object, e As EventArgs) Handles sbAplicar.Click
        Dim ds As New DataSet

        deFechaEmision.EditValue = deFecha.EditValue

        If tTC.EditValue = 0 Then
            MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
        Else
            Try
                If Validar() = True Then
                    Dim dt As New DataSet

                    dt = objnFG.Consultas(String.Format("  IF EXISTS (  SELECT IdDocumento 
                                                                        FROM   bcDocumentos 
                                                                        WHERE id_empresa = {0} 
                                                                                    AND IdBanco = {1} 
                                                                                    AND IdCuenta = {2} 
                                                                                    AND IdDocumento = '{3}') 
                                                            BEGIN 
                                                                SELECT COALESCE(Linea,0) 
                                                                FROM    bcDocumentosDetalle 
                                                                WHERE  id_empresa = {0} 
                                                                AND IdBanco = {1} 
                                                                AND IdCuenta = {2} 
                                                                AND IdDocumento = '{3}' 
                                                                AND CuentaContable = '{4}';  
                                                            END
                                                            ELSE
                                                            BEGIN
                                                                SELECT 0
                                                            END;",
                                                         IdEmpresa,
                                                         glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                         glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                         tID.Text,
                                                         glueCuentasBancos.GetSelectedDataRow("CuentaContable")), "VD")
                    ds = objnFG.Consultas(String.Format("SELECT COALESCE(Q1.Cuenta,''),
                                                                Q2.Descripcion 
                                                        FROM mseConfiguracion AS Q1
                                                        INNER JOIN cCatalogoContable AS Q2 
                                                            ON Q1.id_empresa = Q2.id_empresa 
                                                            AND Q1.Cuenta = Q2.Cuenta
                                                        WHERE Q1.id_empresa = {0} 
                                                        AND Q1.Id = 12;", IdEmpresa), "CuentadeAnticipo")

                    objeD.IdEmpresa = IdEmpresa
                    objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                    objeD.IdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                    objeD.IdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                    objeD.NoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                    objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                       Format(Month(deFecha.EditValue), "00"),
                                                                                       Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                    If ceCajaChica.Checked = True Then
                        objeD.IdTipoMovimiento = 18
                        objeD.Beneficiario = glueEncargado.GetSelectedDataRow("Encargado")
                        objeD.Banco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
                        objeD.NoDocumento = tNoDocumento.Text
                        objeD.IdFactura = 0
                        objeD.Transaccion = False
                        objeD.IdProveedor = IIf(glueProveedor.EditValue = -1, 0, glueProveedor.EditValue)
                        objeD.IdEncargado = IIf(glueEncargado.EditValue = -1, 0, glueEncargado.EditValue)
                        objeD.Encargado = glueEncargado.GetSelectedDataRow("Encargado")
                        objeD.CajaChica = ceCajaChica.Checked
                        objeD.Concepto = tDescripcion.Text
                        objeD.MontoC = Val(tMC.EditValue)
                        objeD.MontoU = Val(tMontoD.EditValue)
                        objeD.TC = Val(tTC.EditValue)
                        objeD.TCP = Val(teTCP.EditValue)
                        objeD.MontoLetras = ""
                        objeD.Contabilizado = False
                        objeD.AsientoContable = ""
                        objeD.Conciliado = False
                        objeD.FechaConciliacion = ""
                        objeD.Anulado = False
                        objeD.Comentario = ""
                        objeD.Uc = Usuario
                        objeD.Um = Usuario
                        objeDD.Linea = dt.Tables(0).Rows(0).Item(0)
                        objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = 0
                        objeDD.DebeU = 0
                        objeDD.HaberC = Val(tMC.EditValue)
                        objeDD.HaberU = Val(tMontoD.EditValue)
                        objeDD.Documento = tID.Text

                        objeDD.Documento = tID.Text
                        objeDD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                        objeDD.RazonSocial = IIf(teRazonSocial.EditValue = "", "", teRazonSocial.EditValue)
                        objeDD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                        objeDD.SubTotal = Val(teST.EditValue)
                        objeDD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")
                        objeD.CajaChica = 1
                        objnD.acDocumentosAnticiposProveedores(objeD, objeDD)
                        dt = objnFG.Consultas(String.Format("IF EXISTS( SELECT IdDocumento 
                                                                        From    bcDocumentos 
                                                                        WHERE  id_empresa = {0} 
                                                                        AND  IdBanco = {1} 
                                                                        AND IdCuenta = {2} 
                                                                        AND IdDocumento = '{3}') 
                                                            BEGIN 
                                                                SELECT COALESCE(Linea,0) 
                                                                FROM bcDocumentosDetalle 
                                                                WHERE id_empresa = {0} 
                                                                AND IdBanco = {1} 
                                                                AND IdCuenta = {2} 
                                                                AND IdDocumento = '{3}' 
                                                                AND CuentaContable = '{4}';  
                                                            END
                                                            ELSE
                                                            BEGIN
                                                                SELECT 0
                                                            END;",
                                                       IdEmpresa,
                                                       glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                       glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                       tID.Text,
                                                       ds.Tables(0).Rows(0).Item(0)), "VD")
                        objeDD.Linea = dt.Tables(0).Rows(0).Item(0)
                        objeDD.CuentaC = glueEncargado.GetSelectedDataRow("CtaContablePasivo") 'dsp.Tables(0).Rows(0).Item(0)
                        objeDD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Pasivo")  'cambio realizado
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = Val(tMC.EditValue)
                        objeDD.DebeU = Val(tMontoD.EditValue)
                        objeDD.HaberC = 0
                        objeDD.HaberU = 0
                        objeDD.Documento = tID.Text

                        objeDD.RUC = ""
                        objeDD.RazonSocial = ""
                        objeDD.Factura = ""
                        objeDD.SubTotal = Val(tMC.EditValue)
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")
                        objnD.acDocumentosAnticiposProveedores(objeD, objeDD)
                        tID.Text = objeD.IdDocumento
                        CargarDetalleEncargado(tID.Text)
                        CargarAuxiliares()
                        gcDetalle.Enabled = True
                    ElseIf ceCajaChica.Checked = False Then
                        objeD.IdTipoMovimiento = 10
                        objeD.Beneficiario = glueProveedor.GetSelectedDataRow("Beneficiario")
                        objeD.Banco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
                        objeD.NoDocumento = tNoDocumento.Text
                        objeD.IdFactura = 0
                        objeD.Transaccion = False
                        objeD.IdProveedor = IIf(glueProveedor.EditValue = -1, 0, glueProveedor.EditValue)
                        objeD.IdEncargado = 0
                        objeD.Encargado = ""
                        objeD.CajaChica = ceCajaChica.Checked

                        objeD.Concepto = tDescripcion.Text
                        objeD.MontoC = Val(tMC.EditValue)
                        objeD.MontoU = Val(tMontoD.EditValue)
                        objeD.TC = Val(tTC.EditValue)
                        objeD.TCP = Val(teTCP.EditValue)
                        objeD.MontoLetras = ""
                        objeD.Contabilizado = False
                        objeD.AsientoContable = ""
                        objeD.Conciliado = False
                        objeD.FechaConciliacion = ""
                        objeD.Anulado = False
                        objeD.Comentario = ""
                        objeD.Uc = Usuario
                        objeD.Um = Usuario
                        objeDD.Linea = dt.Tables(0).Rows(0).Item(0)
                        objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = 0
                        objeDD.DebeU = 0
                        objeDD.HaberC = Val(tMC.EditValue)
                        objeDD.HaberU = Val(tMontoD.EditValue)
                        objeDD.Documento = tID.Text

                        objeDD.Documento = tID.Text
                        objeDD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                        objeDD.RazonSocial = IIf(teRazonSocial.EditValue = "", "", teRazonSocial.EditValue)
                        objeDD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                        objeDD.SubTotal = Val(teST.EditValue)
                        objeDD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")
                        objeD.CajaChica = 0
                        objnD.acDocumentosAnticiposProveedores(objeD, objeDD)
                        dt = objnFG.Consultas(String.Format("IF EXISTS( SELECT IdDocumento 
                                                                        FROM    bcDocumentos 
                                                                        WHERE  id_empresa = {0} 
                                                                                    AND  IdBanco = {1} 
                                                                                    AND IdCuenta = {2} 
                                                                                    AND IdDocumento = '{3}') 
                                                            BEGIN 
                                                                SELECT COALESCE(Linea,0) 
                                                                FROM    bcDocumentosDetalle 
                                                                WHERE  id_empresa = {0} 
                                                                AND IdBanco = {1} 
                                                                AND IdCuenta = {2} 
                                                                AND IdDocumento = '{3}' 
                                                                AND CuentaContable = '{4}';  
                                                            END
                                                            ELSE
                                                            BEGIN
                                                                SELECT 0
                                                            END;",
                                                         IdEmpresa,
                                                         glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                         glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                         tID.Text,
                                                         ds.Tables(0).Rows(0).Item(0)), "VD")
                        objeDD.Linea = dt.Tables(0).Rows(0).Item(0)
                        objeDD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                        objeDD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = Val(tMC.EditValue)
                        objeDD.DebeU = Val(tMontoD.EditValue)
                        objeDD.HaberC = 0
                        objeDD.HaberU = 0
                        objeDD.Documento = tID.Text
                        objeDD.RUC = glueProveedor.GetSelectedDataRow("RUC")
                        objeDD.RazonSocial = glueProveedor.GetSelectedDataRow("Razon Social")
                        objeDD.Factura = ""
                        objeDD.SubTotal = Val(tMC.EditValue)
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")
                        objnD.acDocumentosAnticiposProveedores(objeD, objeDD)
                        tID.Text = objeD.IdDocumento
                        CargarDetalle(tID.Text)
                        CargarAuxiliares()
                        gcDetalle.Enabled = True
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
                If ceCajaChica.Checked = True Then
                    CargarDetalleEncargado(tID.Text)
                ElseIf ceCajaChica.Checked = False Then
                    CargarDetalle(tID.Text)
                End If
            End Try
        End If
    End Sub
#End Region

#Region "Regresar"
    Private Sub sbRegresar_Click(sender As Object, e As EventArgs) Handles sbRegresar.Click
        Dim Msj As String = vbNullString
        If ComprobanteCuadrado(Msj) Then
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            If ceCajaChica.Checked = True Then
                ActualizarAPEncargado()
            ElseIf ceCajaChica.Checked = False Then
                ActualizarAP()
            End If

        Else
            If MsgBox(Msj & "¿Desea finalizar la transacción en otro momento?", vbYesNo, "Advertencia") = vbYes Then
                Habilitar(True)
                Limpiar()
                xtcPestañas.SelectedTabPageIndex = 0
                CargarAP()
                If ceCajaChica.Checked = True Then
                    ActualizarAPEncargado()
                ElseIf ceCajaChica.Checked = False Then
                    ActualizarAP()
                End If
            End If
        End If
    End Sub
#End Region

#Region "glueCuentasBancos_EditValueChanged"
    Private Sub glueCuentasBancos_EditValueChanged(sender As Object, e As EventArgs) Handles glueCuentasBancos.EditValueChanged
        Try
            If glueCuentasBancos.EditValue <> "-1" Then
                nIdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                nIdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                sNoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                sBanco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")

                gvDetalleEntrada.Columns.Clear()
                gcDetalleEntrada.DataSource = Nothing

                If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Borrar"

    Private Sub sbBorrar_Click(sender As Object, e As EventArgs) Handles sbBorrar.Click
        Try
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Conciliado") Then
                MsgBox("No se puede Borrar el registro porque esta conciliado, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                    objnFG.EjecutarComando(String.Format("DELETE FROM    bcDocumentosDetalle 
                                                        WHERE id_empresa = {0} 
                                                            AND IdBanco = {1} 
                                                            AND IdCuenta = {2} 
                                                            AND IdDocumento = '{3}';
                                                        DELETE FROM   bcDocumentos 
                                                        WHERE id_empresa = {0} 
                                                            AND IdBanco = {1} 
                                                            AND IdCuenta = {2} 
                                                            AND IdDocumento = '{3}';",
                                                        IdEmpresa,
                                                        gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                        gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                                                        gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                    If chkcajachica.Checked = True Then
                        ActualizarAPEncargado()
                    ElseIf ceCajaChica.Checked = False Then
                        ActualizarAP()
                    End If
                Else
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Imprimir"
    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirBancosEgresos({0},'{1}','{2}','{3}');",
                                        IdEmpresa, Fi, Ff, gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Egresos")
            Dim dl As New DataSet
            Dim Informe As New xrbcDocumentosIngresos

            dl = objnFG.Consultas(String.Format("SELECT Logo FROM mseEmpresas WHERE id_empresa = {0}", IdEmpresa), "Logo")

            If ds.Tables(0).Rows.Count > 0 Then

                Informe.DataSource = Nothing
                Informe.DataSource = ds

                If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                    Informe.xpLogo.Image = Nothing
                Else
                    Dim Img() As Byte = Nothing
                    Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                    Try
                        Dim ms As New MemoryStream(Img)
                        Informe.xpLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xpLogo.Image = Image.FromStream(ms)
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                End If

                If Informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.xlRS.Text = RazonSocial
                    'Informe.xlPeriodo.Text = String.Format("Período del: " & Fi.ToString & " Al: " & Ff.ToString)
                    Informe.xlTitulo.Text = "REPORTE DE DOCUMENTOS POR EGRESOS BANCARIOS"
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    Reporte.ShowDialog()
                Else
                    MsgBox("No hay Plantilla para Imprimir Cheques, por favor verifique", vbOKOnly, "Información")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "ValidarMontoTransaccion"
    Private Function ValidarMontoTransaccion() As Boolean
        Dim ds As New DataSet

        deFechaEmision.EditValue = deFecha.EditValue

        If tTC.EditValue = 0 Then
            MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
        Else
            Try
                Dim dt As New DataSet

                dt = objnFG.Consultas(String.Format("IF EXISTS( SELECT  IdDocumento 
                                                                FROM    bcDocumentos 
                                                                WHERE  id_empresa = {0} 
                                                                AND IdBanco = {1} 
                                                                AND IdCuenta = {2} 
                                                                AND IdDocumento = '{3}') 
                                                    BEGIN 
                                                        SELECT COALESCE(Linea,0) 
                                                        FROM   bcDocumentosDetalle 
                                                        WHERE id_empresa = {0} 
                                                        AND IdBanco = {1} 
                                                        AND IdCuenta = {2} 
                                                        AND IdDocumento = '{3}' 
                                                        AND CuentaContable = '{4}';  
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        SELECT 0
                                                        END;",
                                                    IdEmpresa,
                                                    glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                    glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                    tID.Text,
                                                    glueCuentasBancos.GetSelectedDataRow("CuentaContable")), "VD")

                If dt.Tables(0).Rows(0).Item(0) <> 0 Then
                    If Validar() = True Then
                        ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Q1.Cuenta Is Null 
                                                                        THEN '' 
                                                                        ELSE Q1.Cuenta 
                                                                    END,
                                                                    Q2.Descripcion 
                                                            FROM mseConfiguracion AS Q1
                                                            INNER JOIN cCatalogoContable As Q2 
                                                                ON Q1.id_empresa = Q2.id_empresa 
                                                                AND Q1.Cuenta = Q2.Cuenta
                                                            WHERE Q1.id_empresa = {0} 
                                                            AND Q1.Id = 12", IdEmpresa), "CuentadeAnticipo")

                        objeD.IdEmpresa = IdEmpresa
                        objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                        objeD.IdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                        objeD.IdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                        objeD.NoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                        objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                           Format(Month(deFecha.EditValue), "00"),
                                                                                           Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeD.IdTipoMovimiento = glueTM.EditValue

                        objeD.Banco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
                        objeD.NoDocumento = tNoDocumento.Text
                        objeD.IdFactura = 0
                        objeD.Transaccion = False
                        objeD.Beneficiario = glueProveedor.GetSelectedDataRow("Beneficiario")
                        objeD.IdProveedor = glueProveedor.EditValue
                        objeD.Concepto = tDescripcion.Text
                        objeD.MontoC = Val(tMC.EditValue)
                        objeD.MontoU = Val(tMontoD.EditValue)
                        objeD.TC = Val(tTC.EditValue)
                        objeD.TCP = Val(teTCP.EditValue)
                        objeD.MontoLetras = ""
                        objeD.Contabilizado = False
                        objeD.AsientoContable = ""
                        objeD.Conciliado = False
                        objeD.FechaConciliacion = ""
                        objeD.Anulado = False
                        objeD.Comentario = ""
                        objeD.Uc = Usuario
                        objeD.Um = Usuario

                        objeDD.Linea = dt.Tables(0).Rows(0).Item(0)
                        objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = 0
                        objeDD.DebeU = 0
                        objeDD.HaberC = Val(tMC.EditValue)
                        objeDD.HaberU = Val(tMontoD.EditValue)
                        objeDD.Documento = tID.Text

                        objeDD.Documento = tID.Text

                        objeDD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                        objeDD.RazonSocial = IIf(teRazonSocial.EditValue = "", "", teRazonSocial.EditValue)
                        objeDD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                        objeDD.SubTotal = Val(teST.EditValue)
                        objeDD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")
                        objnD.acDocumentosAnticiposProveedores(objeD, objeDD)


                        dt = objnFG.Consultas(String.Format("IF EXISTS (SELECT IdDocumento 
                                                                        FROM bcDocumentos 
                                                                        WHERE id_empresa = {0} 
                                                                        AND IdBanco = {1} 
                                                                        AND IdCuenta = {2} 
                                                                        AND IdDocumento = '{3}') 
                                                            BEGIN 
                                                                SELECT COALESCE(Linea,0) 
                                                                FROM bcDocumentosDetalle 
                                                                WHERE id_empresa = {0} 
                                                                AND IdBanco = {1} 
                                                                AND IdCuenta = {2} 
                                                                AND IdDocumento = '{3}' 
                                                                AND CuentaContable = '{4}';  
                                                            END
                                                            ELSE
                                                            BEGIN
                                                                SELECT 0
                                                            END;",
                                                         IdEmpresa,
                                                         glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                         glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                         tID.Text,
                                                         ds.Tables(0).Rows(0).Item(0)), "VD")

                        objeDD.Linea = dt.Tables(0).Rows(0).Item(0)
                        objeDD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                        objeDD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = Val(tMC.EditValue)
                        objeDD.DebeU = Val(tMontoD.EditValue)
                        objeDD.HaberC = 0
                        objeDD.HaberU = 0
                        objeDD.Documento = tID.Text

                        objeDD.RUC = glueProveedor.GetSelectedDataRow("RUC")
                        objeDD.RazonSocial = glueProveedor.GetSelectedDataRow("Razon Social")
                        objeDD.Factura = ""
                        objeDD.SubTotal = Val(tMC.EditValue)
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                        objnD.acDocumentosAnticiposProveedores(objeD, objeDD)
                        tID.Text = objeD.IdDocumento
                        CargarDetalle(tID.Text)
                        CargarAuxiliares()
                        gcDetalle.Enabled = True
                    End If
                    ValidarMontoTransaccion = True
                End If
                ValidarMontoTransaccion = True
            Catch ex As Exception
                MsgBox(ex.Message)
                CargarDetalle(tID.Text)
                ValidarMontoTransaccion = False
            End Try
        End If
    End Function
#End Region

#Region "gvRegistros_MasterRowExpanded"
    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub
#End Region

#Region "ceME_CheckedChanged"
    Private Sub ceME_CheckedChanged(sender As Object, e As EventArgs) Handles ceME.CheckedChanged
        If ceME.Checked Then
            tMC.Enabled = False
            tMontoD.Enabled = True
        Else
            tMC.Enabled = True
            tMontoD.Enabled = False
        End If
    End Sub
#End Region

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub glueProveedor_Enter(sender As Object, e As EventArgs) Handles glueTM.Enter
        ' CargarAuxiliares()
    End Sub

    Private Sub sbTipoMov_Click(sender As Object, e As EventArgs) Handles sbTipoMov.Click
        CargarAuxiliares()
    End Sub

    Private Sub sbCuentasBancos_Click(sender As Object, e As EventArgs) Handles sbCuentasBancos.Click
        CargarAuxiliares()
    End Sub

    Private Sub deFechaFactura_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        teTCP.EditValue = BuscarTC()
    End Sub

    Private Sub tMC_EditValueChanged(sender As Object, e As EventArgs) Handles tMC.EditValueChanged
        If ceME.Checked = False Then
            tMontoD.Text = Math.Round(Val(tMC.EditValue) / Val(teTCP.EditValue), 2)
        End If
    End Sub

    Private Sub tMontoD_EditValueChanged(sender As Object, e As EventArgs) Handles tMontoD.EditValueChanged
        If ceME.Checked = True Then
            tMC.Text = Math.Round(Val(tMontoD.EditValue) * Val(teTCP.EditValue), 2)
        End If
    End Sub

    Private Sub sbProveedor_Click(sender As Object, e As EventArgs) Handles sbProveedor.Click
        CargarAuxiliares()
    End Sub

    Private Sub glueCuentasBancos_Popup(sender As Object, e As EventArgs) Handles glueCuentasBancos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTM_Popup(sender As Object, e As EventArgs) Handles glueTM.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    'Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
    '    Dim ctrl As GridLookUpEdit = sender
    '    ctrl.Properties.View.BestFitColumns()
    'End Sub
    Private Sub riglueCCC_Popup(sender As Object, e As EventArgs) Handles riglueCCC.Popup
        Dim ctrl As SearchLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub tMC_Validating(sender As Object, e As CancelEventArgs) Handles tMC.Validating
        If ValidarMontoTransaccion() = False Then
            e.Cancel = True
        Else
            e.Cancel = False
        End If
    End Sub

    Private Sub tMontoD_Validating(sender As Object, e As CancelEventArgs) Handles tMontoD.Validating
        If ValidarMontoTransaccion() = False Then
            e.Cancel = True
        Else
            e.Cancel = False
        End If
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedor.EditValueChanged
        Try
            If glueProveedor.EditValue <> -1 Then
                IdProveedor = glueProveedor.EditValue
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueEncargado_EditValueChanged(sender As Object, e As EventArgs) Handles glueEncargado.EditValueChanged
        Try
            If glueEncargado.EditValue <> -1 Then
                IdEncargado = glueEncargado.EditValue
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbEncargado_Click(sender As Object, e As EventArgs)
        CargarAuxiliares()
    End Sub

    Private Sub sbVistaPrevia_Click(sender As Object, e As EventArgs) Handles sbVistaPrevia.Click

    End Sub

    Private Sub teRUC_EditValueChanging(sender As Object, e As ChangingEventArgs) Handles teRUC.EditValueChanging
        teRUC.Properties.MaxLength = 14
    End Sub

    Private Sub ceCajaChica_CheckedChanged(sender As Object, e As EventArgs) Handles ceCajaChica.CheckedChanged
        If ceCajaChica.Checked = True Then
            glueProveedor.Visible = False
            glueEncargado.Visible = True
            glueEncargado.Enabled = True
            lbltextocombos.Text = "Encargado"
            gcMaestro.Text = "Registro de Anticipo x Encargado"
        ElseIf ceCajaChica.Checked = False Then
            glueProveedor.Visible = True
            glueEncargado.Visible = False
            lbltextocombos.Text = "Proveedor"
            gcMaestro.Text = "Registro de Anticipo x Proveedor"
        End If
    End Sub

End Class