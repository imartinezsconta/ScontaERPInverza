Imports System.Data.SqlClient
Imports Entidades

Public Class dSalidas : Inherits dConectarBD

    Public Sub acSalidas(objeSalidas As eSalidas, objeSalidasD As eSalidasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciSalidas", .Connection = Conexion}

        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = objeSalidas.IdSalida
        cm.Parameters.Add("@Cont", SqlDbType.Int).Value = objeSalidasD.Contador
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeSalidas.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = objeSalidas.Descripcion
        cm.Parameters.Add("@IdFacturaRenta", SqlDbType.VarChar).Value = objeSalidas.IdFacturaRenta
        cm.Parameters.Add("@IdHojaTrabajo", SqlDbType.VarChar).Value = objeSalidas.IdHojaTrabajo
        cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = objeSalidas.IdSolicitud
        cm.Parameters.Add("@TipoSalida", SqlDbType.VarChar).Value = objeSalidas.TipoSalida
        cm.Parameters.Add("@Aplicada", SqlDbType.Bit).Value = objeSalidas.Aplicada
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeSalidasD.Id
        cm.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objeSalidasD.Cantidad
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeSalidasD.Costo
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeSalidasD.IdBodega
        cm.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = objeSalidasD.Codigo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeSalidas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeSalidas.Um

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

    Public Sub DespacharSolicitudes(ByRef IdSalida As String, IdSolicitud As String, Descripcion As String, uc As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciSalidas", .Connection = Conexion}

        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = IdSalida
        cm.Parameters("@IdSalida").SqlDbType = SqlDbType.VarChar
        cm.Parameters("@IdSalida").Size = 50
        cm.Parameters("@IdSalida").Direction = ParameterDirection.Output
        cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = IdSolicitud
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = Descripcion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdSalida = IIf(IsDBNull(cm.Parameters("@IdSalida").Value), "", cm.Parameters("@IdSalida").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try

    End Sub

    Public Sub DespacharSolicitudesOT(ByRef IdSalida As String, IdHojaTrabajo As String, Diagnostico As String, uc As String, um As String, idEmpresa As Integer)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciSalidasOT", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = idEmpresa
        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = IdSalida
        cm.Parameters("@IdSalida").SqlDbType = SqlDbType.VarChar
        cm.Parameters("@IdSalida").Size = 50
        cm.Parameters("@IdSalida").Direction = ParameterDirection.Output
        cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = IdHojaTrabajo
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = Diagnostico
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            IdSalida = IIf(IsDBNull(cm.Parameters("@IdSalida").Value), "", cm.Parameters("@IdSalida").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try

    End Sub

    Public Sub AnularSalidas(IdSalida As String, uc As String, um As String, idEmpresa As Integer)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciAnularSalidas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = idEmpresa
        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = IdSalida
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

    Public Sub acSalidasPC(objeSalidas As eSalidas, objeSalidasD As eSalidasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciSalidasProyectos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeSalidas.IdEmpresa
        If objeSalidas.IdSalida = "Esperando..." Then
            cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = objeSalidas.IdSalida
            cm.Parameters("@IdSalida").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdSalida").Size = 50
            cm.Parameters("@IdSalida").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = objeSalidas.IdSalida
        End If
        cm.Parameters.Add("@Cont", SqlDbType.Int).Value = objeSalidasD.Contador
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeSalidas.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.Text).Value = objeSalidas.Descripcion
        cm.Parameters.Add("@IdProyecto", SqlDbType.VarChar).Value = objeSalidas.IdProyecto
        cm.Parameters.Add("@IdFacturaRenta", SqlDbType.VarChar).Value = objeSalidas.IdFacturaRenta
        cm.Parameters.Add("@IdHojaTrabajo", SqlDbType.VarChar).Value = objeSalidas.IdHojaTrabajo
        cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = objeSalidas.IdSolicitud
        cm.Parameters.Add("@TipoSalida", SqlDbType.VarChar).Value = objeSalidas.TipoSalida
        'cm.Parameters.Add("@Aplicada", SqlDbType.Bit).Value = objeSalidas.Aplicada
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeSalidasD.Id
        cm.Parameters.Add("@CodigoAlterno", SqlDbType.VarChar).Value = objeSalidasD.CodigoAlterno
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeSalidasD.UnidadMedida
        cm.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objeSalidasD.Cantidad
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeSalidasD.Costo
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeSalidasD.IdBodega
        cm.Parameters.Add("@Codigo", SqlDbType.VarChar).Value = objeSalidasD.Codigo
        cm.Parameters.Add("@IdRequisa", SqlDbType.VarChar).Value = objeSalidas.IdRequisa
        cm.Parameters.Add("@RecibidoPor", SqlDbType.VarChar).Value = objeSalidas.RecibidoPor
        cm.Parameters.Add("@EntregadoPor", SqlDbType.VarChar).Value = objeSalidas.EntregadoPor
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeSalidas.CuentaContable
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeSalidas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeSalidas.Um
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeSalidasD.IdCentroCosto

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeSalidas.IdSalida = IIf(IsDBNull(cm.Parameters("@IdSalida").Value), "Esperando...", cm.Parameters("@IdSalida").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub acSalidasxCliente(objeSalidas As eSalidas, objeSalidasD As eSalidasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciSalidasClientes", .Connection = Conexion}

        If objeSalidas.IdSalida = "Esperando..." Then
            cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = objeSalidas.IdSalida
            cm.Parameters("@IdSalida").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdSalida").Size = 50
            cm.Parameters("@IdSalida").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = objeSalidas.IdSalida
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeSalidas.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeSalidas.Descripcion
        cm.Parameters.Add("@IdCliente", SqlDbType.VarChar).Value = objeSalidas.IdCliente
        cm.Parameters.Add("@IdFacturaRenta", SqlDbType.VarChar).Value = objeSalidas.IdFacturaRenta
        cm.Parameters.Add("@IdHojaTrabajo", SqlDbType.VarChar).Value = objeSalidas.IdHojaTrabajo
        cm.Parameters.Add("@IdSolicitud", SqlDbType.VarChar).Value = objeSalidas.IdSolicitud
        cm.Parameters.Add("@TipoSalida", SqlDbType.VarChar).Value = objeSalidas.TipoSalida
        cm.Parameters.Add("@Aplicada", SqlDbType.Bit).Value = objeSalidas.Aplicada
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeSalidasD.Id
        cm.Parameters.Add("@Cantidad", SqlDbType.Money).Value = objeSalidasD.Cantidad
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeSalidasD.Costo
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeSalidasD.IdBodega
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeSalidas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeSalidas.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeSalidas.IdSalida = IIf(IsDBNull(cm.Parameters("@IdSalida").Value), "Esperando...", cm.Parameters("@IdSalida").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spciDespacharSalidas(IdSalida As String, um As String, idEmpresa As Integer)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure,
                                        .CommandText = "spciDespacharSalidas",
                                        .CommandTimeout = 2500,
                                        .Connection = Conexion}

        cm.Parameters.Add("@idEmpresa", SqlDbType.Int).Value = idEmpresa
        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = IdSalida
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

    Public Sub spciDesaplicarSalidas(IdEmpresa As Integer, IdSalida As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciDesaplicarSalidas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = IdSalida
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

    Public Function spImprimirSalidas(ByVal IdSalida As String) As DataSet
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spImprimirSalidas", .Connection = Conexion}
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        cm.Parameters.Add("@IdSalida", SqlDbType.VarChar).Value = IdSalida

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Function
End Class
