Imports System.ComponentModel
Imports System.IO
Imports DevExpress
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Entidades
Imports Negocio

Public Class xfafActivoFijo
    Dim objnFG As New nFuncionesGenerales
    Dim objnAF As New nActivoFijo
    Dim Moneda As String = String.Empty
    Dim _IdLoteActivo As Integer = 0
    Dim Cerrando As Boolean = False
    Dim ColumnaModificad As String = ""
    Dim dVidaUtil As Double = 1

    Dim _SubTotalDetalle As Double = 0
    Dim _IVADetalle As Double = 0
    Dim _SubTotalDetalleUSD As Double = 0
    Dim _IVADetalleUSD As Double = 0

#Region "Metodos"

    Private Sub CargarListado()
        Dim ds As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            ds = objnFG.Consultas(String.Format("SELECT AF.[id_empresa]
                                                      ,[IdLoteActivo]
                                                      ,[Descripcion]
                                                      ,[Fecha Compra]
                                                      ,[No Factura]
                                                      ,[No Cheque]
                                                      --,P.[IdProveedor]
                                                      ,PC.[TipoProveedor]
                                                      ,P.[Razon Social]
                                                      ,[Fecha Ingreso]
                                                      ,[Moneda]
                                                      ,[Tasa Cambio]
                                                      ,IIF(Moneda='C$', [Sub Total C$], 0) [Sub Total C$]
                                                      ,IIF(Moneda='C$', [IVA C$], 0) [IVA C$]
                                                      ,IIF(Moneda='C$', [Total C$], 0) [Total C$]
                                                      ,IIF(Moneda='USD$', [Sub Total USD$], 0) [Sub Total USD$]
                                                      ,IIF(Moneda='USD$', [IVA USD$], 0) [IVA USD$]
                                                      ,IIF(Moneda='USD$', [Total USD$], 0) [Total USD$]
                                                      ,Case When [Aplicado CxP] Is Null Then 0 Else [Aplicado CxP] End As [Aplicado CxP]
                                                      ,Case When [Id Compra] Is Null Then '' Else [Id Compra] End As [Id Compra]
                                                      ,[Carga Inicial]
                                                  FROM [dbo].[afActivosFijos] AF 
                                                  INNER JOIN ciProveedoresClasificacion PC ON 
                                                    AF.id_empresa = PC.id_empresa AND
                                                    AF.IdProveedor = PC.TipoProveedor
                                                  INNER JOIN ciProveedores P ON
                                                    PC.id_empresa = P.id_empresa AND
                                                    PC.IdProveedor = P.IdProveedor
                                          WHERE AF.id_empresa = {0} AND 
                                          AF.[Fecha Ingreso] >= '{1}' AND 
                                          AF.[Fecha Ingreso] <= '{2}'", IdEmpresa, Fi, Ff), "afActivosFijos")
            If ds.Tables(0).Rows.Count > 0 Then
                gcRegistros.DataSource = ds.Tables("afActivosFijos")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns("TipoProveedor").Visible = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarComboBoxes()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Q1.TipoProveedor,
                                                    Q1.IdTipoProveedor,
                                                    Q3.Descripcion As [Tipo Proveedor],
                                                    Q2.* 
                                            From ciProveedoresClasificacion As Q1
                                            Inner Join ciProveedores As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.IdProveedor = Q2.IdProveedor
                                            Inner Join ciTipoProveedor As Q3 On 
                                                Q1.IdTipoProveedor = Q3.IdTipoProveedor And 
                                                Q1.id_empresa = Q3.id_empresa
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Proveedores")
            gluevProveedor.Columns.Clear()
            glueProveedor.Properties.DataSource = ds.Tables(0)
            glueProveedor.Properties.ValueMember = "TipoProveedor"
            glueProveedor.Properties.DisplayMember = "Razon Social"
            gluevProveedor.OptionsView.ColumnAutoWidth = False
            gluevProveedor.BestFitColumns()
            glueProveedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdLoteActivo As Integer)
        Dim ds As New DataSet

        Try
            'Carga el combo de clasificaciones
            ds = objnFG.Consultas(String.Format("Select  Clasificacion
                                                    ,ClasificacionPadre
                                                    ,Nivel
                                                    ,Descripcion
                                                    ,VidaUtil
                                                    ,Transaccional
                                                    ,Activa
                                                    ,CCActivo
                                                    ,CCDepAcum
                                                    ,CCGastosDep
                                                    ,CCGananciaVenta
                                                    ,CCPerdidaVenta
                                                    ,CCCaja
                                                    ,CCRevaluacion
                                            from afClasificacion 
                                            Where id_empresa = {0} Order By Clasificacion", IdEmpresa), "afClasificacion")
            riglueClasificacion.View.Columns.Clear()
            riglueClasificacion.DataSource = ds.Tables(0)
            riglueClasificacion.ValueMember = "Clasificacion"
            riglueClasificacion.DisplayMember = "Descripcion"
            riglueClasificacion.View.OptionsView.ColumnAutoWidth = False
            rigluevClasificacion.BestFitColumns()
            riglueClasificacion.BestFitMode = BestFitMode.BestFitResizePopup

            Dim editEntero As New RepositoryItemTextEdit()
            editEntero.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            editEntero.Mask.EditMask = "n0"
            editEntero.DisplayFormat.FormatType = FormatType.Numeric
            editEntero.DisplayFormat.FormatString = "n0"
            editEntero.EditFormat.FormatType = FormatType.Numeric
            editEntero.EditFormat.FormatString = "n0"

            Dim editNumerico As New RepositoryItemTextEdit()
            editNumerico.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            editNumerico.Mask.EditMask = "n2"
            editNumerico.DisplayFormat.FormatType = FormatType.Numeric
            editNumerico.DisplayFormat.FormatString = "n2"
            editNumerico.EditFormat.FormatType = FormatType.Numeric
            editNumerico.EditFormat.FormatString = "n2"


            'Carga detalle del activo
            ds = objnFG.Consultas(String.Format("SELECT    [id_empresa]
                                                      ,[IdLoteActivo]
                                                      ,[IdLoteDetalle] ID
                                                      ,[Descripcion] [Nombre Activo]
                                                      ,[No Factura]
                                                      ,[No Cheque]
                                                      ,[Nombre Proveedor]
                                                      ,[Clasificacion]
                                                      ,[Estado]
                                                      ,[Etiqueta]
                                                      ,[Fecha Compra]
                                                      ,[Vida Util]
                                                      ,[Cantidad]
												      ,[Sub Total]
                                                      ,[Depreciacion Acum Inicial]
													  ,[IVA]
                                                      ,[Valor Compra]
													  ,[Sub Total USD$]
                                                      ,[Depreciacion Acum Inicial USD$]
													  ,[IVA USD$]
													  ,[Valor Compra USD$]
                                                      ,[Valor Revaluacion]
                                                      ,[Valor Residual]
                                                      ,[Depreciacion Anual] [Dep. Anual]
                                                      ,[Depreciacion Mensual] [Dep. Mensual]
                                                      ,[Depreciacion Acumulada] [Dep. Acumulada]
                                                      ,[Depreciacion Anual USD$] [Dep. Anual USD$]
                                                      ,[Depreciacion Mensual USD$] [Dep. Mensual USD$]
                                                      ,[Depreciacion Acumulada USD$] [Dep. Acumulada USD$]
                                                      ,[Valor Libros]
                                                      ,[No VIN]
                                                      ,[No Motor]
                                                      ,[Chasis]
                                                      ,[Placa]
                                                      ,[Modelo]
                                                      ,[Marca]
                                                      ,[Serie]
                                                FROM [dbo].[afActivosFijosDetalle]
                                                Where id_empresa = {0} And IdLoteActivo = {1}", IdEmpresa, IdLoteActivo), "ActivoFijoDetalle")
            gvDetalleActivoFijo.Columns.Clear()
            gcDetalleActivoFijo.DataSource = ds.Tables(0)
            gvDetalleActivoFijo.Columns("id_empresa").Visible = False
            gvDetalleActivoFijo.Columns("IdLoteActivo").Visible = False
            gvDetalleActivoFijo.Columns("ID").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("ID").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("ID").ColumnEdit = editEntero
            gvDetalleActivoFijo.Columns("ID").Width = 40
            gvDetalleActivoFijo.Columns("ID").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("ID").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("ID").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Nombre Activo").Width = 160
            gvDetalleActivoFijo.Columns("Nombre Activo").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center

            gvDetalleActivoFijo.Columns("No Factura").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("No Factura").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("No Factura").ColumnEdit = editEntero
            gvDetalleActivoFijo.Columns("No Factura").Width = 100
            gvDetalleActivoFijo.Columns("No Factura").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("No Factura").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("No Factura").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("No Cheque").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("No Cheque").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("No Cheque").ColumnEdit = editEntero
            gvDetalleActivoFijo.Columns("No Cheque").Width = 100
            gvDetalleActivoFijo.Columns("No Cheque").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("No Cheque").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("No Cheque").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Nombre Proveedor").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Nombre Proveedor").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Nombre Proveedor").ColumnEdit = editEntero
            gvDetalleActivoFijo.Columns("Nombre Proveedor").Width = 160
            gvDetalleActivoFijo.Columns("Nombre Proveedor").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Nombre Proveedor").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Nombre Proveedor").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Clasificacion").ColumnEdit = riglueClasificacion
            gvDetalleActivoFijo.Columns("Clasificacion").Width = 120

            gvDetalleActivoFijo.Columns("Estado").Width = 50
            gvDetalleActivoFijo.Columns("Estado").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
            gvDetalleActivoFijo.Columns("Estado").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center

            gvDetalleActivoFijo.Columns("Etiqueta").Width = 120
            gvDetalleActivoFijo.Columns("Etiqueta").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
            gvDetalleActivoFijo.Columns("Etiqueta").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Etiqueta").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Fecha Compra").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Fecha Compra").Width = 80
            gvDetalleActivoFijo.Columns("Fecha Compra").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center
            gvDetalleActivoFijo.Columns("Fecha Compra").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center
            gvDetalleActivoFijo.Columns("Fecha Compra").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Vida Util").Width = 50
            'gvDetalleActivoFijo.Columns("Vida Util").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            'gvDetalleActivoFijo.Columns("Vida Util").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Vida Util").ColumnEdit = editEntero
            gvDetalleActivoFijo.Columns("Vida Util").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Vida Util").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Vida Util").AppearanceCell.BackColor = Color.LightGray
            gvDetalleActivoFijo.Columns("Vida Util").OptionsColumn.AllowEdit = False

            gvDetalleActivoFijo.Columns("Cantidad").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Cantidad").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Cantidad").ColumnEdit = editEntero
            gvDetalleActivoFijo.Columns("Cantidad").Width = 55
            gvDetalleActivoFijo.Columns("Cantidad").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Cantidad").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Cantidad").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Sub Total").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Sub Total").Width = 100
            gvDetalleActivoFijo.Columns("Sub Total").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Sub Total").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial").Width = 120
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("IVA").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("IVA").Width = 100
            gvDetalleActivoFijo.Columns("IVA").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("IVA").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

            gvDetalleActivoFijo.Columns("Valor Compra").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Valor Compra").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Valor Compra").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Valor Compra").Width = 100
            gvDetalleActivoFijo.Columns("Valor Compra").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Compra").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Compra").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Sub Total USD$").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Sub Total USD$").Width = 100
            gvDetalleActivoFijo.Columns("Sub Total USD$").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Sub Total USD$").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial USD$").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial USD$").OptionsColumn.AllowEdit = False

            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial USD$").Width = 120
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial USD$").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial USD$").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Depreciacion Acum Inicial USD$").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("IVA USD$").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("IVA USD$").Width = 100
            gvDetalleActivoFijo.Columns("IVA USD$").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("IVA USD$").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

            gvDetalleActivoFijo.Columns("Valor Compra USD$").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Valor Compra USD$").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Valor Compra USD$").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Valor Compra USD$").Width = 100
            gvDetalleActivoFijo.Columns("Valor Compra USD$").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Compra USD$").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Compra USD$").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Valor Revaluacion").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Valor Revaluacion").Width = 100
            gvDetalleActivoFijo.Columns("Valor Revaluacion").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Revaluacion").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

            gvDetalleActivoFijo.Columns("Valor Residual").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Valor Residual").Width = 100
            gvDetalleActivoFijo.Columns("Valor Residual").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Residual").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far

            gvDetalleActivoFijo.Columns("Dep. Anual").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Dep. Anual").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Dep. Anual").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Dep. Anual").Width = 100
            gvDetalleActivoFijo.Columns("Dep. Anual").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Anual").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Anual").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Dep. Mensual").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Dep. Mensual").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Dep. Mensual").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Dep. Mensual").Width = 100
            gvDetalleActivoFijo.Columns("Dep. Mensual").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Mensual").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Mensual").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Dep. Acumulada").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Dep. Acumulada").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Dep. Acumulada").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Dep. Acumulada").Width = 100
            gvDetalleActivoFijo.Columns("Dep. Acumulada").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Acumulada").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Acumulada").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Dep. Anual USD$").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Dep. Anual USD$").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Dep. Anual USD$").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Dep. Anual USD$").Width = 100
            gvDetalleActivoFijo.Columns("Dep. Anual USD$").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Anual USD$").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Anual USD$").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Dep. Mensual USD$").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Dep. Mensual USD$").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Dep. Mensual USD$").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Dep. Mensual USD$").Width = 100
            gvDetalleActivoFijo.Columns("Dep. Mensual USD$").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Mensual USD$").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Mensual USD$").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").OptionsColumn.AllowFocus = False
            gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").Width = 100
            gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("Valor Libros").ColumnEdit = editNumerico
            gvDetalleActivoFijo.Columns("Valor Libros").OptionsColumn.AllowEdit = False
            gvDetalleActivoFijo.Columns("Valor Libros").Width = 100
            gvDetalleActivoFijo.Columns("Valor Libros").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Libros").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Libros").Width = 100
            gvDetalleActivoFijo.Columns("Valor Libros").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Libros").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far
            gvDetalleActivoFijo.Columns("Valor Libros").AppearanceCell.BackColor = Color.LightGray

            gvDetalleActivoFijo.Columns("No VIN").Width = 100
            gvDetalleActivoFijo.Columns("No VIN").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("No VIN").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

            gvDetalleActivoFijo.Columns("No Motor").Width = 100
            gvDetalleActivoFijo.Columns("No Motor").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("No Motor").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

            gvDetalleActivoFijo.Columns("Chasis").Width = 100
            gvDetalleActivoFijo.Columns("Chasis").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("Chasis").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

            gvDetalleActivoFijo.Columns("Placa").Width = 80
            gvDetalleActivoFijo.Columns("Placa").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("Placa").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

            gvDetalleActivoFijo.Columns("Modelo").Width = 100
            gvDetalleActivoFijo.Columns("Modelo").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("Modelo").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

            gvDetalleActivoFijo.Columns("Marca").Width = 100
            gvDetalleActivoFijo.Columns("Marca").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("Marca").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

            gvDetalleActivoFijo.Columns("Serie").Width = 100
            gvDetalleActivoFijo.Columns("Serie").AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Near
            gvDetalleActivoFijo.Columns("Serie").AppearanceCell.TextOptions.HAlignment = HorzAlignment.Near

            If (Moneda = "C$") Then
                gvDetalleActivoFijo.Columns("Sub Total").Visible = True
                gvDetalleActivoFijo.Columns("IVA").Visible = True
                gvDetalleActivoFijo.Columns("Valor Compra").Visible = True
                gvDetalleActivoFijo.Columns("Dep. Anual").Visible = True
                gvDetalleActivoFijo.Columns("Dep. Mensual").Visible = True
                gvDetalleActivoFijo.Columns("Dep. Acumulada").Visible = True
                gvDetalleActivoFijo.Columns("Sub Total USD$").Visible = False
                gvDetalleActivoFijo.Columns("IVA USD$").Visible = False
                gvDetalleActivoFijo.Columns("Valor Compra USD$").Visible = False
                gvDetalleActivoFijo.Columns("Dep. Anual USD$").Visible = False
                gvDetalleActivoFijo.Columns("Dep. Mensual USD$").Visible = False
                gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").Visible = False
            Else
                gvDetalleActivoFijo.Columns("Sub Total").Visible = False
                gvDetalleActivoFijo.Columns("IVA").Visible = False
                gvDetalleActivoFijo.Columns("Valor Compra").Visible = False
                gvDetalleActivoFijo.Columns("Dep. Anual").Visible = False
                gvDetalleActivoFijo.Columns("Dep. Mensual").Visible = False
                gvDetalleActivoFijo.Columns("Dep. Acumulada").Visible = False
                gvDetalleActivoFijo.Columns("Sub Total USD$").Visible = True
                gvDetalleActivoFijo.Columns("IVA USD$").Visible = True
                gvDetalleActivoFijo.Columns("Valor Compra USD$").Visible = True
                gvDetalleActivoFijo.Columns("Dep. Anual USD$").Visible = True
                gvDetalleActivoFijo.Columns("Dep. Mensual USD$").Visible = True
                gvDetalleActivoFijo.Columns("Dep. Acumulada USD$").Visible = True
            End If

            ds = objnFG.Consultas(String.Format("Select Case When Moneda = 'C$'
                                                        Then [Sub Total C$]
                                                        Else [Sub Total USD$]
                                                    End,
                                                    Case When Moneda = 'C$'
                                                        Then [IVA C$]
                                                        Else [IVA USD$]
                                                    End,
                                                    Case When Moneda = 'C$'
                                                        Then [Total C$]
                                                        Else [Total USD$]
                                                    End
                                             From afActivosFijos
                                             Where id_empresa = {0} And IdLoteActivo = {1};", IdEmpresa, txtIdLoteActivo.EditValue), "DG")

            If ds.Tables(0).Rows.Count > 0 Then
                If Moneda = "C$" Then
                    txtSubTotalCordoba.EditValue = ds.Tables(0).Rows(0).Item(0)
                    txtIVACordoba.EditValue = ds.Tables(0).Rows(0).Item(1)
                    txtTotalCordoba.EditValue = ds.Tables(0).Rows(0).Item(2)
                Else
                    txtSubTotalDolar.EditValue = ds.Tables(0).Rows(0).Item(0)
                    txtIVADolar.EditValue = ds.Tables(0).Rows(0).Item(1)
                    txtTotalDolar.EditValue = ds.Tables(0).Rows(0).Item(2)
                End If
            End If
            gvDetalleActivoFijo.OptionsView.ColumnAutoWidth = False
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub HabilitarFormulario(ByVal Estado As Boolean)
        Try
            xtcPestañas.TabPages.Item(0).PageEnabled = Not Estado
            xtcPestañas.TabPages.Item(1).PageEnabled = Estado
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        txtIdLoteActivo.EditValue = 0
        glueProveedor.EditValue = String.Empty
        glueProveedor.Text = String.Empty
        txtFactura.EditValue = String.Empty
        txtFactura.Text = String.Empty
        txtCheque.EditValue = String.Empty
        txtCheque.Text = String.Empty
        deFechaCompra.EditValue = Now() 'Format(Now, "yyyy/MM/dd")
        deFechaIngreso.EditValue = Now() 'Format(Now, "yyyy/MM/dd")
        teTC.EditValue = 0.0000
        txtDescripcion.EditValue = String.Empty
        txtDescripcion.Text = String.Empty
        gvDetalleActivoFijo.Columns.Clear()
        gcDetalleActivoFijo.DataSource = Nothing
        txtSubTotalCordoba.EditValue = 0.00
        txtSubTotalDolar.EditValue = 0.00
        txtIVACordoba.EditValue = 0.00
        txtIVADolar.EditValue = 0.00
        txtTotalCordoba.EditValue = 0.00
        txtTotalDolar.EditValue = 0.00
    End Sub

    Private Sub Guardado()
        Dim objeAF As New eActivoFijo
        Dim objeDAF As New eActivoFijoDetalle

        Try
            Dim _fechaCompra As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaCompra.EditValue), "0000"), Format(Month(deFechaCompra.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaCompra.EditValue), "00"))
            Dim _fechaIngreso As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaIngreso.EditValue), "0000"), Format(Month(deFechaIngreso.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaIngreso.EditValue), "00"))

            If (Moneda = "C$") Then
                _SubTotalDetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total")
                _IVADetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA")
                _SubTotalDetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total") / teTC.EditValue
                _IVADetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA") / teTC.EditValue
            Else
                _SubTotalDetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total USD$")
                _IVADetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA USD$")
                _SubTotalDetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total USD$") * teTC.EditValue
                _IVADetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA USD$") * teTC.EditValue
            End If

            'Cabecera
            objeAF.IdEmpresa = IdEmpresa
            objeAF.IdLoteActivo = txtIdLoteActivo.EditValue
            objeAF.Moneda = Moneda
            objeAF.Descripcion = txtDescripcion.EditValue
            objeAF.IdProveedor = glueProveedor.EditValue
            objeAF.FechaCompra = _fechaCompra
            objeAF.FechaIngreso = _fechaIngreso
            objeAF.NumFactura = txtFactura.EditValue
            objeAF.NumCheque = txtCheque.EditValue
            objeAF.TasaCambio = teTC.EditValue
            objeAF.SubTotalCordoba = 0
            objeAF.IVACordoba = 0
            objeAF.TotalCordoba = 0
            objeAF.SubTotalUSD = 0
            objeAF.IVAUSD = 0
            objeAF.TotalUSD = 0
            objeAF.CargaInicial = False
            objeAF.uc = Usuario

            'Detalle
            objeDAF.IdEmpresa = IdEmpresa
            objeDAF.IdloteActivo = txtIdLoteActivo.EditValue
            objeDAF.IdLoteDetalle = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("ID").ToString()), 0, gvDetalleActivoFijo.GetFocusedRowCellValue("ID"))
            objeDAF.Descripcion = gvDetalleActivoFijo.GetFocusedRowCellValue("Nombre Activo")
            objeDAF.NoFactura = txtFactura.EditValue
            objeDAF.NoCheque = txtCheque.EditValue
            objeDAF.NombreProveedor = glueProveedor.GetSelectedDataRow("Razon Social")
            objeDAF.Clasificacion = gvDetalleActivoFijo.GetFocusedRowCellValue("Clasificacion")
            objeDAF.Estado = gvDetalleActivoFijo.GetFocusedRowCellValue("Estado")
            objeDAF.Etiqueta = gvDetalleActivoFijo.GetFocusedRowCellValue("Etiqueta")
            objeDAF.FechaCompra = _fechaCompra
            objeDAF.VidaUtil = gvDetalleActivoFijo.GetFocusedRowCellValue("Vida Util")
            objeDAF.Cantidad = gvDetalleActivoFijo.GetFocusedRowCellValue("Cantidad")
            objeDAF.Bajas = gvDetalleActivoFijo.GetFocusedRowCellValue("Bajas")
            objeDAF.Vendidos = gvDetalleActivoFijo.GetFocusedRowCellValue("Vendidos")
            objeDAF.ValorVentaInicial = 0
            objeDAF.ValorBajaInicial = 0
            objeDAF.DepAcumInic = gvDetalleActivoFijo.GetFocusedRowCellValue("Depreciacion Acum Inicial")
            objeDAF.SubTotal = _SubTotalDetalle
            objeDAF.IVA = _IVADetalle
            objeDAF.ValorVentaInicialD = 0
            objeDAF.ValorBajaInicialD = 0
            objeDAF.DepAcumInicDolar = gvDetalleActivoFijo.GetFocusedRowCellValue("Depreciacion Acum Inicial USD$")
            objeDAF.SubTotalDolar = _SubTotalDetalleUSD
            objeDAF.IVADolar = _IVADetalleUSD
            objeDAF.ValorRevaluacion = gvDetalleActivoFijo.GetFocusedRowCellValue("Valor Revaluacion")
            objeDAF.ValorResidual = gvDetalleActivoFijo.GetFocusedRowCellValue("Valor Residual")
            objeDAF.ValorLibros = gvDetalleActivoFijo.GetFocusedRowCellValue("Valor Libros")
            objeDAF.NumVIN = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("No VIN")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("No VIN"))
            objeDAF.NumMotor = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("No Motor")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("No Motor"))
            objeDAF.Chasis = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Chasis")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Chasis"))
            objeDAF.Placa = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Placa")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Placa"))
            objeDAF.Modelo = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Modelo")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Modelo"))
            objeDAF.Marca = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Marca")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Marca"))
            objeDAF.Serie = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Serie")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Serie"))
            objeDAF.uc = gvDetalleActivoFijo.GetFocusedRowCellValue("uc")

            objnAF.spafActivoFijo(objeAF, objeDAF)
            _IdLoteActivo = objeAF.IdLoteActivo
            txtIdLoteActivo.EditValue = _IdLoteActivo

            MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CopiaryPegar()
        Dim objeAF As New eActivoFijo
        Dim objeDAF As New eActivoFijoDetalle

        Try
            Dim _fechaCompra As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaCompra.EditValue), "0000"), Format(Month(deFechaCompra.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaCompra.EditValue), "00"))
            Dim _fechaIngreso As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaIngreso.EditValue), "0000"), Format(Month(deFechaIngreso.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaIngreso.EditValue), "00"))

            If (Moneda = "C$") Then
                _SubTotalDetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total")
                _IVADetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA")
                _SubTotalDetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total") / teTC.EditValue
                _IVADetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA") / teTC.EditValue
            Else
                _SubTotalDetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total USD$")
                _IVADetalleUSD = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA USD$")
                _SubTotalDetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("Sub Total USD$") * teTC.EditValue
                _IVADetalle = gvDetalleActivoFijo.GetFocusedRowCellValue("IVA USD$") * teTC.EditValue
            End If

            'Cabecera
            objeAF.IdEmpresa = IdEmpresa
            objeAF.IdLoteActivo = txtIdLoteActivo.EditValue
            objeAF.Moneda = Moneda
            objeAF.Descripcion = txtDescripcion.EditValue
            objeAF.IdProveedor = glueProveedor.EditValue
            objeAF.FechaCompra = _fechaCompra
            objeAF.FechaIngreso = _fechaIngreso
            objeAF.NumFactura = txtFactura.EditValue
            objeAF.NumCheque = txtCheque.EditValue
            objeAF.TasaCambio = teTC.EditValue
            objeAF.SubTotalCordoba = 0
            objeAF.IVACordoba = 0
            objeAF.TotalCordoba = 0
            objeAF.SubTotalUSD = 0
            objeAF.IVAUSD = 0
            objeAF.TotalUSD = 0
            objeAF.CargaInicial = False
            objeAF.uc = Usuario

            'Detalle
            objeDAF.IdEmpresa = IdEmpresa
            objeDAF.IdloteActivo = txtIdLoteActivo.EditValue
            objeDAF.IdLoteDetalle = 0
            'IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("ID").ToString()), 0, gvDetalleActivoFijo.GetFocusedRowCellValue("ID"))
            objeDAF.Descripcion = gvDetalleActivoFijo.GetFocusedRowCellValue("Nombre Activo")
            objeDAF.NoFactura = txtFactura.EditValue
            objeDAF.NoCheque = txtCheque.EditValue
            objeDAF.NombreProveedor = glueProveedor.GetSelectedDataRow("Razon Social")
            objeDAF.Clasificacion = gvDetalleActivoFijo.GetFocusedRowCellValue("Clasificacion")
            objeDAF.Estado = gvDetalleActivoFijo.GetFocusedRowCellValue("Estado")
            objeDAF.Etiqueta = gvDetalleActivoFijo.GetFocusedRowCellValue("Etiqueta")
            objeDAF.FechaCompra = _fechaCompra
            objeDAF.VidaUtil = gvDetalleActivoFijo.GetFocusedRowCellValue("Vida Util")
            objeDAF.Cantidad = gvDetalleActivoFijo.GetFocusedRowCellValue("Cantidad")
            objeDAF.Bajas = gvDetalleActivoFijo.GetFocusedRowCellValue("Bajas")
            objeDAF.Vendidos = gvDetalleActivoFijo.GetFocusedRowCellValue("Vendidos")
            objeDAF.SubTotal = _SubTotalDetalle
            objeDAF.DepAcumInic = gvDetalleActivoFijo.GetFocusedRowCellValue("Depreciacion Acum Inicial")
            objeDAF.IVA = _IVADetalle
            objeDAF.SubTotalDolar = _SubTotalDetalleUSD
            objeDAF.DepAcumInicDolar = gvDetalleActivoFijo.GetFocusedRowCellValue("Depreciacion Acum Inicial USD$")
            objeDAF.IVADolar = _IVADetalleUSD
            objeDAF.ValorRevaluacion = gvDetalleActivoFijo.GetFocusedRowCellValue("Valor Revaluacion")
            objeDAF.ValorResidual = gvDetalleActivoFijo.GetFocusedRowCellValue("Valor Residual")
            objeDAF.ValorLibros = gvDetalleActivoFijo.GetFocusedRowCellValue("Valor Libros")
            objeDAF.NumVIN = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("No VIN")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("No VIN"))
            objeDAF.NumMotor = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("No Motor")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("No Motor"))
            objeDAF.Chasis = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Chasis")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Chasis"))
            objeDAF.Placa = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Placa")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Placa"))
            objeDAF.Modelo = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Modelo")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Modelo"))
            objeDAF.Marca = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Marca")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Marca"))
            objeDAF.Serie = IIf(String.IsNullOrEmpty(gvDetalleActivoFijo.GetFocusedRowCellValue("Serie")), String.Empty, gvDetalleActivoFijo.GetFocusedRowCellValue("Serie"))
            objeDAF.uc = gvDetalleActivoFijo.GetFocusedRowCellValue("uc")

            objnAF.spafActivoFijo(objeAF, objeDAF)
            _IdLoteActivo = objeAF.IdLoteActivo
            txtIdLoteActivo.EditValue = _IdLoteActivo

            'MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Aplicar()
        Dim objeAF As New eActivoFijo

        Try
            Dim _fechaCompra As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaCompra.EditValue), "0000"), Format(Month(deFechaCompra.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaCompra.EditValue), "00"))
            Dim _fechaIngreso As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaIngreso.EditValue), "0000"), Format(Month(deFechaIngreso.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaIngreso.EditValue), "00"))

            'Cabecera
            objeAF.IdEmpresa = IdEmpresa
            objeAF.IdLoteActivo = txtIdLoteActivo.EditValue
            objeAF.Moneda = Moneda
            objeAF.Descripcion = txtDescripcion.EditValue
            objeAF.IdProveedor = glueProveedor.EditValue
            objeAF.FechaCompra = _fechaCompra
            objeAF.FechaIngreso = _fechaIngreso
            objeAF.NumFactura = txtFactura.EditValue
            objeAF.NumCheque = txtCheque.EditValue
            objeAF.TasaCambio = teTC.EditValue
            objeAF.uc = Usuario
            objnFG.EjecutarComando(String.Format("UPDATE dbo.afActivosFijos
                                                  SET 
                                                   [Descripcion] = '{2}'
                                                  ,[Fecha Compra] = '{3}'
                                                  ,[No Factura] = '{4}'
                                                  ,[No Cheque] = '{5}'
                                                  ,[IdProveedor] = {6}
                                                  ,[Fecha Ingreso] = '{7}'
                                                  ,[Moneda] = '{8}'
                                                  ,[Tasa Cambio] = {9}
                                                  ,[Carga Inicial] = 0
                                                  ,[uc] = '{10}'
                                                 WHERE id_empresa = {0} AND 
                                                 IdLoteActivo = {1}", IdEmpresa,
                                                                  objeAF.IdLoteActivo,
                                                                  objeAF.Descripcion,
                                                                  objeAF.FechaCompra,
                                                                  objeAF.NumFactura,
                                                                  objeAF.NumCheque,
                                                                  objeAF.IdProveedor,
                                                                  objeAF.FechaIngreso,
                                                                  objeAF.Moneda,
                                                                  objeAF.TasaCambio,
                                                                  objeAF.uc))
            MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#End Region
#Region "Acciones"
    Private Sub xfafActivoFijo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            With Me.glueProveedor.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            ModuloAccesado = 4
            CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
            HabilitarFormulario(False)
            CargarListado()
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    CargarListado()
                    ModuloAccesado = 4
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Crear"
                    'Cambiamos a la pestaña datos
                    _IdLoteActivo = 0
                    xtcPestañas.SelectedTabPageIndex = 1
                    Limpiar()
                    Moneda = "C$"
                    CargarComboBoxes()
                    CargarDetalle(_IdLoteActivo)
                    HabilitarFormulario(True)
                    txtIdLoteActivo.EditValue = 0
                    lySubTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                    lyIVACordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                    lyTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                    lySubTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                    lyIVADolar.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                    lyTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                    gvDetalleActivoFijo.Columns("Sub Total").Visible = True
                    gvDetalleActivoFijo.Columns("IVA").Visible = True
                    gvDetalleActivoFijo.Columns("Valor Compra").Visible = True
                    gvDetalleActivoFijo.Columns("Sub Total USD$").Visible = False
                    gvDetalleActivoFijo.Columns("IVA USD$").Visible = False
                    gvDetalleActivoFijo.Columns("Valor Compra USD$").Visible = False
                Case "CrearUSD"
                    'Cambiamos a la pestaña datos
                    _IdLoteActivo = 0
                    xtcPestañas.SelectedTabPageIndex = 1
                    Limpiar()
                    Moneda = "USD$"
                    CargarComboBoxes()
                    CargarDetalle(_IdLoteActivo)
                    HabilitarFormulario(True)
                    txtIdLoteActivo.EditValue = 0
                    lySubTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                    lyIVACordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                    lyTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                    lySubTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                    lyIVADolar.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                    lyTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                    gvDetalleActivoFijo.Columns("Sub Total").Visible = False
                    gvDetalleActivoFijo.Columns("IVA").Visible = False
                    gvDetalleActivoFijo.Columns("Valor Compra").Visible = False
                    gvDetalleActivoFijo.Columns("Sub Total USD$").Visible = True
                    gvDetalleActivoFijo.Columns("IVA USD$").Visible = True
                    gvDetalleActivoFijo.Columns("Valor Compra USD$").Visible = True
                Case "Imprimir"
                    Dim IdLoteActivo = gvRegistros.GetFocusedRowCellValue("IdLoteActivo")
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere...")
                    'Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
                    Dim Informe As New xrafActivoFijo

                    Informe.xrRazonSocial.Text = RazonSocial
                    ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")
                    Informe.DataSource = Nothing

                    Informe.DataSource = objnFG.Consultas((String.Format("Select * from fActivosFijos ({0}) WHERE IdLoteActivo = {1}", IdEmpresa, IdLoteActivo)), "fActivosFijos")

                    If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                        Informe.xrpbLogo.Image = Nothing
                    Else
                        Dim Img() As Byte = Nothing
                        Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())

                        Dim ms As New MemoryStream(Img)
                        Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                        Informe.xrpbLogo.Image = Image.FromStream(ms)
                    End If

                    If Informe.RowCount > 0 Then
                        Dim Reporte As New xfReportes
                        'Informe.Margins = Margenes
                        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                        Informe.CreateDocument()
                        Reporte.WindowState = FormWindowState.Maximized
                        DialogodeEspera.Close()
                        Reporte.Show(Me)
                    Else
                        DialogodeEspera.Close()
                        MessageBox.Show("No hay datos que imprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                Case "Generar CxP"
                    'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Aplicado") Then
                        MessageBox.Show("Este registro ya fue Aplicado y tiene asociado una Cuenta por Pagar, por favor verifique", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Carga Inicial") Then
                        MessageBox.Show("Este registro no puede generar una Cuenta por Pagar ya que se marcó como Carga Inicial, por favor verifique", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha Ingreso")), Month(gvRegistros.GetFocusedRowCellValue("Fecha Ingreso"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    ds = objnFG.Consultas(String.Format("SELECT dbo.fValidarContabilizacionActivosFijos({0})", IdEmpresa), "ValidaConta")
                    If ds.Tables(0).Rows(0).Item(0) > 0 Then
                        MsgBox("Existen Cuentas Contables vacías en el catálogo de Clasificación que impiden
                                    que se pueda crear la Cuenta por Pagar y su respectiva contabilización,
                                    por favor verifique y corrija para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MessageBox.Show("¿Esta seguro de Generar la Cuenta por Pagar?, recuerde que esta transacción quedará enllavada ...",
                                       "Elija su opción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                                                                DECLARE @Error      NVARCHAR(4000),
                                                                        @IdCompra   VARCHAR(50)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    EXECUTE [spCrearCuentaxPagarActivos]
                                                                        {0},
                                                                        {1},
                                                                        @IdCompra OUTPUT,
                                                                        '{2}';

                                                                    EXECUTE spfaContabilizarCompra 
                                                                        {0},
                                                                        @IdCompra,
                                                                        '{3}',
                                                                        '{4}',
                                                                        '{2}';
                                                                    
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = Error_Message()
                                                                    Raiserror(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                            ", IdEmpresa,
                                                               gvRegistros.GetFocusedRowCellValue("IdLoteActivo"),
                                                               Usuario,
                                                               Format(gvRegistros.GetFocusedRowCellValue("Fecha Ingreso"), "yyyy/MM/dd"),
                                                               gvRegistros.GetFocusedRowCellValue("Descripcion")))
                        MsgBox("Operación Realizada con éxito", vbOKOnly, "Felicidades")
                    End If
                    CargarListado()
                Case "Regresar"
                    Me.Close()
                Case "Bitacora"
                    If gvDetalleActivo.GetFocusedRowCellValue("Etiqueta") = vbNullString Or gvDetalleActivo.GetFocusedRowCellValue("Etiqueta") = "" Then
                        MsgBox("Debe elegir un Activo Fijo al cual agregar la bitácora o la imágen por favor seleccione en la parte inferior", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    Dim instancia As New xfafActivosSoporte
                    instancia.tEmpresa.Text = IdEmpresa
                    instancia.teRazonSocial.Text = RazonSocial
                    instancia.txtActivo.Text = gvDetalleActivo.GetFocusedRowCellValue("Etiqueta")
                    instancia.teIdLoteActivo.Text = gvDetalleActivo.GetFocusedRowCellValue("IdLoteActivo")
                    instancia.teIdLoteDetalle.Text = gvDetalleActivo.GetFocusedRowCellValue("IdLoteDetalle")
                    instancia.tIdSoporte.Text = ""
                    instancia.ShowDialog()
                    Limpiar()
                    CargarListado()
                    'Habilitar(True)
                Case "Foto"
                    Dim instancia As New xfafActivosSoporte 'xfafActivoFoto
                    instancia.tEmpresa.Text = IdEmpresa
                    instancia.teRazonSocial.Text = RazonSocial
                    instancia.txtActivo.Text = gvDetalleActivo.GetFocusedRowCellValue("Etiqueta")
                    instancia.tDescripcion.Text = gvDetalleActivo.GetFocusedRowCellValue("Descripcion")
                    instancia.ShowDialog()
                    Limpiar()
                    CargarListado()
                Case "Borrar"
                    Try
                        'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Aplicado") Then
                            MessageBox.Show("Este registro ya fue Aplicado y tiene asociado una Cuenta por Pagar, por favor verifique", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha Compra")), Month(gvRegistros.GetFocusedRowCellValue("Fecha Compra"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        ds = objnFG.Consultas(String.Format("   SELECT	COALESCE(COUNT(*),0)
                                                            FROM afActivosFijos AS aaf
                                                            INNER JOIN afActivosFijosDetalle AS aafd ON 
	                                                            aafd.id_empresa = aaf.id_empresa AND 
	                                                            aafd.IdLoteActivo = aaf.IdLoteActivo
                                                            WHERE aafd.id_empresa = {0} AND 
                                                            (
	                                                            aafd.Etiqueta IN (
					                                                            SELECT	aad.Etiqueta
					                                                            FROM afAsignacionDetalle AS aad
					                                                            WHERE aad.id_empresa = {0}
	                                                            ) OR
	                                                            aafd.Etiqueta IN (
					                                                            SELECT	atd.Etiqueta
					                                                            FROM afTrasladoDetalle AS atd
					                                                            WHERE atd.id_empresa = {0}	
	                                                            ) OR 
	                                                            aafd.Etiqueta IN (
					                                                            SELECT	ab.Etiqueta
					                                                            FROM afBajas AS ab
					                                                            WHERE ab.id_empresa = {0}
	                                                            )
                                                            ) AND aaf.IdLoteActivo = {1}",
                                                            IdEmpresa,
                                                            gvDetalleActivo.GetFocusedRowCellValue("IdLoteActivo")), "VAF")
                        If ds.Tables(0).Rows(0).Item(0) > 0 Then
                            MsgBox("Existen transacciones asociadas a esta carga de Activo Fijo, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If MessageBox.Show("¿Esta seguro que desea Borrar esta transacción?",
                                           "Elija su opción", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = vbYes Then
                            objnFG.EjecutarComando(String.Format("DECLARE @Error      NVARCHAR(4000),
                                                                        @IdCompra   VARCHAR(50)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM afActivosSoportes Where id_empresa = {0} AND IdLoteActivo = {1};
                                                                    DELETE FROM afActivosFijosDetalle Where id_empresa = {0} AND IdLoteActivo = {1};
                                                                    DELETE FROM afActivosFijos Where id_empresa = {0} AND IdLoteActivo = {1};
                                                                    
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = Error_Message()
                                                                    Raiserror(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH", IdEmpresa, gvDetalleActivo.GetFocusedRowCellValue("IdLoteActivo")))
                            MessageBox.Show("Operación Realizada con Exito",
                                           "Felicidades", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Limpiar()
                            CargarListado()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Aplicar e Imprimir"
                    Aplicar()
                    CargarDetalle(_IdLoteActivo)
                Case "Borrar"
                    'ds = objnFG.Consultas(String.Format("Select 
                    '                                     From "))
                    If MessageBox.Show("¿Está seguro que desea Eliminar este detalle?", "Información", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = vbYes Then
                        objnFG.EjecutarComando(String.Format("  DECLARE @Error NVARCHAR(4000)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM afActivosFijosDetalle
                                                                    WHERE id_empresa = {0} And
                                                                    IdLoteActivo = {1} And
                                                                    IdLoteDetalle = {2};
                                                
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
                                                                    RAISERROR(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                            ", IdEmpresa,
                                                               _IdLoteActivo,
                                                               gvDetalleActivoFijo.GetFocusedRowCellValue("ID")))
                        CargarDetalle(_IdLoteActivo)
                    End If
                Case "Cancelar"
                    'Limpiar formulario y regresar
                    'Volvemos a la pestaña consulta
                    ds = objnFG.Consultas(String.Format("   Select Coalesce(Count(IdLoteDetalle),0) From 
                                                            afActivosFijosDetalle Where id_empresa = {0} And 
                                                            IdLoteActivo = {1};", IdEmpresa, _IdLoteActivo), "VD")
                    If ds.Tables(0).Rows(0).Item(0) = 0 Then
                        MessageBox.Show("Esta transacción no tiene ningún detalle, por lo tanto será eliminada", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        objnFG.EjecutarComando(String.Format("  DECLARE @Error NVARCHAR(4000)

                                                                BEGIN TRAN
                                                                BEGIN TRY
                                                                    DELETE FROM afActivosFijos
                                                                    WHERE id_empresa = {0} And
                                                                    IdLoteActivo = {1};
                                                
                                                                    COMMIT TRAN
                                                                END TRY
                                                                BEGIN CATCH
                                                                    SET @Error = ERROR_MESSAGE()
                                                                    RAISERROR(@Error,16,1)
                                                                    ROLLBACK TRAN
                                                                END CATCH
                                                            ", IdEmpresa,
                                                               _IdLoteActivo))
                    End If
                    xtcPestañas.SelectedTabPageIndex = 0
                    HabilitarFormulario(False)
                    Limpiar()
                    Cerrando = True
                    CargarListado()
                Case "Copiar"
                    Dim dCantidad As Integer

                    Try
                        dCantidad = InputBox("¿Cuántas copias desea realizar de este Item?", "Copia de Detalle", vbOK)
                        If dCantidad > 0 Then
                            For i = 0 To dCantidad - 1
                                CopiaryPegar()
                            Next i
                        End If
                        MessageBox.Show("Registro guardado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        CargarDetalle(_IdLoteActivo)
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    'Grid detalle
    Private Sub gvDetalleActivoFijo_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleActivoFijo.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdLoteDetalle"), 0)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Nombre Activo"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("No Factura"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("No Cheque"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Nombre Proveedor"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Estado"), True)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Etiqueta"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Vida Util"), 1)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cantidad"), 1)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Depreciacion Acum Inicial"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Sub Total USD$"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Depreciacion Acum Inicial USD$"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Valor Compra"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Valor Compra USD$"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Valor Revaluacion"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Valor Residual"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Dep. Anual"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Dep. Mensual"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Dep. Acumulada"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Dep. Anual USD$"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Dep. Mensual USD$"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Dep. Acumulada USD$"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Valor Libros"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IVA"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IVA USD$"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("No VIN"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("No Motor"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Chasis"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Placa"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Modelo"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Marca"), "")
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Serie"), "")
    End Sub

    Private Sub gvDetalleActivoFijo_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleActivoFijo.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    'Validamos los datos
    Private Sub gvDetalleActivoFijo_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleActivoFijo.CellValueChanged
        If e.Column.FieldName.ToString = "Nombre Activo" Then
            ColumnaModificad = "Nombre Activo"
        ElseIf e.Column.FieldName.ToString = "Clasificacion" Then
            ColumnaModificad = "Clasificacion"
            gvDetalleActivoFijo.SetRowCellValue(e.RowHandle, gvDetalleActivoFijo.Columns("Vida Util"), dVidaUtil)
        End If
    End Sub

    'Validamos los datos por error
    Private Sub gvDetalleActivoFijo_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleActivoFijo.ValidateRow
        Dim Vista As GridView = CType(sender, GridView)
        Dim cNombreActivo As GridColumn = Vista.Columns("Nombre Activo")

        Dim vNombreActivo As String = CType(Vista.GetRowCellValue(e.RowHandle, cNombreActivo), String)

        If Vista.GetRowCellValue(e.RowHandle, cNombreActivo) = "" Or IsDBNull(Vista.GetRowCellValue(e.RowHandle, cNombreActivo)) Then
            e.Valid = False
            Vista.SetColumnError(cNombreActivo, "El Nombre del Activo no puede ser una cadena vacía, por favor verificar")
        ElseIf dVidaUtil = 0 Then
            e.Valid = False
            Vista.SetColumnError(cNombreActivo, "La vida útil del Activo no puede ser igual o menor a 0, por favor verificar")
        End If
    End Sub

    'Se Graba registro en bd
    Private Sub gvDetalleActivoFijo_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleActivoFijo.RowUpdated
        Try
            If Val(teTC.EditValue) <= 0 Then
                MsgBox("El valor del Tipo de cambio no puede ser cero, por favor indique la fecha correctamente para que este valor se refleje", vbOKOnly, "Validación")
                Exit Sub
            End If
            Guardado()
            CargarDetalle(_IdLoteActivo)
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    'Grid de listado
    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            If gvRegistros.GetFocusedRowCellValue("Aplicado CxP") Then
                MessageBox.Show("El registro no puede ser edita porque ya se encuentra relacionado en el Módulo de Cuentas por Pagar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha Ingreso")), Month(gvRegistros.GetFocusedRowCellValue("Fecha Ingreso"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            _IdLoteActivo = gvRegistros.GetFocusedRowCellValue("IdLoteActivo")
            Moneda = gvRegistros.GetFocusedRowCellValue("Moneda")
            CargarComboBoxes()

            HabilitarFormulario(True)
            xtcPestañas.SelectedTabPageIndex = 1
            txtIdLoteActivo.Text = _IdLoteActivo
            glueProveedor.EditValue = gvRegistros.GetFocusedRowCellValue("TipoProveedor")
            txtFactura.EditValue = gvRegistros.GetFocusedRowCellValue("No Factura")
            txtCheque.EditValue = gvRegistros.GetFocusedRowCellValue("No Cheque")
            deFechaCompra.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Compra")
            deFechaIngreso.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha Ingreso")
            teTC.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio")
            txtDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")
            txtSubTotalCordoba.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total C$")
            txtIVACordoba.EditValue = gvRegistros.GetFocusedRowCellValue("IVA C$")
            txtTotalCordoba.EditValue = gvRegistros.GetFocusedRowCellValue("Total C$")
            txtSubTotalDolar.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total USD$")
            txtIVADolar.EditValue = gvRegistros.GetFocusedRowCellValue("IVA USD$")
            txtTotalDolar.EditValue = gvRegistros.GetFocusedRowCellValue("Total USD$")

            If (gvRegistros.GetFocusedRowCellValue("Moneda") = "C$") Then
                lySubTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                lyIVACordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                lyTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                lySubTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                lyIVADolar.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                lyTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Never
            Else
                lySubTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                lyIVACordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                lyTotalCordoba.Visibility = XtraLayout.Utils.LayoutVisibility.Never
                lySubTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                lyIVADolar.Visibility = XtraLayout.Utils.LayoutVisibility.Always
                lyTotalDolar.Visibility = XtraLayout.Utils.LayoutVisibility.Always
            End If

            CargarDetalle(_IdLoteActivo)

        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deFechaCompra_Validating(sender As Object, e As EventArgs) Handles deFechaCompra.Validating
        Dim TC As Double = objnFG.BuscarTC(Format(deFechaCompra.EditValue, "yyyy/MM/dd"))
        If (TC = 0 And Cerrando = False) Then
            MessageBox.Show("No existe tasa de cambio para la fecha indicada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            teTC.EditValue = 0.0000
            deFechaCompra.Select()
        Else
            teTC.EditValue = TC
        End If
    End Sub

    'Se ocupa para validar si se esta cerrando que no muestre el mensaje del validating
    Private Sub xfafActivoFijo_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Cerrando = True
    End Sub

    'Se utiliza para validar si la cuenta en el gridlookupedit es transaccional
    Private Sub riglueClasificacion_CloseUp(sender As Object, e As CloseUpEventArgs) Handles riglueClasificacion.CloseUp
        Dim editor As GridLookUpEdit = CType(sender, GridLookUpEdit)
        Dim row As DataRowView = CType(editor.Properties.GetRowByKeyValue(editor.Properties.PopupView.GetFocusedRowCellValue(editor.Properties.ValueMember)), DataRowView)

        dVidaUtil = row.Item("VidaUtil")

        If (row.Item("Transaccional") = False) Then
            MessageBox.Show("Debe seleccionar una cuenta transaccional.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            gvDetalleActivoFijo.DeleteRow(0)
        End If
    End Sub

    Private Sub gcRegistros_Click(sender As Object, e As EventArgs) Handles gcRegistros.Click
        Dim ds As New DataSet

        If gvRegistros.GetFocusedRowCellValue("IdLoteActivo") Is Nothing Then
            MsgBox("Debe seleccionar un registro para poder ver el detalle de los activos grabados", vbOKOnly, "Advertencia")
            Exit Sub
        Else
            ds = objnFG.Consultas(String.Format("Select * From afActivosFijosDetalle
                                                 Where id_empresa = {0} And IdLoteActivo = {1};",
                                                IdEmpresa,
                                                gvRegistros.GetFocusedRowCellValue("IdLoteActivo")), "DetalleAF")
            gcDetalleActivo.DataSource = Nothing
            gvDetalleActivo.Columns.Clear()

            gcDetalleActivo.DataSource = ds.Tables(0)
            gvDetalleActivo.OptionsView.ColumnAutoWidth = False
            gvDetalleActivo.BestFitColumns()
        End If
    End Sub

    Private Sub txtCheque_Validating(sender As Object, e As CancelEventArgs) Handles txtCheque.Validating
        Dim TC As Double = objnFG.BuscarTC(Format(deFechaCompra.EditValue, "yyyy/MM/dd"))
        If (TC = 0 And Cerrando = False) Then
            MessageBox.Show("No existe tasa de cambio para la fecha indicada.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
            deFechaCompra.Select()
        Else
            teTC.EditValue = TC
        End If
    End Sub
#End Region

End Class