Public Class xfInputBox

    Private Sub sbAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbAceptar.Click
        Try
            VerificaciondeAcceso = tContraseña.Text
            Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfInputBox_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            tContraseña.Text = String.Empty
            tContraseña.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class