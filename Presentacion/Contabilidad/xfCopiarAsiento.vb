Imports Negocio

Public Class xfCopiarAsiento
    Dim objnAC As New nAsientos
    Dim objnFG As New nFuncionesGenerales

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfCopiarAsiento_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        deFecha.EditValue = String.Format(Now, "dd/MM/yyyy")
        deFecha.Select()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        'tIdAsiento.Text = "Esperando..."
    End Sub

    Private Sub sbGenerar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbGenerar.Click
        Dim AsientoNuevo As String = ""
        Dim Fecha As String = String.Format("{0}/{1}/{2}", Convert.ToString(Year(deFecha.EditValue)), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

        Try
            If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            objnAC.spCopiarAsiento(IdEmpresa, tIdAsiento.Text, AsientoNuevo, Fecha, Usuario, ceMoneda.Checked)
            MsgBox("Operación Realizada con Exito", MsgBoxStyle.OkOnly, "Felicidades")
            teAsientoNuevo.Text = AsientoNuevo
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class