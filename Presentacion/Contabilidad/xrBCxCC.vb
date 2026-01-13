Imports System.Drawing.Printing

Public Class xrBCxCC
    Dim TotalDebe As Double = 0
    Dim SaldoInicial As Double = 0
    Dim TotalHaber As Double = 0
    Dim SaldoFinal As Double = 0

    Dim IdCC As Integer
    Dim Contador As Integer = 0

    Dim gdTotalDebe As Double = 0
    Dim gdSaldoInicial As Double = 0
    Dim gdTotalHaber As Double = 0
    Dim gdSaldoFinal As Double = 0

    Dim Nivel As Integer = 0

    Private Sub Detail_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Detail.BeforePrint
        If GetCurrentColumnValue("SaldoInicialCOR") = 0 And
            GetCurrentColumnValue("TotalDebe") = 0 And
            GetCurrentColumnValue("TotalHaber") = 0 And
            GetCurrentColumnValue("SaldoFinalCOR") = 0 Then
            e.Cancel = True
        End If

        If Contador = 0 Then
            IdCC = GetCurrentColumnValue("IdCC")
            Contador += 1
        End If

        If IdCC <> GetCurrentColumnValue("IdCC") Then
            IdCC = GetCurrentColumnValue("IdCC")
            gdTotalDebe = 0
            gdSaldoInicial = 0
            gdTotalHaber = 0
            gdSaldoFinal = 0
        End If

        If GetCurrentColumnValue("Transaccional") = False And GetCurrentColumnValue("Nivel") = 1 Then 'And Len(GetCurrentColumnValue("Cuenta")) = 1 Then
            If GetCurrentColumnValue("Cuenta") = "1" Or GetCurrentColumnValue("Cuenta") = "01" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "2" Or GetCurrentColumnValue("Cuenta") = "02" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "3" Or GetCurrentColumnValue("Cuenta") = "03" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "4" Or GetCurrentColumnValue("Cuenta") = "04" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "5" Or GetCurrentColumnValue("Cuenta") = "05" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "6" Or GetCurrentColumnValue("Cuenta") = "06" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "7" Or GetCurrentColumnValue("Cuenta") = "07" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "8" Or GetCurrentColumnValue("Cuenta") = "08" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "9" Or GetCurrentColumnValue("Cuenta") = "09" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "10" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
                gdSaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                gdSaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            End If

            'SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            TotalDebe += GetCurrentColumnValue("TotalDebe")
            TotalHaber += GetCurrentColumnValue("TotalHaber")
            gdTotalDebe += GetCurrentColumnValue("TotalDebe")
            gdTotalHaber += GetCurrentColumnValue("TotalHaber")
            'SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
        End If
    End Sub

    Private Sub ReportFooter_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ReportFooter.BeforePrint
        rSaldoInicial.Text = SaldoInicial.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
        rSaldoFinal.Text = SaldoFinal.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))

        rDebe.Text = TotalDebe.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
        rHaber.Text = TotalHaber.ToString("N2", Globalization.CultureInfo.CreateSpecificCulture("es-MX"))
    End Sub

    Private Sub dSaldoInicial_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dSaldoInicial.BeforePrint
        If GetCurrentColumnValue("SaldoInicialCOR") = 0 Then
            dSaldoInicial.Text = "0.00"
        Else
            dSaldoInicial.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("SaldoInicialCOR") * 100) / 100)
        End If
    End Sub

    Private Sub dDebe_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dDebe.BeforePrint
        If GetCurrentColumnValue("TotalDebe") = 0 Then
            dDebe.Text = "0.00"
        Else
            dDebe.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("TotalDebe") * 100) / 100)
        End If
    End Sub

    Private Sub dHaber_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dHaber.BeforePrint
        If GetCurrentColumnValue("TotalHaber") = 0 Then
            dHaber.Text = "0.00"
        Else
            dHaber.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("TotalHaber") * 100) / 100)
        End If
    End Sub

    Private Sub dSaldoFinal_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles dSaldoFinal.BeforePrint
        If GetCurrentColumnValue("SaldoFinalCOR") = 0 Then
            dSaldoFinal.Text = "0.00"
        Else
            dSaldoFinal.Text = String.Format("{0:n2}", Math.Truncate(GetCurrentColumnValue("SaldoFinalCOR") * 100) / 100)
        End If
    End Sub

    Private Sub gSaldoInicial_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles gSaldoInicial.BeforePrint
        If gdSaldoInicial = 0 Then
            gSaldoInicial.Text = "0.00"
        Else
            gSaldoInicial.Text = String.Format("{0:n2}", Math.Truncate(gdSaldoInicial * 100) / 100)
        End If
    End Sub

    Private Sub gSaldoFinal_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles gSaldoFinal.BeforePrint
        If gdSaldoFinal = 0 Then
            gSaldoFinal.Text = "0.00"
        Else
            gSaldoFinal.Text = String.Format("{0:n2}", Math.Truncate(gdSaldoFinal * 100) / 100)
        End If
    End Sub

    Private Sub gHaber_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles gHaber.BeforePrint
        If gdTotalHaber = 0 Then
            gHaber.Text = "0.00"
        Else
            gHaber.Text = String.Format("{0:n2}", Math.Truncate(gdTotalHaber * 100) / 100)
        End If
    End Sub

    Private Sub gDebe_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles gDebe.BeforePrint
        If gdTotalDebe = 0 Then
            gDebe.Text = "0.00"
        Else
            gDebe.Text = String.Format("{0:n2}", Math.Truncate(gdTotalDebe * 100) / 100)
        End If
    End Sub
End Class