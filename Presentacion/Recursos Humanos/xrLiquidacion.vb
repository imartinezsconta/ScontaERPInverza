Imports System.Drawing.Printing

Public Class xrLiquidacion
    Private Sub xrLiquidacion_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles Me.BeforePrint
        If GetCurrentColumnValue("Total Ingresos NG") = 0 Then
            SubIngresosNG.Visible = False
        Else
            SubIngresosNG.Visible = true
        End If
    End Sub
End Class