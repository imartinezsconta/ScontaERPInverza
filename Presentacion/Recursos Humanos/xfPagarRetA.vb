Imports System.ComponentModel
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfPagarRetA
    Dim objNegFG As New N_FuncionesGenerales
    Dim objNegPRA As New N_PagarRetA
    Dim objEntPRA As New E_PagarRetA

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.ListarDatos("spvPagarRetA", IdEmpresa)
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        'gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdPagarA").Width = 60
        gvDatos.Columns.Item("Razon Social").Width = 100
        gvDatos.Columns.Item("Pagarse A").Width = 100
        gvDatos.Columns.Item("Direccion").Width = 150
        gvDatos.Columns.Item("Concepto").Width = 100
        gvDatos.Columns.Item("Cuenta").Width = 70
        'gvDatos.Columns.Item("uc").Width = 30
        'gvDatos.Columns.Item("um").Width = 30
        'gvDatos.Columns.Item("fc").Width = 30
        'gvDatos.Columns.Item("fm").Width = 30
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        sbCrear.Enabled = opc
        sbGuardar.Enabled = Not opc
        sbCancelar.Enabled = Not opc
        sbImprimir.Enabled = opc
        sbSalir.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdPRA.Text = String.Empty
        teNombre.Text = String.Empty
        tePagarseA.Text = String.Empty
        teDireccion.Text = String.Empty
        teConcepto.Text = String.Empty
        glueCC.EditValue = "-1"
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Naturaleza From cCatalogoContable Where id_empresa = {0}", IdEmpresa))
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        'glueCC.Properties.PopupFormSize = New Size(400, 200)
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub ControlesObjeto()
        objEntPRA.IdEmpresa = IdEmpresa
        objEntPRA.IdPagarA = IIf(Val(teIdPRA.Text) = 0, 0, Val(teIdPRA.Text))
        objEntPRA.RazonSocial = teNombre.Text
        objEntPRA.PagarseA = tePagarseA.Text
        objEntPRA.Direccion = teDireccion.Text
        objEntPRA.Concepto = teConcepto.Text
        objEntPRA.Cuenta = glueCC.EditValue
        objEntPRA.Uc = Usuario
        objEntPRA.Um = Usuario
    End Sub

    Private Sub xfPagarRetA_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial

            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCrear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Habilitar(False)
        Limpiar()
        teNombre.Focus()
        CargarAuxiliares()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
        CargarAuxiliares()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teNombre.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Razón Social no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teNombre.Focus()
        ElseIf tePagarseA.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Pagarse A no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            tePagarseA.Focus()
        ElseIf teDireccion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Dirección no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDireccion.Focus()
        ElseIf teConcepto.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Concepto no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teConcepto.Focus()
        ElseIf glueCC.EditValue = "-1" Or glueCC.EditValue = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta Contable asociada a esta Retención", vbInformation + vbOKOnly, "Advertencia")
            glueCC.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        If Validar() Then
            ControlesObjeto()
            objNegPRA.abPagarRetA(objEntPRA)
            CargarDatos()
            Limpiar()
            Habilitar(True)
        End If
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdPRA.Text = gvDatos.GetFocusedRowCellValue("IdPagarA")
        teNombre.Text = gvDatos.GetFocusedRowCellValue("Razon Social")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta")
        tePagarseA.Text = gvDatos.GetFocusedRowCellValue("Pagarse A")
        teDireccion.Text = gvDatos.GetFocusedRowCellValue("Direccion")
        teConcepto.Text = gvDatos.GetFocusedRowCellValue("Concepto")
        Habilitar(False)
        CargarAuxiliares()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbProveedor_Click(sender As Object, e As EventArgs) Handles sbProveedor.Click
        CargarAuxiliares()
    End Sub

    Private Sub glueCC_SizeChanged(sender As Object, e As EventArgs) Handles glueCC.SizeChanged

    End Sub

    Private Sub glueCC_QueryPopUp(sender As Object, e As CancelEventArgs) Handles glueCC.QueryPopUp
        Dim editor As GridLookUpEdit = sender
        Dim propiedades As Repository.RepositoryItemGridLookUpEdit = editor.Properties
        propiedades.PopupFormSize = New Size(editor.Width, propiedades.PopupFormSize.Height)
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class