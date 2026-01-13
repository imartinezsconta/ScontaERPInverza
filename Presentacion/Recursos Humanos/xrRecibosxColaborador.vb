Imports System.Drawing.Printing
Imports DevExpress.XtraReports.UI

Public Class xrRecibosxColaborador
    Private Sub xrDetallePrestamos_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrDetallePrestamos.BeforePrint

        CType((CType(sender, XRSubreport)).ReportSource, xrDetallePrestamosxPlanilla).FilterString =
       "IdEmpleado = " & Convert.ToInt32(GetCurrentColumnValue("IdEmpleado"))
    End Sub

    Private Sub xrRecibosxColaborador_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Me.BeforePrint
        If GetCurrentColumnValue("Moneda") = "C$" Then
            XrTableCell24.Visible = False
            XrTableCell25.Visible = False
            XrLabel12.Visible = False
            XrLabel13.Visible = False
            XrLabel14.Visible = False
        Else
            XrTableCell24.Visible = True
            XrTableCell25.Visible = True
            XrLabel12.Visible = True
            XrLabel13.Visible = True
            XrLabel14.Visible = True
        End If
    End Sub
End Class