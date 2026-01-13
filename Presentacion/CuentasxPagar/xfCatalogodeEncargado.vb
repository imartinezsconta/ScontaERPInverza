Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfCatalogodeEncargado
    Dim objnFG As New nFuncionesGenerales
    Dim objNegFG As New N_FuncionesGenerales
    Dim objnEncargados As New nfaEncargado
    Dim objeEncargados As New efaEncargado
    Dim Opcion As String

#Region "Carga de Informacion"
    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT
                                                                           Enc.id_empresa,
                                                                           Enc.IdEncargado,
                                                                           Enc.IdEmpleado,
                                                                           Enc.Encargado,
                                                                           Enc.Fecha_Inicio,                                                            
                                                                           Enc.Moneda,
                                                                           Enc.FondoAsignado,
                                                                           Enc.CtaContableActivo,
                                                                           Enc.CtaContablePasivo,
                                                                           Enc.CtaContableCxC,
                                                                           Enc.uc,
                                                                           Enc.um,
                                                                           Enc.fc, 
                                                                           Enc.fm 
                                                             FROM faEncargado AS Enc
                                                             INNER JOIN mseEmpresas AS me 
                                                             ON Enc.id_empresa =  me.id_empresa
                                                             WHERE Enc.id_empresa = {0}", IdEmpresa), "Encargados")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Visible = False
        gvDatos.Columns.Item("IdEncargado").Visible = True
        gvDatos.Columns.Item("IdEmpleado").Visible = False
        gvDatos.Columns.Item("FondoAsignado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "FondoAsignado", "Total: {0:n2}")
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
        gvDatos.GroupSummary.Add()
    End Sub

    Private Sub CargarCuentas()
        Dim ds As New DataSet

        glueCcActivo.Properties.DataSource = Nothing
        ds = objnFG.Consultas(String.Format("SELECT Cuenta,
                                                                            Descripcion,
                                                                            Nivel,
                                                                            Naturaleza,
                                                                            Transaccional
                                                                FROM cCatalogoContable 
                                                                WHERE id_empresa = {0} 
                                                                ORDER BY cuenta", IdEmpresa), "CC")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevCcActivo.Columns.Clear()
            glueCcActivo.Properties.DataSource = ds.Tables(0)
            glueCcActivo.Properties.ValueMember = "Cuenta"
            glueCcActivo.Properties.DisplayMember = "Descripcion"
            gluevCcActivo.OptionsView.ColumnAutoWidth = False
            gluevCcActivo.BestFitColumns()
            glueCcActivo.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay datos para imprimir", vbOKOnly, "Advertencia")
        End If

        glueCcPasivo.Properties.DataSource = Nothing
        If ds.Tables(0).Rows.Count > 0 Then
            gluevCcPasivo.Columns.Clear()
            glueCcPasivo.Properties.DataSource = ds.Tables(0)
            glueCcPasivo.Properties.ValueMember = "Cuenta"
            glueCcPasivo.Properties.DisplayMember = "Descripcion"
            gluevCcPasivo.OptionsView.ColumnAutoWidth = False
            gluevCcPasivo.BestFitColumns()
            glueCcPasivo.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay datos para imprimir", vbOKOnly, "Advertencia")
        End If

        If ds.Tables(0).Rows.Count > 0 Then
            gluevCcxC.Columns.Clear()
            glueCcxC.Properties.DataSource = ds.Tables(0)
            glueCcxC.Properties.ValueMember = "Cuenta"
            glueCcxC.Properties.DisplayMember = "Descripcion"
            gluevCcxC.OptionsView.ColumnAutoWidth = False
            gluevCcxC.BestFitColumns()
            glueCcxC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay datos para imprimir", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub CargarColaborador()
        Dim ds As New DataSet
        Try
            ds = objNegFG.Consultas(String.Format("SELECT
                                                                                   Q1.IdEmpleado,
                                                                                   Q1.Nombres + ' ' + Q1.Apellidos AS [Nombre Completo],
                                                                                   Q3.Descripcion AS Cargo,
                                                                                   Q1.IdNomina,
                                                                                   CASE WHEN  [Tipo Empleado] = 0 
                                                                                   THEN '" & "Permanente" & "' 
                                                                                   ELSE '" & "X Destajo" & "' 
                                                                                   END AS [Tipo Empleado] 
                                                                       FROM dhColaborador AS Q1
                                                                       INNER JOIN dhPuestos AS Q3 
                                                                       ON Q1.IdPuesto = Q3.IdPuesto 
                                                                       AND Q1.id_empresa = Q3.id_empresa
                                                                       WHERE (Q1.[Estado Empleado] = 1 
                                                                       OR Q1.[Estado Empleado] = 2) 
                                                                       AND Q1.id_empresa = {0} 
                                                                       ORDER BY Q1.IdEmpleado", IdEmpresa))
            If ds.Tables(0).Rows.Count > 0 Then
                gluevEmp.Columns.Clear()
                glueEmp.Properties.DataSource = ds.Tables(0)
                glueEmp.Properties.ValueMember = "IdEmpleado"
                glueEmp.Properties.DisplayMember = "Nombre Completo"
                glueEmp.Properties.View.OptionsView.ColumnAutoWidth = False
                gluevEmp.BestFitColumns()
                glueEmp.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
                glueEmp.Focus()
            Else
                MsgBox("No hay Colaboradores registrados, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
                Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region
#Region "Validaciones"
    Private Sub ValidarCheck()
        If chkBuscarxColaborador.Checked = True Then
            glueEmp.Enabled = True
        ElseIf chkBuscarxColaborador.Checked = False Then
            glueEmp.Enabled = False
            glueEmp.ReadOnly = False
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tFondoAsignado.Text = vbNullString Then
            Validar = False
            MsgBox("Favor de asignar un fondo para el colaborador", vbOKOnly, "Advertencia")
            tFondoAsignado.Focus()
        ElseIf deFechaInicio.Text = vbNullString Then
            Validar = False
            MsgBox("Favor de ingresar una fecha de inicio", vbOKOnly, "Advertencia")
            deFechaInicio.Focus()
        ElseIf glueCcActivo.EditValue = "-1" Or glueCcPasivo.EditValue = "-1" Or glueCcxC.EditValue = "-1" Then
            Validar = False
            MsgBox("Favor de seleccionar las cuentas contables para Activo, Pasivo y CxC", vbOKOnly, "Advertencia")
        ElseIf glueCcActivo.GetSelectedDataRow("Transaccional") <> "1" Or glueCcPasivo.GetSelectedDataRow("Transaccional") <> "1" Or glueCcxC.GetSelectedDataRow("Transaccional") <> "1" Then
            Validar = False
            MsgBox("Favor de seleccionar una cuenta que sea transaccional", vbOKOnly, "Advertencia")
        End If
    End Function

#End Region

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = Not opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tIDEncargado.Text = 0
        '  tEmpresa.Text = 0
        teEncargado.Text = String.Empty
        tFondoAsignado.EditValue = "0.00"
        glueEmp.EditValue = -1
        glueCcActivo.EditValue = "-1"
        glueCcPasivo.EditValue = "-1"
        glueCcxC.EditValue = "-1"
        deFechaInicio.Text = Date.Now
        Opcion = String.Empty
    End Sub

    Private Sub xfCatalogodeEncargado_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Dim fecha = DateTime.Now.Date

            CargarCuentas()
            With Me.glueCcActivo.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCcPasivo.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCcxC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            fecha = deFechaInicio.Text
            glueEmp.Enabled = False
            glueEmp.EditValue = -1
            CargarColaborador()
            CargarDatos()
            Habilitar(True)
            glueCcActivo.Text = String.Empty
            glueCcPasivo.EditValue = String.Empty
            glueCcxC.EditValue = String.Empty
            '//////// Aplicando formato al campo fondo asignado *//////////////////////////
            tFondoAsignado.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        objeEncargados.IdEmpresa = IdEmpresa
        objeEncargados.IdEncargado = IIf(tIDEncargado.Text = String.Empty, -1, Val(tIDEncargado.EditValue))
        objeEncargados.IdEmpleado = IIf(glueEmp.Text = String.Empty, -1, Val(glueEmp.EditValue))
        objeEncargados.Encargado = teEncargado.Text
        objeEncargados.Fecha_Inicio = deFechaInicio.Text
        objeEncargados.Moneda = IIf(ceME.Checked = False, "Cordobas", "Dolares")
        objeEncargados.FondoAsignado = tFondoAsignado.Text
        'objeEncargados.CtaContableActivo = IIf(glueCcActivo.Text = String.Empty, 0, Val(glueCcActivo.EditValue))
        objeEncargados.CtaContableActivo = glueCcActivo.EditValue
        ' objeEncargados.CtaContablePasivo = IIf(glueCcPasivo.Text = String.Empty, 0, Val(glueCcPasivo.EditValue))
        objeEncargados.CtaContablePasivo = glueCcPasivo.EditValue
        objeEncargados.CtaContableCxC = glueCcxC.EditValue
        objeEncargados.Uc = Usuario
        objeEncargados.Um = Usuario
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        chkBuscarxColaborador.Checked = False
        tIDEncargado.Text = gvDatos.GetFocusedRowCellValue("IdEncargado")
        glueEmp.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdEmpleado")), -1, gvDatos.GetFocusedRowCellValue("IdEmpleado"))
        teEncargado.Text = gvDatos.GetFocusedRowCellValue("Encargado")
        deFechaInicio.Text = gvDatos.GetFocusedRowCellValue("Fecha_Inicio")
        ceME.Checked = IIf(gvDatos.GetFocusedRowCellValue("Moneda") = "Cordobas", False, True)
        tFondoAsignado.Text = gvDatos.GetFocusedRowCellValue("FondoAsignado")
        glueCcActivo.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CtaContableActivo")), 0, gvDatos.GetFocusedRowCellValue("CtaContableActivo"))
        glueCcPasivo.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CtaContablePasivo")), 0, gvDatos.GetFocusedRowCellValue("CtaContablePasivo"))
        glueCcxC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CtaContableCxC")), 0, gvDatos.GetFocusedRowCellValue("CtaContableCxC"))
        Opcion = "Actualizar"
        teEncargado.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Dim xfTP As New xfProveedoresClasificacion

            Select Case tag
                Case "Actualizar Catalogos"
                    CargarDatos()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    chkBuscarxColaborador.CheckState = CheckState.Unchecked
                    glueEmp.Enabled = False
                    glueEmp.EditValue = -1
                    glueCcActivo.Text = String.Empty
                    glueCcPasivo.EditValue = String.Empty
                    glueCcxC.EditValue = String.Empty
                    Limpiar()
                    Habilitar(False)
                    teEncargado.Focus()
                    ' tEmpresa.Text = IdEmpresa
                    ' tRS.Text = RazonSocial
                    Opcion = "Crear"
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnEncargados.SpfaEncargado(objeEncargados)
                            tIDEncargado.Text = objeEncargados.IdEncargado
                            CargarDatos()
                            MsgBox("El Encargado se registro correctamente", vbOKOnly, "Felicidades")
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            Opcion = String.Empty
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            Dim dt As New DataSet
                            dt = objNegFG.Consultas(String.Format("IF EXISTS (SELECT IdEncargado FROM facompras where id_empresa = {0} and IdEncargado = {1})
                                                                                        BEGIN 
                                                                                            SELECT 1
                                                                                        END
                                                                                        ELSE
                                                                                        BEGIN
                                                                                            SELECT 0
                                                                                        END", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEncargado")))
                            If dt.Tables(0).Rows(0).Item(0) = 1 Then
                                MsgBox("No se puede borrar porque posee transacciones asosiadas", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            objnFG.EjecutarComando(String.Format("DELETE FROM faEncargado  
                                                                                        WHERE id_empresa = {0} 
                                                                                        AND IdEncargado = {1}       
                                                                                        AND IdEncargado NOT IN (SELECT IdEncargado FROM facompras where id_empresa = {0}) ", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdEncargado")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            Opcion = String.Empty
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    chkBuscarxColaborador.Checked = False
                    Limpiar()
                    Habilitar(True)
                    Opcion = String.Empty
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub chkBuscarxColaborador_CheckedChanged(sender As Object, e As EventArgs) Handles chkBuscarxColaborador.CheckedChanged
        If chkBuscarxColaborador.Checked = True Then
            glueEmp.Enabled = True
        ElseIf chkBuscarxColaborador.Checked = False Then
            teEncargado.Text = String.Empty
            glueEmp.Enabled = False
            glueEmp.ReadOnly = False
            glueEmp.EditValue = -1
        End If
    End Sub

    'Private Sub tFondoAsignado_KeyPress(sender As Object, e As KeyPressEventArgs) Handles tFondoAsignado.KeyPress
    '    If Char.IsDigit(e.KeyChar) Then
    '        e.Handled = False
    '    Else
    '        e.Handled = True
    '    End If
    'End Sub

    Private Sub Colaborador()
        Try
            teEncargado.Text = glueEmp.GetSelectedDataRow("Nombre Completo")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueEmp_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmp.EditValueChanged
        If glueEmp.EditValue <> -1 Then
            Colaborador()
        End If

    End Sub
End Class
