Imports DevExpress
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Entidades
Imports Negocio

Public Class xfSelectBancoComprasTransf
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos
    Dim objnFG As New nFuncionesGenerales
    Dim columnaModifica As String

    Public sIdDoc As String

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,Q1.IdCuenta,Q2.[Nombre Banco],Q1.[Nombre de Cuenta],Q1.NoCuenta,Q1.CuentaContable,Q3.Descripcion As NombreCuenta," &
                                            "Q1.ME as MonedaExtranjera,Q1.SaldoInicial,Q1.NoCheque From bcBancosDetalles As Q1 Inner Join bcBancos As Q2 On Q1.IdBanco = Q2.IdBanco " &
                                            "And Q2.id_empresa = {0} Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = {0} " &
                                            "Where Q1.id_empresa = {0}", IdEmpresa), "Bancos")
        gluevBanco.Columns.Clear()
        glueBanco.Properties.DataSource = ds.Tables(0)
        glueBanco.Properties.ValueMember = "CuentaContable"
        glueBanco.Properties.DisplayMember = "Nombre Banco"
        gluevBanco.OptionsView.ColumnAutoWidth = False
        gluevBanco.BestFitColumns()
        glueBanco.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select Q3.TipoProveedor, Q3.IdProveedor, Q1.RUC, Q1.[Razon Social], Q1.[Gran Contribuyente], " &
                                            "Q1.Contacto As [Cheque a Nombre de], Q4.[Cuenta Contable] As [Cuenta Pasivo], " &
                                            "Q2.Descripcion As [Nombre Cuenta] From ciProveedoresClasificacion As Q3 " &
                                            "Inner Join ciProveedores As Q1 On Q3.id_empresa = Q1.id_empresa And Q3.IdProveedor = Q1.IdProveedor " &
                                            "Inner Join ciTipoProveedor AS Q4 On Q3.id_empresa = Q4.id_empresa And Q3.IdTipoProveedor = Q4.IdTipoProveedor " &
                                            "Inner Join cCatalogoContable As Q2 On Q4.id_empresa = Q2.id_empresa And Q4.[Cuenta Contable] = Q2.Cuenta " &
                                            "Where Q1.id_empresa = {0}", IdEmpresa), "Proveedores")
        gluevProveedor.Columns.Clear()
        glueProveedor.Properties.DataSource = ds.Tables(0)
        glueProveedor.Properties.ValueMember = "IdProveedor"
        glueProveedor.Properties.DisplayMember = "Razon Social"
        gluevProveedor.OptionsView.ColumnAutoWidth = False
        gluevProveedor.BestFitColumns()
        glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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
    End Sub

    Private Sub xfSelectBancoComprasTransf_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        CargarAuxiliares()

        With Me.glueBanco.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueProveedor.Properties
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

    Private Sub Limpiar()
        glueBanco.EditValue = String.Empty
        tCuentaB.Text = String.Empty
        tCuentaC.Text = String.Empty
        tMoneda.Text = String.Empty
        teReferencia.EditValue = String.Empty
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
        Me.Close()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.glueBanco.EditValue = vbNullString Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Debe Espeificar Cuenta Banacaria")
            Validar = False
            Me.glueBanco.Focus()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tTC.Focus()
        ElseIf Not ValidarDetallePagado Then
            MsgBox("Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", vbOKOnly, "Error")
            Validar = False
            tTCP.Focus()
        ElseIf teReferencia.EditValue = vbNullString Or teReferencia.EditValue = "" Then
            MsgBox("Debe ingresar el # de Referencia de la Transacción para continuar", vbOKOnly, "Advertencia")
            Validar = False
            teReferencia.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        If Validar() Then
            IdProveedor = glueProveedor.EditValue
            GrabarCheque()
            MsgBox("Operación Realizada con Exito, el IdDocumento es: " & TransfProveedoresCompra, vbOKOnly, "Felicidades")
            Me.Close()
        End If
    End Sub

    Private Sub glueProveedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedor.EditValueChanged
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdCompra,
                                                                Q1.NoFactura,
                                                                Q1.[Tipo Compra],
                                                                Q1.[Dias Credito],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.Descripcion,
                                                                Q1.Moneda,
                                                                (Q1.[Valor Cordobas] - Q1.[Valor Cordobas Pagados]) As [Saldo Cordobas],
                                                                (Q1.[Valor Dolares] - Q1.[Valor Dolares Pagados]) As [Saldo Dolares],
                                                                0.0000 As [A Pagar C$], 
                                                                0.0000 As [A Pagar USD$],
                                                                0 As IdCentroCosto
                                                       From faCompras As Q1 
                                                       Inner Join ciProveedores As Q2 On 
                                                            Q1.IdProveedor = Q2.IdProveedor And Q1.id_empresa = Q2.id_empresa
                                                       Where Q1.id_empresa = {0} And 
                                                       Q1.IdProveedor = {1} And 
                                                       Q1.Pagada = 0 And 
                                                       Q1.Anulada = 0 And 
                                                       Q1.Contabilizado = 1
                                                       Order By Q1.Fecha", IdEmpresa, glueProveedor.EditValue), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvRegistros.OptionsView.ColumnAutoWidth = False

                gvRegistros.Columns("IdCentroCosto").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("IdCentroCosto").Width = 90
                gvRegistros.Columns("IdCentroCosto").ColumnEdit = riglueCentroCosto

                gvRegistros.Columns("IdCompra").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdCompra").Width = 70
                gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("NoFactura").Width = 70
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

                ritPagoActualC.Mask.MaskType = Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n2"
                ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n2"

                ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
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
                gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0: n2}")
                gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")
                sbAceptar.Enabled = True
            Else
                MsgBox("No hay registros de Compras para el Proveedor: " & glueProveedor.GetSelectedDataRow("Razon Social"), vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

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

            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vSaldoPagarC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarC), Double)
            Dim vSaldoPagarD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarD), Double)
            Dim vSaldoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoC), Double)
            Dim vSaldoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoD), Double)
            Dim vIdCC As Integer = CType(Vista.GetRowCellValue(e.RowHandle, cIdCC), Integer)

            Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.EditValue))

            dt = objnFG.Consultas(String.Format("Select [Utiliza Centro Costo] From mseEmpresas Where id_empresa = {0}", IdEmpresa), "VCC")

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
            ElseIf dt.Tables(0).Rows(0).Item(0) And Vista.GetRowCellValue(e.RowHandle, cIdCC) = 0 Then
                e.Valid = False
                Vista.SetColumnError(cIdCC, "Debe seleccionar el centro de costo para esta transacción")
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
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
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

        If tTC.EditValue = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MsgBox("No se puede realizar la grabación del Cheque porque uno de los valores a pagar esta en cero, por favor verifique")
            Exit Sub
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No se puede grabar la Transferencia a Proveedores porque los Totales son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            Try
                Dim NoCheque As String = BuscarCheque()
                objeDocumentos.IdEmpresa = IdEmpresa
                objeDocumentos.IdDocumento = ""
                objeDocumentos.IdBanco = IDBanco
                objeDocumentos.IdCuenta = IdCuenta
                objeDocumentos.IdTipoMovimiento = 9
                objeDocumentos.Banco = Banco
                objeDocumentos.NoCuenta = CuentaB
                objeDocumentos.NoDocumento = teReferencia.EditValue
                objeDocumentos.Transaccion = False
                objeDocumentos.Beneficiario = ""
                objeDocumentos.IdProveedor = IdProveedor
                objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeDocumentos.Concepto = ""
                If Moneda = "CORDOBAS" Then
                    objeDocumentos.MontoC = TotalCordobas
                    objeDocumentos.MontoU = TotalDolares
                    objeDocumentos.MontoLetras = ""
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentos.MontoU = TotalDolares
                    objeDocumentos.MontoC = TotalCordobas
                    objeDocumentos.MontoLetras = ""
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
                objeDocumentosD.Documento = "Transf Proveedor: " & objeDocumentos.IdDocumento
                objeDocumentosD.CuentaC = CuentaC
                objeDocumentosD.NombreCuenta = NombreCuenta
                objeDocumentosD.IdCentroCosto = 0

                If Moneda = "CORDOBAS" Then
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = TotalCordobas
                    objeDocumentosD.HaberU = TotalDolares
                ElseIf Moneda = "DOLARES" Then
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = TotalCordobas
                    objeDocumentosD.HaberU = TotalDolares
                End If
                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                objeDocumentosD.Documento = "Transf Proveedor: " & objeDocumentos.IdDocumento
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                TransfProveedoresCompra = objeDocumentos.IdDocumento

                objeDocumentosD.Linea = 0
                objeDocumentosD.Documento = "Transf Proveedor: " & objeDocumentos.IdDocumento
                objeDocumentosD.CuentaC = glueProveedor.GetSelectedDataRow("Cuenta Pasivo")
                objeDocumentosD.NombreCuenta = glueProveedor.GetSelectedDataRow("Descripcion")
                objeDocumentosD.IdCentroCosto = 0

                objeDocumentosD.DebeC = TotalCordobas
                objeDocumentosD.DebeU = TotalDolares
                objeDocumentosD.HaberC = 0
                objeDocumentosD.HaberU = 0

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                FacturasPagadasProveedores = "Facturas Pagadas: "

                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                        objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD; Execute spComprasPago {0},{1},{2},'{3}','{4}','{5}','{6}','{7}','{8}','{9}',{10},{11},{12},{13},'{14}',{15};",
                                                         IdEmpresa,
                                                         IdPago,
                                                         gvRegistros.GetRowCellValue(i, "IdCompra"),
                                                         gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                         objeDocumentos.IdDocumento,
                                                         glueProveedor.EditValue,
                                                         Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                         "Transferencia",
                                                         objeDocumentos.IdDocumento,
                                                         Moneda,
                                                         Val(tTC.EditValue),
                                                         Val(tTCP.EditValue),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                         Usuario,
                                                         gvRegistros.GetRowCellValue(i, "IdCentroCosto")))
                        If Moneda = "CORDOBAS" Then
                            FacturasPagadasProveedores = FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & gvRegistros.GetRowCellValue(i, "A Pagar C$") & ")"
                        Else
                            FacturasPagadasProveedores = FacturasPagadasProveedores & " - " & gvRegistros.GetRowCellValue(i, "NoFactura") & " (" & gvRegistros.GetRowCellValue(i, "A Pagar USD$") & ")"
                        End If
                    End If
                Next i

                objnFG.EjecutarComando(String.Format("Update bcDocumentos Set Concepto = '{0}' Where id_empresa = {1} And IdDocumento = '{2}'",
                       FacturasPagadasProveedores, IdEmpresa, objeDocumentos.IdDocumento))
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Function BuscarCheque() As Double
        Dim ch As New DataSet
        Try
            ch = objnFG.Consultas(String.Format("Select Case When MAX(NoCheque) Is Null 
                                                            Then 1 
                                                            Else MAX(NoCheque) + 1 
                                                        End 
                                                From bcBancosDetalles
                                                Where IdBanco = {0} 
                                                And NoCuenta = '{1}' 
                                                And id_empresa = {2} ", IDBanco, CuentaB, IdEmpresa), "ChequeNo")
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

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCentroCosto_Popup(sender As Object, e As EventArgs) Handles riglueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class