Imports System.Data.SqlClient
Imports Entidades

Public Class D_Contrato : Inherits dConectarBD
    Public Sub D_Contrato()
    End Sub

    Public Sub abColaboradorContrato(ByVal objEntColContrato As E_ColaboradorContrato)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaboradorContrato", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntColContrato.IdEmpresa
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntColContrato.IdEmpleado
        cm.Parameters.Add("@IdTipoContrato", SqlDbType.Int).Value = objEntColContrato.IdTipoContrato
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objEntColContrato.Clasificacion
        cm.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = objEntColContrato.FechaInicio
        cm.Parameters.Add("@FechaFin", SqlDbType.Date).Value = objEntColContrato.FechaFin
        cm.Parameters.Add("@Condiciones", SqlDbType.Text).Value = objEntColContrato.Condiciones
        cm.Parameters.Add("@FechaRealizacion", SqlDbType.Date).Value = objEntColContrato.FechaRealizacion
        cm.Parameters.Add("@FechaFirma", SqlDbType.Date).Value = objEntColContrato.FechaFirma
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntColContrato.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntColContrato.Um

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
