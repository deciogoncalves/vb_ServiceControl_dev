'Imports System.Data.SqlClient
'Imports Microsoft.ReportingServices.Interfaces.Report
'' .Reporting.WinForms

'Public Class frmRelatorioView
'    Private Sub Form1_Load(ByVal sender As System.Object, _
'                        ByVal e As System.EventArgs) _
'                        Handles MyBase.Load

'        'Set the processing mode for the ReportViewer to Local  
'        reportViewer1.ProcessingMode = ProcessingMode.Local

'        Dim localReport As LocalReport
'        localReport = reportViewer1.LocalReport

'        localReport.ReportEmbeddedResource = _
'            "ReportViewerIntro.Sales Order Detail.rdlc"

'        Dim dataset As New DataSet("Sales Order Detail")

'        Dim salesOrderNumber As String = "SO43661"

'        'Get the sales order data  
'        GetSalesOrderData(salesOrderNumber, dataset)

'        'Create a report data source for the sales order data  
'        Dim dsSalesOrder As New ReportDataSource()
'        dsSalesOrder.Name = "SalesOrder"
'        dsSalesOrder.Value = dataset.Tables("SalesOrder")

'        localReport.DataSources.Add(dsSalesOrder)

'        'Get the sales order detail data  
'        GetSalesOrderDetailData(salesOrderNumber, dataset)

'        'Create a report data source for the sales   
'        'order detail data  
'        Dim dsSalesOrderDetail As New ReportDataSource()
'        dsSalesOrderDetail.Name = "SalesOrderDetail"
'        dsSalesOrderDetail.Value = _
'            dataset.Tables("SalesOrderDetail")

'        localReport.DataSources.Add(dsSalesOrderDetail)

'        'Create a report parameter for the sales order number   
'        Dim rpSalesOrderNumber As New ReportParameter()
'        rpSalesOrderNumber.Name = "SalesOrderNumber"
'        rpSalesOrderNumber.Values.Add("SO43661")

'        'Set the report parameters for the report  
'        Dim parameters() As ReportParameter = {rpSalesOrderNumber}
'        localReport.SetParameters(parameters)

'        'Refresh the report  
'        reportViewer1.RefreshReport()

'    End Sub

'    Private Sub GetSalesOrderData(ByVal salesOrderNumber As String, _
'                               ByRef dsSalesOrder As DataSet)

'        Dim sqlSalesOrder As String = _
'            "SELECT SOH.SalesOrderNumber, S.Name AS Store, " & _
'            "       SOH.OrderDate, C.FirstName AS SalesFirstName, " & _
'            "       C.LastName AS SalesLastName, E.Title AS " & _
'            "       SalesTitle, SOH.PurchaseOrderNumber, " & _
'            "       SM.Name AS ShipMethod, BA.AddressLine1 " & _
'            "       AS BillAddress1, BA.AddressLine2 AS " & _
'            "       BillAddress2, BA.City AS BillCity, " & _
'            "       BA.PostalCode AS BillPostalCode, BSP.Name " & _
'            "       AS BillStateProvince, BCR.Name AS " & _
'            "       BillCountryRegion, SA.AddressLine1 AS " & _
'            "       ShipAddress1, SA.AddressLine2 AS " & _
'            "       ShipAddress2, SA.City AS ShipCity, " & _
'            "       SA.PostalCode AS ShipPostalCode, SSP.Name " & _
'            "       AS ShipStateProvince, SCR.Name AS " & _
'            "       ShipCountryRegion, CC.Phone AS CustPhone, " & _
'            "       CC.FirstName AS CustFirstName, CC.LastName " & _
'            "       AS CustLastName " & _
'            "FROM   Person.Address SA INNER JOIN " & _
'            "       Person.StateProvince SSP ON " & _
'            "       SA.StateProvinceID = SSP.StateProvinceID " & _
'            "       INNER JOIN Person.CountryRegion SCR ON " & _
'            "       SSP.CountryRegionCode = SCR.CountryRegionCode " & _
'            "       RIGHT OUTER JOIN Sales.SalesOrderHeader SOH " & _
'            "       LEFT OUTER JOIN  Person.Contact CC ON " & _
'            "       SOH.ContactID = CC.ContactID LEFT OUTER JOIN" & _
'            "       Person.Address BA INNER JOIN " & _
'            "       Person.StateProvince BSP ON " & _
'            "       BA.StateProvinceID = BSP.StateProvinceID " & _
'            "       INNER JOIN Person.CountryRegion BCR ON " & _
'            "       BSP.CountryRegionCode = " & _
'            "       BCR.CountryRegionCode ON SOH.BillToAddressID " & _
'            "       = BA.AddressID ON  SA.AddressID = " & _
'            "       SOH.ShipToAddressID LEFT OUTER JOIN " & _
'            "       Person.Contact C RIGHT OUTER JOIN " & _
'            "       HumanResources.Employee E ON C.ContactID = " & _
'            "       E.ContactID ON SOH.SalesPersonID = " & _
'            "       E.EmployeeID LEFT OUTER JOIN " & _
'            "       Purchasing.ShipMethod SM ON SOH.ShipMethodID " & _
'            "       = SM.ShipMethodID LEFT OUTER JOIN Sales.Store" & _
'            "        S ON SOH.CustomerID = S.CustomerID " & _
'            "WHERE  (SOH.SalesOrderNumber = @SalesOrderNumber)"

'        Using connection As New SqlConnection( _
'                      "Data Source=(local); " & _
'                      "Initial Catalog=AdventureWorks; " & _
'                      "Integrated Security=SSPI")

'            Dim command As New SqlCommand(sqlSalesOrder, connection)

'            Dim parameter As New SqlParameter("SalesOrderNumber", _
'                salesOrderNumber)
'            command.Parameters.Add(parameter)

'            Dim salesOrderAdapter As New SqlDataAdapter(command)

'            salesOrderAdapter.Fill(dsSalesOrder, "SalesOrder")

'        End Using

'    End Sub

'    Private Sub GetSalesOrderDetailData( _
'                           ByVal salesOrderNumber As String, _
'                           ByRef dsSalesOrder As DataSet)

'        Dim sqlSalesOrderDetail As String = _
'            "SELECT  SOD.SalesOrderDetailID, SOD.OrderQty, " & _
'            "        SOD.UnitPrice, CASE WHEN " & _
'            "        SOD.UnitPriceDiscount IS NULL THEN 0 " & _
'            "        ELSE SOD.UnitPriceDiscount END AS " & _
'            "        UnitPriceDiscount, SOD.LineTotal, " & _
'            "        SOD.CarrierTrackingNumber, " & _
'            "        SOD.SalesOrderID, P.Name, P.ProductNumber " & _
'            "FROM    Sales.SalesOrderDetail SOD INNER JOIN " & _
'            "        Production.Product P ON SOD.ProductID = " & _
'            "        P.ProductID INNER JOIN " & _
'            "        Sales.SalesOrderHeader SOH ON " & _
'            "        SOD.SalesOrderID = SOH.SalesOrderID " & _
'            "WHERE   (SOH.SalesOrderNumber = @SalesOrderNumber) " & _
'            "ORDER BY SOD.SalesOrderDetailID"

'        Using connection As New SqlConnection( _
'                      "Data Source=(local); " & _
'                      "Initial Catalog=AdventureWorks; " & _
'                      "Integrated Security=SSPI")

'            Dim command As New SqlCommand(sqlSalesOrderDetail, _
'                                          connection)

'            Dim parameter As New SqlParameter("SalesOrderNumber", _
'                salesOrderNumber)
'            command.Parameters.Add(parameter)

'            Dim salesOrderDetailAdapter As New SqlDataAdapter(command)

'            salesOrderDetailAdapter.Fill(dsSalesOrder, _
'                "SalesOrderDetail")

'        End Using

'    End Sub
'End Class