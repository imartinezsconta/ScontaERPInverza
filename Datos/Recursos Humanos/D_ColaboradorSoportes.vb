Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorSoportes : Inherits dConectarBD
    Public Sub dColaboradorSoportes()
    End Sub

    Public Sub acColaboradorSoportes(objeCS As E_ColaboradorSoportes)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhColaboradorSoportes", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCS.IdEmpresa
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objeCS.IdEmpleado
        cm.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = objeCS.IdSoporte
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCS.Descripcion
        cm.Parameters.Add("@NombreArchivo", SqlDbType.VarChar).Value = objeCS.NombreArchivo
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = objeCS.ImagenSoporte
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCS.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeCS.Um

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
