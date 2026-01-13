Imports Negocio

Public Class xfColaboradorDetalleVacaciones

    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdNomina,
                                                    Q1.IdPlanilla,
                                                    Q1.IdEmpleado,
                                                    Q2.[Nombre Completo],
                                                    Q1.Fecha,
                                                    Q1.Acumular,
                                                    Q1.Disminuir,
                                                    Q1.Saldo,
                                                    Q1.Referencia
                                            From dhColaboradorDetalleVacaciones As Q1 
                                            Inner Join dhColaborador As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEmpleado = Q2.IdEmpleado
                                            Where Q1.id_empresa = {0} Order By Q1.id_empresa,Q1.IdNomina,
                                            Q1.IdPlanilla,Q1.IdEmpleado", IdEmpresa), "DV")
        gvRegistros.Columns.Clear()
        gcRegistros.DataSource = ds.Tables(0)
        gvRegistros.BestFitColumns()
    End Sub

    Private Sub xfTasaCambio_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub
End Class