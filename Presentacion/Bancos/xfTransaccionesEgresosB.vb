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

Public Class xfTransaccionesEgresosB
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
    Dim sCC As String
    Dim bER As Boolean

    Dim nIdBancoAnt As Integer
    Dim nIdCuentaAnt As Integer
    Dim sNoCuentaAnt As String
    Dim sCCAnt As String

    Dim sBanco As String
    Dim Fi As String
    Dim Ff As String


    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbImprimir.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        'Dim Fi As String
        Dim dsm As New DataSet
        'Dim Ff As String

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("
                Set DateFormat DMY;

                Select  Q1.IdDocumento,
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
                        Q1.IdBanco,
                        Q1.Banco,
                        Q1.IdCuenta,
                        Q2.[Nombre de Cuenta],
                        Q1.IdFactura,
                        Q1.uc,
                        Q1.um,
                        Q1.fc,
                        Q1.fm
                From bcDocumentos As Q1 
                Inner Join bcBancosDetalles As Q2 On Q1.id_empresa = Q2.id_empresa And
                Q1.IdBanco = Q2.IdBanco And Q1.IdCuenta = Q2.IdCuenta And Q1.NoCuenta = Q2.NoCuenta
                Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' 
                And Q1.id_empresa = {2} And Q1.IdTipoDocumento In (
                    Select Q3.IdTipoDocumento
                    From bcTipoDocumento As Q3
                    Where Q3.id_empresa = Q1.id_empresa And
                    Q3.Cheque = 0
                ) /*Not In (1,7,8,9,10,12) */
                And Q1.Transaccion = 0 Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("
                        Select  IdBanco,
                                IdCuenta,
                                IdDocumento,
                                Linea,
                                CuentaContable,
                                NombreCuenta,
                                Coalesce(IdCentroCosto,0) As IdCentroCosto,
                                Documento,
                                RUC,
                                [Razon Social],
                                Factura,
                                [Sub Total],
                                [Fecha Emision],
                                Coalesce(IdRetencion,0) As IdRetencion,
                                DebeC$,
                                DebeU$,
                                HaberC$,
                                HaberU$,
                                Coalesce(IdRetencion,0) As IdRetencion,
                                Coalesce([Numero Retencion],'') As [Numero Retencion]
                        From bcDocumentosDetalle Where id_empresa = {0}", IdEmpresa), "TransaccionesDetalle")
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

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfTransaccionesEresosB_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()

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

        With Me.riglueRetenciones
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                        Descripcion,
                                                        Transaccional 
                                                From cCatalogoContable 
                                                Where id_empresa = {0} Order By Cuenta", IdEmpresa), "CatalogoContable")
            riglueCC.View.Columns.Clear()
            riglueCC.DataSource = ds.Tables(0)
            riglueCC.ValueMember = "Cuenta"
            riglueCC.DisplayMember = "Descripcion"
            riglueCC.View.OptionsView.ColumnAutoWidth = False
            riglueCC.View.BestFitColumns()
            riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
                                                        Q2.[Nombre Banco],
                                                        Q1.IdCuenta,
                                                        Q1.NoCuenta,
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion,
                                                        Q1.ME 
                                                From bcBancosDetalles As Q1 
                                                Inner Join bcBancos As Q2 ON Q1.id_empresa = Q2.id_empresa And Q1.IdBanco = Q2.IdBanco 
                                                Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = Q1.id_empresa
                                                Where Q1.Activa = 1 And Q1.id_empresa = {0}", IdEmpresa), "CuentasBancos")
            gluevCuentasBancos.Columns.Clear()
            glueCuentasBancos.Properties.DataSource = ds.Tables(0)
            glueCuentasBancos.Properties.ValueMember = "NoCuenta"
            glueCuentasBancos.Properties.DisplayMember = "Nombre de Cuenta"
            gluevCuentasBancos.OptionsView.ColumnAutoWidth = False
            gluevCuentasBancos.BestFitColumns()
            glueCuentasBancos.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdTipoDocumento,
                                                        Descripcion,
                                                        Activo,
                                                        Ingreso 
                                                From bcTipoDocumento
                                                Where id_empresa = {0} And 
                                                Cheque = 0 And 
                                                Ingreso = 0 And Activo = 1;", IdEmpresa), "TipoDocumentos")
            gluevTM.Columns.Clear()
            glueTM.Properties.DataSource = ds.Tables(0)
            glueTM.Properties.ValueMember = "IdTipoDocumento"
            glueTM.Properties.DisplayMember = "Descripcion"
            gluevTM.OptionsView.ColumnAutoWidth = False
            gluevTM.BestFitColumns()
            glueTM.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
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

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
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
            CargarDetalle(tID.Text)
            deFecha.Enabled = True
            ceME.Checked = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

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
            teRUC.EditValue = vbNullString
            teRS.EditValue = vbNullString
            teNoFactura.EditValue = vbNullString
            teST.EditValue = 0.00

            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueCuentasBancos.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal Documento As String)
        Dim ds As New DataSet
        Dim dt As New DataSet

        Try
            'CargarAuxiliares()
            ds = objnFG.Consultas(String.Format("Select Linea,
                                                        CuentaContable,
                                                        NombreCuenta,
                                                        Coalesce(IdCentroCosto,0) As IdCentroCosto,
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
                                                From bcDocumentosDetalle 
                                                Where id_empresa = {0} And 
                                                IdDocumento = '{1}' ", IdEmpresa, tID.Text), "DocumentosDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCC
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
            gvDetalleEntrada.BestFitColumns()

            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "{0:n2}")
            gvDetalleEntrada.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "{0:n2}")

            If tID.EditValue = vbNullString Or tID.EditValue = "" Then
                Exit Sub
            Else
                dt = objnFG.Consultas(String.Format("Select Top (1) Linea,
                                                        CuentaContable,
                                                        NombreCuenta,
                                                        Coalesce(IdCentroCosto,0) As IdCentroCosto,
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
                                                    From bcDocumentosDetalle 
                                                    Where id_empresa = {0} And 
                                                    IdDocumento = '{1}'
                                                    ORDER BY Linea DESC;", IdEmpresa, tID.Text), "DocumentosDetalle")

                teRUC.EditValue = dt.Tables(0).Rows(0).Item(9)
                teRS.EditValue = dt.Tables(0).Rows(0).Item(10)
                teNoFactura.EditValue = dt.Tables(0).Rows(0).Item(11)
                teST.EditValue = Val(dt.Tables(0).Rows(0).Item(12))
                deFechaEmision.EditValue = dt.Tables(0).Rows(0).Item(13)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Dim ds As New DataSet

        If glueTM.EditValue < 0 Then
            MsgBox("Debe seleccionar el Tipo de Movimiento bancario para continuar", vbOKOnly, "Advertencia")
            glueTM.Select()
            Exit Sub
        End If

        If tID.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("Select Case When Sum(DebeC$) Is Null Then 0 Else Sum(DebeC$) End,
                                                        Case When Sum(HaberC$) Is Null Then 0 Else Sum(HaberC$) End 
                                                From bcDocumentosDetalle
                                                Where IdDocumento = '{0}' And id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                If MsgBox("El Documento esta cuadrado, a continuación se va a contabilizar, ¿Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                    objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'", IdEmpresa, tID.EditValue, Fecha, tDescripcion.Text, Usuario))
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()
                End If
            Else
                MsgBox("No se puede guardar la Transacción porque el detalle esta descuadrado. Por favor verificar.", MsgBoxStyle.Critical, "Mensaje")
                Exit Sub
            End If
        End If
    End Sub

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        If e.Column.FieldName.ToString = "CuentaContable" Then
            Dim ds As New DataSet
            Dim dt As New DataSet

            ds = objnFG.Consultas(String.Format("Select Descripcion,ER 
                                                From cCatalogoContable 
                                                Where Cuenta = '{0}' And 
                                                id_empresa = {1}", gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable"), IdEmpresa), "Consulta")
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

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Egresos: " & tID.EditValue)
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

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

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
                        objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeD.IdTipoMovimiento = glueTM.EditValue
                        objeD.Banco = sBanco
                        objeD.NoDocumento = tNoDocumento.Text
                        objeD.IdFactura = 0
                        objeD.Transaccion = False
                        objeD.Beneficiario = ""
                        objeD.IdProveedor = 0
                        objeD.Concepto = tDescripcion.Text
                        objeD.MontoC = Val(tMC.Text)
                        objeD.MontoU = Val(tMontoD.Text)
                        objeD.TC = Val(tTC.Text)
                        objeD.MontoLetras = ""
                        objeD.Contabilizado = 0
                        objeD.AsientoContable = ""
                        objeD.Conciliado = False
                        objeD.FechaConciliacion = ""
                        objeD.Anulado = False
                        objeD.Comentario = ""
                        objeD.IdEncargado = 0
                        objeD.Encargado = ""
                        objeD.CajaChica = False
                        objeD.Uc = Usuario
                        objeD.Um = Usuario

                        objeDD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                        objeDD.Documento = gvDetalleEntrada.GetFocusedRowCellValue("Documento")
                        objeDD.CuentaC = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                        objeDD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")
                        objeDD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")

                        objeDD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                        objeDD.RazonSocial = IIf(teRS.EditValue = "", "", teRS.EditValue)
                        objeDD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                        objeDD.SubTotal = Val(teST.EditValue)
                        objeDD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))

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
        Catch ex As Exception
            MsgBox(ex.Message)
            Exit Sub
        End Try
    End Sub

    Private Function ComprobanteCuadrado(ByRef Mensaje As String) As Boolean
        Dim ds As New DataSet
        If tID.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("Select Case When Sum(DebeC$) Is Null Then 0 Else Sum(DebeC$) End, Case When Sum(HaberC$) Is Null Then 0 Else Sum(HaberC$) End From bcDocumentosDetalle Where IdDocumento = '{0}' And id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Mensaje = String.Format("La codificación contable esta cuadrada, con un valor en el debe de: {0} y un valor en el haber de: {1}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1))
                Return True
            Else
                Mensaje = String.Format("La codificación contable esta descuadrada, con un valor en el debe de: {0} y un valor en el haber de: {1}, y una diferencia de: {2}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1), ds.Tables(0).Rows(0).Item(0) - ds.Tables(0).Rows(0).Item(1))
                Return False
            End If
        End If
    End Function

    Private Function EsTransaccional(Cuenta As String) As Boolean
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select Transaccional From cCatalogoContable Where Cuenta = '{0}' and id_empresa = {1}", Cuenta, IdEmpresa), "CT")
            EsTransaccional = ds.Tables(0).Rows(0).Item(0)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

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
        ElseIf IdRet And vIdRet <> 0 And vNumeroRet = "" Then
            e.Valid = False
            Vista.SetColumnError(cNumeroRet, "Debe especificar el número de retención para continuar")
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueCuentasBancos.EditValue.ToString = "-1" Then
                MsgBox("Debe seleccionar la Cuenta de Banco para poder continuar", vbRetry, "Advertencia")
                Validar = False
                glueCuentasBancos.Select()
            ElseIf tDescripcion.Text = "" Or tDescripcion.Text = vbNullString Then
                MsgBox("El Concepto del ingreso no debe ser vacío, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tDescripcion.Select()
            ElseIf Val(tTC.Text) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTC.Select()
            ElseIf Val(tMC.Text) <= 0 And Val(tMontoD.Text) <= 0 Then
                MsgBox("El valor del monto en Córdobas y su equivalente en dólares debe ser mayor que 0, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tMC.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
            ElseIf glueTM.EditValue <= 0 Then
                Validar = False
                MsgBox("Debe seleccionar el Tipo de Movimiento bancario para continuar", vbOKOnly, "Advertencia")
                glueTM.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Dim ds As DataSet

        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Or
            gvRegistros.GetFocusedRowCellValue("Conciliado") = True Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Este documento no puede ser modificado porque puede estar Contabilizado, Conciliado o Anulado")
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

        nIdBancoAnt = gvRegistros.GetFocusedRowCellValue("IdBanco")
        nIdCuentaAnt = gvRegistros.GetFocusedRowCellValue("IdCuenta")
        sNoCuentaAnt = gvRegistros.GetFocusedRowCellValue("NoCuenta")
        ds = objnFG.Consultas(String.Format("
            Select CuentaContable From bcBancosDetalles Where id_empresa = {0} And 
            IdBanco = {1} And IdCuenta = {2} And NoCuenta = '{3}'",
            IdEmpresa,
            nIdBancoAnt,
            nIdCuentaAnt,
            sNoCuentaAnt), "CCBanco")
        sCCAnt = ds.Tables(0).Rows(0).Item(0)

        CargarDetalle(tID.Text)
    End Sub

    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
        If gvDetalleEntrada.GetFocusedRowCellValue("Contabilizado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Anulado") = False _
            Or gvDetalleEntrada.GetFocusedRowCellValue("Conciliado") = False Then
            Try
                If MsgBox("¿Esta seguro que desea eliminar este detalle?", vbYesNo, "Por favor elija una opción") = vbYes Then
                    objnFG.EjecutarComando(String.Format("Delete From bcDocumentosDetalle Where id_empresa = {0} And /*IdBanco = {1} And IdCuenta = {2} And */
                                                          IdDocumento = '{3}' And Linea = {4}", IdEmpresa, glueCuentasBancos.GetSelectedDataRow("IdBanco"),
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

    Private Sub glueProveedor_Enter(sender As Object, e As EventArgs) Handles glueTM.Enter
        CargarAuxiliares()
    End Sub

    Private Sub sbTipoMov_Click(sender As Object, e As EventArgs) Handles sbTipoMov.Click
        CargarAuxiliares()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub sbCuentasBancos_Click(sender As Object, e As EventArgs) Handles sbCuentasBancos.Click
        CargarAuxiliares()
    End Sub

    Private Sub ActualizarMaestro()
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        'objnFG.EjecutarComando(String.Format("Update ciEntradas Set Fecha = '{2}',[Numero Referencia] = '{0}',[Orden Compra] = '{1}',[Fecha Factura] = '{2}',Descripcion = '{3}',IdProveedor = '{4}',IdBodega = {5}, um = '{6}', [Tipo Entrada] = '{8}', Credito = {9}, [Dias Credito] = {10}, [Recibido Por] = '{11}' Where IdEntrada = '{7}'", tMC.Text, teOC.Text, Ff, tDescripcion.Text, glueTM.EditValue.ToString, glueCuentasBancos.EditValue, Usuario, tID.Text, "", IIf(ceActivo.Checked = True, 1, 0), tDCredito.EditValue, teRecibidoPor.Text))
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        deFechaEmision.EditValue = deFecha.EditValue
    End Sub

    Private Sub ceME_CheckedChanged(sender As Object, e As EventArgs) Handles ceME.CheckedChanged
        If ceME.Checked Then
            tMC.Enabled = False
            tMontoD.Enabled = True
        Else
            tMC.Enabled = True
            tMontoD.Enabled = False
        End If
    End Sub

    Private Sub tTC_EditValueChanged(sender As Object, e As EventArgs) Handles tTC.EditValueChanged
        'tTC.EditValue = BuscarTC()
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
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

    Private Sub sbAplicar_Click(sender As Object, e As EventArgs) Handles sbAplicar.Click
        deFechaEmision.EditValue = deFecha.EditValue

        If tTC.EditValue = 0 Then
            MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
        Else
            Try
                Dim ds As DataSet
                Dim Linea As Integer

                If tID.Text = vbNullString Or tID.Text = "" Then
                    nIdBancoAnt = nIdBanco
                    nIdCuentaAnt = nIdCuenta
                    sNoCuentaAnt = sNoCuenta
                    sCCAnt = sCC
                    Linea = 0
                Else
                    ds = objnFG.Consultas(String.Format("
                        Declare @IdBanco        INT,
                                @IdCuenta       INT,
                                @NoCuenta       VARCHAR(50);

                        Select  @IdBanco = IdBanco,
                                @IdCuenta = IdCuenta,
                                @NoCuenta = NoCuenta
                        From bcDocumentos
                        Where id_empresa = {0} And IdDocumento = '{3}';

                        Select Linea From bcDocumentosDetalle 
                        Where id_empresa = {0} And
                        IdBanco = @IdBanco And IdCuenta = @IdCuenta And IdDocumento = '{3}' 
                        And CuentaContable = '{4}'",
                        IdEmpresa,
                        nIdBancoAnt,
                        nIdCuentaAnt,
                        tID.Text,
                        sCCAnt), "VerificaDetalle")

                    If ds.Tables(0).Rows.Count = 0 Then
                        nIdBancoAnt = nIdBanco
                        nIdCuentaAnt = nIdCuenta
                        sNoCuentaAnt = sNoCuenta
                        sCCAnt = sCC
                        Linea = 0
                    Else
                        Linea = ds.Tables(0).Rows(0).Item(0)
                    End If
                    If sCC <> sCCAnt And ds.Tables(0).Rows.Count > 0 Then
                        'objnFG.EjecutarComando(String.Format("Delete From bcDocumentosDetalle 
                        '                                      Where id_empresa = {0} And
                        '                                      IdBanco = {1} And IdCuenta = {2} And IdDocumento = '{3}' And
                        '                                      CuentaContable = '{4}';",
                        '                            IdEmpresa, nIdBancoAnt, nIdCuentaAnt, tID.Text, sCCAnt))
                        nIdBancoAnt = nIdBanco
                        nIdCuentaAnt = nIdCuenta
                        sNoCuentaAnt = sNoCuenta
                        sCCAnt = sCC
                    End If
                End If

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
                    objeD.IdEncargado = 0
                    objeD.Encargado = ""
                    objeD.CajaChica = False
                    objeD.Uc = Usuario
                    objeD.Um = Usuario

                    objeDD.Linea = Linea
                    objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                    objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                    objeDD.IdCentroCosto = 0

                    objeDD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                    objeDD.RazonSocial = IIf(teRS.EditValue = "", "", teRS.EditValue)
                    objeDD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                    objeDD.SubTotal = Val(teST.EditValue)
                    objeDD.FechaEmision = IIf(deFechaEmision.EditValue = vbNullString, Format(deFecha.EditValue, "yyyy/MM/dd"), Format(deFechaEmision.EditValue, "yyyy/MM/dd"))
                    objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                    If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                        objeDD.NumeroRetencion = String.Empty
                    Else
                        objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                    End If

                    objeDD.DebeC = 0
                    objeDD.DebeU = 0
                    objeDD.HaberC = Val(tMC.EditValue)
                    objeDD.HaberU = Val(tMontoD.EditValue)
                    objeDD.Documento = tID.Text
                    objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                    objnD.acDocumentos(objeD, objeDD)
                    tID.Text = objeD.IdDocumento
                    CargarDetalle(tID.Text)
                    CargarAuxiliares()
                    gcDetalle.Enabled = True
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
                CargarDetalle(tID.Text)
            End Try
        End If
    End Sub

    Private Sub sbRegresar_Click(sender As Object, e As EventArgs) Handles sbRegresar.Click
        Dim Msj As String = vbNullString
        If ComprobanteCuadrado(Msj) Then
            MsgBox(Msj, MsgBoxStyle.OkOnly, "Notificación")
            Close()
        Else
            If MsgBox(Msj & "¿Desea finalizar la transacción en otro momento?", vbYesNo, "Advertencia") = vbYes Then
                Habilitar(True)
                Limpiar()
                xtcPestañas.SelectedTabPageIndex = 0
                CargarAP()
                ActualizarAP()
            End If
        End If
    End Sub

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

    Private Sub glueCuentasBancos_EditValueChanged(sender As Object, e As EventArgs) Handles glueCuentasBancos.EditValueChanged
        Try
            If Val(glueCuentasBancos.EditValue) > 0 Then
                nIdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                nIdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                sNoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                sBanco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
                sCC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbBorrar_Click(sender As Object, e As EventArgs) Handles sbBorrar.Click
        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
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
                objnFG.EjecutarComando(String.Format("Delete From faComprasPagos Where id_empresa = {0} And IdDocumentoBanco = '{3}'
                                                    Delete From bcDocumentosDetalle Where id_empresa = {0} And IdBanco = {1} And
                                                    IdCuenta = {2} And IdDocumento = '{3}';
                                                    Delete From bcDocumentos Where id_empresa = {0} And IdBanco = {1} And
                                                    IdCuenta = {2} And IdDocumento = '{3}';",
                                                    IdEmpresa,
                                                    gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                                    gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                                                    gvRegistros.GetFocusedRowCellValue("IdDocumento")))
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                ActualizarAP()
            Else
                Exit Sub
            End If
        End If
    End Sub

    Private Sub glueCuentasBancos_Popup(sender As Object, e As EventArgs) Handles glueCuentasBancos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTM_Popup(sender As Object, e As EventArgs) Handles glueTM.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select * From dbo.fImprimirBancosEgresos({0},'{1}','{2}','{3}');",
                                        IdEmpresa, Fi, Ff, gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Egresos")
            Dim dl As New DataSet
            Dim Informe As New xrbcDocumentosIngresos

            dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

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

    Private Sub tMC_Validating(sender As Object, e As CancelEventArgs) Handles tMC.Validating
        If ValidarMontoDocumentoBanco() = False Then
            e.Cancel = True
        Else
            e.Cancel = False
        End If
    End Sub

    Private Function ValidarMontoDocumentoBanco() As Boolean
        If tTC.EditValue = 0 Then
            MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
            ValidarMontoDocumentoBanco = False
        Else
            Try
                Dim ds As New DataSet

                If glueCuentasBancos.EditValue = "-1" Then
                    Return False
                End If

                ds = objnFG.Consultas(String.Format("  If Exists(Select IdDocumento From bcDocumentos Where id_empresa = {0} And
                                                                IdBanco = {1} And IdCuenta = {2} And 
                                                                IdDocumento = '{3}') 
                                                            Begin 
                                                                Select COALESCE(Linea,0) From bcDocumentosDetalle Where id_empresa = {0} And
                                                                IdBanco = {1} And IdCuenta = {2} And IdDocumento = '{3}' And CuentaContable = '{4}';  
                                                            End
                                                            Else
                                                            Begin
                                                                Select 0
                                                            End;", IdEmpresa,
                                                         glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                         glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                         tID.Text,
                                                         glueCuentasBancos.GetSelectedDataRow("CuentaContable")), "VD")

                If ds.Tables(0).Rows(0).Item(0) <> 0 Then
                    If ceME.Checked = True And Val(tMC.EditValue) = 0 Then
                        tMC.EditValue = Val(tMontoD.EditValue) * Val(tTC.EditValue)
                    ElseIf ceME.Checked = False And Val(tMontoD.EditValue) = 0 Then
                        tMontoD.EditValue = Val(tMC.EditValue) / Val(tTC.EditValue)
                    End If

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
                        objeD.IdEncargado = 0
                        objeD.Encargado = ""
                        objeD.CajaChica = False
                        objeD.Uc = Usuario
                        objeD.Um = Usuario

                        objeDD.Linea = ds.Tables(0).Rows(0).Item(0)
                        objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = 0
                        objeDD.DebeU = 0
                        objeDD.HaberC = Math.Round(Val(tMC.EditValue), 2, MidpointRounding.AwayFromZero)
                        objeDD.HaberU = Math.Round(Val(tMontoD.EditValue), 2, MidpointRounding.AwayFromZero)

                        objeDD.Documento = tID.Text
                        objeDD.RUC = ""
                        objeDD.RazonSocial = ""
                        objeDD.Factura = ""
                        objeDD.SubTotal = 0
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                        objnD.acDocumentos(objeD, objeDD)
                        tID.Text = objeD.IdDocumento
                        CargarDetalle(tID.Text)
                        CargarAuxiliares()
                        gcDetalle.Enabled = True
                    End If
                End If
                ValidarMontoDocumentoBanco = True
            Catch ex As Exception
                MsgBox(ex.Message)
                CargarDetalle(tID.Text)
                ValidarMontoDocumentoBanco = False
            End Try
        End If
    End Function

    Private Sub tMontoD_Validating(sender As Object, e As CancelEventArgs) Handles tMontoD.Validating
        If ValidarMontoDocumentoBanco() = False Then
            If Val(tTC.EditValue) = 0 Then
                e.Cancel = False
            Else
                If glueCuentasBancos.EditValue = -1 And Val(tMontoD.EditValue) = 0 Then
                    e.Cancel = False
                Else
                    e.Cancel = True
                End If
            End If
        Else
            e.Cancel = False
        End If
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCuentasBancos_Click(sender As Object, e As EventArgs) Handles glueCuentasBancos.Click
        Try
            If Val(glueCuentasBancos.EditValue) > 0 Then
                nIdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                nIdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                sNoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                sBanco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
                sCC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class