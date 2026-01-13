Imports DevExpress.LookAndFeel
Imports DevExpress.Skins
Imports DevExpress.UserSkins
Imports Negocio

Public Class xfAcceso
    Dim objnFG As New nFuncionesGenerales
    Public Modulo As Integer

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub VerificarUsuarios()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select id_empresa,IdUsuario,id_rol,activo From mseUsuariosxEmpresa Where Activo = 1"), "UsuariosxEmpresa")
        If ds.Tables(0).Rows.Count = 0 Then
            MsgBox("No hay Usuarios registrados, por favor ingrese los usuarios y luego puede Iniciar Sesión", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        End If
    End Sub

    Private Sub CargarEmpresas()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,
                                                    Q2.razon_social,
                                                    Coalesce(Q2.ruc,Q2.cedula,'') as ruc,
                                                    Q1.id_rol,
                                                    Q3.descripcion,
                                                    Coalesce(Q2.[Utiliza Centro Costo],0),
                                                    Coalesce(Q2.Servicios,0)
                                            From mseUsuariosxEmpresa As Q1
                                            Inner Join mseEmpresas As Q2 On Q1.id_empresa = Q2.id_empresa
                                            Inner Join mseRoles As Q3 On Q1.id_rol = Q3.id_rol
                                            Where Q1.activo = 1 And Q1.IdUsuario = {0} /*And
                                            Q1.id_empresa = 6*/;", IdUsuario), "Empresas")
        If ds.Tables(0).Rows.Count = 0 Then
            If MsgBox("No existe el registro de ninguna empresa, desea ingresar una para poder Iniciar Sesión?", MsgBoxStyle.Critical + MsgBoxStyle.YesNo, "Advertencia") = vbYes Then
                Dim Empresas As New xfmseEmpresas 'xfEmpresas
                Empresas.ShowDialog()
                CargarEmpresas()
            Else
                SalidaTotal = True
                Close()
            End If
        Else
            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.BestFitColumns()
            IdEmpresa = ds.Tables(0).Rows(0).Item(0)
            RUC = ds.Tables(0).Rows(0).Item(2)
            Rol = ds.Tables(0).Rows(0).Item(4)
            RazonSocial = ds.Tables(0).Rows(0).Item(1)
            UtilizaCC = ds.Tables(0).Rows(0).Item(5)
            EmpresaServicios = ds.Tables(0).Rows(0).Item(6)
        End If
    End Sub

    Private Sub VerificarSesion()
        If tLogin.Text = vbNullString Then
            MsgBox("Debe ingresar un Id de usuario válido", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            tLogin.Focus()
        ElseIf tPassword.Text = vbNullString Then
            MsgBox("Debe ingresar una contraseña diferente de vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            tPassword.Focus()
        Else
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select Q1.IdUsuario,Q1.NombreCompleto,COALESCE(Q1.[Crear Combos],0) From mseUsuarios As Q1 Where Q1.Login = '{0}' And PWDCOMPARE('{1}',Q1.Password) = 1", tLogin.Text, tPassword.Text), "Usuarios")
            If ds.Tables(0).Rows.Count > 0 Then
                Usuario = tLogin.Text
                IdUsuario = ds.Tables(0).Rows(0).Item(0)
                NombreCompleto = ds.Tables(0).Rows(0).Item(1)
                CrearCombo = ds.Tables(0).Rows(0).Item(2)
                If OpcionesHabilitadas() = 0 Then
                    AccesoGarantizado = False
                Else
                    AccesoGarantizado = True
                End If
            Else
                MsgBox("El usuario o la contraseña proporcionadas son inválidos, por favor verifique", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                tLogin.Focus()
            End If
        End If
    End Sub

    Private Sub xfAcceso_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        'VerificarUsuarios()
        InitSkins()

        If Month(Now()) = 11 Or Month(Now()) = 12 Then
            TemaNavideño()
        End If
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        'Close()
        Application.ExitThread()
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbCrear.Click
        Dim ds As New DataSet
        Dim dt As New DataSet

        Try
            dt = objnFG.Consultas(String.Format("SELECT
                                                COALESCE(STUFF
                                                (
                                                    (
      	                                                SELECT	COALESCE(CONCAT(', ', mc.Cuenta, ' - ', mc.Descripcion),'')
      	                                                FROM mseConfiguracion AS mc
      	                                                WHERE mc.id_empresa = {0} AND 
      	                                                mc.Cuenta NOT IN (
      		                                                SELECT	ccc.Cuenta
      		                                                FROM cCatalogoContable AS ccc
      		                                                WHERE ccc.id_empresa = {0}	
      	                                                )
      	                                                FOR XML PATH ('')
                                                    )
                                                ,1,2,''),'') AS Cuentas	",
                                                gvRegistros.GetFocusedRowCellValue("id_empresa")), "Valida")
            If dt.Tables(0).Rows(0).Item(0) <> vbNullString Or dt.Tables(0).Rows(0).Item(0) <> "" Then
                MsgBox(String.Format("Existen cuentas contables en la configuración del módulo de contabilidad que no existen en el catálogo, por favor verifique para evitar problemas con la contabilización de las transacciones integradas, las cuentas son: {0}", dt.Tables(0).Rows(0).Item(0), vbOKOnly, "Advertencia"))
            End If

            ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,
                                                    Q2.razon_social,
                                                    Coalesce(Q2.ruc,Q2.cedula,'') as ruc,
                                                    Q1.id_rol,
                                                    Q3.descripcion,
                                                    Coalesce(Q2.[Utiliza Centro Costo],0),
                                                    Coalesce(Q2.Servicios,0),
                                                    Coalesce(Q3.permisos_admin,0),
                                                    Coalesce(Q2.[Registra Vehiculos],0),
                                                    Coalesce(Q3.ver_costo,0),
                                                    Coalesce(Q2.direccion,''),
                                                    Coalesce(Q2.ruc,''),
                                                    Coalesce(Q2.telefono,''),
                                                    Coalesce(Q2.[Nombre Cheque],''),
                                                    Coalesce(Q3.modificar_precio_venta,0),
                                                    Coalesce(Q3.modifica_descuento,0)
                                            From mseUsuariosxEmpresa As Q1
                                            Inner Join mseEmpresas As Q2 On Q1.id_empresa = Q2.id_empresa
                                            Inner Join mseRoles As Q3 On Q1.id_rol = Q3.id_rol
                                            Where Q1.activo = 1 And Q1.IdUsuario = {0}
                                            And Q1.id_empresa = {1};", IdUsuario,
                                                                       gvRegistros.GetFocusedRowCellValue("id_empresa")), "Empresas")

            If gvRegistros.DataSource Is Nothing Then
                MsgBox("Debe mostrarse la lista de Empresas a la que tiene acceso o verifique su contraseña y usuario")
                Exit Sub
            End If

            If IsDBNull(gvRegistros.GetFocusedRowCellValue("id_empresa")) Then
                MsgBox("Debe mostrarse la lista de Empresas a la que tiene acceso o verifique su contraseña y usuario")
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("id_empresa").ToString = String.Empty Then
                MsgBox("Usted debe marcar el Id de la Empresa con la que desea trabajar", vbCritical + vbOKOnly, "Advertencia")
                gcRegistros.Focus()
            Else
                IdEmpresa = gvRegistros.GetFocusedRowCellValue("id_empresa")
                RazonSocial = gvRegistros.GetFocusedRowCellValue("razon_social")
                RUC = ds.Tables(0).Rows(0).Item(2)
                Rol = ds.Tables(0).Rows(0).Item(4)
                UtilizaCC = ds.Tables(0).Rows(0).Item(5)
                EmpresaServicios = ds.Tables(0).Rows(0).Item(6)
                PermisoAdministrador = ds.Tables(0).Rows(0).Item(7)
                RegistraVehiculos = ds.Tables(0).Rows(0).Item(8)
                Vercosto = ds.Tables(0).Rows(0).Item(9)
                DireccionEmpresa = ds.Tables(0).Rows(0).Item(10)
                RUC = ds.Tables(0).Rows(0).Item(11)
                TelefonoEmpresa = ds.Tables(0).Rows(0).Item(12)
                NombreCheque = ds.Tables(0).Rows(0).Item(13)
                ModifcarPV = ds.Tables(0).Rows(0).Item(14)
                ModificaDescuento = ds.Tables(0).Rows(0).Item(15)
                Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tLogin_KeyDown(sender As Object, e As KeyEventArgs) Handles tLogin.KeyDown
        If e.KeyCode = Keys.Enter Then
            If tLogin.Text = "" Then
                tLogin.Focus()
                MsgBox("Debe ingresar el nombre de Usuario", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            ElseIf tPassword.Text <> "" Then
                VerificarUsuarios()
                VerificarSesion()
            Else
                tPassword.Focus()
                MsgBox("Debe ingresar una contraseña", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            End If
        End If
    End Sub

    Private Sub tPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles tPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            If tLogin.Text = "" Then
                tLogin.Focus()
                MsgBox("Debe ingresar el nombre de Usuario", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            ElseIf tPassword.Text <> "" Then
                'VerificarUsuarios()
                VerificarSesion()
                If AccesoGarantizado Then
                    CargarEmpresas()
                    Exit Sub
                Else
                    tPassword.Focus()
                End If
            Else
                tPassword.Focus()
                MsgBox("Debe ingresar una contraseña", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            End If
        End If
    End Sub

    Private Function OpcionesHabilitadas() As Integer
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("
                                            SELECT CASE WHEN COUNT(cor.id_opcion) IS NULL THEN 0 ELSE COUNT(cor.id_opcion) END
                                            FROM mseUsuariosxEmpresa AS cu
                                            INNER Join mseUsuarios As u ON cu.IdUsuario = u.IdUsuario
                                            INNER JOIN mseRoles AS cr ON cr.id_rol = cu.id_rol
                                            INNER JOIN mseOpcionesxRol AS cor ON cor.id_rol = cr.id_rol
                                            INNER JOIN mseOpciones AS co ON co.id_opcion = cor.id_opcion AND co.id_modulo = cor.id_modulo
                                            WHERE u.[login] = '{0}' AND cu.activo = 1 AND cu.id_rol IS NOT NULL", Usuario), "Opciones")
            Return ds.Tables(0).Rows(0).Item(0)
        Catch ex As Exception
            MsgBox("Error", ex.Message, vbOKOnly)
            Return -1
        End Try
    End Function

    'Private Sub tPassword_Validating(sender As Object, e As CancelEventArgs) Handles tPassword.Validating
    '    VerificarSesion()
    '    If AccesoGarantizado Then
    '        CargarEmpresas()
    '        Exit Sub
    '    Else
    '        e.Cancel = True
    '    End If
    'End Sub
End Class