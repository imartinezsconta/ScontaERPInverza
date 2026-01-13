Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfPanoramicoContable
    Dim objnFG As New nFuncionesGenerales
    Dim objnAC As New nAsientos

    Private Sub CargarNivel()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Case When Max(Nivel) Is Null Then 0 Else Max(Nivel) End From cCatalogoContable Where id_empresa = {0}", IdEmpresa), "Nivel")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            seNivel.Enabled = False
            seNivel.Value = 0
        Else
            seNivel.Enabled = True
            seNivel.Properties.MaxValue = ds.Tables(0).Rows(0).Item(0)
        End If
    End Sub

    Private Sub CargarCC()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")

            glueCC.Properties.View.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "IdCentroCosto"
            glueCC.Properties.DisplayMember = "Descripcion"
            glueCC.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfPanoramicoContable_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CargarNivel()
        CargarCC()
        If UtilizaCC Then
            LabelControl5.Visible = True
            glueCC.Visible = True
            ceTodosCC.Visible = True
        Else
            LabelControl5.Visible = False
            glueCC.Visible = False
            ceTodosCC.Visible = False
        End If
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        deFI.Focus()
    End Sub

    Private Sub sbImprimir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbImprimir.Click
        Dim Fi As String
        'Dim Ff As String
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 30, 30)
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        'Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        If seNivel.Value = 0 Then
            MsgBox("El Nivel de Desagregación no puede ser cero, verifique por favor", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        Try
            Dim Informe As New xrPanoramicoContable With {.DataSource = Nothing}
            Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vInformePanoramico({0},'{1}',{2}) ORDER BY Cuenta",
                                                            IdEmpresa, Fi, seNivel.Value), "Panoramico")
            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Dim Img() As Byte = Nothing

                If Not IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                    Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                    Dim ms As New MemoryStream(Img)
                    Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpLogo.Image = Image.FromStream(ms)
                End If

                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.xrPeriodo.Text = String.Format("Informe Panorámico Contable del año: {0}", Year(deFI.EditValue))
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            DialogodeEspera.Close()
        End Try
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Select Case tag
                Case "Imprimir"
                    Select Case rgOpciones.SelectedIndex
                        Case 0
                            Dim Fi As String
                            Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                            Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 30, 30)
                            Dim ds As New DataSet
                            ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))

                            If seNivel.Value = 0 Then
                                MsgBox("El Nivel de Desagregación no puede ser cero, verifique por favor", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If

                            Try
                                Dim Informe As New xrPanoramicoContable With {.DataSource = Nothing}
                                Dim InformeCC As New xrPanoramicoContableCC With {.DataSource = Nothing}

                                If glueCC.Visible And glueCC.EditValue > 0 And ceTodosCC.Checked = False Then
                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vInformePanoramicoxCC({0},'{1}',{2},{3}) ORDER BY Orden,Cuenta",
                                                                    IdEmpresa, Fi, seNivel.Value, glueCC.EditValue), "Panoramico")
                                    Informe.xrlCC.Text = String.Format("Centro de Costo: {0}", glueCC.GetSelectedDataRow("Descripcion"))

                                    If Informe.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Dim Img() As Byte = Nothing

                                        If Not IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                            Dim ms As New MemoryStream(Img)
                                            Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                                            Informe.xrpLogo.Image = Image.FromStream(ms)
                                        End If

                                        Informe.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                        Informe.xrRazonSocial.Text = RazonSocial
                                        Informe.xrPeriodo.Text = String.Format("Informe Panorámico Contable del año: {0}", Year(deFI.EditValue))
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir")
                                    End If

                                ElseIf glueCC.Visible And ceTodosCC.Checked = True Then
                                    InformeCC.DataSource = objnFG.Consultas(String.Format("EXECUTE spPanoramicoxCCTodos {0},'{1}',{2}; /*ORDER BY Orden,Cuenta*/",
                                                                    IdEmpresa, Fi, seNivel.Value, glueCC.EditValue), "Panoramico")
                                    InformeCC.xrlCC.Text = String.Format("Incluye todos los Centros de Costo")

                                    If InformeCC.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Dim Img() As Byte = Nothing

                                        If Not IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                            Dim ms As New MemoryStream(Img)
                                            InformeCC.xrpLogo.Sizing = PictureSizeMode.Stretch
                                            InformeCC.xrpLogo.Image = Image.FromStream(ms)
                                        End If

                                        If seNivel.EditValue > 3 Then
                                            InformeCC.gfCC.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand
                                        End If

                                        InformeCC.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = InformeCC.PrintingSystem
                                        InformeCC.xrRazonSocial.Text = RazonSocial
                                        InformeCC.xrPeriodo.Text = String.Format("Informe Panorámico Contable del año: {0}", Year(deFI.EditValue))
                                        InformeCC.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir")
                                    End If
                                                                    Else
                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vInformePanoramico({0},'{1}',{2}) ORDER BY Orden,Cuenta",
                                                                    IdEmpresa, Fi, seNivel.Value), "Panoramico")

                                    If Informe.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        Dim Img() As Byte = Nothing

                                        If Not IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                            Dim ms As New MemoryStream(Img)
                                            Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                                            Informe.xrpLogo.Image = Image.FromStream(ms)
                                        End If

                                        Informe.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                        Informe.xrRazonSocial.Text = RazonSocial
                                        Informe.xrPeriodo.Text = String.Format("Informe Panorámico Contable del año: {0}", Year(deFI.EditValue))
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir")
                                    End If
                                End If
                                'If Informe.RowCount > 0 Then
                                '    Dim Reporte As New xfReportes
                                '    Dim Img() As Byte = Nothing

                                '    If Not IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                '        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                '        Dim ms As New MemoryStream(Img)
                                '        Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                                '        Informe.xrpLogo.Image = Image.FromStream(ms)
                                '    End If

                                '    Informe.Margins = Margenes
                                '    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                '    Informe.xrRazonSocial.Text = RazonSocial
                                '    Informe.xrPeriodo.Text = String.Format("Informe Panorámico Contable del año: {0}", Year(deFI.EditValue))
                                '    Informe.CreateDocument()
                                '    Reporte.WindowState = FormWindowState.Maximized
                                '    DialogodeEspera.Close()
                                '    Reporte.Show(Me)
                                'Else
                                '    DialogodeEspera.Close()
                                '    MsgBox("No hay datos que imprimir")
                                'End If

                            Catch ex As Exception
                                MsgBox(ex.Message)
                                DialogodeEspera.Close()
                            End Try
                        Case 1
                            Dim Fi As String
                            Dim TP As Double = objnFG.BuscarTP(Format(deFI.EditValue, "yyyy/MM/dd"))
                            Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                            Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 30, 30)
                            Dim ds As New DataSet
                            ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))

                            If seNivel.Value = 0 Then
                                MsgBox("El Nivel de Desagregación no puede ser cero, verifique por favor", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If

                            Try
                                Dim Informe As New xrPanoramicoContableTP With {.DataSource = Nothing}
                                If glueCC.Visible And glueCC.EditValue > 0 Then
                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vInformePanoramicoTasaPromedioxCC({0},'{1}',{2},{3}) ORDER BY Orden,Cuenta",
                                                                    IdEmpresa, Fi, seNivel.Value, glueCC.EditValue), "PanoramicoTasaPromedio")
                                    Informe.xrlCC.Text = String.Format("Centro de Costo: {0}", glueCC.GetSelectedDataRow("Descripcion"))
                                Else
                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vInformePanoramicoTasaPromedio({0},'{1}',{2}) ORDER BY Orden,Cuenta",
                                                                    IdEmpresa, Fi, seNivel.Value), "PanoramicoTasaPromedio")
                                End If
                                If Informe.RowCount > 0 Then
                                    Dim Reporte As New xfReportes
                                    Dim Img() As Byte = Nothing

                                    If Not IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                        Dim ms As New MemoryStream(Img)
                                        Informe.xrpLogo.Sizing = PictureSizeMode.Stretch
                                        Informe.xrpLogo.Image = Image.FromStream(ms)
                                    End If

                                    Informe.Margins = Margenes
                                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                    Informe.xrRazonSocial.Text = RazonSocial
                                    Informe.xrTC.Text = "Tasa Promedio: " & TP
                                    Informe.xrPeriodo.Text = String.Format("Informe Panorámico Contable del año: {0}", Year(deFI.EditValue))
                                    Informe.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    DialogodeEspera.Close()
                                    Reporte.Show(Me)
                                Else
                                    DialogodeEspera.Close()
                                    MsgBox("No hay datos que imprimir")
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                                DialogodeEspera.Close()
                            End Try
                    End Select

                Case "Regresar"
                    Close()
            End Select

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class