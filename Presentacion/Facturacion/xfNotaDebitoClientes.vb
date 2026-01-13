Imports System.IO
Imports DevExpress
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Public Class xfNotaDebitoClientes
    Dim objnFG As New nFuncionesGenerales
    Public sIdDoc As String

    Public Sub New()

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub

    Private Sub CargarAP()
        ModuloAccesado = 6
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
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdPago,
                                                                Q1.IdFactura,
                                                                Q1.NoFactura,
                                                                Q1.Referencia,
                                                                Q1.Fecha,
                                                                Q1.IdCliente,
                                                                Q2.[Razon Social],
                                                                Q1.[Tipo Pago],
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares],
                                                                Q1.IdTipoND,
                                                                Q1.Referencia,
                                                                Q1.Observacion,
                                                                Coalesce(Q1.IdCentroCosto,0) As [IdCentroCosto]
                                                       From faFacturasPagos As Q1 
                                                       Inner Join faClientes As Q2 On 
                                                            Q1.IdCliente = Q2.IdCliente And 
                                                            Q1.id_empresa = Q2.id_empresa
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And 
                                                       Q1.id_empresa = {2} And [Tipo Pago] = 'Nota de Débito'
                                                       Order By Q1.Fecha", Fi, Ff, IdEmpresa), "PagosClientes")
            If dsm.Tables("PagosClientes").Rows.Count > 0 Then
                gcDatos.DataSource = dsm.Tables("PagosClientes")

                gvDatos.GroupSummary.Add()
                gvDatos.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
                gvDatos.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares", "{0:n2}")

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
            ds = objnFG.Consultas(String.Format("Select	Q1.IdCliente,
                                                        Q1.[RUC-Cedula],
                                                        Q1.[Razon Social],
                                                        Q1.Estado,
                                                        Q1.Correo,
                                                        --Q3.[CC Cuentas por Cobrar], 
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion, 
                                                        Q1.[Dias Credito]
                                                From faClientes As Q1
                                                Inner Join cCatalogoContable As Q2 On
                                                    Q1.[Cuenta Contable] = Q2.Cuenta And 
                                                    Q1.id_empresa = Q2.id_empresa
                                                Where Q1.id_empresa = {0};", IdEmpresa), "Clientes")
            gluevProveedor.Columns.Clear()
            glueProveedor.Properties.DataSource = ds.Tables(0)
            glueProveedor.Properties.ValueMember = "IdCliente"
            glueProveedor.Properties.DisplayMember = "Razon Social"
            gluevProveedor.OptionsView.ColumnAutoWidth = False
            gluevProveedor.BestFitColumns()
            glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select	Q1.IdTipoND,
                                                        Q1.Descripcion,
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion As [Nombre Cuenta],
                                                        [Revierte IVA] 
                                                From faTiposNotasDebito As Q1
                                                Inner Join cCatalogoContable As Q2 On Q1.[Cuenta Contable] = Q2.Cuenta And Q1.id_empresa = Q2.id_empresa 
                                                Where Q1.id_empresa = {0} ", IdEmpresa), "TiposND")
            gluevTipoND.Columns.Clear()
            glueTipoND.Properties.DataSource = ds.Tables(0)
            glueTipoND.Properties.ValueMember = "IdTipoND"
            glueTipoND.Properties.DisplayMember = "Descripcion"
            gluevTipoND.OptionsView.ColumnAutoWidth = False
            gluevTipoND.BestFitColumns()

            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
            riglueCC.View.Columns.Clear()
            riglueCC.DataSource = ds.Tables(0)
            riglueCC.ValueMember = "IdCentroCosto"
            riglueCC.DisplayMember = "Descripcion"
            riglueCC.View.OptionsView.ColumnAutoWidth = False
            rigluevCC.BestFitColumns()
            riglueCC.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfNotaDebitoClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            With Me.glueProveedor.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueTipoND.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueCC
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            Limpiar()
            CargarAP()
            CargarAuxiliares()
            ActualizarAP()
            tEmpresa.EditValue = IdEmpresa
            teRazonSocial.EditValue = RazonSocial
            CargarAuxiliares()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        tTC.EditValue = "0.0000"
        tNoND.EditValue = ""
        teDescripcion.Text = vbNullString
        glueProveedor.EditValue = -1
        gvRegistros.Columns.Clear()
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Limpiar()
        CargarAuxiliares()
        xtcFormulario.SelectedTabPageIndex = 0
        deFecha.Enabled = False
    End Sub

    Private Function Validar() As Boolean
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("IF NOT EXISTS(
                                                    Select Q1.Referencia
                                                    From faFacturasPagos As Q1
                                                    Where Q1.id_empresa = {0} And
                                                    Q1.Referencia = '{1}' And
                                                    Q1.Fecha <> '{2}'
                                                 )
                                                 BEGIN
                                                    SELECT 0
                                                 END
                                                 ELSE
                                                 BEGIN
                                                    SELECT 1
                                                 END;",
                                                IdEmpresa,
                                                tNoND.EditValue,
                                                deFecha.EditValue), "Valida")

            Validar = True
            If Val(tTC.EditValue) <= 0 Then
                MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                tTC.Select()
            ElseIf ds.Tables(0).Rows(0).Item(0) = 1 Then
                MsgBox("La Referencia de la Nota de Débito ya existe con fecha diferente a la actual, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                tNoND.Select()
            ElseIf Not ValidarDetallePagado() Then
                MsgBox("Los valores reflejados en el pago no son correctos, difieren para algunos registros, por favor verifique", vbOKOnly, "Error")
                Validar = False
                tTC.Select()
            ElseIf tNoND.EditValue = vbNullString Or tNoND.EditValue = "" Then
                MsgBox("Se debe de digitar el Número de Nota de Débito para esta transacción", vbOKOnly, "Advertencia")
                Validar = False
                tNoND.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
            ElseIf teDescripcion.EditValue = vbNullString Or teDescripcion.EditValue = "" Then
                Validar = False
                MsgBox("Debe digitar la Razón de ser de esta Nota de Débito para poder Continuar", vbOKOnly, "Advertencia")
                teDescripcion.Select()
            ElseIf deFecha.EditValue < gvRegistros.GetFocusedRowCellValue("Fecha") Then
                Validar = False
                MsgBox("La Fecha de la Nota de Débito es menor que la Fecha de la Factura a la que se esta aplicando, por favor verifique", vbOKOnly, "Advertencia")
                deFecha.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub glueProveedor_EditValueChanged(sender As Object, e As EventArgs) Handles glueProveedor.EditValueChanged
        CargarCompras()
    End Sub

    Private Sub CargarCompras()
        Dim dsm As New DataSet

        Try
            If glueProveedor.EditValue Is Nothing Then
                Exit Sub
            End If
            If glueProveedor.EditValue = -1 Then
                Exit Sub
            End If
            If glueProveedor.EditValue <> -1 Then
                gcRegistros.DataSource = Nothing
                gvRegistros.Columns.Clear()
                objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  Q1.IdFactura,
                                                                Q1.NoFactura,
                                                                Q1.Fecha,
                                                                Q1.[Tipo Cambio],
                                                                Q1.[Tipo Factura],
                                                                Q1.[Dias Credito],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.Descripcion,
                                                                Q1.Moneda,
                                                                (Q1.[Total Factura] - (SELECT COALESCE(SUM(ffp.[Valor Cordobas]),0) FROM faFacturasPagos AS ffp
                                                                                      WHERE ffp.id_empresa = Q1.id_empresa
								                                                        AND ffp.IdFactura = Q1.IdFactura)) AS [Saldo Cordobas],
		                                                        (Q1.[Total Factura USD] - (SELECT COALESCE(SUM(ffp.[Valor Dolares]),0) FROM faFacturasPagos AS ffp
                                                                                      WHERE ffp.id_empresa = Q1.id_empresa
								                                                        AND ffp.IdFactura = Q1.IdFactura)) AS [Saldo Dolares],	
                                                                0.0000 As [A Pagar C$], 
                                                                0.0000 As [A Pagar USD$],
                                                                CONVERT(INT,0) AS [Centro Costo]
                                                        From faFacturas As Q1 
                                                        Inner Join faClientes As Q2 On 
                                                            Q1.IdCliente = Q2.IdCliente And Q2.id_empresa = Q1.id_empresa
                                                        Where Q1.id_empresa = {0} And Q1.IdCliente = {1} And 
                                                        Q1.Pagada = 0 And Q1.Anulada = 0 And Q1.Contabilizada = 1 And 
                                                        Q1.Fecha <= '{2}';", IdEmpresa,
                                                                             glueProveedor.EditValue,
                                                                             Format(deFecha.EditValue, "yyyy/MM/dd")), "Facturas")
                If dsm.Tables("Facturas").Rows.Count > 0 Then
                    gcRegistros.DataSource = dsm.Tables("Facturas")
                    gvRegistros.OptionsView.ColumnAutoWidth = False
                    gvRegistros.BestFitColumns()

                    If UtilizaCC Then
                        gvRegistros.Columns("Centro Costo").OptionsColumn.AllowEdit = True
                        gvRegistros.Columns("Centro Costo").Width = 100
                        gvRegistros.Columns("Centro Costo").ColumnEdit = riglueCC
                    Else
                        gvRegistros.Columns("Centro Costo").OptionsColumn.AllowEdit = False
                        gvRegistros.Columns("Centro Costo").Width = 70
                    End If

                    gvRegistros.Columns("IdFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("IdFactura").Width = 70
                    gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("NoFactura").Width = 90
                    gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Fecha").Width = 70
                    gvRegistros.Columns("Tipo Cambio").OptionsColumn.AllowEdit = True
                    gvRegistros.Columns("Tipo Cambio").Width = 70
                    gvRegistros.Columns("Tipo Factura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Tipo Factura").Width = 70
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
                    gvRegistros.Columns("A Pagar C$").ColumnEdit = ritPagoActualC

                    ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualD.DisplayFormat.FormatString = "n2"
                    ritPagoActualD.Mask.MaskType = Mask.MaskType.Numeric
                    ritPagoActualD.Mask.EditMask = "n2"
                    gvRegistros.Columns("A Pagar USD$").ColumnEdit = ritPagoActualD

                    gvRegistros.GroupSummary.Add()

                    gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n2}")
                    gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n2}")
                    gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n2}")
                    gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n2}")


                Else
                    MsgBox("No hay registros de Cuentas por Cobrar a Clientes: " & glueProveedor.GetSelectedDataRow("Razon Social"), vbOKOnly, "Advertencia")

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
            Dim cTC As GridColumn = Vista.Columns("Tipo Cambio")

            Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vSaldoPagarC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarC), Double)
            Dim vSaldoPagarD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoPagarD), Double)
            Dim vSaldoC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoC), Double)
            Dim vSaldoD As Double = CType(Vista.GetRowCellValue(e.RowHandle, cSaldoD), Double)
            Dim vTC As Double = CType(Vista.GetRowCellValue(e.RowHandle, cTC), Double)

            Dim Tasa As Double = IIf(tTC.Text = vbNullString, 0, Val(tTC.EditValue))

            If vMoneda = "Cordobas" Then
                Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", vSaldoPagarC / vTC)
            Else
                Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", vSaldoPagarD * vTC)
            End If

            If vMoneda = "Cordobas" Then
                If vSaldoPagarC > vSaldoC Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarC, "El Valor a Pagar en C$ no puede ser mayor que el Saldo reflejado en el registro, por favor verifique")
                End If
            Else
                If vSaldoPagarD > vSaldoD Then
                    e.Valid = False
                    Vista.SetColumnError(cSaldoPagarD, "El Valor a Pagar en USD$ no puede ser mayor que el Saldo reflejado en el registro, por favor verifique")
                End If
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
        If sender.ToString = vbNullString Then
            Exit Sub
        Else
            If glueProveedor.EditValue <> -1 Then
                CargarCompras()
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
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf TotalCordobas <= 0 Or TotalDolares <= 0 Then
            MsgBox("No se puede realizar la grabación de la Nota de Débito porque uno de los Valores a pagar esta en cero, por favor verifique")
            GrabarAnticipo = False
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No puede grabar la Nota de Débito ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
            GrabarAnticipo = False
        Else
            Try
                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                        objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD; 
                                                              DECLARE @IdPago		INT = 0
                                                              DECLARE @IdAsiento	VARCHAR(50)
                                                              DECLARE @Error		NVARCHAR(4000)

                                                              BEGIN TRAN
                                                              BEGIN TRY
	                                                              Execute spFacturasPagoND {0},@IdPago OUTPUT,'{2}','{3}',{4},'{5}','{6}',{7},'{8}','{9}',{10},{11},{12},'{13}','{14}','{15}',{16};
                                                                  Execute spContabilizarNotadeDebito {0},@IdPago,'{2}','{3}',{4},'{6}',{7},'{8}','{9}',{10},{10},{11},{12},@IdAsiento OUTPUT,'{15}',{16};
	                                                              COMMIT TRAN
                                                              END TRY
                                                              BEGIN CATCH
	                                                              SET @Error = ERROR_MESSAGE()
	                                                              RAISERROR(@Error,16,1)
	                                                              ROLLBACK TRAN
                                                              END CATCH;",
                                                         IdEmpresa,
                                                         IdPago,
                                                         gvRegistros.GetRowCellValue(i, "IdFactura"),
                                                         gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                         glueProveedor.EditValue,
                                                         Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                         "Nota de Crédito",
                                                         glueTipoND.EditValue,
                                                         tNoND.EditValue,
                                                         IIf(gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas", "CORDOBAS", "DOLARES"),
                                                         gvRegistros.GetRowCellValue(i, "Tipo Cambio"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                         teDescripcion.EditValue,
                                                         "",
                                                         Usuario,
                                                         gvRegistros.GetRowCellValue(i, "Centro Costo")))
                    End If
                Next i
                GrabarAnticipo = True
            Catch ex As Exception
                MsgBox(ex.Message)
                GrabarAnticipo = False
            End Try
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
            If Val(tTC.EditValue) <= 0 Then
                MsgBox("No se puede Actualizar el Pago porque no hay Tasa de Cambio Paralelo, por favor verifique para continuar", vbOKOnly, "Error")
                tTC.Focus()
                Return
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs)
        'ActualizarAP()
        'ModuloAccesado = 6
        'CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub
    Private Sub sbCrear_Click(sender As Object, e As EventArgs)
        'Try
        '    Limpiar()
        '    tTC.EditValue = BuscarTC()
        '    CargarAuxiliares()
        '    xtcFormulario.SelectedTabPageIndex = 1
        '    deFecha.Enabled = True
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub

    Private Sub sbExit_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub sbEliminar_Click(sender As Object, e As EventArgs)
        'Try
        '    If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
        '        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
        '        Exit Sub
        '    End If
        '    If gvDatos.GetFocusedRowCellValue("Contabilizado") Then
        '        MsgBox("No se puede Borrar el registro porque esta Contabilizado", vbOKOnly, "Advertencia")
        '        Exit Sub
        '    ElseIf gvDatos.GetFocusedRowCellValue("Anulado") Then
        '        MsgBox("No se puede Borrar el registro porque esta Anulado", vbOKOnly, "Advertencia")
        '        Exit Sub
        '    Else
        '        If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
        '            objnFG.EjecutarComando(String.Format("  Delete From faFacturasPagos 
        '                                                    Where id_empresa = {0} And 
        '                                                    IdFactura = '{1}' And
        '                                                    NoFactura = '{2}' And 
        '                                                    IdPago = {3}; ", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdFactura"),
        '                                            gvDatos.GetFocusedRowCellValue("NoFactura"), gvDatos.GetFocusedRowCellValue("IdPago")))
        '            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
        '            ActualizarAP()
        '        Else
        '            Exit Sub
        '        End If
        '    End If
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub sbDescontabilizar_Click(sender As Object, e As EventArgs)
        'Try
        '    If InStr(UCase(Rol), UCase("Admin")) = 0 Then
        '        MsgBox("Usted no tiene permisos para utilizar esta acción", vbOKOnly, "Advertencia")
        '        Exit Sub
        '    End If
        '    If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
        '        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
        '        Exit Sub
        '    End If

        '    Dim RegistrosSeleccionados As Integer() = gvDatos.GetSelectedRows

        '    If RegistrosSeleccionados.Length > 0 Then
        '        Dim FilaSeleccionada As DataRow
        '        Dim IdAsiento As String = ""
        '        For Each Fila As Integer In RegistrosSeleccionados
        '            FilaSeleccionada = gvDatos.GetDataRow(Fila)
        '            If FilaSeleccionada.Item(1) <> vbNullString And FilaSeleccionada.Item(11) = True Then
        '                objnFG.EjecutarComando(String.Format("Execute spDescontabilizarNotaCredito {0},{1},'{2}','{3}'", IdEmpresa,
        '                                         FilaSeleccionada.Item(0), FilaSeleccionada.Item(12), Usuario))
        '                IdAsiento = vbNullString
        '            End If
        '        Next
        '        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
        '        ActualizarAP()
        '    Else
        '        MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
        '    End If

        '    ActualizarAP()
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub
    Private Sub sbContabilizar_Click(sender As Object, e As EventArgs)
        'Try
        '    If InStr(UCase(Rol), UCase("Admin")) = 0 Then
        '        MsgBox("Usted no tiene permisos para utilizar esta acción", vbOKOnly, "Advertencia")
        '        Exit Sub
        '    End If
        '    If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
        '        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
        '        Exit Sub
        '    End If

        '    Dim RegistrosSeleccionados As Integer() = gvDatos.GetSelectedRows

        '    If RegistrosSeleccionados.Length > 0 Then
        '        Dim FilaSeleccionada As DataRow
        '        Dim IdAsiento As String = ""
        '        For Each Fila As Integer In RegistrosSeleccionados
        '            FilaSeleccionada = gvDatos.GetDataRow(Fila)
        '            If FilaSeleccionada.Item(12) = vbNullString And FilaSeleccionada.Item(11) = False Then
        '                objnFG.EjecutarComando(String.Format("
        '                                        Execute spContabilizarNotadeCredito {0},
        '                                                                            {1},
        '                                                                            '{2}',
        '                                                                            '{3}',
        '                                                                            {4},
        '                                                                            'Nota de Crédito',
        '                                                                            {5},
        '                                                                            '{6}',
        '                                                                            '{7}',
        '                                                                            {8},
        '                                                                            {9},
        '                                                                            {10},
        '                                                                            {11},
        '                                                                            ' ',
        '                                                                            '{12}',
        '                                                                            {13};",
        '                                                        IdEmpresa,
        '                                                        FilaSeleccionada.Item(0),
        '                                                        FilaSeleccionada.Item(1),
        '                                                        FilaSeleccionada.Item(2),
        '                                                        FilaSeleccionada.Item(5),
        '                                                        FilaSeleccionada.Item(15),
        '                                                        FilaSeleccionada.Item(16),
        '                                                        FilaSeleccionada.Item(8),
        '                                                        FilaSeleccionada.Item(9),
        '                                                        FilaSeleccionada.Item(9),
        '                                                        FilaSeleccionada.Item(13),
        '                                                        FilaSeleccionada.Item(14),
        '                                                        Usuario,
        '                                                        FilaSeleccionada.Item(18)))
        '                IdAsiento = vbNullString
        '            End If
        '        Next
        '        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
        '        ActualizarAP()
        '    Else
        '        MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
        '    End If

        '    ActualizarAP()
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub
    Private Sub sbImprimir_Click(sender As Object, e As EventArgs)

        'Dim ds As New DataSet

        'Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
        'Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
        'Dim Informe As New xrNotasCreditoClientes

        'ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
        'Try
        '    Informe.DataSource = Nothing

        '    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimeNotasCreditoClientes ({0},'{1}','{2}')",
        '                                                        IdEmpresa,
        '                                                        Format(deFI.EditValue, "yyyy/MM/dd"),
        '                                                        Format(deFF.EditValue, "yyyy/MM/dd")), "EstadoCuentaAlumno")

        '    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
        '        Informe.xrpbLogo.Image = Nothing
        '    Else
        '        Dim Img() As Byte = Nothing
        '        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

        '        Dim ms As New MemoryStream(Img)
        '        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
        '        Informe.xrpbLogo.Image = Image.FromStream(ms)
        '    End If

        '    If Informe.RowCount > 0 Then
        '        Dim Reporte As New xfReportes
        '        Informe.Margins = Margenes
        '        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
        '        Informe.xrRazonSocial.Text = RazonSocial
        '        Informe.xlPeriodo.Text = String.Format("Período del: {0} al: {1}", Format(deFI.EditValue, "yyyy/MM/dd"), Format(deFF.EditValue, "yyyy/MM/dd"))
        '        Informe.CreateDocument()
        '        Reporte.WindowState = FormWindowState.Maximized
        '        DialogodeEspera.Close()
        '        Reporte.Show(Me)
        '    Else
        '        DialogodeEspera.Close()
        '        MessageBox.Show("No hay datos que imprimir.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information)
        '    End If
        'Catch ex As Exception
        '    DialogodeEspera.Close()
        '    MessageBox.Show(ex.Message, "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Error)
        'End Try
    End Sub

    Private Sub WindowsUIButtonPanel1_ButtonClick(sender As Object, e As XtraBars.Docking2010.ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Cargar"
                    ActualizarAP()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Crear"
                    Try
                        Limpiar()
                        tTC.EditValue = BuscarTC()
                        CargarAuxiliares()
                        xtcFormulario.SelectedTabPageIndex = 1
                        deFecha.Enabled = True
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Try
                        If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvDatos.GetFocusedRowCellValue("Contabilizado") Then
                            MsgBox("No se puede Borrar el registro porque esta Contabilizado", vbOKOnly, "Advertencia")
                            Exit Sub
                        ElseIf gvDatos.GetFocusedRowCellValue("Anulado") Then
                            MsgBox("No se puede Borrar el registro porque esta Anulado", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                                objnFG.EjecutarComando(String.Format("  Delete From faFacturasPagos 
                                                            Where id_empresa = {0} And 
                                                            IdFactura = '{1}' And
                                                            NoFactura = '{2}' And 
                                                            IdPago = {3}; ", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdFactura"),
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

                Case "Contabilizar"
                    Try
                        If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                            MsgBox("Usted no tiene permisos para utilizar esta acción", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        Dim RegistrosSeleccionados As Integer() = gvDatos.GetSelectedRows
                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvDatos.GetDataRow(Fila)
                                If FilaSeleccionada.Item(12) = vbNullString And FilaSeleccionada.Item(11) = False Then
                                    objnFG.EjecutarComando(String.Format("
                                                Execute spContabilizarNotadeDebito {0},
                                                                                    {1},
                                                                                    '{2}',
                                                                                    '{3}',
                                                                                    {4},
                                                                                    'Nota de Débito',
                                                                                    {5},
                                                                                    '{6}',
                                                                                    '{7}',
                                                                                    {8},
                                                                                    {9},
                                                                                    {10},
                                                                                    {11},
                                                                                    ' ',
                                                                                    '{12}',
                                                                                    {13};",
                                                                                                   IdEmpresa,
                                                                                                   FilaSeleccionada.Item(0),
                                                                                                   FilaSeleccionada.Item(1),
                                                                                                   FilaSeleccionada.Item(2),
                                                                                                   FilaSeleccionada.Item(5),
                                                                                                   FilaSeleccionada.Item(15),
                                                                                                   FilaSeleccionada.Item(16),
                                                                                                   FilaSeleccionada.Item(8),
                                                                                                   FilaSeleccionada.Item(9),
                                                                                                   FilaSeleccionada.Item(9),
                                                                                                   FilaSeleccionada.Item(13),
                                                                                                   FilaSeleccionada.Item(14),
                                                                                                   Usuario,
                                                                                                   FilaSeleccionada.Item(18)))
                                    IdAsiento = vbNullString
                                End If
                            Next
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try

                Case "Descontabilizar"
                    Try
                        If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                            MsgBox("Usted no tiene permisos para utilizar esta acción", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        Dim RegistrosSeleccionados As Integer() = gvDatos.GetSelectedRows
                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvDatos.GetDataRow(Fila)
                                If FilaSeleccionada.Item(1) <> vbNullString And FilaSeleccionada.Item(11) = True Then
                                    objnFG.EjecutarComando(String.Format("Execute spDescontabilizarNotaDebito {0},{1},'{2}','{3}'", IdEmpresa,
                                                             FilaSeleccionada.Item(0), FilaSeleccionada.Item(12), Usuario))
                                    IdAsiento = vbNullString
                                End If
                            Next
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try

                Case "Imprimir"
                    Dim ds2 As New DataSet
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrNotasDebitoClientes

                    ds2 = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Try
                        Informe.DataSource = Nothing
                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimeNotasDebitoClientes ({0},'{1}','{2}')",
                                                               IdEmpresa,
                                                               Format(deFI.EditValue, "yyyy/MM/dd"),
                                                               Format(deFF.EditValue, "yyyy/MM/dd")), "EstadoCuentaAlumno")
                        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                            Informe.xrpbLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        End If
                        If Informe.RowCount > 0 Then
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xlPeriodo.Text = String.Format("Período del: {0} al: {1}", Format(deFI.EditValue, "yyyy/MM/dd"), Format(deFF.EditValue, "yyyy/MM/dd"))
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            DialogodeEspera.Close()
                            MessageBox.Show("No hay datos que imprimir.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MessageBox.Show(ex.Message, "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try

                Case "Salir"
                    Me.Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Aceptar"
                    Try
                        If Validar() Then
                            If UtilizaCC Then
                                For i = 0 To gvRegistros.DataRowCount - 1
                                    If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                                        If gvRegistros.GetRowCellValue(i, "Centro Costo") = -1 Or gvRegistros.GetRowCellValue(i, "Centro Costo") = -1 Then
                                            MsgBox("No se puede grabar esta nota de débito porque la empresa utiliza centros de costos y algún registro afectado no selecciona ninguno, por favor verifique", vbOKOnly, "Advertencia")
                                            Exit Sub
                                        End If
                                    End If
                                Next
                            End If
                            IdProveedor = glueProveedor.EditValue
                            If GrabarAnticipo() Then
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                                Limpiar()
                                gcRegistros.DataSource = Nothing
                                gvRegistros.Columns.Clear()
                                CargarAuxiliares()
                                ActualizarAP()
                                xtcFormulario.SelectedTabPageIndex = 0
                                deFecha.Enabled = False
                                glueProveedor.EditValue = -1
                                glueTipoND.EditValue = -1
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try

                Case "Regresar"
                    Limpiar()
                    CargarAuxiliares()
                    xtcFormulario.SelectedTabPageIndex = 0
                    deFecha.Enabled = False

            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class