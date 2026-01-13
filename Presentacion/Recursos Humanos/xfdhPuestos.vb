Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfdhPuestos
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegPuesto As New N_Puesto
    Dim objEntPuesto As New E_Puesto

    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select Count(IdPuesto) As Registros From dhPuestos Where id_empresa = {0}", IdEmpresa), "Puestos")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhPuestos Where id_empresa = {0}", IdEmpresa), "Puestos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
        gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())

        ds = Nothing
        ds = objNegFG.Consultas(String.Format("Select   id_empresa,
                                                        IdIngreso,
                                                        Descripcion,
                                                        Activo,
                                                        [Sujeto INSS],
                                                        [Sujeto IR],
                                                        AP,
                                                        Proporcion 
                                              From dhIngresos
                                              Where Activo = 1 And id_empresa = {0} And
                                              IdIngreso Not In (1,2,3,4);", IdEmpresa), "Documentos")
        gluevIngreso.Columns.Clear()
        glueIngreso.Properties.DataSource = ds.Tables(0)
        glueIngreso.Properties.ValueMember = "IdIngreso"
        glueIngreso.Properties.DisplayMember = "Descripcion"
        gluevIngreso.OptionsView.ColumnAutoWidth = False
        gluevIngreso.BestFitColumns()
        glueIngreso.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf teResponsable.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Responsable del Departamento no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teResponsable.Focus()
        ElseIf teValorHoraInterna.Text = vbNullString Or Val(teValorHoraInterna.Text) = 0 Then
            Validar = False
            MsgBox("El valor de la hora de trabajo no puede ser vacío o cero", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teValorHoraInterna.Focus()
        End If
    End Function

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdPuesto.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceActivo.Checked = False
        teResponsable.Text = String.Empty
        meDescripcionG.Text = String.Empty
        meRequisitos.Text = String.Empty
        teSalario.Text = String.Empty
        teValorHoraInterna.Text = String.Empty
        teResponsable.Text = String.Empty
        ceViatico.Checked = False
        teValorViatico.Enabled = False
        glueIngreso.EditValue = -1
    End Sub

    Private Sub ControlesObjeto()
        Try
            objEntPuesto.IdEmpresa = IdEmpresa
            objEntPuesto.IdPuesto = IIf(Val(teIdPuesto.Text) = 0, 0, Val(teIdPuesto.Text))
            objEntPuesto.Descripcion = teDescripcion.Text
            objEntPuesto.JefeInmediato = teResponsable.Text
            objEntPuesto.Activo = ceActivo.Checked
            objEntPuesto.DescripcionGeneral = meDescripcionG.Text
            objEntPuesto.Requisitos = meRequisitos.Text
            objEntPuesto.SalarioActual = IIf(teSalario.Text = vbNullString, 0, Val(teSalario.EditValue))
            objEntPuesto.SalarioDiario = Val(teSalario.EditValue) / 30
            objEntPuesto.Bonificacion = IIf(tBonificacion.Text = vbNullString, 0, Val(tBonificacion.EditValue))
            objEntPuesto.IdIngreso = glueIngreso.EditValue
            objEntPuesto.Viatico = ceViatico.Checked
            objEntPuesto.ValorViatico = Val(teValorViatico.EditValue)
            objEntPuesto.Uc = Usuario
            objEntPuesto.Um = Usuario
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfdhPuestos_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            Habilitar(True)
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial

            With Me.glueIngreso.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdPuesto.Text = gvDatos.GetFocusedRowCellValue("IdPuesto")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        teResponsable.Text = gvDatos.GetFocusedRowCellValue("Jefe Inmediato")
        meDescripcionG.Text = gvDatos.GetFocusedRowCellValue("Descripcion General")
        meRequisitos.Text = gvDatos.GetFocusedRowCellValue("Requisitos")
        teSalario.Text = gvDatos.GetFocusedRowCellValue("Salario Actual")
        teValorHoraInterna.Text = gvDatos.GetFocusedRowCellValue("Salario Diario")
        tBonificacion.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Bonificacion")), 0, gvDatos.GetFocusedRowCellValue("Bonificacion"))
        ceViatico.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Viatico")), False, gvDatos.GetFocusedRowCellValue("Viatico"))
        teValorViatico.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Valor Viatico")), 0, gvDatos.GetFocusedRowCellValue("Valor Viatico"))
        glueIngreso.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdIngreso")), 0, gvDatos.GetFocusedRowCellValue("IdIngreso"))
    End Sub

    Private Sub teSalario_EditValueChanged(sender As Object, e As EventArgs) Handles teSalario.EditValueChanged
        If teSalario.Text <> vbNullString Then
            teValorHoraInterna.Text = Val(teSalario.EditValue) / 30
        Else
            teValorHoraInterna.Text = 0
        End If
    End Sub

    Private Sub ceViatico_CheckedChanged(sender As Object, e As EventArgs) Handles ceViatico.CheckedChanged
        If ceViatico.Checked Then
            teValorViatico.Enabled = True
        Else
            teValorViatico.Enabled = False
        End If
    End Sub

    Private Sub glueIngreso_Popup(sender As Object, e As EventArgs) Handles glueIngreso.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    teDescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNegPuesto.abPuesto(objEntPuesto)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
                    End If
                Case "Actualizar"
                    CargarDatos()
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
