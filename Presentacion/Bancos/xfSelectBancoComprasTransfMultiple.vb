Imports DevExpress
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo
Imports Entidades
Imports Negocio

Public Class xfSelectBancoComprasTransfMultiple
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos
    Dim objnFG As New nFuncionesGenerales
    Dim columnaModifica As String
    Dim dsp As New DataSet
    Dim CP As Boolean = False

    Public sIdDoc As String

#Region "BtnSalir"
    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Try
            Dim ds As New DataSet

            If TransfEncargadosCompra = String.Empty And TransfProveedoresCompra = String.Empty Then
                CerrarFormulario = False
                CP = False
                Limpiar()
                Me.Close()
            Else
                ds = objnFG.Consultas(String.Format("
                                                DECLARE @MontoBanco     NUMERIC(18,4) = 0;
                                                
                                                IF EXISTS
                                                (
                                                    SELECT CuentaContable
                                                    FROM bcDocumentosDetalle 
                                                    WHERE id_empresa = {0} And
                                                    IdDocumento = '{2}' And
                                                    CuentaContable = '{1}'
                                                )
                                                BEGIN
                                                    SELECT  @MontoBanco = COALESCE([DebeC$],0)
                                                    FROM bcDocumentosDetalle
                                                    WHERE id_empresa = {0} And
                                                    IdDocumento = '{2}' And
                                                    CuentaContable = '{1}'
                                                    IF @MontoBanco = 0
                                                    BEGIN
                                                        SELECT 0
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        SELECT 1
                                                    END
                                                END
                                                ELSE
                                                BEGIN
                                                    SELECT 0
                                                END",
                                                IdEmpresa,
                                                CuentaC,
                                                IIf(ceCajaChicabanco.Checked = False, TransfProveedoresCompra, TransfEncargadosCompra)), "VerificaBanco")
                If ds.Tables(0).Rows(0).Item(0) = 0 Then
                    If (MsgBox("Este documento no ha registrado afectación a la cuenta de banco, ¿desea eliminarlo o quedarse en la pantalla para terminarlo?", vbYesNo, "Advertencia")) = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                                                            Delete From faComprasPagos Where id_empresa = {0} And IdDocumentoBanco = '{1}';
                                                            Delete From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}';
                                                            Delete From bcDocumentos Where id_empresa = {0} And IdDocumento = '{1}';",
                                                             IdEmpresa,
                                                             IIf(ceCajaChicabanco.Checked = False, TransfProveedoresCompra, TransfEncargadosCompra)))
                        CerrarFormulario = False
                        CP = False
                        TransferenciaEncargadosCompra = String.Empty
                        TransferenciaProveedoresCompra = String.Empty
                        FacturasPagadasEncargado = String.Empty
                        FacturasPagadasProveedores = String.Empty
                        Limpiar()
                        Me.Close()
                    Else
                        Exit Sub
                    End If
                Else
                    CerrarFormulario = False
                    CP = False
                    Limpiar()
                    Me.Close()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region


    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = Val(tTC.EditValue)
    End Sub

#Region "Aceptar"
    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        If Validar() Then
            GrabarCheque()
            CP = False
            If ceCajaChicabanco.Checked = True Then
                MsgBox("Operación Realizada con Exito, el IdDocumento es: " & TransfEncargadosCompra, vbOKOnly, "Felicidades")
                Me.Close()
            ElseIf ceCajaChicabanco.Checked = False Then
                MsgBox("Operación Realizada con Exito, el IdDocumento es: " & TransfProveedoresCompra, vbOKOnly, "Felicidades")
                Me.Close()
            End If
        End If
    End Sub
#End Region

#Region "BuscarLetras"
    Private Function BuscarLetras(Valor As String) As String
        Dim largo = Len(CStr(Format(CDbl(Valor), "#,###.00")))
        Dim decimales = Mid(CStr(Format(CDbl(Valor), "#,###.00")), largo - 2)
        Return String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(Valor - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
    End Function
#End Region

#Region "LOAD"
    Private Sub xfSelectBancoComprasTransfMultiple_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim Acceso As New xfAcceso
        Limpiar()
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

        With Me.riglueCentroCosto
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub
#End Region

#Region "CargarAuxiliares"
    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            '/////////////////// Catalogo de Banco ///////////////////////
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
                                                    AND Q2.id_empresa = Q1.id_empresa
                                                INNER JOIN cCatalogoContable AS Q3 
                                                    ON   Q1.CuentaContable = Q3.Cuenta 
                                                    AND Q3.id_empresa = Q1.id_empresa
                                                WHERE Q1.id_empresa = {0}", IdEmpresa), "Bancos")
            gluevBanco.Columns.Clear()
            glueBanco.Properties.DataSource = ds.Tables(0)
            glueBanco.Properties.ValueMember = "CuentaContable"
            glueBanco.Properties.DisplayMember = "Nombre Banco"
            gluevBanco.OptionsView.ColumnAutoWidth = False
            gluevBanco.BestFitColumns()
            glueBanco.Properties.BestFitMode = BestFitMode.BestFitResizePopup


            '/////////////////// Catalogo de Retenciones ///////////////////////
            ds = objnFG.Consultas(String.Format("SELECT Q1.IdRetencion,
                                                        Q1.CodigoDGI,
                                                        Q1.Descripcion,
                                                        Q1.Porcentaje,
                                                        Q1.[Monto Minimo],
                                                        Q1.[Cuenta Contable], 
                                                        Q2.Descripcion
                                                FROM faRetenciones AS Q1 
                                                INNER JOIN cCatalogoContable AS Q2 
                                                    ON   Q1.id_empresa = Q2.id_empresa 
                                                    AND Q1.[Cuenta Contable] = Q2.Cuenta
                                                WHERE Q1.id_empresa = {0} 
                                                AND Q1.Efectuadas = 0", IdEmpresa), "Ret")
            gluevRetencion.Columns.Clear()
            gluevRetencion.OptionsView.ColumnAutoWidth = False
            glueRetencion.Properties.DataSource = ds.Tables(0)
            glueRetencion.Properties.ValueMember = "IdRetencion"
            glueRetencion.Properties.DisplayMember = "Descripcion"
            gluevRetencion.OptionsView.ColumnAutoWidth = False
            gluevRetencion.BestFitColumns()
            glueRetencion.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            '/////////////////// Catalogo de Centro de Costo ///////////////////////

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


            '/////////////////// Catalogo de Encargado ///////////////////////

            ds = objnFG.Consultas(String.Format("SELECT     fe.IdEncargado,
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
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "Limpiar"
    Private Sub Limpiar()
        glueBanco.EditValue = String.Empty
        tCuentaB.Text = String.Empty
        tCuentaC.Text = String.Empty
        tMoneda.Text = String.Empty
        teNumRetencion.EditValue = String.Empty
        glueRetencion.EditValue = -1
    End Sub
#End Region

#Region "Validar"
    Private Function Validar() As Boolean
        Validar = True
        If Me.glueBanco.EditValue = vbNullString Then
            MsgBox("Debe Espeificar Cuenta Banacaria", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBanco.Focus()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tTC.Focus()
        ElseIf Not ValidarDetallePagado() Then
            MsgBox("Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", vbOKOnly, "Error")
            Validar = False
            tTCP.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf tBeneficiario.Text = vbNullString Or Len(tBeneficiario.Text) < 5 Then
            Validar = False
            MsgBox("Debe de digitar la referencia del documento que se esta grabando para continuar", vbOKOnly, "Advertencia")
            tBeneficiario.Focus()
        End If
    End Function
#End Region

#Region "ValidarRetenciones"
    Private Function ValidarRetenciones() As Boolean
        'Dim ds As New DataSet
        'ds = objnFG.Consultas(String.Format("SELECT Coalesce(Count(CuentaContable),0)
        '                                    FROM   bcDocumentosDetalle
        '                                    WHERE id_empresa = {0} 
        '                                    AND CuentaContable = '{1}' 
        '                                    AND IdDocumento = '{2}'; ",
        '                                    IdEmpresa,
        '                                    glueRetencion.GetSelectedDataRow("Cuenta Contable"),
        '                                    TransferenciaProveedoresCompra), "VerificaRet")
        'ValidarRetenciones = True

        If ceCajaChicabanco.Checked = True Then
            Dim ds2 As New DataSet
            ds2 = objnFG.Consultas(String.Format("SELECT Coalesce(Count(CuentaContable),0) 
                                                  FROM    bcDocumentosDetalle 
                                                  WHERE  id_empresa = {0} 
                                                  AND CuentaContable = '{1}' 
                                                  AND IdDocumento = '{2}'; ",
                                            IdEmpresa,
                                            glueRetencion.GetSelectedDataRow("Cuenta Contable"),
                                            TransferenciaProveedoresCompra), "VerificaRet")
            ValidarRetenciones = True
        ElseIf ceCajaChicabanco.Checked = False Then
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT Coalesce(Count(CuentaContable),0) 
                                                 FROM    bcDocumentosDetalle 
                                                 WHERE  id_empresa = {0} 
                                                 AND CuentaContable = '{1}' 
                                                 AND IdDocumento = '{2}'; ",
                                IdEmpresa,
                                glueRetencion.GetSelectedDataRow("Cuenta Contable"),
                                TransferenciaProveedoresCompra), "VerificaRet")

            ValidarRetenciones = True
        End If

        If Me.glueBanco.EditValue = vbNullString Then
            MsgBox("Debe Espeificar Cuenta Banacaria", vbOKOnly, "Advertencia")
            ValidarRetenciones = False
            Me.glueBanco.Focus()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            ValidarRetenciones = False
            tTC.Focus()
        ElseIf Not ValidarDetallePagado() Then
            MsgBox("Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", vbOKOnly, "Error")
            ValidarRetenciones = False
            tTCP.Focus()
        ElseIf glueRetencion.EditValue = -1 Then
            MsgBox("Debe Seleccionar la Retención que se aplicará a la Transferencia", vbOKOnly, "Advertencia")
            ValidarRetenciones = False
            glueRetencion.Focus()
            'ElseIf teNumRetencion.EditValue = "" Or teNumRetencion.EditValue = vbNullString Then
            '    MsgBox("Debe Ingresar el Número de Documento de la Retención aplicada", vbOKOnly, "Advertencia")
            '    ValidarRetenciones = False
            '    teNumRetencion.Focus()
            'ElseIf ds.Tables(0).Rows(0).Item(0) > 0 Then
            '    MsgBox("La Retención que intenta Grabar ya esta registrada en este documento, por favor Verifique", vbOKOnly, "Advertencia")
            '    ValidarRetenciones = False
            '    glueRetencion.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            ValidarRetenciones = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf tBeneficiario.Text = vbNullString Or Len(tBeneficiario.Text) < 5 Then
            ValidarRetenciones = False
            MsgBox("Por favor debe ingresar el Número de Referencia de la Transacción que se esta grabando", vbOKOnly, "Advertencia")
            tBeneficiario.Focus()
        End If
    End Function

#End Region

#Region "BuscarTC"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN ValorOficial IS NULL 
                                                                                THEN 0 
                                                                                ELSE ValorOficial 
                                                                                END FROM cTasaCambio 
                                                                    WHERE Fecha = '{0}'", Fecha), "TasaCambio")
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

#Region "GrabarCheque"
    Private Sub GrabarCheque()
        Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim IdPago As Integer = 0
        Dim dsm As New DataSet
        Dim dt As New DataSet
        Dim dm As New DataSet
        Dim sVL As String = String.Empty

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
            MsgBox("No se puede registrar esta compra porque la configuración de las cuentas por diferencias cambiarias no está completa, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        If tTC.EditValue = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MsgBox("No se puede realizar la grabación de la Transferencia porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No puede generar la Transferencia ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            Try

                If ceCajaChicabanco.Checked = True Then
                    objeDocumentos.IdEmpresa = IdEmpresa
                    objeDocumentos.IdDocumento = TransfEncargadosCompra
                    objeDocumentos.IdBanco = IDBanco
                    objeDocumentos.IdCuenta = IdCuenta
                    objeDocumentos.IdTipoMovimiento = 15
                    objeDocumentos.Banco = Banco
                    objeDocumentos.NoCuenta = CuentaB
                    objeDocumentos.NoDocumento = tBeneficiario.Text
                    objeDocumentos.Transaccion = False
                    objeDocumentos.Beneficiario = ""
                    objeDocumentos.IdProveedor = 0
                    objeDocumentos.IdEncargado = glueEncargado.EditValue
                    objeDocumentos.Encargado = glueEncargado.GetSelectedDataRow("Encargado")
                    objeDocumentos.CajaChica = True
                    objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                Format(Month(deFecha.EditValue), "00"),
                                                                                                Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                    objeDocumentos.Concepto = ""
                    If Moneda = "CORDOBAS" Then
                        objeDocumentos.MontoC = TotalCordobas
                        objeDocumentos.MontoU = TotalDolares
                        objeDocumentos.MontoLetras = BuscarLetras(TotalCordobas)
                    ElseIf Moneda = "DOLARES" Then
                        objeDocumentos.MontoU = TotalDolares
                        objeDocumentos.MontoC = Math.Round((TotalDolares * Val(tTC.EditValue)), 2)
                        objeDocumentos.MontoLetras = BuscarLetras(TotalDolares)
                    End If
                    objeDocumentos.TC = Val(tTC.EditValue)
                    objeDocumentos.Conciliado = False
                    objeDocumentos.Anulado = False
                    objeDocumentos.Contabilizado = False
                    objeDocumentos.Comentario = ""
                    objeDocumentos.AsientoContable = ""
                    objeDocumentos.FechaConciliacion = ""
                    objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                    objeDocumentos.Uc = Usuario
                    objeDocumentos.Um = Usuario

                    'If tMoneda.Text = "DOLARES" Then
                    '    objeDocumentosD.Linea = 1
                    '    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                    '    objeDocumentosD.RUC = ""
                    '    objeDocumentosD.RazonSocial = ""
                    '    objeDocumentosD.Factura = ""
                    '    objeDocumentosD.SubTotal = 0
                    '    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    '    objeDocumentosD.IdRetencion = 0
                    '    objeDocumentosD.NumeroRetencion = String.Empty

                    '    objeDocumentosD.CuentaC = CuentaC
                    '    objeDocumentosD.NombreCuenta = NombreCuenta
                    '    objeDocumentosD.IdCentroCosto = 0

                    '    objeDocumentosD.DebeC = 0
                    '    objeDocumentosD.DebeU = 0
                    '    objeDocumentosD.HaberC = Math.Round(TotalDolares * Val(tTC.EditValue), 2)
                    '    objeDocumentosD.HaberU = TotalDolares
                    'Else
                    '    objeDocumentosD.Linea = 1
                    '    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                    '    objeDocumentosD.RUC = ""
                    '    objeDocumentosD.RazonSocial = ""
                    '    objeDocumentosD.Factura = ""
                    '    objeDocumentosD.SubTotal = 0
                    '    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    '    objeDocumentosD.IdRetencion = 0
                    '    objeDocumentosD.NumeroRetencion = String.Empty

                    '    objeDocumentosD.CuentaC = CuentaC
                    '    objeDocumentosD.NombreCuenta = NombreCuenta

                    '    objeDocumentosD.IdCentroCosto = 0

                    '    objeDocumentosD.DebeC = 0
                    '    objeDocumentosD.DebeU = 0
                    '    objeDocumentosD.HaberC = TotalCordobas
                    '    objeDocumentosD.HaberU = TotalDolares
                    'End If
                    'objeDocumentosD.Um = Usuario
                    'objeDocumentos.CajaChica = 1
                    'ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                    TransfEncargadosCompra = objeDocumentos.IdDocumento
                    FacturasPagadasEncargado = FacturasPagadasEncargado & ", Facturas Pagadas: "
                    For i = 0 To gvRegistros.DataRowCount - 1
                        If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                            dsp = objnFG.Consultas(String.Format("
                            SELECT    Q4.[Cuenta Contable], 
                                      Q2.Descripcion 
                            FROM ciProveedoresClasificacion As Q3
                            INNER JOIN ciProveedores As Q1 
                                ON   Q3.id_empresa = Q1.id_empresa 
                                AND Q3.IdProveedor = Q1.IdProveedor
                            INNER JOIN  ciTipoProveedor As Q4 
                                ON   Q3.id_empresa = Q4.id_empresa 
                                AND Q3.IdTipoProveedor = Q4.IdTipoProveedor
                            INNER JOIN cCatalogoContable As Q2 
                                ON   Q4.[Cuenta Contable] = Q2.Cuenta 
                                AND Q4.id_empresa = Q2.id_empresa
                            WHERE Q1.id_empresa = {0} 
                            AND Q3.TipoProveedor = {1};",
                            IdEmpresa,
                            gvRegistros.GetRowCellValue(i, "IdProveedor")), "Proveedor")

                            If Moneda = "CORDOBAS" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                Else
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                End If
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = CuentaC
                                objeDocumentosD.NombreCuenta = NombreCuenta
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                            Else
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                Else
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                End If
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = CuentaC
                                objeDocumentosD.NombreCuenta = NombreCuenta
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                            End If
                            objeDocumentosD.Um = Usuario
                            objeDocumentos.CajaChica = 0
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                            TransfEncargadosCompra = objeDocumentos.IdDocumento

                            If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" And tMoneda.Text = "CORDOBAS" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento
                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = glueEncargado.GetSelectedDataRow("CtaContablePasivo")
                                objeDocumentosD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Pasivo")
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")
                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.DebeU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                objeDocumentos.CajaChica = 0
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                            ElseIf gvRegistros.GetRowCellValue(i, "Moneda") = "C$" And tMoneda.Text = "DOLARES" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = glueEncargado.GetSelectedDataRow("CtaContablePasivo") 'dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Pasivo")
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.DebeU = Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$") / Val(tTC.EditValue), 2)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                objeDocumentos.CajaChica = 0
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                If (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) > (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)) _
                                    And (gvRegistros.GetRowCellValue(i, "Moneda") = "USD$") And tMoneda.Text = "DOLARES" Then
                                    dsm = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento
                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0).ToString
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$")),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.DebeU = Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$"))) / Val(tTC.EditValue),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.HaberU = 0

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 0
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                ElseIf (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) > (gvRegistros.GetRowCellValue(i, "A Pagar C$")) _
                                    And (gvRegistros.GetRowCellValue(i, "Moneda") = "C$") And tMoneda.Text = "DOLARES" Then
                                    dsm = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento
                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0).ToString
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$")),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.DebeU = Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$"))) / Val(tTC.EditValue),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.HaberU = 0

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 1
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                ElseIf (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) < (gvRegistros.GetRowCellValue(i, "A Pagar C$")) _
                                    And (gvRegistros.GetRowCellValue(i, "Moneda") = "C$") And tMoneda.Text = "DOLARES" Then
                                    dsm = objnFG.Consultas(String.Format("  IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero)

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 0

                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                Else
                                    dsm = objnFG.Consultas(String.Format("  IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = glueEncargado.GetSelectedDataRow("CtaContablePasivo") 'dsp.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = glueEncargado.GetSelectedDataRow("Nombre Cuenta Pasivo")  'cambio realizado

                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero)

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 1
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                End If
                            End If

                            objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD;
                                                                Execute spComprasPago 
                                                                {0},
                                                                {1},
                                                                '{2}',
                                                                '{3}',
                                                                '{4}',
                                                                '{5}',
                                                                '{6}',
                                                                '{7}',
                                                                '{8}',
                                                                '{9}',
                                                                {10},
                                                                {11},
                                                                {12},
                                                                {13},
                                                                '{14}',
                                                                {15},
                                                                {16};",
                                                       IdEmpresa,
                                                       IdPago,
                                                       gvRegistros.GetRowCellValue(i, "Id"),
                                                       gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                       objeDocumentos.IdDocumento,
                                                       gvRegistros.GetRowCellValue(i, "IdProveedor"),
                                                       gvRegistros.GetRowCellValue(i, "IdEncargado"),
                                                       Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                       "Transferencia por Caja Chica",
                                                       tBeneficiario.Text,
                                                       Moneda,
                                                       Val(tTC.EditValue),
                                                       Val(tTCP.EditValue),
                                                       gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                       gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                       Usuario,
                                                       gvRegistros.GetRowCellValue(i, "IdCentroCosto")))
                            If Moneda = "CORDOBAS" Then
                                FacturasPagadasEncargado = FacturasPagadasEncargado & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero) & ")"
                            Else
                                FacturasPagadasEncargado = FacturasPagadasEncargado & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero) & ")"
                            End If

                            objnFG.EjecutarComando(String.Format("  UPDATE bcDocumentos 
                                                                    SET 
                                                                        Concepto = '{0}'
                                                                    WHERE id_empresa = {1} 
                                                                    AND IdDocumento = '{2}'",
                            FacturasPagadasEncargado, IdEmpresa, objeDocumentos.IdDocumento))
                        End If
                    Next i
                ElseIf ceCajaChicabanco.Checked = False Then
                    objeDocumentos.IdEmpresa = IdEmpresa
                    objeDocumentos.IdDocumento = TransfProveedoresCompra
                    objeDocumentos.IdBanco = IDBanco
                    objeDocumentos.IdCuenta = IdCuenta
                    objeDocumentos.IdTipoMovimiento = 9
                    objeDocumentos.Banco = Banco
                    objeDocumentos.NoCuenta = CuentaB
                    objeDocumentos.NoDocumento = tBeneficiario.Text
                    objeDocumentos.Transaccion = False
                    objeDocumentos.Beneficiario = ""
                    objeDocumentos.IdProveedor = 0
                    objeDocumentos.IdEncargado = 0
                    objeDocumentos.Encargado = ""
                    objeDocumentos.CajaChica = False
                    objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                Format(Month(deFecha.EditValue), "00"),
                                                                                                Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                    objeDocumentos.Concepto = ""
                    If Moneda = "CORDOBAS" Then
                        objeDocumentos.MontoC = TotalCordobas
                        objeDocumentos.MontoU = TotalDolares
                        objeDocumentos.MontoLetras = BuscarLetras(TotalCordobas)
                    ElseIf Moneda = "DOLARES" Then
                        objeDocumentos.MontoU = TotalDolares
                        objeDocumentos.MontoC = Math.Round((TotalDolares * Val(tTC.EditValue)), 2)
                        objeDocumentos.MontoLetras = BuscarLetras(TotalDolares)
                    End If
                    objeDocumentos.TC = Val(tTC.EditValue)
                    objeDocumentos.Conciliado = False
                    objeDocumentos.Anulado = False
                    objeDocumentos.Contabilizado = False
                    objeDocumentos.Comentario = ""
                    objeDocumentos.AsientoContable = ""
                    objeDocumentos.FechaConciliacion = ""
                    objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                    objeDocumentos.Uc = Usuario
                    objeDocumentos.Um = Usuario

                    'If tMoneda.Text = "DOLARES" Then
                    '    objeDocumentosD.Linea = 1
                    '    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                    '    objeDocumentosD.RUC = ""
                    '    objeDocumentosD.RazonSocial = ""
                    '    objeDocumentosD.Factura = ""
                    '    objeDocumentosD.SubTotal = 0
                    '    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    '    objeDocumentosD.IdRetencion = 0
                    '    objeDocumentosD.NumeroRetencion = String.Empty

                    '    objeDocumentosD.CuentaC = CuentaC
                    '    objeDocumentosD.NombreCuenta = NombreCuenta
                    '    objeDocumentosD.IdCentroCosto = 0

                    '    objeDocumentosD.DebeC = 0
                    '    objeDocumentosD.DebeU = 0
                    '    objeDocumentosD.HaberC = Math.Round(TotalDolares * Val(tTC.EditValue), 2)
                    '    objeDocumentosD.HaberU = TotalDolares
                    'Else
                    '    objeDocumentosD.Linea = 1
                    '    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                    '    objeDocumentosD.RUC = ""
                    '    objeDocumentosD.RazonSocial = ""
                    '    objeDocumentosD.Factura = ""
                    '    objeDocumentosD.SubTotal = 0
                    '    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    '    objeDocumentosD.IdRetencion = 0
                    '    objeDocumentosD.NumeroRetencion = String.Empty

                    '    objeDocumentosD.CuentaC = CuentaC
                    '    objeDocumentosD.NombreCuenta = NombreCuenta
                    '    objeDocumentosD.IdCentroCosto = 0

                    '    objeDocumentosD.DebeC = 0
                    '    objeDocumentosD.DebeU = 0
                    '    objeDocumentosD.HaberC = TotalCordobas
                    '    objeDocumentosD.HaberU = TotalDolares
                    'End If
                    'objeDocumentosD.Um = Usuario
                    'objeDocumentos.CajaChica = 0
                    'ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                    TransfProveedoresCompra = objeDocumentos.IdDocumento
                    FacturasPagadasProveedores = FacturasPagadasProveedores & ", Facturas Pagadas: "

                    For i = 0 To gvRegistros.DataRowCount - 1
                        If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                            dsp = objnFG.Consultas(String.Format("SELECT    Q4.[Cuenta Contable], 
                                                                            Q2.Descripcion 
                                                                FROM ciProveedoresClasificacion AS Q3
                                                                INNER JOIN ciProveedores AS Q1 
                                                                    ON Q3.id_empresa = Q1.id_empresa 
                                                                    AND Q3.IdProveedor = Q1.IdProveedor
                                                                INNER JOIN  ciTipoProveedor AS Q4 
                                                                    ON Q3.id_empresa = Q4.id_empresa 
                                                                    AND Q3.IdTipoProveedor = Q4.IdTipoProveedor
                                                                INNER JOIN  cCatalogoContable AS Q2 
                                                                    ON Q4.[Cuenta Contable] = Q2.Cuenta 
                                                                    AND Q4.id_empresa = Q2.id_empresa
                                                                WHERE Q1.id_empresa = {0} 
                                                                AND Q3.TipoProveedor = {1}; ",
                                                            IdEmpresa,
                                                            gvRegistros.GetRowCellValue(i, "IdProveedor")), "Proveedor")

                            If tMoneda.Text = "DOLARES" Then
                                objeDocumentosD.Linea = 1
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                Else
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                End If
                                objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = CuentaC
                                objeDocumentosD.NombreCuenta = NombreCuenta
                                objeDocumentosD.IdCentroCosto = 0

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = Math.Round(TotalDolares * Val(tTC.EditValue), 2)
                                objeDocumentosD.HaberU = TotalDolares
                            Else
                                objeDocumentosD.Linea = 1
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                Else
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                End If
                                objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = CuentaC
                                objeDocumentosD.NombreCuenta = NombreCuenta
                                objeDocumentosD.IdCentroCosto = 0

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = TotalCordobas
                                objeDocumentosD.HaberU = TotalDolares
                            End If
                            objeDocumentosD.Um = Usuario
                            objeDocumentos.CajaChica = 0
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                            TransfProveedoresCompra = objeDocumentos.IdDocumento

                            If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" And tMoneda.Text = "CORDOBAS" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.DebeU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                objeDocumentos.CajaChica = 0
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                            ElseIf gvRegistros.GetRowCellValue(i, "Moneda") = "C$" And tMoneda.Text = "DOLARES" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.DebeU = Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$") / Val(tTC.EditValue), 2)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                objeDocumentos.CajaChica = 0

                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                If (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) > (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)) _
                                    And (gvRegistros.GetRowCellValue(i, "Moneda") = "USD$") And tMoneda.Text = "DOLARES" Then
                                    dsm = objnFG.Consultas(String.Format("  IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0).ToString
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$")),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.DebeU = Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$"))) / Val(tTC.EditValue),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.HaberU = 0

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 0
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                ElseIf (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) > (gvRegistros.GetRowCellValue(i, "A Pagar C$")) _
                                    And (gvRegistros.GetRowCellValue(i, "Moneda") = "C$") And tMoneda.Text = "DOLARES" Then
                                    dsm = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento
                                    objeDocumentosD.RUC = ""
                                    objeDocumentosD.RazonSocial = ""
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0).ToString
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$")),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.DebeU = Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) -
                                                                       (gvRegistros.GetRowCellValue(i, "A Pagar C$"))) / Val(tTC.EditValue),
                                                                        2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.HaberU = 0

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 1
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                ElseIf (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTC.EditValue)) < (gvRegistros.GetRowCellValue(i, "A Pagar C$")) _
                                    And (gvRegistros.GetRowCellValue(i, "Moneda") = "C$") And tMoneda.Text = "DOLARES" Then
                                    dsm = objnFG.Consultas(String.Format("  IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero)

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 0

                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                Else
                                    dsm = objnFG.Consultas(String.Format("  IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero)

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 0

                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                End If
                            ElseIf gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = 0
                                objeDocumentosD.NumeroRetencion = String.Empty

                                objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
                                objeDocumentosD.DebeU = Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                objeDocumentos.CajaChica = 0
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                If (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)) > (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) Then
                                    dsm = objnFG.Consultas(String.Format("  IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                    'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0).ToString
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$") -
                                                                        (gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.DebeU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / gvRegistros.GetRowCellValue(i, "TC")) -
                                                                       gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.HaberU = 0

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 0
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                Else
                                    dsm = objnFG.Consultas(String.Format("  IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                    'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = 0
                                    objeDocumentosD.NumeroRetencion = String.Empty

                                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero)
                                    objeDocumentosD.HaberU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / gvRegistros.GetRowCellValue(i, "TC")) -
                                                                        gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero)

                                    objeDocumentosD.Um = Usuario
                                    objeDocumentos.CajaChica = 0
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                End If
                            End If

                            objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD;
                                                                Execute spComprasPago 
                                                                {0},
                                                                {1},
                                                                '{2}',
                                                                '{3}',
                                                                '{4}',
                                                                '{5}',
                                                                '{6}',
                                                                '{7}',
                                                                '{8}',
                                                                '{9}',
                                                                {10},
                                                                {11},
                                                                {12},
                                                                {13},
                                                                '{14}',
                                                                {15},
                                                                {16};",
                                                             IdEmpresa,
                                                             IdPago,
                                                             gvRegistros.GetRowCellValue(i, "Id"),
                                                             gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                             objeDocumentos.IdDocumento,
                                                             gvRegistros.GetRowCellValue(i, "IdProveedor"),
                                                              gvRegistros.GetRowCellValue(i, "IdEncargado"),
                                                             Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                             "Transferencia",
                                                             tBeneficiario.Text,
                                                             Moneda,
                                                             Val(tTC.EditValue),
                                                             Val(tTCP.EditValue),
                                                             gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                             gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                             Usuario,
                                                             gvRegistros.GetRowCellValue(i, "IdCentroCosto")))
                            If Moneda = "CORDOBAS" Then
                                FacturasPagadasProveedores = FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero) & ")"
                            Else
                                FacturasPagadasProveedores = FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero) & ")"
                            End If

                            objnFG.EjecutarComando(String.Format("  UPDATE bcDocumentos 
                                                                    SET 
                                                                        Concepto = '{0}'
                                                                    WHERE id_empresa = {1} 
                                                                    AND IdDocumento = '{2}'",
                            FacturasPagadasProveedores, IdEmpresa, objeDocumentos.IdDocumento))
                        End If
                    Next i
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
#End Region

#Region "glueBanco_EditValueChanged"
    Private Sub glueBanco_EditValueChanged(sender As Object, e As EventArgs) Handles glueBanco.EditValueChanged
        tCuentaB.Text = gluevBanco.GetFocusedRowCellValue("NoCuenta")
        CuentaC = gluevBanco.GetFocusedRowCellValue("CuentaContable")
        tCuentaC.Text = gluevBanco.GetFocusedRowCellValue("CuentaContable")
        CuentaB = gluevBanco.GetFocusedRowCellValue("NoCuenta")
        Banco = gluevBanco.GetFocusedRowCellValue("Nombre de Cuenta")
        NombreCuenta = gluevBanco.GetFocusedRowCellValue("NombreCuenta")
        IDBanco = gluevBanco.GetFocusedRowCellValue("IdBanco")
        IdCuenta = gluevBanco.GetFocusedRowCellValue("IdCuenta")
        If gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = True Then
            tMoneda.Text = "DOLARES"
            Moneda = "DOLARES"
        ElseIf gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = False Then
            tMoneda.Text = "CORDOBAS"
            Moneda = "CORDOBAS"
        End If
    End Sub
#End Region

#Region "gvRegistros_ValidateRow"
    Private Sub gvRegistros_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvRegistros.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)
            Dim dt As New DataSet

            Dim cMoneda As GridColumn = Vista.Columns("Moneda")
            Dim cSaldoPagarC As GridColumn = Vista.Columns("A Pagar C$")
            Dim cSaldoPagarD As GridColumn = Vista.Columns("A Pagar USD$")
            Dim cSaldoC As GridColumn = Vista.Columns("Saldo Cordobas")
            Dim cSaldoD As GridColumn = Vista.Columns("Saldo Dolares")
            Dim cIdCC As GridColumn = Vista.Columns("IdCentroCosto")
            Dim cNumeroRet As GridColumn = Vista.Columns("Numero Retencion")

            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vSaldoPagarC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarC), Double)
            Dim vSaldoPagarD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarD), Double)
            Dim vSaldoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoC), Double)
            Dim vSaldoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoD), Double)
            Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)
            Dim vNumeroRet As String = CType(Vista.GetRowCellValue(e.RowHandle, cNumeroRet), String)

            Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.EditValue))

            dt = objnFG.Consultas(String.Format("SELECT Coalesce([Utiliza Centro Costo],0) 
                                                                    FROM    mseEmpresas 
                                                                    WHERE id_empresa = {0}", IdEmpresa), "VCC")

            If columnaModifica = "A Pagar USD$" And CP = False Then
                Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", Math.Round((vSaldoPagarD * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero))
                If vMoneda = "C$" And Math.Round((vSaldoPagarD * Val(tTCP.EditValue)), 2) > vSaldoC Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "El valor a pagar digitado en CORDOBAS es mayor que el Saldo pendiente por pagar, por favor verifique")
                End If
            ElseIf columnaModifica = "A Pagar C$" And CP = False Then
                Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", Math.Round((vSaldoPagarC / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero))
                If vMoneda = "USD$" And Math.Round((vSaldoPagarC / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero) > vSaldoD Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarD, "El valor a pagar digitado en DOLARES es mayor que el Saldo pendiente por pagar, por favor verifique")
                End If
            End If

            If vMoneda = "C$" And vSaldoPagarC > vSaldoC Then
                e.Valid = False
                Vista.SetColumnError(cSaldoPagarC, "El valor a pagar digitado en CORDOBAS es mayor que el Saldo pendiente por pagar, por favor verifique")
            End If
            If vMoneda = "USD$" And vSaldoPagarD > vSaldoD Then
                e.Valid = False
                Vista.SetColumnError(cSaldoPagarD, "El valor a pagar digitado en DOLARES es mayor que el Saldo pendiente por pagar, por favor verifique")
            ElseIf dt.Tables(0).Rows(0).Item(0) And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
            ElseIf sbGuardarRet.Enabled = True And teNumRetencion.EditValue = "" And vNumeroRet = "" Then
                e.Valid = False
                Vista.SetColumnError(cNumeroRet, "Debe especificar el documento de retención para poder continuar")
            End If

            If Tasa = 0 Then
                e.Valid = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "ValidarDetallePagado"
    Private Function ValidarDetallePagado() As Boolean
        Dim J As Integer = 0
        For i = 0 To gvRegistros.DataRowCount - 1
            If (gvRegistros.GetRowCellValue(i, "A Pagar C$") <= 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0) Or
                (gvRegistros.GetRowCellValue(i, "A Pagar USD$") <= 0 And gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0) Then
                J = J + 1
            End If
        Next i

        If J = 0 Then
            Return True
        Else
            Return False
        End If
    End Function
#End Region

#Region "gvRegistros_CellValueChanged"
    Private Sub gvRegistros_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvRegistros.CellValueChanged
        Try
            If Val(tTCP.EditValue) <= 0 Then
                MsgBox("No se puede Actualizar el Pago porque no hay Tasa de Cambio Paralelo, por favor verifique para continuar", vbOKOnly, "Error")
                tTCP.Focus()
                Return
            End If
            If e.Column.FieldName.ToString = "A Pagar C$" Then
                columnaModifica = "A Pagar C$"
            ElseIf e.Column.FieldName.ToString = "A Pagar USD$" Then
                columnaModifica = "A Pagar USD$"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Guardar Retencion"

    Private Sub sbGuardarRet_Click(sender As Object, e As EventArgs) Handles sbGuardarRet.Click
        If glueRetencion.EditValue = -1 Then
            MsgBox("Debe elegir la Retención a aplicar para poder continuar con la grabación", vbOKOnly, "Advertencia")
            glueRetencion.Focus()
            Exit Sub
        End If

        If ValidarRetenciones() Then
            IdProveedor = 0
            IdEncargado = 0

            If ceCajaChicabanco.Checked = True Then
                GrabarRetencionesEncargado()
                CP = False
                MsgBox("Operación Realizada con Exito, el IdDocumento es: " & TransfEncargadosCompra, vbOKOnly, "Felicidades")
                If MsgBox("¿Desea continuar grabando Retenciones?", vbYesNo, "Elija su respuesta") = vbYes Then
                    glueRetencion.Enabled = True
                    sbGuardarRet.Enabled = True
                    sbAceptar.Enabled = False
                    lbTransaccion.Text = "REGISTRANDO PAGO DE RETENCIONES"
                    glueRetencion.EditValue = "-1"
                    teNumRetencion.EditValue = ""
                    sbMarcarTodo.Enabled = False
                    sbDesmarcarTodo.Enabled = False
                Else
                    glueRetencion.EditValue = "-1"
                    teNumRetencion.EditValue = ""
                    glueRetencion.Enabled = False
                    sbGuardarRet.Enabled = False
                    sbAceptar.Enabled = True
                    lbTransaccion.Text = "REGISTRANDO PAGO DE FACTURAS"
                    sbMarcarTodo.Enabled = True
                    sbDesmarcarTodo.Enabled = True
                End If
                CargarFacturasComprasEncargado(glueEncargado.EditValue)

            ElseIf ceCajaChicabanco.Checked = False Then
                GrabarRetenciones()
                CP = False
                MsgBox("Operación Realizada con Exito, el IdDocumento es: " & TransfProveedoresCompra, vbOKOnly, "Felicidades")
                If MsgBox("¿Desea continuar grabando Retenciones?", vbYesNo, "Elija su respuesta") = vbYes Then
                    glueRetencion.Enabled = True
                    sbGuardarRet.Enabled = True
                    sbAceptar.Enabled = False
                    lbTransaccion.Text = "REGISTRANDO PAGO DE RETENCIONES"
                    glueRetencion.EditValue = "-1"
                    teNumRetencion.EditValue = ""
                    sbMarcarTodo.Enabled = False
                    sbDesmarcarTodo.Enabled = False
                Else
                    glueRetencion.EditValue = "-1"
                    teNumRetencion.EditValue = ""
                    glueRetencion.Enabled = False
                    sbGuardarRet.Enabled = False
                    sbAceptar.Enabled = True
                    lbTransaccion.Text = "REGISTRANDO PAGO DE FACTURAS"
                    sbMarcarTodo.Enabled = True
                    sbDesmarcarTodo.Enabled = True
                End If
                CargarFacturasCompras()
            End If
        End If
    End Sub
#End Region

#Region "CargarFacturasCompras"
    Private Sub CargarFacturasCompras()
        Dim dsm As New DataSet

        Try
            Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                           Format(Month(deFecha.EditValue), "00"),
                                                                                           Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("
                                                UPDATE fc
                                                SET
	                                                fc.[Valor Cordobas Pagados] = (
		                                                SELECT	SUM(fcp.[Valor Cordobas])
		                                                FROM faComprasPagos AS fcp
		                                                WHERE fcp.id_empresa = fc.id_empresa AND 
		                                                fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra
	                                                ),
	                                                fc.[Valor Dolares Pagados] = (
		                                                SELECT	SUM(fcp.[Valor Dolares])
		                                                FROM faComprasPagos AS fcp
		                                                WHERE fcp.id_empresa = fc.id_empresa AND 
		                                                fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                                                )
                                                FROM faCompras AS fc
                                                WHERE fc.id_empresa = {0} AND 
                                                (fc.[Valor Cordobas Pagados] < 0 OR fc.[Valor Dolares Pagados] < 0)

                                                UPDATE fc
                                                SET
	                                                fc.[Valor Cordobas Pagados] = (
		                                                SELECT	SUM(fcp.[Valor Cordobas])
		                                                FROM faComprasPagos AS fcp
		                                                WHERE fcp.id_empresa = fc.id_empresa AND 
		                                                fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                                                ),
	                                                fc.[Valor Dolares Pagados] = (
		                                                SELECT	SUM(fcp.[Valor Dolares])
		                                                FROM faComprasPagos AS fcp
		                                                WHERE fcp.id_empresa = fc.id_empresa AND 
		                                                fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                                                )
                                                FROM faCompras AS fc
                                                WHERE fc.id_empresa = {0} AND fc.Moneda = 'C$' AND 
                                                fc.[Valor Cordobas Pagados] > fc.[Valor Cordobas]

                                                UPDATE fc
                                                SET
	                                                fc.[Valor Cordobas Pagados] = (
		                                                SELECT	SUM(fcp.[Valor Cordobas])
		                                                FROM faComprasPagos AS fcp
		                                                WHERE fcp.id_empresa = fc.id_empresa AND 
		                                                fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                                                ),
	                                                fc.[Valor Dolares Pagados] = (
		                                                SELECT	SUM(fcp.[Valor Dolares])
		                                                FROM faComprasPagos AS fcp
		                                                WHERE fcp.id_empresa = fc.id_empresa AND 
		                                                fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                                                )
                                                FROM faCompras AS fc
                                                WHERE fc.id_empresa = {0} AND fc.Moneda <> 'C$' AND 
                                                fc.[Valor Dolares Pagados] > fc.[Valor Dolares]

                                                SELECT
	                                                T.IdProveedor, 
	                                                T.[Razon Social], 
	                                                T.Id, 
	                                                T.NoFactura, 
	                                                T.Fecha, 
	                                                T.TC, 
	                                                T.Dias,
	                                                T.[Fecha V], 
	                                                T.Descripcion, 
	                                                T.Moneda, 
	                                                T.[Saldo Cordobas], 
	                                                T.[Saldo Dolares],
	                                                T.[A Pagar C$], 
	                                                T.[A Pagar USD$], 
	                                                T.IdCentroCosto, 
	                                                T.RUC, 
	                                                T.[Fecha Emision],
	                                                T.[Sub Total]
                                                FROM
                                                (
	                                                SELECT	fc.IdProveedor,
			                                                cp.[Razon Social],
			                                                fc.IdCompra AS Id,
			                                                fc.NoFactura,
			                                                fc.Fecha,
			                                                fc.[Tasa Cambio] AS TC,
			                                                fc.[Dias Credito] AS Dias,
			                                                fc.[Fecha Vencimiento] AS [Fecha V],
			                                                fc.Descripcion,
			                                                fc.Moneda,
			                                                (
				                                                fc.[Valor Cordobas] - fc.[Valor Cordobas Pagados]
			                                                ) AS [Saldo Cordobas],
			                                                (
				                                                fc.[Valor Dolares] - fc.[Valor Dolares Pagados]
			                                                ) AS [Saldo Dolares],
			                                                0.0000 AS [A Pagar C$], 
			                                                0.0000 AS [A Pagar USD$],
			                                                0 AS IdCentroCosto,
			                                                cp.RUC,
			                                                fc.[Fecha Emision],
			                                                fc.[Sub Total]
	                                                FROM faCompras AS fc
	                                                INNER JOIN ciProveedoresClasificacion AS cpc ON 
		                                                cpc.id_empresa = fc.id_empresa AND 
		                                                cpc.TipoProveedor = fc.IdProveedor
	                                                INNER JOIN ciProveedores AS cp ON 
		                                                cp.id_empresa = cpc.id_empresa AND 
		                                                cp.IdProveedor = cpc.IdProveedor
	                                                INNER JOIN [ciTipoProveedor] TP ON 
		                                                cpc.IdTipoProveedor = TP.IdTipoProveedor AND 
		                                                cpc.id_empresa = TP.id_empresa
	                                                WHERE fc.id_empresa = {0} AND 
	                                                fc.Fecha <= CONVERT(DATE,GETDATE()) AND fc.Anulada = 0 AND 
	                                                fc.Pagada = 0
                                                ) AS T
                                                WHERE T.Fecha <= '{1}';", IdEmpresa, sFecha), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("IdCentroCosto").Width = 90
                gvRegistros.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
                gvRegistros.Columns("IdProveedor").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdProveedor").Width = 80
                gvRegistros.Columns("Razon Social").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Razon Social").Width = 240
                gvRegistros.Columns("Id").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Id").Width = 120
                gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("NoFactura").Width = 70
                gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha").Width = 70
                gvRegistros.Columns("TC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("TC").Width = 60
                gvRegistros.Columns("Dias").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Dias").Width = 40
                gvRegistros.Columns("Fecha V").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha V").Width = 70
                gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Descripcion").Width = 200
                gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Moneda").Width = 55
                gvRegistros.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Cordobas").Width = 90
                gvRegistros.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Dolares").Width = 90
                gvRegistros.Columns("RUC").Visible = False
                gvRegistros.Columns("Fecha Emision").Visible = False
                gvRegistros.Columns("Sub Total").Visible = False

                ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n2"
                ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n2"
                ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualD.DisplayFormat.FormatString = "n2"
                ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualD.Mask.EditMask = "n2"

                If tMoneda.EditValue = "CORDOBAS" Then
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                Else
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                End If

                gvRegistros.GroupSummary.Add()

                gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
            Else
                MsgBox("No hay registros de Compras disponibles para Pagar", vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region
#Region "CargarFacturasComprasEncargado"
    Private Sub CargarFacturasComprasEncargado(ByVal IdEncargado As Integer)
        Dim dsm As New DataSet

        Try
            Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                           Format(Month(deFecha.EditValue), "00"),
                                                                                           Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("SELECT  IdEncargado,
                                                                Encargado,
                                                                IdCompra AS Id,
                                                                NoFactura,
                                                                Fecha,
                                                                [Tasa Cambio] AS TC,
                                                                [Dias Credito] AS Dias,
                                                                [Fecha Vencimiento] AS [Fecha V],
                                                                Descripcion,
                                                                Moneda,
                                                                [Saldo Cordobas],
                                                                [Saldo Dolares],
                                                                0.0000 AS [A Pagar C$], 
                                                                0.0000 AS [A Pagar USD$],
                                                                0 As IdCentroCosto,
                                                                [Fecha Emision],
                                                                [Sub Total]
                                                FROM        fAntiguedadSaldosEncargados({0},'{1}',{2})
                                                WHERE Contabilizado = 1 AND Debe = Haber AND
                                                (
	                                                (Moneda = 'C$' AND [Saldo Cordobas] > 0) OR
	                                                (Moneda = 'USD$' AND [Saldo Dolares] > 0)
                                                )
                                                ORDER BY Fecha", IdEmpresa, sFecha, IdEncargado), "ComprasEncargado")
            If dsm.Tables("ComprasEncargado").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("ComprasEncargado")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("IdCentroCosto").Width = 90
                gvRegistros.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
                gvRegistros.Columns("IdEncargado").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdEncargado").Width = 80
                gvRegistros.Columns("Encargado").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Encargado").Width = 240
                gvRegistros.Columns("Id").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Id").Width = 120
                gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("NoFactura").Width = 70
                gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha").Width = 70
                gvRegistros.Columns("TC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("TC").Width = 60
                gvRegistros.Columns("Dias").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Dias").Width = 40
                gvRegistros.Columns("Fecha V").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha V").Width = 70
                gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Descripcion").Width = 200
                gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Moneda").Width = 55
                gvRegistros.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Cordobas").Width = 90
                gvRegistros.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Dolares").Width = 90
                gvRegistros.Columns("Fecha Emision").Visible = False
                gvRegistros.Columns("Sub Total").Visible = False

                ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n2"
                ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n2"
                ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualD.DisplayFormat.FormatString = "n2"
                ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualD.Mask.EditMask = "n2"

                If tMoneda.EditValue = "CORDOBAS" Then
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                Else
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                End If

                gvRegistros.GroupSummary.Add()

                gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
            Else
                MsgBox("No hay registros de Compras disponibles para Pagar", vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "CargarFacturasComprasRetenciones"
    Private Sub CargarFacturasComprasRetenciones()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("
                    UPDATE fc
                    SET
	                    fc.[Valor Cordobas Pagados] = (
		                    SELECT	SUM(fcp.[Valor Cordobas])
		                    FROM faComprasPagos AS fcp
		                    WHERE fcp.id_empresa = fc.id_empresa AND 
		                    fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra
	                    ),
	                    fc.[Valor Dolares Pagados] = (
		                    SELECT	SUM(fcp.[Valor Dolares])
		                    FROM faComprasPagos AS fcp
		                    WHERE fcp.id_empresa = fc.id_empresa AND 
		                    fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                    )
                    FROM faCompras AS fc
                    WHERE fc.id_empresa = {0} AND 
                    (fc.[Valor Cordobas Pagados] < 0 OR fc.[Valor Dolares Pagados] < 0)

                    UPDATE fc
                    SET
	                    fc.[Valor Cordobas Pagados] = (
		                    SELECT	SUM(fcp.[Valor Cordobas])
		                    FROM faComprasPagos AS fcp
		                    WHERE fcp.id_empresa = fc.id_empresa AND 
		                    fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                    ),
	                    fc.[Valor Dolares Pagados] = (
		                    SELECT	SUM(fcp.[Valor Dolares])
		                    FROM faComprasPagos AS fcp
		                    WHERE fcp.id_empresa = fc.id_empresa AND 
		                    fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                    )
                    FROM faCompras AS fc
                    WHERE fc.id_empresa = {0} AND fc.Moneda = 'C$' AND 
                    fc.[Valor Cordobas Pagados] > fc.[Valor Cordobas]

                    UPDATE fc
                    SET
	                    fc.[Valor Cordobas Pagados] = (
		                    SELECT	SUM(fcp.[Valor Cordobas])
		                    FROM faComprasPagos AS fcp
		                    WHERE fcp.id_empresa = fc.id_empresa AND 
		                    fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                    ),
	                    fc.[Valor Dolares Pagados] = (
		                    SELECT	SUM(fcp.[Valor Dolares])
		                    FROM faComprasPagos AS fcp
		                    WHERE fcp.id_empresa = fc.id_empresa AND 
		                    fcp.Anulado = 0 AND fcp.IdCompra = fc.IdCompra	
	                    )
                    FROM faCompras AS fc
                    WHERE fc.id_empresa = {0} AND fc.Moneda <> 'C$' AND 
                    fc.[Valor Dolares Pagados] > fc.[Valor Dolares]

                    SELECT
	                    T.IdProveedor, 
	                    T.[Razon Social], 
	                    T.Id, 
	                    T.NoFactura, 
	                    T.Fecha, 
	                    T.TC, 
	                    T.Dias,
	                    T.[Fecha V], 
	                    T.Descripcion, 
	                    T.Moneda, 
	                    T.[Saldo Cordobas], 
	                    T.[Saldo Dolares],
	                    T.[A Pagar C$], 
	                    T.[A Pagar USD$], 
	                    T.IdCentroCosto, 
	                    T.[Numero Retencion],
	                    T.RUC, 
	                    T.[Fecha Emision],
	                    T.[Sub Total],
	                    T.[Sub Total Dolares]
                    FROM
                    (
	                    SELECT  Q1.IdProveedor, 
			                    Q2.[Razon Social], 
			                    Q1.IdCompra AS Id,
			                    Q1.NoFactura,
			                    Q1.Fecha,
			                    Q1.[Tasa Cambio] AS TC,
			                    Q1.[Dias Credito] AS Dias,
			                    Q1.[Fecha Vencimiento] AS [Fecha V],
			                    Q1.Descripcion,
			                    Q1.Moneda,
			                    (Q1.[Valor Cordobas] - Q1.[Valor Cordobas Pagados]) AS [Saldo Cordobas],
			                    (Q1.[Valor Dolares] - Q1.[Valor Dolares Pagados]) AS [Saldo Dolares],
			                    0.0000 AS [A Pagar C$], 
			                    0.0000 AS [A Pagar USD$],
			                    0 AS IdCentroCosto,
			                    '' AS [Numero Retencion],
			                    Q2.RUC,
			                    Q1.[Fecha Emision],
			                    Q1.[Sub Total],
			                    Q1.[Sub Total Dolares]
	                    FROM faCompras AS Q1
	                    INNER JOIN  ciProveedoresClasificacion AS Q3 ON 
		                    Q3.id_empresa = Q1.id_empresa AND 
		                    Q3.TipoProveedor = Q1.IdProveedor
	                    INNER JOIN  ciProveedores AS Q2 ON 
		                    Q2.IdProveedor = Q3.IdProveedor AND 
		                    Q2.id_empresa = Q3.id_empresa
	                    WHERE Q1.id_empresa = {0} 
	                    AND Q1.Pagada = 0 
	                    AND Q1.Anulada = 0 
	                    AND Q1.Contabilizado = 1
	                    AND Q2.[Pago Retenciones] = 'RETENER AL PAGAR' AND Q1.Fecha <= CONVERT(DATE,GETDATE())
	                    --ORDER BY Q1.Fecha
                    ) AS T
                    WHERE T.Fecha <= '{1}';",
                                                IdEmpresa,
                                                Format(deFecha.EditValue, "yyyy/MM/dd")), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("IdCentroCosto").Width = 90
                gvRegistros.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
                gvRegistros.Columns("IdProveedor").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdProveedor").Width = 80
                gvRegistros.Columns("Razon Social").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Razon Social").Width = 240
                gvRegistros.Columns("Id").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Id").Width = 40
                gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("NoFactura").Width = 70
                gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha").Width = 70
                gvRegistros.Columns("TC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("TC").Width = 60
                gvRegistros.Columns("Dias").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Dias").Width = 40
                gvRegistros.Columns("Fecha V").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha V").Width = 70
                gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Descripcion").Width = 200
                gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Moneda").Width = 55
                gvRegistros.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Cordobas").Width = 90
                gvRegistros.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Dolares").Width = 90
                gvRegistros.Columns("RUC").Visible = False
                gvRegistros.Columns("Fecha Emision").Visible = False
                gvRegistros.Columns("Sub Total").Visible = False
                gvRegistros.Columns("Numero Retencion").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Numero Retencion").Width = 150

                ritPagoActualC.Mask.MaskType = Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n2"
                ritPagoActualC.DisplayFormat.FormatType = FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n2"

                ritPagoActualD.DisplayFormat.FormatType = FormatType.Numeric
                ritPagoActualD.DisplayFormat.FormatString = "n2"
                ritPagoActualD.Mask.MaskType = Mask.MaskType.Numeric
                ritPagoActualD.Mask.EditMask = "n2"

                If tMoneda.EditValue = "CORDOBAS" Then
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                Else
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                End If

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
            Else
                MsgBox("No hay registros de Compras para el Proveedor: " & "Prueba", vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "CargarFacturasComprasRetencionesxEncargado"
    Private Sub CargarFacturasComprasRetencionesxEncargado(ByVal IdEncargado As Integer)
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SELECT  Q1.IdEncargado, 
                                                                Q2.Encargado, 
                                                                Q1.IdCompra AS Id,
                                                                Q1.NoFactura,
                                                                Q1.Fecha,
                                                                Q1.[Tasa Cambio] AS TC,
                                                                Q1.[Dias Credito] AS Dias,
                                                                Q1.[Fecha Vencimiento] AS [Fecha V],
                                                                Q1.Descripcion,
                                                                Q1.Moneda,
                                                                (Q1.[Valor Cordobas] - Q1.[Valor Cordobas Pagados]) AS [Saldo Cordobas],
                                                                (Q1.[Valor Dolares] - Q1.[Valor Dolares Pagados]) AS [Saldo Dolares],
                                                                0.0000 AS [A Pagar C$], 
                                                                0.0000 AS [A Pagar USD$],
                                                                0 AS IdCentroCosto,
                                                                '' AS [Numero Retencion],
                                                                Q1.[Fecha Emision],
                                                                CASE WHEN Q1.Moneda = 'USD$'
                                                                        THEN    Q1.[Sub Total Dolares]
                                                                        ELSE     Q1.[Sub Total]
                                                                END AS [Sub Total]
                                                        FROM faCompras AS Q1
                                                        INNER JOIN faEncargado as Q2 
                                                            ON Q1.id_empresa =  Q2.id_empresa 
                                                            AND Q1.IdEncargado = Q2.IdEncargado
                                                        WHERE Q1.id_empresa = {0} 
                                                        AND Q1.Pagada = 0 
                                                        AND Q1.Anulada = 0 
                                                        AND Q1.Contabilizado = 1                                                                                           
                                                        AND Q1.Fecha <= '{1}' 
                                                        AND Q1.IdEncargado = {2} 
                                                        ORDER BY  Q1.Fecha",
                                                        IdEmpresa,
                                                        Format(deFecha.EditValue, "yyyy/MM/dd"), IdEncargado), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("IdCentroCosto").Width = 90
                gvRegistros.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto
                gvRegistros.Columns("IdEncargado").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdEncargado").Width = 80
                gvRegistros.Columns("Encargado").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Encargado").Width = 240
                gvRegistros.Columns("Id").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Id").Width = 40
                gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("NoFactura").Width = 70
                gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha").Width = 70
                gvRegistros.Columns("TC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("TC").Width = 60
                gvRegistros.Columns("Dias").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Dias").Width = 40
                gvRegistros.Columns("Fecha V").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha V").Width = 70
                gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Descripcion").Width = 200
                gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Moneda").Width = 55
                gvRegistros.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Cordobas").Width = 90
                gvRegistros.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Saldo Dolares").Width = 90
                gvRegistros.Columns("RUC").Visible = False
                gvRegistros.Columns("Fecha Emision").Visible = False
                gvRegistros.Columns("Sub Total").Visible = False
                gvRegistros.Columns("Numero Retencion").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Numero Retencion").Width = 150

                ritPagoActualC.Mask.MaskType = Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n2"
                ritPagoActualC.DisplayFormat.FormatType = FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n2"

                ritPagoActualD.DisplayFormat.FormatType = FormatType.Numeric
                ritPagoActualD.DisplayFormat.FormatString = "n2"
                ritPagoActualD.Mask.MaskType = Mask.MaskType.Numeric
                ritPagoActualD.Mask.EditMask = "n2"

                If tMoneda.EditValue = "CORDOBAS" Then
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                Else
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90
                End If

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
            Else
                MsgBox("No hay registros de Compras para el Encargado: " & "Prueba", vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "GrabarRetenciones"
    Private Sub GrabarRetenciones()
        Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim IdPago As Integer = 0
        Dim ds As New DataSet
        Dim da As New DataSet

        If tTC.EditValue = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MsgBox("No se puede realizar la grabación de la Transferencia porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No puede generar la Transferencia ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            Try
                objeDocumentos.IdEmpresa = IdEmpresa
                objeDocumentos.IdDocumento = ""
                objeDocumentos.IdBanco = IDBanco
                objeDocumentos.IdCuenta = IdCuenta
                If ceCajaChicabanco.Checked = True Then
                    objeDocumentos.IdTipoMovimiento = 15
                ElseIf ceCajaChicabanco.Checked = False Then
                    objeDocumentos.IdTipoMovimiento = 9
                End If

                objeDocumentos.Banco = Banco
                objeDocumentos.NoCuenta = CuentaB
                objeDocumentos.NoDocumento = tBeneficiario.Text
                objeDocumentos.Transaccion = False
                objeDocumentos.Beneficiario = ""
                objeDocumentos.IdProveedor = 0
                objeDocumentos.IdEncargado = 0
                objeDocumentos.Encargado = ""
                objeDocumentos.CajaChica = False
                objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                    Format(Month(deFecha.EditValue), "00"),
                                                                    Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeDocumentos.Concepto = ""
                If Moneda = "CORDOBAS" Then
                    objeDocumentos.MontoC = 0
                    objeDocumentos.MontoU = 0
                    objeDocumentos.MontoLetras = BuscarLetras(0)
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentos.MontoU = 0
                    objeDocumentos.MontoC = 0
                    objeDocumentos.MontoLetras = BuscarLetras(0)
                End If
                objeDocumentos.TC = Val(tTC.EditValue)
                objeDocumentos.Conciliado = False
                objeDocumentos.Anulado = False
                objeDocumentos.Contabilizado = False
                objeDocumentos.Comentario = ""
                objeDocumentos.AsientoContable = ""
                objeDocumentos.FechaConciliacion = ""
                objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                objeDocumentos.Uc = Usuario
                objeDocumentos.Um = Usuario

                objeDocumentosD.Linea = 1
                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                objeDocumentosD.RUC = ""
                objeDocumentosD.RazonSocial = ""
                objeDocumentosD.Factura = ""
                objeDocumentosD.SubTotal = 0
                objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                objeDocumentosD.NumeroRetencion = String.Empty

                objeDocumentosD.CuentaC = CuentaC
                objeDocumentosD.NombreCuenta = NombreCuenta
                objeDocumentosD.IdCentroCosto = 0

                If Moneda = "CORDOBAS" Then
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0
                End If
                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                If ceCajaChicabanco.Checked = True Then
                    TransfEncargadosCompra = objeDocumentos.IdDocumento
                    FacturasPagadasEncargado = "Retenciones Aplicadas: "
                    For i = 0 To gvRegistros.DataRowCount - 1
                        If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                            If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = String.Format("Pago Múltiple x Transf: {1}, Retención: {2}",
                                                                          "",
                                                                          objeDocumentos.IdDocumento,
                                                                          IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue))

                                '"Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = ""
                                objeDocumentosD.RazonSocial = ""
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.DebeU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = ""
                                objeDocumentosD.RazonSocial = ""
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                objeDocumentosD.CuentaC = glueRetencion.GetSelectedDataRow("Cuenta Contable")
                                objeDocumentosD.NombreCuenta = glueRetencion.GetSelectedDataRow("Descripcion")
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                            ElseIf gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = ""
                                objeDocumentosD.RazonSocial = ""
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue

                                objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")
                                objeDocumentosD.DebeU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) / Val(tTCP.EditValue), 2)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = ""
                                objeDocumentosD.RazonSocial = ""
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                objeDocumentosD.CuentaC = glueRetencion.GetSelectedDataRow("Cuenta Contable")
                                objeDocumentosD.NombreCuenta = glueRetencion.GetSelectedDataRow("Descripcion")
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)
                                objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                da = objnFG.Consultas(String.Format("
                                    Select  SUM(DebeC$),
                                            SUM(HaberC$),
                                            SUM(DebeU$),
                                            SUM(HaberU$)
                                    From bcDocumentosDetalle
                                    Where id_empresa = {0} And 
                                    IdDocumento = '{1}';
                                ", IdEmpresa,
                                   objeDocumentos.IdDocumento), "dfc")

                                If gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue) > gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") Then
                                    ds = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                    objeDocumentosD.RUC = ""
                                    objeDocumentosD.RazonSocial = ""
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                    'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                    objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                    objeDocumentosD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = da.Tables(0).Rows(0).Item(1) - da.Tables(0).Rows(0).Item(0)
                                    'Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue), 2) - Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC"), 2)
                                    objeDocumentosD.DebeU = da.Tables(0).Rows(0).Item(3) - da.Tables(0).Rows(0).Item(2)
                                    '(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue) - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) / Val(tTCP.EditValue)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.HaberU = 0

                                    objeDocumentosD.Um = Usuario
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                Else
                                    ds = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                    objeDocumentosD.RUC = ""
                                    objeDocumentosD.RazonSocial = ""
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                    'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                    objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                    objeDocumentosD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberC = da.Tables(0).Rows(0).Item(0) - da.Tables(0).Rows(0).Item(1)
                                    'Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue), 2)
                                    objeDocumentosD.HaberU = da.Tables(0).Rows(0).Item(2) - da.Tables(0).Rows(0).Item(3)
                                    '(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)) / Val(tTCP.EditValue)

                                    objeDocumentosD.Um = Usuario
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                End If
                            End If
                            objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD;
                                                                Execute spComprasPago {0},
                                                                        {1},
                                                                        '{2}',
                                                                        '{3}',
                                                                        '{4}',
                                                                        '{5}',
                                                                        '{6}',
                                                                        '{7}',
                                                                        '{8}',
                                                                        '{9}',
                                                                        {10},
                                                                        {11},
                                                                        {12},
                                                                        {13},
                                                                        '{14}',
                                                                        {15},
                                                                        {16};",
                                                       IdEmpresa,
                                                       IdPago,
                                                       gvRegistros.GetRowCellValue(i, "Id"),
                                                       gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                       objeDocumentos.IdDocumento,
                                                       gvRegistros.GetRowCellValue(i, "IdProveedor"),
                                                       gvRegistros.GetRowCellValue(i, "IdEncargado"),
                                                       Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                       "Retención Aplicada Pago Múltiple x Transf",
                                                       teNumRetencion.EditValue,
                                                       Moneda,
                                                       Val(tTC.EditValue),
                                                       Val(tTCP.EditValue),
                                                       gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                       gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                       Usuario,
                                                       gvRegistros.GetRowCellValue(i, "IdCentroCosto")))

                            If Moneda = "CORDOBAS" Then
                                FacturasPagadasEncargado = String.Format("{0} - {1} - ({2}) ({3})",
                                                                           FacturasPagadasEncargado,
                                                                           gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                                           IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue),
                                                                           Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero))

                                'FacturasPagadasEncargado & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$")) & ")"
                            Else
                                FacturasPagadasEncargado = String.Format("{0} - {1} - ({2}) ({3})",
                                                                           FacturasPagadasEncargado,
                                                                           gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                                           IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue),
                                                                           Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero))

                                'FacturasPagadasEncargado & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$")) & ")"
                            End If
                            objnFG.EjecutarComando(String.Format("Update bcDocumentos Set Concepto = '{0}' Where id_empresa = {1} And IdDocumento = '{2}'",
                              FacturasPagadasEncargado, IdEmpresa, objeDocumentos.IdDocumento))

                        End If
                    Next i
                ElseIf ceCajaChicabanco.Checked = False Then
                    TransfProveedoresCompra = objeDocumentos.IdDocumento
                    FacturasPagadasProveedores = "Retenciones Aplicadas: "
                    For i = 0 To gvRegistros.DataRowCount - 1
                        If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                            dsp = objnFG.Consultas(String.Format("SELECT Q4.[Cuenta Contable], 
                                                                         Q2.Descripcion 
                                                                FROM  ciProveedoresClasificacion AS Q3
                                                                INNER JOIN ciProveedores AS Q1 
                                                                    ON Q3.id_empresa = Q1.id_empresa 
                                                                    AND Q3.IdProveedor = Q1.IdProveedor
                                                                INNER JOIN ciTipoProveedor AS Q4 
                                                                    ON Q3.id_empresa = Q4.id_empresa 
                                                                    AND Q3.IdTipoProveedor = Q4.IdTipoProveedor
                                                                INNER JOIN cCatalogoContable AS Q2 
                                                                    ON Q4.[Cuenta Contable] = Q2.Cuenta 
                                                                    AND Q4.id_empresa = Q2.id_empresa
                                                                WHERE Q1.id_empresa = {0} 
                                                                AND Q3.TipoProveedor = {1};",
                                                                IdEmpresa,
                                                                gvRegistros.GetRowCellValue(i, "IdProveedor")), "Proveedor")

                            If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = String.Format("Pago Múltiple x Transf: {1}, Retención: {2}",
                                                                          "",
                                                                          objeDocumentos.IdDocumento,
                                                                          IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue))

                                '"Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)


                                objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.DebeU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                objeDocumentosD.CuentaC = glueRetencion.GetSelectedDataRow("Cuenta Contable")
                                objeDocumentosD.NombreCuenta = glueRetencion.GetSelectedDataRow("Descripcion")
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                            ElseIf gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")
                                objeDocumentosD.DebeU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) / Val(tTCP.EditValue), 2)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                objeDocumentosD.CuentaC = glueRetencion.GetSelectedDataRow("Cuenta Contable")
                                objeDocumentosD.NombreCuenta = glueRetencion.GetSelectedDataRow("Descripcion")
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)
                                objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                                da = objnFG.Consultas(String.Format("
                                    Select  SUM(DebeC$),
                                            SUM(HaberC$),
                                            SUM(DebeU$),
                                            SUM(HaberU$)
                                    From bcDocumentosDetalle
                                    Where id_empresa = {0} And 
                                    IdDocumento = '{1}';
                                ", IdEmpresa,
                                   objeDocumentos.IdDocumento), "dfc")

                                If gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue) > gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") Then
                                    ds = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                    'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                    objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                    objeDocumentosD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = da.Tables(0).Rows(0).Item(1) - da.Tables(0).Rows(0).Item(0)
                                    'Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue), 2) - Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC"), 2)
                                    objeDocumentosD.DebeU = da.Tables(0).Rows(0).Item(3) - da.Tables(0).Rows(0).Item(2)
                                    '(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue) - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) / Val(tTCP.EditValue)
                                    objeDocumentosD.HaberC = 0
                                    objeDocumentosD.HaberU = 0

                                    objeDocumentosD.Um = Usuario
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                Else
                                    ds = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                    objeDocumentosD.Linea = 0
                                    objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                    objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                    objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                    objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                    objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                    'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                    objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                    objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                    objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                    objeDocumentosD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                                    objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                    objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                    objeDocumentosD.DebeC = 0
                                    objeDocumentosD.DebeU = 0
                                    objeDocumentosD.HaberC = da.Tables(0).Rows(0).Item(0) - da.Tables(0).Rows(0).Item(1)
                                    'Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue), 2)
                                    objeDocumentosD.HaberU = da.Tables(0).Rows(0).Item(2) - da.Tables(0).Rows(0).Item(3)
                                    '(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)) / Val(tTCP.EditValue)

                                    objeDocumentosD.Um = Usuario
                                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                                End If
                            End If

                            objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD;
                                                                Execute spComprasPago   {0},
                                                                                        {1},
                                                                                        '{2}',
                                                                                        '{3}',
                                                                                        '{4}',
                                                                                        '{5}',
                                                                                        '{6}',
                                                                                        '{7}',
                                                                                        '{8}',
                                                                                        '{9}',
                                                                                        {10},
                                                                                        {11},
                                                                                        {12},
                                                                                        {13},
                                                                                        '{14}',
                                                                                        {15},
                                                                                        {16};",
                                                             IdEmpresa,
                                                             IdPago,
                                                             gvRegistros.GetRowCellValue(i, "Id"),
                                                             gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                             objeDocumentos.IdDocumento,
                                                             gvRegistros.GetRowCellValue(i, "IdProveedor"),
                                                             gvRegistros.GetRowCellValue(i, "IdEncargado"),
                                                             Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                             "Retención Aplicada Pago Múltiple x Transf",
                                                             teNumRetencion.EditValue,
                                                             Moneda,
                                                             Val(tTC.EditValue),
                                                             Val(tTCP.EditValue),
                                                             gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                             gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                             Usuario,
                                                             gvRegistros.GetRowCellValue(i, "IdCentroCosto")))
                            If Moneda = "CORDOBAS" Then
                                FacturasPagadasProveedores = String.Format("{0} - {1} - ({2}) ({3})",
                                                                           FacturasPagadasProveedores,
                                                                           gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                                           IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue),
                                                                           Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero))

                                'FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$")) & ")"
                            Else
                                FacturasPagadasProveedores = String.Format("{0} - {1} - ({2}) ({3})",
                                                                           FacturasPagadasProveedores,
                                                                           gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                                           IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue),
                                                                           Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero))

                                'FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$")) & ")"
                            End If

                            objnFG.EjecutarComando(String.Format("  Update bcDocumentos 
                                                                    Set 
                                                                        Concepto = '{0}' 
                                                                    Where id_empresa = {1} And 
                                                                    IdDocumento = '{2}'",
                            FacturasPagadasProveedores, IdEmpresa, objeDocumentos.IdDocumento))
                        End If
                    Next i
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

#End Region

#Region "GrabarRetencionesEncargado"
    Private Sub GrabarRetencionesEncargado()
        Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim IdPago As Integer = 0
        Dim ds As New DataSet
        Dim da As New DataSet

        If tTC.EditValue = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MsgBox("No se puede realizar la grabación de la Transferencia porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No puede generar la Transferencia ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            Try
                objeDocumentos.IdEmpresa = IdEmpresa
                objeDocumentos.IdDocumento = ""
                objeDocumentos.IdBanco = IDBanco
                objeDocumentos.IdCuenta = IdCuenta
                objeDocumentos.IdTipoMovimiento = 15
                objeDocumentos.Banco = Banco
                objeDocumentos.NoCuenta = CuentaB
                objeDocumentos.NoDocumento = tBeneficiario.Text
                objeDocumentos.Transaccion = False
                objeDocumentos.Beneficiario = ""
                objeDocumentos.IdProveedor = 0
                objeDocumentos.IdEncargado = glueEncargado.EditValue
                objeDocumentos.Encargado = glueEncargado.GetSelectedDataRow("Encargado")
                objeDocumentos.CajaChica = True
                objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                  Format(Month(deFecha.EditValue), "00"),
                                                                                                  Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeDocumentos.Concepto = ""
                If Moneda = "CORDOBAS" Then
                    objeDocumentos.MontoC = 0
                    objeDocumentos.MontoU = 0
                    objeDocumentos.MontoLetras = BuscarLetras(0)
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentos.MontoU = 0
                    objeDocumentos.MontoC = 0
                    objeDocumentos.MontoLetras = BuscarLetras(0)
                End If
                objeDocumentos.TC = Val(tTC.EditValue)
                objeDocumentos.Conciliado = False
                objeDocumentos.Anulado = False
                objeDocumentos.Contabilizado = False
                objeDocumentos.Comentario = ""
                objeDocumentos.AsientoContable = ""
                objeDocumentos.FechaConciliacion = ""
                objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")
                objeDocumentos.Uc = Usuario
                objeDocumentos.Um = Usuario

                objeDocumentosD.Linea = 1
                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento

                objeDocumentosD.RUC = ""
                objeDocumentosD.RazonSocial = ""
                objeDocumentosD.Factura = ""
                objeDocumentosD.SubTotal = 0
                objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                objeDocumentosD.NumeroRetencion = String.Empty

                objeDocumentosD.CuentaC = CuentaC
                objeDocumentosD.NombreCuenta = NombreCuenta
                objeDocumentosD.IdCentroCosto = 0

                If Moneda = "CORDOBAS" Then
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0
                End If
                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                TransfEncargadosCompra = objeDocumentos.IdDocumento

                FacturasPagadasEncargado = "Retenciones Aplicadas: "

                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                        If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = String.Format("Pago Múltiple x Transf: {1}, Retención: {2}",
                                                                          "",
                                                                          objeDocumentos.IdDocumento,
                                                                          IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue))
                            '"Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                            objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                            objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                            objeDocumentosD.IdRetencion = glueRetencion.EditValue

                            objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                            objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                            objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                            objeDocumentosD.DebeU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                            objeDocumentosD.HaberC = 0
                            objeDocumentosD.HaberU = 0

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                            objeDocumentosD.SubTotal = gvRegistros.GetRowCellValue(i, "Sub Total")
                            objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                            objeDocumentosD.IdRetencion = glueRetencion.EditValue
                            objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                            objeDocumentosD.CuentaC = glueRetencion.GetSelectedDataRow("Cuenta Contable")
                            objeDocumentosD.NombreCuenta = glueRetencion.GetSelectedDataRow("Descripcion")
                            objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                            objeDocumentosD.DebeC = 0
                            objeDocumentosD.DebeU = 0
                            objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                            objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                        ElseIf gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                            objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                            'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                            objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                            objeDocumentosD.IdRetencion = glueRetencion.EditValue
                            objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)


                            objeDocumentosD.CuentaC = dsp.Tables(0).Rows(0).Item(0)
                            objeDocumentosD.NombreCuenta = dsp.Tables(0).Rows(0).Item(1)
                            objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                            objeDocumentosD.DebeC = gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")
                            objeDocumentosD.DebeU = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) / Val(tTCP.EditValue), 2)
                            objeDocumentosD.HaberC = 0
                            objeDocumentosD.HaberU = 0

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                            objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                            objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                            objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                            objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                            'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                            objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                            objeDocumentosD.IdRetencion = glueRetencion.EditValue
                            objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)


                            objeDocumentosD.CuentaC = glueRetencion.GetSelectedDataRow("Cuenta Contable")
                            objeDocumentosD.NombreCuenta = glueRetencion.GetSelectedDataRow("Descripcion")
                            objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                            objeDocumentosD.DebeC = 0
                            objeDocumentosD.DebeU = 0
                            objeDocumentosD.HaberC = gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)
                            objeDocumentosD.HaberU = gvRegistros.GetRowCellValue(i, "A Pagar USD$")

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                            da = objnFG.Consultas(String.Format("
                                    Select  SUM(DebeC$),
                                            SUM(HaberC$),
                                            SUM(DebeU$),
                                            SUM(HaberU$)
                                    From bcDocumentosDetalle
                                    Where id_empresa = {0} And 
                                    IdDocumento = '{1}';
                                ", IdEmpresa,
                                   objeDocumentos.IdDocumento), "dfc")

                            If gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue) > gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") Then
                                ds = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 0
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 10
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 0
                                                                        END", IdEmpresa), "Diferencial")
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)


                                objeDocumentosD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = da.Tables(0).Rows(0).Item(1) - da.Tables(0).Rows(0).Item(0)
                                'Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue), 2) - Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC"), 2)
                                objeDocumentosD.DebeU = da.Tables(0).Rows(0).Item(3) - da.Tables(0).Rows(0).Item(2)
                                '(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue) - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")) / Val(tTCP.EditValue)
                                objeDocumentosD.HaberC = 0
                                objeDocumentosD.HaberU = 0

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                            Else
                                ds = objnFG.Consultas(String.Format("IF NOT EXISTS (
	                                                                        SELECT	Cuenta
	                                                                        FROM faConfiguracionCxP
	                                                                        WHERE id_empresa = {0} AND 
	                                                                        Activa = 1 AND Utilidad = 1
                                                                        )
                                                                        BEGIN
	                                                                        SELECT  Q1.Cuenta,
			                                                                        Q2.Descripcion 
	                                                                        FROM mseConfiguracion AS Q1
	                                                                        INNER JOIN cCatalogoContable AS Q2 
		                                                                        On Q1.id_empresa = Q2.id_empresa 
		                                                                        AND Q1.Cuenta = Q2.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} 
	                                                                        AND Id = 11
                                                                        END
                                                                        ELSE
                                                                        BEGIN
	                                                                        SELECT TOP (1) Q1.Cuenta,
			                                                                        ccc.Descripcion
	                                                                        FROM faConfiguracionCxP AS Q1
	                                                                        INNER JOIN cCatalogoContable AS ccc ON
		                                                                        Q1.id_empresa = ccc.id_empresa AND 
		                                                                        Q1.Cuenta = ccc.Cuenta
	                                                                        WHERE Q1.id_empresa = {0} AND 
	                                                                        Q1.Activa = 1 AND Q1.Utilidad = 1
                                                                        END", IdEmpresa), "Diferencial")
                                objeDocumentosD.Linea = 0
                                objeDocumentosD.Documento = "Pago Múltiple x Transf: " & objeDocumentos.IdDocumento & " , Retención: " & teNumRetencion.EditValue

                                objeDocumentosD.RUC = gvRegistros.GetRowCellValue(i, "RUC")
                                objeDocumentosD.RazonSocial = gvRegistros.GetRowCellValue(i, "Razon Social")
                                objeDocumentosD.Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeDocumentosD.SubTotal = Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * Val(tTCP.EditValue)), 2)
                                'Math.Round((gvRegistros.GetRowCellValue(i, "Sub Total") * gvRegistros.GetRowCellValue(i, "TC")), 2)
                                objeDocumentosD.FechaEmision = gvRegistros.GetRowCellValue(i, "Fecha Emision")
                                objeDocumentosD.IdRetencion = glueRetencion.EditValue
                                objeDocumentosD.NumeroRetencion = IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue)

                                objeDocumentosD.CuentaC = ds.Tables(0).Rows(0).Item(0)
                                objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(1)
                                objeDocumentosD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                                objeDocumentosD.DebeC = 0
                                objeDocumentosD.DebeU = 0
                                objeDocumentosD.HaberC = da.Tables(0).Rows(0).Item(0) - da.Tables(0).Rows(0).Item(1)
                                'Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue), 2)
                                objeDocumentosD.HaberU = da.Tables(0).Rows(0).Item(2) - da.Tables(0).Rows(0).Item(3)
                                '(gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") - gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)) / Val(tTCP.EditValue)

                                objeDocumentosD.Um = Usuario
                                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                            End If
                        End If

                        objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD;
                                                            Execute spComprasPago   {0},
                                                                                    {1},
                                                                                    '{2}',
                                                                                    '{3}',
                                                                                    '{4}',
                                                                                    '{5}',
                                                                                    '{6}',
                                                                                    '{7}',
                                                                                    '{8}',
                                                                                    '{9}',
                                                                                    {10},
                                                                                    {11},
                                                                                    {12},
                                                                                    {13},
                                                                                    '{14}',
                                                                                    {15};",
                                                         IdEmpresa,
                                                         IdPago,
                                                         gvRegistros.GetRowCellValue(i, "Id"),
                                                         gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                         objeDocumentos.IdDocumento,
                                                         gvRegistros.GetRowCellValue(i, "IdProveedor"),
                                                         Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                         "Retención Aplicada Pago Múltiple x Transf",
                                                         teNumRetencion.EditValue,
                                                         Moneda,
                                                         Val(tTC.EditValue),
                                                         Val(tTCP.EditValue),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                         Usuario,
                                                         gvRegistros.GetRowCellValue(i, "IdCentroCosto")))
                        If Moneda = "CORDOBAS" Then
                            FacturasPagadasProveedores = String.Format("{0} - {1} - ({2}) ({3})",
                                                                           FacturasPagadasProveedores,
                                                                           gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                                           IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue),
                                                                           Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$"), 2, MidpointRounding.AwayFromZero))

                            'FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar C$")) & ")"
                        Else
                            FacturasPagadasProveedores = String.Format("{0} - {1} - ({2}) ({3})",
                                                                           FacturasPagadasProveedores,
                                                                           gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                                           IIf(teNumRetencion.EditValue = "", gvRegistros.GetRowCellValue(i, "Numero Retencion"), teNumRetencion.EditValue),
                                                                           Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$"), 2, MidpointRounding.AwayFromZero))

                            'FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & Math.Round(gvRegistros.GetRowCellValue(i, "A Pagar USD$")) & ")"
                        End If

                        objnFG.EjecutarComando(String.Format("  Update bcDocumentos 
                                                                Set 
                                                                    Concepto = '{0}' 
                                                                Where id_empresa = {1} And 
                                                                IdDocumento = '{2}'",
                        FacturasPagadasProveedores, IdEmpresa, objeDocumentos.IdDocumento))
                    End If
                Next i
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

#End Region

#Region "gvRegistros_DoubleClick"

    Private Sub gvRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gvRegistros.DoubleClick
        Try
            Dim ds As New DataSet
            Dim ValorRetencion As Double = 0

            Dim ea As DXMouseEventArgs = TryCast(e, DXMouseEventArgs)
            Dim view As GridView = TryCast(sender, GridView)
            Dim info As GridHitInfo = view.CalcHitInfo(ea.Location)
            If info.InRow OrElse info.InRowCell Then
                Dim colCaption As String = If(info.Column Is Nothing, "N/A", info.Column.GetCaption())

                If glueRetencion.EditValue = -1 Then
                    MsgBox("Para Calcular la Retención debe primero seleccionar la retención que se Aplicará", vbOKOnly, "Advertencia")
                    Exit Sub
                End If

                Select Case colCaption
                    Case "A Pagar C$"
                        If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then

                            If ceCajaChicabanco.Checked = True Then
                                If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
                                    ds = objnFG.Consultas(String.Format("SELECT	fc.[Sub Total],
		                                                                        fc.[Sub Total] - (  SELECT 
                                                                                                    COALESCE(SUM(fcp.[Valor Cordobas]),0) 
                                                                                                    FROM faComprasPagos AS fcp
			                                                                                        WHERE  fcp.id_empresa = fc.id_empresa 
                                                                                                                AND fcp.[Tipo Pago] LIKE '%Retención%'
			                                                                                                    AND fcp.NoFactura = fc.NoFactura 
                                                                                                                AND fcp.IdEncargado = fc.IdEncargado ) 
                                                                    FROM   faCompras AS fc
                                                                    WHERE fc.id_empresa = {0} 
                                                                                AND fc.NoFactura = '{1}' 
                                                                                AND fc.IdEncargado = {2}", IdEmpresa,
                                                                gvRegistros.GetFocusedRowCellValue("NoFactura"),
                                                                glueEncargado.EditValue), "Retenciones")
                                    MessageBox.Show(String.Format("Valor de la Factura (C$) a Aplicar la Retención: {0}", ds.Tables(0).Rows(0).Item(1)))
                                    ValorRetencion = ds.Tables(0).Rows(0).Item(1) * (Val(glueRetencion.GetSelectedDataRow("Porcentaje") / 100))
                                    gvRegistros.SetFocusedRowCellValue("A Pagar C$", ValorRetencion)
                                End If
                            ElseIf ceCajaChicabanco.Checked = False Then
                                If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then

                                    ds = objnFG.Consultas(String.Format("SELECT	fc.[Sub Total],
		                                                                                            fc.[Sub Total] - (SELECT 
                                                                                                                             COALESCE(SUM(fcp.[Valor Cordobas]),0) 
                                                                                                                             FROM faComprasPagos AS fcp
			                                                                                                                 WHERE  fcp.id_empresa = fc.id_empresa 
                                                                                                                                         AND fcp.[Tipo Pago] LIKE '%Retención%'
			                                                                                                                             AND fcp.NoFactura = fc.NoFactura 
                                                                                                                                         AND fcp.IdProveedor = fc.IdProveedor ) 
                                                                                        FROM   faCompras AS fc
                                                                                        WHERE fc.id_empresa = {0} 
                                                                                                   AND fc.NoFactura = '{1}' 
                                                                                                   AND fc.IdProveedor = {2}", IdEmpresa,
                                                                                           gvRegistros.GetFocusedRowCellValue("NoFactura"),
                                                                                           gvRegistros.GetFocusedRowCellValue("IdProveedor")), "Retenciiones")
                                    MessageBox.Show(String.Format("Valor de la Factura (C$) a Aplicar la Retención: {0}", ds.Tables(0).Rows(0).Item(1)))
                                    ValorRetencion = ds.Tables(0).Rows(0).Item(1) * (Val(glueRetencion.GetSelectedDataRow("Porcentaje") / 100))
                                    gvRegistros.SetFocusedRowCellValue("A Pagar C$", ValorRetencion)
                                End If
                            End If
                        End If
                    Case "A Pagar USD$"
                        If ceCajaChicabanco.Checked = True Then
                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "USD$" Then
                                ds = objnFG.Consultas(String.Format("SELECT	fc.[Sub Total Dolares],
		                                                                        fc.[Sub Total Dolares] - (  SELECT 
                                                                                                                        COALESCE(SUM(fcp.[Valor Dolares]),0) 
                                                                                                            FROM   faComprasPagos AS fcp
			                                                                                                WHERE fcp.id_empresa = fc.id_empresa 
                                                                                                                        AND fcp.[Tipo Pago] LIKE '%Retención%'
			                                                                                                            AND fcp.NoFactura = fc.NoFactura 
                                                                                                                        AND fcp.IdEncargado = fc.IdEncargado) 
                                                                    FROM   faCompras AS fc
                                                                    WHERE fc.id_empresa = {0} 
                                                                                AND fc.NoFactura = '{1}' 
                                                                                AND fc.IdEncargado = {2}",
                                                                    IdEmpresa,
                                                                    gvRegistros.GetFocusedRowCellValue("NoFactura"),
                                                                    glueEncargado.EditValue), "Retenciones")
                                MessageBox.Show(String.Format("Valor de la Factura (USD$) a Aplicar la Retención: {0}", ds.Tables(0).Rows(0).Item(1)))
                                ValorRetencion = ds.Tables(0).Rows(0).Item(1) * (Val(glueRetencion.GetSelectedDataRow("Porcentaje") / 100))
                                gvRegistros.SetFocusedRowCellValue("A Pagar USD$", ValorRetencion)
                            End If
                        ElseIf ceCajaChicabanco.Checked = False Then
                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "USD$" Then
                                ds = objnFG.Consultas(String.Format("SELECT	fc.[Sub Total Dolares],
		                                                                                                fc.[Sub Total Dolares] - (SELECT 
                                                                                                                                                      COALESCE(SUM(fcp.[Valor Dolares]),0) 
                                                                                                                                            FROM   faComprasPagos AS fcp
			                                                                                                                                WHERE fcp.id_empresa = fc.id_empresa 
                                                                                                                                                        AND fcp.[Tipo Pago] LIKE '%Retención%'
			                                                                                                                                            AND fcp.NoFactura = fc.NoFactura 
                                                                                                                                                        AND fcp.IdProveedor = fc.IdProveedor) 
                                                                                            FROM   faCompras AS fc
                                                                                            WHERE fc.id_empresa = {0} 
                                                                                                        AND fc.NoFactura = '{1}' 
                                                                                                        AND fc.IdProveedor = {2}",
                                                                                         IdEmpresa,
                                                                                         gvRegistros.GetFocusedRowCellValue("NoFactura"),
                                                                                         gvRegistros.GetFocusedRowCellValue("IdProveedor")), "Retenciiones")
                                MessageBox.Show(String.Format("Valor de la Factura (USD$) a Aplicar la Retención: {0}", ds.Tables(0).Rows(0).Item(1)))
                                ValorRetencion = ds.Tables(0).Rows(0).Item(1) * (Val(glueRetencion.GetSelectedDataRow("Porcentaje") / 100))
                                gvRegistros.SetFocusedRowCellValue("A Pagar USD$", ValorRetencion)
                            End If
                        End If
                    Case Else
                        Exit Sub
                End Select
            End If

            ds = Nothing
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region "sbCargarFacturasRet"
    Private Sub sbCargarFacturasRet_Click(sender As Object, e As EventArgs) Handles sbCargarFacturasRet.Click
        Try
            CP = False
            If MsgBox("¿Desea grabar Retenciones para este pago?", vbYesNo, "Por elija su respuesta") = vbYes Then
                glueRetencion.Enabled = True
                sbGuardarRet.Enabled = True
                sbAceptar.Enabled = False
                lbTransaccion.Text = "REGISTRANDO PAGO DE RETENCIONES"
                teNumRetencion.Enabled = True
                If ceCajaChicabanco.Checked = True Then
                    CargarFacturasComprasRetencionesxEncargado(glueEncargado.EditValue)
                ElseIf ceCajaChicabanco.Checked = False Then
                    CargarFacturasComprasRetenciones()
                End If

                sbMarcarTodo.Enabled = False
                sbDesmarcarTodo.Enabled = False
            Else
                glueRetencion.Enabled = False
                sbGuardarRet.Enabled = False
                sbAceptar.Enabled = True
                lbTransaccion.Text = "REGISTRANDO PAGO DE FACTURAS"
                teNumRetencion.Enabled = False
                sbMarcarTodo.Enabled = True
                sbDesmarcarTodo.Enabled = True
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " sbCargarFacturas"
    Private Sub sbCargarFacturas_Click(sender As Object, e As EventArgs) Handles sbCargarFacturas.Click
        glueRetencion.Enabled = False
        sbGuardarRet.Enabled = False
        sbAceptar.Enabled = True
        lbTransaccion.Text = "REGISTRANDO PAGO DE FACTURAS"
        teNumRetencion.Enabled = False
        If ceCajaChicabanco.Checked = True Then
            CargarFacturasComprasEncargado(glueEncargado.EditValue)
        ElseIf ceCajaChicabanco.Checked = False Then
            CargarFacturasCompras()
        End If
        sbMarcarTodo.Enabled = True
        sbDesmarcarTodo.Enabled = True
        CP = False
    End Sub

#End Region

#Region "MarcarTodo"
    Private Sub sbMarcarTodo_Click(sender As Object, e As EventArgs) Handles sbMarcarTodo.Click
        Try

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Saldo Cordobas") > 0 And gvRegistros.GetRowCellValue(i, "Saldo Dolares") > 0 Then
                    CP = True
                    If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                        gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "Saldo Cordobas"))
                        gvRegistros.SetRowCellValue(i, "A Pagar USD$", Math.Round((gvRegistros.GetRowCellValue(i, "Saldo Cordobas") / Val(tTCP.EditValue)), 2))
                    Else
                        gvRegistros.SetRowCellValue(i, "A Pagar USD$", gvRegistros.GetRowCellValue(i, "Saldo Dolares"))
                        gvRegistros.SetRowCellValue(i, "A Pagar C$", Math.Round((gvRegistros.GetRowCellValue(i, "Saldo Dolares") * Val(tTCP.EditValue)), 2))
                    End If
                End If

            Next i

        Catch ex As Exception
            MsgBox(ex.Message)
            CP = False
        End Try
    End Sub
#End Region

#Region "DesmarcarTodo"

    Private Sub sbDesmarcarTodo_Click(sender As Object, e As EventArgs) Handles sbDesmarcarTodo.Click
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Saldo Cordobas") > 0 And gvRegistros.GetRowCellValue(i, "Saldo Dolares") > 0 Then
                    CP = False
                    gvRegistros.SetRowCellValue(i, "A Pagar C$", 0)
                    gvRegistros.SetRowCellValue(i, "A Pagar USD$", 0)
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "ComboEncargado - Beneficiario"
    Private Sub Encargado()
        Try
            'tBeneficiario.Text = glueEncargado.GetSelectedDataRow("Encargado")
            IdEncargado = glueEncargado.EditValue
            EncargadoCajaChica = glueEncargado.GetSelectedDataRow("Encargado")
            tBeneficiario.Enabled = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueEncargado_EditValueChanged(sender As Object, e As EventArgs) Handles glueEncargado.EditValueChanged
        Encargado()
    End Sub
#End Region

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRetencion_Popup(sender As Object, e As EventArgs) Handles glueRetencion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub sbActualizarEncargado_Click(sender As Object, e As EventArgs)
        CargarAuxiliares()
    End Sub

    Private Sub ceCajaChicabanco_CheckedChanged(sender As Object, e As EventArgs) Handles ceCajaChicabanco.CheckedChanged
        If ceCajaChicabanco.Checked = False Then
            objeDocumentos.IdEncargado = 0
            glueEncargado.Enabled = False
            glueEncargado.EditValue = 0
            GroupControl2.Text = "Detalle de Facturas de Compras x Pagar x Proveedor"
            MovCajaChica = False
        ElseIf ceCajaChicabanco.Checked = True Then
            GroupControl2.Text = "Detalle de Facturas de Compras x Pagar x Encargado"
            MovCajaChica = True
        End If
    End Sub
End Class