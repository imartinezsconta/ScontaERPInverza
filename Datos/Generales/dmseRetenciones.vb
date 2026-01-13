Imports System.Data.SqlClient
Imports Entidades

Public Class dmseRetenciones : Inherits dConectarBD
    Public Sub spfaRetenciones(objeRet As emseRetenciones)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmseRetenciones", .Connection = Conexion}

        If objeRet.IdRetencion = "0" Then
            cm.Parameters.Add("@IdRetencion", SqlDbType.VarChar).Value = objeRet.IdRetencion
            cm.Parameters("@IdRetencion").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdRetencion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdRetencion", SqlDbType.VarChar).Value = objeRet.IdRetencion
        End If
        cm.Parameters.Add("@CodigoDGI", SqlDbType.Int).Value = objeRet.CodigoDGI
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeRet.Descripcion
        cm.Parameters.Add("@Porcentaje", SqlDbType.Money).Value = objeRet.Porcentaje
        cm.Parameters.Add("@MontoMinimo", SqlDbType.Float).Value = objeRet.MontoMinimo
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeRet.CuentaContable
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeRet.uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeRet.IdRetencion = IIf(IsDBNull(cm.Parameters("@IdRetencion").Value), "0", cm.Parameters("@IdRetencion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
