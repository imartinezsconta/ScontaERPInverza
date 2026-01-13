Imports System.Data.SqlClient
Imports Entidades

Public Class dfaTipoFactura : Inherits dConectarBD

    Public Sub spfaTipoFactura(objeTF As efaTipoFactura)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaTipoFactura", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeTF.IdEmpresa
        cm.Parameters.Add("@IdTipoFactura", SqlDbType.VarChar).Value = objeTF.IdTipoFactura
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeTF.Descripcion
        cm.Parameters.Add("@IdArchivoPlantilla", SqlDbType.Int).Value = objeTF.IdArchivoPlantilla
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTF.Uc
        cm.Parameters.Add("@AplicaDescuento", SqlDbType.Bit).Value = objeTF.AplicaDescuento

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
