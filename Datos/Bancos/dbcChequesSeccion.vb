Imports Entidades
Imports System.Data.SqlClient

Public Class dbcChequesSeccion : Inherits dConectarBD
    Public Sub spbcChequesSeccion(objePSC As ebcChequesSeccion)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcChequesSeccion", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objePSC.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePSC.IdArchivo
            cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objePSC.IdBanco
            cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objePSC.IdCuenta
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objePSC.IdSeccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objePSC.Nombre
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objePSC.Alto
            cm.Parameters.Add("@Activo", SqlDbType.VarChar).Value = objePSC.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePSC.Uc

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
