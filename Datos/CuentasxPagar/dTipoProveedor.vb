Imports System.Data.SqlClient
Imports Entidades

Public Class dTipoProveedor : Inherits dConectarBD
    Public Sub spciTipoProveedor(objeTP As eTipoProveedor)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciTipoProveedor", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeTP.IdEmpresa
        If objeTP.IdTipoProveedor = 0 Then
            cm.Parameters.Add("@IdTipoProveedor", SqlDbType.Int).Value = objeTP.IdTipoProveedor
            cm.Parameters("@IdTipoProveedor").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoProveedor").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoProveedor", SqlDbType.Int).Value = objeTP.IdTipoProveedor
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeTP.Descripcion
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeTP.CuentaContable
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeTP.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeTP.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeTP.IdTipoProveedor = IIf(IsDBNull(cm.Parameters("@IdTipoProveedor").Value), 0, cm.Parameters("@IdTipoProveedor").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
