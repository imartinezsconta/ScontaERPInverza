Imports Entidades
Imports System.Data.SqlClient

Public Class dModulos : Inherits dConectarBD

    Public Sub dModulos()
    End Sub

    Public Sub spModulos(objeModulos As cModulos)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .Connection = Conexion, .CommandText = "spModulos"}

        If objeModulos.IdModulo = 0 Then
            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objeModulos.IdModulo
            cm.Parameters("@IdModulo").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdModulo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objeModulos.IdModulo
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeModulos.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeModulos.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeModulos.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeModulos.IdModulo = IIf(IsDBNull(cm.Parameters("@IdModulo").Value), 0, cm.Parameters("@IdModulo").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try

    End Sub

End Class
