
Imports DevExpress.XtraGrid.Views.Base
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Partial Public Class xfProveedoresClasificacion
    Dim objNegFG As New N_FuncionesGenerales
    Public IdProveedor As Integer

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teTipoProveedor.Text = "0"
        glueTipoProveedor.EditValue = -1
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objNegFG.Consultas(String.Format("Select   Q1.IdTipoProveedor,
                                                        Q1.Descripcion, 
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion As [Nombre Cuenta],
                                                        Q1.Activo 
                                                From ciTipoProveedor AS Q1 
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Where Q1.id_empresa = '{0}'", IdEmpresa))
            gluevTipoProveedor.Columns.Clear()
            glueTipoProveedor.Properties.DataSource = ds.Tables(0)
            glueTipoProveedor.Properties.ValueMember = "IdTipoProveedor"
            glueTipoProveedor.Properties.DisplayMember = "Descripcion"
            gluevTipoProveedor.OptionsView.ColumnAutoWidth = False
            gluevTipoProveedor.BestFitColumns()
            glueTipoProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalleProveedores()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   Q1.IdTipoProveedor,
                                                        Q1.Descripcion, 
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion As [Nombre Cuenta],
                                                        Q1.Activo 
                                                From ciTipoProveedor AS Q1 
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Where Q1.id_empresa = '{0}'", IdEmpresa))
        riglueCC.View.Columns.Clear()
        riglueCC.DataSource = ds.Tables(0)
        riglueCC.ValueMember = "IdTipoProveedor"
        riglueCC.DisplayMember = "Descripcion"
        riglueCC.View.OptionsView.ColumnAutoWidth = False
        rigluevCC.BestFitColumns()
        riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objNegFG.Consultas(String.Format("Select   id_empresa, 
                                                        TipoProveedor, 
                                                        IdProveedor, 
                                                        IdTipoProveedor 
                                                From ciProveedoresClasificacion 
                                                Where IdProveedor = {0} And 
                                                id_empresa = {1};", IdProveedor, IdEmpresa))
        gvCtasxProyecto.Columns.Clear()
        gcCtasxProyecto.DataSource = ds.Tables(0)
        gvCtasxProyecto.OptionsView.ColumnAutoWidth = False
        gvCtasxProyecto.Columns("id_empresa").OptionsColumn.AllowEdit = False
        gvCtasxProyecto.Columns("TipoProveedor").OptionsColumn.AllowEdit = False
        gvCtasxProyecto.Columns("IdProveedor").OptionsColumn.AllowEdit = False
        gvCtasxProyecto.Columns("IdTipoProveedor").Width = 250
        gvCtasxProyecto.Columns("IdTipoProveedor").ColumnEdit = riglueCC
        gvCtasxProyecto.BestFitColumns()
    End Sub

    Private Sub xfProveedoresClasificacion_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDetalleProveedores()
            CargarAuxiliares()
            Habilitar(True)
            teTipoProveedor.Text = "0"
            glueTipoProveedor.EditValue = -1

            With Me.glueTipoProveedor.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueCC
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueTipoProveedor
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvCtasxProyecto_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvCtasxProyecto.RowUpdated
        objNegFG.EjecutarComando(String.Format("Execute spciProveedorClasificacion {0},{1},{2},{3},'{4}'", IdEmpresa, gvCtasxProyecto.GetFocusedRowCellValue("TipoProveedor"),
                                               gvCtasxProyecto.GetFocusedRowCellValue("IdProveedor"), gvCtasxProyecto.GetFocusedRowCellValue("IdTipoProveedor"), Usuario))
        CargarDetalleProveedores()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarAuxiliares()
                    CargarDetalleProveedores()
                Case "Borrar Registro"
                    ds = objNegFG.Consultas(String.Format("Select COALESCE(COUNT(*),0) From faCompras Where id_empresa = {0} And IdProveedor = {1};", IdEmpresa, gvCtasxProyecto.GetFocusedRowCellValue("TipoProveedor")))
                    If ds.Tables(0).Rows(0).Item(0) = 0 Then
                        If MsgBox("¿Esta seguro de querer Eliminar este Registro?", vbYesNo, "Por favor elija su respuesta ...") = vbYes Then
                            objNegFG.EjecutarComando(String.Format("Delete From ciProveedoresClasificacion Where id_empresa = {0} " &
                                                                   "And TipoProveedor = {1} And IdProveedor = {2};", IdEmpresa,
                                                            gvCtasxProyecto.GetFocusedRowCellValue("TipoProveedor"), gvCtasxProyecto.GetFocusedRowCellValue("IdProveedor")))
                            MsgBox("Operación Realizada con Exito")
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            CargarDetalleProveedores()
                        End If
                    Else
                        MsgBox("No es posible Borrar esta Clasificación de Proveedor porque tiene transacciones grabadas", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                Case "Guardar"
                    Dim dt As New DataSet

                    dt = objNegFG.Consultas(String.Format("IF EXISTS(
	                                                            SELECT cpc.IdTipoProveedor
	                                                            FROM ciProveedoresClasificacion AS cpc
	                                                            WHERE cpc.id_empresa = {0} AND 
	                                                            cpc.IdProveedor = {1} AND cpc.IdTipoProveedor = {2}
                                                            )
                                                            BEGIN
	                                                            SELECT 1
                                                            END
                                                            ELSE
                                                            BEGIN
	                                                            SELECT 0
                                                            END", IdEmpresa, teIdProveedor.EditValue, glueTipoProveedor.EditValue))

                    If dt.Tables(0).Rows(0).Item(0) = 1 Then
                        MsgBox("La clasificación seleccionada ya existe para este Proveedor, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    objNegFG.EjecutarComando(String.Format("Execute spciProveedorClasificacion {0},{1},{2},{3},'{4}'",
                                                           IdEmpresa,
                                                           teTipoProveedor.EditValue,
                                                           teIdProveedor.EditValue,
                                                           glueTipoProveedor.EditValue, Usuario))
                    MsgBox("Operación realizada con éxito", vbOKOnly, "Felicidades")
                    Habilitar(True)
                    Limpiar()
                    CargarDetalleProveedores()
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    If gvCtasxProyecto.RowCount <= 0 Then
                        MsgBox("No puede salir si no ha Clasificado al Proveedor", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvCtasxProyecto_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvCtasxProyecto.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("id_empresa"), IdEmpresa)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("TipoProveedor"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdProveedor"), IdProveedor)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdTipoProveedor"), 0)
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueTipoProveedor_Popup(sender As Object, e As EventArgs) Handles riglueTipoProveedor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub gcCtasxProyecto_DoubleClick(sender As Object, e As EventArgs) Handles gcCtasxProyecto.DoubleClick
        'Limpiar()
        'Habilitar(False)
        'teTipoProveedor.EditValue = gvCtasxProyecto.GetFocusedRowCellValue("TipoProveedor")
        'glueTipoProveedor.EditValue = gvCtasxProyecto.GetFocusedRowCellValue("IdTipoProveedor")
        'glueTipoProveedor.Select()
    End Sub
End Class
