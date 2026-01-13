Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class dAsientoSoportes : Inherits dConectarBD
    Public Sub dAsientoSoportes()
    End Sub

    Public Sub acAsientoSoportes(objeAS As e_cAsientoSoportes)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spAsientoSoportes"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeAS.IdEmpresa
        cm.Parameters.Add("@IdAsiento", SqlDbType.VarChar).Value = objeAS.IdAsiento
        cm.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = objeAS.IdSoporte
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeAS.Descripcion
        cm.Parameters.Add("@NombreArchivo", SqlDbType.VarChar).Value = objeAS.NombreArchivo
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = objeAS.ImagenSoporte
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeAS.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeAS.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
