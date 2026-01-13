Imports System.IO
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid
Imports Negocio

Partial Public Class xffaAnalisisdeVentas
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarDatos()
        Dim ds As New DataSet
        Dim sFechaFI As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))
        Dim sFechaFF As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

        If deFechaInicial.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaInicial.Select()
        ElseIf deFechaFinal.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaFinal.Select()
        Else
            ds = objnFG.Consultas(String.Format("Select * 
                                                From dbo.[fImprimirReporteComisionesLocales]({0},'{1}','{2}');",
                                                IdEmpresa, sFechaFI, sFechaFF), "ComisionLocal")

            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)

            gvRegistros.GroupSummary.Add()
            gvRegistros.Columns.Item("CONTADO").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "CONTADO", "{0:n4}")
            gvRegistros.Columns.Item("CREDITO CORRIENTE").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "CREDITO CORRIENTE", "{0:n4}")
            gvRegistros.Columns.Item("DE 1 A 30 DIAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "DE 1 A 30 DIAS", "{0:n4}")
            gvRegistros.Columns.Item("DE 31 A 60 DIAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "DE 31 A 60 DIAS", "{0:n4}")
            gvRegistros.Columns.Item("DE 61 A MAS DIAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "DE 61 A MAS DIAS", "{0:n4}")
            gvRegistros.Columns.Item("VEHICULOS (MOTOS)").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "VEHICULOS (MOTOS)", "{0:n4}")

            gvRegistros.BestFitColumns()
        End If
    End Sub

    Private Sub CargarDatosExternos()
        Dim ds As New DataSet
        Dim sFechaFI As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))
        Dim sFechaFF As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

        If deFechaInicial.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaInicial.Select()
        ElseIf deFechaFinal.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaFinal.Select()
        Else
            ds = objnFG.Consultas(String.Format("Select * 
                                                From dbo.[fImprimirReporteComisionesRuteros]({0},'{1}','{2}');",
                                                IdEmpresa, sFechaFI, sFechaFF), "ComisionLocal")

            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)

            gvRegistros.GroupSummary.Add()
            gvRegistros.Columns.Item("CONTADO").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "CONTADO", "{0:n4}")
            gvRegistros.Columns.Item("CREDITO CORRIENTE").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "CREDITO CORRIENTE", "{0:n4}")
            gvRegistros.Columns.Item("DE 1 A 30 DIAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "DE 1 A 30 DIAS", "{0:n4}")
            gvRegistros.Columns.Item("DE 31 A 60 DIAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "DE 31 A 60 DIAS", "{0:n4}")
            gvRegistros.Columns.Item("DE 61 A MAS DIAS").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "DE 61 A MAS DIAS", "{0:n4}")
            gvRegistros.Columns.Item("VEHICULOS (MOTOS)").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "VEHICULOS (MOTOS)", "{0:n4}")

            gvRegistros.BestFitColumns()
        End If
    End Sub

    Private Sub CargarDatosDVM()
        Dim ds As New DataSet
        Dim sFechaFI As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))
        Dim sFechaFF As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

        If deFechaInicial.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaInicial.Select()
        ElseIf deFechaFinal.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaFinal.Select()
        Else
            ds = objnFG.Consultas(String.Format("
                SELECT
	                F.IdMarca, 
	                F.Marca, 
	                F.IdVendedor, 
	                F.Vendedor, 
	                F.Clasificacion, 
	                F.Contado,
	                F.[Crédito],
                    (F.Contado + F.[Crédito]) As [Total]
                FROM 
                (
	                SELECT 
		                IdMarca,
		                Marca,
		                IdVendedor,
		                [Nombre Completo] AS Vendedor,
		                Clasificacion,
		                COALESCE([Contado],0) AS [Contado],
		                COALESCE([Crédito],0) AS [Crédito]
	                FROM 
	                (
		                SELECT 
			                T.IdMarca, 
			                T.Marca, 
			                T.[Tipo Factura], 
			                T.IdVendedor, 
			                T.[Nombre Completo],
			                T.Clasificacion,
			                COALESCE(SUM(T.[Sub Total]),0) AS Venta
		                FROM 
		                (
			                SELECT	cce.IdMarca,
					                ccm.Marca,
					                ff.[Tipo Factura],
					                ff.IdVendedor,
					                fv.[Nombre Completo],
					                (
						                SELECT	cce2.Descripcion
						                FROM ciCatalogoEP AS cce2
						                WHERE cce2.id_empresa = ffd.id_empresa AND 
						                cce2.IdEquipoProducto = LEFT(ffd.IdEquipoProducto,2) AND 
						                cce2.Nivel = 1	
					                ) AS Clasificacion,
					                COALESCE(ffd.[Sub Total] - ffd.[Descuento Valor],0) AS [Sub Total]
			                FROM faFacturas AS ff
			                INNER JOIN faVendedores AS fv ON 
				                fv.id_empresa = ff.id_empresa AND 
				                fv.IdVendedor = ff.IdVendedor
			                INNER JOIN faFacturasDetalle AS ffd ON 
				                ffd.id_empresa = ff.id_empresa AND 
				                ffd.IdFactura = ff.IdFactura
			                INNER JOIN ciCatalogoEP AS cce ON 
				                cce.id_empresa = ffd.id_empresa AND 
				                cce.IdEquipoProducto = ffd.IdEquipoProducto
			                INNER JOIN ciCatalogoMarcas AS ccm ON 
				                ccm.id_empresa = cce.id_empresa AND 
				                ccm.IdMarca = cce.IdMarca	
			                WHERE ccm.id_empresa = {0} AND ff.Fecha BETWEEN '{1}' AND '{2}' AND ff.Anulada = 0
		                ) AS T
		                GROUP BY 
			                T.IdMarca, 
			                T.Marca, 
			                T.[Tipo Factura], 
			                T.IdVendedor, 
			                T.[Nombre Completo],
			                T.Clasificacion
	                ) AS W	
	                PIVOT (SUM(Venta) FOR [Tipo Factura] IN (
		                [Contado],
		                [Crédito]	
	                )) AS WP
                ) AS F
                WHERE (F.Contado > 0 AND F.[Crédito] > 0) OR 
                (F.Contado = 0 AND F.[Crédito] > 0) OR 
                (F.Contado > 0 AND F.[Crédito] = 0)
                ORDER BY F.Vendedor;",
            IdEmpresa, sFechaFI, sFechaFF), "ComisionDVM")

            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)

            gvRegistros.GroupSummary.Add()
            gvRegistros.Columns.Item("Contado").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Contado", "{0:n2}")
            gvRegistros.Columns.Item("Crédito").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Crédito", "{0:n2}")
            gvRegistros.Columns.Item("Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total", "{0:n2}")

            gvRegistros.BestFitColumns()
        End If
    End Sub

    'Private Sub CargarDatos(Opc As Integer)
    '    Dim ds As New DataSet
    '    Dim nST As New GridGroupSummaryItem()
    '    Dim nDe As New GridGroupSummaryItem()
    '    Dim nIV As New GridGroupSummaryItem()
    '    Dim nTo As New GridGroupSummaryItem()
    '    Dim nSa As New GridGroupSummaryItem()
    '    Dim nCo As New GridGroupSummaryItem()
    '    Dim nPr As New GridGroupSummaryItem()
    '    Dim nSe As New GridGroupSummaryItem()
    '    Dim nTe As New GridGroupSummaryItem()

    '    Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

    '    If deFechaFinal.EditValue = Nothing Then
    '        MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
    '        deFechaFinal.Focus()
    '    Else
    '        If Opc = 1 Then
    '            ds = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosClientes({0},'{1}') Order By IdCliente,Fecha ", IdEmpresa, sFecha), "AntiguedadSaldo")
    '        Else
    '            ds = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosClientesMN({0},'{1}') Order By IdCliente,Fecha ", IdEmpresa, sFecha), "AntiguedadSaldo")
    '        End If

    '        gvRegistros.Columns.Clear()
    '        gcRegistros.DataSource = ds.Tables(0)

    '        If Opc = 1 Then
    '            gvRegistros.Columns("Moneda").GroupIndex = 0
    '            gvRegistros.ExpandAllGroups()
    '        End If

    '        nST.FieldName = "Sub Total"
    '        nST.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nST.ShowInGroupColumnFooter = gvRegistros.Columns("Sub Total")
    '        nST.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nST)

    '        nDe.FieldName = "Descuento"
    '        nDe.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nDe.ShowInGroupColumnFooter = gvRegistros.Columns("Descuento")
    '        nDe.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nDe)

    '        nIV.FieldName = "IVA"
    '        nIV.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nIV.ShowInGroupColumnFooter = gvRegistros.Columns("IVA")
    '        nIV.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nIV)

    '        nTo.FieldName = "Total"
    '        nTo.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nTo.ShowInGroupColumnFooter = gvRegistros.Columns("Total")
    '        nTo.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nTo)

    '        nSa.FieldName = "Saldo"
    '        nSa.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nSa.ShowInGroupColumnFooter = gvRegistros.Columns("Saldo")
    '        nSa.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nSa)

    '        nCo.FieldName = "Corriente"
    '        nCo.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nCo.ShowInGroupColumnFooter = gvRegistros.Columns("Corriente")
    '        nCo.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nCo)

    '        nPr.FieldName = "1-30 días"
    '        nPr.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nPr.ShowInGroupColumnFooter = gvRegistros.Columns("1-30 días")
    '        nPr.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nPr)

    '        nSe.FieldName = "31-60 días"
    '        nSe.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nSe.ShowInGroupColumnFooter = gvRegistros.Columns("31-60 días")
    '        nSe.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nSe)

    '        nTe.FieldName = "Más de 61 días"
    '        nTe.SummaryType = DevExpress.Data.SummaryItemType.Sum
    '        nTe.ShowInGroupColumnFooter = gvRegistros.Columns("Más de 61 días")
    '        nTe.DisplayFormat = "{0:n2}"
    '        gvRegistros.GroupSummary.Add(nTe)

    '        If Opc = 0 Then
    '            gvRegistros.GroupSummary.Add()
    '            gvRegistros.Columns.Item("Dias").Summary.Add(DevExpress.Data.SummaryItemType.Average, "Dias", "{0:n2}")
    '            gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "{0:n2}")
    '            gvRegistros.Columns.Item("Descuento").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Descuento", "{0:n2}")
    '            gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "{0:n2}")
    '            gvRegistros.Columns.Item("Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total", "{0:n2}")
    '            gvRegistros.Columns.Item("Saldo").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Saldo", "{0:n2}")
    '            gvRegistros.Columns.Item("Corriente").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Corriente", "{0:n2}")
    '            gvRegistros.Columns.Item("1-30 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "1-30 días", "{0:n2}")
    '            gvRegistros.Columns.Item("31-60 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "31-60 días", "{0:n2}")
    '            gvRegistros.Columns.Item("Más de 61 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Más de 61 días", "{0:n2}")
    '        End If

    '        gvRegistros.BestFitColumns()
    '    End If
    'End Sub

    Private Sub CargarDatosResumidos(Opc As Integer)
        Dim ds As New DataSet
        Dim nST As New GridGroupSummaryItem()
        Dim nDe As New GridGroupSummaryItem()
        Dim nIV As New GridGroupSummaryItem()
        Dim nTo As New GridGroupSummaryItem()
        Dim nSa As New GridGroupSummaryItem()
        Dim nCo As New GridGroupSummaryItem()
        Dim nPr As New GridGroupSummaryItem()
        Dim nSe As New GridGroupSummaryItem()
        Dim nTe As New GridGroupSummaryItem()

        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
        Dim Ff = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

        If deFechaFinal.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaFinal.Focus()
        Else
            If Opc = 1 Then
                ds = objnFG.Consultas(String.Format("SELECT	ROW_NUMBER() OVER (ORDER BY fascm.IdCliente) AS Id,
                                                                                        fascm.IdCliente, 
		                                                                                fascm.[Razon Social], 
		                                                                                fascm.IdDepartamento,
      	                                                                                fascm.Departamento, 
      	                                                                                fascm.Moneda,
      	                                                                                SUM(fascm.[Sub Total]) AS [Sub Total], 
      	                                                                                SUM(fascm.Descuento) AS Descuento, 
      	                                                                                SUM(fascm.IVA) AS IVA,
      	                                                                                SUM(fascm.Total) AS Total, 
      	                                                                                SUM(fascm.Saldo) AS Saldo, 
      	                                                                                SUM(fascm.Corriente) AS Corriente, 
      	                                                                                SUM(fascm.[1-30 días]) AS [1-30 días],
      	                                                                                SUM(fascm.[31-60 días]) AS [31-60 días], 
      	                                                                                SUM(fascm.[Más de 61 días]) AS [Más de 61 días]
                                                                                FROM dbo.fAntiguedadSaldosClientes({0},'{1}') AS fascm
                                                                                GROUP BY	fascm.IdCliente, 
			                                                                                fascm.[Razon Social], 
			                                                                                fascm.IdDepartamento,
			                                                                                fascm.Departamento,
			                                                                                fascm.Moneda 
                                                                                Order By Moneda,IdCliente;", IdEmpresa, Ff), "SaldoClientes")
            Else
                ds = objnFG.Consultas(String.Format("SELECT	ROW_NUMBER() OVER (ORDER BY fascm.IdCliente) AS Id,
                                                                                        fascm.IdCliente, 
		                                                                                fascm.[Razon Social], 
		                                                                                fascm.IdDepartamento,
      	                                                                                fascm.Departamento, 
      	                                                                                fascm.Moneda,
      	                                                                                SUM(fascm.[Sub Total]) AS [Sub Total], 
      	                                                                                SUM(fascm.Descuento) AS Descuento, 
      	                                                                                SUM(fascm.IVA) AS IVA,
      	                                                                                SUM(fascm.Total) AS Total, 
      	                                                                                SUM(fascm.Saldo) AS Saldo, 
      	                                                                                SUM(fascm.Corriente) AS Corriente, 
      	                                                                                SUM(fascm.[1-30 días]) AS [1-30 días],
      	                                                                                SUM(fascm.[31-60 días]) AS [31-60 días], 
      	                                                                                SUM(fascm.[Más de 61 días]) AS [Más de 61 días]
                                                                                FROM dbo.fAntiguedadSaldosClientesMN({0},'{1}') AS fascm
                                                                                GROUP BY	fascm.IdCliente, 
			                                                                                fascm.[Razon Social], 
			                                                                                fascm.IdDepartamento,
			                                                                                fascm.Departamento,
			                                                                                fascm.Moneda 
                                                                                Order By Moneda,IdCliente;", IdEmpresa, Ff), "SaldoClientes")
            End If

            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)

            If Opc = 1 Then
                gvRegistros.Columns("Moneda").GroupIndex = 0
                gvRegistros.ExpandAllGroups()
            End If

            nST.FieldName = "Sub Total"
            nST.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nST.ShowInGroupColumnFooter = gvRegistros.Columns("Sub Total")
            nST.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nST)

            nDe.FieldName = "Descuento"
            nDe.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nDe.ShowInGroupColumnFooter = gvRegistros.Columns("Descuento")
            nDe.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nDe)

            nIV.FieldName = "IVA"
            nIV.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nIV.ShowInGroupColumnFooter = gvRegistros.Columns("IVA")
            nIV.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nIV)

            nTo.FieldName = "Total"
            nTo.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nTo.ShowInGroupColumnFooter = gvRegistros.Columns("Total")
            nTo.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nTo)

            nSa.FieldName = "Saldo"
            nSa.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nSa.ShowInGroupColumnFooter = gvRegistros.Columns("Saldo")
            nSa.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nSa)

            nCo.FieldName = "Corriente"
            nCo.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nCo.ShowInGroupColumnFooter = gvRegistros.Columns("Corriente")
            nCo.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nCo)

            nPr.FieldName = "1-30 días"
            nPr.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nPr.ShowInGroupColumnFooter = gvRegistros.Columns("1-30 días")
            nPr.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nPr)

            nSe.FieldName = "31-60 días"
            nSe.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nSe.ShowInGroupColumnFooter = gvRegistros.Columns("31-60 días")
            nSe.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nSe)

            nTe.FieldName = "Más de 61 días"
            nTe.SummaryType = DevExpress.Data.SummaryItemType.Sum
            nTe.ShowInGroupColumnFooter = gvRegistros.Columns("Más de 61 días")
            nTe.DisplayFormat = "{0:n2}"
            gvRegistros.GroupSummary.Add(nTe)

            If Opc = 0 Then
                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Sub Total", "{0:n2}")
                gvRegistros.Columns.Item("Descuento").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Descuento", "{0:n2}")
                gvRegistros.Columns.Item("IVA").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "IVA", "{0:n2}")
                gvRegistros.Columns.Item("Total").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total", "{0:n2}")
                gvRegistros.Columns.Item("Saldo").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Saldo", "{0:n2}")
                gvRegistros.Columns.Item("Corriente").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Corriente", "{0:n2}")
                gvRegistros.Columns.Item("1-30 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "1-30 días", "{0:n2}")
                gvRegistros.Columns.Item("31-60 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "31-60 días", "{0:n2}")
                gvRegistros.Columns.Item("Más de 61 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Más de 61 días", "{0:n2}")
            End If

            gvRegistros.BestFitColumns()
        End If
    End Sub

    Private Sub CargarDatosResumidosporZona(Opc As Integer)
        Dim ds As New DataSet

        Dim sFecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
        Dim Ff = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

        If deFechaFinal.EditValue = Nothing Then
            MsgBox("Debe seleccionar una fecha correcta, por favor verifique", vbOKOnly, "Advertencia")
            deFechaFinal.Focus()
        Else
            ds = objnFG.Consultas(String.Format(" 
                                SELECT
	                                ZonaGeografica, 
	                                COALESCE(SUM(Corriente),0) AS Corriente,
	                                COALESCE(SUM(T.[1-30 días]),0) AS [1-30 días], 
	                                COALESCE(SUM(T.[31-60 días]),0) AS [31-60 días], 
	                                COALESCE(SUM(T.[Más de 61 días]),0) AS [Más de 61 días],
	                                (
		                                COALESCE(SUM(Corriente),0) +
		                                COALESCE(SUM(T.[1-30 días]),0) +
		                                COALESCE(SUM(T.[31-60 días]),0) + 
		                                COALESCE(SUM(T.[Más de 61 días]),0)
	                                ) AS [Total Cartera]
                                FROM
                                (
	                                SELECT	fascm.IdCliente, 
			                                fascm.[Razon Social], 
			                                fascm.IdDepartamento,
      		                                fascm.Departamento, 
      		                                fascm.ZonaGeografica,
      		                                fascm.IdFactura, 
      		                                fascm.Moneda, 
      		                                fascm.NoFactura,
      		                                fascm.Fecha, 
      		                                fascm.IdVendedor, 
      		                                fascm.[Nombre Completo],
      		                                fascm.[Fecha Vencimiento], 
      		                                fascm.[Sub Total], 
      		                                fascm.Descuento, 
      		                                fascm.IVA,
      		                                fascm.Total, 
      		                                fascm.Saldo, 
      		                                fascm.Corriente, 
      		                                fascm.[1-30 días],
      		                                fascm.[31-60 días], 
      		                                fascm.[Más de 61 días], 
      		                                fascm.Dias
	                                FROM dbo.fAntiguedadSaldosClientesMN({0},'{1}') AS fascm
                                ) AS T
                                GROUP BY T.ZonaGeografica;",
                                IdEmpresa, Ff), "SaldoZona")

            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)

            gvRegistros.GroupSummary.Add()
            gvRegistros.Columns.Item("Corriente").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Corriente", "{0:n2}")
            gvRegistros.Columns.Item("1-30 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "1-30 días", "{0:n2}")
            gvRegistros.Columns.Item("31-60 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "31-60 días", "{0:n2}")
            gvRegistros.Columns.Item("Más de 61 días").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Más de 61 días", "{0:n2}")
            gvRegistros.Columns.Item("Total Cartera").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Total Cartera", "{0:n2}")

            gvRegistros.BestFitColumns()
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "DCI"
                    Try
                        CargarDatos()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "ICI"
                    Dim Ff As String
                    Dim Fi As String
                    Dim ds As New DataSet

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrComisionLocal

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Ff = String.Format("{2}/{1}/{0}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
                    Fi = String.Format("{2}/{1}/{0}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))

                    Try
                        Informe.DataSource = Nothing

                        If gvRegistros.RowCount = 0 Then
                            MsgBox("No hay datos que mostrar, verifique el período y visualice los datos", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Informe.DataSource = gvRegistros.DataSource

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
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xlPeriodoBC.Text = RazonSocial
                            Informe.xlPeriodoBG.Text = "Reporte de Comisiones (Vendedores Locales)"
                            Informe.xlPeriodo.Text = String.Format("Período del: {0} al {1}", Fi, Ff)
                            Informe.FilterString = gvRegistros.ActiveFilterString
                            Informe.xrlUsuario.Text = String.Format("Usuario: {0}", Usuario)
                            Informe.xrlFiltro.Text = UCase(gvRegistros.GetFilterDisplayText(gvRegistros.ActiveFilter))

                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
                Case "DCR"
                    Try
                        CargarDatosExternos()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "ICR"
                    Dim Ff As String
                    Dim Fi As String
                    Dim ds As New DataSet

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrComisionLocal

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Ff = String.Format("{2}/{1}/{0}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
                    Fi = String.Format("{2}/{1}/{0}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))

                    Try
                        Informe.DataSource = Nothing

                        If gvRegistros.RowCount = 0 Then
                            MsgBox("No hay datos que mostrar, verifique el período y visualice los datos", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Informe.DataSource = gvRegistros.DataSource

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
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xlPeriodoBC.Text = RazonSocial
                            Informe.xlPeriodoBG.Text = "Reporte de Comisiones (Vendedores Externos)"
                            Informe.xlPeriodo.Text = String.Format("Período del: {0} al {1}", Fi, Ff)
                            Informe.FilterString = gvRegistros.ActiveFilterString
                            Informe.xrlUsuario.Text = String.Format("Usuario: {0}", Usuario)
                            Informe.xrlFiltro.Text = UCase(gvRegistros.GetFilterDisplayText(gvRegistros.ActiveFilter))

                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
                Case "DVM"
                    Try
                        CargarDatosDVM()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "IVM"
                    Dim Ff As String
                    Dim Fi As String
                    Dim ds As New DataSet

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrVentasporMarca

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Ff = String.Format("{2}/{1}/{0}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
                    Fi = String.Format("{2}/{1}/{0}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))

                    Try
                        Informe.DataSource = Nothing

                        If gvRegistros.RowCount = 0 Then
                            MsgBox("No hay datos que mostrar, verifique el período y visualice los datos", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Informe.DataSource = gvRegistros.DataSource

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
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xlPeriodoBC.Text = RazonSocial
                            'Informe.xlPeriodoBG.Text = "Reporte de Comisiones (Vendedores Locales)"
                            Informe.xlPeriodo.Text = String.Format("Período del: {0} al {1}", Fi, Ff)
                            Informe.FilterString = gvRegistros.ActiveFilterString
                            Informe.xrlUsuario.Text = String.Format("Usuario: {0}", Usuario)
                            Informe.xrlFiltro.Text = UCase(gvRegistros.GetFilterDisplayText(gvRegistros.ActiveFilter))

                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
                Case "IGM"
                    Dim Ff As String
                    Dim Fi As String
                    Dim ds As New DataSet

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrVentasporMarcaGrafico With
                        {.DataSource = Nothing}

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Ff = String.Format("{2}/{1}/{0}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
                    Fi = String.Format("{2}/{1}/{0}", Format(Year(deFechaInicial.EditValue), "0000"), Format(Month(deFechaInicial.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaInicial.EditValue), "00"))

                    Try
                        Informe.DataSource = gvRegistros.DataSource
                        Informe.xrcHistograma.DataSource = objnFG.Consultas(String.Format("
                                SET DATEFORMAT DMY;
                                SELECT
	                                F.IdMarca, 
	                                F.Marca, 
	                                --F.IdVendedor, 
	                                --F.Vendedor, 
	                                --F.Clasificacion, 
	                                --F.Contado,
	                                --F.[Crédito],
                                    SUM((F.Contado + F.[Crédito])) As [Total]
                                FROM 
                                (
	                                SELECT 
		                                IdMarca,
		                                Marca,
		                                IdVendedor,
		                                [Nombre Completo] AS Vendedor,
		                                Clasificacion,
		                                COALESCE([Contado],0) AS [Contado],
		                                COALESCE([Crédito],0) AS [Crédito]
	                                FROM 
	                                (
		                                SELECT 
			                                T.IdMarca, 
			                                T.Marca, 
			                                T.[Tipo Factura], 
			                                T.IdVendedor, 
			                                T.[Nombre Completo],
			                                T.Clasificacion,
			                                COALESCE(SUM(T.[Sub Total]),0) AS Venta
		                                FROM 
		                                (
			                                SELECT	cce.IdMarca,
					                                ccm.Marca,
					                                ff.[Tipo Factura],
					                                ff.IdVendedor,
					                                fv.[Nombre Completo],
					                                (
						                                SELECT	cce2.Descripcion
						                                FROM ciCatalogoEP AS cce2
						                                WHERE cce2.id_empresa = ffd.id_empresa AND 
						                                cce2.IdEquipoProducto = LEFT(ffd.IdEquipoProducto,2) AND 
						                                cce2.Nivel = 1	
					                                ) AS Clasificacion,
					                                COALESCE(ffd.[Sub Total],0) AS [Sub Total]
			                                FROM faFacturas AS ff
			                                INNER JOIN faVendedores AS fv ON 
				                                fv.id_empresa = ff.id_empresa AND 
				                                fv.IdVendedor = ff.IdVendedor
			                                INNER JOIN faFacturasDetalle AS ffd ON 
				                                ffd.id_empresa = ff.id_empresa AND 
				                                ffd.IdFactura = ff.IdFactura
			                                INNER JOIN ciCatalogoEP AS cce ON 
				                                cce.id_empresa = ffd.id_empresa AND 
				                                cce.IdEquipoProducto = ffd.IdEquipoProducto
			                                INNER JOIN ciCatalogoMarcas AS ccm ON 
				                                ccm.id_empresa = cce.id_empresa AND 
				                                ccm.IdMarca = cce.IdMarca	
			                                WHERE ccm.id_empresa = {0} AND ff.Fecha BETWEEN '{1}' AND '{2}' AND ffd.Anulada = 0
		                                ) AS T
		                                GROUP BY 
			                                T.IdMarca, 
			                                T.Marca, 
			                                T.[Tipo Factura], 
			                                T.IdVendedor, 
			                                T.[Nombre Completo],
			                                T.Clasificacion
	                                ) AS W	
	                                PIVOT (SUM(Venta) FOR [Tipo Factura] IN (
		                                [Contado],
		                                [Crédito]	
	                                )) AS WP
                                ) AS F
                                WHERE (F.Contado > 0 AND F.[Crédito] > 0) OR 
                                (F.Contado = 0 AND F.[Crédito] > 0) OR 
                                (F.Contado > 0 AND F.[Crédito] = 0)
                                GROUP BY F.IdMarca, F.Marca;",
                            IdEmpresa, deFechaInicial.EditValue, deFechaFinal.EditValue), "ComisionDVM")
                        Informe.xrcVMCC.DataSource = objnFG.Consultas(String.Format("
                            SELECT
	                            F.IdMarca, 
	                            F.Marca, 
	                            --F.IdVendedor, 
	                            --F.Vendedor, 
	                            --F.Clasificacion, 
	                            SUM(F.Contado) AS [Contado],
	                            SUM(F.[Crédito]) AS [Crédito]
                            FROM 
                            (
	                            SELECT 
		                            IdMarca,
		                            Marca,
		                            IdVendedor,
		                            [Nombre Completo] AS Vendedor,
		                            Clasificacion,
		                            COALESCE([Contado],0) AS [Contado],
		                            COALESCE([Crédito],0) AS [Crédito]
	                            FROM 
	                            (
		                            SELECT 
			                            T.IdMarca, 
			                            T.Marca, 
			                            T.[Tipo Factura], 
			                            T.IdVendedor, 
			                            T.[Nombre Completo],
			                            T.Clasificacion,
			                            COALESCE(SUM(T.[Sub Total]),0) AS Venta
		                            FROM 
		                            (
			                            SELECT	cce.IdMarca,
					                            ccm.Marca,
					                            ff.[Tipo Factura],
					                            ff.IdVendedor,
					                            fv.[Nombre Completo],
					                            (
						                            SELECT	cce2.Descripcion
						                            FROM ciCatalogoEP AS cce2
						                            WHERE cce2.id_empresa = ffd.id_empresa AND 
						                            cce2.IdEquipoProducto = LEFT(ffd.IdEquipoProducto,2) AND 
						                            cce2.Nivel = 1	
					                            ) AS Clasificacion,
					                            COALESCE(ffd.[Sub Total],0) AS [Sub Total]
			                            FROM faFacturas AS ff
			                            INNER JOIN faVendedores AS fv ON 
				                            fv.id_empresa = ff.id_empresa AND 
				                            fv.IdVendedor = ff.IdVendedor
			                            INNER JOIN faFacturasDetalle AS ffd ON 
				                            ffd.id_empresa = ff.id_empresa AND 
				                            ffd.IdFactura = ff.IdFactura
			                            INNER JOIN ciCatalogoEP AS cce ON 
				                            cce.id_empresa = ffd.id_empresa AND 
				                            cce.IdEquipoProducto = ffd.IdEquipoProducto
			                            INNER JOIN ciCatalogoMarcas AS ccm ON 
				                            ccm.id_empresa = cce.id_empresa AND 
				                            ccm.IdMarca = cce.IdMarca	
			                            WHERE ccm.id_empresa = {0} AND ff.Fecha BETWEEN '{1}' AND '{2}' AND ffd.Anulada = 0
		                            ) AS T
		                            GROUP BY 
			                            T.IdMarca, 
			                            T.Marca, 
			                            T.[Tipo Factura], 
			                            T.IdVendedor, 
			                            T.[Nombre Completo],
			                            T.Clasificacion
	                            ) AS W	
	                            PIVOT (SUM(Venta) FOR [Tipo Factura] IN (
		                            [Contado],
		                            [Crédito]	
	                            )) AS WP
                            ) AS F
                            WHERE (F.Contado > 0 AND F.[Crédito] > 0) OR 
                            (F.Contado = 0 AND F.[Crédito] > 0) OR 
                            (F.Contado > 0 AND F.[Crédito] = 0)
                            GROUP BY F.IdMarca, F.Marca;
                        ", IdEmpresa, Fi, Ff), "GMCC")

                        Informe.xrcGMV.DataSource = objnFG.Consultas(String.Format("
                            SELECT
	                            F.IdMarca, 
	                            F.Marca, 
	                            F.IdVendedor, 
	                            F.Vendedor, 
	                            --F.Clasificacion, 
	                            SUM(F.Contado + F.[Crédito]) AS [Total]
                            FROM 
                            (
	                            SELECT 
		                            IdMarca,
		                            Marca,
		                            IdVendedor,
		                            [Nombre Completo] AS Vendedor,
		                            Clasificacion,
		                            COALESCE([Contado],0) AS [Contado],
		                            COALESCE([Crédito],0) AS [Crédito]
	                            FROM 
	                            (
		                            SELECT 
			                            T.IdMarca, 
			                            T.Marca, 
			                            T.[Tipo Factura], 
			                            T.IdVendedor, 
			                            T.[Nombre Completo],
			                            T.Clasificacion,
			                            COALESCE(SUM(T.[Sub Total]),0) AS Venta
		                            FROM 
		                            (
			                            SELECT	cce.IdMarca,
					                            ccm.Marca,
					                            ff.[Tipo Factura],
					                            ff.IdVendedor,
					                            fv.[Nombre Completo],
					                            (
						                            SELECT	cce2.Descripcion
						                            FROM ciCatalogoEP AS cce2
						                            WHERE cce2.id_empresa = ffd.id_empresa AND 
						                            cce2.IdEquipoProducto = LEFT(ffd.IdEquipoProducto,2) AND 
						                            cce2.Nivel = 1	
					                            ) AS Clasificacion,
					                            COALESCE(ffd.[Sub Total],0) AS [Sub Total]
			                            FROM faFacturas AS ff
			                            INNER JOIN faVendedores AS fv ON 
				                            fv.id_empresa = ff.id_empresa AND 
				                            fv.IdVendedor = ff.IdVendedor
			                            INNER JOIN faFacturasDetalle AS ffd ON 
				                            ffd.id_empresa = ff.id_empresa AND 
				                            ffd.IdFactura = ff.IdFactura
			                            INNER JOIN ciCatalogoEP AS cce ON 
				                            cce.id_empresa = ffd.id_empresa AND 
				                            cce.IdEquipoProducto = ffd.IdEquipoProducto
			                            INNER JOIN ciCatalogoMarcas AS ccm ON 
				                            ccm.id_empresa = cce.id_empresa AND 
				                            ccm.IdMarca = cce.IdMarca	
			                            WHERE ccm.id_empresa = {0} AND ff.Fecha BETWEEN '{1}' AND '{2}' AND ffd.Anulada = 0
		                            ) AS T
		                            GROUP BY 
			                            T.IdMarca, 
			                            T.Marca, 
			                            T.[Tipo Factura], 
			                            T.IdVendedor, 
			                            T.[Nombre Completo],
			                            T.Clasificacion
	                            ) AS W	
	                            PIVOT (SUM(Venta) FOR [Tipo Factura] IN (
		                            [Contado],
		                            [Crédito]	
	                            )) AS WP
                            ) AS F
                            WHERE (F.Contado > 0 AND F.[Crédito] > 0) OR 
                            (F.Contado = 0 AND F.[Crédito] > 0) OR 
                            (F.Contado > 0 AND F.[Crédito] = 0)
                            GROUP BY F.IdMarca, F.Marca, F.IdVendedor, F.Vendedor;
                        ", IdEmpresa, Fi, Ff), "GMV")

                        If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                            Informe.xprLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xprLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xprLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        'If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        Informe.Margins = Margenes

                        Informe.xrlEmpresa.Text = RazonSocial
                        'Informe.xrlTitulo.Text = "VENTA POR MARCA"
                        Informe.xrlPeriodo.Text = UCase(String.Format("Período del {0} al {1}",
                                                                          Fi,
                                                                          Ff))
                        Informe.FilterString = gvRegistros.ActiveFilterString
                        Informe.xrlCriterio.Text = UCase(gvRegistros.GetFilterDisplayText(gvRegistros.ActiveFilter))
                        Informe.xprLogo.Sizing = PictureSizeMode.Stretch

                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
                Case "Por Vendedor"
                    Dim Ff As String
                    Dim ds As New DataSet

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrAntiguedadSaldoVendedor

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

                    Try
                        Informe.DataSource = Nothing
                        'If rgOpcion.SelectedIndex = 1 Then
                        '    Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosClientes({0},'{1}') Order By Moneda,IdCliente,Fecha", IdEmpresa, Ff), "SaldoClientes")
                        'Else
                        '    Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosClientesMN({0},'{1}') Order By Moneda,IdCliente,Fecha", IdEmpresa, Ff), "SaldoClientes")
                        'End If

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
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Informe.gfCliente.Visible = False
                            'If rgOpcion.SelectedIndex = 1 Then
                            '    Informe.ghMoneda.Visible = True
                            '    Informe.gfMoneda.Visible = True
                            '    Informe.rfAntiguedad.Visible = False
                            'Else
                            '    Informe.ghMoneda.Visible = False
                            '    Informe.gfMoneda.Visible = False
                            '    Informe.rfAntiguedad.Visible = True
                            'End If
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xlPeriodo.Text = "(AL: " & Ff & ")"
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
                Case "Por Departamento"
                    'If gvRegistros.GetFocusedRowCellValue("IdCliente") = Nothing Then
                    '    MsgBox("Debe Seleccionar un Cliente para Imprimir el Informe", vbOKOnly, "Advertencia")
                    '    Exit Sub
                    'End If

                    Dim Ff As String
                    Dim fRotulo As String
                    Dim ds As New DataSet

                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
                    Dim Informe As New xrAntiguedadSaldoDepartamento

                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Ff = String.Format("{0}/{1}/{2}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))
                    fRotulo = String.Format("{2}/{1}/{0}", Format(Year(deFechaFinal.EditValue), "0000"), Format(Month(deFechaFinal.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFinal.EditValue), "00"))

                    Try
                        Informe.DataSource = Nothing
                        'If rgOpcion.SelectedIndex = 1 Then
                        '    Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosClientes({0},'{1}') Order By Moneda,IdCliente,Fecha", IdEmpresa, Ff), "SaldoClientes")
                        'Else
                        '    Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fAntiguedadSaldosClientesMN({0},'{1}') Order By Moneda,IdCliente,Fecha", IdEmpresa, Ff), "SaldoClientes")
                        'End If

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
                            Dim Reporte As New xfReportes
                            Informe.Margins = Margenes
                            Informe.gfCliente.Visible = False
                            'If rgOpcion.SelectedIndex = 1 Then
                            '    Informe.ghMoneda.Visible = True
                            '    Informe.gfMoneda.Visible = True
                            '    Informe.rfAntiguedad.Visible = False
                            'Else
                            '    Informe.ghMoneda.Visible = False
                            '    Informe.gfMoneda.Visible = False
                            '    Informe.rfAntiguedad.Visible = True
                            'End If
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.xrRazonSocial.Text = RazonSocial
                            Informe.xlPeriodo.Text = "(AL: " & fRotulo & ")"
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.Show(Me)
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        DialogodeEspera.Close()
                        MsgBox(ex.Message, vbOKOnly, "Advertencia")
                    End Try
            End Select
            ModuloAccesado = 6
            CargarFechas(ModuloAccesado, deFechaInicial.EditValue, deFechaFinal.EditValue, True)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xffaAnalisisdeVentas_Load(sender As Object, e As EventArgs) Handles Me.Load
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFechaInicial.EditValue, deFechaFinal.EditValue, False)
    End Sub
End Class
