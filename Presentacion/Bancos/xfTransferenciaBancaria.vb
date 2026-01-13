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

Public Class xfTransferenciaBancaria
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

    Dim nIdBancoD As Integer
    Dim nIdCuentaD As Integer
    Dim sNoCuentaD As String
    Dim sBancoD As String
    Dim Fi As String
    Dim Ff As String


    Private Sub CargarAP()
        Try
            ModuloAccesado = 3
            CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
                        Q1.NoCuentaD,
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
                        Q1.IdBancoD,
                        Q1.IdCuenta,
                        Q2.[Nombre de Cuenta] As [Cuenta Origen],
                        --Q1.IdTipoDocumento,
                        Q1.IdCuentaD,
                        Q3.[Nombre de Cuenta] As [Cuenta Destino],
                        Q1.Fecha,
                        Q1.IdFactura,
                        Q1.TCParalelo,
                        Q1.FechaAnulacion,
                        Q1.uc,
                        Q1.um,
                        Q1.fc,
                        Q1.fm
                From bcDocumentos As Q1 
                Inner Join bcBancosDetalles As Q2 On 
                    Q1.id_empresa = Q2.id_empresa And 
                    Q1.IdBanco = Q2.IdBanco And 
                    Q1.IdCuenta = Q2.IdCuenta And 
                    Q1.NoCuenta = Q2.NoCuenta
                Inner Join bcBancosDetalles As Q3 On 
                    Q1.id_empresa = Q3.id_empresa And 
                    Q1.IdBancoD = Q3.IdBanco And 
                    Q1.IdCuentaD = Q3.IdCuenta And 
                    Q1.NoCuentaD = Q3.NoCuenta
                Where Q1.Fecha >= '{0}' And 
                Q1.Fecha <= '{1}' And 
                Q1.id_empresa = {2} And 
                Q1.IdTipoDocumento = 6 And 
                Q1.Transaccion = 1 
                Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Transacciones")
            If dsm.Tables("Transacciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  IdBanco,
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
                                                                    Coalesce([Numero Retencion],'') As [Numero Retencion],
                                                                    DebeC$,
                                                                    DebeU$,
                                                                    HaberC$,    
                                                                    HaberU$
                                                                    --Coalesce(IdRetencion,0) As IdRetencion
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

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfTransferenciaBancaria_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()

        With Me.glueCBD.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCBO.Properties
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
                                                Inner Join bcBancos As Q2 ON Q1.id_empresa = Q2.id_empresa
                                                    And Q1.IdBanco = Q2.IdBanco 
                                                Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = {0}
                                                Where Q1.Activa = 1 And Q1.id_empresa = {0}", IdEmpresa), "CuentasBancos")
            gluevCBO.Columns.Clear()
            glueCBO.Properties.DataSource = ds.Tables(0)
            glueCBO.Properties.ValueMember = "NoCuenta"
            glueCBO.Properties.DisplayMember = "Nombre de Cuenta"
            gluevCBO.OptionsView.ColumnAutoWidth = False
            gluevCBO.BestFitColumns()
            glueCBO.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdTipoDocumento,Descripcion,Activo,Ingreso From bcTipoDocumento" &
                                  " Where id_empresa = {0} And IdTipoDocumento = 6 And Ingreso = 0", IdEmpresa), "TipoDocumentos")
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

    Public Sub CargarCuentaDestino()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
                                                        Q2.[Nombre Banco],
                                                        Q1.IdCuenta,
                                                        Q1.NoCuenta,
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion,
                                                        Q1.ME 
                                                From bcBancosDetalles As Q1 
                                                Inner Join bcBancos As Q2 ON Q1.id_empresa = Q2.id_empresa
                                                    And Q1.IdBanco = Q2.IdBanco 
                                                Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = {0}
                                                Where Q1.Activa = 1
                                                And Q1.id_empresa = {0} And Q1.NoCuenta <> '{1}'", IdEmpresa, glueCBO.EditValue), "CuentasBancos")
            gluevCBD.Columns.Clear()
            glueCBD.Properties.DataSource = ds.Tables(0)
            glueCBD.Properties.ValueMember = "NoCuenta"
            glueCBD.Properties.DisplayMember = "Nombre de Cuenta"
            gluevCBD.OptionsView.ColumnAutoWidth = False
            gluevCBD.BestFitColumns()
            glueCBD.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
            tEmpresa.Text = IdEmpresa
            teRazonSocial.Text = RazonSocial
            tID.Text = ""
            Crear = True
            CargarDetalle(tID.Text)
            deFecha.Enabled = True
            ceME.Checked = False
            tMontoD.EditValue = "0.00"
            tMC.EditValue = "0.00"
            glueTM.EditValue = 6
            glueTM.ReadOnly = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Now
            glueTM.EditValue = -1
            tNoDocumento.Text = String.Empty
            tDescripcion.Text = String.Empty
            tTC.Text = String.Empty
            tTCP.Text = String.Empty
            tMC.Text = String.Empty
            tMontoD.Text = String.Empty
            tMontoD.EditValue = "0.00"
            tMC.EditValue = "0.00"
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueCBO.EditValue = -1
            glueCBD.EditValue = -1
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
                                                        --Coalesce(IdRetencion,0) As IdRetencion,
                                                        DebeC$,
                                                        HaberC$,
                                                        DebeU$,
                                                        HaberU$,
                                                        Coalesce(IdRetencion,0) As IdRetencion,
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion]
                                                From bcDocumentosDetalle 
                                                Where id_empresa = {0} And IdDocumento = '{1}' ", IdEmpresa, tID.Text), "DocumentosDetalle")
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
            gvDetalleEntrada.Columns("Numero Retencion").Visible = True
            gvDetalleEntrada.Columns("Numero Retencion").Width = 150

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

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Dim ds As New DataSet
        If tID.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("Select     Case When Sum(DebeC$) Is Null Then 0 Else Sum(DebeC$) End,
                                                            Case When Sum(HaberC$) Is Null Then 0 Else Sum(HaberC$) End 
                                                From bcDocumentosDetalle
                                                Where IdDocumento = '{0}' And id_empresa = {1}", tID.Text, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                If MsgBox("El Documento esta cuadrado, a continuación se va a contabilizar, ¿Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                    objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'", IdEmpresa, tID.EditValue, Fecha, tDescripcion.Text, Usuario))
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
            ds = objnFG.Consultas(String.Format("Select Descripcion, ER From cCatalogoContable Where Cuenta = '{0}' And id_empresa = {1}", gvDetalleEntrada.GetFocusedRowCellValue("CuentaContable"), IdEmpresa), "Consulta")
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
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Transferencia: " & tID.EditValue)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("RUC"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Razon Social"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Factura"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Emision"), Format(deFecha.EditValue, "yyyy/MM/dd"))
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Numero Retencion"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdRetencion"), 0)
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
            If Validar() Then
                If gvDetalleEntrada.GetFocusedRowCellValue("Linea") <> 1 Then
                    Try
                        If Validar() Then
                            objeD.IdEmpresa = IdEmpresa
                            objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                            objeD.IdBanco = glueCBO.GetSelectedDataRow("IdBanco")
                            objeD.IdCuenta = glueCBO.GetSelectedDataRow("IdCuenta")
                            objeD.NoCuenta = glueCBO.GetSelectedDataRow("NoCuenta")
                            objeD.IdBancoD = glueCBD.GetSelectedDataRow("IdBanco")
                            objeD.IdCuentaD = glueCBD.GetSelectedDataRow("IdCuenta")
                            objeD.NoCuentaD = glueCBD.GetSelectedDataRow("NoCuenta")
                            objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                            objeD.IdTipoMovimiento = glueTM.EditValue
                            objeD.Banco = glueCBO.GetSelectedDataRow("Nombre Banco")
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
                            objeD.TC = Val(tTC.EditValue)
                            objeD.TCP = Val(tTCP.EditValue)
                            objeD.MontoLetras = ""
                            objeD.Contabilizado = False
                            objeD.AsientoContable = ""
                            objeD.Conciliado = False
                            objeD.FechaConciliacion = ""
                            objeD.Anulado = False
                            objeD.Comentario = ""
                            objeD.Uc = Usuario
                            objeD.Um = Usuario

                            objeDD.Linea = gvDetalleEntrada.GetFocusedRowCellValue("Linea")
                            objeDD.Documento = gvDetalleEntrada.GetFocusedRowCellValue("Documento")

                            objeDD.RUC = gvDetalleEntrada.GetFocusedRowCellValue("RUC")
                            objeDD.RazonSocial = gvDetalleEntrada.GetFocusedRowCellValue("Razon Social")
                            objeDD.Factura = gvDetalleEntrada.GetFocusedRowCellValue("Factura")
                            objeDD.SubTotal = gvDetalleEntrada.GetFocusedRowCellValue("Sub Total")
                            objeDD.FechaEmision = gvDetalleEntrada.GetFocusedRowCellValue("Fecha Emision")
                            objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                            If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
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
                            objnD.spbcTransferencia(objeD, objeDD)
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

        If Not Validar() Then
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
            If glueCBO.EditValue.ToString = "-1" Then
                MsgBox("Debe seleccionar la Cuenta de Banco Origen para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCBO.Focus()
            ElseIf glueCBD.EditValue.ToString = "-1" Then
                MsgBox("Debe seleccionar la Cuenta de Banco Destino para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCBD.Focus()
            ElseIf tDescripcion.Text = "" Or tDescripcion.Text = vbNullString Then
                MsgBox("El Concepto del ingreso no debe ser vacío, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                tDescripcion.Focus()
            ElseIf Val(tTC.EditValue) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbOKOnly, "Advertencia")
                Validar = False
                tTC.Focus()
            ElseIf Val(tMC.EditValue) <= 0 Or Val(tMontoD.EditValue) <= 0 Then
                MsgBox("El valor del monto en Córdobas y su equivalente en dólares debe ser mayor que 0, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                tMC.Focus()
            ElseIf tNoDocumento.EditValue = "" Or tNoDocumento.EditValue = vbNullString Then
                MsgBox("Debe ingresar un # de Referencia para la Transacción, por favor verifique", vbOKOnly, "Advertencia")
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
        CargarDetalle(tID.Text)
        glueCBO.EditValue = gvRegistros.GetFocusedRowCellValue("NoCuenta")
        glueCBD.EditValue = gvRegistros.GetFocusedRowCellValue("NoCuentaD")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        glueTM.EditValue = gvRegistros.GetFocusedRowCellValue("IdTipoDocumento")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
        tTC.EditValue = gvRegistros.GetFocusedRowCellValue("TC")
        tTCP.EditValue = gvRegistros.GetFocusedRowCellValue("TCParalelo")
        ceME.Checked = IIf(gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas", False, True)
        If ceME.Checked Then
            tMontoD.Enabled = True
            tMC.Enabled = False
        Else
            tMontoD.Enabled = False
            tMC.Enabled = True
        End If
        tNoDocumento.Text = gvRegistros.GetFocusedRowCellValue("Numero Referencia")
        tMC.Text = gvRegistros.GetFocusedRowCellValue("MontoC$")
        tMontoD.Text = gvRegistros.GetFocusedRowCellValue("MontoU$")
        tNoDocumento.Text = gvRegistros.GetFocusedRowCellValue("NoDocumento")
    End Sub

    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
        If gvDetalleEntrada.GetFocusedRowCellValue("Contabilizado") = False Or gvDetalleEntrada.GetFocusedRowCellValue("Anulado") = False _
            Or gvDetalleEntrada.GetFocusedRowCellValue("Conciliado") = False Then
            Try
                If MsgBox("¿Esta seguro que desea eliminar este detalle?", vbYesNo, "Por favor elija una opción") = vbYes Then
                    objnFG.EjecutarComando(String.Format("Delete From bcDocumentosDetalle Where id_empresa = {0} And 
                                                          /*IdBanco = {1} And IdCuenta = {2} And*/ IdDocumento = '{3}' And Linea = '{4}'",
                                                         IdEmpresa, gvDetalleEntrada.GetFocusedRowCellValue("IdBanco"), gvDetalleEntrada.GetFocusedRowCellValue("IdCuenta"), tID.Text,
                                                         gvDetalleEntrada.GetFocusedRowCellValue("Linea")))
                    CargarDetalle(tID.Text)
                Else
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else
            acMensajes.Show(Me, "Nuevo Mensaje", "No es posible eliminar este detalle pues el Documento ya fue Contabilizado, Anulado o Conciliado")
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

    Private Sub deFechaFactura_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = Val(tTC.EditValue)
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

    Private Sub sbAplicar_Click(sender As Object, e As EventArgs) Handles sbAplicar.Click
        If tTC.EditValue = 0 Then
            MsgBox("Por favor cargue la Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
        Else
            Try
                If Validar() = True Then
                    Dim ds As New DataSet

                    objnFG.EjecutarComando(String.Format("If Exists(Select  IdDocumento From bcDocumentos Where id_empresa = {0} And
                                                                            IdDocumento = '{1}') 
                                                          Begin 
                                                            Delete From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}';  
                                                          End", IdEmpresa, tID.Text))
                    objeD.IdEmpresa = IdEmpresa
                    objeD.IdDocumento = IIf(tID.Text = vbNullString, "", tID.Text)
                    objeD.IdBanco = glueCBO.GetSelectedDataRow("IdBanco")
                    objeD.IdCuenta = glueCBO.GetSelectedDataRow("IdCuenta")
                    objeD.NoCuenta = glueCBO.GetSelectedDataRow("NoCuenta")
                    objeD.IdBancoD = glueCBD.GetSelectedDataRow("IdBanco")
                    objeD.IdCuentaD = glueCBD.GetSelectedDataRow("IdCuenta")
                    objeD.NoCuentaD = glueCBD.GetSelectedDataRow("NoCuenta")
                    objeD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    objeD.IdTipoMovimiento = glueTM.EditValue
                    objeD.Banco = glueCBO.GetSelectedDataRow("Nombre Banco")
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
                    objeD.TC = Val(tTC.EditValue)
                    objeD.TCP = Val(tTCP.EditValue)
                    objeD.MontoLetras = ""
                    objeD.Contabilizado = False
                    objeD.AsientoContable = ""
                    objeD.Conciliado = False
                    objeD.FechaConciliacion = ""
                    objeD.Anulado = False
                    objeD.Comentario = ""
                    objeD.Uc = Usuario
                    objeD.Um = Usuario
                    objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                    If (Val(tTCP.EditValue) < Val(tTC.EditValue) And ceMEO.Checked) Or (Val(tTCP.EditValue) > Val(tTC.EditValue) And ceMEO.Checked = False) Then
                        ds = objnFG.Consultas(String.Format("Select Q1.Cuenta,
                                                                    Q2.Descripcion 
                                                            From mseConfiguracion As Q1 
                                                            Inner Join cCatalogoContable As Q2 On 
                                                                Q1.Cuenta = Q2.Cuenta And 
                                                                Q1.id_empresa = Q2.id_empresa 
                                                            Where Q1.id_empresa = {0} and Q1.Id = {1}", IdEmpresa, 10), "BuscarCuenta")

                        If ds.Tables(0).Rows.Count = 0 Then
                            MsgBox("Debe agregar la Cuenta Contable de las pérdidas por diferencias cambiarias para poder continuar, vaya a Contabilidad - Pestaña: Configuración, Opción: Configuración", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    ElseIf (Val(tTCP.EditValue) > Val(tTC.EditValue) And ceMEO.Checked) Or (Val(tTCP.EditValue) < Val(tTC.EditValue) And ceMEO.Checked = False) Then
                        ds = objnFG.Consultas(String.Format("Select Q1.Cuenta,Q2.Descripcion 
                                                             From mseConfiguracion As Q1 
                                                             Inner Join cCatalogoContable As Q2 On 
                                                                Q1.Cuenta = Q2.Cuenta And 
                                                                Q1.id_empresa = Q2.id_empresa 
                                                             Where Q1.id_empresa = {0} and Q1.Id = {1}", IdEmpresa, 11), "BuscarCuenta")

                        If ds.Tables(0).Rows.Count = 0 Then
                            MsgBox("Debe agregar la Cuenta Contable de las ganancias por diferencias cambiarias para poder continuar, vaya a Contabilidad - Pestaña: Configuración, Opción: Configuración", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If

                    If (ceMEO.Checked = False And ceMED.Checked) Then
                        'Transferencia con Origen Córdobas y Destino Dólares
                        objeDD.Linea = 0
                        objeDD.CuentaC = glueCBO.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCBO.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = 0
                        objeDD.DebeU = 0
                        objeDD.HaberC = Val(tMC.EditValue)
                        objeDD.HaberU = Math.Round((Val(tMC.EditValue) / Val(tTC.EditValue)), 2)
                        objeDD.Documento = tID.Text

                        objeDD.RUC = ""
                        objeDD.RazonSocial = ""
                        objeDD.Factura = ""
                        objeDD.SubTotal = 0
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objnD.spbcTransferencia(objeD, objeDD)
                        tID.Text = objeD.IdDocumento


                        If Val(tTC.EditValue) <> Val(tTCP.EditValue) Then
                            objeDD.Linea = 0
                            objeDD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                            objeDD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                            objeDD.IdCentroCosto = 0
                            objeDD.DebeC = Val(tMC.EditValue) - Math.Round((Val(tMontoD.EditValue) * Val(tTC.EditValue)), 2)
                            objeDD.DebeU = Math.Round((Val(tMC.EditValue) / Val(tTC.EditValue)), 2) - Val(tMontoD.EditValue)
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
                                objeDD.NumeroRetencion = ""
                            Else
                                objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                            End If

                            objnD.spbcTransferencia(objeD, objeDD)
                        End If

                        objeDD.Linea = 0
                        objeDD.CuentaC = glueCBD.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCBD.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = Math.Round((Val(tMontoD.EditValue) * Val(tTC.EditValue)), 2)
                        objeDD.DebeU = Val(tMontoD.EditValue)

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
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objnD.spbcTransferencia(objeD, objeDD)
                    ElseIf (ceMEO.Checked And ceMED.Checked = False) Then
                        'Transferencia con Origen y Destino diferentes
                        objeDD.Linea = 0
                        objeDD.CuentaC = glueCBO.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCBO.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = 0
                        objeDD.DebeU = 0
                        If ceMEO.Checked Then
                            objeDD.HaberC = Math.Round((Val(tMontoD.EditValue) * Val(tTC.EditValue)), 2)
                            objeDD.HaberU = Val(tMontoD.EditValue)
                        Else
                            objeDD.HaberC = Math.Round((Val(tMontoD.EditValue) * Val(tTCP.EditValue)), 2)
                            objeDD.HaberU = Val(tMontoD.EditValue)
                        End If
                        objeDD.Documento = tID.Text

                        objeDD.RUC = ""
                        objeDD.RazonSocial = ""
                        objeDD.Factura = ""
                        objeDD.SubTotal = 0
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objnD.spbcTransferencia(objeD, objeDD)

                        If Val(tTC.EditValue) <> Val(tTCP.EditValue) Then
                            objeDD.Linea = 0
                            objeDD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                            objeDD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                            objeDD.IdCentroCosto = 0
                            If ceMEO.Checked Then
                                objeDD.DebeC = Math.Round((Val(tMontoD.EditValue) * Val(tTC.EditValue)), 2) - Math.Round((Val(tMontoD.EditValue) * Val(tTCP.EditValue)), 2)
                                objeDD.DebeU = Math.Round(((Val(tMontoD.EditValue) * Val(tTC.EditValue)) - (Val(tMontoD.EditValue) * Val(tTCP.EditValue))) / Val(tTC.EditValue), 2)
                            Else
                                objeDD.DebeC = Math.Round((Val(tMontoD.EditValue) * Val(tTCP.EditValue)), 2) - Math.Round((Val(tMontoD.EditValue) * Val(tTC.EditValue)), 2)
                                objeDD.DebeU = Math.Round(((Val(tMontoD.EditValue) * Val(tTCP.EditValue)) - (Val(tMontoD.EditValue) * Val(tTC.EditValue))) / Val(tTCP.EditValue), 2)
                            End If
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
                                objeDD.NumeroRetencion = ""
                            Else
                                objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                            End If

                            objnD.spbcTransferencia(objeD, objeDD)
                        End If

                        objeDD.Linea = 0
                        objeDD.CuentaC = glueCBD.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCBD.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        If ceMEO.Checked Then
                            objeDD.DebeC = Math.Round(Val(tMontoD.EditValue) * Val(tTCP.EditValue), 2)
                            objeDD.DebeU = Math.Round((Val(tMontoD.EditValue) * Val(tTCP.EditValue)) / Val(tTC.EditValue), 2)
                        Else
                            objeDD.DebeC = Math.Round(Val(tMontoD.EditValue) * Val(tTC.EditValue), 2)
                            objeDD.DebeU = Math.Round((Val(tMontoD.EditValue) * Val(tTC.EditValue)) / Val(tTCP.EditValue), 2)
                        End If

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
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objnD.spbcTransferencia(objeD, objeDD)
                    Else
                        objeDD.Linea = 0
                        objeDD.CuentaC = glueCBO.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCBO.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.DebeC = 0
                        objeDD.DebeU = 0
                        If ceME.Checked Then
                            objeDD.HaberC = Math.Round(Val(tMontoD.EditValue) * Val(tTC.EditValue), 2)
                            objeDD.HaberU = Val(tMontoD.EditValue)
                        Else
                            objeDD.HaberC = Val(tMC.EditValue)
                            objeDD.HaberU = Math.Round(Val(tMC.EditValue) / Val(tTC.EditValue), 2)
                        End If
                        objeDD.Documento = tID.Text

                        objeDD.RUC = ""
                        objeDD.RazonSocial = ""
                        objeDD.Factura = ""
                        objeDD.SubTotal = 0
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                        objnD.spbcTransferencia(objeD, objeDD)

                        objeDD.Linea = 0
                        objeDD.CuentaC = glueCBD.GetSelectedDataRow("CuentaContable")
                        objeDD.NombreCuenta = glueCBD.GetSelectedDataRow("Descripcion")
                        objeDD.IdCentroCosto = 0
                        objeDD.HaberC = 0
                        objeDD.HaberU = 0
                        If ceME.Checked Then
                            objeDD.DebeC = Math.Round(Val(tMontoD.EditValue) * Val(tTC.EditValue), 2)
                            objeDD.DebeU = Val(tMontoD.EditValue)
                        Else
                            objeDD.DebeC = Val(tMC.EditValue)
                            objeDD.DebeU = Math.Round(Val(tMC.EditValue) / Val(tTC.EditValue), 2)
                        End If
                        objeDD.Documento = tID.Text

                        objeDD.RUC = ""
                        objeDD.RazonSocial = ""
                        objeDD.Factura = ""
                        objeDD.SubTotal = 0
                        objeDD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDD.IdRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("IdRetencion"))
                        If gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                            objeDD.NumeroRetencion = ""
                        Else
                            objeDD.NumeroRetencion = IIf(IsDBNull(gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleEntrada.GetFocusedRowCellValue("Numero Retencion"))
                        End If

                        objeD.Moneda = IIf(ceME.Checked, "Dolares", "Cordobas")

                        objnD.spbcTransferencia(objeD, objeDD)
                    End If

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
        Else
            If MsgBox(Msj & "¿Desea finalizar la transacción en otro momento?", vbYesNo, "Advertencia") = vbNo Then
                Exit Sub
            End If
        End If
        Habilitar(True)
        Limpiar()
        xtcPestañas.SelectedTabPageIndex = 0
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub tMC_EditValueChanged(sender As Object, e As EventArgs) Handles tMC.EditValueChanged
        If ceME.Checked = False Then
            tMontoD.EditValue = Math.Round((Val(tMC.EditValue) / Val(tTCP.EditValue)), 6)
        End If
    End Sub

    Private Sub tMontoD_EditValueChanged(sender As Object, e As EventArgs) Handles tMontoD.EditValueChanged
        If ceME.Checked = True Then
            tMC.EditValue = Math.Round((Val(tMontoD.EditValue) * Val(tTCP.EditValue)), 2)
        End If
    End Sub

    Private Sub glueCuentasBancos_EditValueChanged(sender As Object, e As EventArgs) Handles glueCBO.EditValueChanged
        Try
            If glueCBO.EditValue <> "-1" Then
                nIdBanco = glueCBO.GetSelectedDataRow("IdBanco")
                nIdCuenta = glueCBO.GetSelectedDataRow("IdCuenta")
                sNoCuenta = glueCBO.GetSelectedDataRow("NoCuenta")
                sBanco = glueCBO.GetSelectedDataRow("Nombre Banco")
                ceMEO.Checked = glueCBO.GetSelectedDataRow("ME")

                CargarCuentaDestino()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCBD_EditValueChanged(sender As Object, e As EventArgs) Handles glueCBD.EditValueChanged
        Try
            If glueCBO.EditValue <> "-1" Then
                nIdBancoD = glueCBD.GetSelectedDataRow("IdBanco")
                nIdCuentaD = glueCBD.GetSelectedDataRow("IdCuenta")
                sNoCuentaD = glueCBD.GetSelectedDataRow("NoCuenta")
                sBancoD = glueCBD.GetSelectedDataRow("Nombre Banco")

                ceMED.Checked = glueCBD.GetSelectedDataRow("ME")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbBorrar_Click(sender As Object, e As EventArgs) Handles sbBorrar.Click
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
                objnFG.EjecutarComando(String.Format("  Delete From faComprasPagos Where id_empresa = {0} And IdDocumentoBanco = '{3}'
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

    Private Sub glueCBD_Popup(sender As Object, e As EventArgs) Handles glueCBD.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCBO_Popup(sender As Object, e As EventArgs) Handles glueCBO.Popup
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

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class