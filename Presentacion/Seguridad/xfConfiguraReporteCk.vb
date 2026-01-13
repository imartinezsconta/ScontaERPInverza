Imports System.Drawing.Printing
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Partial Public Class xfConfiguraReporteCk
    Dim objNegFG As New nFuncionesGenerales
    Dim objEntP As New E_ColaboradorLiquidacion
    Dim objNegP As New N_ColaboradorLiquidacion
    Dim valores As New nConfiguraReporteCK
    'Dim detalle As New xfColaboradorLiquidacion

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub xfConfiguraReporteCk_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarEmp()
            CargarTipoReporte()
            CargarReporte()

            With Me.glueBanco.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueReporte.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueSeccion.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueTamanio.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarEmp()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("select IdBanco
	                                                ,[Nombre Banco]
                                                from [dbo].[bcBancos]
                                                where id_empresa = {0}
                                                and Activo = 1", IdEmpresa), "banco")
        Try
            If ds.Tables(0).Rows.Count > 0 Then
                gluevBanco.Columns.Clear()
                gluevBanco.BestFitColumns()
                glueBanco.Properties.DataSource = ds.Tables(0)
                glueBanco.Properties.ValueMember = "IdBanco"
                glueBanco.Properties.DisplayMember = "Nombre Banco"
                gluevBanco.BestFitColumns()
                glueBanco.Properties.PopulateViewColumns()
                glueBanco.Properties.View.Columns("IdBanco").Visible = False
                glueBanco.Properties.PopupFormSize = New Size(800, 200)
                glueBanco.Focus()
            Else
                MsgBox("No hay registro de Bancos que cargar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Error")
        End Try

    End Sub

    Private Sub CargarSeccion()

        If glueReporte.EditValue = Nothing Then
            MsgBox("Debe seleccionar un Reporte", vbOKOnly, "Advertencia")
            Me.glueBanco.Focus()
        Else
            Dim ds As New DataSet
            ds = objNegFG.Consultas(String.Format("
            select IdReporteSeccion, nombre as Sección, altura
            from [dbo].[bcReporteSeccion]
            where Activo = 1
            and id_empresa = {0}
            and IdReporte = {1} ", IdEmpresa, glueReporte.EditValue), "rep")

            Try
                If ds.Tables(0).Rows.Count > 0 Then
                    gluevSeccion.Columns.Clear()
                    gluevSeccion.BestFitColumns()
                    glueSeccion.Properties.DataSource = ds.Tables(0)
                    glueSeccion.Properties.ValueMember = "IdReporteSeccion"
                    glueSeccion.Properties.DisplayMember = "Sección"
                    gluevSeccion.BestFitColumns()
                    glueSeccion.Properties.PopulateViewColumns()
                    glueSeccion.Properties.View.Columns("IdReporteSeccion").Visible = False
                    glueSeccion.Properties.View.Columns("altura").Visible = False
                    glueSeccion.Properties.PopupFormSize = New Size(800, 200)
                Else
                    MsgBox("No hay registro de Sección que cargar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
                End If
            Catch ex As Exception
                MsgBox(ex.Message, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Error")
            End Try
        End If
    End Sub

    Private Sub CargarReporte()

        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("
            select IdReporte,
	            Nombre,
                Archivo,
                TipoPapel
            from bcReporte
            where Activo = 1
            and id_empresa = {0} ", IdEmpresa), "reporte")

        Try
            If ds.Tables(0).Rows.Count > 0 Then
                gluevReporte.Columns.Clear()
                gluevReporte.BestFitColumns()
                glueReporte.Properties.DataSource = ds.Tables(0)
                glueReporte.Properties.ValueMember = "IdReporte"
                glueReporte.Properties.DisplayMember = "Nombre"
                gluevReporte.BestFitColumns()
                glueReporte.Properties.PopulateViewColumns()
                glueReporte.Properties.View.Columns("IdReporte").Visible = False
                glueReporte.Properties.View.Columns("Archivo").Visible = False
                glueReporte.Properties.View.Columns("TipoPapel").Visible = False
                glueReporte.Properties.PopupFormSize = New Size(800, 200)
            Else
                MsgBox("No hay registro de Reporte que cargar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub

    Private Sub CargarTipoReporte()

        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("
            select 0 as valor,
	            'Custom' as Nombre
            union
            select 1 as valor,
	            'Carta' as Nombre"), "reporte")

        Try
            If ds.Tables(0).Rows.Count > 0 Then
                gluevTamanio.Columns.Clear()
                gluevTamanio.BestFitColumns()
                glueTamanio.Properties.DataSource = ds.Tables(0)
                glueTamanio.Properties.ValueMember = "valor"
                glueTamanio.Properties.DisplayMember = "Nombre"
                gluevTamanio.BestFitColumns()
                glueTamanio.Properties.PopulateViewColumns()
                glueTamanio.Properties.View.Columns("valor").Visible = False
                glueTamanio.Properties.PopupFormSize = New Size(800, 200)
            Else
                MsgBox("No hay registro de Reporte que cargar", MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.OkOnly + MsgBoxStyle.Exclamation, "Error")
        End Try
    End Sub

    Private Sub limpiar()
        objEntP.IdLiquidacion = 0
        glueBanco.EditValue = -1
        glueSeccion.EditValue = -1
        glueReporte.EditValue = -1
        seAltura.EditValue = 0
        Me.glueBanco.Focus()
        gcPropiedadesCk.DataSource = Nothing
        'bloqueaCampos(False)
    End Sub

    Private Sub guardar()
        objEntP.IdEmpresa = IdEmpresa
        objEntP.IdColaborador = glueBanco.EditValue
        objEntP.IdPlanilla = glueSeccion.GetSelectedDataRow("IdPlanilla")
        objEntP.IdNomina = glueSeccion.GetSelectedDataRow("IdNomina")
        objEntP.Uc = Usuario
        objEntP.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueBanco.EditValue = Nothing Or glueBanco.EditValue = -1 Then
            MsgBox("Debe seleccionar un colaborador", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBanco.Focus()
        ElseIf glueSeccion.EditValue = Nothing Or glueSeccion.EditValue = -1 Then
            MsgBox("Debe seleccionar una planilla", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueSeccion.Focus()
        End If
    End Function

    Private Sub cargaRegistros()
        Dim ds As New DataSet
        Dim banco

        If glueBanco.EditValue = Nothing Or glueBanco.EditValue = -1 Then
            banco = 0
        Else
            banco = glueBanco.GetSelectedDataRow("IdBanco")
        End If

        If glueSeccion.EditValue = Nothing Then
            MsgBox("Debe seleccionar una sección", vbOKOnly, "Advertencia")
            Me.glueSeccion.Focus()
        ElseIf glueReporte.EditValue = Nothing Then
            MsgBox("Debe seleccionar un reporte", vbOKOnly, "Advertencia")
            Me.glueReporte.Focus()
        Else
            Try
                gcvPropiedadesCk.Columns.Clear()
                ds = objNegFG.Consultas(String.Format("
                select distinct p.Nombre, 
	                p.Descripcion as Descripción,
	                seccion as Sección,
	                coalesce(posicion, posicionInicial) as Posición,
	                p.[id_empresa],
	                r.[IdBanco],
	                r.[IdReporte],
	                p.[IdPropiedadReporte]
                from [bcPropiedadReporte] p
                left join dbo.bcReporte r
	                on p.[id_empresa] = r.[id_empresa]
                    and r.IdReporte = {3}
                left join bcPropiedadReportePosicion rp
	                on rp.[id_empresa] = r.[id_empresa]
                    and rp.[IdPropiedadReporte] = p.[IdPropiedadReporte]
	                and rp.idReporte = r.IdReporte
                where p.[id_empresa] = {0}
	                and 1 = case when {1} = 0 then 1 else case when  r.[IdBanco] = {1} then 1 else 0 end end
	                and p.Activo = 1
	                and p.IdReporteSeccion = '{2}'
                    and p.idReporte = '{3}' ", IdEmpresa,
                                        banco,
                                        glueSeccion.GetSelectedDataRow("IdReporteSeccion"),
                                        glueReporte.GetSelectedDataRow("IdReporte")), "registros")
                If ds.Tables(0).Rows.Count > 0 Then
                    gcPropiedadesCk.DataSource = ds.Tables(0)
                    'gcvPropiedadesCk.OptionsView.ColumnAutoWidth = False
                    gcvPropiedadesCk.BestFitColumns()
                    'gcvPropiedadesCk.OptionsBehavior.Editable = False

                    gcvPropiedadesCk.Columns("id_empresa").Visible = False
                    gcvPropiedadesCk.Columns("IdBanco").Visible = False
                    gcvPropiedadesCk.Columns("IdReporte").Visible = False
                    gcvPropiedadesCk.Columns("IdPropiedadReporte").Visible = False
                    gcvPropiedadesCk.Columns("Posición").ColumnEdit = tePosicion
                Else
                    MsgBox("No hay datos que mostrar, por favor verifique", vbOKOnly, "Advertencia")
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        End If
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles wuibPanelButton.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("crear") Then
            limpiar()
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("aplicar") Then
            If Validar() Then
                guardar()
                Try
                    objNegP.abColaboradorLiquidacion(objEntP)
                    MsgBox(String.Format("Operación Realizada con Exito!"), MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Felicidades")
                    limpiar()
                    cargaRegistros()
                    'bloqueaCampos(True)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("imprimir") Then
            imprimir()
        ElseIf btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("limpiar") Then
            limpiar()
        Else
            cargaRegistros()
            'limpiar()
            'bloqueaCampos(True)
        End If
    End Sub

    Private Sub imprimir()

        If glueSeccion.EditValue = Nothing Then
            MsgBox("Debe seleccionar una sección", vbOKOnly, "Advertencia")
            Me.glueSeccion.Focus()
        ElseIf glueReporte.EditValue = Nothing Then
            MsgBox("Debe seleccionar un reporte", vbOKOnly, "Advertencia")
            Me.glueReporte.Focus()
        Else
            Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
            Try
                Dim informe = creaInforme()
                If informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    Reporte.PrintControl1.PrintingSystem = informe.PrintingSystem
                    informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.ShowDialog()
                Else
                    DialogodeEspera.Close()
                    MsgBox("No hay datos que imprimir", vbOKOnly, "Información")
                End If
            Catch ex As Exception
                DialogodeEspera.Close()
                MsgBox(ex.Message, vbOKOnly, "Advertencia")
            End Try

        End If
    End Sub

    Public Function configuraReporte(informe As DevExpress.XtraReports.UI.XtraReport, idEmpresa As Integer, idReporte As Integer) As DevExpress.XtraReports.UI.XtraReport
        Dim valores As Dictionary(Of String, String)
        Dim configuracion As New nConfiguraReporteCK

        valores = configuracion.obtenerValoresReporteCk(idEmpresa, idReporte)
        informe = seteaValores(informe, valores)

        Return informe
    End Function

    Public Function configuraReportePorBanco(informe As DevExpress.XtraReports.UI.XtraReport, idEmpresa As Integer, idBanco As Integer) As DevExpress.XtraReports.UI.XtraReport
        Dim valores As Dictionary(Of String, String)
        Dim configuracion As New nConfiguraReporteCK

        valores = configuracion.obtenerValoresReportePorBanco(idEmpresa, idBanco)
        informe = seteaValores(informe, valores)

        Return informe
    End Function

    Private Sub glueBanco_EditValueChanged(sender As Object, e As EventArgs) Handles glueBanco.EditValueChanged
        'CargarPlanillas()
        'CargarReporte()
    End Sub

    Private Sub gcvPropiedadesCk_RowUpdated(sender As Object, e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs) Handles gcvPropiedadesCk.RowUpdated
        Try
            objNegFG.Consultas(String.Format("
                        begin tran
                        if exists (select * from bcPropiedadReportePosicion where [id_empresa] = {0}
	                                    and [IdReporte] = {2}
	                                    and [IdPropiedadReporte] = {3})
                        begin
                           UPDATE [dbo].[bcPropiedadReportePosicion]
                           SET [Posicion] = '{4}'
                              ,[um] = '{5}'
                              ,[fm] = getdate()
                         WHERE [id_empresa] = {0}
	                        and [IdReporte] = {2}
	                        and [IdPropiedadReporte] = {3}
                        end
                        else
                        begin
                           INSERT INTO [dbo].[bcPropiedadReportePosicion]
                                ([id_empresa]
                                ,[IdReporte]
                                ,[IdPropiedadReporte]
                                ,[Posicion]
                                ,[uc]
                                ,[fc])
                            VALUES
                                ({0}
                                ,{2}
                                ,{3}
                                ,'{4}'
                                ,'{5}'
                                ,getdate())
                        end
                        commit tran",
                    IdEmpresa,
                    gcvPropiedadesCk.GetFocusedRowCellValue("IdBanco"),
                    gcvPropiedadesCk.GetFocusedRowCellValue("IdReporte"),
                    gcvPropiedadesCk.GetFocusedRowCellValue("IdPropiedadReporte"),
                    gcvPropiedadesCk.GetFocusedRowCellValue("Posición"),
                    Usuario), "CC")

        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Public Function seteaValores(informe As DevExpress.XtraReports.UI.XtraReport,
                                     valores As Dictionary(Of String, String)) As DevExpress.XtraReports.UI.XtraReport
        Dim control As DevExpress.XtraReports.UI.XRControl

        For Each nmbKey In valores.Keys

            If (nmbKey = "tipoPapel") Then
                Dim valor = valores.Item(nmbKey)
                If (valor = "0") Then
                    informe.PageHeight = 550
                    informe.PageWidth = 850
                Else
                    informe.PaperKind = PaperKind.Letter
                End If
            End If

            control = informe.FindControl(nmbKey, True)

            If (control IsNot Nothing) Then

                If TypeOf control Is DevExpress.XtraReports.UI.XRLabel Then
                    Dim label As DevExpress.XtraReports.UI.XRLabel
                    label = CType(control, DevExpress.XtraReports.UI.XRLabel)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    label.LocationF = New Point(CType(fields(0), Integer), CType(fields(1), Integer))
                ElseIf TypeOf control Is DevExpress.XtraReports.UI.XRTable Then
                    Dim table As DevExpress.XtraReports.UI.XRTable
                    table = CType(control, DevExpress.XtraReports.UI.XRTable)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    table.LocationF = New Point(CType(fields(0), Integer), CType(fields(1), Integer))
                ElseIf TypeOf control Is DevExpress.XtraReports.UI.GroupHeaderBand Then
                    Dim header As DevExpress.XtraReports.UI.GroupHeaderBand
                    header = CType(control, DevExpress.XtraReports.UI.GroupHeaderBand)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    header.HeightF = CType(fields(0), Decimal)
                ElseIf TypeOf control Is DevExpress.XtraReports.UI.DetailBand Then
                    Dim detalle As DevExpress.XtraReports.UI.DetailBand
                    detalle = CType(control, DevExpress.XtraReports.UI.DetailBand)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    detalle.HeightF = CType(fields(0), Decimal)
                ElseIf TypeOf control Is DevExpress.XtraReports.UI.GroupFooterBand Then
                    Dim footer As DevExpress.XtraReports.UI.GroupFooterBand
                    footer = CType(control, DevExpress.XtraReports.UI.GroupFooterBand)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    footer.HeightF = CType(fields(0), Decimal)
                ElseIf TypeOf control Is DevExpress.XtraReports.UI.ReportHeaderBand Then
                    Dim reportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
                    reportHeader = CType(control, DevExpress.XtraReports.UI.ReportHeaderBand)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    reportHeader.HeightF = CType(fields(0), Decimal)
                ElseIf TypeOf control Is DevExpress.XtraReports.UI.PageHeaderBand Then
                    Dim pageHeader As DevExpress.XtraReports.UI.PageHeaderBand
                    pageHeader = CType(control, DevExpress.XtraReports.UI.PageHeaderBand)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    pageHeader.HeightF = CType(fields(0), Decimal)
                ElseIf TypeOf control Is DevExpress.XtraReports.UI.PageFooterBand Then
                    Dim pageFooter As DevExpress.XtraReports.UI.PageFooterBand
                    pageFooter = CType(control, DevExpress.XtraReports.UI.PageFooterBand)
                    Dim fields() As String = Split(valores.Item(nmbKey), ";")

                    pageFooter.HeightF = CType(fields(0), Decimal)
                End If

            End If
        Next

        Return informe
    End Function

    Private Sub glueReporte_EditValueChanged(sender As Object, e As EventArgs) Handles glueReporte.EditValueChanged
        CargarSeccion()

        If glueReporte.EditValue <> -1 Then
            glueTamanio.EditValue = glueReporte.GetSelectedDataRow("TipoPapel")
        Else
            glueTamanio.EditValue = 0
        End If

    End Sub

    Private Sub glueSeccion_EditValueChanged(sender As Object, e As EventArgs) Handles glueSeccion.EditValueChanged
        If glueSeccion.EditValue <> -1 Then
            seAltura.EditValue = glueSeccion.GetSelectedDataRow("altura")
        Else
            seAltura.EditValue = 0
        End If
    End Sub

    Private Sub seAltura_EditValueChanged(sender As Object, e As EventArgs) Handles seAltura.EditValueChanged
        If glueSeccion.EditValue <> -1 Then
            Try
                objNegFG.Consultas(String.Format("
                        begin tran
                         UPDATE [dbo].[bcReporteSeccion]
                           SET [altura] = '{3}'
                              ,[um] = '{4}'
                              ,[fm] = getdate()
                         WHERE [id_empresa] = {0}
	                        and [IdReporte] = {1}
	                        and [IdReporteSeccion] = {2}
                        commit tran",
                        IdEmpresa,
                        glueReporte.GetSelectedDataRow("idReporte"),
                        glueSeccion.GetSelectedDataRow("IdReporteSeccion"),
                        seAltura.EditValue,
                        Usuario), "CC")

                CargarSeccion()

            Catch ex As Exception
                MsgBox(ex.Message, vbOKOnly, "Advertencia")
            End Try
        End If
    End Sub

    Public Function creaInforme() As DevExpress.XtraReports.UI.XtraReport

        Dim archivo = glueReporte.GetSelectedDataRow("archivo")
        Dim informe

        If archivo = "xrBACcordobas" Then
            informe = New xrBACcordobas()
            informe = configuraReporte(informe, IdEmpresa, gcvPropiedadesCk.GetFocusedRowCellValue("IdReporte"))
            informe.DataSource = Nothing
            'informe.xrBanco.Text = Banco
            informe.DataSource = objNegFG.Consultas(String.Format("Select 'id_empresa' as id_empresa,
	                                'IdDocumento' as	IdDocumento,
	                                'NoDocumento' as	NoDocumento,
	                                'Beneficiario' as	Beneficiario,
	                                'Fecha' as	Fecha,
	                                '[Concepto De]' as	[Concepto De],
	                                'MontoC$' as	MontoC$,
	                                'MontoU$' as	MontoU$,
	                                'TC' as	TC,
	                                '[Monto en Letras]' as	[Monto en Letras],
	                                'CuentaContable' as	CuentaContable,
	                                'NombreCuenta' as	NombreCuenta,
	                                'DebeC$' as	DebeC$,
	                                'DebeU$' as	DebeU$,
	                                'HaberC$' as	HaberC$,
	                                'HaberU$' as	HaberU$,
	                                'Banco' as	Banco"), "vCheque")
            Return informe
        ElseIf archivo = "xrFacturaDetalle" Then
            informe = New xrFacturaDetalle()
            informe = configuraReporte(informe, IdEmpresa, gcvPropiedadesCk.GetFocusedRowCellValue("IdReporte"))
            informe.DataSource = Nothing
            informe.DataSource = objNegFG.Consultas(String.Format("
                            select 'ruc' as ruc,
	                            'noFactura' as NoFactura, 	
	                            'direccion' as direccion,
	                            'telefono' as telefono,
	                            cast(1 as bit) as Credito,
	                            'plazo' as diaCredito,
	                            'fecha' as Fecha,
	                            'cliente' as cliente,
                                'direccion' as Direccion,
	                            'cantidad' as Cantidad,
	                            'descripcion' as Descripcion,
	                            'precioUnitario' as precioUnitario,
	                            'totalProducto' as totalProducto,
	                            'total' as total"), "fac")

            Return informe
        End If

        Return Nothing
    End Function

    Private Sub glueTamanio_EditValueChanged(sender As Object, e As EventArgs) Handles glueTamanio.EditValueChanged
        Try
            If glueReporte.EditValue <> -1 Then
                objNegFG.Consultas(String.Format("
                        begin tran
                        UPDATE [dbo].[bcReporte]
                           SET [TipoPapel] = '{2}'
                              ,[um] = '{3}'
                              ,[fm] = getdate()
                         WHERE [id_empresa] = {0}
	                        and [IdReporte] = {1}
                        commit tran",
                    IdEmpresa,
                    glueReporte.GetSelectedDataRow("IdReporte"),
                    glueTamanio.GetSelectedDataRow("valor"),
                    Usuario), "CC")

                CargarReporte()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueReporte_Popup(sender As Object, e As EventArgs) Handles glueReporte.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueSeccion_Popup(sender As Object, e As EventArgs) Handles glueSeccion.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTamanio_Popup(sender As Object, e As EventArgs) Handles glueTamanio.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
