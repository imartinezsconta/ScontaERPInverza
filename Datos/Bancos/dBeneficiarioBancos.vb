Imports Entidades
Imports System.Data.SqlClient

Public Class dBeneficiarioBancos : Inherits dConectarBD

    Public Sub spbcBeneficiarios(objeBB As eBeneficiarioBancos)
        dConectarBD()
        Dim cmd As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcBeneficiarios", .Connection = Conexion}

        cmd.Parameters.Add("@id_empresa", SqlDbType.Int).Value = objeBB.IdEmpresa
        If objeBB.IdBeneficiario = 0 Then
            cmd.Parameters.Add("@IdBeneficiario", SqlDbType.Int).Value = objeBB.IdBeneficiario
            cmd.Parameters("@IdBeneficiario").SqlDbType = SqlDbType.Int
            cmd.Parameters("@IdBeneficiario").Direction = ParameterDirection.Output
        Else
            cmd.Parameters.Add("@IdBeneficiario", SqlDbType.Int).Value = objeBB.IdBeneficiario
        End If
        cmd.Parameters.Add("@Cedula", SqlDbType.VarChar).Value = objeBB.Cedula
        cmd.Parameters.Add("@NombreCompleto", SqlDbType.VarChar).Value = objeBB.NombreCompleto
        cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar).Value = objeBB.Direccion
        cmd.Parameters.Add("@Celular", SqlDbType.VarChar).Value = objeBB.Celular
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeBB.Activo
        cmd.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeBB.Uc
        cmd.Parameters.Add("@um", SqlDbType.VarChar).Value = objeBB.Um

        Try
            AbrirConexion()
            cmd.ExecuteNonQuery()
            objeBB.IdBeneficiario = IIf(IsDBNull(cmd.Parameters("@IdBeneficiario").Value), 0, cmd.Parameters("@IdBeneficiario").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cmd.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
