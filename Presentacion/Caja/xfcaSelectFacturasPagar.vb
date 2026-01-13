Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors

Partial Public Class xfcaSelectFacturasPagar
    Dim objeROC As New ecaROC
    Dim ObjnROC As New ncaROC
    Dim objeFaFP As New efaPagoFactura
    Dim objnFaFP As New nfaPagoFactura
    Dim objnFG As New nFuncionesGenerales
    Dim columnaModificada As String

    Public sIdDoc As String
    Public MonedaROC As String
    Public Descripcion As String
    Public IdPV As Integer
    Public Editar As Boolean = False
    Public IdCC As Integer
    Dim fROC As New xfcaROC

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
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.[Cuenta Contable] = Q2.Cuenta
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
            gluevCliente.Columns.Clear()
            glueCliente.Properties.DataSource = ds.Tables(0)
            glueCliente.Properties.ValueMember = "IdCliente"
            glueCliente.Properties.DisplayMember = "Razon Social"
            gluevCliente.OptionsView.ColumnAutoWidth = False
            gluevCliente.BestFitColumns()
            glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Limpiar()
        glueCliente.EditValue = String.Empty
        teDolares.EditValue = "0.00"
        teCordobas.EditValue = "0.00"
        teDolares.EditValue = "0.00"
        tTCP.EditValue = "0.0000"
        tTC.EditValue = "0.0000"
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        GroupControl2.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
    End Sub

    Private Sub xfcaSelectFacturasPagar_Load(sender As Object, e As EventArgs) Handles Me.Load
        Limpiar()
        CargarAuxiliares()
        deFecha.EditValue = FechaROC
        glueCliente.EditValue = IdCliente
        teDolares.EditValue = "0.00" 'IdFormaPago
        tROC.Text = NoROC
        teIdROC.EditValue = IdROC
        glueCliente.Properties.ReadOnly = True
        tROC.ReadOnly = True

        With Me.glueCliente.Properties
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
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Guardar"

                    If Validar() Then
                        IdCliente = glueCliente.EditValue
                        IdFormaPago = 0 'teDolares.EditValue
                        IdCaja = 0 'glueCaja.EditValue
                        TipoROC = "ROC"
                        NoROC = tROC.EditValue
                        GrabarCheque()
                        MsgBox("Operación Realizada con Exito, el ROC Generado es: " & IdROC, vbOKOnly, "Felicidades")
                        fROC.tID.EditValue = teIdROC.EditValue
                        Me.Close()
                    End If
                Case "Regresar"
                    CerrarFormulario = False
                    Me.Close()
                Case "Editar"
                    If PermisoAdministrador Then
                        gvRegistros.OptionsBehavior.Editable = True
                        Editar = True
                    Else
                        MsgBox("No tiene permisos de Administrador para editar los pagos a estas facturas, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Case "Aplicar"
                    Dim dCordobas As Decimal = Val(teCordobas.EditValue)
                    Dim dDolares As Decimal = Val(teDolares.EditValue)

                    Editar = False

                    For i = 0 To gvRegistros.DataRowCount - 1
                        gvRegistros.SetRowCellValue(i, "A Pagar USD$", 0)
                        gvRegistros.SetRowCellValue(i, "A Pagar C$", 0)
                    Next

                    If dCordobas > 0 Then
                        For i = 0 To gvRegistros.DataRowCount - 1
                            If dCordobas > 0 Then
                                If (gvRegistros.GetRowCellValue(i, "Saldo Cordobas") - gvRegistros.GetRowCellValue(i, "A Pagar C$")) >= gvRegistros.GetRowCellValue(i, "A Pagar C$") Then
                                    If gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas" Then
                                        If (gvRegistros.GetRowCellValue(i, "Saldo Cordobas") - gvRegistros.GetRowCellValue(i, "A Pagar C$")) > dCordobas Then
                                            gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "A Pagar C$") + dCordobas)
                                            dCordobas = 0
                                        Else
                                            dCordobas = dCordobas - gvRegistros.GetRowCellValue(i, "Saldo Cordobas") - gvRegistros.GetRowCellValue(i, "A Pagar C$")
                                            'gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "Saldo Cordobas") + (dCordobas - gvRegistros.GetRowCellValue(i, "A Pagar C$")))
                                            gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "Saldo Cordobas"))
                                        End If
                                    Else
                                        If (gvRegistros.GetRowCellValue(i, "Saldo Dolares") - gvRegistros.GetRowCellValue(i, "A Pagar USD$")) >= Math.Round((dCordobas / Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero) Then
                                            gvRegistros.SetRowCellValue(i, "A Pagar USD$", gvRegistros.GetRowCellValue(i, "A Pagar USD$") + Math.Round((dCordobas / Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero))
                                            dCordobas = 0
                                        Else
                                            dCordobas = dCordobas - ((gvRegistros.GetRowCellValue(i, "Saldo Dolares") - gvRegistros.GetRowCellValue(i, "A Pagar USD$")) * Val(tTCP.EditValue))
                                            'gvRegistros.SetRowCellValue(i, "A Pagar USD$", gvRegistros.GetRowCellValue(i, "A Pagar USD$") + Math.Round((dCordobas / Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero) - gvRegistros.GetRowCellValue(i, "A Pagar USD$"))
                                            gvRegistros.SetRowCellValue(i, "A Pagar USD$", gvRegistros.GetRowCellValue(i, "Saldo Dolares"))
                                        End If
                                    End If
                                End If
                            End If
                        Next i
                    End If

                    If dDolares > 0 Then
                        For i = 0 To gvRegistros.DataRowCount - 1
                            If dDolares > 0 Then
                                If (gvRegistros.GetRowCellValue(i, "Saldo Dolares") - gvRegistros.GetRowCellValue(i, "A Pagar USD$")) >= gvRegistros.GetRowCellValue(i, "A Pagar USD$") Then
                                    If gvRegistros.GetRowCellValue(i, "Moneda") = "Dolares" Then
                                        If (gvRegistros.GetRowCellValue(i, "Saldo Dolares") - gvRegistros.GetRowCellValue(i, "A Pagar USD$")) >= dDolares Then
                                            gvRegistros.SetRowCellValue(i, "A Pagar USD$", gvRegistros.GetRowCellValue(i, "A Pagar USD$") + dDolares)
                                            dDolares = 0
                                        Else
                                            dDolares = dDolares - (gvRegistros.GetRowCellValue(i, "Saldo Dolares") - gvRegistros.GetRowCellValue(i, "A Pagar USD$"))
                                            'gvRegistros.SetRowCellValue(i, "A Pagar USD$", (gvRegistros.GetRowCellValue(i, "Saldo Dolares") - gvRegistros.GetRowCellValue(i, "A Pagar USD$")))
                                            gvRegistros.SetRowCellValue(i, "A Pagar USD$", (gvRegistros.GetRowCellValue(i, "Saldo Dolares")))
                                        End If
                                    Else
                                        If (gvRegistros.GetRowCellValue(i, "Saldo Cordobas") - gvRegistros.GetRowCellValue(i, "A Pagar C$")) >= Math.Round((dDolares * Val(tTCP.EditValue)), 2, MidpointRounding.AwayFromZero) Then
                                            gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "A Pagar C$") + Math.Round((dDolares * Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero))
                                            dDolares = 0
                                        Else
                                            dDolares = dDolares - (gvRegistros.GetRowCellValue(i, "A Pagar C$") - Math.Round((dCordobas * Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero))
                                            'gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "A Pagar C$") + (Math.Round((dCordobas * Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero) - gvRegistros.GetRowCellValue(i, "A Pagar USD$")))
                                            gvRegistros.SetRowCellValue(i, "A Pagar C$", gvRegistros.GetRowCellValue(i, "Saldo Cordobas"))
                                        End If
                                    End If
                                End If
                            End If
                        Next i
                    End If

                    For i = 0 To gvRegistros.DataRowCount - 1
                        If gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas" And gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 Then
                            gvRegistros.SetRowCellValue(i, "A Pagar USD$", Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar C$") / Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero))
                        Else
                            gvRegistros.SetRowCellValue(i, "A Pagar C$", Math.Round((gvRegistros.GetRowCellValue(i, "A Pagar USD$") * Val(tTCP.EditValue)), 6, MidpointRounding.AwayFromZero))
                        End If
                    Next
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCliente_EditValueChanged(sender As Object, e As EventArgs) Handles glueCliente.EditValueChanged
        Dim dsm As New DataSet
        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            If glueCliente.EditValue.ToString <> "" Then
                gcRegistros.DataSource = Nothing
                gvRegistros.Columns.Clear()
                objnFG.ConsultaEspecial(dsm, String.Format("
                    UPDATE faFacturas 
                    Set 
                        [Total Factura Pagada] = 0, 
                        [Total Factura USD Pagada] = 0 
                    Where id_empresa = {0} And [Total Factura Pagada] Is NULL
                    And IdCliente = {1};

                    UPDATE faFacturas 
                    Set 
                        [Total Factura USD Pagada] = 0 
                    Where id_empresa = {0} And [Total Factura USD Pagada] Is NULL
                    And IdCliente = {1};
                            
                    UPDATE ff
                    Set 
                        ff.[Total Factura Pagada] = COALESCE((
		                    SELECT SUM(ffp.[Valor Cordobas])
		                    FROM faFacturasPagos AS ffp
		                    WHERE ffp.id_empresa = ff.id_empresa AND
		                    ffp.IdFactura = ff.IdFactura AND
                            ffp.IdCliente = ff.IdCliente
                        ),0), 
                        ff.[Total Factura USD Pagada] = COALESCE((
		                    SELECT SUM(ffp.[Valor Dolares])
		                    FROM faFacturasPagos AS ffp
		                    WHERE ffp.id_empresa = ff.id_empresa AND 
		                    ffp.IdFactura = ff.IdFactura AND
                            ffp.IdCliente = ff.IdCliente	
                        ),0),
                        ff.Pagada = IIF(ff.[Total Factura] <= COALESCE((
		                                                        SELECT SUM(ffp.[Valor Cordobas])
		                                                        FROM faFacturasPagos AS ffp
		                                                        WHERE ffp.id_empresa = ff.id_empresa AND
		                                                        ffp.IdFactura = ff.IdFactura AND
                                                                ffp.IdCliente = ff.IdCliente
                                                            ),0),1,0)
                    FROM faFacturas AS ff 
                    Where ff.id_empresa = {0} AND ff.IdCliente = {1};

                    Select  Q1.IdFactura,
                            Q1.NoFactura,
                            Q1.[Dias Credito],
                            Q1.[Fecha],
                            Q1.Descripcion,
                            Q1.Moneda,
                            (Q1.[Total Factura] - Q1.[Total Factura Pagada]) As [Saldo Cordobas],
                            (Q1.[Total Factura USD] - Q1.[Total Factura USD Pagada]) As [Saldo Dolares],
                            0.0000 As [A Pagar C$], 
                            0.0000 As [A Pagar USD$]
                    From faFacturas As Q1 
                    Inner Join faClientes As Q2 On 
                        Q1.IdCliente = Q2.IdCliente And 
                        Q1.id_empresa = Q2.id_empresa
                    Where Q1.id_empresa = {0} And 
                    Q1.IdCliente = {1} And 
                    Q1.Anulada = 0 And 
                    Q1.Contabilizada = 1 And
                    (
                        (Q1.Credito = 0 And Q1.[Generado Caja] = 1 And (Q1.IdROC = '' Or Q1.IdROC IS NULL)) Or
                        (Q1.Credito = 1)
                    ) And
                    Q1.Fecha <= '{2}' AND 
                    (((Q1.[Total Factura] - Q1.[Total Factura Pagada]) > 0 AND Q1.Moneda = 'Cordobas') OR 
                    ((Q1.[Total Factura USD] - Q1.[Total Factura USD Pagada]) > 0 AND Q1.Moneda = 'Dolares')) 
                    Order By Q1.Fecha", IdEmpresa, glueCliente.EditValue, sFecha), "Facturas")
                If dsm.Tables("Facturas").Rows.Count > 0 Then
                    gcRegistros.DataSource = dsm.Tables("Facturas")
                    gvRegistros.OptionsView.ColumnAutoWidth = False

                    gvRegistros.Columns("IdFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("IdFactura").Width = 70
                    gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("NoFactura").Width = 70
                    gvRegistros.Columns("Dias Credito").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Dias Credito").Width = 70
                    gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Fecha").Width = 70
                    gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Descripcion").Width = 200
                    gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Moneda").Width = 60
                    gvRegistros.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Saldo Cordobas").Width = 90
                    gvRegistros.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Saldo Dolares").Width = 90

                    ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualC.Mask.EditMask = "n4"
                    ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualC.DisplayFormat.FormatString = "n4"

                    ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualD.DisplayFormat.FormatString = "n4"
                    ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualD.Mask.EditMask = "n4"

                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC
                    gvRegistros.Columns("A Pagar C$").Width = 90
                    gvRegistros.Columns("A Pagar C$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD
                    gvRegistros.Columns("A Pagar USD$").Width = 90

                    gvRegistros.GroupSummary.Add()
                    gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n4}")
                    gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n4}")
                    gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n4}")
                    gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n4}")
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

            If columnaModificada = "A Pagar USD$" And Editar Then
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
            ElseIf columnaModificada = "A Pagar C$" And Editar Then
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

    Private Sub GrabarCheque()
        Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim IdPago As Integer = 0
        Dim DosPuntos As Integer
        Dim Cadena As String
        Dim TCordobas As Double = 0.0000
        Dim TDolares As Double = 0.0000
        Dim ds As New DataSet

        If tTC.EditValue = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MsgBox("No se puede realizar la grabación del ROC porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No se puede grabar el ROC porque los Totales son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            Try
                objeROC.IdEmpresa = IdEmpresa
                objeROC.IdROC = Val(teIdROC.EditValue)
                objeROC.ROC = tROC.EditValue
                objeROC.IdCliente = glueCliente.EditValue
                objeROC.ClienteContado = glueCliente.GetSelectedDataRow("Razon Social")
                objeROC.IdCaja = 0 'glueCaja.EditValue
                objeROC.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeROC.IdFormaPago = teDolares.EditValue
                objeROC.IdTipoPago = 0
                objeROC.Concepto = ""
                objeROC.Descripcion = Descripcion
                objeROC.TasaCambio = Val(tTC.EditValue)
                objeROC.TasaCambioParalelo = Val(tTCP.EditValue)
                objeROC.MontoC = TotalCordobas
                objeROC.MontoD = TotalDolares
                objeROC.Moneda = "" 'MonedaROC
                objeROC.MonedaPago = "" 'IIf(ceME.Checked, "USD$", "C$")
                objeROC.TipoROC = "ROC"
                objeROC.AplicadoBanco = False
                objeROC.IdDocumento = ""
                objeROC.IdPuntoVenta = IdPV
                objeROC.Anulado = False
                objeROC.Contabilizado = False
                objeROC.AsientoContable = ""
                objeROC.IdCentroCosto = IdCC
                objeROC.Uc = Usuario
                ObjnROC.spcaROC(objeROC, NoROCManual)

                ConceptoROC = "Pago de: "
                IdROC = objeROC.IdROC
                NoROC = objeROC.ROC
                teIdROC.EditValue = IdROC
                tROC.EditValue = NoROC

                TasaCambioParalelo = Val(tTCP.EditValue)

                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                        objeFaFP.IdEmpresa = IdEmpresa
                        objeFaFP.IdPago = 0
                        objeFaFP.IdFactura = gvRegistros.GetRowCellValue(i, "IdFactura")
                        objeFaFP.NoFactura = gvRegistros.GetRowCellValue(i, "NoFactura")
                        objeFaFP.IdROC = Val(teIdROC.EditValue)
                        objeFaFP.ROC = tROC.EditValue
                        objeFaFP.IdRetencion = 0
                        objeFaFP.IdCliente = glueCliente.EditValue
                        objeFaFP.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")) 'Format(deFecha.EditValue, "yyyy/MM/dd")
                        objeFaFP.TipoPago = "ROC"
                        objeFaFP.Referencia = tROC.EditValue
                        objeFaFP.Moneda = IIf(gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas", "C$", "USD$") 'IIf(ceME.Checked, "USD$", "C$")
                        objeFaFP.TasaCambio = Val(tTC.EditValue)
                        objeFaFP.TasaCambioParalelo = Val(tTCP.EditValue)
                        objeFaFP.ValorCordobas = gvRegistros.GetRowCellValue(i, "A Pagar C$")
                        objeFaFP.ValorDolares = gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                        objeFaFP.Uc = Usuario

                        objnFaFP.spFacturasPago(objeFaFP)
                        Cadena = gvRegistros.GetRowCellValue(i, "Descripcion")

                        DosPuntos = Cadena.IndexOf(":") + 2
                        If Moneda = "USD$" Then
                            ConceptoROC = String.Format("{0} - {1} (USD$ {2})",
                                                    ConceptoROC,
                                                    gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                    gvRegistros.GetRowCellValue(i, "A Pagar USD$"))
                        Else
                            ConceptoROC = String.Format("{0} - {1} (C$ {2})",
                                                    ConceptoROC,
                                                    gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                    gvRegistros.GetRowCellValue(i, "A Pagar C$"))
                        End If
                        objnFG.EjecutarComando(String.Format("  UPDATE faFacturas
                                                                Set
                                                                    IdROC = {0}
                                                                Where id_empresa = {1} And
                                                                IdFactura = '{2}';",
                                                             objeROC.IdROC,
                                                             IdEmpresa,
                                                             gvRegistros.GetRowCellValue(i, "IdFactura")))

                        If gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas" Then
                            TCordobas = TCordobas + gvRegistros.GetRowCellValue(i, "A Pagar C$")
                        Else
                            TDolares = TDolares + gvRegistros.GetRowCellValue(i, "A Pagar USD$")
                        End If

                    End If
                Next i

                ds = objnFG.Consultas(String.Format("SELECT	'Total por Moneda' AS [Total por Moneda],
		                                                        COALESCE([C$],0) AS [C$],
		                                                        COALESCE([USD$],0) AS [USD$]
                                                        FROM
                                                        (
	                                                        SELECT	ffp.IdROC,
                                                                    ffp.ROC,
			                                                        ffp.Moneda,
			                                                        IIF(ffp.Moneda = 'C$',COALESCE(SUM(ffp.[Valor Cordobas]),0),COALESCE(SUM(ffp.[Valor Dolares]),0)) AS [Total Moneda]
	                                                        FROM faFacturasPagos AS ffp 
	                                                        WHERE ffp.id_empresa = {0} AND 
                                                            ffp.IdROC = {2} AND
	                                                        ffp.ROC = '{1}'
	                                                        GROUP BY ffp.Moneda,ffp.ROC,ffp.IdROC
                                                        ) AS SourceTable
                                                        PIVOT
                                                        (
	                                                        SUM([Total Moneda])
	                                                        FOR Moneda IN ([C$],[USD$])
                                                        ) AS PivotTable;",
                                                    IdEmpresa,
                                                    tROC.EditValue,
                                                    Val(teIdROC.EditValue)), "CTP")
                If ds.Tables(0).Rows.Count > 0 Then
                    TCordobas = ds.Tables(0).Rows(0).Item(1)
                    TDolares = ds.Tables(0).Rows(0).Item(2)
                Else
                    TCordobas = 0
                    TDolares = 0
                End If

                objeROC.IdROC = IdROC
                objeROC.ROC = tROC.EditValue
                objeROC.IdCliente = glueCliente.EditValue
                objeROC.ClienteContado = glueCliente.GetSelectedDataRow("Razon Social")
                objeROC.IdCaja = 0 'glueCaja.EditValue
                objeROC.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeROC.IdFormaPago = teDolares.EditValue
                objeROC.IdTipoPago = 0
                objeROC.Concepto = ConceptoROC 'ds.Tables("CTC").Rows(0).Item(0)
                objeROC.Descripcion = ConceptoROC 'Descripcion
                objeROC.TasaCambio = Val(tTC.EditValue)
                objeROC.TasaCambioParalelo = Val(tTCP.EditValue)
                objeROC.MontoC = TCordobas 'TotalCordobas
                objeROC.MontoD = TDolares 'TotalDolares
                objeROC.Moneda = "" 'MonedaROC
                objeROC.MonedaPago = "" 'IIf(ceME.Checked, "USD$", "C$")
                objeROC.TipoROC = "ROC"
                objeROC.AplicadoBanco = False
                objeROC.IdDocumento = ""
                objeROC.IdPuntoVenta = IdPV
                objeROC.Anulado = False
                objeROC.Contabilizado = False
                objeROC.AsientoContable = ""
                objeROC.IdCentroCosto = IdCC
                objeROC.Uc = Usuario
                ObjnROC.spcaROC(objeROC, NoROCManual)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = Val(tTC.EditValue)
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

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs) Handles glueCliente.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueFormaPago_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
