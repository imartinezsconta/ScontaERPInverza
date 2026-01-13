Imports Datos
Imports Entidades

Public Class nEntradas
    Implements IDisposable
    Dim objnEntradas As New dEntradas

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnEntradas IsNot Nothing Then
            objnEntradas.Dispose()
            objnEntradas = Nothing
        End If
    End Sub

    Public Sub acEntradas(objeEntradas As eEntradas, objeEntradasD As eEntradasDetalle)
        objnEntradas.acEntradas(objeEntradas, objeEntradasD)
    End Sub

    Public Sub AplicarEntrada(IdEntrada As String, um As String)
        objnEntradas.AplicarEntrada(IdEntrada, um)
    End Sub
    Public Function ImprimirEntradas(ByVal IdEntrada As String) As DataSet
        Return objnEntradas.ImprimirEntradas(IdEntrada)
    End Function

    Public Sub AnularEntradas(IdEntrada As String, uc As String, um As String, idEmpresa As Integer)
        objnEntradas.AnularEntradas(IdEntrada, uc, um, idEmpresa)
    End Sub

    Public Sub spEntradasxProyecto(objeEntradas As eEntradas, objeEntradasD As eEntradasDetalle)
        objnEntradas.spEntradasxProyecto(objeEntradas, objeEntradasD)
    End Sub

    Public Sub spEntradasxCliente(objeEntradas As eEntradas, objeEntradasD As eEntradasDetalle)
        objnEntradas.spEntradasxCliente(objeEntradas, objeEntradasD)
    End Sub

    Public Sub spCargaInventarioMasivo(ByRef objeCMI As eCargaMasivaInventario)
        objnEntradas.spCargaInventarioMasivo(objeCMI)
    End Sub

    Public Sub spCrearCuentaxPagarEntradas(ByVal IdEmpresa As Integer, ByVal IdEntrada As String, ByRef IdCompra As String, ByVal Usuario As String)
        objnEntradas.spCrearCuentaxPagarEntradas(IdEmpresa, IdEntrada, IdCompra, Usuario)
    End Sub
End Class
