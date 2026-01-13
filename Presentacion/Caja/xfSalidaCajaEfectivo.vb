Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Entidades
Imports Negocio

Public Class xfSalidaCajaEfectivo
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
                                                Where Q1.id_empresa = {0} And (Q1.Cambio = 0 Or Q1.Cambio Is NULL) And Q1.Efectivo = 1 /*Q1.IdFormaPago = 1*/;", IdEmpresa), "Ret")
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
        glueFormaPago.EditValue = 1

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
            'ElseIf Not ValidarDetallePagado() Then
            '    MsgBox("Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", vbOKOnly, "Error")
            '    Validar = False
            '    tTCP.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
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

    Private Sub gvRegistros_ValidateRow(sender As Object, e As ValidateRowEventArgs)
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

    'Private Sub CalcularTotalOriginal()
    '    Try
    '        TotalCPagoOrigen = 0
    '        TotalDPagoOrigen = 0
    '        For i = 0 To gvRegistros.DataRowCount - 1
    '            If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
    '                If Moneda = "DOLARES" Then
    '                    If gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
    '                        TotalCPagoOrigen = TotalCPagoOrigen + Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
    '                        TotalDPagoOrigen = TotalDPagoOrigen + Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") / Val(tTCP.EditValue))), 2, MidpointRounding.AwayFromZero)
    '                    Else
    '                        TotalDPagoOrigen = TotalDPagoOrigen + Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
    '                        TotalCPagoOrigen = TotalCPagoOrigen + (gvRegistros.GetRowCellValue(i, "A Pagar C$"))
    '                    End If
    '                Else
    '                    If gvRegistros.GetRowCellValue(i, "Moneda") = "USD$" Then
    '                        TotalCPagoOrigen = TotalCPagoOrigen + Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC")), 2, MidpointRounding.AwayFromZero)
    '                        TotalDPagoOrigen = TotalDPagoOrigen + Math.Round(((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * gvRegistros.GetRowCellValue(i, "TC") / Val(tTCP.EditValue))), 2, MidpointRounding.AwayFromZero)
    '                    Else
    '                        TotalDPagoOrigen = TotalDPagoOrigen + (gvRegistros.GetRowCellValue(i, "A Pagar USD$"))
    '                        TotalCPagoOrigen = TotalCPagoOrigen + (gvRegistros.GetRowCellValue(i, "A Pagar C$"))
    '                    End If
    '                End If
    '            End If
    '        Next i
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Sub GrabarCheque()
        'Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        ' Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        'Dim i As Integer
        Dim IdPago As Integer = 0
        Dim dsm As New DataSet
        Dim ds As New DataSet
        Dim DescripcionContable As String


        If Val(tTC.EditValue) = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf Val(teMontoPagarC.EditValue) <= 0 Or Val(teMontoPagarD.EditValue) <= 0 Then
            MsgBox("No se puede realizar la grabación del Ingreso porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf Val(teMontoPagarC.EditValue) = 0 And Val(teMontoPagarD.EditValue) = 0 Then
            MsgBox("No puede generar el Ingreso ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        ElseIf Val(teMontoPagarC.EditValue) > Val(teMontoOriginalC.EditValue) And glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
            MessageBox.Show(vbOKOnly, "El valor a pagar no puede ser mayor que el valor pendiente")
        ElseIf Val(teMontoPagarD.EditValue) > Val(teMontoOriginalD.EditValue) And glueCaja.GetSelectedDataRow("Moneda") = "USD$" Then
            MessageBox.Show(vbOKOnly, "El valor a pagar no puede ser mayor que el valor pendiente")
        Else
            Try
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
                objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeDocumentos.Concepto = ""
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
                    objeDocumentosD.DebeC = Math.Round((Val(teMontoPagarD.EditValue) * Val(tTCP.EditValue)), 2)
                    objeDocumentosD.DebeU = Val(teMontoPagarD.EditValue)
                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0
                End If

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                IngresoSalidaCaja = objeDocumentos.IdDocumento

                If Moneda = "CORDOBAS" Then
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                              objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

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
                    objeDocumentosD.HaberC = Val(teMontoPagarC.EditValue)
                    objeDocumentosD.HaberU = Math.Round((Val(teMontoPagarC.EditValue) / Val(tTCP.EditValue)), 2)
                Else
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = String.Format("Salida de Caja - Ingreso a Bancos, Documento: '{0}', Beneficiario: '{1}' y Referencia 0 '{2}'",
                                                              objeDocumentos.IdDocumento, tBeneficiario.Text, teReferencia.Text)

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
                    objeDocumentosD.HaberC = Math.Round((Val(teMontoPagarD.EditValue) * Val(tTCP.EditValue)), 2)
                    objeDocumentosD.HaberU = Val(teMontoPagarD.EditValue)
                End If

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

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

                objnFG.EjecutarComando(String.Format("Execute [spcaSalidasBancos] {0},0,{1},'{2}','{3}','{4}',{5},{6},'{7}',{8},'{9}','{10}','{11}',{12},{13},{14},{15},{16},{17},0,0,0,'{18}'",
                                                     IdEmpresa,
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
                                       Val(teMontoOriginalC.EditValue),
                                       Val(teMontoOriginalD.EditValue),
                                       Val(tTC.EditValue),
                                       Val(tTCP.EditValue),
                                       Val(teMontoPagarC.EditValue),
                                       Val(teMontoPagarD.EditValue),
                                       Usuario))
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

    Private Sub gvRegistros_CellValueChanged(sender As Object, e As CellValueChangedEventArgs)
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
        Dim dsi As New DataSet
        Dim SaldoInicial As Double = 0

        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            dsi = objnFG.Consultas(String.Format("  DECLARE @IdArqueoAnterior  INT,
                                                            @Moneda VARCHAR(10) = '{0}'
                                                    
                                                    SELECT @IdArqueoAnterior = COALESCE(MAX(cac.IdArqueo),0)
		                                            FROM caArqueoCaja AS cac
		                                            WHERE cac.id_empresa = {1} AND 
		                                            cac.IdCaja = {2} AND cac.Fecha < CONVERT(DATE,'{3}');
                                                    
                                                    If @Moneda = 'C$' And @IdArqueoAnterior = 0
                                                    Begin
                                                        SELECT COALESCE(SUM(ccdac.Valor),0) 
						                                FROM caCajasDetalleAperturaCordobas AS ccdac
						                                WHERE ccdac.id_empresa = {1} AND ccdac.IdCaja = {2}
                                                    End
                                                    Else If @Moneda = 'C$' And @IdArqueoAnterior > 0
                                                    Begin
                                                        SELECT COALESCE(SUM(cac.[Saldo Inicial Cordobas] /*+ 
                                                                            cac.[Sobrante Efectivo Cordobas] +
                                                                            cac.[Faltante Efectivo Cordobas]*/),0) +
                                                                COALESCE((SELECT SUM(cac2.[Sobrante Efectivo Cordobas]) +
							                                                    SUM(cac2.[Faltante Efectivo Cordobas])
                                                                        FROM caArqueoCaja AS cac2
                                                                        WHERE cac2.id_empresa = {1} AND
                                                                        cac2.IdCaja = {2} AND cac2.IdArqueo <= @IdArqueoAnterior),0)
						                                FROM caArqueoCaja AS cac
						                                WHERE cac.id_empresa = {1} AND 
						                                cac.IdCaja = {2} AND cac.IdArqueo = @IdArqueoAnterior
                                                    End
                                                    Else If @Moneda = 'USD$' And @IdArqueoAnterior = 0
                                                    Begin
                                                        SELECT COALESCE(SUM(ccdad.Valor),0) 
						                                FROM caCajasDetalleAperturaDolares AS ccdad
						                                WHERE ccdad.id_empresa = {1} AND ccdad.IdCaja = {2}
                                                    End
                                                    Else If @Moneda = 'USD$' And @IdArqueoAnterior > 0
                                                    Begin
                                                        SELECT COALESCE(SUM(cac.[Saldo Inicial Dolares] /*+
                                                                            cac.[Sobrante Efectivo Dolares] + 
                                                                            cac.[Faltante Efectivo Dolares]*/),0)  +
                                                               COALESCE((SELECT SUM(cac2.[Sobrante Efectivo Dolares]) +
							                                                    SUM(cac2.[Faltante Efectivo Dolares])
                                                                        FROM caArqueoCaja AS cac2
                                                                        WHERE cac2.id_empresa = {1} AND
                                                                        cac2.IdCaja = {2} AND cac2.IdArqueo <= @IdArqueoAnterior),0)
						                                FROM caArqueoCaja AS cac
						                                WHERE cac.id_empresa = {1} AND 
						                                cac.IdCaja = {2} AND cac.IdArqueo = @IdArqueoAnterior
                                                    End
                                                    ", glueCaja.GetSelectedDataRow("Moneda"),
                                                       IdEmpresa,
                                                       glueCaja.EditValue,
                                                       Format(deFecha.EditValue, "yyyy/MM/dd")), "SaldoInicial")

            If dsi.Tables(0).Rows.Count > 0 Then
                SaldoInicial = dsi.Tables(0).Rows(0).Item(0)
            Else
                SaldoInicial = 0
            End If

            objnFG.ConsultaEspecial(dsm, String.Format("SELECT	SUM(crfp.[Valor Cordobas]) + 
		                                                        COALESCE((
			                                                        SELECT SUM(crfp2.[Valor Cordobas]) 
			                                                        FROM caROCDetalleFormaPago AS crfp2
                                                                    INNER JOIN caFormasPago AS cfp ON 
				                                                        cfp.id_empresa = crfp2.id_empresa AND 
				                                                        cfp.IdFormaPago = crfp2.IdFormaPago
			                                                        INNER JOIN caROC AS cr2 ON 
				                                                        cr2.id_empresa = crfp2.id_empresa AND 
				                                                        cr2.IdROC = crfp2.IdROC AND 
				                                                        cr2.ROC = crfp2.ROC
			                                                        WHERE crfp2.id_empresa = crfp.id_empresa AND 
			                                                        crfp2.[Id Caja] = crfp.[Id Caja] AND 
                                                                    cfp.Efectivo = 1 AND crfp2.Moneda = 'C$' AND 
			                                                        cr2.Fecha <= '{4}' AND cr2.IdArqueo > 0
		                                                        ),0) -
		                                                        COALESCE((
			                                                        SELECT SUM(csb.[Monto Pagado C$])
			                                                        FROM caSalidasBancos AS csb
			                                                        WHERE csb.id_empresa = crfp.id_empresa AND 
			                                                        csb.IdCaja = crfp.[Id Caja] AND 
			                                                        csb.Fecha <= '{4}'	
		                                                        ),0) +
                                                                COALESCE((
			                                                        SELECT cac.[Sobrante Efectivo Cordobas]
			                                                        FROM caArqueoCaja AS cac
			                                                        WHERE cac.id_empresa = crfp.id_empresa AND 
			                                                        cac.IdCaja = crfp.[Id Caja] AND 
			                                                        cac.Fecha = Convert(Date,'{4}')	
		                                                        ),0) +
                                                                COALESCE((
			                                                        SELECT cac.[Faltante Efectivo Cordobas]
			                                                        FROM caArqueoCaja AS cac
			                                                        WHERE cac.id_empresa = crfp.id_empresa AND 
			                                                        cac.IdCaja = crfp.[Id Caja] AND 
			                                                        cac.Fecha = Convert(Date,'{4}') AND
                                                                    cac.IdAsientoContable <> ''	
		                                                        ),0)  -
                                                                COALESCE((
			                                                        SELECT CASE WHEN crfp.Moneda = 'C$'
				                                                        THEN SUM(crm.[Monto Origen C$])
				                                                        ELSE SUM(crm.[Monto Origen USD$])
			                                                        END
			                                                        FROM caROCConversionMoneda AS crm
			                                                        WHERE crm.id_empresa = crfp.id_empresa AND 
			                                                        crm.IdCajaOrigen = crfp.[Id Caja] AND 
			                                                        crm.Fecha <= Convert(Date,'{4}') AND
                                                                    crm.IdAsientoContable <> ''	
		                                                        ),0) +
                                                                COALESCE((
			                                                        SELECT CASE WHEN crfp.Moneda = 'C$'
				                                                        THEN SUM(crm.[Monto Origen C$])
				                                                        ELSE SUM(crm.[Monto Origen USD$])
			                                                        END
			                                                        FROM caROCConversionMoneda AS crm
			                                                        WHERE crm.id_empresa = crfp.id_empresa AND 
			                                                        crm.IdCajaDestino = crfp.[Id Caja] AND 
			                                                        crm.Fecha <= Convert(Date,'{4}') AND
                                                                    crm.IdAsientoContable <> ''	
		                                                        ),0),
		                                                        SUM(crfp.[Valor Dolares]) + 
		                                                        COALESCE((
			                                                        SELECT SUM(crfp2.[Valor Cordobas]) 
			                                                        FROM caROCDetalleFormaPago AS crfp2
			                                                        INNER JOIN caROC AS cr2 ON 
				                                                        cr2.id_empresa = crfp2.id_empresa AND 
				                                                        cr2.IdROC = crfp2.IdROC AND 
				                                                        cr2.ROC = crfp2.ROC
			                                                        WHERE crfp2.id_empresa = crfp.id_empresa AND 
			                                                        crfp2.[Id Caja] = crfp.[Id Caja] AND 
                                                                    --crfp2.IdROC = crfp.IdROC AND 
			                                                        crfp2.IdFormaPago = 7 AND crfp2.Moneda = 'USD$' AND 
			                                                        cr2.Fecha <= '{4}' AND cr2.IdArqueo > 0
			
		                                                        ),0) -
		                                                        COALESCE((
			                                                        SELECT SUM(csb.[Monto Pagado USD$])
			                                                        FROM caSalidasBancos AS csb
			                                                        WHERE csb.id_empresa = crfp.id_empresa AND 
			                                                        csb.IdCaja = crfp.[Id Caja] AND 
			                                                        csb.Fecha <= '{4}'	
		                                                        ),0) +
                                                                COALESCE((
			                                                        SELECT cac.[Sobrante Efectivo Dolares]
			                                                        FROM caArqueoCaja AS cac
			                                                        WHERE cac.id_empresa = crfp.id_empresa AND 
			                                                        cac.IdCaja = crfp.[Id Caja] AND 
			                                                        cac.Fecha = Convert(Date,'{4}')	
		                                                        ),0) +
                                                                COALESCE((
			                                                        SELECT cac.[Faltante Efectivo Dolares]
			                                                        FROM caArqueoCaja AS cac
			                                                        WHERE cac.id_empresa = crfp.id_empresa AND 
			                                                        cac.IdCaja = crfp.[Id Caja] AND 
			                                                        cac.Fecha = Convert(Date,'{4}') AND
                                                                    cac.IdAsientoContable <> ''	
		                                                        ),0) -
                                                                COALESCE((
			                                                        SELECT CASE WHEN crfp.Moneda = 'C$'
				                                                        THEN SUM(crm.[Monto Origen C$])
				                                                        ELSE SUM(crm.[Monto Origen USD$])
			                                                        END
			                                                        FROM caROCConversionMoneda AS crm
			                                                        WHERE crm.id_empresa = crfp.id_empresa AND 
			                                                        crm.IdCajaOrigen = crfp.[Id Caja] AND 
			                                                        crm.Fecha <= Convert(Date,'{4}') AND
                                                                    crm.IdAsientoContable <> ''	
		                                                        ),0) +
                                                                COALESCE((
			                                                        SELECT CASE WHEN crfp.Moneda = 'C$'
				                                                        THEN SUM(crm.[Monto Origen C$])
				                                                        ELSE SUM(crm.[Monto Origen USD$])
			                                                        END
			                                                        FROM caROCConversionMoneda AS crm
			                                                        WHERE crm.id_empresa = crfp.id_empresa AND 
			                                                        crm.IdCajaDestino = crfp.[Id Caja] AND 
			                                                        crm.Fecha <= Convert(Date,'{4}') AND
                                                                    crm.IdAsientoContable <> ''	
		                                                        ),0)
                                                        FROM caROCDetalleFormaPago AS crfp
                                                        INNER JOIN caFormasPago AS cfp ON 
	                                                        cfp.id_empresa = crfp.id_empresa AND 
	                                                        cfp.IdFormaPago = crfp.IdFormaPago
                                                        INNER JOIN caROC AS cr ON 
	                                                        cr.id_empresa = crfp.id_empresa AND 
	                                                        cr.IdROC = crfp.IdROC AND 
	                                                        cr.ROC = crfp.ROC
                                                        WHERE crfp.id_empresa = {0} AND 
                                                        crfp.[Id Caja] = {1} And 
                                                        crfp.Moneda = '{3}' AND
                                                        cr.Fecha <= '{4}' AND cfp.Efectivo = 1
                                                        GROUP BY crfp.id_empresa,crfp.[Id Caja],crfp.Moneda;", IdEmpresa,
                                                                        glueCaja.EditValue,
                                                                        glueFormaPago.EditValue,
                                                                        glueCaja.GetSelectedDataRow("Moneda"),
                                                                        Format(deFecha.EditValue, "yyyy/MM/dd")), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                    teMontoOriginalC.EditValue = dsm.Tables(0).Rows(0).Item(0) + SaldoInicial
                    teMontoOriginalD.EditValue = Math.Round((dsm.Tables(0).Rows(0).Item(0) / Val(tTCP.EditValue)), 2) + Math.Round((SaldoInicial / Val(tTCP.EditValue)), 2)
                Else
                    teMontoOriginalC.EditValue = Math.Round((dsm.Tables(0).Rows(0).Item(1) * Val(tTCP.EditValue)), 2) + Math.Round((SaldoInicial * Val(tTCP.EditValue)), 2)
                    teMontoOriginalD.EditValue = dsm.Tables(0).Rows(0).Item(1) + SaldoInicial
                End If

                If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                    teMontoPagarC.Properties.ReadOnly = False
                    teMontoPagarD.Properties.ReadOnly = True
                    teMontoPagarC.Select()
                Else
                    teMontoPagarC.Properties.ReadOnly = True
                    teMontoPagarD.Properties.ReadOnly = False
                    teMontoPagarD.Select()
                End If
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
            'Dim ds As New DataSet

            'ds = objnFG.Consultas(String.Format("   Select COALESCE(Max(CONVERT(DATE,Fecha)),'') 
            '                                        From caArqueoCaja Where id_empresa = {0} And 
            '                                        IdCaja = {1} And Finalizado = 1", IdEmpresa,
            '                                                                          glueCaja.EditValue), "FMA")
            'If Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd") = "1900-01-01" Then
            '    MsgBox("No se pueden obtener valores pues no existe ningún Arqueo Finalizado, por favor verifique", vbOKOnly, "Advertencia")
            '    Exit Sub
            'Else
            '    If Format(deFecha.EditValue, "yyyy/MM/dd") > Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd") Then
            '        MsgBox("La Fecha seleccionada para la Salida de Efectivo es mayor que la Fecha del último Arqueo Finalizado, por favor verifique", vbOKOnly, "Advertencia")
            '        deFecha.Select()
            '        Exit Sub
            '    End If
            'End If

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
            CP = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Private Sub sbMarcarTodo_Click(sender As Object, e As EventArgs)
    '    Try
    '        For i = 0 To gvRegistros.DataRowCount - 1
    '            If gvRegistros.GetRowCellValue(i, "Monto C$") > 0 And gvRegistros.GetRowCellValue(i, "Monto USD$") > 0 Then
    '                CP = True
    '                If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
    '                    gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "Monto C$"))
    '                    gvRegistros.SetRowCellValue(i, "A Pagar USD$", Math.Round((gvRegistros.GetRowCellValue(i, "Monto C$") / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero))
    '                Else
    '                    gvRegistros.SetRowCellValue(i, "A Pagar USD$", gvRegistros.GetRowCellValue(i, "Monto USD$"))
    '                    gvRegistros.SetRowCellValue(i, "A Pagar C$", Math.Round((gvRegistros.GetRowCellValue(i, "Monto USD$") * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero))
    '                End If
    '            End If
    '        Next i
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    'Private Sub sbDesmarcarTodo_Click(sender As Object, e As EventArgs)
    '    Try
    '        For i = 0 To gvRegistros.DataRowCount - 1
    '            If gvRegistros.GetRowCellValue(i, "Monto C$") > 0 And gvRegistros.GetRowCellValue(i, "Monto USD$") > 0 Then
    '                CP = False
    '                gvRegistros.SetRowCellValue(i, "A Pagar C$", 0)
    '                gvRegistros.SetRowCellValue(i, "A Pagar USD$", 0)
    '            End If
    '        Next i
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Sub gvRegistros_DoubleClick(sender As Object, e As EventArgs)

    End Sub

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRetencion_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub teMontoPagarC_EditValueChanged(sender As Object, e As EventArgs) Handles teMontoPagarC.EditValueChanged
        If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
            teMontoPagarD.EditValue = Math.Round((teMontoPagarC.EditValue / Val(tTCP.EditValue)), 2)
        End If
    End Sub

    Private Sub teMontoPagarD_EditValueChanged(sender As Object, e As EventArgs) Handles teMontoPagarD.EditValueChanged
        If glueCaja.GetSelectedDataRow("Moneda") = "USD$" Then
            teMontoPagarC.EditValue = Math.Round((teMontoPagarD.EditValue * Val(tTCP.EditValue)), 2)
        End If
    End Sub
End Class