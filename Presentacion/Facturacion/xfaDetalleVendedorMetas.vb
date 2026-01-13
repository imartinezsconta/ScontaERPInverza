Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports System.ComponentModel
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.Utils
Imports System.IO

Public Class xfaDetalleVendedorMetas
    Dim objnFG As New nFuncionesGenerales
    Dim objeCompras As New efaCompras
    Dim objeComprasD As New efaComprasDetalle
    Dim objnCompras As New nCompras
    Dim TipoCambioEmision As Double = 0
    Dim Crear As Boolean = False
    Dim ColumnaModificada As String = String.Empty
    Dim bER As Boolean
    Dim IdRet As Boolean = False

    Dim objeVendedorMetas As New efa_VendedoresMetas
    Dim objnVendedorMetas As New nfa_VendedoresMetas
    Dim Enero As Decimal
    Dim Febrero As Decimal
    Dim Marzo As Decimal
    Dim Abril As Decimal
    Dim Mayo As Decimal
    Dim Junio As Decimal
    Dim Julio As Decimal
    Dim Agosto As Decimal
    Dim Septiembre As Decimal
    Dim Octubre As Decimal
    Dim Noviembre As Decimal
    Dim Diciembre As Decimal

    Private Sub CargarAP()
        ModuloAccesado = 6
    End Sub

    Private Sub CargarVendedorRegistro()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select     Q1.IdVendedor, 
                                                        Q1.[Cedula],
                                                        Q1.[Nombre Completo], 
                                                        Q1.[Cuenta Contable], 
                                                        Q2.Ubicacion, 
                                                        Q1.Correo, 
                                                        Q1.Direccion, 
                                                        Q1.Telefono,
                                                        Q1.Celular,
                                                        Q1.TipoVendedor,
                                                        Q3.ZonaGeografica
                                                From faVendedores As Q1 
                                                LEFT Outer JOIN faPuntoVenta As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdPuntoVenta = Q2.IdPuntoVenta 
                                                LEFT JOIN faZonaGeografica AS Q3 ON Q3.IdZonaGeografica =  Q1.IdZonaGeografica AND Q3.id_empresa =  Q1.id_empresa
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Vendedor")
        gluevVendedor.Columns.Clear()
        glueVendedor.Properties.DataSource = ds.Tables(0)
        glueVendedor.Properties.ValueMember = "IdVendedor"
        glueVendedor.Properties.DisplayMember = "Nombre Completo"
        gluevVendedor.OptionsView.ColumnAutoWidth = False
        gluevVendedor.BestFitColumns()
        glueVendedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub Cargar()
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,
                                                        Q1.id_VendedorMeta,
                                                        Q1.[Año],                                                   
                                                        Q1.FechaIngreso,
                                                        Q1.IdVendedor,
                                                        Q2.[Nombre Completo] AS Vendedor,                                               
                                                        Q1.Moneda,
                                                        Q1.Mes,
                                                        Q1.TC,
                                                        Q1.MontoMeta,
                                                        Q1.uc,
                                                        Q1.fc,
                                                        Q1.um,
                                                        Q1.fm
                                                  From  faVendedoresMetas As Q1                                              
                                                  INNER JOIN faVendedores AS Q2 ON 
                                                        Q1.IdVendedor =  Q2.IdVendedor AND 
                                                        Q1.id_empresa = Q2.id_empresa
                                                  WHERE Q1.id_empresa = {0}", IdEmpresa), "DetalleVendedor")
            gvRegistro.Columns.Clear()
            gcRegistro.DataSource = ds.Tables(0)
            gvRegistro.Columns.Item("id_empresa").Visible = False
            gvRegistro.Columns.Item("IdVendedor").Visible = False
            gvRegistro.Columns.Item("id_VendedorMeta").Visible = False
            gvRegistro.Columns.Item("Vendedor").Width = 210
            gvRegistro.OptionsView.ColumnAutoWidth = False
            gvRegistro.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#Region "Carga"
    Private Sub ActualizarAPDetalle()
        Dim ds As New DataSet
        Try
            gcRegistro.DataSource = Nothing
            gvRegistro.Columns.Clear()
            gvDetalles.Columns.Clear()
            objnFG.ConsultaEspecial(ds, String.Format("SELECT   Q1.id_empresa, 
                                                                Q1.id_VendedorMeta, 
                                                                Q1.FechaIngreso,
                                                                Q1.IdVendedor,
                                                                Q2.[Nombre Completo] AS Vendedor, 
                                                                Q1.Moneda,
                                                                Q1.Año,
                                                                Q1.Mes,
                                                                Q1.TC,
                                                                Q1.MontoMeta, 
                                                                Q1.uc,
                                                                Q1.fc,
                                                                Q1.um,
                                                                Q1.fm
                                                      From  faVendedoresMetas As Q1                                              
                                                      INNER JOIN faVendedores AS Q2 ON Q1.IdVendedor =  Q2.IdVendedor AND Q1.id_empresa = Q2.id_empresa
                                                      WHERE Q1.[Año] = {0}
                                                     AND Q1.id_empresa = {1}
                                                     ORDER BY Q1.[Año],Q2.[Nombre Completo] ASC", gvRegistro.GetFocusedRowCellValue("Año"), IdEmpresa), "DetalleVendedorSearchAll")

            gvRegistro.Columns.Clear()
            gcRegistro.DataSource = ds.Tables(0)
            gvRegistro.Columns.Item("id_empresa").Visible = False
            gvRegistro.Columns.Item("id_VendedorMeta").Visible = True
            gvRegistro.Columns.Item("IdVendedor").Visible = True
            gvRegistro.OptionsView.ColumnAutoWidth = False
            gvRegistro.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region
    Private Sub ActualizarProyeccionxVendedor()
        Colores = 0
        Dim ds As New DataSet
        Dim Vendedor As Integer = gvRegistro.GetFocusedRowCellValue("IdVendedor")
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
        Dim Informe As New xrProyeccionVendedor

        Informe.xlTitulo.Text = "Proyección del Vendedor"
        Informe.xlAño.Text = String.Format("Año : {0}", gvRegistro.GetFocusedRowCellValue("Año"))
        Informe.xlVendedor.Text = String.Format("Vendedor : {0}", gvRegistro.GetFocusedRowCellValue("Vendedor"))
        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            Informe.DataSource = Nothing
            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirVendedorProyeccion({0},{1},{2})",
                                                                IdEmpresa,
                                                                Vendedor,
                                                                Val(gvRegistro.GetFocusedRowCellValue("Año"))), "Detalleproyeccionvendedor")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrpbLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                'Informe2.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xlPeriodoBC.Text = RazonSocial
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub ActualizarInformeGeneral()
        Colores = 0
        Dim ds As New DataSet
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(20, 20, 20, 20)
        Dim Informe As New xrInformeGeneralMetasVendedores

        Informe.xrtitulo.Text = "Informe General Metas por Vendedores"
        Informe.xrAño.Text = String.Format("Año : {0}", gvRegistro.GetFocusedRowCellValue("Año"))
        'Informe.xlVendedor.Text = String.Format("Vendedor : {0}", gluevendedorsearch.Text)
        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
        Try
            Informe.DataSource = Nothing
            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimirInformeGVendedorMetas({0},{1})",
                                                                IdEmpresa,
                                                                Val(gvRegistro.GetFocusedRowCellValue("Año"))), "DetalleproyeccionGeneralvendedor")
            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrlMoneda.Text = String.Format("Moneda: {0}", gvRegistro.GetFocusedRowCellValue("Moneda"))
                Informe.xrlEmpresa.Text = RazonSocial
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            DialogodeEspera.Close()
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

#Region "Limpiar"
    Private Sub Limpiar()
        Try
            teIdMeta.Text = String.Empty
            glueVendedor.EditValue = -1
            deFechaIngreso.EditValue = Format(Now, "dd/MM/yyyy")
            cbMes.Text = String.Empty
            tMontoMeta.Text = 0.00
            tMontoMeta.Enabled = True
            tMontoMeta.Text = 0.00
            teTC.Text = 0.0000
            rgOpc.SelectedIndex = 0
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(Opcion As Boolean)
        wiBotonesRegistro.Buttons(0).Properties.Enabled = Opcion
        wiBotonesRegistro.Buttons(1).Properties.Enabled = Opcion
        wiBotonesRegistro.Buttons(2).Properties.Enabled = Not Opcion
        wiBotonesRegistro.Buttons(3).Properties.Enabled = Not Opcion
        wiBotonesRegistro.Buttons(4).Properties.Enabled = Opcion
        wiBotonesRegistro.Buttons(5).Properties.Enabled = Opcion
        wiBotonesRegistro.Buttons(6).Properties.Enabled = Opcion
    End Sub
#End Region

#Region "Load"
    Private Sub xfaDetalleVendedorMetas_Load(sender As Object, e As EventArgs) Handles Me.Load
        teAño.Text = Year(Now())
        teAño.Enabled = False
        teIdMeta.EditValue = ""

        Habilitar(True)
        gcMaestro.Enabled = False
        CargarVendedorRegistro()
        Cargar()
        CargarAP()

        With Me.glueVendedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = True
        End With
    End Sub
#End Region

#Region "BuscarTCE"
    Private Function BuscarTCE() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFechaIngreso.EditValue), "0000"), Format(Month(deFechaIngreso.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaIngreso.EditValue), "00"))
            ds = objnFG.Consultas(String.Format(" SELECT CASE WHEN ValorOficial IS NULL 
                                                                                 THEN 0 
                                                                                 ELSE ValorOficial 
                                                                                 END 
                                                                     FROM    cTasaCambio 
                                                                     WHERE  Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

#Region "BuscarTC"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFechaIngreso.EditValue = IIf(deFechaIngreso.EditValue = Nothing, Now, deFechaIngreso.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFechaIngreso.EditValue), "0000"),
                                                                     Format(Month(deFechaIngreso.EditValue), "00"),
                                                                     Format(Microsoft.VisualBasic.Day(deFechaIngreso.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("SELECT COALESCE(ValorOficial,0) 
                                                 FROM cTasaCambio WHERE Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

#Region "ValidarTC"
    Private Sub ValidarTC()
        teTC.Text = BuscarTC()
        If Val(teTC.Text) = 0 Or teTC.Text = vbNullString Then
            MsgBox("El Tipo de Cambio de Compra no ha sido registrada para esta fecha, por favor ingrese el valor antes de intentar grabar la Factura", vbOKOnly, "Advertencia")
            Limpiar()
            xtcPestañas.SelectedTabPageIndex = 0
            CargarAP()
            ActualizarAPDetalle()
        End If
    End Sub
#End Region


#Region "Validaciones Fechas"
    Private Sub deFechaIngreso_Validating(sender As Object, e As CancelEventArgs) Handles deFechaIngreso.Validating
        Try
            ValidarTC()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs)
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub glueEncargado_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub CargarObjeto()
        objeVendedorMetas.id_VendedorMeta = IIf(teIdMeta.Text = String.Empty, 0, teIdMeta.Text)
        If Val(teTC.EditValue) <= 0 Then
            MsgBox("No se puede guardar el registro porque no hay tipo de cambio válido, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        objeVendedorMetas.IdEmpresa = IdEmpresa
        objeVendedorMetas.IdVendedor = IIf(glueVendedor.EditValue.ToString = "-1", "", glueVendedor.EditValue)
        If rgOpc.EditValue = "Dólares" Then
            objeVendedorMetas.Moneda = rgOpc.EditValue
        ElseIf rgOpc.EditValue = "Córdobas" Then
            objeVendedorMetas.Moneda = rgOpc.EditValue
        End If
        objeVendedorMetas.FechaIngreso = deFechaIngreso.EditValue
        objeVendedorMetas.Año = teAño.Text
        objeVendedorMetas.Mes = cbMes.Text
        objeVendedorMetas.MontoMeta = tMontoMeta.Text
        objeVendedorMetas.TC = teTC.EditValue
        objeVendedorMetas.Uc = Usuario
        objeVendedorMetas.Um = Usuario
    End Sub

    Private Sub wiBotonesRegistro_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wiBotonesRegistro.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar"
                    ActualizarAPDetalle()
                    ModuloAccesado = 6
                Case "Nuevo"
                    Habilitar(False)
                    Limpiar()
                    gcMaestro.Enabled = True
                    deFechaIngreso.EditValue = Now()
                    deFechaIngreso.Select()
                Case "Guardar"
                    Try
                        CargarObjeto()
                        objnVendedorMetas.spfaVendedoresMetas(objeVendedorMetas)
                        MsgBox(String.Format("Registro realizado con exito !!!"))
                        Cargar()
                        Limpiar()

                        wiBotonesRegistro.Buttons(0).Properties.Enabled = True
                        wiBotonesRegistro.Buttons(1).Properties.Enabled = True
                        wiBotonesRegistro.Buttons(2).Properties.Enabled = False
                        wiBotonesRegistro.Buttons(3).Properties.Enabled = False
                        wiBotonesRegistro.Buttons(4).Properties.Enabled = True
                        wiBotonesRegistro.Buttons(5).Properties.Enabled = True
                        wiBotonesRegistro.Buttons(6).Properties.Enabled = True
                        deFechaIngreso.Select()
                        gcMaestro.Enabled = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Informe General"
                    ModuloAccesado = 6
                    ActualizarInformeGeneral()
                Case "Proyección por Vendedor"
                    ModuloAccesado = 6
                    ActualizarProyeccionxVendedor()
                Case "Regresar"
                    Close()
                Case "Cancelar"
                    Cargar()
                    Limpiar()
                    Habilitar(True)
                    gcMaestro.Enabled = False
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcRegistro_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistro.DoubleClick
        Dim ds As New DataSet
        Try
            Limpiar()
            Habilitar(False)
            gcMaestro.Enabled = True
            xtcPestañas.SelectedTabPageIndex = 1
            deFechaIngreso.Focus()
            deFechaIngreso.EditValue = gvRegistro.GetFocusedRowCellValue("FechaIngreso")
            teIdMeta.Text = gvRegistro.GetFocusedRowCellValue("id_VendedorMeta")
            teTC.EditValue = gvRegistro.GetFocusedRowCellValue("TC")
            glueVendedor.EditValue = IIf(IsDBNull(gvRegistro.GetFocusedRowCellValue("IdVendedor")), -1, gvRegistro.GetFocusedRowCellValue("IdVendedor"))
            rgOpc.SelectedIndex = IIf(gvRegistro.GetFocusedRowCellValue("Moneda") = "Córdobas", 0, 1)
            cmbAño.Text = gvRegistro.GetFocusedRowCellValue("Año")
            cbMes.Text = gvRegistro.GetFocusedRowCellValue("Mes")
            tMontoMeta.Text = gvRegistro.GetFocusedRowCellValue("MontoMeta")
            Moneda = gvRegistro.GetFocusedRowCellValue("Moneda")
            deFechaIngreso.Enabled = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistro_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistro.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistro.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub
End Class