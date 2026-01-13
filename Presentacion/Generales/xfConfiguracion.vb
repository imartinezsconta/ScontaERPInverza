Imports DevExpress
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfConfiguracion
    Dim objnFG As New nFuncionesGenerales
    Dim objeConf As New e_cConfiguracion
    Dim objnConf As New nConfiguracion

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select id_empresa,
                                                    Id,
                                                    Descripcion,
                                                    Cuenta,
                                                    Afectacion,
                                                    Activa,
                                                    [Reportes Fiscales]
                                            From mseConfiguracion 
                                            Where id_empresa = {0}", IdEmpresa), "Conf")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.Columns("id_empresa").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Id").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Cuenta").OptionsColumn.AllowEdit = True
        gvRegistros.Columns("Afectacion").OptionsColumn.AllowEdit = True
        gvRegistros.Columns("Activa").OptionsColumn.AllowEdit = False
        gvRegistros.Columns("Reportes Fiscales").OptionsColumn.AllowEdit = True
        gvRegistros.OptionsView.ColumnAutoWidth = False
        gvRegistros.BestFitColumns()
    End Sub

    Private Sub xfConfiguracion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        'Me.Text = Me.Text & " Empresa: " & IdEmpresa & " - " & RazonSocial
    End Sub

    Private Sub gvRegistros_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvRegistros.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvRegistros_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvRegistros.RowUpdated
        objeConf.IdEmpresa = gvRegistros.GetFocusedRowCellValue("id_empresa")
        objeConf.Id = gvRegistros.GetFocusedRowCellValue("Id")
        objeConf.Descripcion = gvRegistros.GetFocusedRowCellValue("Descripcion")
        objeConf.Cuenta = gvRegistros.GetFocusedRowCellValue("Cuenta")
        objeConf.Afectacion = gvRegistros.GetFocusedRowCellValue("Afectacion")
        objeConf.Activa = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Activa")), False, gvRegistros.GetFocusedRowCellValue("Activa"))
        objeConf.ReportesFiscales = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Reportes Fiscales")), False, gvRegistros.GetFocusedRowCellValue("Reportes Fiscales"))
        objeConf.Uc = Usuario
        objeConf.Um = Usuario
        Try
            objnConf.acConfiguracion(objeConf)
            CargarDatos()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvRegistros.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Dim Cuenta As GridColumn = Vista.Columns("Cuenta")
        'Dim CuentaHaber As GridColumn = Vista.Columns("Cuenta Haber")

        'Dim vNameGroup As String = CType(Vista.GetRowCellValue(e.RowHandle, NameGroup), String)
        'If Vista.GetRowCellValue(e.RowHandle, CuentaDebe) = vbNullString And Vista.GetRowCellValue(e.RowHandle, CuentaHaber) = vbNullString Then
        If Vista.GetRowCellValue(e.RowHandle, Cuenta) = vbNullString Then
            e.Valid = False
            Vista.SetColumnError(Cuenta, "El Campo Cuenta no puede ser vacío, elija el valor que corresponde")
        End If
    End Sub

End Class