Imports System.Data.SqlClient
Imports Entidades

Public Class dfaClasificacionClientes : Inherits dConectarBD
    Public Sub spfaClasificacionClientes(objefaCC As efaClasificacionClientes)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaClasificacionClientes", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objefaCC.IdEmpresa
        If objefaCC.IdClasificacion = 0 Then
            cm.Parameters.Add("@IdClasificacion", SqlDbType.Int).Value = objefaCC.IdClasificacion
            cm.Parameters("@IdClasificacion").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdClasificacion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdClasificacion", SqlDbType.VarChar).Value = objefaCC.IdClasificacion
        End If

        cm.Parameters.Add("@Rubro", SqlDbType.VarChar).Value = objefaCC.Rubro
        cm.Parameters.Add("@Activo", SqlDbType.VarChar).Value = objefaCC.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaCC.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objefaCC.IdClasificacion = IIf(IsDBNull(cm.Parameters("@IdClasificacion").Value), 0, cm.Parameters("@IdClasificacion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
