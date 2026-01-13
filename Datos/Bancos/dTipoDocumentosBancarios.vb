Imports Entidades
Imports System.Data.SqlClient

Public Class dTipoDocumentosBancarios : Inherits dConectarBD

    Public Sub spTipoDocumentosBancos(objeTDB As eTipoDocumentosBancarios)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spTipoDocumentoBancos", .Connection = Conexion}

        cm.Parameters.Add("@id_empresa", SqlDbType.Int).Value = objeTDB.IdEmpresa
        If objeTDB.IdTipoDocumento = 0 Then
            cm.Parameters.Add("@IdTipoDocumento", SqlDbType.Int).Value = objeTDB.IdTipoDocumento
            cm.Parameters("@IdTipoDocumento").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoDocumento").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoDocumento", SqlDbType.Int).Value = objeTDB.IdTipoDocumento
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeTDB.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeTDB.Activo
        cm.Parameters.Add("@Ingreso", SqlDbType.Bit).Value = objeTDB.Ingreso
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTDB.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeTDB.Uc
        cm.Parameters.Add("@Cheque", SqlDbType.Bit).Value = objeTDB.Cheque

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeTDB.IdTipoDocumento = IIf(IsDBNull(cm.Parameters("@IdTipoDocumento").Value), 0, cm.Parameters("@IdTipoDocumento").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try

    End Sub

End Class
