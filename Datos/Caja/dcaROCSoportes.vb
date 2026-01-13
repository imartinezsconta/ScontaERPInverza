Imports System.Data.SqlClient
Imports Entidades

Public Class dcaROCSoportes : Inherits dConectarBD

    Public Sub spcaROCSoportes(ByVal objecaRS As ecaROCSoportes)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaROCSoportes", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaRS.IdEmpresa
        cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = objecaRS.IdROC
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objecaRS.ROC
        cmd.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = objecaRS.IdSoporte
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecaRS.Descripcion
        cmd.Parameters.Add("@NombreArchivo", SqlDbType.VarChar).Value = objecaRS.NombreArchivo
        cmd.Parameters.Add("@Imagen", SqlDbType.Image).Value = objecaRS.ImagenSoporte
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaRS.Uc
        cmd.Parameters.Add("@um", SqlDbType.VarChar).Value = objecaRS.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
