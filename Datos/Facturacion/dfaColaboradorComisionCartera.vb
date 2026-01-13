Imports System.Data.SqlClient
Imports Entidades

Public Class dfaColaboradorComisionCartera : Inherits dConectarBD
    Public Sub spfaColaboradorComisionCartera(objefaCCC As efaColaboradorComisionCartera)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaColaboradorComisionCartera", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objefaCCC.IdEmpresa
        If objefaCCC.IdParametro = 0 Then
            cm.Parameters.Add("@IdParametro", SqlDbType.Int).Value = objefaCCC.IdParametro
            cm.Parameters("@IdParametro").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdParametro").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdParametro", SqlDbType.Int).Value = objefaCCC.IdParametro
        End If
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objefaCCC.IdEmpleado
        cm.Parameters.Add("@Porcentaje", SqlDbType.Decimal).Value = objefaCCC.Porcentaje
        cm.Parameters.Add("@TipoCartera", SqlDbType.VarChar).Value = objefaCCC.TipoCartera
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objefaCCC.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaCCC.Uc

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
