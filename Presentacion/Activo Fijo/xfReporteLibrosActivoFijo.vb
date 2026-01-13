Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfReporteLibrosActivoFijo
    Dim objnFG As New nFuncionesGenerales
    Dim _Reporte As String = "Resumido"

#Region "Metodos"
    Private Sub CargarComboBoxes()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select  Clasificacion
                                                    ,ClasificacionPadre
                                                    ,Nivel
                                                    ,Descripcion
                                                    ,VidaUtil
                                                    ,Transaccional
                                                    ,Activa
                                                    ,CCActivo
                                                    ,CCDepAcum
                                                    ,CCGastosDep
                                                    ,CCGananciaVenta
                                                    ,CCPerdidaVenta
                                                    ,CCCaja
                                                    ,CCRevaluacion
                                            from afClasificacion 
                                            Where id_empresa = {0} Order By Clasificacion", IdEmpresa), "afClasificacion")
        gluevClasificacion.Columns.Clear()
        glueClasificacion.Properties.DataSource = ds.Tables(0)
        glueClasificacion.Properties.ValueMember = "Clasificacion"
        glueClasificacion.Properties.DisplayMember = "Descripcion"
        gluevClasificacion.OptionsView.ColumnAutoWidth = False
        gluevClasificacion.BestFitColumns()
        glueClasificacion.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub
#End Region

    Private Sub xfReporteLibrosActivoFijo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarComboBoxes()
        glueClasificacion.EditValue = String.Empty
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)

        If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("imprimir") Then
            Try
                Dim ds As New DataSet
                Dim dt As New DataSet

                Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                If (_Reporte = "Resumido") Then
                    'If glueClasificacion.EditValue = "-1" Or glueClasificacion.EditValue = vbNullString Then
                    '    MsgBox("Debe seleccionar una Clasificación para lograr emitir el reporte Resumido", vbOKOnly, "Advertencia")
                    '    DialogodeEspera.Close()
                    '    Exit Sub
                    'End If

                    Dim Informe As New xrActivoFijoResumen

                    Informe.xrRazonSocial.Text = RazonSocial
                    Informe.lblFecha.Text = String.Concat("AL ", Format(deFechaInicio.EditValue, "dd/MM/yyyy"))
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicio.EditValue), "0000"), Format(Month(deFechaInicio.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicio.EditValue), "00"))
                    dt = objnFG.Consultas((String.Format("Select 
                                                                    AF.ClasificacionPadre,
                                                                    AF.CPDescripcion,
                                                                    SUM(AF.[Sub Total]) AS [Sub Total], 
                                                                    SUM(AF.[Sub Total USD$]) AS [Sub Total USD$], 
                                                                    SUM(AF.[Valor Revaluacion]) AS [Valor Revaluacion],
                                                                    SUM(AF.[Valor Libros]) AS [Valor Libros], 
                                                                    COALESCE(
                                                                                (
                                                                                    SELECT  COALESCE(SUM(afdd.[Depreciacion Aplicada]),0)
                                                                                    FROM afDepreciacion As afd
                                                                                    INNER JOIN afDepreciacionDetalle as afdd ON
                                                                                        afd.id_empresa = afdd.id_empresa AND
                                                                                        afd.IdDepreciacion = afdd.IdDepreciacion
                                                                                    INNER JOIN afActivosFijosDetalle AS aafd ON 
							                                                            aafd.id_empresa = afdd.id_empresa AND
							                                                            aafd.Etiqueta = afdd.Etiqueta
                                                                                    WHERE afd.id_empresa = AF.id_empresa AND
                                                                                    aafd.Clasificacion LIKE af.ClasificacionPadre + '%' AND
                                                                                    afd.Año = YEAR('{1}') AND 
                                                                                    afd.Mes = MONTH('{1}')
                                                                                )
                                                                    ,0) AS DepreciacionMensual,
                                                                    COALESCE(
                                                                                (
                                                                                    SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                            SUM(ab.[Valor Libros]) > 0
                                                                                                THEN SUM(ab.[Valor Libros])
                                                                                                ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                            END
                                                                                    FROM afBajas As ab
                                                                                    INNER JOIN afActivosFijosDetalle AS aafd ON 
							                                                            aafd.id_empresa = ab.id_empresa AND 
							                                                            aafd.Etiqueta = ab.Etiqueta
                                                                                    WHERE ab.id_empresa = AF.id_empresa AND
                                                                                    aafd.Clasificacion LIKE af.ClasificacionPadre + '%' AND
                                                                                    YEAR(ab.Fecha) = YEAR('{1}') AND
                                                                                    MONTH(ab.Fecha) = MONTH('{1}') AND
                                                                                    ab.[Tipo Baja] <> 'Venta' AND
                                                                                    ab.[Valor Libros] >= 0
                                                                                )
                                                                    ,0) AS BajaMes,
                                                                    COALESCE(
                                                                                (
                                                                                    SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                            SUM(ab.[Valor Libros]) > 0
                                                                                                THEN SUM(ab.[Valor Libros])
                                                                                                ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                            END
                                                                                    FROM afBajas As ab
                                                                                    INNER JOIN afActivosFijosDetalle AS aafd ON 
							                                                            aafd.id_empresa = ab.id_empresa AND 
							                                                            aafd.Etiqueta = ab.Etiqueta
                                                                                    WHERE ab.id_empresa = AF.id_empresa AND
                                                                                    aafd.Clasificacion LIKE af.ClasificacionPadre + '%' AND
                                                                                    YEAR(ab.Fecha) = YEAR('{1}') AND
                                                                                    MONTH(ab.Fecha) = MONTH('{1}') AND
                                                                                    ab.[Tipo Baja] = 'Venta' AND
                                                                                    ab.[Valor Libros] >= 0
                                                                                )
                                                                    ,0) AS VentaMes,
                                                                     (SUM(AF.[Depreciacion Acum Inicial]) + COALESCE(
                                                                                (
                                                                                    SELECT  COALESCE(SUM(afdd.[Depreciacion Aplicada]),0)
                                                                                    FROM afDepreciacion As afd
                                                                                    INNER JOIN afDepreciacionDetalle as afdd ON
                                                                                        afd.id_empresa = afdd.id_empresa AND
                                                                                        afd.IdDepreciacion = afdd.IdDepreciacion
                                                                                    INNER JOIN afActivosFijosDetalle AS aafd ON 
							                                                            aafd.id_empresa = afdd.id_empresa AND
							                                                            aafd.Etiqueta = afdd.Etiqueta
                                                                                    WHERE afd.id_empresa = AF.id_empresa AND
                                                                                    aafd.Clasificacion LIKE af.ClasificacionPadre + '%' AND
                                                                                    afd.Fecha <= EOMONTH('{1}',-1) 
                                                                                )
                                                                    ,0)) AS DepreciacionAcumulada,
                                                                     (SUM(AF.[Valor Baja Inicial]) +   COALESCE(
                                                                                (
                                                                                    SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                            SUM(ab.[Valor Libros]) > 0
                                                                                                THEN SUM(ab.[Valor Libros])
                                                                                                ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                            END
                                                                                    FROM afBajas As ab
                                                                                    INNER JOIN afActivosFijosDetalle AS aafd ON 
							                                                            aafd.id_empresa = ab.id_empresa AND 
							                                                            aafd.Etiqueta = ab.Etiqueta
                                                                                    WHERE ab.id_empresa = AF.id_empresa AND
                                                                                    aafd.Clasificacion LIKE af.ClasificacionPadre + '%' AND
                                                                                    ab.Fecha <= EOMONTH('{1}',-1) AND
                                                                                    ab.[Tipo Baja] <> 'Venta' AND
                                                                                    ab.[Valor Libros] >= 0
                                                                                )
                                                                    ,0)) AS BajaAcumulada,
                                                                    (SUM(AF.[Valor Venta Inicial]) + COALESCE(
                                                                                (
                                                                                    SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                            SUM(ab.[Valor Libros]) > 0
                                                                                                THEN SUM(ab.[Valor Libros])
                                                                                                ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                            END
                                                                                    FROM afBajas As ab
                                                                                    INNER JOIN afActivosFijosDetalle AS aafd ON 
							                                                            aafd.id_empresa = ab.id_empresa AND 
							                                                            aafd.Etiqueta = ab.Etiqueta
                                                                                    WHERE ab.id_empresa = AF.id_empresa AND
                                                                                    aafd.Clasificacion LIKE af.ClasificacionPadre + '%' AND
                                                                                    ab.Fecha <= EOMONTH('{1}',-1) AND
                                                                                    ab.[Tipo Baja] = 'Venta' AND
                                                                                    ab.[Valor Libros] >= 0
                                                                                )
                                                                    ,0)) AS VentaAcumulada
                                                            FROM dbo.fActivosFijos ({0}) AF 
                                                            Where [Fecha Ingreso] <= '{1}' And [Clasificacion] LIKE '{2}%'
                                                            GROUP BY AF.ClasificacionPadre,AF.CPDescripcion,AF.id_empresa", IdEmpresa,
                                                                                                                                Fi,
                                                                                                                                glueClasificacion.EditValue)), "fActivosFijos")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                        Dim ms As New MemoryStream(Img)
                        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xrpbLogo.Image = Image.FromStream(ms)
                    End If

                    Informe.DataSource = dt.Tables(0)
                    Informe.DataMember = dt.Tables(0).TableName

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        'Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
                If (_Reporte = "Detalle") Then
                    Dim Informe As New xrActivoFijoDetalle
                    'Dim dt As New DataSet

                    Informe.xrRazonSocial.Text = RazonSocial
                    Informe.lblFecha.Text = String.Concat("AL ", Format(deFechaInicio.EditValue, "dd/MM/yyyy"))

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicio.EditValue), "0000"), Format(Month(deFechaInicio.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicio.EditValue), "00"))
                    dt = objnFG.Consultas((String.Format("Select
                                                                AF.Clasificacion, 
                                                                AF.CDescripcion, 
                                                                AF.ClasificacionPadre,
                                                                AF.CPDescripcion,
                                                                AF.[Fecha Compra], 
                                                                AF.CSubTotal,
                                                                AF.CIVA, 
                                                                AF.CTotal, 
                                                                AF.DSubTotal, 
                                                                AF.DIVA, 
                                                                AF.DTotal, 
                                                                AF.[Nombre Activo], 
                                                                AF.Etiqueta, 
                                                                AF.[No Factura],
                                                                AF.[Vida Util], 
                                                                AF.Cantidad, 
                                                                AF.Bajas, 
                                                                AF.Vendidos, 
                                                                AF.Disponible,
                                                                AF.[Sub Total], 
                                                                AF.IVA, 
                                                                AF.[Valor Compra], 
                                                                AF.[Sub Total USD$], 
                                                                AF.[IVA USD$], 
                                                                AF.[Valor Compra USD$], 
                                                                AF.[Valor Revaluacion],
                                                                AF.[Valor Residual], 
                                                                AF.[Depreciacion Anual], 
                                                                AF.[Depreciacion Mensual], 
                                                                AF.[Depreciacion Acumulada], 
                                                                AF.[Valor Libros], 
                                                                AF.ValorVenta, 
                                                                AF.ValorBaja,
                                                                COALESCE(
                                                                    (
                                                                        SELECT  COALESCE(SUM(afdd.[Depreciacion Aplicada]),0)
                                                                        FROM afDepreciacion As afd
                                                                        INNER JOIN afDepreciacionDetalle as afdd ON
                                                                            afd.id_empresa = afdd.id_empresa AND
                                                                            afd.IdDepreciacion = afdd.IdDepreciacion
                                                                        WHERE afd.id_empresa = AF.id_empresa AND
                                                                        afdd.Etiqueta = AF.Etiqueta AND
                                                                        afd.Año = YEAR('{1}') AND afd.Mes = MONTH('{1}')
                                                                    )
                                                                ,0) AS DepreciacionMensual,
                                                                COALESCE(
                                                                    (
                                                                        SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                SUM(ab.[Valor Libros]) > 0
                                                                                    THEN SUM(ab.[Valor Libros])
                                                                                    ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                END
                                                                        FROM afBajas As ab
                                                                        WHERE ab.id_empresa = AF.id_empresa AND
                                                                        ab.Etiqueta = AF.Etiqueta AND
                                                                        YEAR(ab.Fecha) = YEAR('{1}') AND
                                                                        MONTH(ab.Fecha) = MONTH('{1}') AND
                                                                        ab.[Tipo Baja] <> 'Venta' AND
                                                                        ab.[Valor Libros] >= 0
                                                                    )
                                                                ,0) AS BajaMes,
                                                                COALESCE(
                                                                    (
                                                                        SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                SUM(ab.[Valor Libros]) > 0
                                                                                    THEN SUM(ab.[Valor Libros])
                                                                                    ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                END
                                                                        FROM afBajas As ab
                                                                        WHERE ab.id_empresa = AF.id_empresa AND
                                                                        ab.Etiqueta = AF.Etiqueta AND
                                                                        YEAR(ab.Fecha) = YEAR('{1}') AND
                                                                        MONTH(ab.Fecha) = MONTH('{1}') AND
                                                                        ab.[Tipo Baja] = 'Venta' AND
                                                                        ab.[Valor Libros] >= 0
                                                                    )
                                                                ,0) AS VentaMes,
                                                                ((AF.[Depreciacion Acum Inicial]) + COALESCE(
                                                                    (
                                                                        SELECT  COALESCE(SUM(afdd.[Depreciacion Aplicada]),0)
                                                                        FROM afDepreciacion As afd
                                                                        INNER JOIN afDepreciacionDetalle as afdd ON
                                                                            afd.id_empresa = afdd.id_empresa AND
                                                                            afd.IdDepreciacion = afdd.IdDepreciacion
                                                                        WHERE afd.id_empresa = AF.id_empresa AND
                                                                        afdd.Etiqueta = AF.Etiqueta AND 
                                                                        afd.Fecha <= EOMONTH('{1}',-1)
                                                                        --afd.Año = YEAR('{1}') AND afd.Mes = MONTH('{1}')
                                                                    )
                                                                ,0)) AS DepreciacionAcumulada,
                                                                ((AF.[Valor Baja Inicial]) + COALESCE(
                                                                    (
                                                                        SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                SUM(ab.[Valor Libros]) > 0
                                                                                    THEN SUM(ab.[Valor Libros])
                                                                                    ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                END
                                                                        FROM afBajas As ab
                                                                        WHERE ab.id_empresa = AF.id_empresa AND
                                                                        ab.Etiqueta = AF.Etiqueta AND
                                                                        ab.Fecha <= EOMONTH('{1}',-1) AND
                                                                        ab.[Tipo Baja] <> 'Venta' AND
                                                                        ab.[Valor Libros] >= 0
                                                                    )
                                                                ,0)) AS BajaAcumulada,
                                                                ((AF.[Valor Venta Inicial]) + COALESCE(
                                                                    (
                                                                        SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                SUM(ab.[Valor Libros]) > 0
                                                                                    THEN SUM(ab.[Valor Libros])
                                                                                    ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                END
                                                                        FROM afBajas As ab
                                                                        WHERE ab.id_empresa = AF.id_empresa AND
                                                                        ab.Etiqueta = AF.Etiqueta AND
                                                                        ab.Fecha <= EOMONTH('{1}',-1) AND
                                                                        ab.[Tipo Baja] = 'Venta' AND
                                                                        ab.[Valor Libros] >= 0
                                                                    )
                                                                ,0)) AS VentaAcumulada
                                                        FROM fActivosFijos ({0}) AF 
                                                        WHERE [Fecha Ingreso] <= '{1}' AND Clasificacion LIKE '{2}%';",
                                                         IdEmpresa,
                                                         Fi,
                                                         glueClasificacion.EditValue)), "fActivosFijos")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                        Dim ms As New MemoryStream(Img)
                        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xrpbLogo.Image = Image.FromStream(ms)
                    End If

                    Informe.DataSource = dt.Tables(0)
                    Informe.DataMember = dt.Tables(0).TableName

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        'Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
                If (_Reporte = "Ubicacion") Then
                    Dim Informe As New xrActivoFijoUbicaion
                    Dim da As New DataSet

                    Informe.xrRazonSocial.Text = RazonSocial
                    Informe.lblFecha.Text = String.Concat("AL ", Format(deFechaInicio.EditValue, "dd/MM/yyyy"))
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicio.EditValue), "0000"), Format(Month(deFechaInicio.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicio.EditValue), "00"))
                    da = objnFG.Consultas((String.Format("Select
                                                                                Case When D.Nombre IS NULL
                                                                                    THEN 'SIN UBICACIÓN'
                                                                                    ELSE D.Nombre
                                                                                End AS Ubicacion,
                                                                                AF.Clasificacion, 
                                                                                AF.CDescripcion, 
                                                                                AF.ClasificacionPadre,
                                                                                AF.CPDescripcion,
                                                                                AF.Descripcion, 
                                                                                AF.[Fecha Compra], 
                                                                                AF.[Fecha Ingreso], 
                                                                                AF.CSubTotal,
                                                                                AF.DSubTotal, 
                                                                                AF.[Nombre Activo], 
                                                                                AF.Estado, 
                                                                                AF.Etiqueta, 
                                                                                AF.[Vida Util], 
                                                                                AF.Bajas, 
                                                                                AF.Vendidos, 
                                                                                AF.Disponible,
                                                                                AF.[Sub Total], 
                                                                                AF.[Valor Compra], 
                                                                                AF.[Sub Total USD$], 
                                                                                AF.[Valor Compra USD$], 
                                                                                AF.[Valor Revaluacion],
                                                                                AF.[Valor Residual], 
                                                                                AF.[Depreciacion Anual], 
                                                                                AF.[Depreciacion Mensual], 
                                                                                AF.[Depreciacion Acumulada], 
                                                                                AF.[Valor Libros], 
                                                                                AF.ValorVenta, 
                                                                                AF.ValorBaja, 
                                                                                COALESCE(
                                                                                            (
                                                                                                SELECT  COALESCE(SUM(afdd.[Depreciacion Aplicada]),0)
                                                                                                FROM afDepreciacion As afd
                                                                                                INNER JOIN afDepreciacionDetalle as afdd ON
                                                                                                    afd.id_empresa = afdd.id_empresa AND
                                                                                                    afd.IdDepreciacion = afdd.IdDepreciacion
                                                                                                WHERE afd.id_empresa = AF.id_empresa AND
                                                                                                afdd.Etiqueta = AF.Etiqueta AND
                                                                                                afd.Año = YEAR('{1}') AND afd.Mes = MONTH('{1}')
                                                                                            )
                                                                                ,0) AS DepreciacionMensual,
                                                                                COALESCE(
                                                                                            (
                                                                                                SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                                        SUM(ab.[Valor Libros]) > 0
                                                                                                            THEN SUM(ab.[Valor Libros])
                                                                                                            ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                                        END
                                                                                                FROM afBajas As ab
                                                                                                WHERE ab.id_empresa = AF.id_empresa AND
                                                                                                ab.Etiqueta = AF.Etiqueta AND
                                                                                                YEAR(ab.Fecha) = YEAR('{1}') AND
                                                                                                MONTH(ab.Fecha) = MONTH('{1}') AND
                                                                                                ab.[Tipo Baja] <> 'Venta' AND
                                                                                                ab.[Valor Libros] >= 0
                                                                                            )
                                                                                ,0) AS BajaMes,
                                                                                COALESCE(
                                                                                            (
                                                                                                SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                                        SUM(ab.[Valor Libros]) > 0
                                                                                                            THEN SUM(ab.[Valor Libros])
                                                                                                            ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                                        END
                                                                                                FROM afBajas As ab
                                                                                                WHERE ab.id_empresa = AF.id_empresa AND
                                                                                                ab.Etiqueta = AF.Etiqueta AND
                                                                                                YEAR(ab.Fecha) = YEAR('{1}') AND
                                                                                                MONTH(ab.Fecha) = MONTH('{1}') AND
                                                                                                ab.[Tipo Baja] = 'Venta' AND
                                                                                                ab.[Valor Libros] >= 0
                                                                                            )
                                                                                ,0) AS VentaMes,
                                                                                ((AF.[Depreciacion Acum Inicial]) + COALESCE(
                                                                                            (
                                                                                                SELECT  COALESCE(SUM(afdd.[Depreciacion Aplicada]),0)
                                                                                                FROM afDepreciacion As afd
                                                                                                INNER JOIN afDepreciacionDetalle as afdd ON
                                                                                                    afd.id_empresa = afdd.id_empresa AND
                                                                                                    afd.IdDepreciacion = afdd.IdDepreciacion
                                                                                                WHERE afd.id_empresa = AF.id_empresa AND
                                                                                                afdd.Etiqueta = AF.Etiqueta AND 
                                                                                                afd.Fecha <= EOMONTH('{1}',-1)
                                                                                                --afd.Año = YEAR('{1}') AND afd.Mes = MONTH('{1}')
                                                                                            )
                                                                                ,0)) AS DepreciacionAcumulada,
                                                                                ((AF.[Valor Baja Inicial]) + COALESCE(
                                                                                            (
                                                                                                SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                                        SUM(ab.[Valor Libros]) > 0
                                                                                                            THEN SUM(ab.[Valor Libros])
                                                                                                            ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                                        END
                                                                                                FROM afBajas As ab
                                                                                                WHERE ab.id_empresa = AF.id_empresa AND
                                                                                                ab.Etiqueta = AF.Etiqueta AND
                                                                                                ab.Fecha <= EOMONTH('{1}',-1) AND
                                                                                                ab.[Tipo Baja] <> 'Venta' AND
                                                                                                ab.[Valor Libros] >= 0
                                                                                            )
                                                                                ,0)) AS BajaAcumulada,
                                                                                ((AF.[Valor Venta Inicial]) + COALESCE(
                                                                                            (
                                                                                                SELECT  CASE WHEN	COALESCE(SUM(ab.[Valor Baja]),0) <> SUM(ab.[Valor Libros]) AND 
											                                                                        SUM(ab.[Valor Libros]) > 0
                                                                                                            THEN SUM(ab.[Valor Libros])
                                                                                                            ELSE COALESCE(SUM(ab.[Valor Baja]),0)
                                                                                                        END
                                                                                                FROM afBajas As ab
                                                                                                WHERE ab.id_empresa = AF.id_empresa AND
                                                                                                ab.Etiqueta = AF.Etiqueta AND
                                                                                                ab.Fecha <= EOMONTH('{1}',-1) AND
                                                                                                ab.[Tipo Baja] = 'Venta' AND
                                                                                                ab.[Valor Libros] >= 0
                                                                                            )
                                                                                ,0)) AS VentaAcumulada
                                                                    FROM dbo.fActivosFijos({0}) AF 
                                                                    LEFT OUTER JOIN dbo.afAsignacionDetalle AD ON 
                                                                        AF.Etiqueta = AD.Etiqueta AND 
                                                                        AF.id_empresa = AD.id_empresa 
                                                                    LEFT OUTER JOIN dbo.afAsignacion A ON 
                                                                        A.IdAsignacion = AD.IdAsignacion AND 
                                                                        A.id_empresa = AD.id_empresa
                                                                    LEFT OUTER JOIN dbo.dhColaborador C ON 
                                                                        A.IdEmpleado = C.IdEmpleado AND 
                                                                        A.id_empresa = C.id_empresa 
                                                                    LEFT OUTER JOIN dbo.dhDepartamentos D ON 
                                                                        C.IdDepartamento = D.IdDepartamento AND 
                                                                        C.id_empresa = D.id_empresa
                                                                    WHERE AF.[Fecha Ingreso] <= '{1}';", IdEmpresa, Fi)), "fActivosFijos")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                        Dim ms As New MemoryStream(Img)
                        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xrpbLogo.Image = Image.FromStream(ms)
                    End If

                    Informe.DataSource = da.Tables(0)
                    Informe.DataMember = da.Tables(0).TableName

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        'Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If

            Catch ex As Exception
                Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
                MsgBox(ex.Message)
            End Try
        Else
            Close()
        End If
    End Sub

    Private Sub RadioGroup1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RadioGroup1.SelectedIndexChanged
        Dim valor As RadioGroup = CType(sender, RadioGroup)
        If (valor.SelectedIndex = 0) Then
            glueClasificacion.Enabled = True
            _Reporte = "Resumido"
        ElseIf (valor.SelectedIndex = 1) Then
            glueClasificacion.Enabled = True
            _Reporte = "Detalle"
        Else
            glueClasificacion.Enabled = False
            _Reporte = "Ubicacion"
        End If
    End Sub

End Class