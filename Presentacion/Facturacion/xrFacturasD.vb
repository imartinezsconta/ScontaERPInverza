Public Class xrFacturasD
    Private Sub xrsrFacturasDetalleD_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrsrFacturasDetalle.BeforePrint
        CType((CType(sender, DevExpress.XtraReports.UI.XRSubreport)).ReportSource, xrFacturasDetalleD).FilterString =
        "IdFactura = " & Convert.ToInt32(GetCurrentColumnValue("IdFactura")) '&
        '"And IdServicio = '" & GetCurrentColumnValue("IdServicio") & "'" &
        '"And Indice = " & Convert.ToInt32(GetCurrentColumnValue("Indice"))
    End Sub

    Private Sub ghFactura_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ghFactura.BeforePrint
        If GetCurrentColumnValue("Tipo Factura") = "Contado" Then
            xrckContado.Checked = True
            xrckEfectivo.Checked = False
            xrckTramiteCk.Checked = False
            xrckCredito.Checked = False
        ElseIf GetCurrentColumnValue("Tipo Factura") = "Efectivo" Then
            xrckContado.Checked = False
            xrckEfectivo.Checked = True
            xrckTramiteCk.Checked = False
            xrckCredito.Checked = False
        ElseIf GetCurrentColumnValue("Tipo Factura") = "Trámite CK" Then
            xrckContado.Checked = False
            xrckEfectivo.Checked = False
            xrckTramiteCk.Checked = True
            xrckCredito.Checked = False
        Else
            xrckContado.Checked = False
            xrckEfectivo.Checked = False
            xrckTramiteCk.Checked = False
            xrckCredito.Checked = True
        End If

    End Sub
End Class