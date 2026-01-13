Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaMasivaColaboradores
    Dim objnFG As New nFuncionesGenerales
    Dim objeCC As New e_cCatalogoContable
    Dim objnCC As New nCatalogoContable

    Dim Nivel As Integer = 0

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

    Private Function ValidarColumnaNivel() As Boolean
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Nivel").ToString = String.Empty Or gvRegistros.GetRowCellValue(i, "Nivel") = 0 Then
                    MsgBox("El Número de nivel indicado en este columna tiene un valor errado, por favor verifique: " & gvRegistros.GetRowCellValue(i, "Nivel"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Nivel")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Function ValidarNivel() As Boolean
        Try
            Dim ds As New DataSet
            Dim Contador As Integer = 0
            Dim NivelFila As Integer

            For i = 0 To gvRegistros.DataRowCount - 1
                NivelFila = gvRegistros.GetRowCellValue(i, "Nivel")
                Select Case NivelFila
                    Case 1
                        ds = objnFG.Consultas(String.Format("
                                                    IF NOT EXISTS(
                                                        Select  Nivel01
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    )
                                                    BEGIN
                                                        SELECT 0;
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        Select  Nivel01
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    END;",
                                                    IdEmpresa), "ExtraeNivel")
                    Case 2
                        ds = objnFG.Consultas(String.Format("
                                                    IF NOT EXISTS(
                                                        Select  Nivel02
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    )
                                                    BEGIN
                                                        SELECT 0;
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        Select  Nivel01 + Nivel02
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    END;",
                                                    IdEmpresa), "ExtraeNivel")
                    Case 3
                        ds = objnFG.Consultas(String.Format("
                                                    IF NOT EXISTS(
                                                        Select  Nivel03
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    )
                                                    BEGIN
                                                        SELECT 0;
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        Select  Nivel01 + Nivel02 + Nivel03
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    END;",
                                                    IdEmpresa), "ExtraeNivel")
                    Case 4
                        ds = objnFG.Consultas(String.Format("
                                                    IF NOT EXISTS(
                                                        Select  Nivel03
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    )
                                                    BEGIN
                                                        SELECT 0;
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        Select  Nivel01 + Nivel02 + Nivel03 + Nivel04 + 1
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    END;",
                                                    IdEmpresa), "ExtraeNivel")
                    Case 5
                        ds = objnFG.Consultas(String.Format("
                                                    IF NOT EXISTS(
                                                        Select  Nivel03
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    )
                                                    BEGIN
                                                        SELECT 0;
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        Select  Nivel01 + Nivel02 + Nivel03 + Nivel04 + Nivel05 + 2
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    END;",
                                                    IdEmpresa), "ExtraeNivel")
                    Case >= 6
                        ds = objnFG.Consultas(String.Format("
                                                    IF NOT EXISTS(
                                                        Select  Nivel03
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    )
                                                    BEGIN
                                                        SELECT 0;
                                                    END
                                                    ELSE
                                                    BEGIN
                                                        Select  Nivel01 + Nivel02 + Nivel03 + Nivel04 + Nivel05 + Nivel06 + 3 + (Nivel06 * ({1} - 6)) + ({1} - 6)
                                                        From cConfiguracionCatalogoContable 
                                                        Where id_empresa = {0}
                                                    END;",
                                                    IdEmpresa, NivelFila), "ExtraeNivel")
                End Select
                Nivel = ds.Tables(0).Rows(0).Item(0)

                If Nivel <> Len((gvRegistros.GetRowCellValue(i, "Cuenta"))) Then
                    MsgBox("La estructura del catálogo no es correcta, por favor verifique la Cuenta: " & gvRegistros.GetRowCellValue(i, "Cuenta"), vbOKOnly, "Advertencia")
                    gvRegistros.FocusedRowHandle = i
                    gvRegistros.FocusedColumn = gvRegistros.Columns("Cuenta")
                    Return False
                End If
            Next i
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select 
                                                    IdEmpleado,
                                                    Nombres,
                                                    Apellidos,
                                                    IdDepartamento,
                                                    [Estado Empleado],
                                                    [Tipo Empleado],
                                                    IdNomina,
                                                    IdPuesto,
                                                    [Fecha Ingreso],
                                                    [Salario Mensual],
                                                    [Forma Pago],
                                                    Banco,
                                                    [No Cuenta],
                                                    [No Cedula],
                                                    [No INSS],
                                                    [Estado Civil],
                                                    [Fecha Nacimiento],
                                                    [Lugar Nacimiento],
                                                    Nacionalidad,
                                                    Sexo,
                                                    Direccion,
                                                    [Telefono Domicilio],
                                                    [Telefono Celular],
                                                    [Telefono Oficina]
                                                From dhColaborador
                                                Where id_empresa = {0}", IdEmpresa), "CargaCC")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfCargaMasivaColaboradores_Load(sender As Object, e As EventArgs) Handles Me.Load
        wuiBotones.Buttons(0).Properties.Enabled = True
        wuiBotones.Buttons(1).Properties.Enabled = True
        wuiBotones.Buttons(2).Properties.Enabled = True
        wuiBotones.Buttons(3).Properties.Enabled = True
        wuiBotones.Buttons(4).Properties.Enabled = False
        wuiBotones.Buttons(5).Properties.Enabled = True
        wuiBotones.Buttons(6).Properties.Enabled = True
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
                    If Not ValidarNivel() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    ElseIf Not ValidarColumnaNivel() Then
                        wuiBotones.Buttons(4).Properties.Enabled = False
                        Exit Sub
                    Else
                        MsgBox("Validación Exitosa, puede Continuar con la Grabación de los Registros", vbOKOnly, "Felicidades")
                        wuiBotones.Buttons(4).Properties.Enabled = True
                        wuiBotones.Buttons(3).Properties.Enabled = False
                    End If
                Case "Guardar"
                    Try
                        Dim sCuentaPadre As String = String.Empty
                        Dim Longitud As Integer = 0
                        Dim NivelPadre As Integer = 0

                        Dim dt As New DataSet
                        Dim dv As New DataSet

                        For i = 0 To gvRegistros.DataRowCount - 1
                            NivelPadre = gvRegistros.GetRowCellValue(i, "Nivel") - 1
                            If NivelPadre = 0 Then
                                sCuentaPadre = ""
                            Else
                                Select Case NivelPadre
                                    Case 1
                                        dt = objnFG.Consultas(String.Format(
                                                              " Select  Nivel01
                                                                From cConfiguracionCatalogoContable
                                                                Where id_empresa = {0};", IdEmpresa), "CC")
                                    Case 2
                                        dt = objnFG.Consultas(String.Format(
                                                              " Select  Nivel01 + Nivel02
                                                                From cConfiguracionCatalogoContable
                                                                Where id_empresa = {0};", IdEmpresa), "CC")
                                    Case 3
                                        dt = objnFG.Consultas(String.Format(
                                                              " Select  Nivel01 + Nivel02 + Nivel03
                                                                From cConfiguracionCatalogoContable
                                                                Where id_empresa = {0};", IdEmpresa), "CC")
                                    Case 4
                                        dt = objnFG.Consultas(String.Format(
                                                              " 
                                                                Select  Nivel01 + Nivel02 + Nivel03 + Nivel04 + 1 /*+ Nivel05 + 2*/
                                                                From cConfiguracionCatalogoContable 
                                                                Where id_empresa = {0}", IdEmpresa), "CC")
                                    Case >= 5 'And NivelPadre < gvRegistros.GetRowCellValue(i, "Nivel")
                                        dt = objnFG.Consultas(String.Format(
                                                              " Select  Nivel01 + Nivel02 + Nivel03 + Nivel04 + Nivel05 + Nivel06 + 3 + (Nivel06 * ({1} - 6)) + ({1} - 6)
                                                                From cConfiguracionCatalogoContable 
                                                                Where id_empresa = {0}", IdEmpresa, NivelPadre), "CC")
                                End Select
                                Longitud = dt.Tables(0).Rows(0).Item(0)
                                sCuentaPadre = Microsoft.VisualBasic.Left(gvRegistros.GetRowCellValue(i, "Cuenta"), Longitud)
                            End If
                            'If Microsoft.VisualBasic.Left(gvRegistros.GetRowCellValue(i, "Cuenta"), 7) = "0116.04" Then
                            'MsgBox(gvRegistros.GetRowCellValue(i, "Cuenta") & "-" & sCuentaPadre & " - " & gvRegistros.GetRowCellValue(i, "Descripcion"))
                            'End If

                            objeCC.IdEmpresa = IdEmpresa
                            objeCC.Activa = True
                            objeCC.BG = gvRegistros.GetRowCellValue(i, "BG")
                            objeCC.Cuenta = gvRegistros.GetRowCellValue(i, "Cuenta")
                            objeCC.CuentaPadre = sCuentaPadre
                            objeCC.Descripcion = gvRegistros.GetRowCellValue(i, "Descripcion")
                            objeCC.Dolarizada = gvRegistros.GetRowCellValue(i, "Dolarizada")
                            objeCC.ER = gvRegistros.GetRowCellValue(i, "ER")
                            objeCC.IdTipoCuenta = gvRegistros.GetRowCellValue(i, "IdTipoCuenta")
                            objeCC.Naturaleza = gvRegistros.GetRowCellValue(i, "Naturaleza")
                            objeCC.Nivel = gvRegistros.GetRowCellValue(i, "Nivel")
                            objeCC.Regulada = False
                            objeCC.RenglonDA = 0
                            objeCC.TipoConversion = "No Aplica"
                            objeCC.Transaccional = gvRegistros.GetRowCellValue(i, "Transaccional")
                            objeCC.Uc = Usuario
                            objeCC.Um = Usuario
                            objnCC.acCatalogoContableMasivo(objeCC)
                            sCuentaPadre = String.Empty
                        Next i
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Borrar"
                    If MsgBox("¿Esta seguro que desea Eliminar las cuentas del catálogo contable?", vbYesNo + vbQuestion, "Elija Si o No") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                            Delete From cCatalogoContable
                            Where id_empresa = {0} And Cuenta Not In (
                                Select Cuenta
                                From cAsientoDetalle 
                                Where id_empresa = {0}
                            )
                        ", IdEmpresa))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        ActualizarAP()
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
