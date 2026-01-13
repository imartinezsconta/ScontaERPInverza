Imports System.Data.SqlClient
Imports Entidades
Public Class dfa_AuxiliaresVendedor : Inherits dConectarBD
    Public Sub spfaAuxiliarVendedor(objeAuxiliaresVendedores As efa_AuxiliaresVendedor)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaAuxiliarVendedor", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeAuxiliaresVendedores.IdEmpresa
        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeAuxiliaresVendedores.IdVendedor
        If objeAuxiliaresVendedores.IdAuxiliar = 0 Then
            cm.Parameters.Add("@IdAuxiliar", SqlDbType.Int).Value = objeAuxiliaresVendedores.IdAuxiliar
            cm.Parameters("@IdAuxiliar").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdAuxiliar").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdAuxiliar", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.IdAuxiliar
        End If
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeAuxiliaresVendedores.IdEmpleado
        cm.Parameters.Add("@Cedula", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Cedula
        cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.NombreCompleto
        cm.Parameters.Add("@Correo", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Correo
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Direccion
        cm.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Telefono
        cm.Parameters.Add("@Celular", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Celular
        cm.Parameters.Add("@VendedorPorDefecto", SqlDbType.Bit).Value = objeAuxiliaresVendedores.VendedorporDefecto
        cm.Parameters.Add("@CxP", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.CxP
        cm.Parameters.Add("@IdPuntoVenta", SqlDbType.Int).Value = objeAuxiliaresVendedores.IdPuntoVenta
        cm.Parameters.Add("@TipoVendedor", SqlDbType.NVarChar).Value = objeAuxiliaresVendedores.TipoVendedor
        cm.Parameters.Add("@IdZonaGeograficar", SqlDbType.Int).Value = objeAuxiliaresVendedores.IdZonaGeografica
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Um
        cm.Parameters.Add("@Login", SqlDbType.VarChar).Value = objeAuxiliaresVendedores.Login
        cm.Parameters.Add("@ComisionGeneral", SqlDbType.Bit).Value = objeAuxiliaresVendedores.ComisionGeneral
        cm.Parameters.Add("@ComisionxRecuperacion", SqlDbType.Bit).Value = objeAuxiliaresVendedores.ComisionxRecuperacion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeAuxiliaresVendedores.Activo

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeAuxiliaresVendedores.IdAuxiliar = IIf(IsDBNull(cm.Parameters("@IdAuxiliar").Value), 0, cm.Parameters("@IdAuxiliar").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
