Imports System.Data.SqlClient
Imports Entidades

Public Class dfaServicios : Inherits dConectarBD

    Public Sub spfaServicios(objeEP As efaServicios)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaServicios", .Connection = Conexion}

        If objeEP.IdServicio = "" Then
            cm.Parameters.Add("@IdServicio", SqlDbType.VarChar).Value = objeEP.IdServicio
            cm.Parameters("@IdServicio").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdServicio").Size = 50
            cm.Parameters("@IdServicio").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdServicio", SqlDbType.VarChar).Value = objeEP.IdServicio
        End If

        cm.Parameters.Add("@IdServicioPadre", SqlDbType.VarChar).Value = objeEP.IdServicioPadre
        cm.Parameters.Add("@Nivel", SqlDbType.Int).Value = objeEP.Nivel
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeEP.Descripcion
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeEP.UnidadMedida
        cm.Parameters.Add("@Aplicaciones", SqlDbType.Text).Value = objeEP.Aplicaciones
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = objeEP.Imagen
        cm.Parameters.Add("@Transaccional", SqlDbType.Bit).Value = objeEP.Transaccional
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeEP.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeEP.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEP.IdServicio = IIf(IsDBNull(cm.Parameters("@IdServicio").Value), "", cm.Parameters("@IdServicio").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
