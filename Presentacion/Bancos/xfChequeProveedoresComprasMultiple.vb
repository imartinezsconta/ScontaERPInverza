Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports System.Drawing.Printing
Imports System.IO
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars.Docking2010

Public Class xfChequeProveedoresComprasMultiple
    Public Transaccion As Boolean
    Public RUC As String
    Public Factura As String
    Public FechaFactura As String
    Public SubTotalFactua As Double

    Dim objnFG As New nFuncionesGenerales
    Dim riglueCuenta As New Repository.RepositoryItemGridLookUpEdit
    Dim riglueCuentaD As New Repository.RepositoryItemGridLookUpEdit
    Dim ritDebeC As New Repository.RepositoryItemTextEdit
    Dim ritHaberC As New Repository.RepositoryItemTextEdit
    Dim ritDebeU As New Repository.RepositoryItemTextEdit
    Dim ritHaberU As New Repository.RepositoryItemTextEdit
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos
    Dim IdRet As Boolean = False

    Dim ColumnaModificad As String = String.Empty
    Dim bER As Boolean

    Public tipoDoc As String

    Private Sub xfChequeProveedoresComprasMultiple_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ModCheque = False
    End Sub

#Region "Numero_TextChanged"
    Private Sub tNumero_TextChanged(sender As Object, e As EventArgs) Handles tNumero.TextChanged
        If tNumero.Text <> vbNullString And tNumero.Text <> "0" Then
            Dim largo = Len(CStr(Format(CDbl(tNumero.Text), "#,###.00")))
            Dim decimales = Mid(CStr(Format(CDbl(tNumero.Text), "#,###.00")), largo - 2)
            tEnletras.Text = String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(tNumero.Text - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
        End If
    End Sub
#End Region

#Region "Cargar Auxiliares"
    Public Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT Cuenta,
                                                                            Descripcion,
                                                                            Transaccional 
                                                                 FROM cCatalogoContable 
                                                                 WHERE id_empresa = '{0}' 
                                                                 ORDER BY Cuenta", IdEmpresa), "CatalogoContable")
        riglueCuenta.View.Columns.Clear()
        riglueCuenta.DataSource = ds.Tables(0)
        riglueCuenta.ValueMember = "Cuenta"
        riglueCuenta.DisplayMember = "Cuenta"
        riglueCuenta.View.OptionsView.ColumnAutoWidth = False
        riglueCuenta.View.BestFitColumns()
        riglueCuenta.BestFitMode = BestFitMode.BestFitResizePopup

        riglueCuentaD.View.Columns.Clear()
        riglueCuentaD.DataSource = ds.Tables(0)
        riglueCuentaD.ValueMember = "Cuenta"
        riglueCuentaD.DisplayMember = "Descripcion"
        riglueCuentaD.View.OptionsView.ColumnAutoWidth = False
        riglueCuentaD.View.BestFitColumns()
        riglueCuentaD.BestFitMode = BestFitMode.BestFitResizePopup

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
    End Sub
#End Region

#Region "Cargar Detalle"
    Public Sub CargarDetalle(ByVal IdDocumento As String)
        Dim ds As New DataSet
        Try
            CargarAuxiliares()
            ds = objnFG.Consultas(String.Format("SELECT IdDocumento,
                                                        Linea, 
                                                        CuentaContable, 
                                                        [NombreCuenta],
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
                                            FROM    bcDocumentosDetalle
                                            WHERE  IdDocumento = '{0}' 
                                                        AND id_empresa = {1}",
                                                        IdDocumento,
                                                        IdEmpresa), "ChequeDetalle")
            gvDetalleCheque.Columns.Clear()
            gcDetalleCheque.DataSource = ds.Tables(0)
            gvDetalleCheque.Columns("IdDocumento").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Linea").Width = 60
            gvDetalleCheque.Columns("CuentaContable").ColumnEdit = riglueCuentaD
            gvDetalleCheque.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
            gvDetalleCheque.Columns("IdRetencion").ColumnEdit = riglueRetenciones
            gvDetalleCheque.Columns("Numero Retencion").OptionsColumn.AllowEdit = True
            gvDetalleCheque.Columns("Numero Retencion").Width = 150

            gvDetalleCheque.Columns("DebeC$").Width = 100
            gvDetalleCheque.Columns("Documento").Width = 180

            gvDetalleCheque.Columns("RUC").Width = 100
            gvDetalleCheque.Columns("Razon Social").Width = 150
            gvDetalleCheque.Columns("Factura").Width = 100
            gvDetalleCheque.Columns("Sub Total").Width = 100
            gvDetalleCheque.Columns("Fecha Emision").Width = 80

            gvDetalleCheque.Columns("HaberC$").Width = 100
            gvDetalleCheque.Columns("DebeU$").Width = 100
            gvDetalleCheque.Columns("HaberU$").Width = 100
            gvDetalleCheque.Columns("NombreCuenta").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("NombreCuenta").Width = 190
            gvDetalleCheque.Columns("CuentaContable").Width = 150

            ritHaberC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritHaberC.Mask.EditMask = "n2"
            ritDebeC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritDebeC.Mask.EditMask = "n2"

            ritHaberU.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritHaberU.Mask.EditMask = "n2"
            ritDebeU.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritDebeU.Mask.EditMask = "n2"

            gvDetalleCheque.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleCheque.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleCheque.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleCheque.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "Total: {0:n2}")
            gvDetalleCheque.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "Total: {0:n2}")
            gvDetalleCheque.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "Total: {0:n2}")
            gvDetalleCheque.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "Total: {0:n2}")
            CargarContadordeDetalleCheque(tid.Text)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        gvDetalleCheque.OptionsView.ColumnAutoWidth = False
    End Sub
#End Region

#Region "Cargar Detalle Encargado"
    Public Sub CargarDetalleEncargado(ByVal IdDocumento As String)
        Dim ds As New DataSet
        Try
            CargarAuxiliares()
            ds = objnFG.Consultas(String.Format("SELECT IdDocumento,
                                                        Linea, 
                                                        CuentaContable, 
                                                        [NombreCuenta],
                                                        IdCentroCosto,
                                                        Documento, 
                                                        Encargado,
                                                        Factura,
                                                        [Sub Total],
                                                        [Fecha Emision],
                                                        Coalesce(IdRetencion,0) As IdRetencion,
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion],
                                                        DebeC$, 
                                                        HaberC$, 
                                                        DebeU$, 
                                                        HaberU$ 
                                            FROM    bcDocumentosDetalle
                                            WHERE  IdDocumento = '{0}' 
                                                        AND id_empresa = {1}",
                                                        IdDocumento,
                                                        IdEmpresa), "ChequeDetalle")
            gvDetalleCheque.Columns.Clear()
            gcDetalleCheque.DataSource = ds.Tables(0)
            gvDetalleCheque.Columns("IdDocumento").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Linea").Width = 60
            gvDetalleCheque.Columns("CuentaContable").ColumnEdit = riglueCuentaD
            gvDetalleCheque.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
            gvDetalleCheque.Columns("IdRetencion").ColumnEdit = riglueRetenciones

            gvDetalleCheque.Columns("DebeC$").Width = 100
            gvDetalleCheque.Columns("Documento").Width = 180
            gvDetalleCheque.Columns("Encargado").Width = 150
            gvDetalleCheque.Columns("Factura").Width = 100
            gvDetalleCheque.Columns("Sub Total").Width = 100
            gvDetalleCheque.Columns("Fecha Emision").Width = 80

            gvDetalleCheque.Columns("HaberC$").Width = 100
            gvDetalleCheque.Columns("DebeU$").Width = 100
            gvDetalleCheque.Columns("HaberU$").Width = 100
            gvDetalleCheque.Columns("NombreCuenta").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("NombreCuenta").Width = 190
            gvDetalleCheque.Columns("CuentaContable").Width = 150

            ritHaberC.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberC.Mask.EditMask = "n2"
            ritDebeC.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeC.Mask.EditMask = "n2"

            ritHaberU.Mask.MaskType = Mask.MaskType.Numeric
            ritHaberU.Mask.EditMask = "n2"
            ritDebeU.Mask.MaskType = Mask.MaskType.Numeric
            ritDebeU.Mask.EditMask = "n2"

            gvDetalleCheque.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleCheque.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleCheque.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleCheque.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "Total: {0:n2}")
            gvDetalleCheque.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "Total: {0:n2}")
            gvDetalleCheque.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "Total: {0:n2}")
            gvDetalleCheque.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "Total: {0:n2}")
            CargarContadordeDetalleCheque(tid.Text)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        gvDetalleCheque.OptionsView.ColumnAutoWidth = False
    End Sub
#End Region

#Region "gvDetalleCheque_CellValueChanged"
    Private Sub gvDetalleCheque_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleCheque.CellValueChanged
        If e.Column.FieldName.ToString = "CuentaContable" Then
            Dim ds As New DataSet
            Dim dt As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT Descripcion, 
                                                        ER 
                                                FROM cCatalogoContable 
                                                WHERE Cuenta = '{0}' 
                                                AND id_empresa = {1}",
                                                gvDetalleCheque.GetFocusedRowCellValue("CuentaContable"),
                                                IdEmpresa), "Consulta")
            gvDetalleCheque.SetFocusedRowCellValue("NombreCuenta", ds.Tables(0).Rows(0).Item(0))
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

#Region "Buscar Tipo de Cambio"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN ValorOficial IS NULL THEN 
                                                                                0 Else ValorOficial 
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

#Region "Buscar Cheque"
    Private Function BuscarCheque() As Double
        Dim ch As New DataSet
        Try
            ch = objnFG.Consultas(String.Format("SELECT CASE WHEN MAX(NoCheque) IS NULL THEN
                                                                                 1 
                                                                                 ELSE MAX(NoCheque) + 1 
                                                                                 END 
                                                FROM bcBancosDetalles 
                                                WHERE IdBanco = {0} 
                                                AND NoCuenta = '{1}' 
                                                AND id_empresa = {2} ", IDBanco, CuentaB, IdEmpresa), "ChequeNo")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If IsDBNull(ch.Tables(0).Rows(0).Item(0)) Then
            Return 0
        ElseIf ch.Tables(0).Rows.Count > 0 Then
            Return ch.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

#Region "CargarContadordeDetalleCheque"
    Public Sub CargarContadordeDetalleCheque(id As String)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT CASE WHEN MAX(Linea) IS NULL THEN 
                                                    0 
                                                    ELSE MAX(Linea) 
                                                    END 
                                            FROM   bcDocumentosDetalle 
                                            WHERE IdDocumento = '{0}' 
                                            AND id_empresa = {1}", tid.Text, IdEmpresa), "DAC")
        If ds.Tables(0).Rows.Count = 0 Then
            seCuentaDetalle.Value = 0
            seCuentaDetalle.Properties.MaxValue = 0
        Else
            seCuentaDetalle.Properties.MaxValue = ds.Tables(0).Rows(0).Item(0)
        End If
    End Sub
#End Region

#Region "LOAD"
    Public Sub xfChequeProveedoresComprasMultiple_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If tipoDoc <> "Edicion" Then
            CargarAuxiliares()
            Limpiar()
        Else
            gcEliminarDAC.Enabled = True
        End If
    End Sub
#End Region

#Region "Validar numero de Cheque"

    Private Function ValidarNoCheque() As Boolean
        Try
            ValidarNoCheque = True
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("SELECT Q1.IdDocumento,
                                                        Q1.NoDocumento,
                                                        Q2.CuentaContable 
                                                FROM bcDocumentos As Q1
                                                INNER JOIN bcDocumentosDetalle AS Q2 
                                                    ON  Q1.IdDocumento = Q2.IdDocumento 
                                                    AND  Q2.id_empresa = {2} 
                                                WHERE Q2.CuentaContable = '{0}'
                                                AND Q1.NoDocumento = '{1}' 
                                                AND Q1.id_empresa = {2}",
                                                CuentaC,
                                                tNumeroC.EditValue,
                                                IdEmpresa), "NoCheque")
            If (ds.Tables(0).Rows.Count) > 0 Then
                MsgBox("Este Numero De cheque ya fue Grabado en este Banco, favor Verificar el consecutivo de cheque en el Catalogo de Bancos. No de Documento de Cheque Apllicado = " & ds.Tables(0).Rows(0).Item(0).ToString, MsgBoxStyle.Critical, "Numero No valido")
                ValidarNoCheque = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

#End Region

#Region "Limpiar"
    Private Sub Limpiar()
        Try
            gvDetalleCheque.Columns.Clear()
            gcDetalleCheque.DataSource = Nothing
            tBeneficiario.Text = String.Empty
            tNumero.Text = 0
            tNumeroC.Text = String.Empty
            deFecha.EditValue = String.Empty
            tid.Text = String.Empty
            tCambio.Text = BuscarTC()
            meConcepto.Text = String.Empty
            tEnletras.Text = String.Empty
            ceCajaChica.Checked = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Validar"
    Private Function Validar() As Boolean
        Validar = True
        If Me.tBeneficiario.Text = vbNullString Then
            MsgBox("El Nombre del Beneficiario es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tBeneficiario.Focus()
        ElseIf deFecha.EditValue = vbNullString Then
            MsgBox("Especificar una Fecha válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.deFecha.Focus()
        ElseIf meConcepto.Text = vbNullString Then
            MsgBox("Especificar Concepto del Cheque", vbOKOnly, "Advertencia")
            Validar = False
            Me.meConcepto.Focus()
        ElseIf tNumero.Text = 0 Then
            MsgBox("El monto no puede ser cero", vbOKOnly, "Advertencia")
            Validar = False
            Me.tNumero.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

#End Region

#Region "gvDetalleCheque_InitNewRow"
    Private Sub gvDetalleCheque_InitNewRow(sender As Object, e As XtraGrid.Views.Grid.InitNewRowEventArgs) Handles gvDetalleCheque.InitNewRow
        Try
            Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdCentroCosto"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Documento"), "Cheque No." & tNumeroC.Text & " - " & "Documento: " & tid.Text)

            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("RUC"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Razon Social"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Encargado"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Factura"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha Emision"), Format(deFecha.EditValue, "yyyy/MM/dd"))
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdRetencion"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Numero Retencion"), "")

            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
            deFecha.Enabled = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "gvDetalleCheque_RowUpdated"
    Private Sub gvDetalleCheque_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleCheque.RowUpdated
        tipoDoc = "CHEQUE"

        If gvDetalleCheque.GetFocusedRowCellValue("Linea") <> 1 Then
            Try
                If Validar() Then
                    objeDocumentos.IdEmpresa = IdEmpresa
                    objeDocumentos.IdDocumento = IIf(tid.Text = vbNullString, "", tid.Text)

                    If ceCajaChica.Checked = True Then
                        objeDocumentos.IdTipoMovimiento = 16
                        objeDocumentos.Banco = Banco
                        objeDocumentos.IdBanco = IDBanco
                        objeDocumentos.IdCuenta = IdCuenta
                        objeDocumentos.Transaccion = False
                        objeDocumentos.NoCuenta = CuentaB
                        objeDocumentos.NoDocumento = tNumeroC.EditValue
                        objeDocumentos.Beneficiario = tBeneficiario.Text
                        objeDocumentos.IdProveedor = IdProveedor
                        objeDocumentos.IdEncargado = IdEncargado
                        objeDocumentos.Encargado = EncargadoCajaChica
                        objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeDocumentos.Concepto = meConcepto.Text
                        If Moneda = "CORDOBAS" Then
                            objeDocumentos.MontoC = tNumero.Text
                            objeDocumentos.MontoU = (tNumero.Text / tCambio.Text)
                        ElseIf Moneda = "DOLARES" Then
                            objeDocumentos.MontoU = tNumero.Text
                            objeDocumentos.MontoC = (tNumero.Text * tCambio.Text)
                        End If
                        objeDocumentos.TC = tCambio.Text
                        objeDocumentos.MontoLetras = tEnletras.Text
                        objeDocumentos.Conciliado = False
                        objeDocumentos.Anulado = False
                        objeDocumentos.Contabilizado = False
                        objeDocumentos.Comentario = ""
                        objeDocumentos.AsientoContable = ""
                        objeDocumentos.FechaConciliacion = ""
                        objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                        objeDocumentos.Uc = Usuario
                        objeDocumentos.Um = Usuario

                        objeDocumentosD.Linea = gvDetalleCheque.GetFocusedRowCellValue("Linea")
                        objeDocumentosD.Documento = gvDetalleCheque.GetFocusedRowCellValue("Documento")

                        objeDocumentosD.RUC = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("RUC")), "", gvDetalleCheque.GetFocusedRowCellValue("RUC"))
                        If ceCajaChica.Checked = True Then
                            objeDocumentosD.RazonSocial = ""
                        ElseIf ceCajaChica.Checked = False Then
                            objeDocumentosD.RazonSocial = gvDetalleCheque.GetFocusedRowCellValue("Razon Social")
                        End If

                        objeDocumentosD.Factura = gvDetalleCheque.GetFocusedRowCellValue("Factura")
                        objeDocumentosD.SubTotal = gvDetalleCheque.GetFocusedRowCellValue("Sub Total")
                        objeDocumentosD.FechaEmision = gvDetalleCheque.GetFocusedRowCellValue("Fecha Emision")
                        objeDocumentosD.IdRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("IdRetencion"))
                        objeDocumentosD.NumeroRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion"))

                        objeDocumentosD.CuentaC = gvDetalleCheque.GetFocusedRowCellValue("CuentaContable")
                        objeDocumentosD.NombreCuenta = gvDetalleCheque.GetFocusedRowCellValue("NombreCuenta")
                        objeDocumentosD.IdCentroCosto = gvDetalleCheque.GetFocusedRowCellValue("IdCentroCosto")


                        If gvDetalleCheque.GetFocusedRowCellValue("Linea") > 0 Then
                            Select Case ColumnaModificad
                                Case "DebeC$"
                                    objeDocumentosD.DebeC = gvDetalleCheque.GetFocusedRowCellValue("DebeC$")
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.DebeU = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeC$")) / Val(tCambio.EditValue)
                                    objeDocumentosD.HaberU = 0
                                Case "HaberC$"
                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.HaberC = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$"))
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberU = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$")) / Val(tCambio.EditValue)
                                Case "DebeU$"
                                    objeDocumentosD.DebeC = gvDetalleCheque.GetFocusedRowCellValue("DebeU$") * Val(tCambio.EditValue)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.DebeU = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeU$"))
                                    objeDocumentosD.HaberU = 0
                                Case "HaberU$"
                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.HaberC = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$")) * Val(tCambio.EditValue)
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberU = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$"))
                                Case Else
                                    objeDocumentosD.DebeC = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeC$"))
                                    objeDocumentosD.HaberC = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$"))
                                    objeDocumentosD.DebeU = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeU$"))
                                    objeDocumentosD.HaberU = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$"))
                            End Select
                        Else
                            objeDocumentosD.DebeC = gvDetalleCheque.GetFocusedRowCellValue("DebeC$")
                            objeDocumentosD.HaberC = gvDetalleCheque.GetFocusedRowCellValue("HaberC$")
                            objeDocumentosD.DebeU = gvDetalleCheque.GetFocusedRowCellValue("DebeU$")
                            objeDocumentosD.HaberU = gvDetalleCheque.GetFocusedRowCellValue("HaberU$")
                        End If
                        objeDocumentos.CajaChica = 1
                        objeDocumentosD.Um = Usuario
                        ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                        tid.Text = objeDocumentos.IdDocumento
                        CargarDetalleEncargado(tid.Text)
                        CargarAuxiliares()
                        CargarContadordeDetalleCheque(tid.Text)

                    ElseIf ceCajaChica.Checked = False Then
                        objeDocumentos.IdTipoMovimiento = 7
                        objeDocumentos.Banco = Banco
                        objeDocumentos.IdBanco = IDBanco
                        objeDocumentos.IdCuenta = IdCuenta
                        objeDocumentos.Transaccion = False
                        objeDocumentos.NoCuenta = CuentaB
                        objeDocumentos.NoDocumento = tNumeroC.EditValue
                        objeDocumentos.Beneficiario = tBeneficiario.Text
                        objeDocumentos.IdProveedor = IdProveedor
                        objeDocumentos.IdEncargado = 0 'IdEncargado
                        objeDocumentos.Encargado = "" 'EncargadoCajaChica

                        objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeDocumentos.Concepto = meConcepto.Text
                        If Moneda = "CORDOBAS" Then
                            objeDocumentos.MontoC = tNumero.Text
                            objeDocumentos.MontoU = (tNumero.Text / tCambio.Text)
                        ElseIf Moneda = "DOLARES" Then
                            objeDocumentos.MontoU = tNumero.Text
                            objeDocumentos.MontoC = (tNumero.Text * tCambio.Text)
                        End If
                        objeDocumentos.TC = tCambio.Text
                        objeDocumentos.MontoLetras = tEnletras.Text
                        objeDocumentos.Conciliado = False
                        objeDocumentos.Anulado = False
                        objeDocumentos.Contabilizado = False
                        objeDocumentos.Comentario = ""
                        objeDocumentos.AsientoContable = ""
                        objeDocumentos.FechaConciliacion = ""
                        objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                        objeDocumentos.Uc = Usuario
                        objeDocumentos.Um = Usuario
                        objeDocumentosD.Linea = gvDetalleCheque.GetFocusedRowCellValue("Linea")
                        objeDocumentosD.Documento = gvDetalleCheque.GetFocusedRowCellValue("Documento")
                        objeDocumentosD.RUC = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("RUC")), "", gvDetalleCheque.GetFocusedRowCellValue("RUC"))
                        If ceCajaChica.Checked = True Then
                            objeDocumentosD.RazonSocial = ""
                        ElseIf ceCajaChica.Checked = False Then
                            objeDocumentosD.RazonSocial = gvDetalleCheque.GetFocusedRowCellValue("Razon Social")
                        End If
                        objeDocumentosD.Factura = gvDetalleCheque.GetFocusedRowCellValue("Factura")
                        objeDocumentosD.SubTotal = gvDetalleCheque.GetFocusedRowCellValue("Sub Total")
                        objeDocumentosD.FechaEmision = gvDetalleCheque.GetFocusedRowCellValue("Fecha Emision")
                        objeDocumentosD.IdRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("IdRetencion"))
                        objeDocumentosD.NumeroRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion")), "", gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion"))

                        objeDocumentosD.CuentaC = gvDetalleCheque.GetFocusedRowCellValue("CuentaContable")
                        objeDocumentosD.NombreCuenta = gvDetalleCheque.GetFocusedRowCellValue("NombreCuenta")
                        objeDocumentosD.IdCentroCosto = gvDetalleCheque.GetFocusedRowCellValue("IdCentroCosto")
                        If gvDetalleCheque.GetFocusedRowCellValue("Linea") > 0 Then
                            Select Case ColumnaModificad
                                Case "DebeC$"
                                    objeDocumentosD.DebeC = gvDetalleCheque.GetFocusedRowCellValue("DebeC$")
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.DebeU = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeC$")) / Val(tCambio.EditValue)
                                    objeDocumentosD.HaberU = 0
                                Case "HaberC$"
                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.HaberC = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$"))
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberU = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$")) / Val(tCambio.EditValue)
                                Case "DebeU$"
                                    objeDocumentosD.DebeC = gvDetalleCheque.GetFocusedRowCellValue("DebeU$") * Val(tCambio.EditValue)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.DebeU = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeU$"))
                                    objeDocumentosD.HaberU = 0
                                Case "HaberU$"
                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.HaberC = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$")) * Val(tCambio.EditValue)
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberU = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$"))
                                Case Else
                                    objeDocumentosD.DebeC = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeC$"))
                                    objeDocumentosD.HaberC = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$"))
                                    objeDocumentosD.DebeU = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeU$"))
                                    objeDocumentosD.HaberU = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$"))
                            End Select
                        Else
                            objeDocumentosD.DebeC = gvDetalleCheque.GetFocusedRowCellValue("DebeC$")
                            objeDocumentosD.HaberC = gvDetalleCheque.GetFocusedRowCellValue("HaberC$")
                            objeDocumentosD.DebeU = gvDetalleCheque.GetFocusedRowCellValue("DebeU$")
                            objeDocumentosD.HaberU = gvDetalleCheque.GetFocusedRowCellValue("HaberU$")
                        End If
                        objeDocumentos.CajaChica = 0
                        objeDocumentosD.Um = Usuario
                        ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                        tid.Text = objeDocumentos.IdDocumento
                        CargarDetalle(tid.Text)
                        CargarAuxiliares()
                        CargarContadordeDetalleCheque(tid.Text)
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
                If ceCajaChica.Checked = True Then
                    CargarDetalleEncargado(tid.Text)
                ElseIf ceCajaChica.Checked = False Then
                    CargarDetalle(tid.Text)
                End If
            End Try
        Else
            'MsgBox("No se puede modificar Detalle de la Cuenta Banco", vbOKOnly, "Advertencia")
            If Moneda = "CORDOBAS" Then
                gvDetalleCheque.SetFocusedRowCellValue("DebeC$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("DebeU$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("HaberC$", Val(tNumero.EditValue))
                gvDetalleCheque.SetFocusedRowCellValue("HaberU$", Val(tNumero.EditValue) / Val(tCambio.EditValue))
            ElseIf Moneda = "DOLARES" Then
                gvDetalleCheque.SetFocusedRowCellValue("DebeC$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("DebeU$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("HaberC$", Val(tNumero.EditValue) * Val(tCambio.EditValue))
                gvDetalleCheque.SetFocusedRowCellValue("HaberU$", Val(tNumero.EditValue))
            End If

            If ceCajaChica.Checked = True Then
                objnFG.EjecutarComando(String.Format("UPDATE bcDocumentosDetalle
                                                      SET
                                                            Encargado = '{5}',                                                       
                                                            Factura = '{6}',
                                                            [Sub Total] = {7},
                                                            [Fecha Emision] = '{8}'
                                                      WHERE id_empresa = {0} And
                                                      IdDocumento = '{1}' And
                                                      IdBanco = {2} And
                                                      IdCuenta = {3} And
                                                      Linea = {4};", IdEmpresa,
                                                                   tid.EditValue,
                                                                   IDBanco,
                                                                   IdCuenta,
                                                                   gvDetalleCheque.GetFocusedRowCellValue("Linea"),
                                                                   gvDetalleCheque.GetFocusedRowCellValue("Encargado"),
                                                                   gvDetalleCheque.GetFocusedRowCellValue("Factura"),
                                                                   gvDetalleCheque.GetFocusedRowCellValue("Sub Total"),
                                                                   gvDetalleCheque.GetFocusedRowCellValue("Fecha Emision")))
                CargarDetalleEncargado(tid.Text)
                CargarAuxiliares()
                CargarContadordeDetalleCheque(tid.Text)

            ElseIf ceCajaChica.Checked = False Then
                objnFG.EjecutarComando(String.Format("UPDATE bcDocumentosDetalle
                                                      SET
                                                            RUC = '{5}',
                                                            [Razon Social] = '{6}',
                                                            Factura = '{7}',
                                                            [Sub Total] = {8},
                                                            [Fecha Emision] = '{9}'
                                                      WHERE id_empresa = {0} And
                                                      IdDocumento = '{1}' And
                                                      IdBanco = {2} And
                                                      IdCuenta = {3} And
                                                      Linea = {4};", IdEmpresa,
                                                                    tid.EditValue,
                                                                    IDBanco,
                                                                    IdCuenta,
                                                                    gvDetalleCheque.GetFocusedRowCellValue("Linea"),
                                                                    gvDetalleCheque.GetFocusedRowCellValue("RUC"),
                                                                    gvDetalleCheque.GetFocusedRowCellValue("Razon Social"),
                                                                    gvDetalleCheque.GetFocusedRowCellValue("Factura"),
                                                                    gvDetalleCheque.GetFocusedRowCellValue("Sub Total"),
                                                                    gvDetalleCheque.GetFocusedRowCellValue("Fecha Emision")))
                CargarDetalle(tid.Text)
                CargarAuxiliares()
                CargarContadordeDetalleCheque(tid.Text)
            End If
        End If
    End Sub
#End Region

#Region "gvDetalleCheque_ValidateRow"
    Private Sub gvDetalleCheque_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleCheque.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Dim cDebeC As GridColumn = Vista.Columns("DebeC$")
        Dim cHaberC As GridColumn = Vista.Columns("HaberC$")
        Dim cDebeU As GridColumn = Vista.Columns("DebeU$")
        Dim cHaberU As GridColumn = Vista.Columns("HaberU$")
        Dim cCuenta As GridColumn = Vista.Columns("CuentaContable")

        Dim Documento As GridColumn = Vista.Columns("Documento")
        Dim RUC As GridColumn = Vista.Columns("RUC")
        Dim RazonSocial As GridColumn = Vista.Columns("Razon Social")
        Dim Factura As GridColumn = Vista.Columns("Factura")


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

        Dim Tasa As Double = IIf(tCambio.Text = vbNullString, 0, Val(tCambio.Text))
        Dim dt As New DataSet

        If Tasa = 0 Then
            e.Valid = False
            Exit Sub
        End If

        dt = objnFG.Consultas(String.Format("IF EXISTS(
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
                                        gvDetalleCheque.GetFocusedRowCellValue("CuentaContable"),
                                        IdEmpresa), "Consulta")
        IdRet = dt.Tables(0).Rows(0).Item(0)

        If Vista.GetRowCellValue(e.RowHandle, cLinea) = 0 Then
            Select Case ColumnaModificad
                Case "DebeC$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), Math.Round((Val(gvDetalleCheque.GetFocusedRowCellValue("DebeC$")) / Val(tCambio.EditValue)), 2, MidpointRounding.AwayFromZero))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberC$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), Math.Round((Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$")) / Val(tCambio.EditValue)), 2, MidpointRounding.AwayFromZero))
                Case "DebeU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), Math.Round((Val(gvDetalleCheque.GetFocusedRowCellValue("DebeU$")) * Val(tCambio.EditValue)), 2, MidpointRounding.AwayFromZero))
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberU$"), 0)
                Case "HaberU$"
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeC$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("DebeU$"), 0)
                    Vista.SetRowCellValue(e.RowHandle, Vista.Columns("HaberC$"), Math.Round((Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$")) * Val(tCambio.EditValue)), 2, MidpointRounding.AwayFromZero))
            End Select
        End If

        If Val(Vista.GetRowCellValue(e.RowHandle, cDebeC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cDebeU)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cHaberC)) = 0 And Val(Vista.GetRowCellValue(e.RowHandle, cHaberU)) = 0 Then
            e.Valid = False
            Vista.SetColumnError(cDebeC, "El valor debe de ser mayor que cero en al menos el Debe o el Haber, no puede ser todo en 0")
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

#Region "Comprobante Cuadrado"
    Private Function ComprobanteCuadrado(ByRef Mensaje As String) As Boolean
        Dim ds As New DataSet
        If tid.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Sum(DebeC$) IS NULL THEN 
                                                            0 
                                                            ELSE SUM(DebeC$) 
                                                        END, 
                                                        CASE WHEN SUM(HaberC$) IS NULL THEN 
                                                            0 
                                                            ELSE SUM(HaberC$) 
                                                        END 
                                                FROM bcDocumentosDetalle 
                                                WHERE IdDocumento = '{0}' 
                                                AND id_empresa = {1}", tid.Text, IdEmpresa), "SumaDetalle")
            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                Mensaje = String.Format("El CHEQUE esta cuadrado con un valor en el debe de: {0} y un valor en el haber de: {1}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1))
                Return True
            Else
                Mensaje = String.Format("El CHEQUE esta descuadrado con un valor en el debe de: {0} y un valor en el haber de: {1}, y una diferencia de: {2}", ds.Tables(0).Rows(0).Item(0), ds.Tables(0).Rows(0).Item(1), ds.Tables(0).Rows(0).Item(0) - ds.Tables(0).Rows(0).Item(1))
                Return False
            End If
        End If
    End Function
#End Region

#Region "Imprimir"
    Private Sub SbImprimir_Click(sender As Object, e As EventArgs)

        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT Q1.IdArchivo 
                                                FROM    bcCheques AS Q1
                                                WHERE   Q1.id_empresa = {0} 
                                                            AND Q1.IdBanco = {1} 
                                                            AND Q1.IdCuenta = {2} 
                                                            AND Q1.NoCuenta = '{3}'",
                                                    IdEmpresa, IDBanco,
                                                    IdCuenta,
                                                    CuentaB), "Plantilla")
            Dim dl As New DataSet
            Dim Informe As New xrPlantillaCheque
            Dim InformeV As New PlantillaFacturaVoucher

            'dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
            dl = objnFG.Consultas(String.Format("SELECT  Logo 
                                                FROM    bcBancosDetalles 
                                                WHERE  id_empresa = {0} 
                                                            AND  IdBanco = {1} 
                                                            AND  IdCuenta = {2}", IdEmpresa,
                                                IDBanco,
                                                IdCuenta), "Logo")

            Dim fCF As New xfConfiguraCheques

            Dim Margenes As New Margins(0, 0, 0, 0)

            If ds.Tables(0).Rows.Count > 0 Then

                Informe = fCF.ConfigurarCheque(Informe, IdEmpresa, ds.Tables(0).Rows(0).Item(0), IDBanco, IdCuenta, CuentaB)
                Informe.DataSource = Nothing
                Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirCheque({0},'2021/01/01','2021/01/31','{1}')",
                                                                        IdEmpresa, tid.Text), "Cheque")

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

                If Moneda = "CORDOBAS" Then
                    Informe.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                    Informe.lblDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                    Informe.lblHaber.TextFormatString = "{0:C$###,###,###,##0.00}"
                    Informe.lblTotalDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                    Informe.lblTotalHaber.TextFormatString = "{0:C$###,###,###,##0.00}"
                Else
                    Informe.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                    Informe.lblDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                    Informe.lblHaber.TextFormatString = "{0:U$###,###,###,##0.00}"
                    Informe.lblTotalDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                    Informe.lblTotalHaber.TextFormatString = "{0:U$###,###,###,##0.00}"
                End If

                If Informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.Margins = Margenes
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

#Region "CargarDatos"
    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet

            If ceCajaChica.Checked = True Then
                teCiudadCheque.EditValue = My.Settings.CiudadCheque
                If ChequeEncargadoCompra <> "" And ChequeEncargadoCompra <> vbNullString Then
                    lbBanco.Text = String.Format("Cheque del Banco {0} con la Cuenta : {1}", Banco.ToUpper, CuentaB.ToUpper)
                    ds = objnFG.Consultas(String.Format("SELECT Fecha,
                                                                Beneficiario,
                                                                TC,
                                                                NoDocumento,
                                                                Moneda,
                                                                MontoC$,
                                                                MontoU$,
                                                                MontoLetras,
                                                                Concepto                                                                         
                                                        FROM     bcDocumentos 
                                                        WHERE   id_empresa = {0} 
                                                        AND IdDocumento = '{1}'", IdEmpresa, ChequeEncargadoCompra), "CargarCheque")
                Else
                    Exit Sub
                End If
            ElseIf ceCajaChica.Checked = False Then
                teCiudadCheque.EditValue = My.Settings.CiudadCheque
                If ChequeProveedoresCompra <> "" And ChequeProveedoresCompra <> vbNullString Then
                    lbBanco.Text = String.Format("Cheque del Banco {0} con la Cuenta : {1}", Banco.ToUpper, CuentaB.ToUpper)
                    ds = objnFG.Consultas(String.Format("SELECT Fecha,
                                                                Beneficiario,
                                                                TC,
                                                                NoDocumento,
                                                                Moneda,
                                                                MontoC$,
                                                                MontoU$,
                                                                MontoLetras,
                                                                Concepto                                                                         
                                                        FROM     bcDocumentos 
                                                        WHERE   id_empresa = {0} 
                                                        AND IdDocumento = '{1}'", IdEmpresa, ChequeProveedoresCompra), "CargarCheque")
                Else
                    Exit Sub
                End If
            End If

            If ds.Tables(0).Rows.Count > 0 Then
                deFecha.EditValue = ds.Tables(0).Rows(0).Item(0)
                tBeneficiario.Text = ds.Tables(0).Rows(0).Item(1)
                tNumeroC.Text = ds.Tables(0).Rows(0).Item(3)
                lbMoneda.Text = IIf(ds.Tables(0).Rows(0).Item(4) = "Cordobas", "C$", "U$")
                tNumero.Text = IIf(ds.Tables(0).Rows(0).Item(4) = "Cordobas", ds.Tables(0).Rows(0).Item(5), ds.Tables(0).Rows(0).Item(6))
                tEnletras.Text = ds.Tables(0).Rows(0).Item(7)
                meConcepto.Text = ds.Tables(0).Rows(0).Item(8)

                CargarAuxiliares()
                If ceCajaChica.Checked = True Then
                    CargarDetalleEncargado(ChequeEncargadoCompra)
                ElseIf ceCajaChica.Checked = False Then
                    CargarDetalle(ChequeProveedoresCompra)
                End If

                If tid.Text <> vbNullString Then
                    objnFG.EjecutarComando(String.Format("UPDATE bcBancosDetalles 
                                                        SET 
                                                            NoCheque = {0} 
                                                        WHERE NoCuenta = '{1}' 
                                                        AND id_empresa = {2}", Val(tNumeroC.EditValue), Trim(CuentaB), IdEmpresa))
                End If
                If ceCajaChica.Checked = True Then
                    CargarContadordeDetalleCheque(ChequeEncargadoCompra)
                ElseIf ceCajaChica.Checked = False Then
                    CargarContadordeDetalleCheque(ChequeProveedoresCompra)
                End If

            Else
                tNumeroC.EditValue = 0
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
#End Region

#Region "EsTransaccional"

    Private Function EsTransaccional(Cuenta As String) As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT Transaccional 
                                            FROM   cCatalogoContable 
                                            WHERE Cuenta = '{0}' 
                                            AND id_empresa = {1}", Cuenta, IdEmpresa), "CT")
        EsTransaccional = ds.Tables(0).Rows(0).Item(0)
    End Function
#End Region

#Region "Salir"
    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Dim Msj As String = vbNullString
        If ceCajaChica.Checked = True Then
            ChequeEncargadoCompra = String.Empty
            FacturasPagadasEncargado = String.Empty
        ElseIf ceCajaChica.Checked = False Then
            ChequeProveedoresCompra = String.Empty
            FacturasPagadasProveedores = String.Empty
        End If

        If tid.EditValue = vbNullString Or tid.EditValue = "" Then
            Close()
            Exit Sub
        End If
        If ComprobanteCuadrado(Msj) Then
            MsgBox(Msj, MsgBoxStyle.OkOnly, "Notificación")
            Close()
        Else
            If MsgBox(Msj & "¿Desea finalizar el asiento en otro momento?", vbYesNo, "Advertencia") = vbYes Then
                Limpiar()
                Close()
            End If
        End If
    End Sub
#End Region

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tCambio.Text = BuscarTC()
    End Sub

    Private Sub gvDetalleCheque_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleCheque.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub sbCC_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub sbCC_LostFocus(sender As Object, e As EventArgs)
        CargarAuxiliares()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs)
        'If MsgBox("Si cancela este documento, No podra recuperarlo para editarlo mas adelante, Esta Seguro de Proceder?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
        '    objnFG.EjecutarComando(String.Format("Delete From bcDocumentosDetalle Where IdDocumento = '{0}' And id_empresa = {1}", tid.EditValue, IdEmpresa))
        '    objnFG.EjecutarComando(String.Format("Delete From bcDocumentos Where IdDocumento = '{0}' And id_empresa = {1}", tid.EditValue, IdEmpresa))
        '    MsgBox("Modificar el consecutivo de Cheque en Bancos si se ve afectado por este Documento", MsgBoxStyle.Critical, "Advertencia")
        '    Close()
        'End If
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub teCiudadCheque_Leave(sender As Object, e As EventArgs) Handles teCiudadCheque.Leave
        My.Settings.CiudadCheque = teCiudadCheque.EditValue
        My.Settings.Save()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Catalogo"
                    Dim CC As New xfcCatalogoContable 'xfCatalogoC
                    CC.Show()
                Case "Remover Detalle"
                    If seCuentaDetalle.Value = 0 Then
                        MsgBox("No se puede realizar la operación, porque el control indica que no existe ninguna cuenta de detalle, por favor verifique", vbOKOnly, "Advertencia")
                        meConcepto.Focus()
                    ElseIf seCuentaDetalle.Value = 1 Then
                        MsgBox("No se puede realizar la operación, porque no se puede eliminar la cuenta de Banco, por favor verifique", vbOKOnly, "Advertencia")
                        meConcepto.Focus()
                    Else
                        Try
                            If MsgBox(String.Format("¿Esta seguro(a) de querer eliminar el detalle del asiento: {0}", seCuentaDetalle.Value), vbYesNo, "Advertencia") = vbYes Then
                                ObjnDocumentos.EliminarDetalleCheque(IdEmpresa, tid.Text, seCuentaDetalle.Value)
                                If ceCajaChica.Checked = True Then
                                    CargarDetalleEncargado(tid.Text)
                                ElseIf ceCajaChica.Checked = False Then
                                    CargarDetalle(tid.Text)
                                End If
                            End If
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Facturas"
                    Try
                        If ceCajaChica.Checked = True Then
                            Dim SelCuentaCajaChica As New xfSelectBancoComprasMultiple
                            SelCuentaCajaChica.ceCajaChicabanco.Checked = True
                            SelCuentaCajaChica.glueCatEncargado.Enabled = True

                            Try
                                If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    deFecha.Focus()
                                    Exit Sub
                                End If

                                If ceCajaChica.Checked = True Then
                                    If tid.EditValue = "" Or tid.EditValue = String.Empty Then
                                        ChequeEncargadoCompra = String.Empty
                                        NoChequeEncargadoCompra = String.Empty
                                        CCChequeEncargadoCompra = String.Empty
                                    Else
                                        ChequeEncargadoCompra = tid.EditValue
                                        NoChequeEncargadoCompra = tNumeroC.EditValue
                                        SelCuentaCajaChica.glueBanco.EditValue = CCChequeEncargadoCompra
                                    End If
                                ElseIf ceCajaChica.Checked = False Then
                                    If tid.EditValue = "" Or tid.EditValue = String.Empty Then
                                        ChequeProveedoresCompra = String.Empty
                                        NoChequeProveedoresCompra = String.Empty
                                        CCChequeProveedoresCompra = String.Empty
                                    Else
                                        ChequeProveedoresCompra = tid.EditValue
                                        NoChequeProveedoresCompra = tNumeroC.EditValue
                                        SelCuentaCajaChica.glueBanco.EditValue = CCChequeProveedoresCompra
                                    End If
                                End If
                                SelCuentaCajaChica.ShowDialog(Me)
                                If ceCajaChica.Checked = True Then
                                    tid.Text = ChequeEncargadoCompra
                                    CargarDatos()
                                    deFecha.Properties.ReadOnly = True
                                    tNumero.Properties.ReadOnly = True
                                    tNumeroC.Properties.ReadOnly = True
                                    gcEliminarDAC.Enabled = True
                                    SelCuentaCajaChica.Dispose()
                                    meConcepto.Text = FacturasPagadasEncargado
                                    ChequeEncargadoCompra = String.Empty
                                ElseIf ceCajaChica.Checked = False Then
                                    tid.Text = ChequeProveedoresCompra
                                    CargarDatos()
                                    deFecha.Properties.ReadOnly = True
                                    tNumero.Properties.ReadOnly = True
                                    tNumeroC.Properties.ReadOnly = True
                                    gcEliminarDAC.Enabled = True
                                    SelCuentaCajaChica.Dispose()
                                    meConcepto.Text = FacturasPagadasProveedores
                                    ChequeProveedoresCompra = String.Empty
                                End If
                                If tid.EditValue = "" Or tid.EditValue = String.Empty Then
                                    meConcepto.Text = ""
                                    FacturasPagadasProveedores = ""
                                    FacturasPagadasEncargado = ""
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        ElseIf ceCajaChica.Checked = False Then
                            Dim SelCuenta As New xfSelectBancoComprasMultiple
                            SelCuenta.ceCajaChicabanco.Checked = False
                            SelCuenta.glueCatEncargado.Enabled = False
                            Try
                                If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    deFecha.Focus()
                                    Exit Sub
                                End If
                                If ceCajaChica.Checked = True Then
                                    If tid.EditValue = "" Or tid.EditValue = String.Empty Then
                                        ChequeEncargadoCompra = String.Empty
                                        NoChequeEncargadoCompra = String.Empty
                                        CCChequeEncargadoCompra = String.Empty
                                    Else
                                        ChequeEncargadoCompra = tid.EditValue
                                        NoChequeEncargadoCompra = tNumeroC.EditValue
                                        SelCuenta.glueBanco.EditValue = CCChequeEncargadoCompra
                                    End If
                                ElseIf ceCajaChica.Checked = False Then
                                    If tid.EditValue = "" Or tid.EditValue = String.Empty Then
                                        ChequeProveedoresCompra = String.Empty
                                        NoChequeProveedoresCompra = String.Empty
                                        CCChequeProveedoresCompra = String.Empty
                                    Else
                                        ChequeProveedoresCompra = tid.EditValue
                                        NoChequeProveedoresCompra = tNumeroC.EditValue
                                        SelCuenta.glueBanco.EditValue = CCChequeProveedoresCompra
                                    End If
                                End If
                                SelCuenta.ShowDialog(Me)
                                If ceCajaChica.Checked = True Then
                                    tid.Text = ChequeEncargadoCompra
                                    CargarDatos()
                                    deFecha.Properties.ReadOnly = True
                                    tNumero.Properties.ReadOnly = True
                                    tNumeroC.Properties.ReadOnly = True
                                    gcEliminarDAC.Enabled = True
                                    SelCuenta.Dispose()
                                    meConcepto.Text = FacturasPagadasEncargado
                                    ChequeEncargadoCompra = String.Empty

                                ElseIf ceCajaChica.Checked = False Then
                                    tid.Text = ChequeProveedoresCompra
                                    CargarDatos()
                                    deFecha.Properties.ReadOnly = True
                                    tNumero.Properties.ReadOnly = True
                                    tNumeroC.Properties.ReadOnly = True
                                    gcEliminarDAC.Enabled = True
                                    SelCuenta.Dispose()
                                    meConcepto.Text = FacturasPagadasProveedores
                                    ChequeProveedoresCompra = String.Empty
                                End If
                                If tid.EditValue = "" Or tid.EditValue = String.Empty Then
                                    meConcepto.Text = ""
                                    FacturasPagadasProveedores = ""
                                    FacturasPagadasEncargado = ""
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Contabilizar"
                    Dim ds As New DataSet
                    Try
                        If tid.Text <> vbNullString Then
                            ds = objnFG.Consultas(String.Format("SELECT COALESCE(Sum(DebeC$),0),
                                                                                    COALESCE(Sum(HaberC$),0)
                                                                        FROM    bcDocumentosDetalle
                                                                        WHERE IdDocumento = '{0}' 
                                                                                   AND id_empresa = {1}", tid.Text, IdEmpresa), "SumaDetalle")
                            If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                                Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                                If MsgBox("Si guarda el Documento no podra modificarlo mas adelante, Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                                    objnFG.EjecutarComando(String.Format("EXECUTE spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'", IdEmpresa, tid.EditValue, Fecha, meConcepto.Text, Usuario))
                                    Limpiar()
                                    lbBanco.Text = "Banco y Numero de Cuenta:"
                                    deFecha.Focus()
                                    deFecha.EditValue = Now.Date
                                    If ceCajaChica.Checked = True Then
                                        CargarDetalleEncargado(tid.Text)
                                        gcDescripcion.Enabled = True
                                        gcDetalle.Enabled = True
                                        tNumeroC.EditValue = Val(BuscarCheque)
                                        tCambio.Text = Val(BuscarTC())
                                        deFecha.Enabled = True
                                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                                        ChequeEncargadoCompra = String.Empty
                                        FacturasPagadasEncargado = String.Empty
                                    ElseIf ceCajaChica.Checked = False Then
                                        CargarDetalle(tid.Text)
                                        gcDescripcion.Enabled = True
                                        gcDetalle.Enabled = True
                                        tNumeroC.EditValue = Val(BuscarCheque)
                                        tCambio.Text = Val(BuscarTC())
                                        deFecha.Enabled = True
                                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                                        ChequeProveedoresCompra = String.Empty
                                        FacturasPagadasProveedores = String.Empty
                                    End If
                                End If
                            Else
                                MsgBox("No se puede guardar cheque, Detalle esta descuadrado. Porfavor verificar.", MsgBoxStyle.Critical, "Mensaje")
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cambiar Fecha"
                    Dim ds As New DataSet

                    Try
                        Dim sFecha As String = InputBox("Por favor ingrese la nueva fecha a utilizar para este cheque, utilice el formato AAAA/MM/DD, para que sea efectiva", "Ingrese la Nueva Fecha")
                        objnFG.EjecutarComando(String.Format("Execute spCambiarFechaDocumento {0},'{1}','{2}','{3}'", IdEmpresa, tid.Text, sFecha, Usuario))
                        If ceCajaChica.Checked = True Then
                            CargarDetalleEncargado(tid.Text)
                        ElseIf ceCajaChica.Checked = False Then
                            CargarDetalle(tid.Text)
                        End If

                        CargarContadordeDetalleCheque(tid.Text)
                        CargarAuxiliares()
                        gcDetalle.Enabled = True
                        If tid.Text <> vbNullString Then
                            objnFG.EjecutarComando(String.Format("UPDATE bcBancosDetalles 
                                                                            SET NoCheque = {0} 
                                                                            WHERE IdCuenta='{1}' 
                                                                                       AND id_empresa = {2}", tNumeroC.Text, CuentaC, IdEmpresa))
                        End If
                        gcEliminarDAC.Enabled = True
                        ds = objnFG.Consultas(String.Format("SELECT Fecha,
                                                                                TC 
                                                                    FROM    bcDocumentos 
                                                                    WHERE  IdDocumento = '{0}' 
                                                                                 AND id_empresa = {1}", tid.Text, IdEmpresa), "CargarCK")
                        tCambio.EditValue = ds.Tables(0).Rows(0).Item(1)
                        deFecha.EditValue = ds.Tables(0).Rows(0).Item(0)
                        MsgBox("Registro modificado satisfactoriamente")
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Nuevo Cheque"
                    Try
                        Limpiar()
                        lbBanco.Text = "Banco y Numero de Cuenta:"
                        deFecha.Focus()
                        deFecha.EditValue = Now.Date
                        ceCajaChica.Checked = False
                        If ceCajaChica.Checked = True Then
                            CargarDetalleEncargado(tid.Text)
                            gcDescripcion.Enabled = True
                            gcDetalle.Enabled = True
                            tNumeroC.EditValue = "0"
                            tCambio.Text = Val(BuscarTC())
                            deFecha.Enabled = True
                            ChequeEncargadoCompra = String.Empty
                            FacturasPagadasEncargado = String.Empty
                        ElseIf ceCajaChica.Checked = False Then
                            CargarDetalle(tid.Text)
                            gcDescripcion.Enabled = True
                            gcDetalle.Enabled = True
                            tNumeroC.EditValue = "0"
                            tCambio.Text = Val(BuscarTC())
                            deFecha.Enabled = True
                            ChequeProveedoresCompra = String.Empty
                            FacturasPagadasProveedores = String.Empty
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Try
                        Dim ds As New DataSet

                        ds = objnFG.Consultas(String.Format("SELECT Q1.IdArchivo 
                                                FROM    bcCheques AS Q1
                                                WHERE   Q1.id_empresa = {0} 
                                                            AND Q1.IdBanco = {1} 
                                                            AND Q1.IdCuenta = {2} 
                                                            AND Q1.NoCuenta = '{3}'",
                                                                IdEmpresa, IDBanco,
                                                                IdCuenta,
                                                                CuentaB), "Plantilla")
                        Dim dl As New DataSet
                        Dim Informe As New xrPlantillaCheque
                        Dim InformeDos As New xrPlantillaChequeDos
                        Dim InformePlantilla As New xrCheque

                        Dim InformeV As New PlantillaFacturaVoucher

                        'dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                        dl = objnFG.Consultas(String.Format("SELECT  Logo 
                                                FROM    bcBancosDetalles 
                                                WHERE  id_empresa = {0} 
                                                            AND  IdBanco = {1} 
                                                            AND  IdCuenta = {2}", IdEmpresa,
                                                            IDBanco,
                                                            IdCuenta), "Logo")

                        Dim fCF As New xfConfiguraCheques

                        Dim Margenes As New Margins(0, 0, 0, 0)

                        If ds.Tables(0).Rows.Count > 0 Then

                            Informe = fCF.ConfigurarCheque(Informe, IdEmpresa, ds.Tables(0).Rows(0).Item(0), IDBanco, IdCuenta, CuentaB)
                            InformeDos = fCF.ConfigurarCheque(InformeDos, IdEmpresa, ds.Tables(0).Rows(0).Item(0), IDBanco, IdCuenta, CuentaB)

                            Informe.DataSource = Nothing
                            Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirCheque({0},'2021/01/01','2021/01/31','{1}')",
                                                                                    IdEmpresa, tid.Text), "Cheque")

                            InformeDos.DataSource = Nothing
                            InformeDos.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirCheque({0},'2021/01/01','2021/01/31','{1}')",
                                                                                    IdEmpresa, tid.Text), "Cheque")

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

                            If Moneda = "CORDOBAS" Then
                                Informe.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                                Informe.lblDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblHaber.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalDebe.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalHaber.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                Informe.lblMonto.TextFormatString = "{0:###,###,###,##0.00}"
                                Informe.lblDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblHaber.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalDebe.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalHaber.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If

                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = InformePlantilla.PrintingSystem
                                InformePlantilla.xrSRPlantillaUno.ReportSource = Informe
                                InformePlantilla.xrSRPlantillaDos.ReportSource = InformeDos
                                InformePlantilla.Margins = Margenes
                                InformePlantilla.CreateDocument()
                                'Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                'Informe.Margins = Margenes
                                'Informe.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Cheques, por favor verifique", vbOKOnly, "Información")
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class