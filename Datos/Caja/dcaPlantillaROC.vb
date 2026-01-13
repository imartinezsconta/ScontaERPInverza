Imports Entidades
Imports System.Data.SqlClient

Public Class dcaPlantillaROC : Inherits dConectarBD

    Public Sub spcaPlantillaROC(objePROC As ecaPlantillaROC)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaPlantillaROC", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objePROC.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePROC.IdArchivo
            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objePROC.IdModulo
            cm.Parameters.Add("@Archivo", SqlDbType.VarChar).Value = objePROC.Archivo
            cm.Parameters.Add("@Papel", SqlDbType.VarChar).Value = objePROC.Papel
            cm.Parameters.Add("@Orientacion", SqlDbType.VarChar).Value = objePROC.Orientacion
            cm.Parameters.Add("@Letra", SqlDbType.VarChar).Value = objePROC.Letra
            cm.Parameters.Add("@Voucher", SqlDbType.Bit).Value = objePROC.Voucher
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePROC.Uc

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
