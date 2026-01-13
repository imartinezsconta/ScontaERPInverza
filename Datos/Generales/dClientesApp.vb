Imports System.Data.SqlClient
Imports Entidades

Public Class dClientesApp : Inherits dConectarBD

    Public Sub spClientesRentas(objeCxR As eClientesApp)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "sp_clientes", .Connection = Conexion}

        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeCxR.IdCliente
        cm.Parameters.Add("@RUCCedula", SqlDbType.VarChar).Value = objeCxR.RUCCedula
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objeCxR.RazonSocial
        cm.Parameters.Add("@GerenteGeneral", SqlDbType.VarChar).Value = objeCxR.GerenteGeneral
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objeCxR.Direccion
        cm.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = objeCxR.Telefono
        cm.Parameters.Add("@Celular", SqlDbType.VarChar).Value = objeCxR.Celular
        cm.Parameters.Add("@Correo", SqlDbType.VarChar).Value = objeCxR.Correo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCxR.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeCxR.Uc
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
