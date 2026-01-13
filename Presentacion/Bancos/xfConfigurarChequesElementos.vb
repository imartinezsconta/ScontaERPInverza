Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.ComponentModel
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Partial Public Class xfConfigurarChequesElementos
    Dim objnFG As New nFuncionesGenerales
    Dim objnCE As New nbcChequesElementos
    Dim objeCE As New ebcChequesElementos

    Public IdArchivo As Integer
    Public IdSeccion As Integer
    Public IdBanco As Integer
    Public IdCuenta As Integer


    Public Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdArchivo,
                                                    IdBanco,
                                                    IdCuenta,
                                                    IdSeccion, 
                                                    IdElemento,
                                                    Seccion,
                                                    Nombre, 
                                                    Descripcion,
                                                    Ancho,
                                                    Coalesce(Alto,0) As Alto,
                                                    [Posicion X],
                                                    [Posicion Y],
                                                    COALESCE([Tamaño Letra],0) AS [Tamaño Letra],
                                                    Visible,
                                                    Activo
                                            From bcChequesElementos Where IdArchivo = {0} 
                                            And id_empresa = {1} And IdBanco = {2} And IdCuenta = {3};", IdArchivo, IdEmpresa, IdBanco, IdCuenta), "Elementos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns("IdArchivo").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdBanco").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdCuenta").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdSeccion").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdElemento").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Seccion").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Nombre").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Descripcion").OptionsColumn.AllowEdit = True

        gvDatos.Columns("Ancho").OptionsColumn.AllowEdit = True
        riteAncho.Mask.MaskType = Mask.MaskType.Numeric
        riteAncho.DisplayFormat.FormatString = "n2"
        riteAncho.EditFormat.FormatString = "n2"
        gvDatos.Columns("Ancho").ColumnEdit = riteAncho

        gvDatos.Columns("Posicion X").OptionsColumn.AllowEdit = True
        ritePosicionX.Mask.MaskType = Mask.MaskType.Numeric
        ritePosicionX.DisplayFormat.FormatString = "n2"
        ritePosicionX.EditFormat.FormatString = "n2"
        gvDatos.Columns("Posicion X").ColumnEdit = ritePosicionX

        gvDatos.Columns("Posicion Y").OptionsColumn.AllowEdit = True
        ritePosicionY.Mask.MaskType = Mask.MaskType.Numeric
        ritePosicionY.DisplayFormat.FormatString = "n2"
        ritePosicionY.EditFormat.FormatString = "n2"
        gvDatos.Columns("Posicion Y").ColumnEdit = ritePosicionY

        gvDatos.Columns("Tamaño Letra").OptionsColumn.AllowEdit = True
        riteLetra.Mask.MaskType = Mask.MaskType.Numeric
        riteLetra.DisplayFormat.FormatString = "n2"
        riteLetra.EditFormat.FormatString = "n2"
        gvDatos.Columns("Tamaño Letra").ColumnEdit = riteLetra

        gvDatos.Columns("Visible").OptionsColumn.AllowEdit = True
        gvDatos.Columns("Activo").OptionsColumn.AllowEdit = True
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
    End Sub

    Private Sub xfConfigurarChequesElementos_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdSeccion,
                                                    IdBanco,
                                                    IdCuenta,
                                                    Nombre,
                                                    Alto,
                                                    Activo
                                             From bcChequesSeccion Where Activo = 1 And IdArchivo = {0} And id_empresa = {1}",
                                            IdArchivo, IdEmpresa), "Seccion")
        gluevSeccion.Columns.Clear()
        glueSeccion.Properties.DataSource = ds.Tables(0)
        glueSeccion.Properties.ValueMember = "IdSeccion"
        glueSeccion.Properties.DisplayMember = "Nombre"
        gluevSeccion.OptionsView.ColumnAutoWidth = False
        gluevSeccion.BestFitColumns()
        glueSeccion.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Guardar"
                    Try
                        For i = 0 To gvDatos.DataRowCount - 1
                            objeCE.IdEmpresa = IdEmpresa
                            objeCE.IdArchivo = gvDatos.GetRowCellValue(i, "IdArchivo")
                            objeCE.IdBanco = gvDatos.GetRowCellValue(i, "IdBanco")
                            objeCE.IdCuenta = gvDatos.GetRowCellValue(i, "IdCuenta")
                            objeCE.IdSeccion = gvDatos.GetRowCellValue(i, "IdSeccion")
                            objeCE.IdElemento = gvDatos.GetRowCellValue(i, "IdElemento")
                            objeCE.Seccion = gvDatos.GetRowCellValue(i, "Seccion")
                            objeCE.Nombre = gvDatos.GetRowCellValue(i, "Nombre")
                            objeCE.Descripcion = gvDatos.GetRowCellValue(i, "Descripcion")
                            objeCE.Ancho = gvDatos.GetRowCellValue(i, "Ancho")
                            objeCE.Alto = gvDatos.GetRowCellValue(i, "Alto")
                            objeCE.PosicionX = gvDatos.GetRowCellValue(i, "Posicion X")
                            objeCE.PosicionY = gvDatos.GetRowCellValue(i, "Posicion Y")
                            objeCE.Letra = gvDatos.GetRowCellValue(i, "Tamaño Letra")
                            objeCE.Visible = gvDatos.GetRowCellValue(i, "Visible")
                            objeCE.Activo = gvDatos.GetRowCellValue(i, "Activo")
                            objeCE.Uc = Usuario
                            objnCE.spbcChequesElementos(objeCE)
                        Next i
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarDatos()
                        Habilitar(True)
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_ShowingEditor(sender As Object, e As CancelEventArgs) Handles gvDatos.ShowingEditor
        Dim Vista As GridView = TryCast(sender, GridView)
        If Vista.GetRowCellValue(Vista.FocusedRowHandle, Vista.Columns("Descripcion")).ToString = "" Then
            e.Cancel = True
        End If
    End Sub

    Private Sub glueSeccion_Popup(sender As Object, e As EventArgs) Handles glueSeccion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
