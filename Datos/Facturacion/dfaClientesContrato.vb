Imports System.Data.SqlClient
Imports Entidades

Public Class dfaClientesContrato : Inherits dConectarBD
    Public Sub dfaClientesContrato()
    End Sub

    Public Sub spClientesContrato(ByVal objEntClienteContrato As efaClientesContrato)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spClientesContrato", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntClienteContrato.IdEmpresa
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objEntClienteContrato.IdCliente
        cm.Parameters.Add("@IdTipoContrato", SqlDbType.Int).Value = objEntClienteContrato.IdTipoContrato
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objEntClienteContrato.Clasificacion
        cm.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = objEntClienteContrato.FechaInicio
        cm.Parameters.Add("@FechaFin", SqlDbType.Date).Value = objEntClienteContrato.FechaFin
        cm.Parameters.Add("@Condiciones", SqlDbType.Text).Value = objEntClienteContrato.Condiciones
        cm.Parameters.Add("@FechaRealizacion", SqlDbType.Date).Value = objEntClienteContrato.FechaRealizacion
        cm.Parameters.Add("@FechaFirma", SqlDbType.Date).Value = objEntClienteContrato.FechaFirma
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntClienteContrato.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntClienteContrato.Um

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
