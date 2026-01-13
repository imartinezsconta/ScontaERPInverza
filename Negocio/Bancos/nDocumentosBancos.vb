Imports Datos
Imports Entidades

Public Class nDocumentosBancos
    Implements IDisposable
    Dim objnDocumentos As New dDocumentosBancos

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnDocumentos IsNot Nothing Then
            objnDocumentos.Dispose()
            objnDocumentos = Nothing
        End If
    End Sub

    Public Sub spbcTransferencia(objeDocumentos As eDocumentos, objeDocumentosD As eDocumentosD)
        objnDocumentos.spbcTransferencia(objeDocumentos, objeDocumentosD)
    End Sub

    Public Sub acDocumentos(objeDocumentos As eDocumentos, objeDocumentosD As eDocumentosD)
        objnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
    End Sub

    Public Sub acDocumentosAnticiposProveedores(objeDocumentos As eDocumentos, objeDocumentosD As eDocumentosD)
        objnDocumentos.acDocumentosAnticiposProveedores(objeDocumentos, objeDocumentosD)
    End Sub

    Public Sub EliminarDetalleCheque(IdEmpresa As Integer, IdDocumento As String, Linea As Integer)
        objnDocumentos.EliminarDetalleCheque(IdEmpresa, IdDocumento, Linea)
    End Sub
    Public Function ImprimirMontos(FechaInicio As String, FechaFinal As String) As DataSet
        Return objnDocumentos.ImprimirMontos(FechaInicio, FechaFinal)
    End Function

    Public Sub spReactivarChequeAnulado(IdEmpresa As Integer, IdDocumento As String)
        objnDocumentos.spReactivarChequeAnulado(IdEmpresa, IdDocumento)
    End Sub
End Class
