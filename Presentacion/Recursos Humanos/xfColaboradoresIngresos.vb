Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports System.ComponentModel
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Public Class xfColaboradoresIngresos
    Dim objnFG As New nFuncionesGenerales
    Dim objeCI As New E_ColaboradorIngresos
    Dim objeCID As New E_ColaboradorIngresosDetalle
    Dim objnCI As New N_ColaboradorIngresos

    Dim ritDocumento As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim ritDebeC As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim ritHaberC As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim ritDebeU As New XtraEditors.Repository.RepositoryItemTextEdit
    Dim ritHaberU As New XtraEditors.Repository.RepositoryItemTextEdit

    Dim Fi As String
    Dim Ff As String

    Dim ColumnaModificad As String = String.Empty

    Private Sub CargarAP()
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbSalir.Enabled = Opc
        gcConsulta.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Fi = Year(My.Settings.FIRH).ToString.PadLeft(4, "0") & "/" & Month(My.Settings.FIRH).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(My.Settings.FIRH).ToString.PadLeft(2, "0")
        Ff = Year(My.Settings.FFRH).ToString.PadLeft(4, "0") & "/" & Month(My.Settings.FFRH).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(My.Settings.FFRH).ToString.PadLeft(2, "0")

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("/*SET DATEFORMAT DMY;*/ Select Q1.id_empresa,Q1.IdIngreso,Q2.Descripcion As [Nombre Ingreso],Q1.Id,Q1.Fecha,Q1.Descripcion," &
                                                       "Q1.Aplicado,Q1.Anulado,Q1.[Fecha Anulacion] From dhColaboradorIngresos As Q1 " &
                                                       "Inner Join dhIngresos As Q2 On Q1.IdIngreso = Q2.IdIngreso And Q2.id_empresa = Q1.id_empresa " &
                                                       "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2}",
                                                       Fi, Ff, IdEmpresa), "CI")
            If dsm.Tables("CI").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select id_empresa,IdIngreso,IdEmpleado,Id,Linea,[Nombre Completo],[Valor Viatico],uc,um,fc,fm From dhColaboradorIngresosDetalle Where id_empresa = {0}",
                                                           IdEmpresa), "CID")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("CI").Columns("Id"), dsm.Tables("CID").Columns("Id"), False)
                gcRegistros.DataSource = dsm.Tables("CI")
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

    Private Sub xfColaboradoresIngresos_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            Limpiar()
            CargarAP()
            ActualizarAP()
            CargarAuxiliares()
            Habilitar(True)
            gcEliminarDAC.Enabled = True
            tEmpresa.Text = IdEmpresa
            teRazonSocial.Text = RazonSocial

            With Me.glueIngreso.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.riglueCuenta
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbActualizar_Click_1(ByVal sender As Object, ByVal e As EventArgs) Handles sbActualizar.Click
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
        ActualizarAP()
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select id_empresa,IdIngreso,Descripcion,Activo,[Sujeto INSS],[Sujeto IR],AP,Proporcion From dhIngresos " &
                                            " Where Activo = 1 And id_empresa = {0} And IdIngreso In (Select IdIngreso From dhPuestos Where id_empresa = {0})", IdEmpresa), "Documentos")
        gluevIngreso.Columns.Clear()
        glueIngreso.Properties.DataSource = ds.Tables(0)
        glueIngreso.Properties.ValueMember = "IdIngreso"
        glueIngreso.Properties.DisplayMember = "Descripcion"
        gluevIngreso.OptionsView.ColumnAutoWidth = False
        gluevIngreso.BestFitColumns()
        glueIngreso.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select Q1.IdEmpleado,[Nombre Completo],Q1.IdDepartamento,Q2.Nombre As Departamento,Q1.IdNomina, " &
                                            "Q3.Descripcion as [Nombre Nomina], Q1.[Salario Mensual], Q1.[Salario Mensual US], Q1.IdPuesto " &
                                            "From dhColaborador As Q1 Inner Join dhDepartamentos As Q2 On Q1.id_empresa = Q2.id_empresa And " &
                                            "Q1.IdDepartamento = Q2.IdDepartamento Inner Join dhNominas As Q3 On Q1.id_empresa = Q3.id_empresa " &
                                            "And Q1.IdNomina = Q3.IdNomina Inner Join dhPuestos As Q4 On Q1.id_empresa = Q4.id_empresa " &
                                            "And Q1.IdPuesto = Q4.IdPuesto Where Q1.id_empresa = {0} ", IdEmpresa), "Empleado")
        riglueCuenta.View.Columns.Clear()
        riglueCuenta.DataSource = ds.Tables(0)
        riglueCuenta.ValueMember = "IdEmpleado"
        riglueCuenta.DisplayMember = "IdEmpleado"
        riglueCuenta.View.OptionsView.ColumnAutoWidth = False
        riglueCuenta.View.BestFitColumns()
        riglueCuenta.BestFitMode = BestFitMode.BestFitResizePopup

    End Sub

    'Private Function BuscarTC() As Double
    '    Dim ds As New DataSet
    '    Dim Fecha As String
    '    Try
    '        deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
    '        Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
    '        ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    '    If ds.Tables(0).Rows.Count > 0 Then
    '        Return ds.Tables(0).Rows(0).Item(0)
    '    Else
    '        Return 0
    '    End If
    'End Function

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcAsientos.SelectedTabPageIndex = 1
        deFecha.Focus()
        tEmpresa.Text = IdEmpresa
        tId.Text = "0"
        CargarDetalle(IdEmpresa, Val(tId.EditValue))
        glueIngreso.EditValue = -1
        deFecha.Enabled = True
        seCuentaDetalle.Value = 0
    End Sub

    Private Sub Limpiar()
        Try
            tEmpresa.Text = String.Empty
            tId.Text = String.Empty
            tDescripcion.Text = String.Empty
            glueIngreso.EditValue = -1
            glueIngreso.Text = String.Empty
            gvDetalleAsiento.Columns.Clear()
            gcDetalleAsiento.DataSource = Nothing
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdEmpresa As Integer, ByVal Id As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.IdIngreso,
                                                    Q1.IdEmpleado,
                                                    Q1.Id,
                                                    Q1.Linea,
                                                    Q1.[Nombre Completo],
                                                    Q1.[Valor Viatico] 
                                            From dhColaboradorIngresosDetalle As Q1
                                            INNER JOIN dhColaborador As Q2 ON
                                                Q2.id_empresa = Q1.id_empresa AND
                                                Q2.IdEmpleado = Q1.IdEmpleado
                                            Where Q1.id_empresa = {0} And Q1.Id = '{1}' And 
                                            Q2.[Estado Empleado] IN (1,2,3);", IdEmpresa, Id), "AsientoDetalle")
        gvDetalleAsiento.Columns.Clear()
        gcDetalleAsiento.DataSource = ds.Tables(0)
        gvDetalleAsiento.Columns("Id").OptionsColumn.AllowEdit = False
        gvDetalleAsiento.Columns("IdIngreso").OptionsColumn.AllowEdit = False
        gvDetalleAsiento.Columns("IdEmpleado").ColumnEdit = riglueCuenta
        gvDetalleAsiento.Columns("IdEmpleado").OptionsColumn.AllowEdit = False
        gvDetalleAsiento.Columns("Id").OptionsColumn.AllowEdit = False
        gvDetalleAsiento.Columns("Id").Width = 80
        gvDetalleAsiento.Columns("Linea").OptionsColumn.AllowEdit = False
        gvDetalleAsiento.Columns("Linea").Width = 80
        gvDetalleAsiento.Columns("Nombre Completo").OptionsColumn.AllowEdit = False
        gvDetalleAsiento.Columns("Nombre Completo").Width = 150
        gvDetalleAsiento.Columns("Valor Viatico").Width = 100

        ritDebeC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        ritDebeC.Mask.EditMask = "n2"

        gvDetalleAsiento.Columns("Valor Viatico").ColumnEdit = ritDebeC

        gvDetalleAsiento.GroupSummary.Add()
        gvDetalleAsiento.Columns.Item("Valor Viatico").Summary.Add(Data.SummaryItemType.Sum, "Valor Viatico", "Total: {0:n2}")

        gvDetalleAsiento.OptionsView.ColumnAutoWidth = False
        CargarContadordeDetalledeAsiento(IdEmpresa, Id)
    End Sub

    Private Sub sbFinalizar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbFinalizar.Click
        Habilitar(True)
        Limpiar()
        xtcAsientos.SelectedTabPageIndex = 0
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub gvDetalleAsiento_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleAsiento.CellValueChanged
        If e.Column.FieldName.ToString = "Valor Viatico" Then
            ColumnaModificad = "Valor Viatico"
        End If
    End Sub

    Private Sub gvDetalleAsiento_InitNewRow(ByVal sender As Object, ByVal e As InitNewRowEventArgs) Handles gvDetalleAsiento.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Valor Viatico"), 0)
        deFecha.Enabled = False
    End Sub

    Private Sub gvDetalleAsiento_InvalidRowException(ByVal sender As Object, ByVal e As InvalidRowExceptionEventArgs) Handles gvDetalleAsiento.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleAsiento_RowUpdated(ByVal sender As Object, ByVal e As RowObjectEventArgs) Handles gvDetalleAsiento.RowUpdated
        Try
            If Validar() Then
                objeCI.IdEmpresa = IdEmpresa
                objeCI.IdIngreso = glueIngreso.EditValue
                objeCI.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                objeCI.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeCI.Descripcion = tDescripcion.Text
                objeCI.Aplicado = 0
                objeCI.Anulado = 0
                objeCI.Uc = Usuario
                objeCI.Um = Usuario
                objeCID.IdEmpresa = IdEmpresa
                objeCID.IdIngreso = glueIngreso.EditValue
                objeCID.IdEmpleado = gvDetalleAsiento.GetFocusedRowCellValue("IdEmpleado")
                objeCID.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                objeCID.Linea = gvDetalleAsiento.GetFocusedRowCellValue("Linea")
                objeCID.NombreCompleto = gvDetalleAsiento.GetFocusedRowCellValue("Nombre Completo")
                objeCID.ValorViatico = gvDetalleAsiento.GetFocusedRowCellValue("Valor Viatico")
                objeCID.Uc = Usuario
                objeCID.Um = Usuario
                objnCI.spColaboradorIngresos(objeCI, objeCID)
                tId.EditValue = objeCI.Id
                CargarDetalle(IdEmpresa, Val(tId.EditValue))
                CargarContadordeDetalledeAsiento(IdEmpresa, Val(tId.EditValue))
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleAsiento_ValidateRow(ByVal sender As Object, ByVal e As ValidateRowEventArgs) Handles gvDetalleAsiento.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim cValorViatico As GridColumn = Vista.Columns("Valor Viatico")

        Dim vValorViatico As Double = CType(Vista.GetRowCellValue(e.RowHandle, cValorViatico), Double)

        If Val(Vista.GetRowCellValue(e.RowHandle, cValorViatico)) < 0 Then
            e.Valid = False
            Vista.SetColumnError(cValorViatico, "El valor no puede ser menor que cero en el Campo Valor Viático")
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción de la Transacción es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueIngreso.EditValue = -1 Then
            MsgBox("Debe seleccionar el tipo de Ingreso para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueIngreso.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Aplicado") = True Then
            MsgBox("Este Ingreso no puede ser modificado porque puede estar Aplicado o Anulado", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcAsientos.SelectedTabPageIndex = 1
        deFecha.Focus()
        tEmpresa.Text = IdEmpresa
        teRazonSocial.Text = RazonSocial
        tId.Text = gvRegistros.GetFocusedRowCellValue("Id")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
        glueIngreso.EditValue = Val(gvRegistros.GetFocusedRowCellValue("IdIngreso"))
        deFecha.Enabled = False
        CargarDetalle(IdEmpresa, Val(tId.EditValue))
    End Sub

    Private Sub sbRefrescarTA_Click(sender As Object, e As EventArgs)
        CargarAuxiliares()
    End Sub

    Private Sub sbRefrescarTD_Click(sender As Object, e As EventArgs) Handles sbRefrescarTD.Click
        CargarAuxiliares()
    End Sub

    Private Sub CargarContadordeDetalledeAsiento(ide As Integer, ida As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Case When Max(Linea) Is Null Then 0 Else Max(Linea) End From dhColaboradorIngresosDetalle " &
                                            "Where id_empresa = {0} And Id = {1}", ide, ida), "DAC")
        If ds.Tables(0).Rows.Count = 0 Then
            seCuentaDetalle.Value = 0
            seCuentaDetalle.Properties.MaxValue = 0
        Else
            seCuentaDetalle.Properties.MaxValue = ds.Tables(0).Rows(0).Item(0)
        End If
    End Sub

    Private Sub sbEliminarDAC_Click(sender As Object, e As EventArgs) Handles sbEliminarDAC.Click
        If seCuentaDetalle.Value = 0 Then
            MsgBox("No se puede realizar la operación, porque el control indica que no existe ningun detalle, por favor verifique", vbOKOnly, "Advertencia")
            tDescripcion.Focus()
        Else
            Try
                If MsgBox(String.Format("¿Esta seguro(a) de querer eliminar el detalle del Ingreso: {0}", seCuentaDetalle.Value), vbYesNo, "Advertencia") = vbYes Then
                    objnFG.EjecutarComando(String.Format("Delete From dhColaboradorIngresosDetalle Where id_empresa = {0} And IdEmpleado = {1} " &
                                                         "And IdIngreso = {2} And Id = {3} And Linea = {4}", IdEmpresa, gvDetalleAsiento.GetFocusedRowCellValue("IdEmpleado"),
                                                         gvDetalleAsiento.GetFocusedRowCellValue("IdIngreso"), gvDetalleAsiento.GetFocusedRowCellValue("Id"),
                                                         gvDetalleAsiento.GetFocusedRowCellValue("Linea")))
                    CargarDetalle(IdEmpresa, Val(tId.EditValue))
                    MsgBox("Eliminación Realizada con Exito", vbOKOnly, "Advertencia")
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub sbEliminar_Click(sender As Object, e As EventArgs) Handles sbEliminar.Click
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("Aplicado") = False And gvRegistros.GetFocusedRowCellValue("Anulado") = False Then
            If gvRegistros.GetFocusedRowCellValue("Id") <> vbNullString Then
                Try
                    If MsgBox("¿Esta seguro que desea Eliminar esta Transacción?", vbYesNo, "Por favor elija una Opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("Delete From dhColaboradorIngresosDetalle Where id_empresa = {0} And IdIngreso = {1} " &
                                                             "And Id = {2}; Delete From dhColaboradorIngresos Where id_empresa = {0} And " &
                                                             "IdIngreso = {1} And Id = {2};", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdIngreso"),
                                                                                            gvRegistros.GetFocusedRowCellValue("Id")))
                        Habilitar(True)
                        Limpiar()
                        xtcAsientos.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                    Else
                        Exit Sub
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        Else
            MsgBox("El Ingreso Global no puede ser eliminado si ha sido Aplicado o Anulado, por favor revise", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub deFecha_Validating(sender As Object, e As CancelEventArgs) Handles deFecha.Validating
        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        Else
            gcDetalle.Enabled = True
            tDescripcion.Focus()
            gcEliminarDAC.Enabled = True
        End If
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub sbCC_Click(sender As Object, e As EventArgs) Handles sbCC.Click
        Try
            If gvDetalleAsiento.RowCount = 0 Then
                If Validar() Then
                    objeCI.IdEmpresa = IdEmpresa
                    objeCI.IdIngreso = glueIngreso.EditValue
                    objeCI.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                    objeCI.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    objeCI.Descripcion = tDescripcion.Text
                    objeCI.Aplicado = 0
                    objeCI.Anulado = 0
                    objeCI.Uc = Usuario
                    objeCI.Um = Usuario
                    objeCID.IdEmpresa = IdEmpresa
                    objeCID.IdIngreso = glueIngreso.EditValue
                    objeCID.IdEmpleado = 0
                    objeCID.Id = 0
                    objeCID.Linea = 0
                    objeCID.NombreCompleto = ""
                    objeCID.ValorViatico = 0
                    objeCID.Uc = Usuario
                    objeCID.Um = Usuario
                    objnCI.spColaboradorIngresos(objeCI, objeCID)
                    tId.EditValue = objeCI.Id
                    CargarDetalle(IdEmpresa, Val(objeCI.Id))
                    CargarContadordeDetalledeAsiento(IdEmpresa, Val(tId.EditValue))
                    MsgBox("Operación Realizada con Exito, el Id del Ingreso Global es: " & objeCI.Id, vbOKOnly, "Felicidades")
                    CargarAuxiliares()
                End If
            Else
                If Validar() Then
                    objeCI.IdEmpresa = IdEmpresa
                    objeCI.IdIngreso = glueIngreso.EditValue
                    objeCI.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                    objeCI.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    objeCI.Descripcion = tDescripcion.Text
                    objeCI.Aplicado = 0
                    objeCI.Anulado = 0
                    objeCI.Uc = Usuario
                    objeCI.Um = Usuario
                    objeCID.IdEmpresa = IdEmpresa
                    objeCID.IdIngreso = glueIngreso.EditValue
                    objeCID.IdEmpleado = gvDetalleAsiento.GetFocusedRowCellValue("IdEmpleado")
                    objeCID.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                    objeCID.Linea = gvDetalleAsiento.GetFocusedRowCellValue("Linea")
                    objeCID.NombreCompleto = gvDetalleAsiento.GetFocusedRowCellValue("Nombre Completo")
                    objeCID.ValorViatico = gvDetalleAsiento.GetFocusedRowCellValue("Valor Viatico")
                    objeCID.Uc = Usuario
                    objeCID.Um = Usuario
                    objnCI.spColaboradorIngresos(objeCI, objeCID)
                    tId.EditValue = objeCI.Id
                    CargarDetalle(IdEmpresa, Val(tId.EditValue))
                    CargarContadordeDetalledeAsiento(IdEmpresa, Val(tId.EditValue))
                    CargarAuxiliares()
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueIngreso_Popup(sender As Object, e As EventArgs) Handles glueIngreso.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit1_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit1.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCuenta_Popup(sender As Object, e As EventArgs) Handles riglueCuenta.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class