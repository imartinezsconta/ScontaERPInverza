Imports Negocio

Public Class xfCambiarFechaAsiento
    Dim objnAC As New nAsientos
    Dim objnFG As New nFuncionesGenerales

    Private Function Validar() As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select TipoAsiento,TipoDocumento From cAsientoMaestro 
                                             Where id_empresa = {0} And IdAsiento = '{1}';", IdEmpresa, tIdAsiento.EditValue), "Origen")
        Validar = True
        If tEmpresa.Text = vbNullString Then
            Validar = False
            MessageBox.Show(Me, "Por favor verifique que aparezca el Id de la Empresa", "Advertencia", MessageBoxButtons.OK)
            ceMoneda.Select()
        ElseIf tIdAsiento.Text = vbNullString Then
            Validar = False
            MessageBox.Show(Me, "Por favor verifique que aparezca el Id del Asiento Original", "Advertencia", MessageBoxButtons.OK)
            ceMoneda.Select()
        ElseIf deFechaActual.Text = vbNullString Then
            Validar = False
            MessageBox.Show(Me, "La fecha actual del Asiento debe ser diferente de vacío, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            ceMoneda.Select()
        ElseIf Microsoft.VisualBasic.Left(deFecha.EditValue, 10) = deFechaActual.EditValue Then
            Validar = False
            MessageBox.Show(Me, "La fecha de cambio no puede ser la misma que la fecha original, por favor corrija", "Advertencia", MessageBoxButtons.OK)
            deFecha.Select()
        ElseIf tIdNAsiento.Text <> "Esperando..." Then
            Validar = False
            MessageBox.Show(Me, "Este asiento ya ha sido modificado, por favor verifique", "Advertencia", MessageBoxButtons.OK)
            ceMoneda.Select()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MessageBox.Show(Me, "El Mes correspondiente a la Nueva Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", "Advertencia", MessageBoxButtons.OK)
            deFecha.Select()
        ElseIf MesCerrado(Year(deFechaActual.EditValue), Month(deFechaactual.EditValue)) Then
            Validar = False
            MessageBox.Show(Me, "El Mes correspondiente a la Fecha Original de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", "Advertencia", MessageBoxButtons.OK)
            deFechaActual.Select()
        ElseIf ds.Tables(0).Rows(0).Item(0) <> 1 And ds.Tables(0).Rows(0).Item(0) <> 2 And ds.Tables(0).Rows(0).Item(0) <> 4 Then
            Validar = False
            MessageBox.Show(Me, "El Tipo de Asiento no es originado en Contabilidad, por favor verifique ya si pertenece a otro módulo no se le debe permitir hacer cambio de Fecha", "Advertencia", MessageBoxButtons.OK)
            tIdAsiento.Select()
        ElseIf ds.Tables(0).Rows(0).Item(1) <> 1 Then
            Validar = False
            MessageBox.Show(Me, "El Tipo de Documento no es originado en Contabilidad, por favor verifique ya si pertenece a otro módulo no se le debe permitir hacer cambio de Fecha", "Advertencia", MessageBoxButtons.OK)
            tIdAsiento.Select()
        End If
    End Function

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Dim sFecha As String = String.Format("{0}/{1}/{2}", Year(deFecha.EditValue), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        Try
            If Validar() Then
                objnAC.CambiarFechaAsiento(IdEmpresa, tIdAsiento.Text, tIdNAsiento.Text, sFecha, ceMoneda.Checked)
                MsgBox("Operación Realizada con Éxito, por favor tome nota del nuevo Id del Asiento para localizarlo", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class