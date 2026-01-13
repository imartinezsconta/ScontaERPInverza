Public Class xrBalanzaComprobacion
    Dim TotalDebe As Double = 0
    Dim SaldoInicial As Double = 0
    Dim TotalHaber As Double = 0
    Dim SaldoFinal As Double = 0
    Dim Nivel As Integer = 0

    Private Sub Detail_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Detail.BeforePrint
        If GetCurrentColumnValue("SaldoInicialCOR") = 0 And
            GetCurrentColumnValue("TotalDebe") = 0 And
            GetCurrentColumnValue("TotalHaber") = 0 And
            GetCurrentColumnValue("SaldoFinalCOR") = 0 Then
            e.Cancel = True
        End If

        If GetCurrentColumnValue("Transaccional") = False And GetCurrentColumnValue("Nivel") = 1 Then 'And Len(GetCurrentColumnValue("Cuenta")) = 1 Then
            If GetCurrentColumnValue("Naturaleza") = "D" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            Else
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            End If
            'If GetCurrentColumnValue("Cuenta") = "1" Or GetCurrentColumnValue("Cuenta") = "01" Then
            '    SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "2" Or GetCurrentColumnValue("Cuenta") = "02" Then
            '    SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "3" Or GetCurrentColumnValue("Cuenta") = "03" Then
            '    SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "4" Or GetCurrentColumnValue("Cuenta") = "04" Then
            '    SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "5" Or GetCurrentColumnValue("Cuenta") = "05" Then
            '    SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "6" Or GetCurrentColumnValue("Cuenta") = "06" Then
            '    SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "7" Or GetCurrentColumnValue("Cuenta") = "07" Then
            '    SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "8" Or GetCurrentColumnValue("Cuenta") = "08" Then
            '    SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "9" Or GetCurrentColumnValue("Cuenta") = "09" Then
            '    SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            'ElseIf GetCurrentColumnValue("Cuenta") = "10" Then
            '    SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            '    SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            'End If

            'SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            TotalDebe += GetCurrentColumnValue("TotalDebe")
            TotalHaber += GetCurrentColumnValue("TotalHaber")
            'SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
        End If
    End Sub

    Private Sub ReportFooter_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ReportFooter.BeforePrint
        If TipoReporteLibro = "Libro Mayor CA" Then
            XrLabel14.Text = "0.00"
            XrLabel17.Text = "0.00"
        Else
            XrLabel14.Text = SaldoInicial.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
            XrLabel17.Text = SaldoFinal.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
        End If

        XrLabel15.Text = TotalDebe.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
        XrLabel16.Text = TotalHaber.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))

    End Sub

    Private Sub XrTableCell2_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrTableCell2.BeforePrint
        If GetCurrentColumnValue("SaldoInicialCOR") = 0 Then
            XrTableCell2.Text = "0.00"
        Else
            XrTableCell2.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("SaldoInicialCOR") * 100) / 100)
        End If
    End Sub

    Private Sub XrTableCell6_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrTableCell6.BeforePrint
        If GetCurrentColumnValue("TotalDebe") = 0 Then
            XrTableCell6.Text = "0.00"
        Else
            XrTableCell6.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("TotalDebe") * 100) / 100)
        End If
    End Sub

    Private Sub XrTableCell3_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrTableCell3.BeforePrint
        If GetCurrentColumnValue("TotalHaber") = 0 Then
            XrTableCell3.Text = "0.00"
        Else
            XrTableCell3.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("TotalHaber") * 100) / 100)
        End If
    End Sub

    Private Sub XrTableCell4_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrTableCell4.BeforePrint
        If GetCurrentColumnValue("SaldoFinalCOR") = 0 Then
            XrTableCell4.Text = "0.00"
        Else
            XrTableCell4.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("SaldoFinalCOR") * 100) / 100)
        End If
    End Sub
End Class