Imports System.Data.SqlClient
Imports Entidades
Public Class dfaComisionAuxiliar : Inherits dConectarBD
    Public Sub spfaComisionAuxiliar(objeComisionAuxiliar As efaComisionAuxiliar)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaComisionAuxiliar", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeComisionAuxiliar.IdEmpresa
        If objeComisionAuxiliar.IdComision = 0 Then
            cm.Parameters.Add("@IdComision", SqlDbType.Int).Value = objeComisionAuxiliar.IdComision
            cm.Parameters("@IdComision").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdComision").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdComision", SqlDbType.Int).Value = objeComisionAuxiliar.IdComision
        End If
        cm.Parameters.Add("@IdAuxiliar", SqlDbType.Int).Value = objeComisionAuxiliar.IdAuxiliar
        cm.Parameters.Add("@PorcentajeInicial", SqlDbType.Decimal).Value = objeComisionAuxiliar.PorcentajeInicial
        cm.Parameters.Add("@PorcentajeFinal", SqlDbType.Decimal).Value = objeComisionAuxiliar.PorcentajeFinal
        cm.Parameters.Add("@PorcentajeComisionVehiculo", SqlDbType.Decimal).Value = objeComisionAuxiliar.PorcentajeComisionVehiculo
        cm.Parameters.Add("@Contado", SqlDbType.Float).Value = objeComisionAuxiliar.Contado
        cm.Parameters.Add("@CreditoCorriente", SqlDbType.Float).Value = objeComisionAuxiliar.CreditoCorriente
        cm.Parameters.Add("@DeUnoaTreinta", SqlDbType.Float).Value = objeComisionAuxiliar.De1a30dias
        cm.Parameters.Add("@DeTreintayunoaSesenta", SqlDbType.Float).Value = objeComisionAuxiliar.De31a60dias
        cm.Parameters.Add("@DeSesentayunoaMas", SqlDbType.Float).Value = objeComisionAuxiliar.De61amasdias
        cm.Parameters.Add("@PorcentajeCxR", SqlDbType.Decimal).Value = objeComisionAuxiliar.PorcentajeCxR
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeComisionAuxiliar.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeComisionAuxiliar.Um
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
