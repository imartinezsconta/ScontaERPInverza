Imports Negocio
Imports DevExpress

Public Class xfConsultasMontos
    Dim objnFG As New nFuncionesGenerales
    Public FechaIngreso As Date

    ''////////////////////////// MODIFICACION DE POLIZA 29 DE NOVIEMBRE DEL 2022 /////////////////////


    '///////////// MUESTRA EL MONTO TOTAL DE LOS GASTOS DE TIPO DE POLIZA X POLIZA SOLO Y SOLO SI ESTAN CONTABILIZADAS ///////////////////////

    Private Sub CargarDatosDetalleTipoPoliza(ByVal IdEmpresa As Integer, ByVal NumeroPoliza As String)

        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT  CD.IdCompra , 
                                                     CD.[Fecha Emision],
                                                     CD.NumeroPoliza,
                                                     TP.Descripcion as TipoPoliza,
                                                     CD.DebeU$ AS Monto  
                                             FROM faComprasDetalle as CD 
                                             INNER JOIN faCompras AS fc 
                                             ON CD.id_empresa = fc.id_empresa And CD.IdCompra = fc.IdCompra
                                             INNER JOIN ciTipoGastosPoliza AS TP 
                                             ON TP.id_empresa = CD.id_empresa AND CD.IdTipoPoliza = TP.Id  
                                             WHERE CD.id_empresa = {0} AND CD.NumeroPoliza = '{1}' AND 
                                             CD.IdTipoPoliza <> '' AND CD.NumeroPoliza <> '' AND 
                                             CD.IdTipoPoliza <> 0 AND CD.NumeroPoliza <> '0' AND 
                                             fc.Contabilizado  = 1 AND fc.Poliza = 1 AND 
                                             fc.Fecha <= '{2}'",
                                            IdEmpresa,
                                            NumeroPoliza,
                                            FechaIngreso), "DetalleTipoGastosPoliza")

        gvDatosMontoPolizas.Columns.Clear()
        gcDatosMontoPolizas.DataSource = ds.Tables(0)
        gvDatosMontoPolizas.GroupSummary.Add()
        gvDatosMontoPolizas.Columns.Item("IdCompra").Visible = False
        gvDatosMontoPolizas.Columns.Item("Fecha Emision").Visible = False
        gvDatosMontoPolizas.Columns.Item("NumeroPoliza").Visible = False
        gvDatosMontoPolizas.Columns.Item("TipoPoliza").Visible = True
        gvDatosMontoPolizas.Columns.Item("TipoPoliza").Width = 200
        gvDatosMontoPolizas.Columns.Item("Monto").Summary.Add(Data.SummaryItemType.Sum, "Monto", "{0:n2}")
    End Sub

    Private Sub CargarDatosTotalMontoSeguroFletes(ByVal IdEmpresa As Integer, ByVal NumeroPoliza As String)
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select     MP.NumeroPoliza,
                                                        SUM(MP.Fletes) As [Total Fletes],
                                                        SUM(MP.Seguros) As [Total Seguros]  
                                            From [dbo].[ciMLiquidacionPoliza] AS MP 
                                            Where MP.id_empresa = {0} AND 
                                            MP.NumeroPoliza = '{1}' AND 
                                            (MP.Seguros > 0.00 OR MP.Fletes > 0.00) 
                                            GROUP BY MP.NumeroPoliza,MP.Fletes,MP.Seguros", IdEmpresa, NumeroPoliza), "DetalleTotalMontoSeguroFletes")
        gvDatosMontosegurofletes.Columns.Clear()
        gcDatosMontosegurosfletes.DataSource = ds.Tables(0)
        gvDatosMontosegurofletes.GroupSummary.Add()
        gvDatosMontosegurofletes.Columns.Item("NumeroPoliza").Visible = False
        gvDatosMontosegurofletes.Columns.Item("Total Fletes").Visible = True
        gvDatosMontosegurofletes.Columns.Item("Total Seguros").Width = 95
        gvDatosMontosegurofletes.Columns.Item("Total Fletes").Width = 95
        gvDatosMontosegurofletes.Columns.Item("Total Fletes").Summary.Add(Data.SummaryItemType.Sum, "Total Fletes", "{0:n2}")
        gvDatosMontosegurofletes.Columns.Item("Total Seguros").Summary.Add(Data.SummaryItemType.Sum, "Total Seguros", "{0:n2}")
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs)
        Close()
    End Sub



    Private Sub xfConsultasMontos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatosTotalMontoSeguroFletes(IdEmpresa, Npoliza)
        CargarDatosDetalleTipoPoliza(IdEmpresa, Npoliza)
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As EventArgs) Handles WindowsUIButtonPanel1.Click
        Me.Close()
    End Sub
End Class