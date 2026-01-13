Imports System.Data.SqlClient
Imports Entidades

Public Class D_Deducciones : Inherits dConectarBD
    Public Sub D_Deducciones()
    End Sub

    Public Sub abDeducciones(ByVal objEntDeducciones As E_Deducciones)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spDeducciones", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntDeducciones.IdEmpresa
        cm.Parameters.Add("@IdDeduccion", SqlDbType.Int).Value = objEntDeducciones.IdDeduccion
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntDeducciones.Descripcion
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objEntDeducciones.Activa
        cm.Parameters.Add("@IdPagarA", SqlDbType.Int).Value = objEntDeducciones.IdPagarA
        cm.Parameters.Add("@AP", SqlDbType.Bit).Value = objEntDeducciones.AP
        cm.Parameters.Add("@Proporcion", SqlDbType.Float).Value = objEntDeducciones.Proporcion
        cm.Parameters.Add("@ValorBase", SqlDbType.Money).Value = objEntDeducciones.ValorBase
        cm.Parameters.Add("@AntesINSS", SqlDbType.Bit).Value = objEntDeducciones.AntesINSS
        cm.Parameters.Add("@AfectaAguinaldo", SqlDbType.Bit).Value = objEntDeducciones.AfectarAguinaldo
        cm.Parameters.Add("@TotalizarLiquidacion", SqlDbType.VarChar).Value = objEntDeducciones.TotalizarLiquidacion
        cm.Parameters.Add("@CargaMasiva", SqlDbType.Bit).Value = objEntDeducciones.CargaMasiva
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objEntDeducciones.Clasificacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntDeducciones.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntDeducciones.Um
        cm.Parameters.Add("@TipoNovedad", SqlDbType.VarChar).Value = objEntDeducciones.TipoNovedad

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
