Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports System.IO
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfColaboradorPrestamos

    Dim objNegFG As New nFuncionesGenerales
    Dim objNegP As New N_ColaboradorPrestamo
    Dim objEntP As New E_ColaboradorPrestamo

    Private Sub Limpiar()
        glueEmp.EditValue = -1
        deFecha.Text = String.Empty
        teIdPrestamo.Text = String.Empty
        meComentarios.Text = String.Empty
        teMonto.Text = String.Empty
        teCuotas.Text = String.Empty
        cbeClasificacion.EditValue = -1
        seCuotas.EditValue = 0
        glueDed.EditValue = -1
        glueTipoPrestamo.EditValue = -1
        cbeClasificacion.Text = String.Empty
        gvDatos.Columns.Clear()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
        lcgControles.Enabled = Not opc
    End Sub

    Private Sub CargarEmp()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   Q1.IdEmpleado,Q1.Nombres + ' ' + Q1.Apellidos As [Nombre Completo],
                                                        Q3.Descripcion As Cargo
                                              From dhColaborador As Q1 
                                              Inner Join dhPuestos As Q3 On Q3.id_empresa = Q1.id_empresa And Q1.IdPuesto = Q3.IdPuesto
                                              Where Q1.id_empresa = {0} And (Q1.[Estado Empleado] = 1 Or Q1.[Estado Empleado] = 2)", IdEmpresa), "Empleados")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevEmp.Columns.Clear()
            glueEmp.Properties.DataSource = ds.Tables(0)
            glueEmp.Properties.ValueMember = "IdEmpleado"
            glueEmp.Properties.DisplayMember = "Nombre Completo"
            glueEmp.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevEmp.BestFitColumns()
            glueEmp.Properties.BestFitMode = BestFitMode.BestFitResizePopup
            glueEmp.Focus()
        Else
            MsgBox("No hay Colaboradores registrados, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            Habilitar(False)
        End If
    End Sub

    Private Sub CargarTiposdePrestamo()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   Q1.IdTipoPrestamo,
                                                        Q1.Descripcion,
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion As [Nombre Cuenta],
                                                        Q1.Activo
                                              From dhTiposPrestamo As Q1 
                                              Left Outer Join cCatalogoContable As Q2 On Q2.id_empresa = Q1.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta
                                              Where Q1.id_empresa = {0}", IdEmpresa), "TiposPrestamo")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevTipoPrestamo.Columns.Clear()
            glueTipoPrestamo.Properties.DataSource = ds.Tables(0)
            glueTipoPrestamo.Properties.ValueMember = "IdTipoPrestamo"
            glueTipoPrestamo.Properties.DisplayMember = "Descripcion"
            glueTipoPrestamo.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevTipoPrestamo.BestFitColumns()
            glueTipoPrestamo.Properties.BestFitMode = BestFitMode.BestFitResizePopup
            glueTipoPrestamo.Focus()
        Else
            MsgBox("No hay Tipos de Préstamos registrados, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            Close()
        End If
    End Sub

    Private Sub CargarIngDed()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   IdDeduccion,
                                                        Descripcion,
                                                        IdPagarA,Proporcion 
                                                From dhDeducciones Where Activa = 1 And AP = 0 And 
                                                id_empresa = {0} And 
                                                (IdDeduccion = 5 Or IdDeduccion = 10 Or IdDeduccion = 11)", IdEmpresa), "Deducciones")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevDed.Columns.Clear()
            glueDed.Properties.DataSource = ds.Tables(0)
            glueDed.Properties.ValueMember = "IdDeduccion"
            glueDed.Properties.DisplayMember = "Descripcion"
            glueDed.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevDed.BestFitColumns()
            glueDed.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay registros del Catálogo de Deducciones, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            Close()
        End If
    End Sub

    Private Sub CargarCC()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   Cuenta,
                                                        Nivel,
                                                        Descripcion,
                                                        Naturaleza,
                                                        Transaccional 
                                                From cCatalogoContable Where id_empresa = {0};", IdEmpresa), "CC")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevCCPrestamoEmpleado.Columns.Clear()
            glueCCPrestamoEmpleado.Properties.DataSource = ds.Tables(0)
            glueCCPrestamoEmpleado.Properties.ValueMember = "Cuenta"
            glueCCPrestamoEmpleado.Properties.DisplayMember = "Descripcion"
            glueCCPrestamoEmpleado.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCCPrestamoEmpleado.BestFitColumns()
            glueCCPrestamoEmpleado.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay registros del Catálogo de Deducciones, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            Close()
        End If
    End Sub

    'Private Sub CargarCuenta()
    '    Dim ds As New DataSet

    '    ds = objNegFG.Consultas(String.Format("Select   Q1.IdBanco,
    '                                                    Q2.[Nombre Banco],
    '                                                    Q1.IdCuenta,
    '                                                    Q1.NoCuenta,
    '                                                    Q1.[Nombre de Cuenta],
    '                                                    Q1.ME
    '                                            From bcBancosDetalles As Q1 
    '                                            Inner Join bcBancos as Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdBanco = Q2.IdBanco
    '                                            Where Q1.id_empresa = {0};", IdEmpresa), "CC")
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        gluevCuenta.Columns.Clear()
    '        glueCuenta.Properties.DataSource = ds.Tables(0)
    '        glueCuenta.Properties.ValueMember = "NoCuenta"
    '        glueCuenta.Properties.DisplayMember = "Nombre de Cuenta"
    '        glueCuenta.Properties.View.OptionsView.ColumnAutoWidth = False
    '        gluevCuenta.BestFitColumns()
    '        glueCuenta.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    '    End If
    'End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objNegFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdPrestamo,
                                                                 Q1.IdDeduccion,
                                                                 Q1.IdEmpleado,
                                                                 Q2.[Nombre Completo],
                                                                 Q1.[CC Empleado],
                                                                 Q1.IdTipoPrestamo,
                                                                 Q4.Descripcion As [Tipo Prestamo],
                                                                 Q1.[Fecha Prestamo],
                                                                 Q1.TipoCuota,
                                                                 Q1.Moneda,
                                                                 Q1.[Monto Prestamo],
                                                                 (Select Sum(Q3.[Monto Cuota] - Q3.[Monto Pagado])
                                                                  From dhColaboradorPrestamoPagos As Q3
                                                                  Where Q3.id_empresa = {0} And Q3.IdPrestamo = Q1.IdPrestamo And
                                                                  Q3.IdEmpleado = Q1.IdEmpleado) As [Saldo Prestamo], 
                                                                 Q1.[Cantidad Cuotas] As Cuotas,
                                                                 Q1.[Monto Cuotas],++++++++
                                                                 Q1.Comentarios,
                                                                 Q1.Pagado,
                                                                 Q1.Anulado
                                                         From dhColaboradorPrestamo As Q1 
                                                         Inner Join dhColaborador As Q2 On Q1.IdEmpleado = Q2.IdEmpleado And Q2.id_empresa = {0} 
                                                         Inner Join dhTiposPrestamo As Q4 On Q1.id_empresa = Q4.id_empresa And Q4.IdTipoPrestamo = Q1.IdTipoPrestamo 
                                                         Where Q1.id_empresa = {0}", IdEmpresa), "PrestamoMaestro")
            If dsm.Tables("PrestamoMaestro").Rows.Count > 0 Then
                objNegFG.ConsultaEspecial(dsm, String.Format("Select IdPrestamo,Id,[Fecha Pago],Comprobante,[Monto Cuota],[Monto Pagado] From dhColaboradorPrestamoPagos " &
                                                             "Where id_empresa = {0}", IdEmpresa), "PrestamoDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("PrestamoMaestro").Columns("IdPrestamo"), dsm.Tables("PrestamoDetalle").Columns("IdPrestamo"), False)
                gcRegistros.DataSource = dsm.Tables("PrestamoMaestro")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
                tEmpresa.Text = IdEmpresa
                tRS.Text = RazonSocial
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetallePrestamo()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhColaboradorPrestamoPagos Where IdPrestamo = {0} And id_empresa = {1}", teIdPrestamo.Text, IdEmpresa), "Detalle Prestamo")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub xfColaboradorPrestamos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            CargarEmp()
            CargarIngDed()
            CargarTiposdePrestamo()
            ActualizarAP()
            CargarCC()
            'CargarCuenta()
            Habilitar(True)
            npPrestamos.SelectedPageIndex = 0
            npPrestamos.State = XtraBars.Navigation.NavigationPaneState.Expanded

            With Me.glueCCPrestamoEmpleado.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueDed.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueEmp.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueTipoPrestamo.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueDed_EditValueChanged(sender As Object, e As EventArgs) Handles glueDed.EditValueChanged
        If glueDed.EditValue = 10 Then
            teCuotas.Text = 1
            teCuotas.Enabled = False
            deFecha.Enabled = True
        ElseIf glueDed.EditValue = 11 Then
            deFecha.Enabled = False
            teCuotas.Text = 1
            teCuotas.Enabled = False
        ElseIf glueDed.EditValue = 5 Then
            deFecha.Enabled = True
            teCuotas.Enabled = True
            deFecha.Text = Now.Date
        End If
    End Sub

    Private Sub teMonto_EditValueChanged(sender As Object, e As EventArgs) Handles teMonto.EditValueChanged
        If glueDed.EditValue = 11 Or glueDed.EditValue = 10 Then
            teCuotas.EditValue = teMonto.EditValue
        End If
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Anulado") = False Or gvRegistros.GetFocusedRowCellValue("Pagado") = False Then
            Limpiar()
            Habilitar(False)
            npPrestamos.SelectedPageIndex = 1
            glueDed.Focus()
            teIdPrestamo.Text = gvRegistros.GetFocusedRowCellValue("IdPrestamo")
            glueDed.EditValue = gvRegistros.GetFocusedRowCellValue("IdDeduccion")
            glueEmp.EditValue = gvRegistros.GetFocusedRowCellValue("IdEmpleado")
            glueTipoPrestamo.EditValue = gvRegistros.GetFocusedRowCellValue("IdTipoPrestamo")
            Select Case gvRegistros.GetFocusedRowCellValue("TipoCuota")
                Case "M"
                    cbeClasificacion.Text = "Mensual"
                Case "Q"
                    cbeClasificacion.Text = "Quincenal"
                Case "C"
                    cbeClasificacion.Text = "Catorcenal"
                Case "S"
                    cbeClasificacion.Text = "Semanal"
            End Select
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Prestamo")
            teMonto.Text = gvRegistros.GetFocusedRowCellValue("Monto Prestamo")
            seCuotas.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Cantidad Cuotas")), 1, gvRegistros.GetFocusedRowCellValue("Cantidad Cuotas"))
            teCuotas.Text = gvRegistros.GetFocusedRowCellValue("Cuotas")
            meComentarios.Text = gvRegistros.GetFocusedRowCellValue("Comentarios")
            cbeMoneda.Text = IIf(gvRegistros.GetFocusedRowCellValue("Moneda") = "USD$", "Dólares (USD$)", "Córdobas (C$)")
            CargarDetallePrestamo()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
        Else
            MsgBox("El préstamo no puede editarse porque esta Anulado o Pagado", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            ds = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    npPrestamos.SelectedPageIndex = 1
                    glueEmp.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If glueDed.EditValue = -1 Then
                        MsgBox("Debe elegir la deducción a la que se le aplicará la cuota del préstamo", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        glueDed.Select()
                        Exit Sub
                    ElseIf glueEmp.EditValue = -1 Then
                        MsgBox("Debe elegir al Trabajador quien esta solicitando el préstamo personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        glueEmp.Select()
                        Exit Sub
                    ElseIf cbeClasificacion.Text = vbNullString Then
                        MsgBox("Debe elegir el Tipo de Cuota a aplicar al Préstamo", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        cbeClasificacion.Select()
                        Exit Sub
                    ElseIf teMonto.Text = vbNullString Or Val(teMonto.Text) <= 0 Then
                        MsgBox("El monto del préstamo personal debe de ser mayor que cero y positivo", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        teMonto.Select()
                        Exit Sub
                    ElseIf teCuotas.Text = vbNullString Or Val(teCuotas.Text) <= 0 Then
                        MsgBox("La cantidad de cuotas no puede ser menor o igual a 0", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        teCuotas.Select()
                        Exit Sub
                    ElseIf meComentarios.Text = vbNullString Then
                        MsgBox("Los comentarios u observaciones no puede ser un campo vacío, por favor ingrese información", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        meComentarios.Select()
                        Exit Sub
                    ElseIf glueTipoPrestamo.EditValue <= 0 Then
                        MsgBox("Debe elegir la Clasificación del Préstamo", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        glueTipoPrestamo.Select()
                        Exit Sub
                    ElseIf cbeMoneda.Text = vbNullString Then
                        MsgBox("Debe elegir la Moneda (C$ o USD$) aplicada al Préstamo", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        cbeMoneda.Select()
                        Exit Sub
                    ElseIf seCuotas.EditValue <= 0 Then
                        MsgBox("Debe seleccionar una cantidad de cuotas del préstamo mayor que cero para continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                        seCuotas.Select()
                        Exit Sub
                    ElseIf glueCCPrestamoEmpleado.EditValue <> "-1" And glueCCPrestamoEmpleado.GetSelectedDataRow("Transaccional") = False Then
                        MsgBox("Si se va a utilizar una cuenta contable para este préstamo y colaborador debe ser de tipo Transaccional", vbOKOnly, "Advertencia")
                        glueCCPrestamoEmpleado.Select()
                        Exit Sub
                    ElseIf glueCCPrestamoEmpleado.EditValue = "-1" Then
                        ds = objNegFG.Consultas(String.Format("Select Coalesce([Cuenta Contable],'') From dhTipoPrestamo 
                                                               Where id_empresa = {0} And IdTipoPrestamo = {1}", IdEmpresa, glueTipoPrestamo.EditValue), "CCTP")
                        If ds.Tables(0).Rows.Count = 0 Then
                            MsgBox("No se puede continuar con la grabación del préstamo ya que no tiene asociada cuenta contable en el catálgo de tipos de préstamos ni en este formulario se especificó", vbOKOnly, "Advertencia")
                            glueCCPrestamoEmpleado.Select()
                            Exit Sub
                        Else
                            If ds.Tables(0).Rows(0).Item(0) = "" Then
                                MsgBox("No se puede continuar con la grabación del préstamo ya que no tiene asociada cuenta contable en el catálgo de tipos de préstamos ni en este formulario se especificó", vbOKOnly, "Advertencia")
                                glueCCPrestamoEmpleado.Select()
                                Exit Sub
                            End If
                        End If
                    End If

                    objEntP.IdEmpresa = IdEmpresa
                    objEntP.IdPrestamo = IIf(teIdPrestamo.Text = vbNullString, 0, Val(teIdPrestamo.EditValue))
                    objEntP.IdDeduccion = glueDed.EditValue
                    objEntP.IdEmpleado = glueEmp.EditValue
                    objEntP.CCEmpleado = IIf(glueCCPrestamoEmpleado.EditValue = "-1", "", glueCCPrestamoEmpleado.EditValue)
                    objEntP.Clasificacion = ""
                    objEntP.IdTipoPrestamo = glueTipoPrestamo.EditValue
                    Select Case cbeClasificacion.EditValue
                        Case "Mensual"
                            objEntP.TipoCuota = "M"
                        Case "Quincenal"
                            objEntP.TipoCuota = "Q"
                        Case "Catorcenal"
                            objEntP.TipoCuota = "C"
                        Case "Semanal"
                            objEntP.TipoCuota = "S"
                    End Select
                    objEntP.FechaPrestamo = deFecha.EditValue
                    objEntP.MontoPrestamo = teMonto.EditValue
                    objEntP.CantidadCuotas = Val(seCuotas.EditValue)
                    objEntP.Cuotas = Val(teCuotas.EditValue)
                    objEntP.MontoCuotas = Val(teCuotas.EditValue)
                    objEntP.Comentarios = meComentarios.Text
                    objEntP.Moneda = IIf(cbeMoneda.EditValue = "Dólares (USD$)", "USD$", "C$")
                    objEntP.Uc = Usuario
                    objEntP.Um = Usuario
                    objEntP.IdBanco = 0
                    objEntP.IdCuenta = 0
                    objEntP.NoCuenta = String.Empty

                    Try
                        objNegP.abColaboradorPrestamo(objEntP)
                        MsgBox(String.Format("Operación Realizada con Exito, el número de préstamo es: {0} , por favor tome nota, gracias", objEntP.IdPrestamo), MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                        Limpiar()
                        Habilitar(True)
                        ActualizarAP()
                        npPrestamos.SelectedPageIndex = 0
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    ActualizarAP()
                    npPrestamos.SelectedPageIndex = 0
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Borrar"
                    If MsgBox("¿Esta seguro que desea eliminar este préstamo?", vbYesNo + vbInformation, "Por favor elija Si o No") Then
                        'Dim ds As New DataSet

                        ds = objNegFG.Consultas(String.Format("Select Case When Sum([Monto Pagado]) Is Null Then 0 Else Sum([Monto Pagado]) End From dhColaboradorPrestamoPagos " &
                                                              "Where IdPrestamo = {0} And id_empresa = {1}", Val(teIdPrestamo.Text), IdEmpresa), "Prestamos")
                        If ds.Tables(0).Rows(0).Item(0) = 0 Then
                            objNegFG.EjecutarComando(String.Format("Delete From dhColaboradorPrestamoPagos Where IdPrestamo = {0} And id_empresa = {1}", Val(teIdPrestamo.Text), IdEmpresa))
                            objNegFG.EjecutarComando(String.Format("Delete From dhColaboradorPrestamo Where IdPrestamo = {0} And id_empresa = {1}", Val(teIdPrestamo.Text), IdEmpresa))
                            Limpiar()
                            Habilitar(True)
                            ActualizarAP()
                            npPrestamos.SelectedPageIndex = 0
                            MsgBox("Se ha eliminado el préstamo con éxito", vbOKOnly, "Información")
                        End If
                    Else
                        Exit Sub
                    End If
                Case "Imprimir"
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrPrestamos

                    Informe.DataSource = Nothing
                    Informe.DataSource = objNegFG.Consultas(String.Format("Select * From dbo.fImprimirPrestamos({0},{1},{2})",
                                                                          IdEmpresa,
                                                                          gvRegistros.GetFocusedRowCellValue("IdEmpleado"),
                                                                          gvRegistros.GetFocusedRowCellValue("IdPrestamo")), "Prestamos")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.xrRazonSocial.Text = RazonSocial
                        Informe.xlMoneda.Text = IIf(LTrim(gvRegistros.GetFocusedRowCellValue("Moneda")) = "USD$", "Valores expresados en Dólares (USD$)",
                                                "Valores expresados en Córdobas (C$)")
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        Reporte.Show(Me)
                    Else
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Imprimir Todo"
                    Dim Margenes As New System.Drawing.Printing.Margins(40, 40, 40, 40)
                    Dim Informe As New xrImprimirPrestamosActivos

                    Informe.DataSource = Nothing
                    Informe.DataSource = objNegFG.Consultas(String.Format("Select Q1.IdPrestamo,
                                                                 Q1.IdDeduccion,
                                                                 Q1.IdEmpleado,
                                                                 Q2.[Nombre Completo],
                                                                 Q1.IdTipoPrestamo,
                                                                 Q4.Descripcion As [Tipo Prestamo],
                                                                 Q1.[Fecha Prestamo],
                                                                 Q1.TipoCuota,
                                                                 Q1.Moneda,
                                                                 Q1.[Monto Prestamo],
                                                                 (Select Sum(Q3.[Monto Cuota] - Q3.[Monto Pagado])
                                                                  From dhColaboradorPrestamoPagos As Q3
                                                                  Where Q3.id_empresa = {0} And Q3.IdPrestamo = Q1.IdPrestamo And
                                                                  Q3.IdEmpleado = Q1.IdEmpleado) As [Saldo Prestamo], 
                                                                 Q1.[Cantidad Cuotas] As Cuotas,
                                                                 Q1.[Monto Cuotas],
                                                                 Q1.Comentarios,
                                                                 Q1.Pagado,
                                                                 Q1.Anulado
                                                         From dhColaboradorPrestamo As Q1 
                                                         Inner Join dhColaborador As Q2 On Q1.IdEmpleado = Q2.IdEmpleado And Q2.id_empresa = {0} 
                                                         Inner Join dhTiposPrestamo As Q4 On Q1.id_empresa = Q4.id_empresa And Q4.IdTipoPrestamo = Q1.IdTipoPrestamo 
                                                         Where Q1.id_empresa = {0} And Q1.Pagado = 0 And Q1.Anulado = 0
                                                         Order By [Tipo Prestamo],[Nombre Completo]", IdEmpresa), "Prestamos")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.xrRazonSocial.Text = RazonSocial
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        Reporte.Show(Me)
                    Else
                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Me.Close()
                Case "EditarDetalle"
                    Try
                        Dim fDetaPrestamo As New xfEditarDetallePrestamo

                        'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al Administrador", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Pagado") Then
                            MsgBox("El préstamo seleccionado ya se encuentra en estado Pagado, así que no es posible editar las cuotas del mismo", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        fDetaPrestamo.IdPrestamo = gvRegistros.GetFocusedRowCellValue("IdPrestamo")
                        fDetaPrestamo.cargarDatos(gvRegistros.GetFocusedRowCellValue("IdPrestamo"))

                        fDetaPrestamo.ShowDialog()

                        Limpiar()
                        Habilitar(True)
                        ActualizarAP()
                        'npPrestamos.SelectedPageIndex = 0
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueDed_Popup(sender As Object, e As EventArgs) Handles glueDed.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEmp_Popup(sender As Object, e As EventArgs) Handles glueEmp.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTipoPrestamo_Popup(sender As Object, e As EventArgs) Handles glueTipoPrestamo.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCPrestamoEmpleado_Popup(sender As Object, e As EventArgs) Handles glueCCPrestamoEmpleado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
