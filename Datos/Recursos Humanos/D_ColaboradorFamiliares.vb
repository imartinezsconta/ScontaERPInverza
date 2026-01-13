Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class D_ColaboradorFamiliares : Inherits dConectarBD
    Public Sub D_ColaboradorFamiliares()
    End Sub

    Public Sub abColaboradorFamiliares(ByVal objEntCFamiliares As E_ColaboradorFamiliares)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaboradorFamiliares", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntCFamiliares.IdEmpresa
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntCFamiliares.IdEmpleado
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = objEntCFamiliares.Id
        cm.Parameters.Add("@NombreFamiliar", SqlDbType.VarChar).Value = objEntCFamiliares.NombreFamiliar
        cm.Parameters.Add("@Sexo", SqlDbType.VarChar).Value = objEntCFamiliares.Sexo
        cm.Parameters.Add("@Parentesco", SqlDbType.VarChar).Value = objEntCFamiliares.Parentesco
        cm.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = objEntCFamiliares.FechaNacimiento
        cm.Parameters.Add("@EstaVivo", SqlDbType.Bit).Value = objEntCFamiliares.EstaVivo
        cm.Parameters.Add("@EsBeneficiario", SqlDbType.BigInt).Value = objEntCFamiliares.EsBeneficiario
        cm.Parameters.Add("@AvisarEmergencia", SqlDbType.Bit).Value = objEntCFamiliares.AvisarEmergencia
        cm.Parameters.Add("@LugarTrabajo", SqlDbType.VarChar).Value = objEntCFamiliares.LugarTrabajo
        cm.Parameters.Add("@DireccionTrabajo", SqlDbType.VarChar).Value = objEntCFamiliares.DireccionTrabajo
        cm.Parameters.Add("@DireccionDomiciliar", SqlDbType.VarChar).Value = objEntCFamiliares.DireccionDomiciliar
        cm.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = objEntCFamiliares.Telefono
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntCFamiliares.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntCFamiliares.Um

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
