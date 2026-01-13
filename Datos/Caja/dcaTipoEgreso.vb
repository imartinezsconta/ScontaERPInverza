Imports System.Data.SqlClient
Imports Entidades

Public Class dcaTipoEgreso : Inherits dConectarBD

    Public Sub spcaTipoEgreso(objecaTipoEgreso As ecaTipoEgreso)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaTipoEgreso", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaTipoEgreso.IdEmpresa
        If objecaTipoEgreso.IdTipoEgreso = 0 Then
            cmd.Parameters.Add("@IdTipoEgreso", SqlDbType.Int).Value = objecaTipoEgreso.IdTipoEgreso
            cmd.Parameters("@IdTipoEgreso").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdTipoEgreso").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdTipoEgreso", SqlDbType.Int).Value = objecaTipoEgreso.IdTipoEgreso
        End If
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecaTipoEgreso.Descripcion
        cmd.Parameters.Add("@CuentaCredito", SqlDbType.VarChar).Value = objecaTipoEgreso.CuentaCredito
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaTipoEgreso.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaTipoEgreso.IdTipoEgreso = IIf(IsDBNull(cmd.Parameters("@IdTipoEgreso").Value), 0, cmd.Parameters("@IdTipoEgreso").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
