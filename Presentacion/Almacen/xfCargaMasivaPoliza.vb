Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaMasivaPoliza
    Dim objnFG As New nFuncionesGenerales
    'Dim objeFac As New efaFacturas
    'Dim objeFacD As New efaFacturasDetalle
    'Dim objnFac As New nfaFacturas
    Dim objeMlqPoliza As New eciMLiquidacionPoliza
    Dim objnMlqPoliza As New nciMLiquidacionPoliza
    Dim objnAsientos As New nAsientos

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                    SELECT [IdDMPoliza]
                          ,[NumeroPoliza]
                          --,[IdCompra]
                          ,'00' As Grupo
                          ,'000' As [Sub Grupo]
                          ,[IdProducto]
                          ,'' As [Codigo Alterno]
                          ,'' As Descripcion
                          ,[IdBodega]
                          ,[IdProveedor]
                          ,[FechaIngreso]
                          ,[FechaEmision]
                          ,[Cantidad]
                          ,[REFFACTURA]
                          --,[Costo FOB]
                          --,[CIF]
                          --,[Total FOB U$]
                          --,[Fletes]
                          --,[Seguros]
                          ,[Costo Unitario U$]
                          ,[Costo Total U$]
                          ,[TC]
                          --,[uc]
                          --,[um]
                          --,[fc]
                          --,[fm]
                          --,[Aplicada]
                          --,[Contabilizada]
                          ,[FactorCIF]
                          ,[Costo Unitario]
                    FROM [dbo].[ciMLiquidacionPoliza] 
                    Where id_empresa = {0} And [NumeroPoliza] = 'L0SCONTA'", IdEmpresa), "Facturas")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()

            'objnFG.EjecutarComando(String.Format("Delete From ciValidacionProductosSinExistencia Where id_empresa = {0} And uc = '{1}'", IdEmpresa, Usuario))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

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

    Private Function ValidarNumeroPoliza() As Boolean
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "NumeroPoliza") = vbNullString Or gvRegistros.GetRowCellValue(i, "NumeroPoliza") = "" Then
                    MsgBox("El Número de póliza no debe ser vacío, por favor verifique, Número de Póliza Errada: " & gvRegistros.GetRowCellValue(i, "NumeroPoliza"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("NumeroPoliza")
                    Return False
                End If

                ds = objnFG.Consultas(String.Format("IF EXISTS(
                                                        SELECT NumeroPoliza
                                                        FROM ciMLiquidacionPoliza
                                                        WHERE id_empresa = {0} And
                                                        NumeroPoliza = '{1}'
                                                    )
                                                    BEGIN
                                                        Select 1
                                                    END
                                                    BEGIN
                                                        Select 0
                                                    END;",
                                                    IdEmpresa,
                                                    gvRegistros.GetRowCellValue(i, "NumeroPoliza")), "ValidaPoliza")
                If ds.Tables(0).Rows(0).Item(0) = 1 Then
                    MsgBox("El número de póliza de la carga masiva ya existe en el sistema, por favor verifique", vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("NumeroPoliza")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarProductoVacio() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdProducto") = "" Or gvRegistros.GetRowCellValue(i, "IdProducto") = vbNullString Then
                    MsgBox("El Id del Producto no debe ser vacío, por favor verifique, IdProducto Errado: " & gvRegistros.GetRowCellValue(i, "IdProducto"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdProducto")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarNoFactura() As Boolean
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("Select NoFactura From faFacturas Where id_empresa = {0} And NoFactura = '{1}'",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "NoFactura")), "ValidaNoF")

                If gvRegistros.GetRowCellValue(i, "NoFactura") = "" Then
                    MsgBox("El No de Factura no puede ser Vacía o Nula, por favor verifique, NoFactura Existente: " & gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("NoFactura")
                    Return False
                ElseIf ds.Tables(0).Rows.Count > 0 Then
                    MsgBox("El No de Factura ya esta registrada en el sistema, por favor verifique antes de continuar, No Factura: " & gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("NoFactura")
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
                ds = objnFG.Consultas(String.Format("
                                                    SET DATEFORMAT DMY; 
                                                    IF NOT EXISTS(
                                                        Select Cerrado 
                                                        From cPeriodoFiscal 
                                                        Where id_empresa = {0} And Año = {1}
                                                    )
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

    Private Function ValidarDiasCredito() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Dias Credito") < 0 Then
                    MsgBox("El Campo Dias Credito no puede contener valores menores que 0, por favor verifique, la Factura es: " & gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Dias Credito")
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
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("IF EXISTS(
                                                        Select  TipoProveedor
                                                        From ciProveedoresClasificacion
                                                        Where id_empresa = {0} And TipoProveedor = '{1}'
                                                    )
                                                    Begin
                                                        Select 1
                                                    End
                                                    Else
                                                    Begin
                                                        Select 0
                                                    End;",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdProveedor")), "ValidaProveedor")
                If ds.Tables(0).Rows(0).Item(0) = 0 Then
                    MsgBox("El Proveedor asociado a la póliza no existe en el Catálogo, por favor verifique, El Id del Proveedor es: " & gvRegistros.GetRowCellValue(i, "IdProveedor"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdProveedor")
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

            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("Select IdBodega From ciBodegas Where id_empresa = {0} And IdBodega = {1}",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdBodega")), "Valida")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("La Bodega Asociada a la Factura no existe en el Catálogo, por favor verifique, El Id de la Bodega es: " & gvRegistros.GetRowCellValue(i, "IdBodega"), vbOKOnly, "Advertencia")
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

    Private Function ValidarTipoFactura() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1

                If gvRegistros.GetRowCellValue(i, "Tipo Factura") <> "Crédito" And gvRegistros.GetRowCellValue(i, "Tipo Factura") <> "Contado" Then
                    MsgBox("El Tipo de Factura solo puede ser Crédito o Contado, por favor verifique, la Factura es: " & gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Tipo Factura")
                    Return False
                End If

                If gvRegistros.GetRowCellValue(i, "Tipo Factura") = "Crédito" And gvRegistros.GetRowCellValue(i, "Dias Credito") = 0 Then
                    MsgBox("La Cantidad de Días de Crédito no corresponde con el Tipo de Factura, por favor verifique, la Factura es: " & gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Tipo Factura")
                    Return False
                End If

                If gvRegistros.GetRowCellValue(i, "Tipo Factura") = "Contado" And gvRegistros.GetRowCellValue(i, "Dias Credito") > 0 Then
                    MsgBox("La Cantidad de Días de Crédito no corresponde con el Tipo de Factura, por favor verifique, la Factura es: " & gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Tipo Factura")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarMesCerrado() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1

                If MesCerrado(Year(gvRegistros.GetRowCellValue(i, "Fecha")), Month(gvRegistros.GetRowCellValue(i, "Fecha"))) Then
                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarProducto() As Boolean
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1

                ds = objnFG.Consultas(String.Format("Select Q1.IdEquipoProducto,
                                                            Q1.Servicio,
                                                            COALESCE(LEFT(Q1.IdEquipoProducto,2),'') As IdGrupo,
                                                            COALESCE(SUBSTRING(Q1.IdEquipoProducto,4,3),'') As IdSubGrupo
                                                     From ciCatalogoEP As Q1 
                                                     Where Q1.id_empresa = {0} And Q1.[Codigo Alterno] = '{1}' ",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "Codigo Alterno")), "ValidaProd")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("El código alterno no existe en el Catálogo, por favor verifique, el código es: " & gvRegistros.GetRowCellValue(i, "Codigo Alterno"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdEquipoProducto")
                    Return False
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Grupo")
                    gvRegistros.SetFocusedRowCellValue("Grupo", ds.Tables(0).Rows(0).Item(2))
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Sub Grupo")
                    gvRegistros.SetFocusedRowCellValue("Sub Grupo", ds.Tables(0).Rows(0).Item(3))
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdProducto")
                    gvRegistros.SetFocusedRowCellValue("IdProducto", ds.Tables(0).Rows(0).Item(0))
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarIndice() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Indice") <> 0 Then
                    MsgBox("El Id de Factura no debe ser diferente de Cero pues el sistema va a generar uno nuevo, por favor verifique, Indice Errado: " & gvRegistros.GetRowCellValue(i, "Indice"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Indice")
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
                If gvRegistros.GetRowCellValue(i, "Cantidad") <= 0 Then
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

    Private Function ValidarCosto() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Costo Unitario U$") <= 0 Then
                    MsgBox("El Costo del Producto debe de ser mayor que Cero, por favor verifique, Costo Unitario Errado: " & gvRegistros.GetRowCellValue(i, "Costo Unitario U$"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Costo Unitario U$")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub xfCargaMasivaPoliza_Load(sender As Object, e As EventArgs) Handles Me.Load
        wuiBotones.Buttons(0).Properties.Enabled = True
        wuiBotones.Buttons(1).Properties.Enabled = True
        wuiBotones.Buttons(2).Properties.Enabled = True
        wuiBotones.Buttons(3).Properties.Enabled = True
        wuiBotones.Buttons(4).Properties.Enabled = False
        wuiBotones.Buttons(5).Properties.Enabled = True
        ActualizarAP()
    End Sub

    Private Sub ValidarTC()
        Dim TC As Double
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Tipo Cambio") <= 0 Then
                    TC = BuscarTC(gvRegistros.GetRowCellValue(i, "Fecha"))
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Tipo Cambio")
                    gvRegistros.SetFocusedRowCellValue("Tipo Cambio", TC)
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function BuscarTC(deFecha As Date) As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            'deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha), "0000"), Format(Month(deFecha), "00"), Format(Microsoft.VisualBasic.Day(deFecha), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If IsDBNull(ds.Tables(0).Rows.Count) Then
            Return 0
        ElseIf ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Function ValidarMoneda() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Moneda") <> "Cordobas" And gvRegistros.GetRowCellValue(i, "Moneda") <> "Dolares" Then
                    MsgBox("La Moneda de las Facturas solo puede ser Cordobas o Dolares, por favor verifique, Moneda Errada: " & gvRegistros.GetRowCellValue(i, "Moneda"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Moneda")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarCentrosdeCostos() As Boolean
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Coalesce([Utiliza Centro Costo],0) From mseEmpresas Where id_empresa = {0}", IdEmpresa), "ValidarCC")

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdCentroCosto") = 0 And ds.Tables(0).Rows(0).Item(0) = True Then
                    MsgBox("La Empresa esta configurada para administrar centros de costos y hay uno o varios registros que tienen dicho campo en cero, por favor verifique, Centro de Costo Errado: " & gvRegistros.GetRowCellValue(i, "IdCentroCosto"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdCentroCosto")
                    Return False
                ElseIf gvRegistros.GetRowCellValue(i, "IdCentroCosto") <> 0 And ds.Tables(0).Rows(0).Item(0) = False Then
                    MsgBox("La Empresa no está configurada para administrar centros de costos y hay uno o varios registros que tienen dicho campo diferente de cero, por favor verifique, " & gvRegistros.GetRowCellValue(i, "IdCentroCosto"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdCentroCosto")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim IdAsiento As String = ""

            objnFG.EjecutarComando(String.Format("Delete From ciValidacionProductosSinExistencia Where id_empresa = {0} And uc = '{1}'", IdEmpresa, Usuario))

            Select Case tag
                Case "Pegar"
                    gvRegistros.PasteFromClipboard()
                    gvRegistros.BestFitColumns()
                Case "Limpiar"
                    If MsgBox("¿Esta Seguro que desea Limpiar los Datos reflejados", vbYesNo, "Por favor elija su opción") Then
                        gvRegistros.Columns.Clear()
                        ActualizarAP()
                    Else
                        Exit Sub
                    End If
                Case "Validar"
                    ValidarTC()

                    If Not ValidarMesCerrado() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarNumeroPoliza() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarProveedor() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarBodega() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarProducto() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarProductoVacio() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCantidad() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCosto() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarTCyCosto() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        xfCargaProductosSinExistencia.ShowDialog()
                        Exit Sub
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        For i = 0 To gvRegistros.DataRowCount - 1
                            objeMlqPoliza.IdEmpresa = IdEmpresa
                            objeMlqPoliza.IdDMPoliza = gvRegistros.GetRowCellValue(i, "IdDMPoliza")
                            objeMlqPoliza.FechaIngreso = Format(gvRegistros.GetRowCellValue(i, "FechaIngreso"), "yyyy/MM/dd")
                            objeMlqPoliza.FechaEmision = Format(gvRegistros.GetRowCellValue(i, "FechaEmision"), "yyyy/MM/dd")
                            objeMlqPoliza.NumeroPoliza = gvRegistros.GetRowCellValue(i, "NumeroPoliza")
                            objeMlqPoliza.REFFACTURA = gvRegistros.GetRowCellValue(i, "REFFACTURA")
                            objeMlqPoliza.IdCompra = ""
                            objeMlqPoliza.CostoUnitario = gvRegistros.GetRowCellValue(i, "Costo Unitario")
                            objeMlqPoliza.CostoFOB = gvRegistros.GetRowCellValue(i, "Costo Total U$")
                            objeMlqPoliza.CIF = 0
                            objeMlqPoliza.TotalFOB = gvRegistros.GetRowCellValue(i, "Costo Total U$")
                            objeMlqPoliza.CostoTotal = (gvRegistros.GetRowCellValue(i, "Costo Unitario") * gvRegistros.GetRowCellValue(i, "Cantidad"))
                            objeMlqPoliza.CostoUnitarioU = gvRegistros.GetRowCellValue(i, "Costo Unitario U$")
                            objeMlqPoliza.IdProducto = gvRegistros.GetRowCellValue(i, "IdProducto")
                            objeMlqPoliza.IdBodega = gvRegistros.GetRowCellValue(i, "IdBodega")
                            objeMlqPoliza.IdProveedor = gvRegistros.GetRowCellValue(i, "IdProveedor")
                            objeMlqPoliza.Cantidad = gvRegistros.GetRowCellValue(i, "Cantidad")
                            objeMlqPoliza.Seguros = 0
                            objeMlqPoliza.Fletes = 0
                            objeMlqPoliza.TC = gvRegistros.GetRowCellValue(i, "TC")
                            objeMlqPoliza.Uc = Usuario
                            objeMlqPoliza.Um = Usuario
                            objeMlqPoliza.FactorCIF = 0

                            objnMlqPoliza.abciMLiquidacionPoliza(objeMlqPoliza)
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdDMPoliza")
                            gvRegistros.SetFocusedRowCellValue("IdDMPoliza", objeMlqPoliza.IdDMPoliza)
                            gvRegistros.FocusedColumn = gvRegistros.Columns("FactorCIF")
                            gvRegistros.SetFocusedRowCellValue("FactorCIF", objeMlqPoliza.FactorCIF)
                        Next i
                        MsgBox("Operación Realizada con Exito, la póliza ha sido grabada, verifique en la opción ya establecida", vbOKOnly, "Felicidades")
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

    Private Function ValidarTCyCosto() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "TC") <= 0 Then
                    MsgBox("El tipo de cambio debe de ser mayor que Cero, por favor verifique, TC Errado: " & gvRegistros.GetRowCellValue(i, "TC"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("TC")
                    Return False
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Costo Unitario")
                    gvRegistros.SetFocusedRowCellValue("Costo Unitario", Math.Round((gvRegistros.GetRowCellValue(i, "TC") * gvRegistros.GetRowCellValue(i, "Costo Unitario U$")), 4, MidpointRounding.AwayFromZero))
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
End Class
