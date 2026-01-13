Imports System.Data.SqlClient
Imports Entidades

Public Class dcaFormasPago : Inherits dConectarBD
    Public Sub spcaFormasPago(ByVal objeFormasPago As ecaFormasPago)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaFormasPago", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeFormasPago.IdEmpresa
        If objeFormasPago.IdFormaPago = 0 Then
            cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = objeFormasPago.IdFormaPago
            cmd.Parameters("@IdFormaPago").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdFormaPago").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdFormaPago", SqlDbType.Int).Value = objeFormasPago.IdFormaPago
        End If
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeFormasPago.Descripcion
        cmd.Parameters.Add("@CCImpuestos", SqlDbType.VarChar).Value = objeFormasPago.CCImpuesto
        cmd.Parameters.Add("@PorcentajeImp", SqlDbType.Float).Value = objeFormasPago.PorcentajeImp
        cmd.Parameters.Add("@CCComision", SqlDbType.VarChar).Value = objeFormasPago.CCComision
        cmd.Parameters.Add("@PorcentajeCom", SqlDbType.Float).Value = objeFormasPago.PorcentajeCom
        cmd.Parameters.Add("@CCAjuste", SqlDbType.VarChar).Value = objeFormasPago.CCAjuste
        cmd.Parameters.Add("@CCEgreso", SqlDbType.VarChar).Value = objeFormasPago.CCEgreso
        cmd.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeFormasPago.Moneda
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFormasPago.Uc
        cmd.Parameters.Add("@PagoParcial", SqlDbType.Bit).Value = objeFormasPago.PagoParcial
        cmd.Parameters.Add("@Tarjeta", SqlDbType.Bit).Value = objeFormasPago.Tarjeta
        cmd.Parameters.Add("@EgresoCaja", SqlDbType.Bit).Value = objeFormasPago.EgresoCaja
        cmd.Parameters.Add("@Cambio", SqlDbType.Bit).Value = objeFormasPago.Cambio
        cmd.Parameters.Add("@Efectivo", SqlDbType.Bit).Value = objeFormasPago.Efectivo
        cmd.Parameters.Add("@Diferencial", SqlDbType.Bit).Value = objeFormasPago.Diferencial

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objeFormasPago.IdFormaPago = IIf(IsDBNull(cmd.Parameters("@IdFormaPago").Value), 0, cmd.Parameters("@IdFormaPago").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
