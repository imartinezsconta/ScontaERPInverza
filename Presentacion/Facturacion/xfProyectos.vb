
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors

Public Class xfProyectos
    Dim objNegFG As New N_FuncionesGenerales
    Dim objProyectos As New nfaProyectos
    Dim objEntProyectos As New e_Proyectos

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select * From ciBodegas where idEmpresa = {0}", IdEmpresa))
        gluevBodegas.Columns.Clear()
        gluevBodegas.OptionsView.ColumnAutoWidth = False
        glueBodegas.Properties.DataSource = ds.Tables(0)
        glueBodegas.Properties.ValueMember = "IdBodega"
        glueBodegas.Properties.DisplayMember = "Descripcion"
        glueBodegas.Properties.PopupFormSize = New Size(400, 200)
        glueBodegas.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select Count(IdProyecto) As Registros From Proyectos where idEmpresa = {0}", IdEmpresa))
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select IdProyecto, Descripcion, Supervisor, Ubicacion, Activo from Proyectos where idEmpresa = {0}", IdEmpresa))
        'ds = objNegFG.Consultas(String.Format("Select IdProyecto, Descripcion, Supervisor, Ubicacion, Activo, IdBodega from Proyectos where idEmpresa = {0}", IdEmpresa))
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = True
        gvDatos.BestFitColumns()
        gcConsulta.Text = String.Format("Botones de Accion (Registros Grabados : {0})", ContarRegistros())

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
        tId.Text = "Esperando...."
        teDescripcion.Text = String.Empty
        ceActivo.Checked = False
        tSupervisor.Text = String.Empty
        tUbicacion.Text = String.Empty
        glueBodegas.EditValue = -1
    End Sub

    Private Sub ControlesObjeto()
        objEntProyectos.IdProyecto = IIf(Val(tId.Text) = 0, 0, Val(tId.Text))
        objEntProyectos.Descripcion = teDescripcion.Text
        objEntProyectos.Supervisor = tSupervisor.Text
        objEntProyectos.Ubicacion = tUbicacion.Text
        objEntProyectos.Uc = Usuario
        objEntProyectos.Um = Usuario
    End Sub

    Private Sub xfProyectos_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        Limpiar()
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        teDescripcion.Focus()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)

    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf tSupervisor.Text = vbNullString Then
            Validar = False
            MsgBox("Debe elegir un Supervisor para el Proyecto", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            tSupervisor.Focus()
        ElseIf tUbicacion.Text = vbNullString Then
            Validar = False
            MsgBox("Debe especificar una Referencia", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
            tUbicacion.Focus()
        ElseIf glueBodegas.EditValue = -1 Then
            Validar = False
            MsgBox("Debe elegir una bodega asociada al proyecto para poder continuar", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
            glueBodegas.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            ControlesObjeto()
            'objProyectos.abProyectos(objEntProyectos)
            CargarDatos()
            Limpiar()
            Habilitar(True)
            gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
        End If
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub gvDatos_DoubleClick(sender As Object, e As EventArgs) Handles gvDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tId.Text = gvDatos.GetFocusedRowCellValue("IdProyecto")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        tSupervisor.Text = gvDatos.GetFocusedRowCellValue("Supervisor")
        ceActivo.EditValue = gvDatos.GetFocusedRowCellValue("Activo")
        tUbicacion.Text = gvDatos.GetFocusedRowCellValue("Ubicacion")
        glueBodegas.EditValue = gvDatos.GetFocusedRowCellValue("IdBodeg")
        CargarDetalleCtasxProyecto(tId.EditValue)
    End Sub

    Private Sub CargarDetalleCtasxProyecto(IdProy As Integer)
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where IdEmpresa = '{0}' Order By Cuenta", IdEmpresa))
        'riglueCuenta.DataSource = Nothing
        riglueCC.View.Columns.Clear()
        riglueCC.DataSource = ds.Tables(0)
        riglueCC.ValueMember = "Cuenta"
        riglueCC.DisplayMember = "Cuenta"
        riglueCC.View.OptionsView.ColumnAutoWidth = False
        riglueCC.PopupFormSize = New Size(800, 300)
        riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objNegFG.Consultas(String.Format("Select IdProyecto, IdEquipoProducto, [CC Debe] From ciProyectosCuentas Where IdProyecto = {0}", IdProy))
        gvCtasxProyecto.Columns.Clear()
        gcCtasxProyecto.DataSource = ds.Tables(0)
        gvCtasxProyecto.OptionsView.ColumnAutoWidth = False
        gvCtasxProyecto.Columns("CC Debe").ColumnEdit = riglueCC
        gvCtasxProyecto.BestFitColumns()
    End Sub

    Private Sub gvCtasxProyecto_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvCtasxProyecto.RowUpdated
        objNegFG.EjecutarComando(String.Format("Update ciProyectosCuentas Set [CC Debe] = '{0}' Where IdProyecto = {1} And IdEquipoProducto = '{2}'", gvCtasxProyecto.GetFocusedRowCellValue("CC Debe"), gvCtasxProyecto.GetFocusedRowCellValue("IdProyecto"), gvCtasxProyecto.GetFocusedRowCellValue("IdEquipoProducto")))
        CargarDetalleCtasxProyecto(gvDatos.GetFocusedRowCellValue("IdProyecto"))
    End Sub

    Private Sub glueBodegas_Popup(sender As Object, e As EventArgs) Handles glueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class