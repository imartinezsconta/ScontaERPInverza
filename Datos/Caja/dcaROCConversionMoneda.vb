Imports System.Data.SqlClient
Imports Entidades

Public Class dcaROCConversionMoneda : Inherits dConectarBD
    Public Sub spcaROCConversionMoneda(ByVal objecaROCCM As ecaROCConversionMoneda)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaROCConversionMoneda", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaROCCM.IdEmpresa
        If objecaROCCM.IdConversion = 0 Then
            cmd.Parameters.Add("@IdConversion", SqlDbType.Int).Value = objecaROCCM.IdConversion
            cmd.Parameters("@IdConversion").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdConversion").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdConversion", SqlDbType.Int).Value = objecaROCCM.IdConversion
        End If
        cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = objecaROCCM.IdROC
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objecaROCCM.ROC
        cmd.Parameters.Add("@IdCajaOrigen", SqlDbType.Int).Value = objecaROCCM.IdCajaOrigen
        cmd.Parameters.Add("@IdCajaDestino", SqlDbType.Int).Value = objecaROCCM.IdCajaDestino
        cmd.Parameters.Add("@MonedaOrigen", SqlDbType.VarChar).Value = objecaROCCM.MonedaOrigen
        cmd.Parameters.Add("@MonedaDestino", SqlDbType.VarChar).Value = objecaROCCM.MonedaDestino
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaROCCM.Fecha
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objecaROCCM.IdCliente
        cmd.Parameters.Add("@Concepto", SqlDbType.NVarChar).Value = objecaROCCM.Concepto
        cmd.Parameters.Add("@TCOficial", SqlDbType.Float).Value = objecaROCCM.TCOficial
        cmd.Parameters.Add("@TCParalelo", SqlDbType.Float).Value = objecaROCCM.TCParalelo
        cmd.Parameters.Add("@MontoOrigenC", SqlDbType.Float).Value = objecaROCCM.MontoOrigenC
        cmd.Parameters.Add("@MontoDestinoC", SqlDbType.Float).Value = objecaROCCM.MontoDestinoC
        cmd.Parameters.Add("@MontoOrigenD", SqlDbType.Money).Value = objecaROCCM.MontoOrigenD
        cmd.Parameters.Add("@MontoDestinoD", SqlDbType.Money).Value = objecaROCCM.MontoDestinoD
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaROCCM.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaROCCM.IdConversion = IIf(IsDBNull(cmd.Parameters("@IdConversion").Value), 0, cmd.Parameters("@IdConversion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
