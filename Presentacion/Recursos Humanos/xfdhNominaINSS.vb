Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio

Public Class xfdhNominaINSS
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegNI As New N_NominasINSS
    Dim objEntNI As New E_NominasINSS

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhNominasINSS Where id_empresa = {0}", IdEmpresa), "NominasINSS")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdNominaINSS").Width = 60
        gvDatos.Columns.Item("Descripcion").Width = 300
        gvDatos.Columns.Item("Activa").Width = 100
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdTAP.Text = String.Empty
        teNombre.Text = String.Empty
        ceActiva.Checked = False
    End Sub

    Private Sub ControlesObjeto()
        objEntNI.IdEmpresa = IdEmpresa
        objEntNI.IdNominaINSS = IIf(Val(teIdTAP.Text) = 0, 0, Val(teIdTAP.Text))
        objEntNI.Descripcion = teNombre.Text
        objEntNI.Activa = ceActiva.Checked
        objEntNI.Uc = Usuario
        objEntNI.Um = Usuario
    End Sub

    Private Sub xfdhNominaINSS_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teNombre.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teNombre.Focus()
        ElseIf Val(teIdTAP.EditValue) <= 0 Then
            Validar = False
            MsgBox("El valor del Id de la Nómina del INSS no puede cero o un valor menor, por favor verifique", vbOKOnly, "Advertencia")
            teIdTAP.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        teIdTAP.Text = gvDatos.GetFocusedRowCellValue("IdNominaINSS")
        teNombre.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceActiva.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Activa")), False, gvDatos.GetFocusedRowCellValue("Activa"))
        Habilitar(False)
        teIdTAP.Properties.ReadOnly = True
        teNombre.Select()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    teIdTAP.Properties.ReadOnly = False
                    teIdTAP.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNegNI.spdhNominaINSS(objEntNI)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        tEmpresa.Text = IdEmpresa
                        tRS.Text = RazonSocial
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class