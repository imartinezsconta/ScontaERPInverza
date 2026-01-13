Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfOpciones
    Dim objnFG As New nFuncionesGenerales
    Dim objnOpciones As New nOpciones
    Dim objeOpciones As New cOpciones

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas("Select co.id_opcion,co.id_modulo,cm.descripcion As Modulo,co.nombre,co.descripcion,co.activo From mseOpciones As co " &
                              "Inner Join mseModulos As cm on co.id_modulo = cm.id_modulo Order By co.id_modulo,co.id_opcion", "Opciones")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.BestFitColumns()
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
        teIdOpcion.Text = String.Empty
        teNombre.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceActivo.Checked = False
        glueModulos.EditValue = -1
    End Sub

    Private Sub xfOpciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)

            With Me.glueModulos.Properties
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

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        glueModulos.Focus()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeOpciones.IdOpcion = IIf(teIdOpcion.Text = vbNullString, 0, Val(teIdOpcion.EditValue.ToString))
        objeOpciones.IdModulo = glueModulos.EditValue
        objeOpciones.Nombre = teNombre.Text
        objeOpciones.Descripcion = teDescripcion.Text
        objeOpciones.Activo = ceActivo.Checked
        objeOpciones.Uc = Usuario
        objeOpciones.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Mensaje de Validación", "El campo Descripción no puede ser vacío, por favor verifique e ingrese un valor adecuado")
            teDescripcion.Focus()
        ElseIf teNombre.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Mensaje de Validación", "El campo Nombre de la Opción de Menú no puede ser vacío, por favor verifique e ingrese un valor adecuado")
            teNombre.Focus()
        ElseIf glueModulos.EditValue = -1 Then
            Validar = False
            acMensajes.Show(Me, "Mensaje de Validación", "Debe elegir un Módulo al que pertenecerá esta opción, en caso contrario no podrá registrar el dato")
            glueModulos.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Limpiar()
        Habilitar(False)
        teIdOpcion.Text = gvRegistros.GetFocusedRowCellValue("id_opcion")
        glueModulos.EditValue = gvRegistros.GetFocusedRowCellValue("id_modulo")
        teNombre.Text = gvRegistros.GetFocusedRowCellValue("nombre")
        teDescripcion.Text = gvRegistros.GetFocusedRowCellValue("descripcion")
        ceActivo.Checked = gvRegistros.GetFocusedRowCellValue("activo")
        teNombre.Focus()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas("Select id_modulo,descripcion,activo From mseModulos Where activo = 1", "Modulos")
        gluevModulo.Columns.Clear()
        gluevModulo.OptionsView.ColumnAutoWidth = False
        glueModulos.Properties.DataSource = ds.Tables(0)
        glueModulos.Properties.ValueMember = "id_modulo"
        glueModulos.Properties.DisplayMember = "descripcion"
        glueModulos.Properties.PopupFormSize = New Size(600, 300)
        gluevModulo.OptionsView.ColumnAutoWidth = True
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            CargarObjeto()
            objnOpciones.spOpciones(objeOpciones)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub glueModulos_Popup(sender As Object, e As EventArgs) Handles glueModulos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class