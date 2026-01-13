Imports System.IO
Imports Negocio
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors
Imports DevExpress

Partial Public Class xfConstanciaIRAnual
    Dim objnFG As New nFuncionesGenerales

    Private Sub xfConstanciaIRAnual_Load(sender As Object, e As EventArgs) Handles Me.Load
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        seAno.EditValue = Year(Now)
        CargarEmp()

        With Me.glueEmp.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarEmp()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select   Q1.IdEmpleado,Q1.Nombres + ' ' + Q1.Apellidos As [Nombre Completo],
                                                        Q3.Descripcion As Cargo
                                              From dhColaborador As Q1 
                                              Inner Join dhPuestos As Q3 On Q3.id_empresa = Q1.id_empresa And Q1.IdPuesto = Q3.IdPuesto
                                              Where Q1.id_empresa = {0} /*And (Q1.[Estado Empleado] = 1 Or Q1.[Estado Empleado] = 2)*/;", IdEmpresa), "Empleados")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevEmp.Columns.Clear()
            glueEmp.Properties.DataSource = ds.Tables(0)
            glueEmp.Properties.ValueMember = "IdEmpleado"
            glueEmp.Properties.DisplayMember = "Nombre Completo"
            glueEmp.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevEmp.BestFitColumns()
            glueEmp.Properties.BestFitMode = XtraEditors.Controls.BestFitMode.BestFitResizePopup
            glueEmp.Focus()
        Else
            MsgBox("No hay Colaboradores registrados, este formulario se va a cerrar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim dl As New DataSet
            Dim Texto As String = String.Empty

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(35, 35, 35, 35)

                    Dim Informe = New xrConstanciaIRAnual

                    dl = objnFG.Consultas(String.Format("Select Logo,ruc From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    ds = objnFG.Consultas(String.Format("Select * From dbo.fImprimirConstanciaIREmpleado({0},{1},{2});", IdEmpresa, glueEmp.EditValue, seAno.EditValue), "IR")

                    Texto = Informe.XrRichText1.Rtf

                    Dim Reporte As New xfReportes

                    If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If

                    Texto = Replace(Texto, "[Ano]", seAno.EditValue)
                    Texto = Replace(Texto, "[Razon Social]", RazonSocial)
                    Texto = Replace(Texto, "[RUC]", dl.Tables(0).Rows(0).Item(1))
                    Texto = Replace(Texto, "[Nombre Completo]", ds.Tables(0).Rows(0).Item(1))
                    Texto = Replace(Texto, "[Cedula]", ds.Tables(0).Rows(0).Item(4))
                    Texto = Replace(Texto, "[Sueldos]", Format(ds.Tables(0).Rows(0).Item(6), "###,###,##0.00"))
                    Texto = Replace(Texto, "[Comisiones]", Format(ds.Tables(0).Rows(0).Item(9), "###,###,##0.00"))
                    Texto = Replace(Texto, "[Horas Extras]", Format(ds.Tables(0).Rows(0).Item(8), "###,###,##0.00"))
                    Texto = Replace(Texto, "[Bonos]", Format(ds.Tables(0).Rows(0).Item(10), "###,###,##0.00"))
                    Texto = Replace(Texto, "[Vacaciones]", Format(ds.Tables(0).Rows(0).Item(7), "###,###,##0.00"))
                    Texto = Replace(Texto, "[Renta Bruta]", Format(ds.Tables(0).Rows(0).Item(6) +
                                                            ds.Tables(0).Rows(0).Item(9) +
                                                            ds.Tables(0).Rows(0).Item(8) +
                                                            ds.Tables(0).Rows(0).Item(10) +
                                                            ds.Tables(0).Rows(0).Item(7), "###,###,##0.00"))
                    Texto = Replace(Texto, "[INSS]", Format(ds.Tables(0).Rows(0).Item(11), "###,###,##0.00"))
                    Texto = Replace(Texto, "[Renta Gravable]", Format((ds.Tables(0).Rows(0).Item(6) +
                                                            ds.Tables(0).Rows(0).Item(9) +
                                                            ds.Tables(0).Rows(0).Item(8) +
                                                            ds.Tables(0).Rows(0).Item(10) +
                                                            ds.Tables(0).Rows(0).Item(7)) -
                                                            (ds.Tables(0).Rows(0).Item(11)), "###,###,##0.00"))
                    Texto = Replace(Texto, "[IR Total]", Format(ds.Tables(0).Rows(0).Item(12), "###,###,##0.00"))
                    Texto = Replace(Texto, "[IR Letras]", ds.Tables(0).Rows(0).Item(13))
                    Texto = Replace(Texto, "[Dia]", Microsoft.VisualBasic.Day(Now))
                    Texto = Replace(Texto, "[Mes]", MonthName(Microsoft.VisualBasic.Month(Now)))

                    Informe.XrRichText1.Rtf = Texto

                    Informe.Margins = Margenes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show(Me)
                Case "Detalle IR"
                    If seAno.EditValue = Year(Now) Then
                        If MsgBox("El Período que desea Imprimir no esta completo, ¿desea emitir el reporte de todas formas?", vbYesNo, "Por favor elija") = vbNo Then
                            Exit Sub
                        End If
                    End If
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(35, 35, 35, 35)

                    Dim Informe = New xrDetalleIRAnual

                    dl = objnFG.Consultas(String.Format("Select Logo,ruc From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    ds = objnFG.Consultas(String.Format("Select * From dbo.fImprimeDetalleIRAnual({0},{1},{2});", IdEmpresa, glueEmp.EditValue, seAno.EditValue), "DetalleIR")

                    Dim Reporte As New xfReportes

                    If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                        Try
                            Dim ms As New MemoryStream(Img)
                            Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                            Informe.xrpbLogo.Image = Image.FromStream(ms)
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                    Informe.DataSource = ds.Tables(0)
                    Informe.xlPeriodo.Text = String.Format("PERIODO FISCAL: ENERO - DICIEMBRE {0}", seAno.EditValue)
                    Informe.Margins = Margenes
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.Show(Me)
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueIngresos_Paint(sender As Object, e As PaintEventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
