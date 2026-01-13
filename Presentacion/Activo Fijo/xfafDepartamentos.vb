Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio

Partial Public Class xfafDepartamentos
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegDepartamento As New N_Departamento
    Dim objEntDepartamento As New E_Departamento

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhDepartamentos Where id_empresa = {0}", IdEmpresa), "Departamento")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdDepartamento").Width = 50
        gvDatos.Columns.Item("Nombre").Width = 200
        gvDatos.Columns.Item("Responsable").Width = 200
        gvDatos.Columns.Item("Activo").Width = 60
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
        gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc

        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = Not opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdDep.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceActivo.Checked = False
        teResponsable.Text = String.Empty
    End Sub

    Private Sub ControlesObjeto()
        objEntDepartamento.IdEmpresa = IdEmpresa
        objEntDepartamento.IdDepartamento = IIf(Val(teIdDep.Text) = 0, 0, Val(teIdDep.Text))
        objEntDepartamento.Nombre = teDescripcion.Text
        objEntDepartamento.Responsable = teResponsable.Text
        objEntDepartamento.Activo = ceActivo.Checked
        objEntDepartamento.Uc = Usuario
        objEntDepartamento.Um = Usuario
    End Sub

    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select Count(IdDepartamento) As Registros From dhDepartamentos Where id_empresa = {0}", IdEmpresa), "Departamentos")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Nombre del Departamento no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf teResponsable.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Responsable del Departamento no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teResponsable.Focus()
        End If
    End Function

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
                        objNegDepartamento.abDepartamento(objEntDepartamento)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
                Case "CC Planillas"
                    If teIdDep.EditValue = vbNullString Or teIdDep.EditValue = "" Then
                        MsgBox("Debe cargar un departamento", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    Else
                        Dim ingresoPorDepartamento As New xfConfiguraDepartamentoIngreso
                        ingresoPorDepartamento.idDepartamento = teIdDep.EditValue
                        ingresoPorDepartamento.departamento = teDescripcion.Text
                        ingresoPorDepartamento.ShowDialog()
                    End If
                Case "CC Provision"
                    If teIdDep.EditValue = vbNullString Or teIdDep.EditValue = "" Then
                        MsgBox("Debe cargar un Departamento", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    Else
                        Dim provisionPorDepartamento As New xfdhDepartamentosRP
                        provisionPorDepartamento.tIdDepartamento.EditValue = Val(teIdDep.EditValue)
                        provisionPorDepartamento.teDepartamento.EditValue = teDescripcion.Text
                        provisionPorDepartamento.ShowDialog()
                    End If
                Case "Actualizar"
                    CargarDatos()
                    Limpiar()
                    Habilitar(True)
                    gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        'Limpiar()
        'Habilitar(False)
        'tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        'teIdDep.Text = gvDatos.GetFocusedRowCellValue("IdDepartamento")
        'teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Nombre")
        'teResponsable.Text = gvDatos.GetFocusedRowCellValue("Responsable")
        'ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        'teDescripcion.Focus()
    End Sub

    Private Sub xfafDepartamentos_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub
End Class
