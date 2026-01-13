Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class dTipoAsiento : Inherits dConectarBD
    Public Sub dTipoAsiento()
    End Sub

    Public Sub ac_TipoAsiento(ByVal objTipoAsiento As e_cTipoAsiento)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spTipoAsiento"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objTipoAsiento.IdEmpresa
        cm.Parameters.Add("@TipoAsiento", SqlDbType.Int).Value = objTipoAsiento.TipoAsiento
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objTipoAsiento.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objTipoAsiento.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objTipoAsiento.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objTipoAsiento.Um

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

    Public Function ImprimirTA() As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirTA"
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function
End Class
