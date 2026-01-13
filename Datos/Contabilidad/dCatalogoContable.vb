Imports System.Data.SqlClient
Imports Entidades

Public Class dCatalogoContable : Inherits dConectarBD
    Public Sub dCatalogocontable()
    End Sub

    Public Sub acHeredarCatalogo(ByVal IdEmpresaO As String, ByVal IdEmpresaD As String, ByVal Nivel As Integer, ByVal Usuario As String)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spHeredarCatalogo"
        cm.Connection = Conexion

        cm.Parameters.Add("@IdEmpresaO", SqlDbType.Int).Value = IdEmpresaO
        cm.Parameters.Add("@IdEmpresaD", SqlDbType.Int).Value = IdEmpresaD
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = Nivel
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = Usuario
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = Usuario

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

    Public Sub acCatalogoContable(ByVal objCatalogoContable As e_cCatalogoContable, ByVal Consecutivo As String)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spCatalogoContable"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objCatalogoContable.IdEmpresa
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objCatalogoContable.Cuenta
        cm.Parameters.Add("@CuentaPadre", SqlDbType.VarChar).Value = objCatalogoContable.CuentaPadre
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = objCatalogoContable.Nivel
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objCatalogoContable.Descripcion
        cm.Parameters.Add("@Naturaleza", SqlDbType.Char).Value = objCatalogoContable.Naturaleza
        cm.Parameters.Add("@Transaccional", SqlDbType.Bit).Value = objCatalogoContable.Transaccional
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objCatalogoContable.Activa
        cm.Parameters.Add("@Dolarizada", SqlDbType.Bit).Value = objCatalogoContable.Dolarizada
        cm.Parameters.Add("@BG", SqlDbType.Bit).Value = objCatalogoContable.BG
        cm.Parameters.Add("@ER", SqlDbType.Bit).Value = objCatalogoContable.ER
        cm.Parameters.Add("@IdTipoCuenta", SqlDbType.Int).Value = objCatalogoContable.IdTipoCuenta
        cm.Parameters.Add("@TipoConversion", SqlDbType.VarChar).Value = objCatalogoContable.TipoConversion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objCatalogoContable.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objCatalogoContable.Um
        cm.Parameters.Add("@Consecutivo", SqlDbType.VarChar).Value = Consecutivo
        cm.Parameters.Add("@Regulada", SqlDbType.Bit).Value = objCatalogoContable.Regulada
        cm.Parameters.Add("@RenglonDA", SqlDbType.Int).Value = objCatalogoContable.RenglonDA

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

    Public Sub acCatalogoContableMasivo(ByVal objCatalogoContable As e_cCatalogoContable)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spCatalogoContableMasivo"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objCatalogoContable.IdEmpresa
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = objCatalogoContable.Cuenta
        cm.Parameters.Add("@CuentaPadre", SqlDbType.VarChar).Value = objCatalogoContable.CuentaPadre
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = objCatalogoContable.Nivel
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objCatalogoContable.Descripcion
        cm.Parameters.Add("@Naturaleza", SqlDbType.Char).Value = objCatalogoContable.Naturaleza
        cm.Parameters.Add("@Transaccional", SqlDbType.Bit).Value = objCatalogoContable.Transaccional
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objCatalogoContable.Activa
        cm.Parameters.Add("@Dolarizada", SqlDbType.Bit).Value = objCatalogoContable.Dolarizada
        cm.Parameters.Add("@BG", SqlDbType.Bit).Value = objCatalogoContable.BG
        cm.Parameters.Add("@ER", SqlDbType.Bit).Value = objCatalogoContable.ER
        cm.Parameters.Add("@IdTipoCuenta", SqlDbType.Int).Value = objCatalogoContable.IdTipoCuenta
        cm.Parameters.Add("@TipoConversion", SqlDbType.VarChar).Value = objCatalogoContable.TipoConversion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objCatalogoContable.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objCatalogoContable.Um
        cm.Parameters.Add("@Consecutivo", SqlDbType.VarChar).Value = 0
        cm.Parameters.Add("@Regulada", SqlDbType.Bit).Value = objCatalogoContable.Regulada
        cm.Parameters.Add("@RenglonDA", SqlDbType.Int).Value = objCatalogoContable.RenglonDA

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

    Public Sub acTrasladarCC(ByVal objCatalogoContable As e_cCatalogoContable)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spTrasladarCC"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objCatalogoContable.IdEmpresa
        cm.Parameters.Add("@CuentaOrigen", SqlDbType.VarChar).Value = objCatalogoContable.Cuenta
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = ""
        cm.Parameters.Add("@CuentaPadre", SqlDbType.VarChar).Value = objCatalogoContable.CuentaPadre
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = objCatalogoContable.Nivel
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objCatalogoContable.Descripcion
        cm.Parameters.Add("@Naturaleza", SqlDbType.Char).Value = objCatalogoContable.Naturaleza
        cm.Parameters.Add("@Transaccional", SqlDbType.Bit).Value = objCatalogoContable.Transaccional
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objCatalogoContable.Activa
        cm.Parameters.Add("@Dolarizada", SqlDbType.Bit).Value = objCatalogoContable.Dolarizada
        cm.Parameters.Add("@BG", SqlDbType.Bit).Value = objCatalogoContable.BG
        cm.Parameters.Add("@ER", SqlDbType.Bit).Value = objCatalogoContable.ER
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objCatalogoContable.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objCatalogoContable.Um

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

    Public Sub dCatalogoContable(ByVal IdEmpresa As String, ByVal Cuenta As String)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spRemoverCC"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmpresa
        cm.Parameters.Add("@Cuenta", SqlDbType.VarChar).Value = Cuenta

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

    Public Function ImprimirCC(ByVal IdEmpresa As String) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spImprimirCC"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdEmpresas", SqlDbType.VarChar).Value = IdEmpresa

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

    Public Sub spConfigurarCatalogoContable(ByVal objeCC As e_cConfigurarCatalogoContable)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spConfigurarCatalogoContable", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCC.IdEmpresa
        cm.Parameters.Add("@Separador", SqlDbType.Char).Value = objeCC.Separador
        cm.Parameters.Add("@Nivel01", SqlDbType.Int).Value = objeCC.Nivel1
        cm.Parameters.Add("@Nivel02", SqlDbType.Int).Value = objeCC.Nivel2
        cm.Parameters.Add("@Nivel03", SqlDbType.Int).Value = objeCC.Nivel3
        cm.Parameters.Add("@Nivel04", SqlDbType.Int).Value = objeCC.Nivel4
        cm.Parameters.Add("@Nivel05", SqlDbType.Int).Value = objeCC.Nivel5
        cm.Parameters.Add("@Nivel06", SqlDbType.Int).Value = objeCC.Nivel6
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCC.Uc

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
