Imports System.Data.SqlClient
Imports System.Text
Imports Entidades

Public Class ddhTipoContrato : Inherits dConectarBD
    Public Sub spdhTipoContrato(objedhTC As edhTipoContrato)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhTipoContrato", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objedhTC.IdEmpresa
        cm.Parameters.Add("@IdTipoContrato", SqlDbType.Int).Value = objedhTC.IdTipoContrato
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objedhTC.Descripcion
        cm.Parameters.Add("@Profesion", SqlDbType.VarChar).Value = objedhTC.Profesion
        cm.Parameters.Add("@EstadoCivil", SqlDbType.VarChar).Value = objedhTC.EstadoCivil
        cm.Parameters.Add("@Contrato", SqlDbType.Image).Value = objedhTC.Contrato
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objedhTC.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objedhTC.Uc
        cm.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = objedhTC.IdDepartamentoGeografico
        cm.Parameters.Add("@IdMunicipio", SqlDbType.Int).Value = objedhTC.IdMunicipio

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

    Public Function RetornarContrato(ByVal IdEmpresa As Integer, ByVal IdTC As Integer, ByVal Contrato() As Byte) As String
        dConectarBD()
        Dim Texto As String = ""
        Dim cm As New SqlCommand With {.CommandType = CommandType.Text,
                                        .CommandText = String.Format("Select Contrato From dhTipoContrato Where id_empresa = {0} And IdTipoContrato = {1}", IdEmpresa, IdTC),
                                        .Connection = Conexion}
        Dim reader As SqlDataReader

        Try
            AbrirConexion()
            reader = cm.ExecuteReader()

            reader.Read()
            If reader.HasRows Then
                If Not reader.IsDBNull(0) Then
                    Dim size As Integer = reader.GetBytes(0, 0, Contrato, 0, Int32.MaxValue)
                    Dim rtf(size) As Byte
                    Dim bytesrecived As Long = reader.GetBytes(0, 0, rtf, 0, rtf.Length)
                    Dim encoding As New ASCIIEncoding()
                    Texto = encoding.GetString(rtf, 0, Convert.ToInt32(bytesrecived))
                Else
                    Texto = String.Empty
                End If
            Else
                Texto = String.Empty
            End If

            Return Texto
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Function
End Class
