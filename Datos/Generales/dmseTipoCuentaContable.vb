Imports Entidades
Imports System.Data.SqlClient

Public Class dmseTipoCuentaContable : Inherits dConectarBD

    Public Sub spmseTipoCuentaContable(objeTCC As emseTipoCuentaContable)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmseTipoCuentaContable", .Connection = Conexion}

        If objeTCC.IdTipoCuenta = 0 Then
            cm.Parameters.Add("@IdTipoCuenta", SqlDbType.Int).Value = objeTCC.IdTipoCuenta
            cm.Parameters("@IdTipoCuenta").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoCuenta").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoCuenta", SqlDbType.VarChar).Value = objeTCC.IdTipoCuenta
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeTCC.Descripcion
        cm.Parameters.Add("@SF", SqlDbType.Bit).Value = objeTCC.SF
        cm.Parameters.Add("@ER", SqlDbType.Bit).Value = objeTCC.ER
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTCC.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeTCC.IdTipoCuenta = IIf(IsDBNull(cm.Parameters("@IdTipoCuenta").Value), 0, cm.Parameters("@IdTipoCuenta").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try

    End Sub

End Class
