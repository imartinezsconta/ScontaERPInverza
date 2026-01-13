Imports System.Data.SqlClient
Imports Entidades
Public Class dfa_ZonaGeografica : Inherits dConectarBD
    Public Sub spcCZonaGeografica(objeEP As efaZonaGeografica)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaZonaGeografica", .Connection = Conexion}
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeEP.IdEmpresa
        cm.Parameters.Add("@IdZonaGeografica", SqlDbType.VarChar).Value = objeEP.IdZonaGeografica
        cm.Parameters.Add("@ZonaGeografica", SqlDbType.NVarChar).Value = objeEP.ZonaGeografica
        cm.Parameters.Add("@Descripcion", SqlDbType.NVarChar).Value = objeEP.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeEP.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeEP.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEP.IdZonaGeografica = IIf(IsDBNull(cm.Parameters("@IdZonaGeografica").Value), "0", cm.Parameters("@IdZonaGeografica").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
