Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns

Public Class xfcaSalidaCaja
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos

    Dim objncaSCB As New ncaSalidaCajaBanco

    Dim objeROCP As New ecaROCPagos
    Dim objnROCP As New ncaROCPagos

    Dim objnFG As New nFuncionesGenerales
    Dim columnaModifica As String
    Dim dsp As New DataSet
    Dim CP As Boolean = False

    Dim TotalCPagoOrigen As Double = 0
    Dim TotalDPagoOrigen As Double = 0

    Public sIdDoc As String

    Private Sub CargarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim Fi As String
        Dim dsm As New DataSet
        Dim Ff As String

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Set DateFormat DMY; 
                                                        Select  Q1.IdSalidaCaja,
                                                                Q1.IdCaja,
                                                                Q1.Fecha,
                                                                --Q2.[Razon Social],
                                                                Q1.IdDocumentoBanco,
                                                                Q1.IdAsiento,
                                                                Q1.IdBanco,
                                                                Q1.IdCuenta,
                                                                Q1.NoCuenta,
                                                                Q1.IdFormaPago,
                                                                Q4.Descripcion As [Forma Pago],
                                                                Q1.Referencia,
                                                                Q1.Beneficiario,
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Case When Q1.Moneda = 'C$' Then Q1.[Monto C$] Else 0 END As [Monto C$],
                                                                Case When Q1.Moneda = 'USD$' Then Q1.[Monto USD$] Else 0 END As [Monto USD$],
                                                                Case When Q1.Moneda = 'C$' Then Q1.[Monto Pagado C$] Else 0 END As [Monto Pagado C$],
                                                                Case When Q1.Moneda = 'USD$' Then Q1.[Monto Pagado USD$] Else 0 END As [Monto Pagado USD$],
                                                                Q1.IdArqueo,
                                                                Q1.Arqueado,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm 
                                                        From caSalidasBancos As Q1 
                                                        /*Inner Join faClientes As Q2 On 
                                                            Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente */
                                                        Inner Join caCajas As Q3 On 
                                                            Q1.id_empresa = Q3.id_empresa And 
                                                            Q1.IdCaja = Q3.[Id Caja] 
                                                        Left Outer Join caFormasPago As Q4 On 
                                                            Q1.id_empresa = Q4.id_empresa And 
                                                            Q1.IdFormaPago = Q4.IdFormaPago 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' /*And (Q1.IdTipoPago IS NULL Or Q1.IdTipoPago = 0)*/ 
                                                        And Q1.id_empresa = {2} Order By Q1.Fecha;", Fi, Ff, IdEmpresa), "ROC")
            If dsm.Tables("ROC").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("ROC")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Monto C$").Summary.Add(Data.SummaryItemType.Sum, "Monto C$", "{0:n2}")
                gvRegistros.Columns.Item("Monto USD$").Summary.Add(Data.SummaryItemType.Sum, "Monto USD$", "{0:n2}")
                gvRegistros.Columns.Item("Monto Pagado C$").Summary.Add(Data.SummaryItemType.Sum, "Monto Pagado C$", "{0:n2}")
                gvRegistros.Columns.Item("Monto Pagado USD$").Summary.Add(Data.SummaryItemType.Sum, "Monto Pagado USD$", "{0:n2}")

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
            ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
                                                        Q1.IdCuenta,
                                                        Q2.[Nombre Banco],
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.NoCuenta,
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion As NombreCuenta,
                                                        Q1.ME as MonedaExtranjera,
                                                        Q1.SaldoInicial,
                                                        Q1.NoCheque 
                                                From bcBancosDetalles As Q1 
                                                Inner Join bcBancos As Q2 On Q1.IdBanco = Q2.IdBanco And Q2.id_empresa = {0} 
                                                Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = {0}
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Bancos")
            gluevBanco.Columns.Clear()
            glueBanco.Properties.DataSource = ds.Tables(0)
            glueBanco.Properties.ValueMember = "CuentaContable"
            glueBanco.Properties.DisplayMember = "Nombre Banco"
            gluevBanco.OptionsView.ColumnAutoWidth = False
            gluevBanco.BestFitColumns()
            glueBanco.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdFormaPago,
                                                        Q1.Descripcion,
                                                        Q1.[CC Impuesto],
                                                        Q2.Descripcion As [Cuenta Impuesto],
                                                        Q1.[Impuesto %],
                                                        Q1.[CC Comision],
                                                        Q3.Descripcion As [Cuenta Comision],
                                                        Q1.[Comision %], 
                                                        Q1.[CC Ajuste],
                                                        Q4.Descripcion As [Cuenta Ajuste],
                                                        Q1.Moneda,
                                                        Q1.[Pago Parcial],
                                                        Coalesce(Q1.Cambio,0) As Cambio,
                                                        Coalesce(Q1.Efectivo,0) As Efectivo
                                                From caFormasPago As Q1 
                                                Left Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[CC Impuesto] = Q2.Cuenta
                                                Left Join cCatalogoContable As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[CC Comision] = Q3.Cuenta
                                                Left Join cCatalogoContable As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.[CC Ajuste] = Q4.Cuenta
                                                Where Q1.id_empresa = {0} And (Q1.Cambio = 0 Or Q1.Cambio Is NULL) /*And Q1.Efectivo = 1 Q1.IdFormaPago = 1*/;", IdEmpresa), "Ret")
            gluevFormaPago.Columns.Clear()
            glueFormaPago.Properties.DataSource = ds.Tables(0)
            glueFormaPago.Properties.ValueMember = "IdFormaPago"
            glueFormaPago.Properties.DisplayMember = "Descripcion"
            gluevFormaPago.OptionsView.ColumnAutoWidth = False
            gluevFormaPago.BestFitColumns()
            glueFormaPago.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja],
                                                        Q1.[Fecha Apertura],
                                                        Q1.[Usuario],
                                                        Q1.[Tipo Caja],
                                                        Q1.Moneda,
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion
                                                From caCajas As Q1 
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0 And
                                                Q1.[Id Caja] IN    (
                                                                    Select Q2.IdCaja
                                                                    From caCajasxUsuario As Q2
                                                                    Where Q2.id_empresa = Q1.id_empresa And
                                                                    Q2.IdUsuario = '{1}'
                                                                )", IdEmpresa, Usuario), "Cajas")
            gluevCaja.Columns.Clear()
            glueCaja.Properties.DataSource = ds.Tables(0)
            glueCaja.Properties.ValueMember = "Id Caja"
            glueCaja.Properties.DisplayMember = "Usuario"
            gluevCaja.OptionsView.ColumnAutoWidth = False
            gluevCaja.BestFitColumns()
            glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaSalidaCaja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarAuxiliares()
        deFecha.EditValue = Now
        glueFormaPago.EditValue = 1
        CargarAP()
        ActualizarAP()

        With Me.glueBanco.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueFormaPago.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub Limpiar()
        glueBanco.EditValue = String.Empty
        tCuentaB.Text = String.Empty
        tCuentaC.Text = String.Empty
        tMoneda.Text = String.Empty
        teReferencia.EditValue = String.Empty
        tBeneficiario.Text = String.Empty
        tTC.EditValue = 0.0000
        tTCP.EditValue = 0.0000
        glueFormaPago.EditValue = -1
        TotalCPagoOrigen = 0.0000
        TotalDPagoOrigen = 0.0000
        glueCaja.EditValue = -1
        teMontoPagarC.EditValue = 0.00
        teMontoPagarD.EditValue = 0.00
        gcFP.DataSource = Nothing
        gcvFP.Columns.Clear()
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        CerrarFormulario = False
        CP = False
        Me.Close()
    End Sub

    Private Function Validar() As Boolean
        Validar = True

        If Me.glueBanco.EditValue = vbNullString Then
            MsgBox("Debe Especificar Cuenta Banacaria", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBanco.Select()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tTC.Select()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Select()
        ElseIf teReferencia.Text = vbNullString Or Len(teReferencia.Text) < 5 Then
            Validar = False
            MsgBox("Por favor debe ingresar el número de documento de referencia de la Transacción que se esta grabando", vbOKOnly, "Advertencia")
            tBeneficiario.Select()
            'ElseIf glueFormaPago.EditValue = -1 Then
            '    Validar = False
            '    MsgBox("Debe seleccionar una forma de pago para realizar la salida de caja", vbOKOnly, "Advertencia")
            '    glueFormaPago.Select()
        End If
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs)
        If Validar() Then
            GrabarCheque()
            CP = False
            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
            Me.Close()
        End If
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = Val(tTC.EditValue)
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
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim dt As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ModuloAccesado = 8
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    ActualizarAP()
                    CargarAuxiliares()
                Case "FC"
                    CrearSalida()
                Case "Borrar"
                    If gvRegistros.GetFocusedRowCellValue("IdDocumentoBanco") <> "" Or gvRegistros.GetFocusedRowCellValue("IdDocumentoBanco") <> String.Empty Then
                        dt = objnFG.Consultas(String.Format("Select Coalesce(Conciliado,'0'),
                                                                    Coalesce([Conciliado Destino],0)
                                                            From bcDocumentos  
                                                            Where id_empresa = {0} And IdDocumento = '{1}';",
                                                            IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDocumentoBanco")), "Valida")
                        If dt.Tables(0).Rows(0).Item(0) Or dt.Tables(0).Rows(0).Item(0) Then
                            MsgBox("No se puede borrar esta salida de caja porque el documento de banco se encuentra conciliado, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        deFecha.Select()
                        Exit Sub
                    End If

                    If MsgBox("¿Esta seguro que desea Borrar la Salida de Caja?, este proceso eliminará el registro contable, luego el registro de bancos y por último la salida de caja", vbYesNo, "Borrando Salida Caja") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                                                DECLARE @Error          NVARCHAR(4000);

                                                BEGIN TRAN
                                                BEGIN TRY
                                                    --Borrando el Asiento Contable
                                                    DELETE FROM cAsientoSoportes WHERE id_empresa = {0} AND IdAsiento = '{3}';
                                                    DELETE FROM cAsientoDetalle WHERE id_empresa = {0} AND IdAsiento = '{3}';
                                                    DELETE FROM cAsientoMaestro WHERE id_empresa = {0} AND IdAsiento = '{3}';

                                                    --Borrando el documento de Banco
                                                    DELETE FROM bcDocumentosDetalle WHERE id_empresa = {0} AND IdDocumento = '{4}';
                                                    DELETE FROM bcDocumentos WHERE id_empresa = {0} AND IdDocumento = '{4}';

                                                    --Borrando la Salida de Caja y actualizando los ROCS    
                                                    DELETE FROM caSalidasBancos Where id_empresa = {0} AND IdSalidaCaja = {1} AND IdCaja = {2};
                                                    UPDATE caROCDetalleFormaPago
                                                    SET
                                                        [IdSalidaCaja] = 0,
                                                        Depositado = 0
                                                    WHERE id_empresa = {0} AND IdSalidaCaja = {1} AND [Id Caja] = {2};
                                                    COMMIT TRAN
                                                END TRY
                                                BEGIN CATCH
                                                    SET @Error = ERROR_MESSAGE()
                                                    RAISERROR(16,1,@Error)
                                                    ROLLBACK TRAN
                                                END CATCH",
                                            IdEmpresa,
                                            gvRegistros.GetFocusedRowCellValue("IdSalidaCaja"),
                                            gvRegistros.GetFocusedRowCellValue("IdCaja"),
                                            gvRegistros.GetFocusedRowCellValue("IdAsiento"),
                                            gvRegistros.GetFocusedRowCellValue("IdDocumentoBanco")))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                        ActualizarAP()
                        FacturaROC = False
                    Else
                        Exit Sub
                    End If
                Case "Regresar"
                    Close()
                Case "Ver Detalle"
                    Dim frmDetalle As New xfcaVerdetalleSalidaCaja

                    frmDetalle.teSalidaCaja.EditValue = gvRegistros.GetFocusedRowCellValue("IdSalidaCaja")
                    frmDetalle.IdSalidaCaja = gvRegistros.GetFocusedRowCellValue("IdSalidaCaja")
                    frmDetalle.teIdCaja.EditValue = gvRegistros.GetFocusedRowCellValue("IdCaja")
                    frmDetalle.deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
                    frmDetalle.teIdAsiento.EditValue = gvRegistros.GetFocusedRowCellValue("IdAsiento")
                    frmDetalle.teIdDocBanco.EditValue = gvRegistros.GetFocusedRowCellValue("IdDocumentoBanco")
                    frmDetalle.teNoCuento.EditValue = gvRegistros.GetFocusedRowCellValue("NoCuenta")
                    frmDetalle.CargarDetalle()
                    frmDetalle.ShowDialog()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CrearSalida()
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.EditValue = Now
        deFecha.Focus()

        deFecha.Enabled = True
        deFecha.Properties.ReadOnly = False
        glueBanco.Select()
    End Sub

    Private Sub GrabarCheque()
        Dim IdPago As Integer = 0
        Dim dsm As New DataSet
        Dim ds As New DataSet
        Dim DescripcionContable As String
        Dim IdSalidaCaja As Integer = 0
        Dim sConcepto As String
        Dim sDetalle As String = ""

        If Val(tTC.EditValue) = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf Val(teMontoPagarC.EditValue) <= 0 Or Val(teMontoPagarD.EditValue) <= 0 Then
            MsgBox("No se puede realizar la grabación del Ingreso porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf Val(teMontoPagarC.EditValue) = 0 And Val(teMontoPagarD.EditValue) = 0 Then
            MsgBox("No puede generar el Ingreso ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            Try
                sConcepto = "Salida de Caja - Referencia: " & teReferencia.EditValue & " - Ingreso a Bancos: "

                For i = 0 To gcvFP.DataRowCount - 1
                    If gcvFP.GetRowCellValue(i, "Pagado") Then
                        sDetalle = sDetalle & "ROC " & gcvFP.GetRowCellValue(i, "ROC") & " (" & IIf(Moneda = "CORDOBAS", Math.Round(gcvFP.GetRowCellValue(i, "Valor Cordobas"), 2), Math.Round(gcvFP.GetRowCellValue(i, "Valor Dolares"), 2)) & ") "
                    End If
                Next

                sConcepto = sConcepto & sDetalle

                objeDocumentos.IdEmpresa = IdEmpresa
                objeDocumentos.IdDocumento = ""
                objeDocumentos.IdBanco = IDBanco
                objeDocumentos.IdCuenta = IdCuenta
                objeDocumentos.IdTipoMovimiento = 3
                objeDocumentos.Banco = Banco
                objeDocumentos.NoCuenta = CuentaB
                objeDocumentos.NoDocumento = String.Format("Empresa - {0} - Referencia: '{1}'", IdEmpresa, teReferencia.Text)
                objeDocumentos.Transaccion = True
                objeDocumentos.Beneficiario = tBeneficiario.Text
                objeDocumentos.IdProveedor = 0
                objeDocumentos.IdEncargado = 0
                objeDocumentos.Encargado = ""
                objeDocumentos.CajaChica = False
                objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeDocumentos.Concepto = sConcepto
                If Moneda = "CORDOBAS" Then
                    objeDocumentos.MontoC = Val(teMontoPagarC.EditValue)
                    objeDocumentos.MontoU = Math.Round((Val(teMontoPagarC.EditValue) / Val(tTCP.EditValue)), 2)
                    objeDocumentos.MontoLetras = BuscarLetras(Val(teMontoPagarC.EditValue))
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentos.MontoU = Val(teMontoPagarD.EditValue)
                    objeDocumentos.MontoC = Math.Round((Val(teMontoPagarD.EditValue) * Val(tTCP.EditValue)), 2)
                    objeDocumentos.MontoLetras = BuscarLetras(Val(teMontoPagarD.EditValue))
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

                If Moneda = "CORDOBAS" Then
                    If glueCaja.GetSelectedDataRow("Moneda") = "USD$" Then
                        objeDocumentosD.Linea = 1
                        objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                                  objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

                        objeDocumentosD.RUC = ""
                        objeDocumentosD.RazonSocial = ""
                        objeDocumentosD.Factura = ""
                        objeDocumentosD.SubTotal = 0
                        objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDocumentosD.IdRetencion = 0
                        objeDocumentosD.NumeroRetencion = String.Empty

                        objeDocumentosD.CuentaC = CuentaC
                        objeDocumentosD.NombreCuenta = NombreCuenta
                        objeDocumentosD.DebeC = Math.Round((Val(teMontoPagarD.EditValue) * Val(tTCP.EditValue)), 2)
                        objeDocumentosD.DebeU = Val(teMontoPagarD.EditValue)
                        objeDocumentosD.HaberC = 0
                        objeDocumentosD.HaberU = 0
                    Else
                        objeDocumentosD.Linea = 1
                        objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                                  objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

                        objeDocumentosD.RUC = ""
                        objeDocumentosD.RazonSocial = ""
                        objeDocumentosD.Factura = ""
                        objeDocumentosD.SubTotal = 0
                        objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDocumentosD.IdRetencion = 0
                        objeDocumentosD.NumeroRetencion = String.Empty

                        objeDocumentosD.CuentaC = CuentaC
                        objeDocumentosD.NombreCuenta = NombreCuenta
                        objeDocumentosD.DebeC = Val(teMontoPagarC.EditValue)
                        objeDocumentosD.DebeU = Math.Round((Val(teMontoPagarC.EditValue) / Val(tTCP.EditValue)), 2)
                        objeDocumentosD.HaberC = 0
                        objeDocumentosD.HaberU = 0
                    End If
                Else
                    If glueCaja.GetSelectedDataRow("Moneda") = "USD$" Then
                        objeDocumentosD.Linea = 1
                        objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                                  objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

                        objeDocumentosD.RUC = ""
                        objeDocumentosD.RazonSocial = ""
                        objeDocumentosD.Factura = ""
                        objeDocumentosD.SubTotal = 0
                        objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDocumentosD.IdRetencion = 0
                        objeDocumentosD.NumeroRetencion = String.Empty

                        objeDocumentosD.CuentaC = CuentaC
                        objeDocumentosD.NombreCuenta = NombreCuenta
                        objeDocumentosD.DebeC = Math.Round((Val(teMontoPagarD.EditValue) * Val(tTCP.EditValue)), 2)
                        objeDocumentosD.DebeU = Val(teMontoPagarD.EditValue)
                        objeDocumentosD.HaberC = 0
                        objeDocumentosD.HaberU = 0
                    Else
                        objeDocumentosD.Linea = 1
                        objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                                  objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

                        objeDocumentosD.RUC = ""
                        objeDocumentosD.RazonSocial = ""
                        objeDocumentosD.Factura = ""
                        objeDocumentosD.SubTotal = 0
                        objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeDocumentosD.IdRetencion = 0
                        objeDocumentosD.NumeroRetencion = String.Empty

                        objeDocumentosD.CuentaC = CuentaC
                        objeDocumentosD.NombreCuenta = NombreCuenta
                        objeDocumentosD.DebeC = Val(teMontoPagarC.EditValue)
                        objeDocumentosD.DebeU = Math.Round((Val(teMontoPagarC.EditValue) / Val(tTCP.EditValue)), 2)
                        objeDocumentosD.HaberC = 0
                        objeDocumentosD.HaberU = 0
                    End If
                End If

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                IngresoSalidaCaja = objeDocumentos.IdDocumento

                For i = 0 To gcvFP.DataRowCount - 1
                    If gcvFP.GetRowCellValue(i, "Pagado") Then
                        If Moneda = "CORDOBAS" Then
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                                      objeDocumentos.IdDocumento, tBeneficiario.Text, gcvFP.GetRowCellValue(i, "ROC"))

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = ""
                            objeDocumentosD.SubTotal = 0
                            objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = 0
                            objeDocumentosD.NumeroRetencion = String.Empty

                            objeDocumentosD.CuentaC = glueCaja.GetSelectedDataRow("Cuenta Contable")
                            objeDocumentosD.NombreCuenta = glueCaja.GetSelectedDataRow("Descripcion")
                            objeDocumentosD.DebeC = 0
                            objeDocumentosD.DebeU = 0
                            objeDocumentosD.HaberC = gcvFP.GetRowCellValue(i, "Cordobas")
                            objeDocumentosD.HaberU = gcvFP.GetRowCellValue(i, "Dolares")
                        Else
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                                      objeDocumentos.IdDocumento, tBeneficiario.Text, gcvFP.GetRowCellValue(i, "ROC"))

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = ""
                            objeDocumentosD.SubTotal = 0
                            objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = 0
                            objeDocumentosD.NumeroRetencion = String.Empty

                            objeDocumentosD.CuentaC = glueCaja.GetSelectedDataRow("Cuenta Contable")
                            objeDocumentosD.NombreCuenta = glueCaja.GetSelectedDataRow("Descripcion")
                            objeDocumentosD.DebeC = 0
                            objeDocumentosD.DebeU = 0
                            objeDocumentosD.HaberC = gcvFP.GetRowCellValue(i, "Cordobas")
                            objeDocumentosD.HaberU = gcvFP.GetRowCellValue(i, "Dolares")
                        End If

                        objeDocumentosD.Um = Usuario
                        ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                        'Contabilizando Comisión por Tarjeta
                        If gcvFP.GetRowCellValue(i, "Comision %") > 0 Then
                            ds = objnFG.Consultas(String.Format("Select     Coalesce(Descripcion,'')
                                                                 From cCatalogoContable
                                                                 Where id_empresa = {0} And Cuenta = '{1}';", IdEmpresa,
                                                                                                              gcvFP.GetRowCellValue(i, "CC Comision")), "CC")
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = ""
                            objeDocumentosD.SubTotal = 0
                            objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = 0
                            objeDocumentosD.NumeroRetencion = String.Empty

                            objeDocumentosD.CuentaC = gcvFP.GetRowCellValue(i, "CC Comision")
                            objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(0)
                            objeDocumentosD.DebeC = (gcvFP.GetRowCellValue(i, "Cordobas") * gcvFP.GetRowCellValue(i, "Comision %"))
                            objeDocumentosD.DebeU = (gcvFP.GetRowCellValue(i, "Dolares") * gcvFP.GetRowCellValue(i, "Comision %"))
                            objeDocumentosD.HaberC = 0
                            objeDocumentosD.HaberU = 0

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                        End If

                        'Contabilizando Impuesto por Tarjeta
                        If gcvFP.GetRowCellValue(i, "Impuesto %") > 0 Then
                            ds = objnFG.Consultas(String.Format("Select     Coalesce(Descripcion,'')
                                                                 From cCatalogoContable
                                                                 Where id_empresa = {0} And Cuenta = '{1}';", IdEmpresa,
                                                                                                              gcvFP.GetRowCellValue(i, "CC Impuesto")), "CC")
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = ""
                            objeDocumentosD.SubTotal = 0
                            objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = 0
                            objeDocumentosD.NumeroRetencion = String.Empty

                            objeDocumentosD.CuentaC = gcvFP.GetRowCellValue(i, "CC Impuesto")
                            objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(0)
                            objeDocumentosD.DebeC = ((gcvFP.GetRowCellValue(i, "Cordobas") - (gcvFP.GetRowCellValue(i, "Cordobas") * gcvFP.GetRowCellValue(i, "Comision %"))) * gcvFP.GetRowCellValue(i, "Impuesto %"))
                            objeDocumentosD.DebeU = ((gcvFP.GetRowCellValue(i, "Dolares") - (gcvFP.GetRowCellValue(i, "Dolares") * gcvFP.GetRowCellValue(i, "Comision %"))) * gcvFP.GetRowCellValue(i, "Impuesto %"))
                            objeDocumentosD.HaberC = 0
                            objeDocumentosD.HaberU = 0

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                        End If

                        'Contabilizando Ajuste por Tarjeta
                        If gcvFP.GetRowCellValue(i, "Valor Ajuste Cordobas") > 0 And gcvFP.GetRowCellValue(i, "Valor Ajuste Dolares") > 0 Then
                            ds = objnFG.Consultas(String.Format("Select     Coalesce(Descripcion,'')
                                                                 From cCatalogoContable
                                                                 Where id_empresa = {0} And Cuenta = '{1}';", IdEmpresa,
                                                                                                              gcvFP.GetRowCellValue(i, "CC Ajuste")), "CC")
                            objeDocumentosD.Linea = 0
                            objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                            objeDocumentosD.RUC = ""
                            objeDocumentosD.RazonSocial = ""
                            objeDocumentosD.Factura = ""
                            objeDocumentosD.SubTotal = 0
                            objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                            objeDocumentosD.IdRetencion = 0
                            objeDocumentosD.NumeroRetencion = String.Empty

                            objeDocumentosD.CuentaC = gcvFP.GetRowCellValue(i, "CC Ajuste")
                            objeDocumentosD.NombreCuenta = ds.Tables(0).Rows(0).Item(0)
                            objeDocumentosD.DebeC = gcvFP.GetRowCellValue(i, "Valor Ajuste Cordobas")
                            objeDocumentosD.DebeU = gcvFP.GetRowCellValue(i, "Valor Ajuste Dolares")
                            objeDocumentosD.HaberC = 0
                            objeDocumentosD.HaberU = 0

                            objeDocumentosD.Um = Usuario
                            ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                        End If
                    End If
                Next i

                ds = objnFG.Consultas(String.Format("   Select  Coalesce(Sum([DebeC$]),0), Coalesce(Sum([HaberC$]),0),
                                                                Coalesce(Sum([DebeU$]),0), Coalesce(Sum([HaberU$]),0)
                                                        From bcDocumentosDetalle Where id_empresa = {0} And
                                                        IdDocumento = '{1}'", IdEmpresa, objeDocumentos.IdDocumento), "ValidaDC")

                If (ds.Tables(0).Rows(0).Item(0)) > (ds.Tables(0).Rows(0).Item(1)) Then
                    dsm = objnFG.Consultas(String.Format("  Select  Q1.Cuenta,
                                                                    Q2.Descripcion 
                                                            From mseConfiguracion As Q1
                                                            Inner Join cCatalogoContable As Q2 On 
                                                                Q1.id_empresa = Q2.id_empresa And 
                                                                Q1.Cuenta = Q2.Cuenta
                                                            Where Q1.id_empresa = {0} And 
                                                            Id = 11", IdEmpresa), "Diferencial")
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = ds.Tables(0).Rows(0).Item(0) - ds.Tables(0).Rows(0).Item(1)
                    objeDocumentosD.HaberU = ds.Tables(0).Rows(0).Item(2) - ds.Tables(0).Rows(0).Item(3)

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                ElseIf (ds.Tables(0).Rows(0).Item(0)) < (ds.Tables(0).Rows(0).Item(1)) Then
                    dsm = objnFG.Consultas(String.Format("  Select  Q1.Cuenta,
                                                                    Q2.Descripcion 
                                                            From mseConfiguracion As Q1
                                                            Inner Join cCatalogoContable As Q2 On 
                                                                Q1.id_empresa = Q2.id_empresa And 
                                                                Q1.Cuenta = Q2.Cuenta
                                                            Where Q1.id_empresa = {0} And 
                                                            Id = 10", IdEmpresa), "Diferencial")
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0).ToString
                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                    objeDocumentosD.DebeC = ds.Tables(0).Rows(0).Item(1) - ds.Tables(0).Rows(0).Item(0)
                    objeDocumentosD.DebeU = ds.Tables(0).Rows(0).Item(3) - ds.Tables(0).Rows(0).Item(2)
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                End If

                MsgBox("Documento de Banco Grabado con Exito, el Id de Documento es: " & IngresoSalidaCaja, vbOKOnly, "Felicidades")

                'DescripcionContable = String.Format("Salida de Caja - Ingreso a Bancos, Documento: {0}, Beneficiario: {1} y Referencia {2}",
                'objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

                DescripcionContable = sConcepto

                objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'",
                                                     IdEmpresa, IngresoSalidaCaja, Format(deFecha.EditValue, "yyyy/MM/dd"), DescripcionContable, Usuario))
                dsm = Nothing
                dsm = objnFG.Consultas(String.Format("  Select Coalesce(AsientoContable,'') 
                                                        From bcDocumentos 
                                                        Where id_empresa = {0} And 
                                                        IdDocumento = '{1}';",
                                                     IdEmpresa,
                                                     IngresoSalidaCaja), "Asiento")

                MsgBox("El Documento se ha contabilizado exitosamente, Asiento: " & dsm.Tables(0).Rows(0).Item(0), vbOKOnly, "Felicidades")

                objncaSCB.spcaSalidasBancos(IdEmpresa,
                                            IdSalidaCaja,
                                            glueCaja.EditValue,
                                            Format(deFecha.EditValue, "yyyy/MM/dd"),
                                            objeDocumentos.IdDocumento,
                                            dsm.Tables(0).Rows(0).Item(0),
                                            IDBanco,
                                            IdCuenta,
                                            CuentaB,
                                            glueFormaPago.EditValue,
                                            teReferencia.Text,
                                            tBeneficiario.Text,
                                            glueCaja.GetSelectedDataRow("Moneda"),
                                            Val(teMontoPagarC.EditValue),
                                            Val(teMontoPagarD.EditValue),
                                            Val(tTC.EditValue),
                                            Val(tTCP.EditValue),
                                            Val(teMontoPagarC.EditValue),
                                            Val(teMontoPagarD.EditValue),
                                            0,
                                            0,
                                            0,
                                            Usuario)
                If IdSalidaCaja > 0 Then
                    MsgBox("La Salida de Caja a Bancos ha sido exitosa con el número: " & IdSalidaCaja, vbOKOnly, "Advertencia")
                End If

                For i = 0 To gcvFP.DataRowCount - 1
                    If gcvFP.GetRowCellValue(i, "Pagado") Then
                        objnFG.EjecutarComando(String.Format("  Update caROCDetalleFormaPago
                                                            Set 
                                                                Depositado = 1,
                                                                IdSalidaCaja = {0}
                                                            Where id_empresa = {1} And
                                                            Linea = {2} And
                                                            IdROC = {3} And
                                                            ROC = {4} And
                                                            IdCliente = {5} And
                                                            [Id Caja] = {6} And
                                                            IdFormaPago = {7};",
                                                     IdSalidaCaja,
                                                     IdEmpresa,
                                                     gcvFP.GetRowCellValue(i, "Linea"),
                                                     gcvFP.GetRowCellValue(i, "IdROC"),
                                                     gcvFP.GetRowCellValue(i, "ROC"),
                                                     gcvFP.GetRowCellValue(i, "IdCliente"),
                                                     glueCaja.EditValue,
                                                     gcvFP.GetRowCellValue(i, "IdFormaPago")))
                    End If
                Next
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Function BuscarLetras(Valor As String) As String
        Dim largo = Len(CStr(Format(CDbl(Valor), "#,###.00")))
        Dim decimales = Mid(CStr(Format(CDbl(Valor), "#,###.00")), largo - 2)
        Dim strValor As String = Mid(CStr(Format(CDbl(Valor), "#,###.00")), largo - 2)
        'Return String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(Math.Round(Val(Valor), 2, MidpointRounding.AwayFromZero) - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
        Return String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(strValor - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
    End Function

    Private Sub CargarDetallePagos()
        Dim dsm As New DataSet
        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            gcFP.DataSource = Nothing
            gcvFP.Columns.Clear()

            If glueFormaPago.EditValue Is Nothing Then
                glueFormaPago.EditValue = -1
            End If

            If glueFormaPago.EditValue = -1 Then
                objnFG.ConsultaEspecial(dsm, String.Format("SELECT	crfp.Linea,
                                                                    crfp.IdROC,
		                                                            crfp.ROC,
                                                                    crfp.Moneda,
		                                                            cr.Fecha,
                                                                    crfp.TCOficial,
		                                                            cr.Concepto,
		                                                            crfp.IdCliente,
		                                                            fc.[Razon Social],
		                                                            --crfp.[Id Caja],
		                                                            crfp.IdFormaPago,
                                                                    Coalesce(cfp.Tarjeta,0) As Tarjeta,
		                                                            crfp.[Valor Cordobas] As Cordobas,
		                                                            crfp.[Valor Dolares] As Dolares,
                                                                    cfp.[CC Impuesto],
                                                                    cfp.[Impuesto %],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            (
                                                                                crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * cfp.[Comision %])
                                                                            ) * cfp.[Impuesto %]
                                                                        )
                                                                    ) AS [Impuesto Cordobas],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            (
                                                                                crfp.[Valor Dolares] - (crfp.[Valor Dolares] * cfp.[Comision %])
                                                                            ) * cfp.[Impuesto %]
                                                                        )
                                                                    ) AS [Impuesto Dolares],
                                                                    cfp.[CC Comision],
                                                                    cfp.[Comision %],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Cordobas] * cfp.[Comision %]
                                                                        )
                                                                    ) AS [Comision Cordobas],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Dolares] * cfp.[Comision %]
                                                                        )
                                                                    ) AS [Comision Dolares],
                                                                    cfp.[CC Ajuste],
		                                                            crfp.Descripcion,
                                                                    CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Cordobas],
                                                                    CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Dolares],
                                                                    (
                                                                        crfp.[Valor Cordobas] -
                                                                        ((crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) - 
                                                                        (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))
                                                                    ) As [Valor Cordobas],
                                                                    (
                                                                        crfp.[Valor Dolares] -
                                                                        ((crfp.[Valor Dolares] - (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) - 
                                                                        (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))
                                                                    ) As [Valor Dolares],
		                                                            CONVERT(BIT,0) AS Pagado,
                                                                    cfp.Cambio
                                                            FROM caROCDetalleFormaPago AS crfp
                                                            INNER JOIN caROC AS cr ON 
	                                                            crfp.id_empresa = cr.id_empresa AND 
	                                                            crfp.IdROC = cr.IdROC
                                                            INNER JOIN faClientes AS fc ON 
	                                                            crfp.id_empresa = fc.id_empresa AND 
	                                                            crfp.IdCliente = fc.IdCliente
                                                            INNER JOIN caFormasPago As cfp ON
                                                                crfp.id_empresa = cfp.id_empresa AND
                                                                crfp.IdFormaPago = cfp.IdFormaPago
                                                            WHERE crfp.id_empresa = {0} AND
                                                            (crfp.Depositado = 0 OR crfp.Depositado IS NULL) AND 
                                                            (crfp.IdSalidaCaja = 0 OR crfp.IdSalidaCaja IS NULL) AND 
                                                            cr.Fecha <= '{1}' AND 
                                                            cr.Anulado = 0 AND 
                                                            crfp.[Id Caja] = {2};", IdEmpresa,
                                                                                      sFecha,
                                                                                      glueCaja.EditValue), "Compras")
            Else
                If glueFormaPago.GetSelectedDataRow("Efectivo") Then
                    objnFG.ConsultaEspecial(dsm, String.Format("SELECT	crfp.Linea,
                                                                    crfp.IdROC,
		                                                            crfp.ROC,
                                                                    crfp.Moneda,
		                                                            cr.Fecha,
                                                                    crfp.TCOficial,
		                                                            cr.Concepto,
		                                                            crfp.IdCliente,
		                                                            fc.[Razon Social],
		                                                            --crfp.[Id Caja],
		                                                            crfp.IdFormaPago,
                                                                    Coalesce(cfp.Tarjeta,0) As Tarjeta,
		                                                            crfp.[Valor Cordobas] As Cordobas,
		                                                            crfp.[Valor Dolares] As Dolares,
                                                                    cfp.[CC Impuesto],
                                                                    cfp.[Impuesto %],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * cfp.[Comision %])
                                                                        ) * cfp.[Impuesto %]
                                                                    ) AS [Impuesto Cordobas],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            (
                                                                                crfp.[Valor Dolares] - (crfp.[Valor Dolares] * cfp.[Comision %])
                                                                            ) * cfp.[Impuesto %]
                                                                        )
                                                                    ) AS [Impuesto Dolares],
                                                                    cfp.[CC Comision],
                                                                    cfp.[Comision %],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Cordobas] * cfp.[Comision %]
                                                                        )
                                                                    ) AS [Comision Cordobas],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Dolares] * cfp.[Comision %]
                                                                        )
                                                                    ) AS [Comision Dolares],
                                                                    cfp.[CC Ajuste],
		                                                            crfp.Descripcion,
                                                                    CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Cordobas],
                                                                    CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Dolares],
                                                                    (
                                                                        crfp.[Valor Cordobas] -
                                                                        ((crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) -
                                                                        (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))
                                                                    ) As [Valor Cordobas],
                                                                    (
                                                                        crfp.[Valor Dolares] -
                                                                        ((crfp.[Valor Dolares] - (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) -
                                                                        (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))
                                                                    ) As [Valor Dolares],
		                                                            CONVERT(BIT,0) AS Pagado,
                                                                    cfp.Cambio
                                                            FROM caROCDetalleFormaPago AS crfp
                                                            INNER JOIN caROC AS cr ON 
	                                                            crfp.id_empresa = cr.id_empresa AND 
	                                                            crfp.IdROC = cr.IdROC
                                                            INNER JOIN faClientes AS fc ON 
	                                                            crfp.id_empresa = fc.id_empresa AND 
	                                                            crfp.IdCliente = fc.IdCliente
                                                            INNER JOIN caFormasPago As cfp ON
                                                                crfp.id_empresa = cfp.id_empresa AND
                                                                crfp.IdFormaPago = cfp.IdFormaPago
                                                            WHERE crfp.id_empresa = {0} AND
                                                            (crfp.Depositado = 0 OR crfp.Depositado IS NULL) AND 
                                                            (crfp.IdSalidaCaja = 0 OR crfp.IdSalidaCaja IS NULL) AND 
                                                            cr.Fecha <= '{1}' AND 
                                                            cr.Anulado = 0 AND 
                                                            crfp.[Id Caja] = {2} And 
                                                            (cfp.Efectivo = 1 Or cfp.Cambio = 0) AND
                                                            crfp.IdFormaPago = {3}
                                                            UNION ALL
                                                            SELECT	crfp.Linea,
                                                                crfp.IdROC,
	                                                            crfp.ROC,
                                                                crfp.Moneda,
	                                                            cr.Fecha,
                                                                crfp.TCOficial,
	                                                            cr.Concepto,
	                                                            crfp.IdCliente,
	                                                            fc.[Razon Social],
	                                                            --crfp.[Id Caja],
	                                                            crfp.IdFormaPago,
                                                                Coalesce(cfp.Tarjeta,0) As Tarjeta,
	                                                            crfp.[Valor Cordobas] As Cordobas,
	                                                            crfp.[Valor Dolares] As Dolares,
                                                                cfp.[CC Impuesto],
                                                                cfp.[Impuesto %],
                                                                CONVERT(NUMERIC(18,4),
                                                                    (
                                                                        crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * cfp.[Comision %])
                                                                    ) * cfp.[Impuesto %]
                                                                ) AS [Impuesto Cordobas],
                                                                CONVERT(NUMERIC(18,4),
                                                                    (
                                                                        (
                                                                            crfp.[Valor Dolares] - (crfp.[Valor Dolares] * cfp.[Comision %])
                                                                        ) * cfp.[Impuesto %]
                                                                    )
                                                                ) AS [Impuesto Dolares],
                                                                cfp.[CC Comision],
                                                                cfp.[Comision %],
                                                                CONVERT(NUMERIC(18,4),
                                                                    (
                                                                        crfp.[Valor Cordobas] * cfp.[Comision %]
                                                                    )
                                                                ) AS [Comision Cordobas],
                                                                CONVERT(NUMERIC(18,4),
                                                                    (
                                                                        crfp.[Valor Dolares] * cfp.[Comision %]
                                                                    )
                                                                ) AS [Comision Dolares],
                                                                cfp.[CC Ajuste],
	                                                            crfp.Descripcion,
                                                                CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Cordobas],
                                                                CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Dolares],
                                                                (
                                                                    crfp.[Valor Cordobas] -
                                                                    /*(crfp.[Valor Cordobas] * (cfp.[Impuesto %] / 1.0000)) - */
                                                                    ((crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) -
                                                                    (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))
                                                                ) As [Valor Cordobas],
                                                                (
                                                                    crfp.[Valor Dolares] -
                                                                    /*(crfp.[Valor Dolares] * (cfp.[Impuesto %] / 1.0000)) - */
                                                                    ((crfp.[Valor Dolares] - (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) -
                                                                    (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))
                                                                ) As [Valor Dolares],
	                                                            CONVERT(BIT,0) AS Pagado,
                                                                    cfp.Cambio
                                                            FROM caROCDetalleFormaPago AS crfp
                                                            INNER JOIN caROC AS cr ON 
                                                            crfp.id_empresa = cr.id_empresa AND 
                                                            crfp.IdROC = cr.IdROC
                                                            INNER JOIN faClientes AS fc ON 
                                                            crfp.id_empresa = fc.id_empresa AND 
                                                            crfp.IdCliente = fc.IdCliente
                                                            INNER JOIN caFormasPago As cfp ON
                                                            crfp.id_empresa = cfp.id_empresa AND
                                                            crfp.IdFormaPago = cfp.IdFormaPago
                                                            WHERE crfp.id_empresa = 18 AND
                                                            (crfp.Depositado = 0 OR crfp.Depositado IS NULL) AND 
                                                            (crfp.IdSalidaCaja = 0 OR crfp.IdSalidaCaja IS NULL) AND 
                                                            cr.Fecha <= '2022/09/10' AND 
                                                            cr.Anulado = 0 AND 
                                                            crfp.[Id Caja] = 2 And 
                                                            (cfp.Efectivo = 0 Or cfp.Cambio = 1);", IdEmpresa,
                                                                                      sFecha,
                                                                                      glueCaja.EditValue,
                                                                                      glueFormaPago.EditValue), "Compras")
                Else
                    objnFG.ConsultaEspecial(dsm, String.Format("SELECT	crfp.Linea,
                                                                    crfp.IdROC,
		                                                            crfp.ROC,
                                                                    crfp.Moneda,
		                                                            cr.Fecha,
                                                                    crfp.TCOficial,
		                                                            cr.Concepto,
		                                                            crfp.IdCliente,
		                                                            fc.[Razon Social],
		                                                            --crfp.[Id Caja],
		                                                            crfp.IdFormaPago,
                                                                    Coalesce(cfp.Tarjeta,0) As Tarjeta,
		                                                            crfp.[Valor Cordobas] As Cordobas,
		                                                            crfp.[Valor Dolares] As Dolares,
                                                                    cfp.[CC Impuesto],
                                                                    cfp.[Impuesto %],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * cfp.[Comision %])
                                                                        ) * cfp.[Impuesto %]
                                                                    ) AS [Impuesto Cordobas],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            (
                                                                                crfp.[Valor Dolares] - (crfp.[Valor Dolares] * cfp.[Comision %])
                                                                            ) * cfp.[Impuesto %]
                                                                        )
                                                                    ) AS [Impuesto Dolares],
                                                                    cfp.[CC Comision],
                                                                    cfp.[Comision %],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Cordobas] * cfp.[Comision %]
                                                                        )
                                                                    ) AS [Comision Cordobas],
                                                                    CONVERT(NUMERIC(18,4),
                                                                        (
                                                                            crfp.[Valor Dolares] * cfp.[Comision %]
                                                                        )
                                                                    ) AS [Comision Dolares],
                                                                    cfp.[CC Ajuste],
		                                                            crfp.Descripcion,
                                                                    CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Cordobas],
                                                                    CONVERT(NUMERIC(18,2),0.00) AS [Valor Ajuste Dolares],
                                                                    (
                                                                        crfp.[Valor Cordobas] -
                                                                        ((crfp.[Valor Cordobas] - (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) -
                                                                        (crfp.[Valor Cordobas] * (cfp.[Comision %] / 1.0000))
                                                                    ) As [Valor Cordobas],
                                                                    (
                                                                        crfp.[Valor Dolares] -
                                                                        ((crfp.[Valor Dolares] - (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))) * (cfp.[Impuesto %] / 1.0000)) -
                                                                        (crfp.[Valor Dolares] * (cfp.[Comision %] / 1.0000))
                                                                    ) As [Valor Dolares],
		                                                            CONVERT(BIT,0) AS Pagado,
                                                                    cfp.Cambio
                                                            FROM caROCDetalleFormaPago AS crfp
                                                            INNER JOIN caROC AS cr ON 
	                                                            crfp.id_empresa = cr.id_empresa AND 
	                                                            crfp.IdROC = cr.IdROC
                                                            INNER JOIN faClientes AS fc ON 
	                                                            crfp.id_empresa = fc.id_empresa AND 
	                                                            crfp.IdCliente = fc.IdCliente
                                                            INNER JOIN caFormasPago As cfp ON
                                                                crfp.id_empresa = cfp.id_empresa AND
                                                                crfp.IdFormaPago = cfp.IdFormaPago
                                                            WHERE crfp.id_empresa = {0} AND
                                                            (crfp.Depositado = 0 OR crfp.Depositado IS NULL) AND 
                                                            (crfp.IdSalidaCaja = 0 OR crfp.IdSalidaCaja IS NULL) AND 
                                                            cr.Fecha <= '{1}' AND 
                                                            cr.Anulado = 0 AND 
                                                            crfp.[Id Caja] = {2} And 
                                                            crfp.IdFormaPago = {3} And
                                                            (cfp.Efectivo = 0 Or cfp.Efectivo IS NULL) And 
                                                            (cfp.Cambio = 0 Or cfp.Cambio IS NULL);", IdEmpresa,
                                                                              sFecha,
                                                                              glueCaja.EditValue,
                                                                              glueFormaPago.EditValue), "Compras")
                End If
            End If
            If dsm.Tables("Compras").Rows.Count > 0 Then
                gcFP.DataSource = dsm.Tables("Compras")
                gcvFP.OptionsView.ColumnAutoWidth = False
                gcvFP.BestFitColumns()

                ritValorAjuste.Mask.MaskType = Mask.MaskType.Numeric
                ritValorAjuste.Mask.EditMask = "n4"
                ritValorAjuste.EditFormat.FormatType = Utils.FormatType.Numeric
                ritValorAjuste.EditFormat.FormatString = "n4"
                ritValorAjuste.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritValorAjuste.DisplayFormat.FormatString = "n4"
                ritValorAjuste.Mask.UseMaskAsDisplayFormat = True

                ritValorAjusteD.Mask.MaskType = Mask.MaskType.Numeric
                ritValorAjusteD.Mask.EditMask = "n4"
                ritValorAjusteD.EditFormat.FormatType = Utils.FormatType.Numeric
                ritValorAjusteD.EditFormat.FormatString = "n4"
                ritValorAjusteD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritValorAjusteD.DisplayFormat.FormatString = "n4"
                ritValorAjusteD.Mask.UseMaskAsDisplayFormat = True


                gcvFP.Columns("IdROC").OptionsColumn.AllowEdit = False
                gcvFP.Columns("ROC").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Fecha").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Moneda").OptionsColumn.AllowEdit = False

                gcvFP.Columns("Concepto").OptionsColumn.AllowEdit = False
                gcvFP.Columns("IdCliente").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Razon Social").OptionsColumn.AllowEdit = False

                'gcvFP.Columns("Id Caja").OptionsColumn.AllowEdit = False
                gcvFP.Columns("IdFormaPago").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Tarjeta").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Descripcion").OptionsColumn.AllowEdit = False

                gcvFP.Columns("CC Impuesto").OptionsColumn.AllowEdit = False
                gcvFP.Columns("CC Impuesto").Visible = False

                gcvFP.Columns("Impuesto %").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Impuesto %").Visible = False
                gcvFP.Columns("Impuesto Cordobas").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Impuesto Dolares").OptionsColumn.AllowEdit = False


                gcvFP.Columns("CC Comision").OptionsColumn.AllowEdit = False
                gcvFP.Columns("CC Comision").Visible = False

                gcvFP.Columns("Comision %").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Comision %").Visible = False
                gcvFP.Columns("Comision Cordobas").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Comision Dolares").OptionsColumn.AllowEdit = False

                gcvFP.Columns("CC Ajuste").OptionsColumn.AllowEdit = False
                gcvFP.Columns("CC Ajuste").Visible = False

                gcvFP.Columns("Cambio").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Cambio").Visible = False

                gcvFP.Columns("Valor Ajuste Cordobas").OptionsColumn.AllowEdit = True
                gcvFP.Columns("Valor Ajuste Cordobas").ColumnEdit = ritValorAjuste

                gcvFP.Columns("Valor Ajuste Dolares").OptionsColumn.AllowEdit = True
                gcvFP.Columns("Valor Ajuste Dolares").ColumnEdit = ritValorAjusteD

                gcvFP.Columns("Cordobas").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Dolares").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Valor Cordobas").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Valor Dolares").OptionsColumn.AllowEdit = False
                gcvFP.Columns("Pagado").OptionsColumn.AllowEdit = True

                gcvFP.GroupSummary.Add()

                gcvFP.Columns.Item("Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Cordobas", "{0:n2}")
                gcvFP.Columns.Item("Dolares").Summary.Add(Data.SummaryItemType.Sum, "Dolares", "{0:n2}")
            Else
                MsgBox("No hay registros de transacciones para la Forma de Pago seleccionada, por favor verifique", vbOKOnly, "Advertencia")
                teMontoPagarC.EditValue = 0.00
                teMontoPagarD.EditValue = 0.00
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCargarFacturas_Click(sender As Object, e As EventArgs)
        Try
            lbTransaccion.Text = "REGISTRANDO SALIDAS DE ROC"
            teReferencia.Enabled = True
            If glueCaja.EditValue = -1 Then
                MsgBox("Debe seleccionar la Caja para listar los ROC", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            CargarDetallePagos()
            CP = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRetencion_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub teMontoPagarC_EditValueChanged(sender As Object, e As EventArgs)
        If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
            teMontoPagarD.EditValue = Math.Round((teMontoPagarC.EditValue / Val(tTCP.EditValue)), 2)
        End If
    End Sub

    Private Sub teMontoPagarD_EditValueChanged(sender As Object, e As EventArgs)
        If glueCaja.GetSelectedDataRow("Moneda") = "USD$" Then
            teMontoPagarC.EditValue = Math.Round((teMontoPagarD.EditValue * Val(tTCP.EditValue)), 2)
        End If
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim ds As New DataSet
            Dim dt As New DataSet
            Dim dFP As New xfcaROCDFP

            Select Case tag
                Case "Obtener"
                    Try
                        lbTransaccion.Text = "REGISTRANDO SALIDAS DE ROC"
                        teReferencia.Enabled = True
                        If glueCaja.EditValue = -1 Then
                            MsgBox("Debe seleccionar la Caja para listar los ROC", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        CargarDetallePagos()
                        CP = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Marcar"
                    Try
                        teMontoPagarC.EditValue = 0.00
                        teMontoPagarD.EditValue = 0.00

                        For i = 0 To gcvFP.DataRowCount - 1
                            If gcvFP.GetRowCellValue(i, "Valor Cordobas") > 0 And gcvFP.GetRowCellValue(i, "Valor Dolares") > 0 Then
                                gcvFP.SetRowCellValue(i, "Pagado", True)
                                If gcvFP.GetRowCellValue(i, "Moneda") = "USD$" Then
                                    teMontoPagarC.EditValue = Val(teMontoPagarC.EditValue) +
                                        Math.Round((gcvFP.GetRowCellValue(i, "Valor Dolares") * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero) -
                                        Math.Round((gcvFP.GetRowCellValue(i, "Valor Ajuste Dolares") * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                                    teMontoPagarD.EditValue = Val(teMontoPagarD.EditValue) + gcvFP.GetRowCellValue(i, "Valor Dolares") - gcvFP.GetRowCellValue(i, "Valor Ajuste Dolares")
                                Else
                                    teMontoPagarD.EditValue = Val(teMontoPagarD.EditValue) +
                                        Math.Round((gcvFP.GetRowCellValue(i, "Valor Cordobas") / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero) -
                                        Math.Round((gcvFP.GetRowCellValue(i, "Valor Ajuste Cordobas") / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                                    teMontoPagarC.EditValue = Val(teMontoPagarC.EditValue) + gcvFP.GetRowCellValue(i, "Valor Cordobas") - gcvFP.GetRowCellValue(i, "Valor Ajuste Cordobas")
                                End If
                            End If
                        Next i
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Desmarcar"
                    Try
                        For i = 0 To gcvFP.DataRowCount - 1
                            If gcvFP.GetRowCellValue(i, "Valor Cordobas") > 0 And gcvFP.GetRowCellValue(i, "Valor Dolares") > 0 Then
                                gcvFP.SetRowCellValue(i, "Pagado", False)
                            End If
                        Next i
                        teMontoPagarC.EditValue = 0.00
                        teMontoPagarD.EditValue = 0.00
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Guardar"
                    Try
                        If Validar() Then
                            GrabarCheque()
                            Limpiar()
                            xtcPestañas.SelectedTabPageIndex = 0
                            CargarAP()
                            ActualizarAP()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueFormaPago_EditValueChanged(sender As Object, e As EventArgs) Handles glueFormaPago.EditValueChanged
        gcFP.DataSource = Nothing
        gcvFP.Columns.Clear()
        teMontoPagarC.EditValue = 0.00
        teMontoPagarD.EditValue = 0.00
        If glueFormaPago.EditValue Is Nothing Then
            Exit Sub
        End If
        If glueCaja.EditValue Is Nothing Then
            Exit Sub
        End If
        If glueCaja.EditValue = -1 Then
            Exit Sub
        End If
        CargarDetallePagos()
    End Sub

    Private Sub gcvFP_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gcvFP.RowUpdated
        Try
            teMontoPagarC.EditValue = 0.00
            teMontoPagarD.EditValue = 0.00

            For i = 0 To gcvFP.DataRowCount - 1
                If gcvFP.GetRowCellValue(i, "Pagado") Then
                    teMontoPagarC.EditValue = Val(teMontoPagarC.EditValue) + gcvFP.GetRowCellValue(i, "Valor Cordobas") - gcvFP.GetRowCellValue(i, "Valor Ajuste Cordobas")
                    teMontoPagarD.EditValue = Val(teMontoPagarD.EditValue) + gcvFP.GetRowCellValue(i, "Valor Dolares") - gcvFP.GetRowCellValue(i, "Valor Ajuste Dolares")
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueBanco_EditValueChanged_1(sender As Object, e As EventArgs) Handles glueBanco.EditValueChanged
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

    Private Sub gcvFP_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gcvFP.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)
            Dim cTarjeta As GridColumn = Vista.Columns("Tarjeta")
            Dim cValorAjusteC As GridColumn = Vista.Columns("Valor Ajuste Cordobas")
            Dim cValorAjusteD As GridColumn = Vista.Columns("Valor Ajuste Dolares")
            Dim cMoneda As GridColumn = Vista.Columns("Moneda")

            Dim vTarjeta As Double = CType(Vista.GetRowCellValue(e.RowHandle, cTarjeta), Double)
            Dim vValorAjusteC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cValorAjusteC), Double)
            Dim vValorAjusteD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cValorAjusteD), Double)
            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)

            If columnaModifica = "Valor Ajuste Cordobas" Then
                If gcvFP.GetFocusedRowCellValue("Tarjeta") And gcvFP.GetFocusedRowCellValue("Moneda") = "USD$" Then
                    gcvFP.SetFocusedRowCellValue("Valor Ajuste Cordobas", (gcvFP.GetFocusedRowCellValue("Valor Ajuste Dolares") * Val(tTCP.EditValue)))
                Else
                    gcvFP.SetFocusedRowCellValue("Valor Ajuste Dolares", (gcvFP.GetFocusedRowCellValue("Valor Ajuste Cordobas") / Val(tTCP.EditValue)))
                End If
            ElseIf columnaModifica = "Valor Ajuste Dolares" Then
                If gcvFP.GetFocusedRowCellValue("Tarjeta") And gcvFP.GetFocusedRowCellValue("Moneda") = "C$" Then
                    gcvFP.SetFocusedRowCellValue("Valor Ajuste Dolares", (gcvFP.GetFocusedRowCellValue("Valor Ajuste Cordobas") * Val(tTCP.EditValue)))
                Else
                    gcvFP.SetFocusedRowCellValue("Valor Ajuste Cordobas", (gcvFP.GetFocusedRowCellValue("Valor Ajuste Dolares") * Val(tTCP.EditValue)))
                End If
            End If

            If vTarjeta = False And vValorAjusteC > 0 Then
                e.Valid = False
                Vista.SetColumnError(cValorAjusteC, "El valor del Ajuste no puede ser mayor que cero porque no esta configurado como forma de pago de Tarjeta, por favor verifique")
            ElseIf vTarjeta = False And vValorAjusteD > 0 Then
                e.Valid = False
                Vista.SetColumnError(cValorAjusteD, "El valor del Ajuste no puede ser mayor que cero porque no esta configurado como forma de pago de Tarjeta, por favor verifique")
            ElseIf vMoneda = "USD$" And vTarjeta And vValorAjusteC > 0 And vValorAjusteD = 0 Then
                e.Valid = False
                Vista.SetColumnError(cValorAjusteD, "El valor del ajuste debe ser modificado en la columna correspondiente a la moneda del ROC para continuar")
            ElseIf vMoneda = "C$" And vTarjeta And vValorAjusteD > 0 And vValorAjusteC = 0 Then
                e.Valid = False
                Vista.SetColumnError(cValorAjusteD, "El valor del ajuste debe ser modificado en la columna correspondiente a la moneda del ROC para continuar")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcvFP_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gcvFP.CellValueChanged
        If e.Column.FieldName.ToString = "Valor Ajuste Cordobas" Then
            columnaModifica = "Valor Ajuste Cordobas"
        ElseIf e.Column.FieldName.ToString = "Valor Ajuste Dolares" Then
            columnaModifica = "Valor Ajuste Dolares"
        End If
    End Sub

    Private Function ValidaReferencia() As Boolean
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("SELECT COALESCE(COUNT(NoDocumento),0)
                                                FROM bcDocumentos AS bd
                                                WHERE bd.id_empresa = {0} AND 
                                                bd.NoDocumento LIKE '%{1}%';", IdEmpresa, teReferencia.EditValue), "VerificaROC")
            If ds.Tables(0).Rows.Count = 0 Then
                Return False
            Else
                If ds.Tables(0).Rows(0).Item(0) = 0 Then
                    Return False
                Else
                    Return True
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub teReferencia_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles teReferencia.Validating
        If ValidaReferencia() Then
            MsgBox("El documento de referencia utilizado ya existe en el sistema, por favor verifique y cambielo para poder continuar", vbOKOnly, "Advertencia")
            e.Cancel = True
        Else
            e.Cancel = False
        End If
    End Sub
End Class