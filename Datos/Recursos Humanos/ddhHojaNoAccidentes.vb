Imports System.Data.SqlClient
Imports Entidades

Public Class ddhHojaNoAccidentes : Inherits dConectarBD

    Public Sub spdhHojaNoAccidentes(objeHNA As edhHojaNoAccidentes)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhHojaNoAccidentes", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeHNA.IdEmpresa
        cm.Parameters.Add("@IdHojaNA", SqlDbType.Int).Value = objeHNA.IdHojaNA
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeHNA.Fecha
        cm.Parameters.Add("@CodigoEmpresa", SqlDbType.VarChar).Value = objeHNA.CodigoEmpresa
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objeHNA.RazonSocial
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objeHNA.Direccion
        cm.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = objeHNA.IdDepartamento
        cm.Parameters.Add("@IdMunicipio", SqlDbType.Int).Value = objeHNA.IdMunicipio
        cm.Parameters.Add("@RepresentanteLegal", SqlDbType.VarChar).Value = objeHNA.RepresentanteLegal
        cm.Parameters.Add("@CargoEmpresa", SqlDbType.VarChar).Value = objeHNA.CargoEmpresa
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeHNA.Uc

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
