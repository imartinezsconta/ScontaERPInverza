Imports System.Data.SqlClient
Imports Entidades

Public Class D_TiposPrestamo : Inherits dConectarBD

    Public Sub spTiposPrestamos(ByVal objeTP As E_TiposPrestamo)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spTiposPrestamos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeTP.IdEmpresa
        If objeTP.IdTipoPrestamo = 0 Then
            cm.Parameters.Add("@IdTipoPrestamo", SqlDbType.Int).Value = objeTP.IdTipoPrestamo
            cm.Parameters("@IdTipoPrestamo").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoPrestamo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoPrestamo", SqlDbType.Int).Value = objeTP.IdTipoPrestamo
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeTP.Descripcion
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeTP.CuentaContable
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeTP.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeTP.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeTP.IdTipoPrestamo = IIf(IsDBNull(cm.Parameters("@IdTipoPrestamo").Value), 0, cm.Parameters("@IdTipoPrestamo").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
