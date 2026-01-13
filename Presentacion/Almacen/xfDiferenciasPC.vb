Imports System.IO
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Public Class xfDiferenciasPC
    Public IdInventario As Integer
    Dim objnFG As New nFuncionesGenerales
    Dim objnSal As New nSalidas

    Private Sub xfDiferenciasPC_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ActualizarAP()
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("
                Select  id_empresa, 
		                IdInventario, 
		                IdMarbete, 
		                IdEquipoProducto,
      	                [Codigo Alterno], 
      	                Producto, 
      	                [Primer Conteo],
      	                [Segundo Conteo], 
      	                Sobrante AS Faltante, 
      	                Faltante AS Sobrante, 
      	                Existencia,
      	                uc, 
      	                um, 
      	                fc, 
      	                fm
                From ciInventarioFisicoDetalle
                Where id_empresa = {0} And IdInventario = {1} And 
                ([Sobrante] > 0 Or [Faltante] > 0)
            ", IdEmpresa, IdInventario), "INF")
            If dsm.Tables("INF").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("INF")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            Else
                MsgBox("Felicidades no hay diferencias", vbOKOnly, "Super")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Dim Informe As New xrDiferenciasPrimerConteo
        Dim ds As New DataSet
        Dim dl As New DataSet

        Try
            dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

            ds = objnFG.Consultas(String.Format("
                    SELECT	cifd.id_empresa, 
		                cifd.IdInventario, 
		                cifd.IdMarbete, 
		                cifd.IdEquipoProducto,
      	                cifd.[Codigo Alterno], 
      	                cifd.Producto, 
      	                cifd.[Primer Conteo],
      	                cifd.[Segundo Conteo], 
      	                cifd.Sobrante AS Faltante, 
      	                cifd.Faltante AS Sobrante, 
      	                cifd.Existencia,
      	                cifd.uc, 
      	                cifd.um, 
      	                cifd.fc, 
      	                cifd.fm,
      	                cif.IdBodega, 
      	                cb.Descripcion AS Bodega,
      	                cb.Responsable,
      	                cif.Fecha, 
      	                cif.Descripcion
                FROM ciInventarioFisicoDetalle AS cifd
                INNER JOIN ciInventarioFisico AS cif ON 
	                cif.id_empresa = cifd.id_empresa AND 
	                cif.IdInventario = cifd.IdInventario
                INNER JOIN ciBodegas AS cb ON 
	                cb.id_empresa = cif.id_empresa AND 
	                cb.IdBodega = cif.IdBodega
                WHERE cifd.id_empresa = {0} And cifd.IdInventario = {1} And 
                (cifd.[Sobrante] > 0 Or cifd.[Faltante] > 0)", IdEmpresa, IdInventario), "DPC")

            If ds.Tables(0).Rows.Count > 0 Then
                Informe.DataSource = ds.Tables(0)
                Dim Reporte As New xfReportes

                If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                    Informe.xrLogo.Image = Nothing
                Else
                    Dim Img() As Byte = Nothing
                    Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                    Try
                        Dim ms As New MemoryStream(Img)
                        Informe.xrLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xrLogo.Image = Image.FromStream(ms)
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                End If
                Informe.xrlEmpresa.Text = RazonSocial
                Informe.xrlSubTitulo.Text = "Diferencias Primer Conteo de Inventario Físico"

                Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                Informe.CreateDocument()
                Reporte.WindowState = FormWindowState.Maximized
                Reporte.ShowDialog()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class