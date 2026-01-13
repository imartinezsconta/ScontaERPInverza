Imports Datos
Imports Entidades

Public Class nConciliacion
    Dim objnConc As New dConciliacion

    Public Sub spbcConciliacionCordobas(objeConc As eConciliacion, objeConcDet As eConciliacionDetalle)
        objnConc.spbcConciliacionCordobas(objeConc, objeConcDet)
    End Sub

    Public Sub spConciliaDetalle(IdEmpresa As Integer, SaldoBanco As Double, IdConciliacion As Integer, Linea As Integer, Banco As Boolean, Local As Boolean, Usuario As String, IdBanco As Integer, IdCuenta As Integer)
        objnConc.spConciliaDetalle(IdEmpresa, SaldoBanco, IdConciliacion, Linea, Banco, Local, Usuario, IdBanco, IdCuenta)
    End Sub

    Public Sub spbcConciliacionDolares(objeConc As eConciliacion, objeConcDet As eConciliacionDetalle)
        objnConc.spbcConciliacionDolares(objeConc, objeConcDet)
    End Sub

    Public Sub spConciliaDetalleDolares(IdEmpresa As Integer, SaldoBanco As Double, IdConciliacion As Integer, Linea As Integer, Banco As Boolean, Local As Boolean, Usuario As String, IdBanco As Integer, IdCuenta As Integer)
        objnConc.spConciliaDetalleDolares(IdEmpresa, SaldoBanco, IdConciliacion, Linea, Banco, Local, Usuario, IdBanco, IdCuenta)
    End Sub

End Class
