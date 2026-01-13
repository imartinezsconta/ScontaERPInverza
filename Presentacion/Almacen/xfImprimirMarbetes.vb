Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfImprimirMarbetes
    Dim objnFG As New nFuncionesGenerales
    Dim Crear As Boolean = False

    Dim bER As Boolean

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  Q1.IdInventario,
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.[Primer Conteo],
                                                                Q1.[Segundo Conteo],
                                                                Q1.[CC Sobrante],
                                                                Q1.[CC Faltante],
                                                                Q1.Finalizado,
                                                                Q1.Contabilizado,
                                                                Q1.IdAsientoContable,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                       From ciInventarioFisico As Q1
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And id_empresa = {2} 
                                                       Order By Q1.Fecha", Fi, Ff, IdEmpresa), "IF")
            If dsm.Tables("IF").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdInventario,
                                                                    Q1.IdMarbete,
                                                                    Q1.IdEquipoProducto,
                                                                    Q1.[Codigo Alterno],
                                                                    Q1.Producto,
                                                                    Q1.[Primer Conteo],
                                                                    Q1.[Segundo Conteo],
                                                                    Coalesce(Q1.Existencia,0) As Existencia
                                                            From ciInventarioFisicoDetalle As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On 
                                                                Q2.IdEquipoProducto = Q1.IdEquipoProducto And 
                                                                Q2.id_empresa = Q1.id_empresa
                                                            Where Q1.id_empresa = {0}", IdEmpresa), "IFD")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("IF").Columns("IdInventario"), dsm.Tables("IFD").Columns("IdInventario"), False)
                gcRegistros.DataSource = dsm.Tables("IF")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False

                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfImprimirMarbetes_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 7
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Regresar"
                    Close()
                Case "ImprimirMarbetes"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrMarbetes() With {.DataSource = Nothing}
                    Dim MI As New xrMarbetesImpares With {.DataSource = Nothing}
                    Dim MP As New xrMarbetesPares With {.DataSource = Nothing}

                    Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
                    Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

                    'Informe.DataSource
                    MI.DataSource = objnFG.Consultas(String.Format("
                        SELECT 
	                        T.Linea, 
	                        T.IdInventario, 
	                        T.IdMarbete,
	                        T.IdEquipoProducto, 
	                        T.[Codigo Alterno],
	                        T.[Unidad Medida], 
	                        T.IdMarca, 
	                        T.Marca, 
	                        T.Producto,
	                        T.IdBodega,
	                        T.Bodega,
	                        T.fc
                        FROM
                        (
	                        SELECT	ROW_NUMBER() OVER (ORDER BY cifd.IdInventario) AS Linea,
			                        cifd.IdInventario, 
			                        cifd.IdMarbete, 
			                        cifd.IdEquipoProducto,
			                        cifd.[Codigo Alterno],
			                        cce.[Unidad Medida],
			                        cce.IdMarca, 
			                        ccm.Marca,
			                        cifd.Producto,
			                        cif.IdBodega,
			                        cb.Descripcion AS Bodega,
			                        cif.fc
	                        FROM ciInventarioFisicoDetalle AS cifd
	                        INNER JOIN ciInventarioFisico AS cif ON 
		                        cif.id_empresa = cifd.id_empresa AND 
		                        cif.IdInventario = cifd.IdInventario
	                        INNER JOIN ciBodegas AS cb ON 
		                        cb.id_empresa = cif.id_empresa AND 
		                        cb.IdBodega = cif.IdBodega
	                        INNER JOIN ciCatalogoEP AS cce ON 
		                        cce.id_empresa = cifd.id_empresa AND 
		                        cce.IdEquipoProducto = cifd.IdEquipoProducto
	                        INNER JOIN ciCatalogoMarcas AS ccm ON 
		                        ccm.id_empresa = cce.id_empresa AND 
		                        ccm.IdMarca = cce.IdMarca
	                        WHERE cifd.id_empresa = {0} AND 
	                        cifd.IdInventario = {1}
                        ) AS T
                        WHERE (T.Linea % 2) <> 0
                        ;", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdInventario")), "Salidas")

                    MP.DataSource = objnFG.Consultas(String.Format("
                        SELECT 
	                        T.Linea, 
	                        T.IdInventario, 
	                        T.IdMarbete,
	                        T.IdEquipoProducto, 
	                        T.[Codigo Alterno],
	                        T.[Unidad Medida], 
	                        T.IdMarca, 
	                        T.Marca, 
	                        T.Producto,
	                        T.IdBodega,
	                        T.Bodega,
	                        T.fc
                        FROM
                        (
	                        SELECT	ROW_NUMBER() OVER (ORDER BY cifd.IdInventario) AS Linea,
			                        cifd.IdInventario, 
			                        cifd.IdMarbete, 
			                        cifd.IdEquipoProducto,
			                        cifd.[Codigo Alterno],
			                        cce.[Unidad Medida],
			                        cce.IdMarca, 
			                        ccm.Marca,
			                        cifd.Producto,
			                        cif.IdBodega,
			                        cb.Descripcion AS Bodega,
			                        cif.fc
	                        FROM ciInventarioFisicoDetalle AS cifd
	                        INNER JOIN ciInventarioFisico AS cif ON 
		                        cif.id_empresa = cifd.id_empresa AND 
		                        cif.IdInventario = cifd.IdInventario
	                        INNER JOIN ciBodegas AS cb ON 
		                        cb.id_empresa = cif.id_empresa AND 
		                        cb.IdBodega = cif.IdBodega
	                        INNER JOIN ciCatalogoEP AS cce ON 
		                        cce.id_empresa = cifd.id_empresa AND 
		                        cce.IdEquipoProducto = cifd.IdEquipoProducto
	                        INNER JOIN ciCatalogoMarcas AS ccm ON 
		                        ccm.id_empresa = cce.id_empresa AND 
		                        ccm.IdMarca = cce.IdMarca
	                        WHERE cifd.id_empresa = {0} AND 
	                        cifd.IdInventario = {1}
                        ) AS T
                        WHERE (T.Linea % 2) = 0
                        ;", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdInventario")), "Salidas")

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    'If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                    '    Informe.xrLogo.Image = Nothing
                    'Else
                    '    Dim Img() As Byte = Nothing
                    '    Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                    '    Try
                    '        Dim ms As New MemoryStream(Img)
                    '        Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                    '        Informe.xrLogo.Image = Image.FromStream(ms)
                    '    Catch ex As Exception
                    '        MsgBox(ex.Message)
                    '    End Try
                    'End If

                    Dim Reporte As New xfReportes
                    Informe.Margins = Margenes
                    Informe.srsrMI.ReportSource = MI
                    Informe.xrsrMP.ReportSource = MP
                    'Informe.xrlEmpresa.Text = RazonSocial
                    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                    Informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.ShowDialog()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
