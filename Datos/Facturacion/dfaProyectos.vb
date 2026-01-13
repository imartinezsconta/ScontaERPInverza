Imports System.Data.SqlClient
Imports Entidades

Public Class dfaProyectos : Inherits dConectarBD
    Public Sub dfaProyectos()
    End Sub

    Public Sub spfaProyectos(objefaProyectos As efaProyectos)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaProyectos", .Connection = Conexion}
        If objefaProyectos.IdProyecto = 0 Then
            cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objefaProyectos.IdProyecto
            cm.Parameters("@IdProyecto").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdProyecto").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objefaProyectos.IdProyecto
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objefaProyectos.Descripcion
        cm.Parameters.Add("@Supervisor", SqlDbType.VarChar).Value = objefaProyectos.Supervisor
        cm.Parameters.Add("@Ubicacion", SqlDbType.VarChar).Value = objefaProyectos.Ubicacion
        cm.Parameters.Add("@CCIVA", SqlDbType.VarChar).Value = objefaProyectos.CCIVA
        cm.Parameters.Add("@CCProyecto", SqlDbType.VarChar).Value = objefaProyectos.CCProyecto
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objefaProyectos.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaProyectos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objefaProyectos.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objefaProyectos.IdProyecto = IIf(IsDBNull(cm.Parameters("@IdProyecto").Value), 0, cm.Parameters("@IdProyecto").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try

    End Sub
End Class
