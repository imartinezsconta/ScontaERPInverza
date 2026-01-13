Imports Entidades
Imports System.Data.SqlClient

Public Class dCentrosCotos : Inherits dConectarBD
    Public Sub spcCentrosCostos(objeCC As e_cCentrosCostos)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcCentrosCostos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCC.IdEmpresa
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeCC.IdCentroCosto
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCC.Descripcion
        cm.Parameters.Add("@Ubicacion", SqlDbType.VarChar).Value = objeCC.Ubicacion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeCC.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCC.Uc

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
