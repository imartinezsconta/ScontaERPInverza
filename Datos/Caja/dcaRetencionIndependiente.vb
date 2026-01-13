Imports System.Data.SqlClient
Imports Entidades

Public Class dcaRetencionIndependiente : Inherits dConectarBD

    Public Sub spcaRetIndep(ByVal ObjecaRetIndep As ecaRetencionIndependiente)
        dConectarBD()

        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaRetencionIndependiente", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = ObjecaRetIndep.IdEmpresa
        If ObjecaRetIndep.IdDocumento = 0 Then
            cmd.Parameters.Add("@IdDocumento", SqlDbType.Int).Value = ObjecaRetIndep.IdDocumento
            cmd.Parameters("@IdDocumento").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdDocumento").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdDocumento", SqlDbType.Int).Value = ObjecaRetIndep.IdDocumento
        End If
        cmd.Parameters.Add("@IdRetencion", SqlDbType.Int).Value = ObjecaRetIndep.IdRetencion
        cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = ObjecaRetIndep.IdCliente
        cmd.Parameters.Add("@IdCaja", SqlDbType.Int).Value = ObjecaRetIndep.IdCaja
        cmd.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = ObjecaRetIndep.IdFactura
        cmd.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = ObjecaRetIndep.NoFactura
        cmd.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = ObjecaRetIndep.Fecha
        cmd.Parameters.Add("@IdFormapago", SqlDbType.Int).Value = ObjecaRetIndep.IdFormaPago
        cmd.Parameters.Add("@Concepto", SqlDbType.VarChar).Value = ObjecaRetIndep.Concepto
        cmd.Parameters.Add("@TC", SqlDbType.Float).Value = ObjecaRetIndep.TC
        cmd.Parameters.Add("@TCP", SqlDbType.Float).Value = ObjecaRetIndep.TCP
        cmd.Parameters.Add("@MontoC", SqlDbType.Float).Value = ObjecaRetIndep.RetencionC
        cmd.Parameters.Add("@MontoD", SqlDbType.Money).Value = ObjecaRetIndep.RetencionD
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = ObjecaRetIndep.Moneda
        cmd.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = ObjecaRetIndep.Referencia
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = ObjecaRetIndep.Uc
        cmd.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = ObjecaRetIndep.IdCentroCosto

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            ObjecaRetIndep.IdDocumento = IIf(IsDBNull(cmd.Parameters("@IdDocumento").Value), 0, cmd.Parameters("@IdDocumento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
