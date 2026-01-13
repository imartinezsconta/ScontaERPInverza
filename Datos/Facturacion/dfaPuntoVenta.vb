Imports System.Data.SqlClient
Imports Entidades

Public Class dfaPuntoVenta : Inherits dConectarBD

    Public Sub spcaPuntoVenta(objecaPV As efaPuntoVenta)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaPuntoVenta", .Connection = Conexion}

        cmd.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objecaPV.IdEmpresa
        If objecaPV.IdPuntoVenta = 0 Then
            cmd.Parameters.Add("@IdPuntoVenta", SqlDbType.Int).Value = objecaPV.IdPuntoVenta
            cmd.Parameters("@IdPuntoVenta").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdPuntoVenta").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdPuntoVenta", SqlDbType.Int).Value = objecaPV.IdPuntoVenta
        End If
        cmd.Parameters.Add("@Responsable", SqlDbType.VarChar).Value = objecaPV.Responsable
        cmd.Parameters.Add("@Ubicacion", SqlDbType.VarChar).Value = objecaPV.Ubicacion
        cmd.Parameters.Add("@SerieFactura", SqlDbType.Char).Value = objecaPV.SerieFactura
        cmd.Parameters.Add("@Separador", SqlDbType.VarChar).Value = objecaPV.Separador
        cmd.Parameters.Add("@Longitud", SqlDbType.Int).Value = objecaPV.Longitud
        cmd.Parameters.Add("@UltimaFactura", SqlDbType.VarChar).Value = objecaPV.UltimaFactura
        cmd.Parameters.Add("@SerieROC", SqlDbType.VarChar).Value = objecaPV.SerieROC
        cmd.Parameters.Add("@SeparadorROC", SqlDbType.Char).Value = objecaPV.SeparadorROC
        cmd.Parameters.Add("@LongitudROC", SqlDbType.Int).Value = objecaPV.LongitudROC
        cmd.Parameters.Add("@UltimoROC", SqlDbType.VarChar).Value = objecaPV.UltimoROC

        cmd.Parameters.Add("@SerieNC", SqlDbType.VarChar).Value = objecaPV.SerieNC
        cmd.Parameters.Add("@SeparadorNC", SqlDbType.Char).Value = objecaPV.SeparadorNC
        cmd.Parameters.Add("@LongitudNC", SqlDbType.Int).Value = objecaPV.LongitudNC
        cmd.Parameters.Add("@UltimaNC", SqlDbType.VarChar).Value = objecaPV.UltimaNC

        cmd.Parameters.Add("@SerieND", SqlDbType.VarChar).Value = objecaPV.SeparadorND
        cmd.Parameters.Add("@SeparadorND", SqlDbType.Char).Value = objecaPV.SeparadorND
        cmd.Parameters.Add("@LongitudND", SqlDbType.Int).Value = objecaPV.LongitudND
        cmd.Parameters.Add("@UltimaND", SqlDbType.VarChar).Value = objecaPV.UltimaND

        cmd.Parameters.Add("@ItemsxFactura", SqlDbType.Int).Value = objecaPV.ItemsxFactura
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = objecaPV.Activo
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objecaPV.Uc

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objecaPV.IdPuntoVenta = IIf(IsDBNull(cmd.Parameters("@IdPuntoVenta").Value), 0, cmd.Parameters("@IdPuntoVenta").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
