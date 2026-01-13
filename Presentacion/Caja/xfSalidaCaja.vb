Imports DevExpress
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Entidades
Imports Negocio

Public Class xfSalidaCaja
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos

    Dim objeROCP As New ecaROCPagos
    Dim objnROCP As New ncaROCPagos

    Dim objnFG As New nFuncionesGenerales
    Dim columnaModifica As String
    Dim dsp As New DataSet
    Dim CP As Boolean = False

    Dim TotalCPagoOrigen As Double = 0
    Dim TotalDPagoOrigen As Double = 0

    Public sIdDoc As String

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
                                                        Q1.[Pago Parcial]
                                                From caFormasPago As Q1 
                                                Left Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[CC Impuesto] = Q2.Cuenta
                                                Left Join cCatalogoContable As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[CC Comision] = Q3.Cuenta
                                                Left Join cCatalogoContable As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.[CC Ajuste] = Q4.Cuenta
                                                Where Q1.id_empresa = {0} And (Q1.Cambio = 0 Or Q1.Cambio Is NULL) And Q1.IdFormaPago Not In (1,7);", IdEmpresa), "Ret")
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
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0", IdEmpresa), "Cajas")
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

    Private Sub xfSalidaCaja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarAuxiliares()
        deFecha.EditValue = Now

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
        teComision.EditValue = 0.00000
        teComisionValor.EditValue = 0.00
        teImpuesto.EditValue = 0.00
        teImpuestoValor.EditValue = 0.00
        teAjuste.EditValue = 0.00
        'teReferencia.EditValue = String.Empty
    End Sub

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

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        CerrarFormulario = False
        CP = False
        Me.Close()
    End Sub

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
            'ElseIf tBeneficiario.Text = vbNullString Or Len(tBeneficiario.Text) < 5 Then
            '    Validar = False
            '    MsgBox("Por favor debe ingresar el Nombre del Beneficiario del Cheque que se esta grabando", vbOKOnly, "Advertencia")
            '    tBeneficiario.Focus()
        ElseIf teReferencia.Text = vbNullString Or Len(teReferencia.Text) < 5 Then
            Validar = False
            MsgBox("Por favor debe ingresar el número de documento de referencia de la Transacción que se esta grabando", vbOKOnly, "Advertencia")
            tBeneficiario.Focus()
        End If
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        If Validar() Then
            GrabarCheque()
            CP = False
            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
            Me.Close()
        End If
    End Sub

    Private Sub gvRegistros_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvRegistros.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)
            Dim ds As New DataSet

            Dim cMoneda As GridColumn = Vista.Columns("Moneda")
            Dim cSaldoPagarC As GridColumn = Vista.Columns("A Pagar C$")
            Dim cSaldoPagarD As GridColumn = Vista.Columns("A Pagar USD$")
            Dim cSaldoC As GridColumn = Vista.Columns("Monto C$")
            Dim cSaldoD As GridColumn = Vista.Columns("Monto USD$")
            Dim cProveedor As GridColumn = Vista.Columns("IdProveedor")

            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vSaldoPagarC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarC), Double)
            Dim vSaldoPagarD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarD), Double)
            Dim vSaldoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoC), Double)
            Dim vSaldoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoD), Double)
            Dim vProveedor As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cProveedor), Integer)

            Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.EditValue))

            If columnaModifica = "A Pagar USD$" Then
                Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", Math.Round((vSaldoPagarD * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero))
                If vMoneda = "C$" And Math.Round((vSaldoPagarD * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero) > vSaldoC Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "El valor a pagar digitado en CORDOBAS es mayor que el Saldo pendiente por pagar, por favor verifique")
                End If
            ElseIf columnaModifica = "A Pagar C$" Then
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
            End If

            If Tasa = 0 Then
                e.Valid = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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

    Private Sub CalcularTotalOriginal()
        Try
            TotalCPagoOrigen = 0
            TotalDPagoOrigen = 0
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                    If Moneda = "DOLARES" Then
                        If gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
                            TotalCPagoOrigen = TotalCPagoOrigen + Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
                            TotalDPagoOrigen = TotalDPagoOrigen + Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") / Val(tTCP.EditValue))), 2, MidpointRounding.AwayFromZero)
                        Else
                            TotalDPagoOrigen = TotalDPagoOrigen + Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                            TotalCPagoOrigen = TotalCPagoOrigen + (gvRegistros.GetRowCellValue(i, "A Pagar C$"))
                        End If
                    Else
                        If gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
                            TotalCPagoOrigen = TotalCPagoOrigen + Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
                            TotalDPagoOrigen = TotalDPagoOrigen + Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") / Val(tTCP.EditValue))), 2, MidpointRounding.AwayFromZero)
                        Else
                            TotalDPagoOrigen = TotalDPagoOrigen + (gvRegistros.GetRowCellValue(i, "A Pagar USD$"))
                            TotalCPagoOrigen = TotalCPagoOrigen + (gvRegistros.GetRowCellValue(i, "A Pagar C$"))
                        End If
                    End If
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub GrabarCheque()
        Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim IdPago As Integer = 0
        Dim dsm As New DataSet
        Dim ds As New DataSet
        Dim DescripcionContable As String
        Dim TC As Double = 0
        Dim TD As Double = 0


        If Val(tTC.EditValue) = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MsgBox("No se puede realizar la grabación del Cheque porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No puede generar el cheque ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            Try
                objeDocumentos.IdEmpresa = IdEmpresa
                objeDocumentos.IdDocumento = ""
                objeDocumentos.IdBanco = IDBanco
                objeDocumentos.IdCuenta = IdCuenta
                objeDocumentos.IdTipoMovimiento = 3
                objeDocumentos.Banco = Banco
                objeDocumentos.NoCuenta = CuentaB
                objeDocumentos.NoDocumento = String.Format("Empresa - {0} - ROC: '{1}'", IdEmpresa, gvRegistros.GetFocusedRowCellValue("ROC"))
                objeDocumentos.Transaccion = True
                objeDocumentos.Beneficiario = tBeneficiario.Text
                objeDocumentos.IdProveedor = 0
                objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeDocumentos.Concepto = ""
                If Moneda = "CORDOBAS" Then
                    TC = (TotalCordobas - (Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue)))
                    TD = (TotalDolares - Math.Round(((Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue)) / Val(tTCP.EditValue)), 2))
                    objeDocumentos.MontoC = TC
                    objeDocumentos.MontoU = TD
                    objeDocumentos.MontoLetras = BuscarLetras(TC)
                ElseIf Moneda = "DOLARES" Then
                    TD = (TotalDolares - Math.Round(((Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue)) / Val(tTCP.EditValue)), 2))
                    TC = (TotalCordobas - (Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue)))
                    objeDocumentos.MontoU = TD
                    objeDocumentos.MontoC = TC
                    objeDocumentos.MontoLetras = BuscarLetras(TD)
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
                    objeDocumentosD.DebeC = TotalCordobas - (Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue))
                    objeDocumentosD.DebeU = TotalDolares - Math.Round(((Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue)) / Val(tTCP.EditValue)), 2)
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
                    objeDocumentosD.DebeC = TotalCordobas - (Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue))
                    objeDocumentosD.DebeU = TotalDolares - Math.Round(((Val(teComisionValor.EditValue) + Val(teImpuestoValor.EditValue) + Val(teAjuste.EditValue)) / Val(tTCP.EditValue)), 2)
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0
                End If

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                IngresoSalidaCaja = objeDocumentos.IdDocumento
                'CalcularTotalOriginal()

                If Moneda = "CORDOBAS" Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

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
                    objeDocumentosD.HaberC = TotalCordobas
                    objeDocumentosD.HaberU = TotalDolares

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion =
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = glueCaja.GetSelectedDataRow("Cuenta Contable")
                    objeDocumentosD.NombreCuenta = glueCaja.GetSelectedDataRow("Descripcion")
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = TotalCordobas
                    objeDocumentosD.HaberU = TotalDolares

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                End If

                'Contabilizando Comisión por Tarjeta
                If Moneda = "CORDOBAS" And Val(teComisionValor.EditValue) > 0 Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = glueFormaPago.GetSelectedDataRow("CC Comision")
                    objeDocumentosD.NombreCuenta = glueFormaPago.GetSelectedDataRow("Cuenta Comision")
                    objeDocumentosD.DebeC = Val(teComisionValor.EditValue)
                    objeDocumentosD.DebeU = Math.Round((Val(teComisionValor.EditValue) / Val(tTCP.EditValue)))
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                ElseIf Moneda = "DOLARES" And Val(teComisionValor.EditValue) > 0 Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = glueFormaPago.GetSelectedDataRow("CC Comision")
                    objeDocumentosD.NombreCuenta = glueFormaPago.GetSelectedDataRow("Cuenta Comision")
                    objeDocumentosD.DebeC = Val(teComisionValor.EditValue)
                    objeDocumentosD.DebeU = Math.Round((Val(teComisionValor.EditValue) / Val(tTCP.EditValue)))
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                End If

                'Contabilizando Impuesto por Tarjeta
                If Moneda = "CORDOBAS" And Val(teImpuestoValor.EditValue) > 0 Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = glueFormaPago.GetSelectedDataRow("CC Impuesto")
                    objeDocumentosD.NombreCuenta = glueFormaPago.GetSelectedDataRow("Cuenta Impuesto")
                    objeDocumentosD.DebeC = Val(teImpuestoValor.EditValue)
                    objeDocumentosD.DebeU = Math.Round((Val(teImpuestoValor.EditValue) / Val(tTCP.EditValue)), 2)
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                ElseIf Moneda = "DOLARES" And Val(teImpuestoValor.EditValue) > 0 Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = glueFormaPago.GetSelectedDataRow("CC Impuesto")
                    objeDocumentosD.NombreCuenta = glueFormaPago.GetSelectedDataRow("Cuenta Impuesto")
                    objeDocumentosD.DebeC = Val(teImpuestoValor.EditValue)
                    objeDocumentosD.DebeU = Math.Round((Val(teImpuestoValor.EditValue) / Val(tTCP.EditValue)), 2)
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                End If

                'Contabilizando Ajuste por Tarjeta
                If Moneda = "CORDOBAS" And Val(teAjuste.EditValue) > 0 Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = glueFormaPago.GetSelectedDataRow("CC Comision")
                    objeDocumentosD.NombreCuenta = glueFormaPago.GetSelectedDataRow("Cuenta Comision")
                    objeDocumentosD.DebeC = Val(teAjuste.EditValue)
                    objeDocumentosD.DebeU = Math.Round((Val(teAjuste.EditValue) / Val(tTCP.EditValue)), 2)
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                ElseIf Moneda = "DOLARES" And Val(teAjuste.EditValue) > 0 Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Salida de Caja - Ingreso a Bancos, " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFecha.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = glueFormaPago.GetSelectedDataRow("CC Comision")
                    objeDocumentosD.NombreCuenta = glueFormaPago.GetSelectedDataRow("Cuenta Comision")
                    objeDocumentosD.DebeC = Val(teAjuste.EditValue)
                    objeDocumentosD.DebeU = Math.Round((Val(teAjuste.EditValue) / Val(tTCP.EditValue)), 2)
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                End If

                ds = objnFG.Consultas(String.Format("Select Coalesce(Sum([DebeC$]),0), Coalesce(Sum([HaberC$]),0),
                                                                Coalesce(Sum([DebeU$]),0), Coalesce(Sum([HaberU$]),0)
                                                         From bcDocumentosDetalle Where id_empresa = {0} And
                                                         IdDocumento = '{1}'", IdEmpresa, objeDocumentos.IdDocumento), "ValidaDC")

                If (ds.Tables(0).Rows(0).Item(0)) > (ds.Tables(0).Rows(0).Item(1)) Then
                    dsm = objnFG.Consultas(String.Format("Select Q1.Cuenta,Q2.Descripcion From mseConfiguracion As Q1 " &
                                                                    "Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.Cuenta = Q2.Cuenta " &
                                                                    "Where Q1.id_empresa = {0} And Id = 11", IdEmpresa), "Diferencial")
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
                    dsm = objnFG.Consultas(String.Format("Select Q1.Cuenta,Q2.Descripcion From mseConfiguracion As Q1 " &
                                                                    "Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.Cuenta = Q2.Cuenta " &
                                                                    "Where Q1.id_empresa = {0} And Id = 10", IdEmpresa), "Diferencial")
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

                DescripcionContable = String.Format("Salida de Caja - Ingreso a Bancos, Documento: {0}, Beneficiario: {1} y Referencia {2}",
                                                              objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

                objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'",
                                                     IdEmpresa, IngresoSalidaCaja, Format(deFecha.EditValue, "yyyy/MM/dd"), DescripcionContable, Usuario))
                dsm = Nothing
                dsm = objnFG.Consultas(String.Format("Select Coalesce(AsientoContable,'') From bcDocumentos Where id_empresa = {0} And IdDocumento = '{1}';",
                                                     IdEmpresa,
                                                     IngresoSalidaCaja), "Asiento")

                MsgBox("El Documento se ha contabilizado exitosamente, Asiento: " & dsm.Tables(0).Rows(0).Item(0), vbOKOnly, "Felicidades")


                FacturasPagadasProveedores = FacturasPagadasProveedores & ", Facturas Pagadas: "

                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                        objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD; Execute spcaROCPagos  {0},
                                                                                                        {1},
                                                                                                        {2},
                                                                                                        '{3}',
                                                                                                        '{4}',
                                                                                                        '{5}',
                                                                                                        '{6}',
                                                                                                        {7},
                                                                                                        {8},
                                                                                                        '{9}',
                                                                                                        {10},
                                                                                                        '{11}',
                                                                                                        '{12}',
                                                                                                        '{13}',
                                                                                                        '{14}',
                                                                                                        {15},
                                                                                                        {16},
                                                                                                        {17},
                                                                                                        {18},
                                                                                                        {19},
                                                                                                        {20},
                                                                                                        {21},
                                                                                                        '{22}';",
                                                         IdEmpresa,
                                                         0,
                                                         gvRegistros.GetRowCellValue(i, "IdROC"),
                                                         glueCaja.EditValue,
                                                         gvRegistros.GetRowCellValue(i, "ROC"),
                                                         objeDocumentos.IdDocumento,
                                                         dsm.Tables(0).Rows(0).Item(0),
                                                         IDBanco,
                                                         IdCuenta,
                                                         CuentaB,
                                                         glueFormaPago.EditValue,
                                                         Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                         teReferencia.EditValue,
                                                         tBeneficiario.EditValue,
                                                         Moneda,
                                                         gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                         Val(tTC.EditValue),
                                                         Val(tTCP.EditValue),
                                                         Val(teComisionValor.EditValue),
                                                         Val(teImpuestoValor.EditValue),
                                                         Val(teAjuste.EditValue),
                                                         Usuario))
                    End If
                Next i
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Function BuscarLetras(Valor As String) As String
        Dim largo = Len(CStr(Format(CDbl(Valor), "#,###.00")))
        Dim decimales = Mid(CStr(Format(CDbl(Valor), "#,###.00")), largo - 2)
        Return String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(Valor - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
    End Function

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

    Private Sub CargarFacturasCompras()
        Dim dsm As New DataSet
        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("Declare @Moneda VARCHAR = '{3}';
                                                        
                                                        Select  Q1.IdROC,
                                                                Q1.ROC,
                                                                Q1.IdCliente,
                                                                Q2.[Razon Social],
                                                                Q3.[Id Caja],
                                                                Q1.Fecha,
                                                                Q3.IdFormaPago,
                                                                Q3.[TCOficial] As TC,
                                                                Q3.[TC Compra],
                                                                Q3.[TC Venta] As [TC Paralelo],
                                                                Q1.Concepto,
                                                                Q3.Moneda,
                                                                Case When Q3.IdFormaPago = 1
                                                                    Then
                                                                        Q3.[Valor Cordobas] - (
                                                                                                    Select Coalesce(SUM(Q4.[Monto C$]),0)
                                                                                                    From caROCPagos As Q4
                                                                                                    Where Q4.id_empresa = Q1.id_empresa And
                                                                                                    Q4.IdROC = Q1.IdROC And Q4.ROC = Q1.ROC And
                                                                                                    Q4.IdCaja = Q3.[Id Caja] And
                                                                                                    Q4.Fecha <= '{4}' And Q4.IdFormaPago = {2}
                                                                                              ) +
                                                                                              (
                                                                                                    Select Coalesce(Sum(Q5.[Valor Cordobas]),0)
                                                                                                    From caROCDetalleFormaPago As Q5
                                                                                                    Inner Join caFormasPago As Q6 ON 
                                                                                                        Q5.id_empresa = Q6.id_empresa And
                                                                                                        Q5.IdFormaPago = Q6.IdFormaPago
                                                                                                    Where Q5.id_empresa = Q1.id_empresa And
                                                                                                    Q5.IdROC = Q1.IdROC And Q5.ROC = Q1.ROC And
                                                                                                    Q6.Cambio = 1
                                                                                                    
                                                                                              )
                                                                    Else
                                                                        Q3.[Valor Cordobas] - (
                                                                                                    Select Coalesce(SUM(Q4.[Monto C$]),0)
                                                                                                    From caROCPagos As Q4
                                                                                                    Where Q4.id_empresa = Q1.id_empresa And
                                                                                                    Q4.IdROC = Q1.IdROC And Q4.ROC = Q1.ROC And
                                                                                                    Q4.IdCaja = Q3.[Id Caja] And
                                                                                                    Q4.Fecha <= '{4}' And Q4.IdFormaPago = {2}
                                                                                              )
                                                                End As [Monto C$],
                                                                Case When Q3.IdFormaPago = 1
                                                                    Then
                                                                        Q3.[Valor Dolares] - (
                                                                                                    Select Coalesce(SUM(Q4.[Monto USD$]),0)
                                                                                                    From caROCPagos As Q4
                                                                                                    Where Q4.id_empresa = Q1.id_empresa And
                                                                                                    Q4.IdROC = Q1.IdROC And Q4.ROC = Q1.ROC And
                                                                                                    Q4.IdCaja = Q3.[Id Caja] And
                                                                                                    Q4.Fecha <= '{4}' And Q4.IdFormaPago = {2}
                                                                                             ) +
                                                                                             (
                                                                                                    Select Coalesce(Sum(Q5.[Valor Dolares]),0)
                                                                                                    From caROCDetalleFormaPago As Q5
                                                                                                    Inner Join caFormasPago As Q6 ON 
                                                                                                        Q5.id_empresa = Q6.id_empresa And
                                                                                                        Q5.IdFormaPago = Q6.IdFormaPago
                                                                                                    Where Q5.id_empresa = Q1.id_empresa And
                                                                                                    Q5.IdROC = Q1.IdROC And Q5.ROC = Q1.ROC And
                                                                                                    Q6.Cambio = 1
                                                                                                    
                                                                                              )
                                                                    Else
                                                                        Q3.[Valor Dolares] - (
                                                                                                    Select Coalesce(SUM(Q4.[Monto USD$]),0)
                                                                                                    From caROCPagos As Q4
                                                                                                    Where Q4.id_empresa = Q1.id_empresa And
                                                                                                    Q4.IdROC = Q1.IdROC And Q4.ROC = Q1.ROC And
                                                                                                    Q4.IdCaja = Q3.[Id Caja] And
                                                                                                    Q4.Fecha <= '{4}' And Q4.IdFormaPago = {2}
                                                                                             )
                                                                End As [Monto USD$],
                                                                0.0000 As [A Pagar C$], 
                                                                0.0000 As [A Pagar USD$]
                                                       From caROC As Q1
                                                       Inner Join caROCDetalleFormaPago As Q3 On
                                                            Q1.id_empresa = Q3.id_empresa And
                                                            Q1.IdROC = Q3.IdROC And
                                                            Q1.ROC = Q3.ROC And
                                                            Q1.IdCliente = Q3.IdCliente
                                                       Inner Join faClientes As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente
                                                       Where Q1.id_empresa = {0} And Q3.[Id Caja] = {1} And Q3.IdFormaPago = {2} And
                                                       Q3.Moneda = '{3}' And Q1.IdArqueo > 0 And Q1.Fecha <= '{4}' And
		                                                ((((Q3.Moneda = 'C$') AND 
                                                        ((Q3.[Valor Cordobas] - (
                                                                                            Select Coalesce(SUM(Q4.[Monto C$]),0)
                                                                                            From caROCPagos As Q4
                                                                                            Where Q4.id_empresa = Q1.id_empresa And
                                                                                            Q4.IdROC = Q1.IdROC And Q4.ROC = Q1.ROC And
                                                                                            Q4.IdCaja = Q3.[Id Caja] And
                                                                                            Q4.Fecha <= '{4}' And Q4.IdFormaPago = {2}
                                                                                )) > 0))) OR 
		                                                ((Q3.Moneda = 'USD$') AND
		                                                ((Q3.[Valor Dolares] - (
                                                                                             Select Coalesce(SUM(Q4.[Monto USD$]),0)
                                                                                            From caROCPagos As Q4
                                                                                            Where Q4.id_empresa = Q1.id_empresa And
                                                                                            Q4.IdROC = Q1.IdROC And Q4.ROC = Q1.ROC And
                                                                                            Q4.IdCaja = Q3.[Id Caja] And
                                                                                            Q4.Fecha <= '{4}' And Q4.IdFormaPago = {2}
                                                                                )) > 0)))
                                                       Order By Fecha", IdEmpresa,
                                                                        glueCaja.EditValue,
                                                                        glueFormaPago.EditValue,
                                                                        glueCaja.GetSelectedDataRow("Moneda"),
                                                                        Format(deFecha.EditValue, "yyyy/MM/dd")), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns("IdROC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdROC").Width = 80
                gvRegistros.Columns("ROC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("ROC").Width = 80
                gvRegistros.Columns("IdCliente").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdCliente").Width = 80
                gvRegistros.Columns("Razon Social").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Razon Social").Width = 240
                gvRegistros.Columns("Id Caja").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Id Caja").Width = 80
                gvRegistros.Columns("IdFormaPago").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdFormaPago").Width = 40
                gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Fecha").Width = 70
                gvRegistros.Columns("TC").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("TC").Width = 60
                gvRegistros.Columns("TC Paralelo").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("TC Paralelo").Width = 60
                gvRegistros.Columns("Concepto").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Concepto").Width = 200
                gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Moneda").Width = 55
                gvRegistros.Columns("Monto C$").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Monto C$").Width = 90
                gvRegistros.Columns("Monto USD$").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Monto USD$").Width = 90

                ritPagoActualC.Mask.MaskType = Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n2"
                ritPagoActualC.DisplayFormat.FormatType = FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n2"

                ritPagoActualD.DisplayFormat.FormatType = FormatType.Numeric
                ritPagoActualD.DisplayFormat.FormatString = "n2"
                ritPagoActualD.Mask.MaskType = Mask.MaskType.Numeric
                ritPagoActualD.Mask.EditMask = "n2"

                gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                gvRegistros.Columns("A Pagar C$").Width = 90
                gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                gvRegistros.Columns("A Pagar USD$").Width = 90

                gvRegistros.GroupSummary.Add()

                gvRegistros.Columns.Item("Monto C$").Summary.Add(Data.SummaryItemType.Sum, "Monto C$", "{0:n2}")
                gvRegistros.Columns.Item("Monto USD$").Summary.Add(Data.SummaryItemType.Sum, "Monto USD$", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
            Else
                MsgBox("No hay registros de ROC para la Caja seleccionada: " & "Prueba", vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCargarFacturas_Click(sender As Object, e As EventArgs) Handles sbCargarFacturas.Click
        Try
            sbAceptar.Enabled = True
            lbTransaccion.Text = "REGISTRANDO SALIDAS DE ROC"
            teReferencia.Enabled = True
            If glueFormaPago.EditValue = -1 Then
                MsgBox("Debe seleccionar la forma de pago para listar los ROC", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If glueCaja.EditValue = -1 Then
                MsgBox("Debe seleccionar la Caja para listar los ROC", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            CargarFacturasCompras()
            sbMarcarTodo.Enabled = True
            sbDesmarcarTodo.Enabled = True
            CP = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbMarcarTodo_Click(sender As Object, e As EventArgs) Handles sbMarcarTodo.Click
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Monto C$") > 0 And gvRegistros.GetRowCellValue(i, "Monto USD$") > 0 Then
                    CP = True
                    If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                        gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "Monto C$"))
                        gvRegistros.SetRowCellValue(i, "A Pagar USD$", Math.Round((gvRegistros.GetRowCellValue(i, "Monto C$") / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero))
                    Else
                        gvRegistros.SetRowCellValue(i, "A Pagar USD$", gvRegistros.GetRowCellValue(i, "Monto USD$"))
                        gvRegistros.SetRowCellValue(i, "A Pagar C$", Math.Round((gvRegistros.GetRowCellValue(i, "Monto USD$") * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero))
                    End If
                End If
            Next i
            Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
            Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue

            If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                teComisionValor.EditValue = TotalCordobas * Val(teComision.EditValue)
                teImpuestoValor.EditValue = (TotalCordobas - (TotalCordobas * Val(teComision.EditValue))) * Val(teImpuesto.EditValue)
            Else
                teComisionValor.EditValue = TotalCordobas * Val(teComision.EditValue)
                teImpuestoValor.EditValue = (TotalCordobas - (TotalCordobas * Val(teComision.EditValue))) * Val(teImpuesto.EditValue)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbDesmarcarTodo_Click(sender As Object, e As EventArgs) Handles sbDesmarcarTodo.Click
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Monto C$") > 0 And gvRegistros.GetRowCellValue(i, "Monto USD$") > 0 Then
                    CP = False
                    gvRegistros.SetRowCellValue(i, "A Pagar C$", 0)
                    gvRegistros.SetRowCellValue(i, "A Pagar USD$", 0)
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gvRegistros.DoubleClick

    End Sub

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRetencion_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueFormaPago_EditValueChanged(sender As Object, e As EventArgs) Handles glueFormaPago.EditValueChanged
        If glueFormaPago.Text = "TARJETA" Or glueFormaPago.Text = "PAYPHONE" Then
            teImpuesto.EditValue = glueFormaPago.GetSelectedDataRow("Impuesto %")
            teComision.EditValue = glueFormaPago.GetSelectedDataRow("Comision %")
        End If
    End Sub
End Class