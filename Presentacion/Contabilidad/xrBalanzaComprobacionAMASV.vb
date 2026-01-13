Imports System.Drawing.Printing

Public Class xrBalanzaComprobacionAMASV
    Dim TotalDebe As Double = 0
    Dim SaldoInicial As Double = 0
    Dim TotalHaber As Double = 0
    Dim SaldoFinal As Double = 0

    Private Sub Detail_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Detail.BeforePrint
        If GetCurrentColumnValue("SaldoInicialCOR") = 0 And
            GetCurrentColumnValue("TotalDebe") = 0 And
            GetCurrentColumnValue("TotalHaber") = 0 And
            GetCurrentColumnValue("SaldoFinalCOR") = 0 Then
            e.Cancel = True
        End If

        If GetCurrentColumnValue("Transaccional") = False And Len(GetCurrentColumnValue("Cuenta")) = 1 Then
            If GetCurrentColumnValue("Cuenta") = "1" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "2" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "3" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "4" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "5" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "6" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "7" Then
                SaldoInicial -= GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal -= GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "8" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            ElseIf GetCurrentColumnValue("Cuenta") = "9" Then
                SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
                SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
            End If

            'SaldoInicial += GetCurrentColumnValue("SaldoInicialCOR")
            'TotalDebe += GetCurrentColumnValue("TotalDebe")
            'TotalHaber += GetCurrentColumnValue("TotalHaber")
            'SaldoFinal += GetCurrentColumnValue("SaldoFinalCOR")
        End If
    End Sub
End Class