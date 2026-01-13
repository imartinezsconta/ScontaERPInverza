Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaFacturasMasivas
    Dim objnFG As New nFuncionesGenerales
    Dim objeFac As New efaFacturas
    Dim objeFacD As New efaFacturasDetalle
    Dim objnFac As New nfaFacturas
    Dim objnAsientos As New nAsientos

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,
                                                        Q1.IdFactura,
                                                        Q1.NoFactura,
                                                        Q1.IdVendedor,
                                                        Q1.Fecha,
                                                        Q1.Descripcion,
                                                        Q1.[Dias Credito],
                                                        Q1.IdCliente,
                                                        Q1.IdBodega, 
                                                        Q1.[Tipo Factura],
                                                        Q2.IdEquipoProducto,
                                                        Q2.Indice,
                                                        ROUND(Q2.Cantidad,2) AS Cantidad,
                                                        Coalesce(Q2.IdCentroCosto,0) As IdCentroCosto,
                                                        Q2.[Unidad Medida],
                                                        ROUND(Q2.[Precio Unitario],2) AS [Precio Unitario],
                                                        Q2.[Descuento %],
                                                        Q2.[Descuento Valor], 
                                                        Q2.[Excento IVA],
                                                        Q2.[Precio Unitario USD],
                                                        Q2.[Descuento Valor USD],
                                                        Q1.[Tipo Cambio],
                                                        Q2.Regalia,
                                                        Q1.Moneda,
                                                        Q1.Exportacion,
                                                        Q1.Gravado, 
                                                        Q1.Excento,
                                                        Q1.Exonerado,
                                                        Q1.uc 
                                                From faFacturas As Q1 
                                                Inner Join faFacturasDetalle As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdFactura = Q2.IdFactura 
                                                Where Q1.id_empresa = {0} And Q1.IdFactura = '0'", IdEmpresa), "Facturas")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()

            objnFG.EjecutarComando(String.Format("Delete From ciValidacionProductosSinExistencia Where id_empresa = {0} And uc = '{1}'", IdEmpresa, Usuario))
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

    Private Function ValidarIdFactura() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdFactura") <> 0 Then
                    MsgBox("El Id de Factura no debe ser diferente de Cero pues el sistema va a generar uno nuevo, por favor verifique, IdFactura Errado: " & gvRegistros.GetRowCellValue(i, "IdFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdFactura")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarIdVendedor() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdVendedor") = 0 Then
                    MsgBox("El Id del Vendedor no debe ser igual a Cero, por favor verifique, IdFactura Errado: " & gvRegistros.GetRowCellValue(i, "IdFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdFactura")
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

    Private Function ValidarCliente() As Boolean
        Try
            Dim ds As New DataSet
            Dim Factura As String
            Dim FacturaAux As String = ""
            Dim Cliente As Integer
            Dim ClienteAux As Integer
            Dim Contador As Integer = 0

            For i = 0 To gvRegistros.DataRowCount - 1

                If i = 0 Then
                    Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                    FacturaAux = Factura
                    Cliente = gvRegistros.GetRowCellValue(i, "IdCliente")
                    ClienteAux = Cliente
                Else
                    Factura = gvRegistros.GetRowCellValue(i, "NoFactura")
                    Cliente = gvRegistros.GetRowCellValue(i, "IdCliente")
                End If

                If Factura <> FacturaAux Then
                    FacturaAux = Factura
                    ClienteAux = Cliente
                End If

                ds = objnFG.Consultas(String.Format("Select IdCliente From faClientes Where id_empresa = {0} And IdCliente = {1} ",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdCliente")), "ValidaNoF")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("El Cliente Asociado a la Factura no existe en el Catálogo, por favor verifique, El Id del Cliente es: " & gvRegistros.GetRowCellValue(i, "IdCliente"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdCliente")
                    Return False
                End If

                If Factura = FacturaAux And ClienteAux <> Cliente Then
                    MsgBox("Una Factura no debe de tener más de un Cliente asociado, por favor verifique, El Id del Cliente es: " & gvRegistros.GetRowCellValue(i, "IdCliente") & " y la Factura es: " &
                           gvRegistros.GetRowCellValue(i, "NoFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdCliente")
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

                ds = objnFG.Consultas(String.Format("Select Q1.IdEquipoProducto,Q1.Servicio,Case When Q2.Existencias Is Null Then 0 Else Q2.Existencias End As Existencias From ciCatalogoEP As Q1 Left Join ciEquiposProductosxBodega As Q2 " &
                                                    "On Q1.id_empresa = Q2.id_empresa And Q1.IdEquipoProducto = Q2.Id " &
                                                    "Where Q1.id_empresa = {0} And Q1.IdEquipoProducto = '{1}' ",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdEquipoProducto")), "ValidaNoF")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("El Id del Producto o Servicio no existe en el Catálogo, por favor verifique, El Id del Producto es: " & gvRegistros.GetRowCellValue(i, "IdEquipoProducto"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdEquipoProducto")
                    Return False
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
                If gvRegistros.GetRowCellValue(i, "Precio Unitario") <= 0 And gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas" Then
                    MsgBox("El Precio del Producto o Servicio debe de ser mayor que Cero, por favor verifique, Precio Unitario Errada: " & gvRegistros.GetRowCellValue(i, "Precio Unitario"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Precio Unitario")
                    Return False
                End If
                If gvRegistros.GetRowCellValue(i, "Precio Unitario USD") <= 0 And gvRegistros.GetRowCellValue(i, "Moneda") = "Dolares" Then
                    MsgBox("El Precio del Producto o Servicio debe de ser mayor que Cero, por favor verifique, Precio Unitario Errada: " & gvRegistros.GetRowCellValue(i, "Precio Unitario USD"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Precio Unitario USD")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub xfCargaFacturasMasivas_Load(sender As Object, e As EventArgs) Handles Me.Load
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

                    If Not ValidarEmpresa() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarMesCerrado() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarIdFactura() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarIdVendedor() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarNoFactura() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarFecha() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarDiasCredito() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCliente() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarBodega() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarTipoFactura() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarProducto() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarIndice() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCantidad() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarPrecio() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarMoneda() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarExistencias Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        xfCargaProductosSinExistencia.ShowDialog()
                        Exit Sub
                    ElseIf Not ValidarCentrosdeCostos() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        ds = objnFG.Consultas(String.Format("Select COALESCE(MAX(IdFactura),'0') From faFacturas Where id_empresa = {0}", IdEmpresa), "ConsecutivoFactura")
                        If MsgBox("El Último Consecutivo de Factura en el Sistema es: " & ds.Tables(0).Rows(0).Item(0) & ", Si es correcto elija Si, en caso contrario elija No y se cancela el proceso",
                                  vbYesNo, "¿El Consecutivo mostrado es Correcto?") = vbNo Then
                            Exit Sub
                        End If
                        For i = 0 To gvRegistros.DataRowCount - 1
                            If gvRegistros.GetRowCellValue(i, "Moneda") = "Cordobas" Then
                                objeFac.IdEmpresa = gvRegistros.GetRowCellValue(i, "id_empresa")
                                objeFac.IdFactura = gvRegistros.GetRowCellValue(i, "IdFactura")
                                objeFac.IdVendedor = gvRegistros.GetRowCellValue(i, "IdVendedor")
                                objeFac.NoFactura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeFac.Descripcion = gvRegistros.GetRowCellValue(i, "Descripcion")
                                objeFac.Fecha = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetRowCellValue(i, "Fecha")), "0000"),
                                                  Format(Month(gvRegistros.GetRowCellValue(i, "Fecha")), "00"),
                                                  Format(Microsoft.VisualBasic.Day(gvRegistros.GetRowCellValue(i, "Fecha")), "00"))
                                objeFac.Credito = gvRegistros.GetRowCellValue(i, "Credito")
                                objeFac.DiasCredito = gvRegistros.GetRowCellValue(i, "Dias Credito")
                                objeFac.IdCliente = gvRegistros.GetRowCellValue(i, "IdCliente")
                                objeFac.IdBodega = gvRegistros.GetRowCellValue(i, "IdBodega")
                                objeFac.TipoFactura = gvRegistros.GetRowCellValue(i, "Tipo Factura")
                                objeFac.Moneda = gvRegistros.GetRowCellValue(i, "Moneda")
                                objeFac.Exportacion = gvRegistros.GetRowCellValue(i, "Exportacion")
                                objeFac.Gravado = gvRegistros.GetRowCellValue(i, "Gravado")
                                objeFac.Excento = gvRegistros.GetRowCellValue(i, "Excento")
                                objeFac.Exonerado = gvRegistros.GetRowCellValue(i, "Exonerado")

                                objeFac.TipoCambio = gvRegistros.GetRowCellValue(i, "Tipo Cambio")

                                objeFacD.IdEquipoProducto = gvRegistros.GetRowCellValue(i, "IdEquipoProducto")
                                objeFacD.Indice = gvRegistros.GetRowCellValue(i, "Indice")
                                objeFacD.Cantidad = gvRegistros.GetRowCellValue(i, "Cantidad")
                                objeFacD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")
                                objeFacD.UnidadMedida = gvRegistros.GetRowCellValue(i, "Unidad Medida")
                                objeFacD.PrecioUnitario = gvRegistros.GetRowCellValue(i, "Precio Unitario")
                                objeFacD.DescuentoPorcentaje = gvRegistros.GetRowCellValue(i, "Descuento %")
                                objeFacD.Excento = gvRegistros.GetRowCellValue(i, "Excento IVA")
                                objeFacD.Regalia = gvRegistros.GetRowCellValue(i, "Regalia")
                                objeFacD.DescuentoValorUSD = 0
                                objeFacD.PrecioUnitarioUSD = 0
                                objeFac.Aplicada = False
                                objeFac.Anulada = False
                                objeFac.AnuladaPor = ""
                                objeFac.Uc = Usuario

                                objnFac.spFacturasMasivas(objeFac, objeFacD)
                                gvRegistros.FocusedRowHandle = i
                                gvRegistros.FocusedColumn = gvRegistros.Columns("IdFactura")
                                gvRegistros.SetFocusedRowCellValue("IdFactura", objeFac.IdFactura)
                            Else
                                objeFac.IdEmpresa = gvRegistros.GetRowCellValue(i, "id_empresa")
                                objeFac.IdFactura = gvRegistros.GetRowCellValue(i, "IdFactura")
                                objeFac.IdVendedor = gvRegistros.GetRowCellValue(i, "IdVendedor")
                                objeFac.NoFactura = gvRegistros.GetRowCellValue(i, "NoFactura")
                                objeFac.Descripcion = gvRegistros.GetRowCellValue(i, "Descripcion")
                                objeFac.Fecha = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetRowCellValue(i, "Fecha")), "0000"),
                                                  Format(Month(gvRegistros.GetRowCellValue(i, "Fecha")), "00"),
                                                  Format(Microsoft.VisualBasic.Day(gvRegistros.GetRowCellValue(i, "Fecha")), "00"))
                                objeFac.Credito = gvRegistros.GetRowCellValue(i, "Credito")
                                objeFac.DiasCredito = gvRegistros.GetRowCellValue(i, "Dias Credito")
                                objeFac.IdCliente = gvRegistros.GetRowCellValue(i, "IdCliente")
                                objeFac.IdBodega = gvRegistros.GetRowCellValue(i, "IdBodega")
                                objeFac.TipoFactura = gvRegistros.GetRowCellValue(i, "Tipo Factura")
                                objeFac.Moneda = gvRegistros.GetRowCellValue(i, "Moneda")
                                objeFac.Exportacion = gvRegistros.GetRowCellValue(i, "Exportacion")
                                objeFac.Gravado = gvRegistros.GetRowCellValue(i, "Gravado")
                                objeFac.Excento = gvRegistros.GetRowCellValue(i, "Excento")
                                objeFac.Exonerado = gvRegistros.GetRowCellValue(i, "Exonerado")

                                objeFac.TipoCambio = gvRegistros.GetRowCellValue(i, "Tipo Cambio")

                                objeFacD.IdEquipoProducto = gvRegistros.GetRowCellValue(i, "IdEquipoProducto")
                                objeFacD.Indice = gvRegistros.GetRowCellValue(i, "Indice")
                                objeFacD.Cantidad = gvRegistros.GetRowCellValue(i, "Cantidad")
                                objeFacD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")
                                objeFacD.UnidadMedida = gvRegistros.GetRowCellValue(i, "Unidad Medida")
                                objeFacD.PrecioUnitario = 0
                                objeFacD.DescuentoValor = 0
                                objeFacD.Excento = gvRegistros.GetRowCellValue(i, "Excento IVA")
                                objeFacD.PrecioUnitarioUSD = gvRegistros.GetRowCellValue(i, "Precio Unitario USD")
                                objeFacD.DescuentoPorcentaje = gvRegistros.GetRowCellValue(i, "Descuento %")
                                objeFacD.Regalia = gvRegistros.GetRowCellValue(i, "Regalia")
                                objeFac.Aplicada = False
                                objeFac.Anulada = False
                                objeFac.AnuladaPor = ""
                                objeFac.Uc = Usuario

                                objnFac.spFacturasMasivasD(objeFac, objeFacD)
                                gvRegistros.FocusedRowHandle = i
                                gvRegistros.FocusedColumn = gvRegistros.Columns("IdFactura")
                                gvRegistros.SetFocusedRowCellValue("IdFactura", objeFac.IdFactura)
                            End If
                        Next i

                        IdAsiento = vbNullString
                        For i = 0 To gvRegistros.DataRowCount - 1
                            objnAsientos.spContabilizarFacturasCredito(IdEmpresa, gvRegistros.GetRowCellValue(i, "IdFactura"), IdAsiento, Usuario)
                            IdAsiento = vbNullString
                        Next i

                        MsgBox("Operación Realizada con Exito, se Grabaron las Factuas Satisfactoriamente y también se Contabilizaron", vbOKOnly, "Felicidades")

                        MsgBox("A continuación se Aplicaran las Facturas ya Grabadas", vbOKOnly, "Felicidades")
                        For i = 0 To gvRegistros.DataRowCount - 1
                            If gvRegistros.GetRowCellValue(i, "IdFactura") <> "0" Then
                                Try
                                    objnFac.spAplicarFacturas(gvRegistros.GetRowCellValue(i, "id_empresa"), gvRegistros.GetRowCellValue(i, "IdFactura"), Usuario)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If
                        Next i
                        MsgBox("Aplicación de Facturas Grabadas realizada satisfactoriamente", vbOKOnly, "Felicidades")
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

    Private Function ValidarExistencias() As Boolean
        Dim ds As New DataSet
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                objnFG.EjecutarComando(String.Format("Execute spfaValidarExistenciaFactura {0},'{1}',{2},{3},{4},'{5}','{6}'", IdEmpresa,
                                                     gvRegistros.GetRowCellValue(i, "IdEquipoProducto"), gvRegistros.GetRowCellValue(i, "Cantidad"),
                                                     gvRegistros.GetRowCellValue(i, "IdBodega"), gvRegistros.GetRowCellValue(i, "Regalia"),
                                                     Usuario, gvRegistros.GetRowCellValue(i, "NoFactura")))
            Next i
            ds = objnFG.Consultas(String.Format("Select Coalesce(Count(*),0) From ciValidacionProductosSinExistencia Where id_empresa = {0}", IdEmpresa), "Validar")
            If ds.Tables(0).Rows(0).Item(0) = 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function
End Class
