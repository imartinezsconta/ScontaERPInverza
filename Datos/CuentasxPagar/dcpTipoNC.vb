Imports Entidades
Imports System.Data.SqlClient

Public Class dcpTipoNC : Inherits dConectarBD

    Public Sub spcpTiposNotasCredito(objecpTipoNC As ecpTipoNC)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcpTiposNotasCredito", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecpTipoNC.IdEmpresa
        If objecpTipoNC.IdTipoNC = 0 Then
            cm.Parameters.Add("@IdTipoNC", SqlDbType.VarChar).Value = objecpTipoNC.IdTipoNC
            cm.Parameters("@IdTipoNC").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoNC").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoNC", SqlDbType.VarChar).Value = objecpTipoNC.IdTipoNC
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objecpTipoNC.Descripcion
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objecpTipoNC.CuentaContable
        cm.Parameters.Add("@RevierteIVA", SqlDbType.Bit).Value = objecpTipoNC.RevierteIVA
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecpTipoNC.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objecpTipoNC.IdTipoNC = IIf(IsDBNull(cm.Parameters("@IdTipoNC").Value), "0", cm.Parameters("@IdTipoNC").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
