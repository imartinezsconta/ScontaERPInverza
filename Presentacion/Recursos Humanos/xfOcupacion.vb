Imports Entidades
Imports Negocio

Public Class xfOcupacion
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegO As New N_Ocupacion
    Dim objEntO As New E_Ocupacion

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhOcupacion Where id_empresa = {0}", IdEmpresa), "Ocupacion")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdOcupacion").Width = 50
        gvDatos.Columns.Item("Descripcion").Width = 200
        gvDatos.Columns.Item("Profesional").Width = 60
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
        gcConsulta.Text = "Botones de Acción (Registros Grabados: " & ContarRegistros() & ")"
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        sbCrear.Enabled = opc
        sbGuardar.Enabled = Not opc
        sbCancelar.Enabled = Not opc
        sbImprimir.Enabled = opc
        sbSalir.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdO.Text = String.Empty
        teDescripcion.Text = String.Empty
        cePro.Checked = False
    End Sub

    Private Sub ControlesObjeto()
        objEntO.IdEmpresa = IdEmpresa
        objEntO.IdOcupacion = IIf(Val(teIdO.Text) = 0, 0, Val(teIdO.Text))
        objEntO.Descripcion = teDescripcion.Text
        objEntO.Profesional = cePro.Checked
        objEntO.Uc = Usuario
        objEntO.Um = Usuario
    End Sub

    Private Sub xfOcupacion_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        teDescripcion.Focus()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Nombre del Departamento no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        If Validar() Then
            ControlesObjeto()
            objNegO.abOcupacion(objEntO)
            CargarDatos()
            Limpiar()
            Habilitar(True)
            gcConsulta.Text = "Botones de Acción (Registros Grabados: " & ContarRegistros() & ")"
        End If
    End Sub

    Private Sub gvDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdO.Text = gvDatos.GetFocusedRowCellValue("IdOcupacion")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        cePro.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Profesional")), False, gvDatos.GetFocusedRowCellValue("Profesional"))
        teDescripcion.Focus()
    End Sub

    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select Count(IdOcupacion) As Registros From dhOcupacion Where id_empresa = {0}", IdEmpresa), "Ocupacion")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub
End Class