Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_Liquidacion : Inherits dConectarBD
    Public Sub D_Liquidacion()
    End Sub

    Public Sub abLiquidacion(ByVal objEntLiquidacion As E_Liquidacion)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spLiquidacion"
        cm.Connection = Conexion
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objEntLiquidacion.Id
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntLiquidacion.IdEmpleado
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntLiquidacion.IdNomina
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = objEntLiquidacion.Fecha
        cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objEntLiquidacion.NombreCompleto
        cm.Parameters.Add("@IdPuesto", SqlDbType.Int).Value = objEntLiquidacion.IdPuesto
        cm.Parameters.Add("@NombrePuesto", SqlDbType.VarChar).Value = objEntLiquidacion.NombrePuesto
        cm.Parameters.Add("@FechaIngreso", SqlDbType.Date).Value = objEntLiquidacion.FechaIngreso
        cm.Parameters.Add("@FechaSalida", SqlDbType.Date).Value = objEntLiquidacion.FechaSalida
        cm.Parameters.Add("@Motivo", SqlDbType.VarChar).Value = objEntLiquidacion.Motivo
        cm.Parameters.Add("@SalarioMensual", SqlDbType.Money).Value = objEntLiquidacion.SalarioMensual
        cm.Parameters.Add("@DiasPeriodo", SqlDbType.Float).Value = objEntLiquidacion.DiasPeriodo
        cm.Parameters.Add("@TiempoLaborado", SqlDbType.VarChar).Value = objEntLiquidacion.TiempoLaborado
        cm.Parameters.Add("@DiasIndem", SqlDbType.Float).Value = objEntLiquidacion.DiasIndemnizacion
        cm.Parameters.Add("@Indem", SqlDbType.Money).Value = objEntLiquidacion.Indemnizacion
        cm.Parameters.Add("@CantidadVacaciones", SqlDbType.Float).Value = objEntLiquidacion.CantidadVacaciones
        cm.Parameters.Add("@Vacaciones", SqlDbType.Money).Value = objEntLiquidacion.Vacaciones
        cm.Parameters.Add("@Aguinaldo", SqlDbType.Money).Value = objEntLiquidacion.Aguinaldo
        cm.Parameters.Add("@ValirAguinaldo", SqlDbType.Money).Value = objEntLiquidacion.ValorAguinaldo
        cm.Parameters.Add("@TotalIngresos", SqlDbType.Money).Value = objEntLiquidacion.TotalIngresos
        cm.Parameters.Add("@TotalEgresos", SqlDbType.Money).Value = objEntLiquidacion.TotalEgresos
        cm.Parameters.Add("@NetoaPagar", SqlDbType.Money).Value = objEntLiquidacion.NetoaPagar
        cm.Parameters.Add("@Firma1", SqlDbType.VarChar).Value = objEntLiquidacion.Firma1
        cm.Parameters.Add("@Firma2", SqlDbType.VarChar).Value = objEntLiquidacion.Firma2
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntLiquidacion.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntLiquidacion.Um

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
