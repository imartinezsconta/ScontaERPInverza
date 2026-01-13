Imports System.Data.SqlClient
Imports Entidades

Public Class D_NominaHistorico : Inherits dConectarBD
    Public Sub D_NominaHistorico()
    End Sub

    Public Sub abNominaHistorico(ByVal objEntNH As E_Planillas)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spPlanillas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntNH.IdEmpresa
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntNH.IdNomina
        If objEntNH.IdPlanilla = 0 Then
            cm.Parameters.Add("@IdPlanilla", SqlDbType.Int).Value = objEntNH.IdPlanilla
            cm.Parameters("@IdPlanilla").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdPlanilla").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdPlanilla", SqlDbType.Int).Value = objEntNH.IdPlanilla
        End If
        cm.Parameters.Add("@NombreNomina", SqlDbType.VarChar).Value = objEntNH.NombreNomina
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objEntNH.TipoCambio
        cm.Parameters.Add("@DiasaPagar", SqlDbType.Float).Value = objEntNH.DiasAPagar
        cm.Parameters.Add("@CtaContablePago", SqlDbType.VarChar).Value = objEntNH.CtaContablePago
        cm.Parameters.Add("@Contabilizada", SqlDbType.Bit).Value = objEntNH.Contabilizada
        cm.Parameters.Add("@AsientoContable", SqlDbType.VarChar).Value = objEntNH.AsientoContable
        cm.Parameters.Add("@Concepto", SqlDbType.Text).Value = objEntNH.Concepto
        cm.Parameters.Add("@Aprobada", SqlDbType.Bit).Value = objEntNH.Aprobada
        cm.Parameters.Add("@AprobadaPor", SqlDbType.VarChar).Value = objEntNH.AprobadaPor
        cm.Parameters.Add("@FechaAprobacion", SqlDbType.Date).Value = objEntNH.FechaAprobacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntNH.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntNH.Um
        cm.Parameters.Add("@FechaInicio", SqlDbType.VarChar).Value = objEntNH.FechaInicial
        cm.Parameters.Add("@FechaFin", SqlDbType.VarChar).Value = objEntNH.FechaFinal
        cm.Parameters.Add("@FechaPago", SqlDbType.VarChar).Value = objEntNH.FechaPago
        cm.Parameters.Add("@TipoNomina", SqlDbType.VarChar).Value = objEntNH.TipoNomina
        cm.Parameters.Add("@DiasNomina", SqlDbType.Int).Value = objEntNH.DiasNomina

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objEntNH.IdPlanilla = IIf(IsDBNull(cm.Parameters("@IdPlanilla").Value), 0, cm.Parameters("@IdPlanilla").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub cNominaHistorico(ByVal objEntNH As E_Planillas, Id As Integer)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandTimeout = 1500, .CommandText = "spRegenerarPlanilla", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntNH.IdEmpresa
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntNH.IdNomina
        cm.Parameters.Add("@IdPlanilla", SqlDbType.Int).Value = Id
        cm.Parameters.Add("@NombreNomina", SqlDbType.VarChar).Value = objEntNH.NombreNomina
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objEntNH.TipoCambio
        cm.Parameters.Add("@DiasaPagar", SqlDbType.Float).Value = objEntNH.DiasAPagar
        cm.Parameters.Add("@CtaContablePago", SqlDbType.VarChar).Value = objEntNH.CtaContablePago
        cm.Parameters.Add("@Contabilizada", SqlDbType.Bit).Value = objEntNH.Contabilizada
        cm.Parameters.Add("@AsientoContable", SqlDbType.VarChar).Value = objEntNH.AsientoContable
        cm.Parameters.Add("@Concepto", SqlDbType.Text).Value = objEntNH.Concepto
        cm.Parameters.Add("@Aprobada", SqlDbType.Bit).Value = objEntNH.Aprobada
        cm.Parameters.Add("@AprobadaPor", SqlDbType.VarChar).Value = objEntNH.AprobadaPor
        cm.Parameters.Add("@FechaAprobacion", SqlDbType.Date).Value = objEntNH.FechaAprobacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntNH.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntNH.Um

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

    Public Sub abNominaHistoricoAguinaldo(ByVal objEntNH As E_Planillas, Id As Integer, FechaPago As String)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spNominaHistorico"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntNH.IdNomina
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = Id
        cm.Parameters.Add("@Numero", SqlDbType.Int).Value = objEntNH.IdPlanilla
        cm.Parameters.Add("@NombreNomina", SqlDbType.VarChar).Value = objEntNH.NombreNomina
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objEntNH.TipoCambio
        cm.Parameters.Add("@DiasaPagar", SqlDbType.Float).Value = objEntNH.DiasAPagar
        cm.Parameters.Add("@CtaContablePago", SqlDbType.VarChar).Value = objEntNH.CtaContablePago
        cm.Parameters.Add("@Contabilizada", SqlDbType.Bit).Value = objEntNH.Contabilizada
        cm.Parameters.Add("@AsientoContable", SqlDbType.VarChar).Value = objEntNH.AsientoContable
        cm.Parameters.Add("@Concepto", SqlDbType.Text).Value = objEntNH.Concepto
        cm.Parameters.Add("@Aprobada", SqlDbType.Bit).Value = objEntNH.Aprobada
        cm.Parameters.Add("@AprobadaPor", SqlDbType.VarChar).Value = objEntNH.AprobadaPor
        cm.Parameters.Add("@FechaAprobacion", SqlDbType.Date).Value = objEntNH.FechaAprobacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntNH.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntNH.Um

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

    Public Sub cNominaHistoricoAguinaldo(ByVal objEntNH As E_Planillas, Id As Integer, FechaPago As String)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spRegenerarNominaHistorico"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntNH.IdNomina
        cm.Parameters.Add("@Id", SqlDbType.Int).Value = Id
        cm.Parameters.Add("@Numero", SqlDbType.Int).Value = objEntNH.IdPlanilla
        cm.Parameters.Add("@NombreNomina", SqlDbType.VarChar).Value = objEntNH.NombreNomina
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objEntNH.TipoCambio
        cm.Parameters.Add("@DiasaPagar", SqlDbType.Float).Value = objEntNH.DiasAPagar
        cm.Parameters.Add("@CtaContablePago", SqlDbType.VarChar).Value = objEntNH.CtaContablePago
        cm.Parameters.Add("@Contabilizada", SqlDbType.Bit).Value = objEntNH.Contabilizada
        cm.Parameters.Add("@AsientoContable", SqlDbType.VarChar).Value = objEntNH.AsientoContable
        cm.Parameters.Add("@Concepto", SqlDbType.Text).Value = objEntNH.Concepto
        cm.Parameters.Add("@Aprobada", SqlDbType.Bit).Value = objEntNH.Aprobada
        cm.Parameters.Add("@AprobadaPor", SqlDbType.VarChar).Value = objEntNH.AprobadaPor
        cm.Parameters.Add("@FechaAprobacion", SqlDbType.Date).Value = objEntNH.FechaAprobacion
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntNH.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntNH.Um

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
End Class
