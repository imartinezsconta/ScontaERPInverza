Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfSituacionFinanciera
    Dim objnFG As New nFuncionesGenerales
    Dim objnAC As New nAsientos

    Dim Fi As String
    Dim Ff As String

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

    Private Sub xfSituacionFinanciera_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CargarNivel()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        deFI.Focus()
    End Sub

    Private Sub SbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Select Case tag
                Case "Imprimir"
                    Dim ds As New DataSet
                    Dim TC As Double = objnFG.BuscarTC(Format(deFF.EditValue, "yyyy/MM/dd"))
                    Dim df As New DataSet
                    Dim dd As New DataSet

                    df = objnFG.Consultas(String.Format("Select [Elaborado Por],
                                                    [Elaborado Cargo],
                                                    [Revisado Por],
                                                    [Revisado Cargo],
                                                    [Autorizado Por],
                                                    [Autorizado Cargo]
                                            From mseFirmas
                                            Where id_empresa = {0} And IdModulo = 1", IdEmpresa), "Firmas")

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New Printing.Margins(50, 50, 30, 30)
                    Dim strFechaFinal As String = ""

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    ModuloAccesado = 1
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

                    If seNivel.Value = 0 Then
                        MsgBox("El Nivel de Desagregación no puede ser cero, verifique por favor", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    strFechaFinal = Trim(Mid(Format(deFF.EditValue, "D").ToString, Format(deFF.EditValue, "D").ToString.IndexOf(",") + 2))

                    Try
                        Select Case rgOpciones.SelectedIndex
                            Case 0
                                If chlConversionDolar.Checked = True Then
                                    Dim Informe As New xrSituacionFinancieraAMTC With {.DataSource = Nothing}

                                    dd = objnFG.Consultas(String.Format("
                                                    SET DATEFORMAT YMD;
                                                    SELECT 
	                                                (
		                                                SELECT dbo.fEvaluarFormulaER({0},DATEADD(yy, DATEDIFF(yy, 0, '{2}'), 0),'{2}',
		                                                (
			                                                SELECT	ce.Formula
			                                                FROM cER AS ce
			                                                WHERE ce.id_empresa = {0} AND 
			                                                ce.[Formula ER] = 1	
		                                                )) / (
			                                                SELECT DISTINCT	COALESCE(ctc.TasaPromedio,0)
			                                                FROM cTasaCambio  AS ctc
			                                                WHERE ctc.Fecha = CONVERT(DATE,'{2}')
		                                                )
	                                                ) -
	                                                (
		                                                SELECT dbo.fEvaluarFormula({0},'{1}','{2}',
		                                                (
		                                                    SELECT  csf.Formula
		                                                    FROM cSituacionFinanciera AS csf
	                                                        WHERE csf.id_empresa = {0} AND 
			                                                CHARINDEX('RESULTADO',csf.Rotulo,0) > 0)
		                                                ) / (
			                                                SELECT DISTINCT	COALESCE(ctc.TasaPromedio,0)
			                                                FROM cTasaCambio  AS ctc
			                                                WHERE ctc.Fecha = CONVERT(DATE,'{2}')
		                                                )
	                                                )", IdEmpresa, Fi, Ff), "Diferencial")

                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vSituacionFinancieraAM({0},'{1}','{2}',{3}) WHERE Valor <> 0 ORDER BY Orden,CuentaReporte",
                                                                           IdEmpresa, Fi, Ff, seNivel.Value), "BGM")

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
                                    Informe.xrlDiferencial.Text = dd.Tables(0).Rows(0).Item(0)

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
                                            Informe.xrRotRP.Visible = True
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
                                        Informe.xrAno.Text = Year(deFF.EditValue)
                                        Informe.xrPeriodo.Text = String.Format("AL: {0}", UCase(strFechaFinal))
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                Else
                                    Dim Informe As New xrSituacionFinancieraAM With {.DataSource = Nothing}
                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT * FROM vSituacionFinancieraAM({0},'{1}','{2}',{3}) WHERE Valor <> 0 ORDER BY Orden,CuentaReporte",
                                                                            IdEmpresa, Fi, Ff, seNivel.Value), "BGM")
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
                                            Informe.xrRotRP.Visible = True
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
                                        Informe.xrAno.Text = Year(deFF.EditValue)
                                        Informe.xrPeriodo.Text = String.Format("AL: {0}", UCase(strFechaFinal))
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                End If

                            Case 1
                                If chlConversionDolar.Checked = True Then
                                    Dim Informe As New xrSituacionFinancieraAMATC With {.DataSource = Nothing}
                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT *,(ValorB - ValorA) As Diferencias 
                                                                        FROM vSituacionFinancieraAMA({0},'{1}','{2}',{3}) 
                                                                        WHERE ValorA <> 0 Or ValorB <> 0 ORDER BY Orden,Cuenta",
                                                                            IdEmpresa, Fi, Ff, seNivel.Value), "BGM")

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
                                            Informe.xrRotRP.Visible = df.Tables(0).Rows(0).Item(2)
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
                                        Informe.xrMA.Text = Year(deFF.EditValue) & Format(Month(deFF.EditValue), "00")
                                        Informe.xrAno.Text = IIf(Month(deFF.EditValue) = 1, Year(deFF.EditValue) - 1 & "12", Year(deFF.EditValue) & Format(Month(deFF.EditValue), "00"))
                                        Informe.xrPeriodo.Text = String.Format("AL: {0}", UCase(strFechaFinal))
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                Else
                                    Dim Informe As New xrSituacionFinancieraAMA With {.DataSource = Nothing}
                                    Informe.DataSource = objnFG.Consultas(String.Format("SELECT *,(ValorB - ValorA) As Diferencias 
                                                                        FROM vSituacionFinancieraAMA({0},'{1}','{2}',{3}) 
                                                                        WHERE ValorA <> 0 Or ValorB <> 0 ORDER BY Orden,Cuenta",
                                                                            IdEmpresa, Fi, Ff, seNivel.Value), "BGM")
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
                                            Informe.xrRotRP.Visible = df.Tables(0).Rows(0).Item(2)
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
                                        Informe.xrMA.Text = Year(deFF.EditValue) & Format(Month(deFF.EditValue), "00")
                                        Informe.xrAno.Text = IIf(Month(deFF.EditValue) = 1, Year(deFF.EditValue) - 1 & "12", Year(deFF.EditValue) & Format(Month(deFF.EditValue), "00"))
                                        Informe.xrPeriodo.Text = String.Format("AL: {0}", UCase(strFechaFinal))
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                End If
                            Case 2
                                If chlConversionDolar.Checked = True Then
                                    Dim Informe As New xrSituacionFinancieraAAATC With {.DataSource = Nothing}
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
                                    Informe.DataSource = objnFG.Consultas(String.Format("   SELECT *,(ValorB - ValorA) AS Diferencias 
                                                                            FROM vSituacionFinancieraAAA({0},'{1}','{2}',{3}) 
                                                                            WHERE ValorA <> 0 Or ValorB <> 0 ORDER BY Orden,Cuenta",
                                                                          IdEmpresa, Fi, Ff, seNivel.Value), "BGM")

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
                                            Informe.xrRotRP.Visible = True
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
                                        Informe.xrMA.Text = Format(Year(deFF.EditValue) - 1, "0000")
                                        Informe.xrAno.Text = Format(Year(deFF.EditValue), "0000")
                                        Informe.xrPeriodo.Text = String.Format("AL: {0}", UCase(strFechaFinal))
                                        Informe.CreateDocument()
                                        Reporte.WindowState = FormWindowState.Maximized
                                        DialogodeEspera.Close()
                                        Reporte.Show(Me)
                                    Else
                                        DialogodeEspera.Close()
                                        MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                                    End If
                                Else
                                    Dim Informe As New xrSituacionFinancieraAAA With {.DataSource = Nothing}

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

                                    Informe.DataSource = objnFG.Consultas(String.Format("   SELECT *,(ValorB - ValorA) AS Diferencias 
                                                                            FROM vSituacionFinancieraAAA({0},'{1}','{2}',{3}) 
                                                                            WHERE ValorA <> 0 Or ValorB <> 0 ORDER BY Orden,Cuenta",
                                                                            IdEmpresa, Fi, Ff, seNivel.Value), "BGM")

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
                                            Informe.xrRotRP.Visible = True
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
                                        Informe.xrMA.Text = Format(Year(deFF.EditValue) - 1, "0000")
                                        Informe.xrAno.Text = Format(Year(deFF.EditValue), "0000")
                                        Informe.xrPeriodo.Text = String.Format("AL: {0}", UCase(strFechaFinal))
                                        Informe.CreateDocument()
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
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception

        End Try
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
End Class