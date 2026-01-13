Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraBars.Docking2010
Imports System.IO
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraEditors

Partial Public Class xfCatalogoProductos
    Dim objNegFG As New nFuncionesGenerales
    Dim objnEquipos As New nEquiposProductos
    Dim objeEquipos As New eEquiposProductos
    Dim riFoto As New DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            If RegistraVehiculos Then
                ds = objNegFG.Consultas(String.Format("/*Update ciCatalogoEP Set Combo = 0 Where id_empresa = {0} And Combo Is Null;*/
                                              Select    Q1.IdEquipoProducto,
                                                        Q1.Combo,
                                                        Q1.[Combo Dinamico],
                                                        Q1.IdEPPadre,
                                                        Q1.[Codigo SAC],
                                                        Q1.[Codigo Alterno],
                                                        Q1.Activa,
                                                        Q1.[CC Inventario],
                                                        Q1.[CC Costo],
                                                        Q1.[CC Ventas],
                                                        Q1.[CC Descuentos],
                                                        Q1.Descripcion,
                                                        Q1.[Codigo Anterior],
                                                        Q1.IdInventario,
                                                        Q1.IdVenta,
                                                        Q1.[Unidad Medida],
                                                        Q1.IdMarca,
                                                        Q2.Marca,
                                                        Q1.[Precio Venta],
                                                        Q1.Nivel,
                                                        Q1.[IdBodegaPermanente] As [Bodega Asignada],
                                                        Q3.Descripcion As Bodega,
                                                        Q1.Aplicaciones,
                                                        Q1.Imagen,
                                                        Q1.Transaccional,
                                                        Q1.Minimo,
                                                        Q1.Maximo,
                                                        Q1.Servicio,
                                                        Q1.[Precio Dolarizado],
                                                        Q1.[Tipo Producto],
                                                        Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                        Coalesce(Q1.[Tipo Vehiculo],'') As [Tipo Vehiculo],
				                                        Coalesce(Q1.Marca,'') As [Marca Vehiculo],  
				                                        Coalesce(Q1.Modelo,'') As Modelo, 
				                                        Coalesce(Q1.Clase,'') As Clase, 
				                                        Coalesce(Q1.Color,'') As Color, 
				                                        Coalesce(Q1.Chasis,'') As Chasis, 
				                                        Coalesce(Q1.Motor,'') As Motor, 
				                                        Coalesce(Q1.VIN,'') As VIN, 
				                                        Coalesce(Q1.Cilindros,0) As Cilindros,
				                                        Coalesce(Q1.Cilindraje,'') As Cilindraje,
				                                        Coalesce(Q1.Combustible,'') As Combustible,
				                                        Coalesce(Q1.[Numero Asiento],'') As [Numero Asiento], 
				                                        Coalesce(Q1.[Numero Pasajeros],'') As [Numero Pasajeros],
				                                        Coalesce(Q1.Declaracion,'') As Declaracion, 
				                                        Coalesce(Q1.[Año],0) As [Año],
                                                        Coalesce(Q1.[Velocidades],'') As [Velocidades],
                                                        Coalesce(Q1.Margen,0.00) As Margen,
                                                        Q1.uc,
                                                        Q1.um,
                                                        Q1.fc,
                                                        Q1.fm
                                                From ciCatalogoEP As Q1 
                                                Left Outer Join ciBodegas As Q3 On 
                                                    Q1.id_empresa = Q3.id_empresa And 
                                                    Q1.IdBodegaPermanente = Q3.IdBodega 
                                                Left Outer Join ciCatalogoMarcas As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdMarca = Q2.IdMarca 
                                                Where Q1.id_empresa = {0} 
                                                Order By Q1.IdEquipoProducto ", IdEmpresa), "Equipos")
            Else
                ds = objNegFG.Consultas(String.Format("/*Update ciCatalogoEP Set Combo = 0 Where id_empresa = {0} And Combo Is Null;*/
                                              Select    Q1.IdEquipoProducto,
                                                        Q1.Combo,
                                                        Q1.[Combo Dinamico],
                                                        Q1.IdEPPadre,
                                                        Q1.[Codigo SAC],
                                                        Q1.[Codigo Alterno],
                                                        Q1.Activa,
                                                        Q1.[CC Inventario],
                                                        Q1.[CC Costo],
                                                        Q1.[CC Ventas],
                                                        Q1.[CC Descuentos],
                                                        Q1.Descripcion,
                                                        Q1.[Codigo Anterior],
                                                        Q1.IdInventario,
                                                        Q1.IdVenta,
                                                        Q1.[Unidad Medida],
                                                        Q1.IdMarca,
                                                        Q2.Marca,
                                                        Q1.[Precio Venta],
                                                        Q1.Nivel,
                                                        Q1.[IdBodegaPermanente] As [Bodega Asignada],
                                                        Q3.Descripcion As Bodega,
                                                        Q1.Aplicaciones,
                                                        Q1.Imagen,
                                                        Q1.Transaccional,
                                                        Q1.Minimo,
                                                        Q1.Maximo,
                                                        Q1.Servicio,
                                                        Q1.[Precio Dolarizado],
                                                        Q1.[Tipo Producto],
                                                        Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                        Coalesce(Q1.Margen,0.00) As Margen,
                                                        Q1.uc,
                                                        Q1.um,
                                                        Q1.fc,
                                                        Q1.fm
                                                From ciCatalogoEP As Q1 
                                                Left Outer Join ciBodegas As Q3 On 
                                                    Q1.id_empresa = Q3.id_empresa And 
                                                    Q1.IdBodegaPermanente = Q3.IdBodega 
                                                Left Outer Join ciCatalogoMarcas As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdMarca = Q2.IdMarca 
                                                Where Q1.id_empresa = {0} 
                                                Order By Q1.IdEquipoProducto ", IdEmpresa), "Equipos")
            End If
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.RowHeight = 20
            gvDatos.Columns("Codigo Alterno").Visible = True
            gvDatos.Columns("Codigo Anterior").Visible = False
            gvDatos.Columns("IdInventario").Visible = False
            gvDatos.Columns("IdVenta").Visible = False
            gvDatos.Columns("Aplicaciones").Visible = False
            gvDatos.Columns("Imagen").Visible = False
            gvDatos.Columns("CC Inventario").Visible = False
            gvDatos.Columns("CC Costo").Visible = False
            gvDatos.Columns("CC Ventas").Visible = False
            gvDatos.Columns("CC Descuentos").Visible = False
            gvDatos.Columns.Item("Imagen").ColumnEdit = riFoto
            riFoto.SizeMode = PictureSizeMode.Stretch
            gvDatos.OptionsView.ColumnAutoWidth = False
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarProductos(Opc As Integer)
        Dim ds1 As New DataSet

        If Opc = 1 Then
            ds1 = objNegFG.Consultas(String.Format("Select IdEquipoProducto,IdEPPadre,Nivel,Descripcion,Servicio From ciCatalogoEP " &
                                                   "Where Transaccional = 0 And Nivel = 1 And id_empresa = {0}", IdEmpresa), "Equipos")
        ElseIf Opc = 2 Then
            ds1 = objNegFG.Consultas(String.Format("Select IdEquipoProducto,IdEPPadre,Nivel,Descripcion,Servicio From ciCatalogoEP " &
                                                   "Where Transaccional = 0 And Nivel = 2 And id_empresa = {0}", IdEmpresa), "Equipos")
        End If
        gluevCuentaPadre.Columns.Clear()
        glueCuentaPadre.Properties.DataSource = ds1.Tables(0)
        glueCuentaPadre.Properties.ValueMember = "IdEquipoProducto"
        glueCuentaPadre.Properties.DisplayMember = "Descripcion"
        gluevCuentaPadre.OptionsView.ColumnAutoWidth = False
        gluevCuentaPadre.BestFitColumns()
        glueCuentaPadre.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds4 As New DataSet
        Dim ds As New DataSet

        ds4 = objNegFG.Consultas(String.Format("Select * From ciBodegas Where id_empresa =  {0}", IdEmpresa), "Bodegas")
        gluevBodegas.Columns.Clear()
        glueBodegas.Properties.DataSource = ds4.Tables(0)
        glueBodegas.Properties.ValueMember = "IdBodega"
        glueBodegas.Properties.DisplayMember = "Descripcion"
        gluevBodegas.OptionsView.ColumnAutoWidth = False
        gluevBodegas.BestFitColumns()
        glueBodegas.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = '{0}' Order By Cuenta", IdEmpresa), "CCInventario")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = '{0}' Order By Cuenta", IdEmpresa), "CCCosto")
        gluevCCC.Columns.Clear()
        glueCCC.Properties.DataSource = ds.Tables(0)
        glueCCC.Properties.ValueMember = "Cuenta"
        glueCCC.Properties.DisplayMember = "Descripcion"
        gluevCCC.OptionsView.ColumnAutoWidth = False
        gluevCCC.BestFitColumns()
        glueCCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = '{0}' Order By Cuenta", IdEmpresa), "CCVentas")
        gluevCCV.Columns.Clear()
        glueCCV.Properties.DataSource = ds.Tables(0)
        glueCCV.Properties.ValueMember = "Cuenta"
        glueCCV.Properties.DisplayMember = "Descripcion"
        gluevCCV.OptionsView.ColumnAutoWidth = False
        gluevCCV.BestFitColumns()
        glueCCV.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where id_empresa = '{0}' Order By Cuenta", IdEmpresa), "CCDes")
        gluevCCDescuento.Columns.Clear()
        glueCCDescuento.Properties.DataSource = ds.Tables(0)
        glueCCDescuento.Properties.ValueMember = "Cuenta"
        glueCCDescuento.Properties.DisplayMember = "Descripcion"
        gluevCCDescuento.OptionsView.ColumnAutoWidth = False
        gluevCCDescuento.BestFitColumns()
        glueCCDescuento.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds4 = objNegFG.Consultas(String.Format("Select * From ciCatalogoMarcas Where id_empresa =  {0}", IdEmpresa), "Marcas")
        gluevMarca.Columns.Clear()
        glueMarca.Properties.DataSource = ds4.Tables(0)
        glueMarca.Properties.ValueMember = "IdMarca"
        glueMarca.Properties.DisplayMember = "Marca"
        gluevMarca.OptionsView.ColumnAutoWidth = False
        gluevMarca.BestFitColumns()
        glueMarca.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objNegFG.Consultas(String.Format("Select * 
                                            From cCentrosCostos 
                                            Where id_empresa =  {0} And Activo = 1;", IdEmpresa), "CentroCosto")
        gluevCentroCostos.Columns.Clear()
        glueCentroCostos.Properties.DataSource = ds.Tables(0)
        glueCentroCostos.Properties.ValueMember = "IdCentroCosto"
        glueCentroCostos.Properties.DisplayMember = "Descripcion"
        gluevCentroCostos.OptionsView.ColumnAutoWidth = False
        gluevCentroCostos.BestFitColumns()
        glueCentroCostos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        gcControlesAdicionales.Enabled = Opc
        'wuiBotonesAccion.Enabled = Not Opc
        wuiBotonesAccion.Buttons(0).Properties.Enabled = Opc
        wuiBotonesAccion.Buttons(1).Properties.Enabled = Opc
        wuiBotonesAccion.Buttons(2).Properties.Enabled = Not Opc
        wuiBotonesAccion.Buttons(3).Properties.Enabled = Not Opc
        wuiBotonesAccion.Buttons(4).Properties.Enabled = Not Opc
        wuiBotonesAccion.Buttons(5).Properties.Enabled = Opc
        wuiBotonesAccion.Buttons(6).Properties.Enabled = Not Opc
    End Sub

    Private Sub Limpiar()
        tIdEP.Text = String.Empty
        glueCuentaPadre.EditValue = -1
        ceTransaccional.Checked = False
        ceActivo.Checked = False
        cePrecioDolarizado.Checked = False
        ceCombo.Checked = False
        ceComboDinamico.Checked = False
        tInventario.Text = String.Empty
        tRenta.Text = String.Empty
        tAplicaciones.Text = String.Empty
        tePV.Text = String.Empty
        tDescripcion.Text = String.Empty
        glueBodegas.EditValue = -1
        glueCC.EditValue = -1
        glueCCC.EditValue = -1
        glueCCV.EditValue = -1
        glueMarca.EditValue = -1
        glueCCDescuento.EditValue = -1
        teMinimo.Text = String.Empty
        teMaximo.Text = String.Empty
        peFoto.Image = Nothing
        rgOpc.SelectedIndex = -1
        tCodAnterior.Text = String.Empty
        ceServicio.Checked = False
        cbTipoProducto.EditValue = "-1"
        glueCentroCostos.EditValue = -1
        teTipoVehiculo.EditValue = String.Empty
        teMarca.EditValue = String.Empty
        teModelo.EditValue = String.Empty
        teClase.EditValue = String.Empty
        teColor.EditValue = String.Empty
        teChasis.EditValue = String.Empty
        teMotor.EditValue = String.Empty
        teVIN.EditValue = String.Empty
        teCilindros.EditValue = 0
        teCilindraje.EditValue = 0
        cbeCombustible.EditValue = String.Empty
        teNumeroAsientos.EditValue = 0
        teNumeroPasajeros.EditValue = 0
        teDeclaracion.EditValue = String.Empty
        teAno.EditValue = 0
        teMargen.EditValue = 0.00
        teVelocidades.EditValue = String.Empty
    End Sub

    Private Sub xfCatalogoProductos_Load(sender As Object, e As EventArgs) Handles Me.Load
        With Me.glueBodegas.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCCDescuento.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCCV.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCentroCostos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        CargarAuxiliares()
        CargarDatos()
        Habilitar(True)

        If RegistraVehiculos Then
            lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always
            lcgVehiculo.Enabled = False
        Else
            lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never
            lcgVehiculo.Enabled = False
        End If
    End Sub

    Private Sub ceTransaccional_CheckedChanged(sender As Object, e As EventArgs) Handles ceTransaccional.CheckedChanged
        If ceTransaccional.Checked Then
            gcControlesAdicionales.Enabled = True
        Else
            gcControlesAdicionales.Enabled = False
        End If
    End Sub

    Private Sub ControlesaObjeto()
        objeEquipos.IdEmpresa = IdEmpresa
        objeEquipos.IdEquipoProducto = IIf(tIdEP.Text = vbNullString, "", tIdEP.Text)
        objeEquipos.Combo = ceCombo.Checked
        objeEquipos.ComboDinamico = ceComboDinamico.Checked
        objeEquipos.IdEPPadre = IIf(glueCuentaPadre.EditValue.ToString = "-1", "", glueCuentaPadre.EditValue)
        objeEquipos.CodigoAlterno = tRenta.EditValue.ToString
        objeEquipos.CodigoAnterior = IIf(tCodAnterior.EditValue Is Nothing, "", tCodAnterior.EditValue)
        objeEquipos.Nivel = 0
        objeEquipos.Descripcion = tDescripcion.Text
        objeEquipos.UnidadMedida = tUM.Text
        objeEquipos.IdMarca = glueMarca.EditValue
        objeEquipos.CodigoSAC = teCodigoSAC.Text
        objeEquipos.PrecioVenta = Val(tePV.EditValue.ToString)
        objeEquipos.IdInventario = tInventario.Text
        objeEquipos.IdVenta = tRenta.Text
        objeEquipos.Aplicaciones = tAplicaciones.Text
        Dim Data() As Byte
        If Not peFoto.Image Is Nothing Then
            Dim ms As New MemoryStream
            peFoto.Image.Save(ms, Imaging.ImageFormat.Jpeg)
            Data = ms.ToArray
        Else
            Data = Nothing
        End If
        objeEquipos.Imagen = Data
        objeEquipos.IdBodegaPermanente = glueBodegas.EditValue
        objeEquipos.Minimo = IIf(teMinimo.Text = vbNullString, 0, teMinimo.Text)
        objeEquipos.Maximo = IIf(teMaximo.Text = vbNullString, 0, teMaximo.Text)
        objeEquipos.Transaccional = ceTransaccional.Checked
        objeEquipos.Activa = ceActivo.Checked
        objeEquipos.CCInventario = glueCC.EditValue
        objeEquipos.CCCosto = glueCCC.EditValue
        objeEquipos.CCVentas = glueCCV.EditValue
        objeEquipos.CCDescuentos = glueCCDescuento.EditValue
        objeEquipos.EsActivo = False 'ceEsActivo.Checked
        objeEquipos.Servicio = ceServicio.Checked
        objeEquipos.PrecioDolarizado = cePrecioDolarizado.Checked
        objeEquipos.TipoProducto = cbTipoProducto.EditValue
        objeEquipos.Uc = Usuario
        objeEquipos.Um = Usuario
        objeEquipos.IdCentroCosto = glueCentroCostos.EditValue

        If RegistraVehiculos Then
            objeEquipos.TipoVehiculo = teTipoVehiculo.EditValue
            objeEquipos.Marca = teMarca.EditValue
            objeEquipos.Modelo = teModelo.EditValue
            objeEquipos.Clase = teClase.EditValue
            objeEquipos.Color = teColor.EditValue
            objeEquipos.Chasis = teChasis.EditValue
            objeEquipos.Motor = teMotor.EditValue
            objeEquipos.VIN = teVIN.EditValue
            objeEquipos.Cilindros = teCilindros.EditValue
            objeEquipos.Cilindraje = teCilindraje.EditValue
            objeEquipos.Combustible = cbeCombustible.EditValue
            objeEquipos.NumeroAsientos = teNumeroAsientos.EditValue
            objeEquipos.NumeroPasajeros = teNumeroPasajeros.EditValue
            objeEquipos.Declaracion = teDeclaracion.EditValue
            objeEquipos.Año = teAno.EditValue
            objeEquipos.Margen = Val(teMargen.EditValue)
            objeEquipos.Velocidades = teVelocidades.EditValue
        Else
            objeEquipos.TipoVehiculo = ""
            objeEquipos.Marca = ""
            objeEquipos.Modelo = ""
            objeEquipos.Clase = ""
            objeEquipos.Color = ""
            objeEquipos.Chasis = ""
            objeEquipos.Motor = ""
            objeEquipos.VIN = ""
            objeEquipos.Cilindros = ""
            objeEquipos.Cilindraje = ""
            objeEquipos.Combustible = ""
            objeEquipos.NumeroAsientos = 0
            objeEquipos.NumeroPasajeros = 0
            objeEquipos.Declaracion = ""
            objeEquipos.Año = 0
            objeEquipos.Margen = 0
            objeEquipos.Velocidades = ""
        End If
    End Sub

    Private Sub LayoutControlItem8_Click(sender As Object, e As EventArgs) Handles LayoutControlItem8.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peFoto.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tAplicaciones.Text = vbNullString And ceTransaccional.Checked = True Then
            Validar = False
            MsgBox("El valor del campo Aplicaciones debe ser diferente de vacío, por favor verifique", vbOKOnly, "Advertencia")
            tAplicaciones.Select()
        ElseIf tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El valor del campo Descripción debe ser diferente de vacío, por favor verifique", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf glueBodegas.EditValue = -1 And ceTransaccional.Checked = True Then
            Validar = False
            MsgBox("Debe elegir la bodega donde este producto residirá para poder continuar", vbOKOnly, "Advertencia")
            glueBodegas.Select()
        ElseIf rgOpc.SelectedIndex = 0 And UtilizaCC And glueCentroCostos.EditValue <= 0 Then
            Validar = False
            MsgBox("Debe seleccionar un Centro de Costos asociado a este nivel del Catálogo, por favor verifique", vbOKOnly, "Advertencia")
            glueCentroCostos.Select()
        ElseIf rgOpc.SelectedIndex = 0 And UtilizaCC And glueCentroCostos.EditValue Is Nothing Then
            Validar = False
            MsgBox("Debe seleccionar un Centro de Costos asociado a este nivel del Catálogo, por favor verifique", vbOKOnly, "Advertencia")
            glueCentroCostos.Select()
        End If
    End Function

    Private Sub sbQuitarFoto_Click(sender As Object, e As EventArgs) Handles sbQuitarFoto.Click
        peFoto.Image = Nothing
    End Sub

    Private Sub sbFoto_Click(sender As Object, e As EventArgs) Handles sbFoto.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peFoto.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub

    Private Sub rgOpc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpc.SelectedIndexChanged
        Dim ds As New DataSet

        Habilitar(False)
        If rgOpc.SelectedIndex = 0 Then
            gcControlesAdicionales.Enabled = False
            glueCuentaPadre.EditValue = -1
            glueCC.Enabled = True
            glueCCC.Enabled = True
            glueCCV.Enabled = True
            glueCCDescuento.Enabled = True
            glueCuentaPadre.Enabled = False
            tDescripcion.Enabled = True
            ceActivo.Enabled = False
            tDescripcion.Focus()
            ceServicio.Enabled = True
            ceCombo.Enabled = False
            ceComboDinamico.Enabled = False
            glueCentroCostos.Enabled = True
            If RegistraVehiculos Then
                lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                lcgVehiculo.Enabled = False
            Else
                lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never
                lcgVehiculo.Enabled = False
            End If
            teMargen.Enabled = True
        ElseIf rgOpc.SelectedIndex = 1 Then
            CargarProductos(1)
            gcControlesAdicionales.Enabled = False
            glueCC.EditValue = -1
            glueCC.Enabled = False
            glueCCC.Enabled = False
            glueCCV.Enabled = False
            glueCCDescuento.Enabled = False
            glueCuentaPadre.Enabled = True
            glueCuentaPadre.Focus()
            tDescripcion.Enabled = True
            ceActivo.Enabled = False
            ceServicio.Enabled = False
            ceCombo.Enabled = False
            ceComboDinamico.Enabled = False
            glueCentroCostos.Enabled = False
            If RegistraVehiculos Then
                lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                lcgVehiculo.Enabled = False
            Else
                lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never
                lcgVehiculo.Enabled = False
            End If
            teMargen.Enabled = False
        ElseIf rgOpc.SelectedIndex = 2 Then
            CargarProductos(2)
            gcControlesAdicionales.Enabled = True
            glueCuentaPadre.Enabled = True
            glueCuentaPadre.Focus()
            glueCC.EditValue = -1
            glueCC.Enabled = False
            glueCCC.Enabled = False
            glueCCV.Enabled = False
            glueCCDescuento.Enabled = False
            tDescripcion.Enabled = True
            ceActivo.Enabled = True
            tUM.Text = vbNullString
            ceServicio.Enabled = False
            ceCombo.Enabled = True
            ceComboDinamico.Enabled = True
            glueCentroCostos.Enabled = False
            If RegistraVehiculos Then
                lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always
                lcgVehiculo.Enabled = True
            Else
                lcgVehiculo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never
                lcgVehiculo.Enabled = False
            End If
            teMargen.Enabled = False
        End If
    End Sub

    Private Sub wuiBotonesAccion_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAccion.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Crear"
                    'Limpiar()
                    'Habilitar(False)
                    'tDescripcion.Enabled = False
                    'ceActivo.Checked = True
                    'rgOpc.Enabled = True
                Case "Guardar"
                    'Dim ds As New DataSet

                    If Validar() Then
                        If tIdEP.Text = vbNullString Or tIdEP.Text = "" Or tIdEP.EditValue = String.Empty Then
                            ds = objNegFG.Consultas(String.Format("
                                    Select [Codigo Alterno] 
                                    From ciCatalogoEP 
                                    Where id_empresa = {0} And [Codigo Alterno] = '{1}' And 
                                    Transaccional = 1;", IdEmpresa, tRenta.Text), "CA")
                        Else
                            ds = objNegFG.Consultas(String.Format("
                                    Select [Codigo Alterno] 
                                    From ciCatalogoEP 
                                    Where id_empresa = {0} And [Codigo Alterno] = '{1}' And 
                                    Transaccional = 1 And IdEquipoProducto <> '{2}';",
                           IdEmpresa, tRenta.Text, tIdEP.EditValue), "CA")
                        End If
                        If ds.Tables(0).Rows.Count > 0 Then
                            MsgBox("El Código Alterno utilizado ya existe, por favor revise", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        'ds = objNegFG.Consultas(String.Format("
                        '    Select [Codigo Alterno] 
                        '    From ciCatalogoEP 
                        '    Where id_empresa = {0} And [Codigo Alterno] = '{1}' And 
                        '    Transaccional = 1 And [Codigo Alterno] <> '';", IdEmpresa, tRenta.Text), "CA")
                        'If ds.Tables(0).Rows.Count > 0 And (tIdEP.Text = vbNullString Or tIdEP.Text = "") Then
                        '    MsgBox("El Código Alterno utilizado ya existe, por favor revise", vbOKOnly, "Advertencia")
                        '    Exit Sub
                        'End If
                        ControlesaObjeto()
                        objnEquipos.acEquiposProductos(objeEquipos)
                        objNegFG.EjecutarComando(String.Format("Update ciCatalogoEP Set [Precio Venta] = {0} Where id_empresa = {1} 
                                                                And IdEquipoProducto = '{2}'", objeEquipos.PrecioVenta, IdEmpresa, objeEquipos.IdEquipoProducto))
                        MsgBox(String.Format("El Nuevo Id de Artículo es: {0}, por favor tome nota", objeEquipos.IdEquipoProducto))
                        If ceCombo.Checked And ceComboDinamico.Checked = False Then
                            Dim fCombo As New xfProductosCombo
                            fCombo.tID.Text = objeEquipos.IdEquipoProducto
                            fCombo.tNombreCombo.Text = tDescripcion.Text
                            fCombo.tBodega.Text = glueBodegas.EditValue
                            fCombo.tNombreBodega.Text = glueBodegas.Properties.DisplayMember
                            fCombo.PrecioDolarizado = cePrecioDolarizado.Checked
                            fCombo.ShowDialog()
                        End If
                        Limpiar()
                        Habilitar(True)
                        XtraTabControl1.SelectedTabPageIndex = 0
                        CargarDatos()
                    End If
                Case "Eliminar"
                    Try
                        If MsgBox("¿Esta seguro que desea eliminar este Id de Producto?", vbYesNo, "Elija una respuesta") = vbYes Then
                            objNegFG.EjecutarComando(String.Format("Execute spEliminarEquipoProducto {0},'{1}'", IdEmpresa, tIdEP.Text))
                            MsgBox("Operación Realizada con éxito", vbOKOnly, "Advertencia")
                        End If
                        Limpiar()
                        Habilitar(True)
                        CargarDatos()
                        CargarAuxiliares()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    XtraTabControl1.SelectedTabPageIndex = 0
                    CargarDatos()
                Case "Regresar"
                    Me.Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Imprimir"
                    Dim Informe As New xrCatalogoEP
                    Informe.PrintableComponentContainer1.PrintableComponent = gcDatos
                    Dim ReportingTool As New ReportPrintTool(Informe)
                    Informe.XrLabel1.Text = RazonSocial
                    ReportingTool.ShowPreviewDialog()
                Case "Editar Combo"
                    If CrearCombo Then
                        If gvDatos.GetFocusedRowCellValue("Combo") Then
                            Dim fCombo As New xfProductosCombo
                            fCombo.tID.Text = gvDatos.GetFocusedRowCellValue("IdEquipoProducto")
                            fCombo.tNombreCombo.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
                            fCombo.tBodega.Text = gvDatos.GetFocusedRowCellValue("Bodega Asignada")
                            fCombo.tNombreBodega.Text = gvDatos.GetFocusedRowCellValue("Bodega")
                            fCombo.PrecioDolarizado = gvDatos.GetFocusedRowCellValue("Precio Dolarizado")
                            fCombo.ShowDialog()
                            CargarDatos()
                        Else
                            MsgBox("El Producto seleccionado no es un Combo o es un Combo Dinámico que no requiere editar, por favor verifique o Edite el Producto y cambielo a Combo", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    Else
                        MsgBox("Usted no tiene permisos para editar un Combo, por favor contactese con su Administrador", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tDescripcion.Enabled = False
                    ceActivo.Checked = True
                    rgOpc.Enabled = True
                    XtraTabControl1.SelectedTabPageIndex = 1
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            If gvDatos.GetFocusedRowCellValue("Nivel") = 2 Then
                CargarProductos(1)
                rgOpc.SelectedIndex = 1
            ElseIf gvDatos.GetFocusedRowCellValue("Nivel") = 3 Then
                CargarProductos(2)
                rgOpc.SelectedIndex = 2
            Else
                rgOpc.SelectedIndex = 0
            End If
            tIdEP.Text = gvDatos.GetFocusedRowCellValue("IdEquipoProducto")
            glueCuentaPadre.EditValue = gvDatos.GetFocusedRowCellValue("IdEPPadre")
            tInventario.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdInventario")), "", gvDatos.GetFocusedRowCellValue("IdInventario"))
            tRenta.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Codigo Alterno")), "", gvDatos.GetFocusedRowCellValue("Codigo Alterno"))
            tCodAnterior.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Codigo Anterior")), "", gvDatos.GetFocusedRowCellValue("Codigo Anterior"))
            tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            tUM.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Unidad Medida")), "", gvDatos.GetFocusedRowCellValue("Unidad Medida"))
            teCodigoSAC.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Codigo SAC")), "", gvDatos.GetFocusedRowCellValue("Codigo SAC"))
            glueMarca.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdMarca")), -1, gvDatos.GetFocusedRowCellValue("IdMarca"))
            tePV.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Precio Venta")), "0", gvDatos.GetFocusedRowCellValue("Precio Venta"))
            tAplicaciones.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Aplicaciones")), "", gvDatos.GetFocusedRowCellValue("Aplicaciones"))
            If IsDBNull(gvDatos.GetFocusedRowCellValue("Imagen")) Then
                peFoto.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(gvDatos.GetFocusedRowCellValue("Imagen"), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    peFoto.Properties.SizeMode = PictureSizeMode.Stretch
                    peFoto.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
            glueBodegas.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Bodega Asignada")), -1, gvDatos.GetFocusedRowCellValue("Bodega Asignada"))
            teMinimo.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Minimo")), "0", gvDatos.GetFocusedRowCellValue("Minimo"))
            teMaximo.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Maximo")), "0", gvDatos.GetFocusedRowCellValue("Maximo"))
            ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activa")
            ceTransaccional.Checked = gvDatos.GetFocusedRowCellValue("Transaccional")
            ceCombo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Combo")), False, gvDatos.GetFocusedRowCellValue("Combo"))
            ceComboDinamico.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Combo Dinamico")), False, gvDatos.GetFocusedRowCellValue("Combo Dinamico"))
            If ceTransaccional.Checked Then
                ceCombo.Enabled = True
                ceComboDinamico.Enabled = True
            Else

                ceCombo.Enabled = False
                ceComboDinamico.Enabled = False
            End If

            glueCC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Inventario")), -1, gvDatos.GetFocusedRowCellValue("CC Inventario"))
            glueCCC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Costo")), -1, gvDatos.GetFocusedRowCellValue("CC Costo"))
            glueCCV.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Ventas")), -1, gvDatos.GetFocusedRowCellValue("CC Ventas"))
            glueCCDescuento.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Descuentos")), -1, gvDatos.GetFocusedRowCellValue("CC Descuentos"))
            tInventario.Focus()
            XtraTabControl1.SelectedTabPageIndex = 1
            tDescripcion.Enabled = True
            rgOpc.Enabled = False
            If gvDatos.GetFocusedRowCellValue("Nivel") = 1 Then
                glueCC.Enabled = True
                glueCCC.Enabled = True
                glueCCV.Enabled = True
            Else
                glueCC.Enabled = False
                glueCCC.Enabled = False
                glueCCV.Enabled = False
            End If
            ceActivo.Enabled = True
            ceServicio.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Servicio")), False, gvDatos.GetFocusedRowCellValue("Servicio"))
            cePrecioDolarizado.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Precio Dolarizado")), False, gvDatos.GetFocusedRowCellValue("Precio Dolarizado"))
            cbTipoProducto.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Tipo Producto")), "-1", gvDatos.GetFocusedRowCellValue("Tipo Producto"))
            glueCentroCostos.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdCentroCosto")), -1, gvDatos.GetFocusedRowCellValue("IdCentroCosto"))

            teTipoVehiculo.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Tipo Vehiculo")), "", gvDatos.GetFocusedRowCellValue("Tipo Vehiculo"))
            teMarca.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Marca Vehiculo")), "", gvDatos.GetFocusedRowCellValue("Marca Vehiculo"))
            teModelo.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Modelo")), "", gvDatos.GetFocusedRowCellValue("Modelo"))
            teClase.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Clase")), "", gvDatos.GetFocusedRowCellValue("Clase"))
            teColor.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Color")), "", gvDatos.GetFocusedRowCellValue("Color"))
            teChasis.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Chasis")), "", gvDatos.GetFocusedRowCellValue("Chasis"))
            teMotor.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Motor")), "", gvDatos.GetFocusedRowCellValue("Motor"))
            teVIN.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("VIN")), "", gvDatos.GetFocusedRowCellValue("VIN"))
            teCilindros.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Cilindros")), 0, gvDatos.GetFocusedRowCellValue("Cilindros"))
            teCilindraje.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Cilindraje")), "", gvDatos.GetFocusedRowCellValue("Cilindraje"))
            cbeCombustible.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Combustible")), "", gvDatos.GetFocusedRowCellValue("Combustible"))
            teNumeroAsientos.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Numero Asiento")), 0, gvDatos.GetFocusedRowCellValue("Numero Asiento"))
            teNumeroPasajeros.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Numero Pasajeros")), 0, gvDatos.GetFocusedRowCellValue("Numero Pasajeros"))
            teDeclaracion.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Declaracion")), "", gvDatos.GetFocusedRowCellValue("Declaracion"))
            teAno.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Año")), 0, gvDatos.GetFocusedRowCellValue("Año"))
            teMargen.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Margen")), 0, gvDatos.GetFocusedRowCellValue("Margen"))
            teVelocidades.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Velocidades")), "", gvDatos.GetFocusedRowCellValue("Velocidades"))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ceComboDinamico_CheckedChanged(sender As Object, e As EventArgs) Handles ceComboDinamico.CheckedChanged
        If CrearCombo Then
            ceCombo.Checked = False
        Else
            MsgBox("No tiene autorización para Grabar Combos", vbOKOnly, "Advertencia")
            Exit Sub
        End If
    End Sub

    Private Sub ceCombo_CheckedChanged(sender As Object, e As EventArgs) Handles ceCombo.CheckedChanged
        If CrearCombo Then
            ceComboDinamico.Checked = False
        Else
            MsgBox("No tiene autorización para Grabar Combos", vbOKOnly, "Advertencia")
            Exit Sub
        End If
    End Sub

    Private Sub glueBodegas_Popup(sender As Object, e As EventArgs) Handles glueBodegas.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCC_Popup(sender As Object, e As EventArgs) Handles glueCCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCDescuento_Popup(sender As Object, e As EventArgs) Handles glueCCDescuento.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCCV_Popup(sender As Object, e As EventArgs) Handles glueCCV.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCuentaPadre_Popup(sender As Object, e As EventArgs) Handles glueCuentaPadre.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueMarca_Popup(sender As Object, e As EventArgs) Handles glueMarca.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCentroCostos_Popup(sender As Object, e As EventArgs) Handles glueCentroCostos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
