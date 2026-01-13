Imports Entidades
Imports System.Data.SqlClient

Public Class dfaConfiguracionCxC : Inherits dConectarBD
    Public Sub spConfiguracionCxC(objecpConfiguracionCxC As efaConfiguracionCxC)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spConfiguracionCxC", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecpConfiguracionCxC.IdEmpresa
        If objecpConfiguracionCxC.Id = 0 Then
            cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objecpConfiguracionCxC.Id
            cm.Parameters("@Id").SqlDbType = SqlDbType.Int
            cm.Parameters("@Id").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objecpConfiguracionCxC.Id
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecpConfiguracionCxC.Descripcion
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objecpConfiguracionCxC.Cuenta
        cm.Parameters.Add("@Afectacion", SqlDbType.VarChar).Value = objecpConfiguracionCxC.Afectacion
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objecpConfiguracionCxC.Activa
        cm.Parameters.Add("@Utilidad", SqlDbType.Bit).Value = objecpConfiguracionCxC.Utilidad
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecpConfiguracionCxC.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objecpConfiguracionCxC.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objecpConfiguracionCxC.Id = IIf(IsDBNull(cm.Parameters("@Id").Value), "0", cm.Parameters("@Id").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
