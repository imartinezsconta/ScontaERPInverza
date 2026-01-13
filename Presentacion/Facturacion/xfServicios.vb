Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports System.IO
Imports DevExpress.XtraReports.UI
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors

Public Class xfServicios
    Dim objNegFG As New nFuncionesGenerales
    Dim objnEquipos As New nfaServicios
    Dim objeEquipos As New efaServicios
    Dim riFoto As New XtraEditors.Repository.RepositoryItemPictureEdit

    'Dim Nivel As Integer = 0

    Private Sub CargarDatos()
        Dim ds As New DataSet

        ds = objNegFG.Consultas("Select Q1.IdServicio,Q1.IdServicioPadre,Q1.Activo,Q1.Descripcion,Q1.[Unidad Medida],Q1.Nivel,Q1.Aplicaciones,Q1.Imagen,Q1.Transaccional From faServicios As Q1", "Servicios")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.RowHeight = 20
        'gvDatos.Columns("Codigo Alterno").Visible = False
        'gvDatos.Columns("Codigo Anterior").Visible = False
        'gvDatos.Columns("IdInventario").Visible = False
        'gvDatos.Columns("IdVenta").Visible = False
        gvDatos.Columns("Aplicaciones").Visible = False
        gvDatos.Columns("Imagen").Visible = False
        gvDatos.Columns.Item("Imagen").ColumnEdit = riFoto
        riFoto.SizeMode = PictureSizeMode.Stretch
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub CargarProductos(Opc As Integer)
        Dim ds1 As New DataSet

        If Opc = 1 Then
            ds1 = objNegFG.Consultas("Select IdServicio,IdServicioPadre,Nivel,Descripcion From faServicios Where Transaccional = 0 And Nivel = 1", "Equipos")
        ElseIf Opc = 2 Then
            ds1 = objNegFG.Consultas("Select IdServicio,IdServicioPadre,Nivel,Descripcion From faServicios Where Transaccional = 0 And Nivel = 2", "Equipos")
        End If
        'ds1 = objNegFG.Consultas("Select IdEquipoProducto,IdEPPadre,Nivel,Descripcion,Nivel From ciCatalogoEP Where Transaccional = 0", "Equipos")
        gluevCuentaPadre.Columns.Clear()
        glueCuentaPadre.Properties.DataSource = ds1.Tables(0)
        glueCuentaPadre.Properties.ValueMember = "IdServicio"
        glueCuentaPadre.Properties.DisplayMember = "Descripcion"
        gluevCuentaPadre.OptionsView.ColumnAutoWidth = False
        glueCuentaPadre.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        glueCuentaPadre.Properties.PopupFormSize = New Size(500, 200)
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds4 As New DataSet
        Dim ds As New DataSet

        'ds4 = objNegFG.Consultas("Select * From ciBodegas", "Bodegas")
        'gluevBodegas.Columns.Clear()
        'glueBodegas.Properties.DataSource = ds4.Tables(0)
        'glueBodegas.Properties.ValueMember = "IdBodega"
        'glueBodegas.Properties.DisplayMember = "Descripcion"
        'gluevBodegas.OptionsView.ColumnAutoWidth = False
        'gluevBodegas.BestFitColumns()
        'glueBodegas.Properties.PopupFormSize = New Size(500, 200)

        'ds = Nothing
        'ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where IdEmpresa = '{0}' And Cuenta Like '01-01-01-006%' Order By Cuenta", IdEmpresa), "CCInventario")
        'gluevCC.Columns.Clear()
        'gluevCC.OptionsView.ColumnAutoWidth = False
        'glueCC.Properties.DataSource = ds.Tables(0)
        'glueCC.Properties.ValueMember = "Cuenta"
        'glueCC.Properties.DisplayMember = "Descripcion"
        'glueCC.Properties.PopupFormSize = New Size(800, 200)
        'gluevCC.OptionsView.ColumnAutoWidth = True

        'ds = Nothing
        'ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where IdEmpresa = '{0}' And Cuenta Like '05-01-01-001%' Order By Cuenta", IdEmpresa), "CCCosto")
        'gluevCCC.Columns.Clear()
        'gluevCCC.OptionsView.ColumnAutoWidth = False
        'glueCCC.Properties.DataSource = ds.Tables(0)
        'glueCCC.Properties.ValueMember = "Cuenta"
        'glueCCC.Properties.DisplayMember = "Descripcion"
        'glueCCC.Properties.PopupFormSize = New Size(800, 200)
        'gluevCCC.OptionsView.ColumnAutoWidth = True

        'ds = Nothing
        'ds = objNegFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional From cCatalogoContable Where IdEmpresa = '{0}' And Cuenta Like '04-01-01-001%' Order By Cuenta", IdEmpresa), "CCVentas")
        ''riglueCuenta.DataSource = Nothing
        'gluevCCV.Columns.Clear()
        'gluevCCV.OptionsView.ColumnAutoWidth = False
        'glueCCV.Properties.DataSource = ds.Tables(0)
        'glueCCV.Properties.ValueMember = "Cuenta"
        'glueCCV.Properties.DisplayMember = "Descripcion"
        'glueCCV.Properties.PopupFormSize = New Size(800, 200)
        'gluevCCV.OptionsView.ColumnAutoWidth = True
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        gcControlesAdicionales.Enabled = Opc
        sbCrear.Enabled = Opc
        sbTrasladar.Enabled = Opc
        sbEliminar.Enabled = Not Opc
        sbCancelar.Enabled = Not Opc
        sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub Limpiar()
        tIdEP.Text = String.Empty
        glueCuentaPadre.EditValue = -1
        ceTransaccional.Checked = False
        ceActivo.Checked = False
        ceTipoCuenta.Checked = False
        'tInventario.Text = String.Empty
        'tRenta.Text = String.Empty
        tAplicaciones.Text = String.Empty
        'tePV.Text = String.Empty
        tDescripcion.Text = String.Empty
        'glueBodegas.EditValue = -1
        'glueCC.EditValue = -1
        'glueCCC.EditValue = -1
        'glueCCV.EditValue = -1
        'teMinimo.Text = String.Empty
        'teMaximo.Text = String.Empty
        peFoto.Image = Nothing
        rgOpc.SelectedIndex = -1
        'tCodAnterior.Text = String.Empty
    End Sub

    Private Sub xfServicios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAuxiliares()
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub ceTransaccional_CheckedChanged(sender As Object, e As EventArgs) Handles ceTransaccional.CheckedChanged
        If ceTransaccional.Checked Then
            gcControlesAdicionales.Enabled = True
        Else
            gcControlesAdicionales.Enabled = False
        End If
    End Sub

    Private Sub ControlesaObjeto()
        objeEquipos.IdServicio = IIf(tIdEP.Text = vbNullString, "", tIdEP.Text)
        objeEquipos.IdServicioPadre = IIf(glueCuentaPadre.EditValue.ToString = "-1", "", glueCuentaPadre.EditValue)
        objeEquipos.Nivel = 0
        objeEquipos.Descripcion = tDescripcion.Text
        objeEquipos.UnidadMedida = tUM.Text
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
        objeEquipos.Transaccional = ceTransaccional.Checked
        objeEquipos.Activo = ceActivo.Checked
        objeEquipos.Uc = Usuario
        objeEquipos.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tAplicaciones.Text = vbNullString And ceTransaccional.Checked = True Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "El valor del campo Aplicaciones debe ser diferente de vacío, por favor verifique")
            tAplicaciones.Focus()
        ElseIf tDescripcion.Text = vbNullString Then
            Validar = False
            acMensajes.Show(Me, "Nuevo Mensaje", "El valor del campo Descripción debe ser diferente de vacío, por favor verifique")
            tDescripcion.Focus()
            'ElseIf tRenta.Text = vbNullString And ceTransaccional.Checked = True Then
            '    Validar = False
            '    acMensajes.Show(Me, "Nuevo Mensaje", "El valor del campo Id Venta debe ser diferente de vacío, por favor verifique")
            '    tRenta.Focus()
            'ElseIf glueCuentaPadre.EditValue = -1 Then
            '    Validar = False
            '    acMensajes.Show(Me, "Nuevo Mensaje", "Debe elegir la familia a la que pertenece este producto para poder continuar")
            '    glueCuentaPadre.Focus()
            'ElseIf glueBodegas.EditValue = -1 And ceTransaccional.Checked = True Then
            '    Validar = False
            '    acMensajes.Show(Me, "Nuevo Mensaje", "Debe elegir la bodega donde este producto residirá para poder continuar")
            '    glueBodegas.Focus()
            'ElseIf tInventario.Text = vbNullString And ceTransaccional.Checked = True Then
            '    Validar = False
            '    acMensajes.Show(Me, "Nuevo Mensaje", "Debe ingresar el código del inventario interno para poder continuar")
            '    tInventario.Focus()
            'ElseIf glueCuentaPadre.EditValue.ToString = "-1" And glueCC.EditValue.ToString = "-1" Then
            '    Validar = False
            '    acMensajes.Show(Me, "Mensaje de Validacion", "Debe elegir la cuenta contable correspondiente al nivel padre para continuar")
            '    glueCC.Focus()
        End If
    End Function

    Private Sub peFoto_Click(sender As Object, e As EventArgs) Handles peFoto.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peFoto.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub

    Private Sub sbQuitarFoto_Click(sender As Object, e As EventArgs) Handles sbQuitarFoto.Click
        peFoto.Image = Nothing
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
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
        tIdEP.Text = gvDatos.GetFocusedRowCellValue("IdServicio")
        glueCuentaPadre.EditValue = gvDatos.GetFocusedRowCellValue("IdServicioPadre")
        'tInventario.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdInventario")), "", gvDatos.GetFocusedRowCellValue("IdInventario"))
        'tRenta.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Codigo Alterno")), "", gvDatos.GetFocusedRowCellValue("IdVenta"))
        'tCodAnterior.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Codigo Anterior")), "", gvDatos.GetFocusedRowCellValue("Codigo Anterior"))
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        tUM.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Unidad Medida")), "", gvDatos.GetFocusedRowCellValue("Unidad Medida"))
        'tePV.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Precio Venta")), "0", gvDatos.GetFocusedRowCellValue("Precio Venta"))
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
        'glueBodegas.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdBodegaPermanente")), -1, gvDatos.GetFocusedRowCellValue("IdBodegaPermanente"))
        'teMinimo.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Minimo")), "0", gvDatos.GetFocusedRowCellValue("Minimo"))
        'teMaximo.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Maximo")), "0", gvDatos.GetFocusedRowCellValue("Maximo"))
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        ceTransaccional.Checked = gvDatos.GetFocusedRowCellValue("Transaccional")
        'glueCC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Inventario")), -1, gvDatos.GetFocusedRowCellValue("CC Inventario"))
        'glueCCC.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Costo")), -1, gvDatos.GetFocusedRowCellValue("CC Costo"))
        'glueCCV.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CC Ventas")), -1, gvDatos.GetFocusedRowCellValue("CC Ventas"))
        'tInventario.Focus()
        XtraTabControl1.SelectedTabPageIndex = 1
        tDescripcion.Enabled = True
        rgOpc.Enabled = False
        ceActivo.Enabled = True
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        tDescripcion.Enabled = False
        ceActivo.Checked = True
        rgOpc.Enabled = True
        'Productos = True
    End Sub

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            ControlesaObjeto()
            objnEquipos.acEquiposProductos(objeEquipos)
            MsgBox(String.Format("El Nuevo Id de Servicio es: {0}, por favor tome nota", objeEquipos.IdServicio))
            Limpiar()
            Habilitar(True)
            CargarDatos()
            'Productos = False
        End If
    End Sub

    Private Sub sbEliminar_Click(sender As Object, e As EventArgs) Handles sbEliminar.Click
        Try
            If MsgBox("¿Esta seguro que desea eliminar este Id de Servicio?", vbYesNo, "Elija una respuesta") = vbYes Then
                objNegFG.EjecutarComando(String.Format("Execute spEliminarEquipoProducto '{0}'", tIdEP.Text))
                acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con éxito")
            End If
            Limpiar()
            Habilitar(True)
            CargarDatos()
            CargarAuxiliares()
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        'Productos = False
        Close()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
        XtraTabControl1.SelectedTabPageIndex = 0
        CargarDatos()
        'Productos = False
    End Sub

    Private Sub sbFoto_Click(sender As Object, e As EventArgs) Handles sbFoto.Click
        Dim Buscar As New OpenFileDialog() With {.Multiselect = False, .Filter = "Archivo de Imagen (*.jpg)|*.jpg|Archivo de Imagen (*.gif)|*.gif|Archivo de Imagen (*.png)|*.png|Todos los Archivos (*.*)|*.*", .Title = "Seleccionar Archivo"}

        If Buscar.ShowDialog = DialogResult.OK Then
            peFoto.Image = Image.FromFile(Buscar.FileName)
        End If
    End Sub

    Private Sub rgOpc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgOpc.SelectedIndexChanged
        Habilitar(False)
        If rgOpc.SelectedIndex = 0 Then
            gcControlesAdicionales.Enabled = False
            glueCuentaPadre.EditValue = -1
            'glueCC.Enabled = True
            'glueCCC.Enabled = True
            'glueCCV.Enabled = True
            glueCuentaPadre.Enabled = False
            tDescripcion.Enabled = True
            ceActivo.Enabled = False
            tDescripcion.Focus()
        ElseIf rgOpc.SelectedIndex = 1 Then
            CargarProductos(1)
            gcControlesAdicionales.Enabled = False
            'glueCC.EditValue = -1
            'glueCC.Enabled = False
            'glueCCC.Enabled = False
            'glueCCV.Enabled = False
            glueCuentaPadre.Enabled = True
            glueCuentaPadre.Focus()
            tDescripcion.Enabled = True
            ceActivo.Enabled = False
        ElseIf rgOpc.SelectedIndex = 2 Then
            CargarProductos(2)
            gcControlesAdicionales.Enabled = True
            glueCuentaPadre.Enabled = True
            glueCuentaPadre.Focus()
            ' glueCC.EditValue = -1
            'glueCC.Enabled = False
            'glueCCC.Enabled = False
            'glueCCV.Enabled = False
            tDescripcion.Enabled = True
            ceActivo.Enabled = True
            tUM.Text = vbNullString
        End If
    End Sub

    Private Sub glueCuentaPadre_Popup(sender As Object, e As EventArgs) Handles glueCuentaPadre.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

End Class