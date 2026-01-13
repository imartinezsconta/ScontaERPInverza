Imports DevExpress.LookAndFeel
Imports DevExpress.Skins
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Helpers
Imports Negocio

Public Class xfInicioIntegrado20240813
    Dim objnFG As New nFuncionesGenerales
    Dim Acceso As New xfAcceso

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    'Private Sub InitSkinGallery()
    '    SkinHelper.InitSkinGallery(rgbiFormas, True)
    'End Sub

    Public Function VerificarClientes() As Boolean
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select id_cliente,ruc,razon_social,gerente_general From mseClientes"), "Clientes")
            If ds.Tables(0).Rows.Count = 0 Then
                MsgBox("No hay Clientes registrados, por favor ingrese los datos para poder iniciar Sesión", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly, "Error")
        End Try
    End Function

    Public Function VerificarEmpresas() As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select id_cliente,id_empresa,ruc,cedula,razon_social,gerente_general From mseEmpresas Where activa = 1"), "Clientes")
        If ds.Tables(0).Rows.Count = 0 Then
            MsgBox("No hay Empresas registradas, por favor ingrese los datos para poder iniciar Sesión", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Return False
        Else
            Return True
        End If
    End Function

    Public Function VerificarUsuariosxRol() As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select id_empresa,IdUsuario,id_rol,fecha From mseUsuariosxEmpresa Where activo = 1"), "UsuariosxRol")
        If ds.Tables(0).Rows.Count = 0 Then
            MsgBox("No hay asignado Roles a ningún Usuario registrado, por favor ingrese los datos para poder iniciar Sesión", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Return False
        Else
            Return True
        End If
    End Function

    Private Sub tiCaja_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCaja.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim Caja As New mpCaja
                    ModuloAccesado = 8
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        Caja.Show()
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiContabilidad_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiContabilidad.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim Contabilidad As New mpContabilidad
                    ModuloAccesado = 1
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        Contabilidad.Show()
                        'MostrarFormulario(mpContabilidad, Me, acMensajes)
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiCRH_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCRH.ItemClick
        pmRH.ShowPopup(Control.MousePosition)
        'If VerificarClientes() Then
        '    If VerificarEmpresas() Then
        '        If VerificarUsuariosxRol() Then
        '            'Dim RH As New mpCapitalHumano
        '            ModuloAccesado = 2
        '            AccesoGarantizado = False
        '            If IdEmpresa = 0 Then
        '                'Acceso.ShowDialog()
        '                pmRH.ShowPopup(Control.MousePosition)
        '                Exit sub
        '            Else
        '                AccesoGarantizado = True
        '            End If

        '            If AccesoGarantizado = True Then
        '                'RH.Show()
        '                'mpRH.ShowDialog()
        '                pmRH.ShowPopup(Control.MousePosition)
        '                Exit Sub
        '            Else
        '                MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
        '                Exit Sub
        '            End If
        '        Else
        '            Exit Sub
        '        End If
        '        Exit Sub
        '    End If
        'Else
        '    Exit Sub
        'End If
    End Sub

    Private Sub tiCF_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCF.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim Facturas As New mpFacturacion
                    ModuloAccesado = 6
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        mpFacturacion.Show()
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiCCI_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCBancos.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim Bancos As New mpBancos
                    ModuloAccesado = 3
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        Bancos.Show()
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiSeguridad_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCSeguridad.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim Seguridad As New mpSeguridad
                    ModuloAccesado = 5
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        Seguridad.Show()
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiActivoFijo_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiActivoFijo.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim ActivoFijo As New mpActivoFijo
                    ModuloAccesado = 4
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        ActivoFijo.Show()
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiCCI_ItemClick_1(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCCI.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim almacen As New mpAlmacen
                    ModuloAccesado = 7
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        almacen.Show()
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
            Else
                Exit Sub
            End If
            Exit Sub
        End If
    End Sub

    Private Sub tiCxP_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCxP.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim CxP As New mpCuentasxPagar
                    ModuloAccesado = 9
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        CxP.Show()
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
            Else
                Exit Sub
            End If
            Exit Sub
        End If
    End Sub

    Private Sub tiCCxC_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCCxC.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim ActivoFijo As New mpActivoFijo
                    ModuloAccesado = 10
                    AccesoGarantizado = False
                    Acceso.ShowDialog()
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiClientes_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiClientes.ItemClick
        'Dim xfIb As New xfInputBox
        'xfIb.ShowDialog()
        'If VerificaciondeAcceso = "paracuatirimicuaro" Then
        '    Dim ClientesCentinela As New xfClientesCentinela
        '    ClientesCentinela.ShowDialog()
        'Else
        '    MsgBox("La contraseña no es correcta, por favor verifique e inténtelo de nuevo", vbOKOnly, "Advertencia")
        'End If
    End Sub

    Private Sub tiCEmpresas_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCEmpresas.ItemClick
        'Dim xfIb As New xfInputBox
        'xfIb.ShowDialog()
        'If VerificaciondeAcceso = "paracuatirimicuaro" Then
        '    Dim Empresas As New xfmseEmpresas 'xfEmpresas
        '    Usuario = "imartinez"
        '    Empresas.ShowDialog()
        'Else
        '    MsgBox("La contraseña no es correcta, por favor verifique e inténtelo de nuevo", vbOKOnly, "Advertencia")
        'End If
    End Sub

    Private Sub TileItem2_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles TileItem2.ItemClick
        Dim xfIb As New xfInputBox
        xfIb.ShowDialog()
        If VerificaciondeAcceso = "paracuatirimicuaro" Then
            Dim Usuarios As New xfUsuarios
            Usuario = "imartinez"
            Usuarios.ShowDialog()
        Else
            Application.ExitThread()
        End If
    End Sub

    Private Sub tiCerrarS_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCerrarS.ItemClick
        If IdEmpresa = 0 Then
            MsgBox("No ha Iniciado Sesión en ninguna empresa", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        MsgBox(String.Format("Cerrando Sesión para la Empresa: {0} - {1}", IdEmpresa, RazonSocial), vbOKOnly, "Dejando Sesión Actual")
        IdEmpresa = 0
        RazonSocial = String.Empty
    End Sub

    Private Sub bbiCH_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCH.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim mCH As New mpRH
                    ModuloAccesado = 2
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        mCH.Show()
                        Exit Sub
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub bbiNomina_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNomina.ItemClick
        If VerificarClientes() Then
            If VerificarEmpresas() Then
                If VerificarUsuariosxRol() Then
                    Dim mN As New mpNominas
                    ModuloAccesado = 2
                    AccesoGarantizado = False
                    If IdEmpresa = 0 Then
                        Acceso.ShowDialog()
                    Else
                        AccesoGarantizado = True
                    End If

                    If AccesoGarantizado = True Then
                        mN.Show()
                        Exit Sub
                    Else
                        MsgBox("No tiene habilitada ninguna Opción de Menú para este módulo, por favor contacte al Administrador del Sistema", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Else
                    Exit Sub
                End If
                Exit Sub
            End If
        Else
            Exit Sub
        End If
    End Sub

    Private Sub xfInicioIntegrado_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.ExitThread()
    End Sub

    Private Sub xfInicioIntegrado20240813_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitSkins()
        'TileItem3.ItemSize.Medium.Wide 
        'Me.Text = System.String.Format("Pantalla Modular ('{0}'), Actualizada al 26-01-2022 1334 - Ambiente de Producción.", My.Application.Info.Version.Major)
        'Me.InitSkinGallery()
    End Sub

    Private Sub tiLogo_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiLogo.ItemClick
        Dim xfIb As New xfInputBox
        xfIb.ShowDialog()
        If VerificaciondeAcceso = "paracuatirimicuaro" Then
            Dim ClientesCentinela As New xfClientesCentinela
            ClientesCentinela.ShowDialog()
        Else
            MsgBox("La contraseña no es correcta, por favor verifique e inténtelo de nuevo", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub tiDerechos_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiDerechos.ItemClick
        Dim xfIb As New xfInputBox
        xfIb.ShowDialog()
        If VerificaciondeAcceso = "paracuatirimicuaro" Then
            Dim Empresas As New xfmseEmpresas 'xfEmpresas
            Usuario = "imartinez"
            Empresas.ShowDialog()
        Else
            MsgBox("La contraseña no es correcta, por favor verifique e inténtelo de nuevo", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Application.ExitThread()
    End Sub
End Class