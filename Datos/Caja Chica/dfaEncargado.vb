Imports Entidades
Imports System.Data.SqlClient

Public Class dfaEncargado : Inherits dConectarBD


    Public Sub SpfaEncargado(objeEncargados As efaEncargado)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "SpfaEncargado", .Connection = Conexion}

        cm.Parameters.Add("@Id_Empresa", SqlDbType.Int).Value = objeEncargados.IdEmpresa
        If objeEncargados.IdEncargado = 0 Then
            cm.Parameters.Add("@IdEncargado", SqlDbType.VarChar).Value = objeEncargados.IdEncargado
            cm.Parameters("@IdEncargado").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdEncargado").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdEncargado", SqlDbType.VarChar).Value = objeEncargados.IdEncargado
        End If
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeEncargados.IdEmpleado
        cm.Parameters.Add("@Encargado", SqlDbType.VarChar).Value = objeEncargados.Encargado
        cm.Parameters.Add("@Fecha_Inicio", SqlDbType.Date).Value = objeEncargados.Fecha_Inicio
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeEncargados.Moneda
        cm.Parameters.Add("@FondoAsignado", SqlDbType.Decimal).Value = objeEncargados.FondoAsignado
        cm.Parameters.Add("@CtaContableActivo", SqlDbType.VarChar).Value = objeEncargados.CtaContableActivo
        cm.Parameters.Add("@CtaContablePasivo", SqlDbType.VarChar).Value = objeEncargados.CtaContablePasivo
        cm.Parameters.Add("@CtaContableCxC", SqlDbType.VarChar).Value = objeEncargados.CtaContableCxC
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEncargados.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEncargados.IdEncargado = IIf(IsDBNull(cm.Parameters("@IdEncargado").Value), "-1", cm.Parameters("@IdEncargado").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
