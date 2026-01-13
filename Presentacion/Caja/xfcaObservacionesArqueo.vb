Imports DevExpress.Utils
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfcaObservacionesArqueo
    Dim objnFG As New nFuncionesGenerales
    Dim objnAC As New nAsientos

    Private Sub xfcaObservacionesArqueo_Load(sender As Object, e As EventArgs) Handles Me.Load
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        'ModuloAccesado = 3
        'CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        'deFI.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Guardar"
                    Try
                        objnFG.EjecutarComando(String.Format("
                                                                Update caArqueoCaja
                                                                Set
                                                                    Observaciones = '{0}'
                                                                Where id_empresa = {1} And IdArqueo = {2} And IdCaja = {3}", teObservaciones.Text, IdEmpresa, teIdArqueo.EditValue, teIdCaja.EditValue))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Advertencia")
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
