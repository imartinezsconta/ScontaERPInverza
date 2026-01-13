Imports Datos
Imports Entidades

Public Class N_NominaHistorico
    Implements IDisposable
    Dim objNegNominaHistorico As New D_NominaHistorico

    Public Sub Dispose() Implements IDisposable.Dispose
        If objNegNominaHistorico IsNot Nothing Then
            objNegNominaHistorico.Dispose()
            objNegNominaHistorico = Nothing
        End If
    End Sub

    Public Sub abNominaHistorico(ByVal objEntNH As E_Planillas)
        objNegNominaHistorico.abNominaHistorico(objEntNH)
    End Sub

    Public Sub cNominaHistorico(ByVal objEntNH As E_Planillas, Id As Integer)
        objNegNominaHistorico.cNominaHistorico(objEntNH, Id)
    End Sub
End Class
