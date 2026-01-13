Imports System.Data.SqlClient
Imports Entidades

Public Class D_Nomina : Inherits dConectarBD
    Public Sub D_Nomina()
    End Sub

    Public Sub abNomina(ByVal objEntNomina As E_Nomina)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spNomina"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntNomina.IdEmpresa
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntNomina.IdNomina
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objEntNomina.Activa
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objEntNomina.Descripcion
        cm.Parameters.Add("@TipoNomina", SqlDbType.VarChar).Value = objEntNomina.TipoNomina
        cm.Parameters.Add("@NoPatronal", SqlDbType.VarChar).Value = objEntNomina.NoPatronal
        cm.Parameters.Add("@SalarioMinimo", SqlDbType.Money).Value = objEntNomina.SalarioMinimo
        cm.Parameters.Add("@PlanillasGeneradas", SqlDbType.SmallInt).Value = objEntNomina.PlanillasGeneradas
        cm.Parameters.Add("@MesActual", SqlDbType.VarChar).Value = objEntNomina.MesActual
        cm.Parameters.Add("@FechaInicial", SqlDbType.DateTime).Value = objEntNomina.FechaInicial
        cm.Parameters.Add("@FechaFinal", SqlDbType.DateTime).Value = objEntNomina.FechaFinal
        cm.Parameters.Add("@Dias", SqlDbType.Int).Value = objEntNomina.Dias
        cm.Parameters.Add("@FechaPago", SqlDbType.DateTime).Value = objEntNomina.FechaPago
        cm.Parameters.Add("@EstadoNomina", SqlDbType.VarChar).Value = objEntNomina.EstadoNomina
        cm.Parameters.Add("@Elabora", SqlDbType.NVarChar).Value = objEntNomina.Elabora
        cm.Parameters.Add("@Revisa", SqlDbType.NVarChar).Value = objEntNomina.Revisa
        cm.Parameters.Add("@Autoriza", SqlDbType.NVarChar).Value = objEntNomina.Autoriza
        cm.Parameters.Add("@Beneficiario", SqlDbType.VarChar).Value = objEntNomina.Beneficiario
        cm.Parameters.Add("@CuentaContablePago", SqlDbType.VarChar).Value = objEntNomina.CuentaContablePago
        cm.Parameters.Add("@CuentaContableLiq", SqlDbType.VarChar).Value = objEntNomina.CuentaContableLiq
        cm.Parameters.Add("@Banco", SqlDbType.VarChar).Value = objEntNomina.Banco
        cm.Parameters.Add("@CuentaBanco", SqlDbType.VarChar).Value = objEntNomina.CuentaBanco
        cm.Parameters.Add("@ContactoBanco", SqlDbType.VarChar).Value = objEntNomina.ContactoBanco
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntNomina.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntNomina.Um
        cm.Parameters.Add("@CuentaContablePagoAguinaldo", SqlDbType.VarChar).Value = objEntNomina.CuentaContablePagoAguinaldo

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

    Public Function ListarDatos() As DataSet
        Dim cm As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spvNomina"
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
        Return ds
    End Function
End Class
