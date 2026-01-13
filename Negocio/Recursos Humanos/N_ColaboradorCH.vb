Imports Datos
Imports Entidades

Public Class N_ColaboradorCH
    Implements IDisposable
    Dim objNegColaboradorCH As New D_ColaboradorCHoras

    Public Sub Dispose() Implements IDisposable.Dispose
        If objNegColaboradorCH IsNot Nothing Then
            objNegColaboradorCH.Dispose()
            objNegColaboradorCH = Nothing
        End If
    End Sub
    Public Sub abColaboradorCHoras(ByVal objEntCCHoras As E_ColaboradorControlHoras)
        objNegColaboradorCH.abColaboradorCHoras(objEntCCHoras)
    End Sub

    Public Sub dProduccionDiaria(IdEmpleado As String, Fecha As String, IdProyecto As Integer)
        objNegColaboradorCH.dProduccionDiaria(IdEmpleado, Fecha, IdProyecto)
    End Sub
End Class

