Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xffaAprobarCotizacion
    Dim objnFG As New nFuncionesGenerales

    Dim Fi As String
    Dim Ff As String

    Private Sub xffaAprobarCotizacion_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ModuloAccesado = 6
    End Sub

    Private Sub SbSalir_Click(ByVal sender As Object, ByVal e As EventArgs)
        Close()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Select Case tag
                Case "Aprobar"
                    Dim ds As New DataSet

                    If deFA.EditValue > deFV.EditValue Then
                        MsgBox("No puede aprobar esta cotización porque la fecha es mayor a la fecha de vencimiento, por favor corrija", vbOKOnly, "Advertencia")
                        Exit Sub
                    ElseIf deFA.EditValue < deFC.EditValue Then
                        MsgBox("No puede aprobar esta cotización porque la fecha de aprobación es menor a la fecha de creación", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    objnFG.EjecutarComando(String.Format("
                        Update faCotizacion
                        Set
                            Aprobada = 1,
                            [Aprobada Por] = '{1}',
                            [Fecha Aprobacion] = '{2}'
                        Where id_empresa = {0} And IdCotizacion = '{3}';",
                       IdEmpresa,
                       Usuario,
                       Format(deFA.EditValue, "yyyy/MM/dd"),
                       teIdC.EditValue))
                    MsgBox("Operación Realizada con éxito", vbOKOnly, "Advertencia")
                    Close()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception

        End Try
    End Sub
End Class