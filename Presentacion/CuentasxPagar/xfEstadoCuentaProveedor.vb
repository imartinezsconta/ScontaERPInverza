Imports DevExpress.DashboardCommon
Imports DevExpress.DataAccess.ConnectionParameters
Imports DevExpress.DataAccess.Sql
Imports Entidades
Imports Negocio

Public Class xfEstadoCuentaProveedor
    Dim objeCon As New eConexionBD
    Dim objnCon As New nConexionBD

    Private Sub xfEstadoCuentaProveedor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        objnCon.ConfigurarPlataformaBD(objeCon)
        CargarDataSource()
    End Sub

    Private Sub CargarDataSource()

        Dim connParameters As DataConnectionParametersBase = CreateConnectionParameters("MSSqlServer")
        Dim sqlDataSource As New DashboardSqlDataSource("sqlFacturas", connParameters)
        'sqlDataSource.Queries.Add(CreateQuery("Compras"))
        sqlDataSource.Queries.Add(CreateQuery("FacturasPago"))
        'sqlDataSource.Queries.Add(CreateQuery("Mora"))
        'sqlDataSource.Queries.Add(CreateQuery(""))
        sqlDataSource.Fill()
        DashboardDesigner1.Dashboard = CreateDashboard(sqlDataSource)
        DashboardDesigner1.Dashboard.Title.Text = "Tablero de Facturas por Compras - " & IdEmpresa & " - " & RazonSocial
        DashboardDesigner1.Dashboard.CurrencyCultureName = "en-us"

    End Sub

    Private Function CreateConnectionParameters(ByVal providerName As String) As DataConnectionParametersBase
        Select Case providerName
            Case "MSSqlServer"
                Return New MsSqlConnectionParameters() With {.ServerName = objeCon.ServidorBD, .DatabaseName = objeCon.BD, .AuthorizationType = MsSqlAuthorizationType.SqlServer, .UserName = objeCon.UsuarioBD, .Password = objeCon.PasswordBD}
            Case Else
                Return New XmlFileConnectionParameters() With {.FileName = "Data\sales-person.xml"}
        End Select
    End Function

    Private Function CreateQuery(ByVal builderName As String) As SqlQuery
        Select Case builderName
            Case "fluent"
                Return SelectQueryFluentBuilder.AddTable("SalesPersons").SelectColumns("CategoryName", "SalesPerson", "OrderDate", "ExtendedPrice").Build("Query 1")
            Case "Compras"
                Return New CustomSqlQuery() With {.Name = "Ventas", .Sql = String.Format("SELECT * FROM fProyeccionPagos({0},{1}})", IdEmpresa, Year(Now()))}
            Case "FacturasPago"
                Dim Cadena As String = String.Format("Select * From fProyeccionPagos({0},{1})", IdEmpresa, Year(Now()))
                Return New CustomSqlQuery() With {.Name = "VentasPagos", .Sql = Cadena}
            Case "Mora"
                Return New CustomSqlQuery() With {.Name = "Mora", .Sql = "SELECT * FROM vNivelMora"}
            Case Else
                Return New CustomSqlQuery() With {.Name = "Compras", .Sql = String.Format("SELECT * FROM fProyeccionPagos({0},{1}})", IdEmpresa, Year(Now()))}
        End Select
    End Function

    Private Function CreateDashboard(ByVal dataSource As IDashboardDataSource) As Dashboard
        Dim newDashboard As New Dashboard()
        newDashboard.DataSources.Add(dataSource)

        Try
            Dim st As New PointLabelOptions With {
                .ContentType = 4
            }

            'Dim chartFV As ChartDashboardItem = New ChartDashboardItem With {.DataSource = dataSource, .DataMember = "Ventas"}
            'chartFV.Name = "Gráfico de Facturas, IVA y Descuento x Mes x Año - Expresado en Dólares"
            'chartFV.Arguments.Add(New Dimension("MES", DateTimeGroupInterval.MonthYear))
            'chartFV.Panes.Add(New ChartPane())


            'Dim facturas As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("FacturaUSD"), .Name = "Facturas USD"}
            'facturas.PointLabelOptions.ContentType = st.ContentType
            'Dim impuesto As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("IVAUSD"), .Name = "IVA USD"}
            'impuesto.PointLabelOptions.ContentType = st.ContentType
            'Dim descuento As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("DescuentoUSD"), .Name = "Descuento USD"}
            'chartFV.Panes(0).Series.Add(facturas)
            'chartFV.Panes(0).Series.Add(impuesto)
            'chartFV.Panes(0).Series.Add(descuento)

            Dim chartFP As ChartDashboardItem = New ChartDashboardItem With {.DataSource = dataSource, .DataMember = "VentasPagos"}
            chartFP.Name = "Gráfico de Facturas de Crédito vs Pagos Recibidos x Mes x Año - Expresado en Dólares"
            'chartFP.Arguments.Add(New Dimension("CAMPO"))
            chartFP.Panes.Add(New ChartPane())
            Dim Ene As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("ENERO"), .Name = "ENERO"}
            Dim Feb As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("FEBRERO"), .Name = "FEBRERO"}
            Dim Mar As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("MARZO"), .Name = "MARZO"}
            Dim Abr As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("ABRIL"), .Name = "ABRIL"}
            Dim May As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("MAYO"), .Name = "MAYO"}
            Dim Jun As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("JUNIO"), .Name = "JUNIO"}
            Dim Jul As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("JULIO"), .Name = "JULIO"}
            Dim Ago As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("AGOSTO"), .Name = "AGOSTO"}
            Dim Sep As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("SEPTIEMBRE"), .Name = "SEPTIEMBRE"}
            Dim Oct As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("OCTUBRE"), .Name = "OCTUBRE"}
            Dim Nov As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("NOVIEMBRE"), .Name = "NOVIEMBRE"}
            Dim Dic As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("DICIEMBRE"), .Name = "DICIEMBRE"}

            Ene.PointLabelOptions.ContentType = st.ContentType
            Feb.PointLabelOptions.ContentType = st.ContentType
            Mar.PointLabelOptions.ContentType = st.ContentType
            Abr.PointLabelOptions.ContentType = st.ContentType
            May.PointLabelOptions.ContentType = st.ContentType
            Jun.PointLabelOptions.ContentType = st.ContentType
            Jul.PointLabelOptions.ContentType = st.ContentType
            Ago.PointLabelOptions.ContentType = st.ContentType
            Sep.PointLabelOptions.ContentType = st.ContentType
            Oct.PointLabelOptions.ContentType = st.ContentType
            Nov.PointLabelOptions.ContentType = st.ContentType
            Dic.PointLabelOptions.ContentType = st.ContentType

            'Dim pagos As New SimpleSeries(SimpleSeriesType.Bar) With {.Value = New Measure("PagosUSD"), .Name = "Pagos USD"}
            'pagos.PointLabelOptions.ContentType = st.ContentType
            chartFP.Panes(0).Series.Add(Ene)
            chartFP.Panes(0).Series.Add(Feb)
            chartFP.Panes(0).Series.Add(Mar)
            chartFP.Panes(0).Series.Add(Abr)
            chartFP.Panes(0).Series.Add(May)
            chartFP.Panes(0).Series.Add(Jun)
            chartFP.Panes(0).Series.Add(Jul)
            chartFP.Panes(0).Series.Add(Ago)
            chartFP.Panes(0).Series.Add(Sep)
            chartFP.Panes(0).Series.Add(Oct)
            chartFP.Panes(0).Series.Add(Nov)
            chartFP.Panes(0).Series.Add(Dic)
            'chartFP.Panes(0).Series.Add(pagos)

            'Dim piechart As PieDashboardItem = New PieDashboardItem _
            'With {.DataSource = dataSource, .DataMember = "Mora", .PieType = PieType.Donut, .LabelContentType = PieValueType.ArgumentValueAndPercent}

            'piechart.Name = "Gráfico de Pastel - Clasificación de Mora INVERZA"
            'piechart.Values.Add(New Measure("Cantidad Facturas"))
            'piechart.Values(0).Name = "Cantidad Facturas"
            'piechart.Arguments.Add(New Dimension("Mora"))
            'newDashboard.Items.AddRange(chartFV, chartFP, piechart) ', cards) ', grid)
            newDashboard.Items.AddRange(chartFP) ', cards) ', grid)
            Return newDashboard
        Catch ex As Exception
            MsgBox(ex.Message)
            Return newDashboard
        End Try
    End Function
End Class