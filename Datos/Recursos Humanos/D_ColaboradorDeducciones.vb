Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorDeducciones : Inherits dConectarBD
    Public Sub D_ColaboradorDeducciones()
    End Sub

    Public Sub spColaboradorDeducciones(ByVal objeCD As E_ColaboradorDeducciones, ByVal objeCDD As E_ColaboradorDeduccionesDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaboradorDeducciones", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCD.IdEmpresa
            cm.Parameters.Add("@IdDeduccion", SqlDbType.Int).Value = objeCD.IdDeduccion
            If objeCD.Id = 0 Then
                cm.Parameters.Add("@Id", SqlDbType.Int).Value = objeCD.Id
                cm.Parameters("@Id").SqlDbType = SqlDbType.Int
                cm.Parameters("@Id").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@Id", SqlDbType.Int).Value = objeCD.Id
            End If
            cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCD.Fecha
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCD.Descripcion
            cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeCDD.Linea
            cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeCDD.IdEmpleado
            cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeCDD.NombreCompleto
            cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeCDD.Cantidad
            cm.Parameters.Add("@Valor", SqlDbType.Float).Value = objeCDD.Valor
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCD.Uc

            AbrirConexion()
            cm.ExecuteNonQuery()
            objeCD.Id = IIf(IsDBNull(cm.Parameters("@Id").Value), 0, cm.Parameters("@Id").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
