Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Public Class xfCatalogoMarcas
    Dim objNegFG As New nFuncionesGenerales
    Dim objnCM As New nCatalogoMarcas
    Dim objeCM As New eCatalogoMarcas

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From ciCatalogoMarcas Where id_empresa = {0}", IdEmpresa), "Marcas")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("IdMarca").Width = 60
        gvDatos.Columns.Item("Marca").Width = 200
        gvDatos.Columns.Item("Activa").Width = 60
        gvDatos.Columns.Item("Distribuidor").Width = 60
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 100
        gvDatos.Columns.Item("fm").Width = 100
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdDeduccion.Text = String.Empty
        teDescripcion.Text = String.Empty
        teDistribuidor.Text = String.Empty
        ceActiva.Checked = False
    End Sub

    Private Sub ControlesObjeto()
        objeCM.IdEmpresa = IdEmpresa
        objeCM.IdMarca = IIf(Val(teIdDeduccion.Text) = 0, 0, Val(teIdDeduccion.Text))
        objeCM.Marca = teDescripcion.Text
        objeCM.Activa = ceActiva.Checked
        objeCM.Distribuidor = teDistribuidor.Text
        objeCM.Uc = Usuario
        objeCM.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Marca no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        End If
    End Function

    Private Sub xfCatalogoDeducciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdDeduccion.Text = gvDatos.GetFocusedRowCellValue("IdMarca")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Marca")
        ceActiva.Checked = gvDatos.GetFocusedRowCellValue("Activa")
        teDistribuidor.EditValue = gvDatos.GetFocusedRowCellValue("Distribuidor")
        teDescripcion.Focus()
        'wuiBotones.Buttons(1).Properties.Enabled = False
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    teDescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objnCM.spCatalogoMarcas(objeCM)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
