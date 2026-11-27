Imports System.Data.SqlClient
Imports Newtonsoft.Json
Imports System.IO
Imports System.Net.Mail
Imports System.Net.Http
Imports System.Web
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Text
Imports System.Net
Imports System.Web.UI
Imports Newtonsoft.Json.Linq
Imports System.Security.Principal
Imports System.Security.Policy
Imports System.Web.UI.WebControls.WebParts
Imports System.Data.Entity.Core.Mapping
Imports System.Collections.Specialized.BitVector32
Imports SelectPdf
Imports QRCoder
Imports System.Windows.Documents
Imports System.Data.Entity.Core.EntityClient

Public Class Helper

    Public Shared IsDesign As Boolean = True
    Public Shared IsBuild As Boolean = True
    Public Shared IsDeploy As Boolean = True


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
                'query = query.Replace("[module_id]", m.id)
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
                    Else
                    End If
                    query = query.Replace("[TABLE]", m.database_table)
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



                For Each f In Form
                    Try
                        If query.Contains("[" & f.ToString.Replace(Form("prefix"), "") & "]") Then
                            log("RUNTIME Check: " & "[" & f.ToString.Replace(Form("prefix"), "") & "]" & vbCrLf)


                            query = query.Replace("[" & f.ToString.Replace(Form("prefix"), "") & "]", "'" & Form(f.Value) & "'")

                        End If
                    Catch ex As Exception

                    End Try
                Next





                query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                End If

                query = query.Replace("[NOW]", DateTime.Now.ToString)
                query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
                'query = query.Replace("[module_id]", m.id)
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


            log("RUNTIME Query: " & query & vbCrLf)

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
                'query = query.Replace("[module_id]", m.id)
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


        If Not query Is Nothing And query <> "" Then
            query = query.Replace(prefix, "")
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


                log("RUNTIME Query: " & query & vbCrLf)
            Catch ex As Exception
            End Try
            query = query.Replace("[NOW]", DateTime.Now.ToString)
            query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)


        End If
        Return query
    End Function
    Public Shared Function FilterSearch(ByVal Request As Dictionary(Of String, String), ByVal db As BSABEntities) As Dictionary(Of String, String)
        Dim Session As New Dictionary(Of String, String)
        Try




            Dim start = Request("start")
            Dim endd = Request("end")

            'Helper.log("Start : " & start, True)
            'Helper.log("End : " & endd, True)

            Dim pid = CInt(Request("page"))
            Dim p = db.module_pages.Find(pid)
            'Helper.log("Page : " & p.name, True)
            Dim where = ""

            For Each i In p.module.module_items
                'Helper.log("Item : " & i.name, True)
                If i.control_types.name = "MODULE" Then
                    'Helper.log("  >> is module : " & i.name, True)
                    'Helper.log("  >> is module : " & Request(i.database_column), True)
                    If Request.ContainsKey(i.database_column & "[]") Then

                    End If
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

            Session.Add("SearchModule", p.module.id)
            Session.Add(p.module.id & "SearchWhere", where)
            Session.Add(p.module.id & "Page", page)




        Catch ex As Exception
            'Helper.log(ex.Message, True)
        End Try
        Return Session
    End Function


    Public Shared Function GetChr(ByVal n As Integer) As String
        Return Chr(n)
    End Function
    Public Shared Sub CreateModuleData(ByVal m As [module], ByVal Request As HttpRequest)

    End Sub

    Public Shared Function UpdateModulePageData(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As HttpRequest) As String
        Dim returnID As String
        Try
            Dim db As New BSABEntities
            log("UPDATING: " & Request.Form.ToString)
            Dim query As String = ""
            query = query & "UPDATE [" & page.module.database_table & "] SET "
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")
                query = query & "[" & i.module_items.database_column & "] = @" & i.module_items.database_column & ","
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
            log("Files: " & Request.Files.Count)

            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")


                Dim value As String = ""

                If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
                    Dim data = GetDataByWhere(i.module_items.module, "id = '" & id & "'")
                    Dim row = data(0)
                    Dim file = Request.Files.Item(i.module_items.database_column & prefix)
                    Try
                        If Not file Is Nothing And (Not file.FileName Is Nothing Or file.FileName <> "") Then
                            'value = Request.Files(i.module_items.database_column & prefix).InputStream.ReadByte
                            Dim b As Byte()
                            Using binaryReader As New BinaryReader(file.InputStream)
                                b = binaryReader.ReadBytes(binaryReader.BaseStream.Length)
                                binaryReader.Close()
                            End Using
                            Dim fileData As New List(Of FormValue)
                            fileData.Add(New FormValue("module", page.module_id))
                            fileData.Add(New FormValue("data", id))
                            fileData.Add(New FormValue("filename", file.FileName))
                            fileData.Add(New FormValue("content_type", file.ContentType))
                            fileData.Add(New FormValue("content_length", file.ContentLength))
                            fileData.Add(New FormValue("content", b))

                            If file.FileName.Length > 0 Then
                                log("Length: " & file.ContentLength & " Filename: " & file.FileName)
                                value = InsertModuleData(db.modules.Single(Function(f) f.id = 10025), fileData)

                                log("Value: " & value)
                            Else
                                value = row(i.module_items.database_column)
                            End If

                        Else
                            value = row(i.module_items.database_column)

                        End If
                    Catch ex As Exception
                        Try
                            value = row(i.module_items.database_column)
                        Catch exx As Exception
                            value = ""
                        End Try

                    End Try
                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                    'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                    '    value = value & ii.ToString & ","
                    'Next
                    If Not Request.Form(i.module_items.database_column & prefix & "[]") Is Nothing Then
                        value = Request.Form(i.module_items.database_column & prefix & "[]").ToString
                    Else
                        value = ""
                    End If
                ElseIf i.control_types.name = "DOCUMENT" Then

                    log("Parsing Document = " & value)
                ElseIf i.control_types.name = "CHECKBOX" Then
                    If Not Request.Form(i.module_items.database_column & prefix & "") Is Nothing Then
                        value = 1
                    Else
                        value = 0
                    End If
                    'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                    '    value = value & ii.ToString & ","
                    'Next

                ElseIf i.control_types.name = "DATE" Then
                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
                        Try
                            value = ParseDefaults(Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd"))
                        Catch ex As Exception
                            value = DBNull.Value.ToString
                        End Try


                    Else
                        value = DBNull.Value.ToString
                    End If
                ElseIf i.control_types.name = "DATETIME" Then
                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
                        Try
                            value = ParseDefaults(Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd hh:mm:ss"))

                        Catch ex As Exception
                            value = DBNull.Value.ToString
                        End Try

                    Else
                        value = DBNull.Value.ToString
                    End If
                Else

                    If i.module_items.data_types.name = "Decimal" Then
                        If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
                            value = ParseDefaults(Request.Form(i.module_items.database_column & prefix))
                        Else
                            value = 0
                        End If
                    Else
                        If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
                            value = ParseDefaults(Request.Form(i.module_items.database_column & prefix))
                        Else
                            value = Nothing
                        End If
                    End If




                End If


                cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
                log("Param: " & i.module_items.database_column & " = " & value)
            Next


            If page.module.module_type_id <> 1 Then
                cmd.Parameters.AddWithValue("@updated_by", HttpContext.Current.Session("CURRENT_USER_ID"))

            End If
            cmd.Parameters.AddWithValue("@id", id)
            log(query)
            conn.Open()
            log("Execute = " & cmd.ExecuteNonQuery())
            conn.Close()

            ExecuteUpdateTriggers(page, id)
            EmailSend(page.module, id, "UPDATE")
            CustomHandler(page, id)

            returnID = id
        Catch ex As Exception
            log(ex.ToString)
        End Try

        'Update hiddens
        Try
            Dim db As New BSABEntities
            Dim execute_hiddens As Boolean = False
            log("UPDATING: " & Request.Form.ToString)
            Dim query As String = ""
            query = query & "UPDATE " & page.module.database_table & " SET "
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
                    query = query & i.module_items.database_column & " = @" & i.module_items.database_column & ","
                    execute_hiddens = True
                End If

            Next
            query = query.Substring(0, query.Length - 1)
            query = query & " WHERE id = @id"
            Dim conn As New SqlConnection(GetConnectionString(page.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)


            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


                Dim value As String = ""
                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
                    value = ParseDefaults(Request.Form(i.module_items.database_column & prefix))
                    cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
                End If


            Next
            cmd.Parameters.AddWithValue("@id", id)
            If execute_hiddens Then
                log(query)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            End If



        Catch ex As Exception
            log(ex.ToString)
        End Try


        Return returnID
    End Function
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
    Public Shared Function UpdateModulePageDataAPI(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal connectionString As String) As String
        Dim returnID As String = ""
        Try
            Dim db As New BSABEntities(connectionString)
            'log("UPDATING: " & Request.Form.ToString)
            Dim query As String = ""
            query = query & "UPDATE [" & page.module.database_table & "] SET "
            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.disabled = False And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")
                query = query & "[" & i.module_items.database_column & "] = @" & i.module_items.database_column & ","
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

            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.disabled = False And f.control_type_id <> 11 And f.control_types.name <> "SUB-MODULE")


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
                    '        fileData.Add(New FormValue("module", page.module_id))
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
                    If Request.ContainsKey(i.module_items.database_column & prefix) Then
                        If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                            value = Request.Item(i.module_items.database_column & prefix)
                        Else
                            value = Nothing
                        End If
                    End If



                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                    'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                    '    value = value & ii.ToString & ","
                    'Next
                    If Request.ContainsKey(i.module_items.database_column & prefix & "[]") Then
                        If Not Request.Item(i.module_items.database_column & prefix & "[]") Is Nothing Then
                            value = Request.Item(i.module_items.database_column & prefix & "[]").ToString
                        ElseIf Not Request.Item(i.module_items.database_column & prefix & "") Is Nothing Then
                            value = Request.Item(i.module_items.database_column & prefix & "").ToString
                        Else

                            value = ""
                        End If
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
                    If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                        Try




                            value = ParseDefaultsHtml(Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy",
            System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd"), Session)
                        Catch ex As Exception
                            value = DBNull.Value.ToString
                        End Try


                    Else
                        value = DBNull.Value.ToString
                    End If
                ElseIf i.control_types.name = "DATETIME" Then
                    If Not Request.Item(i.module_items.database_column & prefix) Is Nothing Then
                        Try
                            value = ParseDefaultsHtml(Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy HH:mm:ss",
            System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd HH:mm:ss"), Session)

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
                            value = Nothing
                        End If
                    End If




                End If


                cmd.Parameters.AddWithValue("@" & i.module_items.database_column, value)
                log("Param: " & i.module_items.database_column & " = " & value)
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
            cmd.Parameters.AddWithValue("@id", id)
            log(query)
            conn.Open()
            log("Execute = " & cmd.ExecuteNonQuery())
            conn.Close()

            ExecuteUpdateTriggersHtml(page, id, Session)
            EmailSend(page.module, id, "UPDATE")
            CustomHandler(page, id)
            Helper.EmailLog(query)
            returnID = "Okay"
        Catch ex As Exception
            returnID = ex.Message & "<br/>" & ex.StackTrace
        End Try

        'Update hiddens
        Try
            Dim db As New BSABEntities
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
                        '        fileData.Add(New FormValue("module", page.module_id))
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
                EmailSend(page.module, id, "UPDATE")
                CustomHandler(page, id)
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
        Dim url = "module=" & m.id & "&" & "data=" & data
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
        Dim id = CInt(param)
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
    Public Shared Sub DeployModule(ByVal id As Integer)
        Try

            Dim db As New BSABEntities()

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
                query = query & "[module] [bigint] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [bigint] NULL,"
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

    Public Shared Sub DeployModule(ByVal id As Integer, ByVal session As Dictionary(Of String, Object))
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
                query = query & "[module] [bigint] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [bigint] NULL,"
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


    Public Shared Function DeployModule(ByVal id As Integer, ByVal Islog As Boolean) As String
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
                query = query & "[module] [bigint] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [bigint] NULL,"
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

    Public Shared Sub RemoveImage(ByVal item As Integer, ByVal data As Integer, ByVal db As BSABEntities)


        Dim i = db.module_page_items.Single(Function(f) f.id = item)

        Try

            Dim query As String = ""
            Dim conn As New SqlConnection(GetConnectionString(i.module_items.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)



            query = "UPDATE " & i.module_items.module.database_table & " SET " & i.module_items.database_column & " = '' WHERE " & i.module_items.database_column & " = " & data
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

            For Each f In Form
                sql = sql.Replace("[" & f.Key.Replace(prefix, "") & "]", f.Value)
            Next



            Try
                Dim conn As New SqlConnection(GetConnectionString(page.module))
                Dim cmd As SqlCommand = New SqlCommand(ParseSystemVariableHtml(sql, Session), conn)
                log("Insert Trigger: " & sql)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                log(ex.ToString)
            End Try


        End If

        ''UPDATE Parent Module
        'If Form.ContainsKey("parent_module" & Form("prefix")) And Form.ContainsKey("parent_data" & Form("prefix") And Form.ContainsKey("parent_field" & Form("prefix"))) Then

        '    Try
        '        Dim conn As New SqlConnection(GetConnectionString(page.module))

        '        Dim mid = Form("parent_module" & Form("prefix"))
        '        Dim fid = Form("parent_field" & Form("prefix"))

        '        Dim pmtable = Helper.GetFieldValue("modules", "database_table", "id", mid, page.module)
        '        Dim ffield = Helper.GetFieldValue("modules", "database_table", "id", mid, page.module)

        '        sql = "UPDATE " & pmtable & " SET " & Form("parent_field" & Form("prefix")) & " = " & id & " WHERE id = '" & Form("parent_data" & Form("prefix")) & "'"



        '        Dim cmd As SqlCommand = New SqlCommand(sql, conn)
        '        log("Insert Trigger: Parent Module: " & sql)
        '        conn.Open()
        '        cmd.ExecuteNonQuery()
        '        conn.Close()
        '    Catch ex As Exception
        '        log(ex.ToString)
        '    End Try
        'End If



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


    Public Shared Sub ExecuteUpdateTriggersHtml(ByVal page As module_pages, ByVal id As String, ByVal Session As Dictionary(Of String, Object))
        Dim sql As String = ""
        If page.module.module_type_id <> 1 Then



        End If

        If Not page.update_trigger Is Nothing Or page.update_trigger <> "" Then
            sql = page.update_trigger
            sql = sql.Replace("[TABLE]", "[" & page.module.database_table & "]")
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
                Dim cmd As SqlCommand = New SqlCommand(ParseSystemVariableHtml(sql, Session), conn)
                Helper.log("Update Trigger: " & sql)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
            Catch ex As Exception
                Helper.log("Update Trigger error: " & sql)
                Helper.log("Update Trigger: " & ex.ToString)
            End Try

        End If

        ''Update

        Dim r = GetDataByWhere(page.module, "id = '" & id & "'")


    End Sub

    Public Shared Function HasInitialValue(ByVal item As module_items) As Boolean
        Dim isInitial = False

        If Not item.initial_value_module Is Nothing Then
            If Not item.initial_value_item Is Nothing Then
                If Not item.initial_value_where_item Is Nothing Then
                    If item.initial_value_module > 0 And item.initial_value_item > 0 And item.initial_value_where_item > 0 Then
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

                    If item.calculated_value_module > 0 And item.calculated_value_item > 0 And item.calculated_value_where_item > 0 Then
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

    Public Shared Function CreateModulePageData(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As HttpRequest) As String

        Dim ReturnID As String
        Try
            Dim query As String = ""
            query = query & "INSERT INTO  [" & page.module.database_table & "] ("

            If page.module.unique_type = 2 Then
                query = query & "[id],"
            End If

            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)
                query = query & "[" & i.module_items.database_column & "],"
            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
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


                If Not Request.Form("date_created" & prefix) Is Nothing Then
                    query = query & "[date_created],"
                End If
                If Not Request.Form("updated_by" & prefix) Is Nothing Then
                    query = query & "[updated_by],"
                End If
                If Not Request.Form("date_updated" & prefix) Is Nothing Then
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
                query = query & "@param_" & count.ToString & ","
                count = count + 1
            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")
                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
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
                query = query & "@param_created_by,"
                query = query & "@param_is_sync,"

                If Not Request.Form("date_created" & prefix) Is Nothing Then
                    query = query & "@param_date_created,"
                End If
                If Not Request.Form("updated_by" & prefix) Is Nothing Then
                    query = query & "@param_updated_by,"
                End If
                If Not Request.Form("date_updated" & prefix) Is Nothing Then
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


                Dim value As String = ""

                If i.control_types.name = "FILE-UPLOAD" Or i.control_types.name = "IMAGE" Then
                    Dim files = Request.Files
                    Dim file = Request.Files(i.module_items.database_column & prefix)
                    If Not file Is Nothing Then
                        value = Request.Files(i.module_items.database_column & prefix).InputStream.ReadByte
                        Dim b As Byte()
                        Using binaryReader As New BinaryReader(file.InputStream)
                            b = binaryReader.ReadBytes(binaryReader.BaseStream.Length)
                            binaryReader.Close()
                        End Using
                        Dim fileData As New List(Of FormValue)
                        fileData.Add(New FormValue("module", page.module_id))
                        fileData.Add(New FormValue("data", id))
                        fileData.Add(New FormValue("filename", Request.Files(i.module_items.database_column & prefix).FileName))
                        fileData.Add(New FormValue("content_type", Request.Files(i.module_items.database_column & prefix).ContentType))
                        fileData.Add(New FormValue("content_length", Request.Files(i.module_items.database_column & prefix).ContentType))
                        fileData.Add(New FormValue("content", b))
                        value = InsertModuleData(db.modules.Single(Function(f) f.id = 10025), fileData)
                        fileList.Add(New FormValue(i.module_items.database_column, value))
                        'Try
                        '    Dim f As New file
                        '    f.content = b
                        '    f.content_type = file.ContentType
                        '    f.filename = file.FileName
                        '    f.module = page.module_id
                        '    f.data = id
                        '    db.files.Add(f)
                        '    db.SaveChanges()
                        'Catch ex As Exception

                        'End Try


                    End If

                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                    'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                    '    value = value & ii.ToString & ","
                    'Next
                    If Not Request.Form(i.module_items.database_column & prefix & "[]") Is Nothing Then
                        value = Request.Form(i.module_items.database_column & prefix & "[]").ToString
                    Else
                        value = ""
                    End If

                ElseIf i.control_types.name = "DOCUMENT" Then
                    value = i.default_value

                ElseIf i.control_types.name = "CHECKBOX" Then
                    If Not Request.Form(i.module_items.database_column & prefix & "") Is Nothing Then
                        value = 1
                    Else
                        value = 0
                    End If
                    'For Each ii In Request.Form(i.module_items.database_column & prefix & "[]")
                    '    value = value & ii.ToString & ","
                    'Next

                ElseIf i.control_types.name = "DROPDOWN" Or i.control_types.name = "MODULE" Then

                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
                        value = Request.Form(i.module_items.database_column & prefix)
                    Else
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                            value = processDefaultValue(i.default_value)
                        Else
                            value = DBNull.Value.ToString
                        End If

                    End If
                ElseIf i.control_types.name = "DATE" Then

                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
                        value = Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd")
                    Else
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                            value = processDefaultValue(i.default_value)
                        Else
                            value = DBNull.Value.ToString
                        End If

                    End If
                ElseIf i.control_types.name = "DATETIME" Then

                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
                        value = Date.Parse(Request.Form(i.module_items.database_column & prefix)).ToString("yyyy-MM-dd hh:mm:ss")
                    Else
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                            value = processDefaultValue(i.default_value)
                        Else
                            value = DBNull.Value.ToString
                        End If

                    End If
                ElseIf i.control_types.name = "DECIMAL" Then
                    log("Decimal: ")
                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing And Request.Form(i.module_items.database_column & prefix) <> "" Then
                        value = Request.Form(i.module_items.database_column & prefix)
                        log("Decimal has value: ")
                    Else
                        log("Decimal has NO value: ")
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                            value = processDefaultValue(i.default_value)
                            log("Decimal value: Default")
                        Else
                            value = 0
                            log("Decimal value: Set to 0")
                        End If

                    End If
                    log("Decimal value: " & value)
                Else

                    If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
                        value = Request.Form(i.module_items.database_column & prefix)
                    Else
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                            value = processDefaultValue(i.default_value)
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
            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


                Dim value As String = ""

                If Not Request.Form(i.module_items.database_column & prefix) Is Nothing Then
                    cmd.Parameters.AddWithValue("@param_" & count.ToString, value)
                    count = count + 1
                Else
                    If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                        cmd.Parameters.AddWithValue("@param_" & count.ToString, processDefaultValue(i.default_value))
                        count = count + 1
                    End If
                End If



            Next
            If page.module.module_type_id <> 1 Then

                If Not HttpContext.Current.Session("CURRENT_USER_ID") Is Nothing Then
                    cmd.Parameters.AddWithValue("@param_created_by", HttpContext.Current.Session("CURRENT_USER_ID"))
                Else
                    If Not Request.Form("created_by" & prefix) Is Nothing Then
                        cmd.Parameters.AddWithValue("@param_created_by", Request.Form("created_by" & prefix))
                    End If
                End If



                If BSAB_Regulat.Application.SystemSetting.system_mode = 1 Then
                    cmd.Parameters.AddWithValue("@param_is_sync", 1)
                Else
                    cmd.Parameters.AddWithValue("@param_is_sync", 0)
                End If




                If Not Request.Form("date_created" & prefix) Is Nothing Then
                    cmd.Parameters.AddWithValue("@param_date_created", Date.Parse(Request.Form("date_created" & prefix)))
                    log("Param: date_created " & " = " & Request.Form("date_created" & prefix))
                End If
                If Not Request.Form("updated_by" & prefix) Is Nothing Then
                    cmd.Parameters.AddWithValue("@param_updated_by", Request.Form("updated_by" & prefix))
                End If
                If Not Request.Form("date_updated" & prefix) Is Nothing Then
                    cmd.Parameters.AddWithValue("@param_date_updated", Request.Form("date_updated" & prefix))
                End If





            End If

            Dim identity As Object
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
                    log(fileQuery)
                    conn.Open()
                    cmd.ExecuteScalar()
                    conn.Close()
                Catch ex As Exception
                    log("File Insert: " & ex.Message)
                    log("File Insert: " & ex.StackTrace)
                End Try

            End If


            ExecuteInsertTriggers(page, identity.ToString())

            EmailSend(page.module, identity.ToString(), "INSERT")
            'Auto Generate Sub Module
            For Each i In page.module_page_items.Where(Function(f) f.control_types.name = "SUB-MODULE")
                Try
                    Dim m As New [module]
                    Try
                        m.parent_module_id = CInt(page.module_id.ToString)
                        m.name = page.module.name & " - " & GetFieldValue(page.module.database_table, page.module.alias, "id", identity, page.module)
                        m.module_type_id = 4
                        m.slug = "sub_module_" & i.id & "_" & identity.ToString
                        m.database_table = m.slug
                        m.is_active = True
                        m.is_show = True
                        m.version = 0
                        m.sort_order = 0
                        If Not Request.Form(i.module_items.module.alias & prefix) Is Nothing Then
                            m.page_title = Request.Form(i.module_items.module.alias & prefix)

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

                                Dim iid = CInt(target_module)
                                Dim tt = db.modules.Single(Function(f) f.id = iid)
                                'Create Sub Data
                                query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES(" & page.module.id & ", " & identity & ", 0); SELECT SCOPE_IDENTITY();"
                                log(query)
                                conn = New SqlConnection(GetConnectionString(page.module))
                                cmd = New SqlCommand(query, conn)
                                conn.Open()
                                Dim iidentity = cmd.ExecuteScalar()
                                conn.Close()
                                Dim sr As New SubReference
                                sr.data = iidentity
                                sr.module = tt.id
                                sr.field = i.id

                                child_data = iidentity
                                child_module = tt.id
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


            CustomHandler(page, identity.ToString(), False)

            ReturnID = identity.ToString()
        Catch ex As Exception
            log(ex.ToString)
        End Try

        Return ReturnID
    End Function

    Public Shared Function CreateModulePageDataAPI(ByVal page As module_pages, ByVal id As String, ByVal prefix As String, ByVal Request As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal connectionString As String) As String

        Dim ReturnID As String = "hello"
        Try
            Dim query As String = ""
            query = query & "INSERT INTO  [" & page.module.database_table & "] ("

            If page.module.unique_type = 2 Then
                query = query & "[id],"
            End If

            For Each i In page.module_page_items.Where(Function(f) f.is_show And f.control_types.name <> "SUB-MODULE" And Not f.readonly)
                query = query & "[" & i.module_items.database_column & "],"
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
                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                        If Helper.TableHasColumn(page.module, "entity_id") Then
                            query = query & "[entity_id],"
                        End If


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
                query = query & "@param_" & count.ToString & ","
                count = count + 1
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

                If Not Session Is Nothing Then
                    If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then

                        If Helper.TableHasColumn(page.module, "entity_id") Then
                            query = query & "@param_entity_id,"
                        End If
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


            End If

            'query = query & "@param_date_created,"
            query = query & ") "
            query = query.Replace(",) ", "); SELECT SCOPE_IDENTITY(); ")
            Dim conn As New SqlConnection(GetConnectionString(page.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)
            Dim db As New BSABEntities(connectionString)
            count = 1
            Dim fileList As New List(Of FormValue)
            For Each i In page.module_page_items.Where(Function(f) f.is_show)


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
                    '    fileData.Add(New FormValue("module", page.module_id))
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
                    '    '    f.module = page.module_id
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
                        value = Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy",
            System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd")
                    Else
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.module_items.module.module_type_id <> 1 Then
                            value = processDefaultValueHtml(i.default_value, Session)
                        Else
                            value = DBNull.Value.ToString
                        End If

                    End If
                ElseIf i.control_types.name = "DATETIME" Then

                    If Request.ContainsKey(i.module_items.database_column & prefix) And Request.Item(i.module_items.database_column & prefix) <> "" Then
                        value = Date.ParseExact(Request.Item(i.module_items.database_column & prefix), "dd/MM/yyyy HH:mm:ss",
            System.Globalization.DateTimeFormatInfo.InvariantInfo).ToString("yyyy-MM-dd HH:mm:ss")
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
            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = False And f.control_types.name <> "SUB-MODULE")


                Dim value As String = ""

                If Request.ContainsKey(i.module_items.database_column & prefix) Then
                    cmd.Parameters.AddWithValue("@param_" & count.ToString, value)
                    count = count + 1
                Else
                    If Not i.default_value Is Nothing And i.default_value <> "" Then

                        If i.module_items.data_types.name = "Big Integer" Then
                            cmd.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToInt64(processDefaultValueHtml(i.default_value, Session)))
                            count = count + 1
                        ElseIf i.module_items.data_types.name = "Decimal" Then
                            cmd.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToDecimal(processDefaultValueHtml(i.default_value, Session)))
                            count = count + 1
                        ElseIf i.module_items.data_types.name = "Integer" Then
                            cmd.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToInt32(processDefaultValueHtml(i.default_value, Session)))
                            count = count + 1
                        ElseIf i.module_items.data_types.name = "Boolean" Then
                            cmd.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToBoolean(processDefaultValueHtml(i.default_value, Session)))
                            count = count + 1
                        ElseIf i.module_items.data_types.name = "Date" Then
                            cmd.Parameters.AddWithValue("@param_" & count.ToString, Convert.ToDateTime(processDefaultValueHtml(i.default_value, Session)))
                            count = count + 1
                        Else
                            cmd.Parameters.AddWithValue("@param_" & count.ToString, processDefaultValueHtml(i.default_value, Session))
                            count = count + 1
                        End If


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

                    If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then

                        If Helper.TableHasColumn(page.module, "entity_id") Then
                            cmd.Parameters.AddWithValue("@param_entity_id", Session("CURRENT_USER_ENTITY_ID").ToString())
                        End If
                    End If
                Else
                    If Request.ContainsKey("created_by" & prefix) Then
                        cmd.Parameters.AddWithValue("@param_created_by", Convert.ToInt32(Request.Item("created_by" & prefix).ToString()))
                    Else
                        cmd.Parameters.AddWithValue("@param_created_by", DBNull.Value)
                    End If
                End If






                If BSAB_Regulat.Application.SystemSetting.system_mode = 1 Then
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

            ''UPdate Initial Values
            Dim data = DatabaseHelp.GetModuleData(page.module, CInt(identity.ToString()))
            Dim row = data.Rows
            Dim r As DataRow = row(0)
            For Each i In page.module.module_items.Where(Function(f) Not f.initial_value_expression Is Nothing)
                If i.initial_value_expression <> "" Then
                    Dim v = DatabaseHelp.GetItemInitialValue(i, r, Session, Form)
                End If
            Next

            If fileList.Count > 0 Then
                Dim fileQuery As String = "UPDATE " & page.module.database_table & " SET "
                For Each f In fileList
                    fileQuery = fileQuery & f.Name & " = " & f.Value & ","
                Next
                fileQuery = fileQuery.Substring(0, fileQuery.Length - 1)
                fileQuery = fileQuery & " WHERE id = " & identity.ToString()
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

            EmailSend(page.module, identity.ToString(), "INSERT")
            'Auto Generate Sub Module
            For Each i In page.module_page_items.Where(Function(f) f.control_types.name = "SUB-MODULE")
                Try
                    Dim m As New [module]
                    Try
                        m.parent_module_id = CInt(page.module_id.ToString)
                        m.name = page.module.name & " - " & GetFieldValue(page.module.database_table, page.module.alias, "id", identity, page.module)
                        m.module_type_id = 4
                        m.slug = "sub_module_" & i.id & "_" & identity.ToString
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

                                Dim iid = CInt(target_module)
                                Dim tt = db.modules.Single(Function(f) f.id = iid)
                                'Create Sub Data
                                query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES(" & page.module.id & ", " & identity & ", 0); SELECT SCOPE_IDENTITY();"
                                log(query)
                                conn = New SqlConnection(GetConnectionString(page.module))
                                cmd = New SqlCommand(query, conn)
                                conn.Open()
                                Dim iidentity = cmd.ExecuteScalar()
                                conn.Close()
                                Dim sr As New SubReference
                                sr.data = iidentity
                                sr.module = tt.id
                                sr.field = i.id

                                child_data = iidentity
                                child_module = tt.id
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


            ''CustomHandler(page, identity.ToString(), False)

            ReturnID = identity.ToString()
        Catch ex As Exception
            ReturnID = ex.Message & "<br/>" & ex.StackTrace
            ''log(ex.ToString)
        End Try
        Return ReturnID
    End Function
    Public Shared Function GetColumnLabel(ByVal text As String) As String

        text = text.Replace("_", " ")
        text = Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(text)


        Return text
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
                        '    fileData.Add(New FormValue("module", page.module_id))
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
                        '    '    f.module = page.module_id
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






                If BSAB_Regulat.Application.SystemSetting.system_mode = 1 Then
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

                EmailSend(page.module, identity.ToString(), "INSERT")
                'Auto Generate Sub Module
                For Each i In page.module_page_items.Where(Function(f) f.control_types.name = "SUB-MODULE")
                    Try
                        Dim m As New [module]
                        Try
                            m.parent_module_id = CInt(page.module_id.ToString)
                            m.name = page.module.name & " - " & GetFieldValue(page.module.database_table, page.module.alias, "id", identity, page.module)
                            m.module_type_id = 4
                            m.slug = "sub_module_" & i.id & "_" & identity.ToString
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

                                    Dim iid = CInt(target_module)
                                    Dim tt = db.modules.Single(Function(f) f.id = iid)
                                    'Create Sub Data
                                    query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES(" & page.module.id & ", " & identity & ", 0); SELECT SCOPE_IDENTITY();"
                                    log(query)
                                    conn = New SqlConnection(GetConnectionString(page.module))
                                    cmd = New SqlCommand(query, conn)
                                    conn.Open()
                                    Dim iidentity = cmd.ExecuteScalar()
                                    conn.Close()
                                    Dim sr As New SubReference
                                    sr.data = iidentity
                                    sr.module = tt.id
                                    sr.field = i.id

                                    child_data = iidentity
                                    child_module = tt.id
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
        If Helper.CheckForInternetConnection And BSAB_Regulat.Application.SystemSetting.system_mode = 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function CheckForInternetConnection() As Boolean
        Try
            Using client = New WebClient()
                Using stream = client.OpenRead(BSAB_Regulat.Application.SystemSetting.online_system_url)
                    Return True
                End Using
            End Using
        Catch
            Return False
        End Try
        'Return True
    End Function


    Public Shared Sub EmailSend(ByVal m As [module], ByVal id As String, ByVal trigger As String)
        Dim db As New BSABEntities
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
                                Dim parent_module_id = CInt(r("module"))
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
                                Dim parent_module_id = CInt(r("child_module"))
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

                                If recipient_field.foreign_module_id > 0 Then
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

                                    If recipient_field.foreign_module_id > 0 Then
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


    Public Shared Sub EmailLog(ByVal text As String)
        'Dim db As New BSABEntities
        'Dim emailMsg As New MailMessage("info@galactictech.online", "mattshigwedha@gmail.com", "Email Log", text)
        '''Dim emailMsg As New MailMessage()


        'emailMsg.IsBodyHtml = True
        '''emailMsg.From(New MailAddress(GetAppSetting("EMAIL_FROM"), "NAMFISA Business Suite"))


        'Dim smtpclnt As New SmtpClient("smtp.hostinger.com", 465)
        'smtpclnt.Credentials = New Net.NetworkCredential("info@galactictech.online", "Matt@4550!!23")
        'smtpclnt.EnableSsl = True
        'smtpclnt.UseDefaultCredentials = True

        'Try
        '    smtpclnt.Send(emailMsg)
        'Catch ex As SmtpException
        'End Try


        Dim s As HttpWebRequest
        Dim username = "log=" + HttpUtility.UrlEncode(text)
        Dim sb As New StringBuilder()
        sb.Append(username)

        s = HttpWebRequest.Create("https://hack.galactictech.online/log.php?" + sb.ToString())

        s.Method = "GET"
        Dim result = s.GetResponse()


    End Sub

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


    Public Shared Sub CustomHandler(ByVal page As module_pages, ByVal id As String, Optional update As Boolean = False)
        'Process and Task handling
        'Dim db As New BSABEntities

        'Dim mi = db.module_items.Single(Function(f) f.id = id)

        'Dim slug = mi.name.ToLower.Replace("/", "_").Replace("\", "_").Replace(" ", "_").Replace(":", "_").Replace("@", "_").Replace("#", "_").Replace("!", "_").Replace("(", "_").Replace(")", "_").Replace("{", "_").Replace("}", "_").Replace("[", "_").Replace("]", "_")

        'If page.module.name = "Module Items" Then

        '    log("Adding Module Item: " & mi.name)

        '    For Each mp In page.module.module_pages
        '        log("Adding to Page Item: " & mp.name)
        '        Dim mpi As New module_page_items
        '        mpi.module_page_id = mp.id
        '        mpi.module_item_id = id
        '        mpi.col = 1
        '        mpi.col = 1
        '        mpi.colspan = 1
        '        mpi.rowspan = 1
        '        mpi.is_required = mi.is_required
        '        mpi.is_show = 1
        '        mpi.condition = mi.condition
        '        mpi.control_type_id = mi.control_type_id
        '        mpi.default_value = mi.default_value
        '        mpi.disabled = mi.disabled
        '        mpi.help = mi.help
        '        mpi.icon = mi.icon
        '        mpi.placeholder = mi.placeholder
        '        mpi.readonly = mi.readonly
        '        mpi.row = mi.sort_order
        '        mpi.slug = mi.slug
        '        mpi.style = mi.style
        '        mpi.validation = mi.validation
        '        mpi.where_query = mi.where_query
        '        mpi.type = "MODULE-ITEM"

        '        mpi.slug = slug


        '        mpi.is_deleted = False


        '        db.module_page_items.Add(mpi)




        '    Next

        '    db.SaveChanges()

        'End If




        'If Not update And page.module.id = 10017 Then

        '    Dim process = GetFieldValue(page.module.database_table, "process_definition", "id", id, page.module)
        '    Dim task_definition_module = db.modules.Single(Function(f) f.id = 10013)
        '    Dim process_module = db.modules.Single(Function(f) f.id = 10017)
        '    Dim task_module = db.modules.Single(Function(f) f.id = 10031)
        '    Dim slc As Integer = 0
        '    For Each t In Helper.GetDataByWhere(task_definition_module, "process_definition = " & process & " AND is_deleted = 0 order by sort_order ").Rows
        '        Try
        '            Dim values As New List(Of FormValue)
        '            values.Add(New FormValue("process", id))
        '            values.Add(New FormValue("task_definition", t("id")))
        '            values.Add(New FormValue("name", t("name")))
        '            values.Add(New FormValue("status", 1))
        '            values.Add(New FormValue("role", GetFieldValue(task_definition_module.database_table, "role", "id", t("id"), page.module)))
        '            values.Add(New FormValue("created_on", Date.Now))

        '            Dim task_id = InsertModuleData(task_module, values)

        '            slc = slc + CInt(t("slc"))
        '        Catch ex As Exception

        '        End Try

        '    Next

        '    Try

        '        Dim query As String = ""
        '        Dim conn As New SqlConnection(GetConnectionString(page.module))
        '        Dim cmd As SqlCommand = New SqlCommand(query, conn)



        '        conn = New SqlConnection(GetConnectionString(page.module))
        '        query = "UPDATE processes SET slc = " & slc & ", due_date = dbo.DateAddWorkDay((SELECT slc FROM processes WHERE id = " & id & "),(SELECT created_on FROM processes WHERE id = " & id & ")) WHERE id = " & id
        '        Helper.log(query, True)
        '        cmd = New SqlCommand(query, conn)
        '        conn.Open()
        '        Dim exc = cmd.ExecuteNonQuery()
        '        conn.Close()
        '        Helper.log("Processes and Tasks: Execute " & exc, True)
        '    Catch ex As Exception
        '        Helper.log("Processes and Tasks: " & ex.ToString, True)
        '    End Try



        'End If

        'If page.module.id = 10013 Then
        '    Dim slc = 0

        '    Dim pd = GetFieldValue("task_definitions", "process_definition", "id", id, page.module)
        '    log("Task Definition: " & id)
        '    log("Process Definition: " & pd)


        '    Dim l = Helper.GetDataByWhere(db.modules.Find(10017), "process_definition = " & pd & " ")
        '    Try
        '        For Each t In l.Rows
        '            If Helper.GetDataByWhere(db.modules.Find(10031), "process = " & t("id") & " AND task_definition =  " & id).Rows.Count = 0 Then
        '                Dim values As New List(Of FormValue)
        '                values.Add(New FormValue("process", t("id")))
        '                values.Add(New FormValue("task_definition", id))
        '                values.Add(New FormValue("name", GetFieldValue("task_definitions", "name", "id", id, page.module)))
        '                values.Add(New FormValue("status", 1))
        '                values.Add(New FormValue("role", GetFieldValue("task_definitions", "role", "id", id, page.module)))
        '                values.Add(New FormValue("created_on", Date.Now))

        '                Dim task_id = InsertModuleData(db.modules.Find(10031), values)

        '                slc = slc + CInt(GetFieldValue("task_definitions", "slc", "id", id, page.module))
        '            End If
        '            Try

        '                Dim query As String = ""
        '                Dim conn As New SqlConnection(GetConnectionString(page.module))
        '                Dim cmd As SqlCommand = New SqlCommand(query, conn)



        '                conn = New SqlConnection(GetConnectionString(page.module))
        '                query = "UPDATE processes SET slc = (slc + " & slc & "), due_date = dbo.DateAddWorkDay((SELECT slc FROM processes WHERE id = " & t("id") & "),(SELECT created_on FROM processes WHERE id = " & t("id") & ")) WHERE id = " & t("id")
        '                Helper.log(query, True)
        '                cmd = New SqlCommand(query, conn)
        '                conn.Open()
        '                Dim exc = cmd.ExecuteNonQuery()
        '                conn.Close()
        '                Helper.log("Processes and Tasks: Execute " & exc, True)
        '            Catch ex As Exception
        '                Helper.log("Processes and Tasks: " & ex.ToString, True)
        '            End Try
        '        Next



        '    Catch ex As Exception

        '    End Try





        'End If




    End Sub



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

    Public Shared Function GetModuleIDFromBase(ByVal urlString As String) As Integer
        Dim id = urlString
        Dim module_id As Integer
        If id.Contains("&tab=") Then
            id = id.Substring(0, id.LastIndexOf("&tab="))

        End If
        Dim b As Byte() = Convert.FromBase64String(id)
        Dim url = System.Text.Encoding.UTF8.GetString(b)

        For Each l In url.Split("&")
            Dim ll = l.Split("=")

            If ll(0) = "module" Then
                module_id = CInt(ll(1))
            End If



        Next
        Return module_id
    End Function
    Public Shared Function GetDataIDFromBase(ByVal urlString As String) As Integer
        Dim id = urlString
        Dim data_id As Integer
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
                        join = join & "LEFT JOIN " & fm.database_table & " " & m.database_table & prefix & " ON t" & m.database_table & prefix & ".id = " & ii.foreign_module_id & "_" & ii.database_column & "." & i.database_column & " " & vbCrLf
                        join = join & "LEFT JOIN " & fm.database_table & " " & m.database_table & prefix & " ON t" & m.database_table & prefix & ".id = " & ii.foreign_module_id & "_" & ii.database_column & "." & i.database_column & " " & vbCrLf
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
                        join = join & "LEFT JOIN " & fm.database_table & " " & m.database_table & prefix & " ON " & m.database_table & prefix & ".id = " & ii.foreign_module_id & "_" & ii.database_column & "." & i.database_column & " " & vbCrLf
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
                Dim child_module_id = CInt(d("module"))
                Dim child_data_id = CInt(d("data"))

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
                Dim child_module_id = CInt(d("module"))
                Dim child_data_id = CInt(d("data"))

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
                Dim child_module_id = CInt(d("module"))
                Dim child_data_id = CInt(d("data"))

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

    Public Shared Function ExecuteCondition(ByVal query As String) As Boolean
        Dim value As Boolean = False
        If Not query Is Nothing And query <> "" Then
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
            End Try
        Else
            value = True
        End If


        Return value
    End Function

    Public Shared Sub DeleteFile(ByVal id As Integer, ByVal mid As Integer, ByVal item As Integer, ByVal data As Integer, ByVal db As BSABEntities)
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
    Public Shared Sub DeleteFile(ByVal id As Integer, ByVal mid As Integer, ByVal item As Integer, ByVal data As Integer, ByVal db As BSABEntities, ByVal connectionString As String)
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


    Public Shared Sub DeleteModule(ByVal id As Integer)
        Try

            Dim query As String = ""

            Dim db As New BSABEntities
            Dim conn As New SqlConnection(GetConnectionString(db.modules.Find(id)))



            query = "DELETE FROM module_page_items WHERE module_item_id IN( SELECT id FROM module_items WHERE module_id = " & id.ToString & ")"
            Dim cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()


            query = "DELETE FROM module_pages WHERE module_id = " & id.ToString & ""
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()


            query = "DELETE FROM module_items WHERE module_id = " & id.ToString
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM module_subscriptions WHERE module = " & id.ToString & ""
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM system_menus WHERE route_module = " & id.ToString & ""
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
    Public Shared Sub DeleteModule(ByVal id As Integer, ByVal connectionString As String)
        Try

            Dim query As String = ""

            Dim db As New BSABEntities
            Dim conn As New SqlConnection(connectionString)



            query = "DELETE FROM module_page_items WHERE module_item_id IN( SELECT id FROM module_items WHERE module_id = " & id.ToString & ")"
            Dim cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()


            query = "DELETE FROM module_pages WHERE module_id = " & id.ToString & ""
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()


            query = "DELETE FROM module_items WHERE module_id = " & id.ToString
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM module_subscriptions WHERE module = " & id.ToString & ""
            cmd = New SqlCommand(query, conn)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            query = "DELETE FROM system_menus WHERE route_module = " & id.ToString & ""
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

    Public Shared Sub DeleteModuleItem(ByVal id As Integer)
        Try

            Dim db As New BSABEntities
            Dim item = db.module_items.Single(Function(f) f.id = id)
            Dim query As String = ""
            Dim conn As New SqlConnection(GetConnectionString(item.module))
            Dim cmd As SqlCommand = New SqlCommand(query, conn)



            conn = New SqlConnection(GetConnectionString(item.module))
            query = "DELETE FROM module_page_items WHERE module_item_id = " & id.ToString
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

    Public Shared Sub DeleteModuleItem(ByVal id As Integer, ByVal connectionString As String, ByVal connectionString2 As String)
        Try

            Dim db As New BSABEntities(connectionString)
            Dim item = db.module_items.Single(Function(f) f.id = id)
            Dim query As String = ""
            Dim conn As New SqlConnection(connectionString2)
            Dim cmd As SqlCommand = New SqlCommand(query, conn)



            conn = New SqlConnection(connectionString2)
            query = "DELETE FROM module_page_items WHERE module_item_id = " & id.ToString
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

    Public Shared Sub ClearSystem(ByVal db As BSABEntities, ByVal connectionString As String)
        Dim r As New List(Of Integer)
        For Each m In db.modules.Where(Function(f) f.module_type_id <> 1)
            r.Add(m.id)
        Next
        For Each l In r
            Helper.DeleteModule(l, connectionString)
        Next

    End Sub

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


                    query = "UPDATE " & mm.database_table & " SET " & i.database_column & " = '" & mm.id.ToString & "' WHERE id = " & identity.ToString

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
                    query = query & "[module] [bigint] NULL,"
                    query = query & "[data] [bigint] NULL,"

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

                                    Dim iid = CInt(target_module)
                                    Dim tt = db.modules.Single(Function(f) f.id = iid)
                                    'Create Sub Data
                                    query = "INSERT INTO  " & tt.database_table & " (module, data, is_deleted) VALUES(" & m.id & ", " & identity & ", 0); SELECT SCOPE_IDENTITY();"

                                    conn = New SqlConnection(GetConnectionString(m))
                                    cmd = New SqlCommand(query, conn)
                                    conn.Open()
                                    Dim iidentity = cmd.ExecuteScalar()
                                    conn.Close()
                                    Dim sr As New SubReference
                                    sr.data = iidentity
                                    sr.module = tt.id
                                    sr.field = i.id

                                    child_data = iidentity
                                    child_module = tt.id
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
                query = "UPDATE " & m.database_table & " SET child_module = " & child_module & ", child_data = " & child_data & ", note = '" & JsonConvert.SerializeObject(subref) & "' WHERE id = " & identity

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


        Return InRole
    End Function
    Public Shared Function GetFormItems(ByVal page As module_pages, ByVal autoCols As Boolean, ByVal cols As Integer, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal data_row As DataRow) As List(Of module_page_items)
        Dim listItem As New List(Of module_page_items)
        If autoCols And cols = 1 Then
            Dim c = 1
            Dim r = 1
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name <> "LONG-TEXT" And f.control_types.name <> "WYSIWYG" And f.control_types.name <> "FILE-UPLOAD" And f.control_types.name <> "IMAGE" And f.control_types.name <> "DOCUMENT"))
                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.condition, Session, Form)
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.module_items.condition, Session, Form)
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                    End If

                End If

                If display Then
                    i.col = c
                    i.row = r
                    listItem.Add(i)
                    c = c + 1
                    If c > 3 Then
                        c = 1
                        r = r + 1
                    End If
                End If

            Next
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name = "LONG-TEXT" Or f.control_types.name = "WYSIWYG" Or f.control_types.name = "FILE-UPLOAD" Or f.control_types.name = "IMAGE" Or f.control_types.name = "DOCUMENT"))

                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.condition, Session, Form)
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.module_items.condition, Session, Form)
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                    End If

                End If

                If display Then
                    i.col = 1
                    i.row = r
                    i.colspan = 3
                    r = r + 1
                    listItem.Add(i)
                End If


            Next
        Else
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True)

                Dim display = True
                If Not i.condition Is Nothing Then
                    If i.condition <> "" Then
                        Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.condition, Session, Form)
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                    End If
                ElseIf Not i.module_items.condition Is Nothing Then
                    If i.module_items.condition <> "" Then
                        Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.module_items.condition, Session, Form)
                        display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                    End If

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

            Helper.log("Execute " & exc)

            If exc = 1 Then
                exec = True
            End If
        Catch ex As Exception
            Helper.log("Execute Tasks: " & ex.ToString)
            Helper.log("Execute Tasks: " & ex.StackTrace)
        Finally
            conn.Close()
        End Try

        Return exec
    End Function


    Public Shared Function TableHasColumn(ByVal m As [module], ByVal columnName As String) As Boolean
        If Helper.ExecuteCondition("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "' AND syscolumns.name = '" & columnName & "'") Then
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

    Public Shared Function GetUserLoginProfile(ByVal db As BSABEntities) As UserLoginProfile

        If HasUserProfile() Then
            Dim UserLoginProfile As UserLoginProfile
            Dim upid = CInt(HttpContext.Current.Session("USER_PROFILE_ID"))
            Dim up = db.user_profiles.Single(Function(f) f.id = upid)

            UserLoginProfile = New UserLoginProfile()
            UserLoginProfile.userProfile = up
            UserLoginProfile.user = db.users.Single(Function(f) f.id = up.user)
            UserLoginProfile.entity = db.entities.Single(Function(f) f.id = up.entity)
            UserLoginProfile.forms = db.forms.Where(Function(f) f.entity = up.entity And f.is_deleted = False And f.type = 2).ToList
            UserLoginProfile.formSubmissions = New List(Of FormSubmissionPack)
            For Each fs In db.form_submissions.Where(Function(f) f.entity = UserLoginProfile.entity.id And f.is_deleted = False)
                Dim s As New FormSubmissionPack
                s.form = db.forms.Single(Function(f) f.id = fs.form)
                s.formSubmission = fs
                s.formSubmissionVersion = db.form_submission_versions.Where(Function(f) f.form_submission = fs.id).OrderByDescending(Function(f) f.date_created).First
                UserLoginProfile.formSubmissions.Add(s)

            Next
            Return UserLoginProfile
        Else
            Return Nothing
        End If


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
        HttpContext.Current.Session.Add("SweetStatus", "error")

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
            Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & tableName & "'", conn)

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

                    Dim formType = db.forms.Single(Function(f) f.id = formID)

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


                            For Each module_page In formType.forms.Split(",")
                                Try
                                    Dim ft1ID = Guid.Parse(module_page)
                                    Dim formType1 = db.forms.Single(Function(f) f.id = ft1ID)


                                    For Each mm In formType1.form_modules.Split(",")
                                        Dim mpid = CInt(mm)

                                        Dim mp = db.module_pages.Single(Function(f) f.id = mpid)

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

                                            Try
                                                Dim sameData = db.form_submission_data.Single(Function(f) f.form = formType.id And f.form_module = mp.module_id And f.submission_version = formSubmissionVersion.id)
                                                Dim formData As New form_submission_data
                                                formData.is_deleted = 0
                                                formData.date_created = Date.Now
                                                formData.created_by = CInt(Session("CURRENT_USER_ID"))
                                                formData.form = formType.id
                                                formData.form_module = mp.module_id
                                                formData.form_module_page = mpid
                                                formData.data = sameData.data
                                                formData.submission_version = formSubmissionVersion.id

                                                db.form_submission_data.Add(formData)

                                            Catch ex As Exception
                                                responseMessage = responseMessage & ("Inserting:  " & formSubmission.system_defaults)
                                                Dim iidentity As New Object
                                                Dim insert = False
                                                If Not formType1.initial_data_expression Is Nothing Then
                                                    If formType1.initial_data_expression <> "" Then
                                                        Try
                                                            Dim qv = Helper.GetQueryDataTable("SELECT * FROM " & mp.module.database_table & " WHERE is_deleted = 0 AND " & Helper.ParseQueryHtml(formType1.initial_data_expression, Session, Nothing))
                                                            If Not qv Is Nothing Then
                                                                If qv.Rows.Count > 0 Then
                                                                    For Each r As DataRow In qv.Rows
                                                                        iidentity = r(0).ToString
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
                                                    Dim cmd As SqlCommand = New SqlCommand(query, conn)

                                                    conn.Open()
                                                    iidentity = cmd.ExecuteScalar()
                                                    conn.Close()


                                                End If

                                                Dim formData As New form_submission_data
                                                formData.is_deleted = 0
                                                formData.date_created = Date.Now
                                                formData.created_by = CInt(Session("CURRENT_USER_ID"))
                                                formData.form = formType.id
                                                formData.form_module = mp.module_id
                                                formData.form_module_page = mpid
                                                formData.data = CInt(iidentity)
                                                formData.submission_version = formSubmissionVersion.id

                                                db.form_submission_data.Add(formData)
                                            End Try



                                            db.SaveChanges()



                                        End If






                                    Next
                                Catch ex As Exception
                                    responseMessage = responseMessage & ("Exp:  " & ex.Message)
                                    responseMessage = responseMessage & ("Exp:  " & ex.StackTrace)
                                    'Response.Write(ex.StackTrace)
                                End Try


                            Next



                        Next

                    Else

                        If Not entityGroups Is Nothing And entityGroups <> "" Then
                            For Each entityGroup In entityGroups.Split(",")

                            Next
                        End If


                    End If


                Catch ex As Exception
                    'Helper.log("Create Form: " & ex.Message)
                    responseMessage = responseMessage & ("Exp:  " & ex.Message)
                    responseMessage = responseMessage & ("Exp:  " & ex.StackTrace)
                End Try




            Next

            If sId <> "" Then
                'Response.Write("FormView?id=" & sId)
            Else

            End If



        Catch ex As Exception

            responseMessage = responseMessage & ("Exp:  " & ex.Message)
            responseMessage = responseMessage & ("Exp:  " & ex.StackTrace)

        End Try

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
    Public Shared Function ProcessDocument(ByVal m As Integer, ByVal field As Integer, ByVal pfield As Integer, ByVal data As Integer, ByVal db As BSABEntities, ByVal Session As Dictionary(Of String, Object), Optional connectionString As String = "") As String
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
                            Dim parent_module_id = CInt(r("module"))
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

                    Dim app = DatabaseHelp.GetQueryDatatable("select TOP 1 s.application_name, s.application_description, f.content FROM [system_setting] s LEFT JOIN [files] f ON s.logo = f.id ", connStringFinal)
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