Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCargaProductosSinExistencia
    Dim objnFG As New nFuncionesGenerales

    Private Sub ActualizarAP()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select * From ciValidacionProductosSinExistencia Where id_empresa = {0}", IdEmpresa), "PSE")
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.OptionsSelection.MultiSelect = True
            gvRegistros.OptionsClipboard.PasteMode = DevExpress.Export.PasteMode.Append
            gvRegistros.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfCargaProductosSinExistencia_Load(sender As Object, e As EventArgs) Handles Me.Load
        ActualizarAP()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
