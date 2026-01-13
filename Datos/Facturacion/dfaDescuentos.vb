Imports System.Data.SqlClient
Imports Entidades

Public Class dfaDescuentos : Inherits dConectarBD

    Public Sub spfaDescuentos(objeDescuentos As efaDescuentos)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaDescuentos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeDescuentos.IdEmpresa
        If objeDescuentos.IdDescuento = 0 Then
            cm.Parameters.Add("@IdDescuento", SqlDbType.Int).Value = objeDescuentos.IdDescuento
            cm.Parameters("@IdDescuento").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdDescuento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdDescuento", SqlDbType.VarChar).Value = objeDescuentos.IdDescuento
        End If

        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeDescuentos.Descripcion
        cm.Parameters.Add("@Porcentaje", SqlDbType.Float).Value = objeDescuentos.Porcentaje
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeDescuentos.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeDescuentos.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeDescuentos.IdDescuento = IIf(IsDBNull(cm.Parameters("@IdDescuento").Value), 0, cm.Parameters("@IdDescuento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

End Class
