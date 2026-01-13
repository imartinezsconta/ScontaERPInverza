Imports Datos
Imports Entidades

Public Class N_Proyectos
    Dim ObjNegProyecto As New D_Proyectos
    Public Sub abProyectos(ByVal objProyectos As E_Proyecto)
        ObjNegProyecto.abProyectos(objProyectos)

    End Sub
    Public Function ListarDatos() As DataSet
        Return ObjNegProyecto.ListarDatos

    End Function
End Class
