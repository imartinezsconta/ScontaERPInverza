Imports Datos
Imports Entidades

Public Class nHojadeTrabajo
    Implements IDisposable
    Dim objnHT As New dHojadeTrabajo

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnHT IsNot Nothing Then
            objnHT.Dispose()
            objnHT = Nothing
        End If
    End Sub

    Public Sub acHojadeTrabajoIR(objeHT As eHojadeTrabajo, objeHTIR As eHojadeTrabajoIR)
        objnHT.acHojadeTrabajoIR(objeHT, objeHTIR)
    End Sub

    Public Sub acHojadeTrabajoMO(objeHT As eHojadeTrabajo, objeHTMO As eHojadeTrabajoMO)
        objnHT.acHojadeTrabajoMO(objeHT, objeHTMO)
    End Sub
End Class
