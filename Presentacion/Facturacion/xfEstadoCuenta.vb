Imports DevExpress.DashboardCommon
Imports DevExpress.DataAccess.ConnectionParameters
Imports DevExpress.DataAccess.Sql
Imports Entidades
Imports Negocio

Public Class xfEstadoCuenta
    Dim objeCon As New eConexionBD
    Dim objnCon As New nConexionBD

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub xfEstadoCuenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        objnCon.ConfigurarPlataformaBD(objeCon)
        CargarDataSource()
        CargarAP()
    End Sub

    Private Sub CargarDataSource()

        Dim connParameters As DataConnectionParametersBase = CreateConnectionParameters("MSSqlServer")
        Dim sqlDataSource As New DashboardSqlDataSource("sqlFacturas", connParameters)
        sqlDataSource.Queries.Add(CreateQuery("Facturas"))
        sqlDataSource.Queries.Add(CreateQuery("FacturasPago"))
        sqlDataSource.Queries.Add(CreateQuery("Mora"))
        sqlDataSource.Fill()
        DashboardDesigner1.Dashboard = CreateDashboard(sqlDataSource)
        DashboardDesigner1.Dashboard.Title.Text = "Tablero de Facturas por Venta de Servicios INVERZA"
        DashboardDesigner1.Dashboard.CurrencyCultureName = "en-us"

    End Sub

    Private Function CreateConnectionParameters(ByVal providerName As String) As DataConnectionParametersBase
        Select Case providerName
            Case "MSSqlServer"
                'Return New MsSqlConnectionParameters() With {.ServerName = "localhost", .DatabaseName = "CentinelaInverza", .AuthorizationType = MsSqlAuthorizationType.SqlServer, .UserName = "sa", .Password = "a123456."}
                Return New MsSqlConnectionParameters() With {.ServerName = objeCon.ServidorBD, .DatabaseName = objeCon.BD, .AuthorizationType = MsSqlAuthorizationType.SqlServer, .UserName = objeCon.UsuarioBD, .Password = objeCon.PasswordBD}
            Case Else
                Return New XmlFileConnectionParameters() With {.FileName = "Data\sales-person.xml"}
        End Select
    End Function

    Private Function CreateQuery(ByVal builderName As String) As SqlQuery
        Select Case builderName
            Case "fluent"
                Return SelectQueryFluentBuilder.AddTable("SalesPersons").SelectColumns("CategoryName", "SalesPerson", "OrderDate", "ExtendedPrice").Build("Query 1")
            Case "Facturas"
                Return New CustomSqlQuery() With {.Name = "Ventas", .Sql = "SELECT * FROM vFacturasxMes"}
            Case "FacturasPago"
                Return New CustomSqlQuery() With {.Name = "VentasPagos", .Sql = "SELECT * FROM vFacturasPagosxMes"}
            Case "Mora"
                Return New CustomSqlQuery() With {.Name = "Mora", .Sql = "SELECT * FROM vNivelMora"}
            Case Else
                Return New CustomSqlQuery() With {.Name = "Ventas", .Sql = String.Format("SELECT CASE WHEN MONTH(ff.Fecha) = 1 THEN '01-ENERO'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 2 THEN '02-FEBRERO'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 3 THEN '03-MARZO'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 4 THEN '04-ABRIL'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 5 THEN '05-MAYO'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 6 THEN '06-JUNIO'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 7 THEN '07-JULIO'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 8 THEN '08-AGOSTO'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 9 THEN '09-SEPTIEMBRE'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 10 THEN '10-OCTUBRE'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 11 THEN '11-NOVIEMBRE'" &
                                                                                        "WHEN MONTH(ff.Fecha) = 12 THEN '12-DICIEMBRE' END AS MES," &
                                                                                    "COALESCE(CASE WHEN MONTH(ff.Fecha) = 1 THEN SUM(ff.[Total Factura USD]) " &
                                                                                        "WHEN MONTH(ff.Fecha) = 2 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 3 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 4 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 5 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 6 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 7 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 8 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 9 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 10 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 11 THEN SUM(ff.[Total Factura USD])" &
                                                                                        "WHEN  MONTH(ff.Fecha) = 12 THEN SUM(ff.[Total Factura USD]) " &
                                                                                        "END,0) AS FacturaUSD," &
                                                                                    "COALESCE(CASE WHEN MONTH(ff.Fecha) = 1 THEN SUM(ff.[IVA USD]) " &
                                                                                        "WHEN MONTH(ff.Fecha) = 2 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 3 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 4 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 5 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 6 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 7 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 8 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 9 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 10 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN MONTH(ff.Fecha) = 11 THEN SUM(ff.[IVA USD])" &
                                                                                        "WHEN  MONTH(ff.Fecha) = 12 THEN SUM(ff.[IVA USD])" &
                                                                                    "END,0) AS IVAUSD " &
                                                                            "FROM faFacturas AS ff " &
                                                                            "WHERE ff.Pagada = 0 AND ff.Anulada = 0 AND YEAR(ff.Fecha) = {0} " &
                                                                            "GROUP BY ff.Fecha", Year(Now()))}
        End Select
    End Function

    Private Function CreateDashboard(ByVal dataSource As IDashboardDataSource) As Dashboard
        Dim newDashboard As New Dashboard()
        newDashboard.DataSources.Add(dataSource)

        Try
            'Dim cards As CardDashboardItem = New CardDashboardItem With {.DataSource = dataSource, .DataMember = "Ventas"}
            ''cards.DataSource = dataSource

            'Dim card As New Card()
            'card.ActualValue = New Measure("FacturaUSD")
            'card.TargetValue = New Measure("IVAUSD")
            'cards.Cards.Add(card)

            '' Specifies dimensions that provides data for a card dashboard item series.
            'cards.SeriesDimensions.Add(New Dimension("MES"))
            'cards.InteractivityOptions.IsDrillDownEnabled = True

            Dim chartFV As ChartDashboardItem = New ChartDashboardItem With {.DataSource = dataSource, .DataMember = "Ventas"}
            chartFV.Name = "Gráfico de Facturas, IVA y Descuento x Mes x Año - Expresado en Dólares"
            chartFV.Arguments.Add(New Dimension("MES", DateTimeGroupInterval.MonthYear))
            chartFV.Panes.Add(New ChartPane())
            Dim st As New PointLabelOptions With {
                .ContentType = 4
            }
            Dim facturas As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("FacturaUSD"), .Name = "Facturas USD"}
            facturas.PointLabelOptions.ContentType = st.ContentType
            Dim impuesto As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("IVAUSD"), .Name = "IVA USD"}
            impuesto.PointLabelOptions.ContentType = st.ContentType
            Dim descuento As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("DescuentoUSD"), .Name = "Descuento USD"}
            chartFV.Panes(0).Series.Add(facturas)
            chartFV.Panes(0).Series.Add(impuesto)
            chartFV.Panes(0).Series.Add(descuento)

            Dim chartFP As ChartDashboardItem = New ChartDashboardItem With {.DataSource = dataSource, .DataMember = "VentasPagos"}
            chartFP.Name = "Gráfico de Facturas de Crédito vs Pagos Recibidos x Mes x Año - Expresado en Dólares"
            chartFP.Arguments.Add(New Dimension("MES", DateTimeGroupInterval.MonthYear))
            chartFP.Panes.Add(New ChartPane())
            Dim facturasc As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("FacturaUSD"), .Name = "Factura USD"}
            facturasc.PointLabelOptions.ContentType = st.ContentType
            Dim pagos As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("PagosUSD"), .Name = "Pagos USD"}
            pagos.PointLabelOptions.ContentType = st.ContentType
            chartFP.Panes(0).Series.Add(facturasc)
            chartFP.Panes(0).Series.Add(pagos)

            Dim piechart As PieDashboardItem = New PieDashboardItem _
            With {.DataSource = dataSource, .DataMember = "Mora", .PieType = PieType.Donut, .LabelContentType = PieValueType.ArgumentValueAndPercent}

            piechart.Name = "Gráfico de Pastel - Clasificación de Mora INVERZA"
            piechart.Values.Add(New Measure("Cantidad Facturas"))
            piechart.Values(0).Name = "Cantidad Facturas"
            piechart.Arguments.Add(New Dimension("Mora"))
            'piechart.SeriesDimensions.Add(New Dimension("Mora"))

            'Dim grid As GridDashboardItem = New GridDashboardItem With {.DataSource = dataSource, .DataMember = "Ventas"}
            'grid.Columns.Add(New GridDimensionColumn(New Dimension("IdFactura")))
            'grid.Columns.Add(New GridMeasureColumn(New Measure("FacturaUSD")))
            newDashboard.Items.AddRange(chartFV, chartFP, piechart) ', cards) ', grid)
            Return newDashboard
        Catch ex As Exception
            MsgBox(ex.Message)
            Return newDashboard
        End Try
    End Function


End Class