Imports System.Drawing.Printing

Public Class xrTipoPrestamoMensual
    Private Sub xrsrTipoPrestamoC_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrsrTipoPrestamoC.BeforePrint
        If xrsrTipoPrestamoC.ReportSourceRowCount = 0 Then
            e.Cancel = True
        End If
    End Sub

    Private Sub xrsrTipoPrestamoM_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrsrTipoPrestamoM.BeforePrint
        If xrsrTipoPrestamoM.ReportSourceRowCount = 0 Then
            e.Cancel = True
        End If
    End Sub

    Private Sub xrsrTipoPrestamoQ_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrsrTipoPrestamoQ.BeforePrint
        If xrsrTipoPrestamoQ.ReportSourceRowCount = 0 Then
            e.Cancel = True
        End If
    End Sub
End Class