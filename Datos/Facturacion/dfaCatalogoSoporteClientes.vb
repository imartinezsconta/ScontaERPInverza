Imports System.Data.SqlClient
Imports Entidades

Public Class dfaCatalogoSoporteClientes : Inherits dConectarBD

    Public Sub spfaCatalogoSoporteClientes(objeCSC As efaCatalogoSoporteClientes)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaCatalogoSoporteClientes", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCSC.IdEmpresa
        cm.Parameters.Add("@IdSoporteCliente", SqlDbType.VarChar).Value = objeCSC.IdSoporteCliente
        cm.Parameters.Add("@NombreSoporte", SqlDbType.VarChar).Value = objeCSC.NombreSoporte
        cm.Parameters.Add("@Activo", SqlDbType.Int).Value = objeCSC.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCSC.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
