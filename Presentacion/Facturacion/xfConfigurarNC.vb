Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.Drawing.Printing
Imports DevExpress.XtraEditors

Partial Public Class xfConfigurarNC
    Dim objnFG As New nFuncionesGenerales
    Dim objnR As New nfaPlantillaNC
    Dim objeR As New efaPlantillaNC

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
                                                      from faPlantillaNC Where id_empresa = {0};", IdEmpresa, ModuloAccesado), "Plantilla")

            If ds.Tables(0).Rows.Count > 0 Then
                objnFG.ConsultaEspecial(ds, String.Format("Select IdArchivo, 
                                                                  IdSeccion, 
                                                                  Nombre, 
                                                                  Alto 
                                                           From faPlantillaNCSeccion 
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
                                                           From faPlantillaNCElementos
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

    Private Sub xfConfigurarNC_Load(sender As Object, e As EventArgs) Handles Me.Load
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
        objeR.IdEmpresa = IdEmpresa
        objeR.IdArchivo = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeR.IdModulo = glueModulos.EditValue
        objeR.Archivo = tArchivo.Text
        objeR.Papel = cbTipoPapel.EditValue
        objeR.Orientacion = cbOrientacion.EditValue
        objeR.Letra = cbTipoLetra.EditValue
        objeR.Voucher = ceVoucher.Checked
        objeR.Uc = Usuario
        objeR.Um = Usuario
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
                            objnR.spfaPlantillaNC(objeR)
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
                    Dim fPS As New xfConfigurarNCSeccion
                    fPS.CargarDatos()
                    fPS.IdArchivo = gvDatos.GetFocusedRowCellValue("IdArchivo")
                    fPS.ShowDialog()
                    CargarAuxiliares()
                    CargarDatos()
                Case "Elementos"
                    Dim ds As New DataSet
                    Dim fPE As New xfConfigurarNCElementos

                    ds = objnFG.Consultas(String.Format("Select Coalesce(Count(*),0) From faPlantillaNCSeccion Where Activo = 1 And IdArchivo = {0} And id_empresa = {1}",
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
                    Dim Margenes As New Margins(0, 0, 0, 0)
                    Dim NotaCredito As New PlantillaNC
                    Try
                        NotaCredito = ConfigurarNC(NotaCredito, IdEmpresa, gvDatos.GetFocusedRowCellValue("IdArchivo"))
                        NotaCredito.DataSource = Nothing
                        NotaCredito.DataSource = objnFG.Consultas(String.Format("SELECT * FROM fImprimeNC(1,'2023-01-04','2023-01-04','ROC 23942');"), "NC")


                        If NotaCredito.RowCount > 0 Then
                            Dim Reporte As New xfReportes
                            Reporte.PrintControl1.PrintingSystem = NotaCredito.PrintingSystem
                            NotaCredito.Margins = Margenes
                            NotaCredito.CreateDocument()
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

    Public Function ConfigurarNC(Informe As DevExpress.XtraReports.UI.XtraReport, IdEmpresa As Integer, IdArchivo As Integer) As DevExpress.XtraReports.UI.XtraReport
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
                                            FROM faPlantillaNC AS frf
                                            --INNER JOIN faPlantillaNCSeccion AS frfs ON frfs.id_empresa = frf.id_empresa AND frfs.IdArchivo = frf.IdArchivo
                                            --INNER JOIN faPlantillaNCElementos AS frfe ON frfe.id_empresa = frfs.id_empresa AND frfe.IdArchivo = frfs.IdArchivo AND frfe.IdSeccion = frfs.IdSeccion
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

            Informe.Font = New Font(ds.Tables(0).Rows(0).Item(6).ToString, 8.0F, FontStyle.Regular)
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
                                                    COALESCE(frfe.[Tamaño Letra],0) AS [Tamaño Letra]
                                            FROM faPlantillaNC AS frf
                                            INNER JOIN faPlantillaNCSeccion AS frfs ON frfs.id_empresa = frf.id_empresa AND frfs.IdArchivo = frf.IdArchivo
                                            INNER JOIN faPlantillaNCElementos AS frfe ON frfe.id_empresa = frfs.id_empresa AND frfe.IdArchivo = frfs.IdArchivo AND frfe.IdSeccion = frfs.IdSeccion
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
                If ds.Tables(0).Rows(i).Item(14) <> "lblMarcaContado" And
                        ds.Tables(0).Rows(i).Item(14) <> "lblMarcaCredito" Then 'And
                    'ds.Tables(0).Rows(i).Item(14) <> "lblAño" And
                    'ables(0).Rows(i).Item(14) <> "lblMes" And
                    'ds.Tables(0).Rows(i).Item(14) <> "lblDia" Then
                    If TypeOf Control Is DevExpress.XtraReports.UI.XRLabel Then
                        Dim Label As DevExpress.XtraReports.UI.XRLabel
                        Label = CType(Control, DevExpress.XtraReports.UI.XRLabel)

                        Label.WidthF = CType(ds.Tables(0).Rows(i).Item(16), Decimal)
                        Label.LocationF = New Point(CType(ds.Tables(0).Rows(i).Item(17), Integer), CType(ds.Tables(0).Rows(i).Item(18), Integer))
                        Label.Visible = ds.Tables(0).Rows(i).Item(19)
                        'If ds.Tables(0).Rows(i).Item(19) Then
                        '    MsgBox("Visible: " & Label.Text & " - Nombre: " & Label.Name)
                        'End If
                        Label.Font = New Font(ds.Tables(0).Rows(i).Item(6).ToString, IIf(ds.Tables(0).Rows(i).Item(21) = 0, 8, ds.Tables(0).Rows(i).Item(21)), FontStyle.Regular)
                        If Microsoft.VisualBasic.Left(Label.Name, 3) = "rot" Then
                            Label.Text = ds.Tables(0).Rows(i).Item(15).ToString
                        End If
                    ElseIf TypeOf Control Is DevExpress.XtraReports.UI.XRPictureBox Then
                        Dim Logo As DevExpress.XtraReports.UI.XRPictureBox
                        Logo = CType(Control, DevExpress.XtraReports.UI.XRPictureBox)

                        Logo.Visible = ds.Tables(0).Rows(i).Item(19)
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
