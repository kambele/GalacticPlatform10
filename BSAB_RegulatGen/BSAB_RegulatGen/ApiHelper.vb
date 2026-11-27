Imports System.Configuration
Imports System.Data.Entity.Core.EntityClient
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls
Imports System.Windows.Documents
Imports Newtonsoft.Json

Public Class ApiHelper

    Public Shared Function Execute(ByVal data As Dictionary(Of String, String), Optional filters As List(Of Dictionary(Of String, String)) = Nothing) As ResponseAPI
        Dim res As New ResponseAPI
        Dim dataLimit As Integer = 20
        Dim moduleName As String = Nothing
        Dim pageName As String = Nothing
        Dim reportName As String = Nothing
        Dim systemName As String = "SYSTEM"
        'Dim operationName As String = "data"
        Dim actionName As String = Nothing
        Dim dataID As String = Nothing
        Dim m As [module]
        Dim values As New List(Of FormValue)
        Dim values1 As New List(Of FormValue)
        Dim dick As New Dictionary(Of String, Object)
        Dim IsControl = False
        For Each f In data
            IsControl = False
            'If f.Key = "operationName" Then
            '    operationName = f.Value.ToString
            '    IsControl = True
            'End If
            If f.Key = "moduleName" Then
                moduleName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "pageName" Then
                pageName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "reportName" Then
                reportName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "actionName" Then
                actionName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "dataID" Then
                dataID = f.Value.ToString
                IsControl = True
            End If


        Next

        If data.ContainsKey("systemName") Then
            systemName = data("systemName")
        End If
        If data.ContainsKey("limit") Then
            Try
                dataLimit = CInt(data("limit"))
            Catch ex As Exception
            End Try
        End If

        Dim sqlBuilder As New SqlConnectionStringBuilder()
        sqlBuilder.DataSource = ConfigHelper.GetConfig("ServerIP")     ' e.g., ".\SQLEXPRESS"
        sqlBuilder.InitialCatalog = systemName    ' e.g., "MyDb"
        sqlBuilder.IntegratedSecurity = False           ' or use sqlBuilder.UserID + Password
        sqlBuilder.UserID = ConfigHelper.GetConfig("DbUserName")      ' e.g., "sa"
        sqlBuilder.Password = ConfigHelper.GetConfig("DbPassword")      ' e.g., "mypassword"
        ' Next, build the EF Entity connection string
        Dim entityBuilder As New EntityConnectionStringBuilder()
        entityBuilder.Provider = "System.Data.SqlClient"
        entityBuilder.ProviderConnectionString = sqlBuilder.ToString()
        entityBuilder.Metadata = "res://*/BuilderModel.csdl|res://*/BuilderModel.ssdl|res://*/BuilderModel.msl"

        ' The final connection string
        Dim efConnectionString As String = entityBuilder.ToString()
        Dim db As New BSABEntities(efConnectionString)
        Dim Session As New Dictionary(Of String, Object)
        Session.Add("ConnectionStringIdentity", ConfigHelper.GetConfig("DB").Replace("SYSTEM", systemName))
        Session.Add("ConnectionString", efConnectionString)
        'Helper.SystemLog("APIController::Connection", "Data: " & Session("ConnectionStringIdentity"), "Info", Session)
        'Helper.SystemLog("APIController::Connection", "FData: " & Session("ConnectionString"), "Info", Session)
        Helper.SystemLog("APIController::Incoming Request", "Data: " & JsonConvert.SerializeObject(data), "Info", Session)
        Try
            Dim id As Integer = 0
            Dim resultData As New Dictionary(Of String, Object)


            If Not pageName Is Nothing And pageName <> "" Then
                Try
                    Dim p = db.module_pages.First(Function(f) f.name = pageName)
                    m = p.module
                    p.module.data_source = Helper.GetDataSessionConnectionString(Session)
                    m.data_source = Helper.GetDataSessionConnectionString(Session)
                    For Each f In data
                        For Each i In m.module_items
                            If i.database_column = f.Key Then
                                values.Add(New FormValue(f.Key, f.Value))
                            End If
                        Next
                        dick.Add(f.Key, f.Value)
                    Next
                    Dim forms As New Dictionary(Of String, String)
                    For Each f In values
                        forms.Add(f.Name, f.Value)
                    Next
                    Dim pageParameters As New Dictionary(Of String, String)
                    For Each i In p.module_page_items.Where(Function(f) f.is_show And f.is_deleted = False)
                        pageParameters.Add(i.module_items.database_column, i.module_items.data_types.name)
                    Next
                    resultData.Add("page_parameters", pageParameters)
                    If p.page_types.name = "Add" Then
                        If values.Count > 0 Then
                            Dim iid = Helper.CreateModulePageDataAPI(p, 0, "", forms, Session, Nothing, efConnectionString)
                            id = CInt(iid)
                        Else
                            res.message = "no data provided to create data record"
                        End If
                    End If
                    If p.page_types.name = "Edit" Then
                        If values.Count > 0 Then
                            Dim iid = Helper.UpdateModulePageDataAPI(p, id, "", forms, Session, efConnectionString)
                            id = CInt(iid)
                        Else
                            res.message = "no data provided to be updated"
                        End If

                    End If
                    If p.page_types.name = "Show" Then
                        If Not dataID Is Nothing And dataID <> "" Then
                            Try
                                id = CInt(dataID)
                            Catch ex As Exception
                                res.message = "incorrect data id format provided: '" & dataID & "'"
                            End Try
                        Else
                            res.message = "data id not provided"
                        End If

                    End If
                    If id > 0 Then
                        Dim dataSet = DatabaseHelp.GetModuleData(m, id)
                        If Not dataSet Is Nothing Then
                            Dim row = dataSet.Rows
                            If Not row Is Nothing Then
                                If row.Count > 0 Then
                                    Dim r = row(0)
                                    For Each c As DataColumn In r.Table.Columns
                                        resultData.Add(c.ColumnName, r(c.ColumnName))
                                    Next
                                End If
                            End If
                        End If
                    Else

                    End If
                    If p.page_types.name = "List" Then
                        Dim list As New List(Of Object)

                        Dim whereQuery = ""
                        If Not filters Is Nothing Then
                            If filters.Count > 0 Then
                                For Each ff In filters
                                    If Not ff Is Nothing Then
                                        Dim filterValue = ""
                                        For Each fff In ff
                                            For Each ffvv In fff.Value.Split(",")
                                                filterValue = filterValue & "'" & ffvv & "',"
                                            Next
                                            filterValue = filterValue.Substring(0, filterValue.Length - 1)
                                            whereQuery = whereQuery & " " & fff.Key & " IN(" & filterValue & ") AND"
                                        Next

                                    End If

                                Next
                                whereQuery = whereQuery.Substring(0, whereQuery.Length - 3)
                                Helper.SystemLog("Execute:Filter", "Where Query: " & whereQuery, "Info", Session)
                            End If

                        End If

                        Dim dataList = Helper.GetModuleData(p.module, whereQuery, Session, "", "")
                        Try
                            For Each row In dataList.Rows
                                Dim rd As New Dictionary(Of String, Object)
                                For Each c As DataColumn In row.Table.Columns
                                    rd.Add(c.ColumnName, row(c.ColumnName))
                                Next
                                list.Add(rd)
                            Next
                        Catch ex As Exception

                        End Try

                        resultData.Add(p.module.database_table, list)
                    End If


                Catch ex As Exception
                    res.status = "FAILED"
                    res.message = "Page Retrieval: Error: " & ex.Message
                    res.data = ex.StackTrace
                    Helper.SystemLog("APIController", "Page:Failed: " & JsonConvert.SerializeObject(ex), "Error", Session)
                End Try

            End If
            If Not moduleName Is Nothing And moduleName <> "" Then
                Try
                    moduleName = moduleName.ToLower()
                    moduleName = moduleName.Replace(" ", "_")
                    moduleName = moduleName.Replace("/", "_")
                    m = db.modules.Single(Function(f) f.slug = moduleName)
                    m.data_source = Helper.GetDataSessionConnectionString(Session)
                    For Each f In data
                        For Each i In m.module_items
                            If i.database_column = f.Key Then
                                values.Add(New FormValue(f.Key, f.Value))

                            End If
                        Next

                        dick.Add(f.Key, f.Value)
                    Next

                    If Not actionName Is Nothing And actionName <> "" Then
                        If actionName = "create" Then
                            id = Helper.CreateModuleData(m, 0, "", values)
                            res.message = m.name & " created."
                        End If

                        If actionName = "update" Then
                            id = Helper.UpdateModuleData(m, dataID, "", values)
                            res.message = m.name & " update."
                        End If
                    Else
                        res.message = "Successfull"
                        resultData.Add("module", m.name)
                        Dim moduleItems As New Dictionary(Of String, String)
                        For Each i In m.module_items.Where(Function(f) f.is_deleted = False).OrderBy(Function(f) f.sort_order)
                            moduleItems.Add(i.database_column, i.data_types.name)
                        Next
                        resultData.Add("items", moduleItems)
                        Dim modulePages As New Dictionary(Of String, Object)
                        For Each p In m.module_pages
                            Dim pageItems As New Dictionary(Of String, String)
                            For Each pi In p.module_page_items.Where(Function(f) f.is_deleted = False And f.is_show)
                                pageItems.Add(pi.module_items.database_column, pi.module_items.data_types.name)
                            Next
                            modulePages.Add(p.name, pageItems)
                        Next
                        resultData.Add("pages", modulePages)
                    End If


                Catch ex As Exception
                    res.status = "FAILED"
                    res.message = "Module Retrieval: Error: " & ex.Message
                    res.data = ex.StackTrace
                    Helper.SystemLog("APIController", "Module:Failed: " & JsonConvert.SerializeObject(ex), "Error", Session)
                End Try

            End If
            If Not reportName Is Nothing Then
                If reportName <> "" Then
                    Helper.SystemLog("APIController::Report", "Report Request: " & reportName, "Info", Session)
                    Try
                        Dim report = db.system_reports.First(Function(f) f.report_name = reportName)

                        If Not report.query Is Nothing And report.query <> "" Then
                            Dim reportColumns = DatabaseHelp.GetQueryDatatable(Helper.ParseQueryHtml(report.query.Replace("[QUERY]", ""), Session, Nothing), Helper.GetDataSessionConnectionString(Session), Session)
                            If Not reportColumns Is Nothing Then
                                Dim reportFilters As New Dictionary(Of String, String)
                                Dim reportParameters As New Dictionary(Of String, String)
                                For Each c As DataColumn In reportColumns.Columns
                                    reportFilters.Add(c.ColumnName, c.DataType.ToString())
                                Next
                                Dim queryWhere = " "
                                For Each c In reportFilters
                                    For Each f In data
                                        If c.Key = f.Key And f.Value <> "" Then
                                            If c.Value = "System.String" Then
                                                queryWhere = queryWhere & " [" & c.Key & "] IN("
                                                For Each s In f.Value.Split(",")
                                                    queryWhere = queryWhere & "'" & s & "',"
                                                Next
                                                queryWhere = queryWhere.Substring(0, queryWhere.Length - 1)
                                                queryWhere = queryWhere & ") AND "

                                                reportParameters.Add(c.Key, f.Value)
                                            End If
                                        End If
                                    Next
                                Next
                                If queryWhere <> " " Then
                                    queryWhere = " WHERE " & queryWhere.Substring(0, queryWhere.Length - 4)
                                End If

                                Dim reportData = DatabaseHelp.GetQueryDatatable(Helper.ParseQueryHtml(report.query.Replace("[QUERY]", queryWhere), Session, Nothing), Helper.GetDataSessionConnectionString(Session), Session)
                                Dim list As New List(Of Object)
                                If Not reportData Is Nothing Then
                                    For Each row In reportData.Rows
                                        Dim rd As New Dictionary(Of String, Object)
                                        For Each c As DataColumn In row.Table.Columns
                                            rd.Add(c.ColumnName, row(c.ColumnName))
                                        Next
                                        list.Add(rd)
                                    Next
                                    resultData.Add("parameters", reportParameters)
                                    resultData.Add("count", list.Count)
                                    resultData.Add("current_page", 1)
                                    resultData.Add("total_pages", 1)
                                    resultData.Add("results", list)

                                    res.message = "report execution successful"

                                Else
                                    res.message = "report query error: " & report.report_name & " (" & report.query.Replace("[QUERY]", queryWhere) & ")."

                                End If

                            Else
                                res.message = "report query error: " & report.report_name & " (" & report.query.Replace("[QUERY]", "") & ")."
                            End If
                        Else
                            res.message = "report: " & report.report_name & " query not found."
                        End If

                    Catch ex As Exception
                        res.message = "report not found."
                        Helper.SystemLog("APIController::Report", "Report Request: " & ex.Message, "Info", Session)
                    End Try


                End If
            End If





            res.status = "SUCCESS"
            res.data = resultData
            Helper.SystemLog("APIController", "Success: " & JsonConvert.SerializeObject(res), "Info", Session)


        Catch ex As Exception
            res.status = "FAILED"
            res.message = ex.Message
            res.data = ex.StackTrace
            Helper.SystemLog("APIController", "Failed: " & JsonConvert.SerializeObject(ex), "Error", Session)
        End Try
        Return res
    End Function



End Class

Public Class ModuleDefinition
    Public ModuleName As String
    Public ModuleItems As Dictionary(Of String, String)

End Class


