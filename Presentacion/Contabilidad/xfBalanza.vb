Imports DevExpress.Utils
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports System.IO
Imports DevExpress.XtraEditors.Controls

Partial Public Class xfBalanza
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
            seNivel.Value = ds.Tables(0).Rows(0).Item(0)
        End If
    End Sub

    Private Sub xfBalanza_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarNivel()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        deFI.Focus()
        rgOpciones.SelectedIndex = 0
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim dc As New DataSet

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Me.Close()
                Case "Imprimir"
                    Dim Fi As String
                    Dim Ff As String
                    Dim TC As Double = objnFG.BuscarTC(Format(deFF.EditValue, "yyyy/MM/dd"))

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(30, 35, 35, 30)

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    Dim rangoInicio As String = String.Concat(UCase(MonthName(Month(Fi))), "/", Year(Fi) - 1)
                    Dim rangoFin As String = String.Concat(UCase(MonthName(Month(Ff))), "/", Year(Ff))

                    If seNivel.Value = 0 Then
                        MsgBox("El Nivel de Desagregación no puede ser cero, verifique por favor", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    Try
                        Select Case rgOpciones.SelectedIndex
                            Case 0
                                Dim InformeBC As New xrBalanzaComprobacion
                                Dim InformeBCCC As New xrBCxCC

                                InformeBC.DataSource = Nothing
                                InformeBCCC.DataSource = Nothing

                                If ceSCAnual.Checked = False Then
                                    If ceTodosCC.Checked Then
                                        InformeBCCC.DataSource = objnFG.Consultas(String.Format("
                                            EXECUTE spBalanzaComprobacionxCCTodos {0},'{1}','{2}',{3};
                                        ", IdEmpresa, Fi, Ff, seNivel.EditValue), "BCCC")

                                        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                            InformeBCCC.xrpbLogo.Image = Nothing
                                        Else
                                            Dim Img() As Byte = Nothing
                                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                            Try
                                                Dim ms As New MemoryStream(Img)
                                                InformeBCCC.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                                InformeBCCC.xrpbLogo.Image = Image.FromStream(ms)
                                            Catch ex As Exception
                                                MsgBox(ex.Message)
                                            End Try
                                        End If

                                        If InformeBCCC.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            InformeBCCC.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = InformeBCCC.PrintingSystem
                                            InformeBCCC.xrRazonSocial.Text = RazonSocial
                                            InformeBCCC.xlPeriodoBC.Text = String.Format("Balanza de Comprobación de Saldos del {0} al {1} por Centro de Costo", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                            'InformeBCCC.xrTC.Text = "TC: " & TC
                                            InformeBCCC.CreateDocument()
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    Else
                                        InformeBC.DataSource = objnAC.ImprimirBalanzaComprobacionSCA(IdEmpresa, Fi, Ff, seNivel.Value)
                                        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                            InformeBC.xrpbLogo.Image = Nothing
                                        Else
                                            Dim Img() As Byte = Nothing
                                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                            Try
                                                Dim ms As New MemoryStream(Img)
                                                InformeBC.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                                InformeBC.xrpbLogo.Image = Image.FromStream(ms)
                                            Catch ex As Exception
                                                MsgBox(ex.Message)
                                            End Try
                                        End If

                                        If InformeBC.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            InformeBC.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = InformeBC.PrintingSystem
                                            InformeBC.xrRazonSocial.Text = RazonSocial
                                            InformeBC.xlPeriodoBC.Text = String.Format("Balanza de Comprobación de Saldos del {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                            InformeBC.xrTC.Text = "TC: " & TC
                                            InformeBC.CreateDocument()
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    End If
                                Else
                                    InformeBC.DataSource = objnAC.ImprimirBalanzaComprobacion(IdEmpresa, Fi, Ff, seNivel.Value)
                                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                        InformeBC.xrpbLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            InformeBC.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                            InformeBC.xrpbLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If

                                    If InformeBC.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        InformeBC.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = InformeBC.PrintingSystem
                                        InformeBC.xrRazonSocial.Text = RazonSocial
                                        InformeBC.xlPeriodoBC.Text = String.Format("Balanza de Comprobación de Saldos del {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                        InformeBC.xrTC.Text = "TC: " & TC
                                        InformeBC.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                End If

                                'If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                '    InformeBC.xrpbLogo.Image = Nothing
                                'Else
                                '    Dim Img() As Byte = Nothing
                                '    Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                '    Try
                                '        Dim ms As New MemoryStream(Img)
                                '        InformeBC.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                '        InformeBC.xrpbLogo.Image = Image.FromStream(ms)
                                '    Catch ex As Exception
                                '        MsgBox(ex.Message)
                                '    End Try
                                'End If

                                'If InformeBC.RowCount > 0 Then
                                '    Dim Reporte As New xfReportes
                                '    InformeBC.Margins = Margenes
                                '    Reporte.PrintControl1.PrintingSystem = InformeBC.PrintingSystem
                                '    InformeBC.xrRazonSocial.Text = RazonSocial
                                '    InformeBC.xlPeriodoBC.Text = String.Format("Balanza de Comprobación de Saldos del {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                '    InformeBC.xrTC.Text = "TC: " & TC
                                '    InformeBC.CreateDocument()
                                '    Reporte.WindowState = FormWindowState.Maximized
                                '    DialogodeEspera.Close()
                                '    Reporte.Show(Me)
                                'Else
                                '    DialogodeEspera.Close()
                                '    MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                'End If
                            Case 1
                                rangoInicio = String.Concat(UCase(MonthName(Month(Fi) - 1)), "/", Year(Fi))
                                rangoFin = String.Concat(UCase(MonthName(Month(Ff))), "/", Year(Ff))

                                Dim InformeBCAMA As New xrBalanzaComprobacionAMA With {.DataSource = Nothing}
                                Dim InformeBCAMASV As New xrBalanzaComprobacionAMASV With {.DataSource = Nothing}

                                If ceSV.Checked Then
                                    If ceSCAnual.Checked = False Then
                                        InformeBCAMASV.DataSource = objnAC.ImprimirBalanzaComprobacionSCA(IdEmpresa, Fi, Ff, seNivel.Value)
                                    Else
                                        InformeBCAMASV.DataSource = objnAC.ImprimirBalanzaComprobacion(IdEmpresa, Fi, Ff, seNivel.Value)
                                    End If

                                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                        InformeBCAMASV.xrpbLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            InformeBCAMASV.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                            InformeBCAMASV.xrpbLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If

                                    InformeBCAMASV.xrRotEP.Text = "CONTADOR"
                                    InformeBCAMASV.xrEP.Visible = False
                                    InformeBCAMASV.xrEC.Visible = False

                                    InformeBCAMASV.xrRotRP.Visible = False
                                    InformeBCAMASV.xrRP.Visible = False
                                    InformeBCAMASV.xrRC.Visible = False

                                    InformeBCAMASV.xrRotAP.Text = "AUTORIZADO POR"
                                    InformeBCAMASV.xrAP.Visible = False
                                    InformeBCAMASV.xrAC.Visible = False

                                    If InformeBCAMASV.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        InformeBCAMASV.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = InformeBCAMASV.PrintingSystem
                                        InformeBCAMASV.xrRazonSocial.Text = RazonSocial
                                        InformeBCAMASV.xrMA.Text = rangoInicio
                                        InformeBCAMASV.xrAno.Text = rangoFin
                                        InformeBCAMASV.xrPeriodo.Text = String.Concat(rangoFin, " - ", rangoInicio)
                                        InformeBCAMASV.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                Else
                                    If ceSCAnual.Checked = False Then
                                        InformeBCAMA.DataSource = objnAC.ImprimirBalanzaComprobacionSCA(IdEmpresa, Fi, Ff, seNivel.Value)
                                    Else
                                        InformeBCAMA.DataSource = objnAC.ImprimirBalanzaComprobacion(IdEmpresa, Fi, Ff, seNivel.Value)
                                    End If

                                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                        InformeBCAMA.xrpbLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            InformeBCAMA.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                            InformeBCAMA.xrpbLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If

                                    InformeBCAMA.xrRotEP.Text = "CONTADOR"
                                    InformeBCAMA.xrEP.Visible = False
                                    InformeBCAMA.xrEC.Visible = False

                                    InformeBCAMA.xrRotRP.Visible = False
                                    InformeBCAMA.xrRP.Visible = False
                                    InformeBCAMA.xrRC.Visible = False

                                    InformeBCAMA.xrRotAP.Text = "AUTORIZADO POR"
                                    InformeBCAMA.xrAP.Visible = False
                                    InformeBCAMA.xrAC.Visible = False

                                    If InformeBCAMA.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        InformeBCAMA.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = InformeBCAMA.PrintingSystem
                                        InformeBCAMA.xrRazonSocial.Text = RazonSocial
                                        InformeBCAMA.xrMA.Text = rangoInicio
                                        InformeBCAMA.xrAno.Text = rangoFin
                                        InformeBCAMA.xrPeriodo.Text = String.Concat(rangoFin, " - ", rangoInicio)
                                        InformeBCAMA.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                End If
                            Case 2
                                rangoInicio = String.Concat(UCase(MonthName(Month(Fi))), "/", Year(Fi) - 1)
                                rangoFin = String.Concat(UCase(MonthName(Month(Ff))), "/", Year(Ff))

                                Dim InformeBCAMA As New xrBalanzaComprobacionAMA With {.DataSource = Nothing}
                                Dim InformeBCAMASV As New xrBalanzaComprobacionAMASV With {.DataSource = Nothing}

                                If ceSV.Checked Then
                                    If ceSCAnual.Checked = False Then
                                        InformeBCAMASV.DataSource = objnAC.ImprimirBalanzaComprobacionAAASCA(IdEmpresa, Fi, Ff, seNivel.Value)
                                    Else
                                        InformeBCAMASV.DataSource = objnAC.ImprimirBalanzaComprobacionAAA(IdEmpresa, Fi, Ff, seNivel.Value)
                                    End If

                                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                        InformeBCAMASV.xrpbLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            InformeBCAMASV.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                            InformeBCAMASV.xrpbLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If

                                    InformeBCAMASV.xrRotEP.Text = "CONTADOR"
                                    InformeBCAMASV.xrEP.Visible = False
                                    InformeBCAMASV.xrEC.Visible = False

                                    InformeBCAMASV.xrRotRP.Visible = False
                                    InformeBCAMASV.xrRP.Visible = False
                                    InformeBCAMASV.xrRC.Visible = False

                                    InformeBCAMASV.xrRotAP.Text = "AUTORIZADO POR"
                                    InformeBCAMASV.xrAP.Visible = False
                                    InformeBCAMASV.xrAC.Visible = False

                                    If InformeBCAMASV.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        InformeBCAMASV.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = InformeBCAMASV.PrintingSystem
                                        InformeBCAMASV.xrRazonSocial.Text = RazonSocial
                                        InformeBCAMASV.xrMA.Text = rangoInicio
                                        InformeBCAMASV.xrAno.Text = rangoFin
                                        InformeBCAMASV.xrPeriodo.Text = String.Concat(rangoFin, " - ", rangoInicio)
                                        InformeBCAMASV.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                Else
                                    If ceSCAnual.Checked = False Then
                                        InformeBCAMA.DataSource = objnAC.ImprimirBalanzaComprobacionAAASCA(IdEmpresa, Fi, Ff, seNivel.Value)
                                    Else
                                        InformeBCAMA.DataSource = objnAC.ImprimirBalanzaComprobacionAAA(IdEmpresa, Fi, Ff, seNivel.Value)
                                    End If

                                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                                        InformeBCAMA.xrpbLogo.Image = Nothing
                                    Else
                                        Dim Img() As Byte = Nothing
                                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                                        Try
                                            Dim ms As New MemoryStream(Img)
                                            InformeBCAMA.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                            InformeBCAMA.xrpbLogo.Image = Image.FromStream(ms)
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                        End Try
                                    End If

                                    InformeBCAMA.xrRotEP.Text = "CONTADOR"
                                    InformeBCAMA.xrEP.Visible = False
                                    InformeBCAMA.xrEC.Visible = False

                                    InformeBCAMA.xrRotRP.Visible = False
                                    InformeBCAMA.xrRP.Visible = False
                                    InformeBCAMA.xrRC.Visible = False

                                    InformeBCAMA.xrRotAP.Text = "AUTORIZADO POR"
                                    InformeBCAMA.xrAP.Visible = False
                                    InformeBCAMA.xrAC.Visible = False

                                    If InformeBCAMA.RowCount > 0 Then
                                        Dim Reporte As New xfReportes
                                        InformeBCAMA.Margins = Margenes
                                        Reporte.PrintControl1.PrintingSystem = InformeBCAMA.PrintingSystem
                                        InformeBCAMA.xrRazonSocial.Text = RazonSocial
                                        InformeBCAMA.xrMA.Text = rangoInicio
                                        InformeBCAMA.xrAno.Text = rangoFin
                                        InformeBCAMA.xrPeriodo.Text = String.Concat(rangoFin, " - ", rangoInicio)
                                        InformeBCAMA.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                End If
                        End Select
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
