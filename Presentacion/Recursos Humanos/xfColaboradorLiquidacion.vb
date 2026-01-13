Imports Negocio

Partial Public Class xfColaboradorLiquidacion
    Dim objNegFG As New nFuncionesGenerales

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As EventArgs) Handles WindowsUIButtonPanel1.Click
        Hide()
    End Sub

    Public Sub cargaRegistros(idLiquidacion As Integer, idEmpleado As Integer)
        Dim ds As New DataSet

        Try
            gcvDeduccion.Columns.Clear()
            ds = objNegFG.Consultas(String.Format("
                SELECT d.Descripcion
                    ,[Cantidad]
                    ,[Total]
                FROM [dbo].[dhLiquidacionDeducciones] l
                inner join dhDeducciones d on d.IdDeduccion = l.IdDeduccion
                where d.id_empresa = {0} and IdLiquidacion = {1} and IdEmpleado = {2}", IdEmpresa, idLiquidacion, idEmpleado), "deduccion")
            If ds.Tables(0).Rows.Count > 0 Then
                gcDeduccion.DataSource = ds.Tables(0)
                gcvDeduccion.BestFitColumns()
                gcvDeduccion.OptionsBehavior.Editable = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub cargaRegistrosPrestamo(idLiquidacion As Integer, idEmpleado As Integer)
        Dim ds As New DataSet

        Try
            gcvPrestamo.Columns.Clear()
            ds = objNegFG.Consultas(String.Format("
                select Clasificacion as Clasificación, [Fecha Prestamo] as [Fecha Préstamo], [Monto Prestamo] as [Monto Préstamo], [Total Pagado]
                from dbo.dhLiquidacionPrestamo lp
                where lp.id_empresa = {0} and lp.IdLiquidacion = {1} and lp.IdEmpleado = {2}", IdEmpresa, idLiquidacion, idEmpleado), "prestamo")
            If ds.Tables(0).Rows.Count > 0 Then
                gcPrestamo.DataSource = ds.Tables(0)
                gcvPrestamo.BestFitColumns()
                gcvPrestamo.OptionsBehavior.Editable = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
