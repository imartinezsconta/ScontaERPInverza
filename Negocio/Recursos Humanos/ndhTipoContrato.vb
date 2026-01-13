Imports Datos
Imports Entidades
Imports System.Data.SqlClient

Public Class ndhTipoContrato
    Dim objnTC As New ddhTipoContrato

    Public Sub spdhTipoContrato(objedhTC As edhTipoContrato)
        objnTC.spdhTipoContrato(objedhTC)
    End Sub

    Public Function RetornarContrato(ByVal IdEmpresa As Integer, ByVal IdTC As Integer, ByVal Contrato() As Byte) As String
        Return objnTC.RetornarContrato(IdEmpresa, IdTC, Contrato)
    End Function
End Class
