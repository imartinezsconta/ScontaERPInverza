Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaMasivaROC
    'Dim objnFG As New nFuncionesGenerales
    Dim objeCMI As New eCargaMasivaInventario
    Dim objnEntradas As New nEntradas

    Dim objnFG As New nFuncionesGenerales
    Dim objeROC As New ecaROC
    Dim objnROC As New ncaROC

    Dim NoEntrada As String = String.Empty

    Private Function ValidarEmpresa() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdEmpresa") <> IdEmpresa Then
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
                ds = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; IF NOT EXISTS(Select Cerrado From cPeriodoFiscal Where id_empresa = {0} And Año = {1}) " &
                                                    "Begin Select 0 As Cerrado End Else Begin " &
                                                    "Select Case When Cerrado Is Null Then 0 Else Cerrado End From cPeriodoFiscal Where id_empresa = {0} And Año = {1} And " &
                                                    "Mes = {2} End;",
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

    Private Function ValidarBodega() As Boolean
        Try
            Dim ds As New DataSet
            Dim Factura As String
            Dim FacturaAux As String = ""
            Dim Bodega As Integer
            Dim BodegaAux As Integer
            Dim Contador As Integer = 0

            For i = 0 To gvRegistros.DataRowCount - 1
                If i = 0 Then
                    Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                    FacturaAux = Factura
                    Bodega = gvRegistros.GetRowCellValue(i, "IdBodega")
                    BodegaAux = Bodega
                Else
                    Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                    Bodega = gvRegistros.GetRowCellValue(i, "IdBodega")
                End If

                If Factura <> FacturaAux Then
                    FacturaAux = Factura
                    BodegaAux = Bodega
                End If

                ds = objnFG.Consultas(String.Format("Select IdBodega From ciBodegas Where id_empresa = {0} And IdBodega = {1}",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdBodega")), "Valida")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("La Bodega Asociada a la Factura no existe en el Catálogo, por favor verifique, El Id de la Bodega es: " & gvRegistros.GetRowCellValue(i, "IdBodega"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdBodega")
                    Return False
                End If

                If Factura = FacturaAux And BodegaAux <> Bodega Then
                    MsgBox("Una Factura no debe de tener más de una Bodega asociada, por favor verifique, El Id de la Bodega es: " & gvRegistros.GetRowCellValue(i, "IdBodega") & " y la Factura es: " &
                           gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdBodega")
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
                If gvRegistros.GetRowCellValue(i, "Cantidad") < 0 Then
                    MsgBox("La Cantidad debe de ser mayor que Cero, por favor verifique, Cantidad Errada: " & gvRegistros.GetRowCellValue(i, "Cantidad"), vbOKOnly, "Advertencia")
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
                If gvRegistros.GetRowCellValue(i, "PrecioVenta") <= 0 Then
                    MsgBox("El Precio del Producto o Servicio debe de ser mayor que Cero, por favor verifique, Precio Unitario Errada: " & gvRegistros.GetRowCellValue(i, "PrecioVenta"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("PrecioVenta")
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

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select IdEmpresa,IdEntrada,Fecha,IdProductoGrupo,Grupo," &
                                                "IdProductoSubGrupo,SubGrupo,Producto,CodigoAlterno,IdMarca,Marca," &
                                                "Descripcion,UnidadMedida,CodigoSAC,PrecioDolarizado," &
                                                "Costo,PrecioVenta,IdBodega,Bodega,Minimo,Maximo, " &
                                                "TipoProducto,Existencia From ciCargaMasivaInventario", IdEmpresa), "CargaInventario")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfCargaMasivaROC_Load(sender As Object, e As EventArgs) Handles Me.Load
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
                    ElseIf Not ValidarBodega() Then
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
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        Dim sFecha As String
                        NoEntrada = String.Empty
                        For i = 0 To gvRegistros.DataRowCount - 1
                            If i = 0 Then
                                NoEntrada = gvRegistros.GetRowCellValue(i, "IdEntrada")
                            End If
                            sFecha = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetRowCellValue(i, "Fecha")), "0000"), Format(Month(gvRegistros.GetRowCellValue(i, "Fecha")), "00"), Format(Microsoft.VisualBasic.Day(gvRegistros.GetRowCellValue(i, "Fecha")), "00"))
                            objeCMI.IdEmpresa = IdEmpresa
                            objeCMI.IdEntrada = NoEntrada
                            objeCMI.Fecha = sFecha
                            objeCMI.IdProductoGrupo = gvRegistros.GetRowCellValue(i, "IdProductoGrupo")
                            objeCMI.Grupo = gvRegistros.GetRowCellValue(i, "Grupo")
                            objeCMI.IdProductoSubGrupo = gvRegistros.GetRowCellValue(i, "IdProductoSubGrupo")
                            objeCMI.SubGrupo = gvRegistros.GetRowCellValue(i, "SubGrupo")
                            objeCMI.Producto = gvRegistros.GetRowCellValue(i, "Producto")
                            objeCMI.CodigoAlterno = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "CodigoAlterno")), "", gvRegistros.GetRowCellValue(i, "CodigoAlterno"))
                            objeCMI.IdMarca = gvRegistros.GetRowCellValue(i, "IdMarca")
                            objeCMI.Marca = gvRegistros.GetRowCellValue(i, "Marca")
                            objeCMI.Descripcion = gvRegistros.GetRowCellValue(i, "Descripcion")
                            objeCMI.UnidadMedida = gvRegistros.GetRowCellValue(i, "UnidadMedida")
                            objeCMI.CodigoSAC = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "CodigoSAC")), "", gvRegistros.GetRowCellValue(i, "CodigoSAC"))
                            objeCMI.PrecioDolarizado = gvRegistros.GetRowCellValue(i, "PrecioDolarizado")
                            objeCMI.Costo = gvRegistros.GetRowCellValue(i, "Costo")
                            objeCMI.PrecioVenta = gvRegistros.GetRowCellValue(i, "PrecioVenta")
                            objeCMI.IdBodega = gvRegistros.GetRowCellValue(i, "IdBodega")
                            objeCMI.Minimo = gvRegistros.GetRowCellValue(i, "Minimo")
                            objeCMI.Maximo = gvRegistros.GetRowCellValue(i, "Maximo")
                            objeCMI.TipoProducto = gvRegistros.GetRowCellValue(i, "TipoProducto")
                            objeCMI.Existencia = gvRegistros.GetRowCellValue(i, "Existencia")
                            objeCMI.Uc = Usuario
                            objnEntradas.spCargaInventarioMasivo(objeCMI)
                            NoEntrada = objeCMI.IdEntrada
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdEntrada")
                            gvRegistros.SetFocusedRowCellValue("IdEntrada", objeCMI.IdEntrada)
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdProductoGrupo")
                            gvRegistros.SetFocusedRowCellValue("IdProductoGrupo", objeCMI.IdProductoGrupo)
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdProductoSubGrupo")
                            gvRegistros.SetFocusedRowCellValue("IdProductoSubGrupo", objeCMI.IdProductoSubGrupo)
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Producto")
                            gvRegistros.SetFocusedRowCellValue("Producto", objeCMI.Producto)
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdMarca")
                            gvRegistros.SetFocusedRowCellValue("IdMarca", objeCMI.IdMarca)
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
