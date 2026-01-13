Imports Datos
Imports Entidades

Public Class nFamilias
    Implements IDisposable
    Dim objnFamilias As New dFamilias

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnFamilias IsNot Nothing Then
            objnFamilias.Dispose()
            objnFamilias = Nothing
        End If
    End Sub

    Public Sub acFamilias(objeFamilias As eFamilias)
        objnFamilias.acFamilias(objeFamilias)
    End Sub
End Class
