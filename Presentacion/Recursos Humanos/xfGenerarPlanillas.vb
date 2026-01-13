Imports System.ComponentModel
Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.Parameters
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors
Imports System.Drawing.Printing

Public Class xfGenerarPlanillas
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegNH As New N_NominaHistorico
    Dim objEntNH As New E_Planillas
    Dim objnConta As New nAsientos

    Private Sub CargarNominas()
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   IdNomina,
                                                        Descripcion,
                                                        [No Patronal],
                                                        [Planillas Generadas] 
                                               From dhNominas 
                                               Where Activa = 1 And id_empresa = {0}", IdEmpresa), "Nominas")
        gluevNomina.Columns.Clear()
        glueNomina.Properties.DataSource = ds.Tables(0)
        glueNomina.Properties.ValueMember = "IdNomina"
        glueNomina.Properties.DisplayMember = "Descripcion"
        glueNomina.Properties.PopupFormSize = New Size(550, 200)
        glueNomina.Properties.View.OptionsView.ColumnAutoWidth = False
        gluevNomina.BestFitColumns()
    End Sub

    Private Sub xfGenerarPlanillas_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            CargarNominas()

            With Me.glueNomina.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarPlanillasGeneradas()
        Dim ds As New DataSet
        Dim Fi As String
        Dim Ff As String

        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)

        Fi = Year(deFI.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFI.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFI.EditValue).ToString.PadLeft(2, "0")
        Ff = Year(deFF.EditValue).ToString.PadLeft(4, "0") & "/" & Month(deFF.EditValue).ToString.PadLeft(2, "0") & "/" & Microsoft.VisualBasic.Day(deFF.EditValue).ToString.PadLeft(2, "0")

        ds = objNegFG.Consultas(String.Format(" Select * 
                                                From dhPlanillas 
                                                Where IdNomina = {0} And id_empresa = {1} And
                                                [Fecha Inicio] Between '{2}' And '{3}'
                                                Order by IdPlanilla",
                                              gluevNomina.GetFocusedRowCellValue("IdNomina"),
                                              IdEmpresa,
                                              Fi,
                                              Ff), "Planillas")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub CargarNominaNeto(IdN As Integer, IdP As Integer)
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   Q1.IdNomina,
                                                        Q1.IdPlanilla,
                                                        Q1.IdEmpleado,
                                                        Q2.[Nombre Completo],
                                                        Q1.IdNomina,
                                                        Q1.IdPlanilla,
                                                        Q1.[Dias Trabajados],
                                                        Q1.[Salario Mensual],
                                              Q1.[Total Devengado],Q1.[Total Deducido],Q1.[Neto a Pagar] From dhPlanillasxColaborador As Q1
                                              Inner Join dhColaborador As Q2 On Q1.IdEmpleado = Q2.IdEmpleado And Q1.id_empresa = Q2.id_empresa
                                              Where Q1.IdNomina = {0} And Q1.IdPlanilla = {1} And Q1.id_empresa = {2}",
                                              IdN, IdP, IdEmpresa), "CNN")
        gvNN.Columns.Clear()
        gcNN.DataSource = ds.Tables(0)
        gvNN.OptionsView.ColumnAutoWidth = False
        gvNN.BestFitColumns()
        gvNN.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast
    End Sub

    Private Sub CargarNNI(IdN As Integer, IdP As Integer)
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select   Q1.IdNomina,
                                                        Q1.IdPlanilla,
                                                        Q1.IdEmpleado,
                                                        Q3.[Nombre Completo],
                                                        Q1.IdIngreso,
                                                        Q2.Descripcion As Ingreso,
                                                        Q1.Cantidad,Q1.Total 
                                              From dhPlanillasxColaboradorIngresos As Q1 
                                              Inner Join dhIngresos As Q2 On 
                                                Q1.IdIngreso = Q2.IdIngreso And 
                                                Q2.id_empresa = {2}
                                              Inner Join dhColaborador As Q3 On 
                                                Q1.IdEmpleado = Q3.IdEmpleado And 
                                                Q3.id_empresa = {2} 
                                              Where Q1.IdPlanilla = {0} And Q1.IdNomina = {1} And 
                                              Q1.id_empresa = {2} 
                                              Order By Q1.IdNomina,Q1.IdPlanilla,Q1.IdEmpleado,Q1.IdIngreso",
                                              IdP, IdN, IdEmpresa), "CNNI")
        gvNNI.Columns.Clear()
        gcNNI.DataSource = ds.Tables(0)
        gvNNI.OptionsView.ColumnAutoWidth = False
        gvNNI.BestFitColumns()
        gvNNI.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast
    End Sub

    Private Sub CargarNND(IdN As Integer, IdP As Integer)
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Q1.IdNomina,Q1.IdPlanilla,Q1.IdEmpleado,Q3.[Nombre Completo],Q1.IdDeduccion,Q2.Descripcion As Deduccion,Q1.Cantidad,Q1.Total " &
                                              "From dhPlanillasxColaboradorDeducciones As Q1 Inner Join dhDeducciones As Q2 On Q1.IdDeduccion = Q2.IdDeduccion " &
                                              "And Q2.id_empresa = {2} Inner Join dhColaborador As Q3 On Q1.IdEmpleado = Q3.IdEmpleado And Q3.id_empresa = {2} " &
                                              "Where Q1.IdPlanilla = {0} And Q1.IdNomina = {1} And Q1.id_empresa = {2} Order By " &
                                              "Q1.IdNomina, Q1.IdPlanilla, Q1.IdEmpleado, Q1.IdDeduccion",
                                              IdP, IdN, IdEmpresa), "CNNE")
        gvNND.Columns.Clear()
        gcNND.DataSource = ds.Tables(0)
        gvNND.OptionsView.ColumnAutoWidth = False
        gvNND.BestFitColumns()
        gvNND.OptionsView.BestFitMode = DevExpress.XtraGrid.Views.Grid.GridBestFitMode.Fast
    End Sub

    Private Sub sbCalcularPlanilla_Click(sender As Object, e As EventArgs)
        If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
            Try
                objNegFG.EjecutarComando(String.Format("Execute spCalcularPlanilla {0}, {1},'{2}'", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), Usuario))
                CargarPlanillasGeneradas()
                ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
                MsgBox("Operación Realizada con Exito, la nómina ha sido calculada")
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub sbAprobar_Click(sender As Object, e As EventArgs)
        If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
            Try
                objNegFG.EjecutarComando(String.Format("Execute spAprobarNomina {0},{1},{2},'{3}','{4}'", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("No"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), Microsoft.VisualBasic.Right(gvDatos.GetFocusedRowCellValue("Fecha Fin"), 4) & Mid(gvDatos.GetFocusedRowCellValue("Fecha Fin"), 4, 2), Usuario))
                'CargarNominas()
                CargarPlanillasGeneradas()
                MsgBox("Operación Realizada con Exito, la nómina ha sido aprobada")
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub sbPagar_Click(sender As Object, e As EventArgs)
        If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
            Try
                objNegFG.EjecutarComando(String.Format("Execute spPagarNomina {0},{1}", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")))
                'CargarNominas()
                CargarPlanillasGeneradas()
                MsgBox("Operación Realizada con Exito, la nómina ha sido Pagada")
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrNominaPago  'xrPlanillaPago

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla")
            DialogodeEspera.Close()
            Exit Sub
        End If
        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("Select IdNomina,IdPlanilla,Comprobante,[Fecha Inicio],[Fecha Fin],[Dias Trabajados],[Nombre Nomina],Descripcion,IdEmpleado,[Nombre Completo],[No Cedula],IdPuesto,Cargo,Ubicacion,[Salario Diario],[Dias Pagados],[Total Ingresos],[Total Egresos],[Neto a Pagar],IdDepartamento,Departamento,[Salario Mensual] From vPlanillaPago Where IdNomina = {0} And IdPlanilla = {1} And Q1.id_empresa = {2} Order By IdNomina,IdPlanilla,Comprobante,IdPuesto,IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VistaPlanillas")

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            If Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha Inicio")) = 26 Then
                Informe.XrLabel43.Text = String.Format("01/{0}/{1}", Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "0000"))
                Informe.XrLabel45.Text = String.Format("15/{0}/{1}", Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "0000"))
            ElseIf Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha Inicio")) = 11 Then
                Informe.XrLabel43.Text = String.Format("16/{0}/{1}", Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "0000"))
                Informe.XrLabel45.Text = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "0000"))
            End If
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub sbRecibos_Click(sender As Object, e As EventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim InformeM As New xrReciboPago   'xrPlanillaPago
        Dim InformeI As New xrIngresos
        Dim InformeD As New xrDeducciones
        Dim Rotulo As String = String.Format("{0}, Periodo: {1}/{2}", gvDatos.GetFocusedRowCellValue("Nombre Nomina"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "0000"))

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla")
            DialogodeEspera.Close()
            Exit Sub
        End If

        InformeM.DataSource = Nothing
        InformeI.DataSource = Nothing
        InformeD.DataSource = Nothing
        InformeI.DataSource = objNegFG.Consultas(String.Format("Select * From vDetalleIngresos Where IdNomina = {0} And IdPlanilla = {1} and id_empresa = {2} Order By IdNomina,IdPlanilla,Comprobante", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDI")
        InformeD.DataSource = objNegFG.Consultas(String.Format("Select * From vDetalleDeducciones Where IdNomina = {0} And IdPlanilla = {1} and id_empresa = {2}  Order By IdNomina,IdPlanilla,Comprobante", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDE")
        InformeM.DataSource = objNegFG.Consultas(String.Format("Select * From vPlanillaPago Where IdNomina = {0} And IdPlanilla = {1} and id_empresa = {2}  Order By IdNomina,IdPlanilla,Comprobante,IdPuesto,IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDP")
        InformeM.XrSubreport1.ReportSource = InformeI
        InformeM.XrSubreport3.ReportSource = InformeI
        InformeM.XrSubreport2.ReportSource = InformeD
        InformeM.XrSubreport4.ReportSource = InformeD

        If InformeM.RowCount > 0 Then
            Dim Reporte As New xfReportes
            InformeM.Margins = Margenes
            InformeM.xRotulo1.Text = Rotulo
            InformeM.xrRotulo2.Text = Rotulo
            Reporte.PrintControl1.PrintingSystem = InformeM.PrintingSystem
            InformeM.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub

    Private Sub sbAnexos_Click(sender As Object, e As EventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrAnexoNomina 'xrPlanillaPago

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla")
            DialogodeEspera.Close()
            Exit Sub
        End If

        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vNominaxUbicacion Where IdNomina = {0} And IdPlanilla = {1} and id_empresa = {2} Order By IdNomina,IdPlanilla,Comprobante", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDNN")

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub

    Private Sub sbRegeneraPlanilla_Click(sender As Object, e As EventArgs)
        Dim Id As Integer = gvDatos.GetFocusedRowCellValue("No")
        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Then
            MsgBox("Para Re-Generar una planilla es necesario que esta exista o por favor asegurese de seleccionar la indicada", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Exit Sub
        End If
        objEntNH.IdNomina = gvDatos.GetFocusedRowCellValue("IdNomina") 'gluevNomina.GetFocusedRowCellValue("IdNomina")
        objEntNH.IdPlanilla = gvDatos.GetFocusedRowCellValue("IdPlanilla") 'gluevNomina.GetFocusedRowCellValue("IdPlanilla")
        objEntNH.NombreNomina = gvDatos.GetFocusedRowCellValue("Nombre Nomina") 'NombrePlanilla
        objEntNH.FechaInicio = Nothing
        objEntNH.FechaFin = Nothing
        objEntNH.TipoCambio = 0
        objEntNH.DiasAPagar = gvDatos.GetFocusedRowCellValue("DiasAPagar")
        objEntNH.CtaContablePago = ""
        objEntNH.Contabilizada = 0
        objEntNH.AsientoContable = ""
        objEntNH.Concepto = ""
        objEntNH.Aprobada = 0
        objEntNH.AprobadaPor = ""
        objEntNH.FechaAprobacion = "1900/01/01"
        objEntNH.Uc = Usuario
        objEntNH.Um = Usuario

        Try
            objNegNH.cNominaHistorico(objEntNH, Id)
            MsgBox("Operación Realizada con Éxito", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
            CargarPlanillasGeneradas()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbPlanillaBanco_Click(sender As Object, e As EventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrPlanillaBancos  'xrPlanillaPago

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla", vbOKOnly, "Advertencia")
            DialogodeEspera.Close()
            Exit Sub
        End If

        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vPlanillaBancos Where IdNomina = {0} And IdPlanilla = {1} " &
                                                              "And id_empresa = {2} Order By IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDPB")

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub tiGenerar_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs)

    End Sub

    Private Sub tiRegenerar_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiRegenerar.ItemClick
        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Then
            MsgBox("Para Re-Generar una Planilla es necesario que esta exista o por favor asegurese de seleccionar la indicada", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Exit Sub
        ElseIf gvDatos.GetFocusedRowCellValue("Aprobada") Then
            MsgBox("No se puede Re-Generar una Planilla que ya se encuentra Aprobada", vbOKOnly, "Advertencia")
            Exit Sub
        ElseIf gvDatos.GetFocusedRowCellValue("Pagada") Then
            MsgBox("No se puede Re-Generar una Planilla que ya se encuentra Pagada", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        Try
            If MsgBox("¿Esta seguro que desea recalcular la Planilla?, 
                        si es asi recuerde que los Colaboradores excluídos también serán restablecidos, 
                        por lo tanto deberá volver a excluirlos", vbYesNo, "Por favor elija su opción") = vbNo Then
                Exit Sub
            End If
            objEntNH.IdEmpresa = IdEmpresa
            objEntNH.IdNomina = gvDatos.GetFocusedRowCellValue("IdNomina") 'gluevNomina.GetFocusedRowCellValue("IdNomina")
            objEntNH.IdPlanilla = gvDatos.GetFocusedRowCellValue("IdPlanilla") 'gluevNomina.GetFocusedRowCellValue("IdPlanilla")
            objEntNH.NombreNomina = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Nombre Nomina")), "", gvDatos.GetFocusedRowCellValue("Nombre Nomina")) 'NombrePlanilla
            objEntNH.FechaInicio = Nothing
            objEntNH.FechaFin = Nothing
            objEntNH.TipoCambio = gvDatos.GetFocusedRowCellValue("Tipo Cambio")
            objEntNH.DiasAPagar = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("DiasAPagar")), 0, gvDatos.GetFocusedRowCellValue("DiasAPagar"))
            objEntNH.CtaContablePago = ""
            objEntNH.Contabilizada = 0
            objEntNH.AsientoContable = ""
            objEntNH.Concepto = ""
            objEntNH.Aprobada = 0
            objEntNH.AprobadaPor = ""
            objEntNH.FechaAprobacion = "1900/01/01"
            objEntNH.Uc = Usuario
            objEntNH.Um = Usuario

            objNegNH.cNominaHistorico(objEntNH, gvDatos.GetFocusedRowCellValue("IdPlanilla"))
            MsgBox("Operación Realizada con Éxito", MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
            CargarPlanillasGeneradas()
            ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
            gvDatos.MoveLast()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tiCalcular_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiCalcular.ItemClick
        If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
            Try
                If gvDatos.GetFocusedRowCellValue("Aprobada") Then
                    MsgBox("La Planilla no se puede Calcular o Actualizar porque se encuentra Aprobada, por favor verifique", vbOKOnly, "Advertencia")
                    gvDatos.MoveLast()
                    Exit Sub
                ElseIf gvDatos.GetFocusedRowCellValue("Pagada") Then
                    MsgBox("La Planilla no se puede Calcular o Actualizar porque se encuentra Pagada, por favor verifique", vbOKOnly, "Advertencia")
                    gvDatos.MoveLast()
                    Exit Sub
                Else
                    objNegFG.EjecutarComando(String.Format("Execute spCalcularPlanilla {0},{1},{2},'{3}'", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), Usuario))
                    MsgBox("Operación Realizada con Exito, la nómina ha sido calculada")
                    ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
                    gvDatos.MoveLast()
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub tiPagar_ItemClick(sender As Object, e As DevExpress.XtraEditors.TileItemEventArgs) Handles tiPagar.ItemClick
        Dim dsm As New DataSet

        'If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), Month(gvDatos.GetFocusedRowCellValue("Fecha Fin"))) Then
        '    MsgBox("No se puede pagar esta Planilla porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
        '    Exit Sub
        'End If
        If gvDatos.GetFocusedRowCellValue("Aprobada") Then
            If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")) Then
                If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
                    Try
                        objNegFG.EjecutarComando(String.Format("IF NOT EXISTS(
                                                                    Select  IdPlanilla
                                                                    From dhPlanillasxColaboradorExcluidos
                                                                    Where id_empresa = {0} And
                                                                    IdNomina = {1} And
                                                                    IdPlanilla = {2}
                                                                )
                                                                BEGIN
                                                                    INSERT INTO dhPlanillasxColaboradorExcluidos
                                                                    (
	                                                                    id_empresa,
	                                                                    IdNomina,
	                                                                    IdPlanilla,
	                                                                    IdEmpleado,
	                                                                    [Nombre Completo],
	                                                                    Cargo,
                                                                        [Neto a Recibir],
                                                                        [Neto a Pagar],
	                                                                    Excluido,
	                                                                    uc,
	                                                                    um,
	                                                                    fc,
	                                                                    fm
                                                                    )
                                                                    SELECT
	                                                                    dpc.id_empresa,
	                                                                    dpc.IdNomina,
	                                                                    dpc.IdPlanilla,
	                                                                    dpc.IdEmpleado,
	                                                                    dc.[Nombre Completo],
	                                                                    dp.Descripcion,
                                                                        dpc.[Neto a Pagar],
                                                                        dpc.[Neto a Pagar],
	                                                                    0,
	                                                                    dpc.uc,
	                                                                    NULL,
	                                                                    GETDATE(),
	                                                                    NULL	
                                                                    FROM dhPlanillasxColaborador AS dpc
                                                                    INNER JOIN dhColaborador AS dc ON 
	                                                                    dc.id_empresa = dpc.id_empresa AND 
	                                                                    dc.IdNomina = dpc.IdNomina AND 
	                                                                    dc.IdEmpleado = dpc.IdEmpleado
                                                                    INNER JOIN dhPuestos AS dp ON 
	                                                                    dp.id_empresa = dc.id_empresa AND 
	                                                                    dp.IdPuesto = dc.IdPuesto
                                                                    WHERE dpc.id_empresa = {0} AND
                                                                    dpc.IdNomina = {1} AND
                                                                    dpc.IdPlanilla = {2} AND 
                                                                    (dpc.Pagado = 0 Or dpc.Pagado Is Null)
                                                                END;", IdEmpresa,
                                                                        gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                                        gvDatos.GetFocusedRowCellValue("IdPlanilla")))
                        Dim fPago As New xfSelectBancoPagoPlanilla

                        dsm = objNegFG.Consultas(String.Format("SELECT	ctc.ValorOficial
                                                            FROM cTasaCambio AS ctc
                                                            WHERE ctc.Fecha = EOMONTH('{0}')", Format(gvDatos.GetFocusedRowCellValue("Fecha Fin"), "yyyy/MM/dd")), "TCFM")
                        If dsm.Tables(0).Rows.Count = 0 Then
                            fPago.tasaCambioFM = 0.0000
                        Else
                            fPago.tasaCambioFM = dsm.Tables(0).Rows(0).Item(0)
                        End If

                        fPago.teIdNomina.EditValue = gvDatos.GetFocusedRowCellValue("IdNomina")
                        fPago.teIdPlanilla.EditValue = gvDatos.GetFocusedRowCellValue("IdPlanilla")
                        fPago.deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Fin")
                        fPago.deFecha.Properties.ReadOnly = True
                        fPago.Show()

                        CargarPlanillasGeneradas()
                        ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
                        gvDatos.MoveLast()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        gvDatos.MoveLast()
                    End Try
                End If
            Else
                MsgBox("La Planilla no ha sido Calculada, no se puede Aprobar así", vbInformation + vbOKOnly, "Advertencia")
            End If
        Else
            MsgBox("No se puede marcar como Pagada la Planilla pues no esta Aprobada, por favor verifique", vbInformation + vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub tiRecibos_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiRecibos.ItemClick
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Margins(50, 50, 50, 50)
        Dim InformeM As New xrRecibosxColaborador 'xrRecibosdePago
        Dim InformeD As New xrDetallePrestamosxPlanilla
        Dim ds As New DataSet
        Dim fp As String
        Dim fi As String
        Dim ff As String

        fp = String.Format("{0}/{1}/{2}", Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "0000"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"), Format(Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"))
        fi = String.Format("{0}/{1}/{2}", Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Inicio")), "0000"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Inicio")), "00"), Format(Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha Inicio")), "00"))
        ff = String.Format("{0}/{1}/{2}", Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "0000"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "00"), Format(Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha Fin")), "00"))

        Dim Rotulo As String = String.Format("{0}, Periodo: {1}/{2}", gvDatos.GetFocusedRowCellValue("Nombre Nomina"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "0000"))

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla", vbOKOnly, "Advertencia")
            DialogodeEspera.Close()
            Exit Sub
        End If

        InformeM.DataSource = Nothing
        'InformeM.DataSource = objNegFG.Consultas(String.Format("Select * From fImprimirRecibosPlanillas({0},{1},{2})",
        'IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"),
        'gvDatos.GetFocusedRowCellValue("IdPlanilla")), "VDPP")

        ds = objNegFG.Consultas(String.Format("Select ValorOficial From cTasaCambio Where Fecha = '{0}'", fp), "TC")

        InformeM.DataSource = objNegFG.Consultas(String.Format("Select * From dbo.fImprimirRecibosPlanilla({0},{1},{2})",
                                                               IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                               gvDatos.GetFocusedRowCellValue("IdPlanilla")), "VDPP")
        InformeD.DataSource = objNegFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirDatosPrestamosxPlanilla({0},{1},'{2}','{3}',1,5) Order By IdEmpleado", IdEmpresa, ds.Tables(0).Rows(0).Item(0),
                                                               fi, ff), "DPPP")

        'CrearSubReport(InformeM, "C$")
        'CrearSubReport(InformeM, "USD$")

        If InformeM.RowCount > 0 Then
            Dim Reporte As New xfReportes
            InformeM.xrPeriodo.Text = Rotulo
            InformeM.xrRS.Text = RazonSocial
            InformeM.Margins = Margenes
            InformeM.xrDetallePrestamos.ReportSource = InformeD
            Reporte.PrintControl1.PrintingSystem = InformeM.PrintingSystem
            InformeM.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
        End If

        'Private Sub sbRecibos_Click(sender As Object, e As EventArgs) Handles sbRecibos.Click
        'Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        'Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        'Dim InformeP As New xrComprobantePago
        'Dim InformeM1 As New xrReciboPago   'xrPlanillaPago
        'Dim InformeM2 As New xrReciboPago
        'Dim InformeI As New xrIngresos
        'Dim InformeD As New xrDeducciones
        'Dim Rotulo As String = String.Format("{0}, Periodo: {1}/{2}", gvDatos.GetFocusedRowCellValue("Nombre Nomina"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "00"), Format(Year(gvDatos.GetFocusedRowCellValue("Fecha Pago")), "0000"))

        'If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("Numero") Is Nothing Then
        '    acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla")
        '    DialogodeEspera.Close()
        '    Exit Sub
        'End If

        'InformeM1.DataSource = Nothing
        'InformeM2.DataSource = Nothing
        'InformeI.DataSource = Nothing
        'InformeD.DataSource = Nothing
        'InformeI.DataSource = objNegFG.Consultas(String.Format("Select * From vDetalleIngresos Where IdNomina = {0} And Numero = {1} And No = {2} Order By IdNomina,Numero,No,Comprobante", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("Numero"), gvDatos.GetFocusedRowCellValue("No")))
        'InformeD.DataSource = objNegFG.Consultas(String.Format("Select * From vDetalleDeducciones Where IdNomina = {0} And Numero = {1} And No = {2} Order By IdNomina,Numero,No,Comprobante", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("Numero"), gvDatos.GetFocusedRowCellValue("No")))
        'InformeM1.DataSource = objNegFG.Consultas(String.Format("Select * From vPlanillaPago Where IdNomina = {0} And Numero = {1} And No = {2} And (Comprobante % 2 = 0) Order By IdNomina,Numero,Comprobante,IdPuesto,IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("Numero"), gvDatos.GetFocusedRowCellValue("No")))
        'InformeM2.DataSource = objNegFG.Consultas(String.Format("Select * From vPlanillaPago Where IdNomina = {0} And Numero = {1} And No = {2} And (Comprobante % 2 != 0) Order By IdNomina,Numero,Comprobante,IdPuesto,IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("Numero"), gvDatos.GetFocusedRowCellValue("No")))
        'InformeP.XrSubreport1.ReportSource = InformeM1
        'InformeP.XrSubreport2.ReportSource = InformeM2
        'InformeM1.XrSubreport1.ReportSource = InformeI
        'InformeM1.XrSubreport2.ReportSource = InformeD
        'InformeM2.XrSubreport1.ReportSource = InformeI
        'InformeM2.XrSubreport2.ReportSource = InformeD

        'If InformeM1.RowCount > 0 Or InformeM2.RowCount > 0 Then
        '    Dim Reporte As New xfReportes
        '    InformeP.Margins = Margenes
        '    InformeM1.xRotulo1.Text = Rotulo
        '    InformeM2.xRotulo1.Text = Rotulo
        '    'InformeM.xrRotulo2.Text = Rotulo
        '    Reporte.PrintControl1.PrintingSystem = InformeP.PrintingSystem
        '    InformeP.CreateDocument()
        '    Reporte.WindowState = FormWindowState.Maximized
        '    DialogodeEspera.Close()
        '    Reporte.ShowDialog()
        'Else
        '    DialogodeEspera.Close()
        '    acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        'End If
        'End Sub
    End Sub

    Private Sub CrearSubReport(ByRef Informe As XtraReport, ByVal Moneda As String)
        'Create a Subreport
        Dim subreport As New XRSubreport()
        Dim gfBand As GroupFooterBand = TryCast(Informe.Bands(BandKind.GroupFooter), GroupFooterBand)
        gfBand.Controls.Add(subreport)

        If Moneda = "C$" Then
            subreport.LocationF = New PointF(0, 35)
        Else
            subreport.LocationF = New PointF(0, 70)
        End If
        subreport.WidthF = Informe.PageWidth - Informe.Margins.Right - Informe.Margins.Left

        'Create a detail Report
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format(IIf(Moneda = "C$", "EXECUTE [spReporteSaldoPrestamoDinamico] {0}",
                                                  "EXECUTE [spReporteSaldoPrestamoDinamicoDolares] {0}"), IdEmpresa), "SaldoPrestamos")
        Dim detailReport As New XtraReport() With {.DataSource = ds}
        InitStyles(detailReport)

        subreport.ReportSource = detailReport
        'Create bands
        'CreateReportHeader(detailReport, "Orders", Color.Gold, 16)

        Dim header As New ReportHeaderBand()
        detailReport.Bands.Add(header)
        header.HeightF = 0

        'Dim label As New XRLabel()
        'header.Controls.Add(label)

        'label.BackColor = labelColor
        'Label.Font = New Font("Arial", 8, FontStyle.Bold)
        'label.Text = caption
        'label.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        'label.LocationF = New PointF(0, 0)

        Dim rep As XtraReport = detailReport.RootReport
        'Label.WidthF = rep.PageWidth - rep.Margins.Right - rep.Margins.Left

        Dim detail As New DetailBand()
        detailReport.Bands.Add(detail)
        detail.HeightF = 0

        ' Creating Header and Detail Tables
        Dim headerTable As New XRTable()
        detailReport.Bands(BandKind.ReportHeader).Controls.Add(headerTable)

        Dim detailTable As New XRTable()
        detail.Controls.Add(detailTable)

        detailTable.BeginInit()
        headerTable.BeginInit()

        Dim headerRow As New XRTableRow()
        headerTable.Rows.Add(headerRow)

        Dim detailRow As New XRTableRow()
        detailTable.Rows.Add(detailRow)

        Dim colCount As Integer = ds.Tables(0).Columns.Count 'templateTable.Columns.Count
        Dim rootReport As XtraReport = detailReport.RootReport
        Dim pageWidth As Integer = (rootReport.PageWidth - (rootReport.Margins.Left + rootReport.Margins.Right))
        Dim colWidth As Single = pageWidth \ colCount
        'Creating an XRTableCell for each column in the corresponding DataTable
        For i As Integer = 0 To colCount - 1
            Dim headerCell As New XRTableCell()
            headerRow.Cells.Add(headerCell)
            'headerCell.WidthF = colWidth
            'headerCell.Text = templateTable.Columns(i).Caption
            headerCell.Borders = DevExpress.XtraPrinting.BorderSide.All
            headerCell.ForeColor = Color.Navy

            Dim detailCell As New XRTableCell()
            detailRow.Cells.Add(detailCell)
            detailCell.Font = New Font("Arial", 8.0, FontStyle.Bold, GraphicsUnit.Pixel)
            detailCell.ForeColor = Color.Navy
            detailCell.WidthF = colWidth
            Select Case ds.Tables(0).Columns(i).DataType.ToString
                Case "System.Int32"
                    headerCell.WidthF = 160
                    headerCell.Text = ds.Tables(0).Columns(i).Caption
                    headerCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    headerCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                    detailCell.WidthF = 160
                    detailCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    detailCell.TextFormatString = "{0:n0}"
                    detailCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                Case "System.String"
                    headerCell.WidthF = 160
                    headerCell.Text = ds.Tables(0).Columns(i).Caption
                    headerCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
                    headerCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                    detailCell.WidthF = 160
                    detailCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    detailCell.TextFormatString = "{0:n2}"
                    detailCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                Case "Datetime"
                Case "System.Decimal"
                    headerCell.WidthF = 200
                    headerCell.Text = ds.Tables(0).Columns(i).Caption
                    headerCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    headerCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
                    detailCell.WidthF = 200
                    detailCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                    detailCell.TextFormatString = "{0:n2}"
                    detailCell.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 96.0F)
            End Select
            'detailCell.WidthF = colWidth


            Dim actualDM As String = String.Empty
            'If dataMember = String.Empty Then
            'actualDM = ds.Tables(0).Columns(i).Caption
            'Else
            actualDM = String.Format("{0}", ds.Tables(0).Columns(i).Caption.ToString)
            'End If
            detailCell.DataBindings.Add("Text", ds.Tables(0), actualDM)
            detailCell.Borders = DevExpress.XtraPrinting.BorderSide.All
        Next i

        headerTable.EndInit()
        detailTable.EndInit()

        headerTable.LocationF = New PointF(0, detailReport.Bands(BandKind.ReportHeader).HeightF)
        headerTable.WidthF = pageWidth
        headerTable.Font = New Font("Arial", 8, FontStyle.Bold, GraphicsUnit.Pixel)

        detailTable.LocationF = New PointF(0, 0)
        detailTable.WidthF = pageWidth
        detailTable.BackColor = BackColor
        'Applying styles if necessary
        'If useStyles Then
        detailTable.EvenStyleName = "EvenStyle"
        detailTable.OddStyleName = "OddStyle"
        'End If

        'Add a parameter for filtering
        Dim param As New Parameter() With {.Name = "IdEmpleado", .Type = GetType(String), .Visible = False, .Value = String.Empty}

        detailReport.Parameters.Add(param)
        detailReport.FilterString = "[IdEmpleado]==?IdEmpleado"

        'Handle the Subreport.BeforePrint event for filtering details dynamically
        AddHandler subreport.BeforePrint, AddressOf subreport_BeforePrint
    End Sub

    Private Sub subreport_BeforePrint(ByVal sender As Object, ByVal e As CancelEventArgs)
        Dim subreport As XRSubreport = TryCast(sender, XRSubreport)
        Dim mainReport As XtraReport = TryCast(subreport.Report, XtraReport)

        'Obtain the current CustomerID value for filtering the detail report
        Dim currentCustID As Integer = Val(mainReport.GetCurrentColumnValue("IdEmpleado"))
        subreport.ReportSource.Parameters("IdEmpleado").Value = currentCustID
    End Sub

    Public Shared Sub InitStyles(ByVal rep As XtraReportBase)
        ' Create different odd and even styles
        Dim oddStyle As New XRControlStyle()
        Dim evenStyle As New XRControlStyle()

        ' Specify the odd style appearance
        oddStyle.BackColor = Color.LightBlue
        oddStyle.StyleUsing.UseBackColor = True
        oddStyle.StyleUsing.UseBorders = False
        oddStyle.Name = "OddStyle"

        ' Specify the even style appearance
        evenStyle.BackColor = Color.Transparent 'Color.LightPink
        evenStyle.StyleUsing.UseBackColor = True
        evenStyle.StyleUsing.UseBorders = False
        evenStyle.Name = "EvenStyle"

        ' Add styles to report's style sheet
        rep.RootReport.StyleSheet.AddRange(New XRControlStyle() {oddStyle, evenStyle})
    End Sub

    Private Sub tiImprimirBanco_ItemClick(sender As Object, e As TileItemEventArgs)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrPlanillaBancos  'xrPlanillaPago

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimirla", vbOKOnly, "Advertencia")
            DialogodeEspera.Close()
            Exit Sub
        End If

        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("Select * From vPlanillaBancos Where IdNomina = {0} And IdPlanilla = {1} and id_empresa = {2}  Order By IdEmpleado", gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdEmpresa), "VDPBC")

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub glueNomina_EditValueChanged(sender As Object, e As EventArgs) Handles glueNomina.EditValueChanged
        CargarPlanillasGeneradas()
    End Sub

    Private Sub glueNomina_QueryPopUp(sender As Object, e As CancelEventArgs) Handles glueNomina.QueryPopUp
        gluevNomina.Columns.Item("IdNomina").Width = 80
        gluevNomina.Columns.Item("Descripcion").Width = 200
        gluevNomina.Columns.Item("No Patronal").Width = 120
        gluevNomina.Columns.Item("Planillas Generadas").Width = 100
    End Sub

    Private Sub tiGenerarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiGenerarPlanilla.ItemClick
        Dim ds As New DataSet
        Dim dt As New DataSet

        Dim msg As String = ""

        If PermisoAdministrador = False Then
            MsgBox("Para crear Planilla necesita permisos de administrador", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        If glueNomina.EditValue = Nothing Or glueNomina.EditValue = -1 Then
            MsgBox("Debe elegir la nómina padre para poder generar una nueva planilla, por favor verifique", MsgBoxStyle.OkOnly, "Advertencia")
            Exit Sub
        End If
        If MsgBox("Seleccione (SI), si desea generar el período de la planilla desde la configuración de la Nómina o seleccione (NO) para generarla desde la última planilla", vbYesNo, "Por favor elija Si o No para continuar") = vbYes Then
            ds = objNegFG.Consultas(String.Format("Select * From dbo.fCalculaPeriodoPlanilla({0},{1},1)", IdEmpresa, glueNomina.EditValue), "BuscaPeriodo")
        Else
            ds = objNegFG.Consultas(String.Format("Select * From dbo.fCalculaPeriodoPlanilla({0},{1},0)", IdEmpresa, glueNomina.EditValue), "BuscaPeriodo")
        End If

        dt = objNegFG.Consultas(String.Format("Select Coalesce(ValorOficial,0) From cTasaCambio Where Fecha = '{0}'", Format(ds.Tables(0).Rows(0).Item(2), "yyyy/MM/dd")), "F")

        'ds = objNegFG.Consultas(String.Format("Select * From dbo.fCalculaPeriodoPlanilla({0},{1})", IdEmpresa, glueNomina.EditValue), "BuscaPeriodo")
        msg = "La Planilla a Generar corresponde al período del: " & ds.Tables(0).Rows(0).Item(0) &
            " al: " & ds.Tables(0).Rows(0).Item(1) & " - pago el: " & ds.Tables(0).Rows(0).Item(2) &
            ", ¿Esta de acuerdo en Continuar?"

        If MsgBox(msg, vbYesNo, "Por favor elija su respuesta") = vbYes Then
            objEntNH.IdEmpresa = IdEmpresa
            objEntNH.IdNomina = gluevNomina.GetFocusedRowCellValue("IdNomina")
            objEntNH.IdPlanilla = 0
            objEntNH.NombreNomina = ""
            objEntNH.FechaInicio = Nothing
            objEntNH.FechaFin = Nothing
            objEntNH.TipoCambio = dt.Tables(0).Rows(0).Item(0)
            objEntNH.DiasAPagar = 0
            objEntNH.CtaContablePago = ""
            objEntNH.Contabilizada = 0
            objEntNH.AsientoContable = ""
            objEntNH.Concepto = ""
            objEntNH.Aprobada = 0
            objEntNH.AprobadaPor = ""
            objEntNH.FechaAprobacion = "1900/01/01"
            objEntNH.Uc = Usuario
            objEntNH.Um = Usuario
            objEntNH.FechaInicial = Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
            objEntNH.FechaFinal = Format(ds.Tables(0).Rows(0).Item(1), "yyyy/MM/dd")
            objEntNH.FechaPago = Format(ds.Tables(0).Rows(0).Item(2), "yyyy/MM/dd")
            objEntNH.TipoNomina = ds.Tables(0).Rows(0).Item(3)
            objEntNH.DiasNomina = ds.Tables(0).Rows(0).Item(4)

            Try
                objNegNH.abNominaHistorico(objEntNH)
                MsgBox("Operación Realizada con Éxito - Id Planilla: " & objEntNH.IdPlanilla, MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                CargarPlanillasGeneradas()
                ActualizarDetallePlanilla(gluevNomina.GetFocusedRowCellValue("IdNomina"), objEntNH.IdPlanilla)
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        Else
            Exit Sub
        End If
    End Sub

    Private Sub tiAprobarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiAprobarPlanilla.ItemClick
        If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")) Then
            If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
                Try
                    objNegFG.EjecutarComando(String.Format("Execute spAprobarNomina {0},{1},{2},'{3}','{4}'", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), Microsoft.VisualBasic.Right(gvDatos.GetFocusedRowCellValue("Fecha Fin"), 4) & Mid(gvDatos.GetFocusedRowCellValue("Fecha Fin"), 4, 2), Usuario))
                    CargarPlanillasGeneradas()
                    MsgBox("Operación Realizada con Exito, la nómina ha sido aprobada")
                    ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
                    gvDatos.MoveLast()
                Catch ex As Exception
                    MsgBox(ex.Message)
                    gvDatos.MoveLast()
                End Try
            End If
        Else
            MsgBox("La Planilla no ha sido Calculada, no se puede Aprobar así", vbInformation + vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Function VerificarPlanillaCalculada(IdN As Integer, IdP As Integer) As Boolean
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Case When SUM(Total) Is Null Then 0 Else SUM(Total) End From dhPlanillasxColaboradorIngresos " &
                                              "Where id_empresa = {0} And IdNomina = {1} And IdPlanilla = {2}", IdEmpresa, IdN, IdP), "PlanillaCalculada")
        If ds.Tables(0).Rows(0).Item(0) > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Private Sub tiImprimirPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiImprimirPlanilla.ItemClick
        Dim ds As New DataSet

        Try

            Dim dl As New DataSet
            Dim Informe As New xrFormatoPlanillas
            Dim dsFirmas As New DataSet

            dl = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

            Dim fCF As New xfdhFormatoPlanilla 'xfConfigurarPlantillaFactura

            Dim Margenes As New Margins(0, 0, 0, 0)

            Informe = fCF.ConfigurarFormatoPlanilla(Informe, IdEmpresa, 6)
            Informe.DataSource = Nothing

            Informe.DataSource = objNegFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirPlanilla({0},{1},{2},'{3}') Order By IdDepartamento, Cargo;",
                                                                    IdEmpresa,
                                                                    gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                                    gvDatos.GetFocusedRowCellValue("IdPlanilla"),
                                                                    Format(gvDatos.GetFocusedRowCellValue("Fecha Fin"), "yyyy/MM/dd")), "VDET")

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

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes

                dsFirmas = objNegFG.Consultas(String.Format("Select Elabora,Revisa,Autoriza From dhNominas Where id_empresa = {0} And " &
                                                        "IdNomina = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina")), "Firmas")
                'Este código es para verificar si hay datos en las firmas del catálgo de nóminas, en caso de que no haya hereda lo de
                'la plantilla 2025-01-17.
                If dsFirmas.Tables(0).Rows(0).Item(0) <> "" And dsFirmas.Tables(0).Rows(0).Item(1) <> "" And dsFirmas.Tables(0).Rows(0).Item(2) <> "" Then
                    Informe.rotFirmaElaboro.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(0)), "", dsFirmas.Tables(0).Rows(0).Item(0))
                    Informe.rotFirmaReviso.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(1)), "", dsFirmas.Tables(0).Rows(0).Item(1))
                    Informe.rotFirmaAutorizo.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(2)), "", dsFirmas.Tables(0).Rows(0).Item(2))
                End If
                'Informe.rotFirmaElaboro.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(0)), "", dsFirmas.Tables(0).Rows(0).Item(0))
                'Informe.rotFirmaReviso.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(1)), "", dsFirmas.Tables(0).Rows(0).Item(1))
                'Informe.rotFirmaAutorizo.Text = IIf(IsDBNull(dsFirmas.Tables(0).Rows(0).Item(2)), "", dsFirmas.Tables(0).Rows(0).Item(2))

                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrRazonSocial.Text = RazonSocial
                Informe.Margins = Margenes
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                Reporte.ShowDialog()
            Else
                MsgBox("No hay Formato para Imprimir esta Planilla, por favor verifique", vbOKOnly, "Información")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CrearEtiquetasGH(reporte As XtraReportBase, ds As DataSet)
        Dim ghDepartamento As New ReportHeaderBand
        Debug.Print(reporte.Bands.Item(0).Name.ToString)
    End Sub

    Private Sub ActualizarDetallePlanilla(IdN As Integer, IdP As Integer)
        Try
            CargarNominaNeto(IdN, IdP)
            CargarNNI(IdN, IdP)
            CargarNND(IdN, IdP)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_Click(sender As Object, e As EventArgs) Handles gvDatos.Click
        Try
            CargarNominaNeto(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
            CargarNNI(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
            CargarNND(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tiReporteBancos_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiReporteBancos.ItemClick
        Dim Margenes As New Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrPlanillaBancos

        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        If gvDatos.GetFocusedRowCellValue("IdNomina") Is Nothing Or gvDatos.GetFocusedRowCellValue("IdPlanilla") Is Nothing Then
            MsgBox("Debe seleccionar una planilla y el número de la nómina generada para poder imprimir el reporte", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Informe.DataSource = Nothing
        Informe.DataSource = objNegFG.Consultas(String.Format("SELECT * FROM dbo.fPlanillaBancos({0},{1},{2})",
                                                              IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")), "VDET")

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

        If Informe.RowCount > 0 Then
            Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")

            Dim Reporte As New xfReportes

            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.xrRazonSocial.Text = RazonSocial

            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            MsgBox("No hay datos que imprimir")
        End If
    End Sub

    Private Sub glueNomina_Popup(sender As Object, e As EventArgs) Handles glueNomina.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub tiDesaprobarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiDesaprobarPlanilla.ItemClick
        If PermisoAdministrador = False Then
            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha Inicio")), Month(gvDatos.GetFocusedRowCellValue("Fecha Inicio"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If

        If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")) Then
            If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
                Try
                    objNegFG.EjecutarComando(String.Format("Execute spDesaprobarNomina {0},{1},{2},'{3}','{4}'", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), Microsoft.VisualBasic.Right(gvDatos.GetFocusedRowCellValue("Fecha Fin"), 4) & Mid(gvDatos.GetFocusedRowCellValue("Fecha Fin"), 4, 2), Usuario))
                    CargarPlanillasGeneradas()
                    MsgBox("Operación Realizada con Exito, la nómina ha sido Desaprobada")
                    ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
                    gvDatos.MoveLast()
                Catch ex As Exception
                    MsgBox(ex.Message)
                    gvDatos.MoveLast()
                End Try
            End If
        Else
            MsgBox("La Planilla no ha sido Calculada, no se puede Desaprobar así", vbInformation + vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub tiRevertirPago_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiRevertirPago.ItemClick
        Dim dsm As New DataSet

        Try
            'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
            If PermisoAdministrador = False Then
                MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), Month(gvDatos.GetFocusedRowCellValue("Fecha Fin"))) Then
                MsgBox("No se puede eliminar el pago esta Planilla porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvDatos.GetFocusedRowCellValue("Aprobada") Then
                If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")) Then
                    If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
                        Try
                            Dim fEliminarPago As New xfEliminarPagoPlanilla

                            fEliminarPago.IdNomina = gvDatos.GetFocusedRowCellValue("IdNomina")
                            fEliminarPago.IdPlanilla = gvDatos.GetFocusedRowCellValue("IdPlanilla")
                            fEliminarPago.Show()

                            CargarPlanillasGeneradas()
                            ActualizarDetallePlanilla(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"))
                            gvDatos.MoveLast()
                        Catch ex As Exception
                            MsgBox(ex.Message)
                            gvDatos.MoveLast()
                        End Try
                    End If
                Else
                    MsgBox("La Planilla no ha sido Calculada, no se puede Aprobar así", vbInformation + vbOKOnly, "Advertencia")
                End If
            Else
                MsgBox("No se puede marcar como Pagada la Planilla pues no esta Aprobada, por favor verifique", vbInformation + vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tiContabilizarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiContabilizarPlanilla.ItemClick
        Try
            Dim IdAsiento As String = String.Empty

            If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), Month(gvDatos.GetFocusedRowCellValue("Fecha Fin"))) Then
                MsgBox("No se puede contabilizar esta Planilla porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvDatos.GetFocusedRowCellValue("Contabilizada") Then
                MsgBox("La planilla ya ha sido contabilizada, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvDatos.GetFocusedRowCellValue("Aprobada") Then
                If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")) Then
                    If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
                        objnConta.spContabilizarPlanilla(IdEmpresa, gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla"), IdAsiento, Usuario)
                        MsgBox("Operación Realizada con éxito, el Asiento Contables es: " & IdAsiento, vbOKOnly, "Felicidades")
                        CargarPlanillasGeneradas()
                    End If
                Else
                    MsgBox("La Planilla no ha sido Calculada, no se puede contabilizar así", vbInformation + vbOKOnly, "Advertencia")
                End If
            Else
                MsgBox("No se puede contabilizar la Planilla pues no esta Aprobada, por favor verifique", vbInformation + vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tiDescontabilizarPlanilla_ItemClick(sender As Object, e As TileItemEventArgs) Handles tiDescontabilizarPlanilla.ItemClick
        Try
            'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
            If PermisoAdministrador = False Then
                MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha Fin")), Month(gvDatos.GetFocusedRowCellValue("Fecha Fin"))) Then
                MsgBox("No se puede descontabilizar esta Planilla porque el mes contable esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If gvDatos.GetFocusedRowCellValue("Contabilizada") = False Then
                MsgBox("La planilla no ha sido contabilizada, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            If gvDatos.GetFocusedRowCellValue("Contabilizada") Then
                If VerificarPlanillaCalculada(gvDatos.GetFocusedRowCellValue("IdNomina"), gvDatos.GetFocusedRowCellValue("IdPlanilla")) Then
                    If gvDatos.GetFocusedRowCellValue("IdNomina") <> 0 And gvDatos.GetFocusedRowCellValue("IdPlanilla") <> 0 Then
                        objNegFG.EjecutarComando(String.Format("DECLARE @Error NVARCHAR(4000)
                                                                    
                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM cAsientoSoportes WHERE id_empresa = {0} And IdAsiento = '{3}';
                                                                    DELETE FROM cAsientoDetalle WHERE id_empresa = {0} And IdAsiento = '{3}';
                                                                    DELETE FROM cAsientoMaestro WHERE id_empresa = {0} And IdAsiento = '{3}';

                                                                    UPDATE dhPlanillas
                                                                    SET
                                                                        Contabilizada = 0,
                                                                        [Asiento Contable] = ''
                                                                    WHERE id_empresa = {0} AND
                                                                    IdNomina = {1} AND
                                                                    IdPlanilla = {2}

                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
		                                                            RAISERROR(@Error,16,1)
		                                                            ROLLBACK TRAN
                                                                END CATCH", IdEmpresa,
                                                                           gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                                           gvDatos.GetFocusedRowCellValue("IdPlanilla"),
                                                                           gvDatos.GetFocusedRowCellValue("Asiento Contable")))
                        MsgBox("Operación Realizada con éxito", vbOKOnly, "Felicidades")
                        CargarPlanillasGeneradas()
                    End If
                Else
                    MsgBox("La Planilla no ha sido Calculada, no se puede contabilizar así", vbInformation + vbOKOnly, "Advertencia")
                End If
            Else
                MsgBox("No se puede contabilizar la Planilla pues no esta Aprobada, por favor verifique", vbInformation + vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deFF_Validating(sender As Object, e As CancelEventArgs) Handles deFF.Validating
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub
End Class