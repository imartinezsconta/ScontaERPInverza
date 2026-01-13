Imports Entidades
Imports Negocio

Public Class xfTipoAccidente
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegTA As New N_TipoAccidente
    Dim objEntTA As New E_TipoAccidente

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhTipoAccidente Where id_empresa = {0}", IdEmpresa), "TipoAccidente")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdTAcc").Width = 60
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
        teIdTAccidente.Text = String.Empty
        teNombre.Text = String.Empty
    End Sub

    Private Sub ControlesObjeto()
        objEntTA.IdEmpresa = IdEmpresa
        objEntTA.IdTAcc = IIf(Val(teIdTAccidente.Text) = 0, 0, Val(teIdTAccidente.Text))
        objEntTA.Descripcion = teNombre.Text
        objEntTA.Uc = Usuario
        objEntTA.Um = Usuario
    End Sub

    Private Sub xfTipoAccidente_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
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
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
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
            objNegTA.abTipoAccidente(objEntTA)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        If gvDatos.GetFocusedRowCellValue("IdTAcc") > 2 Then
            Limpiar()
            Habilitar(False)
            tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
            teIdTAccidente.Text = gvDatos.GetFocusedRowCellValue("IdTAcc")
            teNombre.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            teNombre.Focus()
        Else
            MsgBox("El registro no puede ser modificado", vbInformation + vbOKOnly, "Advertencia")
        End If
    End Sub
End Class