Imports Entidades
Imports Datos

Public Class nOpcionesxRol
    Implements IDisposable
    Dim objdOxRol As New dOpcionesxRol

    Public Sub Dispose() Implements IDisposable.Dispose
        If objdOxRol IsNot Nothing Then
            objdOxRol.Dispose()
            objdOxRol = Nothing
        End If
    End Sub

    Public Sub spRolyOpcionesxRol(objeRol As cRoles, objeOxRol As cOpcionesxRol)
        objdOxRol.spRolyOpcionesxRol(objeRol, objeOxRol)
    End Sub

    Public Sub spBorrarOpcionxRol(IdRol As Integer, IdOpcion As Integer, IdModulo As Integer)
        objdOxRol.spBorrarOpcionxRol(IdRol, IdOpcion, IdModulo)
    End Sub

    Public Function ExtraerOpcionesxRol(ByVal Usuario As String, ByVal ModuloAccesado As Integer) As DataSet
        Return objdOxRol.ExtraerOpcionesxRol(Usuario, ModuloAccesado)
    End Function
End Class
