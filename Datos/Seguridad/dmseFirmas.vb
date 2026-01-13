Imports Entidades
Imports System.Data.SqlClient

Public Class dmseFirmas : Inherits dConectarBD
    Public Sub dspmseFirmas(objeFirmas As emseFirmas)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmseFirmas", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeFirmas.IdEmpresa
            If objeFirmas.IdFirma = 0 Then
                cm.Parameters.Add("@IdFirma", SqlDbType.Int).Value = objeFirmas.IdFirma
                cm.Parameters("@IdFirma").SqlDbType = SqlDbType.Int
                cm.Parameters("@IdFirma").Size = 50
                cm.Parameters("@IdFirma").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@IdFirma", SqlDbType.Int).Value = objeFirmas.IdFirma
            End If

            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objeFirmas.IdModulo
            cm.Parameters.Add("@ElaboradoPor", SqlDbType.VarChar).Value = objeFirmas.ElaboradoPor
            cm.Parameters.Add("@ElaboradoPorCargo", SqlDbType.VarChar).Value = objeFirmas.ElaboradoCargo
            cm.Parameters.Add("@RevisadoPor", SqlDbType.VarChar).Value = objeFirmas.RevisadoPor
            cm.Parameters.Add("@RevisadoPorCargo", SqlDbType.VarChar).Value = objeFirmas.RevisadoCargo
            cm.Parameters.Add("@AutorizadoPor", SqlDbType.VarChar).Value = objeFirmas.AutorizadoPor
            cm.Parameters.Add("@AutorizadoPorCargo", SqlDbType.VarChar).Value = objeFirmas.AutorizadoCargo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFirmas.Uc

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
