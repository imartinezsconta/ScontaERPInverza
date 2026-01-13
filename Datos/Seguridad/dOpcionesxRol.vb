Imports Entidades
Imports System.Data.SqlClient

Public Class dOpcionesxRol : Inherits dConectarBD

    Public Sub spRolyOpcionesxRol(objeRol As cRoles, objeOxRol As cOpcionesxRol)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spRolyOpcionesxRol", .Connection = Conexion}

        If objeRol.IdRol = 0 Then
            cm.Parameters.Add("@IdRol", SqlDbType.Int).Value = objeRol.IdRol
            cm.Parameters("@IdRol").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdRol").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdRol", SqlDbType.Int).Value = objeRol.IdRol
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeRol.Descripcion
        cm.Parameters.Add("@RolActivo", SqlDbType.Bit).Value = objeRol.Activo
        cm.Parameters.Add("@IdOpcion", SqlDbType.Int).Value = objeOxRol.IdOpcion
        cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objeOxRol.IdModulo
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeOxRol.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeRol.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeRol.IdRol = IIf(IsDBNull(cm.Parameters("@IdRol").Value), 0, cm.Parameters("@IdRol").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spBorrarOpcionxRol(IdRol As Integer, IdOpcion As Integer, IdModulo As Integer)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spBorrarOpcionxRol", .Connection = Conexion}

        cm.Parameters.Add("@IdRol", SqlDbType.Int).Value = IdRol
        cm.Parameters.Add("@IdOpcion", SqlDbType.Int).Value = IdOpcion
        cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = IdModulo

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

    Public Function ExtraerOpcionesxRol(ByVal Usuario As String, ByVal ModuloAccesado As Integer) As DataSet
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandType = CommandType.Text
        cm.CommandText = String.Format("SELECT cu.IdUsuario, u.NombreCompleto, cu.id_rol, cr.Descripcion," &
                                "cr.activo,cor.id_opcion, co.Nombre, co.Descripcion, cor.id_modulo, cor.Activo " &
                                "FROM mseUsuariosxEmpresa AS cu " &
                                "INNER JOIN mseRoles AS cr ON cr.id_rol = cu.id_rol " &
                                "INNER JOIN mseOpcionesxRol AS cor ON cor.id_rol = cr.id_rol " &
                                "INNER JOIN mseOpciones AS co ON co.id_opcion = cor.id_opcion AND co.id_modulo = cor.id_modulo " &
                                "INNER JOIN mseUsuarios AS u ON cu.IdUsuario = u.IdUsuario " &
                                "WHERE u.[login] = '{0}' AND cu.Activo = 1 AND cu.id_rol IS NOT NULL AND cor.id_modulo = {1}", Usuario, ModuloAccesado)
        cm.Connection = Conexion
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
End Class
