
Imports System.Data.SqlClient
Imports Entidades

Public Class D_Colaborador : Inherits dConectarBD
    Public Sub D_Colaborador()
    End Sub

    Public Sub abColaborador(ByVal objEntColaborador As E_Colaborador)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spColaborador", .Connection = Conexion}


        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objEntColaborador.IdEmpresa
        cm.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = objEntColaborador.IdEmpleado
        cm.Parameters.Add("@Nombres", SqlDbType.VarChar).Value = objEntColaborador.Nombres
        cm.Parameters.Add("@Apellidos", SqlDbType.VarChar).Value = objEntColaborador.Apellidos
        cm.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = objEntColaborador.IdDepartamento
        cm.Parameters.Add("@EstadoEmpleado", SqlDbType.VarChar).Value = objEntColaborador.EstadoEmpleado
        cm.Parameters.Add("@TipoEmpleado", SqlDbType.SmallInt).Value = objEntColaborador.TipoEmpleado
        cm.Parameters.Add("@IdNomina", SqlDbType.Int).Value = objEntColaborador.IdNomina
        cm.Parameters.Add("@IdPuesto", SqlDbType.Int).Value = objEntColaborador.IdPuesto
        cm.Parameters.Add("@FechaIngreso", SqlDbType.DateTime).Value = objEntColaborador.FechaIngreso
        cm.Parameters.Add("@Indemnizacion", SqlDbType.Bit).Value = objEntColaborador.Indemnizacion
        cm.Parameters.Add("@SalarioMensual", SqlDbType.Money).Value = objEntColaborador.SalarioMensual
        cm.Parameters.Add("@SalarioMensualUS", SqlDbType.Money).Value = objEntColaborador.SalarioMensualD
        cm.Parameters.Add("@FormaPago", SqlDbType.VarChar).Value = objEntColaborador.FormaPago
        cm.Parameters.Add("@Banco", SqlDbType.VarChar).Value = objEntColaborador.Banco
        cm.Parameters.Add("@NoCuenta", SqlDbType.VarChar).Value = objEntColaborador.NoCuenta
        cm.Parameters.Add("@NoCedula", SqlDbType.VarChar).Value = objEntColaborador.NoCedula
        cm.Parameters.Add("@NoINSS", SqlDbType.VarChar).Value = objEntColaborador.NoINSS
        cm.Parameters.Add("@EstadoCivil", SqlDbType.VarChar).Value = objEntColaborador.EstadoCivil
        cm.Parameters.Add("@FechaNacimiento", SqlDbType.DateTime).Value = objEntColaborador.FechaNacimiento
        cm.Parameters.Add("@LugarNacimiento", SqlDbType.VarChar).Value = objEntColaborador.LugarNacimiento
        cm.Parameters.Add("@Nacionalidad", SqlDbType.VarChar).Value = objEntColaborador.Nacionalidad
        cm.Parameters.Add("@Sexo", SqlDbType.VarChar).Value = objEntColaborador.Sexo
        cm.Parameters.Add("@Direccion", SqlDbType.Text).Value = objEntColaborador.Direccion
        cm.Parameters.Add("@TelefonoDomicilio", SqlDbType.VarChar).Value = objEntColaborador.TelefonoDomicilio
        cm.Parameters.Add("@TelefonoCelular", SqlDbType.VarChar).Value = objEntColaborador.TelefonoCelular
        cm.Parameters.Add("@TelefonoOficina", SqlDbType.VarChar).Value = objEntColaborador.TelefonoOficina
        cm.Parameters.Add("@IdNA", SqlDbType.Int).Value = objEntColaborador.IdNA
        cm.Parameters.Add("@Comentarios", SqlDbType.Text).Value = objEntColaborador.Comentarios
        cm.Parameters.Add("@DiasVacaciones", SqlDbType.Float).Value = objEntColaborador.DiasVacaciones
        cm.Parameters.Add("@DiasAguinaldo", SqlDbType.Float).Value = objEntColaborador.DiasAguinaldo
        cm.Parameters.Add("@SaldoAguinaldo", SqlDbType.Money).Value = objEntColaborador.SaldoAguinaldo
        cm.Parameters.Add("@SaldoIndemnizacion", SqlDbType.Money).Value = objEntColaborador.SaldoIndemnizacion
        cm.Parameters.Add("@TipoSangre", SqlDbType.VarChar).Value = objEntColaborador.TipoSangre
        cm.Parameters.Add("@Estatura", SqlDbType.VarChar).Value = objEntColaborador.Estatura
        cm.Parameters.Add("@ColorPiel", SqlDbType.VarChar).Value = objEntColaborador.ColorPiel
        cm.Parameters.Add("@ColorOjos", SqlDbType.VarChar).Value = objEntColaborador.ColorOjos
        cm.Parameters.Add("@ColorPelo", SqlDbType.VarChar).Value = objEntColaborador.ColorPelo
        cm.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar).Value = objEntColaborador.CorreoElectronico
        cm.Parameters.Add("@NoPasaporte", SqlDbType.VarChar).Value = objEntColaborador.NoPasaporte
        cm.Parameters.Add("@NoLicencia", SqlDbType.VarChar).Value = objEntColaborador.NoLicenciaConducir
        cm.Parameters.Add("@HorasExtras", SqlDbType.Bit).Value = objEntColaborador.HorasExtras
        cm.Parameters.Add("@Alergias", SqlDbType.Text).Value = objEntColaborador.Alergias
        cm.Parameters.Add("@Padecimientos", SqlDbType.Text).Value = objEntColaborador.Padecimientos
        cm.Parameters.Add("@Foto", SqlDbType.Image).Value = objEntColaborador.Foto
        cm.Parameters.Add("@Comision", SqlDbType.Bit).Value = objEntColaborador.Comision
        cm.Parameters.Add("@SalarioDolares", SqlDbType.Bit).Value = objEntColaborador.SalarioDolares
        cm.Parameters.Add("@Administracion", SqlDbType.Bit).Value = objEntColaborador.Administracion
        cm.Parameters.Add("@Vacaciones", SqlDbType.Money).Value = objEntColaborador.Vacaciones
        cm.Parameters.Add("@BonificacionC", SqlDbType.Float).Value = objEntColaborador.BonificacionC
        cm.Parameters.Add("@BonificacionD", SqlDbType.Float).Value = objEntColaborador.BonificacionD
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objEntColaborador.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objEntColaborador.Um
        cm.Parameters.Add("@IdDepartamentoGeografico", SqlDbType.Int).Value = objEntColaborador.IdDepartamentoGeografico
        cm.Parameters.Add("@IdMunicipio", SqlDbType.Int).Value = objEntColaborador.IdMunicipio
        cm.Parameters.Add("@CCPrestamos", SqlDbType.VarChar).Value = objEntColaborador.CCPrestamos
        cm.Parameters.Add("@IdEmbargoA", SqlDbType.Int).Value = objEntColaborador.IdEA
        cm.Parameters.Add("@PorcentajeEA", SqlDbType.Float).Value = objEntColaborador.PorcentajeEA
        cm.Parameters.Add("@IdEmbargoJ", SqlDbType.Int).Value = objEntColaborador.IdEJ
        cm.Parameters.Add("@PorcentajeEJ", SqlDbType.Float).Value = objEntColaborador.PorcentajeEJ
        cm.Parameters.Add("@IdNominaINSS", SqlDbType.Int).Value = objEntColaborador.IdNominaINSS
        cm.Parameters.Add("@TipoEmpleo", SqlDbType.Char).Value = objEntColaborador.TipoEmpleo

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

    Public Function ListarDatos() As DataSet
        Dim cm As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = "spvColaborador"
        cm.Connection = Conexion
        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
        Return ds
    End Function
End Class
