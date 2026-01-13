Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars.Docking2010

Public Class xfRoles
    Dim objnFG As New nFuncionesGenerales
    Dim objeRol As New cRoles
    Dim objeOxR As New cOpcionesxRol
    Dim objnOxR As New nOpcionesxRol
    Dim Crear As Boolean = False
    Dim Rol As Integer

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, "Select    id_rol,
                                                    descripcion,
                                                    activo,
                                                    Coalesce(permisos_admin,0) As permisos_admin,
                                                    Coalesce(ver_costo,0) As ver_costo,
                                                    Coalesce(modificar_precio_venta,0) As modificar_precio_venta,
                                                    Coalesce(modifica_descuento,0) As modifica_descuento,
                                                    uc,
                                                    um,
                                                    fc,
                                                    fm
                                        From mseRoles;", "Roles")
            If dsm.Tables("Roles").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, "Select    Q1.id_rol,
                                                        Q1.id_opcion,
                                                        Q2.descripcion As Opcion,
                                                        Q1.id_modulo,
                                                        Q3.descripcion As Modulo 
                                              From mseOpcionesxRol As Q1
                                              Inner Join mseOpciones As Q2 On Q1.id_opcion = Q2.id_opcion 
                                              Inner Join mseModulos As Q3 On Q1.id_modulo = Q3.id_modulo", "OpcionesxRol")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Roles").Columns("id_rol"), dsm.Tables("OpcionesxRol").Columns("id_rol"), False)
                gcRegistros.DataSource = dsm.Tables("Roles")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub CargarOpciones(Modulo As Integer)
        Dim ds As New DataSet

        gcOpciones.DataSource = Nothing
        gvOpciones.Columns.Clear()
        If glueModulos.EditValue = -1 Then
            If Val(tID.EditValue.ToString) = 0 Then
                objnFG.ConsultaEspecial(ds, "Select Q1.id_opcion,
                                                    Q1.id_modulo,
                                                    Q2.Descripcion As Modulo,
                                                    Q1.Nombre,
                                                    Q1.Descripcion,
                                                    Q1.Activo,
                                                    Null As Accion 
                                            From mseOpciones As Q1 
                                            Inner Join mseModulos As Q2 On 
                                                Q1.id_modulo = Q2.id_modulo 
                                            Where Q1.Activo = 1 Order By Q1.id_modulo,Q1.id_opcion", "Opciones")
            Else
                objnFG.ConsultaEspecial(ds, String.Format("Select   Q1.id_opcion,
                                                                    Q1.id_modulo,
                                                                    Q2.Descripcion As Modulo,
                                                                    Q1.Nombre,
                                                                    Q1.Descripcion,
                                                                    Q1.Activo,
                                                                    Null As Accion 
                                                        From mseOpciones As Q1 
                                                        Inner Join mseModulos As Q2 On 
                                                            Q1.id_modulo = Q2.id_modulo 
                                                        Where Q1.Activo = 1 And 
                                                        Q1.id_opcion Not In (
                                                                                Select id_opcion 
                                                                                From mseOpcionesxRol 
                                                                                Where id_modulo = {0}
                                                                            ) 
                                                        Order By Q1.id_modulo,Q1.id_opcion", Val(glueModulos.EditValue)), "Opciones")
            End If
        Else
            If Val(tID.EditValue.ToString) = 0 Then
                objnFG.ConsultaEspecial(ds, String.Format("Select   Q1.id_opcion,
                                                                    Q1.id_modulo,
                                                                    Q2.Descripcion As Modulo,
                                                                    Q1.Nombre,
                                                                    Q1.Descripcion,
                                                                    Q1.Activo,
                                                                    Null As Accion 
                                                        From mseOpciones As Q1 
                                                        Inner Join mseModulos As Q2 On 
                                                            Q1.id_modulo = Q2.id_modulo 
                                                        Where Q1.Activo = 1 And Q1.id_modulo = {0} 
                                                        Order By Q1.id_modulo,Q1.id_opcion", glueModulos.EditValue), "Opciones")
            Else
                objnFG.ConsultaEspecial(ds, String.Format("Select   Q1.id_opcion,
                                                                    Q1.id_modulo,
                                                                    Q2.Descripcion As Modulo,
                                                                    Q1.Nombre,
                                                                    Q1.Descripcion,
                                                                    Q1.Activo,
                                                                    Null As Accion 
                                                        From mseOpciones As Q1 
                                                        Inner Join mseModulos As Q2 On 
                                                            Q1.id_modulo = Q2.id_modulo 
                                                        Where Q1.Activo = 1 And 
                                                        Q1.id_modulo = {0} And 
                                                        Q1.id_opcion Not In (
                                                                                Select id_opcion 
                                                                                From mseOpcionesxRol 
                                                                                Where id_modulo = {0} 
                                                                                And id_rol = {1}
                                                                            ) 
                                                        Order By Q1.id_modulo,Q1.id_opcion", Val(glueModulos.EditValue), Val(tID.EditValue)), "Opciones")
            End If
        End If

        If ds.Tables("Opciones").Rows.Count > 0 Then
            gcOpciones.DataSource = ds.Tables("Opciones")
            gvOpciones.Columns("Accion").ColumnEdit = ribtnAgregar
            gvOpciones.OptionsView.ColumnAutoWidth = False
            gvOpciones.BestFitColumns()
        End If
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas("Select id_modulo,Descripcion,Activo From mseModulos Where Activo = 1", "Modulos")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevModulo.Columns.Clear()
            gluevModulo.OptionsView.ColumnAutoWidth = False
            glueModulos.Properties.DataSource = ds.Tables(0)
            glueModulos.Properties.ValueMember = "id_modulo"
            glueModulos.Properties.DisplayMember = "Descripcion"
            glueModulos.Properties.PopupFormSize = New Size(600, 300)
            gluevModulo.OptionsView.ColumnAutoWidth = True
        Else
            MsgBox("No hay registro de módulos activos", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub xfTraslados_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarAuxiliares()
            ActualizarAP()
            tID.EditValue = "0"
            glueModulos.EditValue = 1
            Habilitar(True)

            With Me.glueModulos.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                '.AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            tDescripcion.Text = String.Empty
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            gvOpciones.Columns.Clear()
            gcOpciones.DataSource = Nothing
            ceActivo.Checked = False
            cePermisosAdmin.Checked = False
            ceVercostos.Checked = False
            ceModificaDescuento.Checked = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdRol As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.id_rol,
                                                    Q1.id_opcion,
                                                    Q2.Descripcion As Opcion,
                                                    Q1.id_modulo,
                                                    Q3.Descripcion As Modulo,
                                                    Q1.Activo,
                                                    Null As Accion 
                                            From mseOpcionesxRol As Q1 
                                            Inner Join mseOpciones As Q2 On 
                                                Q1.id_opcion = Q2.id_opcion 
                                            Inner Join mseModulos As Q3 On 
                                                Q1.id_modulo = Q3.id_modulo 
                                            Where id_rol = '{0}'", IdRol), "OpcionesxRol")
        gvDetalleEntrada.Columns.Clear()
        gcDetalleEntrada.DataSource = ds.Tables(0)
        gvDetalleEntrada.Columns("id_rol").Width = 70
        gvDetalleEntrada.Columns("id_rol").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("id_opcion").Width = 70
        gvDetalleEntrada.Columns("id_opcion").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Opcion").Width = 140
        gvDetalleEntrada.Columns("Opcion").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("id_modulo").Width = 70
        gvDetalleEntrada.Columns("id_modulo").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Modulo").Width = 140
        gvDetalleEntrada.Columns("Modulo").OptionsColumn.AllowEdit = False
        gvDetalleEntrada.Columns("Activo").ColumnEdit = riceActivo
        gvDetalleEntrada.Columns("Activo").Width = 70
        gvDetalleEntrada.Columns("Accion").ColumnEdit = ribtnEliminar

        gvDetalleEntrada.GroupSummary.Add()
        gvDetalleEntrada.Columns.Item("id_rol").Summary.Add(DevExpress.Data.SummaryItemType.Count, "Total Opciones x id_rol", "{0:n1}")

        gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Case When Count(id_rol) Is Null Then 0 Else Count(id_rol) End From mseOpcionesxRol Where id_rol = {0}", Val(tID.EditValue.ToString)), "Validar")

        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            If MsgBox("El Rol no tiene asociada ninguna Opción de Menú, desea hacerlo más tarde o continuar editando la transacción?, Si=Aplicar mas tarde y Salir, No=Continuar la Transaccion", vbYesNo, "Por favor Elija una Opción") = vbNo Then
                Exit Sub
            Else
                Habilitar(True)
                xtcPestañas.SelectedTabPageIndex = 0
                ActualizarRol()
                ActualizarAP()
                Limpiar()
                Crear = False
            End If
        Else
            Habilitar(True)
            xtcPestañas.SelectedTabPageIndex = 0
            ActualizarRol()
            ActualizarAP()
            Limpiar()
            Crear = False
        End If
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If Validar() Then
                objeRol.IdRol = IIf(tID.Text = vbNullString, "0", tID.Text)
                objeRol.Descripcion = tDescripcion.Text
                objeRol.Activo = ceActivo.Checked
                objeRol.PermisosAdmin = cePermisosAdmin.Checked
                objeRol.Vercosto = ceVercostos.Checked
                objeRol.ModificarPV = ceMPV.Checked
                objeRol.ModificaDesc = ceModificaDescuento.Checked
                objeRol.Uc = Usuario
                objeRol.Um = Usuario
                objeOxR.IdOpcion = gvDetalleEntrada.GetFocusedRowCellValue("id_opcion")
                objeOxR.IdModulo = gvDetalleEntrada.GetFocusedRowCellValue("id_modulo")
                objeOxR.Activo = gvDetalleEntrada.GetFocusedRowCellValue("Activo")

                objeOxR.Um = Usuario
                objnOxR.spRolyOpcionesxRol(objeRol, objeOxR)
                tID.Text = objeRol.IdRol
                CargarDetalle(Val(tID.EditValue.ToString))
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(Val(tID.EditValue.ToString))
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción del Rol es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Anulado") = True Then
            MsgBox("Este Rol no puede ser modificado porque esta Anulado", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        'If InStr(UCase(gvRegistros.GetFocusedRowCellValue("descripcion")), UCase("Admin")) = 0 And Usuario <> "imartinez" And Usuario <> "kaguilar" And Usuario <> "mmartinez" Then
        'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
        If PermisoAdministrador = False And Usuario <> "imartinez" And Usuario <> "kaguilar" And Usuario <> "mmartinez" Then
            MsgBox("No tiene permisos para modificar este rol", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        tID.Text = gvRegistros.GetFocusedRowCellValue("id_rol")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("descripcion")
        ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("activo")
        cePermisosAdmin.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("permisos_admin")), False, gvRegistros.GetFocusedRowCellValue("permisos_admin"))
        ceVercostos.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("ver_costo")), False, gvRegistros.GetFocusedRowCellValue("ver_costo"))
        ceMPV.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("modificar_precio_venta")), False, gvRegistros.GetFocusedRowCellValue("modificar_precio_venta"))
        ceModificaDescuento.Checked = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("modifica_descuento")), False, gvRegistros.GetFocusedRowCellValue("modifica_descuento"))
        CargarDetalle(Val(tID.EditValue.ToString))
        'Rol = gvRegistros.GetFocusedRowCellValue("id_rol")
        If glueModulos.EditValue = -1 Then
            CargarOpciones(0)
        Else
            CargarOpciones(glueModulos.EditValue)
        End If
    End Sub

    Private Sub sbRefrescarProductos_Click(sender As Object, e As EventArgs) Handles sbRefrescarProductos.Click
        CargarAuxiliares()
    End Sub

    Private Sub ribtnAgregar_Click(sender As Object, e As EventArgs) Handles ribtnAgregar.Click
        Try
            If Validar() Then
                objeRol.IdRol = IIf(tID.Text = vbNullString, 0, Val(tID.Text))
                objeRol.Descripcion = tDescripcion.Text
                objeRol.Activo = ceActivo.Checked
                objeRol.PermisosAdmin = cePermisosAdmin.Checked
                objeRol.Vercosto = ceVercostos.Checked
                objeRol.ModificarPV = ceMPV.Checked
                objeRol.ModificaDesc = ceModificaDescuento.Checked
                objeRol.Uc = Usuario
                objeRol.Um = Usuario
                objeOxR.IdOpcion = gvOpciones.GetFocusedRowCellValue("id_opcion")
                objeOxR.IdModulo = gvOpciones.GetFocusedRowCellValue("id_modulo")
                objeOxR.Activo = gvOpciones.GetFocusedRowCellValue("Activo")

                objeOxR.Um = Usuario
                objnOxR.spRolyOpcionesxRol(objeRol, objeOxR)
                tID.Text = objeRol.IdRol
                CargarDetalle(Val(tID.EditValue.ToString))
                CargarAuxiliares()
                If glueModulos.EditValue = -1 Then
                    CargarOpciones(0)
                Else
                    CargarOpciones(glueModulos.EditValue)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(Val(tID.EditValue.ToString))
        End Try
    End Sub

    Private Sub ribtnEliminar_Click(sender As Object, e As EventArgs) Handles ribtnEliminar.Click
        Try
            objnOxR.spBorrarOpcionxRol(Val(tID.EditValue.ToString), gvDetalleEntrada.GetFocusedRowCellValue("id_opcion"), gvDetalleEntrada.GetFocusedRowCellValue("id_modulo"))
            CargarDetalle(Val(tID.EditValue.ToString))
            CargarAuxiliares()
            If glueModulos.EditValue = -1 Then
                CargarOpciones(0)
            Else
                CargarOpciones(glueModulos.EditValue)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(Val(tID.EditValue.ToString))
        End Try
    End Sub

    Private Sub glueModulos_EditValueChanged(sender As Object, e As EventArgs) Handles glueModulos.EditValueChanged
        If glueModulos.EditValue = -1 Then
            CargarOpciones(0)
        Else
            CargarOpciones(glueModulos.EditValue)
        End If
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub ActualizarRol()
        objnFG.EjecutarComando(String.Format("  Update mseRoles 
                                                Set 
                                                    descripcion = '{0}',
                                                    activo = {1}, 
                                                    permisos_admin = '{4}',
                                                    ver_costo = '{5}',
                                                    modificar_precio_venta = '{6}',
                                                    modifica_descuento = '{7}',
                                                    um = '{2}', 
                                                    fc = GETDATE()
                                                Where id_rol = {3}",
                                                tDescripcion.Text,
                                                IIf(ceActivo.Checked, 1, 0),
                                                Usuario,
                                                Val(tID.EditValue),
                                                IIf(cePermisosAdmin.Checked, 1, 0),
                                                IIf(ceVercostos.Checked, 1, 0),
                                                IIf(ceMPV.Checked, 1, 0),
                                                IIf(ceModificaDescuento.Checked, 1, 0)))
    End Sub

    Private Sub glueModulos_Popup(sender As Object, e As EventArgs) Handles glueModulos.Popup
        Dim ctrl As SearchLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Dim ds As New DataSet

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 1
                    tDescripcion.Focus()
                    CargarAuxiliares()
                    glueModulos.EditValue = 1
                    tID.EditValue = "0"
                    CargarDetalle(Val(tID.EditValue.ToString))
                    If glueModulos.EditValue = -1 Then
                        CargarOpciones(0)
                    Else
                        CargarOpciones(glueModulos.EditValue)
                    End If
                    Crear = True
                Case "Salir"
                    Close()
                Case "Borrar"
                    If MsgBox("¿Esta seguro de Borrar este Rol?", vbYesNo + vbQuestion, "Elija Si o No") = vbYes Then
                        ds = objnFG.Consultas(String.Format(
                            "
                                IF EXISTS(
                                    Select id_rol
                                    From mseUsuariosxEmpresa
                                    Where id_rol = {0}
                                )   
                                Begin
                                    Select 1
                                End
                                Else
                                Begin
                                    Select 0
                                End
                            ", gvRegistros.GetFocusedRowCellValue("id_rol")), "Validacion")
                        If ds.Tables(0).Rows(0).Item(0) = 1 Then
                            MsgBox("No se puede Borrar este Rol porque esta asociado a un usuario, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        objnFG.EjecutarComando(String.Format(
                            "   Declare @Error      NVARCHAR(4000)
                                Begin Tran
                                Begin Try
                                    Delete From mseOpcionesxRol Where id_rol = {0};
                                    Delete From mseRoles Where id_rol = {0};
                                    Commit Tran
                                End Try
                                Begin Catch
                                    Set @Error = ERROR_MESSAGE()
                                    Raiserror(@Error,16,1)
                                    RollBack Tran
                                End Catch
                            ", gvRegistros.GetFocusedRowCellValue("id_rol")))
                        MsgBox("Rol borrado con éxito", vbOKOnly, "Felicidades")
                        ActualizarAP()
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class