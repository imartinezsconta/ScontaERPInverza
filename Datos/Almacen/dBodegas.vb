Imports System.Data.SqlClient
Imports Entidades

Public Class dBodegas : Inherits dConectarBD

    Public Sub acBodegas(objeBodegas As eBodegas)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciBodegas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeBodegas.IdEmpresa
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeBodegas.IdBodega
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeBodegas.Descripcion
        cm.Parameters.Add("@Responsable", SqlDbType.VarChar).Value = objeBodegas.Responsable
        cm.Parameters.Add("@Ubicacion", SqlDbType.VarChar).Value = objeBodegas.Ubicacion
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeBodegas.Activa
        cm.Parameters.Add("@BodegaPrincipal", SqlDbType.Bit).Value = objeBodegas.BodegaPrincipal
        cm.Parameters.Add("@BodegaRegalias", SqlDbType.Bit).Value = objeBodegas.BodegaRegalias
        cm.Parameters.Add("@BodegaVentaCaja", SqlDbType.Bit).Value = objeBodegas.BodegaVenta
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeBodegas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeBodegas.Um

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
