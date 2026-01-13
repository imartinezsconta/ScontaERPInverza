Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorLiquidacion : Inherits dConectarBD
    Public Sub D_ColaboradorLiquidacion()
    End Sub
    Public Sub abColaboradorLiquidacion(ByVal objEntColaboradorLiquidacion As E_ColaboradorLiquidacion)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLiquidarColaborador"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntColaboradorLiquidacion.IdEmpresa
        cm.Parameters.Add("@IdLiquidacion", SqlDbType.Int).Value = objEntColaboradorLiquidacion.IdLiquidacion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntColaboradorLiquidacion.IdColaborador
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntColaboradorLiquidacion.IdNomina
        cm.Parameters.Add("@IdPlanilla", SqlDbType.Int).Value = objEntColaboradorLiquidacion.IdPlanilla
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = objEntColaboradorLiquidacion.Fecha
        cm.Parameters.Add("@FechaSalida", SqlDbType.Date).Value = objEntColaboradorLiquidacion.FechaSalida
        cm.Parameters.Add("@OtrasDeducciones", SqlDbType.Float).Value = objEntColaboradorLiquidacion.OtrasDeducciones
        cm.Parameters.Add("@Observaciones", SqlDbType.VarChar).Value = objEntColaboradorLiquidacion.Observaciones

        cm.Parameters.Add("@Liquidacion", SqlDbType.Float).Value = objEntColaboradorLiquidacion.Liquidacion
        cm.Parameters("@Liquidacion").SqlDbType = SqlDbType.Float
        cm.Parameters("@Liquidacion").Direction = ParameterDirection.Output
        cm.Parameters("@Liquidacion").Size = 50

        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntColaboradorLiquidacion.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntColaboradorLiquidacion.Um
        cm.Parameters.Add("@DiasVacaciones", SqlDbType.Float).Value = objEntColaboradorLiquidacion.DiasVacaciones
        cm.Parameters.Add("@SinIndemnizacion", SqlDbType.Bit).Value = objEntColaboradorLiquidacion.SinIndemnizacion
        cm.Parameters.Add("@VM", SqlDbType.Bit).Value = objEntColaboradorLiquidacion.VM
        cm.Parameters.Add("@MotivoRetiro", SqlDbType.VarChar).Value = objEntColaboradorLiquidacion.MotivoRetiro

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objEntColaboradorLiquidacion.Liquidacion = IIf(IsDBNull(cm.Parameters("@Liquidacion").Value), 0.00, cm.Parameters("@Liquidacion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
