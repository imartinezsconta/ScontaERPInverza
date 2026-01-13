Imports Entidades
Imports System.Data.SqlClient

Public Class dfaTipoNC : Inherits dConectarBD

    Public Sub spfaTiposNotasCredito(objefaTipoNC As efaTipoNC)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaTiposNotasCredito", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objefaTipoNC.IdEmpresa
        If objefaTipoNC.IdTipoNC = 0 Then
            cm.Parameters.Add("@IdTipoNC", SqlDbType.VarChar).Value = objefaTipoNC.IdTipoNC
            cm.Parameters("@IdTipoNC").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoNC").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoNC", SqlDbType.VarChar).Value = objefaTipoNC.IdTipoNC
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objefaTipoNC.Descripcion
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objefaTipoNC.CuentaContable
        cm.Parameters.Add("@RevierteIVA", SqlDbType.Bit).Value = objefaTipoNC.RevierteIVA
        cm.Parameters.Add("@GeneraEntrada", SqlDbType.Bit).Value = objefaTipoNC.GeneraEntrada
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaTipoNC.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objefaTipoNC.IdTipoNC = IIf(IsDBNull(cm.Parameters("@IdTipoNC").Value), "0", cm.Parameters("@IdTipoNC").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
