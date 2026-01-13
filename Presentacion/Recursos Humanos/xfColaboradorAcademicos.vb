Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfColaboradorAcademicos
    Dim objnFG As New nFuncionesGenerales
    Dim objeCA As New E_ColaboradorAcademicos
    Dim objnCA As New N_ColaboradorAcademicos

    Private Sub xfColaboradorAcademicos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        ds = objnFG.Consultas(String.Format("Select IdEmpleado,[Nombre Completo],[No Cuenta],[No Cedula],[No INSS] " &
                                            "From dhColaborador Where id_empresa = {0} And " &
                                            "([Estado Empleado] = 1 Or [Estado Empleado] = 2)", IdEmpresa), "Colaboradores")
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
        tIdCapac.Text = String.Empty
        tC.Text = String.Empty
        deFN.EditValue = Now
        tTitulo.Text = String.Empty
        tInstitucion.Text = String.Empty
        tInstructor.Text = String.Empty
        meC.Text = String.Empty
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
        objeCA.IdEmpresa = IdEmpresa
        objeCA.IdEmpleado = glueEmpleado.EditValue
        objeCA.Id = IIf(tIdCapac.Text = String.Empty, 0, Val(tIdCapac.Text))
        objeCA.Capacitacion = tC.Text
        objeCA.Fecha = deFN.EditValue
        objeCA.Titulo = tTitulo.Text
        objeCA.Institucion = tInstitucion.Text
        objeCA.Instructor = tInstructor.Text
        objeCA.Comentarios = meC.Text
        objeCA.Uc = Usuario
        objeCA.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueEmpleado.EditValue = -1 Then
            MsgBox("Debe elegir al Colaborador al que se la registrará el familiar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            glueEmpleado.Focus()
        ElseIf tC.Text = String.Empty Then
            MsgBox("Debe registar la descripción de la capacitación, este es un campo obligatorio", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            tC.Focus()
        ElseIf tTitulo.Text = String.Empty Then
            MsgBox("Debe registrar el título o certificación obtenida", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            tTitulo.Focus()
        ElseIf tInstitucion.Text = String.Empty Then
            MsgBox("Debe registar la institución donde se llevó a cabo esta capacitación", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            tInstitucion.Focus()
            Validar = False
        ElseIf meC.Text = String.Empty Then
            MsgBox("Debe registrar un comentario de esta capacitación para continuar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            meC.Focus()
            Validar = False
        End If
    End Function

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            CargarObjeto()
            objnCA.abColAcademicos(objeCA)
            MsgBox("Operación Realizado con Exito", vbOKOnly, "Felicidades")
            CargarCapacitaciones(glueEmpleado.EditValue)
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub CargarCapacitaciones(IdEmpleado As Integer)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select * From dhColaboradorAcademicos Where IdEmpleado = {0}", glueEmpleado.EditValue), "Academicos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = True
    End Sub

    Private Sub glueEmpleado_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmpleado.EditValueChanged
        CargarCapacitaciones(glueEmpleado.EditValue)
    End Sub

    Private Sub gvDatos_DoubleClick(sender As Object, e As EventArgs) Handles gvDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        glueEmpleado.EditValue = gvDatos.GetFocusedRowCellValue("IdEmpleado")
        tIdCapac.Text = gvDatos.GetFocusedRowCellValue("Id")
        tC.Text = gvDatos.GetFocusedRowCellValue("Capacitacion")
        deFN.EditValue = gvDatos.GetFocusedRowCellValue("Fecha")
        tTitulo.Text = gvDatos.GetFocusedRowCellValue("Titulo")
        tInstitucion.Text = gvDatos.GetFocusedRowCellValue("Institucion")
        tInstructor.Text = gvDatos.GetFocusedRowCellValue("Instructor")
        meC.Text = gvDatos.GetFocusedRowCellValue("Comentarios")
        glueEmpleado.Enabled = False
    End Sub

    Private Sub glueEmpleado_Popup(sender As Object, e As EventArgs) Handles glueEmpleado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class