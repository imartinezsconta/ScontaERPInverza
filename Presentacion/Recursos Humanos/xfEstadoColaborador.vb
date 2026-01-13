Imports Entidades
Imports Negocio

Public Class xfEstadoColaborador
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegEstadoC As New N_EstadoColaborador
    Dim objEntEstadoC As New E_EstadoColaborador

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format(" Update dhEstadoColaborador 
                                                Set 
                                                    [Inactiva Colaborador] = 0 
                                                Where [Inactiva Colaborador] Is NULL;
                                                Select  id_empresa,
                                                        IdEstadoEmpleado,
                                                        Descripcion,
                                                        Activo,
                                                        Pago,
                                                        [Inactiva Colaborador],
                                                        uc,
                                                        um,
                                                        fc,
                                                        fm 
                                                From dhEstadoColaborador 
                                                Where id_empresa = {0}", IdEmpresa), "EstadosColaborador")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdEstadoEmpleado").Width = 60
        gvDatos.Columns.Item("Descripcion").Width = 160
        gvDatos.Columns.Item("Activo").Width = 60
        gvDatos.Columns.Item("Pago").Width = 60
        gvDatos.Columns.Item("Inactiva Colaborador").Width = 60
        gvDatos.Columns.Item("uc").Width = 50
        gvDatos.Columns.Item("um").Width = 50
        gvDatos.Columns.Item("fc").Width = 50
        gvDatos.Columns.Item("fm").Width = 50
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
        teIdEstado.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceActivo.Checked = False
        cePago.Checked = False
        ceInactivaColaborador.Checked = False
    End Sub

    Private Sub ControlesObjeto()
        objEntEstadoC.IdEmpresa = IdEmpresa
        objEntEstadoC.IdEstadoEmpleado = IIf(Val(teIdEstado.EditValue) = 0, 0, Val(teIdEstado.EditValue))
        objEntEstadoC.Descripcion = teDescripcion.Text
        objEntEstadoC.Activo = ceActivo.Checked
        objEntEstadoC.Pago = cePago.Checked
        objEntEstadoC.InactivaColaborador = ceInactivaColaborador.Checked
        objEntEstadoC.Uc = Usuario
        objEntEstadoC.Um = Usuario
    End Sub

    Private Sub xfEstadoColaborador_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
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
            objNegEstadoC.abEstadoColaborador(objEntEstadoC)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        'If gvDatos.GetFocusedRowCellValue("IdEstadoEmpleado") > 7 Then
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdEstado.Text = gvDatos.GetFocusedRowCellValue("IdEstadoEmpleado")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        cePago.Checked = gvDatos.GetFocusedRowCellValue("Pago")
        ceInactivaColaborador.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Inactiva Colaborador")), False, gvDatos.GetFocusedRowCellValue("Inactiva Colaborador"))
        teDescripcion.Focus()
        'Else
        'MsgBox("No se puede modificar este registro", vbInformation + vbOKOnly, "Advertencia")
        'End If
    End Sub
End Class