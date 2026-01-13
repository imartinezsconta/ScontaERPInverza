Imports System.Data.SqlClient
Imports Entidades

Public Class D_AccionesPersonal : Inherits dConectarBD

    Public Sub D_AccionesPersonal()
    End Sub

    Public Sub abAP12(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spA12", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@AplicaLiquidacion", SqlDbType.Bit).Value = objEntAP.AplicaLiquidacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP11(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP11", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@Monto", SqlDbType.Money).Value = objEntAP.Monto
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@AplicaLiquidacion", SqlDbType.Bit).Value = objEntAP.AplicaLiquidacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP10(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP10", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@Monto", SqlDbType.Money).Value = objEntAP.Monto
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP9(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP9", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@Monto", SqlDbType.Money).Value = objEntAP.Monto
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP8(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP8", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objEntAP.Cantidad
        cm.Parameters.Add("@Monto", SqlDbType.Money).Value = objEntAP.Monto
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP7(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP7", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objEntAP.Cantidad
        cm.Parameters.Add("@Monto", SqlDbType.Money).Value = objEntAP.Monto
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP6(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP6", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objEntAP.Cantidad
        cm.Parameters.Add("@Monto", SqlDbType.Money).Value = objEntAP.Monto
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objEntAP.IdIngreso
        cm.Parameters.Add("@IdDeduccion", SqlDbType.Int).Value = objEntAP.IdDeduccion
        cm.Parameters.Add("@AplicaLiquidacion", SqlDbType.Bit).Value = objEntAP.AplicaLiquidacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP5(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP5", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@CA", SqlDbType.Int).Value = objEntAP.IdCargoActual
        cm.Parameters.Add("@NC", SqlDbType.Int).Value = objEntAP.IdNuevoCargo
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@AplicaLiquidacion", SqlDbType.Bit).Value = objEntAP.AplicaLiquidacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP4(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP4", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@SA", SqlDbType.Money).Value = objEntAP.SalarioAnterior
        cm.Parameters.Add("@SN", SqlDbType.Money).Value = objEntAP.NuevoSalario
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@AplicaLiquidacion", SqlDbType.Bit).Value = objEntAP.AplicaLiquidacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAP123(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAP123", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@IdContrato", SqlDbType.Int).Value = objEntAP.IdContrato
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@AplicaLiquidacion", SqlDbType.Bit).Value = objEntAP.AplicaLiquidacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Sub abAccionesPersonal(ByVal objEntAP As E_AccionesPersonal)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAccionesPersonal", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntAP.IdEmpresa
        cm.Parameters.Add("@IdAP", SqlDbType.Int).Value = objEntAP.IdAP
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntAP.IdEmpleado
        cm.Parameters.Add("@Aplicada", SqlDbType.Bit).Value = objEntAP.Aplicada
        cm.Parameters.Add("@IdTA", SqlDbType.Int).Value = objEntAP.IdTA
        cm.Parameters.Add("@SolicitadoPor", SqlDbType.VarChar).Value = objEntAP.SolicitadoPor
        cm.Parameters.Add("@AprobadoPor", SqlDbType.VarChar).Value = objEntAP.AprobadoPor
        cm.Parameters.Add("@FechaAprobado", SqlDbType.Date).Value = objEntAP.FechaAprobado
        cm.Parameters.Add("@FechaAccion", SqlDbType.Date).Value = objEntAP.FechaAccion
        cm.Parameters.Add("@IdContrato", SqlDbType.Int).Value = objEntAP.IdContrato
        cm.Parameters.Add("@IdTipoAusencia", SqlDbType.Int).Value = objEntAP.IdTipoAusencia
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objEntAP.Cantidad
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntAP.Comentarios
        cm.Parameters.Add("@AplicaLiquidacion", SqlDbType.Bit).Value = objEntAP.AplicaLiquidacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntAP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntAP.Um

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

    Public Function ListarDatos() As DataSet
        Dim cm As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spvAccionesPersonal"
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
        Return ds
    End Function
End Class
