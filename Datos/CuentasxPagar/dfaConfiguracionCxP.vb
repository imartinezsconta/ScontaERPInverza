Imports Entidades
Imports System.Data.SqlClient

Public Class dfaConfiguracionCxP : Inherits dConectarBD

    Public Sub spConfiguracionCxP(objecpConfiguracionCxP As efaConfiguracionCxP)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spConfiguracionCxP", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecpConfiguracionCxP.IdEmpresa
        If objecpConfiguracionCxP.Id = 0 Then
            cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objecpConfiguracionCxP.Id
            cm.Parameters("@Id").SqlDbType = SqlDbType.Int
            cm.Parameters("@Id").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objecpConfiguracionCxP.Id
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecpConfiguracionCxP.Descripcion
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objecpConfiguracionCxP.Cuenta
        cm.Parameters.Add("@Afectacion", SqlDbType.VarChar).Value = objecpConfiguracionCxP.Afectacion
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objecpConfiguracionCxP.Activa
        cm.Parameters.Add("@Utilidad", SqlDbType.Bit).Value = objecpConfiguracionCxP.Utilidad
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecpConfiguracionCxP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objecpConfiguracionCxP.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objecpConfiguracionCxP.Id = IIf(IsDBNull(cm.Parameters("@Id").Value), 0, cm.Parameters("@Id").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
