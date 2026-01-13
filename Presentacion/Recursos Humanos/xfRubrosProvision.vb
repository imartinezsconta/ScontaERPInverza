Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Public Class xfRubrosProvision
    Dim objnFG As New nFuncionesGenerales
    Dim objeRP As New E_RubrosProvision
    Dim objeRPD As New E_RubrosProvisionDetalle
    Dim objnRP As New N_RubrosProvision

    Dim ColumnaModificad As String = String.Empty

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbSalir.Enabled = Opc
        gcConsulta.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.id_empresa,Q1.IdProvision,Q1.Nombre,Q1.[Cuenta Gastos],Q2.Descripcion As [Nombre Cuenta Gastos]," &
                                                       "Q1.[Cuenta por Pagar],Q3.Descripcion As [Nombre Cuenta por Pagar],Q1.uc,Q1.um,Q1.fc,Q1.fm " &
                                                       "From dhRubrosProvision As Q1 " &
                                                       "Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Gastos] = Q2.Cuenta " &
                                                       "Inner Join cCatalogoContable As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[Cuenta por Pagar] = Q3.Cuenta " &
                                                       "Where Q1.id_empresa = {0}", IdEmpresa), "RP")
            If dsm.Tables("RP").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.id_empresa,Q1.IdProvision,Q1.IdIngreso,Q2.Descripcion As [Nombre Ingreso],Q1.Proporcion,Q1.uc,Q1.um,Q1.fc,Q1.fm " &
                                                           "From dhRubrosProvisionDetalle As Q1 " &
                                                           "Inner Join dhIngresos As Q2 On Q1.IdIngreso = Q2.IdIngreso And Q2.id_empresa = Q1.id_empresa Where Q1.id_empresa = {0}",
                                                           IdEmpresa), "RPD")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("RP").Columns("IdProvision"), dsm.Tables("RPD").Columns("IdProvision"), False)
                gcRegistros.DataSource = dsm.Tables("RP")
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

    Private Sub xfRubrosProvision_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            Limpiar()
            ActualizarAP()
            CargarAuxiliares()
            Habilitar(True)
            tEmpresa.Text = IdEmpresa
            teRazonSocial.Text = RazonSocial

            With Me.glueCCGasto.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCPagar.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Naturaleza,Transaccional,Activa From cCatalogoContable " &
                                            "Where Activa = 1 And id_empresa = {0}", IdEmpresa), "CC")

        gluevCCGasto.Columns.Clear()
        glueCCGasto.Properties.DataSource = ds.Tables(0)
        glueCCGasto.Properties.ValueMember = "Cuenta"
        glueCCGasto.Properties.DisplayMember = "Descripcion"
        gluevCCGasto.OptionsView.ColumnAutoWidth = False
        gluevCCGasto.BestFitColumns()
        glueCCGasto.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        gluevCCPagar.Columns.Clear()
        glueCCPagar.Properties.DataSource = ds.Tables(0)
        glueCCPagar.Properties.ValueMember = "Cuenta"
        glueCCPagar.Properties.DisplayMember = "Descripcion"
        gluevCCPagar.OptionsView.ColumnAutoWidth = False
        gluevCCPagar.BestFitColumns()
        glueCCPagar.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select id_empresa,IdIngreso,Descripcion,Activo,[Sujeto INSS],[Sujeto IR],AP,Proporcion From dhIngresos " &
                                            "Where Activo = 1 And id_empresa = {0} ", IdEmpresa), "Ingresos")
        riglueIngresos.View.Columns.Clear()
        riglueIngresos.DataSource = ds.Tables(0)
        riglueIngresos.ValueMember = "IdIngreso"
        riglueIngresos.DisplayMember = "Descripcion"
        riglueIngresos.View.OptionsView.ColumnAutoWidth = False
        riglueIngresos.View.BestFitColumns()
        riglueIngresos.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcAsientos.SelectedTabPageIndex = 1
        tEmpresa.Text = IdEmpresa
        tId.Text = "0"
        CargarDetalle(IdEmpresa, Val(tId.EditValue))
        glueCCGasto.EditValue = -1
    End Sub

    Private Sub Limpiar()
        Try
            tEmpresa.Text = String.Empty
            tId.Text = String.Empty
            tDescripcion.Text = String.Empty
            glueCCGasto.EditValue = "-1"
            glueCCGasto.Text = String.Empty
            glueCCPagar.EditValue = "-1"
            glueCCPagar.Text = String.Empty
            gvDetalleAsiento.Columns.Clear()
            gcDetalleAsiento.DataSource = Nothing
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdEmpresa As Integer, ByVal Id As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdProvision,IdIngreso,Proporcion From dhRubrosProvisionDetalle " &
                                            " Where id_empresa = {0} And IdProvision = {1}", IdEmpresa, Id), "PD")
        gvDetalleAsiento.Columns.Clear()
        gcDetalleAsiento.DataSource = ds.Tables(0)
        gvDetalleAsiento.Columns("IdProvision").OptionsColumn.AllowEdit = False
        gvDetalleAsiento.Columns("IdIngreso").OptionsColumn.AllowEdit = True
        gvDetalleAsiento.Columns("IdIngreso").ColumnEdit = riglueIngresos
        gvDetalleAsiento.Columns("Proporcion").OptionsColumn.AllowEdit = True

        gvDetalleAsiento.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub sbFinalizar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbFinalizar.Click
        Habilitar(True)
        Limpiar()
        xtcAsientos.SelectedTabPageIndex = 0
        ActualizarAP()
    End Sub

    Private Sub gvDetalleAsiento_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleAsiento.CellValueChanged
        If e.Column.FieldName.ToString = "Proporcion" Then
            ColumnaModificad = "Proporcion"
        End If
    End Sub

    Private Sub gvDetalleAsiento_InitNewRow(ByVal sender As Object, ByVal e As InitNewRowEventArgs) Handles gvDetalleAsiento.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Proporcion"), 0)
    End Sub

    Private Sub gvDetalleAsiento_InvalidRowException(ByVal sender As Object, ByVal e As InvalidRowExceptionEventArgs) Handles gvDetalleAsiento.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleAsiento_RowUpdated(ByVal sender As Object, ByVal e As RowObjectEventArgs) Handles gvDetalleAsiento.RowUpdated
        Try
            If Validar() Then
                objeRP.IdEmpresa = IdEmpresa
                objeRP.IdProvision = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                objeRP.CCGasto = glueCCGasto.EditValue
                objeRP.CCPagar = glueCCPagar.EditValue
                objeRP.Nombre = tDescripcion.Text
                objeRP.Uc = Usuario
                objeRP.Um = Usuario
                objeRPD.IdEmpresa = IdEmpresa
                objeRPD.IdProvision = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                objeRPD.IdIngreso = gvDetalleAsiento.GetFocusedRowCellValue("IdIngreso")
                objeRPD.Proporcion = gvDetalleAsiento.GetFocusedRowCellValue("Proporcion")
                objeRPD.Uc = Usuario
                objeRPD.Um = Usuario
                objnRP.spRubrosProvision(objeRP, objeRPD)
                tId.EditValue = objeRP.IdProvision
                CargarDetalle(IdEmpresa, Val(tId.EditValue))
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleAsiento_ValidateRow(ByVal sender As Object, ByVal e As ValidateRowEventArgs) Handles gvDetalleAsiento.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim cProporcion As GridColumn = Vista.Columns("Proporcion")

        Dim vProporcion As Double = CType(Vista.GetRowCellValue(e.RowHandle, cProporcion), Double)

        If Val(Vista.GetRowCellValue(e.RowHandle, cProporcion)) < 0 Then
            e.Valid = False
            Vista.SetColumnError(cProporcion, "El valor no puede ser menor que cero en el Campo Proporción")
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("El Nombre del Rubro de Provisión es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueCCGasto.EditValue = "-1" Then
            MsgBox("Debe seleccionar la Cuenta Contable asociada al Gasto para continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCGasto.Focus()
        ElseIf glueCCPagar.EditValue = "-1" Then
            MsgBox("Debe seleccionar la Cuenta Contable asociada a la Cuenta por Pagar para continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCGasto.Focus()
        ElseIf glueCCGasto.GetSelectedDataRow("Transaccional") = False Then
            MsgBox("Debe seleccionar una Cuenta Contable Transaccional para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCGasto.Focus()
        ElseIf glueCCPagar.GetSelectedDataRow("Transaccional") = False Then
            MsgBox("Debe seleccionar una Cuenta Contable Transaccional para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCPagar.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles gcRegistros.DoubleClick
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcAsientos.SelectedTabPageIndex = 1
        tEmpresa.Text = IdEmpresa
        teRazonSocial.Text = RazonSocial
        tId.Text = gvRegistros.GetFocusedRowCellValue("IdProvision")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Nombre")
        glueCCGasto.EditValue = gvRegistros.GetFocusedRowCellValue("Cuenta Gastos")
        glueCCPagar.EditValue = gvRegistros.GetFocusedRowCellValue("Cuenta por Pagar")
        CargarDetalle(IdEmpresa, Val(tId.EditValue))
    End Sub

    Private Sub sbRefrescarTD_Click(sender As Object, e As EventArgs) Handles sbRefrescarTD.Click
        CargarAuxiliares()
    End Sub

    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
        Try
            If MsgBox(String.Format("¿Esta seguro(a) de querer eliminar el detalle de la Provisión?"), vbYesNo, "Advertencia") = vbYes Then
                objnFG.EjecutarComando(String.Format("Delete From dhRubrosProvisionDetalle Where id_empresa = {0} And IdProvision = {1} " &
                                                     "And IdIngreso = {2};", IdEmpresa, gvDetalleAsiento.GetFocusedRowCellValue("IdProvision"),
                                                     gvDetalleAsiento.GetFocusedRowCellValue("IdIngreso")))
                CargarDetalle(IdEmpresa, Val(tId.EditValue))
                MsgBox("Eliminación Realizada con Exito", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbEliminar_Click(sender As Object, e As EventArgs) Handles sbEliminar.Click
        If gvRegistros.GetFocusedRowCellValue("IdProvision") <> 0 Then
            Try
                If MsgBox("¿Esta seguro que desea Eliminar esta Provisión?", vbYesNo, "Por favor elija una Opción") = vbYes Then
                    objnFG.EjecutarComando(String.Format("Delete From dhRubrosProvision Where id_empresa = {0} And IdProvision = {1}; " &
                                                         "Delete From dhRubrosProvisionDetalle Where id_empresa = {0} And " &
                                                         "IdProvision = {1};", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdProvision")))
                    Habilitar(True)
                    Limpiar()
                    xtcAsientos.SelectedTabPageIndex = 0
                    ActualizarAP()
                Else
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        CargarAuxiliares()
    End Sub

    Private Sub glueCCGasto_Popup(sender As Object, e As EventArgs) Handles glueCCGasto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCPagar_Popup(sender As Object, e As EventArgs) Handles glueCCPagar.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCuenta_Popup(sender As Object, e As EventArgs) Handles riglueCuenta.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueIngresos_Popup(sender As Object, e As EventArgs) Handles riglueIngresos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class