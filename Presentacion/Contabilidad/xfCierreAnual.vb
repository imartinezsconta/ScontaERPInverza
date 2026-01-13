Imports Entidades
Imports Negocio

Public Class xfCierreAnual
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objeACD As New e_cAsientoDetalle
    Dim objnAC As New nAsientos

    Private Sub sbFinalizar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbFinalizar.Click
        CargarCuentasdeCierre()
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfCierreAnual_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        deFecha.EditValue = Now
        tIdAsiento.Text = String.Empty
        deFecha.Focus()
        tEmpresa.Text = IdEmpresa
        tIdAsiento.Text = "Esperando..."
    End Sub

    Private Sub CargarCuentasdeCierre()
        Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        Dim ds As New DataSet

        Try
            gvRegistros.Columns.Clear()
            ds = objnAC.CargarCCA(IdEmpresa, Fecha)
            If ds.Tables(0).Rows.Count > 0 Then
                sbGenerar.Enabled = True
                sbGenerar.Focus()
                gcRegistros.DataSource = ds.Tables(0)
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            Else
                MsgBox("No hay datos que mostrar, por favor verifique", vbOKOnly, "Advertencia")
                sbGenerar.Enabled = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BuscarCtasDC(ByRef CtaDebe)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Cuenta From mseConfiguracion Where id_empresa = {0} And Id = 2", IdEmpresa), "cConfiguracion")
        CtaDebe = ds.Tables("cConfiguracion").Rows(0).Item(0)
    End Sub

    Private Sub BuscarCtasCA(ByRef CtaHaber, ByRef Nat)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.Cuenta,
                                                    Q2.Naturaleza 
                                            From mseConfiguracion As Q1 
                                            Inner Join cCatalogoContable As Q2 On 
                                                Q1.Cuenta = Q2.Cuenta And 
                                                Q1.id_empresa = Q2.id_empresa 
                                            Where Q1.id_empresa = {0} And Q1.Id = 9", IdEmpresa, IdEmpresa), "cConfiguracionCA")
        CtaHaber = ds.Tables("cConfiguracionCA").Rows(0).Item(0)
        Nat = ds.Tables("cConfiguracionCA").Rows(0).Item(1)
    End Sub

    Private Sub sbGenerar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbGenerar.Click
        Dim ds As New DataSet
        Dim i As Integer = 1
        Dim TotalDebe As Double = 0
        Dim TotalHaber As Double = 0
        Dim TotalDebeD As Double = 0
        Dim TotalHaberD As Double = 0
        Dim CtaDebe As String = ""
        Dim CtaHaber As String = ""
        Dim CtaHaberCA As String = ""
        Dim CtaHaberCANat As String = ""
        Dim TotalCierreAnualC As Double = 0
        Dim TotalCierreAnualD As Double = 0

        Try
            BuscarCtasDC(CtaDebe)
            BuscarCtasCA(CtaHaberCA, CtaHaberCANat)
            objeACM.IdEmpresa = IdEmpresa
            objeACM.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
            objeACM.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            objeACM.Descripcion = "Asiento de Cierre Anual, generado automaticamente al: " & objeACM.Fecha

            objeACM.TipoAsiento = 4
            objeACM.TipoDocumento = 1
            objeACM.Uc = Usuario
            objeACM.Um = Usuario
            For i = 1 To gvRegistros.RowCount
                objeACM.TasaCambio = gvRegistros.GetDataRow(i - 1).Item(4)
                objeACD.IdEmpresa = IdEmpresa
                objeACD.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
                objeACD.Cuenta = gvRegistros.GetDataRow(i - 1).Item(0)
                objeACD.Documento = "Asiento Automático"
                objeACD.RUC = RUC
                objeACD.RazonSocial = RazonSocial
                objeACD.Factura = ""
                objeACD.SubTotalFactura = 0
                objeACD.FechaEmision = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                If gvRegistros.GetDataRow(i - 1).Item(0) = CtaHaber Then
                    TotalCierreAnualC = gvRegistros.GetDataRow(i - 1).Item(5)
                    TotalCierreAnualD = gvRegistros.GetDataRow(i - 1).Item(6)
                End If

                If gvRegistros.GetDataRow(i - 1).Item(2).ToString = "D" Then
                    If gvRegistros.GetDataRow(i - 1).Item(5) < 0 Then
                        objeACD.DebeCOR = (gvRegistros.GetDataRow(i - 1).Item(5) * -1)
                        objeACD.HaberCOR = 0
                        objeACD.DebeUSD = (gvRegistros.GetDataRow(i - 1).Item(6) * -1)
                        objeACD.HaberUSD = 0
                        TotalHaber = TotalHaber + gvRegistros.GetDataRow(i - 1).Item(5)
                        TotalHaberD = TotalHaberD + gvRegistros.GetDataRow(i - 1).Item(6)
                    Else
                        objeACD.DebeCOR = 0
                        objeACD.HaberCOR = gvRegistros.GetDataRow(i - 1).Item(5)
                        objeACD.DebeUSD = 0
                        objeACD.HaberUSD = gvRegistros.GetDataRow(i - 1).Item(6)
                        TotalHaber = TotalHaber + gvRegistros.GetDataRow(i - 1).Item(5)
                        TotalHaberD = TotalHaberD + gvRegistros.GetDataRow(i - 1).Item(6)
                    End If
                Else
                    If gvRegistros.GetDataRow(i - 1).Item(5) < 0 Then
                        objeACD.DebeCOR = 0
                        objeACD.HaberCOR = (gvRegistros.GetDataRow(i - 1).Item(5) * -1)
                        objeACD.DebeUSD = 0
                        objeACD.HaberUSD = (gvRegistros.GetDataRow(i - 1).Item(6) * -1)
                        TotalDebe = TotalDebe + gvRegistros.GetDataRow(i - 1).Item(5)
                        TotalDebeD = TotalDebeD + gvRegistros.GetDataRow(i - 1).Item(6)
                    Else
                        objeACD.DebeCOR = gvRegistros.GetDataRow(i - 1).Item(5)
                        objeACD.HaberCOR = 0
                        objeACD.DebeUSD = gvRegistros.GetDataRow(i - 1).Item(6)
                        objeACD.HaberUSD = 0
                        TotalDebe = TotalDebe + gvRegistros.GetDataRow(i - 1).Item(5)
                        TotalDebeD = TotalDebeD + gvRegistros.GetDataRow(i - 1).Item(6)
                    End If
                End If

                objeACD.Uc = Usuario
                objeACD.Um = Usuario
                objnAC.acAsientos(objeACM, objeACD, 1)
                tIdAsiento.Text = objeACM.IdAsiento
            Next
            objeACD.RUC = RUC
            objeACD.Cuenta = CtaHaberCA
            objeACD.Documento = "Asiento Automático"
            If (TotalDebe - TotalHaber) > 0 Then
                objeACD.DebeCOR = 0
                objeACD.HaberCOR = (TotalDebe - TotalHaber)
                objeACD.DebeUSD = 0
                objeACD.HaberUSD = (TotalDebeD - TotalHaberD)
            ElseIf (TotalDebe - TotalHaber) < 0 Then
                objeACD.DebeCOR = (TotalHaber - TotalDebe)
                objeACD.HaberCOR = 0
                objeACD.DebeUSD = (TotalHaberD - TotalDebeD)
                objeACD.HaberUSD = 0
            End If
            objeACD.Uc = Usuario
            objeACD.Um = Usuario
            objnAC.acAsientos(objeACM, objeACD, 1)

            MsgBox("Operación Realizada con Exito, por favor verifique el No de Asiento generado y visualice el detalle en la opción correspondiente", vbOKOnly, "Advertencia")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class