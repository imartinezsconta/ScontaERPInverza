Imports Datos
Imports Entidades

Public Class nFuncionesGenerales
    Implements IDisposable
    Dim objnFuncionesGenerales As New dFuncionesGenerales

    Public Sub Dispose() Implements IDisposable.Dispose
        If objnFuncionesGenerales IsNot Nothing Then
            objnFuncionesGenerales.Dispose()
            objnFuncionesGenerales = Nothing
        End If
    End Sub

    Public Function EjecutarSP(ByVal Q As String) As DataSet
        Return objnFuncionesGenerales.EjecutarSP(Q)
    End Function

    Public Function EjecutarComando(ByVal Q As String) As Integer
        Return objnFuncionesGenerales.EjecutarComando(Q)
    End Function

    Public Function Consultas(ByVal Q As String, ByVal Tabla As String) As DataSet
        Return objnFuncionesGenerales.Consultas(Q, Tabla)
    End Function

    Public Sub ConsultaEspecial(ByRef ds As DataSet, ByVal Q As String, ByVal Tabla As String)
        objnFuncionesGenerales.ConsultaEspecial(ds, Q, Tabla)
    End Sub

    Public Function ListarDatos(ByVal spNombre As String) As DataSet
        Return objnFuncionesGenerales.ListarDatos(spNombre)
    End Function

    Public Function BuscarTC(ByVal Fecha As String) As Double
        Return objnFuncionesGenerales.BuscarTC(Fecha)
    End Function

    Public Function BuscarTP(ByVal Fecha As String) As Double
        Return objnFuncionesGenerales.BuscarTP(Fecha)
    End Function
End Class
