Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaTrasladosMasivos
    Dim objnFG As New nFuncionesGenerales
    Dim objeTras As New eTraslados
    Dim objeTrasD As New eTrasladosDetalle
    Dim objnTras As New nTraslados
    Dim objnAsientos As New nAsientos

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,
                                                        Q1.IdTraslado,
                                                        Q1.Fecha,
                                                        Q1.Descripcion,
                                                        Q1.IdBodegaOrigen,
                                                        Q1.[Responsable Bodega Origen],
                                                        Q1.IdBodegaDestino, 
                                                        Q1.[Responsable Bodega Destino],
                                                        Q2.Id,
                                                        Q2.[Codigo Alterno],
                                                        Q2.[Unidad Medida],
                                                        ROUND(Q2.Cantidad,2) AS Cantidad,
                                                        Coalesce(Q2.IdCentroCosto,0) As IdCentroCosto,
                                                        ROUND(Q2.[Costo],2) AS [Costo]/*,
                                                        --Q2.[Total Traslado],
                                                        Q2.[IdBodegaOrigen], 
                                                        Q2.[IdBodegaDestino],
                                                        Q1.uc, 
                                                        Q1.um,
                                                        Q1.fc,
                                                        Q1.fm*/
                                                From ciTraslados As Q1 
                                                Inner Join ciTrasladosDetalle As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdTraslado = Q2.IdTraslado 
                                                Where Q1.id_empresa = {0} And Q1.IdTraslado = '0'", IdEmpresa), "Facturas")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.OptionsView.ColumnAutoWidth = False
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

    Private Function ValidarIdTraslado() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdTraslado") <> 0 Then
                    MsgBox("El Id de Traslado no debe ser diferente de Cero pues el sistema va a generar uno nuevo, por favor verifique, IdFactura Errado: " & gvRegistros.GetRowCellValue(i, "IdFactura"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdTraslado")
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
                    MsgBox("El Mes correspondiente a la Fecha del Traslado se encuentra Cerrado, por favor verifique, la Fecha es: " & gvRegistros.GetRowCellValue(i, "Fecha"), vbOKOnly, "Advertencia")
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

    Private Function ValidarBodegaOrigen() As Boolean
        Try
            Dim ds As New DataSet
            Dim Contador As Integer = 0

            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("Select IdBodega,
                                                            Responsable
                                                    From ciBodegas Where id_empresa = {0} And IdBodega = {1}",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdBodegaOrigen")), "Valida")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("La Bodega Origen Asociada al Traslado no existe en el Catálogo, por favor verifique, El Id de la Bodega Origen es: " & gvRegistros.GetRowCellValue(i, "IdBodegaOrigen"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdBodegaOrigen")
                    Return False
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Responsable Bodega Origen")
                    gvRegistros.SetFocusedRowCellValue("Responsable Bodega Origen", ds.Tables(0).Rows(0).Item(1))
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarBodegaDestino() As Boolean
        Try
            Dim ds As New DataSet
            Dim Contador As Integer = 0

            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("Select IdBodega,
                                                            Responsable 
                                                    From ciBodegas Where id_empresa = {0} And IdBodega = {1}",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdBodegaDestino")), "Valida")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("La Bodega Asociada al Traslado no existe en el Catálogo, por favor verifique, El Id de la Bodega Destino es: " & gvRegistros.GetRowCellValue(i, "IdBodegaDestino"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdBodegaDestino")
                    Return False
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Responsable Bodega Destino")
                    gvRegistros.SetFocusedRowCellValue("Responsable Bodega Destino", ds.Tables(0).Rows(0).Item(1))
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
                                                            Q1.Servicio
                                                     From ciCatalogoEP As Q1
                                                     Where Q1.id_empresa = {0} And Q1.[Codigo Alterno] = LTRIM(RTRIM('{1}')) ",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "Codigo Alterno")), "ValidaNoF")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("El Id del Producto o Servicio no existe en el Catálogo, por favor verifique, El Id del Producto es: " & gvRegistros.GetRowCellValue(i, "Id"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Id")
                    gvRegistros.SetFocusedRowCellValue("Id", ds.Tables(0).Rows(0).Item(0))
                    Return False
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Id")
                    gvRegistros.SetFocusedRowCellValue("Id", ds.Tables(0).Rows(0).Item(0))
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarExistencia(ByRef Productos) As String
        Try
            Dim ds As New DataSet
            Dim sCadena As String = ""

            For i = 0 To gvRegistros.DataRowCount - 1

                ds = objnFG.Consultas(String.Format("SELECT COALESCE(feia.Existencia,0) 
                                                    FROM dbo.fExistenciaInventarioAFecha(
                                                        {0},
                                                        '{1}',
                                                        {2},
                                                        '{3}',
                                                        '','') AS feia",
                                                    IdEmpresa,
                                                    gvRegistros.GetRowCellValue(i, "Fecha"),
                                                    gvRegistros.GetRowCellValue(i, "IdBodegaOrigen"),
                                                    gvRegistros.GetRowCellValue(i, "Id")), "ValidaNoF")
                If ds.Tables(0).Rows(0).Item(0) < gvRegistros.GetRowCellValue(i, "Cantidad") Then
                    If sCadena = "" Then
                        sCadena = gvRegistros.GetRowCellValue(i, "Id")
                    Else
                        sCadena = String.Format("{0} - {1}", sCadena, gvRegistros.GetRowCellValue(i, "Id"))
                    End If
                End If
            Next i
            Productos = sCadena
            Return sCadena
        Catch ex As Exception
            MsgBox(ex.Message)
            Return "Error"
        End Try
    End Function

    Private Function ValidarCentroCosto() As Boolean
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1

                ds = objnFG.Consultas(String.Format("Select Q1.IdCentroCosto
                                                     From ciCatalogoEP As Q1
                                                     Where Q1.id_empresa = {0} And Q1.IdEquipoProducto = LEFT('{1}',2) And
                                                     Q1.Nivel = 1;",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "Id")), "ValidaNoF")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("No existe el Centro de Costo en el Catálogo de nivel 1, por favor verifique, El Id del Producto es: " & gvRegistros.GetRowCellValue(i, "Id"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Id")
                    gvRegistros.SetFocusedRowCellValue("Id", ds.Tables(0).Rows(0).Item(0))
                    Return False
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdCentroCosto")
                    gvRegistros.SetFocusedRowCellValue("IdCentroCosto", ds.Tables(0).Rows(0).Item(0))
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub ExtraerCosto()
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1

                ds = objnFG.Consultas(String.Format("Select	ccep.IdEquipoProducto,
		                                                    ccep.[Unidad Medida],
                                                            dbo.fCostoPromedioxEmpresaxBodega(ccep.id_empresa,'{2}',{3},ccep.IdEquipoProducto) AS Costo
		                                            From ciCatalogoEP AS ccep 
                                                    Where ccep.IdEquipoProducto = '{0}' and ccep.id_empresa = {1};",
                                                    gvRegistros.GetRowCellValue(i, "Id"),
                                                    IdEmpresa,
                                                    gvRegistros.GetRowCellValue(i, "Fecha"),
                                                    gvRegistros.GetRowCellValue(i, "IdBodegaOrigen")), "ValidaNoF")
                If ds.Tables(0).Rows.Count = 0 Then
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Costo")
                    gvRegistros.SetFocusedRowCellValue("Costo", 0.00)
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Costo")
                    gvRegistros.SetFocusedRowCellValue("Costo", ds.Tables(0).Rows(0).Item(2))
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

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
            ExtraerCosto()
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarPrecio() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Costo") <= 0 Then
                    MsgBox("El Precio del Producto o Servicio debe de ser mayor que Cero, por favor verifique, Costo Errado: " & gvRegistros.GetRowCellValue(i, "Costo"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Costo")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub xfCargaTrasladosMasivos_Load(sender As Object, e As EventArgs) Handles Me.Load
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
            Dim Productos As String = ""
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
                        'ElseIf Not ValidarIdFactura() Then
                        '    wuiBotones.Buttons(4).Properties.Enabled = False
                        '    Exit Sub
                        'ElseIf Not ValidarIdVendedor() Then
                        '    wuiBotones.Buttons(4).Properties.Enabled = False
                        '    Exit Sub
                        'ElseIf Not ValidarNoFactura() Then
                        '    wuiBotones.Buttons(4).Properties.Enabled = False
                        '    Exit Sub
                        'ElseIf Not ValidarFecha() Then
                        '    wuiBotones.Buttons(4).Properties.Enabled = False
                        '    Exit Sub
                        'ElseIf Not ValidarDiasCredito() Then
                        '    wuiBotones.Buttons(4).Properties.Enabled = False
                        '    Exit Sub
                    ElseIf Not ValidarBodegaOrigen() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarBodegaDestino() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarProducto() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarIndice() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCentroCosto() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCantidad() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarPrecio() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarCentrosdeCostos() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf ValidarExistencia(Productos) <> "" Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        MsgBox(String.Format("Estos productos no disponen de existencia para trasladar, por favor verifique: {0}", Productos), vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        ds = objnFG.Consultas(String.Format("Select COALESCE(MAX(IdTraslado),'0') 
                                                            From ciTraslados Where id_empresa = {0}", IdEmpresa), "ConsecutivoFactura")
                        If MsgBox("El Último Consecutivo de Traslados en el Sistema es: " & ds.Tables(0).Rows(0).Item(0) & ", Si es correcto elija Si, en caso contrario elija No y se cancela el proceso",
                                  vbYesNo, "¿El Consecutivo mostrado es Correcto?") = vbNo Then
                            Exit Sub
                        End If
                        For i = 0 To gvRegistros.DataRowCount - 1
                            If i = 0 Then
                                objeTras.IdTraslado = "Esperando..."
                            End If
                            objeTras.IdEmpresa = gvRegistros.GetRowCellValue(i, "id_empresa")
                            objeTras.Fecha = String.Format("{0}/{1}/{2}", Format(Year(gvRegistros.GetRowCellValue(i, "Fecha")), "0000"), Format(Month(gvRegistros.GetRowCellValue(i, "Fecha")), "00"), Format(Microsoft.VisualBasic.Day(gvRegistros.GetRowCellValue(i, "Fecha")), "00"))
                            objeTras.Descripcion = gvRegistros.GetRowCellValue(i, "Descripcion")
                            objeTras.IdBodegaOrigen = gvRegistros.GetRowCellValue(i, "IdBodegaOrigen")
                            objeTras.IdBodegaDestino = gvRegistros.GetRowCellValue(i, "IdBodegaDestino")
                            objeTrasD.Id = gvRegistros.GetRowCellValue(i, "Id")
                            objeTrasD.CodigoAlterno = gvRegistros.GetRowCellValue(i, "Codigo Alterno")
                            objeTrasD.Cantidad = gvRegistros.GetRowCellValue(i, "Cantidad")
                            objeTrasD.Costo = gvRegistros.GetRowCellValue(i, "Costo")
                            objeTrasD.IdBodegaOrigen = gvRegistros.GetRowCellValue(i, "IdBodegaOrigen")
                            objeTrasD.IdBodegaDestino = gvRegistros.GetRowCellValue(i, "IdBodegaDestino")
                            objeTras.ResponsableBodegaOrigen = gvRegistros.GetRowCellValue(i, "Responsable Bodega Origen")
                            objeTras.ResponsableBodegaDestino = gvRegistros.GetRowCellValue(i, "Responsable Bodega Destino")
                            objeTras.Uc = Usuario
                            objeTras.Um = Usuario
                            objeTrasD.IdCentroCosto = gvRegistros.GetRowCellValue(i, "IdCentroCosto")

                            objnTras.acTraslados(objeTras, objeTrasD)
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdTraslado")
                            gvRegistros.SetFocusedRowCellValue("IdTraslado", objeTras.IdTraslado)
                        Next i

                        MsgBox("Operación Realizada con Exito, se grabó el Traslado Satisfactoriamente", vbOKOnly, "Felicidades")

                        'MsgBox("A continuación se Aplicará el Traslado", vbOKOnly, "Felicidades")
                        'objnFG.EjecutarComando(String.Format("Execute spAplicarTraslados {2},'{0}','{1}'", objeTras.IdTraslado, Usuario, IdEmpresa))
                        'MsgBox("Aplicación de Traslado realizado satisfactoriamente", vbOKOnly, "Felicidades")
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
