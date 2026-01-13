Imports System.IO
Imports DevExpress
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Public Class xfNotaCredito
    Dim objnFG As New nFuncionesGenerales

    Dim ColumnaModificad As String = String.Empty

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
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdPago,
                                                                Q1.IdCompra,
                                                                Q1.NoFactura,
                                                                Q1.IdDocumentoBanco,
                                                                Q1.Fecha,
                                                                Q1.IdProveedor,
                                                                Q2.[Razon Social],
                                                                Q1.[Tipo Pago],
                                                                Q1.IdTipoNC,
                                                                Q3.Descripcion As [Tipo NC],
                                                                Q1.Referencia,
                                                                Q1.Observacion As Descripcion,
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares]
                                                       From faComprasPagos As Q1
                                                       Inner Join ciProveedoresClasificacion As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.IdProveedor = Q4.TipoProveedor 
                                                       Inner Join ciProveedores As Q2 On Q4.IdProveedor = Q2.IdProveedor And Q4.id_empresa = Q2.id_empresa 
                                                       Inner Join cpTiposNotasCredito As Q3 On Q3.id_empresa = Q1.id_empresa And Q3.IdTipoNC = Q1.IdTipoNC 
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} And [Tipo Pago] = 'Nota de Crédito'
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
            ds = objnFG.Consultas(String.Format("Select	 Q3.TipoProveedor,
                                                         Q3.IdProveedor,
                                                         Q3.IdTipoProveedor,
                                                         Q1.RUC,
                                                         Q1.[Razon Social],
                                                         Q1.[Gran Contribuyente],
                                                         Q1.[Pago Retenciones],
                                                         Q4.[Cuenta Contable], 
                                                         Q2.Descripcion, 
                                                         Q1.[Dias Credito], 
                                                         Q1.Correo, 
                                                         Q1.Celular
                                            From ciProveedoresClasificacion As Q3
                                            Inner Join ciProveedores As Q1 On Q3.id_empresa = Q1.id_empresa And Q3.IdProveedor = Q1.IdProveedor 
                                            Inner Join ciTipoProveedor As Q4 On Q3.id_empresa = Q4.id_empresa And Q3.IdTipoProveedor = Q4.IdTipoProveedor
                                            Inner Join cCatalogoContable As Q2 On Q4.[Cuenta Contable] = Q2.Cuenta And Q1.id_empresa = Q2.id_empresa
                                            Where Q3.id_empresa = {0} And Q4.Activo = 1;", IdEmpresa), "Proveedores")
            gluevProveedor.Columns.Clear()
            glueProveedor.Properties.DataSource = ds.Tables(0)
            glueProveedor.Properties.ValueMember = "TipoProveedor"
            glueProveedor.Properties.DisplayMember = "Razon Social"
            gluevProveedor.OptionsView.ColumnAutoWidth = False
            gluevProveedor.BestFitColumns()
            glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select	Q1.IdTipoNC,
                                                        Q1.Descripcion,
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion As [Nombre Cuenta],
                                                        [Revierte IVA] 
                                                From cpTiposNotasCredito As Q1
                                                Inner Join cCatalogoContable As Q2 On Q1.[Cuenta Contable] = Q2.Cuenta And Q1.id_empresa = Q2.id_empresa 
                                                Where Q1.id_empresa = {0} ", IdEmpresa), "TiposNC")
            gluevTipoNC.Columns.Clear()
            glueTipoNC.Properties.DataSource = ds.Tables(0)
            glueTipoNC.Properties.ValueMember = "IdTipoNC"
            glueTipoNC.Properties.DisplayMember = "Descripcion"
            gluevTipoNC.OptionsView.ColumnAutoWidth = False
            gluevTipoNC.BestFitColumns()
            glueTipoNC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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

    Private Sub xfNotaCredito_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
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

            With Me.glueTipoNC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        tTC.EditValue = "0.0000"
        teDescripcion.Text = vbNullString
        tNoNC.EditValue = ""
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Limpiar()
        CargarAuxiliares()
        CargarAP()
        xtcFormulario.SelectedTabPageIndex = 0
        deFecha.Enabled = False
    End Sub

    Private Function Validar() As Boolean
        Try
            Validar = True
            If Val(tTC.EditValue) <= 0 Then
                MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                tTC.Select()
            ElseIf tNoNC.EditValue = vbNullString Or tNoNC.EditValue = "" Then
                MsgBox("Se debe de digitar el Número de Nota de Crédito para esta transacción", vbOKOnly, "Advertencia")
                Validar = False
                tNoNC.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
            ElseIf glueTipoNC.EditValue = -1 Or glueTipoNC.EditValue = 0 Then
                Validar = False
                MsgBox("Debe seleccionar el Tipo de Nota de Crédito para poder continuar", vbOKOnly, "Advertencia")
                glueTipoNC.Select()
            ElseIf teDescripcion.Text = "" Or teDescripcion.Text = vbNullString Then
                Validar = False
                MsgBox("Debe escribir la Descripción o Concepto de la Nota de Crédito para poder continuar", vbOKOnly, "Advertencia")
                teDescripcion.Select()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        Try
            If Validar() Then
                If UtilizaCC Then
                    For i = 0 To gvRegistros.DataRowCount - 1
                        If gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0 Then
                            If gvRegistros.GetRowCellValue(i, "Centro Costo") <= 0 Then
                                MsgBox("No se puede grabar esta nota de crédito porque la empresa utiliza centros de costos y algún registro afectado no selecciona ninguno, por favor verifique", vbOKOnly, "Advertencia")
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
                    xtcFormulario.SelectedTabPageIndex = 0
                    deFecha.Enabled = False
                    ActualizarAP()
                    glueProveedor.EditValue = -1
                    glueTipoNC.EditValue = -1
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarCompras()
        Dim dsm As New DataSet

        Try
            If glueProveedor.EditValue Is Nothing Then
                Exit Sub
            End If
            If glueProveedor.EditValue <> -1 Then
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
                                                                ((Q1.[Valor Cordobas]) 
                                                                - 
                                                                (COALESCE((
        	                                                        (SELECT	SUM(fcp.[Valor Cordobas])
        	                                                        FROM faComprasPagos AS fcp
        	                                                        WHERE fcp.id_empresa = Q1.id_empresa AND 
        	                                                        fcp.IdCompra = Q1.IdCompra AND fcp.Anulado = 0)
        	                                                        +
        	                                                        COALESCE((SELECT SUM(fcp.[Valor Cordobas])
        	                                                        FROM faComprasPagos AS fcp
        	                                                        WHERE fcp.id_empresa = Q1.id_empresa AND 
        	                                                        fcp.IdCompra = Q1.IdCompra AND 
        	                                                        fcp.Anulado = 1 AND fcp.[Fecha Anulado] >= CONVERT(DATE,'{2}')),0)
                                                                ),0))) As [Saldo Cordobas],
                                                                ((Q1.[Valor Dolares]) - 
                                                                (COALESCE((
			                                                        (SELECT	SUM(fcp.[Valor Dolares])
        	                                                        FROM faComprasPagos AS fcp
        	                                                        WHERE fcp.id_empresa = Q1.id_empresa AND 
        	                                                        fcp.IdCompra = Q1.IdCompra AND fcp.Anulado = 0)
        	                                                        +
        	                                                        COALESCE((SELECT SUM(fcp.[Valor Dolares])
        	                                                        FROM faComprasPagos AS fcp
        	                                                        WHERE fcp.id_empresa = Q1.id_empresa AND 
        	                                                        fcp.IdCompra = Q1.IdCompra AND 
        	                                                        fcp.Anulado = 1 AND fcp.[Fecha Anulado] >= CONVERT(DATE,'{2}')),0)
                                                                ),0))) As [Saldo Dolares],
                                                                0.0000 As [A Pagar C$], 
                                                                0.0000 As [A Pagar USD$],
                                                                CONVERT(INT,0) AS [Centro Costo]
                                                       From faCompras As Q1
                                                       Inner Join ciProveedoresClasificacion As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdProveedor = Q3.TipoProveedor
                                                       Inner Join ciProveedores As Q2 On Q3.IdProveedor = Q2.IdProveedor And Q3.id_empresa = Q2.id_empresa
                                                       Where Q1.id_empresa = {0} And Q1.IdProveedor = {1} And 
                                                       Q1.Pagada = 0 And Q1.Anulada = 0 And Q1.Contabilizado = 1 And
                                                       Q1.Fecha <= CONVERT(DATE,'{2}');",
                                                           IdEmpresa,
                                                           glueProveedor.EditValue,
                                                           Format(deFecha.EditValue, "yyyy/MM/dd")), "Compras")
                If dsm.Tables("Compras").Rows.Count > 0 Then
                    gcRegistros.DataSource = dsm.Tables("Compras")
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

                    gvRegistros.Columns("IdCompra").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("IdCompra").Width = 150
                    gvRegistros.Columns("NoFactura").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("NoFactura").Width = 90
                    gvRegistros.Columns("Fecha").OptionsColumn.AllowEdit = False
                    gvRegistros.Columns("Fecha").Width = 70
                    gvRegistros.Columns("Tasa Cambio").OptionsColumn.AllowEdit = True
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

                    ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualC.Mask.EditMask = "n2"
                    ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualC.DisplayFormat.FormatString = "n2"

                    ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                    ritPagoActualD.DisplayFormat.FormatString = "n2"
                    ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                    ritPagoActualD.Mask.EditMask = "n2"

                    gvRegistros.GroupSummary.Add()

                    gvRegistros.Columns.Item("Saldo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Cordobas", "{0:n4}")
                    gvRegistros.Columns.Item("Saldo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Dolares", "{0:n4}")
                    gvRegistros.Columns.Item("A Pagar C$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar C$", "{0:n4}")
                    gvRegistros.Columns.Item("A Pagar USD$").Summary.Add(Data.SummaryItemType.Sum, "A Pagar USD$", "{0:n4}")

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
        CargarCompras()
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

            If ColumnaModificad = "A Pagar C$" Then
                'Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", Math.Round((vSaldoPagarC / vTC), 4))
                Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", Math.Round((vSaldoPagarC / Val(tTC.EditValue)), 4))
            Else
                'Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", Math.Round((vSaldoPagarD * vTC), 4))
                Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", Math.Round((vSaldoPagarD * Val(tTC.EditValue)), 4))
            End If

            If vMoneda = "C$" Then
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
            MsgBox("No se puede realizar la grabación del Anticipo porque uno de los Valores a pagar esta en cero, por favor verifique")
            GrabarAnticipo = False
        ElseIf TotalCordobas = 0 And TotalDolares = 0 Then
            MsgBox("No puede grabar el Anticipo ya que los valores totales a pagar son iguales a cero, por favor verifique", vbOKOnly, "Advertencia")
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
                                                                Execute spComprasPagoNC {0},@IdPago OUTPUT,'{2}','{3}','{4}','{5}','{6}','{7}',{8},'{9}','{10}',{11},{12},{13},{14},'{15}',{16},'{17}'
                                                                Execute [spContabilizarNotadeCreditoCxP] {0},@IdPago,'{2}','{3}',{5},'{7}',{8},'{9}','{10}',{11},{12},{13},{14},@IdAsiento OUTPUT,'{15}';
	                                                            COMMIT TRAN
                                                            END TRY
                                                            BEGIN CATCH
	                                                            SET @Error = ERROR_MESSAGE()
	                                                            RAISERROR(@Error,16,1)
	                                                            ROLLBACK TRAN
                                                            END CATCH;",
                                                         IdEmpresa,
                                                         IdPago,
                                                         gvRegistros.GetRowCellValue(i, "IdCompra"),
                                                         gvRegistros.GetRowCellValue(i, "NoFactura"),
                                                         tNoNC.EditValue,
                                                         glueProveedor.EditValue,
                                                         Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                         "Nota de Crédito",
                                                         glueTipoNC.EditValue,
                                                         tNoNC.EditValue,
                                                         IIf(gvRegistros.GetRowCellValue(i, "Moneda") = "C$", "CORDOBAS", "DOLARES"),
                                                         Val(tTC.EditValue),
                                                         Val(tTC.EditValue),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar C$"),
                                                         gvRegistros.GetRowCellValue(i, "A Pagar USD$"),
                                                         Usuario,
                                                         gvRegistros.GetRowCellValue(i, "Centro Costo"),
                                                         teDescripcion.Text))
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
            'If (gvRegistros.GetRowCellValue(i, "A Pagar C$") <= 0 And gvRegistros.GetRowCellValue(i, "A Pagar USD$") > 0) Or
            '    (gvRegistros.GetRowCellValue(i, "A Pagar USD$") <= 0 And gvRegistros.GetRowCellValue(i, "A Pagar C$") > 0) Then
            '    J = J + 1
            'End If
            'If (gvRegistros.GetRowCellValue(i, "A Pagar C$") <= 0 And gvRegistros.GetRowCellValue(i, "Moneda") = "C$") Or
            '   (gvRegistros.GetRowCellValue(i, "A Pagar USD$") <= 0 And gvRegistros.GetRowCellValue(i, "Moneda") = "USD$") Then
            '    J = J + 1
            'End If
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

            If e.Column.FieldName.ToString = "A Pagar USD$" Then
                ColumnaModificad = "A Pagar USD$"
            End If
            If e.Column.FieldName.ToString = "A Pagar C$" Then
                ColumnaModificad = "A Pagar C$"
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
            tTC.EditValue = BuscarTC()
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            CargarAuxiliares()
            xtcFormulario.SelectedTabPageIndex = 1
            deFecha.Enabled = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbExit_Click(sender As Object, e As EventArgs) Handles sbExit.Click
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
            ElseIf gvDatos.GetFocusedRowCellValue("Anulado") Then
                MsgBox("No se puede Borrar el registro porque esta Anulado", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If MsgBox("¿Esta seguro que desea Borrar el Documento?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                    objnFG.EjecutarComando(String.Format("  Delete From faComprasPagos 
                                                            Where id_empresa = {0} And 
                                                            IdCompra = '{1}' And
                                                            NoFactura = '{2}' And 
                                                            IdPago = {3}; ", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdCompra"),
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

    Private Sub gvRegistros_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvRegistros.RowUpdated
        'objnFG.EjecutarComando(String.Format("Update faCompras Set [Tasa Cambio] = {0} Where id_empresa = {1} And IdCompra = {2}", gvDatos.GetFocusedRowCellValue("Tasa Cambio"),
        '                                     IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdCompra")))
    End Sub

    Private Sub glueProveedor_Popup(sender As Object, e As EventArgs) Handles glueProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTipoNC_Popup(sender As Object, e As EventArgs) Handles glueTipoNC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub sbContabilizar_Click(sender As Object, e As EventArgs) Handles sbContabilizar.Click
        Try
            'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
            If PermisoAdministrador = False Then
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
                    If FilaSeleccionada.Item("AsientoContable") = vbNullString And FilaSeleccionada.Item("Contabilizado") = False Then
                        objnFG.EjecutarComando(String.Format("
                                                DECLARE @Error  NVARCHAR(4000);

                                                BEGIN TRAN
                                                BEGIN TRY
                                                    Execute [spContabilizarNotadeCreditoCxP] {0},{1},'{2}','{3}',{4},'{5}',{6},'{7}','{8}',{9},{10},{11},{12},'{13}','{14}';
	                                                COMMIT TRAN
                                                END TRY
                                                BEGIN CATCH
	                                                SET @Error = ERROR_MESSAGE()
	                                                RAISERROR(@Error,16,1)
	                                                ROLLBACK TRAN
                                                END CATCH;",
                                                IdEmpresa,
                                                FilaSeleccionada.Item("IdPago"),
                                                FilaSeleccionada.Item("IdCompra"),
                                                FilaSeleccionada.Item("NoFactura"),
                                                FilaSeleccionada.Item("IdProveedor"),
                                                FilaSeleccionada.Item("Tipo Pago"),
                                                FilaSeleccionada.Item("IdTipoNC"),
                                                FilaSeleccionada.Item("Referencia"),
                                                FilaSeleccionada.Item("Moneda"),
                                                FilaSeleccionada.Item("Tasa Cambio"),
                                                FilaSeleccionada.Item("Tasa Cambio Paralelo"),
                                                FilaSeleccionada.Item("Valor Cordobas"),
                                                FilaSeleccionada.Item("Valor Dolares"),
                                                "",
                                                Usuario))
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
    End Sub

    Private Sub sbDescontabilizar_Click(sender As Object, e As EventArgs) Handles sbDescontabilizar.Click
        Try
            'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
            If PermisoAdministrador = False Then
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
                    If FilaSeleccionada.Item("AsientoContable") <> vbNullString And FilaSeleccionada.Item("Contabilizado") = True Then
                        objnFG.EjecutarComando(String.Format("Execute [spDescontabilizarNotaCreditoCxP] {0},{1},'{2}','{3}'", IdEmpresa,
                                                 FilaSeleccionada.Item("IdPago"), FilaSeleccionada.Item("AsientoContable"), Usuario))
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
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim ds As New DataSet

        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
        Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
        Dim Informe As New xrNotasCreditoCxP

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
        Try
            Informe.DataSource = Nothing

            Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM dbo.fImprimeNotasCreditoCxP ({0},'{1}','{2}')",
                                                                IdEmpresa,
                                                                Format(deFI.EditValue, "yyyy/MM/dd"),
                                                                Format(deFF.EditValue, "yyyy/MM/dd")), "NotasCreditoCxP")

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
                MessageBox.Show("No hay datos que imprimir.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MessageBox.Show(ex.Message, "Compras", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class