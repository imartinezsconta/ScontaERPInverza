Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraPrinting.Drawing
Imports DevExpress.XtraReports.UI
Imports Negocio

Module Variables_Globales
    Public EtiquetaCierre As String
    Public IdEmpresa As Integer
    Public RazonSocial As String
    Public RUC As String = String.Empty
    Public Cedula As String
    Public Usuario As String
    Public NombreCompleto As String
    Public CrearCombo As Boolean = False
    Public Rol As String
    Public VerificaciondeAcceso As String
    Public OpcionxfAPSalario As Boolean
    Public IdUsuario As Integer
    Public TipoSolicitudes As Integer
    Public Moneda As String
    Public CuentaB As String
    Public Banco As String
    Public IdCuenta As Integer
    Public CuentaC As String
    Public CerrarFormulario As Boolean = False
    Public NombreCuenta As String
    Public IDBanco As Integer
    Public NodeCta As String
    Public ModCheque As Boolean = False
    Public ModuloAccesado As Integer
    Public SalidaTotal As Boolean
    Public AccesoGarantizado As Boolean
    Public ChequeProveedoresCompra As String
    Public NoChequeProveedoresCompra As String
    Public CCChequeProveedoresCompra As String
    Public TransferenciaProveedoresCompra As String
    Public IngresoSalidaCaja As String
    Public ChequeTransferenciaPlanilla As String
    Public TransfProveedoresCompra As String
    Public FacturasPagadasProveedores As String
    Public IdProveedor As String
    Public IdCaja As Integer
    Public IdFormaPago As Integer
    Public IdCliente As Integer
    Public ROCC As Boolean 'Moneda con la que se va a pagar el ROC, verdadero si es córdobas y falso si es dólares
    Public TipoROC As String
    Public ConceptoROC As String
    Public NoROC As String
    Public NoROCAnterior As String
    Public IdROC As Integer
    Public MonedaPago As Boolean
    Public TasaCambioParalelo As Double
    Public FechaROC As Date
    Public ReferenciaTMProveedores As String
    Dim objnFg As New nFuncionesGenerales
    Public Colores As Integer = 0
    Public DirectorioDelLog As String = IO.Path.GetDirectoryName(Application.ExecutablePath) + "\Logs\Log.txt"
    Public TipoReporteLibro As String
    Public UtilizaCC As Boolean
    Public IdROCVentaCaja As Integer
    Public NoROCManual As Boolean
    Public FacturaROC As Boolean
    Public DFPexitosa As Boolean
    Public DFPLocalexitosa As Boolean
    Public RegresaROC As Boolean = False
    Public NPoliza As String
    Public IdSalidaCaja As String
    Public EmpresaServicios As Boolean
    Public ChequeEncargadoCompra As String
    Public NoChequeEncargadoCompra As String
    Public TransferenciaEncargadosCompra As String
    Public TransfEncargadosCompra As String
    Public FacturasPagadasEncargado As String
    Public IdEncargado As Integer
    Public EncargadoCajaChica As String
    Public CCChequeEncargadoCompra As String
    Public MovCajaChica As Boolean
    Public PermisoAdministrador As Boolean = False
    Public RegistraVehiculos As Boolean = False
    Public Vercosto As Boolean = False
    Public OpcionReportesAlmacen As String = String.Empty
    Public DireccionEmpresa As String = String.Empty
    Public TelefonoEmpresa As String = String.Empty
    Public NombreCheque As String = String.Empty
    Public ModifcarPV As Boolean = False
    Public ModificaDescuento As Boolean = False
    Public nombreEnsamblado As String = "SCONTA"
    Public cantidadLicencias As Integer = 0

    Public Sub ImprimirInforme(ByVal Query As String, ByVal NombreTabla As String, ByVal acTexto As DevExpress.XtraBars.Alerter.AlertControl, ByVal Formulario As System.Windows.Forms.Form, ByVal Informe As DevExpress.XtraReports.UI.XtraReport, ByVal Mensaje As String)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Consulta = New SqlClient.SqlCommand
        Dim Adaptador = New SqlClient.SqlDataAdapter
        Dim Tabla = New DataSet
    End Sub

    Public Sub TemaNavideño()
        ' Register the Winter Joy skin.  
        Dim asm As Reflection.Assembly = GetType(DevExpress.UserSkins.WinterJoy).Assembly
        DevExpress.XtraEditors.WindowsFormsSettings.RegisterUserSkins(asm)
        ' Apply the skin.  
        DevExpress.XtraEditors.WindowsFormsSettings.DefaultLookAndFeel.SetSkinStyle("Winter Joy")
    End Sub
    Function IsFormLoaded(ByVal frmName As String, ByVal fMdi As Form) As Boolean
        Dim X As Integer

        For X = 0 To (fMdi.MdiChildren.Length) - 1
            If fMdi.MdiChildren(X).Name = frmName Then
                Return True
            End If
        Next
        Return False
    End Function

    Function MostrarFormulario(ByVal vForm As Form, ByVal vMdi As Form, ByVal acTexto As DevExpress.XtraBars.Alerter.AlertControl) As Boolean
        Dim vReturn As Boolean

        Try
            If IsFormLoaded(vForm.Name, vMdi) Then
                acTexto.Show(vMdi, "Nuevo Mensaje", String.Format("Ventana {0}{1} Se encuentra abierta ", vForm.Text, vbCrLf))
                vForm.BringToFront()
                vForm.Select()
                vForm.Activate()
            Else
                Try
                    ' Referenciamos el ensamblado que se está ejecutando. 

                    Dim asm As Reflection.Assembly =
                        Reflection.Assembly.GetExecutingAssembly()
                    ' Obtenemos una referencia de un objeto Form que 
                    ' conocemos que se encuentra en el ensamblado actual. 
                    Dim Ensamblado As Reflection.AssemblyName = asm.GetName()
                    Dim Formulario As String = String.Format("{0}.{1}", nombreEnsamblado, vForm.Name)
                    ' MessageBox.Show(Formulario)

                    Dim frm As Form =
                                        CType(asm.CreateInstance(Formulario), Form)
                    frm.MdiParent = vMdi

                    frm.Show()
                Catch ex As Exception
                    acTexto.Show(vMdi, "Nuevo Mensaje", ex.Message)
                End Try
            End If
            vReturn = True
        Catch ex As Exception
            vReturn = False
            acTexto.Show(vMdi, "Nuevo Mensaje", ex.Message & " Error Iniciando formulario nivel superior")
        End Try
        Return vReturn
    End Function

    Public Function buscarLogoReporte(ds As DataSet) As Image
        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
            Return Nothing
        Else
            Dim Img() As Byte = Nothing
            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
            Try
                Dim ms As New MemoryStream(Img)
                Return Image.FromStream(ms)
            Catch ex As Exception
                MsgBox(ex.Message)
                Return Nothing
            End Try
        End If
    End Function

    Public Sub ReiniciarVariablesCaja()
        IdProveedor = 0
        IdCaja = 0
        IdFormaPago = 0
        IdCliente = 0
        ROCC = False
        TipoROC = ""
        ConceptoROC = ""
        NoROC = ""
        IdROC = 0
        MonedaPago = False
        TasaCambioParalelo = 0
        FechaROC = Format(Now, "dd/MM/yyyy")
    End Sub

    Public Sub CargarFechas(Modulo As Integer, ByRef Fi As Date, ByRef Ff As Date, Fijar As Boolean)
        Select Case Modulo
            Case 1
                If Year(My.Settings.FIConta) < 1900 And Fijar = False Then
                    My.Settings.FIConta = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFConta = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FIConta
                    Ff = My.Settings.FFConta
                ElseIf Year(My.Settings.FIConta) > 1900 And Fijar = False Then
                    Fi = My.Settings.FIConta
                    Ff = My.Settings.FFConta
                Else
                    My.Settings.FIConta = Fi
                    My.Settings.FFConta = Ff
                End If
            Case 2
                If Year(My.Settings.FIRH) < 1900 And Fijar = False Then
                    My.Settings.FIRH = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFRH = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FIRH
                    Ff = My.Settings.FFRH
                ElseIf Year(My.Settings.FIRH) > 1900 And Fijar = False Then
                    Fi = My.Settings.FIRH
                    Ff = My.Settings.FFRH
                Else
                    My.Settings.FIRH = Fi
                    My.Settings.FFRH = Ff
                End If
            Case 3
                If Year(My.Settings.FIBancos) < 1900 And Fijar = False Then
                    My.Settings.FIBancos = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFBancos = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FIBancos
                    Ff = My.Settings.FFBancos
                ElseIf Year(My.Settings.FIBancos) > 1900 And Fijar = False Then
                    Fi = My.Settings.FIBancos
                    Ff = My.Settings.FFBancos
                Else
                    My.Settings.FIBancos = Fi
                    My.Settings.FFBancos = Ff
                End If
            Case 4
                If Year(My.Settings.FIActivos) < 1900 And Fijar = False Then
                    My.Settings.FIActivos = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFActivos = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FIActivos
                    Ff = My.Settings.FFActivos
                ElseIf Year(My.Settings.FIActivos) > 1900 And Fijar = False Then
                    Fi = My.Settings.FIActivos
                    Ff = My.Settings.FFActivos
                Else
                    My.Settings.FIActivos = Fi
                    My.Settings.FFActivos = Ff
                End If
            Case 6
                If Year(My.Settings.FIClientes) < 1900 And Fijar = False Then
                    My.Settings.FIClientes = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFClientes = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FIClientes
                    Ff = My.Settings.FFClientes
                ElseIf Year(My.Settings.FIClientes) > 1900 And Fijar = False Then
                    Fi = My.Settings.FIClientes
                    Ff = My.Settings.FFClientes
                Else
                    My.Settings.FIClientes = Fi
                    My.Settings.FFClientes = Ff
                End If
            Case 7
                If Year(My.Settings.FIAlmacen) < 1900 And Fijar = False Then
                    My.Settings.FIAlmacen = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFAlmacen = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FIAlmacen
                    Ff = My.Settings.FFAlmacen
                ElseIf Year(My.Settings.FIAlmacen) > 1900 And Fijar = False Then
                    Fi = My.Settings.FIAlmacen
                    Ff = My.Settings.FFAlmacen
                Else
                    My.Settings.FIAlmacen = Fi
                    My.Settings.FFAlmacen = Ff
                End If
            Case 8
                If Year(My.Settings.FICaja) < 1900 And Fijar = False Then
                    My.Settings.FICaja = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFCaja = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FICaja
                    Ff = My.Settings.FFCaja
                ElseIf Year(My.Settings.FICaja) > 1900 And Fijar = False Then
                    Fi = My.Settings.FICaja
                    Ff = My.Settings.FFCaja
                Else
                    My.Settings.FICaja = Fi
                    My.Settings.FFCaja = Ff
                End If
            Case 9
                If Year(My.Settings.FICxP) < 1900 And Fijar = False Then
                    My.Settings.FICxP = Date.Now.AddDays(-Now.Day + 1)
                    My.Settings.FFCxP = Date.Now.AddDays(-Now.Day + 1).AddMonths(1).AddDays(-1)
                    Fi = My.Settings.FICxP
                    Ff = My.Settings.FFCxP
                ElseIf Year(My.Settings.FICxP) > 1900 And Fijar = False Then
                    Fi = My.Settings.FICxP
                    Ff = My.Settings.FFCxP
                Else
                    My.Settings.FICxP = Fi
                    My.Settings.FFCxP = Ff
                End If
        End Select
        My.Settings.Save()
    End Sub

    Public Function MesCerrado(ByRef Ano, ByRef Mes) As Boolean
        Dim ds As New DataSet

        Try
            ds = objnFg.Consultas(String.Format("Select Cerrado From cPeriodoFiscal Where id_empresa = {0} And Año = {1} And Mes = {2}", IdEmpresa, Ano, Mes), "MesCerrado")
            If ds.Tables(0).Rows.Count > 0 Then
                If ds.Tables(0).Rows(0).Item(0) = True Then
                    MesCerrado = True
                Else
                    MesCerrado = False
                End If
            Else
                MesCerrado = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            MesCerrado = False
        End Try
    End Function

    Public Function CompensarDescuadre(IdEmpresa As Integer, IdDocumento As String, CuentaBanco As String, Ingreso As Boolean) As Double
        Dim ds As New DataSet
        Dim dn As New DataSet

        Dim TotalDebe As Double
        Dim TotalHaber As Double
        Dim ValorAjuste As Double

        Try
            ds = objnFg.Consultas(String.Format("Select  Coalesce(SUM(DebeC$),0),
                                                         Coalesce(SUM(HaberC$),0)
                                                From bcDocumentosDetalle
                                                Where id_empresa = {0} And
                                                IdDocumento = '{1}'", IdEmpresa,
                                                              IdDocumento), "Validacion")
            If ds.Tables(0).Rows.Count > 0 Then
                TotalDebe = ds.Tables(0).Rows(0).Item(0)
                TotalHaber = ds.Tables(0).Rows(0).Item(1)

                If (TotalDebe - TotalHaber) <= -0.01 And (TotalDebe - TotalHaber) > -0.02 And Ingreso = True Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             DebeC$ = DebeC$  + {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                          (TotalHaber - TotalDebe), IdEmpresa, IdDocumento, CuentaBanco))
                ElseIf (TotalDebe - TotalHaber) <= 0.01 And (TotalDebe - TotalHaber) > 0 And Ingreso = True Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             DebeC$ = DebeC$  - {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                          (TotalHaber - TotalDebe), IdEmpresa, IdDocumento, CuentaBanco))
                ElseIf (TotalDebe - TotalHaber) <= -0.01 And (TotalDebe - TotalHaber) > -0.02 And Ingreso = False Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             HaberC$ = HaberC$  + {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                              (TotalHaber - TotalDebe), IdEmpresa, IdDocumento, CuentaBanco))
                ElseIf (TotalDebe - TotalHaber) <= 0.01 And (TotalDebe - TotalHaber) > 0 And Ingreso = False Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             HaberC$ = HaberC$  - {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                              (TotalHaber - TotalDebe), IdEmpresa, IdDocumento, CuentaBanco))
                End If
            End If

            ds = objnFg.Consultas(String.Format("Select  Coalesce(SUM(DebeC$),0),
                                                         Coalesce(SUM(HaberC$),0)
                                                From bcDocumentosDetalle
                                                Where id_empresa = {0} And
                                                IdDocumento = '{1}'", IdEmpresa,
                                                              IdDocumento), "Validacion")
            If ds.Tables(0).Rows.Count > 0 Then
                TotalDebe = ds.Tables(0).Rows(0).Item(0)
                TotalHaber = ds.Tables(0).Rows(0).Item(1)
            End If

            If Math.Abs((TotalDebe - TotalHaber)) = 0 And Ingreso = True Then
                dn = objnFg.Consultas(String.Format("Select SUM(DebeC$) From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}' And CuentaContable = '{2}'",
                                               IdEmpresa,
                                               IdDocumento,
                                               CuentaBanco), "Detalle")
                ValorAjuste = dn.Tables(0).Rows(0).Item(0)
            ElseIf Math.Abs((TotalDebe - TotalHaber)) = 0 And Ingreso = True Then
                dn = objnFg.Consultas(String.Format("Select SUM(HaberC$) From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}' And CuentaContable = '{2}'",
                                               IdEmpresa,
                                               IdDocumento,
                                               CuentaBanco), "Detalle")
                ValorAjuste = dn.Tables(0).Rows(0).Item(0)
            Else
                ValorAjuste = 0
            End If

            Return ValorAjuste
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        End Try
    End Function

    Public Function CompensarDescuadreDolares(IdEmpresa As Integer, IdDocumento As String, CuentaBanco As String, Ingreso As Boolean) As Double
        Dim ds As New DataSet
        Dim dn As New DataSet

        Dim TotalDebeU As Double
        Dim TotalHaberU As Double
        Dim ValorAjuste As Double

        Try
            ds = objnFg.Consultas(String.Format("Select  Coalesce(SUM(DebeU$),0),
                                                         Coalesce(SUM(HaberU$),0)
                                                From bcDocumentosDetalle
                                                Where id_empresa = {0} And
                                                IdDocumento = '{1}'", IdEmpresa,
                                                              IdDocumento), "Validacion")
            If ds.Tables(0).Rows.Count > 0 Then
                TotalDebeU = ds.Tables(0).Rows(0).Item(0)
                TotalHaberU = ds.Tables(0).Rows(0).Item(1)

                If (TotalDebeU - TotalHaberU) <= -0.01 And (TotalDebeU - TotalHaberU) > -0.02 And Ingreso = True Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             DebeU$ = DebeU$  + {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                          (TotalHaberU - TotalDebeU), IdEmpresa, IdDocumento, CuentaBanco))
                ElseIf (TotalDebeU - TotalHaberU) <= 0.01 And (TotalDebeU - TotalHaberU) > 0 And Ingreso = True Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             DebeU$ = DebeU$  - {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                          (TotalHaberU - TotalDebeU), IdEmpresa, IdDocumento, CuentaBanco))
                ElseIf (TotalDebeU - TotalHaberU) <= -0.01 And (TotalDebeU - TotalHaberU) > -0.02 And Ingreso = False Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             HaberU$ = HaberU$  + {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                              (TotalHaberU - TotalDebeU), IdEmpresa, IdDocumento, CuentaBanco))
                ElseIf (TotalDebeU - TotalHaberU) <= 0.01 And (TotalDebeU - TotalHaberU) > 0 And Ingreso = False Then
                    objnFg.EjecutarComando(String.Format("Update bcDocumentosDetalle
                                                          Set
                                                             HaberU$ = HaberU$  - {0}
                                                          Where id_empresa = {1} And IdDocumento = '{2}'
                                                          And CuentaContable = '{3}'",
                                                              (TotalHaberU - TotalDebeU), IdEmpresa, IdDocumento, CuentaBanco))
                End If
            End If

            ds = objnFg.Consultas(String.Format("Select  Coalesce(SUM(DebeU$),0),
                                                         Coalesce(SUM(HaberU$),0)
                                                From bcDocumentosDetalle
                                                Where id_empresa = {0} And
                                                IdDocumento = '{1}'", IdEmpresa,
                                                              IdDocumento), "Validacion")
            If ds.Tables(0).Rows.Count > 0 Then
                TotalDebeU = ds.Tables(0).Rows(0).Item(0)
                TotalHaberU = ds.Tables(0).Rows(0).Item(1)
            End If

            If Math.Abs((TotalDebeU - TotalHaberU)) = 0 And Ingreso = True Then
                dn = objnFg.Consultas(String.Format("Select SUM(DebeU$) From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}' And CuentaContable = '{2}'",
                                               IdEmpresa,
                                               IdDocumento,
                                               CuentaBanco), "Detalle")
                ValorAjuste = dn.Tables(0).Rows(0).Item(0)
            ElseIf Math.Round((TotalDebeU - TotalHaberU)) = 0 And Ingreso = False Then
                dn = objnFg.Consultas(String.Format("Select SUM(HaberU$) From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{1}' And CuentaContable = '{2}'",
                                               IdEmpresa,
                                               IdDocumento,
                                               CuentaBanco), "Detalle")
                ValorAjuste = dn.Tables(0).Rows(0).Item(0)
            Else
                ValorAjuste = 0
            End If

            Return ValorAjuste
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        End Try
    End Function


    Public Sub Log(ByVal sPathName As String, ByVal sMsg As String, Optional ByVal MostrarMsgBox As Boolean = True, Optional ByVal TipoDeMsgBox As MessageBoxIcon = MessageBoxIcon.Information)
        ErrorLog(sPathName, sMsg)
        If (MostrarMsgBox = True) Then
            MessageBox.Show("Ha Ocurrido un error,Consultelo con el Administrador del Sistema", "Facturacion", MessageBoxButtons.OK, TipoDeMsgBox)
        End If
    End Sub

    Public Sub ErrorLog(ByVal sPathName As String, ByVal sErrMsg As String)
        Try
            Dim sYear As String = DateTime.Now.Year.ToString()
            Dim sMonth As String = DateTime.Now.Month.ToString()
            Dim sDay As String = DateTime.Now.Day.ToString()
            Dim sErrorTime As String = sYear + sMonth + sDay

            Dim sLogFormat As String = DateTime.Now.ToShortDateString().ToString() + " " + DateTime.Now.ToLongTimeString().ToString()

            Dim sw As System.IO.StreamWriter = New System.IO.StreamWriter(sPathName.Replace(".", "." + sErrorTime + "."), True)
            sw.WriteLine("====>" + sLogFormat + sErrMsg + " <====" + vbNewLine)
            sw.Flush()
            sw.Close()

        Catch ex As Exception
            Dim fi As System.IO.FileInfo = New System.IO.FileInfo(sPathName)
            System.IO.Directory.CreateDirectory(fi.DirectoryName)
            ErrorLog(sPathName, sErrMsg)
        End Try

    End Sub

    Public Sub BuscarProducto(ByRef CodigoAlterno As String, ByRef Id As String, ByRef UM As String, ByRef Costo As Double, ByVal deFecha As String, ByVal IdBodega As Integer)
        Dim ds As New DataSet
        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha), "0000"), Format(Month(deFecha), "00"), Format(Microsoft.VisualBasic.Day(deFecha), "00"))
        ds = objnFg.Consultas(String.Format("Select	ccep.IdEquipoProducto,
		                                            ccep.[Unidad Medida],
                                                    dbo.fCostoPromedioxEmpresaxBodega(ccep.id_empresa,'{2}',{3},ccep.IdEquipoProducto) AS Costo
                                            From ciCatalogoEP AS ccep 
                                            Where ccep.[Codigo Alterno] = '{0}' and ccep.id_empresa = {1}", CodigoAlterno, IdEmpresa, sFecha, IdBodega), "Consulta")
        If ds.Tables(0).Rows.Count > 0 Then
            Id = ds.Tables(0).Rows(0).Item(0)
            UM = ds.Tables(0).Rows(0).Item(1)
            Costo = IIf(IsDBNull(ds.Tables(0).Rows(0).Item(2)), 0.00, ds.Tables(0).Rows(0).Item(2))
        Else
            Id = String.Empty
            UM = String.Empty
        End If
    End Sub

    Public Function CrearMarcadeAgua(ByVal report As XtraReport, texto As String) As Watermark
        Try
            Dim textWatermark As New Watermark()

            textWatermark.Text = texto
            textWatermark.TextDirection = DirectionMode.ForwardDiagonal
            textWatermark.Font = New Font("Tahoma", 80)
            textWatermark.ForeColor = Color.Red
            textWatermark.TextTransparency = 200
            report.Watermark.PageRange = "All"
            Return textWatermark
        Catch ex As Exception
            Return Nothing
            MsgBox(ex.Message)
        End Try
    End Function
End Module
