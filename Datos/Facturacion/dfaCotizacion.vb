Imports Entidades
Imports System.Data.SqlClient

Public Class dfaCotizacion : Inherits dConectarBD

    Public Sub spfaCotizacion(objeCotizacion As efaCotizacion, objeCotizacionDetalle As efaCotizacionDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaCotizacion", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCotizacion.IdEmpresa
        If objeCotizacion.IdCotizacion = "0" Then
            cm.Parameters.Add("@IdCotizacion", SqlDbType.VarChar).Value = objeCotizacion.IdCotizacion
            cm.Parameters("@IdCotizacion").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdCotizacion").Size = 50
            cm.Parameters("@IdCotizacion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdCotizacion", SqlDbType.VarChar).Value = objeCotizacion.IdCotizacion
        End If

        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeCotizacion.IdVendedor
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCotizacion.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCotizacion.Descripcion
        cm.Parameters.Add("@Validez", SqlDbType.Int).Value = objeCotizacion.Validez
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeCotizacion.IdCliente
        cm.Parameters.Add("@ClienteContado", SqlDbType.VarChar).Value = objeCotizacion.ClienteContado
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeCotizacion.IdBodega
        cm.Parameters.Add("@TipoFactura", SqlDbType.VarChar).Value = objeCotizacion.TipoFactura
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeCotizacionDetalle.IdEquipoProducto
        cm.Parameters.Add("@NombreProducto", SqlDbType.VarChar).Value = objeCotizacionDetalle.NombreProducto
        If objeCotizacionDetalle.Indice = 0 Then
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeCotizacionDetalle.Indice
            cm.Parameters("@Indice").SqlDbType = SqlDbType.Int
            cm.Parameters("@Indice").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeCotizacionDetalle.Indice
        End If
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeCotizacionDetalle.Cantidad
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeCotizacionDetalle.UnidadMedida
        cm.Parameters.Add("@PrecioUnitario", SqlDbType.Float).Value = objeCotizacionDetalle.PrecioUnitario
        cm.Parameters.Add("@DescuentoPor", SqlDbType.Float).Value = objeCotizacionDetalle.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeCotizacionDetalle.DescuentoValor
        cm.Parameters.Add("@Excento", SqlDbType.Bit).Value = objeCotizacionDetalle.Excento
        cm.Parameters.Add("@PrecioUnitarioD", SqlDbType.Float).Value = objeCotizacionDetalle.PrecioUnitarioUSD
        cm.Parameters.Add("@DescuentoValorD", SqlDbType.Float).Value = objeCotizacionDetalle.DescuentoValorUSD
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objeCotizacion.TipoCambio
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeCotizacion.Moneda
        cm.Parameters.Add("@Combo", SqlDbType.Bit).Value = objeCotizacionDetalle.Combo
        cm.Parameters.Add("@ComboDinamico", SqlDbType.Bit).Value = objeCotizacionDetalle.ComboDinamico
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCotizacion.Uc
        cm.Parameters.Add("@Exportacion", SqlDbType.Bit).Value = objeCotizacion.Exportacion
        cm.Parameters.Add("@Gravado", SqlDbType.Bit).Value = objeCotizacion.Gravado
        cm.Parameters.Add("@ExcentoMaestro", SqlDbType.Bit).Value = objeCotizacion.Excento
        cm.Parameters.Add("@Exonerado", SqlDbType.Bit).Value = objeCotizacion.Exonerado
        cm.Parameters.Add("@IdDescuento", SqlDbType.Int).Value = objeCotizacion.IdDescuento
        cm.Parameters.Add("@DescuentoGlobal", SqlDbType.Float).Value = objeCotizacion.DescuentoGlobal

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeCotizacion.IdCotizacion = IIf(IsDBNull(cm.Parameters("@IdCotizacion").Value), "0", cm.Parameters("@IdCotizacion").Value)
            objeCotizacionDetalle.Indice = IIf(IsDBNull(cm.Parameters("@Indice").Value), 0, cm.Parameters("@Indice").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spCotizacionD(objeCotizacion As efaCotizacion, objeCotizacionDetalle As efaCotizacionDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaCotizacionD", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCotizacion.IdEmpresa
        If objeCotizacion.IdCotizacion = "0" Then
            cm.Parameters.Add("@IdCotizacion", SqlDbType.VarChar).Value = objeCotizacion.IdCotizacion
            cm.Parameters("@IdCotizacion").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdCotizacion").Size = 50
            cm.Parameters("@IdCotizacion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdCotizacion", SqlDbType.VarChar).Value = objeCotizacion.IdCotizacion
        End If

        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeCotizacion.IdVendedor
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCotizacion.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCotizacion.Descripcion
        cm.Parameters.Add("@Validez", SqlDbType.Int).Value = objeCotizacion.Validez
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeCotizacion.IdCliente
        cm.Parameters.Add("@ClienteContado", SqlDbType.VarChar).Value = objeCotizacion.ClienteContado
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeCotizacion.IdBodega
        cm.Parameters.Add("@TipoFactura", SqlDbType.VarChar).Value = objeCotizacion.TipoFactura
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeCotizacionDetalle.IdEquipoProducto
        cm.Parameters.Add("@NombreProducto", SqlDbType.VarChar).Value = objeCotizacionDetalle.NombreProducto
        If objeCotizacionDetalle.Indice = 0 Then
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeCotizacionDetalle.Indice
            cm.Parameters("@Indice").SqlDbType = SqlDbType.Int
            cm.Parameters("@Indice").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeCotizacionDetalle.Indice
        End If
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeCotizacionDetalle.UnidadMedida
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeCotizacionDetalle.Cantidad
        cm.Parameters.Add("@PrecioUnitario", SqlDbType.Float).Value = objeCotizacionDetalle.PrecioUnitario
        cm.Parameters.Add("@DescuentoPor", SqlDbType.Float).Value = objeCotizacionDetalle.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeCotizacionDetalle.DescuentoValor
        cm.Parameters.Add("@Excento", SqlDbType.Bit).Value = objeCotizacionDetalle.Excento
        cm.Parameters.Add("@PrecioUnitarioD", SqlDbType.Float).Value = objeCotizacionDetalle.PrecioUnitarioUSD
        cm.Parameters.Add("@DescuentoValorD", SqlDbType.Float).Value = objeCotizacionDetalle.DescuentoValorUSD
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objeCotizacion.TipoCambio
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeCotizacion.Moneda
        cm.Parameters.Add("@Combo", SqlDbType.Bit).Value = objeCotizacionDetalle.Combo
        cm.Parameters.Add("@ComboDinamico", SqlDbType.Bit).Value = objeCotizacionDetalle.ComboDinamico
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCotizacion.Uc
        cm.Parameters.Add("@Exportacion", SqlDbType.Bit).Value = objeCotizacion.Exportacion
        cm.Parameters.Add("@Gravado", SqlDbType.Bit).Value = objeCotizacion.Gravado
        cm.Parameters.Add("@ExcentoMaestro", SqlDbType.Bit).Value = objeCotizacion.Excento
        cm.Parameters.Add("@Exonerado", SqlDbType.Bit).Value = objeCotizacion.Exonerado
        cm.Parameters.Add("@IdDescuento", SqlDbType.Int).Value = objeCotizacion.IdDescuento
        cm.Parameters.Add("@DescuentoGlobal", SqlDbType.Float).Value = objeCotizacion.DescuentoGlobal

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeCotizacion.IdCotizacion = IIf(IsDBNull(cm.Parameters("@IdCotizacion").Value), "0", cm.Parameters("@IdCotizacion").Value)
            objeCotizacionDetalle.Indice = IIf(IsDBNull(cm.Parameters("@Indice").Value), 0, cm.Parameters("@Indice").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spfaCopiarCotizacion(IdEmp As Integer, IdCotizacion As String, ByRef IdCotizacionNueva As String, Fecha As Date, uc As String, Descripcion As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaCopiarCotizacion", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmp
        cm.Parameters.Add("@IdCotizacion", SqlDbType.VarChar).Value = IdCotizacion
        If IdCotizacionNueva = "" Then
            cm.Parameters.Add("@IdCotizacionNueva", SqlDbType.Int).Value = IdCotizacionNueva
            cm.Parameters("@IdCotizacionNueva").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdCotizacionNueva").Size = 50
            cm.Parameters("@IdCotizacionNueva").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdCotizacionNueva", SqlDbType.Int).Value = IdCotizacionNueva
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.Date).Value = Fecha
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = uc
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = Descripcion

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdCotizacionNueva = IIf(IsDBNull(cm.Parameters("@IdCotizacionNueva").Value), "", cm.Parameters("@IdCotizacionNueva").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub AnularFacturas(IdFacturas As String, uc As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAnularFacturas", .Connection = Conexion}

        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFacturas
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spDesaplicaFacturas(IdEmp As Integer, IdFactura As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spDesaplicarFacturas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmp
        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFactura
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
