Imports DevExpress.Utils
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfLibros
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

    Private Sub xfLibros_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarNivel()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        deFI.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim Fi As String
                    Dim Ff As String
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)


                    Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    If seNivel.Value = 0 Then
                        MsgBox("El Nivel de Desagregación no puede ser cero, verifique por favor", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    Try
                        If rgOpciones.SelectedIndex = 0 Then
                            Dim Informe As New xrBalanzaComprobacion With {.DataSource = Nothing}
                            Informe.DataSource = objnFG.Consultas(String.Format("Execute spLibroCuentasMayor {0},'{1}','{2}',{3}", IdEmpresa, Fi, Ff, seNivel.Value), "LCM")
                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Informe.Margins = Margenes
                                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                Informe.xrRazonSocial.Text = RazonSocial
                                Informe.xlPeriodoBC.Text = String.Format("Libro de Cuentas de Mayor, período del: {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                TipoReporteLibro = "Libro Mayor"
                                Informe.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                DialogodeEspera.Close()
                                Reporte.Show(Me)
                            Else
                                DialogodeEspera.Close()
                                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                            End If
                        ElseIf rgOpciones.SelectedIndex = 1 Then
                            Dim Informe As New xrBalanzaComprobacion With {.DataSource = Nothing}
                            Informe.DataSource = objnAC.ImprimirLibroMayorCA(IdEmpresa, Fi, Ff, seNivel.Value)
                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Informe.Margins = Margenes
                                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                Informe.xrRazonSocial.Text = RazonSocial
                                Informe.xlPeriodoBC.Text = String.Format("Libro de Cuentas de Mayor - Cierre Anual, período del: {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                TipoReporteLibro = "Libro Mayor CA"

                                Informe.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                DialogodeEspera.Close()

                                Reporte.Show(Me)
                            Else
                                DialogodeEspera.Close()
                                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                            End If
                        ElseIf rgOpciones.SelectedIndex = 2 Then
                            Dim Informe As New xrLibroDiario With {.DataSource = Nothing}
                            Informe.DataSource = objnAC.ImprimirLibroDiario(IdEmpresa, Fi, Ff, seNivel.Value)
                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Informe.Margins = Margenes
                                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                Informe.xrRazonSocial.Text = RazonSocial
                                Informe.xlPeriodoBC.Text = String.Format("Libro de Diario, período del: {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                Informe.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                DialogodeEspera.Close()
                                Reporte.Show(Me)
                            Else
                                DialogodeEspera.Close()
                                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                            End If
                        ElseIf rgOpciones.SelectedIndex = 3 Then
                            Dim Informe As New xrLibroDiario With {.DataSource = Nothing}
                            Informe.DataSource = objnAC.ImprimirLibroDiarioCA(IdEmpresa, Fi, Ff, seNivel.Value)
                            If Informe.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Informe.Margins = Margenes
                                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                                Informe.xrRazonSocial.Text = RazonSocial
                                Informe.xlPeriodoBC.Text = String.Format("Libro de Diario - Cierre Anual, período del: {0} al {1}", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                                Informe.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                DialogodeEspera.Close()
                                Reporte.Show(Me)
                            Else
                                DialogodeEspera.Close()
                                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
