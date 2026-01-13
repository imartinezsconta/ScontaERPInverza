Imports Entidades
Imports Negocio

Public Class xfCierreMensual
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objeACD As New e_cAsientoDetalle
    Dim objnAC As New nAsientos
    Dim FactorRetencion As Double
    Dim CuentaRetencion As String

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfCierreMensual_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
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
            ds = objnAC.CargarCCM(IdEmpresa, Fecha)
            If ds.Tables(0).Rows.Count > 0 Then
                sbGenerar.Enabled = True
                sbGenerar.Focus()
                gcRegistros.DataSource = ds.Tables(0)
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
            Else
                acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que mostrar, por favor verifique")
                sbGenerar.Enabled = False
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub sbFinalizar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbFinalizar.Click
        If VerificarRetencion() Then
            CargarCuentasdeCierre()
        Else
            acMensajes.Show(Me, "Nuevo Mensaje", "Los parámetros de configuración estan errados, por favor verifique")
            Close()
        End If
    End Sub

    Private Sub sbGenerar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles sbGenerar.Click
        Dim i As Integer = 1
        Dim TotalDebe As Double = 0
        Dim TotalHaber As Double = 0
        Dim TotalDebeD As Double = 0
        Dim TotalHaberD As Double = 0
        Dim CtaDebe As String = ""
        Dim CtaHaber As String = ""
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Case When Count(IdAsiento) Is Null Then 0 Else Count(IdAsiento) End From cAsientoMaestro Where Year(Fecha) = {0} And Month(Fecha) = {1} And TipoAsiento = 3", Year(deFecha.EditValue), Month(deFecha.EditValue)), "Validacion")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            Try
                objeACM.IdEmpresa = IdEmpresa
                objeACM.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
                objeACM.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeACM.Descripcion = "Asiento de Cierre Mensual, generado automaticamente al: " & objeACM.Fecha
                objeACM.TipoAsiento = 3
                objeACM.TipoDocumento = 2
                objeACM.Uc = Usuario
                objeACM.Um = Usuario
                For i = 1 To gvRegistros.RowCount
                    objeACM.TasaCambio = gvRegistros.GetDataRow(i - 1).Item(4)
                    objeACD.IdEmpresa = IdEmpresa
                    objeACD.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
                    objeACD.Cuenta = gvRegistros.GetDataRow(i - 1).Item(0)
                    objeACD.Documento = "Asiento Automático"
                    If gvRegistros.GetDataRow(i - 1).Item(2).ToString = "D" Then
                        objeACD.DebeCOR = gvRegistros.GetDataRow(i - 1).Item(5)
                        objeACD.HaberCOR = 0
                        objeACD.DebeUSD = gvRegistros.GetDataRow(i - 1).Item(6)
                        objeACD.HaberUSD = 0
                        TotalDebe = TotalDebe + gvRegistros.GetDataRow(i - 1).Item(5)
                        TotalDebeD = TotalDebeD + gvRegistros.GetDataRow(i - 1).Item(6)
                    Else
                        objeACD.DebeCOR = 0
                        objeACD.HaberCOR = gvRegistros.GetDataRow(i - 1).Item(5)
                        objeACD.DebeUSD = 0
                        objeACD.HaberUSD = gvRegistros.GetDataRow(i - 1).Item(6)
                        TotalHaber = TotalHaber + gvRegistros.GetDataRow(i - 1).Item(5)
                        TotalHaberD = TotalHaberD + gvRegistros.GetDataRow(i - 1).Item(6)
                    End If
                    objeACD.Uc = Usuario
                    objeACD.Um = Usuario
                    objnAC.acAsientos(objeACM, objeACD, 1)
                    tIdAsiento.Text = objeACM.IdAsiento
                Next
                acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con Exito, por favor verifique el No de Asiento generado y visualice el detalle en la opción correspondiente")
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
        Else
            acMensajes.Show(Me, "Nuevo Mensaje", "Ya existe un comprobante de cierre mensual en este período, por favor verifique")
        End If
    End Sub

    Private Function VerificarRetencion() As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("select cEmpresas.[Factor IR],cConfiguracion.[Cuenta Haber] From cEmpresas,cConfiguracion Where cEmpresas.IdEmpresas = '{0}' And cConfiguracion.Id = 4", IdEmpresa), "Configuracion")
        If ds.Tables(0).Rows.Count > 0 Then
            If ds.Tables(0).Rows(0).Item(0) = 0 And IsDBNull(ds.Tables(0).Rows(0).Item(1)) Then
                FactorRetencion = ds.Tables(0).Rows(0).Item(0)
                CuentaRetencion = ""
                Return True
            Else
                If ds.Tables(0).Rows(0).Item(0) <> 0 And ds.Tables(0).Rows(0).Item(1) <> vbNullString Then
                    FactorRetencion = ds.Tables(0).Rows(0).Item(0)
                    CuentaRetencion = ds.Tables(0).Rows(0).Item(1)
                    Return True
                Else
                    Return False
                End If
            End If
        Else
            acMensajes.Show(Me, "Nuevo Mensaje", "No se puede realizar el cierre, pues no hay parámetros de configuración para la empresa")
            Return False
        End If
    End Function
End Class