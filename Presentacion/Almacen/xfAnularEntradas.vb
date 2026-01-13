Imports DevExpress
Imports Negocio

Public Class xfAnularEntradas
    Dim objnFG As New nFuncionesGenerales
    Dim objnSal As New nEntradas

    Private Sub xfAnularEntradas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        ActualizarAPSalidas()
    End Sub

    Private Sub CargarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        sbCrear.Enabled = Opc
        'sbImprimir.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdEntrada,Q1.Fecha,Q1.[Numero Referencia],Q1.Descripcion,Q1.IdProveedor,Q2.[Razon Social],Q1.[Contacto Compra],Q1.[Tipo Entrada],Q1.Aplicada,Q1.Anulada,Q1.[Anulada Por],Q1.[Fecha Anulacion] 
                                                        From ciEntradas As Q1 
                                                        Inner Join ciProveedores As Q2 On Q1.IdProveedor = Q2.IdProveedor and Q1.id_empresa = Q2.id_empresa 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 0 and Q1.id_empresa = {2}", Fi, Ff, IdEmpresa), "Entradas")
            If dsm.Tables("Entradas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdEntrada,Q1.Id,Q2.Descripcion,Q1.Cantidad,Q1.Costo,Q1.[Total Entrada],Q1.IdBodega,Q1.Aplicada,Q1.Anulada 
                                              From ciEntradasDetalle As Q1 
                                              Inner Join ciCatalogoEP As Q2 On Q1.Id = Q2.IdEquipoProducto and Q1.id_empresa = Q2.id_empresa
                                              where Q1.id_empresa = {0}", IdEmpresa), "EntradasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Entradas").Columns("IdEntrada"), dsm.Tables("EntradasDetalle").Columns("IdEntrada"), False)
                gcRegistros.DataSource = dsm.Tables("Entradas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarAPSalidas()
        Dim dsm As New DataSet

        Dim Fis As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ffs As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcSalidas.DataSource = Nothing
            gvSalidas.Columns.Clear()
            gvSalidasDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdEntrada,Q1.Fecha,Q1.[Numero Referencia],Q1.Descripcion,Q1.IdProveedor,Q2.[Razon Social],Q1.[Contacto Compra],Q1.[Tipo Entrada],Q1.Aplicada,Q1.Anulada,Q1.[Anulada Por],Q1.[Fecha Anulacion] 
                                                        From ciEntradas As Q1 
                                                        Inner Join ciProveedores As Q2 On Q1.IdProveedor = Q2.IdProveedor and Q1.id_empresa = Q2.id_empresa 
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 1 and Q1.id_empresa = {2}", Fis, Ffs, IdEmpresa), "Entradas")
            If dsm.Tables("Entradas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdEntrada,Q1.Id,Q2.Descripcion,Q1.Cantidad,Q1.Costo,Q1.[Total Entrada],Q1.IdBodega,Q1.Aplicada,Q1.Anulada 
                                              From ciEntradasDetalle As Q1 
                                              Inner Join ciCatalogoEP As Q2 On Q1.Id = Q2.IdEquipoProducto and Q1.id_empresa = Q2.id_empresa
                                              where Q1.id_empresa = {0}", IdEmpresa), "EntradasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Entradas").Columns("IdEntrada"), dsm.Tables("EntradasDetalle").Columns("IdEntrada"), False)
                gcSalidas.DataSource = dsm.Tables("Entradas")
                gvSalidas.OptionsView.ColumnAutoWidth = False
                gvSalidasDetalle.OptionsView.ColumnAutoWidth = False
                gvSalidas.BestFitColumns()
                gvSalidasDetalle.BestFitColumns()
                gvSalidas.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCargarSalidas_Click(sender As Object, e As EventArgs) Handles sbCargarSalidas.Click
        ActualizarAPSalidas()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, True)
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable de ser posible para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("IdEntrada") <> "" And gvRegistros.GetFocusedRowCellValue("Aplicada") = False Then
            objnSal.AnularEntradas(gvRegistros.GetFocusedRowCellValue("IdEntrada"), Usuario, Usuario, IdEmpresa)
            MsgBox("Salida anulada exitosamente, por favor verifique", vbOKOnly, "Advertencia")
            ActualizarAP()
            ActualizarAPSalidas()
        Else
            MsgBox("No es posible Anular esta entrada ya que aún se encuentra Aplicada, por favor vaya a la pantalla de Entradas y desaplique primero", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        End If
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 7
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub
End Class