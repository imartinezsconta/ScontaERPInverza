Imports System.Data.SqlClient
Imports Entidades

Public Class dfaClientes : Inherits dConectarBD

    Public Sub spfaClientes(objeCxR As efaClientes)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaClientes", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCxR.IdEmpresa
        If objeCxR.IdCliente = 0 Then
            cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeCxR.IdCliente
            cm.Parameters("@IdCliente").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdCliente").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdCliente", SqlDbType.VarChar).Value = objeCxR.IdCliente
        End If

        cm.Parameters.Add("@RUCCedula", SqlDbType.VarChar).Value = objeCxR.RUCCedula
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objeCxR.RazonSocial
        cm.Parameters.Add("@IdDescuento", SqlDbType.Int).Value = objeCxR.IdDescuento
        cm.Parameters.Add("@Contacto", SqlDbType.VarChar).Value = objeCxR.Contacto
        cm.Parameters.Add("@Correo", SqlDbType.VarChar).Value = objeCxR.Correo
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objeCxR.Direccion
        cm.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = objeCxR.Telefono
        cm.Parameters.Add("@Celular", SqlDbType.VarChar).Value = objeCxR.Celular
        cm.Parameters.Add("@CCredito", SqlDbType.VarChar).Value = objeCxR.CuentaContable
        cm.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = objeCxR.IdDepartamento
        cm.Parameters.Add("@IdMunicipio", SqlDbType.Int).Value = objeCxR.IdMunicipio
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeCxR.DiasCredito
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCxR.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeCxR.Um
        cm.Parameters.Add("@IdClienteOrigen", SqlDbType.VarChar).Value = objeCxR.IdClienteOrigen
        cm.Parameters.Add("@IdNivelAcademico", SqlDbType.Int).Value = objeCxR.IdNivelAcademico
        cm.Parameters.Add("@IdGrado", SqlDbType.Int).Value = objeCxR.IdGrado
        cm.Parameters.Add("@IdLimiteCredito", SqlDbType.Int).Value = objeCxR.IdLimiteCredito
        cm.Parameters.Add("@IdZonaGeografica", SqlDbType.Int).Value = objeCxR.IdZonaGeografica
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeCxR.Activo
        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeCxR.IdVendedor

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeCxR.IdCliente = IIf(IsDBNull(cm.Parameters("@IdCliente").Value), 0, cm.Parameters("@IdCliente").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

End Class
