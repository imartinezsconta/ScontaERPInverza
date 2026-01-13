
Public Class xrLibroDiario
    Dim TotalDebe As Double = 0
    Dim TotalHaber As Double = 0

    Private Sub Detail_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Detail.BeforePrint
        'If GetCurrentColumnValue("Transaccional") = True Then
        '    TotalDebe += GetCurrentColumnValue("TotalDebe")
        '    TotalHaber += GetCurrentColumnValue("TotalHaber")
        'End If

        If GetCurrentColumnValue("TotalDebe") = 0 And GetCurrentColumnValue("TotalHaber") = 0 Then
            e.Cancel = True
        End If

        If GetCurrentColumnValue("Transaccional") = False And Len(GetCurrentColumnValue("Cuenta")) = 1 Then
            TotalDebe += GetCurrentColumnValue("TotalDebe")
            TotalHaber += GetCurrentColumnValue("TotalHaber")
        End If
    End Sub

    Private Sub ReportFooter_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ReportFooter.BeforePrint
        XrLabel15.Text = TotalDebe.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
        XrLabel16.Text = TotalHaber.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
    End Sub
End Class