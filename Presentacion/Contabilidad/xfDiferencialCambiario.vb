Imports Entidades
Imports Negocio

Public Class xfDiferencialCambiario
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objeACD As New e_cAsientoDetalle
    Dim objnAC As New nAsientos

    Private Sub xfDiferencialCambiario_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        deFecha.EditValue = Now
        tIdAsiento.Text = String.Empty
        deFecha.Focus()
        tIdAsiento.Text = "Esperando..."
    End Sub

    Private Sub CargarDiferencial()
        Dim Fecha As String
        Dim ds As New DataSet

        Fecha = Format(Year(deFecha.EditValue), "0000") & "/" & Format(Month(deFecha.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")

        Try
            gvRegistros.Columns.Clear()
            ds = objnAC.CargarDF(IdEmpresa, Fecha)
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

    Private Sub sbSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbFinalizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbFinalizar.Click
        CargarDiferencial()
    End Sub

    Private Sub sbGenerar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbGenerar.Click
        Dim i As Integer = 1
        Dim TotalDebe As Double = 0
        Dim TotalHaber As Double = 0
        Dim CtaDebe As String = ""
        Dim CtaHaber As String = ""

        Try
            objeACM.IdEmpresa = IdEmpresa
            objeACM.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
            objeACM.Fecha = Format(Year(deFecha.EditValue), "0000") & "/" & Format(Month(deFecha.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")
            objeACM.Descripcion = "Asiento generado automaticamente para registrar las diferencias cambiarias al: " & objeACM.Fecha
            objeACM.TipoAsiento = 1
            objeACM.TipoDocumento = 1
            objeACM.Uc = Usuario
            objeACM.Um = Usuario
            For i = 1 To gvRegistros.RowCount
                objeACM.TasaCambio = gvRegistros.GetDataRow(i - 1).Item(4)
                objeACD.IdEmpresa = IdEmpresa
                objeACD.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
                objeACD.Cuenta = gvRegistros.GetDataRow(i - 1).Item(0)
                objeACD.Documento = "Asiento Automático"
                If gvRegistros.GetDataRow(i - 1).Item(2).ToString = "D" Then
                    objeACD.DebeCOR = gvRegistros.GetDataRow(i - 1).Item(8)
                    objeACD.HaberCOR = 0
                    TotalDebe = TotalDebe + gvRegistros.GetDataRow(i - 1).Item(8)
                Else
                    objeACD.DebeCOR = 0
                    objeACD.HaberCOR = gvRegistros.GetDataRow(i - 1).Item(8)
                    TotalHaber = TotalHaber + gvRegistros.GetDataRow(i - 1).Item(8)
                End If
                objeACD.DebeUSD = 0
                objeACD.HaberUSD = 0
                objeACD.Uc = Usuario
                objeACD.Um = Usuario
                objnAC.acAsientos(objeACM, objeACD, 1)
                tIdAsiento.Text = objeACM.IdAsiento
            Next

            BuscarCtasDC(CtaDebe, CtaHaber)
            objeACD.Cuenta = CtaDebe
            objeACD.Documento = "Asiento Automático"
            objeACD.DebeCOR = TotalHaber
            objeACD.HaberCOR = 0
            objeACD.DebeUSD = 0
            objeACD.HaberUSD = 0
            objeACD.Uc = Usuario
            objeACD.Um = Usuario
            objnAC.acAsientos(objeACM, objeACD, 1)

            objeACD.Cuenta = CtaHaber
            objeACD.Documento = "Asiento Automático"
            objeACD.DebeCOR = 0
            objeACD.HaberCOR = TotalDebe
            objeACD.DebeUSD = 0
            objeACD.HaberUSD = 0
            objeACD.Uc = Usuario
            objeACD.Um = Usuario
            objnAC.acAsientos(objeACM, objeACD, 1)
            acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con Exito, por favor verifique el No de Asiento generado y visualice el detalle en la opción correspondiente")
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub BuscarCtasDC(ByRef CtaDebe, ByRef CtaHaber)
        Dim ds As New DataSet
        ds = objnFG.Consultas("Select [Cuenta Debe],[Cuenta Haber] From cConfiguracion Where IdEmpresa = '" & IdEmpresa & "' And Id = 1", "cConfiguracion")
        CtaDebe = ds.Tables("cConfiguracion").Rows(0).Item(0)
        CtaHaber = ds.Tables("cConfiguracion").Rows(0).Item(1)
    End Sub
End Class