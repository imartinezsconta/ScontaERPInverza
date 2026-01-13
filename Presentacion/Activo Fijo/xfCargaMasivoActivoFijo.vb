Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaMasivoActivoFijo
    Dim objnFG As New nFuncionesGenerales
    Dim objeCMI As New eafCargaMasiva
    Dim objnAF As New nActivoFijo

    Dim NoEntrada As String = String.Empty

    Private Function ValidarEmpresa() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "id_empresa") <> IdEmpresa Then
                    MsgBox("El Id de la empresa del archivo no corresponde con la Empresa actual, por favor verifique, IdEmpresa Errado: " & gvRegistros.GetRowCellValue(i, "IdEmpresa"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdEmpresa")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarFecha() As Boolean
        Try
            Dim ds As New DataSet
            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("   SET DATEFORMAT DMY; 
                                                        IF NOT EXISTS(Select Cerrado From cPeriodoFiscal Where id_empresa = {0} And Año = {1})
                                                        Begin 
                                                                Select 0 As Cerrado 
                                                        End 
                                                        Else 
                                                        Begin
                                                                Select Case When Cerrado Is Null Then 0 Else Cerrado End 
                                                                From cPeriodoFiscal 
                                                                Where id_empresa = {0} And Año = {1} And
                                                                Mes = {2} 
                                                        End;",
                                                    IdEmpresa, Year(gvRegistros.GetRowCellValue(i, "Fecha")), Month(gvRegistros.GetRowCellValue(i, "Fecha"))), "Valida")
                If ds.Tables(0).Rows(0).Item(0) = True Then
                    MsgBox("El Mes correspondiente a la Fecha de la Factura se encuentra Cerrado, por favor verifique, la Fecha es: " & gvRegistros.GetRowCellValue(i, "Fecha"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Fecha")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarClasificacion() As Boolean
        Try
            Dim ds As New DataSet
            Dim Clasificacion As String
            Dim ClasificacionAux As String = ""
            Dim Contador As Integer = 0

            For i = 0 To gvRegistros.DataRowCount - 1
                Clasificacion = gvRegistros.GetRowCellValue(i, "Clasificacion")

                If Clasificacion = "" And Clasificacion = vbNullString Then
                    MsgBox("La Clasificación no puede ser un campo vacío o nulo, por favor verifique", vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Clasificacion")
                    Return False
                End If

                ds = objnFG.Consultas(String.Format("   Select Clasificacion From afClasificacion 
                                                        Where id_empresa = {0} And Clasificacion = {1} And
                                                        Transaccional = 0;",
                                                    IdEmpresa, Clasificacion), "Valida")
                If ds.Tables(0).Rows.Count > 0 Then
                    MsgBox("La Clasificación Asociada al Activo no es Transaccional, por favor verifique y utilice un código de clasificación que si lo sea", vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Clasificacion")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarCantidad() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Cantidad") <> 1 Then
                    MsgBox("La Cantidad debe de ser igual a 1, por favor verifique, Cantidad Errada: " & gvRegistros.GetRowCellValue(i, "Cantidad"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Cantidad")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarPrecio() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Sub Total Compra") < 0 Then
                    MsgBox("El Valor del Activo debe de ser mayor que Cero, por favor verifique, Valor errado: " & gvRegistros.GetRowCellValue(i, "Sub Total Compra"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("[Sub Total Compra]")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarSubTotal() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If (gvRegistros.GetRowCellValue(i, "Valor Inicial Compra") -
                    gvRegistros.GetRowCellValue(i, "Valor Venta Inicial") -
                    gvRegistros.GetRowCellValue(i, "Valor Baja Inicial") -
                    gvRegistros.GetRowCellValue(i, "Depreciacion Inicial")) <> gvRegistros.GetRowCellValue(i, "Sub Total Compra") Then
                    MsgBox("El Valor del Activo no corresponde con la sumatoria de Saldo Inicial de Compra con las operaciones por Venta, Baja o Depreciación Inicial, por favor verifique, Valor errado: " & gvRegistros.GetRowCellValue(i, "Sub Total Compra"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("[Sub Total Compra]")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarProveedor() As Boolean
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select Coalesce(Count(IdProveedor),0) From ciProveedores Where id_empresa = {0}", IdEmpresa), "Proveedores")
            If ds.Tables(0).Rows.Count > 0 Then
                Return True
            Else
                MsgBox("No existe ningún Proveedor grabado y debe de existir uno para poder continuar", vbOKOnly, "Advertencia")
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarCadaProveedor(IdProveedor As Integer) As Boolean
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select Coalesce(Count(IdProveedor),0) From ciProveedores Where id_empresa = {0} AND IdProveedor = {1}", IdEmpresa, IdProveedor), "Proveedores")
            If ds.Tables(0).Rows.Count > 0 Then
                Return True
            Else
                MsgBox("No existe ningún Proveedor grabado con el Id indicado, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                                                    SELECT [id_empresa]
                                                          ,[IdLoteActivo]
                                                          ,[Descripcion]
                                                          ,[Fecha]
                                                          ,[Fecha Ingreso]
                                                          ,[IdProveedor]
                                                          ,[Moneda]
                                                          ,[Tasa Cambio]
                                                          ,[No Factura]
                                                          ,[No Cheque]
                                                          ,[IdLoteDetalle]
                                                          ,[Etiqueta]
                                                          ,[Nombre Activo]
                                                          ,[No Factura Detalle]
                                                          ,[No Cheque Detalle]
                                                          ,[Nombre Proveedor]
                                                          ,[Clasificacion]
                                                          ,[Vida Util]
                                                          ,[Cantidad]
                                                          ,[Valor Inicial Compra]
                                                          ,[Valor Venta Inicial]
                                                          ,[Valor Baja Inicial]
                                                          ,[Depreciacion Inicial]
                                                          ,[Sub Total Compra]
                                                          --,[IVA]
                                                          --,[Sub Total Compra Dolares]
                                                          --,[Depreciacion Inicial Dolares]
                                                          --,[IVA Dolares]
                                                          ,[No VIN]
                                                          ,[No Motor]
                                                          ,[Chasis]
                                                          ,[Placa]
                                                          ,[Modelo]
                                                          ,[Marca]
                                                          ,[Serie]
                                                          ,[Carga Inicial]
                                                          ,[uc]
                                                          ,[um]
                                                          ,[fc]
                                                          ,[fm]
                                                      FROM [dbo].[afCargaMasiva]
                                                      WHERE id_empresa = {0} AND IdLoteActivo = 0;", IdEmpresa), "CargaInventario")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfCargaMasivoActivoFijo_Load(sender As Object, e As EventArgs) Handles Me.Load
        wuiBotones.Buttons(0).Properties.Enabled = True
        wuiBotones.Buttons(1).Properties.Enabled = True
        wuiBotones.Buttons(2).Properties.Enabled = True
        wuiBotones.Buttons(3).Properties.Enabled = True
        wuiBotones.Buttons(4).Properties.Enabled = False
        wuiBotones.Buttons(5).Properties.Enabled = True
        ActualizarAP()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Pegar"
                    gvRegistros.PasteFromClipboard()
                    gvRegistros.BestFitColumns()
                Case "Limpiar"
                    If MsgBox("¿Esta Seguro que desea Limpiar los Datos reflejados", vbYesNo, "Por favor elija su opción") Then
                        gvRegistros.Columns.Clear()
                        ActualizarAP()
                        NoEntrada = String.Empty
                    Else
                        Exit Sub
                    End If
                Case "Validar"
                    If Not ValidarEmpresa() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarFecha() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarClasificacion() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCantidad() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarPrecio() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarProveedor() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarSubTotal() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        Dim sFecha As String
                        Dim sFechaI As String
                        Dim IdLoteActivo As Integer = 0
                        Dim IdLoteDetalle As Integer = 0
                        Dim Etiqueta As String = String.Empty

                        For i = 0 To gvRegistros.DataRowCount - 1
                            If i = 0 Then
                                IdLoteActivo = gvRegistros.GetRowCellValue(i, "IdLoteActivo")
                            End If

                            If Not ValidarCadaProveedor(gvRegistros.GetRowCellValue(i, "IdProveedor")) Then
                                wuiBotones.Buttons(4).Properties.Enabled = False
                                Exit Sub
                            End If

                            sFecha = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetRowCellValue(i, "Fecha")), "0000"), Format(Month(gvRegistros.GetRowCellValue(i, "Fecha")), "00"), Format(Microsoft.VisualBasic.Day(gvRegistros.GetRowCellValue(i, "Fecha")), "00"))
                            sFechaI = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetRowCellValue(i, "Fecha Ingreso")), "0000"), Format(Month(gvRegistros.GetRowCellValue(i, "Fecha Ingreso")), "00"), Format(Microsoft.VisualBasic.Day(gvRegistros.GetRowCellValue(i, "Fecha Ingreso")), "00"))

                            objeCMI.IdEmpresa = IdEmpresa
                            objeCMI.IdLoteActivo = IdLoteActivo
                            objeCMI.Descripcion = gvRegistros.GetRowCellValue(i, "Descripcion")
                            objeCMI.Fecha = sFecha
                            objeCMI.FechaIngreso = sFechaI
                            objeCMI.IdProveedor = gvRegistros.GetRowCellValue(i, "IdProveedor")
                            objeCMI.Moneda = gvRegistros.GetRowCellValue(i, "Moneda")
                            objeCMI.TasaCambio = gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                            objeCMI.NoFactura = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "No Factura")), "", gvRegistros.GetRowCellValue(i, "No Factura"))
                            objeCMI.NoCheque = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "No Cheque")), "", gvRegistros.GetRowCellValue(i, "No Cheque"))
                            objeCMI.IdLoteDetalle = gvRegistros.GetRowCellValue(i, "IdLoteDetalle")
                            objeCMI.Etiqueta = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Etiqueta")), "", gvRegistros.GetRowCellValue(i, "Etiqueta"))
                            objeCMI.NombreActivo = gvRegistros.GetRowCellValue(i, "Nombre Activo")
                            objeCMI.NoFacturaDetalle = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "No Factura Detalle")), "", gvRegistros.GetRowCellValue(i, "No Factura Detalle"))
                            objeCMI.NoChequeDetalle = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "No Cheque Detalle")), "", gvRegistros.GetRowCellValue(i, "No Cheque Detalle"))
                            objeCMI.NombreProveedor = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Nombre Proveedor")), "", gvRegistros.GetRowCellValue(i, "Nombre Proveedor"))
                            objeCMI.Clasificacion = gvRegistros.GetRowCellValue(i, "Clasificacion")
                            objeCMI.VidaUtil = gvRegistros.GetRowCellValue(i, "Vida Util")
                            objeCMI.Cantidad = gvRegistros.GetRowCellValue(i, "Cantidad")
                            objeCMI.Ventas = 0
                            objeCMI.Bajas = 0
                            If gvRegistros.GetRowCellValue(i, "Moneda") = "C$" Then
                                objeCMI.ValorInicialCompra = gvRegistros.GetRowCellValue(i, "Valor Inicial Compra")
                                objeCMI.ValorVentaInicial = gvRegistros.GetRowCellValue(i, "Valor Venta Inicial")
                                objeCMI.ValorBajaInicial = gvRegistros.GetRowCellValue(i, "Valor Baja Inicial")
                                objeCMI.DepreciacionInicial = gvRegistros.GetRowCellValue(i, "Depreciacion Inicial")
                                objeCMI.SubTotalCompras = gvRegistros.GetRowCellValue(i, "Sub Total Compra")

                                objeCMI.ValorInicialCompraD = gvRegistros.GetRowCellValue(i, "Valor Inicial Compra") / gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.ValorVentaInicialD = gvRegistros.GetRowCellValue(i, "Valor Venta Inicial") / gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.ValorBajaInicialD = gvRegistros.GetRowCellValue(i, "Valor Baja Inicial") / gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.DepreciacionInicialD = gvRegistros.GetRowCellValue(i, "Depreciacion Inicial") / gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.SubTotalComprasDolares = gvRegistros.GetRowCellValue(i, "Sub Total Compra") / gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                            Else
                                objeCMI.ValorInicialCompra = gvRegistros.GetRowCellValue(i, "Valor Inicial Compra") * gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.ValorVentaInicial = gvRegistros.GetRowCellValue(i, "Valor Venta Inicial") * gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.ValorBajaInicial = gvRegistros.GetRowCellValue(i, "Valor Baja Inicial") * gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.DepreciacionInicial = gvRegistros.GetRowCellValue(i, "Depreciacion Inicial") * gvRegistros.GetRowCellValue(i, "Tasa Cambio")
                                objeCMI.SubTotalCompras = gvRegistros.GetRowCellValue(i, "Sub Total Compra") * gvRegistros.GetRowCellValue(i, "Tasa Cambio")

                                objeCMI.ValorInicialCompraD = gvRegistros.GetRowCellValue(i, "Valor Inicial Compra")
                                objeCMI.ValorVentaInicialD = gvRegistros.GetRowCellValue(i, "Valor Venta Inicial")
                                objeCMI.ValorBajaInicialD = gvRegistros.GetRowCellValue(i, "Valor Baja Inicial")
                                objeCMI.DepreciacionInicialD = gvRegistros.GetRowCellValue(i, "Depreciacion Inicial")
                                objeCMI.SubTotalComprasDolares = gvRegistros.GetRowCellValue(i, "Sub Total Compra")
                            End If
                            objeCMI.NoVIN = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "No VIN")), "", gvRegistros.GetRowCellValue(i, "No VIN"))
                            objeCMI.NoMotor = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "No Motor")), "", gvRegistros.GetRowCellValue(i, "No Motor"))
                            objeCMI.Chasis = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Chasis")), "", gvRegistros.GetRowCellValue(i, "Chasis"))
                            objeCMI.Placa = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Placa")), "", gvRegistros.GetRowCellValue(i, "Placa"))
                            objeCMI.Modelo = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Modelo")), "", gvRegistros.GetRowCellValue(i, "Modelo"))
                            objeCMI.Marca = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Marca")), "", gvRegistros.GetRowCellValue(i, "Marca"))
                            objeCMI.Serie = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Serie")), "", gvRegistros.GetRowCellValue(i, "Serie"))
                            objeCMI.CargaInicial = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Carga Inicial")), 0, gvRegistros.GetRowCellValue(i, "Carga Inicial"))
                            objeCMI.Uc = Usuario

                            objnAF.spafCargaMasiva(objeCMI)

                            IdLoteActivo = objeCMI.IdLoteActivo
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdLoteActivo")
                            gvRegistros.SetFocusedRowCellValue("IdLoteActivo", objeCMI.IdLoteActivo)
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdLoteDetalle")
                            gvRegistros.SetFocusedRowCellValue("IdLoteDetalle", objeCMI.IdLoteDetalle)
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Etiqueta")
                            gvRegistros.SetFocusedRowCellValue("Etiqueta", objeCMI.Etiqueta)
                        Next i
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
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
