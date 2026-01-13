Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.ComponentModel
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Partial Public Class xfConfigurarROCElementos
    Dim objnFG As New nFuncionesGenerales
    Dim objnRE As New ncaPlantillaROCElementos
    Dim objeRE As New ecaPlantillaROCElementos
    Public IdArchivo As Integer
    Public IdSeccion As Integer


    Public Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdArchivo,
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
                                            From caPlantillaROCElementos Where IdArchivo = {0} 
                                            And id_empresa = {1};", IdArchivo, IdEmpresa), "Elementos")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns("IdArchivo").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdSeccion").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdElemento").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Seccion").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Nombre").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Descripcion").OptionsColumn.AllowEdit = True

        gvDatos.Columns("Ancho").OptionsColumn.AllowEdit = True
        riteAncho.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        riteAncho.DisplayFormat.FormatString = "n2"
        riteAncho.EditFormat.FormatString = "n2"
        gvDatos.Columns("Ancho").ColumnEdit = riteAncho

        gvDatos.Columns("Alto").OptionsColumn.AllowEdit = True
        riteAncho.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        riteAncho.DisplayFormat.FormatString = "n2"
        riteAncho.EditFormat.FormatString = "n2"
        gvDatos.Columns("Alto").ColumnEdit = riteAlto

        gvDatos.Columns("Posicion X").OptionsColumn.AllowEdit = True
        ritePosicionX.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        ritePosicionX.DisplayFormat.FormatString = "n2"
        ritePosicionX.EditFormat.FormatString = "n2"
        gvDatos.Columns("Posicion X").ColumnEdit = ritePosicionX

        gvDatos.Columns("Posicion Y").OptionsColumn.AllowEdit = True
        ritePosicionY.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        ritePosicionY.DisplayFormat.FormatString = "n2"
        ritePosicionY.EditFormat.FormatString = "n2"
        gvDatos.Columns("Posicion Y").ColumnEdit = ritePosicionY

        gvDatos.Columns("Tamaño Letra").OptionsColumn.AllowEdit = True
        riteLetra.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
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

    Private Sub xfConfigurarROCElementos_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueSeccion.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdSeccion,
                                                    Nombre,
                                                    Alto,
                                                    Activo
                                             From caPlantillaROCSeccion 
                                            Where Activo = 1 And IdArchivo = {0} 
                                            And id_empresa = {1};",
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
                            objeRE.IdEmpresa = IdEmpresa
                            objeRE.IdArchivo = gvDatos.GetRowCellValue(i, "IdArchivo")
                            objeRE.IdSeccion = gvDatos.GetRowCellValue(i, "IdSeccion")
                            objeRE.IdElemento = gvDatos.GetRowCellValue(i, "IdElemento")
                            objeRE.Seccion = gvDatos.GetRowCellValue(i, "Seccion")
                            objeRE.Nombre = gvDatos.GetRowCellValue(i, "Nombre")
                            objeRE.Descripcion = gvDatos.GetRowCellValue(i, "Descripcion")
                            objeRE.Ancho = gvDatos.GetRowCellValue(i, "Ancho")
                            objeRE.Alto = gvDatos.GetRowCellValue(i, "Alto")
                            objeRE.PosicionX = gvDatos.GetRowCellValue(i, "Posicion X")
                            objeRE.PosicionY = gvDatos.GetRowCellValue(i, "Posicion Y")
                            objeRE.Letra = gvDatos.GetRowCellValue(i, "Tamaño Letra")
                            objeRE.Visible = gvDatos.GetRowCellValue(i, "Visible")
                            objeRE.Activo = gvDatos.GetRowCellValue(i, "Activo")
                            objeRE.Uc = Usuario
                            objnRE.spcaPlantillaROCElementos(objeRE)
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
