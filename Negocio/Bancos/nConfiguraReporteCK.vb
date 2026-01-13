Public Class nConfiguraReporteCK
    Dim objnFG As New nFuncionesGenerales

    Public Function obtenerValoresReporteCk(idEmpresa As Integer, idReporte As Integer) As Dictionary(Of String, String)
        Dim valores As New Dictionary(Of String, String)
        Dim ds As New DataSet
        'and r.IdReporteCk = {2}
        ds = objnFG.Consultas(String.Format("select distinct
	                                            p.nombre,
	                                            coalesce(posicion, posicionInicial) as posicion
                                            from [bcPropiedadReporte] p
                                            left join dbo.bcReporte r
	                                            on p.[id_empresa] = r.[id_empresa]
                                                and r.IdReporte = {1}
                                            left join bcPropiedadReportePosicion rp
	                                            on rp.[id_empresa] = r.[id_empresa]
                                                and rp.[IdPropiedadReporte] = p.[IdPropiedadReporte]
	                                            and rp.idReporte = r.IdReporte
                                            where p.[id_empresa] = {0}
	                                            and r.idReporte = {1}
	                                            and p.Activo = 1
                                            union
                                            select nombre,
	                                            cast(altura AS varchar) as altura
                                            from bcReporteSeccion
                                            where id_empresa = {0}
	                                            and idReporte = {1}
                                            union
                                            select 'tipoPapel',
	                                            cast(TipoPapel as varchar)
                                            from bcReporte
                                            where id_empresa = {0}
	                                            and idReporte = {1}",
                                                idEmpresa, idReporte), "valores")

        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
            valores.Add(ds.Tables(0).Rows(i)(0).ToString(), ds.Tables(0).Rows(i)(1).ToString())
        Next

        Return valores
    End Function

    Public Function obtenerValoresReportePorBanco(idEmpresa As Integer, idBanco As Integer) As Dictionary(Of String, String)
        Dim valores As New Dictionary(Of String, String)
        Dim ds As New DataSet
        'and r.IdReporteCk = {2}
        ds = objnFG.Consultas(String.Format("select distinct p.nombre,
	                                            coalesce(posicion, posicionInicial) as posicion
                                            from [bcPropiedadReporte] p
                                            left join dbo.bcReporte r
	                                            on p.[id_empresa] = r.[id_empresa]
                                                and r.idBanco = {1}
                                            left join bcPropiedadReportePosicion rp
	                                            on rp.[id_empresa] = r.[id_empresa]
                                                and rp.[IdPropiedadReporte] = p.[IdPropiedadReporte]
	                                            and rp.idReporte = r.IdReporte
                                            where p.[id_empresa] = {0}
	                                            and r.idBanco = {1}
	                                            and p.Activo = 1",
                                                idEmpresa, idBanco), "valores")

        For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
            valores.Add(ds.Tables(0).Rows(i)(0).ToString(), ds.Tables(0).Rows(i)(1).ToString())
        Next

        Return valores
    End Function
End Class
