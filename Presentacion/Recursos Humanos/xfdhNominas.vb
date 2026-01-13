Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfdhNominas
    Dim objNegFG As New N_FuncionesGenerales
    Dim objNegNomina As New N_Nomina
    Dim objEntNomina As New E_Nomina

    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select Count(IdNomina) As Registros From dhNominas Where Activa = 1 And id_empresa = {0}", IdEmpresa))
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Naturaleza,Nivel,Transaccional From cCatalogoContable Where Activa = 1 and id_empresa = {0}", IdEmpresa))
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        gluevCCL.Columns.Clear()
        glueCCL.Properties.DataSource = ds.Tables(0)
        glueCCL.Properties.ValueMember = "Cuenta"
        glueCCL.Properties.DisplayMember = "Descripcion"
        gluevCCL.OptionsView.ColumnAutoWidth = False
        gluevCCL.BestFitColumns()
        glueCCL.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        gluevCCA.Columns.Clear()
        glueCCA.Properties.DataSource = ds.Tables(0)
        glueCCA.Properties.ValueMember = "Cuenta"
        glueCCA.Properties.DisplayMember = "Descripcion"
        gluevCCA.OptionsView.ColumnAutoWidth = False
        gluevCCA.BestFitColumns()
        glueCCA.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        Try
            ds = objNegFG.Consultas(String.Format("Select * From dhNominas Where /*Activa = 1 And*/ id_empresa = {0}", IdEmpresa))
            If ds.Tables(0).Rows.Count > 0 Then
                gvDatos.Columns.Clear()
                gcDatos.DataSource = ds.Tables(0)
                gvDatos.OptionsView.ColumnAutoWidth = False
                gvDatos.BestFitColumns()
                gvDatos.Columns.Item("IdNomina").Width = 50
                gvDatos.Columns.Item("Activa").Width = 50
                gvDatos.Columns.Item("Descripcion").Width = 200
                gvDatos.Columns.Item("Tipo Nomina").Width = 80
                gvDatos.Columns.Item("No Patronal").Width = 80
                gvDatos.Columns.Item("Planillas Generadas").Width = 80
                gvDatos.Columns.Item("Periodo Actual").Width = 80
                gvDatos.Columns.Item("Fecha Inicial").Width = 80
                gvDatos.Columns.Item("Fecha Final").Width = 80
                gvDatos.Columns.Item("Dias").Width = 80
                gvDatos.Columns.Item("Fecha Pago").Width = 80
                gvDatos.Columns.Item("Estado Nomina").Width = 80
                gvDatos.Columns.Item("Elabora").Width = 100
                gvDatos.Columns.Item("Revisa").Width = 100
                gvDatos.Columns.Item("Autoriza").Width = 100
                gvDatos.Columns.Item("Beneficiario").Width = 100
                gvDatos.Columns.Item("Cuenta Contable Pago").Width = 80
                gvDatos.Columns.Item("Cuenta Contable Liquidacion").Width = 80
                gvDatos.Columns("Banco").Width = 100
                gvDatos.Columns.Item("Cuenta Banco").Width = 120
                gvDatos.Columns.Item("Contacto Banco").Width = 150
                gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
            Else
                MsgBox("No Existe ninguna Nomina registrada")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdNomina.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceActivo.Checked = False
        cbeTN.EditValue = String.Empty
        teNoPatronal.Text = String.Empty
        deFIPQ.Text = String.Empty
        deFFPQ.Text = String.Empty
        seDias.EditValue = 1
        deFechaPago.Text = String.Empty
        teSalarioMinimo.Text = String.Empty
        'teCCP.Text = String.Empty
        'teCB.Text = String.Empty
        teElabora.Text = String.Empty
        teRevisa.Text = String.Empty
        teAutoriza.Text = String.Empty
        teBeneficiario.Text = String.Empty
        'teBanco.Text = String.Empty
        'teContactoBanco.Text = String.Empty
        glueCC.EditValue = "-1"
        glueCCL.EditValue = "-1"
    End Sub

    Private Sub ControlesObjeto()
        objEntNomina.IdEmpresa = IdEmpresa
        objEntNomina.IdNomina = IIf(Val(teIdNomina.Text) = 0, 0, Val(teIdNomina.Text))
        objEntNomina.Descripcion = teDescripcion.Text
        objEntNomina.Activa = ceActivo.Checked
        objEntNomina.TipoNomina = Microsoft.VisualBasic.Left(cbeTN.EditValue, 1)
        objEntNomina.NoPatronal = teNoPatronal.Text
        objEntNomina.PlanillasGeneradas = vbNullString
        objEntNomina.MesActual = vbNullString
        objEntNomina.SalarioMinimo = teSalarioMinimo.Text
        objEntNomina.FechaInicial = deFIPQ.EditValue
        objEntNomina.FechaFinal = deFFPQ.EditValue
        objEntNomina.Dias = seDias.EditValue
        objEntNomina.FechaPago = deFechaPago.EditValue

        objEntNomina.EstadoNomina = vbNullString
        objEntNomina.Elabora = teElabora.Text
        objEntNomina.Revisa = teRevisa.Text
        objEntNomina.Autoriza = teAutoriza.Text
        objEntNomina.Beneficiario = teBeneficiario.Text
        objEntNomina.CuentaContablePago = glueCC.EditValue
        objEntNomina.CuentaContableLiq = glueCCL.EditValue
        objEntNomina.CuentaContablePagoAguinaldo = glueCCA.EditValue
        objEntNomina.Banco = ""
        objEntNomina.CuentaBanco = ""
        objEntNomina.ContactoBanco = ""
        objEntNomina.Uc = Usuario
        objEntNomina.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf teBeneficiario.Text = vbNullString Then
            Validar = False
            MsgBox("El Campo Beneficiario no puede ser vacío, por favor verifique", vbOKOnly, "Advertencia")
            teBeneficiario.Select()
        ElseIf cbeTN.EditValue = vbNullString Then
            Validar = False
            MsgBox("Debe elegir el Tipo de Nómina para continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            cbeTN.Focus()
        ElseIf deFIPQ.EditValue = vbNullString Then
            Validar = False
            MsgBox("La Fecha Inicial de la primera quincena no puede ser vacía", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
            deFIPQ.Focus()
        ElseIf deFFPQ.EditValue = vbNullString Then
            Validar = False
            MsgBox("La Fecha Final de la primera quincena no puede ser vacía", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
            deFFPQ.Focus()
        ElseIf deFechaPago.EditValue = vbNullString Then
            Validar = False
            MsgBox("La Fecha de Pago no puede ser vacía", MsgBoxStyle.OkCancel + MsgBoxStyle.Critical, "Advertencia")
            deFechaPago.Focus()
        ElseIf glueCC.EditValue = String.Empty Then
            Validar = False
            MsgBox("Es necesario seleccionar la Cuenta Contable asociada para continuar", vbOKOnly, "Advertencia")
            glueCC.Focus()
        ElseIf glueCCL.EditValue = String.Empty Then
            Validar = False
            MsgBox("Es necesario seleccionar la Cuenta Contable de Liquidaciones por pagar asociada para continuar", vbOKOnly, "Advertencia")
            glueCC.Focus()
        ElseIf glueCCA.EditValue = String.Empty Then
            Validar = False
            MsgBox("Es necesario seleccionar la Cuenta Contable para el pago de Aguinaldo asociada para continuar", vbOKOnly, "Advertencia")
            glueCC.Focus()
        End If
    End Function

    Private Sub xfdhNominas_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)
            Limpiar()

            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCL.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCCA.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    CargarAuxiliares()
                    teDescripcion.Focus()
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNegNomina.abNomina(objEntNomina)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
                    End If
                Case "Regresar"
                    Close()
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    CargarAuxiliares()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            CargarAuxiliares()
            teIdNomina.Text = gvDatos.GetFocusedRowCellValue("IdNomina")
            ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activa")
            teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            Select Case gvDatos.GetFocusedRowCellValue("Tipo Nomina")
                Case "S"
                    cbeTN.EditValue = "SEMANAL"
                Case "C"
                    cbeTN.EditValue = "CATORCENAL"
                Case "Q"
                    cbeTN.EditValue = "QUINCENAL"
                Case "M"
                    cbeTN.EditValue = "MENSUAL"
            End Select
            teNoPatronal.Text = gvDatos.GetFocusedRowCellValue("No Patronal")
            teSalarioMinimo.Text = gvDatos.GetFocusedRowCellValue("Salario Minimo")
            deFIPQ.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Inicial")
            deFFPQ.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Final")
            seDias.EditValue = gvDatos.GetFocusedRowCellValue("Dias")
            deFechaPago.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Pago")
            glueCC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Cuenta Contable Pago")), "-1", gvDatos.GetFocusedRowCellValue("Cuenta Contable Pago"))
            glueCCL.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Cuenta Contable Liquidacion")), "-1", gvDatos.GetFocusedRowCellValue("Cuenta Contable Liquidacion"))
            glueCCA.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Cuenta Contable Pago Aguinaldo")), "-1", gvDatos.GetFocusedRowCellValue("Cuenta Contable Pago Aguinaldo"))

            'teCB.Text = gvDatos.GetFocusedRowCellValue("Cuenta Banco")
            teElabora.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Elabora")), "", gvDatos.GetFocusedRowCellValue("Elabora"))
            teRevisa.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Revisa")), "", gvDatos.GetFocusedRowCellValue("Revisa"))
            teAutoriza.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Autoriza")), "", gvDatos.GetFocusedRowCellValue("Autoriza"))
            teBeneficiario.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Beneficiario")), "", gvDatos.GetFocusedRowCellValue("Beneficiario"))
            'teBanco.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Banco")), "", gvDatos.GetFocusedRowCellValue("Banco"))
            'teContactoBanco.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Contacto Banco")), "", gvDatos.GetFocusedRowCellValue("Contacto Banco"))
            teDescripcion.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cbeTN_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbeTN.SelectedIndexChanged
        Select Case Microsoft.VisualBasic.Left(cbeTN.EditValue, 1)
            Case "S"
                seDias.EditValue = 7
            Case "C"
                seDias.EditValue = 14
            Case "Q"
                seDias.EditValue = 15
            Case "M"
                seDias.EditValue = 30
        End Select
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCL_Popup(sender As Object, e As EventArgs) Handles glueCCL.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCA_Popup(sender As Object, e As EventArgs) Handles glueCCA.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
