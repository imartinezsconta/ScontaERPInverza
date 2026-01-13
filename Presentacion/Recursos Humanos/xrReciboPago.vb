Imports DevExpress.XtraReports.UI

Public Class xrReciboPago

    Private Sub XrSubreport1_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrSubreport1.BeforePrint
        CType((CType(sender, XRSubreport)).ReportSource, xrIngresos).FilterString = _
        "IdNomina = " & Convert.ToInt32(GetCurrentColumnValue("IdNomina")) & _
        "And Numero = " & Convert.ToInt32(GetCurrentColumnValue("Numero")) & _
        "And Comprobante = " & Convert.ToInt32(GetCurrentColumnValue("Comprobante"))
    End Sub

    Private Sub XrSubreport2_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrSubreport2.BeforePrint
        CType((CType(sender, XRSubreport)).ReportSource, xrDeducciones).FilterString = _
        "IdNomina = " & Convert.ToInt32(GetCurrentColumnValue("IdNomina")) & _
        "And Numero = " & Convert.ToInt32(GetCurrentColumnValue("Numero")) & _
        "And Comprobante = " & Convert.ToInt32(GetCurrentColumnValue("Comprobante"))
    End Sub
End Class