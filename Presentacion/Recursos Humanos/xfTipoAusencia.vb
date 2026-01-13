Imports Entidades
Imports Negocio

Public Class xfTipoAusencia
    Dim objnFG As New nFuncionesGenerales
    Dim objNegTA As New N_TipoAusencia
    Dim objEntTA As New E_TipoAusencia

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        'ds = objNegTA.ListarDatos
        ds = objnFG.Consultas(String.Format("Select * From dhTipoAusencia Where id_empresa = {0}", IdEmpresa), "Ausencias")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdTipoAusencia").Width = 60
        gvDatos.Columns.Item("Descripcion").Width = 300
        gvDatos.Columns.Item("Justificada").Width = 50
        gvDatos.Columns.Item("Pagada").Width = 50
        gvDatos.Columns.Item("uc").Width = 50
        gvDatos.Columns.Item("um").Width = 50
        gvDatos.Columns.Item("fc").Width = 80
        gvDatos.Columns.Item("fm").Width = 80
        'gvDatos.BestFitColumns()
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
        teIdTAusencia.Text = String.Empty
        teNombre.Text = String.Empty
        ceJustificada.Checked = False
        cePagada.Checked = False
    End Sub

    Private Sub xfTipoAusencia_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCrear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        teNombre.Focus()
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub ControlesObjeto()
        objEntTA.IdEmpresa = IdEmpresa
        objEntTA.IdTipoAusencia = IIf(Val(teIdTAusencia.Text) = 0, 0, Val(teIdTAusencia.Text))
        objEntTA.Descripcion = teNombre.Text
        objEntTA.Justificada = ceJustificada.Checked
        objEntTA.Pagada = cePagada.Checked
        objEntTA.Uc = Usuario
        objEntTA.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teNombre.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teNombre.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        If Validar() Then
            ControlesObjeto()
            objNegTA.abTipoAusencia(objEntTA)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        If gvDatos.GetFocusedRowCellValue("IdTipoAusencia") > 3 Then
            Limpiar()
            tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
            teIdTAusencia.Text = gvDatos.GetFocusedRowCellValue("IdTipoAusencia")
            teNombre.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            ceJustificada.Checked = gvDatos.GetFocusedRowCellValue("Justificada")
            cePagada.Checked = gvDatos.GetFocusedRowCellValue("Pagada")
        Else
            MsgBox("No se pueden editar el registro porque es parte de la configuración autómatica inicial")
        End If

        Habilitar(False)
    End Sub
End Class