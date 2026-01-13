Imports DevExpress
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Data
Imports DevExpress.XtraEditors

Public Class xfConfigurarER
    Dim objnFG As New nFuncionesGenerales
    'Dim ritglueCatalogo As New XtraEditors.Repository.RepositoryItemGridLookUpEdit

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Id,
                                                    Rotulo,
                                                    Orden,
                                                    Cuenta,
                                                    Formula,
                                                    Ingreso,
                                                    [Cuenta Detalle],
                                                    [Complemento Formula],
                                                    [Complemento Aritmetico],
                                                    COALESCE([Formula ER],'0') As [Formula ER]
                                            From cER 
                                            Where id_empresa = {0} 
                                            Order By Orden,Cuenta;", IdEmpresa), "CER")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        ritOrden.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        ritOrden.Mask.EditMask = "n0"
        ritCuenta.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        ritCuenta.Mask.EditMask = "n0"
        ritFormula.Mask.MaskType = XtraEditors.Mask.MaskType.RegEx
        ritFormula.Mask.EditMask = "(Saldo)?|\d{1,5}([+-])?" &
                                    "\d{1,5}([+-])?" & "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?" &
                                    "(\d{1,5}([+-])?)?"

        gvRegistros.Columns("Id").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Cuenta").ColumnEdit = ritglueCatalogo
        gvRegistros.Columns("Orden").ColumnEdit = ritOrden
        gvRegistros.Columns("Formula").ColumnEdit = ritFormula
        gvRegistros.BestFitColumns()
    End Sub

    Public Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet
            ds = Nothing
            ds = objnFG.Consultas(String.Format("Select IdTipoCuenta,Descripcion,SF,ER From mseTipoCuentaContable /*Where id_empresa = {0} And Nivel = 1 Order By Cuenta*/", IdEmpresa), "CatalogoTCC")
            If ds.Tables(0).Rows.Count > 0 Then
                ritglueCatalogo.View.Columns.Clear()
                ritglueCatalogo.DataSource = ds.Tables(0)
                ritglueCatalogo.ValueMember = "IdTipoCuenta"
                ritglueCatalogo.DisplayMember = "Descripcion"
                ritgluevCatalogo.OptionsView.ColumnAutoWidth = False
                ritgluevCatalogo.BestFitColumns()
                ritglueCatalogo.BestFitMode = BestFitMode.BestFitResizePopup
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfConfigurarSF_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarAuxiliares()
        CargarDatos()

        With Me.ritglueCatalogo
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub gvRegistros_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvRegistros.RowUpdated
        Try
            objnFG.EjecutarComando(String.Format("Execute spConfiguraER {0},{1},'{2}','{3}','{4}','{5}',{6},'{7}',{8},'{9}','{10}',{11}",
                                                IdEmpresa, gvRegistros.GetFocusedRowCellValue("Id"), gvRegistros.GetFocusedRowCellValue("Rotulo"),
                                                gvRegistros.GetFocusedRowCellValue("Orden"), gvRegistros.GetFocusedRowCellValue("Cuenta"),
                                                gvRegistros.GetFocusedRowCellValue("Formula"), gvRegistros.GetFocusedRowCellValue("Ingreso"),
                                                gvRegistros.GetFocusedRowCellValue("Cuenta Detalle"), gvRegistros.GetFocusedRowCellValue("Complemento Formula"),
                                                gvRegistros.GetFocusedRowCellValue("Complemento Aritmetico"), Usuario,
                                                gvRegistros.GetFocusedRowCellValue("Formula ER")))
            MsgBox("Operación Realizada con Exito", vbInformation + vbOKOnly, "Felicidades")
            CargarAuxiliares()
            CargarDatos()
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            Exit Sub
        End Try
    End Sub

    Private Sub gvRegistros_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvRegistros.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)

        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Id"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Rotulo"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Orden"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cuenta"), "-1")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Formula"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Ingreso"), False)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cuenta Detalle"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Complemento Formula"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Complemento Aritmetico"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Formula ER"), False)
    End Sub

    Private Sub gvRegistros_RowDeleted(sender As Object, e As RowDeletedEventArgs) Handles gvRegistros.RowDeleted
        Try
            objnFG.EjecutarComando(String.Format("Delete From cER Where id_empresa = {0} And Id = {1}",
                                                IdEmpresa, e.Row("Id")))
            MsgBox("Usted ha eliminado el Registro con Exito", vbInformation + vbOKOnly, "Felicidades")
            CargarAuxiliares()
            CargarDatos()
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            Exit Sub
        End Try
    End Sub
End Class