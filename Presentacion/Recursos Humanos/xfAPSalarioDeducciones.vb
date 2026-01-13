Imports System.ComponentModel
Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio

Public Class xfAPSalarioDeducciones
    Public Opcion As Boolean
    Dim objNegFG As New N_FuncionesGenerales
    Dim objNegAP As New N_AccionesPersonal
    Dim objEntAP As New E_AccionesPersonal

    Private Sub CargarEmp()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   Q1.IdEmpleado,
                                                        Q1.Nombres + ' ' + Q1.Apellidos As [Nombre Completo],
                                                        Q3.Descripcion As Cargo,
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
    End Sub

    Private Sub CargarAP()
        Dim ds As New DataSet

        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        If Opcion Then
            ds = objNegFG.Consultas(String.Format("Select * From dhAccionesPersonal Where [Fecha Accion] >= '{0}' And IdTA = 7 And id_empresa = {1} And [Fecha Accion] <= '{2}'", Fi, IdEmpresa, Ff))
            sbCalcularHE.Text = "Calcular Ingreso"
        Else
            'ds = objNegFG.Consultas(String.Format("Select * From dhAccionesPersonal Where [Fecha Accion] >= '{0}' And IdTA = 8 And id_empresa = {1} And [Fecha Accion] <= '{2}'", Fi, IdEmpresa, Ff))
            ds = objNegFG.Consultas(String.Format("Select Q1.IdAP,Q1.IdDeduccion,Q4.Descripcion As Deduccion,Q1.IdEmpleado,Q2.[Nombre Completo],Q1.Aplicada,Q1.IdTA,Q3.Descripcion As [Tipo Accion],Q1.[Fecha Accion]," &
                                              "Q1.[Solicitado Por],Q1.[Aprobado Por],Q1.[Fecha Aprobado],Q1.IdContrato,Q1.IdTipoAusencia,Q1.Cantidad,Q1.Monto,Q1.Comentarios," &
                                              "Q1.[Fecha Anulacion],Q1.[Salario Anterior],Q1.[Nuevo Salario],Q1.IdCargoActual,Q1.IdNuevoCargo,Q1.Aprobada,Q1.[Fecha Aprobada]," &
                                              "Q1.Anulada,Q1.[Anulada Por],Q1.[Hora Extra Bonificada],Q1.[Estado Anterior Colaborador],Q1.[Estado Actual Colaborador]," &
                                              "Q1.uc,Q1.um,Q1.fc,Q1.fm From dhAccionesPersonal As Q1 " &
                                              "Inner Join dhColaborador As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEmpleado = Q2.IdEmpleado " &
                                              "Inner Join dhTipoAP As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdTA = Q3.IdTA " &
                                              "Inner Join dhDeducciones As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.IdDeduccion = Q4.IdDeduccion " &
                                              "Where Q1.[Fecha Accion] >= '{0}' And Q3.Clasificacion = 'Deducciones' " &
                                              "And Q1.id_empresa = {1} And Q1.[Fecha Accion] <= '{2}'", Fi, IdEmpresa, Ff))
            sbCalcularHE.Text = "Calcuar Deducción"
        End If

        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub ActualizarAP()
        Dim ds As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        If Opcion Then
            ds = objNegFG.Consultas(String.Format("Select * From dhAccionesPersonal Where [Fecha Accion] >= '{0}' And [Fecha Accion] <= '{1}' And IdTA = 7 And id_empresa = {2}", Fi, Ff, IdEmpresa))
        Else
            ds = objNegFG.Consultas(String.Format("Select * From dhAccionesPersonal Where [Fecha Accion] >= '{0}' And [Fecha Accion] <= '{1}' And IdTA = 8 And id_empresa = {2}", Fi, Ff, IdEmpresa))
        End If

        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub CargarTAP()
        Dim ds As New DataSet
        If Opcion Then
            ds = objNegFG.Consultas(String.Format("Select IdTA,Descripcion From dhTipoAP Where Clasificacion = 'Ingresos' And id_empresa = {0}", IdEmpresa))
        Else
            ds = objNegFG.Consultas(String.Format("Select IdTA,Descripcion From dhTipoAP Where Clasificacion = 'Deducciones' And id_empresa = {0}", IdEmpresa))
        End If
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
        sbCrear.Enabled = opc
        sbCancelar.Enabled = Not opc
        sbGuardar.Enabled = Not opc
        sbImprimir.Enabled = opc
        sbSalir.Enabled = opc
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

    'Private Sub glueEmp_QueryPopUp(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueEmp.QueryPopUp
    '    gluevEmp.Columns.Item("IdEmpleado").Width = 50
    '    gluevEmp.Columns.Item("Nombre Completo").Width = 240
    '    'gluevEmp.Columns.Item("Departamento").Width = 120
    '    gluevEmp.Columns.Item("Cargo").Width = 250
    '    gluevEmp.Columns.Item("Tipo Empleado").Width = 100
    'End Sub

    'Private Sub glueSP_QueryPopUp(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueSP.QueryPopUp
    '    gluevSP.Columns.Item("IdEmpleado").Width = 50
    '    gluevSP.Columns.Item("Nombre Completo").Width = 240
    '    'gluevSP.Columns.Item("Departamento").Width = 120
    '    gluevSP.Columns.Item("Cargo").Width = 250
    '    gluevSP.Columns.Item("Tipo Empleado").Width = 100
    'End Sub

    Private Sub Limpiar()
        glueEmp.EditValue = -1
        'glueTAP.EditValue = -1
        'deFecha.Text = String.Empty
        glueSP.EditValue = -1
        meComentarios.Text = String.Empty
        teCantidad.Text = String.Empty
        teValor.Text = String.Empty
        'glueIngDed.EditValue = -1
        teIdAP.Text = String.Empty
    End Sub

    Private Sub CargarIngDed()
        Dim ds As New DataSet
        If Opcion Then
            ds = objNegFG.Consultas(String.Format("Select IdIngreso,Descripcion,[Sujeto INSS],[Sujeto IR] From dhIngresos Where Activo = 1 And AP = 1 And id_empresa = {0}", IdEmpresa))
            If ds.Tables(0).Rows.Count > 0 Then
                LabelControl6.Text = "Aplicar al Ingreso:"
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
        Else
            ds = objNegFG.Consultas(String.Format("Select IdDeduccion,Descripcion,IdPagarA,Proporcion From dhDeducciones Where Activa = 1 And AP = 1 And id_empresa = {0}", IdEmpresa))
            If ds.Tables(0).Rows.Count > 0 Then
                LabelControl6.Text = "Aplicar a la Deducción:"
                gluevIngDed.Columns.Clear()
                glueIngDed.Properties.DataSource = ds.Tables(0)
                glueIngDed.Properties.ValueMember = "IdDeduccion"
                glueIngDed.Properties.DisplayMember = "Descripcion"
                glueIngDed.Properties.View.OptionsView.ColumnAutoWidth = False
                gluevIngDed.BestFitColumns()
                glueIngDed.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
            Else
                MsgBox("No hay registros del Catálogo de Deducciones, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
                Close()
            End If
        End If
    End Sub

    'Private Sub glueIngDed_QueryPopUp(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueIngDed.QueryPopUp
    '    If Opcion Then
    '        gluevIngDed.Columns.Item("IdIngreso").Width = 60
    '        gluevIngDed.Columns.Item("Descripcion").Width = 150
    '        gluevIngDed.Columns.Item("Sujeto INSS").Width = 50
    '        gluevIngDed.Columns.Item("Sujeto IR").Width = 50
    '    Else
    '        gluevIngDed.Columns.Item("IdDeduccion").Width = 60
    '        gluevIngDed.Columns.Item("Descripcion").Width = 150
    '        gluevIngDed.Columns.Item("IdPagarA").Width = 50
    '        gluevIngDed.Columns.Item("Proporcion").Width = 50
    '    End If
    'End Sub

    Private Sub xfAPSalarioDeducciones_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Habilitar(True)
        DeshabilitarPestañas()
        Opcion = OpcionxfAPSalario
        CargarAP()
        CargarEmp()
        CargarIngDed()
        CargarTAP()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCancelar.Click
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub glueTAP_QueryPopUp(ByVal sender As Object, ByVal e As CancelEventArgs) Handles glueTAP.QueryPopUp
        gluevTAP.Columns.Item("IdTA").Width = 50
        gluevTAP.Columns.Item("Descripcion").Width = 300
    End Sub

    Private Sub guardar()
        'If glueEmp.EditValue = -1 Then
        '    MsgBox("Debe elegir el Colaborador a quien se le aplicará la Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '    glueEmp.Focus()
        '    Exit Sub
        'ElseIf glueTAP.EditValue = -1 Then
        '    MsgBox("Debe elegir el tipo de Acción de Personal para poder continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '    glueTAP.Focus()
        '    Exit Sub
        'ElseIf glueSP.EditValue = -1 Then
        '    MsgBox("Debe proporcionar el nombre del solicitante de la Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '    glueSP.Focus()
        '    Exit Sub
        'ElseIf teValor.Text = vbNullString Or Val(teValor.Text) <= 0 Then
        '    MsgBox("El campo Valor tiene valores vacíos, cero o menores que cero, esto no es correcto y evita poder aplicar esta Acción de Personal, por favor verifique", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '    teCantidad.Focus()
        '    Exit Sub
        'ElseIf meComentarios.Text = vbNullString Then
        '    MsgBox("Debe especificar las observaciones para esta Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '    meComentarios.Focus()
        '    Exit Sub
        'End If

        'objEntAP.IdEmpresa = IdEmpresa
        'objEntAP.IdAP = IIf(teIdAP.Text = vbNullString, 0, Val(teIdAP.Text))
        'objEntAP.IdEmpleado = glueEmp.EditValue
        'objEntAP.IdTA = glueTAP.EditValue
        'objEntAP.SolicitadoPor = glueSP.EditValue
        'objEntAP.AprobadoPor = ""
        'objEntAP.FechaAccion = deFecha.EditValue
        'objEntAP.Cantidad = IIf(teCantidad.Text = vbNullString, 0, Val(teCantidad.Text))
        'objEntAP.Monto = teValor.Text
        'objEntAP.Comentarios = meComentarios.Text
        'If Opcion Then
        '    objEntAP.IdIngreso = glueIngDed.EditValue
        '    objEntAP.IdDeduccion = 0
        'Else
        '    objEntAP.IdIngreso = 0
        '    objEntAP.IdDeduccion = glueIngDed.EditValue
        'End If
        'objEntAP.Uc = Usuario
        'objEntAP.Um = Usuario

        'Try
        '    objNegAP.abAP6(objEntAP)
        '    MsgBox("Operación Realizada con Exito", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbGuardar.Click
        'guardar()
        Try
            If glueEmp.EditValue = -1 Then
                MsgBox("Debe elegir el Colaborador a quien se le aplicará la Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                glueEmp.Focus()
                Exit Sub
            ElseIf glueTAP.EditValue = -1 Then
                MsgBox("Debe elegir el tipo de Acción de Personal para poder continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                glueTAP.Focus()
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
            ElseIf ValidarFechaAccion() = False Then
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
            If Opcion Then
                objEntAP.IdIngreso = glueIngDed.EditValue
                objEntAP.IdDeduccion = 0
            Else
                objEntAP.IdIngreso = 0
                objEntAP.IdDeduccion = glueIngDed.EditValue
            End If
            objEntAP.Uc = Usuario
            objEntAP.Um = Usuario

            objNegAP.abAP6(objEntAP)
            MsgBox("Operación Realizada con Exito", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
            Limpiar()
            Habilitar(True)
            'xtcOpciones.SelectedTabPageIndex = 0
            CargarAP()
            'tEmpresa.Text = IdEmpresa
            'tRS.Text = RazonSocial
        Catch ex As Exception
            MsgBox(ex.Message)
            Exit Sub
        End Try
    End Sub

    Private Sub sbConsulta_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbConsulta.Click
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
        CargarAP()
        'ActualizarAP()
    End Sub

    Private Function ValidarFechaAccion() As Boolean
        Dim ds As New DataSet
        Dim Fi As String = Year(deFecha.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFecha.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFecha.EditValue).ToString.PadLeft(2, "0")

        ds = objNegFG.Consultas(String.Format("Select COALESCE(Count(IdPlanilla),0) From dhPlanillas Where id_empresa = {0} " &
                                              "And ([Fecha Inicio] <= '{1}' OR [Fecha Fin] <= '{1}') And Aprobada = 1 " &
                                              "And Month([Fecha Inicio]) = {2} And Month([Fecha Fin]) = {2} " &
                                              "And Year([Fecha Inicio]) = {3} And Year([Fecha Fin]) = {3} " &
                                              "And Day([Fecha Inicio]) >= {4} And Day([Fecha Fin]) <= {5}", IdEmpresa, Fi, Month(Fi), Year(Fi), Microsoft.VisualBasic.Day(Fi), Microsoft.VisualBasic.Day(Fi)))
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        If gvDatos.GetFocusedRowCellValue("Aplicada") = False And gvDatos.GetFocusedRowCellValue("Aprobada") = False Then
            Habilitar(False)
            Limpiar()
            teIdAP.Text = gvDatos.GetFocusedRowCellValue("IdAP")
            glueEmp.EditValue = gvDatos.GetFocusedRowCellValue("IdEmpleado")
            glueTAP.EditValue = gvDatos.GetFocusedRowCellValue("IdTA")
            deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Accion")
            glueSP.EditValue = gvDatos.GetFocusedRowCellValue("Solicitado Por")
            If Opcion Then
                glueIngDed.EditValue = gvDatos.GetFocusedRowCellValue("IdIngreso")
            Else
                glueIngDed.EditValue = gvDatos.GetFocusedRowCellValue("IdDeduccion")
            End If
            teCantidad.Text = gvDatos.GetFocusedRowCellValue("Cantidad")
            teValor.Text = gvDatos.GetFocusedRowCellValue("Monto")
            meComentarios.Text = gvDatos.GetFocusedRowCellValue("Comentarios")
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
        Else
            MsgBox("Esta Acción de Personal ya esta aplicada o aprobada y no se puede modificar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        End If
    End Sub

    Private Sub ceBonificacion_CheckedChanged(sender As Object, e As EventArgs) Handles ceBonificacion.CheckedChanged
        'Dim ds As New DataSet
        'ds = objNegFG.Consultas(String.Format("Select Case When Q2.[Ajuste x Dia] Is Null Then 0 Else Q2.[Ajuste x Dia] End As [Ajuste x Dia] From [dh Colaborador] As Q1 Inner Join [dh Puesto] As Q2 On Q1.IdPuesto = Q2.IdPuesto Where Q1.IdEmpleado = '{0}'", glueEmp.EditValue))
        'If ceBonificacion.Checked = True Then
        '    If Val(teCantidad.EditValue) > 0 Then
        '        teValor.Text = Val(teCantidad.EditValue) * (ds.Tables(0).Rows(0).Item(0) / 8)
        '    End If
        'End If
    End Sub

    Private Sub glueIngDed_EditValueChanged(sender As Object, e As EventArgs) Handles glueIngDed.EditValueChanged
        If Opcion Then
            If glueIngDed.EditValue = 4 Then
                ceBonificacion.Enabled = True
                ceHEcB.Enabled = True
                teBxD.Enabled = True
                sbCalcularHE.Text = "Calcular Horas Extras"
                sbCalcularHE.Enabled = True
                rgOpc.Enabled = False
                LabelControl16.Enabled = True
                LabelControl7.Enabled = True
                LabelControl8.Enabled = True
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
                LabelControl16.Enabled = False
                LabelControl7.Enabled = False
                LabelControl8.Enabled = False
                teValor.Enabled = False
                teCantidad.Enabled = False
            End If
        Else
            ceBonificacion.Enabled = False
            ceHEcB.Enabled = False
            teBxD.Enabled = False
            rgOpc.Enabled = True
            sbCalcularHE.Text = "Calcular Deducción"
            LabelControl16.Enabled = False
            LabelControl7.Enabled = False
            LabelControl8.Enabled = False
            teValor.Enabled = False
            teCantidad.Enabled = False
            sbCalcularHE.Enabled = False
        End If
        VerificaRadioGroup()
        teCantidad.EditValue = 0.00
        teValor.EditValue = 0.00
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

    Private Sub sbCalcularHE_Click(sender As Object, e As EventArgs) Handles sbCalcularHE.Click
        'Dim ds As New DataSet
        'Dim SalarioMensual As Double = 0
        'Dim ValorHora As Double = 0
        'Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        'ds = objNegFG.Consultas(String.Format("Select Case When [Salario USD$] = 0 Or [Salario USD$] Is Null Then [Salario Mensual] Else " &
        '                                      "[Salario Mensual] * (Select Case When ValorOficial = 0 Or ValorOficial Is Null Then 0 Else ValorOficial End " &
        '                                      "From cTasaCambio Where Fecha = CONVERT(DATE,'{1}')) End As [Salario Mensual] From dhColaborador " &
        '                                      "Where ([Estado Empleado] = 1 Or [Estado Empleado] = 2 Or [Estado Empleado] = 3) And IdEmpleado = {0} And " &
        '                                      "id_empresa = {2}", glueEmp.EditValue, Fecha, IdEmpresa))
        'SalarioMensual = ds.Tables(0).Rows(0).Item(0)
        'If ceBonificacion.Checked = True And ceHEcB.Checked = True Then
        '    If Val(teBxD.EditValue) > 0 Then
        '        If Val(teCantidad.EditValue) > 0 Then
        '            ValorHora = (((SalarioMensual / 30 / 8) + Val(teBxD.EditValue)) * 2)
        '            teValor.EditValue = ValorHora * Val(teCantidad.EditValue)
        '        Else
        '            MsgBox("Para poder realizar el cálculo de las horas extras por favor ingrese una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
        '            teCantidad.Focus()
        '        End If
        '    Else
        '        MsgBox("Para aplicar horas extras con ajuste diario por bonificación debe ingresar el valor de la bonificación diaria", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '        teBxD.Focus()
        '    End If
        'ElseIf ceBonificacion.Checked = True And ceHEcB.Checked = False Then
        '    If Val(teBxD.EditValue) > 0 Then
        '        If Val(teCantidad.EditValue) > 0 Then
        '            ValorHora = (Val(teBxD.EditValue) - (SalarioMensual / 30)) / 8 '(((SalarioMensual / 30 / 8) - () + Val(teBxD.EditValue)) * 2)
        '            '300 - (7133.14/30)
        '            teValor.EditValue = ValorHora * Val(teCantidad.EditValue)
        '        Else
        '            MsgBox("Para poder realizar el cálculo de las horas extras por favor ingrese una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
        '            teCantidad.Focus()
        '        End If
        '    Else
        '        MsgBox("Para aplicar horas extras con ajuste diario por bonificación debe ingresar el valor de la bonificación diaria", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '        teBxD.Focus()
        '    End If
        'ElseIf ceBonificacion.Checked = False And ceHEcB.Checked = False And rgOpc.Enabled = False Then
        '    If Val(teCantidad.EditValue) > 0 Then
        '        ValorHora = (((SalarioMensual / 30 / 8)) * 2)
        '        teValor.EditValue = ValorHora * Val(teCantidad.EditValue)
        '    Else
        '        MsgBox("Para poder realizar el cálculo de las horas extras por favor ingrese una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
        '        teCantidad.Focus()
        '    End If
        '    'Else
        '    '    MsgBox("Para aplicar horas extras con ajuste diario por bonificación debe ingresar el valor de la bonificación diaria", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        '    '    teBxD.Focus()
        '    'End If
        'ElseIf rgOpc.EditValue = 2 And (sbCalcularHE.Text = "Calcular Ingreso" Or sbCalcularHE.Text = "Calcular Deducción") Then
        '    If Val(teCantidad.EditValue) > 0 Then
        '        ValorHora = (((SalarioMensual / 30 / 8)))
        '        teValor.EditValue = Math.Round((ValorHora * Val(teCantidad.EditValue)), 2)
        '    Else
        '        MsgBox("Para poder realizar el cálculo debe ingresar una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
        '        teCantidad.Focus()
        '    End If
        'ElseIf rgOpc.EditValue = 3 And (sbCalcularHE.Text = "Calcular Ingreso" Or sbCalcularHE.Text = "Calcular Deducción") Then
        '    If Val(teCantidad.EditValue) > 0 Then
        '        ValorHora = (((SalarioMensual / 30)))
        '        teValor.EditValue = Math.Round((ValorHora * Val(teCantidad.EditValue)), 2)
        '    Else
        '        MsgBox("Para poder realizar el cálculo debe ingresar una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
        '        teCantidad.Focus()
        '    End If
        'End If
    End Sub

    Private Sub sbEliminar_Click(sender As Object, e As EventArgs) Handles sbEliminar.Click
        If gvDatos.GetFocusedRowCellValue("Aplicada") = False And gvDatos.GetFocusedRowCellValue("Aprobada") = False Then
            Try
                objNegFG.EjecutarComando(String.Format("Delete From dhAccionesPersonal Where IdAP = {0} And id_empresa = {1}", gvDatos.GetFocusedRowCellValue("IdAP"), IdEmpresa))
                Limpiar()
                Habilitar(True)
                DeshabilitarPestañas()
                Opcion = OpcionxfAPSalario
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
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Try
            Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
            Dim Informe As New xrAcciondePersonal With {.DataSource = Nothing}
            Informe.xrRazonSocial.Text = RazonSocial
            Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vAcciondePersonal Where id_empresa = {0} " &
                                     " And IdAP = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdAP")))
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

    Private Sub rgOpc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpc.SelectedIndexChanged
        VerificaRadioGroup()
    End Sub

    Private Sub glueEmp_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmp.EditValueChanged
        glueSP.EditValue = glueEmp.EditValue
        If Opcion Then
            glueTAP.EditValue = 7
        Else
            glueTAP.EditValue = 8
        End If
    End Sub

    Private Sub CalcularValores()
        Dim ds As New DataSet
        Dim SalarioMensual As Double = 0
        Dim ValorHora As Double = 0
        Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            ds = objNegFG.Consultas(String.Format("Select Case When [Salario USD$] = 0 Or [Salario USD$] Is Null Then [Salario Mensual] Else " &
                                              "[Salario Mensual] * (Select Case When ValorOficial = 0 Or ValorOficial Is Null Then 0 Else ValorOficial End " &
                                              "From cTasaCambio Where Fecha = CONVERT(DATE,'{1}')) End As [Salario Mensual] From dhColaborador " &
                                              "Where ([Estado Empleado] = 1 Or [Estado Empleado] = 2 Or [Estado Empleado] = 3) And IdEmpleado = {0} And " &
                                              "id_empresa = {2}", glueEmp.EditValue, Fecha, IdEmpresa))
            SalarioMensual = ds.Tables(0).Rows(0).Item(0)
            If ceBonificacion.Checked = True And ceHEcB.Checked = True Then
                If Val(teBxD.EditValue) > 0 Then
                    If Val(teCantidad.EditValue) > 0 Then
                        ValorHora = (((SalarioMensual / 30 / 8) + Val(teBxD.EditValue)) * 2)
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
                        ValorHora = (Val(teBxD.EditValue) - (SalarioMensual / 30)) / 8 '(((SalarioMensual / 30 / 8) - () + Val(teBxD.EditValue)) * 2)
                        '300 - (7133.14/30)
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
                    ValorHora = (((SalarioMensual / 30 / 8)) * 2)
                    teValor.EditValue = ValorHora * Val(teCantidad.EditValue)
                Else
                    MsgBox("Para poder realizar el cálculo de las horas extras por favor ingrese una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
                    teCantidad.Focus()
                End If
            ElseIf rgOpc.EditValue = 2 And (sbCalcularHE.Text = "Calcular Ingreso" Or sbCalcularHE.Text = "Calcular Deducción") Then
                If Val(teCantidad.EditValue) > 0 Then
                    ValorHora = (((SalarioMensual / 30 / 8)))
                    teValor.EditValue = Math.Round((ValorHora * Val(teCantidad.EditValue)), 2)
                Else
                    MsgBox("Para poder realizar el cálculo debe ingresar una cantidad mayor que cero", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
                    teCantidad.Focus()
                End If
            ElseIf rgOpc.EditValue = 3 And (sbCalcularHE.Text = "Calcular Ingreso" Or sbCalcularHE.Text = "Calcular Deducción") Then
                If Val(teCantidad.EditValue) > 0 Then
                    ValorHora = (((SalarioMensual / 30)))
                    teValor.EditValue = Math.Round((ValorHora * Val(teCantidad.EditValue)), 2)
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

    Private Sub glueSP_Popup(sender As Object, e As EventArgs) Handles glueSP.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTAP_Popup(sender As Object, e As EventArgs) Handles glueTAP.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class