Imports DevExpress.LookAndFeel
Imports DevExpress.Skins
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Helpers
Imports Negocio

Public Class xfInicioIntegrado20241102Original
    Dim objnFG As New nFuncionesGenerales
    Dim Acceso As New xfAcceso
    Dim ds As New DataSet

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

    Private Sub tiCCxC_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs)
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

    Private Sub TileItem2_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs)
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

    Private Sub xfInicioIntegrado20241102Original_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        Application.ExitThread()
    End Sub

    Private Sub xfInicioIntegrado20241102Original_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitSkins()
        ds = objnFG.Consultas(String.Format("
            Select *
            From mseModulos;
        "), "Mod")

        'For i = 0 To ds.Tables(0).Rows.Count - 1
        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Contabilidad" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMContable.Enabled = True
        '        Else
        '            tiMContable.Enabled = False
        '        End If
        '    End If

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Caja" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMCaja.Enabled = True
        '        Else
        '            tiMCaja.Enabled = False
        '        End If
        '    End If

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Bancos" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMBancos.Enabled = True
        '        Else
        '            tiMBancos.Enabled = False
        '        End If
        '    End If

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Clientes" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMComercial.Enabled = True
        '        Else
        '            tiMComercial.Enabled = False
        '        End If
        '    End If

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Control de Inventario" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMInventario.Enabled = True
        '        Else
        '            tiMInventario.Enabled = False
        '        End If
        '    End If

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Activo Fijo" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMActivoFijo.Enabled = True
        '        Else
        '            tiMActivoFijo.Enabled = False
        '        End If
        '    End If

        '    tiMCompras.Enabled = False

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Cuentas x Pagar" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMCxP.Enabled = True
        '        Else
        '            tiMCxP.Enabled = False
        '        End If
        '    End If

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Recursos Humanos" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMCapitalHumano.Enabled = True
        '        Else
        '            tiMCapitalHumano.Enabled = False
        '        End If
        '    End If

        '    tiMPresupuesto.Enabled = False

        '    If ds.Tables(0).Rows(i).Item("descripcion") = "Seguridad" Then
        '        If ds.Tables(0).Rows(i).Item("activo") Then
        '            tiMConfiguracion.Enabled = True
        '        Else
        '            tiMConfiguracion.Enabled = False
        '        End If
        '    End If

        '    tiMCS.Enabled = True
        'Next i
    End Sub

    Private Sub tiLogo_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs)
        Dim xfIb As New xfInputBox
        xfIb.ShowDialog()
        If VerificaciondeAcceso = "paracuatirimicuaro" Then
            Dim ClientesCentinela As New xfClientesCentinela
            ClientesCentinela.ShowDialog()
        Else
            MsgBox("La contraseña no es correcta, por favor verifique e inténtelo de nuevo", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub tiDerechos_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs)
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

    Private Sub tiMContable_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMContable.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Contabilidad" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMCaja_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMCaja.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Caja" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMBancos_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMBancos.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Bancos" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMComercial_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMComercial.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Clientes" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMInventario_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMInventario.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Control de Inventario" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMActivoFijo_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMActivoFijo.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Activo Fijo" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMCxP_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMCxP.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Cuentas x Pagar" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMCapitalHumano_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMCapitalHumano.ItemClick
        Dim acceso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Recursos Humanos" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    acceso = False

                End If
            End If
        Next i
        If acceso Then
            pmRH.ShowPopup(Control.MousePosition)
        Else
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
    End Sub

    Private Sub tiMConfiguracion_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMConfiguracion.ItemClick
        Dim permiso As Boolean = True
        For i = 0 To ds.Tables(0).Rows.Count - 1
            If ds.Tables(0).Rows(i).Item("descripcion") = "Seguridad" Then
                If ds.Tables(0).Rows(i).Item("activo") = False Then
                    permiso = False
                End If
            End If
        Next i
        If permiso = False Then
            MsgBox("Este módulo no forma parte de la licencia, si usted desea utilizarlo pongase en contacto con el área de venta de SCONTA, gracias", vbOKOnly, "Advertencia")
            Exit Sub
        End If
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

    Private Sub tiMCS_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiMCS.ItemClick
        If IdEmpresa = 0 Then
            MsgBox("No ha Iniciado Sesión en ninguna empresa", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        MsgBox(String.Format("Cerrando Sesión para la Empresa: {0} - {1}", IdEmpresa, RazonSocial), vbOKOnly, "Dejando Sesión Actual")
        IdEmpresa = 0
        RazonSocial = String.Empty
    End Sub
End Class