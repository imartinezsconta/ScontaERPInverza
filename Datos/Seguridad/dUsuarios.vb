Imports System.Data
Imports System.Data.SqlClient
Imports Entidades

Public Class dUsuarios : Inherits dConectarBD
    Public Sub dUsuarios()
    End Sub

    Public Sub acUsuarios(ByRef objeUsuarios As e_cUsuarios)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spUsuarios"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = objeUsuarios.IdUsuario
        If objeUsuarios.IdUsuario = vbNullString Then
            cm.Parameters("@IdUsuario").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdUsuario").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeUsuarios.NombreCompleto
        cm.Parameters.Add("@Login", SqlDbType.VarChar).Value = objeUsuarios.Login
        cm.Parameters.Add("@Password", SqlDbType.VarChar).Value = objeUsuarios.Password
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeUsuarios.Activo
        cm.Parameters.Add("@CreaCombos", SqlDbType.Bit).Value = objeUsuarios.CrearCombos
        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeUsuarios.IdUsuario = IIf(IsDBNull(cm.Parameters("@IdUsuario").Value), 0, cm.Parameters("@IdUsuario").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub acgUsuarios(ByRef objeUsuarios As e_cUsuarios)
        Dim cm As New SqlCommand

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spgUsuarios"
        cm.Connection = Conexion
        cm.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = objeUsuarios.IdUsuario
        If objeUsuarios.IdUsuario = vbNullString Then
            cm.Parameters("@IdUsuario").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdUsuario").Direction = ParameterDirection.Output
        End If
        cm.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeUsuarios.NombreCompleto
        cm.Parameters.Add("@Login", SqlDbType.VarChar).Value = objeUsuarios.Login
        cm.Parameters.Add("@Password", SqlDbType.VarChar).Value = objeUsuarios.Password
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeUsuarios.Activo
        cm.Parameters.Add("@CreaCombos", SqlDbType.Bit).Value = objeUsuarios.CrearCombos
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeUsuarios.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeUsuarios.IdUsuario = IIf(IsDBNull(cm.Parameters("@IdUsuario").Value), 0, cm.Parameters("@IdUsuario").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Function IniciarSesion(ByVal IdEmp As String, ByVal Login As String, ByVal Contraseña As String, ByRef NombreCompleto As String) As Boolean
        Dim cm As New SqlCommand
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        dConectarBD()
        cm.CommandText = String.Format("Select NombreCompleto From cUsuarios Where Login = '{0}' And PWDCOMPARE(CONVERT(VARBINARY(50),'{1}'),Password) = 1 And IdEmpresa = '{2}'", Login, Contraseña, IdEmp)
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            If ds.Tables(0).Rows.Count > 0 Then
                Return True
                NombreCompleto = ds.Tables(0).Rows(0).Item(0)
            Else
                NombreCompleto = String.Empty
                Return False
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function
End Class
