Imports System.Data.SqlClient
Imports Entidades
Public Class dfaComisionVendedor : Inherits dConectarBD
    Public Sub spfaComisionVendedor(objeComisionVendedor As efaComisionVendedor)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaComisionVendedor", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeComisionVendedor.IdEmpresa
        If objeComisionVendedor.IdComision = 0 Then
            cm.Parameters.Add("@IdComision", SqlDbType.Int).Value = objeComisionVendedor.IdComision
            cm.Parameters("@IdComision").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdComision").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdComision", SqlDbType.Int).Value = objeComisionVendedor.IdComision
        End If
        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeComisionVendedor.id_Vendedor
        cm.Parameters.Add("@PorcentajeInicial", SqlDbType.Decimal).Value = objeComisionVendedor.PorcentajeInicial
        cm.Parameters.Add("@PorcentajeFinal", SqlDbType.Decimal).Value = objeComisionVendedor.PorcentajeFinal
        cm.Parameters.Add("@PorcentajeComisionVehiculo", SqlDbType.Decimal).Value = objeComisionVendedor.PorcentajeComisionVehiculo
        cm.Parameters.Add("@Contado", SqlDbType.Float).Value = objeComisionVendedor.Contado
        cm.Parameters.Add("@CreditoCorriente", SqlDbType.Float).Value = objeComisionVendedor.CreditoCorriente
        cm.Parameters.Add("@DeUnoaTreinta", SqlDbType.Float).Value = objeComisionVendedor.De1a30dias
        cm.Parameters.Add("@DeTreintayunoaSesenta", SqlDbType.Float).Value = objeComisionVendedor.De31a60dias
        cm.Parameters.Add("@DeSesentayunoaMas", SqlDbType.Float).Value = objeComisionVendedor.De61amasdias
        cm.Parameters.Add("@PorcentajeCxR", SqlDbType.Decimal).Value = objeComisionVendedor.PorcentajeCxR
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeComisionVendedor.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeComisionVendedor.Um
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
