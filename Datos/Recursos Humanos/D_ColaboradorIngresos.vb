Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorIngresos : Inherits dConectarBD
    Public Sub D_ColaboradorIngresos()
    End Sub

    Public Sub spColaboradorIngresos(ByVal objeCI As E_ColaboradorIngresos, ByVal objeCID As E_ColaboradorIngresosDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaboradorIngresos", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCI.IdEmpresa
            cm.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objeCI.IdIngreso
            If objeCI.Id = 0 Then
                cm.Parameters.Add("@Id", SqlDbType.Int).Value = objeCI.Id
                cm.Parameters("@Id").SqlDbType = SqlDbType.Int
                cm.Parameters("@Id").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@Id", SqlDbType.Int).Value = objeCI.Id
            End If
            cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCI.Fecha
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCI.Descripcion
            cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeCID.Linea
            cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeCID.IdEmpleado
            cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeCID.NombreCompleto
            cm.Parameters.Add("@ValorViatico", SqlDbType.Float).Value = objeCID.ValorViatico
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCI.Uc

            AbrirConexion()
            cm.ExecuteNonQuery()
            objeCI.Id = IIf(IsDBNull(cm.Parameters("@Id").Value), 0, cm.Parameters("@Id").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
