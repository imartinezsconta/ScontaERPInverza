Imports Negocio

Public Class xfAplicarDesaplicarCM
    Dim objnAC As New nAsientos
    Public Etiqueta As String

    Private Sub sbFinalizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbFinalizar.Click
        Dim Fecha As String
        Dim Comprobantes As Integer = 0

        Fecha = Format(Year(deFecha.EditValue), "0000") & "/" & Format(Month(deFecha.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")
        tEmpresa.Text = IdEmpresa
        If sbFinalizar.Text = "Aplicar Cierre" Then
            Try
                objnAC.AplicarCierreMensual(tEmpresa.Text, Fecha, Comprobantes)
                tComprobantes.Text = Comprobantes
                acMensajes.Show(Me, "Nuevo Mensaje", "Cierre Mensual ejectuado con éxito, a partir de este momento no se podrán modificar los Asientos grabados en este período, a menos que desaplique dicho mes")
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
        Else
            Try
                objnAC.DesaplicarCierreMensual(tEmpresa.Text, Fecha, Comprobantes)
                tComprobantes.Text = Comprobantes
                acMensajes.Show(Me, "Nuevo Mensaje", "Apertura de Mes realizada con éxito")
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
        End If
    End Sub

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfAplicarDesaplicarCM_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        deFecha.EditValue = Now
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        sbFinalizar.Text = EtiquetaCierre
    End Sub

    Private Sub deFecha_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles deFecha.EditValueChanged
        tPeriodo.Text = Format(Year(deFecha.EditValue), "0000") & "-" & Format(Month(deFecha.EditValue), "00")
    End Sub

End Class