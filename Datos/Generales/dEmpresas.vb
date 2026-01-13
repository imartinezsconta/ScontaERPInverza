Imports System.Data.SqlClient
Imports Entidades

Public Class dEmpresas : Inherits dConectarBD
    Public Sub dEmpresas()
    End Sub

    Public Sub ac_Empresas(ByVal objEmpresas As ecEmpresas)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spEmpresa", .Connection = Conexion}

        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objEmpresas.IdCliente
        cm.Parameters.Add("@IdEmpresas", SqlDbType.VarChar).Value = objEmpresas.IdEmpresa
        cm.Parameters.Add("@RUC", SqlDbType.VarChar).Value = objEmpresas.RUC
        cm.Parameters.Add("@Cedula", SqlDbType.VarChar).Value = objEmpresas.Cedula
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objEmpresas.RazonSocial
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objEmpresas.Direccion
        cm.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = objEmpresas.Telefono
        cm.Parameters.Add("@GerenteGeneral", SqlDbType.VarChar).Value = objEmpresas.GerenteGeneral
        cm.Parameters.Add("@FactorIR", SqlDbType.Money).Value = objEmpresas.FactorIR
        cm.Parameters.Add("@Logo", SqlDbType.Image).Value = objEmpresas.Logo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEmpresas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEmpresas.Um
        cm.Parameters.Add("@IdClasificacion", SqlDbType.Int).Value = objEmpresas.IdClasificacion
        cm.Parameters.Add("@ImpresionVoucher", SqlDbType.Bit).Value = objEmpresas.ImpresionVoucher
        cm.Parameters.Add("@AutorizacionDGI", SqlDbType.VarChar).Value = objEmpresas.AutorizacionDGI
        cm.Parameters.Add("@UtilizaCC", SqlDbType.Bit).Value = objEmpresas.UtilizaCC
        cm.Parameters.Add("@Servicios", SqlDbType.Bit).Value = objEmpresas.Servicios
        cm.Parameters.Add("@AltoLogo", SqlDbType.Float).Value = objEmpresas.AltoLogo
        cm.Parameters.Add("@AnchoLogo", SqlDbType.Float).Value = objEmpresas.AnchoLogo
        cm.Parameters.Add("@RegistraVehiculos", SqlDbType.Bit).Value = objEmpresas.RegistraVehiculos
        cm.Parameters.Add("@CostoAdministrativo", SqlDbType.Float).Value = objEmpresas.CostoAdministrativo
        cm.Parameters.Add("@MargenUtilidad", SqlDbType.Float).Value = objEmpresas.MargenUtilidad
        cm.Parameters.Add("@NombreCheque", SqlDbType.VarChar).Value = objEmpresas.NombreCheque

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

    Public Function ImprimirEmpresas() As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirEmpresas"
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function
End Class
