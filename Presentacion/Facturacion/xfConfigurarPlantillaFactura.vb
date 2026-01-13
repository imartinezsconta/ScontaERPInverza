Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors

Partial Public Class xfConfigurarPlantillaFactura
    Dim objnFG As New nFuncionesGenerales
    Dim objnRC As New nfaPlantillaClientes
    Dim objeRC As New efaPlantillaClientes

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            gvDatos.Columns.Clear()
            gvSeccion.Columns.Clear()
            objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo,
                                                              IdModulo, 
                                                              Archivo, 
                                                              Papel, 
                                                              Orientacion,
                                                              Letra,
                                                              Voucher,
                                                              uc, 
                                                              um, 
                                                              fc, 
                                                              fm 
                                                      from faReporteFactura Where id_empresa = {0};", IdEmpresa, ModuloAccesado), "Plantilla")

            If ds.Tables(0).Rows.Count > 0 Then
                objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, 
                                                                  IdSeccion, 
                                                                  Nombre, 
                                                                  Alto 
                                                           From faReporteFacturaSeccion 
                                                           Where id_empresa = {0}", IdEmpresa), "PlantillaSeccion")
                ds.Relations.Add("Secciones", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaSeccion").Columns("IdArchivo"), False)

                objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, 
                                                                  IdSeccion, 
                                                                  IdElemento, 
                                                                  Seccion, 
                                                                  Nombre, 
                                                                  Descripcion, 
                                                                  Ancho, 
                                                                  [Posicion X], 
                                                                  [Posicion Y], 
                                                                  Visible, 
                                                                  Activo 
                                                           From faReporteFacturaElementos
                                                           Where id_empresa = {0}", IdEmpresa), "PlantillaElementos")
                ds.Relations.Add("Elementos", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaElementos").Columns("IdArchivo"), False)

                gcDatos.DataSource = ds.Tables("Plantilla")
                gvDatos.OptionsView.ColumnAutoWidth = False
                gvSeccion.OptionsView.ColumnAutoWidth = False
            End If

            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tArchivo.Text = String.Empty
        glueModulos.EditValue = -1
        cbOrientacion.EditValue = String.Empty
        cbTipoLetra.EditValue = String.Empty
        ceVoucher.Checked = False
        cbTipoPapel.EditValue = ""
    End Sub

    Private Sub xfConfigurarPlantillaFactura_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueModulos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeRC.IdEmpresa = IdEmpresa
        objeRC.IdArchivo = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeRC.IdModulo = glueModulos.EditValue
        objeRC.Archivo = tArchivo.Text
        objeRC.Papel = cbTipoPapel.EditValue
        objeRC.Orientacion = cbOrientacion.EditValue
        objeRC.Letra = cbTipoLetra.EditValue
        objeRC.Voucher = ceVoucher.Checked
        objeRC.Uc = Usuario
        objeRC.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tArchivo.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el nombre del Reporte", vbOKOnly, "Advertencia")
            tArchivo.Focus()
        ElseIf glueModulos.EditValue = -1 Then
            Validar = False
            MsgBox("Debe elegir el Módulo al que pertenece el Reporte para poder continuar", vbOKOnly, "Advertencia")
            glueModulos.Focus()
        ElseIf cbTipoPapel.EditValue = "" Or cbTipoPapel.Text = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar el Tipo de Papel para el Reporte", vbOKOnly, "Advertencia")
            cbTipoPapel.Focus()
        ElseIf cbOrientacion.EditValue = "" Or cbOrientacion.Text = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar la Orientación del Reporte", vbOKOnly, "Advertencia")
            cbOrientacion.Focus()
        ElseIf cbTipoLetra.EditValue = "" Or cbTipoLetra.Text = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar el Tipo de Letra del Reporte", vbOKOnly, "Advertencia")
            cbTipoLetra.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdArchivo")
        tArchivo.Text = gvDatos.GetFocusedRowCellValue("Archivo")
        glueModulos.EditValue = gvDatos.GetFocusedRowCellValue("IdModulo")
        ceVoucher.Checked = gvDatos.GetFocusedRowCellValue("Voucher")
        cbTipoPapel.EditValue = gvDatos.GetFocusedRowCellValue("Papel")
        cbOrientacion.EditValue = gvDatos.GetFocusedRowCellValue("Orientacion")
        cbTipoLetra.EditValue = gvDatos.GetFocusedRowCellValue("Letra")
        tArchivo.Focus()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet
        Dim ffi As FontFamily
        Dim sfc As System.Drawing.Text.FontCollection
        sfc = New System.Drawing.Text.InstalledFontCollection

        For Each ffi In sfc.Families
            cbTipoLetra.Properties.Items.Add(ffi.Name)
        Next

        ds = objnFG.Consultas(String.Format("Select id_modulo,descripcion,Activo,uc,um,fc,fm From mseModulos Where Activo = 1"), "Modulos")
        gluevModulos.Columns.Clear()
        glueModulos.Properties.DataSource = ds.Tables(0)
        glueModulos.Properties.ValueMember = "id_modulo"
        glueModulos.Properties.DisplayMember = "descripcion"
        gluevModulos.OptionsView.ColumnAutoWidth = False
        gluevModulos.BestFitColumns()
        glueModulos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tArchivo.Focus()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnRC.spfaPlantillaClientes(objeRC)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
                Case "Secciones"
                    Dim fPS As New xfConfigurarPlantillaFacturaSeccion
                    'fPS.tID.EditValue = gvDatos.GetFocusedRowCellValue("IdArchivo")
                    'fPS.tArchivo.Text = gvDatos.GetFocusedRowCellValue("Archivo")
                    fPS.CargarDatos()
                    fPS.IdArchivo = gvDatos.GetFocusedRowCellValue("IdArchivo")
                    fPS.ShowDialog()
                    CargarAuxiliares()
                    CargarDatos()
                Case "Elementos"
                    Dim ds As New DataSet
                    Dim fPE As New xfConfigurarPlantillaFacturaElementos

                    ds = objnFG.Consultas(String.Format("Select Coalesce(Count(*),0) From faReporteFacturaSeccion Where Activo = 1 And IdArchivo = {0} And id_empresa = {1}",
                                                        gvDatos.GetFocusedRowCellValue("IdArchivo"), IdEmpresa), "Secciones")
                    If ds.Tables(0).Rows(0).Item(0) > 0 Then
                        fPE.IdArchivo = gvDatos.GetFocusedRowCellValue("IdArchivo")
                        fPE.IdSeccion = gvDatos.GetFocusedRowCellValue("IdSeccion")
                        fPE.CargarDatos()
                        fPE.ShowDialog()
                        CargarAuxiliares()
                        CargarDatos()
                    Else
                        MsgBox("No hay ninguna Sección grabada, por favor ingrese las Secciones para poder continuar", vbOKOnly, "Advertencia")
                    End If
                Case "Vista Previa"
                    Dim Margenes As New Printing.Margins(0, 0, 0, 0)
                    Dim Factura As New PlantillaFactura
                    Try
                        Factura = ConfigurarFactura(Factura, IdEmpresa, gvDatos.GetFocusedRowCellValue("IdArchivo"))
                        Factura.DataSource = Nothing
                        Factura.DataSource = objnFG.Consultas(String.Format("SELECT	1 as id_empresa,
                                                                                    'J0000000000000A' AS [ruc-cedula-empresa],
                                                                                    'EMPRESA DE PRUEBA XXX' AS Empresa,
                                                                                    'CIUDAD DE MANAGUA' AS [Direccion Empresa],
                                                                                    '22222222' AS [Telefono Empresa],
                                                                                    'LIC. JUAN PEREZ' AS gerente_general,
                                                                                    --NULL AS Logo,
                                                                                    '256532-85458-699ADDS' AS [Autorizacion DGI],
                                                                                    0 AS [Impresion Voucher],
                                                                                    'IdFactura' As IdFactura, 
                                                                                    'NoFactura' As NoFactura, 
                                                                                    1 As IdVendedor, 
                                                                                    'VENTAS DE CONTADO' As Vendedor,
                                                                                    'IMPRESION DE PRUEBA' As Descripcion,
                                                                                    '01/01/2021' As Fecha, 
                                                                                    0 As Credito, 
                                                                                    0 As [Dias Credito], 
                                                                                    '01/01/2021' As [Fecha Vencimiento],
                                                                                    0 IdCliente, 
                                                                                   'CLIENTE MODELO' AS Cliente,
                                                                                   'MANAGUA' AS Direccion,
                                                                                   '000-000000-0000a' AS [RUC-Cedula],
                                                                                   'correo@correo.com' As Correo, 
                                                                                   '00000000' As Telefono, 
                                                                                   '00000000' As Celular, 
                                                                                   0 As IdDepartamento, 
                                                                                   'MANAGUA' AS Departamento,
                                                                                   0 AS IdMunicipio,
                                                                                   'MANAGUA' AS Municipio,
                                                                                   'C$' AS Moneda,
                                                                                   '01.001.001' AS IdEquipoProducto, 
                                                                                   'PRODUCTO NUEVO' AS Producto,
                                                                                   '' AS [Codigo Alterno], 
                                                                                   'UNIDAD' AS [Unidad Medida], 
                                                                                   1 AS IdMarca,
                                                                                   1 AS Indice, 
                                                                                   1 AS Cantidad,
                                                                                   100 AS [Precio Unitario],
                                                                                   100 AS [Sub Total Factura],
                                                                                   0 AS [Descuento %],
                                                                                   0 AS [Descuento Valor],
                                                                                   0 AS [Excento IVA],
                                                                                   15 AS [IVA],
                                                                                   100 AS [Total Factura],
                                                                                   0 AS [Total Excento],
                                                                                   100 AS [Sub Total 2],
                                                                                   'CIEN CORDOBAS NETOS CON 00 CTVOS' AS [Valor Letras];"), "IF")


                        If Factura.RowCount > 0 Then
                            Dim Reporte As New xfReportes
                            Reporte.PrintControl1.PrintingSystem = Factura.PrintingSystem
                            Factura.Margins = Margenes
                            Factura.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            Reporte.ShowDialog()
                        Else
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Información")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Function ConfigurarFactura(Informe As DevExpress.XtraReports.UI.XtraReport, IdEmpresa As Integer, IdArchivo As Integer) As DevExpress.XtraReports.UI.XtraReport
        Dim Control As DevExpress.XtraReports.UI.XRControl
        Dim Seccion As DevExpress.XtraReports.UI.XRControl

        Dim ds As New DataSet

        'Configurando 
        ds = objnFG.Consultas(String.Format("SELECT	frf.id_empresa, 
		                                            frf.IdArchivo, 
		                                            frf.IdModulo, 
		                                            frf.Archivo, 
		                                            frf.Papel,
      	                                            frf.Orientacion, 
      	                                            frf.Letra, 
      	                                            frf.Voucher/*, 
      	                                            frfs.IdSeccion, 
      	                                            frfs.Nombre,
      	                                            frfs.Alto, 
      	                                            frfs.Activo, 
      	                                            frfe.IdElemento, 
      	                                            frfe.Seccion, 
      	                                            frfe.Nombre,
      	                                            frfe.Descripcion, 
      	                                            frfe.Ancho, 
      	                                            frfe.[Posicion X], 
      	                                            frfe.[Posicion Y],
      	                                            frfe.Visible, 
      	                                            frfe.Activo,
                                                    COALESCE(frfe.[Tamaño Letra],0) AS [Tamaño Letra]*/
                                            FROM faReporteFactura AS frf
                                            --INNER JOIN faReporteFacturaSeccion AS frfs ON frfs.id_empresa = frf.id_empresa AND frfs.IdArchivo = frf.IdArchivo
                                            --INNER JOIN faReporteFacturaElementos AS frfe ON frfe.id_empresa = frfs.id_empresa AND frfe.IdArchivo = frfs.IdArchivo AND frfe.IdSeccion = frfs.IdSeccion
                                            WHERE frf.id_empresa = {0} And frf.IdArchivo = {1} And frf.IdModulo = 6", IdEmpresa, IdArchivo), "CRF")

        If ds.Tables(0).Rows.Count > 0 Then
            Select Case ds.Tables(0).Rows(0).Item(5).ToString
                Case "Vertical"
                    Informe.Landscape = False
                Case "Horizontal"
                    Informe.Landscape = True
            End Select

            Select Case ds.Tables(0).Rows(0).Item(4).ToString
                Case "Personalizada (Altura: 550 - Ancho: 850)"
                    Informe.PaperKind = PaperKind.Custom
                    Informe.PageWidth = 850
                    Informe.PageHeight = 550
                Case "A4 (Altura: 1169 - Ancho: 827)"
                    Informe.PaperKind = PaperKind.A4
                Case "A4 Extra (Altura: 1268 - Ancho: 929)"
                    Informe.PaperKind = PaperKind.A4Extra
                Case "Carta (Altura: 1100 - Ancho: 850)"
                    Informe.PaperKind = PaperKind.Letter
                Case "Carta Extra (Altura: 1200 - Ancho: 927)"
                    Informe.PaperKind = PaperKind.LetterExtra
                Case "Ejecutiva (Altura: 1050 - Ancho: 725)"
                    Informe.PaperKind = PaperKind.Executive
                Case "Legal (Altura: 1400 - Ancho: 850)"
                    Informe.PaperKind = PaperKind.Legal
                Case "Legal Extra (Altura: 1500 - Ancho: 927)"
                    Informe.PaperKind = PaperKind.LegalExtra
                Case "Voucher (Altura: 0 - Ancho: 302.4)"
                    Informe.PaperKind = PaperKind.Custom
                    Informe.PageWidth = 302.4
                    Informe.RollPaper = True
            End Select

            Informe.Font = New System.Drawing.Font(ds.Tables(0).Rows(0).Item(6).ToString, 8.0F, FontStyle.Regular)
        End If

        ds = Nothing
        ds = objnFG.Consultas(String.Format("SELECT	frf.id_empresa, 
		                                            frf.IdArchivo, 
		                                            frf.IdModulo, 
		                                            frf.Archivo, 
		                                            frf.Papel,
      	                                            frf.Orientacion, 
      	                                            frf.Letra, 
      	                                            frf.Voucher, 
      	                                            frfs.IdSeccion, 
      	                                            frfs.Nombre,
      	                                            frfs.Alto, 
      	                                            frfs.Activo, 
      	                                            frfe.IdElemento, 
      	                                            frfe.Seccion, 
      	                                            frfe.Nombre,
      	                                            frfe.Descripcion, 
      	                                            frfe.Ancho, 
                                                    frfe.[Posicion X], 
      	                                            frfe.[Posicion Y],
      	                                            frfe.Visible, 
      	                                            frfe.Activo,
                                                    COALESCE(frfe.[Tamaño Letra],0) AS [Tamaño Letra],
                                                    COALESCE(frfe.Alto,0) As Alto
                                            FROM faReporteFactura AS frf
                                            INNER JOIN faReporteFacturaSeccion AS frfs ON frfs.id_empresa = frf.id_empresa AND frfs.IdArchivo = frf.IdArchivo
                                            INNER JOIN faReporteFacturaElementos AS frfe ON frfe.id_empresa = frfs.id_empresa AND frfe.IdArchivo = frfs.IdArchivo AND frfe.IdSeccion = frfs.IdSeccion
                                            WHERE frf.id_empresa = {0} And frf.IdArchivo = {1} And frf.IdModulo = 6", IdEmpresa, IdArchivo), "CRF")

        If ds.Tables(0).Rows.Count > 0 Then
            For i = 0 To ds.Tables(0).Rows.Count - 1

                Seccion = Informe.FindControl(ds.Tables(0).Rows(i).Item(9), True)

                If TypeOf Seccion Is DevExpress.XtraReports.UI.GroupHeaderBand Then
                    Dim Encabezado As DevExpress.XtraReports.UI.GroupHeaderBand
                    Encabezado = CType(Seccion, DevExpress.XtraReports.UI.GroupHeaderBand)
                    Encabezado.HeightF = CType(ds.Tables(0).Rows(i).Item(10), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.DetailBand Then
                    Dim Detalle As DevExpress.XtraReports.UI.DetailBand
                    Detalle = CType(Seccion, DevExpress.XtraReports.UI.DetailBand)
                    Detalle.HeightF = CType(ds.Tables(0).Rows(i).Item(10), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.GroupFooterBand Then
                    Dim Footer As DevExpress.XtraReports.UI.GroupFooterBand
                    Footer = CType(Seccion, DevExpress.XtraReports.UI.GroupFooterBand)
                    Footer.HeightF = CType(ds.Tables(0).Rows(i).Item(10), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.ReportHeaderBand Then
                    Dim ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
                    ReportHeader = CType(Seccion, DevExpress.XtraReports.UI.ReportHeaderBand)

                    ReportHeader.HeightF = CType(ds.Tables(0).Rows(i).Item(10), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.PageHeaderBand Then
                    Dim PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
                    PageHeader = CType(Seccion, DevExpress.XtraReports.UI.PageHeaderBand)

                    PageHeader.HeightF = CType(ds.Tables(0).Rows(i).Item(10), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.PageFooterBand Then
                    Dim PageFooter As DevExpress.XtraReports.UI.PageFooterBand
                    PageFooter = CType(Seccion, DevExpress.XtraReports.UI.PageFooterBand)

                    PageFooter.HeightF = CType(ds.Tables(0).Rows(i).Item(10), Decimal)
                End If

                Control = Informe.FindControl(ds.Tables(0).Rows(i).Item(14), True)
                If TypeOf Control Is DevExpress.XtraReports.UI.XRLabel Then
                    Dim Label As DevExpress.XtraReports.UI.XRLabel
                    Label = CType(Control, DevExpress.XtraReports.UI.XRLabel)

                    Label.WidthF = CType(ds.Tables(0).Rows(i).Item(16), Decimal)
                    Label.LocationF = New Point(CType(ds.Tables(0).Rows(i).Item(17), Integer), CType(ds.Tables(0).Rows(i).Item(18), Integer))
                    Label.Visible = ds.Tables(0).Rows(i).Item(19)
                    Label.Font = New Font(ds.Tables(0).Rows(i).Item(6).ToString, IIf(ds.Tables(0).Rows(i).Item(21) = 0, 8, ds.Tables(0).Rows(i).Item(21)), FontStyle.Regular)
                    If ds.Tables(0).Rows(i).Item(22) > 0 Then
                        Label.HeightF = CType(ds.Tables(0).Rows(i).Item(22), Decimal)
                    End If
                    If Microsoft.VisualBasic.Left(Label.Name, 3) = "rot" Then
                        Label.Text = ds.Tables(0).Rows(i).Item(15).ToString
                    End If
                ElseIf TypeOf Control Is DevExpress.XtraReports.UI.XRPictureBox Then
                    Dim Logo As DevExpress.XtraReports.UI.XRPictureBox
                    Logo = CType(Control, DevExpress.XtraReports.UI.XRPictureBox)

                    Logo.Visible = ds.Tables(0).Rows(i).Item(19)
                End If
                'End If
            Next i
        End If

        Return Informe
    End Function

    Public Function ConfigurarEF(Informe As DevExpress.XtraReports.UI.XtraReport, IdEmpresa As Integer, IdArchivo As Integer) As DevExpress.XtraReports.UI.XtraReport
        Dim Control As DevExpress.XtraReports.UI.XRControl

        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas(String.Format("SELECT	frf.id_empresa, 
		                                            frf.IdArchivo, 
		                                            frf.IdModulo, 
		                                            frf.Archivo, 
		                                            frf.Papel,
      	                                            frf.Orientacion, 
      	                                            frf.Letra, 
      	                                            frf.Voucher, 
      	                                            frfs.IdSeccion, 
      	                                            frfs.Nombre,
      	                                            frfs.Alto, 
      	                                            frfs.Activo, 
      	                                            frfe.IdElemento, 
      	                                            frfe.Seccion, 
      	                                            frfe.Nombre,
      	                                            frfe.Descripcion, 
      	                                            frfe.Ancho, 
                                                    frfe.[Posicion X], 
      	                                            frfe.[Posicion Y],
      	                                            frfe.Visible, 
      	                                            frfe.Activo,
                                                    COALESCE(frfe.[Tamaño Letra],0) AS [Tamaño Letra],
                                                    frfe.Alto
                                            FROM faReporteFactura AS frf
                                            INNER JOIN faReporteFacturaSeccion AS frfs ON frfs.id_empresa = frf.id_empresa AND frfs.IdArchivo = frf.IdArchivo
                                            INNER JOIN faReporteFacturaElementos AS frfe ON frfe.id_empresa = frfs.id_empresa AND frfe.IdArchivo = frfs.IdArchivo AND frfe.IdSeccion = frfs.IdSeccion
                                            WHERE frf.id_empresa = {0} And frf.IdArchivo = {1} And frf.IdModulo = 6", IdEmpresa, IdArchivo), "CRF")

        If ds.Tables(0).Rows.Count > 0 Then
            For i = 0 To ds.Tables(0).Rows.Count - 1

                Control = Informe.FindControl(ds.Tables(0).Rows(i).Item(14), True)
                If ds.Tables(0).Rows(i).Item(14) = "lblMarcaContado" Or
                        ds.Tables(0).Rows(i).Item(14) = "lblMarcaCredito" Or
                        ds.Tables(0).Rows(i).Item(14) = "lblAño" Or
                        ds.Tables(0).Rows(i).Item(14) = "lblMes" Or
                        ds.Tables(0).Rows(i).Item(14) = "lblDia" Then
                    If TypeOf Control Is DevExpress.XtraReports.UI.XRLabel Then
                        Dim Label As DevExpress.XtraReports.UI.XRLabel
                        Label = CType(Control, DevExpress.XtraReports.UI.XRLabel)

                        Label.WidthF = CType(ds.Tables(0).Rows(i).Item(16), Decimal)
                        If ds.Tables(0).Rows(i).Item(22) > 0 Then
                            Label.HeightF = CType(ds.Tables(0).Rows(i).Item(22), Decimal)
                        End If
                        Label.LocationF = New Point(CType(ds.Tables(0).Rows(i).Item(17), Integer), CType(ds.Tables(0).Rows(i).Item(18), Integer))
                        Label.Visible = True
                        Label.Font = New System.Drawing.Font(ds.Tables(0).Rows(i).Item(6).ToString, IIf(ds.Tables(0).Rows(i).Item(21) = 0, 8, ds.Tables(0).Rows(i).Item(21)), FontStyle.Regular)
                        If Microsoft.VisualBasic.Left(Label.Name, 3) = "rot" Then
                            Label.Text = ds.Tables(0).Rows(i).Item(15).ToString
                        End If
                    End If
                End If
            Next i
        End If

        Return Informe
    End Function

    Public Function ConfigurarDF(Informe As DevExpress.XtraReports.UI.XtraReport, IdEmpresa As Integer, IdArchivo As Integer) As DevExpress.XtraReports.UI.XtraReport
        Dim Control As DevExpress.XtraReports.UI.XRControl

        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas(String.Format("SELECT	frf.id_empresa, 
		                                            frf.IdArchivo, 
		                                            frf.IdModulo, 
		                                            frf.Archivo, 
		                                            frf.Papel,
      	                                            frf.Orientacion, 
      	                                            frf.Letra, 
      	                                            frf.Voucher, 
      	                                            frfs.IdSeccion, 
      	                                            frfs.Nombre,
      	                                            frfs.Alto, 
      	                                            frfs.Activo, 
      	                                            frfe.IdElemento, 
      	                                            frfe.Seccion, 
      	                                            frfe.Nombre,
      	                                            frfe.Descripcion, 
      	                                            frfe.Ancho, 
      	                                            frfe.[Posicion X], 
      	                                            frfe.[Posicion Y],
      	                                            frfe.Visible, 
      	                                            frfe.Activo,
                                                    COALESCE(frfe.[Tamaño Letra],0) AS [Tamaño Letra],
                                                    frfe.Alto
                                            FROM faReporteFactura AS frf
                                            INNER JOIN faReporteFacturaSeccion AS frfs ON frfs.id_empresa = frf.id_empresa AND frfs.IdArchivo = frf.IdArchivo
                                            INNER JOIN faReporteFacturaElementos AS frfe ON frfe.id_empresa = frfs.id_empresa AND frfe.IdArchivo = frfs.IdArchivo AND frfe.IdSeccion = frfs.IdSeccion
                                            WHERE frf.id_empresa = {0} And frf.IdArchivo = {1} And frf.IdModulo = 6", IdEmpresa, IdArchivo), "CRF")

        If ds.Tables(0).Rows.Count > 0 Then
            For i = 0 To ds.Tables(0).Rows.Count - 1

                Control = Informe.FindControl(ds.Tables(0).Rows(i).Item(14), True)
                If TypeOf Control Is DevExpress.XtraReports.UI.XRLabel Then
                    If ds.Tables(0).Rows(i).Item(14) = "lblCantidad" Or
                        ds.Tables(0).Rows(i).Item(14) = "lblProducto" Or
                        ds.Tables(0).Rows(i).Item(14) = "lblPrecioConDescuento" Or
                        ds.Tables(0).Rows(i).Item(14) = "lblSubTotalconDescuento" Then
                        Dim Label As DevExpress.XtraReports.UI.XRLabel
                        Label = CType(Control, DevExpress.XtraReports.UI.XRLabel)

                        Label.WidthF = CType(ds.Tables(0).Rows(i).Item(16), Decimal)
                        If ds.Tables(0).Rows(i).Item(22) > 0 Then
                            Label.HeightF = CType(ds.Tables(0).Rows(i).Item(22), Decimal)
                        End If
                        Label.LocationF = New Point(CType(ds.Tables(0).Rows(i).Item(17), Integer), CType(ds.Tables(0).Rows(i).Item(18), Integer))
                        Label.Visible = True
                        Label.Font = New System.Drawing.Font(ds.Tables(0).Rows(i).Item(6).ToString, IIf(ds.Tables(0).Rows(i).Item(21) = 0, 8, ds.Tables(0).Rows(i).Item(21)), FontStyle.Regular)
                        If Microsoft.VisualBasic.Left(Label.Name, 3) = "rot" Then
                            Label.Text = ds.Tables(0).Rows(i).Item(15).ToString
                        End If
                    End If
                End If
            Next i
        End If

        Return Informe
    End Function

    Private Sub glueModulos_Popup(sender As Object, e As EventArgs) Handles glueModulos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
