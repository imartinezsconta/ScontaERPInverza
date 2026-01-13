Imports Entidades
Imports Negocio

Public Class xfNivelAcademico
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegNA As New N_NivelAcademico
    Dim objEntNA As New E_NivelAcademico

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhNivelAcademico Where id_empresa = {0}", IdEmpresa), "NivelAcademico")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdNA").Width = 60
        gvDatos.Columns.Item("Descripcion").Width = 300
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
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
        teIdNivel.Text = String.Empty
        teNombre.Text = String.Empty
    End Sub

    Private Sub ControlesObjeto()
        objEntNA.IdEmpresa = IdEmpresa
        objEntNA.IdNA = IIf(Val(teIdNivel.Text) = 0, 0, Val(teIdNivel.Text))
        objEntNA.Descripcion = teNombre.Text
        objEntNA.Uc = Usuario
        objEntNA.Um = Usuario
    End Sub

    Private Sub xfNivelAcademico_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        teNombre.Focus()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teNombre.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teNombre.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        If Validar() Then
            ControlesObjeto()
            objNegNA.abNivelAcademico(objEntNA)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdNivel.Text = gvDatos.GetFocusedRowCellValue("IdNA")
        teNombre.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        teNombre.Focus()
    End Sub
End Class