Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorNominaNeto : Inherits dConectarBD
    Public Sub D_ColaboradorNominaNeto()
    End Sub

    Public Sub abColaboradorNominaNeto(ByVal objEntColaboradorNNeto As E_ColaboradorNominaNeto)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spColaboradorNominaNeto"
        cm.Connection = Conexion
        cm.Parameters.Add("@Comprobante", SqlDbType.Int).Value = objEntColaboradorNNeto.Comprobante
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = objEntColaboradorNNeto.IdEmpleado
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntColaboradorNNeto.IdNomina
        cm.Parameters.Add("@Numero", SqlDbType.Int).Value = objEntColaboradorNNeto.Numero
        cm.Parameters.Add("@DiasTrabajados", SqlDbType.Float).Value = objEntColaboradorNNeto.DiasTrabajados
        cm.Parameters.Add("@SalarioMensual", SqlDbType.Money).Value = objEntColaboradorNNeto.SalarioMensual
        cm.Parameters.Add("@TotalDevengado", SqlDbType.Money).Value = objEntColaboradorNNeto.TotalDevengado
        cm.Parameters.Add("@TotalDeducido", SqlDbType.Money).Value = objEntColaboradorNNeto.TotalDeducido
        cm.Parameters.Add("@NetoaPagar", SqlDbType.Money).Value = objEntColaboradorNNeto.NetoaPagar
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objEntColaboradorNNeto.IdBanco
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objEntColaboradorNNeto.Cuenta
        cm.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = objEntColaboradorNNeto.IdDepartamento
        cm.Parameters.Add("@IdPuesto", SqlDbType.Int).Value = objEntColaboradorNNeto.IdPuesto
        cm.Parameters.Add("@Calculado", SqlDbType.Bit).Value = objEntColaboradorNNeto.Calculado
        cm.Parameters.Add("@Aprobado", SqlDbType.Bit).Value = objEntColaboradorNNeto.Aprobado
        cm.Parameters.Add("@Indemnizacion", SqlDbType.Money).Value = objEntColaboradorNNeto.Indemnizacion
        cm.Parameters.Add("@Vacaciones", SqlDbType.Money).Value = objEntColaboradorNNeto.Vacaciones
        cm.Parameters.Add("@Aguinaldo", SqlDbType.Money).Value = objEntColaboradorNNeto.Aguinaldo
        cm.Parameters.Add("@PorHoras", SqlDbType.Bit).Value = objEntColaboradorNNeto.PorHoras
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntColaboradorNNeto.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntColaboradorNNeto.Um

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
