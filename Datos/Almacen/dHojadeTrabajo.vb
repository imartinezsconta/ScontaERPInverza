Imports System.Data.SqlClient
Imports Entidades

Public Class dHojadeTrabajo : Inherits dConectarBD

    Public Sub acHojadeTrabajoIR(objeHT As eHojadeTrabajo, objeHTIR As eHojadeTrabajoIR)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciHojadeTrabajoIR", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeHT.IdEmpresa
        If objeHT.IdHojaTrabajo = "Esperando..." Then
            cm.Parameters.Add("@IdHojaTrabajo", SqlDbType.VarChar).Value = objeHT.IdHojaTrabajo
            cm.Parameters("@IdHojaTrabajo").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdHojaTrabajo").Size = 50
            cm.Parameters("@IdHojaTrabajo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdHojaTrabajo", SqlDbType.VarChar).Value = objeHT.IdHojaTrabajo
        End If
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeHT.Id
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeHT.Fecha
        cm.Parameters.Add("@Diagnostico", SqlDbType.Text).Value = objeHT.Diagnostico
        cm.Parameters.Add("@ElaboradaPor", SqlDbType.VarChar).Value = objeHT.ElaboradaPor
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeHTIR.Linea
        cm.Parameters.Add("@IdIR", SqlDbType.VarChar).Value = objeHTIR.Id
        cm.Parameters.Add("@CantidadSolicitada", SqlDbType.Money).Value = objeHTIR.CantidadSolicitada
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeHTIR.Costo
        cm.Parameters.Add("@CantidadAprobada", SqlDbType.Money).Value = objeHTIR.CantidadAprobada
        cm.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = objeHT.Referencia
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeHT.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeHT.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeHT.IdHojaTrabajo = IIf(IsDBNull(cm.Parameters("@IdHojaTrabajo").Value), "Esperando...", cm.Parameters("@IdHojaTrabajo").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub acHojadeTrabajoMO(objeHT As eHojadeTrabajo, objeHTMO As eHojadeTrabajoMO)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciHojadeTrabajoMO", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeHT.IdEmpresa
        If objeHT.IdHojaTrabajo = "Esperando..." Then
            cm.Parameters.Add("@IdHojaTrabajo", SqlDbType.VarChar).Value = objeHT.IdHojaTrabajo
            cm.Parameters("@IdHojaTrabajo").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdHojaTrabajo").Size = 50
            cm.Parameters("@IdHojaTrabajo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdHojaTrabajo", SqlDbType.VarChar).Value = objeHT.IdHojaTrabajo
        End If
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeHT.Id
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeHT.Fecha
        cm.Parameters.Add("@Diagnostico", SqlDbType.Text).Value = objeHT.Diagnostico
        cm.Parameters.Add("@ElaboradaPor", SqlDbType.VarChar).Value = objeHT.ElaboradaPor
        cm.Parameters.Add("@Linea", SqlDbType.Int).Value = objeHTMO.Linea
        cm.Parameters.Add("@ManodeObra", SqlDbType.VarChar).Value = objeHTMO.ManodeObra
        cm.Parameters.Add("@Costo", SqlDbType.Money).Value = objeHTMO.Costo
        cm.Parameters.Add("@Observaciones", SqlDbType.VarChar).Value = objeHTMO.Observaciones
        cm.Parameters.Add("@Externa", SqlDbType.Bit).Value = objeHTMO.Externa
        cm.Parameters.Add("@ProveedorMO", SqlDbType.VarChar).Value = objeHTMO.ProveedorMO
        cm.Parameters.Add("@Aprobada", SqlDbType.Bit).Value = objeHTMO.Aprobada
        cm.Parameters.Add("@IdEmpleado", SqlDbType.VarChar).Value = IIf(IsDBNull(objeHTMO.IdEmpleado), "", objeHTMO.IdEmpleado)
        cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeHTMO.NombreCompleto
        cm.Parameters.Add("@SalarioxHora", SqlDbType.Money).Value = objeHTMO.SalarioxHoras
        cm.Parameters.Add("@Horas", SqlDbType.Money).Value = objeHTMO.Horas
        cm.Parameters.Add("@Referencia", SqlDbType.VarChar).Value = objeHT.Referencia
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeHT.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeHT.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeHT.IdHojaTrabajo = IIf(IsDBNull(cm.Parameters("@IdHojaTrabajo").Value), "Esperando...", cm.Parameters("@IdHojaTrabajo").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
