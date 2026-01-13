Imports Datos
Imports Entidades

Public Class nTasaCambio
    Dim objnTasaCambio As New dTasaCambio

    Public Sub ac_TasaCambio(ByVal objTasaCambio As e_cTasaCambio)
        objnTasaCambio.ac_TasaCambio(objTasaCambio)
    End Sub

    Public Function ImprimirTC() As DataSet
        Return objnTasaCambio.ImprimirTC
    End Function

    Public Sub spTCPromedio(Fecha As String, um As String)
        objnTasaCambio.spTCPromedio(Fecha, um)
    End Sub
End Class
