Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors

Partial Public Class xfcaSelectFacturasPagarRet
    Dim objnROCRet As New ncaROCRetenciones
    Dim objeROCRet As New ecaROCRetenciones
    Dim objeFaFP As New efaPagoFactura
    Dim objnFaFP As New nfaPagoFactura
    Dim objnFG As New nFuncionesGenerales
    Dim columnaModificada As String

    Public sIdDoc As String
    Public MonedaROC As String
    Public Descripcion As String

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Q1.IdCliente, 
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.[Cuenta Contable] As [Cuenta x Cobrar],
                                                        Q2.Descripcion 
                                                From faClientes As Q1 
                                                Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
            gluevCliente.Columns.Clear()
            glueCliente.Properties.DataSource = ds.Tables(0)
            glueCliente.Properties.ValueMember = "IdCliente"
            glueCliente.Properties.DisplayMember = "Razon Social"
            gluevCliente.OptionsView.ColumnAutoWidth = False
            gluevCliente.BestFitColumns()
            glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja], 
                                                        Q1.[Fecha Apertura], 
                                                        Q1.Usuario, 
                                                        Q1.IdPuntoVenta, 
                                                        Q3.Ubicacion, 
                                                        Q1.[Tipo Caja], 
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion, 
                                                        Q1.Moneda 
                                                From caCajas As Q1 
                                                Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Inner Join faPuntoVenta As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdPuntoVenta = Q3.IdPuntoVenta
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0", IdEmpresa), "Cajas")
            gluevCaja.Columns.Clear()
            glueCaja.Properties.DataSource = ds.Tables(0)
            glueCaja.Properties.ValueMember = "Id Caja"
            glueCaja.Properties.DisplayMember = "Usuario"
            gluevCaja.OptionsView.ColumnAutoWidth = False
            gluevCaja.BestFitColumns()
            glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdFormaPago, Descripcion From caFormasPago 
                                                 Where id_empresa = {0} And Moneda = '{1}'", IdEmpresa, MonedaROC), "FormasPago")
            gluevFormaPago.Columns.Clear()
            glueFormaPago.Properties.DataSource = ds.Tables(0)
            glueFormaPago.Properties.ValueMember = "IdFormaPago"
            glueFormaPago.Properties.DisplayMember = "Descripcion"
            gluevFormaPago.OptionsView.ColumnAutoWidth = False
            gluevFormaPago.BestFitColumns()
            glueFormaPago.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdRetencion,
                                                        CodigoDGI,
                                                        Descripcion,
                                                        Porcentaje,
                                                        [Monto Minimo] 
                                                From faRetenciones 
                                                Where id_empresa = {0} And Efectuadas = 1", IdEmpresa), "Ret")
            gluevRet.Columns.Clear()
            gluevRet.OptionsView.ColumnAutoWidth = False
            glueRet.Properties.DataSource = ds.Tables(0)
            glueRet.Properties.ValueMember = "IdRetencion"
            glueRet.Properties.DisplayMember = "Descripcion"
            gluevRet.OptionsView.ColumnAutoWidth = False
            gluevRet.BestFitColumns()
            glueRet.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        glueCliente.EditValue = String.Empty
        glueFormaPago.EditValue = String.Empty
        glueCaja.EditValue = String.Empty
        tTCP.EditValue = "0.0000"
        tTC.EditValue = "0.0000"
        'ceME.Checked = False
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        GroupControl2.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
    End Sub

    Private Sub xfcaSelectFacturasPagarRet_Load(sender As Object, e As EventArgs) Handles Me.Load
        Limpiar()
        CargarAuxiliares()
        glueCaja.EditValue = IdCaja
        deFecha.EditValue = FechaROC
        glueCliente.EditValue = IdCliente
        glueFormaPago.EditValue = IdFormaPago
        tROC.Text = NoROC
        teIdROC.EditValue = IdROC
        'tTCP.EditValue = TasaCambioParalelo
        glueCaja.Properties.ReadOnly = True
        glueCliente.Properties.ReadOnly = True
        glueFormaPago.Properties.ReadOnly = True
        tROC.ReadOnly = True

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueFormaPago.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueRet.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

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

    Private Function Validar() As Boolean
        Validar = True
        If glueCliente.EditValue = -1 Then
            MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueCliente.Focus()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tTC.Focus()
        ElseIf Not ValidarDetallePagado() Then
            MsgBox("Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", vbOKOnly, "Error")
            Validar = False
            tTCP.Focus()
        ElseIf teReferencia.EditValue = "" Or teReferencia.EditValue = vbNullString Then
            MsgBox("Debe digitar la Referencia o Documento Oficial por la Retención Aplicada", vbOKOnly, "Advertencia")
            Validar = False
            teReferencia.Focus()
        ElseIf glueRet.EditValue = -1 Then
            MsgBox("Debe Seleccionar la Retención que se Aplicará al ROC para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueRet.Focus()
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Guardar"
                    If Validar() Then
                        IdCliente = glueCliente.EditValue
                        IdFormaPago = glueFormaPago.EditValue
                        IdCaja = glueCaja.EditValue
                        TipoROC = "ROC"
                        NoROC = tROC.EditValue
                        If GrabarCheque() Then
                            MsgBox("Operación Realizada con Exito, el ROC Generado es: " & IdROC, vbOKOnly, "Felicidades")
                            Me.Close()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    CerrarFormulario = False
                    Me.Close()
                Case "Actualizar"
                    CargarAuxiliares()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCliente_EditValueChanged(sender As Object, e As EventArgs) Handles glueCliente.EditValueChanged
        Dim dsm As New DataSet

        Try
            If glueCliente.EditValue.ToString <> "" Then
                gcRegistros.DataSource = Nothing
                gvRegistros.Columns.Clear()
                objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                            UPDATE faFacturas 
                                                            Set 
                                                                [Total Factura Pagada] = 0, 
                                                                [Total Factura USD Pagada] = 0 
                                                            Where id_empresa = {0} And [Total Factura Pagada] Is NULL;

                                                            UPDATE faFacturas 
                                                            Set 
                                                                [Total Factura USD Pagada] = 0 
                                                            Where id_empresa = {0} And [Total Factura USD Pagada] Is NULL;

                                                            UPDATE faFacturas
                                                            SET
                                                                Pagada = 1
                                                            WHERE id_empresa = {0} And [Total Factura] <= [Total Factura Pagada]
                                                            And Moneda = 'Cordobas'

                                                            UPDATE faFacturas
                                                            SET
                                                                Pagada = 1
                                                            WHERE id_empresa = {0} And [Total Factura USD] <= [Total Factura USD Pagada]
                                                            And Moneda = 'Dolares'

                                                            Select Q1.IdFactura,
                                                                   Q1.NoFactura,
                                                                   Q1.[Dias Credito] As [Dias C],
                                                                   Q1.[Fecha],
                                                                   Q1.Descripcion,
                                                                   Q1.Moneda,
                                                                   Q1.[Total Factura],
                                                                   (Q1.[Total Factura] - Q1.[Total Factura Pagada]) As [Saldo Cordobas],
                                                                   Q1.[Total Factura USD],
                                                                   (Q1.[Total Factura USD] - Q1.[Total Factura USD Pagada]) As [Saldo Dolares],
                                                                   0.0000 As [A Pagar C$], 
                                                                   0.0000 As [A Pagar USD$]
                                                           From faFacturas As Q1 
                                                           Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q2.id_empresa = Q1.id_empresa
                                                           Where Q1.id_empresa = {0} And Q1.IdCliente = {1} And Q1.Pagada = 0 And Q1.Anulada = 0 And Q1.Contabilizada = 1
                                                           And Q1.Fecha <= CONVERT(Date,'{2}') Order By Q1.Fecha", IdEmpresa, glueCliente.EditValue, String.Format(Microsoft.VisualBasic.Left(deFecha.EditValue.ToString, 10), "yyyy/MM/dd")), "Facturas")
                If dsm.Tables("Facturas").Rows.Count > 0 Then
                    gcRegistros.DataSource = dsm.Tables("Facturas")
                    gvRegistros.OptionsView.ColumnAutoWidth = False

                    gvRegistros.Columns("IdFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("IdFactura").Width = 70
                    gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("NoFactura").Width = 70
                    gvRegistros.Columns("Dias C").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Dias C").Width = 40
                    gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Fecha").Width = 70
                    gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Descripcion").Width = 200
                    gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Moneda").Width = 60
                    gvRegistros.Columns("Total Factura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Total Factura").Width = 90
                    gvRegistros.Columns("Total Factura USD").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Total Factura USD").Width = 90
                    gvRegistros.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Saldo Cordobas").Width = 90
                    gvRegistros.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Saldo Dolares").Width = 90

                    ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualC.Mask.EditMask = "n2"
                    ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualC.DisplayFormat.FormatString = "n2"

                    ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualD.DisplayFormat.FormatString = "n2"
                    ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualD.Mask.EditMask = "n2"

                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90

                    gvRegistros.GroupSummary.Add()
                    gvRegistros.Columns.Item("Total Factura").Summary.Add(Data.SummaryItemType.Sum, "Total Factura", "{0:n2}")
                    gvRegistros.Columns.Item("Total Factura USD").Summary.Add(Data.SummaryItemType.Sum, "Total Factura USD", "{0:n2}")
                    gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                    gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                    gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                    gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
                    'sbAceptar.Enabled = True
                Else
                    MsgBox("No hay registros de Facturas para el Cliente: " & glueCliente.GetSelectedDataRow("Razon Social"), vbOKOnly, "Advertencia")
                    'sbAceptar.Enabled = False
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvRegistros.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)

            Dim cMoneda As GridColumn = Vista.Columns("Moneda")
            Dim cSaldoPagarC As GridColumn = Vista.Columns("A Pagar C$")
            Dim cSaldoPagarD As GridColumn = Vista.Columns("A Pagar USD$")
            Dim cSaldoC As GridColumn = Vista.Columns("Saldo Cordobas")
            Dim cSaldoD As GridColumn = Vista.Columns("Saldo Dolares")

            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vSaldoPagarC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarC), Double)
            Dim vSaldoPagarD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarD), Double)
            Dim vSaldoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoC), Double)
            Dim vSaldoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoD), Double)

            Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.EditValue))

            If columnaModificada = "A Pagar USD$" Then
                If vMoneda = "Cordobas" Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarD, "No se puede modificar esta columna por la moneda origen de la factura, por favor verifique")
                Else
                    Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", Math.Round((vSaldoPagarD * Val(tTCP.EditValue)), 4))
                End If

                If vMoneda = "Cordobas" And Math.Round((vSaldoPagarD * Val(tTCP.EditValue)), 4) > vSaldoC Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "El valor a pagar digitado en CORDOBAS es mayor que el Saldo pendiente por pagar, por favor verifique")
                End If
            ElseIf columnaModificada = "A Pagar C$" Then
                If vMoneda = "Dolares" Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "No se puede modificar esta columna por la moneda origen de la factura, por favor verifique")
                Else
                    Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", Math.Round((vSaldoPagarC / Val(tTCP.EditValue)), 4))
                End If

                If vMoneda = "Dolares" And Math.Round((vSaldoPagarC / Val(tTCP.EditValue)), 4) > vSaldoD Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarD, "El valor a pagar digitado en DOLARES es mayor que el Saldo pendiente por pagar, por favor verifique")
                End If
            End If

            If vMoneda = "Dolares" And vSaldoPagarD > vSaldoD Then
                e.Valid = False
                Vista.SetColumnError(cSaldoPagarD, "El valor a pagar digitado en DOLARES es mayor que el Saldo pendiente por pagar, por favor verifique")
            ElseIf vMoneda = "Cordobas" And vSaldoPagarC > vSaldoC Then
                e.Valid = False
                Vista.SetColumnError(cSaldoPagarC, "El valor a pagar digitado en CORDOBAS es mayor que el Saldo pendiente por pagar, por favor verifique")
            End If

            If Tasa = 0 Then
                e.Valid = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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

    Private Function GrabarCheque() As Boolean
        Dim TotalCordobas As Double = 0 'gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        Dim TotalDolares As Double = 0 'gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim IdPago As Integer = 0

        If tTC.EditValue = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf glueRet.EditValue = -1 Or glueRet.EditValue = 0 Then
            MsgBox("Debe seleccionar la Retención que se aplicará al ROC para poder continuar", vbOKOnly, "Advertencia")
            Return False
        Else
            Try
                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then

                        objeFaFP.IdEmpresa = IdEmpresa
                        objeFaFP.IdPago = 0
                        objeFaFP.IdFactura = gvRegistros.GetRowCellValue(i, "IdFactura")
                        objeFaFP.NoFactura = gvRegistros.GetRowCellValue(i, "NoFactura")
                        objeFaFP.ROC = tROC.EditValue
                        objeFaFP.IdRetencion = glueRet.EditValue
                        objeFaFP.IdCliente = glueCliente.EditValue
                        objeFaFP.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")) 'Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeFaFP.TipoPago = "Retención ROC"
                        objeFaFP.Referencia = teReferencia.EditValue
                        objeFaFP.Moneda = IIf(gvRegistros.GetRowCellValue(i, "Moneda") = "Dolares", "USD$", "C$") 'objeROCRet.Moneda
                        objeFaFP.TasaCambio = Val(tTC.EditValue)
                        objeFaFP.TasaCambioParalelo = Val(tTCP.EditValue)
                        objeFaFP.ValorCordobas = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                        objeFaFP.ValorDolares = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                        objeFaFP.Uc = Usuario

                        objnFaFP.spFacturasPago(objeFaFP)

                        If gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas" Then
                            'TotalCordobas = TotalCordobas + gvRegistros.GetRowCellValue(i, "A Pagar C$")

                            objeROCRet.IdEmpresa = IdEmpresa
                            objeROCRet.IdROC = IIf(teIdROC.Text = String.Empty, 0, Val(teIdROC.EditValue))
                            objeROCRet.ROC = tROC.EditValue
                            objeROCRet.IdRetencion = glueRet.EditValue
                            objeROCRet.IdFactura = gvRegistros.GetRowCellValue(i, "IdFactura")
                            objeROCRet.IdPago = objeFaFP.IdPago
                            objeROCRet.Moneda = "C$" 'IIf(ceME.Checked, "USD$", "C$")
                            objeROCRet.Referencia = teReferencia.EditValue
                            objeROCRet.MontoC = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                            objeROCRet.MontoD = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero)
                            objeROCRet.TasaCambio = Val(tTC.EditValue)
                            objeROCRet.TasaCambioParalelo = Val(tTCP.EditValue)
                            objeROCRet.Uc = Usuario
                            objeROCRet.Um = Usuario
                            objnROCRet.spcaROCRetenciones(objeROCRet)
                        Else
                            'TotalDolares = TotalDolares + gvRegistros.GetRowCellValue(i, "A Pagar USD$")

                            objeROCRet.IdEmpresa = IdEmpresa
                            objeROCRet.IdROC = IIf(teIdROC.Text = String.Empty, 0, Val(teIdROC.EditValue))
                            objeROCRet.ROC = tROC.EditValue
                            objeROCRet.IdRetencion = glueRet.EditValue
                            objeROCRet.IdFactura = gvRegistros.GetRowCellValue(i, "IdFactura")
                            objeROCRet.IdPago = objeFaFP.IdPago
                            objeROCRet.Moneda = "USD$" 'IIf(ceME.Checked, "USD$", "C$")
                            objeROCRet.Referencia = teReferencia.EditValue
                            objeROCRet.MontoC = Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)), 2)
                            objeROCRet.MontoD = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                            objeROCRet.TasaCambio = Val(tTC.EditValue)
                            objeROCRet.TasaCambioParalelo = Val(tTCP.EditValue)
                            objeROCRet.Uc = Usuario
                            objeROCRet.Um = Usuario
                            objnROCRet.spcaROCRetenciones(objeROCRet)
                        End If

                    End If
                Next i

                TasaCambioParalelo = Val(tTCP.EditValue)

                Return True
            Catch ex As Exception
                MsgBox(ex.Message)
                Return False
            End Try
        End If
    End Function

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = BuscarTC()
    End Sub

    Private Sub gvRegistros_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvRegistros.CellValueChanged
        Try
            If Val(tTCP.EditValue) <= 0 Then
                MsgBox("No se puede Actualizar el Pago porque no hay Tasa de Cambio Paralelo, por favor verifique para continuar", vbOKOnly, "Error")
                tTCP.Focus()
                Return
            End If
            If e.Column.FieldName.ToString = "A Pagar C$" Then
                columnaModificada = "A Pagar C$"
            ElseIf e.Column.FieldName.ToString = "A Pagar USD$" Then
                columnaModificada = "A Pagar USD$"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvRegistros.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub glueCaja_Popup(sender As Object, e As EventArgs) Handles glueCaja.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs) Handles glueCliente.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueFormaPago_Popup(sender As Object, e As EventArgs) Handles glueFormaPago.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRet_Popup(sender As Object, e As EventArgs) Handles glueRet.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gvRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gvRegistros.DoubleClick
        'Try
        '    Dim ds As New DataSet
        '    Dim ValorRetencion As Double = 0

        '    Dim ea As DXMouseEventArgs = TryCast(e, DXMouseEventArgs)
        '    Dim view As GridView = TryCast(sender, GridView)
        '    Dim info As GridHitInfo = view.CalcHitInfo(ea.Location)
        '    If info.InRow OrElse info.InRowCell Then
        '        Dim colCaption As String = If(info.Column Is Nothing, "N/A", info.Column.GetCaption())

        '        If glueRet.EditValue = -1 Then
        '            MsgBox("Para Calcular la Retención debe primero seleccionar la retención que se Aplicará", vbOKOnly, "Advertencia")
        '            Exit Sub
        '        End If

        '        Select Case colCaption
        '            Case "A Pagar C$"
        '                If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then

        '                    ds = objnFG.Consultas(String.Format("SELECT	Coalesce(Sum(fd.[Total Factura]),0),
        '                                                                Coalesce(Sum(fd.[Total Factura]),0) - 
        '                                                       Coalesce(Sum(fd.[IVA]),0) 
        '                                                        FROM faFacturasDetalle AS fd
        '                                                        WHERE fd.id_empresa = {0} AND fd.IdFactura = '{1}';",
        '                                                        IdEmpresa,
        '                                                        gvRegistros.GetFocusedRowCellValue("IdFactura")), "Retenciones")
        '                    MessageBox.Show(String.Format("Valor de la Factura (C$) a Aplicar la Retención: {0}", ds.Tables(0).Rows(0).Item(0)))
        '                    ValorRetencion = ds.Tables(0).Rows(0).Item(1) * (Val(glueRet.GetSelectedDataRow("Porcentaje") / 100))
        '                    gvRegistros.SetFocusedRowCellValue("A Pagar C$", ValorRetencion)
        '                End If
        '            Case "A Pagar USD$"
        '                If gvRegistros.GetFocusedRowCellValue("Moneda") = "Dolares" Then
        '                    ds = objnFG.Consultas(String.Format("SELECT	Coalesce(Sum(fd.[Total Factura]),0),
        '                                                                Coalesce(Sum(fd.[Total Factura USD$]),0) - 
        '                                                       Coalesce(Sum(fd.[IVA USD$]),0) 
        '                                                        FROM faFacturasDetalle AS fd
        '                                                        WHERE fd.id_empresa = {0} AND fd.IdFactura = '{1}';",
        '                                                        IdEmpresa,
        '                                                        gvRegistros.GetFocusedRowCellValue("IdFactura")), "Retenciones")
        '                    MessageBox.Show(String.Format("Valor de la Factura (USD$) a Aplicar la Retención: {0}", ds.Tables(0).Rows(0).Item(0)))
        '                    ValorRetencion = ds.Tables(0).Rows(0).Item(1) * (Val(glueRet.GetSelectedDataRow("Porcentaje") / 100))
        '                    gvRegistros.SetFocusedRowCellValue("A Pagar USD$", ValorRetencion)
        '                End If
        '            Case Else
        '                Exit Sub
        '        End Select
        '    End If

        '    ds = Nothing
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub
End Class









































