Imports Entidades
Imports System.Data.SqlClient

Public Class dTraslados : Inherits dConectarBD

    Public Sub acTraslados(objeTraslados As eTraslados, objeTrasladosD As eTrasladosDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spTraslados", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeTraslados.IdEmpresa
        If objeTraslados.IdTraslado = "Esperando..." Then
            cm.Parameters.Add("@IdTraslado", SqlDbType.VarChar).Value = objeTraslados.IdTraslado
            cm.Parameters("@IdTraslado").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdTraslado").Size = 50
            cm.Parameters("@IdTraslado").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTraslado", SqlDbType.VarChar).Value = objeTraslados.IdTraslado
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeTraslados.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = objeTraslados.Descripcion
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeTrasladosD.Id
        cm.Parameters.Add("@CodigoAlterno", SqlDbType.VarChar).Value = objeTrasladosD.CodigoAlterno
        cm.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objeTrasladosD.Cantidad
        cm.Parameters.Add("@Costo", SqlDbType.Float).Value = objeTrasladosD.Costo
        cm.Parameters.Add("@IdBodegaOrigen", SqlDbType.Int).Value = objeTraslados.IdBodegaOrigen
        cm.Parameters.Add("@ResponsableBO", SqlDbType.NVarChar).Value = objeTraslados.ResponsableBodegaOrigen
        cm.Parameters.Add("@IdBodegaDestino", SqlDbType.Int).Value = objeTraslados.IdBodegaDestino
        cm.Parameters.Add("@ResponsableBD", SqlDbType.NVarChar).Value = objeTraslados.ResponsableBodegaDestino
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTraslados.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeTraslados.Um
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeTrasladosD.IdCentroCosto

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeTraslados.IdTraslado = IIf(IsDBNull(cm.Parameters("@IdTraslado").Value), "Esperando...", cm.Parameters("@IdTraslado").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub AnularTraslado(IdTraslado As String, uc As String, um As String, idEmpresa As Integer)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciAnularTraslado", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = idEmpresa
        cm.Parameters.Add("@IdTraslado", SqlDbType.VarChar).Value = IdTraslado
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
