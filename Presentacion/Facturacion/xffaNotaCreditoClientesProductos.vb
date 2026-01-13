Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Public Class xffaNotaCreditoClientesProductos
    Dim objnFG As New nFuncionesGenerales
    Public Grabada As Boolean = False

    Public Sub New()
        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
    End Sub

    Private Sub xffaNotaCreditoClientesProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub CargarProductos(IdFactura As String)
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  Q2.Moneda,
                                                                Q1.IdEquipoProducto,
                                                                Q1.[Nombre Producto],
                                                                Q1.Cantidad,
                                                                Q1.[Descuento %],
                                                                IIF(Q2.Moneda = 'Cordobas',Q1.[Precio Unitario],Q1.[Precio Unitario USD]) As Precio,    
                                                                IIF(Q2.Moneda = 'Cordobas',Q1.[Descuento Valor],Q1.[Descuento Valor USD]) As Descuento,    
                                                                IIF(Q2.Moneda = 'Cordobas',Q1.[IVA],Q1.[IVA USD]) As IVA,    
                                                                IIF(Q2.Moneda = 'Cordobas',Q1.[Total Factura],Q1.[Total Factura USD]) As Total,  
                                                                0.00 As [Devolver], 
                                                                0.0000 As [Total Devolucion]
                                                        From faFacturasDetalle As Q1 
                                                        Inner Join faFacturas As Q2 On 
                                                            Q2.id_empresa = Q1.id_empresa And 
                                                            Q2.IdFactura = Q1.IdFactura
                                                        Where Q1.id_empresa = {0} And Q1.IdFactura = '{1}';",
                                                       IdEmpresa, IdFactura), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Facturas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                gvRegistros.Columns("IdEquipoProducto").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdEquipoProducto").Width = 70
                gvRegistros.Columns("Nombre Producto").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Nombre Producto").Width = 150
                gvRegistros.Columns("Cantidad").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Cantidad").Width = 70
                gvRegistros.Columns("Descuento %").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Descuento %").Width = 90
                gvRegistros.Columns("Precio").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Precio").Width = 70
                gvRegistros.Columns("Descuento").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Descuento").Width = 70
                gvRegistros.Columns("IVA").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IVA").Width = 70
                gvRegistros.Columns("Devolver").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Devolver").Width = 70
                gvRegistros.Columns("Total Devolucion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Total Devolucion").Width = 100

                gvRegistros.GroupSummary.Add()

                gvRegistros.Columns.Item("Descuento").Summary.Add(Data.SummaryItemType.Sum, "Descuento", "{0:n2}")
                gvRegistros.Columns.Item("IVA").Summary.Add(Data.SummaryItemType.Sum, "IVA", "{0:n2}")
                gvRegistros.Columns.Item("Total Devolucion").Summary.Add(Data.SummaryItemType.Sum, "Total Devolucion", "{0:n4}")
            Else
                MsgBox("No hay productos asociados a esta factura, por favor revise", vbOKOnly, "Advertencia")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvRegistros.ValidateRow
        Try
            Dim Vista As GridView = CType(sender, GridView)
            Dim dTotalDev As Double = 0.0000
            Dim dTotalAcum As Double = gvRegistros.Columns("Total Devolucion").SummaryItem.SummaryValue

            'Dim cMoneda As GridColumn = Vista.Columns("Moneda")
            Dim cPrecio As GridColumn = Vista.Columns("Precio")
            Dim cDevolver As GridColumn = Vista.Columns("Devolver")
            Dim cDescPorc As GridColumn = Vista.Columns("Descuento %")
            Dim cIVA As GridColumn = Vista.Columns("IVA")
            Dim cTotal As GridColumn = Vista.Columns("Total Devolucion")
            Dim cCantidad As GridColumn = Vista.Columns("Cantidad")
            Dim cTotalFacturaProducto As GridColumn = Vista.Columns("Total")

            'Dim vMoneda As String = CType(Vista.GetRowCellValue(e.RowHandle, cMoneda), String)
            Dim vPrecio As Double = CType(Vista.GetRowCellValue(e.RowHandle, cPrecio), Double)
            Dim vDevolver As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDevolver), Double)
            Dim vDescPorc As Double = CType(Vista.GetRowCellValue(e.RowHandle, cDescPorc), Double)
            Dim vIVA As Double = CType(Vista.GetRowCellValue(e.RowHandle, cIVA), Double)
            Dim vTotal As Double = CType(Vista.GetRowCellValue(e.RowHandle, cTotal), Double)
            Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)
            Dim vTotalFacturaProducto As Double = CType(Vista.GetRowCellValue(e.RowHandle, cTotalFacturaProducto), Double)

            'If vMoneda = "Cordobas" Then
            '    Vista.SetRowCellValue(e.RowHandle, "A Pagar USD$", vSaldoPagarC / vTC)
            'Else
            '    Vista.SetRowCellValue(e.RowHandle, "A Pagar C$", vSaldoPagarD * vTC)
            'End If

            If Grabada = False Then
                If vIVA > 0 Then
                    dTotalDev = ((vDevolver * vPrecio) - ((vDevolver * vPrecio) * (vDescPorc / 100))) +
                            (((vDevolver * vPrecio) - ((vDevolver * vPrecio) * (vDescPorc / 100))) * 0.15)
                Else
                    dTotalDev = ((vDevolver * vPrecio) - ((vDevolver * vPrecio) * (vDescPorc / 100)))
                End If
                If (dTotalAcum + dTotalDev) > Val(teSaldoCordobas.EditValue) And teMonedaFactura.EditValue = "Cordobas" Then
                    e.Valid = False
                    Vista.SetColumnError(cDevolver, "La cantidad a devolver no puede ser mayor que la cantidad facturada, por favor verifique")
                End If
                If (dTotalAcum + dTotalDev) > Val(teSaldoDolares.EditValue) And teMonedaFactura.EditValue = "Dolares" Then
                    e.Valid = False
                    Vista.SetColumnError(cDevolver, "La cantidad a devolver no puede ser mayor que la cantidad facturada, por favor verifique")
                End If
                Vista.SetRowCellValue(e.RowHandle, "Total Devolucion", dTotalDev)

                If vDevolver > vCantidad Then
                    e.Valid = False
                    Vista.SetColumnError(cDevolver, "La cantidad a devolver no puede ser mayor que la cantidad facturada, por favor verifique")
                End If
                If vTotal > vTotalFacturaProducto Then
                    e.Valid = False
                    Vista.SetColumnError(cTotal, "El Valor total de la devolución para este producto no debe ser mayor que el total del producto, por favor verifique")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Function GrabarAnticipo() As Boolean
        Dim TotalDevolucion As Double = gvRegistros.Columns("Total Devolucion").SummaryItem.SummaryValue
        'Dim TotalDolares As Double = gvRegistros.Columns("A Pagar USD$").SummaryItem.SummaryValue
        Dim i As Integer
        Dim Contador As Integer = 0
        Dim IdPago As Integer = 0
        Dim ds As New DataSet
        Dim IVACordobas As Double = 0
        Dim IVADolares As Double = 0
        Dim SubTotalCordobas As Double = 0
        Dim SubTotalDolares As Double = 0
        Dim ValorCordobas As Double = 0
        Dim ValorDolares As Double = 0

        If TotalDevolucion <= 0 Then
            MsgBox("El total de la nota de crédito no puede ser cero o menor, por favor verifique")
            GrabarAnticipo = False
            Grabada = False
        ElseIf TotalDevolucion > Val(teSaldoCordobas.EditValue) And teMonedaFactura.EditValue = "Cordobas" Then
            MsgBox("El total de la devolución no puede ser mayor que el saldo en córdobas, por favor verifique")
            GrabarAnticipo = False
            Grabada = False
        ElseIf TotalDevolucion > Val(teSaldoDolares.EditValue) And teMonedaFactura.EditValue = "Dolares" Then
            MsgBox("El total de la devolución no puede ser mayor que el saldo en dólares, por favor verifique")
            GrabarAnticipo = False
            Grabada = False
        Else
            Try
                For i = 0 To gvRegistros.DataRowCount - 1
                    If gvRegistros.GetRowCellValue(i, "Devolver") > 0 And gvRegistros.GetRowCellValue(i, "Total Devolucion") > 0 Then
                        If teMonedaFactura.EditValue = "Cordobas" Then
                            SubTotalCordobas = ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento"))
                            IVACordobas = (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15)
                            ValorCordobas = ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) + (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15)
                            SubTotalDolares = SubTotalCordobas / Val(teTCNC.EditValue)
                            IVADolares = IVACordobas / Val(teTCNC.EditValue)
                            ValorDolares = ValorCordobas / Val(teTCNC.EditValue)
                        Else
                            SubTotalDolares = ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento"))
                            IVADolares = (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15)
                            ValorDolares = ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) + (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15)
                            SubTotalCordobas = SubTotalDolares * Val(teTCNC.EditValue)
                            IVACordobas = IVADolares * Val(teTCNC.EditValue)
                            ValorCordobas = ValorDolares * Val(teTCNC.EditValue)
                        End If
                        objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD; 
                                                              DECLARE @IdPago		INT = {33},
                                                                      @Contador     INT = {32};  
                                                              DECLARE @IdAsiento	VARCHAR(50)
                                                              DECLARE @Error		NVARCHAR(4000)

                                                              BEGIN TRAN
                                                              BEGIN TRY
                                                                  IF @Contador = 0
                                                                  Begin
	                                                                Execute spFacturasPagoNC {0},@IdPago OUTPUT,'{2}','{3}',{4},'{5}','{6}',{7},'{8}','{9}',{10},{11},{12},'{13}','{14}','{15}',{16},{17};
                                                                    Execute spContabilizarNotadeCredito {0},@IdPago,'{2}','{3}',{4},'{6}',{7},'{8}','{9}',{10},{10},{11},{12},@IdAsiento OUTPUT,'{15}',{16};
                                                                    Execute spFacturasPagosProductos {0},@IdPago,'{2}','{3}','{18}','{19}',{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},0,'{9}',{10},{10},'{15}',{34}
                                                                  End
                                                                  Else
                                                                  Begin
                                                                    Execute spFacturasPagosProductos {0},@IdPago,'{2}','{3}','{18}','{19}',{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},0,'{9}',{10},{10},'{15}',{34}   
                                                                  End
	                                                              COMMIT TRAN
                                                              END TRY
                                                              BEGIN CATCH
	                                                              SET @Error = ERROR_MESSAGE()
	                                                              RAISERROR(@Error,16,1)
	                                                              ROLLBACK TRAN
                                                              END CATCH;",
                                                         IdEmpresa,
                                                         IdPago,
                                                         teIdFactura.EditValue,
                                                         teNoFactura.EditValue,
                                                         teIdCliente.EditValue,
                                                         Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                         "Nota de Crédito",
                                                         teIdTipoNC.EditValue,
                                                         teNoNC.EditValue,
                                                         IIf(teMonedaFactura.EditValue = "Cordobas", "CORDOBAS", "DOLARES"),
                                                         teTCNC.EditValue,
                                                         IIf(teMonedaFactura.EditValue = "Cordobas", TotalDevolucion, (TotalDevolucion * Val(teTCNC.EditValue))),
                                                         IIf(teMonedaFactura.EditValue = "Dolares", TotalDevolucion, (TotalDevolucion / Val(teTCNC.EditValue))),
                                                         teDescripcionNC.EditValue,
                                                         "",
                                                         Usuario,
                                                         Val(teCentroCosto.EditValue),
                                                         IIf(teIdPV.EditValue <= 0, 0, teIdPV.EditValue),
                                                         gvRegistros.GetRowCellValue(i, "IdEquipoProducto"),
                                                         gvRegistros.GetRowCellValue(i, "Nombre Producto"),
                                                         gvRegistros.GetRowCellValue(i, "Devolver"),
                                                         IIf(teMonedaFactura.EditValue = "Cordobas", gvRegistros.GetRowCellValue(i, "Precio"), 0),
                                                         IIf(teMonedaFactura.EditValue = "Cordobas", gvRegistros.GetRowCellValue(i, "Descuento"), 0),
                                                         gvRegistros.GetRowCellValue(i, "Descuento %"),
                                                         SubTotalCordobas, 'IIf(teMonedaFactura.EditValue = "Cordobas", ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")), 0),
                                                         IVACordobas, 'IIf(teMonedaFactura.EditValue = "Cordobas", (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15), 0),
                                                         ValorCordobas, 'IIf(teMonedaFactura.EditValue = "Cordobas", ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) + (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15), 0),
                                                         IIf(teMonedaFactura.EditValue = "Cordobas", 0, gvRegistros.GetRowCellValue(i, "Precio")),
                                                         IIf(teMonedaFactura.EditValue = "Cordobas", 0, gvRegistros.GetRowCellValue(i, "Descuento")),
                                                         SubTotalDolares, 'IIf(teMonedaFactura.EditValue = "Cordobas", 0, ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento"))),
                                                         IVADolares, 'IIf(teMonedaFactura.EditValue = "Cordobas", 0, (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15)),
                                                         ValorDolares, 'IIf(teMonedaFactura.EditValue = "Cordobas", 0, ((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) + (((gvRegistros.GetRowCellValue(i, "Devolver") * gvRegistros.GetRowCellValue(i, "Precio")) - gvRegistros.GetRowCellValue(i, "Descuento")) * 0.15)),
                                                         Contador,
                                                         IdPago,
                                                         Val(teIdBodega.EditValue)))
                        If Contador = 0 Then
                            ds = objnFG.Consultas(String.Format("
                            Select  IdPago
                            From faFacturasPagosProductos 
                            Where id_empresa = {0} And IdFactura = '{1}' And NoFactura = '{2}' And 
                            Id = '{3}'
                            ", IdEmpresa,
                               teIdFactura.EditValue,
                               teNoFactura.EditValue,
                               gvRegistros.GetRowCellValue(i, "IdEquipoProducto")), "Val")
                            IdPago = ds.Tables(0).Rows(0).Item(0)
                        End If
                        Contador = Contador + 1
                    End If
                Next i
                GrabarAnticipo = True
                Grabada = True
            Catch ex As Exception
                MsgBox(ex.Message)
                GrabarAnticipo = False
                Grabada = False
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

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Aceptar"
                    Try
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
                        'IdProveedor = glueProveedor.EditValue
                        If GrabarAnticipo() Then
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            Me.Close()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try

                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class