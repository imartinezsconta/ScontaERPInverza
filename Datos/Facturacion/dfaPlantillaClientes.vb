Imports Entidades
Imports System.Data.SqlClient

Public Class dfaPlantillaClientes : Inherits dConectarBD

    Public Sub spfaPlantillaClientes(objePlantillaClientes As efaPlantillaClientes)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaPlantillaClientes", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objePlantillaClientes.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePlantillaClientes.IdArchivo
            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objePlantillaClientes.IdModulo
            cm.Parameters.Add("@Archivo", SqlDbType.VarChar).Value = objePlantillaClientes.Archivo
            cm.Parameters.Add("@Papel", SqlDbType.VarChar).Value = objePlantillaClientes.Papel
            cm.Parameters.Add("@Orientacion", SqlDbType.VarChar).Value = objePlantillaClientes.Orientacion
            cm.Parameters.Add("@Letra", SqlDbType.VarChar).Value = objePlantillaClientes.Letra
            cm.Parameters.Add("@Voucher", SqlDbType.Bit).Value = objePlantillaClientes.Voucher
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePlantillaClientes.Uc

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
