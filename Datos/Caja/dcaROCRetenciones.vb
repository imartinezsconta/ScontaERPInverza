Imports System.Data.SqlClient
Imports Entidades

Public Class dcaROCRetenciones : Inherits dConectarBD

    Public Sub spcaROCRetenciones(ByVal ecaROCRET As ecaROCRetenciones)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaROCRetenciones", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = ecaROCRET.IdEmpresa
        cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = ecaROCRET.IdROC
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = ecaROCRET.ROC
        cmd.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = ecaROCRET.IdRetencion
        cmd.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = ecaROCRET.IdFactura
        cmd.Parameters.Add("@IdPago", SqlDbType.Int).Value = ecaROCRET.IdPago
        cmd.Parameters.Add("@MonedaPago", SqlDbType.VarChar).Value = ecaROCRET.Moneda
        cmd.Parameters.Add("@MontoC", SqlDbType.Float).Value = ecaROCRET.MontoC
        cmd.Parameters.Add("@MontoD", SqlDbType.Money).Value = ecaROCRET.MontoD
        cmd.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = ecaROCRET.Referencia
        cmd.Parameters.Add("@TC", SqlDbType.Float).Value = ecaROCRET.TasaCambio
        cmd.Parameters.Add("@TCP", SqlDbType.Float).Value = ecaROCRET.TasaCambioParalelo
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = ecaROCRET.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spcaROCRetencionesLocales(ByVal ecaROCRET As ecaROCRetencionesLocales)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaROCRetencionesLocales", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = ecaROCRET.IdEmpresa
        cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = ecaROCRET.IdROC
        cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = ecaROCRET.ROC
        cmd.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = ecaROCRET.IdRetencion
        cmd.Parameters.Add("@MonedaPago", SqlDbType.VarChar).Value = ecaROCRET.Moneda
        cmd.Parameters.Add("@MontoC", SqlDbType.Float).Value = ecaROCRET.MontoC
        cmd.Parameters.Add("@MontoD", SqlDbType.Money).Value = ecaROCRET.MontoD
        cmd.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = ecaROCRET.Referencia
        cmd.Parameters.Add("@TC", SqlDbType.Float).Value = ecaROCRET.TasaCambio
        cmd.Parameters.Add("@TCP", SqlDbType.Float).Value = ecaROCRET.TasaCambioParalelo
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = ecaROCRET.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
