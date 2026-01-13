Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorPrestamo : Inherits dConectarBD
    Public Sub D_ColaboradorPrestamo()
    End Sub

    Public Sub abColaboradorPrestamo(ByVal objEntCPrestamo As E_ColaboradorPrestamo)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaboradorPrestamo", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntCPrestamo.IdEmpresa
        If objEntCPrestamo.IdPrestamo = 0 Then
            cm.Parameters.Add("@IdPrestamo", SqlDbType.Int).Value = objEntCPrestamo.IdPrestamo
            cm.Parameters("@IdPrestamo").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdPrestamo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdPrestamo", SqlDbType.Int).Value = objEntCPrestamo.IdPrestamo
        End If
        cm.Parameters.Add("@IdDeduccion", SqlDbType.Int).Value = objEntCPrestamo.IdDeduccion
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntCPrestamo.IdEmpleado
        cm.Parameters.Add("@CCEmpleado", SqlDbType.VarChar).Value = objEntCPrestamo.CCEmpleado
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objEntCPrestamo.Clasificacion
        cm.Parameters.Add("@IdTipoPrestamo", SqlDbType.Int).Value = objEntCPrestamo.IdTipoPrestamo
        cm.Parameters.Add("@FechaPrestamo", SqlDbType.Date).Value = objEntCPrestamo.FechaPrestamo
        cm.Parameters.Add("@MontoPrestamo", SqlDbType.Float).Value = objEntCPrestamo.MontoPrestamo
        cm.Parameters.Add("@CantidadCuotas", SqlDbType.Int).Value = objEntCPrestamo.CantidadCuotas
        cm.Parameters.Add("@Cuotas", SqlDbType.Float).Value = objEntCPrestamo.Cuotas
        cm.Parameters.Add("@Pagado", SqlDbType.Bit).Value = objEntCPrestamo.Pagado
        cm.Parameters.Add("@Moneda", SqlDbType.Char).Value = objEntCPrestamo.Moneda
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntCPrestamo.Comentarios
        cm.Parameters.Add("@TipoNomina", SqlDbType.Char).Value = objEntCPrestamo.TipoCuota
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCPrestamo.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCPrestamo.Um
        cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objEntCPrestamo.IdBanco
        cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objEntCPrestamo.IdCuenta
        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objEntCPrestamo.NoCuenta

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objEntCPrestamo.IdPrestamo = cm.Parameters("@IdPrestamo").Value
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
