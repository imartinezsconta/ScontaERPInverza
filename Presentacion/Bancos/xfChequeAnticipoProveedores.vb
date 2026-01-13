Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraEditors
Imports System.IO
Imports System.Drawing.Printing
Imports System.ComponentModel

Public Class xfChequeAnticipoProveedores
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim ritDebeC As New Repository.RepositoryItemTextEdit
    Dim ritHaberC As New Repository.RepositoryItemTextEdit
    Dim ritDebeU As New Repository.RepositoryItemTextEdit
    Dim ritHaberU As New Repository.RepositoryItemTextEdit
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos
    Dim IdRet As Boolean = False

    Dim bER As Boolean

    Public tipoDoc As String

    Dim ColumnaModificad As String = String.Empty

#Region "Numero_TextChanged"
    Private Sub tNumero_TextChanged(sender As Object, e As EventArgs) Handles tNumero.TextChanged
        If tNumero.Text <> vbNullString Then
            Dim largo = Len(CStr(Format(CDbl(tNumero.Text), "#,###.00")))
            Dim decimales = Mid(CStr(Format(CDbl(tNumero.Text), "#,###.00")), largo - 2)
            tEnletras.Text = String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(tNumero.Text - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
        End If
    End Sub
#End Region

#Region "Numero"
    Private Sub tNumero_LostFocus(sender As Object, e As EventArgs) Handles tNumero.LostFocus
    End Sub
#End Region

#Region "Cargar Auxiliares"
    Public Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT Cuenta,
                                                    Descripcion,
                                                    Transaccional 
                                            FROM   cCatalogoContable 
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

        ds = objnFG.Consultas(String.Format("SELECT Q1.IdBanco,
                                                    Q1.IdCuenta,
                                                    Q2.[Nombre Banco],
                                                    Q1.[Nombre de Cuenta],
                                                    Q1.NoCuenta,
                                                    Q1.CuentaContable,
                                                    Q3.Descripcion AS NombreCuenta,
                                                    Q1.ME as MonedaExtranjera,
                                                    Q1.SaldoInicial,
                                                    Q1.NoCheque 
                                            FROM bcBancosDetalles AS Q1 
                                            INNER JOIN bcBancos AS Q2 
                                                ON Q1.IdBanco = Q2.IdBanco 
                                                AND Q2.id_empresa = {0} 
                                            INNER JOIN cCatalogoContable AS Q3 
                                                ON Q1.CuentaContable = Q3.Cuenta 
                                                AND Q3.id_empresa = {0}
                                            WHERE Q1.id_empresa = {0} And Q1.Activa = 1;", IdEmpresa), "Bancos")
        gluevBanco.Columns.Clear()
        glueBanco.Properties.DataSource = ds.Tables(0)
        glueBanco.Properties.ValueMember = "CuentaContable"
        glueBanco.Properties.DisplayMember = "Nombre Banco"
        gluevBanco.OptionsView.ColumnAutoWidth = False
        gluevBanco.BestFitColumns()
        glueBanco.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("SELECT Q3.TipoProveedor,
                                                    Q3.IdProveedor, 
                                                    Q1.RUC, 
                                                    Q1.[Razon Social], 
                                                    Q1.[Gran Contribuyente],
                                                    Q1.Contacto As [Cheque a Nombre De], 
                                                    Q4.[Cuenta Contable] As [Cuenta Pasivo],
                                                    Q2.Descripcion As [Nombre Cuenta] 
                                            FROM ciProveedoresClasificacion AS Q3
                                            INNER JOIN ciProveedores AS Q1 
                                                ON Q3.id_empresa = Q1.id_empresa 
                                                AND Q3.IdProveedor = Q1.IdProveedor
                                            INNER JOIN ciTipoProveedor AS Q4 
                                                ON Q3.id_empresa = Q4.id_empresa 
                                                AND Q3.IdTipoProveedor = Q4.IdTipoProveedor
                                            INNER JOIN cCatalogoContable AS Q2 
                                                ON Q4.id_empresa = Q2.id_empresa 
                                                AND Q4.[Cuenta Contable] = Q2.Cuenta
                                            WHERE Q1.id_empresa = {0}", IdEmpresa), "Proveedores")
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
                                                ON fe.id_empresa = cc.id_empresa 
                                                AND fe.CtaContableActivo = cc.Cuenta
                                            INNER JOIN cCatalogoContable AS cc2 
                                                ON fe.id_empresa = cc2.id_empresa 
                                                AND fe.CtaContablePasivo = cc2.Cuenta
                                            INNER JOIN cCatalogoContable AS cc3 
                                                ON fe.id_empresa = cc3.id_empresa 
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
                                                WHERE IdDocumento = '{0}' 
                                                AND id_empresa = {1}", IdDocumento, IdEmpresa), "ChequeDetalle")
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

            gvDetalleCheque.Columns("RUC").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Razon Social").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Factura").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Sub Total").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Fecha Emision").OptionsColumn.AllowEdit = False

            gvDetalleCheque.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleCheque.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleCheque.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleCheque.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "{0:n2}")
            gvDetalleCheque.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "{0:n2}")
            gvDetalleCheque.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "{0:n2}")
            gvDetalleCheque.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "{0:n2}")
            CargarContadordeDetalleCheque(tid.Text)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        gvDetalleCheque.OptionsView.ColumnAutoWidth = False
    End Sub

    Public Sub CargarDetalleEncargado(ByVal IdDocumento As String)
        Dim ds As New DataSet
        Try
            CargarAuxiliares()
            ds = objnFG.Consultas(String.Format("SELECT IdDocumento,
                                                        Linea, 
                                                        CuentaContable, 
                                                        [NombreCuenta], 
                                                        Coalesce(IdCentroCosto,0) AS IdCentroCosto,
                                                        Documento, 
                                                        DebeC$, 
                                                        HaberC$, 
                                                        DebeU$, 
                                                        HaberU$,
                                                        Encargado,
                                                        Factura,
                                                        [Sub Total],
                                                        [Fecha Emision],
                                                        Coalesce(IdRetencion,0) As IdRetencion,
                                                        Coalesce([Numero Retencion],'') As [Numero Retencion]
                                                FROM bcDocumentosDetalle
                                                WHERE IdDocumento = '{0}' 
                                                AND id_empresa = {1}", IdDocumento, IdEmpresa), "ChequeDetalle")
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

            gvDetalleCheque.Columns("Factura").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Sub Total").OptionsColumn.AllowEdit = False
            gvDetalleCheque.Columns("Fecha Emision").OptionsColumn.AllowEdit = False

            gvDetalleCheque.Columns("DebeC$").ColumnEdit = ritDebeC
            gvDetalleCheque.Columns("HaberC$").ColumnEdit = ritHaberC
            gvDetalleCheque.Columns("DebeU$").ColumnEdit = ritDebeU
            gvDetalleCheque.Columns("HaberU$").ColumnEdit = ritHaberU

            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.GroupSummary.Add()
            gvDetalleCheque.Columns.Item("DebeC$").Summary.Add(Data.SummaryItemType.Sum, "DebeC$", "{0:n2}")
            gvDetalleCheque.Columns.Item("HaberC$").Summary.Add(Data.SummaryItemType.Sum, "HaberC$", "{0:n2}")
            gvDetalleCheque.Columns.Item("DebeU$").Summary.Add(Data.SummaryItemType.Sum, "DebeU$", "{0:n2}")
            gvDetalleCheque.Columns.Item("HaberU$").Summary.Add(Data.SummaryItemType.Sum, "HaberU$", "{0:n2}")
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
            gvDetalleCheque.GetFocusedRowCellValue("CuentaContable"), IdEmpresa), "Consulta")
            gvDetalleCheque.SetFocusedRowCellValue("NombreCuenta", ds.Tables(0).Rows(0).Item(0))
            bER = ds.Tables(0).Rows(0).Item(1)
            IdRet = dt.Tables(0).Rows(0).Item(0)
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
                                                FROM cTasaCambio 
                                                WHERE Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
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

#Region "BuscarCheque"
    Private Function BuscarCheque() As Double
        Dim ch As New DataSet
        Try
            ch = objnFG.Consultas(String.Format("SELECT CASE WHEN MAX(NoCheque) IS NULL 
                                                        THEN 1 
                                                        ELSE MAX(NoCheque) + 1 
                                                        END 
                                                FROM   bcBancosDetalles 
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
    Private Sub CargarContadordeDetalleCheque(id As String)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Max(Linea) IS NULL 
                                                                            THEN 0 
                                                                            ELSE Max(Linea) 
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
    Private Sub xfChequeAnticipoProveedores_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            Dim ds As New DataSet

            teCiudadCheque.EditValue = My.Settings.CiudadCheque
            CargarAuxiliares()

            With Me.glueBanco.Properties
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

            If ModCheque Then
                glueBanco.EditValue = NombreCuenta
                gcEliminarDAC.Enabled = True
            End If
            seCuentaDetalle.Value = 0
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Limpiar"
    Private Sub Limpiar()
        Try
            gvDetalleCheque.Columns.Clear()
            gcDetalleCheque.DataSource = Nothing
            tBeneficiario.Text = String.Empty
            tNumero.Text = String.Empty
            tNumeroC.Text = String.Empty
            tEnletras.Text = String.Empty
            tCuentaB.Text = String.Empty
            tMoneda.Text = String.Empty
            tCuentaC.Text = String.Empty
            deFecha.EditValue = String.Empty

            teRUC.EditValue = vbNullString
            teRazonSocial.EditValue = vbNullString
            teNoFactura.EditValue = vbNullString
            teST.EditValue = 0.00
            deFechaEmision.EditValue = Nothing

            tid.Text = String.Empty
            tCambio.Text = BuscarTC()
            meConcepto.Text = String.Empty
            glueProveedor.EditValue = -1
            glueEncargado.EditValue = -1

            CargarAuxiliares()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Validar"
    Private Function Validar() As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Cuenta IS NULL 
                                                                            THEN ''
                                                                            ELSE Cuenta 
                                                                            END 
                                                                FROM    mseConfiguracion 
                                                                WHERE id_empresa = {0} 
                                                                           AND Id = 12", IdEmpresa), "CuentadeAnticipo")
        Validar = True
        If Me.tBeneficiario.Text = vbNullString Then
            MsgBox("El Nombre del Beneficiario es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tBeneficiario.Select()
        ElseIf deFecha.EditValue = vbNullString Then
            MsgBox("Especificar una Fecha válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.deFecha.Select()
        ElseIf meConcepto.Text = vbNullString Then
            MsgBox("Especificar Concepto de la Transacción", vbOKOnly, "Advertencia")
            Validar = False
            Me.meConcepto.Select()
        ElseIf tNumero.Text = 0 Then
            MsgBox("El monto no puede ser cero", vbOKOnly, "Advertencia")
            Validar = False
            Me.tNumero.Select()
        ElseIf ds.Tables(0).Rows(0).Item(0) = vbNullString Or ds.Tables(0).Rows(0).Item(0) = "" Then
            MsgBox("Para poder continuar debe de Configurar la Cuenta Contable para Anticipos a Proveedores en la Opcion Configuración del Módulo de Contabilidad", vbOKOnly, "Advertencia")
            Validar = False
            meConcepto.Select()
        ElseIf Me.glueBanco.EditValue = vbNullString Then
            MsgBox("Debe Espeificar Cuenta Banacaria", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBanco.Select()
        ElseIf glueProveedor.EditValue <= 0 Then
            MsgBox("Debe seleccionar el Proveedor al que se le otorgará el Anticipo para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueProveedor.Select()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Select()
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
                        objeDocumentos.IdTipoMovimiento = 17
                    ElseIf ceCajaChica.Checked = False Then
                        objeDocumentos.IdTipoMovimiento = 8
                    End If

                    objeDocumentos.Banco = Banco
                    objeDocumentos.IdBanco = IDBanco
                    objeDocumentos.IdCuenta = IdCuenta
                    objeDocumentos.Transaccion = False
                    objeDocumentos.NoCuenta = CuentaB
                    objeDocumentos.NoDocumento = tNumeroC.EditValue
                    objeDocumentos.Beneficiario = tBeneficiario.Text
                    objeDocumentos.IdProveedor = IdProveedor
                    objeDocumentos.IdEncargado = IdEncargado
                    If IdEncargado = 0 Then
                        objeDocumentos.Encargado = ""
                    Else
                        IIf(IdEncargado = 0, "", glueEncargado.GetSelectedDataRow("Encargado"))
                    End If
                    objeDocumentos.CajaChica = ceCajaChica.Checked

                    objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                      Format(Month(deFecha.EditValue), "00"),
                                                                                                      Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    objeDocumentos.Concepto = meConcepto.Text


                    If Moneda = "CORDOBAS" Then
                        objeDocumentos.MontoC = tNumero.Text
                        objeDocumentos.MontoU = (tNumero.Text / tCambio.Text)
                    ElseIf Moneda = "DOLARES" Then
                        objeDocumentos.MontoU = tNumero.Text
                        objeDocumentos.MontoC = (tNumero.Text * tCambio.Text)
                    End If
                    objeDocumentos.TC = Val(tCambio.EditValue)
                    objeDocumentos.TCP = Val(teTCP.EditValue)
                    objeDocumentos.MontoLetras = tEnletras.Text
                    objeDocumentos.Conciliado = False
                    objeDocumentos.Anulado = False
                    objeDocumentos.CajaChica = False
                    objeDocumentos.Contabilizado = False
                    objeDocumentos.Comentario = ""
                    objeDocumentos.AsientoContable = ""
                    objeDocumentos.FechaConciliacion = ""
                    objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                    objeDocumentos.Uc = Usuario
                    objeDocumentos.Um = Usuario

                    objeDocumentosD.Linea = gvDetalleCheque.GetFocusedRowCellValue("Linea")
                    objeDocumentosD.Documento = gvDetalleCheque.GetFocusedRowCellValue("Documento")

                    objeDocumentosD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                    objeDocumentosD.RazonSocial = IIf(teRazonSocial.EditValue = "", "", teRazonSocial.EditValue)
                    objeDocumentosD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                    objeDocumentosD.SubTotal = Val(teST.EditValue)
                    objeDocumentosD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("IdRetencion"))
                    If gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                        objeDocumentosD.NumeroRetencion = ""
                    Else
                        objeDocumentosD.NumeroRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion"))
                    End If

                    objeDocumentosD.CuentaC = gvDetalleCheque.GetFocusedRowCellValue("CuentaContable")
                    objeDocumentosD.NombreCuenta = gvDetalleCheque.GetFocusedRowCellValue("NombreCuenta")
                    objeDocumentosD.IdCentroCosto = gvDetalleCheque.GetFocusedRowCellValue("IdCentroCosto")

                    If gvDetalleCheque.GetFocusedRowCellValue("Linea") > 0 Then
                        Select Case ColumnaModificad
                            Case "DebeC$"
                                objeDocumentosD.DebeC = gvDetalleCheque.GetFocusedRowCellValue("DebeC$")
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.DebeU = Math.Round(Val(gvDetalleCheque.GetFocusedRowCellValue("DebeC$")) / Val(tCambio.EditValue), 2, MidpointRounding.AwayFromZero)
                                objeDocumentosD.HaberU = 0
                            Case "HaberC$"
                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.HaberC = Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$"))
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberU = Math.Round(Val(gvDetalleCheque.GetFocusedRowCellValue("HaberC$")) / Val(tCambio.EditValue), 2, MidpointRounding.AwayFromZero)
                            Case "DebeU$"
                                objeDocumentosD.DebeC = Math.Round(gvDetalleCheque.GetFocusedRowCellValue("DebeU$") * Val(tCambio.EditValue), 2, MidpointRounding.AwayFromZero)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.DebeU = Val(gvDetalleCheque.GetFocusedRowCellValue("DebeU$"))
                                objeDocumentosD.HaberU = 0
                            Case "HaberU$"
                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.HaberC = Math.Round(Val(gvDetalleCheque.GetFocusedRowCellValue("HaberU$")) * Val(tCambio.EditValue), 2, MidpointRounding.AwayFromZero)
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

                    objeDocumentosD.Um = Usuario

                    ObjnDocumentos.acDocumentosAnticiposProveedores(objeDocumentos, objeDocumentosD)
                    tid.Text = objeDocumentos.IdDocumento

                    If ceCajaChica.Checked = True Then
                        CargarDetalleEncargado(tid.Text)
                    ElseIf ceCajaChica.Checked = False Then
                        CargarDetalle(tid.Text)
                    End If
                    CargarAuxiliares()
                    CargarContadordeDetalleCheque(tid.Text)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
                CargarDetalle(tid.Text)
            End Try
        Else
            'MsgBox("No se puede modificar Detalle de la Cuenta Banco", vbOKOnly, "Advertencia")
            If Moneda = "CORDOBAS" Then
                gvDetalleCheque.SetFocusedRowCellValue("DebeC$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("DebeU$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("HaberC$", Val(tNumero.EditValue))
                gvDetalleCheque.SetFocusedRowCellValue("HaberU$", Math.Round(Val(tNumero.EditValue) / Val(tCambio.EditValue), 2, MidpointRounding.AwayFromZero))
            ElseIf Moneda = "DOLARES" Then
                gvDetalleCheque.SetFocusedRowCellValue("DebeC$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("DebeU$", 0)
                gvDetalleCheque.SetFocusedRowCellValue("HaberC$", Math.Round(Val(tNumero.EditValue) * Val(tCambio.EditValue), 2, MidpointRounding.AwayFromZero))
                gvDetalleCheque.SetFocusedRowCellValue("HaberU$", Val(tNumero.EditValue))
            End If
            CargarDetalle(tid.Text)
            CargarAuxiliares()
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
        ElseIf IdRet And vIdRet <> 0 And vNumeroRet = "" Then
            e.Valid = False
            Vista.SetColumnError(cNumeroRet, "Debe especificar el número de retención para continuar")
        End If
    End Sub

#End Region

#Region "ComprobanteCuadrado"
    Private Function ComprobanteCuadrado(ByRef Mensaje As String) As Boolean
        Dim ds As New DataSet
        If tid.Text <> vbNullString Then
            ds = objnFG.Consultas(String.Format("SELECT 
                                                                                CASE WHEN Sum(DebeC$) IS NULL 
                                                                                         THEN 0 
                                                                                         ELSE Sum(DebeC$) 
                                                                                END, 
                                                                                CASE WHEN Sum(HaberC$) IS NULL 
                                                                                         THEN 0 
                                                                                         ELSE Sum(HaberC$) 
                                                                                END 
                                                                    FROM    bcDocumentosDetalle 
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

#Region "Detalle_Click"
    Private Sub sbDetalle_Click(sender As Object, e As EventArgs) Handles sbDetalle.Click
        Dim ds As New DataSet

        deFechaEmision.EditValue = deFecha.EditValue

        tipoDoc = "CHEQUE"
        If tCambio.EditValue = 0 Then
            MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
        Else
            If ValidarNoCheque() = True Then
                Try
                    If Validar() = True Then
                        ds = objnFG.Consultas(String.Format("SELECT COALESCE(Q1.Cuenta,''),
                                                                    Q2.Descripcion 
                                                            FROM mseConfiguracion AS Q1 
                                                            INNER JOIN cCatalogoContable AS Q2 
                                                                ON Q1.id_empresa = Q2.id_empresa 
                                                                AND Q1.Cuenta = Q2.Cuenta
                                                            WHERE Q1.id_empresa = {0} 
                                                            AND Q1.Id = 12", IdEmpresa), "CuentadeAnticipo")
                        objeDocumentos.IdEmpresa = IdEmpresa
                        objeDocumentos.IdDocumento = IIf(tid.Text = vbNullString, "", tid.Text)
                        objeDocumentos.IdBanco = IDBanco
                        objeDocumentos.IdCuenta = IdCuenta

                        If ceCajaChica.Checked = True Then
                            objeDocumentos.IdTipoMovimiento = 17
                            objeDocumentos.Banco = Banco
                            objeDocumentos.NoCuenta = CuentaB
                            objeDocumentos.NoDocumento = tNumeroC.Text
                            objeDocumentos.Transaccion = False
                            objeDocumentos.Beneficiario = tBeneficiario.Text
                            objeDocumentos.IdProveedor = 0
                            objeDocumentos.IdEncargado = IIf(glueEncargado.EditValue = -1, 0, glueEncargado.EditValue)
                            objeDocumentos.Encargado = glueEncargado.GetSelectedDataRow("Encargado")
                            objeDocumentos.CajaChica = ceCajaChica.Checked

                            objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                                  Format(Month(deFecha.EditValue), "00"),
                                                                                                                     Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                            objeDocumentos.Concepto = meConcepto.Text
                            If Moneda = "CORDOBAS" Then
                                objeDocumentos.MontoC = Val(tNumero.EditValue)
                                objeDocumentos.MontoU = Math.Round((Val(tNumero.EditValue) / Val(teTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                            ElseIf Moneda = "DOLARES" Then
                                objeDocumentos.MontoU = Val(tNumero.EditValue)
                                objeDocumentos.MontoC = Math.Round((Val(tNumero.EditValue) * Val(teTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                            End If

                            objeDocumentos.TC = Val(tCambio.EditValue)
                            objeDocumentos.TCP = Val(teTCP.EditValue)
                            objeDocumentos.MontoLetras = tEnletras.Text
                            objeDocumentos.Conciliado = False
                            objeDocumentos.Anulado = False
                            objeDocumentos.Comentario = ""
                            objeDocumentos.AsientoContable = ""
                            objeDocumentos.FechaConciliacion = ""
                            objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                            objeDocumentos.Uc = Usuario
                            objeDocumentos.Um = Usuario
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Cheque No." & tNumeroC.Text
                            objeDocumentosD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                            objeDocumentosD.RazonSocial = IIf(teRazonSocial.EditValue = "", "", teRazonSocial.EditValue)
                            objeDocumentosD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                            objeDocumentosD.SubTotal = Val(teST.EditValue)
                            objeDocumentosD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("IdRetencion"))
                            If gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                                objeDocumentosD.NumeroRetencion = ""
                            Else
                                objeDocumentosD.NumeroRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion"))
                            End If

                            objeDocumentosD.CuentaC = CuentaC
                            objeDocumentosD.NombreCuenta = NombreCuenta
                            objeDocumentosD.IdCentroCosto = 0
                            If Moneda = "CORDOBAS" Then
                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = Val(tNumero.EditValue)
                                objeDocumentosD.HaberU = Math.Round(Val(tNumero.EditValue) / Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)
                            ElseIf Moneda = "DOLARES" Then
                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = Math.Round(Val(tNumero.EditValue) * Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)
                                objeDocumentosD.HaberU = Val(tNumero.EditValue)
                            End If
                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentosAnticiposProveedores(objeDocumentos, objeDocumentosD)
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Cheque No." & tNumeroC.Text

                            If glueProveedor.EditValue = -1 Then
                                objeDocumentosD.RUC = ""
                                objeDocumentosD.RazonSocial = ""
                            ElseIf glueProveedor.EditValue <> -1 Then
                                objeDocumentosD.RUC = glueProveedor.GetSelectedDataRow("RUC")
                                objeDocumentosD.RazonSocial = glueProveedor.GetSelectedDataRow("Razon Social")
                            End If

                            objeDocumentosD.Factura = ""
                            objeDocumentosD.SubTotal = Val(tNumero.EditValue)
                            objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("IdRetencion"))
                            If gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                                objeDocumentosD.NumeroRetencion = ""
                            Else
                                objeDocumentosD.NumeroRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion"))
                            End If

                            objeDocumentosD.CuentaC = glueEncargado.GetSelectedDataRow("CtaContableActivo") 'dsp.Tables(0).Rows(0).Item(0)
                            objeDocumentosD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Activo")  'cambio realizado
                            objeDocumentosD.IdCentroCosto = 0


                            If Moneda = "CORDOBAS" Then
                                objeDocumentosD.DebeC = Val(tNumero.EditValue)
                                objeDocumentosD.DebeU = Val(tNumero.EditValue) / Val(teTCP.EditValue)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0
                            ElseIf Moneda = "DOLARES" Then
                                objeDocumentosD.DebeC = Val(tNumero.EditValue) * Val(teTCP.EditValue)
                                objeDocumentosD.DebeU = Val(tNumero.EditValue)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0
                            End If

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentosAnticiposProveedores(objeDocumentos, objeDocumentosD)

                            tid.Text = objeDocumentos.IdDocumento
                            If ceCajaChica.Checked = True Then
                                CargarDetalleEncargado(tid.Text)
                            ElseIf ceCajaChica.Checked = False Then
                                CargarDetalle(tid.Text)
                            End If
                            CargarContadordeDetalleCheque(tid.Text)
                            CargarAuxiliares()


                            '///////////////////////////////

                        ElseIf ceCajaChica.Checked = False Then
                            objeDocumentos.IdTipoMovimiento = 8
                            objeDocumentos.Banco = Banco
                            objeDocumentos.NoCuenta = CuentaB
                            objeDocumentos.NoDocumento = tNumeroC.Text
                            objeDocumentos.Transaccion = False
                            objeDocumentos.Beneficiario = tBeneficiario.Text
                            objeDocumentos.IdProveedor = IIf(glueProveedor.EditValue = -1, 0, glueProveedor.EditValue)
                            objeDocumentos.IdEncargado = 0
                            objeDocumentos.Encargado = ""
                            objeDocumentos.CajaChica = False
                            objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                                  Format(Month(deFecha.EditValue), "00"),
                                                                                                                      Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                            objeDocumentos.Concepto = meConcepto.Text
                            If Moneda = "CORDOBAS" Then
                                objeDocumentos.MontoC = Val(tNumero.EditValue)
                                objeDocumentos.MontoU = Math.Round((Val(tNumero.EditValue) / Val(teTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                            ElseIf Moneda = "DOLARES" Then
                                objeDocumentos.MontoU = Val(tNumero.EditValue)
                                objeDocumentos.MontoC = Math.Round((Val(tNumero.EditValue) * Val(teTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                            End If
                            objeDocumentos.TC = Val(tCambio.EditValue)
                            objeDocumentos.TCP = Val(teTCP.EditValue)
                            objeDocumentos.MontoLetras = tEnletras.Text
                            objeDocumentos.Conciliado = False
                            objeDocumentos.Anulado = False
                            objeDocumentos.Comentario = ""
                            objeDocumentos.AsientoContable = ""
                            objeDocumentos.FechaConciliacion = ""
                            objeDocumentos.CajaChica = 0
                            objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                            objeDocumentos.Uc = Usuario
                            objeDocumentos.Um = Usuario
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Cheque No." & tNumeroC.Text
                            objeDocumentosD.RUC = IIf(teRUC.EditValue = "", "", teRUC.EditValue)
                            objeDocumentosD.RazonSocial = IIf(teRazonSocial.EditValue = "", "", teRazonSocial.EditValue)
                            objeDocumentosD.Factura = IIf(teNoFactura.EditValue = "", "", teNoFactura.EditValue)
                            objeDocumentosD.SubTotal = Val(teST.EditValue)
                            objeDocumentosD.FechaEmision = Format(deFechaEmision.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("IdRetencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("IdRetencion"))
                            If gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion") Is Nothing Then
                                objeDocumentosD.NumeroRetencion = ""
                            Else
                                objeDocumentosD.NumeroRetencion = IIf(IsDBNull(gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion")), 0, gvDetalleCheque.GetFocusedRowCellValue("Numero Retencion"))
                            End If

                            objeDocumentosD.CuentaC = CuentaC
                            objeDocumentosD.NombreCuenta = NombreCuenta
                            objeDocumentosD.IdCentroCosto = 0
                            If Moneda = "CORDOBAS" Then
                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = Val(tNumero.EditValue)
                                objeDocumentosD.HaberU = Math.Round(Val(tNumero.EditValue) / Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)
                            ElseIf Moneda = "DOLARES" Then
                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = Math.Round(Val(tNumero.EditValue) * Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)
                                objeDocumentosD.HaberU = Val(tNumero.EditValue)
                            End If
                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentosAnticiposProveedores(objeDocumentos, objeDocumentosD)
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Cheque No." & tNumeroC.Text

                            If glueProveedor.EditValue = -1 Then
                                objeDocumentosD.RUC = ""
                                objeDocumentosD.RazonSocial = ""
                            ElseIf glueProveedor.EditValue <> -1 Then
                                objeDocumentosD.RUC = glueProveedor.GetSelectedDataRow("RUC")
                                objeDocumentosD.RazonSocial = glueProveedor.GetSelectedDataRow("Razon Social")
                            End If

                            objeDocumentosD.Factura = ""
                            objeDocumentosD.SubTotal = Val(tNumero.EditValue)
                            objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                            objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                            objeDocumentosD.IdCentroCosto = 0


                            If Moneda = "CORDOBAS" Then
                                objeDocumentosD.DebeC = Val(tNumero.EditValue)
                                objeDocumentosD.DebeU = Val(tNumero.EditValue) / Val(teTCP.EditValue)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0
                            ElseIf Moneda = "DOLARES" Then
                                objeDocumentosD.DebeC = Val(tNumero.EditValue) * Val(teTCP.EditValue)
                                objeDocumentosD.DebeU = Val(tNumero.EditValue)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0
                            End If

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentosAnticiposProveedores(objeDocumentos, objeDocumentosD)
                            tid.Text = objeDocumentos.IdDocumento
                            If ceCajaChica.Checked = True Then
                                CargarDetalleEncargado(tid.Text)
                            ElseIf ceCajaChica.Checked = False Then
                                CargarDetalle(tid.Text)
                            End If

                            CargarContadordeDetalleCheque(tid.Text)
                            CargarAuxiliares()
                        End If

                        gcDetalle.Enabled = True
                        If tid.Text <> vbNullString Then
                            objnFG.EjecutarComando(String.Format("UPDATE bcBancosDetalles 
                                                                  SET 
                                                                        NoCheque = {0} 
                                                                  WHERE NoCuenta = '{1}' 
                                                                  AND id_empresa = {2}",
                                                                 Val(tNumeroC.EditValue),
                                                                 Trim(CuentaB),
                                                                 IdEmpresa))
                        End If
                        sbDetalle.Enabled = False
                        sbGuardarTodo.Enabled = True
                        sbGuardar.Enabled = True
                        gcEliminarDAC.Enabled = True
                        sbNuevo.Enabled = True
                        sbCambiarFecha.Enabled = True
                        End If

                Catch ex As Exception
                    MsgBox(ex.Message)
                    If ceCajaChica.Checked = True Then
                        CargarDetalleEncargado(tid.Text)
                    ElseIf ceCajaChica.Checked = False Then
                        CargarDetalle(tid.Text)
                    End If
                End Try
            End If
        End If
    End Sub
#End Region
#Region "ValidarNoCheque"

    Private Function ValidarNoCheque() As Boolean
        Try
            ValidarNoCheque = True
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("SELECT Q1.IdDocumento,
                                                        Q1.NoDocumento,
                                                        Q2.CuentaContable 
                                                FROM bcDocumentos AS Q1 
                                                INNER JOIN bcDocumentosDetalle AS Q2 
                                                    ON Q1.IdDocumento = Q2.IdDocumento 
                                                    AND Q2.id_empresa = {2} 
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

#Region "Imprimir"
    Private Sub SbImprimir_Click(sender As Object, e As EventArgs) Handles SbImprimir.Click
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT Q1.IdArchivo 
                                                FROM   bcCheques AS Q1
                                                WHERE Q1.id_empresa = {0} 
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

            dl = objnFG.Consultas(String.Format("SELECT Logo 
                                                FROM   bcBancosDetalles 
                                                WHERE id_empresa = {0} 
                                                            AND IdBanco = {1} 
                                                            AND IdCuenta = {2}", IdEmpresa,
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
    End Sub

#End Region

#Region "Cancelar"
    Private Sub sbCancelar_Click(sender As Object, e As EventArgs)
        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If MsgBox("Si cancela este documento, No podra recuperarlo para editarlo mas adelante, Esta Seguro de Proceder?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
            objnFG.EjecutarComando(String.Format("DELETE FROM bcDocumentosDetalle 
                                                                        WHERE           IdDocumento = '{0}' 
                                                                                              AND id_empresa = {1}", tid.EditValue, IdEmpresa))
            objnFG.EjecutarComando(String.Format("DELETE FROM bcDocumentos 
                                                                        WHERE           IdDocumento = '{0}' 
                                                                                             AND id_empresa = {1}", tid.EditValue, IdEmpresa))
            MsgBox("Modificar el consecutivo de Cheque en Bancos si se ve afectado por este Documento", MsgBoxStyle.Critical, "Advertencia")
            Close()
        End If
    End Sub
#End Region

#Region "Guardar"
    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        Dim ds As New DataSet
        Try
            If tid.Text <> vbNullString Then
                ds = objnFG.Consultas(String.Format("SELECT CASE WHEN Sum(DebeC$) IS NULL 
                                                                THEN 0 
                                                                ELSE Sum(DebeC$) 
                                                            END,
                                                            CASE WHEN Sum(HaberC$) IS NULL 
                                                                THEN 0 
                                                                ELSE Sum(HaberC$) 
                                                            END 
                                                    FROM bcDocumentosDetalle
                                                    WHERE IdDocumento = '{0}' 
                                                    AND id_empresa = {1}", tid.Text, IdEmpresa), "SumaDetalle")
                If ds.Tables(0).Rows(0).Item(0) = ds.Tables(0).Rows(0).Item(1) Then
                    Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                  Format(Month(deFecha.EditValue), "00"),
                                                                                                  Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    If MsgBox("Si guarda el Documento no podra modificarlo mas adelante, Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                        objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'",
                                                                                    IdEmpresa,
                                                                                    tid.EditValue,
                                                                                    Fecha,
                                                                                    meConcepto.Text,
                                                                                    Usuario))
                        sbGuardar.Enabled = False
                        SbImprimir.Enabled = True
                        sbGuardarTodo.Enabled = False
                        gcEliminarDAC.Enabled = False
                        gcDetalle.Enabled = False
                        Limpiar()
                    End If
                Else
                    MsgBox("No se puede guardar cheque, Detalle esta descuadrado. Porfavor verificar.", MsgBoxStyle.Critical, "Mensaje")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Eliminar DAC"
    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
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
                    CargarDetalle(tid.Text)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
#End Region

#Region "Nuevo"
    Private Sub sbNuevo_Click(sender As Object, e As EventArgs) Handles sbNuevo.Click
        Try
            Limpiar()
            CargarAuxiliares()
            ActualizarDatosBanco()

            lbBanco.Text = String.Format("Cheque del Banco {0} con la Cuenta : {1}", Banco.ToUpper, CuentaB.ToUpper)
            If Moneda = "CORDOBAS" Then
                lbmoneda.Text = "C$"
            ElseIf Moneda = "DOLARES" Then
                lbmoneda.Text = "U$"
            End If
            deFecha.Focus()
            deFecha.EditValue = Now.Date
            CargarDetalle(tid.Text)
            gcDescripcion.Enabled = True
            gcDetalle.Enabled = False
            sbDetalle.Enabled = True
            tNumeroC.EditValue = Val(BuscarCheque)
            tCambio.EditValue = Val(BuscarTC())
            teTCP.EditValue = Val(tCambio.EditValue)
            gcEliminarDAC.Enabled = False
            sbNuevo.Enabled = False
            deFecha.Enabled = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "Cambiar Fecha"
    Private Sub sbCambiarFecha_Click(sender As Object, e As EventArgs) Handles sbCambiarFecha.Click
        Dim ds As New DataSet

        Try
            Dim sFecha As String = InputBox("Por favor ingrese la nueva fecha a utilizar para este cheque, utilice el formato AAAA/MM/DD, para que sea efectiva", "Ingrese la Nueva Fecha")
            objnFG.EjecutarComando(String.Format("Execute spCambiarFechaDocumento 
                                                    {0},
                                                    '{1}',
                                                    '{2}',
                                                    '{3}'",
                                                    IdEmpresa,
                                                    tid.Text,
                                                    sFecha,
                                                    Usuario))
            CargarDetalle(tid.Text)
            CargarContadordeDetalleCheque(tid.Text)
            CargarAuxiliares()
            gcDetalle.Enabled = True
            If tid.Text <> vbNullString Then
                objnFG.EjecutarComando(String.Format("UPDATE bcBancosDetalles 
                                                    Set NoCheque = {0} 
                                                    WHERE IdCuenta='{1}' 
                                                                AND id_empresa = {2}",
                                                    tNumeroC.Text,
                                                    CuentaC,
                                                    IdEmpresa))
            End If
            sbDetalle.Enabled = False
            sbGuardarTodo.Enabled = True
            sbGuardar.Enabled = True
            gcEliminarDAC.Enabled = True
            sbNuevo.Enabled = True
            sbCambiarFecha.Enabled = True
            ds = objnFG.Consultas(String.Format("SELECT 
                                                    Fecha,
                                                    TC,
                                                    TCParalelo 
                                                FROM bcDocumentos 
                                                WHERE IdDocumento = '{0}' 
                                                AND id_empresa = {1}",
                                                tid.Text,
                                                IdEmpresa), "CargarCK")
            tCambio.EditValue = ds.Tables(0).Rows(0).Item(1)
            teTCP.EditValue = ds.Tables(0).Rows(0).Item(2)
            deFecha.EditValue = ds.Tables(0).Rows(0).Item(0)
            MsgBox("Registro modificado satisfactoriamente")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Guardar Todo"
    Private Sub sbGuardarTodo_Click(sender As Object, e As EventArgs) Handles sbGuardarTodo.Click
        tipoDoc = "CHEQUE"


        If ceCajaChica.Checked = True Then
            If tCambio.EditValue = 0 Then
                MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
            Else
                'If ValidarNoCheque() Then
                Try
                    objnFG.EjecutarComando(String.Format("  UPDATE dbo.bcDocumentos
                                                            SET 
                                                                    Fecha = '{0}',
                                                                    IdTipoDocumento = 17,
                                                                    Banco = '{1}',
                                                                    NoDocumento = '{2}',
                                                                    IdFactura = 0,
                                                                    Transaccion = 0,
                                                                    Beneficiario = '{3}',
                                                                    IdProveedor = 0,
                                                                    Concepto = '{4}',
                                                                    MontoC$ = {5},
                                                                    MontoU$ = {6},
                                                                    TC = {7},
                                                                    TCParalelo = {15},
                                                                    MontoLetras = '{8}',
                                                                    Contabilizado = 0,
                                                                    AsientoContable = '',
                                                                    Conciliado = 0,
                                                                    Comentario = '',
                                                                    Moneda = '{9}',
                                                                    um = '{10}',
                                                                    fm = GETDATE()
                                                            WHERE id_empresa = {11} 
                                                            AND IdBanco = {12}
                                                            AND IdCuenta = {13} 
                                                            AND IdDocumento = '{14}'",
                                    String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                    Format(Month(deFecha.EditValue), "00"),
                                    Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")),
                                    Banco,
                                    tNumeroC.Text,
                                    tBeneficiario.Text,
                                    meConcepto.Text,
                                    IIf(Moneda = "CORDOBAS", Val(tNumero.EditValue), Math.Round(Val(tNumero.EditValue) * Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)),
                                    IIf(Moneda = "DOLARES", Val(tNumero.EditValue), Math.Round(Val(tNumero.EditValue) / Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)), Val(teTCP.EditValue), tEnletras.Text,
                                    IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares"), Usuario, IdEmpresa, IDBanco, IdCuenta, tid.Text, Val(teTCP.EditValue)))
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")

                    CargarDetalleEncargado(tid.Text)
                    CargarContadordeDetalleCheque(tid.Text)
                    CargarAuxiliares()
                    gcDetalle.Enabled = True
                    If tid.Text <> vbNullString And ModCheque = False Then
                        objnFG.EjecutarComando(String.Format("UPDATE 
                                                                bcBancosDetalles 
                                                                SET NoCheque = {0} 
                                                                WHERE NoCuenta = '{1}'
                                                                AND id_empresa = {2}",
                                                            Val(tNumeroC.EditValue),
                                                            Trim(CuentaB),
                                                            IdEmpresa))
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                    CargarDetalleEncargado(tid.Text)
                End Try
                'End If
            End If
        End If

        If ceCajaChica.Checked = False Then
            If tCambio.EditValue = 0 Then
                MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
            Else
                If ValidarNoCheque() Then
                    Try
                        If Validar() = True Then
                            objnFG.EjecutarComando(String.Format("  UPDATE dbo.bcDocumentos
                                                                    SET
                                                                        Fecha = '{0}',
                                                                        IdTipoDocumento = 8,
                                                                        Banco = '{1}',
                                                                        NoDocumento = '{2}',
                                                                        IdFactura = 0,
                                                                        Transaccion = 0,
                                                                        Beneficiario = '{3}',
                                                                        IdProveedor = 0,
                                                                        Concepto = '{4}',
                                                                        MontoC$ = {5},
                                                                        MontoU$ = {6},
                                                                        TC = {7},
                                                                        TCParalelo = {15},
                                                                        MontoLetras = '{8}',
                                                                        Contabilizado = 0,
                                                                        AsientoContable = '',
                                                                        Conciliado = 0,
                                                                        Comentario = '',
                                                                        Moneda = '{9}',
                                                                        um = '{10}',
                                                                        fm = GETDATE()
                                                                WHERE id_empresa = {11} 
                                                                AND IdBanco = {12}
                                                                AND IdCuenta = {13} 
                                                                AND IdDocumento = '{14}'",
                                                          String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                       Format(Month(deFecha.EditValue), "00"),
                                                                                                       Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")),
                                                         Banco,
                                                         tNumeroC.Text,
                                                         tBeneficiario.Text,
                                                         meConcepto.Text,
                                                         IIf(Moneda = "CORDOBAS", Val(tNumero.EditValue), Math.Round(Val(tNumero.EditValue) * Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)),
                                                         IIf(Moneda = "DOLARES", Val(tNumero.EditValue), Math.Round(Val(tNumero.EditValue) / Val(teTCP.EditValue), 2, MidpointRounding.AwayFromZero)), Val(teTCP.EditValue), tEnletras.Text,
                                                         IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares"), Usuario, IdEmpresa, IDBanco, IdCuenta, tid.Text, Val(teTCP.EditValue)))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDetalle(tid.Text)
                            CargarContadordeDetalleCheque(tid.Text)
                            CargarAuxiliares()
                            gcDetalle.Enabled = True

                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        CargarDetalle(tid.Text)
                    End Try
                End If
            End If
        End If
    End Sub

#End Region
#Region "Actualizar Datos Bancos"
    Private Sub ActualizarDatosBanco()
        Try
            Dim ds As DataSet

            tCuentaB.Text = glueBanco.GetSelectedDataRow("NoCuenta")
            CuentaC = glueBanco.GetSelectedDataRow("CuentaContable")
            tCuentaC.Text = glueBanco.GetSelectedDataRow("CuentaContable")
            CuentaB = glueBanco.GetSelectedDataRow("NoCuenta")
            Banco = glueBanco.GetSelectedDataRow("Nombre de Cuenta")
            NombreCuenta = glueBanco.GetSelectedDataRow("NombreCuenta")
            IDBanco = glueBanco.GetSelectedDataRow("IdBanco")
            IdCuenta = glueBanco.GetSelectedDataRow("IdCuenta")

            If glueBanco.GetSelectedDataRow("MonedaExtranjera") Then
                tMoneda.Text = "DOLARES"
                Moneda = "DOLARES"
            Else
                tMoneda.Text = "CORDOBAS"
                Moneda = "CORDOBAS"
            End If

            lbBanco.Text = String.Format("Cheque del Banco {0} con la Cuenta : {1}", Banco.ToUpper, CuentaB.ToUpper)
            ds = objnFG.Consultas(String.Format("SELECT ME 
                                                FROM   bcBancosDetalles 
                                                WHERE IdBanco = {0} 
                                                AND NoCuenta = '{1}' 
                                                AND id_empresa = {2}",
                                                                    IDBanco,
                                                                    CuentaB,
                                                                    IdEmpresa), "Moneda")
            If ds.Tables(0).Rows(0).Item(0) = False Then
                lbmoneda.Text = "C$"
            Else
                lbmoneda.Text = "U$"
            End If
            CargarDetalle(tid.Text)
            tCambio.Text = Val(BuscarTC())
            teTCP.EditValue = tCambio.EditValue
            gcEliminarDAC.Enabled = True
            sbNuevo.Enabled = True
            sbCambiarFecha.Enabled = True
            If ModCheque = False Then
                tNumeroC.EditValue = Val(BuscarCheque)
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
                                                                FROM cCatalogoContable 
                                                                WHERE Cuenta = '{0}' 
                                                                            AND id_empresa = {1}", Cuenta, IdEmpresa), "CT")
        EsTransaccional = ds.Tables(0).Rows(0).Item(0)
    End Function
#End Region

#Region "Salir"
    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click

        Dim Msj As String = vbNullString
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

#Region "Numero_Validating"
    Private Sub tNumero_Validating(sender As Object, e As CancelEventArgs) Handles tNumero.Validating
        If (tid.Text <> vbNullString) Or (tid.EditValue = vbNullString And Val(tNumero.EditValue) > 0) Then
            tipoDoc = "CHEQUE"
            If tCambio.EditValue = 0 Then
                MsgBox("Cargar Tasa de Cambio para este mes")
                e.Cancel = True
            End If
        Else
            e.Cancel = True
        End If
    End Sub
#End Region

#Region "glueEncargado_EditValueChanged"
    Private Sub glueEncargado_EditValueChanged(sender As Object, e As EventArgs) Handles glueEncargado.EditValueChanged
        Try
            If glueEncargado.EditValue <> -1 Then
                IdEncargado = glueEncargado.EditValue
                EncargadoCajaChica = glueEncargado.GetSelectedDataRow("Encargado")
                tBeneficiario.Text = glueEncargado.GetSelectedDataRow("Encargado")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region


    Private Sub xfCheques_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ModCheque = False
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tCambio.EditValue = BuscarTC()
        teTCP.EditValue = BuscarTC()
    End Sub

    Private Sub gvDetalleCheque_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleCheque.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub sbCC_Click(sender As Object, e As EventArgs) Handles sbCC.Click
        Dim CC As New xfcCatalogoContable 'xfCatalogoC
        CC.Show()
    End Sub

    Private Sub sbCC_LostFocus(sender As Object, e As EventArgs) Handles sbCC.LostFocus
        CargarAuxiliares()
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub teCiudadCheque_Leave(sender As Object, e As EventArgs) Handles teCiudadCheque.Leave
        My.Settings.CiudadCheque = teCiudadCheque.EditValue
        My.Settings.Save()
    End Sub

    Private Sub glueBanco_EditValueChanged(sender As Object, e As EventArgs) Handles glueBanco.EditValueChanged
        ActualizarDatosBanco()
    End Sub

    Private Sub glueProveedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedor.EditValueChanged
        Try
            If glueProveedor.EditValue <> -1 Then
                IdProveedor = glueProveedor.EditValue
                tBeneficiario.Text = glueProveedor.GetSelectedDataRow("Cheque a Nombre De")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub sbActualizarProveedores_Click(sender As Object, e As EventArgs) Handles sbActualizarProveedores.Click
        CargarAuxiliares()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEncargado_Popup(sender As Object, e As EventArgs) Handles glueEncargado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub teRUC_EditValueChanging(sender As Object, e As ChangingEventArgs) Handles teRUC.EditValueChanging
        teRUC.Properties.MaxLength = 14
    End Sub

    Private Sub ceCajaChica_CheckedChanged(sender As Object, e As EventArgs) Handles ceCajaChica.CheckedChanged
        If ceCajaChica.Checked = True Then
            glueProveedor.Visible = False
            glueEncargado.Visible = True
            lbltextocombos.Text = "Seleccione el Encargado"
            MovCajaChica = True
        ElseIf ceCajaChica.Checked = False Then
            glueProveedor.Visible = True
            glueEncargado.Visible = False
            lbltextocombos.Text = "Seleccione el Proveedor"
            MovCajaChica = False
        End If
    End Sub
End Class