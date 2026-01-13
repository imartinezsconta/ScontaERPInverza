Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Partial Public Class xfAPxIngresos
    Dim objNegFG As New N_FuncionesGenerales
    Dim objNegAP As New N_AccionesPersonal
    Dim objEntAP As New E_AccionesPersonal

    Private Sub CargarEmp()
        Dim ds As New DataSet
        Try
            ds = objNegFG.Consultas(String.Format("Select   Q1.IdEmpleado,Q1.Nombres + ' ' + Q1.Apellidos As [Nombre Completo],
                                                            Q3.Descripcion As Cargo,
                                                            Q1.IdNomina,
                                                            Case When [Tipo Empleado] = 0 
                                                                Then '" & "Permanente" & "' 
                                                                Else '" & "X Destajo" & "' 
                                                            End As [Tipo Empleado] 
                                                   From dhColaborador As Q1
                                                   Inner Join dhPuestos As Q3 On Q1.IdPuesto = Q3.IdPuesto And Q1.id_empresa = Q3.id_empresa
                                                   Where (Q1.[Estado Empleado] = 1 Or Q1.[Estado Empleado] = 2) 
                                                   And Q1.id_empresa = {0} Order By Q1.IdEmpleado", IdEmpresa))
            If ds.Tables(0).Rows.Count > 0 Then
                gluevEmp.Columns.Clear()
                glueEmp.Properties.DataSource = ds.Tables(0)
                glueEmp.Properties.ValueMember = "IdEmpleado"
                glueEmp.Properties.DisplayMember = "Nombre Completo"
                glueEmp.Properties.View.OptionsView.ColumnAutoWidth = False
                gluevEmp.BestFitColumns()
                glueEmp.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
                glueEmp.Focus()

                gluevSP.Columns.Clear()
                glueSP.Properties.DataSource = ds.Tables(0)
                glueSP.Properties.ValueMember = "IdEmpleado"
                glueSP.Properties.DisplayMember = "Nombre Completo"
                glueSP.Properties.View.OptionsView.ColumnAutoWidth = False
                gluevSP.BestFitColumns()
                glueSP.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
            Else
                MsgBox("No hay Colaboradores registrados, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
                Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAP()
        Dim ds As New DataSet

        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        If glueNominas.EditValue Is Nothing Then
            ds = objNegFG.Consultas(String.Format("Select   Q1.IdAP,
                                                            Q1.IdIngreso,
                                                            Q5.Descripcion As Ingreso,
                                                            Q1.IdEmpleado,
                                                            Q2.[Nombre Completo],
                                                            Q2.IdNomina,
                                                            Q4.Descripcion As [Nombre Nomina],
                                                            Q1.IdTA,
                                                            Q3.Descripcion As [Tipo Accion],
                                                            Q1.[Fecha Accion],
                                                            Q1.[Solicitado Por],
                                                            Q1.[Aprobado Por],
                                                            Q1.[Fecha Aprobado],
                                                            --Q1.IdContrato,
                                                            --Q1.IdTipoAusencia,
                                                            Q1.Cantidad,
                                                            Q1.Monto,
                                                            Q1.Comentarios,
                                                            --Q1.[Fecha Anulacion],
                                                            --Q1.[Salario Anterior],
                                                            --Q1.[Nuevo Salario],
                                                            --Q1.IdCargoActual,
                                                            --Q1.IdNuevoCargo,
                                                            Q1.Aprobada,
                                                            Q1.[Fecha Aprobada],
                                                            Q1.Anulada,
                                                            --Q1.[Anulada Por],
                                                            Q1.[Hora Extra Bonificada],
                                                            --Q1.[Estado Anterior Colaborador],
                                                            --Q1.[Estado Actual Colaborador],
                                                            Q1.[Aplica Liquidacion],
                                                            Q1.uc,
                                                            Q1.um,
                                                            Q1.fc,
                                                            Q1.fm 
                                                From dhAccionesPersonal As Q1 
                                                Inner Join dhColaborador As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEmpleado = Q2.IdEmpleado 
                                                Inner Join dhTipoAP As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdTA = Q3.IdTA 
                                                Inner Join dhNominas As Q4 On Q2.id_empresa = Q4.id_empresa And Q2.IdNomina = Q4.IdNomina 
                                                Inner Join dhIngresos As Q5 On Q1.id_empresa = Q5.id_empresa And Q1.IdIngreso = Q5.IdIngreso 
                                                Where Q1.[Fecha Accion] >= '{0}' And Q3.Clasificacion = 'Ingresos' 
                                                And Q1.id_empresa = {1} And Q1.[Fecha Accion] <= '{2}'", Fi, IdEmpresa, Ff))
        Else
            If glueNominas.EditValue = -1 Then
                ds = objNegFG.Consultas(String.Format("Select   Q1.IdAP,
                                                            Q1.IdIngreso,
                                                            Q5.Descripcion As Ingreso,
                                                            Q1.IdEmpleado,
                                                            Q2.[Nombre Completo],
                                                            Q2.IdNomina,
                                                            Q4.Descripcion As [Nombre Nomina],
                                                            Q1.IdTA,
                                                            Q3.Descripcion As [Tipo Accion],
                                                            Q1.[Fecha Accion],
                                                            Q1.[Solicitado Por],
                                                            Q1.[Aprobado Por],
                                                            Q1.[Fecha Aprobado],
                                                            --Q1.IdContrato,
                                                            --Q1.IdTipoAusencia,
                                                            Q1.Cantidad,
                                                            Q1.Monto,
                                                            Q1.Comentarios,
                                                            --Q1.[Fecha Anulacion],
                                                            --Q1.[Salario Anterior],
                                                            --Q1.[Nuevo Salario],
                                                            --Q1.IdCargoActual,
                                                            --Q1.IdNuevoCargo,
                                                            Q1.Aprobada,
                                                            Q1.[Fecha Aprobada],
                                                            Q1.Anulada,
                                                            --Q1.[Anulada Por],
                                                            Q1.[Hora Extra Bonificada],
                                                            --Q1.[Estado Anterior Colaborador],
                                                            --Q1.[Estado Actual Colaborador],
                                                            Q1.[Aplica Liquidacion],
                                                            Q1.uc,
                                                            Q1.um,
                                                            Q1.fc,
                                                            Q1.fm 
                                                From dhAccionesPersonal As Q1 
                                                Inner Join dhColaborador As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEmpleado = Q2.IdEmpleado 
                                                Inner Join dhTipoAP As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdTA = Q3.IdTA 
                                                Inner Join dhNominas As Q4 On Q2.id_empresa = Q4.id_empresa And Q2.IdNomina = Q4.IdNomina 
                                                Inner Join dhIngresos As Q5 On Q1.id_empresa = Q5.id_empresa And Q1.IdIngreso = Q5.IdIngreso 
                                                Where Q1.[Fecha Accion] >= '{0}' And Q3.Clasificacion = 'Ingresos' 
                                                And Q1.id_empresa = {1} And Q1.[Fecha Accion] <= '{2}'", Fi, IdEmpresa, Ff))
            Else
                ds = objNegFG.Consultas(String.Format("Select   Q1.IdAP,
                                                            Q1.IdIngreso,
                                                            Q5.Descripcion As Ingreso,
                                                            Q1.IdEmpleado,
                                                            Q2.[Nombre Completo],
                                                            Q2.IdNomina,
                                                            Q4.Descripcion As [Nombre Nomina],
                                                            Q1.IdTA,
                                                            Q3.Descripcion As [Tipo Accion],
                                                            Q1.[Fecha Accion],
                                                            Q1.[Solicitado Por],
                                                            Q1.[Aprobado Por],
                                                            Q1.[Fecha Aprobado],
                                                            --Q1.IdContrato,
                                                            --Q1.IdTipoAusencia,
                                                            Q1.Cantidad,
                                                            Q1.Monto,
                                                            Q1.Comentarios,
                                                            --Q1.[Fecha Anulacion],
                                                            --Q1.[Salario Anterior],
                                                            --Q1.[Nuevo Salario],
                                                            --Q1.IdCargoActual,
                                                            --Q1.IdNuevoCargo,
                                                            Q1.Aprobada,
                                                            Q1.[Fecha Aprobada],
                                                            Q1.Anulada,
                                                            --Q1.[Anulada Por],
                                                            Q1.[Hora Extra Bonificada],
                                                            --Q1.[Estado Anterior Colaborador],
                                                            --Q1.[Estado Actual Colaborador],
                                                            Q1.[Aplica Liquidacion],
                                                            Q1.uc,
                                                            Q1.um,
                                                            Q1.fc,
                                                            Q1.fm 
                                                From dhAccionesPersonal As Q1 
                                                Inner Join dhColaborador As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEmpleado = Q2.IdEmpleado 
                                                Inner Join dhTipoAP As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdTA = Q3.IdTA 
                                                Inner Join dhNominas As Q4 On Q2.id_empresa = Q4.id_empresa And Q2.IdNomina = Q4.IdNomina 
                                                Inner Join dhIngresos As Q5 On Q1.id_empresa = Q5.id_empresa And Q1.IdIngreso = Q5.IdIngreso 
                                                Where Q1.[Fecha Accion] >= '{0}' And Q3.Clasificacion = 'Ingresos' 
                                                And Q1.id_empresa = {1} And Q1.[Fecha Accion] <= '{2}' And Q2.IdNomina = {3}", Fi, IdEmpresa, Ff, glueNominas.EditValue))
            End If
            sbCalcularHE.Text = "Calcular Ingreso"
        End If

        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub CargarTAP()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select IdTA,Descripcion From dhTipoAP Where Clasificacion = 'Ingresos' And id_empresa = {0}", IdEmpresa))

        If ds.Tables(0).Rows.Count > 0 Then
            gluevTAP.Columns.Clear()
            glueTAP.Properties.DataSource = ds.Tables(0)
            glueTAP.Properties.ValueMember = "IdTA"
            glueTAP.Properties.DisplayMember = "Descripcion"
            glueTAP.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevTAP.BestFitColumns()
            glueTAP.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay registros de Tipo de Acción de Personal, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            Close()
        End If
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        xtpDatos.PageEnabled = opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
        xtcOpciones.SelectedTabPageIndex = 1
        xtcOpciones.TabPages(1).PageEnabled = Not opc
        xtcOpciones.TabPages(0).PageEnabled = opc
    End Sub

    Private Sub DeshabilitarPestañas()
        Dim i As Integer
        For i = 0 To 1
            If i = 0 Then
                xtcOpciones.TabPages(i).PageEnabled = True
            Else
                xtcOpciones.TabPages(i).PageEnabled = False
            End If
        Next
    End Sub


    Private Sub CargarNominas()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select IdNomina,Descripcion,Activa,[Tipo Nomina],[No Patronal] From dhNominas Where id_empresa = {0}", IdEmpresa))
        gluevNominas.Columns.Clear()
        glueNominas.Properties.DataSource = ds.Tables(0)
        glueNominas.Properties.ValueMember = "IdNomina"
        glueNominas.Properties.DisplayMember = "Descripcion"
        glueNominas.Properties.View.OptionsView.ColumnAutoWidth = False
        gluevNominas.BestFitColumns()
        glueNominas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfAPxIngresos_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Habilitar(True)
            DeshabilitarPestañas()
            CargarAP()
            CargarNominas()
            CargarEmp()
            CargarIngDed()
            CargarTAP()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial

            With Me.glueEmp.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueIngDed.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueNominas.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueSP.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueTAP.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function ValidarFechaAccion() As Boolean
        Dim ds As New DataSet
        Dim Fi As String = Year(deFecha.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFecha.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFecha.EditValue).ToString.PadLeft(2, "0")

        ds = objNegFG.Consultas(String.Format(" SELECT COALESCE(COUNT(*),0)												FROM dhPlanillas AS dp												WHERE dp.id_empresa = {0} AND 												dp.IdNomina = {1} AND ('{2}' BETWEEN dp.[Fecha Inicio] AND dp.[Fecha Fin])												AND dp.Aprobada = 1;", IdEmpresa,
                                                                      glueEmp.GetSelectedDataRow("IdNomina"),
                                                                      Format(deFecha.EditValue, "yyyy/MM/dd")))

        'ds = objNegFG.Consultas(String.Format(" Select COALESCE(Count(IdPlanilla),0) 
        '                                        From dhPlanillas Where id_empresa = {0}
        '                                        And ([Fecha Inicio] <= '{1}' OR [Fecha Fin] <= '{1}') 
        '                                        And Aprobada = 1 And Month([Fecha Inicio]) = {2} 
        '                                        And Month([Fecha Fin]) = {2} And Year([Fecha Inicio]) = {3} 
        '                                        And Year([Fecha Fin]) = {3} And Day([Fecha Inicio]) >= {4} 
        '                                        And Day([Fecha Fin]) <= {5}", IdEmpresa,
        '                                                                      Fi,
        '                                                                      Month(Fi),
        '                                                                      Year(Fi),
        '                                                                      Microsoft.VisualBasic.Day(Fi),
        '                                                                      Microsoft.VisualBasic.Day(Fi)))
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub CargarIngDed()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   IdIngreso,
                                                        Descripcion,
                                                        [Sujeto INSS],
                                                        [Sujeto IR],
                                                        Proporcion 
                                               From dhIngresos 
                                               Where Activo = 1 And AP = 1 And 
                                               id_empresa = {0}", IdEmpresa))
        If ds.Tables(0).Rows.Count > 0 Then
            gluevIngDed.Columns.Clear()
            glueIngDed.Properties.DataSource = ds.Tables(0)
            glueIngDed.Properties.ValueMember = "IdIngreso"
            glueIngDed.Properties.DisplayMember = "Descripcion"
            glueIngDed.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevIngDed.BestFitColumns()
            glueIngDed.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay registros del Catálogo de Ingresos, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            Close()
        End If
    End Sub

    Private Sub Limpiar()
        glueEmp.EditValue = -1
        glueSP.EditValue = -1
        glueIngDed.EditValue = -1
        glueTAP.EditValue = -1
        meComentarios.Text = String.Empty
        teCantidad.Text = String.Empty
        teValor.Text = String.Empty
        teIdAP.Text = String.Empty
        ceAplicaLiquidación.Checked = False
        ceAplicaLiquidación.Enabled = False
    End Sub

    Private Sub glueEmp_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmp.EditValueChanged
        glueSP.EditValue = glueEmp.EditValue
        glueTAP.EditValue = 7
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar Datos"
                    ModuloAccesado = 2
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                    CargarNominas()
                    CargarEmp()
                    CargarIngDed()
                    CargarTAP()
                    CargarAP()
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If glueEmp.EditValue = -1 Then
                            MsgBox("Debe elegir el Colaborador a quien se le aplicará la Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                            glueEmp.Focus()
                            Exit Sub
                        ElseIf glueTAP.EditValue = -1 Then
                            MsgBox("Debe elegir el tipo de Acción de Personal para poder continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                            glueTAP.Focus()
                            Exit Sub
                        ElseIf glueIngDed.EditValue = -1 Then
                            MsgBox("Debe elegir el Id del Ingreso para poder continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                            glueIngDed.Focus()
                            Exit Sub
                        ElseIf glueSP.EditValue = -1 Then
                            MsgBox("Debe proporcionar el nombre del solicitante de la Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                            glueSP.Focus()
                            Exit Sub
                        ElseIf teValor.Text = vbNullString Or Val(teValor.Text) <= 0 Then
                            MsgBox("El campo Valor tiene valores vacíos, cero o menores que cero, esto no es correcto y evita poder aplicar esta Acción de Personal, por favor verifique", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                            teCantidad.Focus()
                            Exit Sub
                        ElseIf meComentarios.Text = vbNullString Then
                            MsgBox("Debe especificar las observaciones para esta Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                            meComentarios.Focus()
                            Exit Sub
                        ElseIf ValidarFechaAccion() = False And ceAplicaLiquidación.Checked = False Then
                            MsgBox("No se puede grabar esta Acción de Personal porque existe una Planilla Aprobada, por favor cambie la Fecha", vbOKOnly, "Advertencia")
                            deFecha.Focus()
                            Exit Sub
                        End If

                        objEntAP.IdEmpresa = IdEmpresa
                        objEntAP.IdAP = IIf(teIdAP.Text = vbNullString, 0, Val(teIdAP.Text))
                        objEntAP.IdEmpleado = glueEmp.EditValue
                        objEntAP.IdTA = glueTAP.EditValue
                        objEntAP.SolicitadoPor = glueSP.EditValue
                        objEntAP.AprobadoPor = ""
                        objEntAP.FechaAccion = deFecha.EditValue
                        objEntAP.Cantidad = IIf(teCantidad.Text = vbNullString, 0, Val(teCantidad.Text))
                        objEntAP.Monto = teValor.Text
                        objEntAP.Comentarios = meComentarios.Text
                        objEntAP.IdIngreso = glueIngDed.EditValue
                        objEntAP.AplicaLiquidacion = ceAplicaLiquidación.Checked
                        objEntAP.Uc = Usuario
                        objEntAP.Um = Usuario

                        objNegAP.abAP6(objEntAP)
                        MsgBox("Operación Realizada con Exito", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                        Limpiar()
                        Habilitar(True)
                        CargarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        Exit Sub
                    End Try
                Case "Cancelar"
                    Habilitar(True)
                    Limpiar()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Borrar"
                    If gvDatos.GetFocusedRowCellValue("Aplicada") = False And gvDatos.GetFocusedRowCellValue("Aprobada") = False Then
                        Try
                            objNegFG.EjecutarComando(String.Format("Delete From dhAccionesPersonal Where IdAP = {0} And id_empresa = {1}", gvDatos.GetFocusedRowCellValue("IdAP"), IdEmpresa))
                            Limpiar()
                            Habilitar(True)
                            DeshabilitarPestañas()
                            CargarAP()
                            CargarEmp()
                            CargarIngDed()
                            CargarTAP()
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        MsgBox("Esta Acción de Personal ya esta aplicada o aprobada, por tal razón no es posible elminarla", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Try
                        Dim Margenes As New Printing.Margins(30, 30, 30, 30)
                        Dim Informe As New xrAPIngresos With {.DataSource = Nothing} 'xrAcciondePersonal With {.DataSource = Nothing}
                        Dim dl As New DataSet

                        dl = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa))

                        Informe.xrRazonSocial.Text = RazonSocial
                        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vAcciondePersonal Where id_empresa = {0} " &
                                     " And IdAP = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdAP")))
                        Informe.xrRazonSocial.Text = RazonSocial

                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            Informe.XrPictureBox1.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.XrPictureBox1.Sizing = PictureSizeMode.Stretch
                                Informe.XrPictureBox1.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        If Informe.RowCount > 0 Then
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.ShowDialog()
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbInformation + MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        DialogodeEspera.Close()
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        If gvDatos.GetFocusedRowCellValue("Aplicada") = False And gvDatos.GetFocusedRowCellValue("Aprobada") = False Then
            Habilitar(False)
            Limpiar()
            ceAplicaLiquidación.Enabled = True
            teIdAP.Text = gvDatos.GetFocusedRowCellValue("IdAP")
            glueEmp.EditValue = gvDatos.GetFocusedRowCellValue("IdEmpleado")
            glueTAP.EditValue = gvDatos.GetFocusedRowCellValue("IdTA")
            deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Accion")
            glueSP.EditValue = gvDatos.GetFocusedRowCellValue("Solicitado Por")
            glueIngDed.EditValue = gvDatos.GetFocusedRowCellValue("IdIngreso")
            teCantidad.Text = gvDatos.GetFocusedRowCellValue("Cantidad")
            teValor.Text = gvDatos.GetFocusedRowCellValue("Monto")
            meComentarios.Text = gvDatos.GetFocusedRowCellValue("Comentarios")
            ceAplicaLiquidación.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Aplica Liquidacion")), False, gvDatos.GetFocusedRowCellValue("Aplica Liquidacion"))
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
        Else
            MsgBox("Esta Acción de Personal ya esta aplicada o aprobada y no se puede modificar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        End If
    End Sub

    Private Sub VerificaRadioGroup()
        If rgOpc.EditValue = 1 Then
            teCantidad.Enabled = False
            teValor.Enabled = True
            sbCalcularHE.Enabled = False
            teValor.Focus()
        ElseIf rgOpc.EditValue = 2 Or rgOpc.EditValue = 3 Then
            teCantidad.Enabled = True
            teValor.Enabled = False
            sbCalcularHE.Enabled = True
            teCantidad.Focus()
        End If
        teCantidad.EditValue = 0.00
        teValor.EditValue = 0.00
    End Sub

    Private Sub glueIngDed_EditValueChanged(sender As Object, e As EventArgs) Handles glueIngDed.EditValueChanged
        If glueIngDed.EditValue = 4 Then
            ceBonificacion.Enabled = True
            ceHEcB.Enabled = True
            teBxD.Enabled = True
            sbCalcularHE.Text = "Calcular Horas Extras"
            sbCalcularHE.Enabled = True
            rgOpc.Enabled = False
            'LabelControl16.Enabled = True
            'LabelControl7.Enabled = True
            'LabelControl8.Enabled = True
            teCantidad.Enabled = True
            teValor.Enabled = False
            teCantidad.Focus()
        Else
            rgOpc.Enabled = True
            sbCalcularHE.Text = "Calcular Ingreso"
            ceBonificacion.Enabled = False
            sbCalcularHE.Enabled = False
            ceHEcB.Enabled = False
            teBxD.Enabled = False
            'LabelControl16.Enabled = False
            'LabelControl7.Enabled = False
            'LabelControl8.Enabled = False
            teValor.Enabled = False
            teCantidad.Enabled = False
        End If
        ceAplicaLiquidación.Enabled = True
        VerificaRadioGroup()
        teCantidad.EditValue = 0.00
        teValor.EditValue = 0.00
    End Sub

    Private Sub rgOpc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpc.SelectedIndexChanged
        VerificaRadioGroup()
    End Sub

    Private Sub CalcularValores()
        Dim ds As New DataSet
        Dim SalarioMensual As Double = 0
        Dim sTipoNomina As String = vbNullString
        Dim ValorHora As Double = 0
        Dim Fecha As String = Format(DateSerial(Year(deFecha.EditValue), Month(deFecha.EditValue) + 1, 0), "yyyy/MM/dd")

        'String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            ds = objNegFG.Consultas(String.Format("
                                                /*Select  Case When [Salario USD$] = 0 Or [Salario USD$] Is Null 
                                                            Then [Salario Mensual] 
                                                            Else [Salario Mensual US] * 
                                                                (Select Case When ValorOficial = 0 Or ValorOficial Is Null Then 0 Else ValorOficial End
                                                                 From cTasaCambio 
                                                                 Where Fecha = CONVERT(DATE,'{1}')) 
                                                        End As [Salario Mensual] 
                                                From dhColaborador
                                                Where ([Estado Empleado] = 1 Or [Estado Empleado] = 2 Or [Estado Empleado] = 3) 
                                                And IdEmpleado = {0} And id_empresa = {2}*/
                                                
                                                Select  Case When Q1.[Salario USD$] = 0 Or Q1.[Salario USD$] Is Null 
			                                                Then Q1.[Salario Mensual] 
			                                                Else Q1.[Salario Mensual US] * 
				                                                (
					                                                Select	Case When ValorOficial = 0 Or ValorOficial Is Null 
								                                                Then 0 
								                                                Else ValorOficial 
							                                                End
					                                                From cTasaCambio 
					                                                Where Fecha = CONVERT(DATE,'{1}')
				                                                ) 
		                                                End As [Salario Mensual],
		                                                Coalesce(dn.[Tipo Nomina],'')
                                                From dhColaborador AS Q1
                                                INNER JOIN dhNominas AS dn ON 
	                                                dn.id_empresa = Q1.id_empresa AND 
	                                                dn.IdNomina = Q1.IdNomina
                                                Where (
                                                            Q1.[Estado Empleado] = 1 Or 
                                                            Q1.[Estado Empleado] = 2 Or 
                                                            Q1.[Estado Empleado] = 3
                                                      ) 
                                                And Q1.IdEmpleado = {0} And Q1.id_empresa = {2};", glueEmp.EditValue, Fecha, IdEmpresa))
            SalarioMensual = ds.Tables(0).Rows(0).Item(0)
            sTipoNomina = ds.Tables(0).Rows(0).Item(1)

            If ceBonificacion.Checked = True And ceHEcB.Checked = True Then
                If Val(teBxD.EditValue) > 0 Then
                    If Val(teCantidad.EditValue) > 0 Then
                        If sTipoNomina = "C" Then
                            ValorHora = (((SalarioMensual / 28 / 8) + Val(teBxD.EditValue)) * 2)
                        Else
                            ValorHora = (((SalarioMensual / 30 / 8) + Val(teBxD.EditValue)) * 2)
                        End If
                        teValor.EditValue = ValorHora * Val(teCantidad.EditValue)
                    Else
                        MsgBox("Para poder realizar el cálculo de las horas extras por favor ingrese una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
                        teCantidad.Focus()
                    End If
                Else
                    MsgBox("Para aplicar horas extras con ajuste diario por bonificación debe ingresar el valor de la bonificación diaria", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    teBxD.Focus()
                End If
            ElseIf ceBonificacion.Checked = True And ceHEcB.Checked = False Then
                If Val(teBxD.EditValue) > 0 Then
                    If Val(teCantidad.EditValue) > 0 Then
                        If sTipoNomina = "C" Then
                            ValorHora = (Val(teBxD.EditValue) - (SalarioMensual / 28)) / 8
                        Else
                            ValorHora = (Val(teBxD.EditValue) - (SalarioMensual / 30)) / 8
                        End If
                        teValor.EditValue = ValorHora * Val(teCantidad.EditValue)
                    Else
                        MsgBox("Para poder realizar el cálculo de las horas extras por favor ingrese una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
                        teCantidad.Focus()
                    End If
                Else
                    MsgBox("Para aplicar horas extras con ajuste diario por bonificación debe ingresar el valor de la bonificación diaria", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    teBxD.Focus()
                End If
            ElseIf ceBonificacion.Checked = False And ceHEcB.Checked = False And rgOpc.Enabled = False Then
                If Val(teCantidad.EditValue) > 0 Then
                    If sTipoNomina = "C" Then
                        ValorHora = (((SalarioMensual / 28 / 8)) * 2)
                    Else
                        ValorHora = (((SalarioMensual / 30 / 8)) * 2)
                    End If
                    teValor.EditValue = ValorHora * Val(teCantidad.EditValue)
                Else
                    MsgBox("Para poder realizar el cálculo de las horas extras por favor ingrese una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
                    teCantidad.Focus()
                End If
            ElseIf rgOpc.EditValue = 2 And (sbCalcularHE.Text = "Calcular Ingreso" Or sbCalcularHE.Text = "Calcular Deducción") Then
                If Val(teCantidad.EditValue) > 0 Then
                    If sTipoNomina = "C" Then
                        ValorHora = (((SalarioMensual / 28 / 8)))
                    Else
                        ValorHora = (((SalarioMensual / 30 / 8)))
                    End If
                    teValor.EditValue = Math.Round((ValorHora * Val(teCantidad.EditValue)) * glueIngDed.GetSelectedDataRow("Proporcion"), 2)
                Else
                    MsgBox("Para poder realizar el cálculo debe ingresar una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
                    teCantidad.Focus()
                End If
            ElseIf rgOpc.EditValue = 3 And (sbCalcularHE.Text = "Calcular Ingreso" Or sbCalcularHE.Text = "Calcular Deducción") Then
                If Val(teCantidad.EditValue) > 0 Then
                    If sTipoNomina = "C" Then
                        ValorHora = (((SalarioMensual / 28)))
                    Else
                        ValorHora = (((SalarioMensual / 30)))
                    End If
                    teValor.EditValue = Math.Round((ValorHora * Val(teCantidad.EditValue)) * glueIngDed.GetSelectedDataRow("Proporcion"), 2)
                Else
                    MsgBox("Para poder realizar el cálculo debe ingresar una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
                    teCantidad.Focus()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub teCantidad_EditValueChanged(sender As Object, e As EventArgs) Handles teCantidad.EditValueChanged
        If Val(teCantidad.EditValue) > 0 Then
            CalcularValores()
        End If
    End Sub

    Private Sub glueEmp_Popup(sender As Object, e As EventArgs) Handles glueEmp.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueIngDed_Popup(sender As Object, e As EventArgs) Handles glueIngDed.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueNominas_Popup(sender As Object, e As EventArgs) Handles glueNominas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueSP_Popup(sender As Object, e As EventArgs) Handles glueSP.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTAP_Popup(sender As Object, e As EventArgs) Handles glueTAP.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
