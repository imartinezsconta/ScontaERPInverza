Imports Datos
Imports Entidades

Public Class N_Proyectos
    Implements IDisposable
    Dim ObjNegProyecto As New D_Proyectos

    Public Sub Dispose() Implements IDisposable.Dispose
        If ObjNegProyecto IsNot Nothing Then
            ObjNegProyecto.Dispose()
            ObjNegProyecto = Nothing
        End If
    End Sub

    Public Sub abProyectos(ByVal objProyectos As e_Proyectos)
        ObjNegProyecto.abProyectos(objProyectos)
    End Sub

    Public Function ListarDatos() As DataSet
        Return ObjNegProyecto.ListarDatos

    End Function
End Class
