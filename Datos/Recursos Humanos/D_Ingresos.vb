Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_Ingresos : Inherits dConectarBD
    Public Sub D_Ingresos()
    End Sub

    Public Sub abIngresos(ByVal objEntIngresos As E_Ingresos)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spIngresos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntIngresos.IdEmpresa
        cm.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objEntIngresos.IdIngreso
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntIngresos.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objEntIngresos.Activo
        cm.Parameters.Add("@SujetoINSS", SqlDbType.Bit).Value = objEntIngresos.SujetoINSS
        cm.Parameters.Add("@SujetoIR", SqlDbType.Bit).Value = objEntIngresos.SujetoIR
        cm.Parameters.Add("@SujetoAguinaldo", SqlDbType.Bit).Value = objEntIngresos.SujetoAguinaldo
        cm.Parameters.Add("@AP", SqlDbType.Bit).Value = objEntIngresos.AP
        cm.Parameters.Add("@Proporcion", SqlDbType.Float).Value = objEntIngresos.Proporcion
        cm.Parameters.Add("@RestaDiasTrab", SqlDbType.Bit).Value = objEntIngresos.RestaDiasTrabajados
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objEntIngresos.Clasificacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntIngresos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntIngresos.Um
        cm.Parameters.Add("@ExcluirSalProm", SqlDbType.Bit).Value = objEntIngresos.ExcluirSalarioProm
        cm.Parameters.Add("@AcumulaVacaciones", SqlDbType.Bit).Value = objEntIngresos.AcumulaVacaciones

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
