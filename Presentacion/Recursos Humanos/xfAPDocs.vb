Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio

Public Class xfAPDocs
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegAP As New N_AccionesPersonal
    Dim objEntAP As New E_AccionesPersonal

    Private Sub CargarEmp()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   Q1.IdEmpleado,Q1.Nombres + ' ' + Q1.Apellidos As [Nombre Completo],
                                                        Q3.Descripcion As Cargo
                                               From dhColaborador As Q1 
                                               Inner Join dhPuestos As Q3 On Q1.IdPuesto = Q3.IdPuesto And Q3.id_empresa = Q1.id_empresa 
                                               Where Q1.id_empresa = {0}", IdEmpresa), "Colaboradores")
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

            gluevAP.Columns.Clear()
            glueAP.Properties.DataSource = ds.Tables(0)
            glueAP.Properties.ValueMember = "IdEmpleado"
            glueAP.Properties.DisplayMember = "Nombre Completo"
            glueAP.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevAP.BestFitColumns()
            glueAP.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay Colaboradores registrados, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            Exit Sub
        End If
    End Sub

    Private Sub CargarAP()
        Dim ds As New DataSet

        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        ds = objNegFG.Consultas(String.Format("Select Q1.IdAP,Q1.IdEmpleado,Q2.[Nombre Completo],Q1.Aplicada,Q1.IdTA,Q3.Descripcion As [Tipo Accion],Q1.[Fecha Accion]," &
                                              "Q1.[Solicitado Por],Q1.[Aprobado Por],Q1.[Fecha Aprobado],Q1.IdContrato,Q1.IdTipoAusencia,Q1.Cantidad,Q1.Monto,Q1.Comentarios," &
                                              "Q1.[Fecha Anulacion],Q1.[Salario Anterior],Q1.[Nuevo Salario],Q1.IdCargoActual,Q1.IdNuevoCargo,Q1.Aprobada,Q1.[Fecha Aprobada]," &
                                              "Q1.Anulada,Q1.[Anulada Por],Q1.[Hora Extra Bonificada],Q1.[Estado Anterior Colaborador],Q1.[Estado Actual Colaborador]," &
                                              "Q1.uc,Q1.um,Q1.fc,Q1.fm From dhAccionesPersonal As Q1 " &
                                              "Inner Join dhColaborador As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEmpleado = Q2.IdEmpleado " &
                                              "Inner Join dhTipoAP As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdTA = Q3.IdTA " &
                                              "Where Q1.[Fecha Accion] >= '{0}' And Q3.Clasificacion = 'Documentos' " &
                                              "And Q1.id_empresa = {1} And Q1.[Fecha Accion] <= '{2}'", Fi, IdEmpresa, Ff), "AP")

        '"Where [Fecha Accion] >= '{0}' And ((IdTA >= 1 And IdTA <= 6) Or IdTA = 9 Or IdTA = 10 Or IdTA = 13 Or IdTA = 14) " &
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub ActualizarAP()
        Dim ds As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        ds = objNegFG.Consultas(String.Format("Select * From dhAccionesPersonal Where [Fecha Accion] >= '{0}' And [Fecha Accion] <= '{1}' And ((IdTA >= 1 And IdTA <= 6) Or IdTA = 9 Or IdTA = 10 Or IdTA = 13) And id_empresa = {2}", Fi, Ff, IdEmpresa), "AP")

        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub CargarTAP()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select IdTA,Descripcion From dhTipoAP Where Clasificacion = 'Documentos' And id_empresa = {0} Order by IdTA", IdEmpresa), "TipoAP")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevTAP.Columns.Clear()
            glueTAP.Properties.DataSource = ds.Tables(0)
            'glueTAP.Properties.PopupFormSize = New Size(500, 200)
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
        sbCrear.Enabled = opc
        sbCancelar.Enabled = Not opc
        sbGuardar.Enabled = Not opc
        sbImprimir.Enabled = opc
        sbSalir.Enabled = opc
        sbBorrar.Enabled = opc
        xtcOpciones.SelectedTabPageIndex = 1
        xtcOpciones.TabPages(1).PageEnabled = Not opc
        xtcOpciones.TabPages(0).PageEnabled = opc
    End Sub

    'Private Sub CargarTrabajadores()
    '    Dim ds As New DataSet
    '    ds = objNegFG.Consultas("Select IdEmpleado,Nombres + ' ' + Apellidos As Nombre,IdDepartamento,IdPuesto From [dh Colaborador] Where [Estado Empleado] = 1 Or [Estado Empleado] = 2")
    '    'tevSP11.Columns.Clear()
    '    'teSP11.Properties.DataSource = ds.Tables(0)
    '    'teSP11.Properties.ValueMember = "Nombres"
    '    'teSP11.Properties.DisplayMember = "Nombres"
    '    'teSP11.Properties.PopupFormSize = New Size(500, 300)
    '    'tevSP11.BestFitColumns()
    'End Sub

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

    Private Sub CargarContratos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select IdContrato,IdEmpleado,Clasificacion,[Fecha Inicio],[Fecha Fin] From dhColaboradorContrato Where IdEmpleado = {0} And id_empresa = {1}", glueEmp.EditValue, IdEmpresa), "Contratos")
        gluevContrato.Columns.Clear()
        If ds.Tables(0).Rows.Count <> 0 Then
            glueContrato.Properties.DataSource = ds.Tables(0)
            glueContrato.Properties.ValueMember = "IdContrato"
            glueContrato.Properties.DisplayMember = "Clasificacion"
            glueContrato.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevContrato.BestFitColumns()
            glueContrato.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        End If
    End Sub

    Private Sub CargarPuestos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select IdPuesto,Descripcion,Activo,[Jefe Inmediato] From dhPuestos Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Puestos")
        gluevNC.Columns.Clear()
        glueNC.Properties.DataSource = ds.Tables(0)
        glueNC.Properties.ValueMember = "IdPuesto"
        glueNC.Properties.DisplayMember = "Descripcion"
        'glueNC.Properties.PopupFormSize = New Size(400, 400)
        glueNC.Properties.View.OptionsView.ColumnAutoWidth = False
        gluevNC.BestFitColumns()
        glueNC.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfAPDocs_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CargarEmp()
        CargarTAP()
        CargarAP()
        Habilitar(True)
        DeshabilitarPestañas()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub glueTAP_EditValueChanged_1(ByVal sender As Object, ByVal e As EventArgs) Handles glueTAP.EditValueChanged
        Select Case glueTAP.EditValue
            Case 1, 2, 3
                CargarContratos()
                gcNRT.Enabled = True
                gcMC.Enabled = False
                gcMS.Enabled = False
                If glueTAP.EditValue = 1 Or glueTAP.EditValue = 3 Then
                    teContratoAnterior.Text = vbNullString
                    LabelControl6.Visible = False
                    teContratoAnterior.Visible = False
                    If glueTAP.EditValue = 3 Then
                        Dim ds As New DataSet
                        ds = objNegFG.Consultas(String.Format("Select Case When IdContrato Is Null Then 0 Else IdContrato End As IdContrato From dhColaborador Where IdEmpleado = {0} And id_empresa = {1}", glueEmp.EditValue, IdEmpresa), "Colaboradores")
                        If ds.Tables(0).Rows(0).Item(0) <> 0 Then
                            glueContrato.EditValue = ds.Tables(0).Rows(0).Item(0).ToString
                            glueContrato.Enabled = False
                        End If
                    Else
                        glueContrato.Enabled = True
                    End If
                Else
                    Dim ds As New DataSet
                    ds = objNegFG.Consultas(String.Format("Select IdContrato From dhColaborador Where IdEmpleado = {0} And id_empresa = {1}", glueEmp.EditValue, IdEmpresa), "Colaboradores")
                    teContratoAnterior.Text = ds.Tables(0).Rows(0).Item(0).ToString
                    LabelControl6.Visible = True
                    teContratoAnterior.Visible = True
                End If
            Case 4, 5, 6
                If glueTAP.EditValue = 4 Then
                    gcNRT.Enabled = False
                    gcMC.Enabled = False
                    gcMS.Enabled = True
                    Dim ds As New DataSet
                    ds = objNegFG.Consultas(String.Format("Select Case When [Salario Mensual] Is Null Then 0 Else [Salario Mensual] End From dhColaborador Where IdEmpleado = {0} And id_empresa = {1}", glueEmp.EditValue, IdEmpresa), "Colaboradores")
                    teSA.Text = ds.Tables(0).Rows(0).Item(0)
                ElseIf glueTAP.EditValue = 5 Then
                    gcNRT.Enabled = False
                    gcMC.Enabled = True
                    gcMS.Enabled = False
                    Dim ds As New DataSet
                    CargarPuestos()
                    ds = objNegFG.Consultas(String.Format("Select IdPuesto From dhColaborador Where IdEmpleado = {0} And id_empresa = {1}", glueEmp.EditValue, IdEmpresa), "Colaboradores")
                    teCA.Text = ds.Tables(0).Rows(0).Item(0)
                ElseIf glueTAP.EditValue = 6 Then
                    gcNRT.Enabled = False
                    gcMC.Enabled = False
                    gcMS.Enabled = False
                End If
        End Select
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    'Private Sub glueTAP_QueryPopUp1(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueTAP.QueryPopUp
    '    gluevTAP.Columns.Item("IdTA").Width = 50
    '    gluevTAP.Columns.Item("Descripcion").Width = 350
    'End Sub

    'Private Sub glueEmp_QueryPopUp1(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueEmp.QueryPopUp
    '    gluevEmp.Columns.Item("IdEmpleado").Width = 50
    '    gluevEmp.Columns.Item("Nombre Completo").Width = 240
    '    'gluevEmp.Columns.Item("Departamento").Width = 120
    '    gluevEmp.Columns.Item("Cargo").Width = 250
    '    'gluevEmp.Columns.Item("Tipo Empleado").Width = 100
    'End Sub

    'Private Sub glueSP_QueryPopUp(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueSP.QueryPopUp
    '    gluevSP.Columns.Item("IdEmpleado").Width = 50
    '    gluevSP.Columns.Item("Nombre Completo").Width = 240
    '    'gluevSP.Columns.Item("Departamento").Width = 120
    '    gluevSP.Columns.Item("Cargo").Width = 250
    '    'gluevSP.Columns.Item("Tipo Empleado").Width = 100
    'End Sub

    'Private Sub glueAP_QueryPopUp(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueAP.QueryPopUp
    '    gluevAP.Columns.Item("IdEmpleado").Width = 50
    '    gluevAP.Columns.Item("Nombre Completo").Width = 240
    '    'gluevAP.Columns.Item("Departamento").Width = 120
    '    gluevAP.Columns.Item("Cargo").Width = 250
    '    'gluevAP.Columns.Item("Tipo Empleado").Width = 100
    'End Sub

    Private Sub Limpiar()
        glueEmp.EditValue = -1
        glueTAP.EditValue = -1
        deFecha.Text = String.Empty
        glueSP.EditValue = -1
        glueAP.EditValue = -1
        meComentarios.Text = String.Empty
        glueContrato.EditValue = -1
        teContratoAnterior.Text = String.Empty
        teSA.Text = String.Empty
        teSN.Text = String.Empty
        teCA.Text = String.Empty
        glueNC.EditValue = -1
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCancelar.Click
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub Guardar()
        If glueEmp.EditValue = -1 Then
            MsgBox("Debe elegir el Colaborador a quien se le aplicará la Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueEmp.Focus()
            Exit Sub
        ElseIf glueTAP.EditValue = -1 Then
            MsgBox("Debe elegir el tipo de Acción de Personal para poder continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueTAP.Focus()
            Exit Sub
        ElseIf glueSP.EditValue = -1 Then
            MsgBox("Debe elegir el nombre del solicitante de la Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueSP.Focus()
            Exit Sub
        ElseIf glueAP.EditValue = -1 Then
            MsgBox("Debe elegir el nombre de la persona que autoriza esta Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueAP.Focus()
            Exit Sub
        ElseIf (teSN.Text = vbNullString Or Val(teSN.Text) <= 0 Or Val(teSN.EditValue) <= Val(teSA.EditValue)) And glueTAP.EditValue = 4 Then
            MsgBox("El campo Salario Nuevo no puede ser vacío, cero, menor que cero o menor o igual que el salario original, pues no tendría sentido aplicar esta Acción de Personal, por favor verifique", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teSN.Focus()
            Exit Sub
        ElseIf (glueNC.EditValue = -1 Or glueNC.EditValue = Val(teCA.Text)) And glueTAP.EditValue = 5 Then
            MsgBox("Debe elegir el Nuevo Puesto a aplicar o el Nuevo Puesto debe ser diferente al orignal pues no tendría sentido aplicar esta Acción de Personal, por favor verifique", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teSN.Focus()
            Exit Sub
        ElseIf meComentarios.Text = vbNullString Then
            MsgBox("Debe especificar las observaciones para esta Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            meComentarios.Focus()
            Exit Sub
        ElseIf deFecha.EditValue.ToString = "" Or deFecha.EditValue = Nothing Then
            MsgBox("Debe ingresar una fecha válida para la acción de personal, por favor verifique", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            deFecha.Focus()
            Exit Sub
        End If

        objEntAP.IdEmpresa = IdEmpresa
        objEntAP.IdAP = IIf(teIdAP.Text = vbNullString, 0, Val(teIdAP.Text))
        objEntAP.IdEmpleado = glueEmp.EditValue
        objEntAP.IdTA = glueTAP.EditValue
        objEntAP.SolicitadoPor = glueSP.EditValue
        objEntAP.AprobadoPor = glueAP.EditValue
        objEntAP.FechaAccion = deFecha.EditValue
        objEntAP.Comentarios = meComentarios.Text
        objEntAP.Uc = Usuario
        objEntAP.Um = Usuario

        Select Case glueTAP.EditValue
            Case 1, 2, 3
                objEntAP.IdContrato = glueContrato.EditValue
            Case 4
                objEntAP.SalarioAnterior = teSA.Text
                objEntAP.NuevoSalario = teSN.Text
            Case 5
                objEntAP.IdCargoActual = teCA.Text()
                objEntAP.IdNuevoCargo = glueNC.EditValue
            Case 9, 10
                objEntAP.IdContrato = 0
        End Select
        Try
            Select Case glueTAP.EditValue
                Case 1, 2, 3, 9, 10, 13, 14
                    objNegAP.abAP123(objEntAP)
                Case 4
                    objNegAP.abAP4(objEntAP)
                Case 5
                    objNegAP.abAP5(objEntAP)
                Case 6
                    objNegAP.abAP12(objEntAP)
            End Select
            MsgBox("Operación Realizada con Exito", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
            CargarEmp()
            CargarTAP()
            CargarAP()
            Habilitar(True)
            DeshabilitarPestañas()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbGuardar.Click
        If ValidarFechaAccion() = False Then
            MsgBox("No puede Grabar esta Acción de Personal porque ya hay una Planilla de Pago en estado Aprobada, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Guardar()
        Limpiar()
        Habilitar(True)
        CargarAP()
        xtcOpciones.SelectedTabPageIndex = 0
    End Sub

    Private Function ValidarFechaAccion() As Boolean
        Dim ds As New DataSet
        Dim Fi As String = Year(deFecha.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFecha.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFecha.EditValue).ToString.PadLeft(2, "0")

        ds = objNegFG.Consultas(String.Format("Select COALESCE(Count(IdPlanilla),0) From dhPlanillas Where id_empresa = {0} " &
                                              "And ([Fecha Inicio] <= '{1}' OR [Fecha Fin] <= '{1}') And Aprobada = 1 " &
                                              "And Month([Fecha Inicio]) = {2} And Month([Fecha Fin]) = {2} " &
                                              "And Year([Fecha Inicio]) = {3} And Year([Fecha Fin]) = {3} " &
                                              "And Day([Fecha Inicio]) >= {4} And Day([Fecha Fin]) <= {5}", IdEmpresa, Fi, Month(Fi), Year(Fi), Microsoft.VisualBasic.Day(Fi), Microsoft.VisualBasic.Day(Fi)), "Acciones")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub sbConsulta_Click(sender As Object, e As EventArgs) Handles sbConsulta.Click
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
        ActualizarAP()
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Try
            Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
            Dim Informe As New xrAcciondePersonal With {.DataSource = Nothing}
            Informe.xrRazonSocial.Text = RazonSocial
            Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vAcciondePersonal Where id_empresa = {0} " &
                                     " And IdAP = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdAP")), "vAP")
            Informe.xrRazonSocial.Text = RazonSocial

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
    End Sub

    Private Sub glueEmp_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmp.EditValueChanged
        glueSP.EditValue = glueEmp.EditValue
    End Sub

    Private Sub sbBorrar_Click(sender As Object, e As EventArgs) Handles sbBorrar.Click
        Try
            If gvDatos.GetFocusedRowCellValue("Anulada") Then
                MsgBox("Esta Acción de Personal no se puede Eliminar porque esta Aplicada", vbOKOnly, "Advertencia")
                Exit Sub
            Else
                If MsgBox("¿Esta seguro de Eliminar esta Acción de Personal?", vbYesNo, "Advertencia") = vbYes Then
                    If gvDatos.GetFocusedRowCellValue("IdTA") = 4 Then
                        objNegFG.EjecutarComando(String.Format("Update dhColaborador Set [Salario Mensual] = {0} Where id_empresa = {1} " &
                                                           "And IdEmpleado = {2};", gvDatos.GetFocusedRowCellValue("Salario Anterior"),
                                                                                   IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEmpleado")))
                    ElseIf gvDatos.GetFocusedRowCellValue("IdTA") = 5 Then
                        objNegFG.EjecutarComando(String.Format("Update dhColaborador Set IdPuesto = {0} Where id_empresa = {1} " &
                                                           "And IdEmpleado = {2};", gvDatos.GetFocusedRowCellValue("IdCargoActual"),
                                                                                   IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEmpleado")))
                    ElseIf gvDatos.GetFocusedRowCellValue("IdTA") = 3 Or gvDatos.GetFocusedRowCellValue("IdTA") = 9 Or gvDatos.GetFocusedRowCellValue("IdTA") = 10 &
                            gvDatos.GetFocusedRowCellValue("IdTA") = 13 Or gvDatos.GetFocusedRowCellValue("IdTA") = 14 Then
                        objNegFG.EjecutarComando(String.Format("Update dhColaborador Set [Estado Empleado] = {0} Where id_empresa = {1} " &
                                                           "And IdEmpleado = {2};", gvDatos.GetFocusedRowCellValue("Estado Anterior Colaborador"),
                                                                                   IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEmpleado")))
                    End If
                    objNegFG.EjecutarComando(String.Format("Delete From dhAccionesPersonal Where id_empresa = {0} " &
                                                           "And IdAP = {1} And Aplicada = 1 And Anulada = 0 And " &
                                                           "IdEmpleado = {2}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdAP"),
                                                                                                gvDatos.GetFocusedRowCellValue("IdEmpleado")))
                    MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                    Limpiar()
                    Habilitar(True)
                    CargarAP()
                    xtcOpciones.SelectedTabPageIndex = 0
                Else
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueAP_Popup(sender As Object, e As EventArgs) Handles glueAP.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueContrato_Popup(sender As Object, e As EventArgs) Handles glueContrato.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueEmp_Popup(sender As Object, e As EventArgs) Handles glueEmp.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueNC_Popup(sender As Object, e As EventArgs) Handles glueNC.Popup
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