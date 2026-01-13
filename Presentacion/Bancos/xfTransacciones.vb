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
Imports DevExpress.XtraBars.Docking2010

Public Class xfTransacciones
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

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        wuiBotonesAcciones.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
        wuiBotones.Buttons(4).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
            Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))
        Catch ex As Exception
            Fi = String.Format("{0}/{1}/{2}", Format(Year(Now()), "0000"), Format(Month(Now()), "00"), Format(Microsoft.VisualBasic.Day(Now()), "00"))
            Ff = String.Format("{0}/{1}/{2}", Format(Year(Now()), "0000"), Format(Month(Now()), "00"), Format(Microsoft.VisualBasic.Day(Now()), "00"))
        End Try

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
                        Q1.Banco,
                        Q1.IdBanco,
                        Q1.IdCuenta,
                        Q2.[Nombre de Cuenta],
                        Q1.IdFactura,
                        Q1.FechaAnulacion,
                        Q1.uc,
                        Q1.um,
                        Q1.fc,
                        Q1.fm
                From bcDocumentos As Q1 
                Inner Join bcBancosDetalles As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdBanco = Q2.IdBanco 
                And Q1.IdCuenta = Q2.IdCuenta And Q1.NoCuenta = Q2.NoCuenta
                Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} And Transaccion = 1 
                And IdTipoDocumento <> 6 Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  IdBanco,
                                                                    IdCuenta,
                                                                    IdDocumento,
                                                                    Linea,
                                                                    CuentaContable,
                                                                    NombreCuenta,
                                                                    IdCentroCosto,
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
                                                                    HaberU$,
                                                                    Coalesce(IdCentroCosto,0) As IdCentroCosto
                                                            From bcDocumentosDetalle 
                                                            Where id_empresa = {0}", IdEmpresa), "TransaccionesDetalle")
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

    Private Sub xfTransacciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            .AutoComplete = True
        End With

        With Me.riglueRetenciones
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                        CONCAT(Cuenta,' - ',Descripcion) As Descripcion,
                                                        Transaccional,
                                                        ER/*,
                                                        [CuentaPadre],
                                                        [Cuenta Formal]*/
                                                From cCatalogoContable 
                                                Where id_empresa = {0} 
                                                Order By Cuenta;", IdEmpresa), "CatalogoContable")
            riglueCC.View.Columns.Clear()
            riglueCC.DataSource = ds.Tables(0)
            riglueCC.ValueMember = "Cuenta"
            riglueCC.DisplayMember = "Descripcion"
            riglueCC.View.OptionsView.ColumnAutoWidth = False
            rigluevCC.BestFitColumns()
            riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
                                                        Q2.[Nombre Banco],
                                                        Q1.IdCuenta,
                                                        Q1.NoCuenta,
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion,
                                                        Q1.ME,
                                                        Coalesce(Q1.IdCentroCosto,0) AS IdCentroCosto,
                                                        Q4.Descripcion As [Centro de Costo]
                                                From bcBancosDetalles As Q1 
                                                Left Join cCentrosCostos As Q4 On
                                                    Q4.id_empresa = Q1.id_empresa And
                                                    Q4.IdCentroCosto = Q1.IdCentroCosto
                                                Inner Join bcBancos As Q2 ON 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdBanco = Q2.IdBanco 
                                                Inner Join cCatalogoContable As Q3 On 
                                                    Q1.CuentaContable = Q3.Cuenta And 
                                                    Q1.id_empresa = Q3.id_empresa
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
                                                IdTipoDocumento Not In (1,6) And 
                                                Ingreso = 1;", IdEmpresa), "TipoDocumentos")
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

    Private Sub CargarDetalle(ByVal Documento As String)
        Dim ds As New DataSet
        Try
            CargarAuxiliares()
            ds = objnFG.Consultas(String.Format("Select Linea,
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
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion],
                                                        DebeC$,
                                                        HaberC$,
                                                        DebeU$,
                                                        HaberU$
                                                From bcDocumentosDetalle 
                                                Where id_empresa = {0} And 
                                                IdDocumento = '{1}' ", IdEmpresa, tID.Text), "DocumentosDetalle")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("CuentaContable").ColumnEdit = riglueCC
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

            gvDetalleEntrada.Columns("RUC").Visible = False
            gvDetalleEntrada.Columns("Razon Social").Visible = False
            gvDetalleEntrada.Columns("Factura").Visible = False
            gvDetalleEntrada.Columns("Sub Total").Visible = False
            gvDetalleEntrada.Columns("Fecha Emision").Visible = False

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

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        Dim dt As New DataSet
        Dim ds As New DataSet

        If e.Column.FieldName.ToString = "CuentaContable" Then
            ds = objnFG.Consultas(String.Format("Select Descripcion,
                                                        ER,
                                                        Cuenta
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
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Ingreso: " & tID.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("RUC"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Razon Social"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Factura"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Emision"), Format(deFecha.EditValue, "yyyy/MM/dd"))
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdRetencion"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Numero Retencion"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            Dim AjusteC As Double
            Dim AjusteD As Double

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
                        objeD.Transaccion = True
                        objeD.Beneficiario = ""
                        objeD.IdProveedor = 0
                        objeD.IdEncargado = 0
                        objeD.Encargado = ""
                        objeD.CajaChica = False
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
                        objeD.Encargado = ""
                        objeD.IdEncargado = 0
                        objeD.CajaChica = False

                        objeDD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                        objeDD.Documento = gvDetalleEntrada.GetFocusedRowCellValue("Documento")

                        objeDD.RUC = gvDetalleEntrada.GetFocusedRowCellValue("RUC")
                        objeDD.RazonSocial = gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")
                        objeDD.Factura = gvDetalleEntrada.GetFocusedRowCellValue("Factura")
                        objeDD.SubTotal = gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")
                        objeDD.FechaEmision = gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))

                        objeDD.CuentaC = gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable")
                        objeDD.NombreCuenta = gvDetalleEntrada.GetFocusedRowCellValue("NombreCuenta")
                        objeDD.IdCentroCosto = gvDetalleEntrada.GetFocusedRowCellValue("IdCentroCosto")

                        If gvDetalleEntrada.GetFocusedRowCellValue("Linea") > 0 Then
                            Select Case ColumnaModificad
                                Case "DebeC$"
                                    objeDD.DebeC = gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeC$")) / Val(tTC.EditValue)), 2, MidpointRounding.AwayFromZero)
                                    objeDD.HaberU = 0
                                Case "HaberC$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$"))
                                    objeDD.DebeU = 0
                                    objeDD.HaberU = Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberC$")) / Val(tTC.EditValue)), 2, MidpointRounding.AwayFromZero)
                                Case "DebeU$"
                                    objeDD.DebeC = Math.Round((gvDetalleEntrada.GetFocusedRowCellValue("DebeU$") * Val(tTC.EditValue)), 2, MidpointRounding.AwayFromZero)
                                    objeDD.HaberC = 0
                                    objeDD.DebeU = Val(gvDetalleEntrada.GetFocusedRowCellValue("DebeU$"))
                                    objeDD.HaberU = 0
                                Case "HaberU$"
                                    objeDD.DebeC = 0
                                    objeDD.HaberC = Math.Round((Val(gvDetalleEntrada.GetFocusedRowCellValue("HaberU$")) * Val(tTC.EditValue)), 2, MidpointRounding.AwayFromZero)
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
                        'objnFG.EjecutarComando(String.Format("Execute spCuadrarDetalleAsiento {0},'{1}',{2},{3}", IdEmpresa, tID.Text, 0, 3))
                        AjusteC = CompensarDescuadre(IdEmpresa, tID.Text, glueCuentasBancos.GetSelectedDataRow("CuentaContable"), True)
                        If AjusteC > 0 Then
                            tMC.EditValue = AjusteC
                        End If
                        AjusteD = CompensarDescuadreDolares(IdEmpresa, tID.Text, glueCuentasBancos.GetSelectedDataRow("CuentaContable"), True)
                        If AjusteD > 0 Then
                            tMontoD.EditValue = AjusteD
                        End If

                        CargarDetalle(tID.Text)
                        CargarAuxiliares()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                    CargarDetalle(tID.Text)
                End Try
            Else
                objnFG.EjecutarComando(String.Format("UPDATE bcDocumentosDetalle
                                                      SET
                                                            RUC = '{5}',
                                                            [Razon Social] = '{6}',
                                                            Factura = '{7}',
                                                            [Sub Total] = {8},
                                                            [Fecha Emision] = '{9}',
                                                            IdRetencion = {10},
                                                            [Numero Retencion] = '{11}'
                                                      WHERE id_empresa = {0} And
                                                      IdDocumento = '{1}' And
                                                      IdBanco = {2} And
                                                      IdCuenta = {3} And
                                                      Linea = {4};", IdEmpresa,
                                                                     tID.EditValue,
                                                                     nIdBanco,
                                                                     nIdCuenta,
                                                                     gvDetalleEntrada.GetFocusedRowCellValue("Linea"),
                                                                     gvDetalleEntrada.GetFocusedRowCellValue("RUC"),
                                                                     gvDetalleEntrada.GetFocusedRowCellValue("Razon Social"),
                                                                     gvDetalleEntrada.GetFocusedRowCellValue("Factura"),
                                                                     gvDetalleEntrada.GetFocusedRowCellValue("Sub Total"),
                                                                     gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision"),
                                                                     IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")),
                                                                     IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))))
                CargarDetalle(tID.Text)
                CargarAuxiliares()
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
        ElseIf UtilizaCC And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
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
            ElseIf (Val(tMC.EditValue) < 0 And Val(tMontoD.EditValue) > 0) Or (Val(tMontoD.EditValue) < 0 And Val(tMC.EditValue) > 0) Then
                MsgBox("El valor del monto en Córdobas y su equivalente en dólares debe ser mayor que 0, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tMC.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
            ElseIf Val(tMC.EditValue) = 0 And Val(tMontoD.EditValue) = 0 Then
                Validar = False
                MsgBox("No se puede grabar el detalle de la transacción porque los valores están en cero, por favor verifique", vbOKOnly, "Advertencia")
                tMC.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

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
        deFecha.Select()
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
        tNoDocumento.Text = gvRegistros.GetFocusedRowCellValue("Numero Referencia")
        tMC.EditValue = gvRegistros.GetFocusedRowCellValue("MontoC$")
        tMontoD.EditValue = gvRegistros.GetFocusedRowCellValue("MontoU$")
        tNoDocumento.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")

        CargarDetalle(tID.Text)
    End Sub

    Private Sub glueProveedor_Enter(sender As Object, e As EventArgs) Handles glueTM.Enter
        CargarAuxiliares()
    End Sub


    Private Sub sbTipoMov_Click(sender As Object, e As EventArgs)
        CargarAuxiliares()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub ActualizarMaestro()
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
    End Sub

    Private Sub deFechaFactura_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        If ceME.Checked Then
            tMC.EditValue = Math.Round((Val(tMontoD.EditValue) * Val(tTC.EditValue)), 2, MidpointRounding.AwayFromZero)
        Else
            tMontoD.EditValue = Math.Round((Val(tMC.EditValue) / Val(tTC.EditValue)), 2, MidpointRounding.AwayFromZero)
        End If
        If tID.EditValue <> vbNullString And tID.EditValue <> "" Then
            If ValidarMontoDocumentoBanco() Then
                MsgBox("Se ha actualizado el detalle de la cuenta asociada al Banco por el cambio de fecha, por favor verifique el resto del asiento", vbOKOnly, "Advertencia")
            End If
        End If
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
        tTC.EditValue = BuscarTC()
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

    Private Sub sbRegresar_Click(sender As Object, e As EventArgs)
        Dim Msj As String = vbNullString
        If ComprobanteCuadrado(Msj) Then
            MsgBox(Msj, MsgBoxStyle.OkOnly, "Notificación")
            Habilitar(True)
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAP()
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
            tMontoD.EditValue = Val(tMC.EditValue) / Val(tTC.EditValue)
        End If
    End Sub

    Private Sub tMontoD_EditValueChanged(sender As Object, e As EventArgs) Handles tMontoD.EditValueChanged
        If ceME.Checked = True Then
            tMC.EditValue = Val(tMontoD.EditValue) * Val(tTC.EditValue)
        End If
    End Sub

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

    Private Function ValidarMontoDocumentoBanco() As Boolean
        If Val(tMC.EditValue) = 0 And Val(tMontoD.EditValue) = 0 Then
            Return False
        End If

        If tTC.EditValue = 0 Then
            MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
            'ValidarMontoDocumentoBanco = False
            Return False
        Else
            Try
                Dim ds As New DataSet

                If ceME.Checked = True And Val(tMC.EditValue) = 0 Then
                    tMC.EditValue = Val(tMontoD.EditValue) * Val(tTC.EditValue)
                ElseIf ceME.Checked = False And Val(tMontoD.EditValue) = 0 Then
                    tMontoD.EditValue = Val(tMC.EditValue) / Val(tTC.EditValue)
                End If

                If Validar() = True Then
                    ds = objnFG.Consultas(String.Format("  If Exists(Select IdDocumento From bcDocumentos Where id_empresa = {0} And
                                                                IdBanco = {1} And IdCuenta = {2} And 
                                                                IdDocumento = '{3}') 
                                                            Begin 
                                                                If Not Exists(
                                                                    Select COALESCE(Linea,0) From bcDocumentosDetalle Where id_empresa = {0} And
                                                                    IdBanco = {1} And IdCuenta = {2} And IdDocumento = '{3}' And CuentaContable = '{4}'
                                                                )
                                                                Begin
                                                                    Select 0;
                                                                End
                                                                Else
                                                                Begin
                                                                    Select COALESCE(Linea,0) From bcDocumentosDetalle Where id_empresa = {0} And
                                                                    IdBanco = {1} And IdCuenta = {2} And IdDocumento = '{3}' And CuentaContable = '{4}';  
                                                                End
                                                            End
                                                            Else
                                                            Begin
                                                                Select 0;
                                                            End", IdEmpresa,
                                                         glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                         glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                         tID.Text,
                                                         glueCuentasBancos.GetSelectedDataRow("CuentaContable")), "VD")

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
                    objeD.Transaccion = True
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
                    objeD.Uc = Usuario
                    objeD.Um = Usuario
                    objeD.Encargado = ""
                    objeD.IdEncargado = 0
                    objeD.CajaChica = False

                    objeDD.Linea = ds.Tables(0).Rows(0).Item(0)
                    objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                    objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                    objeDD.IdCentroCosto = IIf(UtilizaCC, glueCuentasBancos.GetSelectedDataRow("IdCentroCosto"), 0)
                    objeDD.DebeC = Math.Round(Val(tMC.EditValue), 2, MidpointRounding.AwayFromZero)
                    objeDD.DebeU = Math.Round(Val(tMontoD.EditValue), 2, MidpointRounding.AwayFromZero)
                    objeDD.HaberC = 0
                    objeDD.HaberU = 0

                    objeDD.Documento = tID.Text
                    objeDD.RUC = ""
                    objeDD.RazonSocial = ""
                    objeDD.Factura = ""
                    objeDD.SubTotal = 0
                    objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                    If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                        objeDD.NumeroRetencion = String.Empty
                    Else
                        objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                    End If

                    objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                    objnD.acDocumentos(objeD, objeDD)
                    tID.Text = objeD.IdDocumento
                    CargarDetalle(tID.Text)
                    CargarAuxiliares()
                    gcDetalle.Enabled = True
                End If
                ValidarMontoDocumentoBanco = True
            Catch ex As Exception
                MsgBox(ex.Message)
                CargarDetalle(tID.Text)
                ValidarMontoDocumentoBanco = False
            End Try
        End If
    End Function

    Private Sub tMC_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles tMC.Validating
        If ValidarMontoDocumentoBanco() = False Then
            e.Cancel = False
            tNoDocumento.Select()
        Else
            e.Cancel = False
        End If
    End Sub

    Private Sub tMontoD_Validating(sender As Object, e As CancelEventArgs) Handles tMontoD.Validating
        If ValidarMontoDocumentoBanco() = False Then
            e.Cancel = False
            tTC.Select()
        Else
            e.Cancel = False
        End If
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Function VerificaReferencia() As Boolean
        Dim ds As New DataSet

        Try
            If Val(tTC.EditValue) = 0 Then
                Return False
            Else
                ds = objnFG.Consultas(String.Format("If Exists(
                                                        Select NoDocumento From bcDocumentos 
                                                        Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2}
                                                        And NoDocumento = '{3}'
                                                    )
                                                    Begin
                                                        Select 1
                                                    End
                                                    Else
                                                    Begin
                                                        Select 0
                                                    End;", IdEmpresa,
                                                    glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                    glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                    tNoDocumento.EditValue), "BuscaRef")
                Return ds.Tables(0).Rows(0).Item(0)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub tNoDocumento_Validating(sender As Object, e As CancelEventArgs) Handles tNoDocumento.Validating
        If VerificaReferencia() And (tID.Text = vbNullString Or tID.Text = "") Then
            MsgBox("El Documento o Referencia de la Transacción ya existe en el sistema, por favo verifique", vbOKOnly, "Advertencia")
            e.Cancel = True
        Else
            e.Cancel = False
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    ModuloAccesado = 3
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    'CargarAP()
                    Habilitar(True)
                    ActualizarAP()
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    xtcPestañas.SelectedTabPageIndex = 1
                    deFecha.EditValue = Now
                    deFecha.Select()
                    tEmpresa.Text = IdEmpresa
                    teRazonSocial.Text = RazonSocial
                    tID.Text = ""
                    Crear = True
                    CargarDetalle(tID.Text)
                    deFecha.Enabled = True
                    ceME.Checked = False
                    glueCuentasBancos.Focus()
                Case "Imprimir"
                    Try
                        Dim ds As New DataSet

                        ds = objnFG.Consultas(String.Format("Select * From dbo.fImprimirBancosIngresos({0},'{1}','{2}','{3}');",
                                        IdEmpresa, Fi, Ff, gvRegistros.GetFocusedRowCellValue("IdDocumento")), "Ingresos")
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
                                'Informe.xlPeriodo.Text = String.Format("Período del: " & Fi.ToString & " Al: " & Ff.ToString)
                                Informe.xlTitulo.Text = "LISTADO DE DOCUMENTOS POR INGRESOS BANCARIOS"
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
                    Dim ds As New DataSet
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
                                objnFG.EjecutarComando(String.Format("  DECLARE @Ingreso        Bit;

                                                        SELECT	@Ingreso = COALESCE(bd.Transaccion,0)
					                                    FROM bcDocumentos AS bd
					                                    WHERE bd.id_empresa = {0} AND
					                                    bd.IdDocumento = '{3}';

                                                        If @Ingreso = 1
                                                        Begin
                                                            Update caSalidasBancos
                                                            Set
                                                                IdDocumentoBanco = ''
                                                            Where id_empresa = {0} And
                                                            IdDocumentoBanco = '{3}'
                                                        End;
                                                        
                                                        Delete From bcDocumentosDetalle 
                                                        Where id_empresa = {0} And IdDocumento = '{3}'; 

                                                        Delete From bcDocumentos 
                                                        Where id_empresa = {0} And IdBanco = {1} And
                                                        IdCuenta = {2} And IdDocumento = '{3}';

                                                        ",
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
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarAuxiliares()
                Case "Guardar"
                    Dim ds As New DataSet
                    If tID.Text <> vbNullString Then
                        ds = objnFG.Consultas(String.Format("Select  COALESCE(Sum(DebeC$),0), 
                                                                     COALESCE(Sum(HaberC$),0)
                                                            From bcDocumentosDetalle 
                                                            Where IdDocumento = '{0}' And id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
                        If ds.Tables(0).Rows(0).Item(0) = 0 And ds.Tables(0).Rows(0).Item(1) = 0 Then
                            MsgBox("No se puede guardar ni contabilizar este Ingreso porque los valores on iguales a 0, por favor verifique o cargue el detalle", vbOKOnly, "Advertencia")
                            Exit Sub
                        ElseIf ds.Tables(0).Rows(0).Item(0) < 0 Or ds.Tables(0).Rows(0).Item(1) < 0 Then
                            MsgBox("No se puede guardar ni contabilizar este Ingreso porque los valores son menores que 0, por favor verifique y corrija", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                            Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                            If MsgBox("El Documento esta cuadrado, a continuación se va a contabilizar, ¿Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                                objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'", IdEmpresa, tID.EditValue, Fecha, tDescripcion.Text, Usuario))
                                Habilitar(True)
                                Limpiar()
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
                    If tTC.EditValue = 0 Then
                        MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
                    Else
                        Try
                            If ceME.Checked = True And Val(tMC.EditValue) = 0 Then
                                tMC.EditValue = Val(tMontoD.EditValue) * Val(tTC.EditValue)
                            ElseIf ceME.Checked = False And Val(tMontoD.EditValue) = 0 Then
                                tMontoD.EditValue = Val(tMC.EditValue) / Val(tTC.EditValue)
                            End If

                            If Validar() = True Then
                                objnFG.EjecutarComando(String.Format("  
                                                            If Exists(
                                                                Select IdDocumento From bcDocumentos Where id_empresa = {0} And
                                                                IdBanco = {1} And IdCuenta = {2} And 
                                                                IdDocumento = '{3}'
                                                            ) 
                                                            Begin 
                                                                Delete From bcDocumentosDetalle Where id_empresa = {0} And
                                                                IdBanco = {1} And IdCuenta = {2} And IdDocumento = '{3}' And
                                                                CuentaContable = '{4}';  
                                                            End", IdEmpresa,
                                                         glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                         glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                         tID.Text,
                                                         glueCuentasBancos.GetSelectedDataRow("CuentaContable")))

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
                                objeD.Transaccion = True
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
                                objeD.Uc = Usuario
                                objeD.Um = Usuario
                                objeD.Encargado = ""
                                objeD.IdEncargado = 0
                                objeD.CajaChica = False

                                objeDD.Linea = 0
                                objeDD.CuentaC = glueCuentasBancos.GetSelectedDataRow("CuentaContable")
                                objeDD.NombreCuenta = glueCuentasBancos.GetSelectedDataRow("Descripcion")
                                objeDD.IdCentroCosto = IIf(UtilizaCC, glueCuentasBancos.GetSelectedDataRow("IdCentroCosto"), 0)
                                objeDD.DebeC = Math.Round(Val(tMC.EditValue), 2, MidpointRounding.AwayFromZero)
                                objeDD.DebeU = Math.Round(Val(tMontoD.EditValue), 2, MidpointRounding.AwayFromZero)
                                objeDD.HaberC = 0
                                objeDD.HaberU = 0

                                objeDD.Documento = tID.Text
                                objeDD.RUC = ""
                                objeDD.RazonSocial = ""
                                objeDD.Factura = ""
                                objeDD.SubTotal = 0
                                objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                                objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                                If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                                    objeDD.NumeroRetencion = String.Empty
                                Else
                                    objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                                End If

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
                Case "Remover Detalle"
                    If gvDetalleEntrada.GetFocusedRowCellValue("Contabilizado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Anulado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Conciliado") = False Then
                        Try
                            If gvDetalleEntrada.GetFocusedRowCellValue("Linea") Is Nothing Then
                                MsgBox("No hay registro seleccionado o se han eliminado todos los detalles", vbReadOnly, "Advertencia")
                                Exit Sub
                            End If
                            If MsgBox("¿Esta seguro que desea eliminar este detalle?", vbYesNo, "Por favor elija una opción") = vbYes Then
                                objnFG.EjecutarComando(String.Format("Delete From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}' And Linea = {2}",
                                                         IdEmpresa, tID.EditValue, gvDetalleEntrada.GetFocusedRowCellValue("Linea")))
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
                Case "Regresar"
                    Habilitar(True)
                    xtcPestañas.SelectedTabPageIndex = 0
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class