Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfdhDepartamentosRP
    Dim objnFG As New nFuncionesGenerales
    Dim objeRP As New E_DepartamentosRubrosProvision
    Dim objnRP As New N_DepartamentosRubrosProvision

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.id_empresa,
                                                                Q1.IdDepartamento,
                                                                Q4.Nombre As Departamento,
                                                                Q1.IdProvision,
                                                                Q1.Nombre,
                                                                Q1.[Cuenta Gastos],
                                                                Q2.Descripcion As [Nombre Cuenta Gastos],
                                                                Q1.[Cuenta por Pagar],
                                                                Q3.Descripcion As [Nombre Cuenta por Pagar],
                                                                Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                       From dhDepartamentosRubrosProvision As Q1
                                                       Inner Join dhDepartamentos As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.IdDepartamento = Q4.IdDepartamento
                                                       Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Gastos] = Q2.Cuenta
                                                       Inner Join cCatalogoContable As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[Cuenta por Pagar] = Q3.Cuenta
                                                       Where Q1.id_empresa = {0} And Q1.IdDepartamento = {1}", IdEmpresa, Val(tIdDepartamento.EditValue)), "RP")
            If dsm.Tables("RP").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("RP")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFg.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Naturaleza,Transaccional,Activa From cCatalogoContable " &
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

        ds = objnFG.Consultas(String.Format("Select * 
                                            From cCentrosCostos 
                                            Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
        glueCentroCosto.Properties.View.Columns.Clear()
        glueCentroCosto.Properties.DataSource = ds.Tables(0)
        glueCentroCosto.Properties.ValueMember = "IdCentroCosto"
        glueCentroCosto.Properties.DisplayMember = "Descripcion"
        gluevCentroCosto.OptionsView.ColumnAutoWidth = False
        gluevCentroCosto.BestFitColumns()
        glueCentroCosto.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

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
        Try
            tId.Text = String.Empty
            glueCCGasto.EditValue = "-1"
            glueCCGasto.Text = String.Empty
            glueCCPagar.EditValue = "-1"
            glueCCPagar.Text = String.Empty
            cbeProvision.Text = String.Empty
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.cbeProvision.Text = vbNullString Or cbeProvision.Text = "" Then
            MsgBox("El Nombre del Rubro de Provisión es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.cbeProvision.Select()
        ElseIf glueCCGasto.EditValue = "-1" Then
            MsgBox("Debe seleccionar la Cuenta Contable asociada al Gasto para continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCGasto.Select()
        ElseIf glueCCPagar.EditValue = "-1" Then
            MsgBox("Debe seleccionar la Cuenta Contable asociada a la Cuenta por Pagar para continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCGasto.Select()
        ElseIf glueCCGasto.GetSelectedDataRow("Transaccional") = False Then
            MsgBox("Debe seleccionar una Cuenta Contable Transaccional para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCGasto.Select()
        ElseIf glueCCPagar.GetSelectedDataRow("Transaccional") = False Then
            MsgBox("Debe seleccionar una Cuenta Contable Transaccional para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueCCPagar.Select()
        ElseIf UtilizaCC And glueCentroCosto.EditValue = -1 Then
            MsgBox("Esta empresa esta configurada para utilizar Centros de Costos, por favor seleccione uno", vbOKOnly, "Advertencia")
            Validar = False
            glueCentroCosto.Select()
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    tId.Text = "0"
                    glueCCGasto.EditValue = "-1"
                    glueCCPagar.EditValue = "-1"
                Case "Guardar"
                    If Validar() Then
                        objeRP.IdEmpresa = IdEmpresa
                        objeRP.IdDepartamento = Val(tIdDepartamento.EditValue)
                        Select Case cbeProvision.Text
                            Case "VACACIONES"
                                objeRP.IdProvision = 1
                            Case "INDEMNIZACIÓN"
                                objeRP.IdProvision = 2
                            Case "DÉCIMO TERCER MES"
                                objeRP.IdProvision = 3
                            Case "INSS PATRONAL"
                                objeRP.IdProvision = 4
                            Case "INATEC"
                                objeRP.IdProvision = 5
                        End Select
                        objeRP.CCGasto = glueCCGasto.EditValue
                        objeRP.CCPagar = glueCCPagar.EditValue
                        objeRP.Nombre = cbeProvision.Text
                        objeRP.IdCentroCosto = glueCentroCosto.EditValue
                        objeRP.Uc = Usuario
                        objeRP.Um = Usuario
                        objnRP.spDepartamentosRubrosProvision(objeRP)
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        tId.EditValue = objeRP.IdProvision
                        Limpiar()
                        ActualizarAP()
                        CargarAuxiliares()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Borrar"
                    If gvRegistros.GetFocusedRowCellValue("IdProvision") > 0 Then
                        If MsgBox("¿Esta seguro que desea Borrar el registro?", vbYesNo, "Advertencia") = vbYes Then
                            objnFG.EjecutarComando(String.Format("Delete From dhDepartamentosRubrosProvision Where id_empresa = {0} 
                                                                And IdDepartamento = {1} And IdProvision = {2}", IdEmpresa,
                                                                                                                 gvRegistros.GetFocusedRowCellValue("IdDepartamento"),
                                                                                                                 gvRegistros.GetFocusedRowCellValue("IdProvision")))
                            Limpiar()
                            ActualizarAP()
                            CargarAuxiliares()
                            Habilitar(True)
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        tId.EditValue = gvRegistros.GetFocusedRowCellValue("IdProvision")
        cbeProvision.Text = gvRegistros.GetFocusedRowCellValue("Nombre")
        tId.Text = gvRegistros.GetFocusedRowCellValue("IdProvision")
        glueCCGasto.EditValue = gvRegistros.GetFocusedRowCellValue("Cuenta Gastos")
        glueCCPagar.EditValue = gvRegistros.GetFocusedRowCellValue("Cuenta por Pagar")
        glueCentroCosto.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdCentroCosto")) Or gvRegistros.GetFocusedRowCellValue("IdCentroCosto") = 0, -1, gvRegistros.GetFocusedRowCellValue("IdCentroCosto"))
    End Sub

    Private Sub xfdhDepartamentos_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Limpiar()
            ActualizarAP()
            CargarAuxiliares()
            Habilitar(True)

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

            With Me.glueCentroCosto.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCCGasto_Popup(sender As Object, e As EventArgs) Handles glueCCGasto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCPagar_Popup(sender As Object, e As EventArgs) Handles glueCCPagar.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCentroCosto_Popup(sender As Object, e As EventArgs) Handles glueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
