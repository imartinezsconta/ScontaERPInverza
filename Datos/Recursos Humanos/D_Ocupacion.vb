Imports System.Data.SqlClient
Imports Entidades

Public Class D_Ocupacion : Inherits dConectarBD
    Public Sub D_Ocupacion()
    End Sub

    Public Sub abOcupacion(ByVal objEntOcupacion As E_Ocupacion)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spOcupacion", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntOcupacion.IdEmpresa
        cm.Parameters.Add("@IdOcupacion", SqlDbType.Int).Value = objEntOcupacion.IdOcupacion
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntOcupacion.Descripcion
        cm.Parameters.Add("@Profesional", SqlDbType.Bit).Value = objEntOcupacion.Profesional
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntOcupacion.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntOcupacion.Um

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
