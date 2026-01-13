Imports System.Data.SqlClient
Imports Entidades

Public Class dEntradas : Inherits dConectarBD

    Public Sub acEntradas(objeEntradas As eEntradas, objeEntradasD As eEntradasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciEntradas", .Connection = Conexion, .CommandTimeout = 150000}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeEntradas.IdEmpresa
        If objeEntradas.IdEntrada = "Esperando..." Then
            cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeEntradas.IdEntrada
            cm.Parameters("@IdEntrada").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdEntrada").Size = 50
            cm.Parameters("@IdEntrada").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeEntradas.IdEntrada
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeEntradas.Fecha
        cm.Parameters.Add("@NumeroReferencia", SqlDbType.VarChar).Value = objeEntradas.NumeroReferencia
        cm.Parameters.Add("@OrdenCompra", SqlDbType.VarChar).Value = objeEntradas.OrdenCompra
        cm.Parameters.Add("@FechaFactura", SqlDbType.VarChar).Value = objeEntradas.FechaFactura
        cm.Parameters.Add("@RecibidoPor", SqlDbType.VarChar).Value = objeEntradas.RecibidoPor
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = objeEntradas.Descripcion
        cm.Parameters.Add("@IdProveedor", SqlDbType.VarChar).Value = objeEntradas.IdProveedor
        cm.Parameters.Add("@ContactoCompra", SqlDbType.VarChar).Value = objeEntradas.ContactoCompra
        cm.Parameters.Add("@TipoEntrada", SqlDbType.VarChar).Value = objeEntradas.TipoEntrada
        cm.Parameters.Add("@Credito", SqlDbType.Bit).Value = objeEntradas.Credito
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeEntradas.DiasCredito
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeEntradasD.Id
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeEntradasD.Linea
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeEntradasD.UnidadMedida
        cm.Parameters.Add("@CodigoAlterno", SqlDbType.VarChar).Value = objeEntradasD.CodigoAlterno
        cm.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objeEntradasD.Cantidad
        cm.Parameters.Add("@TotalEntrada", SqlDbType.Money).Value = objeEntradasD.TotalEntrada
        cm.Parameters.Add("@DescuentoPorcentaje", SqlDbType.Float).Value = objeEntradasD.DescuentoPor
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeEntradasD.DescuentoValor
        cm.Parameters.Add("@ExcentoIVA", SqlDbType.Bit).Value = objeEntradasD.ExcentoIVA
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeEntradasD.IdBodega
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEntradas.Uc
        cm.Parameters.Add("@DescuentoGeneral", SqlDbType.Bit).Value = objeEntradas.DescuentoGeneral
        cm.Parameters.Add("@DescuentoGeneralValor", SqlDbType.Money).Value = objeEntradas.DescuentoGeneralValor
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeEntradas.Um
        cm.Parameters.Add("@TasaCambio", SqlDbType.Float).Value = objeEntradas.TasaCambio
        cm.Parameters.Add("@DescuentoValorD", SqlDbType.Float).Value = objeEntradasD.DescuentoValorD
        cm.Parameters.Add("@TotalEntradaD", SqlDbType.Float).Value = objeEntradasD.TotalEntradaD
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeEntradas.Moneda
        cm.Parameters.Add("@RetencionIR", SqlDbType.Int).Value = objeEntradas.RetencionIR
        cm.Parameters.Add("@RetencionAlcaldia", SqlDbType.Int).Value = objeEntradas.RetencionAL
        cm.Parameters.Add("@SubTotalDetalle", SqlDbType.Float).Value = objeEntradasD.SubTotalDetalle
        cm.Parameters.Add("@SubTotalDetalleD", SqlDbType.Float).Value = objeEntradasD.SubTotalDetalleD
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeEntradas.CuentaContable
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeEntradasD.IdCentroCosto '= objeEntradasD.IdCentroCosto

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEntradas.IdEntrada = IIf(IsDBNull(cm.Parameters("@IdEntrada").Value), "Esperando...", cm.Parameters("@IdEntrada").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub AplicarEntrada(IdEntrada As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAplicarEntradas", .Connection = Conexion, .CommandTimeout = 150000}

        cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = IdEntrada
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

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

    Public Function ImprimirEntradas(ByVal IdEntrada As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirENTRADAS"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = IdEntrada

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

    Public Sub AnularEntradas(IdEntrada As String, uc As String, um As String, idEmpresa As Integer)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciAnularEntrada", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = idEmpresa
        cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = IdEntrada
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

    Public Sub spEntradasxProyecto(objeEntradas As eEntradas, objeEntradasD As eEntradasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciEntradasxProyecto", .Connection = Conexion}

        If objeEntradas.IdEntrada = "Esperando..." Then
            cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeEntradas.IdEntrada
            cm.Parameters("@IdEntrada").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdEntrada").Size = 50
            cm.Parameters("@IdEntrada").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeEntradas.IdEntrada
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeEntradas.Fecha
        cm.Parameters.Add("@NumeroReferencia", SqlDbType.VarChar).Value = objeEntradas.NumeroReferencia
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = objeEntradas.Descripcion
        cm.Parameters.Add("@IdProyecto", SqlDbType.VarChar).Value = objeEntradas.IdProyecto
        cm.Parameters.Add("@ContactoCompra", SqlDbType.VarChar).Value = objeEntradas.ContactoCompra
        cm.Parameters.Add("@TipoEntrada", SqlDbType.VarChar).Value = objeEntradas.TipoEntrada
        cm.Parameters.Add("@Credito", SqlDbType.Bit).Value = objeEntradas.Credito
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeEntradas.DiasCredito
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeEntradasD.Id
        cm.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objeEntradasD.Cantidad
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeEntradasD.Costo
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeEntradasD.IdBodega
        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = objeEntradasD.IdSalida
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEntradas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeEntradas.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEntradas.IdEntrada = IIf(IsDBNull(cm.Parameters("@IdEntrada").Value), "Esperando...", cm.Parameters("@IdEntrada").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spEntradasxCliente(objeEntradas As eEntradas, objeEntradasD As eEntradasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciEntradasxCliente", .Connection = Conexion}

        If objeEntradas.IdEntrada = "Esperando..." Then
            cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeEntradas.IdEntrada
            cm.Parameters("@IdEntrada").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdEntrada").Size = 50
            cm.Parameters("@IdEntrada").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeEntradas.IdEntrada
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeEntradas.Fecha
        cm.Parameters.Add("@NumeroReferencia", SqlDbType.VarChar).Value = objeEntradas.NumeroReferencia
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = objeEntradas.Descripcion
        cm.Parameters.Add("@IdCliente", SqlDbType.VarChar).Value = objeEntradas.IdCliente
        cm.Parameters.Add("@ContactoCompra", SqlDbType.VarChar).Value = objeEntradas.ContactoCompra
        cm.Parameters.Add("@TipoEntrada", SqlDbType.VarChar).Value = objeEntradas.TipoEntrada
        cm.Parameters.Add("@Credito", SqlDbType.Bit).Value = objeEntradas.Credito
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeEntradas.DiasCredito
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeEntradasD.Id
        cm.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objeEntradasD.Cantidad
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeEntradasD.Costo
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeEntradasD.IdBodega
        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = objeEntradasD.IdSalida
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEntradas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeEntradas.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEntradas.IdEntrada = IIf(IsDBNull(cm.Parameters("@IdEntrada").Value), "Esperando...", cm.Parameters("@IdEntrada").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spCargaInventarioMasivo(ByRef objeCMI As eCargaMasivaInventario)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spCargaInventarioMasivo", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCMI.IdEmpresa
            If objeCMI.IdEntrada = "A" Then
                cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeCMI.IdEntrada
                cm.Parameters("@IdEntrada").SqlDbType = SqlDbType.VarChar
                cm.Parameters("@IdEntrada").Size = 50
                cm.Parameters("@IdEntrada").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = objeCMI.IdEntrada
            End If
            cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeCMI.Fecha
            If objeCMI.IdProductoGrupo = "00" Then
                cm.Parameters.Add("@IdProductoGrupo", SqlDbType.VarChar).Value = objeCMI.IdProductoGrupo
                cm.Parameters("@IdProductoGrupo").SqlDbType = SqlDbType.VarChar
                cm.Parameters("@IdProductoGrupo").Size = 50
                cm.Parameters("@IdProductoGrupo").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@IdProductoGrupo", SqlDbType.VarChar).Value = objeCMI.IdProductoGrupo
            End If
            cm.Parameters.Add("@Grupo", SqlDbType.VarChar).Value = objeCMI.Grupo
            If objeCMI.IdProductoSubGrupo = "00.000" Then
                cm.Parameters.Add("@IdProductoSubGrupo", SqlDbType.VarChar).Value = objeCMI.IdProductoSubGrupo
                cm.Parameters("@IdProductoSubGrupo").SqlDbType = SqlDbType.VarChar
                cm.Parameters("@IdProductoSubGrupo").Size = 50
                cm.Parameters("@IdProductoSubGrupo").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@IdProductoSubGrupo", SqlDbType.VarChar).Value = objeCMI.IdProductoSubGrupo
            End If
            cm.Parameters.Add("@SubGrupo", SqlDbType.VarChar).Value = objeCMI.SubGrupo
            If objeCMI.Producto = "00.000.000" Then
                cm.Parameters.Add("@Producto", SqlDbType.VarChar).Value = objeCMI.Producto
                cm.Parameters("@Producto").SqlDbType = SqlDbType.VarChar
                cm.Parameters("@Producto").Size = 50
                cm.Parameters("@Producto").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@Producto", SqlDbType.VarChar).Value = objeCMI.Producto
            End If
            cm.Parameters.Add("@CodigoAlterno", SqlDbType.VarChar).Value = objeCMI.CodigoAlterno
            If objeCMI.IdMarca = 0 Then
                cm.Parameters.Add("@IdMarca", SqlDbType.Int).Value = objeCMI.IdMarca
                cm.Parameters("@IdMarca").SqlDbType = SqlDbType.Int
                cm.Parameters("@IdMarca").Size = 50
                cm.Parameters("@IdMarca").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@IdMarca", SqlDbType.Int).Value = objeCMI.IdMarca
            End If
            cm.Parameters.Add("@Marca", SqlDbType.VarChar).Value = objeCMI.Marca
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCMI.Descripcion
            cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeCMI.UnidadMedida
            cm.Parameters.Add("@CodigoSAC", SqlDbType.VarChar).Value = objeCMI.CodigoSAC
            cm.Parameters.Add("@PrecioDolarizado", SqlDbType.Bit).Value = objeCMI.PrecioDolarizado
            cm.Parameters.Add("@Costo", SqlDbType.Float).Value = objeCMI.Costo
            cm.Parameters.Add("@PrecioVenta", SqlDbType.Float).Value = objeCMI.PrecioVenta
            cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeCMI.IdBodega
            cm.Parameters.Add("@Minimo", SqlDbType.Float).Value = objeCMI.Minimo
            cm.Parameters.Add("@Maximo", SqlDbType.Float).Value = objeCMI.Maximo
            cm.Parameters.Add("@TipoProducto", SqlDbType.VarChar).Value = objeCMI.TipoProducto
            cm.Parameters.Add("@Existencia", SqlDbType.Float).Value = objeCMI.Existencia
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCMI.Uc
            cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeCMI.IdCentroCosto
            AbrirConexion()
            cm.ExecuteNonQuery()

            objeCMI.IdEntrada = IIf(IsDBNull(cm.Parameters("@IdEntrada").Value), "", cm.Parameters("@IdEntrada").Value)
            objeCMI.IdProductoGrupo = IIf(IsDBNull(cm.Parameters("@IdProductoGrupo").Value), "", cm.Parameters("@IdProductoGrupo").Value)
            objeCMI.IdProductoSubGrupo = IIf(IsDBNull(cm.Parameters("@IdProductoSubGrupo").Value), "", cm.Parameters("@IdProductoSubGrupo").Value)
            objeCMI.Producto = IIf(IsDBNull(cm.Parameters("@Producto").Value), "", cm.Parameters("@Producto").Value)
            objeCMI.IdMarca = IIf(IsDBNull(cm.Parameters("@IdMarca").Value), "", cm.Parameters("@IdMarca").Value)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub spCrearCuentaxPagarEntradas(ByVal IdEmpresa As Integer, ByVal IdEntrada As String, ByRef IdCompra As String, ByVal Usuario As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spCrearCuentaxPagarEntradas", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
            cm.Parameters.Add("@IdEntrada", SqlDbType.VarChar).Value = IdEntrada
            If IdCompra = "0" Then
                cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = IdCompra
                cm.Parameters("@IdCompra").SqlDbType = SqlDbType.VarChar
                cm.Parameters("@IdCompra").Size = 50
                cm.Parameters("@IdCompra").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@IdCompra", SqlDbType.VarChar).Value = IdCompra
            End If
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario

            AbrirConexion()
            cm.ExecuteNonQuery()
            IdCompra = IIf(IsDBNull(cm.Parameters("@IdCompra").Value), "0", cm.Parameters("@IdCompra").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
