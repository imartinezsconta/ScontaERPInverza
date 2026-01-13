Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports System.ComponentModel
Imports DevExpress.XtraEditors

Partial Public Class xfColaboradorDeducciones

    Dim objnFG As New nFuncionesGenerales
    Dim objeCD As New E_ColaboradorDeducciones
    Dim objeCDD As New E_ColaboradorDeduccionesDetalle
    Dim objnCD As New N_ColaboradorDeducciones

    Dim Fi As String
    Dim Ff As String

    Dim ColumnaModificad As String = String.Empty

    Private Sub CargarAP()
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        lcgControles.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Not Opc
        wuiBotones.Buttons(2).Properties.Enabled = Not Opc
        wuiBotones.Buttons(3).Properties.Enabled = Not Opc
        wuiBotones.Buttons(4).Properties.Enabled = Not Opc
        wuiBotones.Buttons(5).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Fi = Year(My.Settings.FIRH).ToString.PadLeft(4, "0") & "/" & Month(My.Settings.FIRH).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(My.Settings.FIRH).ToString.PadLeft(2, "0")
        Ff = Year(My.Settings.FFRH).ToString.PadLeft(4, "0") & "/" & Month(My.Settings.FFRH).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(My.Settings.FFRH).ToString.PadLeft(2, "0")

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.id_empresa,Q1.IdDeduccion,Q2.Descripcion As [Nombre Deduccion],Q1.Id,Q1.Fecha,Q1.Descripcion," &
                                                       "Q1.Aplicado,Q1.Anulado,Q1.[Fecha Anulacion] From dhColaboradorDeducciones As Q1 " &
                                                       "Inner Join dhDeducciones As Q2 On Q1.IdDeduccion = Q2.IdDeduccion And Q2.id_empresa = Q1.id_empresa " &
                                                       "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2}",
                                                       Fi, Ff, IdEmpresa), "CD")
            If dsm.Tables("CD").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select id_empresa,IdDeduccion,IdEmpleado,Id,Linea,[Nombre Completo],[Valor],uc,um,fc,fm " &
                                                           "From dhColaboradorDeduccionesDetalle Where id_empresa = {0}",
                                                           IdEmpresa), "CDD")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("CD").Columns("Id"), dsm.Tables("CDD").Columns("Id"), False)
                gcRegistros.DataSource = dsm.Tables("CD")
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

    Private Sub Limpiar()
        Try
            tEmpresa.Text = String.Empty
            tId.Text = String.Empty
            tDescripcion.Text = String.Empty
            glueDeduccion.EditValue = -1
            glueDeduccion.Text = String.Empty
            gvDatos.Columns.Clear()
            gcDatos.DataSource = Nothing
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdEmpresa As Integer, ByVal Id As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdDeduccion,IdEmpleado,Id,Linea,[Nombre Completo],Cantidad,Valor From dhColaboradorDeduccionesDetalle " &
                                            " Where id_empresa = {0} And Id = '{1}'", IdEmpresa, Id), "AsientoDetalle")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns("Id").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdDeduccion").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdEmpleado").ColumnEdit = riglueCuenta
        gvDatos.Columns("IdEmpleado").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Id").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Id").Width = 30
        gvDatos.Columns("Linea").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Linea").Width = 30
        gvDatos.Columns("Nombre Completo").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Nombre Completo").Width = 250
        gvDatos.Columns("Cantidad").Width = 80
        gvDatos.Columns("Valor").Width = 80
        gvDatos.Columns("Cantidad").OptionsColumn.AllowEdit = True
        gvDatos.Columns("Valor").OptionsColumn.AllowEdit = True

        'ritDebeC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        'ritDebeC.Mask.EditMask = "n2"

        gvDatos.Columns("Cantidad").ColumnEdit = riteCantidad
        gvDatos.Columns("Valor").ColumnEdit = riteValor

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("Valor").Summary.Add(Data.SummaryItemType.Sum, "Valor", "Total: {0:n2}")

        gvDatos.OptionsView.ColumnAutoWidth = False
        CargarContadordeDetalledeAsiento(IdEmpresa, Id)
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas(String.Format("Select id_empresa,IdDeduccion,Descripcion,Activa,[IdPagarA],AP,Proporcion,[Valor Base],[Antes INSS]," &
                                            "[Afecta Aguinaldo],[Totalizar Liquidacion],[Carga Masiva] From dhDeducciones " &
                                            " Where Activa = 1 And id_empresa = {0} And [Carga Masiva] = 1", IdEmpresa), "Documentos")
        gluevDeduccion.Columns.Clear()
        glueDeduccion.Properties.DataSource = ds.Tables(0)
        glueDeduccion.Properties.ValueMember = "IdDeduccion"
        glueDeduccion.Properties.DisplayMember = "Descripcion"
        gluevDeduccion.OptionsView.ColumnAutoWidth = False
        gluevDeduccion.BestFitColumns()
        glueDeduccion.Properties.BestFitMode = BestFitMode.BestFitResizePopup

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

    Private Sub xfColaboradorDeducciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Limpiar()
            CargarAP()
            ActualizarAP()
            CargarAuxiliares()
            Habilitar(True)
            'gcEliminarDAC.Enabled = True
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial

            With Me.glueDeduccion.Properties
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

    Private Sub CargarContadordeDetalledeAsiento(ide As Integer, ida As Integer)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Case When Max(Linea) Is Null Then 0 Else Max(Linea) End From dhColaboradorDeduccionesDetalle " &
                                            "Where id_empresa = {0} And Id = {1}", ide, ida), "DAC")
        If ds.Tables(0).Rows.Count = 0 Then
            seCuentaDetalle.Value = 0
            seCuentaDetalle.Properties.MaxValue = 0
        Else
            seCuentaDetalle.Properties.MaxValue = ds.Tables(0).Rows(0).Item(0)
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    npPrestamos.SelectedPageIndex = 1
                    deFecha.Focus()
                    tEmpresa.Text = IdEmpresa
                    tId.Text = "0"
                    CargarDetalle(IdEmpresa, Val(tId.EditValue))
                    glueDeduccion.EditValue = -1
                    deFecha.Enabled = True
                    seCuentaDetalle.Value = 0
                Case "Guardar"
                    Habilitar(True)
                    Limpiar()
                    npPrestamos.SelectedPageIndex = 0
                    CargarAP()
                    ActualizarAP()
                Case "Actualizar Detalle"
                    Try
                        If gvDatos.RowCount = 0 Then
                            If Validar() Then
                                objeCD.IdEmpresa = IdEmpresa
                                objeCD.IdDeduccion = glueDeduccion.EditValue
                                objeCD.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                                objeCD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                                objeCD.Descripcion = tDescripcion.Text
                                objeCD.Aplicado = 0
                                objeCD.Anulado = 0
                                objeCD.Uc = Usuario
                                objeCD.Um = Usuario
                                objeCDD.IdEmpresa = IdEmpresa
                                objeCDD.IdIngreso = glueDeduccion.EditValue
                                objeCDD.IdEmpleado = 0
                                objeCDD.Id = 0
                                objeCDD.Linea = 0
                                objeCDD.NombreCompleto = ""
                                objeCDD.Cantidad = 0
                                objeCDD.Valor = 0
                                objeCDD.Uc = Usuario
                                objeCDD.Um = Usuario
                                objnCD.spColaboradorDeducciones(objeCD, objeCDD)
                                tId.EditValue = objeCD.Id
                                CargarDetalle(IdEmpresa, Val(objeCD.Id))
                                CargarContadordeDetalledeAsiento(IdEmpresa, Val(tId.EditValue))
                                MsgBox("Operación Realizada con Exito, el Id del Ingreso Global es: " & objeCD.Id, vbOKOnly, "Felicidades")
                                CargarAuxiliares()
                            End If
                        Else
                            If Validar() Then
                                objeCD.IdEmpresa = IdEmpresa
                                objeCD.IdDeduccion = glueDeduccion.EditValue
                                objeCD.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                                objeCD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                                objeCD.Descripcion = tDescripcion.Text
                                objeCD.Aplicado = 0
                                objeCD.Anulado = 0
                                objeCD.Uc = Usuario
                                objeCD.Um = Usuario
                                objeCDD.IdEmpresa = IdEmpresa
                                objeCDD.IdIngreso = glueDeduccion.EditValue
                                objeCDD.IdEmpleado = gvDatos.GetFocusedRowCellValue("IdEmpleado")
                                objeCDD.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                                objeCDD.Linea = gvDatos.GetFocusedRowCellValue("Linea")
                                objeCDD.NombreCompleto = gvDatos.GetFocusedRowCellValue("Nombre Completo")
                                objeCDD.Cantidad = gvDatos.GetFocusedRowCellValue("Cantidad")
                                objeCDD.Valor = gvDatos.GetFocusedRowCellValue("Valor")
                                objeCDD.Uc = Usuario
                                objeCDD.Um = Usuario
                                objnCD.spColaboradorDeducciones(objeCD, objeCDD)
                                tId.EditValue = objeCD.Id
                                CargarDetalle(IdEmpresa, Val(tId.EditValue))
                                CargarContadordeDetalledeAsiento(IdEmpresa, Val(tId.EditValue))
                                CargarAuxiliares()
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar Detalle"
                    If seCuentaDetalle.Value = 0 Then
                        MsgBox("No se puede realizar la operación, porque el control indica que no existe ningun detalle, por favor verifique", vbOKOnly, "Advertencia")
                        tDescripcion.Focus()
                    Else
                        Try
                            If MsgBox(String.Format("¿Esta seguro(a) de querer eliminar el detalle de la Deducción: {0}", seCuentaDetalle.Value), vbYesNo, "Advertencia") = vbYes Then
                                objnFG.EjecutarComando(String.Format("Delete From dhColaboradorDeduccionesDetalle Where id_empresa = {0} And IdEmpleado = {1} " &
                                                         "And IdDeduccion = {2} And Id = {3} And Linea = {4}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEmpleado"),
                                                         gvDatos.GetFocusedRowCellValue("IdDeduccion"), gvDatos.GetFocusedRowCellValue("Id"),
                                                         gvDatos.GetFocusedRowCellValue("Linea")))
                                CargarDetalle(IdEmpresa, Val(tId.EditValue))
                                MsgBox("Eliminación Realizada con Exito", vbOKOnly, "Advertencia")
                            End If
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Aplicado") = False And gvRegistros.GetFocusedRowCellValue("Anulado") = False Then
                        If gvRegistros.GetFocusedRowCellValue("Id") <> vbNullString Then
                            Try
                                If MsgBox("¿Esta seguro que desea Eliminar esta Transacción?", vbYesNo, "Por favor elija una Opción") = vbYes Then
                                    objnFG.EjecutarComando(String.Format("Delete From dhColaboradorDeduccionesDetalle Where id_empresa = {0} And IdDeduccion = {1} " &
                                                             "And Id = {2}; Delete From dhColaboradorDeducciones Where id_empresa = {0} And " &
                                                             "IdDeduccion = {1} And Id = {2};", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDeduccion"),
                                                                                            gvRegistros.GetFocusedRowCellValue("Id")))
                                    Habilitar(True)
                                    Limpiar()
                                    npPrestamos.SelectedPageIndex = 0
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
                Case "Regresar"
                    If tDescripcion.Enabled Then
                        Habilitar(True)
                        Limpiar()
                        npPrestamos.SelectedPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                    Else
                        Me.Close()
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbActualizar_Click(sender As Object, e As EventArgs) Handles sbActualizar.Click
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
        ActualizarAP()
    End Sub

    Private Sub gvDatos_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDatos.CellValueChanged
        If e.Column.FieldName.ToString = "Valor" Then
            ColumnaModificad = "Valor"
        End If
    End Sub

    Private Sub gvDatos_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDatos.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Valor"), 0)
        deFecha.Enabled = False
    End Sub

    Private Sub gvDatos_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDatos.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDatos_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDatos.RowUpdated
        Try
            If Validar() Then
                objeCD.IdEmpresa = IdEmpresa
                objeCD.IdDeduccion = glueDeduccion.EditValue
                objeCD.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                objeCD.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeCD.Descripcion = tDescripcion.Text
                objeCD.Aplicado = 0
                objeCD.Anulado = 0
                objeCD.Uc = Usuario
                objeCD.Um = Usuario
                objeCDD.IdEmpresa = IdEmpresa
                objeCDD.IdIngreso = glueDeduccion.EditValue
                objeCDD.IdEmpleado = gvDatos.GetFocusedRowCellValue("IdEmpleado")
                objeCDD.Id = IIf(tId.Text = vbNullString, 0, Val(tId.EditValue))
                objeCDD.Linea = gvDatos.GetFocusedRowCellValue("Linea")
                objeCDD.NombreCompleto = gvDatos.GetFocusedRowCellValue("Nombre Completo")
                objeCDD.Cantidad = gvDatos.GetFocusedRowCellValue("Cantidad")
                objeCDD.Valor = gvDatos.GetFocusedRowCellValue("Valor")
                objeCDD.Uc = Usuario
                objeCDD.Um = Usuario
                objnCD.spColaboradorDeducciones(objeCD, objeCDD)
                tId.EditValue = objeCD.Id
                CargarDetalle(IdEmpresa, Val(tId.EditValue))
                CargarContadordeDetalledeAsiento(IdEmpresa, Val(tId.EditValue))
                CargarAuxiliares()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDatos.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim cValor As GridColumn = Vista.Columns("Valor")
        Dim cCantidad As GridColumn = Vista.Columns("Cantidad")

        Dim vValor As Double = CType(Vista.GetRowCellValue(e.RowHandle, cValor), Double)
        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)

        If Val(Vista.GetRowCellValue(e.RowHandle, cValor)) < 0 Then
            e.Valid = False
            Vista.SetColumnError(cValor, "El valor no puede ser menor que cero en el Campo Valor Viático")
        ElseIf Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) < 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "El valor no puede ser menor que cero en el Campo Cantidad")
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción de la Transacción es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueDeduccion.EditValue = -1 Then
            MsgBox("Debe seleccionar el tipo de Ingreso para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueDeduccion.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Aplicado") = True Then
            MsgBox("Este Ingreso no puede ser modificado porque puede estar Aplicado o Anulado", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        npPrestamos.SelectedPageIndex = 1
        deFecha.Focus()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        tId.Text = gvRegistros.GetFocusedRowCellValue("Id")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
        glueDeduccion.EditValue = Val(gvRegistros.GetFocusedRowCellValue("IdDeduccion"))
        deFecha.Enabled = False
        CargarDetalle(IdEmpresa, Val(tId.EditValue))
    End Sub

    Private Sub deFecha_Validating(sender As Object, e As CancelEventArgs) Handles deFecha.Validating
        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        Else
            lcgConsulta.Enabled = True
            tDescripcion.Focus()
            wuiBotones.Buttons(5).Properties.Enabled = True
        End If
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub glueDeduccion_Popup(sender As Object, e As EventArgs) Handles glueDeduccion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCuenta_Popup(sender As Object, e As EventArgs) Handles riglueCuenta.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
