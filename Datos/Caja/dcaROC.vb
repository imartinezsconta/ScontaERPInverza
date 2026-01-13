Imports System.Data.SqlClient
Imports Entidades

Public Class dcaROC : Inherits dConectarBD

    Public Sub spcaROC(ByVal objecaROC As ecaROC, Opc As Boolean)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaROC", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaROC.IdEmpresa
        If objecaROC.IdROC = 0 Then
            cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = objecaROC.IdROC
            cmd.Parameters("@IdROC").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdROC").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdROC", SqlDbType.Int).Value = objecaROC.IdROC
        End If
        If objecaROC.ROC = vbNullString Or objecaROC.ROC = "" Then
            cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objecaROC.ROC
            cmd.Parameters("@ROC").SqlDbType = SqlDbType.VarChar
            cmd.Parameters("@ROC").Size = 50
            cmd.Parameters("@ROC").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@ROC", SqlDbType.VarChar).Value = objecaROC.ROC
        End If
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objecaROC.IdCliente
        cmd.Parameters.Add("@ClienteContado", SqlDbType.VarChar).Value = objecaROC.ClienteContado
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = objecaROC.IdCaja
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objecaROC.Fecha
        cmd.Parameters.Add("@IdFormapago", SqlDbType.Int).Value = objecaROC.IdFormaPago
        cmd.Parameters.Add("@IdTipoPago", SqlDbType.Int).Value = objecaROC.IdTipoPago
        cmd.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = objecaROC.Concepto
        cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar).Value = objecaROC.Descripcion
        cmd.Parameters.Add("@TC", SqlDbType.Float).Value = objecaROC.TasaCambio
        cmd.Parameters.Add("@TCP", SqlDbType.Float).Value = objecaROC.TasaCambioParalelo
        cmd.Parameters.Add("@MontoC", SqlDbType.Float).Value = objecaROC.MontoC
        cmd.Parameters.Add("@MontoD", SqlDbType.Money).Value = objecaROC.MontoD
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objecaROC.Moneda
        cmd.Parameters.Add("@MonedaPago", SqlDbType.VarChar).Value = objecaROC.MonedaPago
        cmd.Parameters.Add("@TipoROC", SqlDbType.VarChar).Value = objecaROC.TipoROC
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaROC.Uc
        cmd.Parameters.Add("@IdPuntoVenta", SqlDbType.Int).Value = objecaROC.IdPuntoVenta
        cmd.Parameters.Add("@Opcion", SqlDbType.Bit).Value = Opc
        cmd.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objecaROC.IdCentroCosto

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaROC.IdROC = IIf(IsDBNull(cmd.Parameters("@IdROC").Value), 0, cmd.Parameters("@IdROC").Value)
            objecaROC.ROC = IIf(IsDBNull(cmd.Parameters("@ROC").Value), 0, cmd.Parameters("@ROC").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
