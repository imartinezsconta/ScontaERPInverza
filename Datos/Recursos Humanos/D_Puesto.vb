Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_Puesto : Inherits dConectarBD
    Public Sub D_Puesto()
    End Sub

    Public Sub abPuesto(ByVal objEntPuesto As E_Puesto)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spPuestos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntPuesto.IdEmpresa
        cm.Parameters.Add("@IdPuesto", SqlDbType.Int).Value = objEntPuesto.IdPuesto
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntPuesto.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objEntPuesto.Activo
        cm.Parameters.Add("@JefeInmediato", SqlDbType.VarChar).Value = objEntPuesto.JefeInmediato
        cm.Parameters.Add("@DescripcionGeneral", SqlDbType.VarChar).Value = objEntPuesto.DescripcionGeneral
        cm.Parameters.Add("@Requisitos", SqlDbType.Text).Value = objEntPuesto.Requisitos
        cm.Parameters.Add("@SalarioActual", SqlDbType.Float).Value = objEntPuesto.SalarioActual
        cm.Parameters.Add("@SalarioDiario", SqlDbType.Float).Value = objEntPuesto.SalarioDiario
        cm.Parameters.Add("@Bonificacion", SqlDbType.Float).Value = objEntPuesto.Bonificacion
        cm.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objEntPuesto.IdIngreso
        cm.Parameters.Add("@Viatico", SqlDbType.Bit).Value = objEntPuesto.Viatico
        cm.Parameters.Add("@ValorViatico", SqlDbType.Float).Value = objEntPuesto.ValorViatico
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntPuesto.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntPuesto.Um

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
