Imports System.Data.SqlClient
Imports Entidades

Public Class dfaVendedores : Inherits dConectarBD
    Public Sub spfaVendedores(objeVendedores As efaVendedores)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaVendedores", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeVendedores.IdEmpresa
        If objeVendedores.IdVendedor = 0 Then
            cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeVendedores.IdVendedor
            cm.Parameters("@IdVendedor").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdVendedor").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdVendedor", SqlDbType.VarChar).Value = objeVendedores.IdVendedor
        End If
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objeVendedores.IdEmpleado
        cm.Parameters.Add("@Cedula", SqlDbType.VarChar).Value = objeVendedores.Cedula
        cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeVendedores.NombreCompleto
        cm.Parameters.Add("@Correo", SqlDbType.VarChar).Value = objeVendedores.Correo
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objeVendedores.Direccion
        cm.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = objeVendedores.Telefono
        cm.Parameters.Add("@Celular", SqlDbType.VarChar).Value = objeVendedores.Celular
        cm.Parameters.Add("@VendedorPorDefecto", SqlDbType.Bit).Value = objeVendedores.VendedorporDefecto
        cm.Parameters.Add("@CxP", SqlDbType.VarChar).Value = objeVendedores.CxP
        cm.Parameters.Add("@IdPuntoVenta", SqlDbType.Int).Value = objeVendedores.IdPuntoVenta
        cm.Parameters.Add("@TipoVendedor", SqlDbType.NVarChar).Value = objeVendedores.TipoVendedor
        cm.Parameters.Add("@IdZonaGeograficar", SqlDbType.Int).Value = objeVendedores.IdZonaGeografica
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeVendedores.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeVendedores.Um
        cm.Parameters.Add("@Login", SqlDbType.VarChar).Value = objeVendedores.Login
        cm.Parameters.Add("@ComisionGeneral", SqlDbType.Bit).Value = objeVendedores.ComisionGeneral
        cm.Parameters.Add("@ComisionxRecuperacion", SqlDbType.Bit).Value = objeVendedores.ComisionxRecuperacion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeVendedores.Activo
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeVendedores.IdBodega
        cm.Parameters.Add("@Local", SqlDbType.Bit).Value = objeVendedores.Local

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeVendedores.IdVendedor = IIf(IsDBNull(cm.Parameters("@IdVendedor").Value), 0, cm.Parameters("@IdVendedor").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
