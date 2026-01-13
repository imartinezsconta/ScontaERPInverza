Imports Datos
Imports Entidades

Public Class N_EstadoColaborador
    Dim objNegEC As New D_EstadoColaborador

    Public Sub abEstadoColaborador(ByVal objEntEC As E_EstadoColaborador)
        objNegEC.abEstadoColaborador(objEntEC)
    End Sub

End Class
