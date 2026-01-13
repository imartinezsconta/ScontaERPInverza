Public Class xrEntradas
    Private Sub XrLabel3_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrLabel3.BeforePrint
        If IsDBNull(GetCurrentColumnValue("Moneda")) Then
            XrLabel3.Text = String.Format("{0:n2}", GetCurrentColumnValue("Costo C$"))
        Else
            If GetCurrentColumnValue("Moneda") = "C$" Then
                XrLabel3.Text = String.Format("{0:n2}", GetCurrentColumnValue("Costo C$"))
            Else
                XrLabel3.Text = String.Format("{0:n2}", GetCurrentColumnValue("Costo USD$"))
            End If
        End If
    End Sub

    Private Sub XrLabel32_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrLabel32.BeforePrint
        If IsDBNull(GetCurrentColumnValue("Moneda")) Then
            XrLabel32.Text = String.Format("{0:n2}", GetCurrentColumnValue("Descuento C$"))
        Else
            If GetCurrentColumnValue("Moneda") = "C$" Then
                XrLabel32.Text = String.Format("{0:n2}", GetCurrentColumnValue("Descuento C$"))
            Else
                XrLabel32.Text = String.Format("{0:n2}", GetCurrentColumnValue("Descuento USD$"))
            End If
        End If
    End Sub

    Private Sub XrLabel23_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrLabel23.BeforePrint
        If IsDBNull(GetCurrentColumnValue("Moneda")) Then
            XrLabel23.Text = String.Format("{0:n2}", GetCurrentColumnValue("Total Entrada C$"))
        Else
            If GetCurrentColumnValue("Moneda") = "C$" Then
                XrLabel23.Text = String.Format("{0:n2}", GetCurrentColumnValue("Total Entrada C$"))
            Else
                XrLabel23.Text = String.Format("{0:n2}", GetCurrentColumnValue("Total Entrada USD$"))
            End If
        End If
    End Sub

    Private Sub XrLabel16_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrLabel16.BeforePrint
        If IsDBNull(GetCurrentColumnValue("Moneda")) Then
            XrLabel16.Text = String.Format("{0:n2}", GetCurrentColumnValue("Sub Total C$"))
        Else
            If GetCurrentColumnValue("Moneda") = "C$" Then
                XrLabel16.Text = String.Format("{0:n2}", GetCurrentColumnValue("Sub Total C$"))
            Else
                XrLabel16.Text = String.Format("{0:n2}", GetCurrentColumnValue("Sub Total USD$"))
            End If
        End If
    End Sub

    Private Sub XrLabel33_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrLabel33.BeforePrint
        If IsDBNull(GetCurrentColumnValue("Moneda")) Then
            XrLabel33.Text = String.Format("{0:n2}", GetCurrentColumnValue("Descuento Valor C$"))
        Else
            If GetCurrentColumnValue("Moneda") = "C$" Then
                XrLabel33.Text = String.Format("{0:n2}", GetCurrentColumnValue("Descuento Valor C$"))
            Else
                XrLabel33.Text = String.Format("{0:n2}", GetCurrentColumnValue("Descuento Valor USD$"))
            End If
        End If
    End Sub

    Private Sub XrLabel36_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrLabel36.BeforePrint
        If IsDBNull(GetCurrentColumnValue("Moneda")) Then
            XrLabel36.Text = String.Format("{0:n2}", GetCurrentColumnValue("IVA C$"))
        Else
            If GetCurrentColumnValue("Moneda") = "C$" Then
                XrLabel36.Text = String.Format("{0:n2}", GetCurrentColumnValue("IVA C$"))
            Else
                XrLabel36.Text = String.Format("{0:n2}", GetCurrentColumnValue("IVA USD$"))
            End If
        End If
    End Sub

    Private Sub XrLabel37_BeforePrint(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles XrLabel37.BeforePrint
        If IsDBNull(GetCurrentColumnValue("Moneda")) Then
            XrLabel37.Text = String.Format("{0:n2}", GetCurrentColumnValue("Total General C$"))
        Else
            If GetCurrentColumnValue("Moneda") = "C$" Then
                XrLabel37.Text = String.Format("{0:n2}", GetCurrentColumnValue("Total General C$"))
            Else
                XrLabel37.Text = String.Format("{0:n2}", GetCurrentColumnValue("Total General USD$"))
            End If
        End If
    End Sub
End Class