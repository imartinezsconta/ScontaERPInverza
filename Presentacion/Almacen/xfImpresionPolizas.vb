

Imports DevExpress.XtraReports.UI

Public Class xfImpresionPolizas


    Private Sub xrsrTipoGPolizaMonto_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs)

        ' CType((CType(sender, XRSubreport)).ReportSource, xfTipoGastosPolizaMonto).FilterString =
        '"NumeroPoliza = " & Convert.ToInt32(GetCurrentColumnValue("NumeroPoliza"))



    End Sub
End Class