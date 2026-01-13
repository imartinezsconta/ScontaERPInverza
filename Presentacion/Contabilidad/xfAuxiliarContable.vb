Imports Negocio
Imports DevExpress.Utils
Imports System.IO
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars.Docking2010

Public Class xfAuxiliarContable
    Dim objnFG As New nFuncionesGenerales
    Dim objnAC As New nAsientos

    Dim Fi As String
    Dim Ff As String

    Private Sub CargarCuentas()
        Dim ds As New DataSet

        glueCC.Properties.DataSource = Nothing
        ds = objnFG.Consultas(String.Format("Select Cuenta,
                                                    Descripcion,
                                                    Nivel,
                                                    Naturaleza 
                                            From cCatalogoContable 
                                            Where id_empresa = {0} 
                                            Order by cuenta", IdEmpresa), "CC")
        If ds.Tables(0).Rows.Count > 0 Then
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "Cuenta"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Else
            MsgBox("No hay datos para imprimir", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub CargarCC()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")

            glueCentroCosto.Properties.View.Columns.Clear()
            glueCentroCosto.Properties.DataSource = ds.Tables(0)
            glueCentroCosto.Properties.ValueMember = "IdCentroCosto"
            glueCentroCosto.Properties.DisplayMember = "Descripcion"
            glueCentroCosto.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCentroCosto.BestFitColumns()
            glueCentroCosto.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfAuxiliarContable_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            With Me.glueCC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueCentroCosto.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            ModuloAccesado = 1
            CargarCuentas()
            CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
            tIdEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            If UtilizaCC Then
                CargarCC()
                glueCentroCosto.ReadOnly = False
            Else
                glueCentroCosto.ReadOnly = True
                glueCentroCosto.EditValue = -1
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCentroCosto_Popup(sender As Object, e As EventArgs) Handles glueCentroCosto.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
        Select Case tag
            Case "Ver"
                Dim ds As New DataSet

                Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                ModuloAccesado = 1
                CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

                Try
                    If glueCentroCosto.EditValue Is Nothing Then
                        glueCentroCosto.EditValue = -1
                    End If

                    If glueCentroCosto.EditValue <= 0 Then
                        gcRegistros.DataSource = Nothing
                        gvRegistros.Columns.Clear()
                        ds = objnFG.Consultas(String.Format("/*Select rid,
                                                        IdAsiento,
                                                        Fecha,
                                                        Descripcion,
                                                        [Tipo Asiento],
                                                        [Tipo Documento],
                                                        Id,
                                                        Cuenta,
                                                        [Nombre Cuenta],
                                                        Documento,
                                                        SaldoInicial As [Saldo Inicial],
                                                        DebeCOR AS Debe,
                                                        HaberCOR As Haber,
                                                        SaldoFinal As [Saldo Final],
                                                        Aplicado,
                                                        Declarado,
                                                        Revertido,
                                                        TasaCambio As [Tasa Cambio],
                                                        Naturaleza
                                                From fLibroAuxiliarContable('{0}','{1}','{2}','{3}','{4}','{5}') 
                                                Where rid > 0;*/
                                                Select  flacc.rid, 
		                                                flacc.IdAsiento, 
		                                                flacc.Fecha, 
		                                                flacc.Descripcion,
      	                                                flacc.[Tipo Asiento], 
      	                                                flacc.[Tipo Documento], 
      	                                                flacc.Id, 
      	                                                flacc.Cuenta,
      	                                                flacc.[Nombre Cuenta], 
                                                        flacc.IdCentroCosto,
                                                        flacc.[Centro de Costo],
      	                                                flacc.Documento, 
      	                                                flacc.SaldoInicial AS [Saldo Inicial],
      	                                                flacc.DebeCOR AS Debe, 
      	                                                flacc.HaberCOR AS Haber, 
      	                                                flacc.SaldoFinal AS [Saldo Final],
      	                                                flacc.Aplicado, 
      	                                                flacc.Declarado, 
      	                                                flacc.Revertido,
      	                                                flacc.TasaCambio AS [Tasa Cambio], 
      	                                                flacc.Naturaleza
                                                FROM dbo.fLibroAuxiliarContablexCuenta
                                                (
                                                    '{0}',
                                                    '{1}',
                                                    '{2}',
                                                    '{3}',
                                                    '{4}',
                                                    '{5}'
                                                ) As flacc;", IdEmpresa,
                                                RazonSocial,
                                                Usuario,
                                                Fi,
                                                Ff,
                                                gluevCC.GetFocusedRowCellValue("Cuenta")), "LibroAuxiliar")
                        If ds.Tables(0).Rows.Count > 0 Then
                            gcRegistros.DataSource = ds.Tables(0)
                            gvRegistros.OptionsView.ColumnAutoWidth = False
                            gvRegistros.BestFitColumns()
                            gvRegistros.Columns.Item("Saldo Inicial").ColumnEdit = ritSaldoInicial
                            gvRegistros.Columns.Item("Debe").ColumnEdit = ritDebe
                            gvRegistros.Columns.Item("Haber").ColumnEdit = ritHaber
                            gvRegistros.Columns.Item("Saldo Final").ColumnEdit = ritSaldoFinal
                            gvRegistros.Columns.Item("Saldo Inicial").Width = 200
                            gvRegistros.Columns.Item("Debe").Width = 200
                            gvRegistros.Columns.Item("Haber").Width = 200
                            gvRegistros.Columns.Item("Saldo Final").Width = 200
                            gvRegistros.Columns.Item("Tasa Cambio").Width = 150
                            gvRegistros.GroupSummary.Add()
                            gvRegistros.Columns.Item("Debe").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Debe", "{0:n4}")
                            gvRegistros.Columns.Item("Haber").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Haber", "{0:n4}")
                            CargarCuentas()
                            glueCC.EditValue = -1
                        Else
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Else
                        gcRegistros.DataSource = Nothing
                        gvRegistros.Columns.Clear()
                        ds = objnFG.Consultas(String.Format("
                                                Select  flacc.rid, 
		                                                flacc.IdAsiento, 
		                                                flacc.Fecha, 
		                                                flacc.Descripcion,
      	                                                flacc.[Tipo Asiento], 
      	                                                flacc.[Tipo Documento], 
      	                                                flacc.Id, 
      	                                                flacc.Cuenta,
      	                                                flacc.[Nombre Cuenta], 
                                                        flacc.IdCentroCosto,
                                                        flacc.[Centro de Costo],
      	                                                flacc.Documento, 
      	                                                flacc.SaldoInicial AS [Saldo Inicial],
      	                                                flacc.DebeCOR AS Debe, 
      	                                                flacc.HaberCOR AS Haber, 
      	                                                flacc.SaldoFinal AS [Saldo Final],
      	                                                flacc.Aplicado, 
      	                                                flacc.Declarado, 
      	                                                flacc.Revertido,
      	                                                flacc.TasaCambio AS [Tasa Cambio], 
      	                                                flacc.Naturaleza
                                                FROM dbo.fLibroAuxiliarContablexCuentaCC
                                                (
                                                    '{0}',
                                                    '{1}',
                                                    '{2}',
                                                    '{3}',
                                                    '{4}',
                                                    '{5}',
                                                    {6}
                                                ) As flacc;", IdEmpresa,
                                                                          RazonSocial,
                                                                          Usuario,
                                                                          Fi,
                                                                          Ff,
                                                                          gluevCC.GetFocusedRowCellValue("Cuenta"),
                                                                          glueCentroCosto.EditValue), "LibroAuxiliar")
                        If ds.Tables(0).Rows.Count > 0 Then
                            gcRegistros.DataSource = ds.Tables(0)
                            gvRegistros.OptionsView.ColumnAutoWidth = False
                            gvRegistros.BestFitColumns()
                            gvRegistros.Columns.Item("Saldo Inicial").ColumnEdit = ritSaldoInicial
                            gvRegistros.Columns.Item("Debe").ColumnEdit = ritDebe
                            gvRegistros.Columns.Item("Haber").ColumnEdit = ritHaber
                            gvRegistros.Columns.Item("Saldo Final").ColumnEdit = ritSaldoFinal
                            gvRegistros.Columns.Item("Saldo Inicial").Width = 200
                            gvRegistros.Columns.Item("Debe").Width = 200
                            gvRegistros.Columns.Item("Haber").Width = 200
                            gvRegistros.Columns.Item("Saldo Final").Width = 200
                            gvRegistros.Columns.Item("Tasa Cambio").Width = 150
                            gvRegistros.GroupSummary.Add()
                            gvRegistros.Columns.Item("Debe").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Debe", "{0:n4}")
                            gvRegistros.Columns.Item("Haber").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Haber", "{0:n4}")
                            CargarCuentas()
                            glueCC.EditValue = -1
                        Else
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            Case "Informe"
                Dim ds As New DataSet
                Dim dl As New DataSet

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                Dim Margenes As New Printing.Margins(25, 25, 25, 25)

                dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))
                ModuloAccesado = 1
                CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

                Try
                    If glueCentroCosto.EditValue Is Nothing Then
                        glueCentroCosto.EditValue = -1
                    End If

                    If glueCentroCosto.EditValue = -1 Then
                        Dim Informe As New xrReporteAuxiliar 'xrAuxiliarContable
                        gcRegistros.DataSource = Nothing
                        gvRegistros.Columns.Clear()

                        ds = objnFG.Consultas(String.Format("   Select * 
                                                                From fLibroAuxiliarContablexCuenta
                                                                (
                                                                    '{0}',
                                                                    '{1}',
                                                                    '{2}',
                                                                    '{3}',
                                                                    '{4}',
                                                                    '{5}'
                                                                ) 
                                                                /*Where rid > 0 Order By Cuenta,Fecha*/;",
                        IdEmpresa, RazonSocial, Usuario, Fi, Ff, gluevCC.GetFocusedRowCellValue("Cuenta")), "LibroAuxiliar")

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

                        If ds.Tables(0).Rows.Count > 0 Then
                            Dim Reporte As New xfReportes
                            Informe.DataSource = ds.Tables(0)
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xlPeriodoBG.Text = String.Format("Libro Auxiliar, Período: {0} Al {1}, (C$)", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                            Informe.xlCtaP.Text = String.Format("Cuenta en Análisis: '{0}' : '{1}'", gluevCC.GetFocusedRowCellValue("Cuenta"), gluevCC.GetFocusedRowCellValue("Descripcion"))
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                            DialogodeEspera.Close()
                        End If
                    Else
                        Dim Informe As New xrAuxiliarContableCC
                        gcRegistros.DataSource = Nothing
                        gvRegistros.Columns.Clear()

                        ds = objnFG.Consultas(String.Format("   Select * 
                                                                From fLibroAuxiliarContablexCuentaCC
                                                                (
                                                                    '{0}',
                                                                    '{1}',
                                                                    '{2}',
                                                                    '{3}',
                                                                    '{4}',
                                                                    '{5}',
                                                                    {6}
                                                                ) 
                                                                Where rid > 0 Order By Cuenta,Fecha;",
                                                            IdEmpresa,
                                                            RazonSocial,
                                                            Usuario,
                                                            Fi,
                                                            Ff,
                                                            gluevCC.GetFocusedRowCellValue("Cuenta"),
                                                            glueCentroCosto.EditValue), "LibroAuxiliar")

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

                        If ds.Tables(0).Rows.Count > 0 Then
                            Dim Reporte As New xfReportes
                            Informe.DataSource = ds.Tables(0)
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xlPeriodoBG.Text = String.Format("Libro Auxiliar por Centro de Costo, Período: {0} Al {1}, (C$)", Format(deFI.EditValue, "dd/MM/yyyy"), Format(deFF.EditValue, "dd/MM/yyyy"))
                            Informe.xlCtaP.Text = String.Format("Cuenta en Análisis: '{0}' : '{1}'", gluevCC.GetFocusedRowCellValue("Cuenta"), gluevCC.GetFocusedRowCellValue("Descripcion"))
                            Informe.xrlCentroCosto.Text = String.Format("{0} - {1}", glueCentroCosto.EditValue, glueCentroCosto.Text)

                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                            DialogodeEspera.Close()
                        End If
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                    DialogodeEspera.Close()
                End Try
            Case "Impreso"
                gvRegistros.ShowRibbonPrintPreview()
            Case "Regresar"
                Close()
        End Select
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
            Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
            Dim Informe As New xrAsientos() With {.DataSource = Nothing}

            Fi = Format(Year(deFI.EditValue), "0000") & "/" & Format(Month(deFI.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00")
            Ff = Format(Year(deFF.EditValue), "0000") & "/" & Format(Month(deFF.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00")

            Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsiento"), Fi, Ff)

            If Informe.RowCount > 0 Then
                Dim Reporte As New xfReportes
                Informe.Margins = Margenes
                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.xrTitulo.Text = "COMPROBANTE DE DIARIO"
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                DialogodeEspera.Close()
                Reporte.Show(Me)
            Else
                DialogodeEspera.Close()
                MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class