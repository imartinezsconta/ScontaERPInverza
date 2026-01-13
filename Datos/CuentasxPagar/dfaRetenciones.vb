Imports System.Data.SqlClient
Imports Entidades

Public Class dfaRetenciones : Inherits dConectarBD
    Public Sub spfaRetenciones(objeRet As efaRetenciones)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaRetenciones", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeRet.IdEmpresa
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
        cm.Parameters.Add("@Efectuadas", SqlDbType.Bit).Value = objeRet.Efectuadas
        cm.Parameters.Add("@Alcaldia", SqlDbType.Bit).Value = objeRet.Alcaldia
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeRet.uc
        cm.Parameters.Add("@PorcentajeA", SqlDbType.Float).Value = objeRet.PorcentajeA
        cm.Parameters.Add("@PorcentajeV", SqlDbType.Float).Value = objeRet.PorcentajeV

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
