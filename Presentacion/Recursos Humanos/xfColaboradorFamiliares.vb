Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfColaboradorFamiliares
    Dim objnFG As New nFuncionesGenerales
    Dim objeCF As New E_ColaboradorFamiliares
    Dim objnCE As New N_ColaboradorFamiliares

    Private Sub xfColaboradorFamiliares_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            Habilitar(True)
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial

            With Me.glueEmpleado.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdEmpleado,[Nombre Completo],[No Cuenta],[No Cedula],[No INSS] From dhColaborador " &
                                            "Where ([Estado Empleado] = 1 Or [Estado Empleado] = 2) And " &
                                            "id_empresa = {0}", IdEmpresa), "Colaboradores")
        gluevEmpleado.Columns.Clear()
        glueEmpleado.Properties.DataSource = ds.Tables(0)
        glueEmpleado.Properties.ValueMember = "IdEmpleado"
        glueEmpleado.Properties.DisplayMember = "Nombre Completo"
        'glueEmpleado.Properties.PopupFormSize = New Size(800, 300)
        gluevEmpleado.OptionsView.ColumnAutoWidth = False
        gluevEmpleado.BestFitColumns()
        glueEmpleado.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        'glueEmpleado.EditValue = -1
        tIdFamiliar.Text = String.Empty
        ceGenero.Checked = False
        ceVive.Checked = False
        ceBeneficiario.Checked = False
        ceEmergencia.Checked = False
        tNombreCompleto.Text = String.Empty
        deFN.EditValue = Now
        tTelefono.Text = String.Empty
        tLugarTrabajo.Text = String.Empty
        meDireccionD.Text = String.Empty
        meDireccionT.Text = String.Empty
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        glueEmpleado.Focus()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeCF.IdEmpresa = IdEmpresa
        objeCF.IdEmpleado = glueEmpleado.EditValue
        objeCF.Id = IIf(tIdFamiliar.Text = String.Empty, 0, Val(tIdFamiliar.Text))
        objeCF.NombreFamiliar = tNombreCompleto.Text
        objeCF.Sexo = IIf(ceGenero.Checked, "M", "F")
        objeCF.Parentesco = cbParentesco.EditValue
        objeCF.FechaNacimiento = deFN.EditValue
        objeCF.EstaVivo = ceVive.Checked
        objeCF.EsBeneficiario = ceBeneficiario.Checked
        objeCF.AvisarEmergencia = ceEmergencia.Checked
        objeCF.LugarTrabajo = tLugarTrabajo.Text
        objeCF.DireccionDomiciliar = meDireccionD.Text
        objeCF.DireccionTrabajo = meDireccionT.Text
        objeCF.Telefono = tTelefono.Text
        objeCF.Uc = Usuario
        objeCF.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueEmpleado.EditValue = -1 Then
            MsgBox("Debe elegir al Colaborador al que se la registrará el familiar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            glueEmpleado.Focus()
        ElseIf tNombreCompleto.Text = String.Empty Then
            MsgBox("Debe registar el nombre completo del familiar, este es un campo obligatorio", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            tNombreCompleto.Focus()
        ElseIf cbParentesco.EditValue = String.Empty Then
            MsgBox("Debe elegir la relación de parentesco de este familiar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            cbParentesco.Focus()
        ElseIf meDireccionD.Text = String.Empty Then
            MsgBox("Debe registrar la dirección domiciliar del familiar para continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            meDireccionD.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            CargarObjeto()
            objnCE.abColaboradorFamiliares(objeCF)
            CargarFamiliares(glueEmpleado.EditValue)
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub CargarFamiliares(IdEmpleado As Integer)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select * From dhColaboradorFamiliares Where IdEmpleado = {0} And id_empresa = {1}",
                                            IdEmpleado, IdEmpresa), "Colaborador")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = True
        CargarDatos()
    End Sub

    Private Sub glueEmpleado_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmpleado.EditValueChanged
        CargarFamiliares(glueEmpleado.EditValue)
    End Sub

    Private Sub gvDatos_DoubleClick(sender As Object, e As EventArgs) Handles gvDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        glueEmpleado.EditValue = gvDatos.GetFocusedRowCellValue("IdEmpleado")
        tIdFamiliar.Text = gvDatos.GetFocusedRowCellValue("Id")
        tNombreCompleto.Text = gvDatos.GetFocusedRowCellValue("Nombre Familiar")
        ceGenero.Checked = IIf(gvDatos.GetFocusedRowCellValue("Sexo") = "M", True, False)
        cbParentesco.EditValue = gvDatos.GetFocusedRowCellValue("Parentesco")
        deFN.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Nacimiento")
        ceVive.Checked = IIf(gvDatos.GetFocusedRowCellValue("Esta Vivo") = -1, True, False)
        ceBeneficiario.Checked = IIf(gvDatos.GetFocusedRowCellValue("Es Beneficiario") = -1, True, False)
        ceEmergencia.Checked = IIf(gvDatos.GetFocusedRowCellValue("Avisar Emergencia") = -1, True, False)
        tLugarTrabajo.Text = gvDatos.GetFocusedRowCellValue("Lugar Trabajo")
        meDireccionT.Text = gvDatos.GetFocusedRowCellValue("Direccion Trabajo")
        meDireccionD.Text = gvDatos.GetFocusedRowCellValue("Direccion Domiciliar")
        tTelefono.Text = gvDatos.GetFocusedRowCellValue("Telefono")
        glueEmpleado.Enabled = False
    End Sub

    Private Sub glueEmpleado_Popup(sender As Object, e As EventArgs) Handles glueEmpleado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class