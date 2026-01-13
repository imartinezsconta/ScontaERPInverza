Imports Entidades
Imports System.Data.SqlClient

Public Class dcaPlantillaROCSeccion : Inherits dConectarBD
    Public Sub spcaPlantillaROCSeccion(objePRS As ecaPlantillaROCSeccion)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaPlantillaROCSeccion", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objePRS.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePRS.IdArchivo
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objePRS.IdSeccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objePRS.Nombre
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objePRS.Alto
            cm.Parameters.Add("@Activo", SqlDbType.VarChar).Value = objePRS.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePRS.Uc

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
