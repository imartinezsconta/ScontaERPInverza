Imports System.Data.SqlClient
Imports Entidades

Public Class dafClasificacion : Inherits dConectarBD

    Public Sub spafClasificacion(ByVal objeafClasificacion As eafClasificacion)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spafClasificacion", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeafClasificacion.IdEmpresa
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objeafClasificacion.Clasificacion
        cm.Parameters.Add("@ClasificacionPadre", SqlDbType.VarChar).Value = objeafClasificacion.ClasificacionPadre
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = objeafClasificacion.Nivel
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeafClasificacion.Descripcion
        cm.Parameters.Add("@Abreviacion", SqlDbType.VarChar).Value = objeafClasificacion.Abrevicacion
        cm.Parameters.Add("@VidaUtil", SqlDbType.Int).Value = objeafClasificacion.VidaUtil
        cm.Parameters.Add("@Transaccional", SqlDbType.Bit).Value = objeafClasificacion.Transaccional
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeafClasificacion.Activa
        cm.Parameters.Add("@CCRevaluacion", SqlDbType.VarChar).Value = objeafClasificacion.CCRevaluacion
        cm.Parameters.Add("@CCActivo", SqlDbType.VarChar).Value = objeafClasificacion.CCActivo
        cm.Parameters.Add("@CCDepAcum", SqlDbType.VarChar).Value = objeafClasificacion.CCDepAcum
        cm.Parameters.Add("@CCGastosDep", SqlDbType.VarChar).Value = objeafClasificacion.CCGastosDep
        cm.Parameters.Add("@CCGananciaVenta", SqlDbType.VarChar).Value = objeafClasificacion.CCGananciaVenta
        cm.Parameters.Add("@CCPerdidaVenta", SqlDbType.VarChar).Value = objeafClasificacion.CCPerdidaVenta
        cm.Parameters.Add("@CCCaja", SqlDbType.VarChar).Value = objeafClasificacion.CCCaja
        cm.Parameters.Add("@CCGastosDonacion", SqlDbType.VarChar).Value = objeafClasificacion.CCGastosDonacion
        cm.Parameters.Add("@CCPerdidaDaño", SqlDbType.VarChar).Value = objeafClasificacion.CCPerdidaDaño
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeafClasificacion.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeafClasificacion.Um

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
