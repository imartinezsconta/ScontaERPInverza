Imports System.Data.SqlClient
Imports Entidades

Public Class dEquiposProductos : Inherits dConectarBD

    Public Sub acEquiposProductos(objeEP As eEquiposProductos)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciCatalogodeEP", .Connection = Conexion}

        If objeEP.IdEquipoProducto = "" Then
            cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeEP.IdEquipoProducto
            cm.Parameters("@IdEquipoProducto").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdEquipoProducto").Size = 50
            cm.Parameters("@IdEquipoProducto").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeEP.IdEquipoProducto
        End If
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeEP.IdEmpresa
        cm.Parameters.Add("@IdEPPadre", SqlDbType.VarChar).Value = objeEP.IdEPPadre
        cm.Parameters.Add("@IdAlterno", SqlDbType.VarChar).Value = objeEP.CodigoAlterno
        cm.Parameters.Add("@IdAnterior", SqlDbType.VarChar).Value = objeEP.CodigoAnterior
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = objeEP.Nivel
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeEP.Descripcion
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeEP.UnidadMedida
        cm.Parameters.Add("@IdMarca", SqlDbType.Int).Value = objeEP.IdMarca
        cm.Parameters.Add("@CodigoSAC", SqlDbType.VarChar).Value = objeEP.CodigoSAC
        cm.Parameters.Add("@PrecioVenta", SqlDbType.Money).Value = objeEP.PrecioVenta
        cm.Parameters.Add("@IdInventario", SqlDbType.VarChar).Value = objeEP.IdInventario
        cm.Parameters.Add("@IdVenta", SqlDbType.VarChar).Value = objeEP.IdVenta
        cm.Parameters.Add("@Aplicaciones", SqlDbType.Text).Value = objeEP.Aplicaciones
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = objeEP.Imagen
        cm.Parameters.Add("@IdBodegaPermanente", SqlDbType.Int).Value = objeEP.IdBodegaPermanente
        cm.Parameters.Add("@Minimo", SqlDbType.Money).Value = objeEP.Minimo
        cm.Parameters.Add("@Maximo", SqlDbType.Money).Value = objeEP.Maximo
        cm.Parameters.Add("@Transaccional", SqlDbType.Bit).Value = objeEP.Transaccional
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeEP.Activa
        cm.Parameters.Add("@EsActivo", SqlDbType.Bit).Value = objeEP.EsActivo
        cm.Parameters.Add("@CCInventario", SqlDbType.VarChar).Value = objeEP.CCInventario
        cm.Parameters.Add("@CCCosto", SqlDbType.VarChar).Value = objeEP.CCCosto
        cm.Parameters.Add("@CCVentas", SqlDbType.VarChar).Value = objeEP.CCVentas
        cm.Parameters.Add("@CCDescuentos", SqlDbType.VarChar).Value = objeEP.CCDescuentos
        cm.Parameters.Add("@Servicio", SqlDbType.Bit).Value = objeEP.Servicio
        cm.Parameters.Add("@PrecioDolarizado", SqlDbType.Bit).Value = objeEP.PrecioDolarizado
        cm.Parameters.Add("@TipoProducto", SqlDbType.VarChar).Value = objeEP.TipoProducto
        cm.Parameters.Add("@Combo", SqlDbType.Bit).Value = objeEP.Combo
        cm.Parameters.Add("@ComboDinamico", SqlDbType.Bit).Value = objeEP.ComboDinamico
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeEP.Um
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeEP.IdCentroCosto
        cm.Parameters.Add("@TipoVehiculo", SqlDbType.VarChar).Value = objeEP.TipoVehiculo
        cm.Parameters.Add("@Marca", SqlDbType.VarChar).Value = objeEP.Marca
        cm.Parameters.Add("@Modelo", SqlDbType.VarChar).Value = objeEP.Modelo
        cm.Parameters.Add("@Clase", SqlDbType.VarChar).Value = objeEP.Clase
        cm.Parameters.Add("@Color", SqlDbType.VarChar).Value = objeEP.Color
        cm.Parameters.Add("@Chasis", SqlDbType.VarChar).Value = objeEP.Chasis
        cm.Parameters.Add("@Motor", SqlDbType.VarChar).Value = objeEP.Motor
        cm.Parameters.Add("@VIN", SqlDbType.VarChar).Value = objeEP.VIN
        cm.Parameters.Add("@Cilindros", SqlDbType.VarChar).Value = objeEP.Cilindros
        cm.Parameters.Add("@Cilindraje", SqlDbType.VarChar).Value = objeEP.Cilindraje
        cm.Parameters.Add("@Combustible", SqlDbType.VarChar).Value = objeEP.Combustible
        cm.Parameters.Add("@NumeroAsiento", SqlDbType.Int).Value = objeEP.NumeroAsientos
        cm.Parameters.Add("@NumeroPasajeros", SqlDbType.Int).Value = objeEP.NumeroPasajeros
        cm.Parameters.Add("@Declaracion", SqlDbType.VarChar).Value = objeEP.Declaracion
        cm.Parameters.Add("@Año", SqlDbType.Int).Value = objeEP.Año
        cm.Parameters.Add("@Margen", SqlDbType.Float).Value = objeEP.Margen
        cm.Parameters.Add("@Velocidades", SqlDbType.VarChar).Value = objeEP.Velocidades

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEP.IdEquipoProducto = IIf(IsDBNull(cm.Parameters("@IdEquipoProducto").Value), "", cm.Parameters("@IdEquipoProducto").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
