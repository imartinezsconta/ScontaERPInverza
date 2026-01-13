Imports DevExpress
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Public Class xfAplicarAnticiposProveedores
    Dim objnFG As New nFuncionesGenerales
    Public sIdDoc As String

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcDatos.DataSource = Nothing
            gvDatos.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Update faComprasPagos Set Contabilizado = 0 Where id_empresa = {2} And Contabilizado Is NULL;
                                                        Update faComprasPagos Set AsientoContable = '' Where id_empresa = {2} And AsientoContable Is NULL;
                                                        Select  Q1.IdPago,
                                                                Q1.IdCompra,
                                                                Q1.NoFactura,
                                                                Q1.IdDocumentoBanco,
                                                                Q1.Fecha,
                                                                Q1.IdProveedor,
                                                                Q2.[Razon Social],
                                                                Q1.[Tipo Pago],
                                                                Q1.Referencia,
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares]
                                                       From faComprasPagos As Q1
                                                       Inner Join ciProveedoresClasificacion As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdProveedor = Q3.TipoProveedor 
                                                       Inner Join ciProveedores As Q2 On Q3.IdProveedor = Q2.IdProveedor And Q3.id_empresa = Q2.id_empresa
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} And [Tipo Pago] = 'Aplicación de Anticipo'
                                                       Order By Q1.Fecha", Fi, Ff, IdEmpresa), "PagosCompras")
            If dsm.Tables("PagosCompras").Rows.Count > 0 Then
                gcDatos.DataSource = dsm.Tables("PagosCompras")
                gvDatos.OptionsView.ColumnAutoWidth = False
                gvDatos.BestFitColumns()
                gvDatos.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select	Q1.IdDocumento, 
                                                        Q1.NoCuenta, 
                                                        Q1.Fecha,   
                                                        Q1.Banco, 
                                                        Q1.NoDocumento, 
                                                        Q1.IdProveedor, 
                                                        Q2.[Razon Social], 
                                                        Q1.Beneficiario, 
                                                        Q1.Concepto,
                                                        (Q1.[MontoC$] - (
                                                                            SELECT COALESCE(SUM(fcp.[Valor Cordobas]),0) 
                                                                            FROM faComprasPagos AS fcp 
                                                                            WHERE fcp.id_empresa = {0}
                                                                            And fcp.IdProveedor = Q1.IdProveedor 
                                                                            And fcp.[Tipo Pago] = 'Aplicación de Anticipo' 
                                                                            And fcp.IdDocumentoBanco = Q1.IdDocumento
                                                                        )
                                                        ) As [MontoC$],
                                                        (Q1.[MontoU$] - (
                                                                            SELECT COALESCE(SUM(fcp.[Valor Dolares]),0) 
                                                                            FROM faComprasPagos AS fcp 
                                                                            WHERE fcp.id_empresa = {0}
                                                                            And fcp.IdProveedor = Q1.IdProveedor 
                                                                            And fcp.[Tipo Pago] = 'Aplicación de Anticipo' 
                                                                            And fcp.IdDocumentoBanco = Q1.IdDocumento
                                                                        )
                                                        ) As [MontoU$],
                                                        Q1.TC, 
                                                        Q1.TCParalelo, 
                                                        Q1.Contabilizado, 
                                                        Q1.Moneda 
                                                From bcDocumentos As Q1
                                                Inner Join ciProveedoresClasificacion As Q3 On 
                                                    Q1.id_empresa = Q3.id_empresa And 
                                                    Q1.IdProveedor = Q3.TipoProveedor
                                                Inner Join ciProveedores As Q2 On 
                                                    Q3.IdProveedor = Q2.IdProveedor And 
                                                    Q3.id_empresa = Q2.id_empresa
                                                Where Q1.id_empresa = {0} And Q1.IdTipoDocumento In (8, 10) And
                                                Q1.[MontoC$] > (
                                                                    SELECT COALESCE(SUM(fcp.[Valor Cordobas]),0) FROM faComprasPagos AS fcp WHERE fcp.id_empresa = {0}
                                                                    And fcp.IdProveedor = Q1.IdProveedor And 
                                                                    fcp.[Tipo Pago] = 'Aplicación de Anticipo' 
                                                                    AND fcp.IdDocumentoBanco = Q1.IdDocumento
                                                                )
                                                AND Q1.[MontoU$] > (
                                                                        SELECT COALESCE(SUM(fcp.[Valor Dolares]),0) FROM faComprasPagos AS fcp
                                                                        WHERE fcp.id_empresa = {0} And fcp.IdProveedor = Q1.IdProveedor
                                                                        And fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND fcp.IdDocumentoBanco = Q1.IdDocumento
                                                                    )
                                                And Q1.Contabilizado = 1 And Q1.Anulado = 0", IdEmpresa), "Proveedores")
            gluevProveedor.Columns.Clear()
            glueProveedor.Properties.DataSource = ds.Tables(0)
            glueProveedor.Properties.ValueMember = "IdDocumento"
            glueProveedor.Properties.DisplayMember = "Razon Social"
            gluevProveedor.OptionsView.ColumnAutoWidth = False
            gluevProveedor.BestFitColumns()
            glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfAplicarAnticiposProveedores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarAP()
        CargarAuxiliares()
        ActualizarAP()
        tEmpresa.EditValue = IdEmpresa
        teRazonSocial.EditValue = RazonSocial
        CargarAuxiliares()

        With Me.glueProveedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub Limpiar()
        tTC.EditValue = "0.0000"
        tMontoGC.EditValue = "0.00"
        tMontoGD.EditValue = "0.00"
        glueProveedor.EditValue = "-1"
        gcRegistros.DataSource = Nothing
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Limpiar()
        CargarAuxiliares()
        ActualizarAP()
        xtcFormulario.SelectedTabPageIndex = 0
        deFecha.Enabled = False
    End Sub

    Private Function Validar() As Boolean
        Try
            Validar = True
            If Val(tTC.EditValue) <= 0 Then
                MessageBox.Show(Me, "No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", "Advertencia", MessageBoxButtons.OK)
                Validar = False
                tTC.Select()
            ElseIf Not ValidarDetallePagado() Then
                MessageBox.Show(Me, "Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", "Error", MessageBoxButtons.OK)
                Validar = False
                tTC.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MessageBox.Show(Me, "El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", "Advertencia", MessageBoxButtons.OK)
                deFecha.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        Try
            If Validar() Then
                'IdProveedor = glueProveedor.EditValue
                If GrabarAnticipo() Then
                    MsgBox("Operación Realizada con Exito, el Anticipo ha sido Aplicado", vbOKOnly, "Felicidades")
                    Limpiar()
                    CargarAuxiliares()
                    ActualizarAP()
                    xtcFormulario.SelectedTabPageIndex = 0
                    deFecha.Enabled = False
                Else
                    MsgBox("No se pudo aplicar el Anticipo, por favor verifique los mensajes", vbOKOnly, "Advertencia")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BuscarFacturas()
        Dim dsm As New DataSet

        Try
            If glueProveedor.EditValue <> "-1" Then
                gcRegistros.DataSource = Nothing
                gvRegistros.Columns.Clear()
                objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                            Select  Q1.IdCompra,
                                                                    Q1.NoFactura,
                                                                    Q1.Fecha,
                                                                    Q1.[Tasa Cambio],
                                                                    Q1.[Tipo Compra],
                                                                    Q1.[Dias Credito],
                                                                    Q1.[Fecha Vencimiento],
                                                                    Q1.Descripcion,
                                                                    Q1.Moneda,
                                                                    (Q1.[Valor Cordobas] - Q1.[Valor Cordobas Pagados]) As [Saldo Cordobas],
                                                                    (Q1.[Valor Dolares] - Q1.[Valor Dolares Pagados]) As [Saldo Dolares],
                                                                    0.0000 As [A Pagar C$], 
                                                                    0.0000 As [A Pagar USD$]
                                                           From faCompras As Q1 
                                                           Inner Join ciProveedoresClasificacion As Q3 On 
                                                                Q1.id_empresa = Q3.id_empresa And 
                                                                Q1.IdProveedor = Q3.TipoProveedor 
                                                           Inner Join ciProveedores As Q2 On 
                                                                Q3.IdProveedor = Q2.IdProveedor And 
                                                                Q3.id_empresa = Q2.id_empresa
                                                           Where Q1.id_empresa = {0} And Q1.IdProveedor = {1} And 
                                                           Q1.Pagada = 0 And Q1.Anulada = 0 And Q1.Contabilizado = 1
                                                           And Q1.Fecha >= '{2}' And Q1.Fecha <= '{3}' 
                                                           Order By Q1.Fecha;", IdEmpresa,
                                                                                                        glueProveedor.GetSelectedDataRow("IdProveedor"),
                                                                                                        String.Format(glueProveedor.GetSelectedDataRow("Fecha"), "yyyy/MM/dd"),
                                                                                                        String.Format(deFecha.EditValue, "yyyy/MM/dd")), "Compras")
                If dsm.Tables("Compras").Rows.Count > 0 Then
                    gcRegistros.DataSource = dsm.Tables("Compras")
                    gvRegistros.OptionsView.ColumnAutoWidth = False
                    gvRegistros.BestFitColumns()

                    gvRegistros.Columns("IdCompra").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("IdCompra").Width = 70
                    gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("NoFactura").Width = 90
                    gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Fecha").Width = 70
                    gvRegistros.Columns("Tasa Cambio").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Tasa Cambio").Width = 70
                    gvRegistros.Columns("Tipo Compra").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Tipo Compra").Width = 70
                    gvRegistros.Columns("Dias Credito").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Dias Credito").Width = 70
                    gvRegistros.Columns("Fecha Vencimiento").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Fecha Vencimiento").Width = 70
                    gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Descripcion").Width = 200
                    gvRegistros.Columns("Moneda").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Moneda").Width = 60
                    gvRegistros.Columns("Saldo Cordobas").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Saldo Cordobas").Width = 90
                    gvRegistros.Columns("Saldo Dolares").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Saldo Dolares").Width = 90

                    If glueProveedor.EditValue = "-1" Then
                        tMontoGC.EditValue = 0.00
                        tMontoGD.EditValue = 0.00
                    Else
                        tMontoGC.EditValue = glueProveedor.GetSelectedDataRow("MontoC$")
                        tMontoGD.EditValue = glueProveedor.GetSelectedDataRow("MontoU$")
                    End If

                    ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualC.Mask.EditMask = "n2"
                    ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualC.DisplayFormat.FormatString = "n2"

                    ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualD.DisplayFormat.FormatString = "n2"
                    ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualD.Mask.EditMask = "n2"

                    gvRegistros.GroupSummary.Add()

                    gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                    gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                    gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                    gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")

                    sbAceptar.Enabled = True
                Else
                    MsgBox("No hay registros de Compras para el Proveedor: " & glueProveedor.GetSelectedDataRow("Razon Social"), vbOKOnly, "Advertencia")
                    sbAceptar.Enabled = False
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueProveedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedor.EditValueChanged
        BuscarFacturas()
    End Sub

    Private Sub gvRegistros_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvRegistros.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)

            Dim cMoneda As GridColumn = Vista.Columns("Moneda")
            Dim cSaldoPagarC As GridColumn = Vista.Columns("A Pagar C$")
            Dim cSaldoPagarD As GridColumn = Vista.Columns("A Pagar USD$")
            Dim cSaldoC As GridColumn = Vista.Columns("Saldo Cordobas")
            Dim cSaldoD As GridColumn = Vista.Columns("Saldo Dolares")
            Dim cTC As GridColumn = Vista.Columns("Tasa Cambio")

            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vSaldoPagarC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarC), Double)
            Dim vSaldoPagarD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarD), Double)
            Dim vSaldoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoC), Double)
            Dim vSaldoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoD), Double)
            Dim vTC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cTC), Double)

            Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.EditValue))

            If vMoneda = "C$" Then
                Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", Math.Round((vSaldoPagarC / Tasa), 2, MidpointRounding.AwayFromZero))
            Else
                Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", Math.Round((vSaldoPagarD * Tasa), 2, MidpointRounding.AwayFromZero))
            End If

            If Tasa = 0 Then
                e.Valid = False
                Exit Sub
            End If
            If vMoneda = "C$" Then
                If vSaldoPagarC > vSaldoC Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "El valor a pagar debe de ser menor que el saldo pendiente")
                End If
            Else
                If vSaldoPagarD > vSaldoD Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "El valor a pagar debe de ser menor que el saldo pendiente")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        If glueProveedor.EditValue Is Nothing Then
            Exit Sub
        Else
            If glueProveedor.EditValue <> "-1" Then
                BuscarFacturas()
            End If
        End If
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

    Private Function GrabarAnticipo() As Boolean
        Dim TotalCordobas As Double = gvRegistros.Columns("A Pagar C$").SummaryItem.SummaryValue
        Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim IdPago As Integer = 0

        If tTC.EditValue = 0 Then
            MessageBox.Show("Se debe de cargar la Tasa de Cambio para el mes actual", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MessageBox.Show("No se puede realizar la grabación del Anticipo porque uno de los Valores a pagar esta en cero, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MessageBox.Show("No puede grabar el Anticipo ya que los valores totales a pagar son iguales a cero, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf TotalCordobas > glueProveedor.GetSelectedDataRow("MontoC$") And glueProveedor.GetSelectedDataRow("Moneda") = "CORDOBAS" Then ' Or TotalDolares > glueProveedor.GetSelectedDataRow("MontoU$") Then
            MessageBox.Show("No puede grabar el Anticipo porque los Totales Aplicados superan el valor del Anticipo, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf TotalDolares > glueProveedor.GetSelectedDataRow("MontoU$") And glueProveedor.GetSelectedDataRow("Moneda") = "DOLARES" Then ' Or TotalDolares > glueProveedor.GetSelectedDataRow("MontoU$") Then
            MessageBox.Show("No puede grabar el Anticipo porque los Totales Aplicados superan el valor del Anticipo, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            MessageBox.Show("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf deFecha.EditValue < glueProveedor.GetSelectedDataRow("Fecha") Then
            MessageBox.Show(Me, "La Fecha de Grabación de la Aplicación del Anticipo no puede ser menor que la Fecha del Anticipo, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf TotalCordobas > val(tMontoGC.EditValue) And glueProveedor.GetSelectedDataRow("Moneda") = "Cordobas" Then
            MessageBox.Show(Me, "El monto del Anticipo es menor que el monto que se esta pagando, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        ElseIf TotalDolares > val(tMontoGD.EditValue) And glueProveedor.GetSelectedDataRow("Moneda") = "Dolares" Then
            MessageBox.Show(Me, "El monto del Anticipo es menor que el monto que se esta pagando, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            GrabarAnticipo = False
        Else
            Try
                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                        objnFG.EjecutarComando(String.Format("  SET DATEFORMAT DMY;
                                                                DECLARE @Fecha  DATE = CONVERT(DATE,'{6}');
                                                                Execute spComprasPago   {0}, --IdEmpresa
                                                                                        {1}, --IdPago
                                                                                        '{2}', --IdCompra
                                                                                        '{3}', --NoFactura
                                                                                        '{4}', --IdDocumentoBanco
                                                                                        {5}, --IdProveedor
                                                                                        0, --IdEncargado
                                                                                        @Fecha, --Fecha
                                                                                        '{7}', --TipoPago
                                                                                        '{8}', --Referencia
                                                                                        '{9}', --Moneda
                                                                                        {10}, --TC
                                                                                        {11}, --TCP
                                                                                        {12}, --ValorCordobas
                                                                                        {13}, --ValorDolares
                                                                                        '{14}', --usuariocreador
                                                                                        {15} --IdCentroCosto;",
                                                         IdEmpresa,
                                                         IdPago,
                                                         gvRegistros.GetRowCellValue(i, "IdCompra"),
                                                         gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                         glueProveedor.GetSelectedDataRow("IdDocumento"),
                                                         glueProveedor.GetSelectedDataRow("IdProveedor"),
                                                         deFecha.EditValue,
                                                         "Aplicación de Anticipo",
                                                         glueProveedor.GetSelectedDataRow("NoDocumento"),
                                                         IIf(glueProveedor.GetSelectedDataRow("Moneda") = "Cordobas", "CORDOBAS", "DOLARES"),
                                                         Val(tTC.EditValue), 'gvRegistros.GetRowCellValue(i, "Tasa Cambio"),
                                                         Val(tTC.EditValue), 'gvRegistros.GetRowCellValue(i, "Tasa Cambio"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                         Usuario,
                                                         0)) 'gvRegistros.GetRowCellValue(i, "IdCentroCosto")))
                    End If
                Next i
                GrabarAnticipo = True
            Catch ex As Exception
                MsgBox(ex.Message)
                GrabarAnticipo = False
            End Try
        End If
    End Function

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
            If Val(tTC.EditValue) <= 0 Then
                MsgBox("No se puede Actualizar el Pago porque no hay Tasa de Cambio Paralelo, por favor verifique para continuar", vbOKOnly, "Error")
                tTC.Focus()
                Return
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Try
            Limpiar()
            deFecha.EditValue = Format(Now, "dd/MM/yyyy")
            tTC.EditValue = BuscarTC()
            CargarAuxiliares()
            xtcFormulario.SelectedTabPageIndex = 1
            deFecha.Enabled = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbRegresarMP_Click(sender As Object, e As EventArgs) Handles sbRegresarMP.Click
        Me.Close()
    End Sub

    Private Sub sbEliminar_Click(sender As Object, e As EventArgs) Handles sbEliminar.Click
        Try
            If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvDatos.GetFocusedRowCellValue("Contabilizado") Then
                MsgBox("No se puede Borrar el registro porque esta Contabilizado", vbOKOnly, "Advertencia")
                Exit Sub
            ElseIf gvdatos.GetFocusedRowCellValue("Anulado") Then
                MsgBox("No se puede Borrar el registro porque esta Anulado", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                    objnFG.EjecutarComando(String.Format("Delete From faComprasPagos Where id_empresa = {0} And IdCompra = '{1}' And " &
                                                     "NoFactura = '{2}' And IdPago = {3}; ", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdCompra"),
                                                    gvDatos.GetFocusedRowCellValue("NoFactura"), gvDatos.GetFocusedRowCellValue("IdPago")))
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                    ActualizarAP()
                Else
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class