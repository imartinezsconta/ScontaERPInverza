Imports Datos
Imports Entidades

Public Class nTraslados
    Implements IDisposable
    Dim objnTraslados As New dTraslados

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnTraslados IsNot Nothing Then
            objnTraslados.Dispose()
            objnTraslados = Nothing
        End If
    End Sub

    Public Sub acTraslados(objeTraslados As eTraslados, objeTrasladosD As eTrasladosDetalle)
        objnTraslados.acTraslados(objeTraslados, objeTrasladosD)
    End Sub

    Public Sub AnularTraslado(IdTraslado As String, uc As String, um As String, idEmpresa As Integer)
        objnTraslados.AnularTraslado(IdTraslado, uc, um, idEmpresa)
    End Sub
End Class
