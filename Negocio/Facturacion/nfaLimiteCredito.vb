Imports Datos
Imports Entidades
Public Class nfaLimiteCredito
    Implements IDisposable
    Dim objnEP As New dfa_LimiteCredito

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnEP IsNot Nothing Then
            objnEP.Dispose()
            objnEP = Nothing
        End If
    End Sub

    Public Sub acLimiteCredito(objeEP As efaLimiteCredito)
        objnEP.spcCLimiteCredito(objeEP)
    End Sub
End Class
