Imports System.Globalization
Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports System.ComponentModel
Imports Negocio
Imports DevExpress.XtraEditors

Public Class xfEstadoResultado
    Dim objnFG As New nFuncionesGenerales
    Dim objnAC As New nAsientos

    Dim Fi As String
    Dim Ff As String

#Region "Cargar Nivel"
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
#End Region
#Region "Cargar Centro de Costo"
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
#End Region
#Region "Load"
    Private Sub xfEstadoResultado_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CargarNivel()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)

        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        deFI.Focus()

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        If UtilizaCC Then
            CargarCC()
            glueCC.ReadOnly = False
            glueCC.EditValue = -1
        Else
            glueCC.ReadOnly = True
            glueCC.EditValue = -1
        End If
    End Sub
#End Region

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub
    Private Sub deFF_EditValueChanged(sender As Object, e As EventArgs) Handles deFF.EditValueChanged
        If Month(deFF.EditValue) = 12 Then
            ceSCAnual.Visible = True
            LabelControl6.Visible = True
        Else
            ceSCAnual.Visible = False
            LabelControl6.Visible = False
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Imprimir"
                    Dim dFi As Date
                    Dim ds As New DataSet
                    Dim TC As Double = objnFG.BuscarTC(Format(deFF.EditValue, "yyyy/MM/dd"))
                    Dim TP As Double = objnFG.BuscarTP(Format(deFF.EditValue, "yyyy/MM/dd"))
                    Dim df As New DataSet

                    df = objnFG.Consultas(String.Format("Select [Elaborado Por],
                                                                [Elaborado Cargo],
                                                                [Revisado Por],
                                                                [Revisado Cargo],
                                                                [Autorizado Por],
                                                                [Autorizado Cargo]
                                                        FROM mseFirmas
                                                        WHERE id_empresa = {0} AND IdModulo = 1;", IdEmpresa), "Firmas")
                    dFi = Convert.ToDateTime(Year(deFI.EditValue) & "/01/01")
                    ds = objnFG.Consultas(String.Format("SELECT Logo FROM mseEmpresas WHERE id_empresa = {0}", IdEmpresa), "Logo")

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(50, 50, 30, 30)

                    Dim strFechaInicial As String
                    Dim strFechaFinal As String

                    Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    If seNivel.Value = 0 Then
                        MsgBox("El Nivel de Desagregación no puede ser cero, verifique por favor", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If rgOpciones.SelectedIndex = -1 Then
                        MsgBox("Debe elegir la presentación del Estado de Resultado para poder continuar", vbOKOnly, "Advertencia")
                        DialogodeEspera.Close()
                        rgOpciones.Focus()
                        Exit Sub
                    End If

                    Try
                        Select Case rgOpciones.SelectedIndex
                            Case 0
                                If ChkConversionDolar.Checked = False And rgOpciones.SelectedIndex = 0 And ceSCAnual.Checked = True Then
                                    If glueCC.EditValue Is Nothing Then
                                        glueCC.EditValue = -1
                                    End If

                                    If glueCC.EditValue = -1 And ceTodosCC.Checked = False Then
                                        Dim Informe As New xrEstadoDeResultado With {.DataSource = Nothing}
                                        Informe.DataSource = objnFG.Consultas(String.Format("   SELECT * 
                                                                                FROM vEstadoDeResultado({0},'{1}','{2}',{3}) 
                                                                                Where [Este Mes] <> 0 Or [Total Acumulado] <> 0 
                                                                                ORDER BY Orden,Cuenta;",
                                                                        IdEmpresa, Fi, Ff, seNivel.Value), "ER")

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

                                        If df.Tables(0).Rows.Count > 0 Then
                                            If df.Tables(0).Rows(0).Item(0) = vbNullString Or df.Tables(0).Rows(0).Item(0) = "" Then
                                                Informe.xrRotEP.Text = "CONTADOR"
                                                Informe.xrEP.Visible = False
                                                Informe.xrEC.Visible = False
                                            Else
                                                Informe.xrRotEP.Text = df.Tables(0).Rows(0).Item(0)
                                                Informe.xrEP.Visible = True
                                                Informe.xrEP.Text = df.Tables(0).Rows(0).Item(1)
                                                Informe.xrEC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(2) = vbNullString Or df.Tables(0).Rows(0).Item(2) = "" Then
                                                Informe.xrRotRP.Visible = False
                                                Informe.xrRP.Visible = False
                                                Informe.xrRC.Visible = False
                                            Else
                                                Informe.xrRotRP.Visible = True 'df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRP.Text = df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(4) = vbNullString Or df.Tables(0).Rows(0).Item(4) = "" Then
                                                Informe.xrRotAP.Text = "AUTORIZADO POR"
                                                Informe.xrAP.Visible = False
                                                Informe.xrAC.Visible = False
                                            Else
                                                Informe.xrRotAP.Text = df.Tables(0).Rows(0).Item(4)
                                                Informe.xrAP.Visible = True
                                                Informe.xrAP.Text = df.Tables(0).Rows(0).Item(5)
                                                Informe.xrAC.Visible = False
                                            End If
                                        Else
                                            Informe.xrRotEP.Text = "CONTADOR"
                                            Informe.xrEP.Visible = False
                                            Informe.xrEC.Visible = False

                                            Informe.xrRotRP.Visible = False
                                            Informe.xrRP.Visible = False
                                            Informe.xrRC.Visible = False

                                            Informe.xrRotAP.Text = "AUTORIZADO POR"
                                            Informe.xrAP.Visible = False
                                            Informe.xrAC.Visible = False
                                        End If

                                        If Informe.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            Informe.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                            Informe.xrRazonSocial.Text = RazonSocial
                                            Informe.xrTC.Text = "TC: " & TC

                                            Dim dayInicial As String = CDate(deFI.EditValue).Day.ToString()
                                            Dim AñoInicial As String = CDate(deFI.EditValue).Year.ToString()

                                            strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))

                                            strFechaInicial = Trim(Mid(Format(dFi, "D").ToString, Format(dFi, "D").ToString.IndexOf(",") + 2))

                                            If ceSCAnual.Checked = False Then
                                                'Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5} ,Sin Comprobante de Cierre Anual", Format(CDate(strFechaInicial).Day.ToString()), Format(strFechaInicial, "MMMM"), Format(CDate(strFechaInicial).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} al: {1} ,Sin Comprobante de Cierre Anual", strFechaInicial, strFechaFinal))
                                            Else
                                                'Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5}", Format(CDate(strFechaInicial).Day.ToString()), Format(strFechaInicial, "MMMM"), Format(CDate(strFechaInicial).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} al: {1}", strFechaInicial, strFechaFinal))
                                            End If
                                            Informe.CreateDocument(False)
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    ElseIf glueCC.EditValue = -1 And ceTodosCC.Checked = True Then
                                        Dim Informe As New xrEstadoDeResultadoCCTodos With {.DataSource = Nothing}
                                        Informe.DataSource = objnFG.Consultas(String.Format("
                                                    Execute spEstadoResultadoxCCTodos
                                                        {0},
                                                        '{1}',
                                                        '{2}',
                                                        {3};",
                                                                        IdEmpresa, Fi, Ff, seNivel.Value), "ER")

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

                                        If df.Tables(0).Rows.Count > 0 Then
                                            If df.Tables(0).Rows(0).Item(0) = vbNullString Or df.Tables(0).Rows(0).Item(0) = "" Then
                                                Informe.xrRotEP.Text = "CONTADOR"
                                                Informe.xrEP.Visible = False
                                                Informe.xrEC.Visible = False
                                            Else
                                                Informe.xrRotEP.Text = df.Tables(0).Rows(0).Item(0)
                                                Informe.xrEP.Visible = True
                                                Informe.xrEP.Text = df.Tables(0).Rows(0).Item(1)
                                                Informe.xrEC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(2) = vbNullString Or df.Tables(0).Rows(0).Item(2) = "" Then
                                                Informe.xrRotRP.Visible = False
                                                Informe.xrRP.Visible = False
                                                Informe.xrRC.Visible = False
                                            Else
                                                Informe.xrRotRP.Visible = True 'df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRP.Text = df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(4) = vbNullString Or df.Tables(0).Rows(0).Item(4) = "" Then
                                                Informe.xrRotAP.Text = "AUTORIZADO POR"
                                                Informe.xrAP.Visible = False
                                                Informe.xrAC.Visible = False
                                            Else
                                                Informe.xrRotAP.Text = df.Tables(0).Rows(0).Item(4)
                                                Informe.xrAP.Visible = True
                                                Informe.xrAP.Text = df.Tables(0).Rows(0).Item(5)
                                                Informe.xrAC.Visible = False
                                            End If
                                        Else
                                            Informe.xrRotEP.Text = "CONTADOR"
                                            Informe.xrEP.Visible = False
                                            Informe.xrEC.Visible = False

                                            Informe.xrRotRP.Visible = False
                                            Informe.xrRP.Visible = False
                                            Informe.xrRC.Visible = False

                                            Informe.xrRotAP.Text = "AUTORIZADO POR"
                                            Informe.xrAP.Visible = False
                                            Informe.xrAC.Visible = False
                                        End If

                                        If Informe.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            Informe.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                            Informe.xrRazonSocial.Text = RazonSocial
                                            Informe.xrTC.Text = "TC: " & TC

                                            Dim dayInicial As String = CDate(deFI.EditValue).Day.ToString()
                                            Dim AñoInicial As String = CDate(deFI.EditValue).Year.ToString()

                                            strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))

                                            strFechaInicial = Trim(Mid(Format(dFi, "D").ToString, Format(dFi, "D").ToString.IndexOf(",") + 2))

                                            If ceSCAnual.Checked = False Then
                                                'Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5} ,Sin Comprobante de Cierre Anual", Format(CDate(strFechaInicial).Day.ToString()), Format(strFechaInicial, "MMMM"), Format(CDate(strFechaInicial).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} al: {1} ,Sin Comprobante de Cierre Anual", strFechaInicial, strFechaFinal))
                                            Else
                                                'Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5}", Format(CDate(strFechaInicial).Day.ToString()), Format(strFechaInicial, "MMMM"), Format(CDate(strFechaInicial).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} al: {1}", strFechaInicial, strFechaFinal))
                                            End If
                                            Informe.CreateDocument(False)
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    Else
                                        Dim Informe As New xrEstadoDeResultadoCC With {.DataSource = Nothing}
                                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * 
                                                                                FROM vEstadoDeResultadoCC({0},'{1}','{2}',{3},{4}) 
                                                                                Where [Este Mes] <> 0 Or [Total Acumulado] <> 0 
                                                                                ORDER BY Orden,Cuenta;",
                                                                        IdEmpresa,
                                                                        Fi,
                                                                        Ff,
                                                                        seNivel.Value,
                                                                        glueCC.EditValue), "ER")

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

                                        If df.Tables(0).Rows.Count > 0 Then
                                            If df.Tables(0).Rows(0).Item(0) = vbNullString Or df.Tables(0).Rows(0).Item(0) = "" Then
                                                Informe.xrRotEP.Text = "CONTADOR"
                                                Informe.xrEP.Visible = False
                                                Informe.xrEC.Visible = False
                                            Else
                                                Informe.xrRotEP.Text = df.Tables(0).Rows(0).Item(0)
                                                Informe.xrEP.Visible = True
                                                Informe.xrEP.Text = df.Tables(0).Rows(0).Item(1)
                                                Informe.xrEC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(2) = vbNullString Or df.Tables(0).Rows(0).Item(2) = "" Then
                                                Informe.xrRotRP.Visible = False
                                                Informe.xrRP.Visible = False
                                                Informe.xrRC.Visible = False
                                            Else
                                                Informe.xrRotRP.Visible = True 'df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRP.Text = df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(4) = vbNullString Or df.Tables(0).Rows(0).Item(4) = "" Then
                                                Informe.xrRotAP.Text = "AUTORIZADO POR"
                                                Informe.xrAP.Visible = False
                                                Informe.xrAC.Visible = False
                                            Else
                                                Informe.xrRotAP.Text = df.Tables(0).Rows(0).Item(4)
                                                Informe.xrAP.Visible = True
                                                Informe.xrAP.Text = df.Tables(0).Rows(0).Item(5)
                                                Informe.xrAC.Visible = False
                                            End If
                                        Else
                                            Informe.xrRotEP.Text = "CONTADOR"
                                            Informe.xrEP.Visible = False
                                            Informe.xrEC.Visible = False

                                            Informe.xrRotRP.Visible = False
                                            Informe.xrRP.Visible = False
                                            Informe.xrRC.Visible = False

                                            Informe.xrRotAP.Text = "AUTORIZADO POR"
                                            Informe.xrAP.Visible = False
                                            Informe.xrAC.Visible = False
                                        End If

                                        If Informe.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            Informe.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                            Informe.xrRazonSocial.Text = RazonSocial
                                            Informe.xrTC.Text = "TC: " & TC

                                            strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                            strFechaInicial = Trim(Mid(Format(dFi, "D").ToString, Format(dFi, "D").ToString.IndexOf(",") + 2))

                                            Informe.xrlCC.Text = String.Format("{0} - {1}", glueCC.EditValue, glueCC.Text)

                                            If ceSCAnual.Checked = False Then
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5} ,Sin Comprobante de Cierre Anual", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                            Else
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5}", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))

                                            End If
                                            Informe.CreateDocument()
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    End If
                                ElseIf ChkConversionDolar.Checked = True And rgOpciones.SelectedIndex = 0 And ceSCAnual.Checked = True Then
                                    If glueCC.EditValue Is Nothing Then
                                        glueCC.EditValue = -1
                                    End If
                                    If glueCC.EditValue = -1 Then
                                        Dim Informe As New xrEstadoDeResultadoTasaPromedio With {.DataSource = Nothing}
                                        Informe.DataSource = objnFG.Consultas(String.Format("   SELECT * 
                                                                                FROM vEstadoDeResultado({0},'{1}','{2}',{3}) 
                                                                                Where [Este Mes] <> 0 Or [Total Acumulado] <> 0 
                                                                                ORDER BY Orden,Cuenta;",
                                                            IdEmpresa, Fi, Ff, seNivel.Value), "ER")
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

                                        If df.Tables(0).Rows.Count > 0 Then
                                            If df.Tables(0).Rows(0).Item(0) = vbNullString Or df.Tables(0).Rows(0).Item(0) = "" Then
                                                Informe.xrRotEP.Text = "CONTADOR"
                                                Informe.xrEP.Visible = False
                                                Informe.xrEC.Visible = False
                                            Else
                                                Informe.xrRotEP.Text = df.Tables(0).Rows(0).Item(0)
                                                Informe.xrEP.Visible = True
                                                Informe.xrEP.Text = df.Tables(0).Rows(0).Item(1)
                                                Informe.xrEC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(2) = vbNullString Or df.Tables(0).Rows(0).Item(2) = "" Then
                                                Informe.xrRotRP.Visible = False
                                                Informe.xrRP.Visible = False
                                                Informe.xrRC.Visible = False
                                            Else
                                                Informe.xrRotRP.Visible = True 'df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRP.Text = df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(4) = vbNullString Or df.Tables(0).Rows(0).Item(4) = "" Then
                                                Informe.xrRotAP.Text = "AUTORIZADO POR"
                                                Informe.xrAP.Visible = False
                                                Informe.xrAC.Visible = False
                                            Else
                                                Informe.xrRotAP.Text = df.Tables(0).Rows(0).Item(4)
                                                Informe.xrAP.Visible = True
                                                Informe.xrAP.Text = df.Tables(0).Rows(0).Item(5)
                                                Informe.xrAC.Visible = False
                                            End If

                                        Else
                                            Informe.xrRotEP.Text = "CONTADOR"
                                            Informe.xrEP.Visible = False
                                            Informe.xrEC.Visible = False

                                            Informe.xrRotRP.Visible = False
                                            Informe.xrRP.Visible = False
                                            Informe.xrRC.Visible = False

                                            Informe.xrRotAP.Text = "AUTORIZADO POR"
                                            Informe.xrAP.Visible = False
                                            Informe.xrAC.Visible = False
                                        End If

                                        If Informe.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            Informe.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                            Informe.xrRazonSocial.Text = RazonSocial
                                            Informe.xrTC.Text = "Tasa Promedio: " & TP
                                            strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                            strFechaInicial = Trim(Mid(Format(dFi, "D").ToString, Format(dFi, "D").ToString.IndexOf(",") + 2))

                                            If ceSCAnual.Checked = False Then
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5} ,Sin Comprobante de Cierre Anual", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                            Else
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5}", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                            End If
                                            Informe.CreateDocument(False)
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                        'End If
                                    Else
                                        Dim Informe As New xrEstadoResultadoCCTasaPromedio With {.DataSource = Nothing}
                                        Informe.DataSource = objnFG.Consultas(String.Format("   SELECT * 
                                                                                        FROM vEstadoDeResultadoCC({0},'{1}','{2}',{3},{4}) 
                                                                                        Where [Este Mes] <> 0 Or [Total Acumulado] <> 0 
                                                                                        ORDER BY Orden,Cuenta;",
                                                                        IdEmpresa,
                                                                        Fi,
                                                                        Ff,
                                                                        seNivel.Value,
                                                                        glueCC.EditValue), "ER")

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

                                        If df.Tables(0).Rows.Count > 0 Then
                                            If df.Tables(0).Rows(0).Item(0) = vbNullString Or df.Tables(0).Rows(0).Item(0) = "" Then
                                                Informe.xrRotEP.Text = "CONTADOR"
                                                Informe.xrEP.Visible = False
                                                Informe.xrEC.Visible = False
                                            Else
                                                Informe.xrRotEP.Text = df.Tables(0).Rows(0).Item(0)
                                                Informe.xrEP.Visible = True
                                                Informe.xrEP.Text = df.Tables(0).Rows(0).Item(1)
                                                Informe.xrEC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(2) = vbNullString Or df.Tables(0).Rows(0).Item(2) = "" Then
                                                Informe.xrRotRP.Visible = False
                                                Informe.xrRP.Visible = False
                                                Informe.xrRC.Visible = False
                                            Else
                                                Informe.xrRotRP.Visible = True 'df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRP.Text = df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(4) = vbNullString Or df.Tables(0).Rows(0).Item(4) = "" Then
                                                Informe.xrRotAP.Text = "AUTORIZADO POR"
                                                Informe.xrAP.Visible = False
                                                Informe.xrAC.Visible = False
                                            Else
                                                Informe.xrRotAP.Text = df.Tables(0).Rows(0).Item(4)
                                                Informe.xrAP.Visible = True
                                                Informe.xrAP.Text = df.Tables(0).Rows(0).Item(5)
                                                Informe.xrAC.Visible = False
                                            End If
                                        Else
                                            Informe.xrRotEP.Text = "CONTADOR"
                                            Informe.xrEP.Visible = False
                                            Informe.xrEC.Visible = False

                                            Informe.xrRotRP.Visible = False
                                            Informe.xrRP.Visible = False
                                            Informe.xrRC.Visible = False

                                            Informe.xrRotAP.Text = "AUTORIZADO POR"
                                            Informe.xrAP.Visible = False
                                            Informe.xrAC.Visible = False
                                        End If

                                        If Informe.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            Informe.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                            Informe.xrRazonSocial.Text = RazonSocial
                                            Informe.xrTC.Text = "TC: " & TC
                                            strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                            strFechaInicial = Trim(Mid(Format(dFi, "D").ToString, Format(dFi, "D").ToString.IndexOf(",") + 2))
                                            Informe.xrlCC.Text = String.Format("{0} - {1}", glueCC.EditValue, glueCC.Text)

                                            If ceSCAnual.Checked = False Then
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5} ,Sin Comprobante de Cierre Anual", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                            Else
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5}", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                            End If
                                            Informe.CreateDocument()
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    End If
                                End If

                                If ChkConversionDolar.Checked = False And rgOpciones.SelectedIndex = 0 And ceSCAnual.Checked = False Then
                                    If glueCC.EditValue Is Nothing Then
                                        glueCC.EditValue = -1
                                    End If

                                    If glueCC.EditValue = -1 Then
                                        Dim Informe As New xrEstadoDeResultado With {.DataSource = Nothing}
                                        Informe.DataSource = objnFG.Consultas(String.Format("   SELECT * 
                                                                                FROM vEstadoDeResultadoSCA({0},'{1}','{2}',{3}) 
                                                                                Where [Este Mes] <> 0 Or [Total Acumulado] <> 0 
                                                                                ORDER BY Orden,Cuenta;",
                                                                        IdEmpresa, Fi, Ff, seNivel.Value), "ER")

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

                                        If df.Tables(0).Rows.Count > 0 Then
                                            If df.Tables(0).Rows(0).Item(0) = vbNullString Or df.Tables(0).Rows(0).Item(0) = "" Then
                                                Informe.xrRotEP.Text = "CONTADOR"
                                                Informe.xrEP.Visible = False
                                                Informe.xrEC.Visible = False
                                            Else
                                                Informe.xrRotEP.Text = df.Tables(0).Rows(0).Item(0)
                                                Informe.xrEP.Visible = True
                                                Informe.xrEP.Text = df.Tables(0).Rows(0).Item(1)
                                                Informe.xrEC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(2) = vbNullString Or df.Tables(0).Rows(0).Item(2) = "" Then
                                                Informe.xrRotRP.Visible = False
                                                Informe.xrRP.Visible = False
                                                Informe.xrRC.Visible = False
                                            Else
                                                Informe.xrRotRP.Visible = True 'df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRP.Text = df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(4) = vbNullString Or df.Tables(0).Rows(0).Item(4) = "" Then
                                                Informe.xrRotAP.Text = "AUTORIZADO POR"
                                                Informe.xrAP.Visible = False
                                                Informe.xrAC.Visible = False
                                            Else
                                                Informe.xrRotAP.Text = df.Tables(0).Rows(0).Item(4)
                                                Informe.xrAP.Visible = True
                                                Informe.xrAP.Text = df.Tables(0).Rows(0).Item(5)
                                                Informe.xrAC.Visible = False
                                            End If
                                        Else
                                            Informe.xrRotEP.Text = "CONTADOR"
                                            Informe.xrEP.Visible = False
                                            Informe.xrEC.Visible = False

                                            Informe.xrRotRP.Visible = False
                                            Informe.xrRP.Visible = False
                                            Informe.xrRC.Visible = False

                                            Informe.xrRotAP.Text = "AUTORIZADO POR"
                                            Informe.xrAP.Visible = False
                                            Informe.xrAC.Visible = False
                                        End If

                                        If Informe.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            Informe.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                            Informe.xrRazonSocial.Text = RazonSocial
                                            Informe.xrTC.Text = "TC: " & TC

                                            Dim dayInicial As String = CDate(deFI.EditValue).Day.ToString()
                                            Dim AñoInicial As String = CDate(deFI.EditValue).Year.ToString()

                                            strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))

                                            strFechaInicial = Trim(Mid(Format(dFi, "D").ToString, Format(dFi, "D").ToString.IndexOf(",") + 2))

                                            If ceSCAnual.Checked = False Then
                                                'Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5} ,Sin Comprobante de Cierre Anual", Format(CDate(strFechaInicial).Day.ToString()), Format(strFechaInicial, "MMMM"), Format(CDate(strFechaInicial).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} al: {1} ,Sin Comprobante de Cierre Anual", strFechaInicial, strFechaFinal))
                                            Else
                                                'Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5}", Format(CDate(strFechaInicial).Day.ToString()), Format(strFechaInicial, "MMMM"), Format(CDate(strFechaInicial).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} al: {1}", strFechaInicial, strFechaFinal))
                                            End If
                                            Informe.CreateDocument(False)
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    Else
                                        Dim Informe As New xrEstadoDeResultadoCC With {.DataSource = Nothing}
                                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT * 
                                                                                FROM vEstadoDeResultadoCCSCA({0},'{1}','{2}',{3},{4}) 
                                                                                Where [Este Mes] <> 0 Or [Total Acumulado] <> 0 
                                                                                ORDER BY Orden,Cuenta;",
                                                                        IdEmpresa,
                                                                        Fi,
                                                                        Ff,
                                                                        seNivel.Value,
                                                                        glueCC.EditValue), "ER")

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

                                        If df.Tables(0).Rows.Count > 0 Then
                                            If df.Tables(0).Rows(0).Item(0) = vbNullString Or df.Tables(0).Rows(0).Item(0) = "" Then
                                                Informe.xrRotEP.Text = "CONTADOR"
                                                Informe.xrEP.Visible = False
                                                Informe.xrEC.Visible = False
                                            Else
                                                Informe.xrRotEP.Text = df.Tables(0).Rows(0).Item(0)
                                                Informe.xrEP.Visible = True
                                                Informe.xrEP.Text = df.Tables(0).Rows(0).Item(1)
                                                Informe.xrEC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(2) = vbNullString Or df.Tables(0).Rows(0).Item(2) = "" Then
                                                Informe.xrRotRP.Visible = False
                                                Informe.xrRP.Visible = False
                                                Informe.xrRC.Visible = False
                                            Else
                                                Informe.xrRotRP.Visible = True 'df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRP.Text = df.Tables(0).Rows(0).Item(2)
                                                Informe.xrRC.Visible = False
                                            End If

                                            If df.Tables(0).Rows(0).Item(4) = vbNullString Or df.Tables(0).Rows(0).Item(4) = "" Then
                                                Informe.xrRotAP.Text = "AUTORIZADO POR"
                                                Informe.xrAP.Visible = False
                                                Informe.xrAC.Visible = False
                                            Else
                                                Informe.xrRotAP.Text = df.Tables(0).Rows(0).Item(4)
                                                Informe.xrAP.Visible = True
                                                Informe.xrAP.Text = df.Tables(0).Rows(0).Item(5)
                                                Informe.xrAC.Visible = False
                                            End If
                                        Else
                                            Informe.xrRotEP.Text = "CONTADOR"
                                            Informe.xrEP.Visible = False
                                            Informe.xrEC.Visible = False

                                            Informe.xrRotRP.Visible = False
                                            Informe.xrRP.Visible = False
                                            Informe.xrRC.Visible = False

                                            Informe.xrRotAP.Text = "AUTORIZADO POR"
                                            Informe.xrAP.Visible = False
                                            Informe.xrAC.Visible = False
                                        End If

                                        If Informe.RowCount > 0 Then
                                            Dim Reporte As New xfReportes
                                            Informe.Margins = Margenes
                                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                            Informe.xrRazonSocial.Text = RazonSocial
                                            Informe.xrTC.Text = "TC: " & TC

                                            strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))
                                            strFechaInicial = Trim(Mid(Format(dFi, "D").ToString, Format(dFi, "D").ToString.IndexOf(",") + 2))

                                            Informe.xrlCC.Text = String.Format("{0} - {1}", glueCC.EditValue, glueCC.Text)

                                            If ceSCAnual.Checked = False Then
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5} ,Sin Comprobante de Cierre Anual", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))
                                            Else
                                                Informe.xrPeriodo.Text = UCase(String.Format("Del: {0} de {1} de {2} al: {3} de {4} de {5}", Format(CDate(deFI.EditValue).Day.ToString()), Format(deFI.EditValue, "MMMM"), Format(CDate(deFI.EditValue).Year.ToString()), Format(CDate(deFF.EditValue).Day.ToString()), Format(deFF.EditValue, "MMMM"), Format(CDate(deFF.EditValue).Year.ToString())))

                                            End If
                                            Informe.CreateDocument()
                                            Reporte.WindowState = FormWindowState.Maximized
                                            DialogodeEspera.Close()
                                            Reporte.Show(Me)
                                        Else
                                            DialogodeEspera.Close()
                                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                        End If
                                    End If
                                End If
                            Case 1
                                If ChkConversionDolar.Checked = False And rgOpciones.SelectedIndex = 1 Then
                                    If glueCC.EditValue Is Nothing Then
                                        glueCC.EditValue = -1
                                    End If

                                    If glueCC.EditValue = -1 Then
                                        Dim ci As CultureInfo
                                        ci = New CultureInfo("es-NI")
                                        CultureInfo.DefaultThreadCurrentCulture = ci

                                        Dim Informe As New xrEstadoDeResultadoCAA
                                        Dim rangoInicio As String = String.Concat(UCase(MonthName(Month(Fi))), "/", Year(Fi) - 1)
                                        Dim rangoFin As String = String.Concat(UCase(MonthName(Month(Ff))), "/", Year(Ff))

                                        Informe.xrRazonSocial.Text = RazonSocial
                                        Informe.lblRango.Text = String.Concat(rangoInicio, " - ", rangoFin)
                                        Informe.lblAnterior.Text = rangoInicio
                                        Informe.lblActual.Text = rangoFin

                                        If (UtilizaCC) Then
                                            Informe.DataSource = objnFG.Consultas(String.Format("SELECT
                                                                                 Nivel
                                                                                ,CuentaFormal
                                                                                ,Descripcion
                                                                                ,MontoAnterior
                                                                                ,MontoActual
                                                                                FROM
                                                                                [dbo].[fEstadoResultadoComparativo]({0},'{1}','{2}',{3},{4},{5})", Convert.ToInt32(UtilizaCC), Fi, Ff, glueCC.EditValue, seNivel.EditValue, IdEmpresa), "EstadoResultadoComparativo")
                                        Else
                                            Informe.DataSource = objnFG.Consultas(String.Format("SELECT 
                                                                                 Nivel
                                                                                ,CuentaFormal
                                                                                ,Descripcion
                                                                                ,MontoAnterior
                                                                                ,MontoActual
                                                                                FROM
                                                                                [dbo].[fEstadoResultadoComparativo]({0},'{1}','{2}',{3},{4},{5})", Convert.ToInt32(UtilizaCC), Fi, Ff, 0, seNivel.EditValue, IdEmpresa), "EstadoResultadoComparativo")
                                        End If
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
                                        Dim Reporte As New xfReportes
                                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    End If
                                ElseIf ChkConversionDolar.Checked = True And rgOpciones.SelectedIndex = 1 Then
                                    If glueCC.EditValue Is Nothing Then
                                        glueCC.EditValue = -1
                                    End If

                                    If glueCC.EditValue = -1 Then
                                        Dim ci As CultureInfo
                                        ci = New CultureInfo("es-NI")
                                        CultureInfo.DefaultThreadCurrentCulture = ci
                                    End If
                                    Dim Informe As New xrEstadoResultadoCCATP With {.DataSource = Nothing}
                                    Dim rangoInicio As String = String.Concat(UCase(MonthName(Month(Fi))), "/", Year(Fi) - 1)
                                    Dim rangoFin As String = String.Concat(UCase(MonthName(Month(Ff))), "/", Year(Ff))

                                    Informe.xrRazonSocial.Text = RazonSocial
                                    Informe.lblRango.Text = String.Concat(rangoInicio, " - ", rangoFin)
                                    Informe.lblAnterior.Text = rangoInicio
                                    Informe.lblActual.Text = rangoFin
                                    Informe.xrTC.Text = "Tasa Promedio: " & TP


                                    If (UtilizaCC) Then
                                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT
                                                                                 Nivel
                                                                                ,CuentaFormal
                                                                                ,Descripcion
                                                                                ,MontoAnterior
                                                                                ,MontoActual
                                                                                ,TasaPromedio
                                                                                FROM
                                                                                [dbo].[fEstadoResultadoComparativo]({0},'{1}','{2}',{3},{4},{5})", Convert.ToInt32(UtilizaCC), Fi, Ff, glueCC.EditValue, seNivel.EditValue, IdEmpresa), "EstadoResultadoComparativo")
                                    Else
                                        Informe.DataSource = objnFG.Consultas(String.Format("SELECT 
                                                                                 Nivel
                                                                                ,CuentaFormal
                                                                                ,Descripcion
                                                                                ,MontoAnterior
                                                                                ,MontoActual
                                                                                ,TasaPromedio
                                                                                FROM
                                                                                [dbo].[fEstadoResultadoComparativo]({0},'{1}','{2}',{3},{4},{5})", Convert.ToInt32(UtilizaCC), Fi, Ff, 0, seNivel.EditValue, IdEmpresa), "EstadoResultadoComparativo")
                                    End If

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
                                    Dim Reporte As New xfReportes
                                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                    Informe.CreateDocument()
                                    Reporte.WindowState = FormWindowState.Maximized
                                    DialogodeEspera.Close()
                                    Reporte.Show(Me)

                                End If

                        End Select
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try

                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class