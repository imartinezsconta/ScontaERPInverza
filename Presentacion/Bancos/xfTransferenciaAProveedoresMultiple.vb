Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors
Imports System.IO
Imports DevExpress.XtraBars.Docking2010

Public Class xfTransferenciaAProveedoresMultiple
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeD As New eDocumentos
    Dim objeDD As New eDocumentosD
    Dim objnD As New nDocumentosBancos
    Dim Crear As Boolean = False
    Dim IdRet As Boolean = False

    Dim ColumnaModificad As String = String.Empty

    Dim nIdBanco As Integer
    Dim nIdCuenta As Integer
    Dim sNoCuenta As String
    Dim sBanco As String

    Dim bER As Boolean

    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub xfTransferenciaAProveedoresMultiple_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        Habilitar(True)
        If ceCajaChica.Checked = True Then
            ActualizarAPEncargado()
        ElseIf ceCajaChica.Checked = False Then
            ActualizarAP()
        End If
        CargarAuxiliares()

        With Me.glueCuentasBancos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueTM.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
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
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub glueProveedor_Enter(sender As Object, e As EventArgs) Handles glueTM.Enter
        CargarAuxiliares()
    End Sub

    Private Sub sbTipoMov_Click(sender As Object, e As EventArgs)
    End Sub

    Private Sub sbCuentasBancos_Click(sender As Object, e As EventArgs)
    End Sub

    Private Sub deFechaFactura_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
    End Sub

#Region "gvRegistros_MasterRowExpanded"
    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub
#End Region

#Region "Habilitar"
    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        'sbCrear.Enabled = Opc
        'sbImprimir.Enabled = Opc
        'sbSalir.Enabled = Opc
    End Sub
#End Region

#Region "ActualizarAp"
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
                                                        SELECT  Q1.IdDocumento,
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
                                                                Q1.Conciliado,
                                                                Q1.FechaConciliacion,
                                                                Q1.Anulado,
                                                                Q1.Moneda, 
                                                                Q1.IdTipoDocumento,
                                                                Q1.Banco, 
                                                                Q1.IdBanco,
                                                                Q1.IdCuenta,
                                                                Q2.[Nombre de Cuenta],
                                                                Q1.IdFactura, 
                                                                Coalesce(Q1.IdEncargado,0) As IdEncargado,
                                                                Coalesce(Q1.Encargado,'') As Encargado,
                                                                Coalesce(Q1.[Caja Chica],0) As [Caja Chica],
                                                                Q1.FechaAnulacion,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                        FROM bcDocumentos AS Q1 
                                                        INNER JOIN bcBancosDetalles AS Q2 
                                                            ON Q1.id_empresa = Q2.id_empresa 
                                                            AND Q1.IdBanco = Q2.IdBanco 
                                                            AND Q1.IdCuenta = Q2.IdCuenta 
                                                            AND Q1.NoCuenta = Q2.NoCuenta
                                                        WHERE Q1.Fecha >= '{0}' 
                                                            AND Q1.Fecha <= '{1}' 
                                                            AND Q1.id_empresa = {2} 
                                                            AND Q1.IdTipoDocumento IN (9,12,14) 
                                                            AND Q1.Transaccion = 0 
                                                        ORDER BY   Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("SELECT
                                                                IdBanco,
                                                                IdCuenta,
                                                                IdDocumento,
                                                                Linea,
                                                                CuentaContable,
                                                                NombreCuenta,
                                                                IdCentroCosto,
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
#End Region

#Region "ActualizarApEncargado"
    Private Sub ActualizarAPEncargado()
        'Dim Fi As String
        Dim dsm As New DataSet
        'Dim Ff As String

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
                                                        SELECT  Q1.IdBanco,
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
                                                                Q1.IdFactura, 
                                                                Coalesce(Q1.IdEncargado,0) As IdEncargado,
                                                                Coalesce(Q1.Encargado,'') As Encargado,
                                                                Coalesce(Q1.[Caja Chica],0) As [Caja Chica],
                                                                Q1.Beneficiario, 
                                                                Q1.Concepto, 
                                                                Q1.Moneda, 
                                                                Q1.MontoC$, 
                                                                Q1.MontoU$, 
                                                                Q1.TC,
                                                                Q1.Conciliado,
                                                                Q1.FechaConciliacion,
                                                                Q1.Anulado,
                                                                Q1.FechaAnulacion,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                        FROM bcDocumentos AS Q1 
                                                        INNER JOIN bcBancosDetalles AS Q2 ON 
                                                            Q1.id_empresa = Q2.id_empresa 
                                                            AND Q1.IdBanco = Q2.IdBanco 
                                                            AND Q1.IdCuenta = Q2.IdCuenta 
                                                            AND Q1.NoCuenta = Q2.NoCuenta
                                                        WHERE Q1.Fecha >= '{0}' 
                                                            AND Q1.Fecha <= '{1}' 
                                                            AND Q1.id_empresa = {2} 
                                                            AND Q1.IdTipoDocumento = 15
                                                            AND Q1.Transaccion = 0 
                                                        ORDER BY   Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("SELECT
                                                                IdBanco,
                                                                IdCuenta,
                                                                IdDocumento,
                                                                Linea,
                                                                CuentaContable,
                                                                NombreCuenta,
                                                                IdCentroCosto,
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

#Region "Cargar Auxiliares"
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
                                                    ON   Q1.id_empresa = Q2.id_empresa 
                                                    AND Q1.IdBanco = Q2.IdBanco 
                                                INNER JOIN cCatalogoContable AS Q3 
                                                    ON   Q1.CuentaContable = Q3.Cuenta 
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
                                                FROM bcTipoDocumento
                                                WHERE id_empresa = {0} 
                                                AND IdTipoDocumento in (9,15) 
                                                AND Ingreso = 0", IdEmpresa), "TipoDocumentos")
            gluevTM.Columns.Clear()
            glueTM.Properties.DataSource = ds.Tables(0)
            glueTM.Properties.ValueMember = "IdTipoDocumento"
            glueTM.Properties.DisplayMember = "Descripcion"
            gluevTM.OptionsView.ColumnAutoWidth = False
            gluevTM.BestFitColumns()
            glueTM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region
#Region "Crear"
    Private Sub sbCrear_Click(sender As Object, e As EventArgs)

    End Sub
#End Region

#Region "Limpiar"
    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            glueCuentasBancos.EditValue = "-1"
            deFecha.EditValue = Now
            glueTM.EditValue = -1
            tNoDocumento.Text = String.Empty
            tDescripcion.Text = String.Empty
            tTC.Text = "0.00"
            tMC.Text = "0.00"
            tMontoD.Text = "0.00"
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
                                                        IdCentroCosto,
                                                        Documento,
                                                        RUC,
                                                        [Razon Social],
                                                        Factura,
                                                        [Sub Total],
                                                        [Fecha Emision],
                                                        Coalesce(IdRetencion,0) As IdRetencion,
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion],
                                                        DebeC$,
                                                        HaberC$,
                                                        DebeU$,
                                                        HaberU$
                                                FROM bcDocumentosDetalle 
                                                WHERE id_empresa = {0} 
                                                AND IdDocumento = '{1}' ", IdEmpresa, Documento), "DocumentosDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCCC
            gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
            gvDetalleEntrada.Columns("IdRetencion").ColumnEdit = riglueRetenciones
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
#End Region

#Region "Cargar Detalle Encargado"
    Private Sub CargarDetalleEncargado(ByVal Documento As String)
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("SELECT Linea,
                                                        CuentaContable,
                                                        NombreCuenta,
                                                        IdCentroCosto,
                                                        Documento,
                                                        Factura,
                                                        [Sub Total],
                                                        [Fecha Emision],
                                                        Coalesce(IdRetencion,0) As IdRetencion,
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion],
                                                        DebeC$,
                                                        HaberC$,
                                                        DebeU$,
                                                        HaberU$
                                                FROM bcDocumentosDetalle 
                                                WHERE id_empresa = {0} 
                                                AND IdDocumento = '{1}' ", IdEmpresa, Documento), "DocumentosDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCCC
            gvDetalleEntrada.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
            gvDetalleEntrada.Columns("IdRetencion").ColumnEdit = riglueRetenciones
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
#End Region
#Region "Finalizar"
    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs)

    End Sub
#End Region
#Region "gvDetalleEntrada_CellValueChanged"
    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        If e.Column.FieldName.ToString = "CuentaContable" Then
            Dim ds As New DataSet
            Dim dt As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT Descripcion, 
                                                        ER 
                                                FROM    cCatalogoContable 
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
        If ceCajaChica.Checked = True Then
            Dim Vista2 As GridView = CType(sender, GridView)
            Dim sFecha2 As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                            Format(Month(deFecha.EditValue), "00"),
                                                                                            Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("Linea"), 0)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("IdCentroCosto"), 0)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("Documento"), "Transf Encargado: " & tID.EditValue)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("Encargado"), "")
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("Factura"), "")
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("Sub Total"), 0)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("Fecha Emision"), sFecha2)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("IdRetencion"), 0)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("Numero Retencion"), "")
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("DebeC$"), 0)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("HaberC$"), 0)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("DebeU$"), 0)
            Vista2.SetRowCellValue(e.RowHandle, Vista2.Columns("HaberU$"), 0)
            deFecha.Enabled = False

        ElseIf ceCajaChica.Checked = False Then
            Dim Vista As GridView = CType(sender, GridView)
            Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                            Format(Month(deFecha.EditValue), "00"),
                                                                                            Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Transf Proveedor: " & tID.EditValue)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("RUC"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Razon Social"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Factura"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Emision"), sFecha)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdRetencion"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Numero Retencion"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
            deFecha.Enabled = False
        End If
    End Sub
#End Region
#Region "gvDetalleEntrada_RowUpdated"
    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If ceCajaChica.Checked = True Then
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
                            objeD.IdTipoMovimiento = glueTM.EditValue
                            objeD.Banco = sBanco
                            objeD.NoDocumento = tNoDocumento.Text
                            objeD.IdFactura = 0
                            objeD.Transaccion = False
                            objeD.Beneficiario = "" 'glueProveedor.GetSelectedDataRow("Beneficiario")
                            objeD.IdProveedor = 0 'glueProveedor.EditValue
                            objeD.IdEncargado = IdEncargado
                            objeD.Encargado = EncargadoCajaChica
                            objeD.CajaChica = MovCajaChica
                            objeD.Concepto = tDescripcion.Text
                            objeD.MontoC = Val(tMC.EditValue)
                            objeD.MontoU = Val(tMontoD.EditValue)
                            objeD.TC = Val(tTC.Text)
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
                            objeDD.RUC = ""
                            objeDD.RazonSocial = ""
                            objeDD.Factura = gvDetalleEntrada.GetFocusedRowCellValue("Factura")
                            objeDD.SubTotal = gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")
                            objeDD.FechaEmision = gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")
                            objeDD.IdRetencion = gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))

                            objeDD.CuentaC = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                            objeDD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")
                            objeDD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")
                        End If

                        If gvDetalleEntrada.GetFocusedRowCellValue("Linea") > 0 Then
                            Select Case ColumnaModificad
                                Case "DebeC$"
                                    objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(tTC.EditValue)
                                    objeDD.HaberU = 0
                                Case "HaberC$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$"))
                                    objeDD.DebeU = 0
                                    objeDD.HaberU = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(tTC.EditValue)
                                Case "DebeU$"
                                    objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$") * Val(tTC.EditValue)
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$"))
                                    objeDD.HaberU = 0
                                Case "HaberU$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(tTC.EditValue)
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
                        objnD.acDocumentos(objeD, objeDD)
                        tID.Text = objeD.IdDocumento
                        CargarDetalleEncargado(tID.Text)
                        CargarAuxiliares()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        CargarDetalleEncargado(tID.Text)
                    End Try
                End If
            ElseIf ceCajaChica.Checked = False Then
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
                            objeD.IdTipoMovimiento = glueTM.EditValue
                            objeD.Banco = sBanco
                            objeD.NoDocumento = tNoDocumento.Text
                            objeD.IdFactura = 0
                            objeD.Transaccion = False
                            objeD.Beneficiario = "" 'glueProveedor.GetSelectedDataRow("Beneficiario")
                            objeD.IdProveedor = 0 'glueProveedor.EditValue
                            objeD.IdEncargado = 0
                            objeD.Encargado = ""
                            objeD.CajaChica = MovCajaChica
                            objeD.Concepto = tDescripcion.Text
                            objeD.MontoC = Val(tMC.EditValue)
                            objeD.MontoU = Val(tMontoD.EditValue)
                            objeD.TC = Val(tTC.Text)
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

                            If ceCajaChica.Checked = True Then
                                objeDD.RUC = ""
                                objeDD.RazonSocial = ""
                            ElseIf ceCajaChica.Checked = False Then
                                objeDD.RUC = gvDetalleEntrada.GetFocusedRowCellValue("RUC")
                                objeDD.RazonSocial = gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")
                            End If

                            objeDD.Factura = gvDetalleEntrada.GetFocusedRowCellValue("Factura")
                            objeDD.SubTotal = gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")
                            objeDD.FechaEmision = gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")
                            objeDD.IdRetencion = gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))

                            objeDD.CuentaC = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                            objeDD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")
                            objeDD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")

                            If gvDetalleEntrada.GetFocusedRowCellValue("Linea") > 0 Then
                                Select Case ColumnaModificad
                                    Case "DebeC$"
                                        objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                                        objeDD.HaberC = 0
                                        objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(tTC.EditValue)
                                        objeDD.HaberU = 0
                                    Case "HaberC$"
                                        objeDD.DebeC = 0
                                        objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$"))
                                        objeDD.DebeU = 0
                                        objeDD.HaberU = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(tTC.EditValue)
                                    Case "DebeU$"
                                        objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeU$") * Val(tTC.EditValue)
                                        objeDD.HaberC = 0
                                        objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$"))
                                        objeDD.HaberU = 0
                                    Case "HaberU$"
                                        objeDD.DebeC = 0
                                        objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(tTC.EditValue)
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
                            objnD.acDocumentos(objeD, objeDD)
                            tID.Text = objeD.IdDocumento
                            CargarDetalle(tID.Text)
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
                                                                                FROM bcDocumentosDetalle 
                                                                     WHERE IdDocumento = '{0}' 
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
            ds = objnFG.Consultas(String.Format("SELECT Transaccional 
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
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(tTC.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberC$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(tTC.EditValue)), 2))
                Case "DebeU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$")) * Val(tTC.EditValue)), 2))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(tTC.EditValue)), 2))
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
        ElseIf vIdRet <> 0 And (vNumeroRet = "" Or vNumeroRet = String.Empty) Then
            e.Valid = False
            Vista.SetColumnError(cNumeroRet, "Debe de agregar el número de la retención que aplicaron al documento para continuar")
        End If
    End Sub

#End Region

#Region "Validar"
    Private Function Validar() As Boolean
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
            ElseIf tNoDocumento.EditValue = "" Or tNoDocumento.EditValue = vbNullString Then
                MsgBox("Debe de Ingresar el # de Referencia de esta Transacción para Continuar", vbOKOnly, "Advertencia")
                Validar = False
                tNoDocumento.Focus()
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
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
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
        tID.Text = gvRegistros.GetFocusedRowCellValue("IdDocumento")
        glueCuentasBancos.EditValue = gvRegistros.GetFocusedRowCellValue("NoCuenta")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        glueTM.EditValue = gvRegistros.GetFocusedRowCellValue("IdTipoDocumento")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
        tTC.Text = gvRegistros.GetFocusedRowCellValue("TC")
        ceME.Checked = IIf(gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas", False, True)
        If ceME.Checked Then
            tMontoD.Enabled = False
            tMC.Enabled = False
        Else
            tMontoD.Enabled = False
            tMC.Enabled = False
        End If
        tMC.Text = gvRegistros.GetFocusedRowCellValue("Numero Referencia")
        tMC.Text = gvRegistros.GetFocusedRowCellValue("MontoC$")
        tMontoD.Text = gvRegistros.GetFocusedRowCellValue("MontoU$")
        tNoDocumento.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
        CargarDetalle(tID.Text)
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
                                                                                ELSE ValorOficial 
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
    Private Sub sbAplicar_Click(sender As Object, e As EventArgs)
        If tTC.EditValue = 0 Then
            MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
        Else
            Try
                If Validar() = True Then
                    objeD.IdEmpresa = IdEmpresa
                    objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                    objeD.IdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                    objeD.IdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                    objeD.NoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                    objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    objeD.IdTipoMovimiento = glueTM.EditValue
                    objeD.Banco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
                    objeD.NoDocumento = tNoDocumento.Text
                    objeD.IdFactura = 0
                    objeD.Transaccion = False
                    objeD.Beneficiario = ""
                    objeD.IdProveedor = 0
                    objeD.IdEncargado = IdEncargado
                    objeD.Encargado = EncargadoCajaChica
                    objeD.CajaChica = MovCajaChica
                    objeD.Concepto = tDescripcion.Text
                    objeD.MontoC = Val(tMC.EditValue)
                    objeD.MontoU = Val(tMontoD.EditValue)
                    objeD.TC = Val(tTC.EditValue)
                    objeD.MontoLetras = ""
                    objeD.Contabilizado = False
                    objeD.AsientoContable = ""
                    objeD.Conciliado = False
                    objeD.FechaConciliacion = ""
                    objeD.Anulado = False
                    objeD.Comentario = ""
                    objeD.Uc = Usuario
                    objeD.Um = Usuario

                    objeDD.Linea = 0
                    objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                    objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                    objeDD.IdCentroCosto = 0
                    objeDD.DebeC = 0
                    objeDD.DebeU = 0
                    objeDD.HaberC = Val(tMC.EditValue)
                    objeDD.HaberU = Val(tMontoD.EditValue)
                    objeDD.Documento = tID.Text

                    objeDD.RUC = ""
                    objeDD.RazonSocial = ""
                    objeDD.Factura = ""
                    objeDD.SubTotal = 0
                    objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDD.IdRetencion = 0
                    objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))

                    objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                    objnD.acDocumentos(objeD, objeDD)
                    tID.Text = objeD.IdDocumento
                    If ceCajaChica.Checked = True Then
                        CargarDetalleEncargado(tID.Text)
                    ElseIf ceCajaChica.Checked = False Then
                        CargarDetalle(tID.Text)
                    End If
                    CargarAuxiliares()
                    gcDetalle.Enabled = True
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
    Private Sub sbRegresar_Click(sender As Object, e As EventArgs)
        Dim Msj As String = vbNullString
        If ComprobanteCuadrado(Msj) Then
            MsgBox(Msj, MsgBoxStyle.OkOnly, "Notificación")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            If ceCajaChica.Checked = True Then
                ActualizarAPEncargado()
            ElseIf ceCajaChica.Checked = False Then
                ActualizarAP()
            End If
            CargarAP()
            LimpiarVariablesGlobales()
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
                LimpiarVariablesGlobales()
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
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Borrar"

    Private Sub sbBorrar_Click(sender As Object, e As EventArgs)
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
            MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                objnFG.EjecutarComando(String.Format("DELETE FROM bcDocumentosDetalle 
                                                                            WHERE id_empresa = {0} /*AND IdBanco = {1} AND
                                                                                       IdCuenta = {2}*/ AND IdDocumento = '{3}';
                                                                            DELETE FROM bcDocumentos 
                                                                            WHERE id_empresa = {0} AND /*IdBanco = {1} AND
                                                                                       IdCuenta = {2} AND*/ IdDocumento = '{3}';
                                                                            DELETE FROM faComprasPagos 
                                                                            WHERE id_empresa = {0} 
                                                                                        AND IdDocumentoBanco = '{3}';",
                                                                            IdEmpresa,
                                                                            gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                                            gvRegistros.GetFocusedRowCellValue("IdCuenta"), gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                If ceCajaChica.Checked = True Then
                    ActualizarAPEncargado()
                ElseIf ceCajaChica.Checked = False Then
                    ActualizarAP()
                End If
            Else
                Exit Sub
            End If
        End If
    End Sub
#End Region

#Region "CargarFacturas"
    Private Sub sbCargarFacturas_Click(sender As Object, e As EventArgs)
        If ceCajaChica.Checked = True Then
            Dim SelCuentaEncargado As New xfSelectBancoComprasTransfMultiple
            Dim ds2 As New DataSet
            SelCuentaEncargado.ceCajaChicabanco.Checked = True
            SelCuentaEncargado.glueEncargado.Enabled = True
            'SelCuentaEncargado.glueEncargado.EditValue = -1

            If tID.EditValue = "" Or tID.EditValue = String.Empty Then
                TransferenciaEncargadosCompra = String.Empty
                SelCuentaEncargado.ShowDialog(Me)
                tID.Text = TransfEncargadosCompra
                TransferenciaEncargadosCompra = String.Empty

                'glueCuentasBancos.EditValue = CuentaB
                ds2 = objnFG.Consultas(String.Format("SELECT    Fecha,
                                                                MontoC$,
                                                                MontoU$,
                                                                NoDocumento,
                                                                Moneda 
                                                    FROM bcDocumentos 
                                                    WHERE id_empresa = {0} 
                                                    AND IdDocumento = '{1}'", IdEmpresa, tID.EditValue), "TransfEncargados")
                If ds2.Tables(0).Rows.Count > 0 Then
                    deFecha.EditValue = String.Format(ds2.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                    tMontoD.EditValue = ds2.Tables(0).Rows(0).Item(2)
                    tMC.EditValue = ds2.Tables(0).Rows(0).Item(1)
                    tNoDocumento.EditValue = ds2.Tables(0).Rows(0).Item(3)
                    If ds2.Tables(0).Rows(0).Item(4) = "Cordobas" Then
                        ceME.Checked = False
                    Else
                        ceME.Checked = True
                    End If
                Else
                    'MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                deFecha.Properties.ReadOnly = True
                'sbEliminarDAC.Enabled = True
                'sbImprimir.Enabled = True
                SelCuentaEncargado.Dispose()
                tDescripcion.Text = FacturasPagadasEncargado
                glueTM.EditValue = 15
                glueTM.Enabled = False
                CargarDetalleEncargado(tID.EditValue)
            End If

        ElseIf ceCajaChica.Checked = False Then
            Dim SelCuenta As New xfSelectBancoComprasTransfMultiple
            Dim ds As New DataSet

            SelCuenta.ceCajaChicabanco.Checked = False
            SelCuenta.glueEncargado.Enabled = False
            ' SelCuenta.glueEncargado.EditValue = 0

            TransferenciaProveedoresCompra = tID.EditValue
            SelCuenta.ShowDialog(Me)
            tID.Text = TransfProveedoresCompra
            TransferenciaProveedoresCompra = String.Empty
            ' glueCuentasBancos.EditValue = CuentaB

            ds = objnFG.Consultas(String.Format("SELECT Fecha,
                                                        MontoC$,
                                                        MontoU$,
                                                        NoDocumento,
                                                        Moneda 
                                            FROM    bcDocumentos 
                                            WHERE id_empresa = {0} 
                                            AND IdDocumento = '{1}'", IdEmpresa, tID.EditValue), "TransfProveedores")
            If ds.Tables(0).Rows.Count > 0 Then
                deFecha.EditValue = String.Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                tMontoD.EditValue = ds.Tables(0).Rows(0).Item(2)
                tMC.EditValue = ds.Tables(0).Rows(0).Item(1)
                tNoDocumento.EditValue = ds.Tables(0).Rows(0).Item(3)
                If ds.Tables(0).Rows(0).Item(4) = "Cordobas" Then
                    ceME.Checked = False
                Else
                    ceME.Checked = True
                End If
            Else
                'MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            glueCuentasBancos.EditValue = CuentaB
            deFecha.Properties.ReadOnly = True
            'sbEliminarDAC.Enabled = True
            'sbImprimir.Enabled = True
            SelCuenta.Dispose()
            tDescripcion.Text = FacturasPagadasProveedores
            glueTM.EditValue = 9
            glueTM.Enabled = False
            CargarDetalle(tID.EditValue)
        End If
    End Sub
#End Region

#Region "LimpiarVariablesGlobales"
    Public Sub LimpiarVariablesGlobales()
        TransfProveedoresCompra = String.Empty
        TransfEncargadosCompra = String.Empty
        CuentaB = String.Empty
        FacturasPagadasProveedores = String.Empty
        FacturasPagadasEncargado = String.Empty
    End Sub
#End Region

#Region "Imprimir"
    Private Sub sbImprimir_Click(sender As Object, e As EventArgs)
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT * FROM 
                                                dbo.fImprimirBancosEgresos({0},'{1}','{2}','{3}');",
                                                IdEmpresa,
                                                Fi,
                                                Ff,
                                                gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Egresos")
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

    Private Sub tMC_EditValueChanged(sender As Object, e As EventArgs) Handles tMC.EditValueChanged
        If ceME.Checked = False Then
            tMontoD.Text = Val(tMC.EditValue) / Val(tTC.EditValue)
        End If
    End Sub

    Private Sub tMontoD_EditValueChanged(sender As Object, e As EventArgs) Handles tMontoD.EditValueChanged
        If ceME.Checked = True Then
            tMC.Text = Val(tMontoD.EditValue) * Val(tTC.EditValue)
        End If
    End Sub

    Private Sub sbProveedor_Click(sender As Object, e As EventArgs)
        CargarAuxiliares()
    End Sub

    Private Sub glueCuentasBancos_Popup(sender As Object, e As EventArgs) Handles glueCuentasBancos.Popup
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

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub ceCajaChica_CheckedChanged(sender As Object, e As EventArgs) Handles ceCajaChica.CheckedChanged
        If ceCajaChica.Checked = True Then
            gcMaestro.Text = "Detalle de la Transferencia a Encargado"
        ElseIf ceCajaChica.Checked = False Then
            gcMaestro.Text = "Detalle de la Transferencia a Proveedor"
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    If chkcajachica.Checked = True Then
                        ActualizarAPEncargado()
                    ElseIf chkcajachica.Checked = False Then
                        ActualizarAP()
                    End If
                    ModuloAccesado = 3
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Crear"
                    Try
                        Habilitar(False)
                        Limpiar()
                        CargarAuxiliares()
                        xtcPestañas.SelectedTabPageIndex = 1
                        deFecha.EditValue = Now
                        deFecha.Focus()
                        tEmpresa.Text = IdEmpresa
                        teRazonSocial.Text = RazonSocial
                        tID.Text = ""
                        Crear = True
                        chkcajachica.Checked = False
                        If chkcajachica.Checked = True Then
                            CargarDetalleEncargado(tID.Text)
                        ElseIf chkcajachica.Checked = False Then
                            CargarDetalle(tID.Text)
                        End If
                        deFecha.Enabled = True
                        ceME.Checked = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Imprimir"
                    Try
                        Dim ds As New DataSet

                        ds = objnFG.Consultas(String.Format("SELECT * FROM 
                                                            dbo.fImprimirBancosEgresos({0},'{1}','{2}','{3}');",
                                                            IdEmpresa,
                                                            Fi,
                                                            Ff,
                                                            gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Egresos")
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
                Case "Borrar"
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
                            objnFG.EjecutarComando(String.Format("  DELETE FROM bcDocumentosDetalle 
                                                                    WHERE id_empresa = {0} /*AND IdBanco = {1} AND
                                                                                IdCuenta = {2}*/ AND IdDocumento = '{3}';
                                                                    DELETE FROM bcDocumentos 
                                                                    WHERE id_empresa = {0} AND /*IdBanco = {1} AND
                                                                                IdCuenta = {2} AND*/ IdDocumento = '{3}';
                                                                    DELETE FROM faComprasPagos 
                                                                    WHERE id_empresa = {0} 
                                                                                AND IdDocumentoBanco = '{3}';",
                                                                    IdEmpresa,
                                                                    gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                                    gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                                                                    gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            If ceCajaChica.Checked = True Then
                                ActualizarAPEncargado()
                            ElseIf ceCajaChica.Checked = False Then
                                ActualizarAP()
                            End If
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick_1(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Catalogo"
                    CargarAuxiliares()
                Case "Remover Detalle"
                    If gvDetalleEntrada.GetFocusedRowCellValue("Contabilizado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Anulado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Conciliado") = False Then
                        Try
                            If MsgBox("¿Esta seguro que desea eliminar este detalle?", vbYesNo, "Por favor elija una opción") = vbYes Then
                                objnFG.EjecutarComando(String.Format("DELETE FROM bcDocumentosDetalle 
                                                                                WHERE           id_empresa = {0} 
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
                Case "Facturas"
                    If ceCajaChica.Checked = True Then
                        Dim SelCuentaEncargado As New xfSelectBancoComprasTransfMultiple
                        Dim ds2 As New DataSet
                        SelCuentaEncargado.ceCajaChicabanco.Checked = True
                        SelCuentaEncargado.glueEncargado.Enabled = True
                        'SelCuentaEncargado.glueEncargado.EditValue = -1

                        If tID.EditValue = "" Or tID.EditValue = String.Empty Then
                            TransferenciaEncargadosCompra = String.Empty
                            SelCuentaEncargado.ShowDialog(Me)
                            tID.Text = TransfEncargadosCompra
                            TransferenciaEncargadosCompra = String.Empty

                            'glueCuentasBancos.EditValue = CuentaB
                            ds2 = objnFG.Consultas(String.Format("SELECT Fecha,
                                                                        MontoC$,
                                                                        MontoU$,
                                                                        NoDocumento,
                                                                        Moneda 
                                                                FROM    bcDocumentos 
                                                                WHERE id_empresa = {0} 
                                                                AND IdDocumento = '{1}'", IdEmpresa, tID.EditValue), "TransfEncargados")
                            If ds2.Tables(0).Rows.Count > 0 Then
                                deFecha.EditValue = String.Format(ds2.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                                tMontoD.EditValue = ds2.Tables(0).Rows(0).Item(2)
                                tMC.EditValue = ds2.Tables(0).Rows(0).Item(1)
                                tNoDocumento.EditValue = ds2.Tables(0).Rows(0).Item(3)
                                If ds2.Tables(0).Rows(0).Item(4) = "Cordobas" Then
                                    ceME.Checked = False
                                Else
                                    ceME.Checked = True
                                End If
                            Else
                                'MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            deFecha.Properties.ReadOnly = True
                            'sbEliminarDAC.Enabled = True
                            'sbImprimir.Enabled = True
                            SelCuentaEncargado.Dispose()
                            tDescripcion.Text = FacturasPagadasEncargado
                            glueTM.EditValue = 15
                            glueTM.Enabled = False
                            glueCuentasBancos.EditValue = CuentaB
                            CargarDetalleEncargado(tID.EditValue)
                        End If

                    ElseIf ceCajaChica.Checked = False Then
                        Dim SelCuenta As New xfSelectBancoComprasTransfMultiple
                        Dim ds As New DataSet

                        SelCuenta.ceCajaChicabanco.Checked = False
                        SelCuenta.glueEncargado.Enabled = False
                        ' SelCuenta.glueEncargado.EditValue = 0

                        TransferenciaProveedoresCompra = tID.EditValue
                        SelCuenta.ShowDialog(Me)
                        tID.Text = TransfProveedoresCompra
                        TransferenciaProveedoresCompra = String.Empty
                        ' glueCuentasBancos.EditValue = CuentaB

                        ds = objnFG.Consultas(String.Format("SELECT Fecha,
                                                                    MontoC$,
                                                                    MontoU$,
                                                                    NoDocumento,
                                                                    Moneda 
                                                            FROM    bcDocumentos 
                                                            WHERE id_empresa = {0} 
                                                            AND IdDocumento = '{1}'", IdEmpresa, tID.EditValue), "TransfProveedores")
                        If ds.Tables(0).Rows.Count > 0 Then
                            deFecha.EditValue = String.Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                            tMontoD.EditValue = ds.Tables(0).Rows(0).Item(2)
                            tMC.EditValue = ds.Tables(0).Rows(0).Item(1)
                            tNoDocumento.EditValue = ds.Tables(0).Rows(0).Item(3)
                            If ds.Tables(0).Rows(0).Item(4) = "Cordobas" Then
                                ceME.Checked = False
                            Else
                                ceME.Checked = True
                            End If
                        Else
                            'MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        glueCuentasBancos.EditValue = CuentaB
                        deFecha.Properties.ReadOnly = True
                        'sbEliminarDAC.Enabled = True
                        'sbImprimir.Enabled = True
                        SelCuenta.Dispose()
                        tDescripcion.Text = FacturasPagadasProveedores
                        glueTM.EditValue = 9
                        glueTM.Enabled = False
                        CargarDetalle(tID.EditValue)
                    End If
                Case "Contabilizar"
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
                            Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                            If MsgBox("El Documento esta cuadrado, a continuación se va a contabilizar, ¿Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                                objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'",
                                                         IdEmpresa, tID.EditValue, Fecha, tDescripcion.Text, Usuario))
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                                Habilitar(True)
                                Limpiar()
                                xtcPestañas.SelectedTabPageIndex = 0
                                CargarAP()
                                ActualizarAP()
                                LimpiarVariablesGlobales()
                                chkcajachica.Checked = False
                            End If
                        Else
                            MsgBox("No se puede guardar la Transacción porque el detalle esta descuadrado. Por favor verificar.", MsgBoxStyle.Critical, "Mensaje")
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    Try
                        CargarAP()
                        Habilitar(True)
                        If ceCajaChica.Checked = True Then
                            ActualizarAPEncargado()
                        ElseIf ceCajaChica.Checked = False Then
                            ActualizarAP()
                        End If
                        CargarAuxiliares()
                        xtcPestañas.SelectedTabPageIndex = 0
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class