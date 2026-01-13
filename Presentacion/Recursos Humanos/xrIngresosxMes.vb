Imports System.Drawing.Printing

Public Class xrIngresosxMes
    Private Sub xrsrTipoPrestamoC_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrsrIngresosxMesC.BeforePrint
        If xrsrIngresosxMesC.ReportSourceRowCount = 0 Then
            e.Cancel = True
        End If
    End Sub

    Private Sub xrsrTipoPrestamoM_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrsrIngresosxMesM.BeforePrint
        If xrsrIngresosxMesM.ReportSourceRowCount = 0 Then
            e.Cancel = True
        End If
    End Sub

    Private Sub xrsrTipoPrestamoQ_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles xrsrIngresosxMesQ.BeforePrint
        If xrsrIngresosxMesQ.ReportSourceRowCount = 0 Then
            e.Cancel = True
        End If
    End Sub
End Class