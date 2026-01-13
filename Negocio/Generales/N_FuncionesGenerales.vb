Imports Datos
Imports Entidades

Public Class N_FuncionesGenerales
    Implements IDisposable
    Dim objNegFG As New D_FuncionesGenerales

    Public Sub Dispose() Implements IDisposable.Dispose
        If objNegFG IsNot Nothing Then
            objNegFG.Dispose()
            objNegFG = Nothing
        End If
    End Sub

    Public Function EjecutarComando(ByVal Q As String) As Integer
        Return objNegFG.EjecutarComando(Q)
    End Function

    Public Function Consultas(ByVal Q As String) As DataSet
        Return objNegFG.Consultas(Q)
    End Function

    Public Function ListarDatos(ByVal spNombre As String, Empresa As Integer) As DataSet
        Return objNegFG.ListarDatos(spNombre, Empresa)
    End Function

End Class
