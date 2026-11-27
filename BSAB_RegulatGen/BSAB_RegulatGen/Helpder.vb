Imports System.Collections.Specialized.BitVector32
Imports System.ComponentModel.DataAnnotations
Imports System.Configuration
Imports System.Data.Entity
Imports System.Data.Entity.Core.EntityClient
Imports System.Data.Entity.Core.Mapping
Imports System.Data.Entity.Migrations
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Mail
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography
Imports System.Security.Policy
Imports System.Security.Principal
Imports System.Text
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls.WebParts
Imports System.Windows.Documents
Imports System.Windows.Media.Media3D
Imports System.Windows.Shapes
Imports Antlr.Runtime
Imports Email.Net
Imports Email.Net.Channel
Imports Microsoft.SqlServer
Imports Microsoft.SqlServer.Server
Imports Microsoft.VisualBasic.FileIO
Imports Net.Mail
Imports Net.Mime
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports QRCoder
Imports SelectPdf
Public Class Helper

    Public Shared IsDesign As Boolean = True
    Public Shared IsBuild As Boolean = True
    Public Shared IsDeploy As Boolean = True


    Public Shared Function GetWorkspaceQuery(ByVal w As Workspace, ByVal ws As List(Of WorkspaceFilterPostItem), ByVal db As BSABEntities) As String
        Dim query = "SELECT " & "[" & w.WorkspaceModule.database_table & "].[id],"
        Dim ft As New Dictionary(Of String, String)

        For Each ii In ws
            Dim im = db.modules.Single(Function(f) f.id = ii.ModuleId)
            Dim imi = db.module_items.Single(Function(f) f.id = ii.ModuleItemId)
            query = query & "[" & im.database_table & "].[" & imi.database_column & "],"
        Next
        query = query.Substring(0, query.Length - 1)
        query = query & vbCrLf & " FROM [" & w.WorkspaceModule.database_table & "] [" & w.WorkspaceModule.database_table & "] " & vbCrLf
        For Each ii In ws
            If ii.IsMain = False Then
                Try

                    Dim imi = db.module_items.Single(Function(f) f.id = ii.ForeignItemId)
                    ft.Add(imi.module1.database_table, imi.module1.database_table)
                    query = query & " LEFT JOIN [" & imi.module1.database_table & "] [" & imi.module1.database_table & "] ON [" & imi.module1.database_table & "].id = [" & w.WorkspaceModule.database_table & "].[" & imi.database_column & "] " & vbCrLf

                Catch ex As Exception

                End Try


            End If
        Next
        Return query
    End Function
    Public Shared Function GetLayout(ByVal Session As Dictionary(Of String, Object)) As String
        If Helper.IsEntityUserCompany(Session) Then
            Return "_LayoutPlatformLimitless"
        Else
            Return "_LayoutPlatformLimitlessPortal"
        End If
    End Function
    Public Shared Function ImportModule(ByVal sourceSystem As String, ByVal sourceModule As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim result As String = ""

        Try
            Dim sourceDb As New BSABEntities(Helper.GetSessionConnectionString(Session).Replace(Session("System"), sourceSystem))
            result = result & "Source Connection Okay:" & vbCrLf
            Try
                Dim destDb As New BSABEntities(Helper.GetSessionConnectionString(Session))
                result = result & "Destination Connection Okay:" & vbCrLf

                Try
                    Dim sm = sourceDb.modules.Single(Function(f) f.slug = sourceModule)
                    result = result & "Source Module Okay:" & vbCrLf
                    ''Create Module
                    Dim newM As [module] = Nothing
                    Try
                        newM = destDb.modules.Single(Function(f) f.slug = sourceModule)
                        result = result & "Module Existing..." & vbCrLf
                        Helper.DeleteModule(newM.id, Session, destDb)
                        result = result & "Module Deletion Completed..." & vbCrLf
                    Catch ex As Exception
                    End Try

                    Try
                        newM = destDb.modules.Single(Function(f) f.slug = sourceModule)
                        newM.name = sm.name
                        newM.description = sm.description
                        newM.page_subtitle = sm.page_subtitle
                        newM.page_title = sm.page_title
                        newM.module_type_id = sm.module_type_id
                        newM.unique_type = sm.unique_type
                        newM.sort_order = sm.sort_order
                        newM.alias = sm.alias
                        newM.slug = sm.slug
                        newM.data_source = sm.data_source
                        newM.database_table = sm.database_table
                        newM.version = sm.version
                        newM.is_active = sm.is_active
                        newM.is_show = sm.is_show
                        newM.is_deleted = sm.is_deleted

                        result = result & "Updating Module: " & vbCrLf

                    Catch ex As Exception
                        newM = New [module]
                        newM.name = sm.name
                        newM.description = sm.description
                        newM.page_subtitle = sm.page_subtitle
                        newM.page_title = sm.page_title
                        newM.module_type_id = sm.module_type_id
                        newM.unique_type = sm.unique_type
                        newM.sort_order = sm.sort_order
                        newM.alias = sm.alias
                        newM.slug = sm.slug
                        newM.data_source = sm.data_source
                        newM.database_table = sm.database_table
                        newM.version = sm.version
                        newM.is_active = sm.is_active
                        newM.is_show = sm.is_show
                        newM.is_deleted = sm.is_deleted
                        result = result & "Creating New Module: " & vbCrLf

                        destDb.modules.Add(newM)
                    End Try

                    Try
                        destDb.SaveChanges()
                        result = result & "Module Created/Updated Successfully: " & vbCrLf
                        newM = destDb.modules.Single(Function(f) f.slug = sourceModule)
                    Catch ex As Exception
                        result = result & "Saving Module Error: " & ex.Message & vbCrLf
                        result = result & "Saving Module Error: " & ex.StackTrace & vbCrLf
                    End Try


                    For Each i In sm.module_items
                        result = result & "Creating New Module Item: " & i.name & " (" & i.slug & ")" & vbCrLf
                        Dim ii As New module_items
                        ii.id = Guid.NewGuid()
                        ii.module_id = newM.id
                        ii.name = i.name
                        ii.calculated_value_expression = i.calculated_value_expression
                        ii.calculated_value_item = i.calculated_value_item
                        ii.calculated_value_module = i.calculated_value_module
                        ii.calculated_value_where_item = i.calculated_value_where_item
                        ii.condition = i.condition
                        ii.control_type_id = i.control_type_id
                        ii.database_column = i.database_column
                        ii.dataenum = i.dataenum
                        ii.datatable = i.datatable
                        ii.data_source = i.data_source
                        ii.data_type_id = i.data_type_id
                        ii.default_value = i.default_value
                        ii.disabled = i.disabled
                        If Not i.foreign_module_id Is Nothing Then
                            Try
                                Dim ffmm = destDb.modules.Single(Function(f) f.slug = i.module1.slug)
                                ii.foreign_module_id = ffmm.id
                            Catch ex As Exception
                                result = result & "Foreign Module Not found: " & i.module1.name & vbCrLf
                            End Try
                        End If
                        ii.help = i.help
                        ii.icon = i.icon
                        ii.initial_value_expression = i.initial_value_expression
                        ii.initial_value_item = i.initial_value_item
                        ii.initial_value_module = i.initial_value_module
                        ii.initial_value_where_item = i.initial_value_where_item
                        ii.is_deleted = i.is_deleted
                        ii.is_required = i.is_required
                        ii.length = i.length
                        ii.parsable = i.parsable
                        ii.placeholder = i.placeholder
                        ii.readonly = i.readonly
                        ii.slug = i.slug
                        ii.sort_order = i.sort_order
                        ii.style = i.style
                        ii.validation = i.validation
                        ii.where_query = i.where_query

                        result = result & "To be created: " & Newtonsoft.Json.JsonConvert.SerializeObject(ii) & vbCrLf
                        destDb.module_items.Add(ii)
                    Next

                    Try
                        destDb.SaveChanges()
                        result = result & "Module Items Created Successfully " & vbCrLf
                    Catch ex As Exception
                        result = result & "Saving Module Items Error: " & ex.Message & vbCrLf

                        result = result & Newtonsoft.Json.JsonConvert.SerializeObject(ex) & vbCrLf
                    End Try
                    For Each p In sm.module_pages
                        Try
                            Dim pp = destDb.module_pages.Single(Function(f) f.name = p.name And f.module.slug = sm.slug)
                            pp.insert_trigger = p.insert_trigger
                            pp.update_trigger = p.update_trigger
                            pp.delete_trigger = p.delete_trigger
                            pp.label = p.label
                            pp.layout = p.layout
                            pp.condition = p.condition
                            pp.hide_until_search = p.hide_until_search
                            pp.icon = p.icon
                            pp.page_type_id = p.page_type_id
                            pp.style = p.style
                            pp.type = p.type
                            pp.where_query = p.where_query
                        Catch ex As Exception
                            Dim pp As New module_pages
                            pp.id = Guid.NewGuid
                            pp.name = p.name
                            pp.description = p.description
                            pp.module_id = newM.id
                            pp.insert_trigger = p.insert_trigger
                            pp.update_trigger = p.update_trigger
                            pp.delete_trigger = p.delete_trigger
                            pp.label = p.label
                            pp.layout = p.layout
                            pp.condition = p.condition
                            pp.hide_until_search = p.hide_until_search
                            pp.icon = p.icon
                            pp.page_type_id = p.page_type_id
                            pp.style = p.style
                            pp.type = p.type
                            pp.where_query = p.where_query

                            destDb.module_pages.Add(pp)
                        End Try
                    Next
                    Try
                        destDb.SaveChanges()
                    Catch ex As Exception
                        result = result & "Saving Module Pages Error: " & ex.Message & vbCrLf
                        result = result & Newtonsoft.Json.JsonConvert.SerializeObject(ex) & vbCrLf
                    End Try

                    For Each p In sm.module_pages
                        Dim pp = destDb.module_pages.Single(Function(f) f.page_type_id = p.page_type_id And f.name = p.name And f.module_id = newM.id)
                        For Each pi In p.module_page_items
                            Dim ii = destDb.module_items.Single(Function(f) f.slug = pi.module_items.slug And f.name = pi.module_items.name And f.module_id = newM.id)

                            Try
                                Dim ppii = destDb.module_page_items.Single(Function(f) f.slug = pi.slug And f.module_page_id = pp.id)



                                ppii.col = pi.col
                                ppii.colspan = pi.colspan
                                ppii.condition = pi.condition
                                ppii.control_type_id = pi.control_type_id
                                ppii.default_value = pi.default_value
                                ppii.disabled = pi.disabled
                                ppii.height = pi.height
                                ppii.help = pi.help
                                ppii.icon = pi.icon
                                ppii.is_custom_control = pi.is_custom_control
                                ppii.is_deleted = pi.is_deleted
                                ppii.is_show = pi.is_show
                                ppii.is_required = pi.is_required
                                ppii.placeholder = pi.placeholder
                                ppii.readonly = pi.readonly
                                ppii.row = pi.row
                                ppii.rowspan = pi.rowspan
                                ppii.show_options = pi.show_options
                                ppii.slug = pi.slug
                                ppii.style = pi.style
                                ppii.type = pi.type
                                ppii.validation = pi.validation
                                ppii.where_query = pi.where_query
                                ppii.width = pi.width


                            Catch ex As Exception
                                Dim ppii As New module_page_items

                                ppii.id = Guid.NewGuid
                                ppii.module_item_id = ii.id
                                ppii.module_page_id = pp.id
                                ppii.col = pi.col
                                ppii.colspan = pi.colspan
                                ppii.condition = pi.condition
                                ppii.control_type_id = pi.control_type_id
                                ppii.default_value = pi.default_value
                                ppii.disabled = pi.disabled
                                ppii.height = pi.height
                                ppii.help = pi.help
                                ppii.icon = pi.icon
                                ppii.is_custom_control = pi.is_custom_control
                                ppii.is_deleted = pi.is_deleted
                                ppii.is_show = pi.is_show
                                ppii.is_required = pi.is_required
                                ppii.placeholder = pi.placeholder
                                ppii.readonly = pi.readonly
                                ppii.row = pi.row
                                ppii.rowspan = pi.rowspan
                                ppii.show_options = pi.show_options
                                ppii.slug = pi.slug
                                ppii.style = pi.style
                                ppii.type = pi.type
                                ppii.validation = pi.validation
                                ppii.where_query = pi.where_query
                                ppii.width = pi.width

                                destDb.module_page_items.Add(ppii)
                            End Try

                        Next
                    Next
                    Try
                        destDb.SaveChanges()
                    Catch ex As Exception
                        result = result & "Saving Module Page Items Error: " & ex.Message & vbCrLf
                        result = result & Newtonsoft.Json.JsonConvert.SerializeObject(ex) & vbCrLf
                    End Try

                Catch ex As Exception
                    result = result & "Source Module Error: " & ex.Message & vbCrLf
                    result = result & Newtonsoft.Json.JsonConvert.SerializeObject(ex) & vbCrLf
                End Try


            Catch ex As Exception
                result = result & "Destination Connection Error: " & ex.Message & vbCrLf
            End Try
        Catch ex As Exception
            result = result & "Source Connection Error: " & ex.Message & vbCrLf
        End Try

        Helper.SystemLog("Module Importer", result, "Info", Session)
        Return result
    End Function
    Public Shared Function IsBaseSystem(ByVal Session As Dictionary(Of String, Object)) As Boolean
        If BSAB_RegulatGen.Helper.GetDataSessionConnectionString(Session).Contains("SYSTEM") Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function GetAuditTrails(ByVal m As [module], ByVal dataID As String, ByVal Session As Dictionary(Of String, Object)) As DataTable
        Dim audits As DataTable = Nothing

        audits = Helper.GetQueryDataTable("SELECT * FROM module_audit_trails WHERE [module] = '" & m.id.ToString() & "' 
AND data_id = '" & dataID & "' 
AND ")

        Return audits
    End Function
    Public Shared Function GetTimeAgo(ByVal inputDateTime As DateTime) As String
        Dim timeSpan As TimeSpan = DateTime.Now - inputDateTime

        If timeSpan.TotalSeconds < 60 Then
            Return $"{Math.Floor(timeSpan.TotalSeconds)} seconds ago"
        ElseIf timeSpan.TotalMinutes < 60 Then
            Return $"{Math.Floor(timeSpan.TotalMinutes)} minutes ago"
        ElseIf timeSpan.TotalHours < 24 Then
            Return $"{Math.Floor(timeSpan.TotalHours)} hours ago"
        ElseIf timeSpan.TotalDays < 7 Then
            Return $"{Math.Floor(timeSpan.TotalDays)} days ago"
        Else
            Return inputDateTime.ToString("dd MMM yyyy") & " at " & inputDateTime.ToString("HH:mm")
        End If
    End Function

    Public Shared Function DictionaryToTable(ByVal dick As Dictionary(Of String, String)) As String
        Dim exclude = New List(Of String)
        exclude.Add("id")
        exclude.Add("is_sync")
        exclude.Add("note")
        exclude.Add("child_module")
        exclude.Add("child_data")
        exclude.Add("entity_id")
        exclude.Add("is_deleted")
        exclude.Add("date_created")
        exclude.Add("date_updated")
        exclude.Add("created_by")
        exclude.Add("updated_by")
        exclude.Add("deleted_by")
        exclude.Add("date_deleted")
        Dim html = ""
        html = html & "<table class='table-bordered table-striped'>" & vbCrLf
        html = html & "<thead>" & vbCrLf
        html = html & "<tr>" & vbCrLf
        html = html & "<th>Field</th>" & vbCrLf
        html = html & "<th>Value</th>" & vbCrLf
        html = html & "</tr>" & vbCrLf
        html = html & "</thead>" & vbCrLf
        html = html & "<tbody>" & vbCrLf
        For Each l In dick
            If Not exclude.Contains(l.Key) Then
                html = html & "<tr>" & vbCrLf
                html = html & "<td>" & vbCrLf
                html = html & Helper.GetColumnLabel(l.Key) & vbCrLf
                html = html & "</td>" & vbCrLf
                html = html & "<td>" & vbCrLf
                html = html & l.Value & vbCrLf
                html = html & "</td>" & vbCrLf
                html = html & "</tr>" & vbCrLf
            End If

        Next
        html = html & "</tbody>" & vbCrLf
        html = html & "</table>" & vbCrLf
        Return html
    End Function
    Public Shared Function IsUpdateToDate(ByVal coreModule As [module], ByVal destModule As [module]) As Boolean

        Dim up_to_date As Boolean = True

        If coreModule.alias <> destModule.alias Then
            up_to_date = False
        End If
        If coreModule.icon <> destModule.icon Then
            up_to_date = False
        End If
        If coreModule.sort_order <> destModule.sort_order Then
            up_to_date = False
        End If

        If coreModule.module_type_id <> destModule.module_type_id Then
            up_to_date = False
        End If


        If coreModule.module_items.Count <> destModule.module_items.Count Then
            up_to_date = False
        End If

        For Each i In coreModule.module_items
            Try
                Dim ii = destModule.module_items.Single(Function(f) f.slug = i.slug)

                If ii.where_query <> i.where_query Then
                    up_to_date = False
                End If
                If ii.validation <> i.validation Then
                    up_to_date = False
                End If
                If ii.style <> i.style Then
                    up_to_date = False
                End If
                If ii.sort_order <> i.sort_order Then
                    up_to_date = False
                End If
                If ii.readonly <> i.readonly Then
                    up_to_date = False
                End If
                If ii.placeholder <> i.placeholder Then
                    up_to_date = False
                End If
                If ii.parsable <> i.parsable Then
                    up_to_date = False
                End If

                If ii.length <> i.length Then
                    up_to_date = False
                End If
                If ii.is_required <> i.is_required Then
                    up_to_date = False
                End If
                If ii.icon <> i.icon Then
                    up_to_date = False
                End If
                If ii.help <> i.help Then
                    up_to_date = False
                End If
                If ii.disabled <> i.disabled Then
                    up_to_date = False
                End If
                If ii.default_value <> i.default_value Then
                    up_to_date = False
                End If
                If ii.data_type_id <> i.data_type_id Then
                    up_to_date = False
                End If
                If ii.data_source <> i.data_source Then
                    up_to_date = False
                End If
                If ii.dataenum <> i.dataenum Then
                    up_to_date = False
                End If
                If ii.control_type_id <> i.control_type_id Then
                    up_to_date = False
                End If
                If ii.condition <> i.condition Then
                    up_to_date = False
                End If


                For Each mpi In i.module_page_items
                    For Each mmppii In ii.module_page_items
                        If mpi.slug = mmppii.slug Then
                            If mpi.col <> mmppii.col Then
                                up_to_date = False
                            End If
                            If mpi.colspan <> mmppii.colspan Then
                                up_to_date = False
                            End If
                            If mpi.row <> mmppii.row Then
                                up_to_date = False
                            End If
                            If mpi.rowspan <> mmppii.rowspan Then
                                up_to_date = False
                            End If
                            If mpi.height <> mmppii.height Then
                                up_to_date = False
                            End If
                            If mpi.width <> mmppii.width Then
                                up_to_date = False
                            End If
                            If mpi.is_required <> mmppii.is_required Then
                                up_to_date = False
                            End If
                            If mpi.readonly <> mmppii.readonly Then
                                up_to_date = False
                            End If
                            If mpi.condition <> mmppii.condition Then
                                up_to_date = False
                            End If
                            If mpi.control_type_id <> mmppii.control_type_id Then
                                up_to_date = False
                            End If
                            If mpi.where_query <> mmppii.where_query Then
                                up_to_date = False
                            End If
                            If mpi.disabled <> mmppii.disabled Then
                                up_to_date = False
                            End If
                            If mpi.is_custom_control <> mmppii.is_custom_control Then
                                up_to_date = False
                            End If
                            If mpi.is_show <> mmppii.is_show Then
                                up_to_date = False
                            End If
                            If mpi.default_value <> mmppii.default_value Then
                                up_to_date = False
                            End If
                            If mpi.show_options <> mmppii.show_options Then
                                up_to_date = False
                            End If

                            If mpi.style <> mmppii.style Then
                                up_to_date = False
                            End If

                        End If
                    Next
                Next

            Catch ex As Exception
            End Try
        Next

        Return up_to_date


    End Function

    Public Shared Function ParseQuery(ByVal m As [module], ByVal row As DataRow, ByVal query As String) As String
        If query <> "" Or Not query Is Nothing Then

            Try

                If Not row Is Nothing Then
                    Dim id = row("id").ToString()
                    If Not IsDBNull(id) Then
                        query = query.Replace("[id]", "'" & id & "'")
                    Else
                    End If
                    For Each i In m.module_items
                        Try
                            If query.Contains("[" & i.database_column & "]") Then
                                log("RUNTIME Check: " & "[" & i.database_column & "]" & vbCrLf)
                                Dim v = row(i.database_column).ToString

                                If Not IsDBNull(v) Then

                                    log("RUNTIME Check: " & "[" & i.database_column & "] VALID" & vbCrLf)

                                    If i.data_type_id = 8 Or i.data_type_id = 9 Then
                                        query = query.Replace("[" & i.database_column & "]", "" & v & "")
                                    Else
                                        query = query.Replace("[" & i.database_column & "]", "'" & v & "'")
                                    End If


                                Else
                                    log("RUNTIME Check: " & "[" & i.database_column & "] is NULL" & vbCrLf)
                                End If

                            End If
                        Catch ex As Exception

                        End Try

                    Next



                Else

                End If



                For Each f In HttpContext.Current.Request.Form
                    Try
                        If query.Contains("[" & f.ToString.Replace(HttpContext.Current.Request.Form("prefix"), "") & "]") Then
                            log("RUNTIME Check: " & "[" & f.ToString.Replace(HttpContext.Current.Request.Form("prefix"), "") & "]" & vbCrLf)


                            query = query.Replace("[" & f.ToString.Replace(HttpContext.Current.Request.Form("prefix"), "") & "]", "'" & HttpContext.Current.Request.Form(f) & "'")

                        End If
                    Catch ex As Exception

                    End Try
                Next





                query = query.Replace("[RUNTIME:CURRENT_USER_ID]", System.Web.HttpContext.Current.Session("CURRENT_USER_ID"))
                query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", System.Web.HttpContext.Current.Session("CURRENT_USER_ROLES"))
                query = query.Replace("[NOW]", DateTime.Now.ToString)
                query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
                'query = query.Replace("[module_id]", m.id.ToString())
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")


                log("RUNTIME Query: " & query & vbCrLf)
            Catch ex As Exception

            End Try

            Return query
        Else
            Return Nothing
        End If

    End Function


    Public Shared Function ParseQueryHtml(ByVal m As [module], ByVal row As DataRow, ByVal query As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As String
        If Not query Is Nothing Then

            Try

                If Not row Is Nothing Then
                    Dim id = row("id").ToString()
                    If Not IsDBNull(id) Then
                        query = query.Replace("[id]", "'" & id & "'")
                        query = query.Replace("[ID]", "'" & id & "'")
                    End If
                    query = query.Replace("[TABLE]", m.database_table)
                    For Each i In m.module_items
                        Try
                            Dim v = row(i.database_column).ToString

                            If Not IsDBNull(v) Then
                                If i.data_type_id = 8 Or i.data_type_id = 9 Then
                                    query = query.Replace("[" & i.database_column & "]", "" & v & "")
                                Else
                                    query = query.Replace("[" & i.database_column & "]", "'" & v & "'")
                                End If
                            End If
                        Catch ex As Exception
                            'Helper.SystemLog("ParseQuery: " & i.database_column, ex.Message, "Error", Session)
                            'Helper.SystemLog("ParseQuery: " & i.database_column, ex.StackTrace, "Error", Session)
                        End Try

                    Next



                Else
                    'Helper.SystemLog("ParseQuery: " & m.database_table, "No Data Row", "Error", Session)
                End If

                If Not Form Is Nothing Then
                    For Each f In Form
                        Try
                            If query.Contains("[" & f.ToString.Replace(Form("prefix"), "") & "]") Then
                                log("RUNTIME Check: " & "[" & f.ToString.Replace(Form("prefix"), "") & "]" & vbCrLf)


                                query = query.Replace("[" & f.ToString.Replace(Form("prefix"), "") & "]", "'" & Form(f.Value) & "'")

                            End If
                        Catch ex As Exception

                        End Try
                    Next



                End If




                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                End If
                If Session.ContainsKey("CURRENT_USER_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                End If

                query = query.Replace("[NOW]", DateTime.Now.ToString)
                query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
            Catch ex As Exception
                'query = ex.Message
            End Try
            Return query
        Else
            Return Nothing
        End If

    End Function

    Public Shared Function ParseContentHtml(ByVal row As DataRow, ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As String
        If Not query Is Nothing Then

            Try

                If Not row Is Nothing Then
                    For Each c As DataColumn In row.Table.Columns
                        Dim v = row(c.ColumnName).ToString
                        query = query.Replace("[" & c.ColumnName & "]", v)
                    Next
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                End If
                If Session.ContainsKey("CURRENT_USER_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                End If
                query = query.Replace("[NOW]", DateTime.Now.ToString)
                query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
            Catch ex As Exception
                'query = ex.Message
            End Try
            Return query
        Else
            Return Nothing
        End If

    End Function

    Public Shared Function ParseQueryHtml(ByVal query As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As String
        If query <> "" Or Not query Is Nothing Then



            If Session.ContainsKey("CURRENT_USER_ID") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
            End If
            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
            End If
            If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
            End If
            If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
            End If
            query = query.Replace("[NOW]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            query = query.Replace("[TODAY]", DateTime.Now.ToString("yyyy-MM-dd"))
            query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            query = query.Replace("[RUNTIME:TODAY]", DateTime.Now.ToString("yyyy-MM-dd"))
            'query = query.Replace("[]", "")

            If Not Session Is Nothing Then
                For Each s In Session
                    query = query.Replace("[" & s.Key & "]", s.Value)
                Next
            End If

            If Not Form Is Nothing Then

            End If


            'log("RUNTIME Query: " & query & vbCrLf)

        End If

        Return query

    End Function

    Public Shared Function ParseQueryHtml(ByVal query As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal row As DataRow) As String
        If query <> "" Or Not query Is Nothing Then

            If Session.ContainsKey("CURRENT_USER_ID") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
            End If
            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
            End If
            query = query.Replace("[NOW]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            query = query.Replace("[TODAY]", DateTime.Now.ToString("yyyy-MM-dd"))
            query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            query = query.Replace("[RUNTIME:TODAY]", DateTime.Now.ToString("yyyy-MM-dd"))
            'query = query.Replace("[]", "")

            If Not Session Is Nothing Then
                For Each s In Session
                    query = query.Replace("[" & s.Key & "]", s.Value)
                Next
            End If
            For Each r As DataColumn In row.Table.Columns
                query = query.Replace("[" & r.ColumnName & "]", row(r.ColumnName).ToString())
            Next

            log("RUNTIME Query: " & query & vbCrLf)

        End If

        Return query

    End Function
    Public Shared Function ParseQueryFromForm(ByVal m As [module], ByVal request As HttpRequest, ByVal query As String, ByVal prefix As String) As String


        If query <> "" Or Not query Is Nothing Then
            query = query.Replace(prefix, "")
            Try

                For Each i In m.module_items
                    If query.Contains("[" & i.database_column & "]") Then
                        log("RUNTIME Check: " & "[" & i.database_column & "]" & vbCrLf)
                        Dim v = request.Form(i.database_column & prefix)
                        query = query.Replace("[" & i.database_column & "]", "'" & v & "'")

                    End If
                Next

                query = query.Replace("[CURRENT_USER_ID]", System.Web.HttpContext.Current.Session("CURRENT_USER_ID"))
                query = query.Replace("[CURRENT_USER_ROLES]", System.Web.HttpContext.Current.Session("CURRENT_USER_ROLES"))
                'query = query.Replace("[module_id]", m.id.ToString())
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")


                log("RUNTIME Query: " & query & vbCrLf)
            Catch ex As Exception

            End Try

            Return query
        Else
            Return Nothing
        End If

    End Function


    Public Shared Function ParseQueryFromFormHtml(ByVal m As [module], ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal query As String, ByVal prefix As String) As String
        Helper.SystemLog("ParseQueryFromFormHtml", "Try Parse: " & query, "Info", Session)

        If Not query Is Nothing And query <> "" Then
            Helper.SystemLog("ParseQueryFromFormHtml", "Parse: " & query, "Info", Session)
            Try

                For Each i In m.module_items
                    If query.Contains("[[" & i.database_column & "]]") Then
                        log("RUNTIME Check: " & "[" & i.database_column & "]" & vbCrLf)

                        If Form.ContainsKey(i.database_column & prefix) Then
                            Dim v = Form(i.database_column & prefix)
                            query = query.Replace("[[" & i.database_column & "]]", "" & v & "")
                        End If


                    End If
                    If query.Contains("[" & i.database_column & "]") Then
                        log("RUNTIME Check: " & "[" & i.database_column & "]" & vbCrLf)

                        If Form.ContainsKey(i.database_column & prefix) Then
                            Dim v = Form(i.database_column & prefix)
                            query = query.Replace("[" & i.database_column & "]", "'" & v & "'")
                        End If


                    End If

                Next

                If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                End If


                Helper.SystemLog("ParseQueryFromFormHtml", "Runtime: " & query, "Info", Session)
            Catch ex As Exception
                Helper.SystemLog("ParseQueryFromFormHtml", "Exception: " & ex.Message, "Info", Session)
            End Try
            query = query.Replace("[NOW]", DateTime.Now.ToString)
            query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)

            Helper.SystemLog("ParseQueryFromFormHtml", "Final: " & query, "Info", Session)
        End If
        Return query
    End Function
    Public Shared Function FilterSearch(ByVal Request As Dictionary(Of String, String), ByVal S As Dictionary(Of String, Object), ByVal db As BSABEntities) As Dictionary(Of String, String)
        Dim Session As New Dictionary(Of String, String)
        Try




            Dim start = Request("start")
            Dim endd = Request("end")

            Helper.SystemLog("FilterSearch", "Start: " & start, "Info", S)
            Helper.SystemLog("FilterSearch", "End: " & endd, "Info", S)

            Dim pid = Guid.Parse(Request("page"))
            Dim p = db.module_pages.Single(Function(f) f.id = pid)
            Helper.SystemLog("FilterSearch", "Start: " & start, "Info", S)
            Dim where = ""

            For Each i In p.module.module_items
                Helper.SystemLog("FilterSearch", "Item: " & i.name, "Info", S)
                If i.control_types.name = "MODULE" Then
                    If Request.ContainsKey(i.database_column & "[]") Then
                        If Not Request(i.database_column & "[]") Is Nothing Then
                            Helper.SystemLog("FilterSearch", "Item: " & i.name & " is provided", "Info", S)
                            Helper.SystemLog("FilterSearch", "Item: " & i.name & ": " & Request(i.database_column & "[]"), "Info", S)
                            If Request(i.database_column & "[]") <> "" Then
                                where = where & " " & i.database_column & " IN("
                                For Each v In Request(i.database_column & "[]").Split(",")
                                    where = where & "'" & v & "',"
                                Next
                                where = where.Substring(0, where.Length - 1)
                                where = where & ") AND "
                            End If
                            Session.Add("Search_" & i.database_column & "[]", Request(i.database_column & "[]"))
                            'Helper.log("  >> Add " & "Search_" & i.database_column & "[]" & " to session: " & Request(i.database_column & "[]"), True)
                        End If
                    End If

                End If

                If i.control_types.name = "DROPDOWN" Then
                    'Helper.log("  >> is dropdown : " & i.name, True)
                    'Helper.log("  >> is dropdown : " & Request(i.database_column), True)
                    If Request.ContainsKey(i.database_column & "[]") Then
                        If Not Request(i.database_column & "[]") Is Nothing Then
                            'Helper.log("  >> provided : " & Request(i.database_column & "[]"), True)
                            If Request(i.database_column & "[]") <> "" Then
                                where = where & " " & i.database_column & " IN("
                                For Each v In Request(i.database_column & "[]").Split(",")
                                    where = where & "'" & v & "',"
                                Next
                                where = where.Substring(0, where.Length - 1)
                                where = where & ") AND "
                            End If
                            Session.Add("Search_" & i.database_column & "[]", Request(i.database_column & "[]"))
                            'Helper.log("  >> Add " & "Search_" & i.database_column & "[]" & " to session: " & Request(i.database_column & "[]"), True)
                        End If
                    End If

                End If
                If i.control_types.name = "DATE" Or i.control_types.name = "DATETIME" Then
                    'Helper.log("  >> is date : " & i.name, True)
                    Dim date1 = ""
                    Dim date2 = ""
                    If Request.ContainsKey(i.database_column & "1") Then
                        If Not Request(i.database_column & "1") Is Nothing Then
                            'Helper.log("  >> provided : " & Request(i.database_column & "1"), True)
                            If Request(i.database_column & "1") <> "" Then
                                date1 = Request(i.database_column & "1")
                            End If
                            Session.Add("Search_" & i.database_column & "1", Request(i.database_column & "1"))
                            'Helper.log("  >> Add " & "Search_" & i.database_column & "1" & " to session: " & Request(i.database_column & "1"), True)
                        End If
                    End If

                    If Request.ContainsKey(i.database_column & "2") Then
                        If Not Request(i.database_column & "2") Is Nothing Then
                            'Helper.log("  >> provided : " & Request(i.database_column & "2"), True)
                            If Request(i.database_column & "2") <> "" Then
                                date2 = Request(i.database_column & "2")
                            End If
                            Session.Add("Search_" & i.database_column & "2", Request(i.database_column & "2"))
                            'Helper.log("  >> Add " & "Search_" & i.database_column & "2" & " to session: " & Request(i.database_column & "2"), True)
                        End If
                    End If


                    If date1 <> "" And date2 <> "" Then
                        Try
                            date1 = Date.ParseExact(date1, "dd/MM/yyyy",
            System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd")
                        Catch ex As Exception

                        End Try
                        Try
                            date2 = Date.ParseExact(date2, "dd/MM/yyyy",
            System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd")
                        Catch ex As Exception

                        End Try




                        where = where & " ( " & i.database_column & " BETWEEN '" & date1 & "' AND '" & date2 & "' ) AND "
                    ElseIf date1 <> "" And date2 = "" Then
                        Try
                            date1 = Date.ParseExact(date1, "dd/MM/yyyy",
            System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd")
                        Catch ex As Exception

                        End Try
                        ''where = where & " ( DAY(" & i.database_column & ") = DAY(convert(date, '" & date1 & "' ))  AND MONTH(" & i.database_column & ") = MONTH(convert(date, '" & date1 & "' )) AND YEAR(" & i.database_column & ") = YEAR(convert(date, '" & date1 & "' )) AND "
                        where = where & " ( " & i.database_column & " >= '" & date1 & " 00:00:00' ) AND "
                    End If


                End If

                If i.control_types.name = "SHORT-TEXT" And (i.data_types.name = "Text" Or i.data_types.name = "String") Then
                    If Request.ContainsKey(i.database_column) Then
                        If Not Request(i.database_column) Is Nothing Then
                            'Helper.log("  >> provided : " & Request(i.database_column), True)
                            If Request(i.database_column) <> "" Then
                                where = where & i.database_column & " LIKE '%" & Request(i.database_column) & "%' AND "
                            End If
                            Session.Add("Search_" & i.database_column, Request(i.database_column))
                            'Helper.log("  >> Add " & "Search_" & i.database_column & " to session: " & Request(i.database_column), True)
                        End If
                    End If






                End If

                If i.control_types.name = "SHORT-TEXT" And (i.data_types.name = "Integer" Or i.data_types.name = "Decimal") Then
                    'Helper.log("  >> is date : " & i.name, True)
                    Dim date1 = ""
                    Dim date2 = ""
                    If Request.ContainsKey(i.database_column & "1") Then
                        If Not Request(i.database_column & "1") Is Nothing Then
                            'Helper.log("  >> provided : " & Request(i.database_column & "1"), True)
                            If Request(i.database_column & "1") <> "" Then
                                date1 = Request(i.database_column & "1")
                            End If
                            Session.Add("Search_" & i.database_column & "1", Request(i.database_column & "1"))
                            'Helper.log("  >> Add " & "Search_" & i.database_column & "1" & " to session: " & Request(i.database_column & "1"), True)
                        End If
                    End If

                    If Request.ContainsKey(i.database_column & "2") Then
                        If Not Request(i.database_column & "2") Is Nothing Then
                            'Helper.log("  >> provided : " & Request(i.database_column & "2"), True)
                            If Request(i.database_column & "2") <> "" Then
                                date2 = Request(i.database_column & "2")
                            End If
                            Session.Add("Search_" & i.database_column & "2", Request(i.database_column & "2"))
                            'Helper.log("  >> Add " & "Search_" & i.database_column & "2" & " to session: " & Request(i.database_column & "2"), True)
                        End If
                    End If


                    If date1 <> "" And date2 <> "" Then
                        where = where & " ( " & i.database_column & " BETWEEN '" & date1 & "' AND '" & date2 & "' ) AND "
                    ElseIf date1 <> "" And date2 = "" Then
                        where = where & i.database_column & " >= " & date1 & " AND "
                    End If


                End If



            Next
            If where.EndsWith("AND ") Then
                where = where.Substring(0, where.Length - 4)
            End If
            'Helper.log("Form : " & Request.Count, True)
            'Helper.log("Where : " & where, True)


            Dim page As String = "1"
            If Not Request("pagination") Is Nothing And Request("pagination") <> "" Then
                page = Request("pagination")
            End If


            'Helper.log("Page : " & page, True)

            Session.Add("SearchModule", p.module.id.ToString())
            Session.Add(p.module.id.ToString() & "SearchWhere", where)
            Session.Add(p.module.id.ToString() & "Page", page)


            Helper.SystemLog("FilterSearch", "Session: " & JsonConvert.SerializeObject(Session), "Info", S)

        Catch ex As Exception
            Helper.SystemLog("FilterSearch", "Exception: " & ex.Message, "Info", S)
            Helper.SystemLog("FilterSearch", "Exception: " & ex.StackTrace, "Info", S)
            Helper.SystemLog("FilterSearch", "Exception: " & JsonConvert.SerializeObject(ex), "Info", S)
        End Try
        Return Session
    End Function


    Public Shared Function GetChr(ByVal n As Integer) As String
        Return Chr(n)
    End Function
    Public Shared Sub CreateModuleData(ByVal m As [module], ByVal Request As HttpRequest)

    End Sub

    'Public Shared Function UpdateModulePageData(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As HttpRequest) As String
    '    Dim returnID As String
    '    Try
    '        Dim db As New BSABEntities
    '        log("UPDATING: " & Request.Form.ToString)
    '        Dim query As String = ""
    '        query = query & "UPDATE [" & page.module.database_table & "] SET "
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")
    '            query = query & "[" & i.module_items.database_column & "] = @" & i.module_items.database_column & ","
    '        Next
    '        If page.module.module_type_id <> 1 Then
    '            query = query & "[updated_by] = @updated_by,"
    '            query = query & "[date_updated] = GETDATE(),"
    '        End If

    '        query = query.Substring(0, query.Length - 1)
    '        query = query & " WHERE id = @id"
    '        Dim conn As New SqlConnection(GetConnectionString(page.module))
    '        Dim cmd As SqlCommand = New SqlCommand(query, conn)
    '        log("Connection: " & GetConnectionString(page.module))
    '        log("Files: " & Request.Files.Count)

    '        For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")


    '            Dim value As String = ""

    '            If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
    '                Dim data = GetDataByWhere(i.module_items.module, "id = '" & id & "'")
    '                Dim row = data(0)
    '                Dim file = Request.Files.Item(i.module_items.database_column & prefix)
    '                Try
    '                    If Not file Is Nothing And (Not file.FileName Is Nothing Or file.FileName <> "") Then
    '                        'value = Request.Files(i.module_items.database_column & prefix).InputStream.ReadByte
    '                        Dim b As Byte()
    '                        Using binaryReader As New BinaryReader(file.InputStream)
    '                            b = binaryReader.ReadBytes(binaryReader.BaseStream.Length)
    '                            binaryReader.Close()
    '                        End Using
    '                        Dim fileData As New List(Of FormValue)
    '                        fileData.Add(New FormValue("module", page.module_id.ToString()))
    '                        fileData.Add(New FormValue("data", id))
    '                        fileData.Add(New FormValue("filename", file.FileName))
    '                        fileData.Add(New FormValue("content_type", file.ContentType))
    '                        fileData.Add(New FormValue("content_length", file.ContentLength))
    '                        fileData.Add(New FormValue("content", b))

    '                        If file.FileName.Length > 0 Then
    '                            log("Length: " & file.ContentLength & " Filename: " & file.FileName)
    '                            Dim uid = Guid.Parse("4C34E32A-A750-4CBA-A390-B98D959CFCE2")
    '                            value = InsertModuleData(db.modules.Single(Function(f) f.id = uid), fileData)

    '                            log("Value: " & value)
    '                        Else
    '                            value = row(i.module_items.database_column)
    '                        End If

    '                    Else
    '                        value = row(i.module_items.database_column)

    '                    End If
    '                Catch ex As Exception
    '                    Try
    '                        value = row(i.module_items.database_column)
    '                    Catch exx As Exception
    '                        value = ""
    '                    End Try

    '                End Try
    '            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
    '                'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
    '                '    value = value & ii.ToString & ","
    '                'Next
    '                If Not Request.Form(i.module_items.database_column & prefix & "[]") Is Nothing Then
    '                    value = Request.Form(i.module_items.database_column & prefix & "[]").ToString
    '                Else
    '                    value = ""
    '                End If
    '            ElseIf i.control_types.name = "DOCUMENT" Then

    '                log("Parsing Document = " & value)
    '            ElseIf i.control_types.name = "CHECKBOX" Then
    '                If Not Request.Form(i.module_items.database_column & prefix & "") Is Nothing Then
    '                    value = 1
    '                Else
    '                    value = 0
    '                End If
    '                'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
    '                '    value = value & ii.ToString & ","
    '                'Next

    '            ElseIf i.control_types.name = "DATE" Then
    '                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                    Try
    '                        value = ParseDefaults(Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd"))
    '                    Catch ex As Exception
    '                        value = DBNull.Value.ToString
    '                    End Try


    '                Else
    '                    value = DBNull.Value.ToString
    '                End If
    '            ElseIf i.control_types.name = "DATETIME" Then
    '                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                    Try
    '                        value = ParseDefaults(Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd hh:mm:ss"))

    '                    Catch ex As Exception
    '                        value = DBNull.Value.ToString
    '                    End Try

    '                Else
    '                    value = DBNull.Value.ToString
    '                End If
    '            Else

    '                If i.module_items.data_types.name = "Decimal" Then
    '                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
    '                        value = ParseDefaults(Request.Form(i.module_items.database_column & prefix))
    '                    Else
    '                        value = 0
    '                    End If
    '                Else
    '                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                        value = ParseDefaults(Request.Form(i.module_items.database_column & prefix))
    '                    Else
    '                        value = Nothing
    '                    End If
    '                End If




    '            End If


    '            cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
    '            log("Param: " & i.module_items.database_column & " = " & value)
    '        Next


    '        If page.module.module_type_id <> 1 Then
    '            cmd.Parameters.AddWithValue("@updated_by", HttpContext.Current.Session("CURRENT_USER_ID"))

    '        End If
    '        cmd.Parameters.AddWithValue("@id", id)
    '        log(query)
    '        conn.Open()
    '        log("Execute = " & cmd.ExecuteNonQuery())
    '        conn.Close()

    '        ExecuteUpdateTriggers(page, id)
    '        EmailSend(page.module, id, "UPDATE")
    '        CustomHandler(page, id)

    '        returnID = id
    '    Catch ex As Exception
    '        log(ex.ToString)
    '    End Try

    '    'Update hiddens
    '    Try
    '        Dim db As New BSABEntities
    '        Dim execute_hiddens As Boolean = False
    '        log("UPDATING: " & Request.Form.ToString)
    '        Dim query As String = ""
    '        query = query & "UPDATE " & page.module.database_table & " SET "
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
    '            If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                query = query & i.module_items.database_column & " = @" & i.module_items.database_column & ","
    '                execute_hiddens = True
    '            End If

    '        Next
    '        query = query.Substring(0, query.Length - 1)
    '        query = query & " WHERE id = @id"
    '        Dim conn As New SqlConnection(GetConnectionString(page.module))
    '        Dim cmd As SqlCommand = New SqlCommand(query, conn)


    '        For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


    '            Dim value As String = ""
    '            If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                value = ParseDefaults(Request.Form(i.module_items.database_column & prefix))
    '                cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
    '            End If


    '        Next
    '        cmd.Parameters.AddWithValue("@id", id)
    '        If execute_hiddens Then
    '            log(query)
    '            conn.Open()
    '            cmd.ExecuteNonQuery()
    '            conn.Close()
    '        End If



    '    Catch ex As Exception
    '        log(ex.ToString)
    '    End Try


    '    Return returnID
    'End Function


    Public Shared Sub DeleteFile()

    End Sub

    Public Shared Function GetImageSource(ByVal imageID As String) As String
        Return "/Action/Download?id=" & imageID
    End Function


    Public Shared Function IsSubscribed(ByVal entity As entity, ByVal m As [module], ByVal db As BSABEntities) As Boolean
        Dim isSubscripted = False
        If db.module_subscriptions.Where(Function(f) f.entity = entity.id And f.module = m.id And f.start_date <= Date.Now And f.end_date >= Date.Now
                                             ).Count > 0 Then
            isSubscripted = True
        End If
        Return isSubscripted
    End Function
    Public Shared Function ConvertDataRowToDictionary(row As DataRow) As Dictionary(Of String, Object)
        Dim dict As New Dictionary(Of String, Object)()

        For Each column As DataColumn In row.Table.Columns
            dict(column.ColumnName) = row(column)
        Next

        Return dict
    End Function
    Public Shared Function UpdateModulePageDataAPI(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal connectionString As String) As String
        Dim returnID As String = ""
        Try
            Dim db As New BSABEntities(connectionString)

            Dim oldValues = GetDataByWhere(page.module, " id = '" & id & "'").Rows
            Dim oldValue As DataRow = Nothing
            Try
                oldValue = oldValues(0)
            Catch ex As Exception

            End Try


            Dim captureMeta As Boolean = True

            Dim includeSystem As New List(Of String)
            includeSystem.Add("processes")
            includeSystem.Add("process_logs")
            includeSystem.Add("tasks")
            includeSystem.Add("task_definitions")
            includeSystem.Add("process_definitions")
            includeSystem.Add("task_logs")
            includeSystem.Add("task_comments")
            includeSystem.Add("transactions")
            includeSystem.Add("accounts")

            If page.module.module_type_id = 1 Then
                captureMeta = False
            End If

            If includeSystem.Contains(page.module.slug) Then
                captureMeta = True
            End If

            'log("UPDATING: " & Request.Form.ToString)
            Dim query As String = ""
            query = query & "UPDATE [" & page.module.database_table & "] SET "
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.disabled = False And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")
                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    query = query & "[" & i.module_items.database_column & "] = @" & i.module_items.database_column & ","
                End If
                If Request.ContainsKey(i.module_items.database_column & prefix & "[]") Then
                    query = query & "[" & i.module_items.database_column & "] = @" & i.module_items.database_column & ","
                End If
            Next
            If captureMeta Then
                If Session.ContainsKey("CURRENT_USER_ID") Then
                    query = query & "[updated_by] = @updated_by,"
                End If



                query = query & "[date_updated] = GETDATE(),"
            End If

            query = query.Substring(0, query.Length - 1)
            query = query & " WHERE id = @id"
            Dim conn As New SqlConnection(GetConnectionString(page.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            ' log("Files: " & Request.Files.Count)

            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.disabled = False And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")


                Dim value As Object = ""
                If Request.ContainsKey(i.module_items.database_column & prefix) Or Request.ContainsKey(i.module_items.database_column & prefix & "[]") Then
                    If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
                        Dim data = GetDataByWhere(i.module_items.module, "id = '" & id & "'")
                        Dim row = data(0)
                        If Request.ContainsKey(i.module_items.database_column & prefix) Then
                            If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                                value = Request.Item(i.module_items.database_column & prefix)
                            End If
                        Else
                            value = row(i.module_items.database_column).ToString()
                        End If



                    ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                        'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                        '    value = value & ii.ToString & ","
                        'Next
                        If Request.ContainsKey(i.module_items.database_column & prefix & "[]") Then
                            value = Request.Item(i.module_items.database_column & prefix & "[]").ToString
                        Else
                            value = ""
                        End If

                    ElseIf i.control_types.name = "DOCUMENT" Then

                        log("Parsing Document = " & value)
                    ElseIf i.control_types.name = "CHECKBOX" Then
                        If Request.ContainsKey(i.module_items.database_column & prefix & "") Then
                            If Not Request.Item(i.module_items.database_column & prefix & "") Is Nothing Then
                                value = 1
                            Else
                                value = 0
                            End If
                        Else
                            value = 0
                        End If

                        'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                        '    value = value & ii.ToString & ","
                        'Next

                    ElseIf i.control_types.name = "DATE" Then
                        If Not Request.Item(i.module_items.database_column & prefix) Is Nothing And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            Try
                                '                    value = ParseDefaultsHtml(Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy",
                                'System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd"), Session)
                                value = Date.Parse(Request.Item(i.module_items.database_column & prefix))
                            Catch ex As Exception
                                value = DBNull.Value
                            End Try


                        Else
                            value = DBNull.Value
                        End If
                    ElseIf i.control_types.name = "DATETIME" Then
                        If Not Request.Item(i.module_items.database_column & prefix) Is Nothing And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            Try
                                '                    value = ParseDefaultsHtml(Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy HH:mm:ss",
                                'System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd HH:mm:ss"), Session)
                                value = DateTime.Parse(Request.Item(i.module_items.database_column & prefix))
                            Catch ex As Exception
                                value = DBNull.Value
                            End Try

                        Else
                            value = DBNull.Value
                        End If
                    Else

                        If i.module_items.data_types.name = "Decimal" Then
                            If Not Request.Item(i.module_items.database_column & prefix) Is Nothing And Request.Item(i.module_items.database_column & prefix) <> "" Then
                                value = ParseDefaultsHtml(Convert.ToDecimal(Request.Item(i.module_items.database_column & prefix)), Session)
                            Else
                                value = 0
                            End If
                        Else
                            If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                                value = ParseDefaultsHtml(Request.Item(i.module_items.database_column & prefix), Session)
                            Else
                                value = Nothing
                            End If
                        End If




                    End If


                End If
                If i.module_items.data_types.name = "UNIQUEIDENTIFIER " Then
                    If value <> "" Then
                        cmd.Parameters.AddWithValue("@" & i.module_items.database_column, Guid.Parse(value))
                    Else
                        cmd.Parameters.AddWithValue("@" & i.module_items.database_column, Guid.Empty)
                    End If
                Else
                    cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
                End If

                Helper.SystemLog("UpdateModulePageDataAPI", "Param: " & i.module_items.database_column & " = " & value, "Info", Session)
            Next


            If captureMeta Then
                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ID") Then
                        cmd.Parameters.AddWithValue("@updated_by", Session("CURRENT_USER_ID"))
                    Else
                        cmd.Parameters.AddWithValue("@updated_by", DBNull.Value)
                    End If
                Else
                    cmd.Parameters.AddWithValue("@updated_by", DBNull.Value)
                End If
                Helper.SystemLog("UpdateModulePageDataAPI", "Param: updated_by = " & Session("CURRENT_USER_ID").ToString(), "Info", Session)
            End If
            cmd.Parameters.AddWithValue("@id", id)
            Helper.SystemLog("UpdateModulePageDataAPI", "Param: id = " & id, "Info", Session)
            Helper.SystemLog("UpdateModulePageDataAPI", query, "Info", Session)
            conn.Open()
            Try
                Dim exec = cmd.ExecuteNonQuery()
                Helper.SystemLog("UpdateModulePageDataAPI", "Execute = " & exec, "Info", Session)
            Catch ex As Exception
                Helper.SystemLog("UpdateModulePageDataAPI", "Execute = " & ex.Message, "Info", Session)
                Helper.SystemLog("UpdateModulePageDataAPI", "Execute = " & ex.StackTrace, "Info", Session)
            End Try

            conn.Close()


            Dim newValues = GetDataByWhere(page.module, " id = '" & id & "'").Rows
            Dim newValue As DataRow = Nothing
            Try
                newValue = newValues(0)
            Catch ex As Exception

            End Try


            Try
                InsertUpdateAuditTrail(page, Helper.ConvertDataRowToDictionary(newValue), Helper.ConvertDataRowToDictionary(oldValue), Session, db)
            Catch ex As Exception
                Helper.SystemLog("UpdateModulePageDataAPI:InsertUpdateAuditTrail", ex.Message, "Error", Session)
            End Try


            page.module.data_source = Helper.GetDataSessionConnectionString(Session)
            Try
                InsertWorkflow(page, newValue, Session, db, "Update")
            Catch ex As Exception
                Helper.SystemLog("UpdateModulePageDataAPI:InsertWorkflow", ex.Message, "Error", Session)
            End Try

            Try
                ExecuteUpdateTriggersHtml(page, id, Session)
            Catch ex As Exception
                Helper.SystemLog("UpdateModulePageDataAPI:ExecuteUpdateTriggersHtml", ex.Message, "Error", Session)
            End Try
            Try
                SystemNotificationHandler(page.module, id, newValue, "UPDATE", Session)
            Catch ex As Exception
                Helper.SystemLog("UpdateModulePageDataAPI:SystemNotificationHandler", ex.Message, "Error", Session)
            End Try
            Try
                CustomHandler(page, id, Helper.ConvertDataRowToDictionary(oldValue), Helper.ConvertDataRowToDictionary(newValue), Session, False)
            Catch ex As Exception
                Helper.SystemLog("UpdateModulePageDataAPI:CustomHandler", ex.Message, "Error", Session)
            End Try

            newValues = GetDataByWhere(page.module, " id = '" & id & "'").Rows
            newValue = newValues(0)
            For Each i In page.module.module_items.Where(Function(f) f.control_types.name = "PAYMENT")
                Helper.SystemLog("UpdateModulePageDataAPI", "Processing Payment field: " & i.name, "Info", Session)
                Try
                    If newValue(i.database_column) IsNot DBNull.Value And Convert.ToDecimal(newValue(i.database_column).ToString()) > 0 Then
                        Dim amount = Convert.ToDecimal(newValue(i.database_column).ToString())
                        Helper.SystemLog("UpdateModulePageDataAPI", "Db Amount: " & amount.ToString(), "Info", Session)

                        Dim createTransaction As Boolean = False
                        If newValue(i.database_column & "_details") IsNot DBNull.Value Then
                            Try
                                Dim paymentObj As Payment = JsonConvert.DeserializeObject(Of Payment)(newValue(i.database_column & "_details").ToString())
                                If paymentObj IsNot Nothing Then
                                    amount = paymentObj.Amount


                                    If paymentObj.Amount <> Convert.ToDecimal(newValue(i.database_column).ToString() And paymentObj.Status = "Unpaid") Then
                                        Dim paymentUpdateQuery = "UPDATE [system_invoices] SET [unit_amount] = @param1 WHERE id = @param2"
                                        Dim connPayment As New SqlConnection(GetConnectionString(page.module))
                                        Dim cmdPayment As SqlCommand = New SqlCommand(paymentUpdateQuery, connPayment)

                                        cmdPayment.Parameters.AddWithValue("@param1", Convert.ToDecimal(newValue(i.database_column).ToString()))
                                        cmdPayment.Parameters.AddWithValue("@param2", paymentObj.TransactionID)
                                        connPayment.Open()
                                        cmdPayment.ExecuteScalar()
                                        connPayment.Close()
                                        Helper.SystemLog("UpdateModulePageDataAPI", "Payment Transaction Update: Success", "Info", Session)
                                        Helper.ExecuteQuery("UPDATE system_invoices SET total_amount = (qty * unit_amount) - discount WHERE id = '" & paymentObj.TransactionID & "'", Helper.GetDataSessionConnectionString(Session))


                                        paymentObj.Amount = Convert.ToDecimal(newValue(i.database_column).ToString())

                                        paymentUpdateQuery = "UPDATE [" & i.module.database_table & "] SET [" & i.database_column & "_details] = @param1 WHERE id = @param2"
                                        connPayment = New SqlConnection(GetConnectionString(page.module))
                                        cmdPayment = New SqlCommand(paymentUpdateQuery, connPayment)

                                        cmdPayment.Parameters.AddWithValue("@param1", JsonConvert.SerializeObject(paymentObj))
                                        cmdPayment.Parameters.AddWithValue("@param2", id.ToString())


                                        connPayment.Open()
                                        cmdPayment.ExecuteScalar()
                                        connPayment.Close()


                                        Helper.SystemLog("UpdateModulePageDataAPI", "Payment Transaction Update: Success", "Info", Session)
                                        Helper.SystemLog("UpdateModulePageDataAPI", JsonConvert.SerializeObject(paymentObj), "Info", Session)
                                    Else
                                        Helper.SystemLog("UpdateModulePageDataAPI", "Payment Transaction Up-to-date: Success", "Info", Session)
                                    End If
                                Else
                                    createTransaction = True
                                End If
                            Catch ex As Exception
                                createTransaction = True
                                Helper.SystemLog("UpdateModulePageDataAPI", "Transaction Details Error", "Error", Session)
                                Helper.SystemLog("UpdateModulePageDataAPI", ex.Message, "Error", Session)
                                Helper.SystemLog("UpdateModulePageDataAPI", ex.StackTrace, "Error", Session)
                            End Try

                        Else
                            createTransaction = True

                        End If

                        If createTransaction Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": Value: " & amount, "Info", Session)
                            If Helper.HasBillFromValue(i) And Helper.HasBillFromValue(i) Then
                                Dim dick As New Dictionary(Of String, String)
                                dick.Add("bill_from", DatabaseHelp.GetItemBillFromValue(i, newValue, Session, Request))
                                dick.Add("bill_to", DatabaseHelp.GetItemBillToValue(i, newValue, Session, Request))
                                dick.Add("reference", "P/" & Session("CURRENT_USER_ENTITY_ID").ToString() & "/" & newValue("id").ToString())
                                dick.Add("description", i.name & " (" & newValue(i.module.alias) & ")")
                                dick.Add("invoice_date", Date.Now.ToString("dd/MM/yyyy"))
                                dick.Add("unit_amount", amount)
                                dick.Add("qty", "1")
                                dick.Add("discount", "0")
                                dick.Add("total_amount", amount)
                                dick.Add("amount_paid", "0")
                                dick.Add("amount_outstanding", "0")
                                dick.Add("payment_method", "3")
                                dick.Add("invoice_status", "Unpaid")
                                Dim sysDb = New BSABEntities()
                                Dim tmodule = db.modules.Single(Function(f) f.slug = "system_invoices")
                                Dim tpage = tmodule.module_pages.Single(Function(f) f.name = "Add System Invoices")
                                tpage.module.data_source = Helper.GetDataSessionConnectionString(Session)
                                Dim InvoiceID = Helper.CreateModulePageDataAPI(tpage, "", "", dick, Session, Nothing, Helper.GetSessionConnectionString(Session))
                                sysDb.Database.Connection.Close()
                                Dim paymentObj As New Payment
                                paymentObj.Name = i.name & " (" & newValue(i.module.alias) & ")"
                                paymentObj.Amount = amount
                                paymentObj.IsConfirmed = False
                                paymentObj.Status = "Unpaid"
                                paymentObj.TransactionID = InvoiceID
                                Dim paymentUpdateQuery = "UPDATE [" & i.module.database_table & "] SET [" & i.database_column & "_details] = @param1 WHERE id = @param2"
                                Dim connPayment As New SqlConnection(GetConnectionString(page.module))
                                Dim cmdPayment As SqlCommand = New SqlCommand(paymentUpdateQuery, connPayment)

                                cmdPayment.Parameters.AddWithValue("@param1", JsonConvert.SerializeObject(paymentObj))
                                cmdPayment.Parameters.AddWithValue("@param2", newValue("id").ToString())


                                connPayment.Open()
                                cmdPayment.ExecuteScalar()
                                connPayment.Close()

                                Helper.ExecuteQuery("UPDATE system_invoices SET [child_module] = '" & page.module.id.ToString() & "', [child_data] = '" & id & "' WHERE id = '" & InvoiceID & "'", Helper.GetDataSessionConnectionString(Session))

                                Helper.SystemLog("CreateModulePageDataAPI", "Generating Invoice: Success", "Info", Session)
                                Helper.SystemLog("UpdateModulePageDataAPI", "Generating Invoice Transaction: Success", "Info", Session)
                            Else
                                Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": No Bill From and/or Bill To: " & amount, "Info", Session)
                            End If

                        End If
                    End If
                Catch ex As Exception
                    Helper.SystemLog("UpdateModulePageDataAPI", "Generating Payment Transaction", "Error", Session)
                    Helper.SystemLog("UpdateModulePageDataAPI", ex.Message, "Error", Session)
                    Helper.SystemLog("UpdateModulePageDataAPI", ex.StackTrace, "Error", Session)
                End Try

            Next

            If Request.ContainsKey("classification_" & prefix) And Request.ContainsKey("clearance_level_" & prefix) Then
                If Not Request("classification_" & prefix) Is Nothing And Request("classification_" & prefix) <> "" And Not Request("clearance_level_" & prefix) Is Nothing And Request("clearance_level_" & prefix) <> "" Then
                    If Not oldValue Is Nothing Then
                        Dim noteValue = ""

                        If Not IsDBNull(oldValue("note")) Then
                            noteValue = oldValue("note").ToString()
                        End If
                        If Not noteValue Is Nothing And noteValue <> "" Then
                            Dim classification = JsonConvert.DeserializeObject(Of RecordNote)(noteValue)
                            If Not classification Is Nothing Then

                                Dim classf = DatabaseHelp.GetQueryDataRow("SELECT * FROM classifications WHERE id = '" & Request("classification_" & prefix) & "'", Helper.GetDataSessionConnectionString(Session), Session)
                                Dim clevel = DatabaseHelp.GetQueryDataRow("SELECT * FROM clearance_levels WHERE id = '" & Request("clearance_level_" & prefix) & "'", Helper.GetDataSessionConnectionString(Session), Session)
                                If Not classification.Classification Is Nothing Then

                                    If classification.ClassificationHistory Is Nothing Then
                                        classification.ClassificationHistory = New List(Of RecordClassification)
                                    End If


                                    If classification.Classification.Name <> classf("classification_name") Then
                                        classification.Classification.IsActive = False
                                        classification.ClassificationHistory.Add(classification.Classification)


                                        classification.Classification = New RecordClassification
                                        classification.Classification.Name = classf("classification_name").ToString()
                                        classification.Classification.Description = classf("classification_description").ToString()
                                        classification.Classification.Color = classf("classification_color").ToString()
                                        classification.Classification.IsActive = True
                                        classification.Classification.DateGranted = Date.Now
                                        classification.Classification.GrantedBy = Session("CURRENT_USER_ID").ToString()

                                    End If
                                Else
                                    classification.Classification = New RecordClassification
                                    classification.Classification.Name = classf("classification_name").ToString()
                                    classification.Classification.Description = classf("classification_description").ToString()
                                    classification.Classification.Color = classf("classification_color").ToString()
                                    classification.Classification.IsActive = True
                                    classification.Classification.DateGranted = Date.Now
                                    classification.Classification.GrantedBy = Session("CURRENT_USER_ID").ToString()
                                End If

                                If Not classification.Clearance Is Nothing Then
                                    If classification.ClearanceHistory Is Nothing Then
                                        classification.ClearanceHistory = New List(Of RecordClearance)
                                    End If


                                    If classification.Clearance.Name <> clevel("clearance_level_name") Then

                                        classification.Clearance.IsActive = False
                                        classification.ClearanceHistory.Add(classification.Clearance)


                                        classification.Clearance = New RecordClearance
                                        classification.Clearance.Name = clevel("clearance_level_name").ToString()
                                        classification.Clearance.Description = clevel("description").ToString()
                                        classification.Clearance.Rank = clevel("sort_rank").ToString()
                                        classification.Clearance.IsActive = True
                                        classification.Clearance.DateGranted = Date.Now
                                        classification.Clearance.GrantedBy = Session("CURRENT_USER_ID").ToString()
                                    Else
                                        classification.Clearance = New RecordClearance
                                        classification.Clearance.Name = clevel("clearance_level_name").ToString()
                                        classification.Clearance.Description = clevel("description").ToString()
                                        classification.Clearance.Rank = clevel("sort_rank").ToString()
                                        classification.Clearance.IsActive = True
                                        classification.Clearance.DateGranted = Date.Now
                                        classification.Clearance.GrantedBy = Session("CURRENT_USER_ID").ToString()
                                    End If
                                End If


                                Dim classificationUpdateQuery = "UPDATE [" & page.module.database_table & "] SET [note] = @param1 WHERE id = @param2"
                                Dim connClassification As New SqlConnection(GetConnectionString(page.module))
                                Dim cmdClassification As SqlCommand = New SqlCommand(classificationUpdateQuery, connClassification)
                                cmdClassification.Parameters.AddWithValue("@param1", JsonConvert.SerializeObject(classification))
                                cmdClassification.Parameters.AddWithValue("@param2", id.ToString())
                                connClassification.Open()
                                cmdClassification.ExecuteScalar()
                                connClassification.Close()
                            End If

                        Else
                            Dim classf = DatabaseHelp.GetQueryDataRow("SELECT * FROM classifications WHERE id = '" & Request("classification_" & prefix) & "'", Helper.GetDataSessionConnectionString(Session), Session)
                            Dim clevel = DatabaseHelp.GetQueryDataRow("SELECT * FROM clearance_levels WHERE id = '" & Request("clearance_level_" & prefix) & "'", Helper.GetDataSessionConnectionString(Session), Session)
                            Dim classification As New RecordNote

                            classification.Classification = New RecordClassification
                            classification.Classification.Reference = classf("classification_code").ToString()
                            classification.Classification.Name = classf("classification_name").ToString()
                            classification.Classification.Description = classf("classification_description").ToString()
                            classification.Classification.Color = classf("classification_color").ToString()
                            classification.Classification.IsActive = True
                            classification.Classification.DateGranted = Date.Now
                            classification.Classification.GrantedBy = Session("CURRENT_USER_ID").ToString()

                            classification.Clearance = New RecordClearance
                            classification.Clearance.Reference = clevel("clearance_level_code").ToString()
                            classification.Clearance.Name = clevel("clearance_level_name").ToString()
                            classification.Clearance.Description = clevel("description").ToString()
                            classification.Clearance.Rank = clevel("sort_rank").ToString()
                            classification.Clearance.IsActive = True
                            classification.Clearance.DateGranted = Date.Now
                            classification.Clearance.GrantedBy = Session("CURRENT_USER_ID").ToString()

                            classification.ClassificationHistory = New List(Of RecordClassification)
                            classification.ClearanceHistory = New List(Of RecordClearance)
                            Dim classificationUpdateQuery = "UPDATE [" & page.module.database_table & "] SET [note] = @param1 WHERE id = @param2"
                            Dim connClassification As New SqlConnection(GetConnectionString(page.module))
                            Dim cmdClassification As SqlCommand = New SqlCommand(classificationUpdateQuery, connClassification)
                            cmdClassification.Parameters.AddWithValue("@param1", JsonConvert.SerializeObject(classification))
                            cmdClassification.Parameters.AddWithValue("@param2", id.ToString())
                            connClassification.Open()
                            cmdClassification.ExecuteScalar()
                            connClassification.Close()
                        End If
                    End If
                End If
            End If




            db.Database.Connection.Close()
            returnID = "Okay"
        Catch ex As Exception
            returnID = ex.Message & "<br/>" & ex.StackTrace
        End Try

        'Update hiddens
        Try
            Dim db As New BSABEntities(connectionString)
            Dim execute_hiddens As Boolean = False
            'log("UPDATING: " & Request.Form.ToString)
            Dim query As String = ""
            query = query & "UPDATE " & page.module.database_table & " SET "
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                Try
                    If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                        query = query & i.module_items.database_column & " = @" & i.module_items.database_column & ","
                        execute_hiddens = True
                    End If
                Catch ex As Exception

                End Try


            Next
            query = query.Substring(0, query.Length - 1)
            query = query & " WHERE id = @id"
            Dim conn As New SqlConnection(GetConnectionString(page.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)


            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


                Dim value As String = ""
                Try
                    If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                        value = ParseDefaultsHtml(Request.Item(i.module_items.database_column & prefix), Session)
                        cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
                    End If
                Catch ex As Exception

                End Try



            Next
            cmd.Parameters.AddWithValue("@id", id)
            If execute_hiddens Then
                log(query)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            End If

            db.Database.Connection.Close()

        Catch ex As Exception
            returnID = ex.Message & ex.StackTrace
        End Try


        Return returnID
    End Function
    Public Shared Function UpdateModulePageDataPost(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object)) As String
        Dim returnID As String = ""
        Try
            Dim db As New BSABEntities
            'log("UPDATING: " & Request.Form.ToString)
            Dim query As String = ""
            query = query & "UPDATE [" & page.module.database_table & "] SET "
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")

                If Request.ContainsKey(i.module_items.database_column) Then
                    query = query & "[" & i.module_items.database_column & "] = @" & i.module_items.database_column & ","

                End If
            Next
            If page.module.module_type_id <> 1 Then
                query = query & "[updated_by] = @updated_by,"


                query = query & "[date_updated] = GETDATE(),"
            End If

            query = query.Substring(0, query.Length - 1)
            query = query & " WHERE id = @id"
            Dim conn As New SqlConnection(GetConnectionString(page.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            log("Connection: " & GetConnectionString(page.module))
            ' log("Files: " & Request.Files.Count)

            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")

                If Request.ContainsKey(i.module_items.database_column) Then
                    Dim value As String = ""

                    If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
                        'Dim data = GetDataByWhere(i.module_items.module, "id = '" & id & "'")
                        'Dim row = data(0)
                        'Dim file = Request.Files.Item(i.module_items.database_column & prefix)
                        'Try
                        '    If Not file Is Nothing And (Not file.FileName Is Nothing Or file.FileName <> "") Then
                        '        'value = Request.Files(i.module_items.database_column & prefix).InputStream.ReadByte
                        '        Dim b As Byte()
                        '        Using binaryReader As New BinaryReader(file.InputStream)
                        '            b = binaryReader.ReadBytes(binaryReader.BaseStream.Length)
                        '            binaryReader.Close()
                        '        End Using
                        '        Dim fileData As New List(Of FormValue)
                        '        fileData.Add(New FormValue("module", page.module_id.ToString()))
                        '        fileData.Add(New FormValue("data", id))
                        '        fileData.Add(New FormValue("filename", file.FileName))
                        '        fileData.Add(New FormValue("content_type", file.ContentType))
                        '        fileData.Add(New FormValue("content_length", file.ContentLength))
                        '        fileData.Add(New FormValue("content", b))

                        '        If file.FileName.Length > 0 Then
                        '            log("Length: " & file.ContentLength & " Filename: " & file.FileName)
                        '            value = InsertModuleData(db.modules.Single(Function(f) f.id = 10025), fileData)

                        '            log("Value: " & value)
                        '        Else
                        '            value = row(i.module_items.database_column)
                        '        End If

                        '    Else
                        '        value = row(i.module_items.database_column)

                        '    End If
                        'Catch ex As Exception
                        '    Try
                        '        value = row(i.module_items.database_column)
                        '    Catch exx As Exception
                        '        value = ""
                        '    End Try

                        'End Try
                    ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                        'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                        '    value = value & ii.ToString & ","
                        'Next
                        If Not Request.Item(i.module_items.database_column & prefix & "[]") Is Nothing Then
                            value = Request.Item(i.module_items.database_column & prefix & "[]").ToString
                        ElseIf Not Request.Item(i.module_items.database_column & prefix & "") Is Nothing Then
                            value = Request.Item(i.module_items.database_column & prefix & "").ToString
                        Else

                            value = ""
                        End If
                    ElseIf i.control_types.name = "DOCUMENT" Then

                        log("Parsing Document = " & value)
                    ElseIf i.control_types.name = "CHECKBOX" Then
                        If Not Request.Item(i.module_items.database_column & prefix & "") Is Nothing Then
                            value = 1
                        Else
                            value = 0
                        End If
                        'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                        '    value = value & ii.ToString & ","
                        'Next

                    ElseIf i.control_types.name = "DATE" Then
                        If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                            Try
                                value = ParseDefaultsHtml(Date.Parse(Request.Item(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd"), Session)
                            Catch ex As Exception
                                value = DBNull.Value.ToString
                            End Try


                        Else
                            value = DBNull.Value.ToString
                        End If
                    ElseIf i.control_types.name = "DATETIME" Then
                        If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                            Try
                                value = ParseDefaultsHtml(Date.Parse(Request.Item(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd hh:mm:ss"), Session)

                            Catch ex As Exception
                                value = DBNull.Value.ToString
                            End Try

                        Else
                            value = DBNull.Value.ToString
                        End If
                    Else

                        If i.module_items.data_types.name = "Decimal" Then
                            If Not Request.Item(i.module_items.database_column & prefix) Is Nothing And Request.Item(i.module_items.database_column & prefix) <> "" Then
                                value = ParseDefaultsHtml(Request.Item(i.module_items.database_column & prefix), Session)
                            Else
                                value = 0
                            End If
                        Else
                            If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                                value = ParseDefaultsHtml(Request.Item(i.module_items.database_column & prefix), Session)
                            Else
                                value = DBNull.Value.ToString
                            End If
                        End If




                    End If


                    cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
                    log("Param: " & i.module_items.database_column & " = " & value)
                End If


            Next


            If page.module.module_type_id <> 1 Then
                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ID") Then
                        cmd.Parameters.AddWithValue("@updated_by", Session("CURRENT_USER_ID"))
                    Else
                        cmd.Parameters.AddWithValue("@updated_by", DBNull.Value)
                    End If
                Else
                    cmd.Parameters.AddWithValue("@updated_by", DBNull.Value)
                End If




            End If
            Try
                cmd.Parameters.AddWithValue("@id", id)
                log(query)
                conn.Open()
                log("Execute = " & cmd.ExecuteNonQuery())
                conn.Close()

                ExecuteUpdateTriggersHtml(page, id, Session)
                EmailSend(page.module, id, "UPDATE", Session)
                'CustomHandler(page, id)
                'Helper.EmailLog(query)
                returnID = id


                Try
                    Dim db1 As New BSABEntities
                    Dim execute_hiddens As Boolean = False
                    'log("UPDATING: " & Request.Form.ToString)
                    Dim query1 As String = ""
                    query1 = query1 & "UPDATE " & page.module.database_table & " SET "
                    For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                        If Not Request Is Nothing Then

                            Try
                                If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                                    query1 = query1 & i.module_items.database_column & " = @" & i.module_items.database_column & ","
                                    execute_hiddens = True
                                End If
                            Catch ex As Exception

                            End Try
                        End If



                    Next
                    query1 = query1.Substring(0, query1.Length - 1)
                    query1 = query1 & " WHERE id = @id"
                    Dim conn1 As New SqlConnection(GetConnectionString(page.module))
                    Dim cmd1 As SqlCommand = New SqlCommand(query1, conn)


                    For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


                        Dim value As String = ""
                        Try
                            If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                                value = ParseDefaultsHtml(Request.Item(i.module_items.database_column & prefix), Session)
                                cmd1.Parameters.AddWithValue("@" & i.module_items.database_column, value)
                            End If
                        Catch ex As Exception

                        End Try



                    Next
                    cmd1.Parameters.AddWithValue("@id", id)
                    If execute_hiddens Then
                        log(query1)
                        conn1.Open()
                        cmd1.ExecuteNonQuery()
                        conn1.Close()
                    End If



                Catch ex As Exception
                    log(ex.ToString)
                End Try

            Catch ex As Exception
                returnID = ex.Message
            End Try

        Catch ex As Exception
            log(ex.ToString)
            returnID = ex.Message
        End Try

        'Update hiddens


        Return returnID
    End Function

    Public Shared Function ParseDefaults(ByVal query As String) As String
        query = query.Replace("[CURRENT_USER_ID]", System.Web.HttpContext.Current.Session("CURRENT_USER_ID"))
        query = query.Replace("[CURRENT_USER_ROLES]", System.Web.HttpContext.Current.Session("CURRENT_USER_ROLES"))
        query = query.Replace("[NOW]", DateTime.Now.ToString)

        query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)




        Return query
    End Function

    Public Shared Function ParseDefaultsHtml(ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As String

        If Not Session Is Nothing Then
            If Session.ContainsKey("CURRENT_USER_ID") Then
                query = query.Replace("[CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
            End If
            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                query = query.Replace("[CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
            End If
        End If


        query = query.Replace("[NOW]", DateTime.Now.ToString)
        query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)




        Return query
    End Function
    Public Shared Function ParseCustomControls(ByVal item As module_page_items, ByVal row As DataRow, ByRef db As BSABEntities) As String
        Dim c = item.control_types.name
        If item.is_custom_control Then
            If Not item.custom_control_item Is Nothing Then
                Dim mi = db.module_items.Single(Function(f) f.id = item.custom_control_item)
                If Not mi.module1 Is Nothing Then

                    Dim ff As String = ""
                    For Each i In item.module_pages.module_page_items
                        If Not i.module_items.foreign_module_id Is Nothing Then
                            If i.module_items.foreign_module_id = mi.foreign_module_id Then
                                ff = i.module_items.database_column
                            End If
                        End If
                    Next
                    If ff <> "" Then
                        Dim r = Helper.GetModuleData(mi.module1, "id = '" & row(ff) & "'")

                        If Not r Is Nothing Then
                            Try
                                Dim rr = r.Rows(0)

                                For Each cc As DataColumn In r.Columns
                                    If cc.ColumnName.Contains("control_type") Then
                                        c = rr(cc.ColumnName)
                                    End If

                                Next


                            Catch ex As Exception

                            End Try



                        End If
                    End If
                End If
            End If
        End If
        Return c
    End Function

    Public Shared Function ParseCustomControlEnam(ByVal item As module_page_items, ByVal row As DataRow, ByRef db As BSABEntities) As String
        Dim c = item.module_items.dataenum
        If item.is_custom_control Then
            If Not item.custom_control_item Is Nothing Then
                Dim mi = db.module_items.Single(Function(f) f.id = item.custom_control_item)
                If Not mi.module1 Is Nothing Then

                    Dim ff As String = ""
                    For Each i In item.module_pages.module_page_items
                        If Not i.module_items.foreign_module_id Is Nothing Then
                            If i.module_items.foreign_module_id = mi.foreign_module_id Then
                                ff = i.module_items.database_column
                            End If
                        End If
                    Next
                    If ff <> "" Then
                        Dim r = Helper.GetModuleData(mi.module1, "id = '" & row(ff) & "'")

                        If Not r Is Nothing Then
                            Try
                                Dim rr = r.Rows(0)

                                For Each cc As DataColumn In r.Columns
                                    If cc.ColumnName.Contains("enum") Or cc.ColumnName.Contains("option") Then
                                        c = rr(cc.ColumnName)
                                    End If

                                Next


                            Catch ex As Exception

                            End Try



                        End If
                    End If
                End If
            End If
        End If
        Return c
    End Function

    Public Shared Function ParseCustomControlDataTable(ByVal item As module_page_items, ByVal row As DataRow, ByRef db As BSABEntities) As String
        Dim c = item.module_items.datatable
        If item.is_custom_control Then
            If Not item.custom_control_item Is Nothing Then
                Dim mi = db.module_items.Single(Function(f) f.id = item.custom_control_item)
                If Not mi.module1 Is Nothing Then

                    Dim ff As String = ""
                    For Each i In item.module_pages.module_page_items
                        If Not i.module_items.foreign_module_id Is Nothing Then
                            If i.module_items.foreign_module_id = mi.foreign_module_id Then
                                ff = i.module_items.database_column
                            End If
                        End If
                    Next
                    If ff <> "" Then
                        Dim r = Helper.GetModuleData(mi.module1, "id = '" & row(ff) & "'")

                        If Not r Is Nothing Then
                            Try
                                Dim rr = r.Rows(0)

                                For Each cc As DataColumn In r.Columns
                                    If cc.ColumnName.Contains("table") Or cc.ColumnName.Contains("datatable") Then
                                        c = rr(cc.ColumnName)
                                    End If

                                Next


                            Catch ex As Exception

                            End Try



                        End If
                    End If
                End If
            End If
        End If
        Return c
    End Function

    Public Shared Function ReplaceChar(ByVal text As String, ByVal what As String, ByVal withThis As String) As String
        text = text.Replace(what, withThis)
        Return text

    End Function


    Public Shared Function Getbase64Url(ByVal m As [module], ByVal data As String) As String
        Dim url = "module=" & m.id.ToString() & "&" & "data=" & data
        Return System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(url))
    End Function
    Public Shared Function Getbase64Url(ByVal m As String, ByVal data As String) As String
        Dim url = "module=" & m & "&" & "data=" & data
        Return System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(url))
    End Function
    Public Shared Function ConvertToBase64(ByVal text As String) As String
        Return System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(text))
    End Function

    Public Shared Sub AutoSortModuleItems(ByVal param As String, ByVal db As BSABEntities, Optional connectionString As String = Nothing)
        Dim id = Guid.Parse(param)
        Dim m = db.modules.Single(Function(f) f.id = id)
        Dim count = 1
        For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
            i.sort_order = count


            For Each p In m.module_pages
                For Each pi In p.module_page_items
                    If pi.module_item_id = i.id Then
                        pi.row = count
                    End If
                Next
            Next
            count = count + 1

        Next

        db.SaveChanges()
    End Sub
    Public Shared Sub DeployModule(ByVal id As String)
        Try

            Dim db As New BSABEntities()
            Dim uid = Guid.Parse(id)
            Dim m = db.modules.Single(Function(f) f.id = uid)
            If m.version Is Nothing Then
                m.version = 1
            End If
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("DB"))

            Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
            'Dim cmd As SqlCommand = New SqlCommand("sp_rename 'entities', 'temp_entities'", conn)

            conn.Open()
            Try

                cmd.ExecuteNonQuery()

            Catch ex As Exception
                Helper.log(ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            Dim dropped = False
            'DROP IF EXISTS
            Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
            conn.Open()
            Try
                If cmddrop.ExecuteNonQuery() = 1 Then
                    Helper.log("Table Dropped...")
                    dropped = True
                Else
                    Helper.log("Table Not Dropped...")
                    dropped = False
                End If

            Catch ex As Exception
                Helper.log(ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            Dim query As String = "CREATE TABLE [dbo].[" & m.database_table & "]( "
            If m.unique_type = 1 Then
                query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
            End If
            If m.unique_type = 2 Then
                query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
            End If
            For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                Dim type As String = i.data_types.code
                type = type.Replace("[length]", i.length)

                query = query & "[" & i.database_column & "] " & type & " NULL,"
            Next
            query = query & "[note] [varchar](MAX) NULL ,"

            If m.module_type_id = 4 Then
                query = query & "[module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[child_data] [bigint] NULL,"
            End If

            query = query & "[entity_id] [bigint] NULL,"
            query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
            query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
            query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
            query = query & "[created_by] [bigint] NULL,"
            query = query & "[date_updated] [datetime] NULL,"
            query = query & "[updated_by] [bigint] NULL,"
            query = query & "[date_deleted] [datetime] NULL,"
            query = query & "[deleted_by] [bigint] NULL"

            If m.unique_type = 1 Then
                query = query & ",Constraint [PK_" & m.database_table & "_" & m.version.ToString & "] PRIMARY KEY CLUSTERED ([id] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If
            If m.unique_type = 2 Then
                query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If


            m.version = m.version + 1
            db.SaveChanges()


            conn.Open()

            Try
                Helper.log("Attemping Table Creation...")
                Helper.log("SQL: " & query)
                Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
                Dim exec = cmd2.ExecuteNonQuery()
                Helper.log("Table Creation...Success result: " & exec)
            Catch ex As Exception
                Helper.log("Table Creation...Failed")
                Helper.log("Table Creation...Error: " & ex.Message)
                Helper.log("Table Creation...Error: " & ex.StackTrace)
            End Try

            conn.Close()
            Helper.log("Attemping Migration...")
            query = ""
            Dim migrated = False
            conn.Open()
            Try
                'Temp table
                Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = 'temp_" & m.database_table & "'", conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                Dim c As List(Of String) = New List(Of String)

                For Each row As DataRow In dt.Rows
                    c.Add(row("Column"))
                    Helper.log("Adding Temp: " & row("Column"))
                Next row

                'Current table
                Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

                Dim dtt As DataTable = New DataTable()
                aa.Fill(dtt)
                Dim cc As List(Of String) = New List(Of String)

                For Each row As DataRow In dtt.Rows
                    cc.Add(row("Column").ToString)
                    Helper.log("Adding Cur: " & row("Column").ToString)
                Next row

                'Migrate Data
                If m.unique_type = 1 Then
                    query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
                End If
                query = query & "INSERT INTO  " & m.database_table & " ("
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", ")")
                query = query & "SELECT "
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", " ")
                query = query & "FROM temp_" & m.database_table & ";"
                If m.unique_type = 1 Then
                    query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
                End If
                Helper.log(query & vbCrLf)
                Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
                Helper.log("Migration Query: " & query)
                cmd4.ExecuteNonQuery()

                migrated = True
            Catch ex As Exception
                Helper.log(ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            If migrated Then
                conn.Open()
                Try
                    Dim cmd3 As SqlCommand = New SqlCommand("DROP TABLE temp_" & m.database_table, conn)

                    cmd3.ExecuteNonQuery()

                Catch ex As Exception
                    Helper.log(ex.Message & "" & vbCrLf)
                End Try
                conn.Close()
            End If

            'Drop Temp table
            db.Database.Connection.Close()
        Catch ex As Exception
            Helper.log("Deploy Module: Error 2: " & ex.Message)
            Helper.log("Deploy Module: Error 2: " & ex.StackTrace)
        End Try
    End Sub

    Public Shared Sub DeployModule(ByVal id As Guid, ByVal session As Dictionary(Of String, Object))
        Try

            Dim db As New BSABEntities(Helper.GetSessionConnectionString(session))

            Dim m = db.modules.Single(Function(f) f.id = id)
            If m.version Is Nothing Then
                m.version = 1
            End If
            Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(session))

            Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
            'Dim cmd As SqlCommand = New SqlCommand("sp_rename 'entities', 'temp_entities'", conn)

            conn.Open()
            Try

                cmd.ExecuteNonQuery()

                Helper.SystemLog("DeployModule", "Renaming to Temp: temp_" & m.database_table & ": Okay", "Info", session)

            Catch ex As Exception
                Helper.SystemLog("DeployModule", "Renaming to Temp: temp_" & m.database_table & ": Error: " & ex.Message, "Error", session)
            End Try
            conn.Close()

            Dim dropped = False
            'DROP IF EXISTS
            Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
            conn.Open()
            Try
                If cmddrop.ExecuteNonQuery() = 1 Then
                    Helper.SystemLog("DeployModule", "Dropping table: " & m.database_table & ": Okay", "Info", session)
                    dropped = True
                Else
                    Helper.SystemLog("DeployModule", "Dropping table: " & m.database_table & ": Not Okay", "Error", session)
                    dropped = False
                End If

            Catch ex As Exception
                Helper.SystemLog("DeployModule", "Dropping table: " & m.database_table & ": " & ex.Message, "Error", session)
            End Try
            conn.Close()

            Dim query As String = "CREATE TABLE [dbo].[" & m.database_table & "]( "
            If m.unique_type = 1 Then
                query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
            End If
            If m.unique_type = 2 Then
                query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
            End If
            For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                Dim type As String = i.data_types.code
                type = type.Replace("[length]", i.length)

                query = query & "[" & i.database_column & "] " & type & " NULL,"
            Next
            For Each i In m.module_items.Where(Function(f) f.control_types.name = "PAYMENT").OrderBy(Function(f) f.sort_order)

                query = query & "[" & i.database_column & "_details] varchar(max) NULL,"
            Next
            query = query & "[note] [varchar](MAX) NULL ,"

            If m.module_type_id = 4 Then
                query = query & "[module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[child_data] [bigint] NULL,"
            End If

            query = query & "[entity_id] [bigint] NULL,"
            query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
            query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
            query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
            query = query & "[created_by] [bigint] NULL,"
            query = query & "[date_updated] [datetime] NULL,"
            query = query & "[updated_by] [bigint] NULL,"
            query = query & "[date_deleted] [datetime] NULL,"
            query = query & "[deleted_by] [bigint] NULL"

            If m.unique_type = 1 Then
                query = query & ",Constraint [PK_" & m.database_table & "_" & m.version.ToString & "] PRIMARY KEY CLUSTERED ([id] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If
            If m.unique_type = 2 Then
                query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If


            m.version = m.version + 1
            db.SaveChanges()


            conn.Open()

            Try
                Helper.SystemLog("DeployModule", "Attempting Table Creation", "Info", session)
                Helper.SystemLog("DeployModule", query, "Info", session)
                Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
                Dim exec = cmd2.ExecuteNonQuery()
                Helper.SystemLog("DeployModule", "Table Creation...Success result", "Info", session)
            Catch ex As Exception
                Helper.SystemLog("DeployModule", "Table Creation...Failed", "Error", session)
                Helper.SystemLog("DeployModule", ex.Message, "Error", session)
                Helper.SystemLog("DeployModule", ex.StackTrace, "Error", session)
            End Try

            conn.Close()
            Helper.SystemLog("DeployModule", "Attemping Migration...", "Info", session)
            query = ""
            Dim migrated = False
            conn.Open()
            Try
                'Temp table
                Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = 'temp_" & m.database_table & "'", conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                Dim c As List(Of String) = New List(Of String)

                For Each row As DataRow In dt.Rows
                    c.Add(row("Column"))
                    Helper.SystemLog("DeployModule", "Adding Temp: " & row("Column"), "Info", session)
                Next row

                'Current table
                Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

                Dim dtt As DataTable = New DataTable()
                aa.Fill(dtt)
                Dim cc As List(Of String) = New List(Of String)

                For Each row As DataRow In dtt.Rows
                    cc.Add(row("Column").ToString)
                    Helper.SystemLog("DeployModule", "Adding Cur: " & row("Column").ToString, "Info", session)
                Next row

                'Migrate Data
                If m.unique_type = 1 Then
                    query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
                End If
                query = query & "INSERT INTO  " & m.database_table & " ("
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", ")")
                query = query & "SELECT "
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", " ")
                query = query & "FROM temp_" & m.database_table & ";"
                If m.unique_type = 1 Then
                    query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
                End If
                Helper.log(query & vbCrLf)
                Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
                Helper.SystemLog("DeployModule", "Migration Query: " & query, "Info", session)
                cmd4.ExecuteNonQuery()
                Helper.SystemLog("DeployModule", "Migration Successful", "Info", session)
                migrated = True
            Catch ex As Exception
                Helper.log(ex.Message & "" & vbCrLf)
                Helper.SystemLog("DeployModule", "Migration Error: " & query, "Error", session)
                Helper.SystemLog("DeployModule", ex.Message, "Error", session)
            End Try
            conn.Close()

            If migrated Then
                conn.Open()
                Try
                    Dim cmd3 As SqlCommand = New SqlCommand("DROP TABLE temp_" & m.database_table, conn)
                    Helper.SystemLog("DeployModule", "Attempting Temp Table Deletion", "Info", session)
                    cmd3.ExecuteNonQuery()
                    Helper.SystemLog("DeployModule", "Deletion Successful", "Info", session)
                Catch ex As Exception
                    Helper.log(ex.Message & "" & vbCrLf)
                    Helper.SystemLog("DeployModule", "Temp Table Deletion Failed", "Error", session)
                    Helper.SystemLog("DeployModule", ex.Message, "Error", session)
                End Try
                conn.Close()
            End If

            'Drop Temp table
            db.Database.Connection.Close()
        Catch ex As Exception
            Helper.SystemLog("DeployModule", "Deployment Error", "Error", session)
            Helper.SystemLog("DeployModule", ex.Message, "Error", session)
            Helper.SystemLog("DeployModule", ex.StackTrace, "Error", session)
        End Try
    End Sub

    Public Shared Sub DeployModule(ByVal id As Guid, ByVal session As Dictionary(Of String, Object), ByVal db As BSABEntities)
        Try


            Dim m = db.modules.Single(Function(f) f.id = id)
            m.data_source = Helper.GetDataSessionConnectionString(session)
            If m.version Is Nothing Then
                m.version = 1
            End If
            Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(session))

            Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
            'Dim cmd As SqlCommand = New SqlCommand("sp_rename 'entities', 'temp_entities'", conn)

            conn.Open()
            Try

                cmd.ExecuteNonQuery()

                Helper.SystemLog("DeployModule", "Renaming to Temp: temp_" & m.database_table & ": Okay", "Info", session, db)

            Catch ex As Exception
                Helper.SystemLog("DeployModule", "Renaming to Temp: temp_" & m.database_table & ": Error: " & ex.Message, "Error", session, db)
            End Try
            conn.Close()

            Dim dropped = False
            'DROP IF EXISTS
            Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
            conn.Open()
            Try
                If cmddrop.ExecuteNonQuery() = 1 Then
                    Helper.SystemLog("DeployModule", "Dropping table: " & m.database_table & ": Okay", "Info", session, db)
                    dropped = True
                Else
                    Helper.SystemLog("DeployModule", "Dropping table: " & m.database_table & ": Not Okay", "Error", session, db)
                    dropped = False
                End If

            Catch ex As Exception
                Helper.SystemLog("DeployModule", "Dropping table: " & m.database_table & ": " & ex.Message, "Error", session, db)
            End Try
            conn.Close()

            Dim query As String = "CREATE TABLE [dbo].[" & m.database_table & "]( "
            If m.unique_type = 1 Then
                query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
            End If
            If m.unique_type = 2 Then
                query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
            End If
            For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                Dim type As String = i.data_types.code
                type = type.Replace("[length]", i.length)

                query = query & "[" & i.database_column & "] " & type & " NULL,"
            Next
            For Each i In m.module_items.Where(Function(f) f.control_types.name = "PAYMENT").OrderBy(Function(f) f.sort_order)

                query = query & "[" & i.database_column & "_details] varchar(max) NULL,"
            Next
            query = query & "[note] [varchar](MAX) NULL ,"

            If m.module_type_id = 4 Then
                query = query & "[module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[child_data] [bigint] NULL,"
            End If

            query = query & "[entity_id] [bigint] NULL,"
            query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
            query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
            query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
            query = query & "[created_by] [bigint] NULL,"
            query = query & "[date_updated] [datetime] NULL,"
            query = query & "[updated_by] [bigint] NULL,"
            query = query & "[date_deleted] [datetime] NULL,"
            query = query & "[deleted_by] [bigint] NULL"

            If m.unique_type = 1 Then
                query = query & ",Constraint [PK_" & m.database_table & "_" & m.version.ToString & "] PRIMARY KEY CLUSTERED ([id] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If
            If m.unique_type = 2 Then
                query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If


            m.version = m.version + 1
            db.SaveChanges()


            conn.Open()

            Try
                Helper.SystemLog("DeployModule", "Attempting Table Creation", "Info", session, db)
                Helper.SystemLog("DeployModule", query, "Info", session, db)
                Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
                Dim exec = cmd2.ExecuteNonQuery()
                Helper.SystemLog("DeployModule", "Table Creation...Success result", "Info", session, db)
            Catch ex As Exception
                Helper.SystemLog("DeployModule", "Table Creation...Failed", "Error", session, db)
                Helper.SystemLog("DeployModule", ex.Message, "Error", session, db)
                Helper.SystemLog("DeployModule", ex.StackTrace, "Error", session, db)
            End Try

            conn.Close()
            Helper.SystemLog("DeployModule", "Attemping Migration...", "Info", session, db)
            query = ""
            Dim migrated = False
            conn.Open()
            Try
                'Temp table
                Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = 'temp_" & m.database_table & "'", conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                Dim c As List(Of String) = New List(Of String)

                For Each row As DataRow In dt.Rows
                    c.Add(row("Column"))
                    Helper.SystemLog("DeployModule", "Adding Temp: " & row("Column"), "Info", session, db)
                Next row

                'Current table
                Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

                Dim dtt As DataTable = New DataTable()
                aa.Fill(dtt)
                Dim cc As List(Of String) = New List(Of String)

                For Each row As DataRow In dtt.Rows
                    cc.Add(row("Column").ToString)
                    Helper.SystemLog("DeployModule", "Adding Cur: " & row("Column").ToString, "Info", session, db)
                Next row

                'Migrate Data
                If m.unique_type = 1 Then
                    query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
                End If
                query = query & "INSERT INTO  " & m.database_table & " ("
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", ")")
                query = query & "SELECT "
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", " ")
                query = query & "FROM temp_" & m.database_table & ";"
                If m.unique_type = 1 Then
                    query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
                End If
                Helper.log(query & vbCrLf)
                Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
                Helper.SystemLog("DeployModule", "Migration Query: " & query, "Info", session, db)
                cmd4.ExecuteNonQuery()
                Helper.SystemLog("DeployModule", "Migration Successful", "Info", session, db)
                migrated = True
            Catch ex As Exception
                Helper.log(ex.Message & "" & vbCrLf)
                Helper.SystemLog("DeployModule", "Migration Error: " & query, "Error", session, db)
                Helper.SystemLog("DeployModule", ex.Message, "Error", session, db)
            End Try
            conn.Close()

            If migrated Then
                conn.Open()
                Try
                    Dim cmd3 As SqlCommand = New SqlCommand("DROP TABLE temp_" & m.database_table, conn)
                    Helper.SystemLog("DeployModule", "Attempting Temp Table Deletion", "Info", session, db)
                    cmd3.ExecuteNonQuery()
                    Helper.SystemLog("DeployModule", "Deletion Successful", "Info", session, db)
                Catch ex As Exception
                    Helper.log(ex.Message & "" & vbCrLf)
                    Helper.SystemLog("DeployModule", "Temp Table Deletion Failed", "Error", session, db)
                    Helper.SystemLog("DeployModule", ex.Message, "Error", session, db)
                End Try
                conn.Close()
            End If

            'Drop Temp table
        Catch ex As Exception
            Helper.SystemLog("DeployModule", "Deployment Error", "Error", session, db)
            Helper.SystemLog("DeployModule", ex.Message, "Error", session, db)
            Helper.SystemLog("DeployModule", ex.StackTrace, "Error", session, db)
        End Try
    End Sub

    Public Shared Function DeployModule(ByVal slug As String, ByVal session As Dictionary(Of String, Object), ByVal system As String) As String
        Dim log As String = ""

        Try

            Dim db As New BSABEntities(Helper.GetSessionConnectionString(session).Replace("SYSTEM", system))

            Dim m = db.modules.Single(Function(f) f.slug = slug)
            If m.version Is Nothing Then
                m.version = 1
            End If
            Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(session).Replace("SYSTEM", system))

            Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
            'Dim cmd As SqlCommand = New SqlCommand("sp_rename 'entities', 'temp_entities'", conn)

            conn.Open()
            Try

                cmd.ExecuteNonQuery()

            Catch ex As Exception
                log = log & ex.Message & "" & vbCrLf
            End Try
            conn.Close()

            Dim dropped = False
            'DROP IF EXISTS
            Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
            conn.Open()
            Try
                If cmddrop.ExecuteNonQuery() = 1 Then
                    log = log & "Table Dropped..."
                    dropped = True
                Else
                    log = log & "Table Not Dropped..."
                    dropped = False
                End If

            Catch ex As Exception
                log = log & ex.Message & "" & vbCrLf
            End Try
            conn.Close()

            Dim query As String = "CREATE TABLE [dbo].[" & m.database_table & "]( "
            If m.unique_type = 1 Then
                query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
            End If
            If m.unique_type = 2 Then
                query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
            End If
            For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                Dim type As String = i.data_types.code
                type = type.Replace("[length]", i.length)

                query = query & "[" & i.database_column & "] " & type & " NULL,"
            Next
            For Each i In m.module_items.Where(Function(f) f.control_types.name = "PAYMENT").OrderBy(Function(f) f.sort_order)

                query = query & "[" & i.database_column & "_details] varchar(max) NULL,"
            Next
            query = query & "[note] [varchar](MAX) NULL ,"

            If m.module_type_id = 4 Then
                query = query & "[module] [uniqueidentifier] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [uniqueidentifier] NULL,"
                query = query & "[child_data] [bigint] NULL,"
            End If

            query = query & "[entity_id] [bigint] NULL,"
            query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
            query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
            query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
            query = query & "[created_by] [bigint] NULL,"
            query = query & "[date_updated] [datetime] NULL,"
            query = query & "[updated_by] [bigint] NULL,"
            query = query & "[date_deleted] [datetime] NULL,"
            query = query & "[deleted_by] [bigint] NULL"

            If m.unique_type = 1 Then
                query = query & ",Constraint [PK_" & m.database_table & "_" & m.version.ToString & "] PRIMARY KEY CLUSTERED ([id] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If
            If m.unique_type = 2 Then
                query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If


            m.version = m.version + 1
            db.SaveChanges()


            conn.Open()

            Try
                log = log & "Attemping Table Creation..."
                log = log & "SQL: " & query
                Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
                Dim exec = cmd2.ExecuteNonQuery()
                log = log & "Table Creation...Success result: " & exec
            Catch ex As Exception
                log = log & "Table Creation...Failed"
                log = log & "Table Creation...Error: " & ex.Message
                log = log & "Table Creation...Error: " & ex.StackTrace
            End Try

            conn.Close()
            log = log & "Attemping Migration..."
            query = ""
            Dim migrated = False
            conn.Open()
            Try
                'Temp table
                Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = 'temp_" & m.database_table & "'", conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                Dim c As List(Of String) = New List(Of String)

                For Each row As DataRow In dt.Rows
                    c.Add(row("Column"))
                    log = log & "Adding Temp: " & row("Column")
                Next row

                'Current table
                Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

                Dim dtt As DataTable = New DataTable()
                aa.Fill(dtt)
                Dim cc As List(Of String) = New List(Of String)

                For Each row As DataRow In dtt.Rows
                    cc.Add(row("Column").ToString)
                    log = log & "Adding Cur: " & row("Column").ToString

                Next row

                'Migrate Data
                If m.unique_type = 1 Then
                    query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
                End If
                query = query & "INSERT INTO  " & m.database_table & " ("
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", ")")
                query = query & "SELECT "
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", " ")
                query = query & "FROM temp_" & m.database_table & ";"
                If m.unique_type = 1 Then
                    query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
                End If
                log = log & query & vbCrLf
                Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
                log = log & "Migration Query: " & query
                cmd4.ExecuteNonQuery()

                migrated = True
            Catch ex As Exception
                log = log & ex.Message & "" & vbCrLf
            End Try
            conn.Close()

            If migrated Then
                conn.Open()
                Try
                    Dim cmd3 As SqlCommand = New SqlCommand("DROP TABLE temp_" & m.database_table, conn)

                    cmd3.ExecuteNonQuery()

                Catch ex As Exception
                    log = log & ex.Message & "" & vbCrLf
                End Try
                conn.Close()
            End If

            'Drop Temp table
            db.Database.Connection.Close()
        Catch ex As Exception
            log = log & "Deploy Module: Error 2: " & ex.Message
            log = log & "Deploy Module: Error 2: " & ex.StackTrace
        End Try

        Return log
    End Function

    Public Shared Function UpdateSystemMetaDataModule(ByVal m As [module], ByVal destSystem As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim query As String = ""
        query = ""
        Dim migrated = False
        Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session).Replace("SYSTEM", destSystem))
        Dim conn2 As New SqlConnection(Helper.GetDataSessionConnectionString(Session))

        conn.Open()
        conn2.Open()
        Try
            'Temp table
            Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn2)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            Dim c As List(Of String) = New List(Of String)
            Dim excludes As New List(Of String)

            For Each row As DataRow In dt.Rows
                c.Add(row("Column"))
            Next row

            'If Helper.TableHasColumn(m, "entity_id", Helper.GetDataSessionConnectionString(Session).Replace("SYSTEM", destSystem)) = False Then
            '    Helper.SystemLog("System Meta Update: " & m.database_table, "Destination has not entity_id", "Info", Session)
            '    Helper.ExecuteQuery("ALTER TABLE [" & m.database_table & "] ADD [entity_id] bigint NULL ", Helper.GetDataSessionConnectionString(Session).Replace("SYSTEM", destSystem), Session)
            'End If


            query = query & "DELETE FROM " & m.database_table & ";"
            'Migrate Data
            If m.unique_type = 1 Then
                query = query & "SET IDENTITY_INSERT " & m.database_table & " ON; "
            End If
            query = query & "INSERT INTO  " & m.database_table & " ("
            For Each i In c
                query = query & "[" & i & "], "
            Next
            query = query & ") "
            query = query.Replace(", )", ")")
            query = query & "SELECT "
            For Each i In c
                query = query & "[" & i & "], "
            Next
            query = query & ") "
            query = query.Replace(", )", " ")
            query = query & "FROM [SYSTEM].[dbo].[" & m.database_table & "];"
            If m.unique_type = 1 Then
                query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
            End If
            Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
            cmd4.ExecuteNonQuery()

            migrated = True
        Catch ex As Exception
            query = query & vbCrLf & ex.Message & "" & vbCrLf
        End Try
        conn.Close()
        conn2.Close()

        Return query
    End Function
    Public Shared Function DeployModule(ByVal id As Guid, ByVal Islog As Boolean) As String
        Dim log = ""
        Try

            Dim db As New BSABEntities
            Dim m = db.modules.Single(Function(f) f.id = id)
            If m.version Is Nothing Then
                m.version = 1
            End If
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("DB"))

            Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
            'Dim cmd As SqlCommand = New SqlCommand("sp_rename 'entities', 'temp_entities'", conn)

            conn.Open()
            Try

                cmd.ExecuteNonQuery()

            Catch ex As Exception
                log = log & ex.Message & "" & vbCrLf
            End Try
            conn.Close()

            Dim dropped = False
            'DROP IF EXISTS
            Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
            conn.Open()
            Try
                If cmddrop.ExecuteNonQuery() = 1 Then
                    log = log & vbCrLf & "Table Dropped..."
                    dropped = True
                Else
                    log = log & vbCrLf & "Table Not Dropped..."
                    dropped = False
                End If

            Catch ex As Exception
                log = log & ex.Message
            End Try
            conn.Close()

            Dim query As String = "CREATE TABLE [dbo].[" & m.database_table & "]( "
            If m.unique_type = 1 Then
                query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
            End If
            If m.unique_type = 2 Then
                query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
            End If
            For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                Dim type As String = i.data_types.code
                type = type.Replace("[length]", i.length)

                query = query & "[" & i.database_column & "] " & type & " NULL,"
            Next
            query = query & "[note] [varchar](MAX) NULL ,"

            If m.module_type_id = 4 Then
                query = query & "[module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [UNIQUEIDENTIFIER] NULL,"
                query = query & "[child_data] [bigint] NULL,"
            End If

            query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
            query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
            query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
            query = query & "[created_by] [bigint] NULL,"
            query = query & "[date_updated] [datetime] NULL,"
            query = query & "[updated_by] [bigint] NULL,"
            query = query & "[date_deleted] [datetime] NULL,"
            query = query & "[deleted_by] [bigint] NULL"

            If m.unique_type = 1 Then
                query = query & ",Constraint [PK_" & m.database_table & "_" & m.version.ToString & "] PRIMARY KEY CLUSTERED ([id] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If
            If m.unique_type = 2 Then
                query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If


            m.version = m.version + 1
            db.SaveChanges()


            conn.Open()

            Try
                log = log & vbCrLf & "Attemping Table Creation..."
                log = log & vbCrLf & "SQL: " & query
                Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
                Dim exec = cmd2.ExecuteNonQuery()
                log = log & vbCrLf & "Table Creation...Success result: " & exec
            Catch ex As Exception
                log = log & vbCrLf & "Table Creation...Failed"
                log = log & vbCrLf & "Table Creation...Error: " & ex.Message
                log = log & vbCrLf & "Table Creation...Error: " & ex.StackTrace
            End Try

            conn.Close()
            log = log & vbCrLf & "Attemping Migration..."
            query = ""
            Dim migrated = False
            conn.Open()
            Try
                'Temp table
                Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = 'temp_" & m.database_table & "'", conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                Dim c As List(Of String) = New List(Of String)

                For Each row As DataRow In dt.Rows
                    c.Add(row("Column"))
                    Helper.log("Adding Temp: " & row("Column"))
                Next row

                'Current table
                Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

                Dim dtt As DataTable = New DataTable()
                aa.Fill(dtt)
                Dim cc As List(Of String) = New List(Of String)

                For Each row As DataRow In dtt.Rows
                    cc.Add(row("Column").ToString)
                    log = log & vbCrLf & "Adding Cur: " & row("Column").ToString
                Next row

                'Migrate Data
                If m.unique_type = 1 Then
                    query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
                End If
                query = query & "INSERT INTO  " & m.database_table & " ("
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", ")")
                query = query & "SELECT "
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", " ")
                query = query & "FROM temp_" & m.database_table & ";"
                If m.unique_type = 1 Then
                    query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
                End If
                log = log & vbCrLf & query & vbCrLf
                Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
                log = log & vbCrLf & "Migration Query: " & query
                cmd4.ExecuteNonQuery()

                migrated = True
            Catch ex As Exception
                log = log & vbCrLf & ex.Message & "" & vbCrLf
            End Try
            conn.Close()

            If migrated Then
                conn.Open()
                Try
                    Dim cmd3 As SqlCommand = New SqlCommand("DROP TABLE temp_" & m.database_table, conn)

                    cmd3.ExecuteNonQuery()

                Catch ex As Exception
                    log = log & vbCrLf & ex.Message & "" & vbCrLf
                End Try
                conn.Close()
            End If

            'Drop Temp table
            db.Database.Connection.Close()
        Catch ex As Exception
            log = log & vbCrLf & "Deploy Module: Error 2: " & ex.Message
            log = log & vbCrLf & "Deploy Module: Error 2: " & ex.StackTrace
        End Try
        Return log
    End Function
    Public Shared Function UpdateModuleData(ByVal m As [module], ByVal id As Integer, ByVal prefix As String, ByVal Request As List(Of FormValue)) As Integer
        Dim returnID As Integer
        Try
            Dim db As New BSABEntities
            Dim query As String = ""
            query = query & "UPDATE [" & m.database_table & "] SET "
            For Each i In Request
                query = query & "[" & i.Name & "] = @" & i.Name & ","
            Next
            query = query.Substring(0, query.Length - 1)
            query = query & " WHERE id = @id"
            Dim conn As New SqlConnection(GetConnectionString(m))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            log("Connection: " & GetConnectionString(m))


            For Each i In Request

                cmd.Parameters.AddWithValue("@" & i.Name, i.Value.ToString)
                log("Param: " & i.Name & " = " & i.Value.ToString)
            Next


            cmd.Parameters.AddWithValue("@id", id)
            log(query)
            conn.Open()
            log("Execute = " & cmd.ExecuteNonQuery())
            conn.Close()
            returnID = id
        Catch ex As Exception
            log(ex.ToString)
        End Try


        Return returnID
    End Function

    Public Shared Function UpdateData(ByVal tableName As String, ByVal id As String, ByVal Request As Dictionary(Of String, String)) As Dictionary(Of String, Object)
        Dim returnID As New Dictionary(Of String, Object)
        Try
            Dim db As New BSABEntities
            Dim query As String = ""
            query = query & "UPDATE [" & tableName & "] SET "
            For Each i In Request
                query = query & "[" & i.Key & "] = @" & i.Key & ","
            Next
            query = query.Substring(0, query.Length - 1)
            query = query & " WHERE id = @id"
            Dim conn As New SqlConnection(GetConnectionString())
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            log("Connection: " & GetConnectionString())


            For Each i In Request

                cmd.Parameters.AddWithValue("@" & i.Key, i.Value.ToString)
                log("Param: " & i.Key & " = " & i.Value.ToString)
            Next


            cmd.Parameters.AddWithValue("@id", id)
            Try
                log(query)
                conn.Open()
                log("Execute = " & cmd.ExecuteNonQuery())
                conn.Close()
            Catch ex As Exception
                log("UpdateData: " & ex.Message)
                log("UpdateData: " & ex.StackTrace)
            End Try



            Dim data = Helper.GetQueryDataTable("SELECT * FROM " & tableName & " WHERE id = '" & id & "'")
            Dim row = data.Rows
            Dim r = row(0)

            Dim dataStructure = Helper.DataRowToDictionary(r)
            returnID = dataStructure
        Catch ex As Exception
            log(ex.ToString)
        End Try


        Return returnID
    End Function

    Public Shared Function ShowData(ByVal tableName As String, ByVal id As String) As Dictionary(Of String, Object)
        Dim returnID As New Dictionary(Of String, Object)
        Try
            Dim data = Helper.GetQueryDataTable("SELECT * FROM " & tableName & " WHERE id = '" & id & "'")
            Dim row = data.Rows
            Dim r = row(0)

            Dim dataStructure = Helper.DataRowToDictionary(r)
            returnID = dataStructure
        Catch ex As Exception
            log(ex.ToString)
        End Try


        Return returnID
    End Function
    Public Shared Function ListData(ByVal tableName As String, ByVal where As Dictionary(Of String, String)) As List(Of Dictionary(Of String, Object))
        Dim returnID As New List(Of Dictionary(Of String, Object))
        Try
            Dim whereQuery = ""

            If where.Count > 0 Then
                whereQuery = " WHERE "
            End If

            For Each w In where
                whereQuery = whereQuery & " [" & w.Key & "] = '" & w.Value & "' AND "
            Next

            If whereQuery <> "" Then
                whereQuery = whereQuery & " 1 = 1 AND is_deleted = 0 "
            Else
                whereQuery = " WHERE is_deleted = 0 "
            End If


            Dim data = Helper.GetQueryDataTable("SELECT * FROM " & tableName & " " & whereQuery & "")
            Dim row = data.Rows
            Dim exclude = New List(Of String)
            exclude.Add("created_by")
            exclude.Add("date_created")
            exclude.Add("updated_by")
            exclude.Add("date_updated")
            exclude.Add("is_deleted")
            exclude.Add("is_sync")
            exclude.Add("note")
            exclude.Add("child_module")
            exclude.Add("child_data")
            exclude.Add("deleted_by")
            exclude.Add("date_deleted")
            exclude.Add("entity_instance_id")

            For Each r As DataRow In data.Rows
                Dim dick As New Dictionary(Of String, Object)
                For Each c As DataColumn In r.Table.Columns

                    If Not exclude.Contains(c.ColumnName) Then
                        If Not IsDBNull(r(c.ColumnName)) Then
                            dick.Add(c.ColumnName, r(c.ColumnName))
                        Else
                            dick.Add(c.ColumnName, Nothing)
                        End If

                    End If

                Next
                returnID.Add(dick)
            Next


        Catch ex As Exception
            log(ex.ToString)
        End Try


        Return returnID
    End Function

    Public Shared Function ListDataEntities(ByVal tableName As String, ByVal where As Dictionary(Of String, String)) As List(Of Dictionary(Of String, Object))
        Dim returnID As New List(Of Dictionary(Of String, Object))
        Try
            Dim whereQuery = ""

            If where.Count > 0 Then
                whereQuery = " WHERE "
            End If

            For Each w In where
                whereQuery = whereQuery & " [" & w.Key & "] = '" & w.Value & "' AND "
            Next

            If whereQuery <> "" Then
                whereQuery = whereQuery & " 1 = 1 AND is_deleted = 0 AND [status] NOT IN('Registering') "
            Else
                whereQuery = " WHERE is_deleted = 0 AND [status] NOT IN('Registering') "
            End If


            Dim data = Helper.GetQueryDataTable("SELECT * FROM " & tableName & " " & whereQuery & "")
            Dim row = data.Rows
            Dim exclude = New List(Of String)
            exclude.Add("created_by")
            exclude.Add("date_created")
            exclude.Add("updated_by")
            exclude.Add("date_updated")
            exclude.Add("is_deleted")
            exclude.Add("is_sync")
            exclude.Add("note")
            exclude.Add("child_module")
            exclude.Add("child_data")
            exclude.Add("deleted_by")
            exclude.Add("date_deleted")
            exclude.Add("entity_instance_id")

            For Each r As DataRow In data.Rows
                Dim dick As New Dictionary(Of String, Object)
                For Each c As DataColumn In r.Table.Columns

                    If Not exclude.Contains(c.ColumnName) Then
                        If Not IsDBNull(r(c.ColumnName)) Then
                            dick.Add(c.ColumnName, r(c.ColumnName))
                        Else
                            dick.Add(c.ColumnName, Nothing)
                        End If

                    End If

                Next
                returnID.Add(dick)
            Next


        Catch ex As Exception
            log(ex.ToString)
        End Try


        Return returnID
    End Function

    Public Shared Function CreateModuleData(ByVal m As [module], ByVal id As Integer, ByVal prefix As String, ByVal Request As List(Of FormValue)) As Integer

        Dim ReturnID As Integer
        Try
            Dim query As String = ""
            query = query & "INSERT INTO  [" & m.database_table & "] ("
            For Each i In Request
                query = query & "[" & i.Name & "],"
            Next



            'query = query & "[date_created],"


            query = query & ") "
            query = query.Replace(",) ", ") ")
            query = query & "VALUES("
            Dim count = 1
            For Each i In Request
                query = query & "@param_" & count.ToString & ","
                count = count + 1
            Next


            'query = query & "@param_date_created,"
            query = query & ") "
            query = query.Replace(",) ", "); SELECT SCOPE_IDENTITY(); ")
            Dim conn As New SqlConnection(GetConnectionString(m))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            Dim db As New BSABEntities
            count = 1
            For Each i In Request
                query = query & "@param_" & count.ToString & ","
                count = count + 1
            Next
            count = 1
            For Each i In Request
                Try
                    Dim f = m.module_items.Single(Function(ff) ff.database_column = i.Name)

                    If f.data_types.name = "date" Then
                        cmd.Parameters.AddWithValue("@param_" & count.ToString, Date.Parse(i.Value.ToString))
                    ElseIf f.data_types.name = "smalldatetime" Then
                        cmd.Parameters.AddWithValue("@param_" & count.ToString, Date.Parse(i.Value.ToString))
                    Else
                        cmd.Parameters.AddWithValue("@param_" & count.ToString, i.Value.ToString)
                    End If


                Catch ex As Exception

                End Try

                count = count + 1
            Next

            'cmd.Parameters.AddWithValue("@param_date_created", Date.Now)
            log(query)
            conn.Open()
            Dim identity = cmd.ExecuteScalar()
            conn.Close()



            ReturnID = identity
        Catch ex As Exception
            log(ex.ToString)
        End Try

        Return ReturnID
    End Function

    Public Shared Function CreateData(ByVal tableName As String, ByVal Request As Dictionary(Of String, String)) As Dictionary(Of String, Object)

        Dim ReturnID As New Dictionary(Of String, Object)
        Try
            Dim query As String = ""
            query = query & "INSERT INTO  [" & tableName & "] ("
            For Each i In Request
                query = query & "[" & i.Key & "],"
            Next



            'query = query & "[date_created],"


            query = query & ") "
            query = query.Replace(",) ", ") ")
            query = query & "VALUES("
            Dim count = 1
            For Each i In Request
                query = query & "@param_" & count.ToString & ","
                count = count + 1
            Next


            'query = query & "@param_date_created,"
            query = query & ") "
            query = query.Replace(",) ", "); SELECT SCOPE_IDENTITY(); ")
            Dim conn As New SqlConnection(GetConnectionString())
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            Dim db As New BSABEntities
            count = 1
            For Each i In Request
                query = query & "@param_" & count.ToString & ","
                count = count + 1
            Next
            count = 1
            For Each i In Request
                cmd.Parameters.AddWithValue("@param_" & count.ToString, i.Value.ToString)

                count = count + 1
            Next

            'cmd.Parameters.AddWithValue("@param_date_created", Date.Now)
            log(query)
            conn.Open()
            Dim identity = cmd.ExecuteScalar()
            conn.Close()






            Dim data = Helper.GetQueryDataTable("SELECT * FROM [" & tableName & "] WHERE id = '" & identity & "'")
            Dim row = data.Rows
            Dim r = row(0)

            Dim dataStructure = Helper.DataRowToDictionary(r)
            ReturnID = dataStructure

        Catch ex As Exception
            log(ex.ToString)
        End Try

        Return ReturnID
    End Function

    Public Shared Function DataRowToDictionary(ByVal dataTable As DataRow) As Dictionary(Of String, Object)
        Dim dick As New Dictionary(Of String, Object)

        Try
            For Each c As DataColumn In dataTable.Table.Columns
                If Not IsDBNull(dataTable(c.ColumnName)) Then

                    Dim value = dataTable(c.ColumnName).ToString()
                    If value.Contains("{") And value.Contains("}") And value.Contains("""") And value.Contains(":") Then
                        Try
                            dick.Add(c.ColumnName, JsonConvert.SerializeObject(dataTable(c.ColumnName).ToString))
                        Catch ex As Exception
                            dick.Add(c.ColumnName, dataTable(c.ColumnName))
                        End Try

                    Else
                        dick.Add(c.ColumnName, dataTable(c.ColumnName))
                    End If
                Else
                    dick.Add(c.ColumnName, Nothing)
                End If

            Next
        Catch ex As Exception
            Helper.log("DataRowToDictionary: " & ex.Message)
            Helper.log("DataRowToDictionary: " & ex.StackTrace)
        End Try

        Return dick
    End Function




    Public Shared Function DeleteModule(ByVal m As [module], ByVal data_id As String, ByVal Appuser As user) As String
        Dim query As String = ""

        query = query & "UPDATE " & m.database_table & " SET is_deleted = 1, deleted_by = " & Appuser.id.ToString() & ", date_deleted = GETDATE() "
        ''query = query & "DELETE FROM " & m.database_table & " "

        query = query & " WHERE id = '" & data_id & "'"
        Try
            Dim conn As New SqlConnection(GetConnectionString(m))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception

        End Try


        Return query

    End Function

    Public Shared Sub RemoveImage(ByVal item As Guid, ByVal data As Integer, ByVal db As BSABEntities, ByVal Session As Dictionary(Of String, Object))


        Dim i = db.module_page_items.Single(Function(f) f.id = item)
        Try

            Dim query As String = ""
            Dim conn As New SqlConnection(GetDataSessionConnectionString(Session))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)



            query = "UPDATE " & i.module_items.module.database_table & " SET " & i.module_items.database_column & " = '' WHERE " & i.module_items.database_column & " = '" & data & "'"
            Helper.log(query)
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            Helper.log(ex.ToString)
        End Try
    End Sub
    Public Shared Function ParseSystemVariable(ByVal query As String) As String
        query = query.Replace("[RUNTIME:CURRENT_USER_ID]", System.Web.HttpContext.Current.Session("CURRENT_USER_ID"))
        query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", System.Web.HttpContext.Current.Session("CURRENT_USER_ROLES"))
        query = query.Replace("[NOW]", DateTime.Now.ToString)
        query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
        Return query
    End Function

    Public Shared Function ParseSystemVariableHtml(ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As String
        If Not Session Is Nothing Then
            If Session.ContainsKey("CURRENT_USER_ID") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
            End If

            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
            End If
        End If
        If Not Session Is Nothing Then
            If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
            End If

            If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
            End If
        End If



        query = query.Replace("[NOW]", DateTime.Now.ToString)
        query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
        Return query
    End Function
    Public Shared Sub ExecuteInsertTriggers(ByVal page As module_pages, ByVal id As String)
        Dim sql As String = ""
        ' sql = page.insert_trigger.Replace("[id]", id)
        If Not page.insert_trigger Is Nothing Or page.insert_trigger <> "" Then
            sql = page.insert_trigger

            If page.module.unique_type = 1 Then
                sql = sql.Replace("[id]", id)
            End If
            If page.module.unique_type = 2 Then
                sql = sql.Replace("[id]", "'" & id & "'")
            End If

            For Each i In page.module.module_items


                If page.module.unique_type = 1 Then
                    For Each row In GetDataByWhere(page.module, " id = " & id).Rows
                        Try
                            sql = sql.Replace("[" & i.database_column & "]", row(i.database_column))
                        Catch ex As Exception

                        End Try

                    Next
                End If
                If page.module.unique_type = 2 Then
                    For Each row In GetDataByWhere(page.module, " id = '" & id & "'").Rows
                        Try
                            sql = sql.Replace("[" & i.database_column & "]", row(i.database_column))
                        Catch ex As Exception

                        End Try

                    Next
                End If



            Next



            Try
                Dim conn As New SqlConnection(GetConnectionString(page.module))
                Dim cmd As SqlCommand = New SqlCommand(ParseSystemVariable(sql), conn)
                log("Insert Trigger: " & sql)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                log(ex.ToString)
            End Try


        End If

        ''UPDATE Parent Module
        If Not HttpContext.Current.Request.Form("parent_module" & HttpContext.Current.Request.Form("prefix")) Is Nothing And Not HttpContext.Current.Request.Form("parent_data" & HttpContext.Current.Request.Form("prefix")) Is Nothing And Not HttpContext.Current.Request.Form("parent_field" & HttpContext.Current.Request.Form("prefix")) Is Nothing Then

            Try
                Dim conn As New SqlConnection(GetConnectionString(page.module))

                Dim mid = HttpContext.Current.Request.Form("parent_module" & HttpContext.Current.Request.Form("prefix"))
                Dim fid = HttpContext.Current.Request.Form("parent_field" & HttpContext.Current.Request.Form("prefix"))

                Dim pmtable = Helper.GetFieldValue("modules", "database_table", "id", mid, page.module)
                Dim ffield = Helper.GetFieldValue("modules", "database_table", "id", mid, page.module)

                sql = "UPDATE " & pmtable & " SET " & HttpContext.Current.Request.Form("parent_field" & HttpContext.Current.Request.Form("prefix")) & " = " & id & " WHERE id = '" & HttpContext.Current.Request.Form("parent_data" & HttpContext.Current.Request.Form("prefix")) & "'"



                Dim cmd As SqlCommand = New SqlCommand(sql, conn)
                log("Insert Trigger: Parent Module: " & sql)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                log(ex.ToString)
            End Try
        End If


    End Sub


    Public Shared Sub ExecuteInsertTriggersHtml(ByVal page As module_pages, ByVal id As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional prefix As String = "")
        Try
            Dim sql As String = ""
            ' sql = page.insert_trigger.Replace("[id]", id)
            If Not page.insert_trigger Is Nothing And page.insert_trigger <> "" Then
                sql = page.insert_trigger
                sql = sql.Replace("[TABLE]", page.module.database_table)
                If page.module.unique_type = 1 Then
                    sql = sql.Replace("[id]", id)
                    sql = sql.Replace("[ID]", id)
                End If
                If page.module.unique_type = 2 Then
                    sql = sql.Replace("[id]", "'" & id & "'")
                    sql = sql.Replace("[ID]", "'" & id & "'")
                End If
                For Each i In page.module.module_items
                    If page.module.unique_type = 1 Then
                        For Each row In GetDataByWhere(page.module, " id = " & id).Rows
                            Try
                                sql = sql.Replace("[" & i.database_column & "]", row(i.database_column).ToString())
                            Catch ex As Exception
                            End Try
                        Next
                    End If
                    If page.module.unique_type = 2 Then
                        For Each row In GetDataByWhere(page.module, " id = '" & id & "'").Rows
                            Try
                                sql = sql.Replace("[" & i.database_column & "]", row(i.database_column).ToString())
                            Catch ex As Exception

                            End Try
                        Next
                    End If
                Next

                For Each f In Form
                    Try
                        sql = sql.Replace("[" & f.Key.Replace(prefix, "") & "]", f.Value)
                    Catch ex As Exception
                    End Try
                Next
                Dim query = ParseSystemVariableHtml(sql, Session)
                Try

                    Helper.SystemLog("ExecuteInsertTriggersHtml", "Query: " & query, "Error", Session)
                    Dim conn As New SqlConnection(GetConnectionString(page.module))
                    Dim cmd As SqlCommand = New SqlCommand(query, conn)
                    log("Insert Trigger: " & sql)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                Catch ex As Exception
                    Helper.SystemLog("ExecuteInsertTriggersHtml", query, "Error", Session)
                    Helper.SystemLog("ExecuteInsertTriggersHtml", ex.Message, "Error", Session)
                End Try
            End If
        Catch ex As Exception
            Helper.SystemLog("ExecuteInsertTriggersHtml", ex.Message, "Error", Session)
        End Try
    End Sub

    Public Shared Function DeleteFile(ByVal m As [module], ByVal field As module_items, ByVal data As String) As Boolean
        Try
            Dim conn As New SqlConnection(GetConnectionString(m))
            Dim Sql = "UPDATE " & m.database_table & " SET " & field.database_column & " = NULL WHERE id = '" & data & "'"
            Dim cmd As SqlCommand = New SqlCommand(Sql, conn)
            log("Delete File: " & Sql)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            Return True
        Catch ex As Exception
            log(ex.ToString)
            Return False
        End Try
    End Function

    Public Shared Sub InsertAuditTrail(ByVal page As module_pages, ByVal newValue As Dictionary(Of String, Object), ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities)
        Helper.SystemLog("Audit Trail: Insert", "New: " & Newtonsoft.Json.JsonConvert.SerializeObject(newValue), "Info", Session)

        Try

            Dim audit = New module_audit_trails()
            audit.module = page.module.id
            audit.module_page = page.id
            audit.data_id = newValue("id")
            audit.new_value = Newtonsoft.Json.JsonConvert.SerializeObject(newValue)
            audit.audit_action = "Create"
            audit.audit_date = Date.Now
            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                audit.audit_user_roles = Session("CURRENT_USER_ROLES").ToString
            End If
            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                audit.audit_user = Session("CURRENT_USER_ID").ToString
            End If
            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                audit.remote_agent = Session("REMOTE_AGENT").ToString
            End If
            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                audit.remote_ip_address = Session("REMOTE_IP_ADDRESS").ToString
            End If
            If Session.ContainsKey("SESSION_ID") Then
                audit.session_id = Session("SESSION_ID").ToString
            End If



            audit.date_created = Date.Now
            audit.is_deleted = False
            audit.is_sync = True
            db.module_audit_trails.Add(audit)
            db.SaveChanges()
        Catch ex As Exception
            Helper.SystemLog("Audit Trail:Insert", ex.Message & vbCrLf & ex.StackTrace, "Error", Session)
        End Try

    End Sub
    Public Shared Sub InsertWorkflow(ByVal page As module_pages, ByVal data As DataRow, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities, ByVal trigger As String)
        Try
            Dim pdm = db.modules.Single(Function(f) f.slug = "process_definitions")
            Dim tdm = db.modules.Single(Function(f) f.slug = "task_definitions")
            pdm.data_source = Helper.GetDataSessionConnectionString(Session)
            tdm.data_source = Helper.GetDataSessionConnectionString(Session)
            Dim processDef = DatabaseHelp.GetModuleDataWhere(pdm, "module = '" & page.module.id.ToString() & "' AND is_active = 1 ")
            For Each p In processDef.Rows
                If p("trigger").ToString() = trigger Then
                    Dim agent As String = ""
                    ''Dim lastAssigned = Helper.GetQueryDataTable("SELECT TOP 1 * FROM processes WHERE process_definition = '" & p("id").ToString() & " ORDER BY date_assigned ' ")
                    Dim insertQuery As String = ""
                    Dim name As String = p("name") & " - " & data(page.module.alias)
                    Dim createdBy = ""
                    If Session.ContainsKey("CURRENT_USER_ID") Then
                        createdBy = Session("CURRENT_USER_ID").ToString()
                    End If
                    Dim reference = p("reference_prefix").ToString()
                    Dim referenceNumber = Convert.ToInt32(p("reference_counter").ToString()) + Convert.ToInt32(p("reference_increment_interval").ToString())

                    reference = reference & referenceNumber.ToString()

                    'insertQuery = insertQuery & "INSERT INTO processes (process_definition,name,reference,created_on,is_deleted,date_created,status,child_module,child_data) VALUES('" & p("id").ToString() & "','" & name & "','" & reference & "',GETDATE(),0,GETDATE(),1,'" & page.module.id.ToString() & "'," & data("id").ToString() & ")"
                    'Dim id = Helper.ExecuteInsertQuery(insertQuery, Session)


                    Dim processModule = db.modules.Single(Function(f) f.slug = "processes")
                    processModule.data_source = Helper.GetDataSessionConnectionString(Session)
                    Dim dick As New Dictionary(Of String, String)
                    dick.Add("process_definition", p("id").ToString())
                    dick.Add("name", name)
                    dick.Add("reference", reference)
                    dick.Add("created_on", Date.Now)
                    dick.Add("date_created", Date.Now)
                    dick.Add("status", "1")
                    dick.Add("child_module", page.module.id.ToString())
                    dick.Add("child_data", data("id").ToString())
                    dick.Add("is_deleted", "0")
                    Dim pg = processModule.module_pages.First(Function(f) f.page_type_id = 1)
                    pg.module.data_source = Helper.GetDataSessionConnectionString(Session)
                    Dim id = Helper.CreateModulePageDataAPI(pg, "", "", dick, Session, Nothing, Helper.GetSessionConnectionString(Session), db)


                    Helper.SystemLog("InsertWorkflow", "Process Created: " & id, "Info", Session, db)

                    Helper.ExecuteQuery("UPDATE process_definitions SET reference_counter = reference_counter + reference_increment_interval WHERE id = '" & p("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))
                    Helper.ExecuteQuery("UPDATE processes SET child_module = '" & page.module.id.ToString() & "',child_data = '" & data("id").ToString() & "' WHERE id = '" & id & "'", Helper.GetDataSessionConnectionString(Session))




                    Dim taskDef = DatabaseHelp.GetQueryDatatable("SELECT * FROM task_definitions WHERE process_definition = '" & p("id").ToString() & "' AND is_active = 1 ORDER BY sort_order", Helper.GetDataSessionConnectionString(Session))

                    Dim count = 0
                    For Each t In taskDef.Rows
                        Helper.SystemLog("InsertWorkflow", "Insert Task " & t("name").ToString, "Info", Session)
                        Dim taskInsertQuery = ""
                        taskInsertQuery = taskInsertQuery & "INSERT INTO tasks (process,task_definition,name,role,is_deleted,date_created,status,sort_order) VALUES('" & id & "','" & t("id").ToString() & "','" & t("name").ToString() & "','" & t("role").ToString() & "',0,GETDATE(),1," & (count + 1).ToString() & ")"
                        Dim tID = Helper.ExecuteInsertQuery(taskInsertQuery, Session)

                        If count = 0 Then
                            Helper.AssignWorkflowTask(tID, id, t, Session, db)
                        End If
                        count = count + 1
                    Next
                End If
            Next
        Catch ex As Exception
            Helper.SystemLog("InsertWorkflow", "Exception: " & ex.Message, "Error", Session)
            Helper.SystemLog("InsertWorkflow", "Exception Trace: " & ex.StackTrace, "Error", Session)
        End Try
    End Sub

    Public Shared Sub AssignWorkflowTask(ByVal id As String, ByVal process As String, ByVal taskDefinition As DataRow, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities)
        Try

            Dim task = Helper.GetQueryDataTable("SELECT * FROM tasks WHERE id = '" & id & "'", Helper.GetDataSessionConnectionString(Session)).Rows(0)
            Dim userToAssign = ""
            If Not taskDefinition("assign_by").ToString() Is Nothing Then
                If taskDefinition("assign_by").ToString() = "User" Then
                    Dim users = taskDefinition("assigning_users").ToString().Split(",")
                    If users.Count > 0 Then
                        ''Check existing task assignments
                        Dim assignments = Helper.GetQueryDataTable("SELECT COUNT(*) FROM tasks WHERE task_definition = '" & taskDefinition("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session)).Rows(0)
                        If Convert.ToInt32(assignments.ToString()) > 0 Then
                            Dim assigned = Helper.GetQueryDataTable("SELECT u.id 
                            FROM [dbo].[users] u 
                            WHERE u.id IN(SELECT * FROM dbo.fn_split('" & taskDefinition("assigning_users").ToString() & "',','))
                            ORDER BY (SELECT TOP 1 tt.date_assigned FROM [dbo].[tasks] tt WHERE tt.[task_definition] = '" & taskDefinition("id").ToString() & "'  
                            AND tt.assigned_to = u.id) ASC",
                                                                    Helper.GetDataSessionConnectionString(Session))
                            If Not assigned Is Nothing Then
                                Dim assignedRows = assigned.Rows
                                If assignedRows.Count > 0 Then
                                    Dim toBeAssigned = assignedRows(0)
                                    userToAssign = toBeAssigned(0)
                                End If
                            End If

                        Else
                            Dim random As New Random()

                            ' Define the range
                            Dim minValue As Integer = 1
                            Dim maxValue As Integer = users.Length
                            Dim randomNumber As Integer = random.Next(minValue, maxValue)

                            userToAssign = users(randomNumber)
                        End If
                    End If


                    Helper.SystemLog("AssignWorkflowTask", "Assign By User: " & userToAssign, "Info", Session)
                End If

                If taskDefinition("assign_by").ToString() = "Role" Then
                    If Not taskDefinition("role") Is Nothing Then
                        Dim assigned = Helper.GetQueryDataTable("SELECT u.id 
                            FROM [dbo].[users] u 
                            WHERE (SELECT td.role FROM [dbo].[task_definitions] td WHERE td.id = '" & taskDefinition("id").ToString() & "') IN(SELECT * FROM dbo.fn_split(u.roles,','))
                            ORDER BY (SELECT TOP 1 tt.date_assigned FROM [dbo].[tasks] tt WHERE tt.[task_definition] = '" & taskDefinition("id").ToString() & "'  
                            AND tt.assigned_to = u.id) ASC",
                                                                        Helper.GetDataSessionConnectionString(Session))
                        If Not assigned Is Nothing Then
                            Dim assignedRows = assigned.Rows
                            If assignedRows.Count > 0 Then
                                Dim toBeAssigned = assignedRows(0)
                                userToAssign = toBeAssigned(0)
                            End If
                        End If
                    End If
                    Helper.SystemLog("AssignWorkflowTask", "Assign By Role: " & userToAssign, "Info", Session)
                End If


            End If

            If userToAssign <> "" Then
                Dim taskAssignPage = db.modules.Single(Function(f) f.slug = "tasks").module_pages.Single(Function(f) f.name = "Assign Task")
                taskAssignPage.module.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim dick As New Dictionary(Of String, String)
                dick.Add("assigned_to", userToAssign)
                dick.Add("status", "2")
                dick.Add("date_assigned", Date.Now)

                Dim res = Helper.UpdateModulePageDataAPI(taskAssignPage, id, "", dick, Session, Helper.GetSessionConnectionString(Session))

                Helper.SystemLog("AssignWorkflowTask", "Assignment Done: " & userToAssign, "Info", Session)
            Else
                Helper.SystemLog("AssignWorkflowTask", "Assignment Not Determined", "Info", Session)
            End If

        Catch ex As Exception
            Helper.SystemLog("AssignWorkflowTask", "Exception: " & ex.Message, "Error", Session)
            Helper.SystemLog("AssignWorkflowTask", "Exception Trace: " & ex.StackTrace, "Error", Session)

        End Try
    End Sub

    Public Shared Function GetUserLetters(ByVal user As user) As String
        Dim firstLetter As String = "N"
        If Not user.first_name Is Nothing And user.first_name <> "" Then
            firstLetter = user.first_name.Substring(0, 1)
        End If
        Dim seconfLetter As String = "A"
        If Not user.last_name Is Nothing And user.last_name <> "" Then
            seconfLetter = user.last_name.Substring(0, 1)
        End If
        Return firstLetter & seconfLetter
    End Function

    Public Shared Function GetEntityLetters(ByVal user As entity) As String
        Dim firstLetter As String = "N"
        Dim seconfLetter As String = "A"
        For Each l In user.entity_name.Split(" ")
            Try
                firstLetter = l(0)
                firstLetter = l(1)
            Catch ex As Exception

            End Try
        Next
        Return firstLetter & seconfLetter
    End Function
    Public Shared Function GetUsername(ByVal user As user) As String
        Dim username As String = ""
        username = user.first_name & " " & user.last_name

        If username = "" Then
            username = user.username

        End If

        Return username
    End Function

    Public Shared Function GetDataRowInt(ByVal data As DataRow, ByVal column As String) As Integer
        Dim value As Integer = 0
        Try
            value = Convert.ToInt32(data(column))
        Catch ex As Exception
        End Try
        Return value
    End Function

    Public Shared Function HasChanges(ByVal oldValue As Dictionary(Of String, Object), ByVal newValue As Dictionary(Of String, Object)) As Boolean
        Dim hasChange = False

        For Each c In oldValue
            If c.Value.ToString <> newValue(c.Key).ToString Then
                hasChange = True
            End If
        Next

        Return hasChange
    End Function

    Public Shared Sub SystemLog(ByVal systemFunction As String, ByVal description As String, ByVal logType As String, ByVal Session As Dictionary(Of String, Object))
        Dim log As New system_logs
        log.is_deleted = False
        log.date_created = Date.Now
        log.is_sync = True

        log.system_function = systemFunction
        log.description = description
        log.log_type = logType
        log.log_time = Date.Now
        If Session.ContainsKey("CURRENT_USER_ID") Then
            ''log.user = Convert.ToInt64(Session("CURRENT_USER_ID"))
        End If


        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        db.system_logs.Add(log)
        db.SaveChanges()
        db.Database.Connection.Close()


    End Sub

    Public Shared Sub SystemLog(ByVal systemFunction As String, ByVal description As String, ByVal logType As String, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities)
        Dim log As New system_logs
        log.is_deleted = False
        log.date_created = Date.Now
        log.is_sync = True

        log.system_function = systemFunction
        log.description = description
        log.log_type = logType
        log.log_time = Date.Now
        If Session.ContainsKey("CURRENT_USER_ID") Then
            ''log.user = Convert.ToInt64(Session("CURRENT_USER_ID"))
        End If


        db.system_logs.Add(log)
        db.SaveChanges()



    End Sub

    Public Shared Sub InsertUpdateAuditTrail(ByVal page As module_pages, ByVal newValue As Dictionary(Of String, Object), ByVal oldValue As Dictionary(Of String, Object), ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities)
        Helper.SystemLog("Audit Trail: Update", "Old: " & Newtonsoft.Json.JsonConvert.SerializeObject(oldValue), "Info", Session)
        Helper.SystemLog("Audit Trail: Update", "New: " & Newtonsoft.Json.JsonConvert.SerializeObject(newValue), "Info", Session)
        Try
            If HasChanges(oldValue, newValue) Then
                Helper.SystemLog("Audit Trail: Update", "Changes detected.", "Info", Session)

                'Dim oldvalues As New Dictionary(Of String, String)
                'Dim newvalues As New Dictionary(Of String, String)
                'For Each c In oldValue
                '    If Not oldValue(c.Key).Equals(newValue(c.Key)) Then
                '        If newValue.ContainsKey(c.Key) Then
                '            If Not IsDBNull(newValue(c.Key)) Then
                '                newvalues.Add(c.Key, newValue(c.Key))
                '            Else
                '                newvalues.Add(c.Key, Nothing)
                '            End If

                '        End If
                '        If oldValue.ContainsKey(c.Key) Then
                '            If Not IsDBNull(oldValue(c.Key)) Then
                '                oldvalues.Add(c.Key, oldValue(c.Key))
                '            Else
                '                oldvalues.Add(c.Key, Nothing)
                '            End If

                '        End If


                '    End If
                'Next
                Dim audit = New module_audit_trails()
                audit.module = page.module.id
                audit.module_page = page.id
                audit.data_id = newValue("id").ToString
                audit.new_value = Newtonsoft.Json.JsonConvert.SerializeObject(newValue)
                audit.old_value = Newtonsoft.Json.JsonConvert.SerializeObject(oldValue)
                audit.audit_action = "Update"
                audit.audit_date = Date.Now
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    audit.audit_user_roles = Session("CURRENT_USER_ROLES").ToString
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    audit.audit_user = Session("CURRENT_USER_ID").ToString
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    audit.remote_agent = Session("REMOTE_AGENT").ToString
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    audit.remote_ip_address = Session("REMOTE_IP_ADDRESS").ToString
                End If
                If Session.ContainsKey("SESSION_ID") Then
                    audit.session_id = Session("SESSION_ID").ToString
                End If
                audit.is_deleted = False
                audit.is_sync = True
                audit.date_created = Date.Now
                db.module_audit_trails.Add(audit)
                db.SaveChanges()

            End If

        Catch ex As Exception
            Helper.SystemLog("Audit Trail: Update", ex.Message & vbCrLf & ex.StackTrace, "Error", Session)
        End Try


    End Sub


    Public Shared Sub ExecuteUpdateTriggersHtml(ByVal page As module_pages, ByVal id As String, ByVal Session As Dictionary(Of String, Object))
        Dim sql As String = ""
        If page.module.module_type_id <> 1 Then



        End If

        If Not page.update_trigger Is Nothing And page.update_trigger <> "" Then
            sql = page.update_trigger
            sql = sql.Replace("[TABLE]", "[" & page.module.database_table & "]")
            If page.module.unique_type = 1 Then
                sql = sql.Replace("[id]", id)
                sql = sql.Replace("[ID]", id)
            End If
            If page.module.unique_type = 2 Then
                sql = sql.Replace("[id]", "'" & id & "'")
                sql = sql.Replace("[ID]", "'" & id & "'")
            End If

            For Each i In page.module.module_items
                For Each row In GetDataByWhere(page.module, " id = '" & id & "' ").Rows
                    Try
                        sql = sql.Replace("[" & i.database_column & "]", row(i.database_column))
                    Catch ex As Exception

                    End Try

                Next
            Next
            Try
                Dim conn As New SqlConnection(GetConnectionString(page.module))
                Dim cmd As SqlCommand = New SqlCommand(ParseSystemVariableHtml(sql, Session), conn)
                Helper.SystemLog("ExecuteUpdateTriggers", page.module.name & "(" & page.name & "): " & sql, "Info", Session)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                Helper.SystemLog("ExecuteUpdateTriggers", page.module.name & "(" & page.name & "): " & sql, "Error", Session)
                Helper.SystemLog("ExecuteUpdateTriggers", ex.Message, "Error", Session)

            End Try

        End If



    End Sub

    Public Shared Function HasInitialValue(ByVal item As module_items) As Boolean
        Dim isInitial = False

        If Not item.initial_value_module Is Nothing Then
            If Not item.initial_value_item Is Nothing Then
                If Not item.initial_value_where_item Is Nothing Then
                    If item.initial_value_module <> Guid.Empty And item.initial_value_item <> Guid.Empty And item.initial_value_where_item <> Guid.Empty Then
                        isInitial = True
                    End If
                End If
            End If


        End If
        If Not item.initial_value_expression Is Nothing Then
            If item.initial_value_expression <> "" Then
                isInitial = True
            End If
        End If
        Return isInitial
    End Function

    Public Shared Function HasWhereQueries(ByVal page As module_pages) As Boolean
        Dim hasWhere As Boolean = False
        For Each i In page.module_page_items.Where(Function(f) f.is_show)
            If Not i.where_query Is Nothing Then
                If i.where_query <> "" Then
                    hasWhere = True
                End If
            End If
        Next
        For Each i In page.module_page_items.Where(Function(f) f.is_show)
            If Not i.condition Is Nothing Then
                If i.condition <> "" Then
                    hasWhere = True
                End If
            End If
        Next
        Return hasWhere
    End Function

    Public Shared Function HasCalculatedValue(ByVal item As module_items) As Boolean
        Dim isInitial = False

        If Not item.calculated_value_module Is Nothing Then
            If Not item.calculated_value_item Is Nothing Then
                If Not item.calculated_value_where_item Is Nothing Then

                    If item.calculated_value_module <> Guid.Empty And item.calculated_value_item <> Guid.Empty And item.calculated_value_where_item <> Guid.Empty Then
                        isInitial = True
                    End If


                End If
            End If
        End If
        If Not item.calculated_value_expression Is Nothing And item.calculated_value_expression <> "" Then
            isInitial = True
        End If
        Return isInitial
    End Function

    Public Shared Function HasBillFromValue(ByVal item As module_items) As Boolean
        Dim isInitial = False

        If Not item.bill_from_module Is Nothing Then
            If Not item.bill_from_item Is Nothing Then
                If Not item.bill_from_where_value_item Is Nothing Then

                    If item.bill_from_module <> Guid.Empty And item.bill_from_item <> Guid.Empty And item.bill_from_where_value_item <> Guid.Empty Then
                        isInitial = True
                    End If


                End If
            End If
        End If
        If Not item.bill_from_expression Is Nothing And item.bill_from_expression <> "" Then
            isInitial = True
        End If
        Return isInitial
    End Function
    Public Shared Function HasBillToValue(ByVal item As module_items) As Boolean
        Dim isInitial = False

        If Not item.bill_to_module Is Nothing Then
            If Not item.bill_to_item Is Nothing Then
                If Not item.bill_to_where_value_item Is Nothing Then

                    If item.bill_to_module <> Guid.Empty And item.bill_to_item <> Guid.Empty And item.bill_to_where_value_item <> Guid.Empty Then
                        isInitial = True
                    End If


                End If
            End If
        End If
        If Not item.bill_to_expression Is Nothing And item.bill_to_expression <> "" Then
            isInitial = True
        End If
        Return isInitial
    End Function



    Public Shared Function ConvertFromBase64(ByVal base64 As String) As String
        Dim b As Byte() = Convert.FromBase64String(base64)
        Return System.Text.Encoding.UTF8.GetString(b)
    End Function

    Public Shared Sub ExecuteUpdateTriggers(ByVal page As module_pages, ByVal id As String)
        Dim sql As String = ""
        If page.module.module_type_id <> 1 Then



        End If

        If Not page.update_trigger Is Nothing Or page.update_trigger <> "" Then
            sql = page.update_trigger
            If page.module.unique_type = 1 Then
                sql = sql.Replace("[id]", id)
            End If
            If page.module.unique_type = 2 Then
                sql = sql.Replace("[id]", "'" & id & "'")
            End If

            For Each i In page.module.module_items
                For Each row In GetDataByWhere(page.module, " id = '" & id & "' ").Rows
                    Try
                        sql = sql.Replace("[" & i.database_column & "]", row(i.database_column))
                    Catch ex As Exception

                    End Try

                Next
            Next
            Try
                Dim conn As New SqlConnection(GetConnectionString(page.module))
                Dim cmd As SqlCommand = New SqlCommand(ParseSystemVariable(sql), conn)
                Helper.log("Update Trigger: " & sql)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                Helper.log("Update Trigger error: " & sql)
                Helper.log("Update Trigger: " & ex.ToString)
            End Try

        End If

        Dim r = GetDataByWhere(page.module, "id = '" & id & "'")


    End Sub
    Public Shared Sub ExecuteDeleteTriggers(ByVal page As module_pages, ByVal id As String)
        Dim sql As String = ""
        'sql = sql.Replace("[id]", id)
        If Not page.delete_trigger Is Nothing Or page.delete_trigger <> "" Then
            sql = page.delete_trigger
            If page.module.unique_type = 1 Then
                sql = sql.Replace("[id]", id)
            End If
            If page.module.unique_type = 2 Then
                sql = sql.Replace("[id]", "'" & id & "'")
            End If

            For Each i In page.module.module_items
                For Each row In GetDataByWhere(page.module, " id = '" & id & "'").Rows
                    Try
                        sql = sql.Replace("[" & i.database_column & "]", row(i.database_column))
                    Catch ex As Exception

                    End Try

                Next
            Next
            Try
                Dim conn As New SqlConnection(GetConnectionString(page.module))
                Dim cmd As SqlCommand = New SqlCommand(ParseSystemVariable(sql), conn)
                log("Delete Trigger: " & sql)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                log(ex.ToString)
            End Try

        End If

        Dim r = GetDataByWhere(page.module, "id = '" & id & "'")



    End Sub

    Public Shared Sub CollectDataStore(ByVal m As [module], ByVal id As String, ByVal prefix As String, ByRef data As List(Of DataCollection))


        Helper.log("   - Collecting: " & m.database_table & " - " & prefix)
        If prefix = "" Then
            prefix = ""
        Else
            prefix = prefix & "_"
        End If
        Dim d = GetDataByWhereB(m, "id = '" & id & "'", prefix)
        'Dim d2 = GetDataByWhereA(m, "id = '" & id & "'")
        'Dim dd2 = d2(0)
        data.Add(New DataCollection(d(0), m))
        Try
            For Each i In m.module_items
                If i.control_types.name = "MODULE" And i.parsable Then
                    For Each row In d.Rows
                        If Not IsDBNull(row(prefix & i.database_column)) Then
                            CollectDataStore(i.module1, row(prefix & i.database_column), i.module.database_table & "_" & i.database_column, data)
                        End If
                        'If Not IsDBNull(dd2("child_module")) And Not IsDBNull(dd2("child_data")) Then
                        '    Dim cmid = CInt(dd2("child_module").ToString)
                        '    Dim cdid = CInt(dd2("child_data").ToString)
                        '    CollectDataStore(Global_asax.db.modules.Single(Function(f) f.id = cmid), cdid, "", data)
                        'End If

                    Next

                End If
            Next
        Catch ex As Exception
            Helper.log("Collecting DataStore Error - " & ex.Message, False)
        End Try

    End Sub
    Public Shared Function ParseModule(ByVal m As [module], ByVal id As String, ByVal value As String) As String
        ''Dim db as New BSABEntities
        Helper.log("Parsing ( " & m.slug & " )" & m.name)
        ''Dim parent_data = GetDataByWhere2(m, m.database_table & ".id = " & id)

        ''Dim rr22 = parent_data(0)
        ''value = parseEmail(parent_data(0), m, value)

        'Dim dataStore As New List(Of DataCollection)
        'CollectDataStore(m, id, m.database_table, dataStore)

        'For Each dd In dataStore
        '    value = parseEmail(dd.row, dd.m, value)
        'Next


        ''db.Database.Connection.Close()

        Return value
    End Function

    Public Shared Function ParseLabel(ByVal value As String, ByVal dataStore As List(Of DataCollection)) As String

        Try

            For Each dd In dataStore
                If Not dd Is Nothing Then
                    Try
                        value = ParseTemplate(dd.row, value, )
                    Catch ex As Exception
                        Helper.log("ParseModuleDocument - Error - " & ex.Message)
                    End Try
                End If

            Next
        Catch ex As Exception
            Helper.log("Collecting Error: " & ex.Message)
        End Try




        ''db.Database.Connection.Close()

        Return value
    End Function
    Public Shared Function ParseModuleDocument(ByVal m As [module], ByVal id As String, ByVal value As String) As String
        ''Dim db as New BSABEntities
        Helper.log("Parsing ( " & m.slug & " )" & m.name)
        ''Dim parent_data = GetDataByWhere2(m, m.database_table & ".id = " & id)

        ''Dim rr22 = parent_data(0)
        ''value = parseEmail(parent_data(0), m, value)
        Try
            Dim dataStore As New List(Of DataCollection)
            CollectDataStore(m, id, m.database_table, dataStore)

            For Each dd In dataStore
                If Not dd Is Nothing Then
                    Try
                        value = ParseTemplate(dd.row, value, m)
                    Catch ex As Exception
                        Helper.log("ParseModuleDocument - Error - " & ex.Message)
                    End Try
                End If

            Next
        Catch ex As Exception
            Helper.log("Collecting Error: " & ex.Message)
        End Try




        ''db.Database.Connection.Close()

        Return value
    End Function


    Public Shared Function ParseModuleEmail(ByVal m As [module], ByVal id As String, ByVal value As String) As String
        ''Dim db as New BSABEntities
        Helper.log(" Email Parsing ( " & m.slug & " )" & m.name)
        ''Dim parent_data = GetDataByWhere2(m, m.database_table & ".id = " & id)

        ''Dim rr22 = parent_data(0)
        ''value = parseEmail(parent_data(0), m, value)
        Try
            Dim dataStore As New List(Of DataCollection)
            CollectDataStore(m, id, m.database_table, dataStore)

            For Each dd In dataStore
                If Not dd Is Nothing Then
                    Try
                        value = ParseTemplate(dd.row, value, m)
                    Catch ex As Exception
                        Helper.log("ParseModuleEmail - Error - " & ex.Message)
                    End Try
                End If

            Next
        Catch ex As Exception
            Helper.log("ParseModuleEmail Error: " & ex.Message)
        End Try




        ''db.Database.Connection.Close()

        Return value
    End Function

    'Public Shared Function CreateModulePageData(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As HttpRequest) As String

    '    Dim ReturnID As String
    '    Try
    '        Dim query As String = ""
    '        query = query & "INSERT INTO  [" & page.module.database_table & "] ("

    '        If page.module.unique_type = 2 Then
    '            query = query & "[id],"
    '        End If

    '        For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)
    '            query = query & "[" & i.module_items.database_column & "],"
    '        Next
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
    '            If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                query = query & "[" & i.module_items.database_column & "],"
    '            Else
    '                If Not i.default_value Is Nothing And i.default_value <> "" Then
    '                    query = query & "[" & i.module_items.database_column & "],"
    '                End If
    '            End If
    '        Next




    '        If page.module.module_type_id <> 1 Then
    '            query = query & "[created_by],"
    '            query = query & "[is_sync],"


    '            If Not Request.Form("date_created" & prefix) Is Nothing Then
    '                query = query & "[date_created],"
    '            End If
    '            If Not Request.Form("updated_by" & prefix) Is Nothing Then
    '                query = query & "[updated_by],"
    '            End If
    '            If Not Request.Form("date_updated" & prefix) Is Nothing Then
    '                query = query & "[date_updated],"
    '            End If


    '        End If

    '        'query = query & "[date_created],"


    '        query = query & ") "
    '        query = query.Replace(",) ", ") ")
    '        query = query & "VALUES("
    '        If page.module.unique_type = 2 Then
    '            query = query & "@param_id,"
    '        End If
    '        Dim count = 1
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)
    '            query = query & "@param_" & count.ToString & ","
    '            count = count + 1
    '        Next
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
    '            If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                query = query & "@param_" & count.ToString & ","
    '                count = count + 1
    '            Else
    '                If Not i.default_value Is Nothing And i.default_value <> "" Then
    '                    query = query & "@param_" & count.ToString & ","
    '                    count = count + 1
    '                End If
    '            End If

    '        Next
    '        If page.module.module_type_id <> 1 Then
    '            query = query & "@param_created_by,"
    '            query = query & "@param_is_sync,"

    '            If Not Request.Form("date_created" & prefix) Is Nothing Then
    '                query = query & "@param_date_created,"
    '            End If
    '            If Not Request.Form("updated_by" & prefix) Is Nothing Then
    '                query = query & "@param_updated_by,"
    '            End If
    '            If Not Request.Form("date_updated" & prefix) Is Nothing Then
    '                query = query & "@param_date_updated,"
    '            End If


    '        End If

    '        'query = query & "@param_date_created,"
    '        query = query & ") "
    '        query = query.Replace(",) ", "); SELECT SCOPE_IDENTITY(); ")
    '        Dim conn As New SqlConnection(GetConnectionString(page.module))
    '        Dim cmd As SqlCommand = New SqlCommand(query, conn)
    '        Dim db As New BSABEntities
    '        count = 1
    '        Dim fileList As New List(Of FormValue)
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show)


    '            Dim value As String = ""

    '            If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
    '                Dim files = Request.Files
    '                Dim file = Request.Files(i.module_items.database_column & prefix)
    '                If Not file Is Nothing Then
    '                    value = Request.Files(i.module_items.database_column & prefix).InputStream.ReadByte
    '                    Dim b As Byte()
    '                    Using binaryReader As New BinaryReader(file.InputStream)
    '                        b = binaryReader.ReadBytes(binaryReader.BaseStream.Length)
    '                        binaryReader.Close()
    '                    End Using
    '                    Dim fileData As New List(Of FormValue)
    '                    fileData.Add(New FormValue("module", page.module_id.ToString()))
    '                    fileData.Add(New FormValue("data", id))
    '                    fileData.Add(New FormValue("filename", Request.Files(i.module_items.database_column & prefix).FileName))
    '                    fileData.Add(New FormValue("content_type", Request.Files(i.module_items.database_column & prefix).ContentType))
    '                    fileData.Add(New FormValue("content_length", Request.Files(i.module_items.database_column & prefix).ContentType))
    '                    fileData.Add(New FormValue("content", b))
    '                    Dim uid = Guid.Parse("4C34E32A-A750-4CBA-A390-B98D959CFCE2")
    '                    value = InsertModuleData(db.modules.Single(Function(f) f.id = uid), fileData)
    '                    fileList.Add(New FormValue(i.module_items.database_column, value))
    '                    'Try
    '                    '    Dim f As New file
    '                    '    f.content = b
    '                    '    f.content_type = file.ContentType
    '                    '    f.filename = file.FileName
    '                    '    f.module = page.module_id.ToString()
    '                    '    f.data = id
    '                    '    db.files.Add(f)
    '                    '    db.SaveChanges()
    '                    'Catch ex As Exception

    '                    'End Try


    '                End If

    '            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
    '                'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
    '                '    value = value & ii.ToString & ","
    '                'Next
    '                If Not Request.Form(i.module_items.database_column & prefix & "[]") Is Nothing Then
    '                    value = Request.Form(i.module_items.database_column & prefix & "[]").ToString
    '                Else
    '                    value = ""
    '                End If

    '            ElseIf i.control_types.name = "DOCUMENT" Then
    '                value = i.default_value

    '            ElseIf i.control_types.name = "CHECKBOX" Then
    '                If Not Request.Form(i.module_items.database_column & prefix & "") Is Nothing Then
    '                    value = 1
    '                Else
    '                    value = 0
    '                End If
    '                'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
    '                '    value = value & ii.ToString & ","
    '                'Next

    '            ElseIf i.control_types.name = "DROPDOWN" Or i.control_types.name = "MODULE" Then

    '                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
    '                    value = Request.Form(i.module_items.database_column & prefix)
    '                Else
    '                    If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
    '                        value = processDefaultValue(i.default_value)
    '                    Else
    '                        value = DBNull.Value.ToString
    '                    End If

    '                End If
    '            ElseIf i.control_types.name = "DATE" Then

    '                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
    '                    value = Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd")
    '                Else
    '                    If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
    '                        value = processDefaultValue(i.default_value)
    '                    Else
    '                        value = DBNull.Value.ToString
    '                    End If

    '                End If
    '            ElseIf i.control_types.name = "DATETIME" Then

    '                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
    '                    value = Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd hh:mm:ss")
    '                Else
    '                    If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
    '                        value = processDefaultValue(i.default_value)
    '                    Else
    '                        value = DBNull.Value.ToString
    '                    End If

    '                End If
    '            ElseIf i.control_types.name = "DECIMAL" Then
    '                log("Decimal: ")
    '                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
    '                    value = Request.Form(i.module_items.database_column & prefix)
    '                    log("Decimal has value: ")
    '                Else
    '                    log("Decimal has NO value: ")
    '                    If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
    '                        value = processDefaultValue(i.default_value)
    '                        log("Decimal value: Default")
    '                    Else
    '                        value = 0
    '                        log("Decimal value: Set to 0")
    '                    End If

    '                End If
    '                log("Decimal value: " & value)
    '            Else

    '                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                    value = Request.Form(i.module_items.database_column & prefix)
    '                Else
    '                    If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
    '                        value = processDefaultValue(i.default_value)
    '                    Else

    '                        If i.module_items.data_types.name = "Decimal" Then
    '                            value = 0
    '                        Else
    '                            value = DBNull.Value.ToString
    '                        End If

    '                    End If

    '                End If
    '            End If


    '            cmd.Parameters.AddWithValue("@param_" & count.ToString, value)
    '            log("Param: " & i.module_items.database_column & " = " & value)
    '            count = count + 1
    '        Next
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


    '            Dim value As String = ""

    '            If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
    '                cmd.Parameters.AddWithValue("@param_" & count.ToString, value)
    '                count = count + 1
    '            Else
    '                If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
    '                    cmd.Parameters.AddWithValue("@param_" & count.ToString, processDefaultValue(i.default_value))
    '                    count = count + 1
    '                End If
    '            End If



    '        Next
    '        If page.module.module_type_id <> 1 Then

    '            If Not HttpContext.Current.Session("CURRENT_USER_ID") Is Nothing Then
    '                cmd.Parameters.AddWithValue("@param_created_by", HttpContext.Current.Session("CURRENT_USER_ID"))
    '            Else
    '                If Not Request.Form("created_by" & prefix) Is Nothing Then
    '                    cmd.Parameters.AddWithValue("@param_created_by", Request.Form("created_by" & prefix))
    '                End If
    '            End If



    '            If BSAB_RegulatGen.Application.SystemSetting.system_mode = 1 Then
    '                cmd.Parameters.AddWithValue("@param_is_sync", 1)
    '            Else
    '                cmd.Parameters.AddWithValue("@param_is_sync", 0)
    '            End If




    '            If Not Request.Form("date_created" & prefix) Is Nothing Then
    '                cmd.Parameters.AddWithValue("@param_date_created", Date.Parse(Request.Form("date_created" & prefix)))
    '                log("Param: date_created " & " = " & Request.Form("date_created" & prefix))
    '            End If
    '            If Not Request.Form("updated_by" & prefix) Is Nothing Then
    '                cmd.Parameters.AddWithValue("@param_updated_by", Request.Form("updated_by" & prefix))
    '            End If
    '            If Not Request.Form("date_updated" & prefix) Is Nothing Then
    '                cmd.Parameters.AddWithValue("@param_date_updated", Request.Form("date_updated" & prefix))
    '            End If





    '        End If

    '        Dim identity As Object
    '        If page.module.unique_type = 2 Then
    '            identity = Guid.NewGuid()
    '            cmd.Parameters.AddWithValue("@param_id", identity)

    '            log(query)
    '            conn.Open()
    '            cmd.ExecuteScalar()
    '            conn.Close()
    '        End If
    '        If page.module.unique_type = 1 Then

    '            log(query)
    '            conn.Open()
    '            identity = cmd.ExecuteScalar()
    '            conn.Close()
    '        End If

    '        If fileList.Count > 0 Then
    '            Dim fileQuery As String = "UPDATE " & page.module.database_table & " SET "
    '            For Each f In fileList
    '                fileQuery = fileQuery & f.Name & " = " & f.Value & ","
    '            Next
    '            fileQuery = fileQuery.Substring(0, fileQuery.Length - 1)
    '            fileQuery = fileQuery & " WHERE id = '" & identity & "'"
    '            Try
    '                log(fileQuery)
    '                conn.Open()
    '                cmd.ExecuteScalar()
    '                conn.Close()
    '            Catch ex As Exception
    '                log("File Insert: " & ex.Message)
    '                log("File Insert: " & ex.StackTrace)
    '            End Try

    '        End If


    '        ExecuteInsertTriggers(page, identity.ToString())

    '        EmailSend(page.module, identity.ToString(), "INSERT")
    '        'Auto Generate Sub Module
    '        For Each i In page.module_page_items.Where(Function(f) f.control_types.name = "SUB-MODULE")
    '            Try
    '                Dim m As New [module]
    '                Try
    '                    m.parent_module_id = CInt(page.module_id.ToString().ToString)
    '                    m.name = page.module.name & " - " & GetFieldValue(page.module.database_table, page.module.alias, "id", identity, page.module)
    '                    m.module_type_id = 4
    '                    m.slug = "sub_module_" & i.id.ToString() & "_" & identity.ToString
    '                    m.database_table = m.slug
    '                    m.is_active = True
    '                    m.is_show = True
    '                    m.version = 0
    '                    m.sort_order = 0
    '                    If Not Request.Form(i.module_items.module.alias & prefix) Is Nothing Then
    '                        m.page_title = Request.Form(i.module_items.module.alias & prefix)

    '                    End If
    '                    db.modules.Add(m)
    '                    db.SaveChanges()
    '                Catch ex As Exception
    '                    log("Ex Creating module: " & ex.Message)
    '                End Try

    '                Try
    '                    query = "UPDATE " & page.module.database_table & " SET " & i.module_items.database_column & " = '" & m.id.ToString & "' WHERE id = " & identity.ToString
    '                    log(query)
    '                    conn = New SqlConnection(GetConnectionString(page.module))
    '                    cmd = New SqlCommand(query, conn)
    '                    conn.Open()
    '                    cmd.ExecuteNonQuery()
    '                    conn.Close()
    '                Catch ex As Exception
    '                    log("Ex SQL: " & query)
    '                End Try


    '                query = "CREATE TABLE [dbo].[" & m.database_table & "]( "

    '                If page.module.unique_type = 1 Then
    '                    query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
    '                End If
    '                If page.module.unique_type = 2 Then
    '                    query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
    '                End If



    '                query = query & "[module] [bigint] NULL,"
    '                query = query & "[data] [bigint] NULL,"

    '                query = query & "[note] [varchar](MAX) NULL ,"
    '                query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
    '                query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
    '                query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
    '                query = query & "[created_by] [bigint] NULL,"
    '                query = query & "[date_updated] [datetime] NULL,"
    '                query = query & "[updated_by] [bigint] NULL,"
    '                query = query & "[date_deleted] [datetime] NULL,"
    '                query = query & "[deleted_by] [bigint] NULL"
    '                query = query & " ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
    '                Try
    '                    log(query)
    '                    conn = New SqlConnection(GetConnectionString(page.module))
    '                    cmd = New SqlCommand(query, conn)
    '                    conn.Open()
    '                    cmd.ExecuteNonQuery()
    '                    conn.Close()
    '                Catch ex As Exception
    '                    log("Ex SQL: " & query)
    '                End Try





    '            Catch ex As Exception
    '                log("Sub module ex: " & ex.Message)
    '            End Try


    '        Next
    '        Dim subref As List(Of SubReference) = New List(Of SubReference)
    '        Dim child_module As Integer
    '        Dim child_data As Integer
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show)
    '            If i.module_items.control_types.name = "MODULE" Then



    '                If Not i.module_items.foreign_module_id Is Nothing Then
    '                    For Each ii In i.module_items.module1.module_items
    '                        If ii.control_types.name = "SUB-MODULE" Then
    '                            'Dim db as New BSABEntities
    '                            Dim target_module = GetFieldValue(i.module_items.module1.database_table, ii.slug, "id", GetFieldValue(page.module.database_table, i.module_items.database_column, "id", identity, page.module), page.module)

    '                            Dim iid = Guid.Parse(target_module)
    '                            Dim tt = db.modules.Single(Function(f) f.id = iid)
    '                            'Create Sub Data
    '                            query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES(" & page.module.id.ToString() & ", " & identity & ", 0); SELECT SCOPE_IDENTITY();"
    '                            log(query)
    '                            conn = New SqlConnection(GetConnectionString(page.module))
    '                            cmd = New SqlCommand(query, conn)
    '                            conn.Open()
    '                            Dim iidentity = cmd.ExecuteScalar()
    '                            conn.Close()
    '                            Dim sr As New SubReference
    '                            sr.data = iidentity
    '                            sr.module = tt.id.ToString()
    '                            sr.field = i.id.ToString()

    '                            child_data = iidentity
    '                            child_module = tt.id.ToString()
    '                            subref.Add(sr)

    '                        End If
    '                    Next
    '                End If
    '            End If

    '        Next
    '        If subref.Count <> 0 Then
    '            query = "UPDATE " & page.module.database_table & " SET child_module = " & child_module & ", child_data = " & child_data & ", note = '" & JsonConvert.SerializeObject(subref) & "' WHERE id = " & identity
    '            log(query)
    '            conn = New SqlConnection(GetConnectionString(page.module))
    '            cmd = New SqlCommand(query, conn)
    '            conn.Open()
    '            cmd.ExecuteNonQuery()
    '            conn.Close()
    '        End If


    '        CustomHandler(page, identity.ToString(), False)

    '        ReturnID = identity.ToString()
    '    Catch ex As Exception
    '        log(ex.ToString)
    '    End Try

    '    Return ReturnID
    'End Function

    Public Shared Function CreateModulePageDataAPI(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal connectionString As String, Optional db As BSABEntities = Nothing, Optional IsClassify As Boolean = True, Optional BAU As Boolean = True) As String
        Dim ReturnID As String = "hello"
        Try
            Helper.SystemLog("CreateModulePageDataAPI", Newtonsoft.Json.JsonConvert.SerializeObject(Request), "Info", Session, db)

            Dim query As String = ""
            query = query & "INSERT INTO  [" & page.module.database_table & "] ("
            If page.module.unique_type = 2 Then
                query = query & "[id],"
            End If
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)
                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    If Request(i.module_items.database_column & prefix) <> "" Then
                        query = query & "[" & i.module_items.database_column & "],"
                    End If
                End If
            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    If Request(i.module_items.database_column & prefix) <> "" Then
                        query = query & "[" & i.module_items.database_column & "],"
                    End If
                Else
                    If Not i.default_value Is Nothing And i.default_value <> "" Then
                        query = query & "[" & i.module_items.database_column & "],"
                    End If
                End If
            Next
            Dim captureMeta As Boolean = True
            Dim includeSystem As New List(Of String)
            includeSystem.Add("processes")
            includeSystem.Add("tasks")
            includeSystem.Add("task_definitions")
            includeSystem.Add("process_definitions")
            includeSystem.Add("task_logs")
            includeSystem.Add("task_comments")
            includeSystem.Add("transactions")
            includeSystem.Add("accounts")
            includeSystem.Add("system_notifications")
            includeSystem.Add("forms")
            includeSystem.Add("system_invoices")
            If page.module.module_type_id = 1 Then
                captureMeta = False
            End If
            For Each i In includeSystem
                If page.module.slug = i Then
                    captureMeta = True
                End If
            Next

            If captureMeta Then


                query = query & "[created_by],"
                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                        query = query & "[entity_id],"


                    End If

                End If
                query = query & "[is_sync],"


                If Request.ContainsKey("date_created" & prefix) Then
                    query = query & "[date_created],"
                End If
                If Request.ContainsKey("updated_by" & prefix) Then
                    query = query & "[updated_by],"
                End If
                If Request.ContainsKey("date_updated" & prefix) Then
                    query = query & "[date_updated],"
                End If
                If Request.ContainsKey("child_module" & prefix) Then
                    query = query & "[child_module],"
                End If
                If Request.ContainsKey("child_data" & prefix) Then
                    query = query & "[child_data],"
                End If

            End If

            'query = query & "[date_created],"


            query = query & ") "
            query = query.Replace(",) ", ") ")
            query = query & "VALUES("
            If page.module.unique_type = 2 Then
                query = query & "@param_id,"
            End If
            Dim count = 1
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)
                Try
                    If Request.ContainsKey(i.module_items.database_column & prefix) Then
                        If Request(i.module_items.database_column & prefix) <> "" Then
                            query = query & "@param_" & count.ToString & ","
                            count = count + 1
                        End If
                    End If
                Catch ex As Exception

                End Try


            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name = "PAYMENT")

            Next

            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                Try
                    If Request.ContainsKey(i.module_items.database_column & prefix) Then

                        If Request(i.module_items.database_column & prefix) <> "" Then
                            query = query & "@param_" & count.ToString & ","
                            count = count + 1
                        End If

                    Else
                        If Not i.default_value Is Nothing And i.default_value <> "" Then
                            query = query & "@param_" & count.ToString & ","
                            count = count + 1
                        End If
                    End If
                Catch ex As Exception

                End Try



            Next
            If captureMeta Then

                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ID") Then
                        query = query & "@param_created_by,"
                    Else
                        query = query & "@param_created_by,"
                    End If
                Else
                    query = query & "@param_created_by,"
                End If

                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then

                        query = query & "@param_entity_id,"
                    End If

                End If


                query = query & "@param_is_sync,"

                If Request.ContainsKey("date_created" & prefix) Then
                    query = query & "@param_date_created,"
                End If
                If Request.ContainsKey("updated_by" & prefix) Then
                    query = query & "@param_updated_by,"
                End If
                If Request.ContainsKey("date_updated" & prefix) Then
                    query = query & "@param_date_updated,"
                End If
                If Request.ContainsKey("child_module" & prefix) Then
                    query = query & "@param_child_module,"
                End If
                If Request.ContainsKey("child_data" & prefix) Then
                    query = query & "@param_child_data,"
                End If



            End If

            'query = query & "@param_date_created,"
            query = query & ") "
            query = query.Replace(",) ", "); SELECT SCOPE_IDENTITY(); ")
            Dim connX As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
            Dim cmdX As SqlCommand = New SqlCommand(query, connX)
            If db Is Nothing Then
                db = New BSABEntities(connectionString)
            End If

            count = 1
            Dim fileList As New List(Of FormValue)
            For Each i In page.module_page_items.Where(Function(f) f.is_show)
                Try
                    If Request.ContainsKey(i.module_items.database_column & prefix) And Request(i.module_items.database_column & prefix) <> "" Then


                        Dim value As String = ""

                        If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
                            'Dim files = Request.Files
                            'Dim file = Request.Files(i.module_items.database_column & prefix)
                            'If Not file Is Nothing Then
                            '    value = Request.Files(i.module_items.database_column & prefix).InputStream.ReadByte
                            '    Dim b As Byte()
                            '    Using binaryReader As New BinaryReader(file.InputStream)
                            '        b = binaryReader.ReadBytes(binaryReader.BaseStream.Length)
                            '        binaryReader.Close()
                            '    End Using
                            '    Dim fileData As New List(Of FormValue)
                            '    fileData.Add(New FormValue("module", page.module_id.ToString()))
                            '    fileData.Add(New FormValue("data", id))
                            '    fileData.Add(New FormValue("filename", Request.Files(i.module_items.database_column & prefix).FileName))
                            '    fileData.Add(New FormValue("content_type", Request.Files(i.module_items.database_column & prefix).ContentType))
                            '    fileData.Add(New FormValue("content_length", Request.Files(i.module_items.database_column & prefix).ContentType))
                            '    fileData.Add(New FormValue("content", b))
                            '    value = InsertModuleData(db.modules.Single(Function(f) f.id = 10025), fileData)
                            '    fileList.Add(New FormValue(i.module_items.database_column, value))
                            '    'Try
                            '    '    Dim f As New file
                            '    '    f.content = b
                            '    '    f.content_type = file.ContentType
                            '    '    f.filename = file.FileName
                            '    '    f.module = page.module_id.ToString()
                            '    '    f.data = id
                            '    '    db.files.Add(f)
                            '    '    db.SaveChanges()
                            '    'Catch ex As Exception

                            '    'End Try


                            'End If

                        ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                            'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                            '    value = value & ii.ToString & ","
                            'Next
                            If Request.ContainsKey(i.module_items.database_column & prefix & "[]") Then
                                value = Request.Item(i.module_items.database_column & prefix & "[]").ToString
                            Else
                                value = ""
                            End If

                        ElseIf i.control_types.name = "DOCUMENT" Then
                            value = i.default_value

                        ElseIf i.control_types.name = "CHECKBOX" Then
                            If Request.ContainsKey(i.module_items.database_column & prefix & "") Then
                                value = 1
                            Else
                                value = 0
                            End If
                            'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                            '    value = value & ii.ToString & ","
                            'Next

                        ElseIf i.control_types.name = "DROPDOWN" Then

                            If Request.ContainsKey(i.module_items.database_column & prefix) Then
                                If Request.Item(i.module_items.database_column & prefix) <> "" Then
                                    value = Request.Item(i.module_items.database_column & prefix)
                                Else
                                    value = DBNull.Value.ToString
                                End If

                            Else
                                If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                    processDefaultValueHtml(page.module, i.default_value, Session, Form, id)
                                Else
                                    value = DBNull.Value.ToString
                                End If

                            End If
                            'ElseIf i.control_types.name = "MODULE" Then

                            '    If i.module_items.data_types.name = "Big Integer" Then
                            '        If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            '            '            value = Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy",
                            '            'System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd")
                            '            Try
                            '                Dim uuid = Integer.Parse(Request.Item(i.module_items.database_column & prefix))
                            '                value = uuid.ToString()
                            '            Catch ex As Exception
                            '                value = DBNull.Value.ToString
                            '            End Try

                            '        Else
                            '            value = DBNull.Value.ToString

                            '        End If
                            '    Else
                            '        If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            '            '            value = Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy",
                            '            'System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd")
                            '            Try
                            '                Dim uuid = Guid.Parse(Request.Item(i.module_items.database_column & prefix))
                            '                value = uuid.ToString()
                            '                Helper.SystemLog("CreateModulePageDataAPI", "Param: " & i.module_items.database_column & " = " & value, "Info", Session, db)

                            '            Catch ex As Exception
                            '                value = DBNull.Value.ToString()
                            '                Helper.SystemLog("CreateModulePageDataAPI:Exception", "Param: " & i.module_items.database_column & " = " & value, "Info", Session, db)
                            '                Helper.SystemLog("CreateModulePageDataAPI:Exception", "Param: " & i.module_items.database_column & " = " & Request.Item(i.module_items.database_column & prefix), "Info", Session, db)

                            '            End Try

                            '        Else
                            '            value = DBNull.Value.ToString()
                            '            Helper.SystemLog("CreateModulePageDataAPI:No Value", "Param: " & i.module_items.database_column & " = " & Request.Item(i.module_items.database_column & prefix), "Info", Session, db)

                            '        End If
                            '    End If
                        ElseIf i.control_types.name = "DATE" Then

                            If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                                '            value = Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy",
                                'System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd")

                                value = Date.Parse(Request.Item(i.module_items.database_column & prefix))
                            Else
                                If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                    processDefaultValueHtml(page.module, i.default_value, Session, Form, id)
                                Else
                                    value = DBNull.Value.ToString
                                End If

                            End If
                        ElseIf i.control_types.name = "DATETIME" Then

                            If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                                '            value = Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy HH:mm:ss",
                                'System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd HH:mm:ss")
                                value = DateTime.Parse(Request.Item(i.module_items.database_column & prefix))
                            Else
                                If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                    processDefaultValueHtml(page.module, i.default_value, Session, Form, id)
                                Else
                                    value = DBNull.Value.ToString
                                End If

                            End If
                        ElseIf i.control_types.name = "SHORT-TEXT" And (i.module_items.data_types.name = "Integer") Then
                            log("Decimal: ")
                            If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                                value = Request.Item(i.module_items.database_column & prefix)
                                log("Decimal has value: ")
                            Else
                                log("Decimal has NO value: ")
                                If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                    value = processDefaultValueHtml(page.module, i.default_value, Session, Form, id)
                                    log("Decimal value: Default")
                                Else
                                    value = 0
                                    log("Decimal value: Set to 0")
                                End If

                            End If
                            log("Decimal value: " & value)
                        ElseIf i.control_types.name = "SHORT-TEXT" And (i.module_items.data_types.name = "Decimal") Then
                            log("Decimal: ")
                            If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                                value = Request.Item(i.module_items.database_column & prefix)
                                log("Decimal has value: ")
                            Else
                                log("Decimal has NO value: ")
                                If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                    value = processDefaultValueHtml(page.module, i.default_value, Session, Form, id)
                                    log("Decimal value: Default")
                                Else
                                    value = 0.0
                                    log("Decimal value: Set to 0")
                                End If

                            End If
                            log("Decimal value: " & value)

                        Else

                            If Request.ContainsKey(i.module_items.database_column & prefix) Then
                                value = Request.Item(i.module_items.database_column & prefix)
                            Else
                                If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                    value = processDefaultValueHtml(page.module, i.default_value, Session, Form, id)
                                Else

                                    If i.module_items.data_types.name = "Decimal" Then
                                        value = 0
                                    Else
                                        value = DBNull.Value.ToString
                                    End If

                                End If

                            End If
                        End If


                        cmdX.Parameters.AddWithValue("@param_" & count.ToString, value)
                        Helper.SystemLog("CreateModulePageDataAPI", "Param: " & i.module_items.database_column & " = " & value, "Info", Session, db)
                        count = count + 1

                    End If

                Catch ex As Exception

                End Try

            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")

                Try
                    Dim value As String = ""

                    If Request.ContainsKey(i.module_items.database_column & prefix) Then

                        If Request(i.module_items.database_column & prefix) <> "" Then
                            value = Request(i.module_items.database_column & prefix)
                            cmdX.Parameters.AddWithValue("@param_" & count.ToString, value)
                            Helper.SystemLog("CreateModulePageDataAPI", "@param_" & i.module_items.name & ": " & value, "Info", Session, db)
                            count = count + 1
                        End If

                    Else
                        If Not i.default_value Is Nothing And i.default_value <> "" Then

                            If i.module_items.data_types.name = "Big Integer" Then
                                cmdX.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToInt64(processDefaultValueHtml(page.module, i.default_value, Session, Form, id)))
                                count = count + 1
                            ElseIf i.module_items.data_types.name = "Decimal" Then
                                cmdX.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToDecimal(processDefaultValueHtml(page.module, i.default_value, Session, Form, id)))
                                count = count + 1
                            ElseIf i.module_items.data_types.name = "Integer" Then
                                cmdX.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToInt32(processDefaultValueHtml(page.module, i.default_value, Session, Form, id)))
                                count = count + 1
                            ElseIf i.module_items.data_types.name = "Boolean" Then
                                If i.default_value = "0" Then
                                    i.default_value = "False"
                                End If
                                If i.default_value = "1" Then
                                    i.default_value = "True"
                                End If
                                cmdX.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToBoolean(processDefaultValueHtml(page.module, i.default_value, Session, Form, id)))
                                count = count + 1
                            ElseIf i.module_items.data_types.name = "Date" Then
                                cmdX.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToDateTime(processDefaultValueHtml(page.module, i.default_value, Session, Form, id)))
                                count = count + 1
                            Else
                                cmdX.Parameters.AddWithValue("@param_" & count.ToString, processDefaultValueHtml(page.module, i.default_value, Session, Form, id))
                                count = count + 1
                            End If


                        End If
                    End If



                Catch ex As Exception

                End Try


            Next
            If captureMeta Then
                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ID") Then
                        cmdX.Parameters.AddWithValue("@param_created_by", Session("CURRENT_USER_ID").ToString())
                        Helper.SystemLog("CreateModulePageDataAPI", "@param_created_by: " & Session("CURRENT_USER_ID").ToString(), "Info", Session, db)
                    Else
                        If Request.ContainsKey("created_by" & prefix) Then
                            cmdX.Parameters.AddWithValue("@param_created_by", Convert.ToInt32(Request.Item("created_by" & prefix).ToString()))
                            Helper.SystemLog("CreateModulePageDataAPI", "@param_created_by: " & Convert.ToInt32(Request.Item("created_by" & prefix).ToString()), "Info", Session, db)
                        Else
                            cmdX.Parameters.AddWithValue("@param_created_by", DBNull.Value)
                            Helper.SystemLog("CreateModulePageDataAPI", "@param_created_by: NULL VALUE ", "Info", Session, db)
                        End If
                    End If

                    If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then

                        cmdX.Parameters.AddWithValue("@param_entity_id", Session("CURRENT_USER_ENTITY_ID").ToString())
                        Helper.SystemLog("CreateModulePageDataAPI", "@param_entity_id: " & Session("CURRENT_USER_ENTITY_ID").ToString(), "Info", Session, db)
                    End If
                Else
                    If Request.ContainsKey("created_by" & prefix) Then
                        cmdX.Parameters.AddWithValue("@param_created_by", Convert.ToInt32(Request.Item("created_by" & prefix).ToString()))
                        Helper.SystemLog("CreateModulePageDataAPI", "@param_created_by: " & Convert.ToInt32(Request.Item("created_by" & prefix).ToString()), "Info", Session, db)
                    Else
                        cmdX.Parameters.AddWithValue("@param_created_by", DBNull.Value)
                        Helper.SystemLog("CreateModulePageDataAPI", "@param_created_by: NULL VALUE ", "Info", Session, db)
                    End If
                End If






                If BSAB_RegulatGen.Application.SystemSetting.system_mode = 1 Then
                    cmdX.Parameters.AddWithValue("@param_is_sync", 1)
                Else
                    cmdX.Parameters.AddWithValue("@param_is_sync", 0)
                End If




                If Request.ContainsKey("date_created" & prefix) Then
                    cmdX.Parameters.AddWithValue("@param_date_created", Date.Parse(Request.Item("date_created" & prefix)))
                    log("Param: date_created " & " = " & Request.Item("date_created" & prefix))
                End If
                If Request.ContainsKey("updated_by" & prefix) Then
                    cmdX.Parameters.AddWithValue("@param_updated_by", Convert.ToInt32(Request.Item("updated_by" & prefix).ToString()))
                End If
                If Request.ContainsKey("date_updated" & prefix) Then
                    cmdX.Parameters.AddWithValue("@param_date_updated", Date.Parse(Request.Item("date_updated" & prefix)))
                End If


                If HasKey(Request, "child_module" & prefix) Then
                    cmdX.Parameters.AddWithValue("@param_child_module", SafeGetRequestValue(Request, "child_module" & prefix))
                End If

                If HasKey(Request, "child_data" & prefix) Then
                    cmdX.Parameters.AddWithValue("@param_child_data", SafeGetRequestValue(Request, "child_data" & prefix))
                End If



            End If

            Helper.SystemLog("CreateModulePageDataAPI", query, "Info", Session, db)
            Dim identity As Object
            If page.module.unique_type = 2 Then

                identity = Guid.NewGuid()
                cmdX.Parameters.AddWithValue("@param_id", identity)


                connX.Open()
                cmdX.ExecuteScalar()
                connX.Close()
                Helper.SystemLog("CreateModulePageDataAPI", "@param_id: " & identity.ToString(), "Info", Session, db)
            End If
            If page.module.unique_type = 1 Then

                Helper.SystemLog("CreateModulePageDataAPI", "@query: " & query, "Info", Session, db)
                connX.Open()
                identity = cmdX.ExecuteScalar()
                connX.Close()
                Helper.SystemLog("CreateModulePageDataAPI", "@param_id: " & identity.ToString(), "Info", Session, db)
            End If

            ''UPdate Initial Values
            Dim data = DatabaseHelp.GetModuleData(page.module, identity.ToString())
            Dim row = data.Rows
            Dim r As DataRow = row(0)
            For Each i In page.module.module_items.Where(Function(f) Not f.initial_value_expression Is Nothing)
                If i.initial_value_expression <> "" Then
                    Dim v = DatabaseHelp.GetItemInitialValue(i, r, Session, Form)
                End If
            Next

            'If fileList.Count > 0 Then
            '    Dim fileQuery As String = "UPDATE " & page.module.database_table & " SET "
            '    For Each f In fileList
            '        fileQuery = fileQuery & f.Name & " = " & f.Value & ","
            '    Next
            '    fileQuery = fileQuery.Substring(0, fileQuery.Length - 1)
            '    fileQuery = fileQuery & " WHERE id = " & identity.ToString()
            '    Try
            '        Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
            '        Dim cmd As SqlCommand = New SqlCommand(fileQuery, conn)
            '        'log(fileQuery, ReturnID)
            '        conn.Open()
            '        cmd.ExecuteScalar()
            '        conn.Close()
            '    Catch ex As Exception
            '        'log("File Insert: " & ex.Message)
            '        'log("File Insert: " & ex.StackTrace)
            '    End Try

            'End If
            Dim newValues = GetDataByWhere(page.module, " id = '" & identity.ToString() & "'").Rows
            Dim newValue As DataRow = newValues(0)
            If BAU Then
                Try
                    InsertAuditTrail(page, Helper.ConvertDataRowToDictionary(newValue), Session, db)
                Catch ex As Exception
                    Helper.SystemLog("CreateModulePageDataAPI:InsertAuditTrail", ex.Message, "Error", Session, db)
                End Try
                Try
                    InsertWorkflow(page, newValue, Session, db, "Create")
                Catch ex As Exception
                    Helper.SystemLog("CreateModulePageDataAPI:InsertWorkflow", ex.Message, "Error", Session, db)
                End Try
                Try
                    ExecuteInsertTriggersHtml(page, identity.ToString(), Session, Form)
                Catch ex As Exception
                    Helper.SystemLog("CreateModulePageDataAPI:ExecuteInsertTriggersHtml", ex.Message, "Error", Session, db)
                End Try
                Try
                    SystemNotificationHandler(page.module, identity.ToString(), newValue, "INSERT", Session)
                Catch ex As Exception
                    Helper.SystemLog("CreateModulePageDataAPI:SystemNotificationHandler", ex.Message, "Error", Session, db)
                End Try
                Try
                    CustomHandler(page, id, Helper.ConvertDataRowToDictionary(newValue), Helper.ConvertDataRowToDictionary(newValue), Session, False)
                Catch ex As Exception
                    Helper.SystemLog("CreateModulePageDataAPI:CustomHandler", ex.Message, "Error", Session, db)
                End Try

                'Auto Generate Sub Module
                newValues = GetDataByWhere(page.module, " id = '" & identity.ToString() & "'").Rows
                newValue = newValues(0)
                For Each i In page.module.module_items.Where(Function(f) f.control_types.name = "PAYMENT")
                    Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name, "Info", Session)

                    Try
                        If newValue Is Nothing OrElse newValue.Table Is Nothing OrElse Not newValue.Table.Columns.Contains(i.database_column) Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": Column not found: " & i.database_column, "Error", Session)
                            Continue For
                        End If

                        If newValue(i.database_column) Is DBNull.Value OrElse newValue(i.database_column) Is Nothing Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": Value NULL", "Info", Session)
                            Continue For
                        End If

                        Dim amount As Decimal = 0D
                        If Not Decimal.TryParse(newValue(i.database_column).ToString(), amount) Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": Invalid decimal value: " & newValue(i.database_column).ToString(), "Error", Session)
                            Continue For
                        End If

                        If amount <= 0 Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": Value is 0", "Info", Session)
                            Continue For
                        End If

                        Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": Value: " & amount.ToString(), "Info", Session)

                        Dim hasBillFrom As Boolean = False
                        Dim hasBillTo As Boolean = False

                        Try
                            hasBillFrom = Helper.HasBillFromValue(i)
                        Catch ex As Exception
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": HasBillFromValue failed: " & ex.Message, "Error", Session)
                        End Try

                        Try
                            hasBillTo = Helper.HasBillToValue(i)
                        Catch ex As Exception
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": HasBillToValue failed: " & ex.Message, "Error", Session)
                        End Try

                        If Not hasBillFrom OrElse Not hasBillTo Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": No Bill From and/or Bill To configuration", "Info", Session)
                            Continue For
                        End If

                        Dim billFrom As String = ""
                        Dim billTo As String = ""

                        Try
                            billFrom = Convert.ToString(DatabaseHelp.GetItemBillFromValue(i, newValue, Session, Form))
                        Catch ex As Exception
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": GetItemBillFromValue failed: " & ex.Message, "Error", Session)
                            Continue For
                        End Try

                        Try
                            billTo = Convert.ToString(DatabaseHelp.GetItemBillToValue(i, newValue, Session, Form))
                        Catch ex As Exception
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": GetItemBillToValue failed: " & ex.Message, "Error", Session)
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", Session)
                            Continue For
                        End Try

                        If String.IsNullOrWhiteSpace(billFrom) OrElse String.IsNullOrWhiteSpace(billTo) Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", i.name & ": Bill From or Bill To resolved to empty value", "Error", Session)
                            Continue For
                        End If

                        Dim currentEntityId As String = ""
                        If HasKeyObj(Session, "CURRENT_USER_ENTITY_ID") AndAlso SafeGetObject(Session, "CURRENT_USER_ENTITY_ID") IsNot Nothing Then
                            currentEntityId = SafeGetObject(Session, "CURRENT_USER_ENTITY_ID").ToString()
                        End If

                        Dim descAliasValue As String = ""
                        Try
                            If Not String.IsNullOrWhiteSpace(i.module.alias) AndAlso newValue.Table.Columns.Contains(i.module.alias) AndAlso Not newValue(i.module.alias) Is DBNull.Value Then
                                descAliasValue = newValue(i.module.alias).ToString()
                            End If
                        Catch
                        End Try

                        Dim dick As New Dictionary(Of String, String)
                        dick.Add("bill_from", billFrom)
                        dick.Add("bill_to", billTo)
                        dick.Add("reference", "P/" & currentEntityId & "/" & identity.ToString())
                        dick.Add("description", i.name & If(String.IsNullOrWhiteSpace(descAliasValue), "", " (" & descAliasValue & ")"))
                        dick.Add("invoice_date", Date.Now.ToString("dd/MM/yyyy"))
                        dick.Add("unit_amount", amount.ToString())
                        dick.Add("qty", "1")
                        dick.Add("discount", "0")
                        dick.Add("total_amount", amount.ToString())
                        dick.Add("amount_paid", "0")
                        dick.Add("payment_method", "3")
                        dick.Add("amount_outstanding", amount.ToString())
                        dick.Add("invoice_status", "Unpaid")

                        Dim tmodule = db.modules.SingleOrDefault(Function(f) f.slug = "system_invoices")
                        If tmodule Is Nothing Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", "system_invoices module not found", "Error", Session)
                            Continue For
                        End If

                        Dim tpage = tmodule.module_pages.SingleOrDefault(Function(f) f.name = "Add System Invoices")
                        If tpage Is Nothing Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", "Add System Invoices page not found", "Error", Session)
                            Continue For
                        End If

                        tpage.module.data_source = Helper.GetDataSessionConnectionString(Session)

                        Dim invoiceId As String = ""
                        Try
                            invoiceId = Helper.CreateModulePageDataAPI(tpage, "", "", dick, Session, Nothing, Helper.GetSessionConnectionString(Session))
                        Catch ex As Exception
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", "Invoice creation failed: " & ex.Message, "Error", Session)
                            Continue For
                        End Try

                        If String.IsNullOrWhiteSpace(invoiceId) Then
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", "Invoice creation returned empty ID", "Error", Session)
                            Continue For
                        End If

                        Dim paymentObj As New Payment
                        paymentObj.Name = i.name & If(String.IsNullOrWhiteSpace(descAliasValue), "", " (" & descAliasValue & ")")
                        paymentObj.Amount = amount
                        paymentObj.IsConfirmed = False
                        paymentObj.Status = "Pending"
                        paymentObj.TransactionID = invoiceId

                        Dim paymentUpdateQuery = "UPDATE [" & i.module.database_table & "] SET [" & i.database_column & "_details] = @param1 WHERE id = @param2"

                        Using connPayment As New SqlConnection(GetConnectionString(page.module))
                            Using cmdPayment As New SqlCommand(paymentUpdateQuery, connPayment)
                                cmdPayment.Parameters.AddWithValue("@param1", JsonConvert.SerializeObject(paymentObj))
                                cmdPayment.Parameters.AddWithValue("@param2", identity.ToString())
                                connPayment.Open()
                                cmdPayment.ExecuteNonQuery()
                            End Using
                        End Using

                        Try
                            Helper.ExecuteQuery(
                "UPDATE system_invoices SET [child_module] = '" & page.module.id.ToString() &
                "', [child_data] = '" & identity.ToString() &
                "' WHERE id = '" & invoiceId & "'",
                Helper.GetDataSessionConnectionString(Session))
                        Catch ex As Exception
                            Helper.SystemLog("CreateModulePageDataAPI:Payment", "Invoice child link update failed: " & ex.Message, "Error", Session)
                        End Try

                        Helper.SystemLog("CreateModulePageDataAPI", "Generating Invoice: Success", "Info", Session)

                    Catch ex As Exception
                        Helper.SystemLog("CreateModulePageDataAPI:Payment", "Generating Invoice", "Error", Session)
                        Helper.SystemLog("CreateModulePageDataAPI:Payment", ex.Message, "Error", Session)
                        Helper.SystemLog("CreateModulePageDataAPI:Payment", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", Session)
                    End Try
                Next


                For Each i In page.module_page_items.Where(Function(f) f.control_types.name = "SUB-MODULE")
                    Try
                        Dim m As New [module]
                        Try
                            m.parent_module_id = CInt(page.module_id.ToString().ToString)
                            m.name = page.module.name & " - " & GetFieldValue(page.module.database_table, page.module.alias, "id", identity, page.module)
                            m.module_type_id = 4
                            m.slug = "sub_module_" & i.id.ToString() & "_" & identity.ToString
                            m.database_table = m.slug
                            m.is_active = True
                            m.is_show = True
                            m.version = 0
                            m.sort_order = 0
                            Dim subModuleTitleKey As String = i.module_items.module.alias & prefix
                            If HasKey(Request, subModuleTitleKey) Then
                                m.page_title = SafeGetString(Request, subModuleTitleKey)
                            End If
                            db.modules.Add(m)
                            db.SaveChanges()
                        Catch ex As Exception
                            log("Ex Creating module: " & ex.Message)
                        End Try

                        Try
                            Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
                            query = "UPDATE " & page.module.database_table & " SET " & i.module_items.database_column & " = '" & m.id.ToString & "' WHERE id = " & identity.ToString
                            log(query)
                            Dim cmd As SqlCommand = New SqlCommand(query, conn)

                            conn = New SqlConnection(GetConnectionString(page.module))
                            cmd = New SqlCommand(query, conn)
                            conn.Open()
                            cmd.ExecuteNonQuery()
                            conn.Close()
                        Catch ex As Exception
                            log("Ex SQL: " & query)
                        End Try


                        query = "CREATE TABLE [dbo].[" & m.database_table & "]( "

                        If page.module.unique_type = 1 Then
                            query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
                        End If
                        If page.module.unique_type = 2 Then
                            query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
                        End If



                        query = query & "[module] [bigint] NULL,"
                        query = query & "[data] [bigint] NULL,"

                        query = query & "[note] [varchar](MAX) NULL ,"
                        query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
                        query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
                        query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
                        query = query & "[created_by] [bigint] NULL,"
                        query = query & "[date_updated] [datetime] NULL,"
                        query = query & "[updated_by] [bigint] NULL,"
                        query = query & "[date_deleted] [datetime] NULL,"
                        query = query & "[deleted_by] [bigint] NULL"
                        query = query & " ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
                        Try
                            log(query)
                            Dim conn = New SqlConnection(GetConnectionString(page.module))
                            Dim cmd = New SqlCommand(query, conn)
                            conn.Open()
                            cmd.ExecuteNonQuery()
                            conn.Close()
                        Catch ex As Exception
                            log("Ex SQL: " & query)
                        End Try





                    Catch ex As Exception
                        log("Sub module ex: " & ex.Message)
                    End Try


                Next
                Dim subref As List(Of SubReference) = New List(Of SubReference)
                Dim child_module As Integer
                Dim child_data As Integer
                For Each i In page.module_page_items.Where(Function(f) f.is_show)
                    If i.module_items.control_types.name = "MODULE" Then



                        If Not i.module_items.foreign_module_id Is Nothing Then
                            For Each ii In i.module_items.module1.module_items
                                If ii.control_types.name = "SUB-MODULE" Then
                                    'Dim db as New BSABEntities
                                    Dim target_module = GetFieldValue(i.module_items.module1.database_table, ii.slug, "id", GetFieldValue(page.module.database_table, i.module_items.database_column, "id", identity, page.module), page.module)

                                    Dim iid = Guid.Parse(target_module)
                                    Dim tt = db.modules.Single(Function(f) f.id = iid)
                                    'Create Sub Data
                                    query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES(" & page.module.id.ToString() & ", " & identity & ", 0); SELECT SCOPE_IDENTITY();"
                                    log(query)
                                    Dim conn = New SqlConnection(GetConnectionString(page.module))
                                    Dim cmd = New SqlCommand(query, conn)
                                    conn.Open()
                                    Dim iidentity = cmd.ExecuteScalar()
                                    conn.Close()
                                    Dim sr As New SubReference
                                    sr.data = iidentity
                                    sr.module = tt.id.ToString
                                    sr.field = i.id.ToString

                                    child_data = iidentity
                                    child_module = tt.id.ToString
                                    subref.Add(sr)

                                End If
                            Next
                        End If
                    End If

                Next
                If subref.Count <> 0 Then
                    query = "UPDATE " & page.module.database_table & " SET child_module = " & child_module & ", child_data = " & child_data & ", note = '" & JsonConvert.SerializeObject(subref) & "' WHERE id = " & identity
                    log(query)
                    Dim conn = New SqlConnection(GetConnectionString(page.module))
                    Dim cmd = New SqlCommand(query, conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End If
                If HasKey(Request, "parent_module" & prefix) AndAlso
   HasKey(Request, "parent_field" & prefix) AndAlso
   HasKey(Request, "parent_data" & prefix) Then

                    Try
                        Dim iidd = CInt(identity)
                        Dim parentModuleRaw As String = SafeGetString(Request, "parent_module" & prefix)
                        Dim parentFieldRaw As String = SafeGetString(Request, "parent_field" & prefix)
                        Dim parentDataRaw As String = SafeGetString(Request, "parent_data" & prefix)

                        If Not String.IsNullOrWhiteSpace(parentModuleRaw) AndAlso
           Not String.IsNullOrWhiteSpace(parentFieldRaw) AndAlso
           Not String.IsNullOrWhiteSpace(parentDataRaw) Then

                            Dim pmid = Guid.Parse(parentModuleRaw)
                            Dim pm = db.modules.SingleOrDefault(Function(f) f.id = pmid)

                            If pm IsNot Nothing Then
                                ExecuteQuery(
                    "UPDATE [" & pm.database_table & "] SET [" & parentFieldRaw & "] = '" & iidd & "' WHERE id = '" & parentDataRaw & "'",
                    Helper.GetDataSessionConnectionString(Session),
                    Session)
                            Else
                                Helper.SystemLog("CreateModulePageDataAPI:ParentLink", "Parent module not found for id: " & parentModuleRaw, "Error", Session)
                            End If
                        End If
                    Catch ex As Exception
                        Helper.SystemLog("CreateModulePageDataAPI:ParentLink", ex.Message, "Error", Session)
                        Helper.SystemLog("CreateModulePageDataAPI:ParentLink", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", Session)
                    End Try
                End If

                ''CustomHandler(page, identity.ToString(), False)
                If IsClassify Then
                    Dim classify As New Dictionary(Of String, String)
                    classify.Add("classification_", "1")
                    classify.Add("clearance_level_", "1")

                    Try
                        Dim classifyPage = page.module.module_pages.FirstOrDefault(Function(f) f.page_type_id = 2)
                        If classifyPage IsNot Nothing Then
                            UpdateModulePageDataAPI(classifyPage, identity.ToString(), "", classify, Session, Helper.GetDataSessionConnectionString(Session))
                        Else
                            Helper.SystemLog("UpdateModulePageDataAPI:Classications", "Classification page not found", "Error", Session)
                        End If
                    Catch ex As Exception
                        Helper.SystemLog("UpdateModulePageDataAPI:Classications", ex.Message, "Error", Session)
                        Helper.SystemLog("UpdateModulePageDataAPI:Classications", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", Session)
                    End Try
                End If

            End If


            ReturnID = identity.ToString()
        Catch ex As Exception
            ReturnID = ex.Message & "<br/>" & ex.StackTrace
            Helper.SystemLog("CreateModulePageDataAPI:Exception", ex.Message, "Error", Session)
            Helper.SystemLog("CreateModulePageDataAPI:Exception", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", Session)
        End Try
        Return ReturnID
    End Function

    Public Shared Function GetFilePath(ByVal file As file) As String
        Dim path = System.Web.Hosting.HostingEnvironment.MapPath("~/files/" & file.module.ToString() & "-" & file.id.ToString() & "." & file.filename.Substring(file.filename.LastIndexOf(".")))

        If Not IO.Directory.Exists(System.Web.Hosting.HostingEnvironment.MapPath("~/files/")) Then
            IO.Directory.CreateDirectory(System.Web.Hosting.HostingEnvironment.MapPath("~/files/"))

        End If
        If Not IO.File.Exists(path) Then
            System.IO.File.WriteAllBytes(path, file.content)

        End If
        Return path
    End Function
    Public Shared Function GetColumnLabel(ByVal text As String) As String

        text = text.Replace("_", " ")
        text = Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(text)


        Return text
    End Function
    Private Shared Function SafeGetString(dict As Dictionary(Of String, String), key As String, Optional defaultValue As String = "") As String
        Try
            If dict IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(key) AndAlso dict.ContainsKey(key) Then
                If dict(key) IsNot Nothing Then
                    Return dict(key).ToString()
                End If
            End If
        Catch
        End Try
        Return defaultValue
    End Function

    Private Shared Function SafeGetObject(dict As Dictionary(Of String, Object), key As String, Optional defaultValue As Object = Nothing) As Object
        Try
            If dict IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(key) AndAlso dict.ContainsKey(key) Then
                Return dict(key)
            End If
        Catch
        End Try
        Return defaultValue
    End Function

    Private Shared Function HasKey(dict As Dictionary(Of String, String), key As String) As Boolean
        Try
            Return dict IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(key) AndAlso dict.ContainsKey(key)
        Catch
            Return False
        End Try
    End Function

    Private Shared Function HasKeyObj(dict As Dictionary(Of String, Object), key As String) As Boolean
        Try
            Return dict IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(key) AndAlso dict.ContainsKey(key)
        Catch
            Return False
        End Try
    End Function

    Private Shared Function SafeGetRequestValue(dict As Dictionary(Of String, String), key As String) As Object
        Dim value As String = SafeGetString(dict, key, "")
        If String.IsNullOrWhiteSpace(value) Then
            Return DBNull.Value
        End If
        Return value
    End Function
    Public Shared Function CreateModulePageDataPost(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As String

        Dim ReturnID As String = "hello"
        Try
            Dim query As String = ""
            query = query & "INSERT INTO  [" & page.module.database_table & "] ("

            If page.module.unique_type = 2 Then
                query = query & "[id],"
            End If

            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)

                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    query = query & "[" & i.module_items.database_column & "],"
                End If

            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    query = query & "[" & i.module_items.database_column & "],"
                Else
                    If Not i.default_value Is Nothing And i.default_value <> "" Then
                        query = query & "[" & i.module_items.database_column & "],"
                    End If
                End If
            Next


            If page.module.module_type_id <> 1 Then


                query = query & "[created_by],"
                query = query & "[is_sync],"


                If Request.ContainsKey("date_created" & prefix) Then
                    query = query & "[date_created],"
                End If
                If Request.ContainsKey("updated_by" & prefix) Then
                    query = query & "[updated_by],"
                End If
                If Request.ContainsKey("date_updated" & prefix) Then
                    query = query & "[date_updated],"
                End If


            End If

            'query = query & "[date_created],"


            query = query & ") "
            query = query.Replace(",) ", ") ")
            query = query & "VALUES("
            If page.module.unique_type = 2 Then
                query = query & "@param_id,"
            End If
            Dim count = 1
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)

                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    query = query & "@param_" & count.ToString & ","
                    count = count + 1
                End If

            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    query = query & "@param_" & count.ToString & ","
                    count = count + 1
                Else
                    If Not i.default_value Is Nothing And i.default_value <> "" Then
                        query = query & "@param_" & count.ToString & ","
                        count = count + 1
                    End If
                End If

            Next
            If page.module.module_type_id <> 1 Then

                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ID") Then
                        query = query & "@param_created_by,"
                    Else
                        query = query & "@param_created_by,"
                    End If
                Else
                    query = query & "@param_created_by,"
                End If
                query = query & "@param_is_sync,"
                If Request.ContainsKey("date_created" & prefix) Then
                    query = query & "@param_date_created,"
                End If
                If Request.ContainsKey("updated_by" & prefix) Then
                    query = query & "@param_updated_by,"
                End If
                If Request.ContainsKey("date_updated" & prefix) Then
                    query = query & "@param_date_updated,"
                End If


            End If

            'query = query & "@param_date_created,"
            query = query & ") "
            query = query.Replace(",) ", "); SELECT SCOPE_IDENTITY(); ")
            Dim conn As New SqlConnection(GetConnectionString(page.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            Dim db As New BSABEntities
            count = 1
            Dim fileList As New List(Of FormValue)
            For Each i In page.module_page_items.Where(Function(f) f.is_show)

                If Request.ContainsKey(i.module_items.database_column) Then
                    Dim value As String = ""

                    If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
                        'Dim files = Request.Files
                        'Dim file = Request.Files(i.module_items.database_column & prefix)
                        'If Not file Is Nothing Then
                        '    value = Request.Files(i.module_items.database_column & prefix).InputStream.ReadByte
                        '    Dim b As Byte()
                        '    Using binaryReader As New BinaryReader(file.InputStream)
                        '        b = binaryReader.ReadBytes(binaryReader.BaseStream.Length)
                        '        binaryReader.Close()
                        '    End Using
                        '    Dim fileData As New List(Of FormValue)
                        '    fileData.Add(New FormValue("module", page.module_id.ToString()))
                        '    fileData.Add(New FormValue("data", id))
                        '    fileData.Add(New FormValue("filename", Request.Files(i.module_items.database_column & prefix).FileName))
                        '    fileData.Add(New FormValue("content_type", Request.Files(i.module_items.database_column & prefix).ContentType))
                        '    fileData.Add(New FormValue("content_length", Request.Files(i.module_items.database_column & prefix).ContentType))
                        '    fileData.Add(New FormValue("content", b))
                        '    value = InsertModuleData(db.modules.Single(Function(f) f.id = 10025), fileData)
                        '    fileList.Add(New FormValue(i.module_items.database_column, value))
                        '    'Try
                        '    '    Dim f As New file
                        '    '    f.content = b
                        '    '    f.content_type = file.ContentType
                        '    '    f.filename = file.FileName
                        '    '    f.module = page.module_id.ToString()
                        '    '    f.data = id
                        '    '    db.files.Add(f)
                        '    '    db.SaveChanges()
                        '    'Catch ex As Exception

                        '    'End Try


                        'End If

                    ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                        'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                        '    value = value & ii.ToString & ","
                        'Next
                        If Request.ContainsKey(i.module_items.database_column & prefix & "[]") Then
                            value = Request.Item(i.module_items.database_column & prefix & "[]").ToString
                        Else
                            value = ""
                        End If

                    ElseIf i.control_types.name = "DOCUMENT" Then
                        value = i.default_value

                    ElseIf i.control_types.name = "CHECKBOX" Then
                        If Request.ContainsKey(i.module_items.database_column & prefix & "") Then
                            value = 1
                        Else
                            value = 0
                        End If
                        'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                        '    value = value & ii.ToString & ","
                        'Next

                    ElseIf i.control_types.name = "DROPDOWN" Or i.control_types.name = "MODULE" Then

                        If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            value = Request.Item(i.module_items.database_column & prefix)
                        Else
                            If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                value = processDefaultValueHtml(i.default_value, Session)
                            Else
                                value = DBNull.Value.ToString
                            End If

                        End If
                    ElseIf i.control_types.name = "DATE" Then

                        If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            value = Date.Parse(Request.Item(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd")
                        Else
                            If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                value = processDefaultValueHtml(i.default_value, Session)
                            Else
                                value = DBNull.Value.ToString
                            End If

                        End If
                    ElseIf i.control_types.name = "DATETIME" Then

                        If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            value = Date.Parse(Request.Item(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd hh:mm:ss")
                        Else
                            If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                value = processDefaultValueHtml(i.default_value, Session)
                            Else
                                value = DBNull.Value.ToString
                            End If

                        End If
                    ElseIf i.control_types.name = "DECIMAL" Then
                        log("Decimal: ")
                        If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                            value = Request.Item(i.module_items.database_column & prefix)
                            log("Decimal has value: ")
                        Else
                            log("Decimal has NO value: ")
                            If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                value = processDefaultValueHtml(i.default_value, Session)
                                log("Decimal value: Default")
                            Else
                                value = 0
                                log("Decimal value: Set to 0")
                            End If

                        End If
                        log("Decimal value: " & value)
                    Else

                        If Request.ContainsKey(i.module_items.database_column & prefix) Then
                            value = Request.Item(i.module_items.database_column & prefix)
                        Else
                            If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                                value = processDefaultValueHtml(i.default_value, Session)
                            Else

                                If i.module_items.data_types.name = "Decimal" Then
                                    value = 0
                                Else
                                    value = DBNull.Value.ToString
                                End If

                            End If

                        End If
                    End If


                    cmd.Parameters.AddWithValue("@param_" & count.ToString, value)
                    log("Param: " & i.module_items.database_column & " = " & value)
                    count = count + 1
                End If


            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


                Dim value As String = ""

                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    cmd.Parameters.AddWithValue("@param_" & count.ToString, value)
                    count = count + 1
                Else
                    If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                        cmd.Parameters.AddWithValue("@param_" & count.ToString, processDefaultValueHtml(i.default_value, Session))
                        count = count + 1
                    End If
                End If



            Next
            If page.module.module_type_id <> 1 Then
                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ID") Then
                        cmd.Parameters.AddWithValue("@param_created_by", Session("CURRENT_USER_ID").ToString())
                    Else
                        If Request.ContainsKey("created_by" & prefix) Then
                            cmd.Parameters.AddWithValue("@param_created_by", Convert.ToInt32(Request.Item("created_by" & prefix).ToString()))
                        Else
                            cmd.Parameters.AddWithValue("@param_created_by", DBNull.Value)
                        End If
                    End If
                Else
                    If Request.ContainsKey("created_by" & prefix) Then
                        cmd.Parameters.AddWithValue("@param_created_by", Convert.ToInt32(Request.Item("created_by" & prefix).ToString()))
                    Else
                        cmd.Parameters.AddWithValue("@param_created_by", DBNull.Value)
                    End If
                End If






                If BSAB_RegulatGen.Application.SystemSetting.system_mode = 1 Then
                    cmd.Parameters.AddWithValue("@param_is_sync", 1)
                Else
                    cmd.Parameters.AddWithValue("@param_is_sync", 0)
                End If




                If Request.ContainsKey("date_created" & prefix) Then
                    cmd.Parameters.AddWithValue("@param_date_created", Date.Parse(Request.Item("date_created" & prefix)))
                    log("Param: date_created " & " = " & Request.Item("date_created" & prefix))
                End If
                If Request.ContainsKey("updated_by" & prefix) Then
                    cmd.Parameters.AddWithValue("@param_updated_by", Convert.ToInt32(Request.Item("updated_by" & prefix).ToString()))
                End If
                If Request.ContainsKey("date_updated" & prefix) Then
                    cmd.Parameters.AddWithValue("@param_date_updated", Date.Parse(Request.Item("date_updated" & prefix)))
                End If





            End If

            Dim identity As Object
            Try
                If page.module.unique_type = 2 Then
                    identity = Guid.NewGuid()
                    cmd.Parameters.AddWithValue("@param_id", identity)

                    log(query)
                    conn.Open()
                    cmd.ExecuteScalar()
                    conn.Close()
                End If
                If page.module.unique_type = 1 Then

                    log(query)
                    conn.Open()
                    identity = cmd.ExecuteScalar()
                    conn.Close()
                End If

                If fileList.Count > 0 Then
                    Dim fileQuery As String = "UPDATE " & page.module.database_table & " SET "
                    For Each f In fileList
                        fileQuery = fileQuery & f.Name & " = " & f.Value & ","
                    Next
                    fileQuery = fileQuery.Substring(0, fileQuery.Length - 1)
                    fileQuery = fileQuery & " WHERE id = " & identity
                    Try
                        log(fileQuery, ReturnID)
                        conn.Open()
                        cmd.ExecuteScalar()
                        conn.Close()
                    Catch ex As Exception
                        log("File Insert: " & ex.Message)
                        log("File Insert: " & ex.StackTrace)
                    End Try

                End If


                ExecuteInsertTriggersHtml(page, identity.ToString(), Session, Form)

                EmailSend(page.module, identity.ToString(), "INSERT", Session)
                'Auto Generate Sub Module
                For Each i In page.module_page_items.Where(Function(f) f.control_types.name = "SUB-MODULE")
                    Try
                        Dim m As New [module]
                        Try
                            m.parent_module_id = CInt(page.module_id.ToString().ToString)
                            m.name = page.module.name & " - " & GetFieldValue(page.module.database_table, page.module.alias, "id", identity, page.module)
                            m.module_type_id = 4
                            m.slug = "sub_module_" & i.id.ToString() & "_" & identity.ToString
                            m.database_table = m.slug
                            m.is_active = True
                            m.is_show = True
                            m.version = 0
                            m.sort_order = 0
                            If Not Request.Item(i.module_items.module.alias & prefix) Is Nothing Then
                                m.page_title = Request.Item(i.module_items.module.alias & prefix)

                            End If
                            db.modules.Add(m)
                            db.SaveChanges()
                        Catch ex As Exception
                            log("Ex Creating module: " & ex.Message)
                        End Try

                        Try
                            query = "UPDATE " & page.module.database_table & " SET " & i.module_items.database_column & " = '" & m.id.ToString & "' WHERE id = " & identity.ToString
                            log(query)
                            conn = New SqlConnection(GetConnectionString(page.module))
                            cmd = New SqlCommand(query, conn)
                            conn.Open()
                            cmd.ExecuteNonQuery()
                            conn.Close()
                        Catch ex As Exception
                            log("Ex SQL: " & query)
                        End Try


                        query = "CREATE TABLE [dbo].[" & m.database_table & "]( "

                        If page.module.unique_type = 1 Then
                            query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
                        End If
                        If page.module.unique_type = 2 Then
                            query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
                        End If



                        query = query & "[module] [bigint] NULL,"
                        query = query & "[data] [bigint] NULL,"

                        query = query & "[note] [varchar](MAX) NULL ,"
                        query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
                        query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
                        query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
                        query = query & "[created_by] [bigint] NULL,"
                        query = query & "[date_updated] [datetime] NULL,"
                        query = query & "[updated_by] [bigint] NULL,"
                        query = query & "[date_deleted] [datetime] NULL,"
                        query = query & "[deleted_by] [bigint] NULL"
                        query = query & " ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
                        Try
                            log(query)
                            conn = New SqlConnection(GetConnectionString(page.module))
                            cmd = New SqlCommand(query, conn)
                            conn.Open()
                            cmd.ExecuteNonQuery()
                            conn.Close()
                        Catch ex As Exception
                            log("Ex SQL: " & query)
                        End Try





                    Catch ex As Exception
                        log("Sub module ex: " & ex.Message)
                    End Try


                Next
                Dim subref As List(Of SubReference) = New List(Of SubReference)
                Dim child_module As Integer
                Dim child_data As Integer
                For Each i In page.module_page_items.Where(Function(f) f.is_show)
                    If i.module_items.control_types.name = "MODULE" Then



                        If Not i.module_items.foreign_module_id Is Nothing Then
                            For Each ii In i.module_items.module1.module_items
                                If ii.control_types.name = "SUB-MODULE" Then
                                    'Dim db as New BSABEntities
                                    Dim target_module = GetFieldValue(i.module_items.module1.database_table, ii.slug, "id", GetFieldValue(page.module.database_table, i.module_items.database_column, "id", identity, page.module), page.module)

                                    Dim iid = Guid.Parse(target_module)
                                    Dim tt = db.modules.Single(Function(f) f.id = iid)
                                    'Create Sub Data
                                    query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES(" & page.module.id.ToString() & ", " & identity & ", 0); SELECT SCOPE_IDENTITY();"
                                    log(query)
                                    conn = New SqlConnection(GetConnectionString(page.module))
                                    cmd = New SqlCommand(query, conn)
                                    conn.Open()
                                    Dim iidentity = cmd.ExecuteScalar()
                                    conn.Close()
                                    Dim sr As New SubReference
                                    sr.data = iidentity
                                    sr.module = tt.id.ToString
                                    sr.field = i.id.ToString

                                    child_data = iidentity
                                    child_module = tt.id.ToString
                                    subref.Add(sr)

                                End If
                            Next
                        End If
                    End If

                Next
                If subref.Count <> 0 Then
                    query = "UPDATE " & page.module.database_table & " SET child_module = " & child_module & ", child_data = " & child_data & ", note = '" & JsonConvert.SerializeObject(subref) & "' WHERE id = " & identity
                    log(query)
                    conn = New SqlConnection(GetConnectionString(page.module))
                    cmd = New SqlCommand(query, conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                End If
                ReturnID = identity.ToString()
            Catch ex As Exception
                ReturnID = ex.Message
            End Try
        Catch ex As Exception
            ReturnID = ex.Message
            log(ex.ToString)
        End Try

        Return ReturnID
    End Function




    Public Shared Function IsSyncReady() As Boolean
        If Helper.CheckForInternetConnection And BSAB_RegulatGen.Application.SystemSetting.system_mode = 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function CheckForInternetConnection() As Boolean
        Try
            Using client = New WebClient()
                Using stream = client.OpenRead(BSAB_RegulatGen.Application.SystemSetting.online_system_url)
                    Return True
                End Using
            End Using
        Catch
            Return False
        End Try
        'Return True
    End Function


    Public Shared Sub EmailSend(ByVal m As [module], ByVal id As String, ByVal trigger As String, ByVal Session As Dictionary(Of String, Object))
        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Helper.log(" Parsing Email - " & m.name, True)
        Dim email_template = db.email_templates.Where(Function(f) f.module = m.id And f.action_trigger = trigger And f.is_deleted = False)
        Dim base_template = GetAppSetting("EMAIL_TEMPLATE")
        Try
            For Each e In email_template
                Helper.log(" Parsing Email Template- " & e.name, True)
                Dim template = e.email_content
                Dim subject = e.email_subject
                Dim sms = e.sms_content

                template = ParseModuleEmail(m, id, template)
                subject = ParseModuleEmail(m, id, subject)
                sms = ParseModuleEmail(m, id, sms)


                Dim row = GetDataByWhereA(m, "id = '" & id & "'")

                For Each r In row.Rows
                    Try
                        If Not IsDBNull(r("module") And Not IsDBNull(r("data"))) Then
                            Try
                                Dim parent_module_id = Guid.Parse(r("module"))
                                Dim parent_module = db.modules.Single(Function(f) f.id = parent_module_id)
                                Helper.log(" -- Parsing Parent" & parent_module.name, True)


                                template = ParseModuleEmail(parent_module, r("data").ToString, template)
                                subject = ParseModuleEmail(parent_module, r("data").ToString, subject)
                                sms = ParseModuleEmail(parent_module, r("data").ToString, sms)


                            Catch ex As Exception
                                Helper.log(ex.Message, True)
                            End Try
                        End If
                    Catch ex As Exception

                    End Try
                    Try
                        If Not IsDBNull(r("child_module") And Not IsDBNull(r("child_data"))) Then
                            Try
                                Dim parent_module_id = Guid.Parse(r("child_module"))
                                Dim parent_module = db.modules.Single(Function(f) f.id = parent_module_id)
                                Helper.log(" -- Parsing Parent" & parent_module.name, True)


                                template = ParseModuleEmail(parent_module, r("child_data").ToString, template)
                                subject = ParseModuleEmail(parent_module, r("child_data").ToString, subject)
                                sms = ParseModuleEmail(parent_module, r("child_data").ToString, sms)


                            Catch ex As Exception
                                Helper.log(ex.Message, True)
                            End Try
                        End If
                    Catch ex As Exception

                    End Try


                Next

                'If Not e.sms_content Is Nothing Or e.sms_content <> "" Then
                '    sms = parseEmail(r2(0), m, sms)
                'End If



                'subject = parseEmail(r2(0), m, subject)
                'If Not e.sms_content Is Nothing Or e.sms_content <> "" Then
                '    sms = parseEmail(r2(0), m, sms)
                'End If


                'Dim condition = ParseQuery(m, rr2, e.condition)
                'For Each i In m.module_items.Where(Function(f) f.foreign_module_id > 0 And f.control_types.name = "MODULE")
                '    Dim row = GetDataByWhere2(db.modules.Single(Function(f) f.id = i.foreign_module_id), m.database_table & ".id = " & rr2(i.module.database_table & "_" & i.database_column))
                '    template = parseEmail(row(0), db.modules.Single(Function(f) f.id = i.foreign_module_id), template)
                '    subject = parseEmail(row(0), db.modules.Single(Function(f) f.id = i.foreign_module_id), subject)
                '    If Not e.sms_content Is Nothing Or e.sms_content <> "" Then
                '        sms = parseEmail(row(0), db.modules.Single(Function(f) f.id = i.foreign_module_id), sms)
                '    End If
                'Next

                Dim rr2 = row(0)

                Dim condition = ParseQuery(m, rr2, e.condition)

                Dim send As Boolean = False
                send = Evaluate(condition)

                If Not send Then
                    send = EvaluateSQL(condition, m)
                End If

                If send Then
                    log("Email Test: " & template)
                    log("Email Template: " & template)
                    base_template = base_template.Replace("[email_template]", template)
                    'SEND Email


                    Dim sendToField = db.module_items.Single(Function(f) f.id = e.email_recipient)
                    Dim recipient = GetFieldValue(m.database_table, sendToField.database_column, "id", id.ToString, m)
                    Try
                        Dim sendTo As New List(Of String)
                        If Not recipient Is Nothing And recipient.Contains("@") Then
                            sendTo.Add(recipient)
                        Else

                            If sendToField.control_types.name = "DROPDOWN" Then
                                Dim ff = CInt(recipient)
                                Dim recipient_field = m.module_items.Single(Function(f) f.id = e.email_recipient)

                                If Not recipient_field.foreign_module_id Is Nothing Then
                                    Try
                                        Dim user = db.users.Single(Function(f) f.id = ff)
                                        sendTo.Add(user.email_address)

                                    Catch ex As Exception

                                    End Try

                                End If
                            ElseIf sendToField.control_types.name = "MULTIPLE-DROPDOWN" Then
                                log("Email Setup: MULTIPLE-DROPDOWN", True)
                                For Each r In recipient.Split(",")
                                    log("Email Setup: Recipient Value: " & r, True)
                                    Dim ff = CInt(r)
                                    Dim recipient_field = m.module_items.Single(Function(f) f.id = e.email_recipient)

                                    If Not recipient_field.foreign_module_id Is Nothing Then
                                        Try
                                            Dim user = db.users.Single(Function(f) f.id = ff)
                                            sendTo.Add(user.email_address)
                                            log("Email Setup: Recipient Email: " & user.email_address, True)
                                        Catch ex As Exception

                                        End Try

                                    End If
                                Next
                            End If


                        End If
                        Dim emailMsg As New MailMessage(GetAppSetting("EMAIL_FROM"), "", subject, template)
                        ''Dim emailMsg As New MailMessage()

                        For Each t In sendTo
                            log("Email Setup: Adding Recipient Email: " & t, True)
                            emailMsg.To.Add(t)
                        Next




                        emailMsg.IsBodyHtml = True
                        ''emailMsg.From(New MailAddress(GetAppSetting("EMAIL_FROM"), "NAMFISA Business Suite"))


                        Dim smtpclnt As New SmtpClient(GetAppSetting("EMAIL_HOST"), GetAppSetting("EMAIL_PORT"))
                        ''smtpclnt.Credentials = New Net.NetworkCredential(GetAppSetting("EMAIL_USERNAME"), GetAppSetting("EMAIL_PASSWORD"))
                        smtpclnt.EnableSsl = False
                        smtpclnt.UseDefaultCredentials = False

                        Try
                            smtpclnt.Send(emailMsg)
                            log("Email Successfull: " & template, True)
                        Catch ex As SmtpException
                            log("Email Exp 1: " & ex.Message, True)
                        End Try
                    Catch ex As Exception
                        log("Email Exp 2: " & ex.Message, True)
                    End Try

                End If



                If e.send_sms Then
                    'SEND SMS
                    Dim sms_recipient = GetFieldValue(m.database_table, db.module_items.Single(Function(f) f.id = e.sms_recipient).database_column, "id", id.ToString, m)

                    Dim sms_url = GetAppSetting("SMS_URL")
                    sms_url = sms_url.Replace("[number]", sms_recipient)
                    sms_url = sms_url.Replace("[message]", HttpUtility.UrlEncode(sms))
                    Try
                        Dim client As New HttpClient()
                        Dim request As New HttpRequestMessage() With
                            {
                                 .RequestUri = New Uri(sms_url),
                                 .Method = HttpMethod.Get
                            }

                        'request.Headers.Add("X-Auth-Token", "eyJhbGciOiJIUzI1NiJ9.eyJleHAiOjE0NTc3NTQ1")

                        Dim result = client.SendAsync(request).Result
                        log("SMS Send: " & sms_url, True)
                    Catch ex As Exception
                        log("SMS Send Ex: " & ex.Message, True)
                    End Try
                End If





            Next
        Catch ex As Exception
            log("Email Exp: " & ex.Message, True)
            log("Email Exp: " & ex.StackTrace, True)
        End Try



    End Sub

    Public Shared Sub SystemNotificationHandler(ByVal m As [module], ByVal id As String, ByVal dataRow As DataRow, ByVal trigger As String, ByVal Session As Dictionary(Of String, Object))
        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Helper.SystemLog("SystemNotificationHandler", m.name & " system notification initiation...", "Info", Session)
        Dim system_notifications = DatabaseHelp.GetQueryDatatable("SELECT * FROM system_notifications WHERE module = '" & m.id.ToString() & "' AND is_active = 1 AND is_deleted = 0 AND [trigger] = '" & trigger & "' AND entity_id = '" & Session("CURRENT_USER_ENTITY_ID").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
        Helper.SystemLog("SystemNotificationHandler", m.name & " system notification found: " & system_notifications.Rows.Count, "Info", Session)
        If Not system_notifications Is Nothing Then
            For Each s In system_notifications.Rows
                Helper.SystemLog("SystemNotificationHandler", m.name & " - Notification Found: " & s("name").ToString(), "Info", Session)
                Dim condition As String = String.Empty
                condition = s("condition_expression").ToString()
                Dim type = s("notification_type").ToString()
                condition = Helper.ParseQueryHtml(m, dataRow, condition, Session, Nothing)
                Dim execute As Boolean = Helper.ExecuteModuleCondition(m, condition, dataRow, Session)

                If execute Then
                    Helper.SystemLog("SystemNotificationHandler", m.name & " - Condition passed: " & s("name").ToString(), "Info", Session)
                    Dim dataExpression = s("data_expression").ToString()
                    Dim notificationData As DataTable
                    Dim content As String = s("content").ToString()
                    Dim subject As String = s("subject").ToString()
                    If dataExpression <> "" Then
                        notificationData = DatabaseHelp.GetQueryDatatable(Helper.ParseQueryHtml(m, dataRow, s("data_expression").ToString(), Session, Nothing), Helper.GetDataSessionConnectionString(Session), Session)
                        For Each n In notificationData.Rows
                            content = Helper.ParseContentHtml(n, content, Session)
                            subject = Helper.ParseContentHtml(n, subject, Session)
                        Next
                    Else
                        content = Helper.ParseContentHtml(dataRow, content, Session)
                        subject = Helper.ParseContentHtml(dataRow, subject, Session)
                    End If

                    Dim toList As New List(Of String)
                    Dim ccList As New List(Of String)

                    Dim toExpression = s("notification_to_expression").ToString()
                    Dim ccExpression = s("notification_cc_expression").ToString()

                    If toExpression <> "" Then
                        Dim notificationToData = DatabaseHelp.GetQueryDatatable(Helper.ParseQueryHtml(m, dataRow, toExpression, Session, Nothing), Helper.GetDataSessionConnectionString(Session), Session)
                        For Each nt In notificationToData.Rows
                            toList.Add(nt(0).ToString())
                        Next

                    End If
                    If ccExpression <> "" Then
                        Dim notificationToData = DatabaseHelp.GetQueryDatatable(Helper.ParseQueryHtml(m, dataRow, ccExpression, Session, Nothing), Helper.GetDataSessionConnectionString(Session), Session)
                        For Each nt In notificationToData.Rows
                            ccList.Add(nt(0).ToString())
                        Next

                    End If



                    If type = "Email" Then
                        Helper.SystemLog("SystemNotificationHandler:Email", "Notification Type:Email", "Info", Session)
                        For Each t In toList
                            Helper.SystemLog("SystemNotificationHandler:Email", t, "Info", Session)
                            Dim send = SendEmail(t, subject, content, Session)
                            If send Then
                                Helper.SystemLog("SystemNotificationHandler:Email", "Sent to " + t, "Info", Session)
                            Else
                                Helper.SystemLog("SystemNotificationHandler:Email", "Not sent to " + t, "Info", Session)
                            End If
                        Next
                    End If
                    If type = "SMS" Then

                    End If
                    If type = "In-App" Then

                    End If
                End If
            Next
        End If



    End Sub

    Public Shared Function SendEmail(ByVal toEmail As String, ByVal subject As String, ByVal body As String, ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim success As Boolean = False
        Helper.SystemLog("SendEmail", "Attempting email sending...", "Info", Session)
        Try
            Dim emailMsg As New MailMessage()
            emailMsg.From = New MailAddress(getSystemSetting("smtp_from_email_address", Session), getSystemSetting("smtp_from_name", Session))
            emailMsg.To.Add(New MailAddress(toEmail))
            emailMsg.Subject = subject
            Dim template = getSystemSetting("email_template", Session).Replace("[CONTENT]", body)
            If template = "" Then
                template = body
            End If
            emailMsg.Body = template
            emailMsg.IsBodyHtml = True


            Dim smtpclnt As New SmtpClient(getSystemSetting("smtp_host", Session), Convert.ToInt32(getSystemSetting("smtp_port", Session)))
            smtpclnt.UseDefaultCredentials = False
            smtpclnt.Credentials = New Net.NetworkCredential(getSystemSetting("smtp_username", Session), getSystemSetting("smtp_password", Session))

            smtpclnt.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpclnt.DeliveryFormat = SmtpDeliveryFormat.International

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
            smtpclnt.EnableSsl = False
            Helper.SystemLog("SendEmail", "Initiating email sending...", "Info", Session)
            'smtpclnt.SendMailAsync(emailMsg)
            ''smtpclnt.SendAsync(emailMsg, Nothing)
            smtpclnt.Send(emailMsg)

            success = True
            Helper.SystemLog("SendEmail", "Sent Okay", "Info", Session)
        Catch ex As SmtpException
            Helper.SystemLog("SendEmail", ex.Message, "Error", Session)
            success = False
        End Try
        Return success
    End Function


    Public Shared Function getSystemSetting(ByVal name As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim value = ""
        'Dim settings = BSAB_RegulatGen.DatabaseHelp.GetQueryDatatable("SELECT TOP 1 * FROM system_setting", Helper.GetDataSessionConnectionString(Session), Session).Rows
        'Dim row = settings(0)
        'value = row(name).ToString()
        If Session.ContainsKey("SYSTEM_SETTING_" & name.ToUpper()) Then
            value = Session("SYSTEM_SETTING_" & name.ToUpper())
        End If
        Helper.SystemLog("getSystemSetting", name & ":" & value, "Info", Session)
        Return value
    End Function




    Public Shared Function GetConnectionString() As String
        Return ConfigurationManager.AppSettings("DB")
    End Function


    Public Shared Function EvaluateSQL(ByVal query As String, ByVal m As [module]) As Boolean
        Dim evaluated As Boolean = False
        Try
            For Each r In Helper.GetDataByWhere(query, m).Rows
                evaluated = True
            Next
        Catch ex As Exception

        End Try


        Return evaluated
    End Function
    Public Shared Function GetAppSetting(ByVal name As String) As String
        Dim value As String = ""
        Dim conn As New SqlConnection(GetConnectionString(Nothing))
        conn.Open()
        Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT app_value FROM system_application_settings WHERE name = '" & name & "'", conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        For Each row As DataRow In dt.Rows
            Dim v = row("app_value")
            If Not IsDBNull(v) Then
                value = v
            End If

        Next row

        conn.Close()

        Return value
    End Function

    Public Shared Function GetUser(ByVal id As String) As DataRow
        Try
            Dim conn As New SqlConnection(GetConnectionString(Nothing))
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT * FROM users WHERE id = '" & id & "'", conn)
            Dim r As DataRow
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                r = row

            Next row

            conn.Close()

            Return r
        Catch ex As Exception
            Return Nothing
        End Try

    End Function
    Public Shared Function GetUser(ByVal id As String, ByVal Session As Dictionary(Of String, Object)) As DataRow
        Try
            Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT * FROM users WHERE id = '" & id & "'", conn)
            Dim r As DataRow
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                r = row

            Next row

            conn.Close()

            Return r
        Catch ex As Exception
            Return Nothing
        End Try

    End Function

    Public Shared Function Evaluate(ByVal condtition As String) As Boolean
        Dim evaluated As Boolean = False

        If condtition.Contains("=") Then

        End If
        Try
            Dim exc = condtition.Split("=")
            If exc(0) = exc(1) Then
                evaluated = True
            End If
        Catch ex As Exception

        End Try




        Return evaluated
    End Function

    Public Shared Function ParseTemplate(ByVal data As DataRow, ByVal template As String, Optional m As [module] = Nothing) As String
        Helper.log("Parse Template: Table - " & data.Table.TableName)
        Try
            For Each c In data.Table.Columns

                If c.ToString.EndsWith("_IMAGE") Then
                    Helper.log("Parse Template: Column IMAGE -" & c.ToString)


                    If Not IsDBNull(c) Then
                        Helper.log("Value = " & data(c.ToString))


                        Dim actual = c.ToString.Replace("_IMAGE", "")
                        If template.Contains("[" & actual & "]") Then
                            Try
                                Dim id As Integer = CInt(data(c.ToString))

                                Dim db As New BSABEntities

                                Dim image_file = db.files.Single(Function(f) f.id = id)

                                Dim base64 = Convert.ToBase64String(image_file.content)
                                Helper.log("Base: " & base64)
                                template = template.Replace("[" & actual & "]", "<img width='100%' height='100%' src='data:image/png;base64," & base64 & "' />")
                                db.Database.Connection.Close()

                            Catch ex As Exception
                                Helper.log("No Image")
                            End Try
                        Else
                            Helper.log("No Image: " & actual)
                        End If


                    Else
                        If template.Contains("[" & c.ToString & "]") Then
                            template = template.Replace("[" & c.ToString & "]", "")
                        End If
                    End If
                Else
                    Helper.log("Parse Template: Column -" & c.ToString)
                    If Not IsDBNull(data(c.ToString)) Then
                        Helper.log("Value = " & data(c.ToString))
                        template = template.Replace("[" & c.ToString & "]", data(c.ToString))
                    Else
                        If template.Contains("[" & c.ToString & "]") Then
                            template = template.Replace("[" & c.ToString & "]", "")
                        End If
                    End If
                End If





            Next
        Catch ex As Exception
            Helper.log("Parse Template: Error -" & ex.Message)
        End Try
        Helper.log("Parsed Template: " & template)
        Return template
    End Function

    Public Shared Function parseEmail(ByVal data As DataRow, ByVal m As [module], ByVal template As String)
        Helper.log("Parse Template: Table - " & data.Table.TableName)
        Try
            For Each c In data.Table.Columns

                If c.ToString.EndsWith("_IMAGE") Then
                    Helper.log("Parse Template: Column IMAGE -" & c.ToString)


                    If Not IsDBNull(c) Then
                        Helper.log("Value = " & data(c.ToString))


                        Dim actual = c.ToString.Replace("_IMAGE", "")
                        If template.Contains("[" & actual & "]") Then
                            Try
                                Dim id As Integer = CInt(data(c.ToString))

                                Dim db As New BSABEntities

                                Dim image_file = db.files.Single(Function(f) f.id = id)

                                Dim base64 = Convert.ToBase64String(image_file.content)
                                Helper.log("Base: " & base64)
                                template = template.Replace("[" & actual & "]", "<img src='data:image/png;base64," & base64 & "' />")
                                db.Database.Connection.Close()

                            Catch ex As Exception
                                Helper.log("No Image")
                            End Try
                        Else
                            Helper.log("No Image: " & actual)
                        End If


                    Else
                        If template.Contains("[" & c.ToString & "]") Then
                            template = template.Replace("[" & c.ToString & "]", "")
                        End If
                    End If
                Else
                    Helper.log("Parse Template: Column -" & c.ToString)
                    If Not IsDBNull(data(c.ToString)) Then
                        Helper.log("Value = " & data(c.ToString))
                        template = template.Replace("[" & c.ToString & "]", data(c.ToString))
                    Else
                        If template.Contains("[" & c.ToString & "]") Then
                            template = template.Replace("[" & c.ToString & "]", "")
                        End If
                    End If
                End If





            Next
        Catch ex As Exception
            Helper.log("Parse Template: Error -" & ex.Message)
        End Try
        Helper.log("Parsed Template: " & template)
        Return template
    End Function


    Public Shared Sub CustomHandler(ByVal page As module_pages, ByVal id As String, ByVal oldValues As Dictionary(Of String, Object), ByVal newValues As Dictionary(Of String, Object), ByVal Session As Dictionary(Of String, Object), Optional update As Boolean = False)
        Try
            If page.module.database_table = "tasks" Then
                Dim user = Helper.GetUser(newValues("assigned_to").ToString(), Session)
                Dim taskdef = DatabaseHelp.GetQueryDataRow("SELECT * FROM [task_definitions] WHERE id = '" & newValues("task_definition").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                Dim process = DatabaseHelp.GetQueryDataRow("SELECT * FROM [processes] WHERE id = '" & newValues("process").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                Dim processdef = DatabaseHelp.GetQueryDataRow("SELECT * FROM [process_definitions] WHERE id = '" & process("process_definition").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)

                If page.name = "Assign Task" Then
                    Dim message = "Hello " & user("first_name").ToString() & " " & user("last_name").ToString() & ", <br /><br /> You have been assigned a task - " & taskdef("name").ToString() & " - Ref:" & process("reference").ToString() & "<br /><br />" & newValues("note").ToString()
                    message = message & "<p>Follow the link below to your workboard: </p>"
                    message = message & "<a href='" & getSystemSetting("base_url", Session) & "/Workflow/Workboard/?id=" & process("id").ToString() & "'></a><br/>"
                    Helper.SendEmail(user("username").ToString(), getSystemSetting("application_name", Session) & " - Task Assigned - " & taskdef("name").ToString() & " - Ref:" & process("reference").ToString(), message, Session)
                End If
                If page.name = "Re-Assign" Then
                    Dim previousUser = Helper.GetUser(oldValues("assigned_to").ToString())

                    Dim message = "Hello " & user("first_name").ToString() & " " & user("last_name").ToString() & ", <br /><br /> You have been assigned a task - " & taskdef("name").ToString() & " - Ref:" & process("reference").ToString() & "<br /><br />" & newValues("note").ToString()
                    Dim processLog = DatabaseHelp.GetQueryDataRow("SELECT TOP 1 * FROM [process_logs] WHERE [process] = '" & newValues("process").ToString() & "' AND [task] = '" & newValues("id").ToString() & "' AND [analyst] = '" & newValues("assigned_to").ToString() & "' ORDER BY [log_time] DESC", Helper.GetDataSessionConnectionString(Session), Session)

                    message = message & "<p>The task was previously assigned to: " & previousUser("first_name").ToString() & " " & previousUser("first_name").ToString() & "</p>"
                    message = message & "<p>Comment:</p>"
                    message = message & "<p style='font-style: italic;'>" & processLog("description").ToString()
                    message = message & "<p>Follow the link below to your workboard: </p>"
                    message = message & "<a href='" & getSystemSetting("base_url", Session) & "/Workflow/Workboard/?id=" & process("id").ToString() & "'></a><br/>"
                    Helper.SendEmail(user("username").ToString(), getSystemSetting("application_name", Session) & " - Task Re assigned to you - " & taskdef("name").ToString() & " - Ref:" & process("reference").ToString(), message, Session)
                End If
                If page.name = "Close" Then
                    Dim analystUSer = Helper.GetUser(process("owner").ToString())
                    Dim completionDate = Date.Parse(newValues("completion_date").ToString("dd MMM yyyy")) & " at " & Date.Parse(newValues("completion_date").ToString("HH:mm"))
                    Dim message = "Hello " & analystUSer("first_name").ToString() & " " & analystUSer("last_name").ToString() & ", <br /><br /> Task " & taskdef("name").ToString() & " for " & processdef("name").ToString() & " - Ref:" & process("reference").ToString() & " has been completed<br /><br />" & newValues("note").ToString()
                    Dim processLog = DatabaseHelp.GetQueryDataRow("SELECT TOP 1 * FROM [process_logs] WHERE [process] = '" & newValues("process").ToString() & "' AND [task] = '" & newValues("id").ToString() & "' AND [analyst] = '" & newValues("assigned_to").ToString() & "' ORDER BY [log_time] DESC", Helper.GetDataSessionConnectionString(Session), Session)
                    Dim comment = processLog("description").ToString()
                    message = message & "<p>Completed by: " & analystUSer("first_name").ToString() & " " & analystUSer("first_name").ToString() & "</p>"
                    message = message & "<p>Completion Date: " & completionDate & "</p>"

                    If comment <> "" Then
                        message = message & "<p>Comment:</p>"
                        message = message & "<p style='font-style: italic;'>" & comment & "</p>"
                    End If

                    message = message & "<p>Follow the link below to your workboard: </p>"
                    message = message & "<a href='" & getSystemSetting("base_url", Session) & "/Workflow/Workboard/?id=" & process("id").ToString() & "'></a><br/>"
                    Helper.SendEmail(analystUSer("username").ToString(), getSystemSetting("application_name", Session) & " - Task Completed - " & taskdef("name").ToString() & " for " & processdef("name").ToString() & " - Ref:" & process("reference").ToString(), message, Session)
                End If






            End If

            If page.module.database_table = "form_submission_versions" Then
                If page.name = "Form Approval" Then

                    If newValues("status").ToString() = "5" And oldValues("status").ToString() = "4" Then
                        Dim user = Helper.GetUser(newValues("submitted_by").ToString(), Session)
                        Dim submissionVersion = DatabaseHelp.GetQueryDataRow("SELECT * FROM [form_submission_versions] WHERE id = '" & newValues("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                        Dim submission = DatabaseHelp.GetQueryDataRow("SELECT * FROM [form_submissions] WHERE id = '" & submissionVersion("form_submission").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                        Dim message = "Hello " & user("first_name").ToString() & " " & user("last_name").ToString() & ", <br /><br /> Your form submission has been approved - Ref:" & submission("reference").ToString() & "<br /><br />" & newValues("note").ToString()

                        If submissionVersion("comment").ToString() <> "" Then
                            message = message & "<p>Comment:</p>"
                            message = message & "<p style='font-style: italic;'>" & submissionVersion("comment").ToString() & "</p>"
                        End If

                        message = message & "<p>Follow the link below to your form: </p>"
                        message = message & "<a href='" & getSystemSetting("base_url", Session) & "/Form/FormSet/" & submission("id").ToString() & "&submission=" & submission("id").ToString() & "'>" & getSystemSetting("base_url", Session) & "/Form/FormSet/" & submission("id").ToString() & "&submission=" & submission("id").ToString() & "</a><br/>"
                        Helper.SendEmail(user("username").ToString(), getSystemSetting("application_name", Session) & " - Form Submission Approved - Ref:" & submission("reference").ToString(), message, Session)
                    End If

                    If newValues("status").ToString() = "6" And oldValues("status").ToString() = "4" Then
                        Dim user = Helper.GetUser(newValues("submitted_by").ToString(), Session)
                        Dim submissionVersion = DatabaseHelp.GetQueryDataRow("SELECT * FROM [form_submission_versions] WHERE id = '" & newValues("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                        Dim submission = DatabaseHelp.GetQueryDataRow("SELECT * FROM [form_submissions] WHERE id = '" & submissionVersion("form_submission").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                        Dim message = "Hello " & user("first_name").ToString() & " " & user("last_name").ToString() & ", <br /><br /> Your form submission has been declined - Ref:" & submission("reference").ToString() & "<br /><br />" & newValues("note").ToString()

                        If submissionVersion("comment").ToString() <> "" Then
                            message = message & "<p>Comment:</p>"
                            message = message & "<p style='font-style: italic;'>" & submissionVersion("comment").ToString() & "</p>"
                        End If

                        message = message & "<p>Follow the link below to your form: </p>"
                        message = message & "<a href='" & getSystemSetting("base_url", Session) & "/Form/FormSet/" & submission("id").ToString() & "&submission=" & submission("id").ToString() & "'>" & getSystemSetting("base_url", Session) & "/Form/FormSet/" & submission("id").ToString() & "&submission=" & submission("id").ToString() & "</a><br/>"
                        Helper.SendEmail(user("username").ToString(), getSystemSetting("application_name", Session) & " - Form Submission Declined - Ref:" & submission("reference").ToString(), message, Session)
                    End If

                End If

            End If
            If page.module.database_table = "form_submissions" Then
                If page.name = "Create Form" Then

                    Dim user = Helper.GetUser(newValues("creator").ToString(), Session)
                    Dim submissionVersion = DatabaseHelp.GetQueryDataRow("SELECT TOP 1 * FROM [form_submission_versions] WHERE form_submission = '" & newValues("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                    Dim submission = DatabaseHelp.GetQueryDataRow("SELECT * FROM [form_submissions] WHERE id = '" & submissionVersion("form_submission").ToString() & "'", Helper.GetDataSessionConnectionString(Session), Session)
                    Dim message = "Hello " & user("first_name").ToString() & " " & user("last_name").ToString() & ", <br /><br /> A form " & submission("name").ToString() & " with Reference:" & submission("reference").ToString() & " has been created for you<br /><br />" & newValues("note").ToString()


                    message = message & "<p>Follow the link below to your form: </p>"
                    message = message & "<a href='" & getSystemSetting("base_url", Session) & "/Form/FormSet/" & submission("id").ToString() & "&submission=" & submission("id").ToString() & "'>" & getSystemSetting("base_url", Session) & "/Form/FormSet/" & submission("id").ToString() & "&submission=" & submission("id").ToString() & "</a><br/>"
                    Helper.SendEmail(user("username").ToString(), getSystemSetting("application_name", Session) & " - Form Created - Ref:" & submission("reference").ToString(), message, Session)


                End If

            End If

            If page.module.database_table = "system_invoices" Then
                If page.name = "Verify Payment" Then
                    If oldValues("invoice_status").ToString() = "Checking" And newValues("invoice_status") = "Paid" Then
                        ''Create a transaction
                        If oldValues("payment_method").ToString() = "2" Then
                            ''EFT
                            Helper.SystemLog("CreateModulePageDataAPI:Transaction", "Creating Transaction", "Info", Session)
                            Dim dick As New Dictionary(Of String, String)
                            dick.Add("entity", newValues("bill_to").ToString())
                            dick.Add("transaction_type", DatabaseHelp.GetFieldValue("transaction_types", "id", "name", "Payment In", Session))
                            dick.Add("transaction_method", newValues("payment_method"))
                            dick.Add("transaction_date", Date.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                            dick.Add("transaction_reference", newValues("reference"))
                            dick.Add("trace_identifier", newValues("payment_trace_id"))
                            dick.Add("description", newValues("description"))
                            dick.Add("transaction_status", "Success")
                            dick.Add("transaction_amount", newValues("total_amount"))

                            Dim sysDb = New BSABEntities()
                            Dim tmodule = sysDb.modules.Single(Function(f) f.slug = "transactions")
                            Dim tpage = tmodule.module_pages.Single(Function(f) f.name = "Add Transactions")
                            tpage.module.data_source = Helper.GetDataSessionConnectionString(Session)
                            Dim TransactionID = Helper.CreateModulePageDataAPI(tpage, "", "", dick, Session, Nothing, Helper.GetSessionConnectionString(Session))
                            sysDb.Database.Connection.Close()

                            Helper.ExecuteQuery("UPDATE transactions SET balance = ((SELECT balance FROM entities WHERE id = " & newValues("bill_to") & ") + " & newValues("total_amount") & ") WHERE id = " & TransactionID, Helper.GetDataSessionConnectionString(Session))
                            Helper.ExecuteQuery("UPDATE entities SET balance = (SELECT balance FROM transactions WHERE id = '" & TransactionID & "') WHERE id = " & TransactionID, Helper.GetDataSessionConnectionString(Session))

                        End If

                        If oldValues("payment_method").ToString() = "3" Then
                            ''Wallet
                            Helper.SystemLog("CreateModulePageDataAPI:Transaction", "Creating Transaction", "Info", Session)
                            Dim dick As New Dictionary(Of String, String)
                            dick.Add("entity", newValues("bill_to").ToString())
                            dick.Add("transaction_type", DatabaseHelp.GetFieldValue("transaction_types", "id", "name", "Payment In"))
                            dick.Add("transaction_method", newValues("payment_method"))
                            dick.Add("transaction_date", Date.Now.ToString("dd/MM/yyyy HH:mm"))
                            dick.Add("transaction_reference", newValues("reference"))
                            dick.Add("trace_identifier", newValues("payment_trace_id"))
                            dick.Add("description", newValues("description"))
                            dick.Add("transaction_status", "Success")
                            dick.Add("transaction_amount", newValues("total_amount"))

                            Dim sysDb = New BSABEntities()
                            Dim tmodule = sysDb.modules.Single(Function(f) f.slug = "transactions")
                            Dim tpage = tmodule.module_pages.Single(Function(f) f.name = "Add Transactions")
                            tpage.module.data_source = Helper.GetDataSessionConnectionString(Session)
                            Dim TransactionID = Helper.CreateModulePageDataAPI(tpage, "", "", dick, Session, Nothing, Helper.GetSessionConnectionString(Session))


                            Helper.ExecuteQuery("UPDATE transactions SET balance = ((SELECT balance FROM entities WHERE id = " & newValues("bill_to") & ") + " & newValues("total_amount") & ") WHERE id = " & TransactionID, Helper.GetDataSessionConnectionString(Session))
                            Helper.ExecuteQuery("UPDATE entities SET balance = (SELECT balance FROM transactions WHERE id = '" & TransactionID & "') WHERE id = " & TransactionID, Helper.GetDataSessionConnectionString(Session))

                            Helper.SystemLog("CreateModulePageDataAPI:Transaction", "Creating Transaction", "Info", Session)
                            dick = New Dictionary(Of String, String)
                            dick.Add("entity", newValues("bill_from").ToString())
                            dick.Add("transaction_type", DatabaseHelp.GetFieldValue("transaction_types", "id", "name", "Payment Out"))
                            dick.Add("transaction_method", newValues("payment_method"))
                            dick.Add("transaction_date", Date.Now.ToString("dd/MM/yyyy HH:mm"))
                            dick.Add("transaction_reference", newValues("reference"))
                            dick.Add("trace_identifier", newValues("payment_trace_id"))
                            dick.Add("description", newValues("description"))
                            dick.Add("transaction_status", "Success")
                            dick.Add("transaction_amount", (0 - Convert.ToDecimal(newValues("total_amount"))).ToString())
                            TransactionID = Helper.CreateModulePageDataAPI(tpage, "", "", dick, Session, Nothing, Helper.GetSessionConnectionString(Session))


                            Helper.ExecuteQuery("UPDATE transactions SET balance = ((SELECT balance FROM entities WHERE id = " & newValues("bill_to") & ") + " & (0 - Convert.ToDecimal(newValues("total_amount"))).ToString() & ") WHERE id = " & TransactionID, Helper.GetDataSessionConnectionString(Session))
                            Helper.ExecuteQuery("UPDATE entities SET balance = (SELECT balance FROM transactions WHERE id = '" & TransactionID & "') WHERE id = " & TransactionID, Helper.GetDataSessionConnectionString(Session))

                            sysDb.Database.Connection.Close()
                        End If

                    End If
                End If
            End If


        Catch ex As Exception
            Helper.SystemLog("CustomHandler", page.name & ":" & ex.Message, "Error", Session)
            Helper.SystemLog("CustomHandler", page.name & ":" & ex.StackTrace, "Error", Session)
        End Try

    End Sub

    Public Shared Function CreateTransaction(ByVal dick As Dictionary(Of String, String)) As Boolean

    End Function




    Private Shared Function GetConnectionString(ByVal m As [module]) As String

        If m Is Nothing Then
            Return ConfigurationManager.AppSettings("DB")

        Else
            If m.data_source Is Nothing Then

                Return ConfigurationManager.AppSettings("DB")
            Else

                If m.data_source.StartsWith("Server=") Then
                    Return m.data_source
                Else
                    Return ConfigurationManager.AppSettings("DB")
                End If

            End If
        End If

    End Function


    Public Shared Sub log(ByVal text As String, Optional debug As Boolean = False)
        If ConfigurationManager.AppSettings.Get("DEBUG") = "1" Then
            'IO.File.AppendAllText("/var/www/html/app/publish/BS.txt", text & vbCrLf)
            IO.File.AppendAllText("C:\Debug\BS.txt", text & vbCrLf)

        End If




    End Sub
    Public Shared Sub log(ByVal text As String, ByRef log As String)
        log = log & text & vbCrLf
    End Sub

    Public Shared Function GetModuleIDFromBase(ByVal urlString As String) As String
        Dim id = urlString
        Dim module_id As String
        If id.Contains("&tab=") Then
            id = id.Substring(0, id.LastIndexOf("&tab="))

        End If
        Dim b As Byte() = Convert.FromBase64String(id)
        Dim url = System.Text.Encoding.UTF8.GetString(b)

        For Each l In url.Split("&")
            Dim ll = l.Split("=")

            If ll(0) = "module" Then
                module_id = ll(1)
            End If



        Next
        Return module_id
    End Function
    Public Shared Function GetDataIDFromBase(ByVal urlString As String) As String
        Dim id = urlString
        Dim data_id As String
        If id.Contains("&tab=") Then
            id = id.Substring(0, id.LastIndexOf("&tab="))

        End If
        Dim b As Byte() = Convert.FromBase64String(id)
        Dim url = System.Text.Encoding.UTF8.GetString(b)

        For Each l In url.Split("&")
            Dim ll = l.Split("=")

            If ll(0) = "data" Then
                data_id = ll(1)
            End If


        Next
        Return data_id
    End Function
    Public Shared Function processDefaultValue(ByVal value As String) As String


        value = value.Replace("RUNTIME:NOW", DateTime.Now)
        value = value.Replace("[NOW]", DateTime.Now)

        value = value.Replace("RUNTIME:USER_ID", HttpContext.Current.Session("CURRENT_USER_ID"))


        Return value
    End Function

    Public Shared Function processDefaultValueHtml(ByVal value As String, ByVal Session As Dictionary(Of String, Object)) As String


        value = value.Replace("[RUNTIME:NOW]", DateTime.Now)
        value = value.Replace("[NOW]", DateTime.Now)
        If Session.ContainsKey("CURRENT_USER_ID") Then
            value = value.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
        End If
        If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
            value = value.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
        End If
        If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
            value = value.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
        End If





        Return value
    End Function

    Public Shared Function processDefaultValueHtml(ByVal m As [module], ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal prefix As String) As String
        Try
            value = value.Replace("[RUNTIME:NOW]", DateTime.Now)
            value = value.Replace("[NOW]", DateTime.Now)
            If Session.ContainsKey("CURRENT_USER_ID") Then
                value = value.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
            End If
            If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                value = value.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
            End If
            If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                value = value.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
            End If

            If value.ToUpper.StartsWith("SELECT") Then
                value = DatabaseHelp.GetQueryValue(Helper.ParseQueryFromFormHtml(m, Session, Form, value, prefix), Session)
            End If
        Catch ex As Exception
            Helper.SystemLog("processDefaultValueHtml", ex.Message, "Error", Session)
        End Try





        Return value
    End Function

    Public Shared Function GetDataTable(ByVal datatable As String, ByVal m As [module]) As DataTable

        Dim conn As New SqlConnection(GetConnectionString(m))
        conn.Open()
        Dim s = datatable.Split(";")
        Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT id, " & s(1) & " as datavalue FROM " & s(0), conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)

        conn.Close()

        Return dt
    End Function

    Public Shared Function GetQuerySelect(ByVal m As [module], ByVal query As String, ByRef join As String, Optional ii As module_items = Nothing) As String

        'If prefix = "" Then
        '    prefix = ""
        'Else
        '    prefix = prefix & "_"
        'End If
        'If Not ii Is Nothing Then

        '    prefix = prefix & "_" & ii.database_column & "_"

        'End If

        Dim prefix = ""
        If Not ii Is Nothing Then
            prefix = "_" & ii.database_column & "_"
        End If
        For Each i In m.module_items
            If i.control_types.name = "MODULE" And i.parsable Then
                ''query = query & " " & m.database_table & "" & "." & item.database_column & " as '" & prefix & "_" & item.database_column & "', " & vbCrLf
                Helper.log(" Processing - : " & i.module.database_table & " - " & i.database_column)
                Dim db As New BSABEntities
                Try
                    Dim fm = db.modules.Single(Function(f) f.id = i.foreign_module_id)

                    Try
                        ''Dim ffmm = db.modules.Single(Function(f) f.id = ii.foreign_module_id)
                        join = join & "LEFT JOIN " & fm.database_table & " " & m.database_table & prefix & " ON t" & m.database_table & prefix & ".id = " & ii.foreign_module_id.ToString & "_" & ii.database_column & "." & i.database_column & " " & vbCrLf
                        join = join & "LEFT JOIN " & fm.database_table & " " & m.database_table & prefix & " ON t" & m.database_table & prefix & ".id = " & ii.foreign_module_id.ToString & "_" & ii.database_column & "." & i.database_column & " " & vbCrLf
                        query = GetQuerySelect(fm, query, join, i) & vbCrLf
                    Catch ex As Exception
                        '' Helper.log("Recursive Parsing: Main Foreign module not found: " & ii.database_column & vbCrLf & ex.Message)
                    End Try

                Catch ex As Exception
                    Helper.log("Recursive Parsing: Foreign module not found: " & i.database_column & vbCrLf & ex.ToString)
                End Try
                db.Database.Connection.Close()
            Else



                Dim column As String
                If i.data_types.code = "date" Then
                    column = "CONVERT(varchar, " & m.database_table & prefix & "." & i.database_column & ", 103)"
                ElseIf i.data_types.code = "datetime" Then

                    column = "CONVERT(varchar, " & m.database_table & prefix & "." & i.database_column & ", 120)"
                Else
                    column = m.database_table & prefix & "." & i.database_column
                End If
                Dim column_name = ""
                If Not ii Is Nothing Then
                    column_name = m.database_table & prefix & i.database_column
                Else

                End If
                query = query & " " & column & " as '" & column_name & "', " & vbCrLf
            End If
        Next
        Return query
    End Function


    Public Shared Function GetQuerySelectEmail(ByVal m As [module], ByVal query As String, ByRef join As String, Optional ii As module_items = Nothing) As String

        'If prefix = "" Then
        '    prefix = ""
        'Else
        '    prefix = prefix & "_"
        'End If
        'If Not ii Is Nothing Then

        '    prefix = prefix & "_" & ii.database_column & "_"

        'End If

        Dim prefix = ""
        If Not ii Is Nothing Then
            prefix = "_" & ii.database_column & "_"
        End If

        For Each i In m.module_items
            If i.control_types.name = "MODULE" And i.parsable Then
                ''query = query & " " & m.database_table & "" & "." & i.database_column & " as '" & prefix & "_" & i.database_column & "', " & vbCrLf
                Helper.log(" Processing - : " & i.module.database_table & " - " & i.database_column)
                Dim db As New BSABEntities
                Try
                    Dim fm = db.modules.Single(Function(f) f.id = i.foreign_module_id)
                    Try
                        ''Dim ffmm = db.modules.Single(Function(f) f.id = ii.foreign_module_id)
                        join = join & "LEFT JOIN " & fm.database_table & " " & m.database_table & prefix & " ON " & m.database_table & prefix & ".id = " & ii.foreign_module_id.ToString & "_" & ii.database_column & "." & i.database_column & " " & vbCrLf
                        query = GetQuerySelectEmail(fm, query, join, i) & vbCrLf
                    Catch ex As Exception
                        '' Helper.log("Recursive Parsing: Main Foreign module not found: " & ii.database_column & vbCrLf & ex.Message)
                    End Try
                Catch ex As Exception
                    Helper.log("Recursive Parsing: Foreign module not found: " & i.database_column & vbCrLf & ex.ToString)
                End Try
                db.Database.Connection.Close()
            Else



                Dim column As String
                If i.data_types.code = "date" Then
                    column = "CONVERT(varchar, " & m.database_table & prefix & "." & i.database_column & ", 103)"
                ElseIf i.data_types.code = "datetime" Then

                    column = "CONVERT(varchar, " & m.database_table & prefix & "." & i.database_column & ", 120)"
                Else
                    column = m.database_table & prefix & "." & i.database_column
                End If
                Dim column_name = ""
                If Not ii Is Nothing Then
                    column_name = m.database_table & prefix & i.database_column
                Else
                End If
                query = query & " " & column & " as '" & column_name & "', " & vbCrLf
            End If
        Next
        Return query
    End Function






    Public Shared Function GetQueryInner(ByVal m As [module], ByVal prefix As String, ByVal query As String) As String

        For Each i In m.module_items
            If i.control_types.name = "MODULE" And i.parsable Then
                query = query & " LEFT JOIN " & i.module1.database_table & " " & i.module1.database_table & " ON " & " " & i.module1.database_table & ".id = " & m.database_table & "." & i.database_column & " " & vbCrLf
                Try
                    query = query & GetQueryInner(i.module1, i.module1.database_table, query)
                Catch ex As Exception
                End Try
            End If
        Next
        Return query
    End Function
    Public Shared Function GetDataByWhere2(ByVal m As [module], ByVal query As String) As DataTable
        Dim data = GetDataByWhere(m, query)
        Dim d = data(0)
        Dim db As New BSABEntities
        Dim conn As New SqlConnection(GetConnectionString(m))
        conn.Open()
        Dim sql As String = "SELECT " & m.database_table & ".id as 'id', " & vbCrLf
        'For Each i In m.module_items
        '    Dim column As String
        '    If i.data_types.code = "date" Then
        '        column = "CONVERT(varchar, " & i.module.database_table & "." & i.database_column & ", 103) "
        '    ElseIf i.data_types.code = "datetime" Then

        '        column = "CONVERT(varchar, " & i.module.database_table & "." & i.database_column & ", 120) "
        '    Else
        '        column = i.module.database_table & "." & i.database_column
        '    End If

        '    sql = sql & column & " as '" & i.module.database_table & "_" & i.database_column & "', "
        '    If i.foreign_module_id > 0 And i.control_types.name = "MODULE" And i.parsable Then
        '        For Each ii In i.module1.module_items
        '            If ii.data_types.code = "date" Then
        '                column = "CONVERT(varchar, " & ii.module.database_table & "." & ii.database_column & ", 103) "
        '            ElseIf ii.data_types.code = "datetime" Then

        '                column = "CONVERT(varchar, " & ii.module.database_table & "." & ii.database_column & ", 120) "
        '            Else
        '                column = ii.module.database_table & "." & ii.database_column
        '            End If
        '            sql = sql & column & " as '" & ii.module.database_table & "_" & ii.database_column & "', "
        '        Next
        '    End If

        'Next
        'Helper.log("SQL Query before: " & sql, True)
        Dim joins As String = ""
        sql = sql & GetQuerySelect(m, sql, joins) & vbCrLf
        'Try
        '    If Not d("module") Is Nothing And Not d("data") Is Nothing Then
        '        Dim child_module_id = CInt(d("module"))
        '        Dim child_data_id = CInt(d("data"))

        '        Dim child_module = db.modules.Single(Function(f) f.id = child_module_id)

        '        'For Each ii In child_module.module_items
        '        '    Dim column As String
        '        '    If ii.data_types.code = "date" Then
        '        '        column = "CONVERT(varchar, " & ii.module.database_table & "." & ii.database_column & ", 103) "
        '        '    ElseIf ii.data_types.code = "datetime" Then

        '        '        column = "CONVERT(varchar, " & ii.module.database_table & "." & ii.database_column & ", 120) "
        '        '    Else
        '        '        column = ii.module.database_table & "." & ii.database_column
        '        '    End If
        '        '    sql = sql & column & " as '" & ii.module.database_table & "_" & ii.database_column & "', "
        '        'Next

        '        sql = sql & GetQuerySelect(child_module, sql, joins) & vbCrLf

        '    End If
        'Catch ex As Exception

        'End Try
        'Helper.log("SQL Query before: " & sql, True)

        'Helper.log("SQL Query before: " & sql, True)
        If sql.EndsWith(", " & vbCrLf) Then
            sql = sql.Substring(0, sql.Length - 3)
        End If
        'Helper.log("SQL Query before: " & sql, True)
        sql = sql & " FROM " & m.database_table & " " & m.database_table & " " & vbCrLf

        'Helper.log("SQL Query before: " & sql, True)
        Try
            If Not d("module") Is Nothing And Not d("data") Is Nothing Then
                Dim child_module_id = Guid.Parse(d("module"))
                Dim child_data_id = Guid.Parse(d("data"))

                Dim child_module = db.modules.Single(Function(f) f.id = child_module_id)

                sql = sql & " LEFT JOIN " & child_module.database_table & " " & child_module.database_table & " on " & child_module.database_table & ".id = " & m.database_table & ".data " & vbCrLf

            End If
        Catch ex As Exception

        End Try
        sql = sql & joins & vbCrLf

        'For Each i In m.module_items.Where(Function(f) f.foreign_module_id > 0 And f.control_types.name = "MODULE" And f.parsable)
        '    sql = sql & " LEFT JOIN " & i.module1.database_table & " " & i.module1.database_table & " ON " & " " & i.module1.database_table & ".id = " & m.database_table & "." & i.database_column & " "
        'Next



        sql = sql & " WHERE " & query

        Try
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)

            conn.Close()
            Helper.log("SQL Query Final: " & sql)
            Return dt
        Catch ex As Exception
            Helper.log("SQL Query: " & ex.Message)
            Helper.log("SQL Query ex: " & sql)
            Return Nothing
        End Try


    End Function


    Public Shared Function GetDataByWhereEmail(ByVal m As [module], ByVal query As String) As DataTable

        Dim data = GetDataByWhere(m, query)



        Dim d = data(0)
        Dim db As New BSABEntities
        Dim conn As New SqlConnection(GetConnectionString(m))
        conn.Open()
        Dim sql As String = "SELECT " & m.database_table & ".id as 'id', " & vbCrLf

        Dim joins As String = ""
        sql = sql & GetQuerySelectEmail(m, sql, joins) & vbCrLf
        Try
            If Not d("module") Is Nothing And Not d("data") Is Nothing Then
                Dim child_module_id = Guid.Parse(d("module"))
                Dim child_data_id = Guid.Parse(d("data"))

                Dim child_module = db.modules.Single(Function(f) f.id = child_module_id)
                sql = sql & GetQuerySelectEmail(child_module, sql, joins) & vbCrLf

            End If
        Catch ex As Exception

        End Try
        'Helper.log("SQL Query before: " & sql, True)

        'Helper.log("SQL Query before: " & sql, True)
        If sql.EndsWith(", " & vbCrLf) Then
            sql = sql.Substring(0, sql.Length - 3)
        End If
        'Helper.log("SQL Query before: " & sql, True)
        sql = sql & " FROM " & m.database_table & " " & m.database_table & " " & vbCrLf

        'Helper.log("SQL Query before: " & sql, True)
        Try
            If Not d("module") Is Nothing And Not d("data") Is Nothing Then
                Dim child_module_id = Guid.Parse(d("module"))
                Dim child_data_id = Guid.Parse(d("data"))

                Dim child_module = db.modules.Single(Function(f) f.id = child_module_id)

                sql = sql & " LEFT JOIN " & child_module.database_table & " " & child_module.database_table & " on " & child_module.database_table & ".id = " & m.database_table & ".data " & vbCrLf

            End If
        Catch ex As Exception

        End Try
        sql = sql & joins & vbCrLf

        'For Each i In m.module_items.Where(Function(f) f.foreign_module_id > 0 And f.control_types.name = "MODULE" And f.parsable)
        '    sql = sql & " LEFT JOIN " & i.module1.database_table & " " & i.module1.database_table & " ON " & " " & i.module1.database_table & ".id = " & m.database_table & "." & i.database_column & " "
        'Next



        sql = sql & " WHERE " & query

        Try
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)

            conn.Close()
            Helper.log("SQL Query Final: " & sql)
            Return dt
        Catch ex As Exception
            Helper.log("SQL Query: " & ex.Message)
            Helper.log("SQL Query ex: " & sql)
            Return Nothing
        End Try


    End Function

    Public Shared Function GetDataByWhereA(ByVal m As [module], ByVal query As String) As DataTable

        Try

            Dim db As New BSABEntities
            Dim conn As New SqlConnection(GetConnectionString(m))
            conn.Open()
            Dim sql As String = "SELECT * FROM " & m.database_table & " "


            If Not query Is Nothing And query <> "" Then
                sql = sql & " WHERE is_deleted = 0 AND " & query
            Else
                sql = sql & " WHERE is_deleted = 0 "
            End If

            Try
                Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)

                conn.Close()

                Return dt
            Catch ex As Exception

                Return Nothing
            End Try
        Catch ex As Exception
            Return Nothing
        End Try


    End Function

    Public Shared Function GetDataByWhereB(ByVal m As [module], ByVal query As String, ByVal prefix As String) As DataTable

        Try

            Dim db As New BSABEntities
            Dim conn As New SqlConnection(GetConnectionString(m))
            conn.Open()
            Dim sql As String = "SELECT id,"
            For Each i In m.module_items
                Dim column As String
                If i.data_types.code = "date" Then
                    column = "CONVERT(varchar, " & i.database_column & ", 103) "
                ElseIf i.data_types.code = "datetime" Then

                    column = "CONVERT(varchar, " & i.database_column & ", 120) "
                Else
                    column = i.database_column
                End If

                If i.control_types.name = "IMAGE" Then
                    sql = sql & column & " as '" & prefix & i.database_column & "_IMAGE', "
                    sql = sql & column & " as '" & prefix & i.database_column & "', "

                Else
                    sql = sql & column & " as '" & prefix & i.database_column & "', "
                End If





            Next



            If sql.EndsWith(", ") Then
                sql = sql.Substring(0, sql.Length - 2)
            End If

            sql = sql & " FROM [" & m.database_table & "] "
            If Not query Is Nothing And query <> "" Then
                sql = sql & " WHERE is_deleted = 0 AND " & query
            Else
                sql = sql & " WHERE is_deleted = 0 "
            End If

            Try
                Helper.log("SQL: " & sql)
                Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)

                conn.Close()

                Return dt
            Catch ex As Exception

                Return Nothing
            End Try
        Catch ex As Exception
            Helper.log("GetWhereDataB: Error - " & ex.Message)
            Return Nothing

        End Try

    End Function

    Public Shared Function GetDataByWhere(ByVal query As String, ByVal m As [module]) As DataTable
        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing
        Try
            conn.Open()
            Dim sql As String = query
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)
            dt = New DataTable
            a.Fill(dt)


        Catch ex As Exception
            Helper.log("Getting data: " & ex.Message)
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Shared Function InsertRequiredMeta(ByVal foreignItem As module_items, ByVal item As module_items, ByVal foreignDataID As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim response = ""
        Try
            Dim orderBy = ""
            For Each i In foreignItem.module1.module_items
                If i.slug = "sort_order" Then
                    orderBy = i.slug
                End If
            Next


            If orderBy = "" Then
                orderBy = foreignItem.module1.alias
            End If
            response = response & "Order by: " & orderBy & vbCrLf
            Dim q = "SELECT * FROM " & foreignItem.module1.database_table & " WHERE is_deleted = 0 ORDER BY " & orderBy
            response = response & "Query: " & q & vbCrLf
            Dim requiredData = Helper.GetQueryDataTable(q)

            For Each rd In requiredData.Rows
                q = "SELECT COUNT(*) as 'Number of Records' FROM " & foreignItem.module.database_table & " WHERE " & item.database_column & " = '" & foreignDataID & "' AND " & foreignItem.database_column & " = '" & rd("id").ToString() & "'"
                response = response & "Query: " & q & vbCrLf
                Dim count = DatabaseHelp.GetQueryValue(q, "Number of Records", Session)
                response = response & "Record Count: " & count & vbCrLf
                If count = "0" Then

                    q = "INSERT INTO " & item.module.database_table & " (" & item.database_column & "," & foreignItem.database_column & ") VALUES('" & foreignDataID & "','" & rd("id").ToString() & "')"
                    response = response & "Insert Query: " & q & vbCrLf
                    response = response & "Output:" & Helper.ExecuteInsertQuery(q) & vbCrLf
                End If
            Next

        Catch ex As Exception
            response = response & ex.Message & "<br/>" & ex.StackTrace
        End Try
        Return response
    End Function
    Public Shared Function GetDataByWhere(ByVal m As [module], ByVal query As String, ByVal orderBy As String) As DataTable

        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing


        Dim sql As String = "SELECT * FROM " & m.database_table & " "



        If Not query Is Nothing And query <> "" Then
            sql = sql & " WHERE is_deleted = 0 AND " & query
        Else
            sql = sql & " WHERE is_deleted = 0 "
        End If
        If Not orderBy Is Nothing And orderBy <> "" Then
            sql = sql & " ORDER BY " & orderBy
        End If
        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)
            dt = New DataTable
            a.Fill(dt)
        Catch ex As Exception
            Helper.log("Getting data 1: " & ex.Message)
        Finally
            conn.Close()
        End Try


        Return dt
    End Function

    Public Shared Function GetDataByWhere(ByVal m As [module], ByVal query As String) As DataTable

        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing


        Dim sql As String = "SELECT * FROM " & m.database_table & " "



        If Not query Is Nothing And query <> "" Then
            sql = sql & " WHERE is_deleted = 0 AND " & query
        Else
            sql = sql & " WHERE is_deleted = 0 "
        End If
        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)
            dt = New DataTable
            a.Fill(dt)
        Catch ex As Exception
            Helper.log("Getting data 1: " & ex.Message)
        Finally
            conn.Close()
        End Try


        Return dt
    End Function
    Public Shared Function GetDataByWhereHtml(ByVal m As [module], ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As DataTable

        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing


        Dim sql As String = "SELECT  * FROM " & m.database_table & " "

        If m.module_type_id <> 8 Then
            If Not query Is Nothing And query <> "" Then
                sql = sql & " WHERE is_deleted = 0 AND " & query
            Else
                'sql = sql & " WHERE is_deleted = 0 AND entity_id = '" & Session("CURRENT_USER_ENTITY_ID").ToString() & "' "
                sql = sql & " WHERE is_deleted = 0  "
            End If
        Else
            If Not query Is Nothing And query <> "" Then
                sql = sql & " WHERE is_deleted = 0 AND " & query
            Else
                sql = sql & " WHERE is_deleted = 0 "
            End If
        End If

        Helper.SystemLog("GetDataByWhereHtml", "Query: " & query, "Info", Session)
        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)
            dt = New DataTable
            a.Fill(dt)
        Catch ex As Exception
            Helper.SystemLog("GetDataByWhereHtml", "Exception: " & ex.Message, "Error", Session)
        Finally
            conn.Close()
        End Try


        Return dt
    End Function
    Public Shared Function GetFieldValue(ByVal table As String, ByVal select_column As String, ByVal where_column As String, ByVal where_value As String, ByVal m As [module]) As String
        Dim value As String = ""
        Dim conn As New SqlConnection(GetConnectionString(m))

        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT " & select_column & " FROM " & table & " WHERE " & where_column & " = '" & where_value & "' ", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(select_column)
                If Not IsDBNull(v) Then
                    value = v
                End If

            Next row
        Catch ex As Exception
        Finally
            conn.Close()
        End Try




        Return value
    End Function

    Public Shared Function GetHash(theInput As String) As String

        Using hasher As MD5 = MD5.Create()    ' create hash object

            ' Convert to byte array and get hash
            Dim dbytes As Byte() =
             hasher.ComputeHash(Encoding.UTF8.GetBytes(theInput))

            ' sb to create string from bytes
            Dim sBuilder As New StringBuilder()

            ' convert byte data to hex string
            For n As Integer = 0 To dbytes.Length - 1
                sBuilder.Append(dbytes(n).ToString("X2"))
            Next n

            Return sBuilder.ToString()
        End Using

    End Function

    Public Shared Function ExecuteCondition(ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim value As Boolean = False
        If Not query Is Nothing And query <> "" Then
            Try

                If Not query.Contains("SELECT") Or Not query.Contains("select") Or Not query.Contains("Select") Then
                    query = "SELECT 1 WHERE " & query
                End If


                Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    value = True
                Next row
                conn.Close()
            Catch ex As Exception
            End Try
        Else
            value = True
        End If


        Return value
    End Function
    Public Shared Function ExecutePageCondition(ByVal page As module_pages, ByVal data As DataRow, ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim value As Boolean = False
        Dim query As String = ParseQueryHtml(page.condition, Session, Nothing, data)
        If Not query Is Nothing And query <> "" Then


            If Not query.Contains("SELECT") Or Not query.Contains("select") Or Not query.Contains("Select") Then
                query = "SELECT * FROM [" & page.module.database_table & "] WHERE id = '" & data("id").ToString() & "' AND " & query
            End If

            query = query.Replace("[id]", data("id").ToString())
            query = query.Replace("[TABLE]", "[" & page.module.database_table & "]")

            Helper.SystemLog("ExecutePageCondition", "Query: " & query, "Info", Session)
            Try


                Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    value = True
                Next row
                conn.Close()
            Catch ex As Exception
                Helper.SystemLog("ExecutePageCondition", "Exception: " & ex.Message, "Error", Session)
            End Try
        Else
            value = True
        End If


        Return value
    End Function
    Public Shared Function ExecuteModuleCondition(ByVal m As [module], ByVal query As String, ByVal data As DataRow, ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim value As Boolean = False
        If Not query Is Nothing And query <> "" Then


            If Not query.Contains("SELECT") Or Not query.Contains("select") Or Not query.Contains("Select") Then
                query = "SELECT * FROM [" & m.database_table & "] WHERE id = '" & data("id").ToString() & "' AND " & query
            End If


            Helper.SystemLog("ExecuteModuleCondition", "Query: " & query, "Info", Session)
            Try


                Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    value = True
                Next row
                conn.Close()
            Catch ex As Exception
                Helper.SystemLog("ExecuteModuleCondition", "Exception: " & ex.Message, "Error", Session)
            End Try
        Else
            value = True
        End If


        Return value
    End Function
    Public Shared Function ExecuteCondition(ByVal query As String, ByVal connectionString As String) As Boolean
        Dim value As Boolean = False
        If Not query Is Nothing And query <> "" Then
            Try

                If Not query.Contains("SELECT") Or Not query.Contains("select") Or Not query.Contains("Select") Then
                    query = "SELECT 1 WHERE " & query
                End If


                Dim conn As New SqlConnection(connectionString)
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    value = True
                Next row
                conn.Close()
            Catch ex As Exception
            End Try
        Else
            value = True
        End If


        Return value
    End Function

    Public Shared Sub DeleteFile(ByVal id As Integer, ByVal mid As Guid, ByVal item As Guid, ByVal data As Integer, ByVal db As BSABEntities)
        Try
            Dim m = db.modules.Single(Function(f) f.id = mid)
            Dim ff = db.module_items.Single(Function(f) f.id = item)

            If Helper.DeleteFile(m, ff, id) Then
                Dim image_file = db.files.Single(Function(f) f.id = id)
                db.files.Remove(image_file)
                db.SaveChanges()
            End If


        Catch ex As Exception
            Helper.log("No File: " & ex.Message)
            Helper.log("No File: " & ex.StackTrace)
        End Try

    End Sub
    Public Shared Sub DeleteFile(ByVal id As Integer, ByVal mid As Guid, ByVal item As Guid, ByVal data As Integer, ByVal db As BSABEntities, ByVal connectionString As String)
        Try
            Dim m = db.modules.Single(Function(f) f.id = mid)
            m.data_source = connectionString
            Dim ff = db.module_items.Single(Function(f) f.id = item)

            If Helper.DeleteFile(m, ff, id) Then
                Dim image_file = db.files.Single(Function(f) f.id = id)
                db.files.Remove(image_file)
                db.SaveChanges()
            End If


        Catch ex As Exception
            Helper.log("No File: " & ex.Message)
            Helper.log("No File: " & ex.StackTrace)
        End Try

    End Sub
    Public Shared Function GetData(ByVal query As String) As DataTable
        Helper.log("Get Data: Query: " & query)
        Dim dt As DataTable = New DataTable()
        Try
            Dim conn As New SqlConnection(GetConnectionString())
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)


            a.Fill(dt)



            conn.Close()
        Catch ex As Exception
            Helper.log("Get Data: Query: " & ex.Message)
            Helper.log("Get Data: Query: " & ex.StackTrace)
        End Try


        Return dt
    End Function

    Public Shared Function ExecuteCondition(ByVal msisdn As String, ByVal message As String, ByVal menu As ussd_menu, Optional session As ussd_sessions = Nothing) As Boolean
        Dim value As Boolean = False
        Dim query As String = menu.condition.Replace("[msisdn]", msisdn).Replace("[message]", message)

        If Not session Is Nothing Then

            If Not session.session_input Is Nothing Then
                log("sessions: " & session.session_input)
                For Each v In session.session_input.Replace(vbCrLf, "").Replace(" ", "").Split("|")
                    Dim values = v.Split("=")
                    query = query.Replace("[" & values(0) & "]".Replace(" ", "").Replace(vbCrLf, ""), values(1))

                Next
            End If
        End If

        log("Query: " & query)

        If Not query Is Nothing Or query <> "" Then
            Try
                Dim conn As New SqlConnection(GetConnectionString())
                conn.Open()
                Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                For Each row As DataRow In dt.Rows
                    value = True
                Next row
                conn.Close()
            Catch ex As Exception
                value = False
            End Try



        End If



        Return value
    End Function

    Public Shared Function DeleteAllModuleItems(ByVal id As Guid, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities) As String
        Dim result As String = ""
        Try
            Dim m = db.modules.Single(Function(f) f.id = id)
            Dim query As String = ""
            Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
            query = " DELETE FROM [dbo].[module_page_items]
                          WHERE module_page_id IN((SELECT [id]
                          FROM [dbo].[module_pages]
                           WHERE module_id IN(SELECT [id]
                          FROM [dbo].[modules]
                          WHERE slug = '" & m.slug & "')))


                          UPDATE [dbo].[module_items]
                          SET foreign_module_id = NULL
                          WHERE foreign_module_id IN(SELECT [id]
                          FROM [dbo].[modules]
                          WHERE slug = '" & m.slug & "')

                          DELETE FROM [dbo].[module_items]
                          WHERE module_id IN(SELECT [id]
                          FROM [dbo].[modules]
                          WHERE slug = '" & m.slug & "')"
            Dim cmd = New SqlCommand(query, conn)
            conn.Open()
            Dim r = cmd.ExecuteNonQuery()
            conn.Close()
            result = result & "Deletetion - " & r.ToString
        Catch ex As Exception
            result = ex.Message & vbCrLf & ex.StackTrace

        End Try
        Return result
    End Function


    Public Shared Function DeleteModule(ByVal id As Guid, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities) As String
        Dim result As String = ""
        Try
            Dim m = db.modules.Single(Function(f) f.id = id)
            Dim query As String = ""
            Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
            query = " DELETE FROM [dbo].[module_page_items]
                          WHERE module_page_id IN((SELECT [id]
                          FROM [dbo].[module_pages]
                           WHERE module_id IN(SELECT [id]
                          FROM [dbo].[modules]
                          WHERE slug = '" & m.slug & "')))

                          DELETE FROM [dbo].[module_pages]
                          WHERE module_id IN(SELECT [id]
                          FROM [dbo].[modules]
                          WHERE slug = '" & m.slug & "')

                          UPDATE [dbo].[module_items]
                          SET foreign_module_id = NULL
                          WHERE foreign_module_id IN(SELECT [id]
                          FROM [dbo].[modules]
                          WHERE slug = '" & m.slug & "')

                          DELETE FROM [dbo].[module_items]
                          WHERE module_id IN(SELECT [id]
                          FROM [dbo].[modules]
                          WHERE slug = '" & m.slug & "')

                        DELETE FROM [dbo].[modules]
                        WHERE slug = '" & m.slug & "'"
            Dim cmd = New SqlCommand(query, conn)
            conn.Open()
            Dim r = cmd.ExecuteNonQuery()
            conn.Close()
            result = result & "Deletetion - " & r.ToString
        Catch ex As Exception
            result = ex.Message & vbCrLf & ex.StackTrace

        End Try
        Return result
    End Function
    Public Shared Sub DeleteModule(ByVal id As Integer, ByVal connectionString As String)
        Try

            Dim query As String = ""

            Dim conn As New SqlConnection(connectionString)



            query = "DELETE FROM module_page_items WHERE module_item_id IN( SELECT id FROM module_items WHERE module_id = '" & id.ToString & "')"
            Dim cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()


            query = "DELETE FROM module_pages WHERE module_id = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()


            query = "DELETE FROM module_items WHERE module_id = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM module_subscriptions WHERE module = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM system_menus WHERE route_module = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()


            query = "DELETE FROM modules WHERE id = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            log("Wow: " & ex.Message)
        End Try
    End Sub
    Public Shared Sub DeleteModule(ByVal id As Guid, ByVal name As String, ByVal connectionString As String, ByVal Session As Dictionary(Of String, Object))
        Try

            Dim query As String = ""

            Dim conn As New SqlConnection(connectionString)

            query = "DELETE FROM module_page_items WHERE module_item_id IN( SELECT id FROM module_items WHERE module_id = '" & id.ToString & "')"
            Dim cmd = New SqlCommand(query, conn)
            Try
                conn.Open()
                cmd.ExecuteNonQuery()

            Catch ex As Exception
                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try

            query = "DELETE FROM module_pages WHERE module_id = '" & id.ToString & "'"
            Try

                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try
            query = "UPDATE module_items SET foreign_module_id = NULL WHERE foreign_module_id = '" & id.ToString & "'"

            Try

                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try
            query = "DELETE FROM module_items WHERE module_id = '" & id.ToString & "'"
            Try

                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            Catch ex As Exception

                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try

            query = "DELETE FROM module_subscriptions WHERE module = '" & id.ToString & "'"
            Try

                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try
            query = "DELETE FROM system_menus WHERE route_module = '" & id.ToString & "'"
            Try

                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try
            query = "DELETE FROM modules WHERE id = '" & id.ToString & "'"
            Try

                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try

            query = "DROP TABLE IF EXISTS " & name
            Try

                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Helper.SystemLog("Deleting Module", "Exception: " & query, "Error", Session)
                Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
            Finally
                conn.Close()
            End Try


        Catch ex As Exception
            Helper.SystemLog("Deleting Module", "Exception: " & ex.Message, "Error", Session)
        End Try
    End Sub

    Public Shared Sub DeleteModuleItem(ByVal id As Guid)
        Try

            Dim db As New BSABEntities
            Dim item = db.module_items.Single(Function(f) f.id = id)
            Dim query As String = ""
            Dim conn As New SqlConnection(GetConnectionString(item.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)



            conn = New SqlConnection(GetConnectionString(item.module))
            query = "DELETE FROM module_page_items WHERE module_item_id = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM module_items WHERE id = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            log(ex.ToString)
        End Try
    End Sub

    Public Shared Sub DeleteModuleItem(ByVal id As Guid, ByVal connectionString As String, ByVal connectionString2 As String)
        Try

            Dim db As New BSABEntities(connectionString)
            Dim item = db.module_items.Single(Function(f) f.id = id)
            Dim query As String = ""
            Dim conn As New SqlConnection(connectionString2)
            Dim cmd As SqlCommand = New SqlCommand(query, conn)



            conn = New SqlConnection(connectionString2)
            query = "DELETE FROM module_page_items WHERE module_item_id = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM module_items WHERE id = '" & id.ToString & "'"
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            log(ex.ToString)
        End Try
    End Sub



    Public Shared Sub ClearSystem(ByVal db As BSABEntities, ByVal connectionString As String, ByVal Session As Dictionary(Of String, Object))
        Dim r As New Dictionary(Of Guid, String)
        For Each m In db.modules.Where(Function(f) f.module_type_id <> 1 And f.module_type_id <> 8)
            r.Add(m.id, m.database_table)
        Next
        For Each l In r
            Helper.DeleteModule(l.Key, l.Value, connectionString, Session)
        Next
        ''Delete Forms
        Helper.ExecuteQuery("DELETE FROM forms", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM system_components", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM form_submissions", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM form_submission_data", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM form_submission_versions", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM files", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM accounts", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM transactions", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM tasks", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM task_comments", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM process_logs", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM processes", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM process_definitions", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM task_definitions", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM system_reports", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM system_invoices", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM system_logs", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM system_workflows", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM user_roles", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM users WHERE username <> 'mattshigwedha@gmail.com'", Helper.GetDataSessionConnectionString(Session))
        Helper.ExecuteQuery("DELETE FROM AspNetUsers WHERE UserName <> 'mattshigwedha@gmail.com'", Helper.GetDataSessionConnectionString(Session))
    End Sub

    Public Shared Function ImportModuleLineItems(ByVal fileContent As String, ByVal mid As String, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities) As String
        Try
            If fileContent <> "" Then
                If mid <> "" Then
                    Dim midd = Guid.Parse(mid)
                    Dim m = db.modules.Single(Function(f) f.database_table = "module_items")
                    m.data_source = Helper.GetDataSessionConnectionString(Session)
                    Dim page = m.module_pages.First(Function(f) f.page_type_id = 1)
                    Dim count = 0
                    For Each line As String In fileContent.Split({vbCrLf, vbLf}, StringSplitOptions.None)
                        If count > 0 Then
                            ' Process each line
                            Dim l = line.Split(",")
                            Dim ct = l(2).ToString
                            Dim dt = l(3).ToString
                            Dim controlType = db.control_types.Single(Function(f) f.name = ct)
                            Dim dataType = db.data_types.Single(Function(f) f.name = dt)
                            Dim foregin = ""
                            If ct = "MODULE" And l(5) <> "" Then
                                Try
                                    Dim slug = l(5).ToString
                                    Dim fm = db.modules.Single(Function(f) f.database_table = slug)
                                    foregin = fm.id.ToString()
                                Catch ex As Exception

                                End Try

                            End If

                            Dim values As New Dictionary(Of String, String)
                            values.Add("sort_order", count.ToString())
                            values.Add("name", l(0))
                            values.Add("module_id", mid)
                            values.Add("placeholder", l(1))
                            values.Add("control_type_id", controlType.id.ToString())
                            values.Add("data_type_id", dataType.id.ToString())
                            If l(4) <> "" Then
                                values.Add("lenght", l(4))
                            End If
                            If foregin <> "" Then
                                values.Add("foreign_module_id", foregin)
                            End If

                            If l(6) <> "" Then
                                values.Add("dataenum", l(6))
                            End If
                            If l(7) <> "" Then
                                values.Add("datatable", l(7))
                            End If

                            Helper.CreateModulePageDataAPI(page, "", "", values, Session, values, Helper.GetDataSessionConnectionString(Session))

                        End If
                        count = count + 1
                    Next


                End If
            End If
            Return "Processed"
        Catch ex As Exception
            Return ex.Message & vbCrLf & JsonConvert.SerializeObject(ex)
        End Try

    End Function


    Public Shared Function ImportSystemItems(ByVal fileContent As String, ByVal mid As String, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities) As String
        Try
            If fileContent <> "" Then
                Dim m = db.modules.Single(Function(f) f.database_table = "module_items")
                m.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim page = m.module_pages.First(Function(f) f.page_type_id = 1)
                Dim count = 0
                Dim addModulePage = db.modules.Single(Function(f) f.database_table = "modules").module_pages.Where(Function(f) f.page_type_id = 1).First
                addModulePage.module.data_source = Helper.GetDataSessionConnectionString(Session)
                ''Check systems components
                Dim comps = New Dictionary(Of String, List(Of String))
                For Each line As String In fileContent.Split({vbCrLf, vbLf}, StringSplitOptions.None)
                    Try
                        If count > 0 And line <> "" Then
                            Dim l = line.Split(",")
                            Dim c = New List(Of String)
                            c.Add(l(0))
                            c.Add(l(1))
                            c.Add(l(2))
                            c.Add(l(3))
                            Try
                                comps.Add(l(0), c)
                                Helper.SystemLog("ImportSystemItems:System Components", "Detected: " & l(0) & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)

                            Catch ex As Exception
                                ''Helper.SystemLog("ImportSystemItems:System Components", "Exception: " & l(0) & vbCrLf & JsonConvert.SerializeObject(ex), "Info", Session)
                            End Try

                        End If
                    Catch ex As Exception
                        Helper.SystemLog("ImportSystemItems:System Components", "Exception: " & line, "Info", Session)

                    End Try

                    count = count + 1
                Next
                ''Create system components
                Helper.SystemLog("ImportSystemItems:System Components", "Count: " & comps.Count, "Info", Session)

                For Each c In comps
                    Dim values = c.Value
                    Dim name = values(0)
                    Dim code = values(1)
                    Dim icon = values(2)
                    Dim sort = CInt(values(3))
                    Helper.SystemLog("ImportSystemItems:System Components", "Browsing: " & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)

                    Try
                        Dim cc = db.system_components.Single(Function(f) f.name = name)
                        Helper.SystemLog("ImportSystemItems:System Components", "Existing: " & name & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)
                    Catch ex As Exception
                        Helper.SystemLog("ImportSystemItems:System Components", "To be added: " & name & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)
                        Dim cc As New system_components
                        cc.name = name
                        cc.code = code
                        cc.icon = icon
                        cc.sort_order = sort
                        cc.is_deleted = 0
                        cc.date_created = Date.Now
                        db.system_components.Add(cc)
                        Try
                            db.SaveChanges()
                            Helper.SystemLog("ImportSystemItems:System Components", "Added Success: " & name & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)
                        Catch ex1 As Exception
                            Helper.SystemLog("ImportSystemItems:System Components", "Adding Failure: " & name & vbCrLf & JsonConvert.SerializeObject(ex1), "Error", Session)
                        End Try

                    End Try
                Next
                ''Check modules
                count = 0
                Dim modus = New Dictionary(Of String, List(Of String))
                For Each line As String In fileContent.Split({vbCrLf, vbLf}, StringSplitOptions.None)

                    If count > 0 And line <> "" Then
                        Dim l = line.Split(",")
                        Dim c = New List(Of String)
                        c.Add(l(0))
                        c.Add(l(4))
                        c.Add(l(5))
                        c.Add(l(6))
                        c.Add(l(7))
                        c.Add(l(8))
                        Try
                            modus.Add(l(4), c)
                            Helper.SystemLog("ImportSystemItems:Module", "Detected: " & l(4) & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)

                        Catch ex As Exception
                        End Try

                    End If
                    count = count + 1
                Next
                ''Create system components
                Dim addedModules As New List(Of Guid)
                For Each c In modus
                    Helper.SystemLog("ImportSystemItems:Modules", "Browsing: " & JsonConvert.SerializeObject(c), "Info", Session)
                    Try
                        Dim values = c.Value
                        Dim comp = values(0)
                        Dim name = values(1)
                        Dim slug = values(2)
                        Dim icon = values(3)
                        Dim sort = CInt(values(4))
                        Dim type = values(5)
                        Helper.SystemLog("ImportSystemItems:Modules", "Browsing: " & name, "Info", Session)

                        Try
                            Dim cc = db.modules.Single(Function(f) f.database_table = slug)
                            Helper.SystemLog("ImportSystemItems:Module", "Existing: " & name & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)
                        Catch ex As Exception
                            Helper.SystemLog("ImportSystemItems:Module", "To be added: " & name & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)
                            Try

                                Dim vv As New Dictionary(Of String, String)
                                Dim sc = db.system_components.Where(Function(f) f.name = comp).First
                                Dim mt = db.module_types.Where(Function(f) f.module_type_name = type).First
                                vv.Add("system_component", sc.id.ToString())
                                vv.Add("name", name)
                                vv.Add("slug", slug)
                                vv.Add("database_table", slug)
                                vv.Add("sort_order", sort)
                                vv.Add("icon", icon)
                                vv.Add("module_type_id", mt.id.ToString())
                                vv.Add("is_show", "1")
                                vv.Add("is_active", "1")
                                vv.Add("version", "1")
                                vv.Add("unique_type", "1")

                                Dim uid = Helper.CreateModulePageDataAPI(addModulePage, "", "", vv, Session, vv, Helper.GetDataSessionConnectionString(Session), db, False)
                                Helper.SystemLog("ImportSystemItems:Module", "Added Success: " & name & vbCrLf & JsonConvert.SerializeObject(c), "Info", Session)
                                addedModules.Add(Guid.Parse(uid))
                            Catch ex1 As Exception
                                Helper.SystemLog("ImportSystemItems:Module", "Adding failure: " & name & vbCrLf & JsonConvert.SerializeObject(ex1), "Error", Session)

                            End Try

                        End Try
                    Catch ex As Exception
                        Helper.SystemLog("ImportSystemItems:Module", "Error: " & JsonConvert.SerializeObject(ex), "Error", Session)

                    End Try

                Next
                count = 0
                For Each line As String In fileContent.Split({vbCrLf, vbLf}, StringSplitOptions.None)
                    If count > 0 And line <> "" Then

                        Try
                            ' Process each line
                            Dim l = line.Split(",")

                            Dim name = l(9)
                            Dim database_table = l(5)


                            Dim ct = l(10).ToString
                            Dim dt = l(11).ToString
                            Dim controlType = db.control_types.Single(Function(f) f.name = ct)
                            Dim dataType = db.data_types.Single(Function(f) f.name = dt)
                            Dim foregin = ""
                            If ct = "MODULE" And l(15) <> "" Then
                                Try
                                    Dim slug = l(15).ToString
                                    Dim fm = db.modules.Single(Function(f) f.database_table = slug)
                                    foregin = fm.id.ToString()
                                Catch ex As Exception

                                End Try

                            End If
                            Try
                                Dim moduleID = db.modules.First(Function(f) f.database_table = database_table)

                                Try
                                    Dim mi = moduleID.module_items.Single(Function(f) f.name = name)

                                    Helper.SystemLog("ImportSystemItems:ModuleItems", "Existing: " & name & vbCrLf & line, "Info", Session)
                                Catch ex As Exception
                                    Helper.SystemLog("ImportSystemItems:ModuleItems", "New: " & name & vbCrLf & line, "Info", Session)
                                    Dim values As New Dictionary(Of String, String)
                                    values.Add("sort_order", l(13))
                                    values.Add("name", name)
                                    values.Add("module_id", moduleID.id.ToString())
                                    values.Add("placeholder", l(14))
                                    values.Add("control_type_id", controlType.id.ToString())
                                    values.Add("data_type_id", dataType.id.ToString())
                                    If l(12) <> "" Then
                                        values.Add("lenght", l(12))
                                    End If
                                    If foregin <> "" Then
                                        values.Add("foreign_module_id", foregin)
                                    End If

                                    If l(16) <> "" Then
                                        values.Add("dataenum", l(16))
                                    End If
                                    If l(17) <> "" Then
                                        values.Add("datatable", l(17))
                                    End If

                                    Helper.CreateModulePageDataAPI(page, "", "", values, Session, values, Helper.GetDataSessionConnectionString(Session), db, False)

                                    Helper.SystemLog("ImportSystemItems:ModuleItems", "Added Success: " & name & vbCrLf & line, "Info", Session)

                                End Try


                            Catch ex As Exception
                                Helper.SystemLog("ImportSystemItems:ModuleItems", "Added failure: " & name & vbCrLf & line, "Info", Session)

                            End Try


                        Catch ex As Exception
                            Helper.SystemLog("ImportSystemItems:ModuleItems", "Adding failure: " & line & vbCrLf & JsonConvert.SerializeObject(ex), "Error", Session)

                        End Try



                    End If
                    count = count + 1
                Next

                For Each i In addedModules

                    Helper.SystemLog("ImportSystemItems:Deploy", "Deploy: " & i.ToString(), "Info", Session)
                    Helper.DeployModule(i, Session)
                Next

            End If
            Return "Processed"
        Catch ex As Exception
            Return ex.Message & vbCrLf & JsonConvert.SerializeObject(ex)
        End Try

    End Function
    Public Shared Function ImportAllModuleItems(ByVal fileContent As String, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities) As String
        Try
            If fileContent <> "" Then
                Dim m = db.modules.Single(Function(f) f.database_table = "module_items")
                m.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim page = m.module_pages.First(Function(f) f.page_type_id = 1)
                page.module.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim count = 0
                Dim currentModule As String = ""
                Dim TheModule As String = ""

                Dim affectedModule As New Dictionary(Of String, Guid)

                Using reader As New StringReader(fileContent)
                    Using parser As New TextFieldParser(reader)

                        parser.TextFieldType = FieldType.Delimited
                        parser.SetDelimiters(",")
                        parser.HasFieldsEnclosedInQuotes = True

                        ' Read header
                        Dim headers() As String = Nothing
                        If Not parser.EndOfData Then
                            headers = parser.ReadFields()
                        End If

                        ' Read rows
                        While Not parser.EndOfData
                            If count > 0 Then
                                Dim l() As String = parser.ReadFields()

                                Dim name = l(1)
                                Dim module_name = l(0)


                                currentModule = module_name
                                If TheModule = "" Then
                                    TheModule = module_name
                                End If
                                Dim ct = l(4).ToString
                                Dim dt = l(5).ToString
                                Dim controlType = db.control_types.Single(Function(f) f.name = ct)
                                Dim dataType = db.data_types.Single(Function(f) f.name = dt)
                                Dim foregin = ""
                                If ct = "MODULE" And l(7) <> "" Then
                                    Try
                                        Dim slug = l(7).ToString
                                        Dim fm = db.modules.Single(Function(f) f.database_table = slug)
                                        foregin = fm.id.ToString()
                                        If fm.unique_type = "1" Then
                                            dataType = db.data_types.Single(Function(f) f.name = "Big Integer")
                                        End If
                                        If fm.unique_type = "2" Then
                                            dataType = db.data_types.Single(Function(f) f.name = "UNIQUEIDENTIFIER")
                                        End If

                                    Catch ex As Exception

                                    End Try

                                End If
                                Try
                                    Dim moduleID = db.modules.First(Function(f) f.name = module_name)
                                    moduleID.data_source = Helper.GetDataSessionConnectionString(Session)
                                    Try
                                        affectedModule.Add(moduleID.database_table, moduleID.id)
                                    Catch ex As Exception

                                    End Try
                                    Try
                                        Dim mi = moduleID.module_items.Single(Function(f) f.name = name)

                                        Helper.SystemLog("ImportSystemItems:ModuleItems", "Existing: " & name & vbCrLf, "Info", Session, db)
                                    Catch ex As Exception
                                        Helper.SystemLog("ImportSystemItems:ModuleItems", "New: " & name & vbCrLf, "Info", Session, db)
                                        Dim values As New Dictionary(Of String, String)
                                        values.Add("sort_order", l(2))
                                        values.Add("name", name)
                                        values.Add("module_id", moduleID.id.ToString())
                                        values.Add("placeholder", l(3))
                                        values.Add("control_type_id", controlType.id.ToString())
                                        If Not foregin Is Nothing Then
                                            values.Add("data_type_id", dataType.id.ToString())
                                        Else
                                            values.Add("data_type_id", dataType.id.ToString())
                                        End If


                                        If dt = "Text" Then
                                            values.Add("length", "varchar(MAX)")
                                        End If
                                        If dt = "String" Then
                                            values.Add("length", "Max")
                                        End If
                                        If dt = "Decimal" Then
                                            values.Add("length", "18,2")
                                        End If
                                        'If l(6) <> "" Then
                                        '    Dim lenght = ""
                                        '    'If l(6) = "decimal(10,2)" Then
                                        '    '    lenght = "10,2"
                                        '    'End If
                                        '    'If l(6) = "decimal(12,2)" Then
                                        '    '    lenght = "12,2"
                                        '    'End If
                                        '    'If l(6) = "decimal(10,0)" Then
                                        '    '    lenght = "10,0"
                                        '    'End If
                                        '    'If l(6) = "decimal(12,0)" Then
                                        '    '    lenght = "12,0"
                                        '    'End If
                                        '    If l(6) = "decimal(18,2)" Then
                                        '        lenght = "18,2"
                                        '    End If
                                        '    If l(6) = "decimal(18,0)" Then
                                        '        lenght = "18,0"
                                        '    End If
                                        '    If l(6) = "varchar(MAX)" Then
                                        '        lenght = "Max"
                                        '    End If
                                        '    values.Add("lenght", lenght)
                                        'End If
                                        If foregin <> "" Then
                                            values.Add("foreign_module_id", foregin)
                                        End If

                                        If l(8) <> "" Then
                                            values.Add("dataenum", l(8))
                                        End If
                                        If l(9) <> "" Then
                                            values.Add("datatable", l(9))
                                        End If

                                        Helper.CreateModulePageDataAPI(page, "", "", values, Session, values, Helper.GetDataSessionConnectionString(Session), db, False, False)

                                        Helper.SystemLog("ImportSystemItems:ModuleItems", "Added Success: " & name & vbCrLf, "Info", Session, db)

                                    End Try


                                Catch ex As Exception
                                    Helper.SystemLog("ImportSystemItems:ModuleItems", "Added failure: " & name & vbCrLf, "Info", Session, db)
                                    Helper.SystemLog("ImportSystemItems:ModuleItems", ex.Message, "Info", Session, db)
                                    Helper.SystemLog("ImportSystemItems:ModuleItems", ex.StackTrace, "Info", Session, db)

                                End Try

                            End If

                            If TheModule = currentModule Then
                                count = count + 1
                            Else
                                count = 1
                            End If

                        End While

                    End Using
                End Using

                For Each i In affectedModule

                    Helper.SystemLog("ImportSystemItems:Deploy", "Deploy: " & i.ToString(), "Info", Session, db)
                    Helper.DeployModule(i.Value, Session, db)
                Next

            End If
            Return "Processed"
        Catch ex As Exception
            Return ex.Message & vbCrLf & JsonConvert.SerializeObject(ex)
        End Try

    End Function

    Public Shared Function ImportAllModules(ByVal fileContent As String, ByVal Session As Dictionary(Of String, Object), ByVal db As BSABEntities) As String
        Try
            If fileContent <> "" Then
                Dim m = db.modules.Single(Function(f) f.database_table = "modules")
                m.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim page = m.module_pages.First(Function(f) f.page_type_id = 1)
                Dim count = 0
                Using reader As New StringReader(fileContent)
                    Using parser As New TextFieldParser(reader)

                        parser.TextFieldType = FieldType.Delimited
                        parser.SetDelimiters(",")
                        parser.HasFieldsEnclosedInQuotes = True

                        ' Read header
                        Dim headers() As String = Nothing
                        If Not parser.EndOfData Then
                            headers = parser.ReadFields()
                        End If

                        ' Read rows
                        While Not parser.EndOfData
                            If count > 0 Then
                                Dim l() As String = parser.ReadFields()

                                Dim name = l(0)
                                Dim moduleType = l(1)
                                Dim icon = l(2)
                                Dim is_active = l(3)
                                Dim sort_order = l(4)
                                Dim description = l(5)
                                Dim is_show = l(6)
                                Dim system_component = l(7)
                                Dim database_table = If(l(8), "").Trim()
                                Dim sc As system_components
                                Try
                                    sc = db.system_components.Single(Function(f) f.name = system_component)
                                Catch ex As Exception
                                End Try

                                Try
                                    Try
                                        Dim mi = db.modules.Single(Function(f) f.name = name And f.database_table = database_table)
                                        Helper.SystemLog("ImportSystemItems:Modules", "Existing: " & name, "Info", Session, db)
                                    Catch ex As Exception
                                        Helper.SystemLog("ImportSystemItems:Modules", "New: " & name, "Info", Session, db)
                                        Dim values As New Dictionary(Of String, String)
                                        values.Add("name", name)
                                        values.Add("module_type_id", moduleType)
                                        values.Add("icon", icon)
                                        values.Add("is_active", is_active)
                                        values.Add("sort_order", sort_order)
                                        values.Add("description", description)
                                        values.Add("is_show", is_show)
                                        If Not sc Is Nothing Then
                                            values.Add("system_component", sc.id.ToString())
                                        Else
                                            values.Add("system_component", "0")
                                        End If

                                        values.Add("database_table", database_table)
                                        values.Add("slug", database_table)
                                        values.Add("version", "1")
                                        values.Add("unique_type", "1")


                                        Helper.CreateModulePageDataAPI(page, "", "", values, Session, values, Helper.GetDataSessionConnectionString(Session), db, False, False)

                                        Helper.SystemLog("ImportSystemItems:Modules", "Added Success: " & name, "Info", Session, db)

                                    End Try


                                Catch ex As Exception
                                    Helper.SystemLog("ImportSystemItems:Modules", "Added failure: " & name, "Info", Session, db)
                                    Helper.SystemLog("ImportSystemItems:Modules", ex.Message, "Info", Session, db)
                                    Helper.SystemLog("ImportSystemItems:Modules", ex.StackTrace, "Info", Session, db)

                                End Try

                            End If


                            count = count + 1
                        End While

                    End Using
                End Using
            End If
            Return "Processed"
        Catch ex As Exception
            Return ex.Message & vbCrLf & JsonConvert.SerializeObject(ex)
        End Try

    End Function

    Public Shared Function InsertModuleData(ByVal m As [module], ByVal data As List(Of FormValue)) As String
        Try
            Dim query As String = ""
            query = query & "INSERT INTO  " & m.database_table & " ("
            For Each i In m.module_items
                For Each ii In data
                    If ii.Name = i.database_column Then
                        query = query & "[" & i.database_column & "],"
                    End If
                Next

                'If i.control_types.name = "DOCUMENT" Then
                '    query = query & "[" & i.database_column & "],"
                'End If

            Next
            query = query & ") "
            query = query.Replace(",) ", ") ")
            query = query & "VALUES("
            Dim count = 1
            For Each i In m.module_items

                For Each ii In data
                    If ii.Name = i.database_column Then
                        query = query & "@param_" & count.ToString & ","
                        count = count + 1
                    End If
                Next
                'If i.control_types.name = "DOCUMENT" Then
                '    query = query & "@param_" & count.ToString & ","
                '    count = count + 1
                'End If
            Next
            query = query & ") "
            query = query.Replace(",) ", "); SELECT SCOPE_IDENTITY(); ")
            Dim conn As New SqlConnection(GetConnectionString(m))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)

            count = 1
            For Each i In m.module_items
                For Each ii In data
                    If ii.Name = i.database_column Then
                        cmd.Parameters.AddWithValue("@param_" & count.ToString, ii.Value)

                        Try
                            log(i.database_column & " - " & ii.Value.ToString)
                        Catch ex As Exception
                            log(i.database_column & " - UNABLE TO LOG VALUE")
                        End Try
                        count = count + 1
                    End If
                Next

                'If i.control_types.name = "DOCUMENT" Then
                '    cmd.Parameters.AddWithValue("@param_" & count.ToString, i.default_value)
                '    count = count + 1
                'End If
            Next
            log(query)
            conn.Open()
            Dim identity = cmd.ExecuteScalar()
            conn.Close()
            'Auto Generate Sub Module
            For Each i In m.module_items.Where(Function(f) f.control_types.name = "SUB-MODULE")

                Try
                    Dim db As New BSABEntities

                    Dim mm As New [module]

                    mm.parent_module_id = CInt(identity)
                    mm.name = "sub_module_" & identity.ToString
                    mm.module_type_id = 4
                    mm.slug = m.name
                    mm.database_table = m.name
                    mm.is_active = True
                    mm.is_show = True
                    mm.version = 0
                    mm.sort_order = 0
                    For Each ii In m.module_items
                        For Each iii In data
                            If iii.Name = ii.module.alias Then
                                mm.page_title = iii.Value
                            End If
                        Next


                    Next

                    db.modules.Add(m)

                    db.SaveChanges()


                    query = "UPDATE " & mm.database_table & " SET " & i.database_column & " = '" & mm.id.ToString & "' WHERE id = '" & identity.ToString & "'"

                    conn = New SqlConnection(GetConnectionString(m))
                    cmd = New SqlCommand(query, conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()

                    query = "CREATE TABLE [dbo].[" & mm.database_table & "]( "
                    If mm.unique_type = 1 Then
                        query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
                    End If
                    If mm.unique_type = 2 Then
                        query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
                    End If
                    query = query & "[module] [UNIQUEIDENTIFIER] NULL,"
                    query = query & "[data] [varchar](MAX) NULL,"

                    query = query & "[note] [varchar](MAX) NULL ,"
                    query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
                    query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
                    query = query & "[created_by] [bigint] NULL,"
                    query = query & "[date_updated] [datetime] NULL,"
                    query = query & "[updated_by] [bigint] NULL"
                    query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"


                    conn = New SqlConnection(GetConnectionString(m))
                    cmd = New SqlCommand(query, conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()




                Catch ex As Exception

                End Try


            Next
            Dim subref As List(Of SubReference) = New List(Of SubReference)
            Dim child_data As Integer
            Dim child_module As Integer
            For Each i In m.module_items
                If i.control_types.name = "MODULE" Then



                    If Not i.foreign_module_id Is Nothing Then
                        For Each ii In i.module1.module_items
                            If ii.control_types.name = "SUB-MODULE" Then
                                Try
                                    Dim db As New BSABEntities
                                    Dim target_module = GetFieldValue(i.module1.database_table, ii.database_column, "id", GetFieldValue(m.database_table, i.database_column, "id", identity, m), m)

                                    Dim iid = Guid.Parse(target_module)
                                    Dim tt = db.modules.Single(Function(f) f.id = iid)
                                    'Create Sub Data
                                    query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES('" & m.id.ToString() & "', '" & identity & "', 0); SELECT SCOPE_IDENTITY();"

                                    conn = New SqlConnection(GetConnectionString(m))
                                    cmd = New SqlCommand(query, conn)
                                    conn.Open()
                                    Dim iidentity = cmd.ExecuteScalar()
                                    conn.Close()
                                    Dim sr As New SubReference
                                    sr.data = iidentity
                                    sr.module = tt.id.ToString
                                    sr.field = i.id.ToString

                                    child_data = iidentity
                                    child_module = tt.id.ToString
                                    subref.Add(sr)
                                    Helper.log("SUB MODULE INSERTED: " & iidentity)
                                Catch ex As Exception
                                    Helper.log("SUB MODULE ERROR: " & ex.Message)
                                End Try


                            End If
                        Next
                    End If
                End If

            Next
            If subref.Count <> 0 Then
                query = "UPDATE " & m.database_table & " SET child_module = '" & child_module & "', child_data = '" & child_data & "', note = '" & JsonConvert.SerializeObject(subref) & "' WHERE id = '" & identity & "'"

                conn = New SqlConnection(GetConnectionString(m))
                cmd = New SqlCommand(query, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            End If

            Return identity

        Catch ex As Exception
            log(ex.ToString)
            Return Nothing
        End Try



    End Function
    Public Shared Function dtTableToCSV(dt As DataTable, Optional headers As Boolean = True, Optional delim As String = ",") As String
        Dim txt As String = ""

        Dim n = 0
        If headers = True Then
            For Each column As DataColumn In dt.Columns
                If n = 0 Then
                    txt += column.ColumnName
                Else
                    txt += delim + column.ColumnName
                End If
                n += 1
            Next
        End If
        txt += vbCrLf
        n = 0
        For Each row As DataRow In dt.Rows
            Dim line As String = ""

            For Each column As DataColumn In dt.Columns
                line += delim & Chr(34) & row(column.ColumnName).ToString() & Chr(34)
            Next
            If dt.Rows.Count - 1 = n Then
                txt += line.Substring(1)
            Else
                txt += line.Substring(1) & vbCrLf
            End If
            n += 1
        Next
        Return txt
    End Function
    Public Shared Function GetQueryDataTable(ByVal query As String) As DataTable

        Dim conn As New SqlConnection(GetConnectionString())
        conn.Open()
        Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        conn.Close()


        Return dt
    End Function

    Public Shared Function GetQueryDataTable(ByVal query As String, ByVal connectonString As String) As DataTable

        Dim cString = ""
        If connectonString.StartsWith("Server=") Then
            cString = connectonString
        Else
            cString = ConfigurationManager.AppSettings(connectonString)
        End If

        Dim conn As New SqlConnection(cString)
        conn.Open()
        Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        conn.Close()


        Return dt
    End Function
    Public Shared Function GetQueryDataTable(ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As DataTable
        Try
            Dim cString = Helper.GetDataSessionConnectionString(Session)


            Dim conn As New SqlConnection(cString)
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            conn.Close()


            Return dt
        Catch ex As Exception
            Helper.SystemLog("GetQueryDataTable:Error", query, "Error", Session)
            Return Nothing
        End Try

    End Function
    Public Shared Function GetModuleData(ByVal m As [module], ByVal where As String, Optional orderBy As String = "", Optional limit As String = "100") As DataTable

        Dim conn As New SqlConnection(GetConnectionString(m))
        conn.Open()

        If where = "" Then
            where = " WHERE is_deleted = 0 "
        Else
            where = " WHERE " & where & " AND is_deleted = 0 "
        End If

        Dim limit_statement = ""

        If limit <> Helper.GetAppSetting("PAGINATION_MAX") And limit <> "" Then
            limit_statement = " AND id NOT IN(SELECT TOP " & limit & " id FROM " & m.database_table & " )"
        End If





        where = where & " " & orderBy

        Dim sql = "SELECT TOP " & Helper.GetAppSetting("PAGINATION_MAX") & " * FROM " & m.database_table & " " & where & " " & limit_statement
        Helper.log("SQL : " & sql)
        Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        conn.Close()


        Return dt
    End Function

    Public Shared Function GetModuleData(ByVal m As [module], ByVal where As String, ByVal Session As Dictionary(Of String, Object), Optional orderBy As String = "", Optional limit As String = "100") As DataTable
        Dim sql = ""
        Try
            Dim conn As New SqlConnection(GetConnectionString(m))
            conn.Open()

            If where = "" Then
                where = " WHERE is_deleted = 0 "
            Else
                where = " WHERE " & where & " AND is_deleted = 0 "
            End If

            Dim limit_statement = ""

            If limit <> Helper.GetAppSetting("PAGINATION_MAX") And limit <> "" Then
                limit_statement = " AND id NOT IN(SELECT TOP " & limit & " id FROM " & m.database_table & " )"
            End If





            where = where & " " & orderBy

            sql = "SELECT TOP " & Helper.GetAppSetting("PAGINATION_MAX") & " * FROM " & m.database_table & " " & where & " " & limit_statement
            Helper.SystemLog("GetModuleData:Query", "SQL: " & sql, "Info", Session)
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            conn.Close()


            Return dt
        Catch ex As Exception
            Helper.SystemLog("GetModuleData:Query", "SQL: " & sql, "Error", Session)
            Helper.SystemLog("GetModuleData:Query", "Exception: " & ex.Message, "Error", Session)
        End Try

    End Function

    Public Shared Function IsInRole(ByVal userRoles As String, ByVal roles As String) As Boolean

        Dim InRole As Boolean = False

        If Not userRoles Is Nothing And Not roles Is Nothing Then
            If userRoles <> "" And roles <> "" Then
                For Each sr In userRoles.Split(",")
                    For Each r In roles.Split(",")
                        If sr = r Then
                            InRole = True
                        End If
                    Next
                Next
            Else
                InRole = False
            End If
        Else
            InRole = False
        End If

        Return True
    End Function

    Public Shared Function IsInRole(ByVal Session As Dictionary(Of String, Object), ByVal page As module_pages) As Boolean

        Dim InRole As Boolean = False

        If page.module.module_type_id = 1 Then
            InRole = True
        End If
        Try
            If Not page.permissions Is Nothing And page.permissions <> String.Empty Then
                Dim roles = page.permissions
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    Dim userRoles = Session("CURRENT_USER_ROLES")
                    If Not roles Is Nothing Then
                        If roles <> "" Then
                            For Each sr In userRoles.Split(",")
                                For Each r In roles.Split(",")
                                    If sr = r Then
                                        InRole = True
                                    End If
                                Next
                            Next
                        Else
                            InRole = False
                        End If
                    Else
                        InRole = False
                    End If
                Else
                    InRole = False
                End If
            Else
                InRole = True
            End If
        Catch ex As Exception
            IsInRole = True
        End Try
        Return InRole
    End Function

    Public Shared Function GetModuleCode(ByVal m As [module]) As String
        Dim value = ""
        For Each v In m.name.Split(" ")
            value = value & v.Substring(0, 1)
        Next
        Return value
    End Function
    Public Shared Function GetFormItems(ByVal page As module_pages, ByVal autoCols As Boolean, ByVal cols As Integer, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal data_row As DataRow, ByVal prefix As String, ByVal size As Integer, ByVal hiddens As List(Of FormValue)) As List(Of module_page_items)
        Dim listItem As New List(Of module_page_items)
        If autoCols And cols = 1 Then
            Dim c = 1
            Dim r = 1
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name <> "LONG-TEXT" And f.control_types.name <> "WYSIWYG" And f.control_types.name <> "FILE-UPLOAD" And f.control_types.name <> "IMAGE" And f.control_types.name <> "DOCUMENT" And f.control_types.name <> "PAYMENT" And f.control_types.name <> "MULTIPLE-DROPDOWN")).OrderBy(Function(f) f.row)


                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = i.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If

                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = i.module_items.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If

                End If
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If i.module_items.database_column = h.Name Then
                            display = False
                        End If
                    Next
                End If


                If display Then
                    i.col = c
                    i.row = r
                    listItem.Add(i)
                    c = c + 1
                    If c > (4 / size) Then
                        c = 1
                        r = r + 1
                    End If
                End If

            Next
            r = r + 1
            Dim onOff = False
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name = "MULTIPLE-DROPDOWN")).OrderBy(Function(f) f.row)
                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = i.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = i.module_items.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                End If
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If i.module_items.database_column = h.Name Then
                            display = False
                        End If
                    Next
                End If
                If display Then
                    i.col = c
                    i.row = r
                    i.colspan = (4 / size)
                    listItem.Add(i)
                End If
            Next
            r = r + 1
            onOff = False
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name = "LONG-TEXT")).OrderBy(Function(f) f.row)
                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = i.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = i.module_items.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                End If
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If i.module_items.database_column = h.Name Then
                            display = False
                        End If
                    Next
                End If
                If display Then
                    i.col = c
                    i.row = r
                    i.colspan = (2 / size)
                    listItem.Add(i)
                End If
            Next
            r = r + 1
            onOff = False
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name = "WYSIWYG")).OrderBy(Function(f) f.row)
                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = i.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = i.module_items.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                End If
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If i.module_items.database_column = h.Name Then
                            display = False
                        End If
                    Next
                End If
                If display Then
                    i.col = c
                    i.row = r
                    i.colspan = 4 / size
                    listItem.Add(i)
                End If
            Next
            r = r + 1
            onOff = False
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name = "FILE-UPLOAD" Or f.control_types.name = "IMAGE" Or f.control_types.name = "DOCUMENT")).OrderBy(Function(f) f.row)

                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = i.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = i.module_items.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If

                End If
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If i.module_items.database_column = h.Name Then
                            display = False
                        End If
                    Next
                End If
                If display Then
                    i.col = c
                    i.row = r
                    i.colspan = (2 / size)
                    listItem.Add(i)
                End If
            Next
            r = r + 1
            onOff = False
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name = "PAYMENT")).OrderBy(Function(f) f.row)

                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = i.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = i.module_items.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If

                End If
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If i.module_items.database_column = h.Name Then
                            display = False
                        End If
                    Next
                End If
                If display Then
                    i.col = c
                    i.row = r
                    i.colspan = (2 / size)
                    listItem.Add(i)
                End If
            Next
        Else
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)

                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = i.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = i.module_items.condition
                        If Not data_row Is Nothing Then
                            condition = Helper.ParseQueryHtml(i.module_items.module, data_row, condition, Session, Form)
                        Else
                            condition = Helper.ParseQueryFromFormHtml(i.module_items.module, Session, Form, condition, prefix)
                        End If
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                    End If
                End If
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If i.module_items.database_column = h.Name Then
                            display = False
                        End If
                    Next
                End If
                If display Then
                    listItem.Add(i)
                End If
            Next
        End If
        Return listItem
    End Function
    Public Shared Function ExecuteQuery(ByVal query As String, ByVal connectionString As String) As Boolean
        Dim conn As New SqlConnection(connectionString)
        Dim exec = False
        Try
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            Helper.log(query)
            cmd = New SqlCommand(query, conn)
            conn.Open()
            Dim exc = cmd.ExecuteNonQuery()


            If exc = 1 Then
                exec = True
            Else
            End If
        Catch ex As Exception
        Finally
            conn.Close()
        End Try

        Return exec
    End Function
    Public Shared Function ExecuteQuery(ByVal query As String, ByVal connectionString As String, ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim conn As New SqlConnection(connectionString)
        Dim exec = False
        Try


            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            Helper.log(query)
            cmd = New SqlCommand(query, conn)
            conn.Open()
            Dim exc = cmd.ExecuteNonQuery()


            If exc = 1 Then
                exec = True
                Helper.SystemLog("ExecuteQuery: Success", "Success", "Info", Session)
            Else
                Helper.SystemLog("ExecuteQuery: Failed", "Success", "Info", Session)
            End If
        Catch ex As Exception
            Helper.SystemLog("ExecuteQuery: Failed", query, "Error", Session)
            Helper.SystemLog("ExecuteQuery: Failed", ex.Message, "Error", Session)
        Finally
            conn.Close()
        End Try

        Return exec
    End Function


    Public Shared Function TableHasColumn(ByVal m As [module], ByVal columnName As String, ByVal Session As Dictionary(Of String, Object)) As Boolean
        If Helper.ExecuteCondition("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "' AND syscolumns.name = '" & columnName & "'", Session) Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Shared Function TableHasColumn(ByVal m As [module], ByVal columnName As String, ByVal connectionString As String) As Boolean
        If Helper.ExecuteCondition("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "' AND syscolumns.name = '" & columnName & "'", connectionString) Then
            Return True
        Else
            Return False
        End If
    End Function
    Public Shared Function ExecuteInsertQuery(ByVal query As String) As Object
        Dim conn As New SqlConnection(GetConnectionString())

        Try

            Dim identity As Object
            Dim cmd As SqlCommand = New SqlCommand(query, conn)

            cmd = New SqlCommand(query, conn)
            conn.Open()
            identity = cmd.ExecuteScalar()
            Return identity
        Catch ex As Exception
            Return Nothing
        Finally
            conn.Close()
        End Try


    End Function
    Public Shared Function ExecuteInsertQuery(ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As Object
        Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))

        Try

            query = query & ";SELECT SCOPE_IDENTITY();"

            Dim identity As Object
            Dim cmd As SqlCommand = New SqlCommand(query, conn)

            cmd = New SqlCommand(query, conn)
            conn.Open()
            identity = cmd.ExecuteScalar()
            Helper.SystemLog("ExecuteInsertQuery: ID = " & identity, query, "Info", Session)
            Return identity
        Catch ex As Exception
            Helper.SystemLog("ExecuteInsertQuery: Failed", query, "Error", Session)
            Helper.SystemLog("ExecuteInsertQuery: Failed", ex.Message, "Error", Session)
            Return ex.Message
        Finally
            conn.Close()
        End Try


    End Function


    Public Shared Function GetFormEntity(ByVal form As form, ByRef db As BSABEntities) As entity
        Try
            Return db.entities.Single(Function(f) f.id = form.entity)
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Shared Function IsFormOwner(ByVal submission As form_submissions, ByRef db As BSABEntities) As Boolean
        Dim isOwner = False
        Try
            Dim userID = CInt(HttpContext.Current.Session("CURRENT_USER_ID"))



            Dim user = db.user_profiles.Where(Function(f) f.user = userID)
            For Each u In user
                Try
                    Dim form = db.forms.Single(Function(f) f.id = submission.form And f.entity = u.entity)
                    isOwner = True
                Catch ex As Exception
                End Try

            Next
        Catch ex As Exception
        End Try
        Return isOwner
    End Function

    Public Shared Function IsLoggedIn() As Boolean
        If Not HttpContext.Current.Session("CURRENT_USER_ID") Is Nothing Then
            Return True
        Else
            Return False
        End If
    End Function


    Public Shared Function HasUserProfile() As Boolean
        If IsLoggedIn() Then
            If Not HttpContext.Current.Session("USER_PROFILE_ID") Is Nothing Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function
    Public Shared Function IsFormDataOwner(ByVal submission As form_submissions, ByRef db As BSABEntities) As Boolean
        Dim isOwner = False
        Try
            Dim userID = CInt(HttpContext.Current.Session("CURRENT_USER_ID"))
            Dim user = db.user_profiles.Where(Function(f) f.user = userID And f.entity = submission.entity)
            For Each u In user
                isOwner = True
            Next

        Catch ex As Exception

        End Try
        Return isOwner
    End Function

    Public Shared Function IsAdmin(ByRef db As BSABEntities) As Boolean
        Dim admin = False
        Dim email = System.Web.HttpContext.Current.User.Identity.Name
        Try
            Dim userID = CInt(HttpContext.Current.Session("CURRENT_USER_ID"))
            If db.users.First(Function(f) f.id = userID).is_admin Then
                admin = True
            End If
        Catch ex As Exception
        End Try
        Return admin
    End Function
    Public Shared Function IsAdmin(ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim admin = False
        If Session("USER_IS_ADMIN").ToString() = "1" Then
            admin = True
        End If
        If Session("USER_IS_ADMIN").ToString() = "True" Then
            admin = True
        End If
        Return admin
    End Function
    Public Shared Function IsEntityUserIndividual(ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim admin = False

        If Session.ContainsKey("CURRENT_USER_ENTITY_PROFILE_TYPE") Then
            If Session.Item("CURRENT_USER_ENTITY_PROFILE_TYPE").ToString() = "Individual" Then
                admin = True
            End If
        End If
        Return admin
    End Function
    Public Shared Function IsEntityUserCompany(ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim admin = False

        If Session.ContainsKey("CURRENT_USER_ENTITY_PROFILE_TYPE") Then
            If Session.Item("CURRENT_USER_ENTITY_PROFILE_TYPE").ToString() = "Company" Then
                admin = True
            End If
        End If
        Return admin
    End Function
    Public Shared Function IsAdmin(ByRef db As BSABEntities, ByVal userID As Integer) As Boolean
        Dim admin = False
        Try
            If db.users.First(Function(f) f.id = userID).is_admin Then
                admin = True
            End If
        Catch ex As Exception
        End Try
        Return admin
    End Function
    Public Shared Sub SetSweetNotifySuccess(ByVal message As String)
        HttpContext.Current.Session.Add("SweetMessage", message)
        HttpContext.Current.Session.Add("SweetStatus", "success")

    End Sub
    Public Shared Sub SetSweetNotifyDanger(ByVal message As String)
        HttpContext.Current.Session.Add("SweetMessage", message)
        HttpContext.Current.Session.Add("SweetStatus", "Error")

    End Sub
    Public Shared Sub SetSweetNotifyWarning(ByVal message As String)
        HttpContext.Current.Session.Add("SweetMessage", message)
        HttpContext.Current.Session.Add("SweetStatus", "warning")

    End Sub
    Public Shared Sub SetSweetNotifyInfo(ByVal message As String)
        HttpContext.Current.Session.Add("SweetMessage", message)
        HttpContext.Current.Session.Add("SweetStatus", "info")

    End Sub

    Public Shared Function GetDatabaseTableColumns(ByVal tableName As String) As List(Of String)
        Dim c As List(Of String) = New List(Of String)
        Try
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("DB"))
            Dim a As SqlDataAdapter = New SqlDataAdapter("Select syscolumns.name As [Column],syscolumns.xusertype As [Type],sysobjects.xtype As [Objtype] from  sysobjects inner join syscolumns On sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & tableName & "'", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)


            For Each row As DataRow In dt.Rows
                c.Add(row("Column"))
            Next row
        Catch ex As Exception
            Helper.log("GetDatabaseTableColumns: " & tableName)
            Helper.log("GetDatabaseTableColumns: " & ex.Message)
            Helper.log("GetDatabaseTableColumns: " & ex.StackTrace)
        End Try
        Return c
    End Function

    Public Shared Function GetModuleItemValueFromSource(ByVal source As ModuleItemSource) As String

        Dim value = ""

        If source.Type = "API" Then

            If source.Method = "POST" Then
                Dim myReq As HttpWebRequest
                Dim myResp As HttpWebResponse
                myReq = HttpWebRequest.Create(source.Url)
                myReq.Method = "POST"
                myReq.ContentType = source.ContentType
                myReq.Headers.Add("Postman-Token", "b85e0721-7144-4951-8f28-4383dbdfa932,588a5eb4-4a00-4d4f-80f2-15db3823f570")
                Dim myData As String = JsonConvert.SerializeObject(source.Parameter)
                myReq.GetRequestStream.Write(System.Text.Encoding.UTF8.GetBytes(myData), 0, System.Text.Encoding.UTF8.GetBytes(myData).Count)
                myResp = myReq.GetResponse
                Dim myreader As New System.IO.StreamReader(myResp.GetResponseStream)
                Dim resp = myreader.ReadToEnd
                Helper.log("Sourcing: " & JsonConvert.SerializeObject(source))
                Helper.log("Response: " & resp)
                Try
                    Dim r = JsonConvert.DeserializeObject(Of ResponseAPI)(resp)
                    If r.status = "success" Then
                        Dim dick = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(JsonConvert.SerializeObject(r.data))
                        If Not dick Is Nothing Then
                            If dick.ContainsKey(source.ValueField) Then
                                value = dick(source.ValueField).ToString()
                            End If
                        End If
                    End If
                Catch ex As Exception
                    Helper.log("Response: Exp: " & ex.Message)
                    Helper.log("Response: Exp: " & ex.StackTrace)
                End Try




            End If


        End If


        Return value

    End Function

    Public Shared Function PostJson(ByVal url As String, ByVal postBody As String) As String
        Try

            Helper.log("Post Json: " & url & vbCrLf)
            Helper.log("Post Json: " & postBody & vbCrLf)



        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Public Shared Function LoadDataSQL(ByVal m As [module], ByVal query As String) As DataTable




        Try
            Dim conn As New SqlConnection(GetConnectionString(m))
            conn.Open()

            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            Dim count = 0
            Dim update_query = "SELECT * FROM " & m.database_table & " WHERE "
            For Each col In dt.Columns
                count = count + 1
                update_query = update_query & col.ToString & " = @param " & count.ToString
            Next

            For Each f In m.module_items
                For Each col In dt.Columns
                    If f.database_column = col.ToString Then

                    End If
                Next
            Next

            For Each row In dt.Rows
                For Each f In m.module_items

                Next
            Next
            conn.Close()

            Return dt
        Catch ex As Exception
            Return Nothing
        End Try


    End Function

    Public Shared Function CreateForm(ByVal db As BSABEntities, ByVal name As String, ByVal reference As String, ByVal entities As String, ByVal entityGroups As String, ByVal forms As String, ByVal formDate As String, ByVal formDueDate As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim sId As String = ""
        Dim responseMessage As String = ""
        Try
            ''Loop Forms
            For Each fm In forms.Split(",")

                Try
                    Dim formID = Guid.Parse(fm)
                    Helper.SystemLog("CreateForm", "Incoming form creation: " & fm, "Info", Session)
                    Dim formType = db.forms.Single(Function(f) f.id = formID)
                    Helper.SystemLog("CreateForm", "Form: " & formType.name, "Info", Session)
                    If Not entities Is Nothing And entities <> "" Then

                        For Each entity In entities.Split(",")

                            Dim formSubmission As New form_submissions
                            formType.current_seq_number = formType.current_seq_number + 1
                            Dim cr = 100000 + formType.current_seq_number
                            Dim cr1 = cr.ToString.Substring(1)
                            formSubmission.form = formType.id
                            formSubmission.entity = CInt(entity)
                            formSubmission.name = name
                            formSubmission.reporting_date = Date.Parse(formDate)
                            formSubmission.due_date = Date.Parse(formDueDate)
                            formSubmission.creator = CInt(Session("CURRENT_USER_ID"))
                            formSubmission.status = 1
                            formSubmission.created_on = Date.Now
                            formSubmission.date_created = Date.Now
                            formSubmission.is_deleted = 0
                            'If Not Request.Form("formDefaults") Is Nothing And Request.Form("formDefaults") <> "" Then
                            '    Dim df = Request.Form("formDefaults")
                            '    formSubmission.system_defaults = df
                            'End If
                            formSubmission.reference = formType.form_prefix & "" & cr1

                            db.form_submissions.Add(formSubmission)
                            db.SaveChanges()

                            sId = formSubmission.id.ToString
                            Helper.SystemLog("CreateForm", "Submission pack: " & sId, "Info", Session)


                            Dim formSubmissionVersion As New form_submission_versions
                            formSubmissionVersion.is_deleted = 0
                            formSubmissionVersion.date_created = Date.Now
                            formSubmissionVersion.created_by = CInt(Session("CURRENT_USER_ID"))
                            formSubmissionVersion.created_on = Date.Now
                            formSubmissionVersion.form_submission = formSubmission.id
                            formSubmissionVersion.status = 1
                            formSubmissionVersion.version = 1
                            formSubmissionVersion.version_name = "Version 1.0"
                            formSubmissionVersion.creator = CInt(Session("CURRENT_USER_ID"))


                            db.form_submission_versions.Add(formSubmissionVersion)
                            db.SaveChanges()
                            Dim spID = formSubmissionVersion.id
                            Helper.SystemLog("CreateForm", "Submission pack version: " & spID, "Info", Session)

                            'Loop throug form sections
                            Dim dataDick As New Dictionary(Of String, String)
                            For Each ff In db.forms.Where(Function(f) f.form1 = formType.id And f.is_deleted = False)
                                Helper.SystemLog("CreateForm", "Form Section Found: " & ff.name, "Info", Session)
                                'Loop through form section forms

                                For Each fff In db.forms.Where(Function(f) f.form1 = ff.id And f.is_deleted = False)
                                    Helper.SystemLog("CreateForm", "Form Section Form Found: " & fff.name, "Info", Session)
                                    If Not fff.module_page Is Nothing And fff.module_page <> Guid.Empty Then
                                        Dim mp = db.module_pages.Single(Function(f) f.id = fff.module_page)
                                        mp.module.data_source = Helper.GetDataSessionConnectionString(Session)
                                        Helper.SystemLog("CreateForm", "Module Page Found: " & mp.name, "Info", Session)
                                        If mp.page_types.name = "Edit" Then
                                            Dim conn As New SqlConnection(GetConnectionString(mp.module))

                                            Dim defaultFields = ""
                                            Dim defaultValues = ""
                                            If Not formSubmission.system_defaults Is Nothing And formSubmission.system_defaults <> "" Then
                                                Try
                                                    Dim df = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of FormValue))(formSubmission.system_defaults)
                                                    If Not df Is Nothing Then
                                                        If df.Count > 0 Then
                                                            For Each ddff In df
                                                                defaultFields = defaultFields & "" & ddff.Name & ","
                                                                defaultValues = defaultValues & "'" & ddff.Value & "',"
                                                            Next
                                                        End If
                                                    End If
                                                Catch ex1 As Exception
                                                    responseMessage = responseMessage & ("Default: " & ex1.Message)
                                                    responseMessage = responseMessage & ("Default: " & ex1.StackTrace)

                                                End Try
                                            End If

                                            Dim insertPlease As Boolean = True
                                            If dataDick.Count > 0 Then
                                                If dataDick.ContainsKey(mp.module_id.Value.ToString()) Then
                                                    Dim formData As New form_submission_data
                                                    formData.is_deleted = 0
                                                    formData.date_created = Date.Now
                                                    formData.created_by = CInt(Session("CURRENT_USER_ID"))
                                                    formData.form = fff.id
                                                    formData.form_module = mp.module_id
                                                    formData.form_module_page = mp.id
                                                    formData.data = Convert.ToInt64(dataDick(mp.module_id.Value.ToString()))
                                                    formData.submission_version = formSubmissionVersion.id

                                                    db.form_submission_data.Add(formData)

                                                    insertPlease = False
                                                End If
                                            End If

                                            If insertPlease Then
                                                responseMessage = responseMessage & ("Inserting:  " & formSubmission.system_defaults)
                                                Dim iidentity As New Object
                                                Dim insert = False
                                                If Not fff.initial_data_expression Is Nothing Then
                                                    If fff.initial_data_expression <> "" Then
                                                        Try
                                                            Dim qv = Helper.GetQueryDataTable("SELECT * FROM " & mp.module.database_table & " WHERE is_deleted = 0 AND " & Helper.ParseQueryHtml(fff.initial_data_expression, Session, Nothing))
                                                            If Not qv Is Nothing Then
                                                                If qv.Rows.Count > 0 Then
                                                                    For Each r As DataRow In qv.Rows
                                                                        iidentity = r("id").ToString
                                                                        insert = False
                                                                        Exit For
                                                                    Next
                                                                Else
                                                                    insert = True
                                                                End If

                                                            Else
                                                                insert = True
                                                            End If
                                                        Catch ex1 As Exception
                                                            insert = True
                                                        End Try

                                                    Else
                                                        insert = True
                                                    End If
                                                Else
                                                    insert = True
                                                End If
                                                If insert Then
                                                    Dim query = "INSERT INTO  " & mp.module.database_table & " (" & defaultFields & "created_by, is_deleted, date_created) VALUES(" & defaultValues & "" & formSubmission.creator & ", 0, GETDATE()); SELECT SCOPE_IDENTITY();"
                                                    responseMessage = responseMessage & ("Query:  " & formSubmission.system_defaults)
                                                    Helper.SystemLog("CreateForm", "INSERTING: " & query, "Info", Session)
                                                    Dim cmd As SqlCommand = New SqlCommand(query, conn)

                                                    conn.Open()
                                                    iidentity = cmd.ExecuteScalar()
                                                    conn.Close()
                                                    Helper.SystemLog("CreateForm", "IDENTITY: " & iidentity, "Info", Session)

                                                End If

                                                Dim formData As New form_submission_data
                                                formData.is_deleted = 0
                                                formData.date_created = Date.Now
                                                formData.created_by = CInt(Session("CURRENT_USER_ID"))
                                                formData.form = fff.id
                                                formData.form_module = mp.module_id
                                                formData.form_module_page = mp.id
                                                formData.data = CInt(iidentity)
                                                formData.submission_version = formSubmissionVersion.id

                                                db.form_submission_data.Add(formData)
                                                dataDick.Add(mp.module_id.Value.ToString(), iidentity.ToString())
                                                Helper.SystemLog("CreateForm", "Form Submission Data: " & Newtonsoft.Json.JsonConvert.SerializeObject(formData), "Info", Session)
                                            End If



                                        End If
                                    End If

                                Next
                            Next
                            Helper.SystemLog("CreateForm", "Attempting Saving: ", "Info", Session)
                            db.SaveChanges()
                            Helper.SystemLog("CreateForm", "Saving Successful: ", "Info", Session)

                            Dim dick As New Dictionary(Of String, String)
                            dick.Add("status", "1")
                            Dim formModule = db.modules.Single(Function(f) f.slug = "form_submissions")
                            formModule.data_source = Helper.GetDataSessionConnectionString(Session)
                            Dim formModulePage = formModule.module_pages.Single(Function(f) f.name = "Create Form")
                            formModulePage.module.data_source = Helper.GetDataSessionConnectionString(Session)
                            Helper.UpdateModulePageDataAPI(formModulePage, sId, "", dick, Session, Helper.GetSessionConnectionString(Session))

                        Next
                    Else
                        'If Not entityGroups Is Nothing And entityGroups <> "" Then
                        '    For Each entityGroup In entityGroups.Split(",")

                        '    Next
                        'End If
                    End If

                Catch ex As Exception
                    Helper.SystemLog("Create Form: Exp 1", ex.Message, "Error", Session)
                    Helper.SystemLog("Create Form: Exp 1", ex.StackTrace, "Error", Session)
                    Helper.SystemLog("Create Form: Exp 1", Newtonsoft.Json.JsonConvert.SerializeObject(ex), "Error", Session)
                    responseMessage = responseMessage & ("Exp:  " & ex.Message)
                    responseMessage = responseMessage & ("Exp:  " & ex.StackTrace)
                End Try




            Next

            If sId <> "" Then
                'Response.Write("FormView?id=" & sId)
            Else

            End If



        Catch ex As Exception
            Helper.SystemLog("Create Form: Exp 2", ex.Message, "Error", Session)
            Helper.SystemLog("Create Form: Exp 2", ex.StackTrace, "Error", Session)
            responseMessage = responseMessage & ("Exp:  " & ex.Message)
            responseMessage = responseMessage & ("Exp:  " & ex.StackTrace)

        End Try
        Helper.SystemLog("Create Form", "Result: " & responseMessage, "Info", Session)
        Return responseMessage
    End Function
    Public Shared Function GetFieldValue(ByVal table As String, ByVal select_column As String, ByVal where_column As String, ByVal where_value As String) As String
        Dim value As String = ""
        Try
            Dim conn As New SqlConnection(GetConnectionString())
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT " & select_column & " FROM " & table & " WHERE " & where_column & " = '" & where_value & "' ", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(select_column)
                If Not IsDBNull(v) Then
                    value = v
                End If

            Next row

            conn.Close()

            Return value
        Catch ex As Exception
            Return Nothing
        End Try

    End Function
    Public Shared Function GetFieldValue(ByVal table As String, ByVal select_column As String, ByVal where_column As String, ByVal where_value As String, ByVal connectionString As String) As String
        Dim value As String = ""
        Try
            Dim conn As New SqlConnection(connectionString)
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT " & select_column & " FROM " & table & " WHERE " & where_column & " = '" & where_value & "' ", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(select_column)
                If Not IsDBNull(v) Then
                    value = v
                End If

            Next row

            conn.Close()

            Return value
        Catch ex As Exception
            Return Nothing
        End Try

    End Function
    'Public Shared Function GetBarCodeBase64(ByVal code As String, ByVal application As String) As String
    '    Try
    '        Dim qrGenerator As New QRCodeGenerator()
    '        Dim qrCodeData As QRCodeData = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q)
    '        Dim qrCode As QRCode = New QRCode(qrCodeData)
    '        Dim imgBarCode As String = ""
    '        'imgBarCode.Height = 150
    '        'imgBarCode.Width = 150

    '        Dim FileName As String = "0002.jpg"
    '        Dim MyPath1 As String = application & "\" & FileName

    '        'Using bitMap As Bitmap = qrCode.GetGraphic(120, Color.FromArgb(190, 171, 105), Color.White, Bitmap.FromFile(MyPath1))
    '        Using bitMap As Bitmap = qrCode.GetGraphic(20, Color.Black, Color.White, bitMap.FromFile(MyPath1))
    '            Using ms As New MemoryStream()
    '                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
    '                Dim byteImage As Byte() = ms.ToArray()
    '                imgBarCode = "data:image/png;base64," & Convert.ToBase64String(byteImage)
    '            End Using

    '        End Using
    '        Return imgBarCode
    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try

    'End Function
    Public Shared Function GetSessionConnectionString(ByVal session As Dictionary(Of String, Object)) As String
        If session.ContainsKey("ConnectionString") Then

            Return session("ConnectionString")
        Else
            Return "name=BSABEntities"
        End If
    End Function
    Public Shared Function GetDataSessionConnectionString(ByVal session As Dictionary(Of String, Object)) As String
        If session.ContainsKey("ConnectionStringIdentity") Then

            Return session("ConnectionStringIdentity")
        Else
            Return Nothing
        End If
    End Function
    Public Shared Function ProcessDocument(ByVal m As Guid, ByVal field As Guid, ByVal pfield As Guid, ByVal data As Integer, ByVal db As BSABEntities, ByVal Session As Dictionary(Of String, Object), Optional connectionString As String = "") As String
        Try
            ' read parameters from the webpage


            Dim mm = db.modules.Single(Function(f) f.id = m)
            mm.data_source = connectionString
            Dim ff = db.module_items.Single(Function(f) f.id = field)
            Dim pff = db.module_page_items.Single(Function(f) f.id = pfield)
            Dim html = Helper.GetFieldValue(mm.database_table, ff.database_column, "id", data, connectionString)

            Dim i = pff
            Dim value = ""

            If Not i.module_items.default_value Is Nothing And i.module_items.default_value <> "" Then
                value = ParseDefaultsHtml(i.module_items.default_value, Session)

                Helper.log("Attempting Recursive Parseing...")
                i.module_pages.module.data_source = connectionString
                value = ParseModuleDocument(i.module_pages.module, data, value)
            End If

            Dim row = GetDataByWhereA(mm, "id = " & data)

            Try
                For Each r In row.Rows
                    If Not IsDBNull(r("module") And Not IsDBNull(r("data"))) Then
                        Try
                            Dim parent_module_id = Guid.Parse(r("module"))
                            Dim parent_module = db.modules.Single(Function(f) f.id = parent_module_id)
                            parent_module.data_source = connectionString
                            Helper.log(" -- Parsing Parent" & parent_module.name, True)


                            value = ParseModuleDocument(parent_module, r("data").ToString, value)


                        Catch ex As Exception
                            Helper.log(ex.Message, True)
                        End Try
                    End If
                Next
            Catch ex As Exception

            End Try

            Return value
        Catch ex As Exception
            Return "Parsing Document Error: " & vbCrLf & ex.Message & " " & vbCrLf & ex.StackTrace
        End Try
    End Function

    Public Shared Sub SetConnection(ByRef db As BSABEntities, ByVal dbName As String)

    End Sub


    Public Shared Function GetPlatformSystem() As List(Of PlatformSystem)
        Dim sys As New List(Of PlatformSystem)

        Dim dbs = DatabaseHelp.GetQueryDatatable("select * from sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb') AND user_access = 0")

        If Not dbs Is Nothing Then
            Dim rows = dbs.Rows
            If Not rows Is Nothing Then
                Dim connString = Helper.GetConnectionString()
                Dim currentDB = ""
                For Each r In rows
                    If connString.Contains("Database=" & r(0).ToString) Then
                        currentDB = r(0).ToString()
                    End If
                Next
                For Each r In rows
                    Dim connStringFinal = Helper.GetConnectionString()
                    If connStringFinal.Contains("Database=" & r(0).ToString) = False Then
                        connStringFinal = connStringFinal.Replace(currentDB, r(0).ToString)
                    End If

                    Dim app = DatabaseHelp.GetQueryDatatable("select TOP 1 s.application_name, s.application_description, f.content FROM [system_setting] s LEFT JOIN [files] f ON s.logo = f.id WHERE s.is_active = 1", connStringFinal)
                    If Not app Is Nothing Then
                        Dim appRows = app.Rows
                        If Not appRows Is Nothing Then
                            For Each ar In appRows
                                Dim p As New PlatformSystem
                                p.AppName = ar("application_name").ToString
                                p.AppDescription = ar("application_description").ToString

                                If Not IsDBNull(ar("content")) Then
                                    Dim file As Byte() = ar("content")
                                    p.AppLogo = Convert.ToBase64String(file)
                                End If

                                p.AppDb = r(0).ToString


                                sys.Add(p)
                            Next
                        End If
                    End If

                Next


            End If
        End If
        Return sys
    End Function



End Class
Public Class PlatformSystem
    Public AppName As String
    Public AppDescription As String
    Public AppLogo As String
    Public AppDb As String
    Public EntityConnectionString As String
    Public DataConnectionString As String


End Class
Public Class WorkspaceFilterPostItem

    Public Property WorkspaceId As Guid
    Public Property ModuleId As Guid
    Public Property ModuleName As String
    Public Property ModuleItemName As String
    Public Property ModuleItemId As Guid
    Public Property Prefix As String
    Public Property IsMain As Boolean
    Public Property ForeignItemId As Nullable(Of Guid)
    Public Property SortOrder As Integer

End Class
Public Class FormValue
    Public Name As String
    Public Value As Object

    Public Sub New(ByVal n As String, ByVal v As Object)
        Name = n
        Value = v

    End Sub

End Class


Public Class DataCollection
    Public row As DataRow
    Public m As [module]

    Public Sub New(ByVal r As DataRow, mm As [module])
        row = r
        m = mm

    End Sub

End Class

Public Class ModuleItemSource
    Public Type As String
    Public Method As String
    Public ContentType As String
    Public Url As String
    Public Parameter As Dictionary(Of String, String)
    Public ValueField As String
End Class

Public Class Payment
    Public Name As String
    Public Amount As Decimal
    Public Method As String
    Public PaymentDate As DateTime
    Public PaymentTraceID As String
    Public Status As String
    Public IsConfirmed As Boolean
    Public TransactionID As Integer
End Class

Public Class RecordClassification
    Public Reference As String
    Public Name As String
    Public Description As String
    Public Color As String
    Public Reason As String
    Public DateGranted As DateTime
    Public GrantedBy As Integer
    Public IsActive As Boolean
End Class
Public Class RecordClearance
    Public Reference As String
    Public Name As String
    Public Description As String
    Public Color As String
    Public Reason As String
    Public Rank As Integer
    Public DateGranted As DateTime
    Public GrantedBy As Integer
    Public IsActive As Boolean
End Class
Public Class RecordNote
    Public Classification As RecordClassification
    Public Clearance As RecordClearance
    Public ClassificationHistory As List(Of RecordClassification)
    Public ClearanceHistory As List(Of RecordClearance)
End Class


Public Class Workspace

    Public Property Id As String
    Public Property Name As String
    Public Property Description As String
    Public Property WorkspaceModule As [module]
    Public Property WorkspaceCreator As user

    Public Property SortOrder As Integer
    Public Property Icon As String
    Public Property Label As String
    Public Property Color As String
    Public Property Visibility As String

    Public Property isPrivate As Boolean
    Public Property isPublic As Boolean = False

    Public Property FilterValue As String
    Public Property DateRangeItem As Guid
    Public Property DateRangeIntervalType As String
    Public Property DateRangeInterval As Integer
    Public Property DateRangeModuleItem As module_items

    Public Property GrantedUsers As List(Of user)
    Public Property GrantedRole As List(Of Integer)
    Public Property Filters As List(Of WorkspaceFilterPostItem)

    Public Sub New()
    End Sub

    Public Sub init(Session As Dictionary(Of String, Object))

        If Not String.IsNullOrEmpty(Me.FilterValue) Then
            Try
                Me.Filters = New List(Of WorkspaceFilterPostItem)()

                Me.Filters = JsonConvert.DeserializeObject(Of List(Of WorkspaceFilterPostItem))(Me.FilterValue)

                Helper.SystemLog("Workspace:init()", JsonConvert.SerializeObject(Me.Filters), "Info", Session)

            Catch ex As Exception
                Helper.SystemLog("Workspace:init()", ex.Message, "Error", Session)
            End Try
        End If

    End Sub

End Class