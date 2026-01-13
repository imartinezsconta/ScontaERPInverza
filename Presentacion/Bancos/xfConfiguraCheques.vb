Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors

Partial Public Class xfConfiguraCheques
    Dim objnFG As New nFuncionesGenerales
    Dim objnC As New nbcCheques
    Dim objeC As New ebcCheques

    Private Sub CargarDatos()
        Dim ds As New DataSet
        'Dim dcC As New DataColumn
        Dim dcS As New DataColumn
        Dim dcE As New DataColumn


        Try
            gvDatos.Columns.Clear()
            gvSeccion.Columns.Clear()
            objnFG.ConsultaEspecial(ds, String.Format("Select Q1.IdArchivo,
                                                              Q1.IdModulo, 
                                                              Q1.IdBanco,
                                                              Q3.[Nombre Banco],
                                                              Q1.IdCuenta,
                                                              Q1.NoCuenta,
                                                              Q2.[Nombre de Cuenta],
                                                              Q1.Archivo, 
                                                              Q1.Papel, 
                                                              Q1.Orientacion,
                                                              Q1.Letra,
                                                              Q1.Voucher,
                                                              Q1.uc, 
                                                              Q1.um, 
                                                              Q1.fc, 
                                                              Q1.fm 
                                                      from bcCheques As Q1 
                                                      Inner Join bcBancosDetalles As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdBanco = Q2.IdBanco And Q1.IdCuenta = Q2.IdCuenta And Q1.NoCuenta = Q2.NoCuenta
                                                      Inner Join bcBancos As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdBanco = Q3.IdBanco
                                                      Where Q1.id_empresa = {0};", IdEmpresa, ModuloAccesado), "Plantilla")

            If ds.Tables(0).Rows.Count > 0 Then
                Dim dcC As DataColumn 'With {.ColumnName = ds.Tables("Plantilla").Columns("IdArchivo").ToString, ds.Tables("Plantilla").Columns("IdBanco"), ds.Tables("Plantilla").Columns("IdCuenta")}
                dcC = ds.Tables("Plantilla").Columns("IdArchivo")
                dcC = ds.Tables("Plantilla").Columns("IdBanco")
                dcC = ds.Tables("Plantilla").Columns("IdCuenta")

                objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, 
                                                                  IdSeccion, 
                                                                  IdBanco,
                                                                  IdCuenta,
                                                                  Nombre, 
                                                                  Alto 
                                                           From bcChequesSeccion 
                                                           Where id_empresa = {0}", IdEmpresa), "PlantillaSeccion")

                dcS = ds.Tables("PlantillaSeccion").Columns("IdArchivo")
                dcS = ds.Tables("PlantillaSeccion").Columns("IdBanco")
                dcS = ds.Tables("PlantillaSeccion").Columns("IdCuenta")

                'ds.Relations.Add("Secciones", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaSeccion").Columns("IdArchivo"), False)
                ds.Relations.Add("Secciones", dcC, dcS, False)

                objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, 
                                                                  IdSeccion, 
                                                                  IdBanco,
                                                                  IdCuenta,
                                                                  IdElemento, 
                                                                  Seccion, 
                                                                  Nombre, 
                                                                  Descripcion, 
                                                                  Ancho, 
                                                                  [Posicion X], 
                                                                  [Posicion Y], 
                                                                  Visible, 
                                                                  Activo 
                                                           From bcChequesElementos
                                                           Where id_empresa = {0}", IdEmpresa), "PlantillaElementos")

                dcE = ds.Tables("PlantillaElementos").Columns("IdArchivo")
                dcE = ds.Tables("PlantillaElementos").Columns("IdBanco")
                dcE = ds.Tables("PlantillaElementos").Columns("IdCuenta")

                'ds.Relations.Add("Elementos", ds.Tables("Plantilla").Columns("IdArchivo"), ds.Tables("PlantillaElementos").Columns("IdArchivo"), False)
                ds.Relations.Add("Elementos", dcC, dcE, False)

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
        teIdBanco.Text = String.Empty
        teIdCuenta.Text = String.Empty
        teNoCuenta.Text = String.Empty
        teBanco.Text = String.Empty
        teNombreCuenta.Text = String.Empty
        tArchivo.Text = String.Empty
        glueModulos.EditValue = -1
        cbOrientacion.EditValue = String.Empty
        cbTipoLetra.EditValue = String.Empty
        ceVoucher.Checked = False
        cbTipoPapel.EditValue = ""
    End Sub

    Private Sub xfConfiguraCheques_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeC.IdEmpresa = IdEmpresa
        objeC.IdArchivo = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeC.IdModulo = glueModulos.EditValue
        objeC.IdBanco = Val(teIdBanco.EditValue)
        objeC.IdCuenta = Val(teIdCuenta.EditValue)
        objeC.NoCuenta = teNoCuenta.EditValue
        objeC.Archivo = tArchivo.Text
        objeC.Papel = cbTipoPapel.EditValue
        objeC.Orientacion = cbOrientacion.EditValue
        objeC.Letra = cbTipoLetra.EditValue
        objeC.Voucher = ceVoucher.Checked
        objeC.Uc = Usuario
        objeC.Um = Usuario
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
        teIdBanco.EditValue = gvDatos.GetFocusedRowCellValue("IdBanco")
        teIdCuenta.EditValue = gvDatos.GetFocusedRowCellValue("IdCuenta")
        teNoCuenta.EditValue = gvDatos.GetFocusedRowCellValue("NoCuenta")
        teBanco.EditValue = gvDatos.GetFocusedRowCellValue("Nombre Banco")
        teNombreCuenta.EditValue = gvDatos.GetFocusedRowCellValue("Nombre de Cuenta")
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
                            objnC.spbcPlantillaCheques(objeC)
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
                    Dim fCS As New xfConfiguraChequesSeccion
                    fCS.CargarDatos()
                    fCS.IdArchivo = gvDatos.GetFocusedRowCellValue("IdArchivo")
                    fCS.ShowDialog()
                    CargarAuxiliares()
                    CargarDatos()
                Case "Elementos"
                    Dim ds As New DataSet
                    Dim fCE As New xfConfigurarChequesElementos

                    ds = objnFG.Consultas(String.Format("Select Coalesce(Count(*),0) From bcChequesElementos Where Activo = 1 And IdArchivo = {0} And id_empresa = {1}",
                                                        gvDatos.GetFocusedRowCellValue("IdArchivo"), IdEmpresa), "Secciones")
                    If ds.Tables(0).Rows(0).Item(0) > 0 Then
                        fCE.IdArchivo = gvDatos.GetFocusedRowCellValue("IdArchivo")
                        fCE.IdSeccion = gvDatos.GetFocusedRowCellValue("IdSeccion")
                        fCE.IdBanco = gvDatos.GetFocusedRowCellValue("IdBanco")
                        fCE.IdCuenta = gvDatos.GetFocusedRowCellValue("IdCuenta")
                        fCE.CargarDatos()
                        fCE.ShowDialog()
                        CargarAuxiliares()
                        CargarDatos()
                    Else
                        MsgBox("No hay ninguna Sección grabada, por favor ingrese las Secciones para poder continuar", vbOKOnly, "Advertencia")
                    End If
                Case "Vista Previa"
                    Dim Margenes As New Printing.Margins(0, 0, 0, 0)
                    Dim Factura As New xrPlantillaCheque
                    Try
                        Factura = ConfigurarCheque(Factura,
                                                   IdEmpresa,
                                                   gvDatos.GetFocusedRowCellValue("IdArchivo"),
                                                    gvDatos.GetFocusedRowCellValue("IdBanco"),
                                                    gvDatos.GetFocusedRowCellValue("IdCuenta"),
                                                    gvDatos.GetFocusedRowCellValue("NoCuenta"))
                        Factura.DataSource = Nothing
                        Factura.DataSource = objnFG.Consultas(String.Format("SELECT TOP(5) * FROM dbo.fImprimirCheque({0},'2021/05/01','2021/05/15','');", IdEmpresa), "IF")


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

    Public Function ConfigurarCheque(Informe As DevExpress.XtraReports.UI.XtraReport,
                                     IdEmpresa As Integer,
                                     IdArchivo As Integer,
                                     IdBanco As Integer,
                                     IdCuenta As Integer,
                                     NoCuenta As String) As DevExpress.XtraReports.UI.XtraReport
        Dim Control As DevExpress.XtraReports.UI.XRControl
        Dim Seccion As DevExpress.XtraReports.UI.XRControl

        Dim ds As New DataSet

        'Configurando 
        ds = objnFG.Consultas(String.Format("SELECT	bcc.id_empresa, 
		                                            bcc.IdArchivo, 
		                                            bcc.IdModulo, 
                                                    bcc.IdBanco,
                                                    bcc.IdCuenta,
                                                    bcc.NoCuenta,
		                                            bcc.Archivo, 
		                                            bcc.Papel,
      	                                            bcc.Orientacion, 
      	                                            bcc.Letra, 
      	                                            bcc.Voucher
                                            FROM bcCheques AS bcc
                                            WHERE bcc.id_empresa = {0} And bcc.IdArchivo = {1} And bcc.IdModulo = 3
                                            And bcc.IdBanco = {2} And bcc.IdCuenta = {3} And bcc.NoCuenta = '{4}'",
                                            IdEmpresa, IdArchivo, IdBanco, IdCuenta, NoCuenta), "CRF")

        If ds.Tables(0).Rows.Count > 0 Then
            Select Case ds.Tables(0).Rows(0).Item(8).ToString
                Case "Vertical"
                    Informe.Landscape = False
                Case "Horizontal"
                    Informe.Landscape = True
            End Select

            Select Case ds.Tables(0).Rows(0).Item(7).ToString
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
        ds = objnFG.Consultas(String.Format("SELECT	bcc.id_empresa, 
		                                            bcc.IdArchivo, 
		                                            bcc.IdModulo, 
                                                    bcc.IdBanco,
                                                    bcc.IdCuenta,
                                                    bcc.NoCuenta,
		                                            bcc.Archivo, 
		                                            bcc.Papel,
      	                                            bcc.Orientacion, 
      	                                            bcc.Letra, 
      	                                            bcc.Voucher, 
      	                                            bccs.IdSeccion, 
      	                                            bccs.Nombre,
      	                                            bccs.Alto, 
      	                                            bccs.Activo, 
      	                                            bcce.IdElemento, 
      	                                            bcce.Seccion, 
      	                                            bcce.Nombre,
      	                                            bcce.Descripcion, 
      	                                            bcce.Ancho, 
      	                                            bcce.[Posicion X], 
      	                                            bcce.[Posicion Y],
      	                                            bcce.Visible, 
      	                                            bcce.Activo,
                                                    COALESCE(bcce.[Tamaño Letra],0) AS [Tamaño Letra],
                                                    bcce.Alto
                                            FROM bcCheques AS bcc
                                            INNER JOIN bcChequesSeccion AS bccs ON bcc.id_empresa = bccs.id_empresa AND bcc.IdArchivo = bccs.IdArchivo And bcc.IdBanco = bccs.IdBanco And bcc.IdCuenta = bccs.IdCuenta
                                            INNER JOIN bcChequesElementos AS bcce ON bccs.id_empresa = bcce.id_empresa AND bccs.IdArchivo = bcce.IdArchivo AND bccs.IdSeccion = bcce.IdSeccion And bcce.IdBanco = bccs.IdBanco And bcce.IdCuenta = bccs.IdCuenta
                                            WHERE bcc.id_empresa = {0} And bcc.IdArchivo = {1} And bcc.IdModulo = 3
                                            And bcc.IdBanco = {2} And bcc.IdCuenta = {3} And bcc.NoCuenta = '{4}'",
                                            IdEmpresa, IdArchivo, IdBanco, IdCuenta, NoCuenta), "CRF")

        If ds.Tables(0).Rows.Count > 0 Then
            For i = 0 To ds.Tables(0).Rows.Count - 1

                Seccion = Informe.FindControl(ds.Tables(0).Rows(i).Item(12), True)

                If TypeOf Seccion Is DevExpress.XtraReports.UI.GroupHeaderBand Then
                    Dim Encabezado As DevExpress.XtraReports.UI.GroupHeaderBand
                    Encabezado = CType(Seccion, DevExpress.XtraReports.UI.GroupHeaderBand)
                    Encabezado.HeightF = CType(ds.Tables(0).Rows(i).Item(13), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.DetailBand Then
                    Dim Detalle As DevExpress.XtraReports.UI.DetailBand
                    Detalle = CType(Seccion, DevExpress.XtraReports.UI.DetailBand)
                    Detalle.HeightF = CType(ds.Tables(0).Rows(i).Item(13), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.GroupFooterBand Then
                    Dim Footer As DevExpress.XtraReports.UI.GroupFooterBand
                    Footer = CType(Seccion, DevExpress.XtraReports.UI.GroupFooterBand)
                    Footer.HeightF = CType(ds.Tables(0).Rows(i).Item(13), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.ReportHeaderBand Then
                    Dim ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
                    ReportHeader = CType(Seccion, DevExpress.XtraReports.UI.ReportHeaderBand)

                    ReportHeader.HeightF = CType(ds.Tables(0).Rows(i).Item(13), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.PageHeaderBand Then
                    Dim PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
                    PageHeader = CType(Seccion, DevExpress.XtraReports.UI.PageHeaderBand)

                    PageHeader.HeightF = CType(ds.Tables(0).Rows(i).Item(13), Decimal)
                ElseIf TypeOf Seccion Is DevExpress.XtraReports.UI.PageFooterBand Then
                    Dim PageFooter As DevExpress.XtraReports.UI.PageFooterBand
                    PageFooter = CType(Seccion, DevExpress.XtraReports.UI.PageFooterBand)

                    PageFooter.HeightF = CType(ds.Tables(0).Rows(i).Item(13), Decimal)
                End If

                Control = Informe.FindControl(ds.Tables(0).Rows(i).Item(17), True)
                If TypeOf Control Is DevExpress.XtraReports.UI.XRLabel Then
                    Dim Label As DevExpress.XtraReports.UI.XRLabel
                    Label = CType(Control, DevExpress.XtraReports.UI.XRLabel)

                    Label.WidthF = CType(ds.Tables(0).Rows(i).Item(19), Decimal)
                    If ds.Tables(0).Rows(i).Item(25) > 0 Then
                        Label.HeightF = CType(ds.Tables(0).Rows(i).Item(25), Decimal)
                    End If
                    Label.LocationF = New Point(CType(ds.Tables(0).Rows(i).Item(20), Integer), CType(ds.Tables(0).Rows(i).Item(21), Integer))
                    Label.Visible = ds.Tables(0).Rows(i).Item(22)
                    Label.Font = New System.Drawing.Font(ds.Tables(0).Rows(i).Item(9).ToString, IIf(ds.Tables(0).Rows(i).Item(24) = 0, 8, ds.Tables(0).Rows(i).Item(24)), FontStyle.Regular)
                    If Microsoft.VisualBasic.Left(Label.Name, 3) = "rot" Then
                        Label.Text = ds.Tables(0).Rows(i).Item(18).ToString
                    End If
                ElseIf TypeOf Control Is DevExpress.XtraReports.UI.XRPictureBox Then
                    Dim Logo As DevExpress.XtraReports.UI.XRPictureBox
                    Logo = CType(Control, DevExpress.XtraReports.UI.XRPictureBox)

                    Logo.Visible = ds.Tables(0).Rows(i).Item(22)
                    Logo.LocationF = New Point(CType(ds.Tables(0).Rows(i).Item(20), Integer), CType(ds.Tables(0).Rows(i).Item(21), Integer))
                    Logo.WidthF = CType(ds.Tables(0).Rows(i).Item(19), Decimal)
                ElseIf TypeOf Control Is DevExpress.XtraReports.UI.XRShape Then
                    Dim Recuadro As DevExpress.XtraReports.UI.XRShape
                    Recuadro = CType(Control, DevExpress.XtraReports.UI.XRShape)
                    Recuadro.HeightF = ds.Tables(0).Rows(i).Item(19)
                    Recuadro.WidthF = 780
                    Recuadro.LocationF = New Point(CType(ds.Tables(0).Rows(i).Item(20), Integer), CType(ds.Tables(0).Rows(i).Item(21), Integer))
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
