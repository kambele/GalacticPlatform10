Imports System.Net
Imports System.Web.Http
Imports System.Web.Http.Description
Imports Microsoft.Owin
Imports BSAB
Imports BSAB.Helper
Imports System.Web.Mvc
Imports System.Text.Json
Imports Newtonsoft.Json.Linq
Imports System.Configuration
Imports Newtonsoft.Json
Imports System.IO
Imports System.Text
Imports System.Data.Entity.Core.Mapping
Imports BSAB_RegulatGen.Helper
Imports System.Security.Cryptography
Imports System.Data.Entity.Core.EntityClient
Imports System.Data.SqlClient

Public Class BSABApi
    Inherits ApiController

    ' POST: api/payments
    <Web.Http.HttpPost>
    <ResponseType(GetType(ResponseAPI))>
    Function PostData(ByVal data As JObject) As IHttpActionResult
        Dim res As New ResponseAPI
        Dim moduleName As String = ""
        Dim pageName As String = ""
        Dim systemName As String = "SYSTEM"
        Dim actionName As String = ""
        Dim dataID As String = ""
        Dim m As [module]









        Dim values As New List(Of FormValue)
        Dim values1 As New List(Of FormValue)
        Dim dick As New Dictionary(Of String, Object)
        Dim IsControl = False
        For Each f In data
            IsControl = False
            If f.Key = "moduleName" Then
                moduleName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "pageName" Then
                pageName = f.Value.ToString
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
            If f.Key = "systemName" Then
                systemName = f.Value.ToString
                IsControl = True
            End If
        Next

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
        Try
            m = db.modules.Single(Function(f) f.slug = moduleName)


            For Each f In data
                For Each i In m.module_items
                    If i.database_column = f.Key Then
                        values.Add(New FormValue(f.Key, f.Value))

                    End If
                Next

                dick.Add(f.Key, f.Value)
            Next
            Dim id As Integer = 0

            If Not pageName Is Nothing Then
                Dim p = db.module_pages.First(Function(f) f.name = pageName)
                Dim forms As New Dictionary(Of String, String)
                For Each f In values
                    forms.Add(f.Name, f.Value)
                Next
                If p.page_types.name = "Add" Then
                    Dim iid = Helper.CreateModulePageDataAPI(p, 0, "", forms, Nothing, Nothing, "")

                    id = CInt(iid)
                End If
                If p.page_types.name = "Edit" Then
                    Dim iid = Helper.UpdateModulePageDataAPI(p, id, "", forms, Nothing, "")
                    id = CInt(iid)
                End If
            ElseIf Not moduleName Is Nothing Then
                If actionName = "create" Then
                    id = CreateModuleData(m, 0, "", values)
                    res.message = m.name & " created."
                End If

                If actionName = "update" Then
                    id = UpdateModuleData(m, dataID, "", values)
                    res.message = m.name & " update."
                End If
            End If






            Dim resultData As New Dictionary(Of String, Object)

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
            End If

            res.status = "SUCCESS"
            res.data = resultData
            Helper.SystemLog("APIController", "Success: " & JsonConvert.SerializeObject(res), "Info", Session)


        Catch ex As Exception
            res.status = "FAILED"
            res.message = ex.Message
            res.data = ex
            Helper.SystemLog("APIController", "Failed: " & JsonConvert.SerializeObject(ex), "Error", Session)
        End Try







        Return Ok(res)


    End Function

End Class

Public Class MarisResponseData
    Public Property code As String
    Public Property message As String
    Public Property transactionDate As String
    Public Property transactionNumber As Long
End Class

Public Class MarisResponse
    Public Property additionalData As Object()
    Public Property amount As Decimal
    Public Property mobileNumber As String
    Public Property response As MarisResponseData
    Public Property senderAccountNumber As String
    Public Property senderTransactionNumber As String
End Class