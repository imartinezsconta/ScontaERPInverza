Imports System.Data.SqlClient
Imports Entidades

Public Class dcaTipoIngreso : Inherits dConectarBD

    Public Sub spcaTipoIngreso(objecaTipoIngreso As ecaTipoIngreso)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaTipoIngreso", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaTipoIngreso.IdEmpresa
        If objecaTipoIngreso.IdTipoIngreso = 0 Then
            cmd.Parameters.Add("@IdTipoIngreso", SqlDbType.Int).Value = objecaTipoIngreso.IdTipoIngreso
            cmd.Parameters("@IdTipoIngreso").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdTipoIngreso").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdTipoIngreso", SqlDbType.Int).Value = objecaTipoIngreso.IdTipoIngreso
        End If
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecaTipoIngreso.Descripcion
        cmd.Parameters.Add("@CuentaHaber", SqlDbType.VarChar).Value = objecaTipoIngreso.CuentaCredito
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaTipoIngreso.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaTipoIngreso.IdTipoIngreso = IIf(IsDBNull(cmd.Parameters("@IdTipoIngreso").Value), 0, cmd.Parameters("@IdTipoIngreso").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
