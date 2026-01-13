Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfClasificacionPrestamos
    Dim objNegFG As New nFuncionesGenerales
    Dim objnTP As New N_TiposPrestamo
    Dim objeTP As New E_TiposPrestamo

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select * From dhTiposPrestamo Where id_empresa = {0}", IdEmpresa), "TP")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.Columns.Item("id_empresa").Width = 20
            gvDatos.Columns.Item("IdTipoPrestamo").Width = 60
            gvDatos.Columns.Item("Descripcion").Width = 200
            gvDatos.Columns.Item("Activo").Width = 60
            gvDatos.Columns.Item("Cuenta Contable").Width = 100
            gvDatos.Columns.Item("uc").Width = 60
            gvDatos.Columns.Item("um").Width = 60
            gvDatos.Columns.Item("fc").Width = 100
            gvDatos.Columns.Item("fm").Width = 100

            ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Naturaleza,Nivel,Transaccional From cCatalogoContable Where Activa = 1 and id_empresa = {0}", IdEmpresa), "CC")
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "Cuenta"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiPanel.Buttons(0).Properties.Enabled = opc
        wuiPanel.Buttons(1).Properties.Enabled = Not opc
        wuiPanel.Buttons(2).Properties.Enabled = Not opc
        wuiPanel.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdTP.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceAplicada.Checked = False
        glueCC.EditValue = "-1"
    End Sub

    Private Sub ControlesObjeto()
        objeTP.IdEmpresa = IdEmpresa
        objeTP.IdTipoPrestamo = IIf(Val(teIdTP.EditValue) = 0, 0, Val(teIdTP.EditValue))
        objeTP.Descripcion = teDescripcion.Text
        objeTP.Activo = ceAplicada.Checked
        objeTP.CuentaContable = glueCC.EditValue
        objeTP.Uc = Usuario
        objeTP.Um = Usuario
    End Sub

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        End If
    End Function

    Private Sub wuiPanel_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiPanel.ButtonClick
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
                        objnTP.spTiposPrestamos(objeTP)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    CargarDatos()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfClasificacionPrestamos_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            Habilitar(True)
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            CargarDatos()

            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdTP.Text = gvDatos.GetFocusedRowCellValue("IdTipoPrestamo")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceAplicada.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta Contable")
        teDescripcion.Focus()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
