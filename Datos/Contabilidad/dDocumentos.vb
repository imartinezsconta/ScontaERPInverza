Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class dDocumentos : Inherits dConectarBD
    Public Sub dDocumentos()
    End Sub

    Public Sub ac_Documentos(ByVal objDocumentos As e_cDocumentos)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spDocumentos"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objDocumentos.IdEmpresa
        cm.Parameters.Add("@TipoDocumento", SqlDbType.Int).Value = objDocumentos.TipoDocumento
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objDocumentos.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objDocumentos.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objDocumentos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objDocumentos.Um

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

    Public Function ImprimirDocumentos() As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirDocumentos"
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
