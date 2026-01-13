Imports Entidades
Imports System.Data.SqlClient

Public Class dbcCheques : Inherits dConectarBD

    Public Sub spbcPlantillaCheques(objePlantillaCheques As ebcCheques)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcCheques", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objePlantillaCheques.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePlantillaCheques.IdArchivo
            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objePlantillaCheques.IdModulo
            cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objePlantillaCheques.IdBanco
            cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objePlantillaCheques.IdCuenta
            cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objePlantillaCheques.NoCuenta
            cm.Parameters.Add("@Archivo", SqlDbType.VarChar).Value = objePlantillaCheques.Archivo
            cm.Parameters.Add("@Papel", SqlDbType.VarChar).Value = objePlantillaCheques.Papel
            cm.Parameters.Add("@Orientacion", SqlDbType.VarChar).Value = objePlantillaCheques.Orientacion
            cm.Parameters.Add("@Letra", SqlDbType.VarChar).Value = objePlantillaCheques.Letra
            cm.Parameters.Add("@Voucher", SqlDbType.Bit).Value = objePlantillaCheques.Voucher
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePlantillaCheques.Uc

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
