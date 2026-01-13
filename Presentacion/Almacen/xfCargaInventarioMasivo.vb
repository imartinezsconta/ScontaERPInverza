Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaInventarioMasivo
    Dim objnFG As New nFuncionesGenerales
    Dim objeCMI As New eEquiposProductos
    Dim objnProductos As New nEquiposProductos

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

    Private Function ValidarGrupo() As Boolean
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdProductoGrupo") = "" Then
                    MsgBox("El Id de Grupo no pueder ser vacío, por favor verifique, Id Grupo errado: " & gvRegistros.GetRowCellValue(i, "IdProductoGrupo"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdProductoGrupo")
                    Return False
                Else
                    ds = objnFG.Consultas(String.Format("   
                        SET DATEFORMAT DMY; 
                        IF NOT EXISTS(
                                        Select IdEquipoProducto 
                                        From ciCatalogoEP 
                                        Where id_empresa = {0} And IdEquipoProducto = '{1}' And Nivel = 1
                        )
                        Begin 
                            Select 0 As Cerrado 
                        End 
                        Else 
                        Begin
                            Select  1, Descripcion
                            From ciCatalogoEP 
                            Where id_empresa = {0} And IdEquipoProducto = '{1}' And Nivel = 1
                        End;",
                    IdEmpresa,
                    gvRegistros.GetRowCellValue(i, "IdProductoGrupo")), "Valida")
                    If ds.Tables(0).Rows(0).Item(0) = 0 Then
                        MsgBox("El Id del Grupo reflejado no existe, por favor verifique, Id Grupo errado: " & gvRegistros.GetRowCellValue(i, "IdProductoGrupo"), vbOKOnly, "Advertencia")
                        gvRegistros.FocusedRowHandle = i
                        gvRegistros.FocusedColumn = gvRegistros.Columns("IdProductoGrupo")
                        Return False
                    Else
                        gvRegistros.FocusedRowHandle = i
                        gvRegistros.FocusedColumn = gvRegistros.Columns("Grupo")
                        gvRegistros.SetFocusedRowCellValue("Grupo", ds.Tables(0).Rows(0).Item(1))
                    End If
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarSubGrupo() As Boolean
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdProductoSubGrupo") = "" Then
                    MsgBox("El Id de Sub Grupo no pueder ser vacío, por favor verifique, Id Sub Grupo errado: " & gvRegistros.GetRowCellValue(i, "IdProductoSubGrupo"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdProductoGrupo")
                    Return False
                Else
                    ds = objnFG.Consultas(String.Format("   
                        SET DATEFORMAT DMY; 
                        IF NOT EXISTS(
                                        Select IdEquipoProducto 
                                        From ciCatalogoEP 
                                        Where id_empresa = {0} And IdEquipoProducto = '{1}.{2}' And Nivel = 2
                        )
                        Begin 
                            Select 0 
                        End 
                        Else 
                        Begin
                            Select  1, Descripcion
                            From ciCatalogoEP 
                            Where id_empresa = {0} And IdEquipoProducto = '{1}.{2}' And Nivel = 2
                        End;",
                    IdEmpresa,
                    gvRegistros.GetRowCellValue(i, "IdProductoGrupo"),
                    gvRegistros.GetRowCellValue(i, "IdProductoSubGrupo")), "Valida")
                    If ds.Tables(0).Rows(0).Item(0) = 0 Then
                        MsgBox("El Id del Sub Grupo reflejado no existe, por favor verifique, Id Sub Grupo errado: " & gvRegistros.GetRowCellValue(i, "IdProductoSubGrupo"), vbOKOnly, "Advertencia")
                        gvRegistros.FocusedRowHandle = i
                        gvRegistros.FocusedColumn = gvRegistros.Columns("IdProductoSubGrupo")
                        Return False
                    Else
                        gvRegistros.FocusedRowHandle = i
                        gvRegistros.FocusedColumn = gvRegistros.Columns("SubGrupo")
                        gvRegistros.SetFocusedRowCellValue("SubGrupo", ds.Tables(0).Rows(0).Item(1))
                    End If
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarMarca() As Boolean
        Try
            Dim ds As New DataSet

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdMarca").ToString = "" Or gvRegistros.GetRowCellValue(i, "IdMarca") = 0 Then
                    MsgBox("El Id de Marca no pueder ser vacío o cero, por favor verifique, Id Marca errado: " & gvRegistros.GetRowCellValue(i, "IdMarca"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdMarca")
                    Return False
                Else
                    ds = objnFG.Consultas(String.Format("   
                        SET DATEFORMAT DMY; 
                        IF NOT EXISTS(
                                        Select IdMarca 
                                        From ciCatalogoMarcas 
                                        Where id_empresa = {0} And IdMarca = {1}
                        )
                        Begin 
                            Select 0 
                        End 
                        Else 
                        Begin
                            Select  1, Marca
                            From ciCatalogoMarcas 
                            Where id_empresa = {0} And IdMarca = {1}
                        End;",
                    IdEmpresa,
                    gvRegistros.GetRowCellValue(i, "IdMarca")), "Valida")
                    If ds.Tables(0).Rows(0).Item(0) = 0 Then
                        MsgBox("El Id de Marca reflejado no existe, por favor verifique, Id Marca errado: " & gvRegistros.GetRowCellValue(i, "IdMarca"), vbOKOnly, "Advertencia")
                        gvRegistros.FocusedRowHandle = i
                        gvRegistros.FocusedColumn = gvRegistros.Columns("IdMarca")
                        Return False
                    Else
                        gvRegistros.FocusedRowHandle = i
                        gvRegistros.FocusedColumn = gvRegistros.Columns("Marca")
                        gvRegistros.SetFocusedRowCellValue("Marca", ds.Tables(0).Rows(0).Item(1))
                    End If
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
                                                            Select  Case When Cerrado Is Null 
                                                                        Then 0 
                                                                        Else Cerrado 
                                                                    End 
                                                            From cPeriodoFiscal 
                                                            Where id_empresa = {0} And Año = {1} And
                                                            Mes = {2} 
                                                        End;",
                                                    IdEmpresa,
                                                    Year(gvRegistros.GetRowCellValue(i, "Fecha")),
                                                    Month(gvRegistros.GetRowCellValue(i, "Fecha"))), "Valida")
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
            Dim FacturaAux As String = ""
            Dim Contador As Integer = 0

            For i = 0 To gvRegistros.DataRowCount - 1
                ds = objnFG.Consultas(String.Format("Select IdBodega,Descripcion From ciBodegas Where id_empresa = {0} And IdBodega = {1}",
                                                    IdEmpresa, gvRegistros.GetRowCellValue(i, "IdBodega")), "Valida")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("La Bodega Asociada a la Carga no existe en el Catálogo, por favor verifique, El Id de la Bodega es: " & gvRegistros.GetRowCellValue(i, "IdBodega"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdBodega")
                    Return False
                Else
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Bodega")
                    gvRegistros.SetFocusedRowCellValue("Bodega", ds.Tables(0).Rows(0).Item(1))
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

    Private Function ValidarVehiculo() As Boolean
        Dim ds As New DataSet
        Try
            If RegistraVehiculos Then
                For i = 0 To gvRegistros.DataRowCount - 1
                    If (Microsoft.VisualBasic.Trim(gvRegistros.GetRowCellValue(i, "Chasis")) <> "") Then
                        If gvRegistros.GetRowCellValue(i, "Tipo Vehiculo") = "" Or gvRegistros.GetRowCellValue(i, "Tipo Vehiculo") = vbNullString Then
                            MsgBox("El campo Tipo Vehiculo no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Tipo Vehiculo")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Marca") = "" Or gvRegistros.GetRowCellValue(i, "Marca") = vbNullString Then
                            MsgBox("El campo Marca no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Marca")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Modelo") = "" Or gvRegistros.GetRowCellValue(i, "Modelo") = vbNullString Then
                            MsgBox("El campo Modelo no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Modelo")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Clase") = "" Or gvRegistros.GetRowCellValue(i, "Clase") = vbNullString Then
                            MsgBox("El campo Clase no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Clase")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Color") = "" Or gvRegistros.GetRowCellValue(i, "Color") = vbNullString Then
                            MsgBox("El campo Color no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Color")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Motor") = "" Or gvRegistros.GetRowCellValue(i, "Motor") = vbNullString Then
                            MsgBox("El campo Motor no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Motor")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "VIN") = "" Or gvRegistros.GetRowCellValue(i, "VIN") = vbNullString Then
                            MsgBox("El campo VIN no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("VIN")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Cilindros") <= 0 Then
                            MsgBox("El campo Cilindros no puede ser cero o un valor menor, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Cilindros")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Cilindraje") = "" Or gvRegistros.GetRowCellValue(i, "Cilindraje") = vbNullString Then
                            MsgBox("El campo Cilindraje no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Cilindraje")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Combustible") = "" Or gvRegistros.GetRowCellValue(i, "Combustible") = vbNullString Then
                            MsgBox("El campo Combustible no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Combustible")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Numero Asiento") <= 0 Then
                            MsgBox("El campo Numero Asiento no puede ser cero o un valor menor, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Numero Asiento")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Numero Pasajeros") <= 0 Then
                            MsgBox("El campo Numero Pasajeros no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Numero Pasajeros")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Declaracion") = "" Or gvRegistros.GetRowCellValue(i, "Declaracion") = vbNullString Then
                            MsgBox("El campo Declaracion no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Declaracion")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Año") <= 0 Then
                            MsgBox("El campo Año no puede ser cero o un valor menor, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Año")
                            Return False
                        ElseIf gvRegistros.GetRowCellValue(i, "Velocidades") = "" Or gvRegistros.GetRowCellValue(i, "Velocidades") = vbNullString Then
                            MsgBox("El campo Velocidades no puede ser vacío, por favor verifique y corrija para continuar", vbOKOnly, "Advertencia")
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("Velocidades")
                            Return False
                        End If
                    End If
                Next i
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            If RegistraVehiculos Then
                ds = objnFG.Consultas(String.Format("
                    Select  IdEmpresa,
                            IdProductoGrupo,
                            Grupo,
                            IdProductoSubGrupo,
                            SubGrupo,
                            Producto,
                            CodigoAlterno,
                            IdMarca,
                            Marca,
                            Descripcion,
                            UnidadMedida,
                            CodigoSAC,
                            PrecioDolarizado,
                            Costo,
                            PrecioVenta,
                            IdBodega,
                            Bodega,
                            Minimo,
                            Maximo,
                            TipoProducto,
                            [Tipo Vehiculo],
                            [Marca Vehiculo],	
                            Modelo,
                            Clase,
                            Color,
                            Chasis,
                            Motor,
                            VIN,
                            Cilindros,
                            Cilindraje,
                            Combustible,
                            [Numero Asiento],
                            [Numero Pasajeros],
                            Declaracion,
                            Año,
                            Velocidades
                    From ciCargaMasivaInventario;", IdEmpresa), "CargaInventario")
            Else
                ds = objnFG.Consultas(String.Format("
                    Select  IdEmpresa,
                            IdProductoGrupo,
                            Grupo,
                            IdProductoSubGrupo,
                            SubGrupo,
                            Producto,
                            CodigoAlterno,
                            IdMarca,
                            Marca,
                            Descripcion,
                            UnidadMedida,
                            CodigoSAC,
                            PrecioDolarizado,
                            Costo,
                            PrecioVenta,
                            IdBodega,
                            Bodega,
                            Minimo,
                            Maximo,
                            TipoProducto
                    From ciCargaMasivaInventario;", IdEmpresa), "CargaInventario")
            End If

            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfCargaInventarioMasivo_Load(sender As Object, e As EventArgs) Handles Me.Load
        wuiBotones.Buttons(0).Properties.Enabled = True
        wuiBotones.Buttons(1).Properties.Enabled = True
        wuiBotones.Buttons(2).Properties.Enabled = True
        wuiBotones.Buttons(3).Properties.Enabled = True
        wuiBotones.Buttons(4).Properties.Enabled = False
        wuiBotones.Buttons(5).Properties.Enabled = True
        ActualizarAP()
    End Sub

    Private Function ValidarCentrosdeCostos() As Boolean
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Coalesce([Utiliza Centro Costo],0) From mseEmpresas Where id_empresa = {0}", IdEmpresa), "ValidarCC")

            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "IdCentroCosto") = 0 And ds.Tables(0).Rows(0).Item(0) = 1 Then
                    MsgBox("La Empresa esta configurada para administrar centros de costos y hay uno o varios registros que tienen dicho campo en cero, por favor verifique, Centro de Costo Errado: " & gvRegistros.GetRowCellValue(i, "IdCentroCosto"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("IdCentroCosto")
                    Return False
                ElseIf gvRegistros.GetRowCellValue(i, "IdCentroCosto") <> 0 And ds.Tables(0).Rows(0).Item(0) = 0 Then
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
                    ElseIf Not ValidarGrupo() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarSubGrupo() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarMarca() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarBodega() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarVehiculo Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                        'ElseIf Not ValidarCentrosdeCostos() Then
                        '    wuiBotones.Buttons(4).Properties.Enabled = False
                        '    Exit Sub
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        Dim Producto As String = String.Empty
                        For i = 0 To gvRegistros.DataRowCount - 1
                            If i = 0 Then
                                Producto = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Producto")), "", gvRegistros.GetRowCellValue(i, "Producto"))
                            End If
                            objeCMI.IdEmpresa = IdEmpresa
                            objeCMI.IdEquipoProducto = Producto
                            objeCMI.IdEPPadre = gvRegistros.GetRowCellValue(i, "IdProductoGrupo")
                            objeCMI.CodigoAlterno = gvRegistros.GetRowCellValue(i, "CodigoAlterno")
                            objeCMI.CodigoAnterior = ""
                            objeCMI.Nivel = 3
                            objeCMI.Descripcion = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "Producto")), "", gvRegistros.GetRowCellValue(i, "Producto"))
                            objeCMI.UnidadMedida = gvRegistros.GetRowCellValue(i, "UnidadMedida")
                            objeCMI.IdMarca = gvRegistros.GetRowCellValue(i, "IdMarca")
                            objeCMI.CodigoSAC = IIf(IsDBNull(gvRegistros.GetRowCellValue(i, "CodigoSAC")), "", gvRegistros.GetRowCellValue(i, "CodigoSAC"))
                            objeCMI.IdMarca =
                            objeCMI.Marca = gvRegistros.GetRowCellValue(i, "Marca")
                            objeCMI.Descripcion = gvRegistros.GetRowCellValue(i, "Descripcion")
                            objeCMI.PrecioVenta = gvRegistros.GetRowCellValue(i, "PrecioVenta")
                            objeCMI.IdInventario = ""
                            objeCMI.IdVenta = ""
                            objeCMI.Aplicaciones = ""
                            objeCMI.Imagen = Nothing
                            objeCMI.IdBodegaPermanente = gvRegistros.GetRowCellValue(i, "IdBodega")
                            objeCMI.Minimo = gvRegistros.GetRowCellValue(i, "Minimo")
                            objeCMI.Maximo = gvRegistros.GetRowCellValue(i, "Maximo")
                            objeCMI.Transaccional = True
                            objeCMI.Activa = True
                            objeCMI.EsActivo = False
                            objeCMI.CCInventario = ""
                            objeCMI.CCCosto = ""
                            objeCMI.CCVentas = ""
                            objeCMI.CCDescuentos = ""
                            objeCMI.Servicio = False
                            objeCMI.PrecioDolarizado = gvRegistros.GetRowCellValue(i, "PrecioDolarizado")
                            objeCMI.TipoProducto = gvRegistros.GetRowCellValue(i, "TipoProducto")
                            objeCMI.Combo = False
                            objeCMI.ComboDinamico = vbFalse
                            objeCMI.Uc = Usuario
                            objeCMI.Um = Usuario
                            objeCMI.IdCentroCosto = 0
                            objeCMI.TipoVehiculo = gvRegistros.GetRowCellValue(i, "Tipo Vehiculo")
                            objeCMI.Marca = gvRegistros.GetRowCellValue(i, "Marca")
                            objeCMI.Modelo = gvRegistros.GetRowCellValue(i, "Modelo")
                            objeCMI.Clase = gvRegistros.GetRowCellValue(i, "Clase")
                            objeCMI.Color = gvRegistros.GetRowCellValue(i, "Color")
                            objeCMI.Chasis = gvRegistros.GetRowCellValue(i, "Chasis")
                            objeCMI.Motor = gvRegistros.GetRowCellValue(i, "Motor")
                            objeCMI.VIN = gvRegistros.GetRowCellValue(i, "VIN")
                            objeCMI.Cilindros = gvRegistros.GetRowCellValue(i, "Cilindros")
                            objeCMI.Cilindraje = gvRegistros.GetRowCellValue(i, "Cilindraje")
                            objeCMI.Combustible = gvRegistros.GetRowCellValue(i, "Combustible")
                            objeCMI.NumeroAsientos = gvRegistros.GetRowCellValue(i, "NumeroAsiento")
                            objeCMI.NumeroPasajeros = gvRegistros.GetRowCellValue(i, "NumeroPasajeros")
                            objeCMI.Declaracion = gvRegistros.GetRowCellValue(i, "Declaracion")
                            objeCMI.Año = gvRegistros.GetRowCellValue(i, "Año")
                            objeCMI.Margen = 0.0000
                            objeCMI.Velocidades = gvRegistros.GetRowCellValue(i, "Velocidades")
                            objnProductos.acEquiposProductos(objeCMI)
                            Producto = objeCMI.IdEquipoProducto
                            gvRegistros.FocusedRowHandle = i
                            gvRegistros.FocusedColumn = gvRegistros.Columns("IdProducto")
                            gvRegistros.SetFocusedRowCellValue("IdProducto", objeCMI.IdEquipoProducto)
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
