Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfConfigurarPlantillaFacturaSeccion
    Dim objnFG As New nFuncionesGenerales
    Dim objnRSC As New nfaPlantillaSeccionClientes
    Dim objeRSC As New efaPlantillaSeccionClientes
    Public IdArchivo As Integer

    Public Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select IdArchivo,
                                                    IdSeccion, 
                                                    Nombre, 
                                                    Alto, 
                                                    Activo
                                            from faReporteFacturaSeccion Where IdArchivo = {0} And id_empresa = {1};", IdArchivo, IdEmpresa), "Seccion")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns("IdArchivo").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdSeccion").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Nombre").OptionsColumn.AllowEdit = False

        riteAlto.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        riteAlto.DisplayFormat.FormatString = "n2"
        riteAlto.EditFormat.FormatString = "n2"

        gvDatos.Columns("Alto").OptionsColumn.AllowEdit = True
        gvDatos.Columns("Alto").ColumnEdit = riteAlto

        gvDatos.Columns("Activo").OptionsColumn.AllowEdit = True
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
    End Sub

    Private Sub xfConfigurarPlantillaFacturaSeccion_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Guardar"
                    Try
                        For i = 0 To gvDatos.DataRowCount - 1
                            objeRSC.IdEmpresa = IdEmpresa
                            objeRSC.IdArchivo = gvDatos.GetRowCellValue(i, "IdArchivo")
                            objeRSC.IdSeccion = gvDatos.GetRowCellValue(i, "IdSeccion")
                            objeRSC.Nombre = gvDatos.GetRowCellValue(i, "Nombre")
                            objeRSC.Alto = gvDatos.GetRowCellValue(i, "Alto")
                            objeRSC.Activo = gvDatos.GetRowCellValue(i, "Activo")
                            objeRSC.Uc = Usuario
                            objnRSC.spfaPlantillaSeccionClientes(objeRSC)
                        Next i
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarDatos()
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
End Class
