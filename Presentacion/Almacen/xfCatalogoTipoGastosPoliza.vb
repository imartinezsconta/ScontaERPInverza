Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio

Public Class xfCatalogoTipoGastosPoliza

    Dim objnFG As New nFuncionesGenerales
    Dim objeTipoGastosPoliza As New eCatTipoGastosPoliza
    Dim objnTipoGastosPoliza As New nCatTipoGastosPoliza
    Dim Opcion As String

#Region "ContarRegistros"
    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Count(Id) As Registros From ciTipoGastosPoliza Where id_empresa = {0}", IdEmpresa), "TipoGastosPoliza")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function
#End Region

#Region "Cargar Datos"
    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select id_empresa,Id,Descripcion,Activo,[Tipo Gasto],uc,um,fc,fm From ciTipoGastosPoliza Where  id_empresa = {0} Order By Id ", IdEmpresa), "TipoGastosPoliza")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("Id").Width = 50
        gvDatos.Columns.Item("Descripcion").Width = 100
        gvDatos.Columns.Item("Activo").Width = 60
        gvDatos.Columns.Item("Tipo Gasto").Width = 120
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
        gcDatos.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
    End Sub
#End Region

#Region "Limpiar"
    Private Sub Limpiar()
        tDescripcion.Text = String.Empty
        ceActiva.Checked = False
        Opcion = String.Empty
        tId.EditValue = 0
        cbTipoGasto.Text = String.Empty
    End Sub
#End Region

#Region "Habilitar"
    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub
#End Region

#Region "Validar"
    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo descripcion no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf cbTipoGasto.Text = "" Or cbTipoGasto.Text = String.Empty Then
            Validar = False
            MsgBox("Debe seleccionar la agrupación a la que pertenece este tipo de gasto para poder continuar", vbOKOnly, "Advertencia")
            cbTipoGasto.Select()
        End If
    End Function
#End Region

#Region "ControlesObjeto"
    Private Sub ControlesObjeto()
        objeTipoGastosPoliza.id_empresa = IdEmpresa
        objeTipoGastosPoliza.Id = Val(tId.EditValue)
        objeTipoGastosPoliza.Descripcion = tDescripcion.Text
        objeTipoGastosPoliza.Activo = ceActiva.Checked
        objeTipoGastosPoliza.TipoGasto = cbTipoGasto.Text
        objeTipoGastosPoliza.Uc = Usuario
        objeTipoGastosPoliza.Um = Usuario
    End Sub

#End Region

#Region "Load"
    Private Sub xfCatalogoTipoGastosPoliza_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        tEmpresa.EditValue = IdEmpresa
        tRS.Text = RazonSocial
        tId.EditValue = 0
        CargarDatos()
        Habilitar(True)
    End Sub

#End Region

#Region "wuiBotones"

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    CargarDatos()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    tDescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tId.Text = Val(tId.EditValue)
                    ceActiva.Checked = True
                    Opcion = "Crear"
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objnTipoGastosPoliza.abCatTipoGastosPoliza(objeTipoGastosPoliza)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        Opcion = String.Empty
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    Opcion = String.Empty
                    ceActiva.Checked = False
                Case "Regresar"
                    Close()
            End Select

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "gcDatos_DoubleClick"
    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        tId.Text = gvDatos.GetFocusedRowCellValue("Id")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceActiva.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        cbTipoGasto.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Tipo Gasto")), "", gvDatos.GetFocusedRowCellValue("Tipo Gasto"))
        tDescripcion.Focus()
        'wuiBotones.Buttons(1).Properties.Enabled = False
        Opcion = "Actualizar"
    End Sub
#End Region
End Class