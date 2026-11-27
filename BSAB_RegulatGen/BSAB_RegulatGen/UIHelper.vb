Imports System.Reflection
Imports System.Web
Imports BSAB_RegulatGen

Public Class UIHelper

    Public Shared Function ShowViewPortal(ByVal m As [module], ByVal id As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String, Optional pageName As String = Nothing, Optional db As BSABEntities = Nothing) As String
        Dim html = ""

        Dim module_id As String
        Dim data_id As String
        If db Is Nothing Then
            db = New BSABEntities(Helper.GetSessionConnectionString(Session))
        End If

        Dim edit As Boolean
        Dim datatable As DataTable
        Dim pg As module_pages
        Dim total As Integer = 0







        Try
            Dim isbase = False

            If Not id Is Nothing Then
                isbase = True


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
                    If ll(0) = "data" Then
                        data_id = ll(1)
                    End If


                Next
            End If

            Dim uid = Guid.Parse(module_id)

            m.data_source = Helper.GetDataSessionConnectionString(Session)



            If Not data_id Is Nothing Then
                edit = True
                Dim rows = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                Dim row = rows.Rows(0)

                html = html & "<div class='row'>"




                html = html & "<div class='col-md-3'>"
                'html = html & "<div class='card'>"
                'html = html & "<div class='card-body'>"
                'html = html & "<div class='d-lg-flex'>"
                'html = html & "<div class='card'>"
                html = html & "<ul class='nav nav-tabs nav-tabs-vertical nav-tabs-vertical-start wmin-lg-200 me-lg-3 mb-3 mb-lg-0'>"

                Dim countA = 0
                If pageName Is Nothing Or pageName = "" Then
                    pageName = "Edit " & m.name
                End If

                For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2 And f.name = pageName).Take(1)
                    Dim icon = mp.icon

                    If icon Is Nothing Or icon = "" Then
                        icon = mp.module.icon
                    End If
                    If countA = 0 Then
                        html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                    Else
                        html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                    End If
                    countA = countA + 1
                Next

                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        If Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecutePageCondition(mp, row, Session) Then

                            Dim IsReadOnly = False

                            Dim icon = mp.icon

                            If icon Is Nothing Or icon = "" Then
                                icon = mp.module.icon
                            End If
                            If countA = 0 Then
                                html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='emptyMenuBar();'  href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                            End If
                            countA = countA + 1

                        End If

                    Next

                End If
                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 And Not row(s.database_column) Is Nothing And m.database_table <> "users" Then

                        Dim vv = row(s.database_column)
                        If Not IsDBNull(vv) Then
                            Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString & "'").Rows

                            If Not data Is Nothing Then
                                If countA = 0 Then
                                    html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                                Else
                                    html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                                End If
                                countA = countA + 1
                            End If
                        End If


                    End If
                Next
                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Dim vv = row(s.database_column)
                    If Not IsDBNull(vv) Then
                        Try
                            If countA = 0 Then
                                html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                            End If
                            countA = countA + 1
                        Catch ex As Exception
                            'html = html & "<li class='nav-item'><a   href='#vertical-left-tab-sub-error' class='nav-link active' data-bs-toggle='tab'>&nbsp; " & ex.Message & "</a></li>"

                        End Try
                    End If


                Next
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                    If m.database_table <> "users" Then
                        Dim aliasValue = row(m.alias)
                        If IsDBNull(aliasValue) Then
                            aliasValue = m.name
                        End If
                        If s.module.database_table = s.module1.database_table Then
                            If countA = 0 Then



                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.name & " >> (" & s.module.name & ") </a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.name & " >> (" & s.module.name & ")</a></li>"
                            End If
                        Else
                            If countA = 0 Then



                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.module.name & " </a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.module.name & " </a></li>"
                            End If
                        End If

                        countA = countA + 1
                    End If
                    If m.database_table = "users" And s.module.module_type_id = 1 Then
                        Dim aliasValue = row(m.alias)
                        If IsDBNull(aliasValue) Then
                            aliasValue = m.name
                        End If
                        If s.module.database_table = s.module1.database_table Then
                            If countA = 0 Then



                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.name & " >> (" & s.module.name & ") </a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.name & " >> (" & s.module.name & ")</a></li>"
                            End If
                        Else
                            If countA = 0 Then



                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.module.name & " >> " & s.name & " </a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='return loadViewAjax(""/Ajax/ModuleRelated?id=" & s.module.id.ToString() & "&data=" & data_id & "&column=" & s.database_column & "&alias=" & System.Net.WebUtility.UrlEncode(aliasValue) & "&return_url=" & return_url & """,""vertical-left-tab-related-" & s.id.ToString() & "-body"");' href='#vertical-left-tab-related-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i>&nbsp; " & s.module.name & " >> " & s.name & "</a></li>"
                            End If
                        End If

                        countA = countA + 1
                    End If

                Next


                html = html & "</ul>"
                html = html & "</div>"


                html = html & "<div class='col-md-9'>"
                html = html & "<div class='tab-content '>"
                countA = 0
                For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2 And f.name = pageName).Take(1)
                    mp.module.data_source = Helper.GetDataSessionConnectionString(Session)
                    Dim IsReadOnly = True
                    ''html = html & "<button type='button' class='btn btn-light' data-dismiss='modal'>" & mp.label & "</button>"
                    Dim condition = mp.condition
                    If Not condition Is Nothing And condition <> "" Then
                        'condition = condition.Replace("'", "")
                        If BSAB_RegulatGen.Helper.ExecutePageCondition(mp, row, Session) Then
                            IsReadOnly = False
                        Else
                            IsReadOnly = True
                        End If
                    Else
                        IsReadOnly = False


                    End If


                    If countA = 0 Then
                        html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                    Else
                        html = html & " <div class='tab-pane fade' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                    End If
                    Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'").Rows
                    Dim r = data(0)
                    html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mp, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, Form, Session, r, Nothing, Nothing, IsReadOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)
                    html = html & "</div>"

                    countA = countA + 1
                Next

                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                        Try
                            mp.module.data_source = Helper.GetDataSessionConnectionString(Session)
                            Dim query = Helper.ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                            'html = html & query
                            If Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecutePageCondition(mp, row, Session) Then
                                Dim IsReadOnly = False
                                If countA = 0 Then
                                    html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                                Else
                                    html = html & " <div class='tab-pane fade' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                                End If
                                Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'").Rows
                                Dim r = data(0)
                                html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mp, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, Form, Session, r, Nothing, Nothing, IsReadOnly, Nothing, Nothing, False, True, "/PostAjax/", "", False, False, True)


                                html = html & "</div>"

                                countA = countA + 1


                            End If
                        Catch ex As Exception
                            html = html & "Error: " & ex.Message
                        End Try






                    Next

                End If

                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    s.module1.data_source = Helper.GetDataSessionConnectionString(Session)
                    If s.module1.module_type_id = 2 And Not row(s.database_column) Is Nothing Then
                        html = html & " <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id.ToString() & "'>"

                        If Not IsDBNull(row(s.database_column)
                                        ) Then

                            If row(s.database_column).ToString <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                'Try
                                '    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                                '        If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                                '            IsReadyOnly = False
                                '        End If
                                '    End If

                                'Catch ex As Exception
                                '    Helper.log("Role Check: " & ex.Message)
                                '    Helper.log("Role Check: " & ex.StackTrace)
                                'End Try



                                Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString & "'").Rows


                                If Not data Is Nothing Then
                                    If data.Count > 0 Then
                                        Dim r = data(0)
                                        html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 3), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url & "&tab=vertical-left-tab-sub-" & s.id.ToString() & "", Form, Session, r, Nothing, Nothing, IsReadyOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)
                                    Else
                                        '    Dim h As New List(Of FormValue)
                                        '    h.Add(New FormValue("parent_module", s.module.id.ToString()))
                                        '    h.Add(New FormValue("parent_field", s.database_column))
                                        '    h.Add(New FormValue("parent_data", row("id").ToString()))


                                        '    For Each i In m.module_items
                                        '        For Each ii In s.module1.module_items
                                        '            If i.database_column = ii.database_column Then
                                        '                If Not IsDBNull(row(i.database_column)) Then
                                        '                    h.Add(New FormValue(ii.database_column, row(i.database_column).ToString))
                                        '                End If

                                        '            End If
                                        '        Next

                                        '    Next


                                        '    html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "ActionAdd_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, Nothing, h, Nothing, False, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True, True, 1)
                                        html = html & "<h5 style='text-align: center;'>No " & s.name & " data record found.</h5>"

                                    End If
                                Else
                                    html = html & "Nothing here"
                                End If

                            Else

                                'Dim h As New List(Of FormValue)
                                'h.Add(New FormValue("parent_module", s.module.id.ToString()))
                                'h.Add(New FormValue("parent_field", s.database_column))
                                'h.Add(New FormValue("parent_data", row("id").ToString()))


                                'For Each i In m.module_items
                                '    For Each ii In s.module1.module_items
                                '        If i.database_column = ii.database_column Then
                                '            If Not IsDBNull(row(i.database_column)) Then
                                '                h.Add(New FormValue(ii.database_column, row(i.database_column).ToString))
                                '            End If

                                '        End If
                                '    Next

                                'Next


                                'html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, Nothing, h, Nothing, Nothing, Nothing, False, True, "/PostAjax/", "", True, True, True, True, True, 1)

                            End If
                        Else
                            'Dim h As New List(Of FormValue)
                            'h.Add(New FormValue("parent_module", s.module.id.ToString()))
                            'h.Add(New FormValue("parent_field", s.database_column))
                            'h.Add(New FormValue("parent_data", row("id").ToString()))
                            'For Each i In m.module_items
                            '    For Each ii In s.module1.module_items
                            '        If i.database_column = ii.database_column Then
                            '            If Not IsDBNull(row(i.database_column)) Then
                            '                h.Add(New FormValue(ii.database_column, row(i.database_column).ToString))
                            '            End If

                            '        End If
                            '    Next

                            'Next
                            'html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, Nothing, h, Nothing, Nothing, Nothing, False, True, "/PostAjax/", "", True, True, True, True, True, 1)

                        End If




                        html = html & "</div>"
                    End If
                Next

                'For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                '    s.module.data_source = Helper.GetDataSessionConnectionString(Session)
                '    Try
                '        If countA = 0 Then
                '            html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id.ToString() & "'>"
                '        Else
                '            html = html & " <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id.ToString() & "'>"
                '        End If

                '        If Not IsDBNull(row(s.database_column)
                '                            ) Then

                '            If row(s.database_column) <> "" Then

                '                Dim IsReadyOnly = True

                '                'If s.module1.module_type_id = 2 Then
                '                '    IsReadyOnly = False
                '                'End If
                '                Try
                '                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                '                        If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module.permissions) Then
                '                            IsReadyOnly = False
                '                        End If
                '                    End If

                '                Catch ex As Exception
                '                    Helper.log("Role Check: " & ex.Message)
                '                    Helper.log("Role Check: " & ex.StackTrace)
                '                End Try
                '                Dim datatableSource = ""
                '                If Not s.datatable Is Nothing And s.datatable <> "" Then
                '                    datatableSource = s.datatable
                '                Else
                '                    datatableSource = s.module.database_table & ";" & s.module.alias
                '                End If



                '                Dim dt = datatableSource.Split(";")
                '                Dim mmid = Guid.Parse(Helper.GetFieldValue("modules", "id", "database_table", dt(0), m))
                '                Dim mm = db.modules.Single(Function(f) f.id = mmid)
                '                mm.data_source = Helper.GetDataSessionConnectionString(Session)
                '                For Each r In row(s.database_column).ToString.Split(",")



                '                    Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(mm, "id = '" & r & "'").Rows
                '                    Dim rr = data(0)
                '                    html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mm.module_pages.First(Function(f) f.page_type_id = 3), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, rr, Nothing, Nothing, IsReadyOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True, True)

                '                Next







                '            End If

                '        End If




                '        html = html & "</div>"
                '        countA = countA + 1
                '    Catch ex As Exception

                '    End Try
                'Next

                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                    If m.database_table <> "users" Then
                        html = html & " <div style='overflow: auto;' class='tab-pane fade' id='vertical-left-tab-related-" & s.id.ToString() & "'>"


                        html = html & "<div class=''>"
                        html = html & "<div class='card-body' id='vertical-left-tab-related-" & s.id.ToString() & "-body'>"

                        html = html & "</div>"
                        html = html & "</div>"

                        html = html & "</div>"
                    End If

                Next
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                    If m.database_table = "users" And s.module.module_type_id = 1 Then
                        html = html & " <div style='overflow: auto;' class='tab-pane fade' id='vertical-left-tab-related-" & s.id.ToString() & "'>"


                        html = html & "<div class=''>"
                        html = html & "<div class='card-body' id='vertical-left-tab-related-" & s.id.ToString() & "-body'>"

                        html = html & "</div>"
                        html = html & "</div>"

                        html = html & "</div>"
                    End If

                Next

                html = html & "</div>"
                html = html & "</div>"




                html = html & "</div>"





            Else
                Dim where As String = ""
                Try

                    If pg.hide_until_search Then
                        datatable = Nothing
                        If Not Session(m.id.ToString() & "SearchWhere") Is Nothing And Session(m.id.ToString() & "SearchWhere") <> "" Then
                            where = Session(m.id.ToString() & "SearchWhere")
                        End If
                    Else
                        If Not Session(m.id.ToString() & "SearchWhere") Is Nothing And Session(m.id.ToString() & "SearchWhere") <> "" Then
                            where = Session(m.id.ToString() & "SearchWhere")
                        End If
                    End If
                Catch ex As Exception
                End Try
                Dim count = BSAB_RegulatGen.DatabaseHelp.GetAllModuleDataCount(m, "")
                datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(m, where, 0, count)



                html = html & "<div class='card'>"

                Dim page = m.module_pages.First(Function(f) f.page_type_id = 4)
                html = html & "<div class='card-header header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>"
                html = html & "<p>" & page.module.description & "</p>"
                html = html & "<div class='header-elements'><div class='list-icons'>"
                ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                'html = html & html)
                If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then
                    If Session(page.module.id.ToString() & "SearchWhere") <> "" Then
                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"
                    End If
                End If



                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='list-icons-item' ><i class='icon-sync'></i></a>"
                End If


                'html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-target='#modal_add_module'> <i class='icon-add ml-2'></i> Add " & m.name & " </button>"
                'html = html & "<div id='modal_add_module' class='modal modal-blur fade' tabindex='-1'>"
                'html = html & "<div class='modal-dialog'>"
                'html = html & "<div class='modal-content'>"
                'html = html & "<div class='modal-header'>"
                'html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & m.name & " </h5>"
                'html = html & "<button type='button' class='close' data-dismiss='modal'>&times;</button>"
                'html = html & "</div>"
                'html = html & "<div class='modal-body'>"
                'html = html & BSAB_RegulatGen.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 1), "_add_module", return_url.Substring(0, return_url.LastIndexOf("?")) & "?id=[id]", Nothing))
                'html = html & "</div>"
                'html = html & "<div class='modal-footer'>"
                'html = html & "<button class='btn btn-link' data-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
                'html = html & "</div>"
                'html = html & "</div>"
                'html = html & "</div>"
                'html = html & "</div>"

                html = html & "<a class='list-icons-item' data-action='collapse'></a>"
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                        If BSAB_RegulatGen.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                            html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id.ToString() & "' class='list-icons-item' ><i class='icon-cogs'></i></a>"
                        End If
                    End If

                End If


                html = html & "<a class='list-icons-item' data-action='fullscreen'></a>"
                html = html & "</div></div></div>"




                html = html & "<div class='card-body'>"

                html = html & BSAB_RegulatGen.BuilderHelper.ShowTablehtml(m.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, return_url, datatable, datatable, Session, Form, Nothing, True, True, Nothing, False, False, total, False, Nothing, "PostAjax/", True)


                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"


            End If










        Catch ex As Exception
            html = html & ex.Message
            html = html & ex.StackTrace
        End Try


        db.Database.Connection.Close()
        Return html
    End Function


    Public Shared Function ShowViewPortalNew(ByVal m As [module],
                                      ByVal id As String,
                                      ByVal Session As Dictionary(Of String, Object),
                                      ByVal Form As Dictionary(Of String, String),
                                      ByVal return_url As String) As String
        Dim sb As New Text.StringBuilder(64 * 1024)

        ' ---------------------------
        ' Small local helpers
        ' ---------------------------
        Dim HtmlEnc As Func(Of Object, String) =
        Function(v As Object) If(v Is Nothing, "", System.Web.HttpUtility.HtmlEncode(v.ToString()))

        Dim AddTab As Action(Of String, String, String, Boolean) =
        Sub(targetId As String, icon As String, name As String, isActive As Boolean)
            sb.Append("<li class='nav-item'>")
            sb.Append("<a onclick='emptyMenuBar();' href='#").Append(HtmlEnc(targetId)).Append("' ")
            sb.Append("class='nav-link ").Append(If(isActive, "active", "")).Append("' data-bs-toggle='tab'>")
            If Not String.IsNullOrWhiteSpace(icon) Then
                sb.Append("<i class='").Append(HtmlEnc(icon)).Append(" mr-2'></i>&nbsp;")
            End If
            sb.Append(HtmlEnc(name)).Append("</a></li>")
        End Sub

        Dim OpenPane As Action(Of String, Boolean, Boolean) =
        Sub(targetId As String, isActive As Boolean, scroll As Boolean)
            sb.Append(" <div ").Append(If(scroll, "style='overflow: auto;'", "")).
               Append(" class='tab-pane fade ").Append(If(isActive, " show active", "")).
               Append("' id='").Append(HtmlEnc(targetId)).Append("'>")
        End Sub

        Dim ClosePane As Action =
        Sub() sb.Append("</div>")

        ' ---------------------------
        ' Start
        ' ---------------------------
        Dim module_id As String = Nothing
        Dim data_id As String = Nothing

        Try
            Dim pageForView As module_pages = Nothing

            ' Create EF context with guaranteed disposal
            Using db As New BSABEntities(Helper.GetSessionConnectionString(Session))

                ' Resolve the "viewer" page (type 4) or fallback to list (type 2)
                Try
                    pageForView = m.module_pages.First(Function(f) f.page_type_id = 4)
                Catch
                    pageForView = m.module_pages.First(Function(f) f.page_type_id = 2)
                End Try

                ' If an encoded id is present, decode & extract module/data
                Dim isViewMode As Boolean = False
                If Not String.IsNullOrWhiteSpace(id) Then
                    isViewMode = True

                    ' strip any &tab=
                    If id.Contains("&tab=") Then id = id.Substring(0, id.LastIndexOf("&tab=", StringComparison.Ordinal))

                    ' decode Base64 safely
                    Dim raw As String = Nothing
                    Try
                        Dim b As Byte() = Convert.FromBase64String(id)
                        raw = Text.Encoding.UTF8.GetString(b)
                    Catch
                        ' invalid Base64 => treat as list mode
                        isViewMode = False
                    End Try

                    If isViewMode AndAlso Not String.IsNullOrWhiteSpace(raw) Then
                        For Each pair In raw.Split("&"c)
                            Dim kv = pair.Split("="c)
                            If kv.Length = 2 Then
                                If kv(0) = "module" Then module_id = kv(1)
                                If kv(0) = "data" Then data_id = kv(1)
                            End If
                        Next

                        ' sanity checks
                        Dim guidTmp As Guid
                        If String.IsNullOrWhiteSpace(module_id) OrElse Not Guid.TryParse(module_id, guidTmp) Then
                            isViewMode = False
                        End If
                        If String.IsNullOrWhiteSpace(data_id) Then
                            isViewMode = False
                        End If
                    End If
                End If

                m.data_source = Helper.GetDataSessionConnectionString(Session)

                If isViewMode Then
                    ' ------- DETAIL (VIEW/EDIT) MODE -------
                    ' Load the current record once
                    Dim rows = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.Replace("'", "''").ToUpper() & "'")
                    If rows Is Nothing OrElse rows.Rows.Count = 0 Then
                        Return "<div class='alert alert-warning'>No record found.</div>"
                    End If
                    Dim row = rows.Rows(0)

                    sb.Append("<div class='row'>")

                    ' LEFT: Vertical tabs
                    sb.Append("<div class='col-md-3'>")
                    sb.Append("<ul class='nav nav-tabs nav-tabs-vertical nav-tabs-vertical-start wmin-lg-200 me-lg-3 mb-3 mb-lg-0'>")

                    Dim tabCount As Integer = 0
                    Dim pageName = "Edit " & m.name

                    ' Main "Edit" page (page_type_id=2, exact name)
                    For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2 AndAlso f.name = pageName).Take(1)
                        Dim icon = If(String.IsNullOrWhiteSpace(mp.icon), mp.module.icon, mp.icon)
                        AddTab($"vertical-left-tab-{mp.id}", icon, mp.name, tabCount = 0)
                        tabCount += 1
                    Next

                    ' MODAL-ACTION pages (condition + role)
                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                        If Helper.IsInRole(Session, mp) AndAlso BSAB_RegulatGen.Helper.ExecutePageCondition(mp, row, Session) Then
                            Dim icon = If(String.IsNullOrWhiteSpace(mp.icon), mp.module.icon, mp.icon)
                            AddTab($"vertical-left-tab-{mp.id}", icon, mp.name, tabCount = 0)
                            tabCount += 1
                        End If
                    Next

                    ' Child MODULE items
                    For Each s In m.module_items.Where(Function(f) f.foreign_module_id IsNot Nothing AndAlso f.control_types.name = "MODULE")
                        If s.module1.module_type_id = 2 AndAlso Not IsDBNull(row(s.database_column)) AndAlso m.database_table <> "users" Then
                            AddTab($"vertical-left-tab-sub-{s.id}", s.module1.icon, s.name, tabCount = 0)
                            tabCount += 1
                        End If
                    Next

                    ' MULTIPLE-DROPDOWN items (each shows its related forms)
                    For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                        Try
                            AddTab($"vertical-left-tab-sub-{s.id}", s.icon, s.name, tabCount = 0)
                            tabCount += 1
                        Catch ex As Exception
                            Helper.log("MULTIPLE-DROPDOWN (tabs): " & ex.Message)
                        End Try
                    Next

                    ' Reverse FK (related) items
                    For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                        If m.database_table <> "users" Then
                            AddTab($"vertical-left-tab-related-{s.id}", s.module.icon, s.module1.name, tabCount = 0)
                            tabCount += 1
                        End If
                    Next

                    sb.Append("</ul>") ' /nav
                    sb.Append("</div>") ' /col-left

                    ' RIGHT: Tab panes
                    sb.Append("<div class='col-md-9'><div class='tab-content'>")
                    Dim paneIdx As Integer = 0

                    ' --- Pane: Main edit (read-only governed by condition) ---
                    For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2 AndAlso f.name = pageName).Take(1)
                        mp.module.data_source = Helper.GetDataSessionConnectionString(Session)
                        Dim isReadOnly As Boolean = True
                        If String.IsNullOrWhiteSpace(mp.condition) Then
                            isReadOnly = False
                        Else
                            isReadOnly = Not BSAB_RegulatGen.Helper.ExecutePageCondition(mp, row, Session)
                        End If

                        OpenPane($"vertical-left-tab-{mp.id}", paneIdx = 0, False)
                        Dim r = rows.Rows(0) ' already loaded
                        sb.Append(BSAB_RegulatGen.BuilderHelper.Form2html(mp,
                                                                     $"Action_{row("id").ToString()}_{mp.id}",
                                                                     return_url,
                                                                     Form,
                                                                     Session,
                                                                     r,
                                                                     Nothing,
                                                                     Nothing,
                                                                     isReadOnly,
                                                                     Nothing,
                                                                     Nothing,
                                                                     False,
                                                                     True,
                                                                     "/PostAjax/",
                                                                     "",
                                                                     True,
                                                                     False,
                                                                     True))
                        ClosePane()
                        paneIdx += 1
                    Next

                    ' --- Pane: MODAL-ACTION pages (editable) ---
                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                        mp.module.data_source = Helper.GetDataSessionConnectionString(Session)
                        If Helper.IsInRole(Session, mp) AndAlso BSAB_RegulatGen.Helper.ExecutePageCondition(mp, row, Session) Then
                            OpenPane($"vertical-left-tab-{mp.id}", paneIdx = 0, False)
                            Dim r = rows.Rows(0)
                            sb.Append(BSAB_RegulatGen.BuilderHelper.Form2html(mp,
                                                                         $"Action_{row("id").ToString()}_{mp.id}",
                                                                         return_url,
                                                                         Form,
                                                                         Session,
                                                                         r,
                                                                         Nothing,
                                                                         Nothing,
                                                                         False,
                                                                         Nothing,
                                                                         Nothing,
                                                                         False,
                                                                         True,
                                                                         "/PostAjax/",
                                                                         "",
                                                                         False,
                                                                         False,
                                                                         True))
                            ClosePane()
                            paneIdx += 1
                        End If
                    Next

                    ' --- Pane: Child MODULE items (view/add if missing) ---
                    For Each s In m.module_items.Where(Function(f) f.foreign_module_id IsNot Nothing AndAlso f.control_types.name = "MODULE")
                        s.module1.data_source = Helper.GetDataSessionConnectionString(Session)
                        If s.module1.module_type_id = 2 Then
                            OpenPane($"vertical-left-tab-sub-{s.id}", paneIdx = 0, False)

                            Dim hasValue As Boolean = Not IsDBNull(row(s.database_column)) AndAlso Not String.IsNullOrWhiteSpace(row(s.database_column).ToString())
                            If hasValue Then
                                Dim dtChild = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString().Replace("'", "''") & "'").Rows
                                If dtChild IsNot Nothing AndAlso dtChild.Count > 0 Then
                                    Dim r = dtChild(0)
                                    sb.Append(BSAB_RegulatGen.BuilderHelper.Form2html(
                                    s.module1.module_pages.First(Function(f) f.page_type_id = 3),
                                    $"Action_{row("id").ToString()}_{s.id}",
                                    return_url & "&tab=vertical-left-tab-sub-" & s.id.ToString(),
                                    Form, Session, r,
                                    Nothing, Nothing,
                                    True,
                                    Nothing, Nothing,
                                    False, True,
                                    "/PostAjax/", "",
                                    True, False, True))
                                Else
                                    ' Pre-populated Add
                                    Dim h As New List(Of FormValue) From {
                                    New FormValue("parent_module", s.module.id.ToString()),
                                    New FormValue("parent_field", s.database_column),
                                    New FormValue("parent_data", row("id").ToString())
                                }
                                    For Each i In m.module_items
                                        For Each ii In s.module1.module_items
                                            If i.database_column = ii.database_column AndAlso Not IsDBNull(row(i.database_column)) Then
                                                h.Add(New FormValue(ii.database_column, row(i.database_column).ToString()))
                                            End If
                                        Next
                                    Next

                                    sb.Append(BSAB_RegulatGen.BuilderHelper.Form2html(
                                    s.module1.module_pages.First(Function(f) f.page_type_id = 1),
                                    $"ActionAdd_{row("id").ToString()}_{s.id}",
                                    return_url, Form, Session,
                                    Nothing, h, Nothing,
                                    False, Nothing, Nothing,
                                    False, True,
                                    "/PostAjax/", "",
                                    True, False, True, True, 1))
                                End If
                            Else
                                ' No value yet -> Add form with parent context
                                Dim h As New List(Of FormValue) From {
                                New FormValue("parent_module", s.module.id.ToString()),
                                New FormValue("parent_field", s.database_column),
                                New FormValue("parent_data", row("id").ToString())
                            }
                                For Each i In m.module_items
                                    For Each ii In s.module1.module_items
                                        If i.database_column = ii.database_column AndAlso Not IsDBNull(row(i.database_column)) Then
                                            h.Add(New FormValue(ii.database_column, row(i.database_column).ToString()))
                                        End If
                                    Next
                                Next

                                sb.Append(BSAB_RegulatGen.BuilderHelper.Form2html(
                                s.module1.module_pages.First(Function(f) f.page_type_id = 1),
                                $"Action_{row("id").ToString()}_{s.id}",
                                return_url, Form, Session,
                                Nothing, h, Nothing,
                                Nothing, Nothing,
                                False, True,
                                "/PostAjax/", "",
                                True, True, True, True, True, 1))
                            End If

                            ClosePane()
                            paneIdx += 1
                        End If
                    Next

                    ' --- Pane: MULTIPLE-DROPDOWN items (show each selected child as read-only) ---
                    For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                        s.module.data_source = Helper.GetDataSessionConnectionString(Session)
                        Try
                            OpenPane($"vertical-left-tab-sub-{s.id}", paneIdx = 0, False)

                            If Not IsDBNull(row(s.database_column)) AndAlso Not String.IsNullOrWhiteSpace(row(s.database_column).ToString()) Then
                                ' ✅ Correct
                                Dim dt As String() = If(String.IsNullOrEmpty(s.datatable), "", s.datatable).Split(";"c)

                                If dt.Length > 0 Then
                                    Dim childTable = dt(0)
                                    Dim mmid = Guid.Parse(Helper.GetFieldValue("modules", "id", "database_table", childTable, m))
                                    Dim mm = db.modules.Single(Function(f) f.id = mmid)

                                    For Each rid In row(s.database_column).ToString().Split(","c)
                                        Dim dataChild = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(mm, "id = '" & rid.Replace("'", "''") & "'").Rows
                                        If dataChild IsNot Nothing AndAlso dataChild.Count > 0 Then
                                            Dim rr = dataChild(0)
                                            sb.Append(BSAB_RegulatGen.BuilderHelper.Form2html(
                                            mm.module_pages.First(Function(f) f.page_type_id = 3),
                                            $"Action_{row("id").ToString()}_{s.id}",
                                            return_url, Form, Session,
                                            rr, Nothing, Nothing,
                                            True, Nothing, Nothing,
                                            False, True,
                                            "/PostAjax/", "", True, False, True))
                                        End If
                                    Next
                                End If
                            End If

                            ClosePane()
                            paneIdx += 1
                        Catch ex As Exception
                            Helper.log("MULTIPLE-DROPDOWN (panes): " & ex.Message)
                        End Try
                    Next

                    ' --- Pane: Reverse FK related lists (lazy load via Ajax) ---
                    For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                        If m.database_table <> "users" Then
                            OpenPane($"vertical-left-tab-related-{s.id}", paneIdx = 0, True)
                            sb.Append("<div class=''><div class='card-body' id='vertical-left-tab-related-").
                           Append(HtmlEnc(s.id.ToString())).Append("-body'></div></div>")
                            ClosePane()
                            paneIdx += 1
                        End If
                    Next

                    sb.Append("</div></div>") ' /tab-content & right col
                    sb.Append("</div>")        ' /row

                Else
                    ' ------- LIST MODE -------
                    Dim where As String = ""
                    Try
                        If pageForView.hide_until_search Then
                            If Session.ContainsKey(m.id.ToString() & "SearchWhere") Then
                                where = CStr(Session(m.id.ToString() & "SearchWhere"))
                            End If
                        Else
                            If Session.ContainsKey(m.id.ToString() & "SearchWhere") Then
                                where = CStr(Session(m.id.ToString() & "SearchWhere"))
                            End If
                        End If
                    Catch
                        ' ignore
                    End Try

                    Dim totalCount = BSAB_RegulatGen.DatabaseHelp.GetAllModuleDataCount(m, "")
                    Dim datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(m, where, 0, totalCount)

                    sb.Append("<div class='card'>")

                    Dim listPage = m.module_pages.First(Function(f) f.page_type_id = 4)
                    sb.Append("<div class='card-header header-elements-inline'>")
                    sb.Append("<h6><i class='fa ").Append(HtmlEnc(listPage.module.icon)).Append("'></i> ").Append(HtmlEnc(listPage.module.name)).Append("</h6>")
                    sb.Append("<p>").Append(HtmlEnc(listPage.module.description)).Append("</p>")
                    sb.Append("<div class='header-elements'><div class='list-icons'>")

                    If Session.ContainsKey(listPage.module.id.ToString() & "SearchWhere") AndAlso
                   Not String.IsNullOrWhiteSpace(CStr(Session(listPage.module.id.ToString() & "SearchWhere"))) Then
                        sb.Append("<a href='Action?action=reset-filter&module_id=").Append(HtmlEnc(listPage.module.id.ToString())).
                       Append("&return_url=").Append(HtmlEnc(return_url)).
                       Append("' class='btn btn-danger btn-xs'><i class='icon-filter3'></i> Clear Filter</a>")
                    End If

                    If Not String.IsNullOrWhiteSpace(listPage.module.data_source) Then
                        sb.Append("<a target='' href='Action?action=load-data&module_id=").Append(HtmlEnc(listPage.module.id.ToString())).
                       Append("&return_url=").Append(HtmlEnc(return_url)).
                       Append("' class='list-icons-item'><i class='icon-sync'></i></a>")
                    End If

                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                        If BSAB_RegulatGen.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                            sb.Append("<a target='_blank' href='ModuleBuilder?id=").Append(HtmlEnc(listPage.module.id.ToString())).
                           Append("' class='list-icons-item'><i class='icon-cogs'></i></a>")
                        End If
                    End If

                    sb.Append("<a class='list-icons-item' data-action='collapse'></a>")
                    sb.Append("<a class='list-icons-item' data-action='fullscreen'></a>")
                    sb.Append("</div></div></div>") ' /header

                    sb.Append("<div class='card-body'>")
                    Dim total As Integer = 0
                    sb.Append(BSAB_RegulatGen.BuilderHelper.ShowTablehtml(
                    listPage, m.id.ToString(), return_url,
                    datatable, datatable, Session, Form,
                    Nothing, True, True, Nothing, False, False, total, False, Nothing, "PostAjax/", True))
                    sb.Append("</div>") ' /card-body

                    sb.Append("</div>") ' /card
                End If

            End Using ' db
        Catch ex As Exception
            sb.Append("<div class='alert alert-danger'>").
           Append(HtmlEnc(ex.Message)).Append("</div><pre>").
           Append(HtmlEnc(ex.StackTrace)).Append("</pre>")
        End Try

        Return sb.ToString()
    End Function


    Public Shared Function ShowViewWorkflow(ByVal process As DataRow, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String, ByVal workflowModule As [module], ByVal workflowDataID As String) As String
        Dim html = ""

        Dim m As [module]
        Dim module_id As String
        Dim data_id As String
        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Dim edit As Boolean
        Dim datatable As DataTable
        Dim pg As module_pages
        Dim total As Integer = 0







        Try
            data_id = workflowDataID
            module_id = workflowModule.id.ToString()

            Dim uid = workflowModule.id

            m = db.modules.Single(Function(f) f.id = uid)
            m.data_source = Helper.GetDataSessionConnectionString(Session)

            Try
                pg = m.module_pages.First(Function(f) f.page_type_id = 4)
            Catch ex As Exception
                pg = m.module_pages.First(Function(f) f.page_type_id = 2)
            End Try





            If Not data_id Is Nothing Then
                edit = True
                Dim rows = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                Dim row = rows.Rows(0)


                html = html & "<div class='row'>"




                html = html & "<div class='col-md-12'>"
                'html = html & "<div class='card'>"
                'html = html & "<div class='card-body'>"
                html = html & "<div class='d-lg-flex'>"
                'html = html & "<div class='card'>"
                html = html & "<ul class='nav nav-tabs nav-tabs-vertical nav-tabs-vertical-start wmin-lg-200 me-lg-3 mb-3 mb-lg-0'>"

                html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & process("id").ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='ph-circles-three-plus mr-2'></i>&nbsp; " & process("name").ToString() & "</a></li>"
                Dim pageName = "Edit " & m.name
                Dim countA = 1
                For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2 And f.name = pageName).Take(1)
                    Dim icon = mp.icon

                    If icon Is Nothing Or icon = "" Then
                        icon = mp.module.icon
                    End If
                    html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                Next

                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        If Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecuteCondition(Helper.ParseQueryHtml(mp.module, row, mp.condition, Session, Form), Session) Then

                            Dim IsReadOnly = False

                            Dim icon = mp.icon

                            If icon Is Nothing Or icon = "" Then
                                icon = mp.module.icon
                            End If
                            If countA = 0 Then
                                html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='emptyMenuBar();'  href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                            End If
                            countA = countA + 1

                        End If

                    Next

                End If
                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 And Not row(s.database_column) Is Nothing Then
                        If countA = 0 Then
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        Else
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        End If
                        countA = countA + 1
                    End If
                Next
                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        Else
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        End If
                        countA = countA + 1
                    Catch ex As Exception
                        Helper.log("MULTIPLE-DROPDOWN: " & ex.Message)
                    End Try

                Next
                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id.ToString())

                '    If countA = 0 Then
                '        html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>"
                '    Else
                '        html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>"
                '    End If
                '    countA = countA + 1
                'Next


                html = html & "</ul>"
                'html = html & "</div>"
                html = html & "<div class='tab-content flex-lg-fill' style='width: 100%;'>"

                html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-" & process("id").ToString() & "'>"
                html = html & " <div id='workflow-container'>"
                html = html & "</div>"
                html = html & "</div>"


                countA = 1
                For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2 And f.name = pageName).Take(1)
                    mp.module.data_source = Helper.GetDataSessionConnectionString(Session)
                    Dim IsReadOnly = True
                    ''html = html & "<button type='button' class='btn btn-light' data-dismiss='modal'>" & mp.label & "</button>"
                    Dim condition = mp.condition
                    If Not condition Is Nothing And condition <> "" Then
                        'condition = condition.Replace("'", "")
                        If BSAB_RegulatGen.Helper.ExecuteCondition(Helper.ParseQueryHtml(condition, Session, Form), Session) Then
                            IsReadOnly = False
                        Else
                            IsReadOnly = True
                        End If
                    Else
                        IsReadOnly = False


                    End If


                    If countA = 0 Then
                        html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                    Else
                        html = html & " <div class='tab-pane fade' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                    End If
                    Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'").Rows
                    Dim r = data(0)
                    html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mp, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, Form, Session, r, Nothing, Nothing, IsReadOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)
                    html = html & "</div>"

                    countA = countA + 1
                Next

                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        mp.module.data_source = Helper.GetDataSessionConnectionString(Session)
                        Dim query = Helper.ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                        'html = html & query
                        If Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecuteCondition(query, Session) Then
                            Dim IsReadOnly = False
                            If countA = 0 Then
                                html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                            Else
                                html = html & " <div class='tab-pane fade' id='vertical-left-tab-" & mp.id.ToString() & "'>"
                            End If
                            Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'").Rows
                            Dim r = data(0)
                            html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mp, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, Form, Session, r, Nothing, Nothing, IsReadOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)
                            html = html & "</div>"



                            countA = countA + 1


                        End If





                    Next

                End If

                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    s.module1.data_source = Helper.GetDataSessionConnectionString(Session)
                    If s.module1.module_type_id = 2 And Not row(s.database_column) Is Nothing Then
                        If countA = 0 Then
                            html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id.ToString() & "'>"
                        Else
                            html = html & " <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id.ToString() & "'>"
                        End If

                        If Not IsDBNull(row(s.database_column)
                                        ) Then

                            If row(s.database_column).ToString <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                'Try
                                '    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                                '        If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                                '            IsReadyOnly = False
                                '        End If
                                '    End If

                                'Catch ex As Exception
                                '    Helper.log("Role Check: " & ex.Message)
                                '    Helper.log("Role Check: " & ex.StackTrace)
                                'End Try



                                Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString & "'").Rows


                                If Not data Is Nothing Then
                                    If data.Count > 0 Then
                                        Dim r = data(0)
                                        html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 3), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url & "&tab=vertical-left-tab-sub-" & s.id.ToString() & "", Form, Session, r, Nothing, Nothing, IsReadyOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

                                    End If

                                End If

                            Else

                                'Dim h As New List(Of FormValue)
                                'h.Add(New FormValue("parent_module", s.module.id.ToString()))
                                'h.Add(New FormValue("parent_field", s.database_column))
                                'h.Add(New FormValue("parent_data", row("id").ToString()))


                                'For Each i In m.module_items
                                '    For Each ii In s.module1.module_items
                                '        If i.database_column = ii.database_column Then
                                '            If Not IsDBNull(row(i.database_column)) Then
                                '                h.Add(New FormValue(ii.database_column, row(i.database_column).ToString))
                                '            End If

                                '        End If
                                '    Next

                                'Next


                                'html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, Nothing, h, Nothing, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

                            End If
                        Else
                            'Dim h As New List(Of FormValue)
                            'h.Add(New FormValue("parent_module", s.module.id.ToString()))
                            'h.Add(New FormValue("parent_field", s.database_column))
                            'h.Add(New FormValue("parent_data", row("id").ToString()))
                            'For Each i In m.module_items
                            '    For Each ii In s.module1.module_items
                            '        If i.database_column = ii.database_column Then
                            '            If Not IsDBNull(row(i.database_column)) Then
                            '                h.Add(New FormValue(ii.database_column, row(i.database_column).ToString))
                            '            End If

                            '        End If
                            '    Next

                            'Next
                            'html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, Nothing, h, Nothing, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

                        End If




                        html = html & "</div>"
                        countA = countA + 1
                    End If
                Next

                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    s.module.data_source = Helper.GetDataSessionConnectionString(Session)
                    Try
                        If countA = 0 Then
                            html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id.ToString() & "'>"
                        Else
                            html = html & " <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id.ToString() & "'>"
                        End If

                        If Not IsDBNull(row(s.database_column)
                                            ) Then

                            If row(s.database_column) <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                Try
                                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                                        If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module.permissions) Then
                                            IsReadyOnly = False
                                        End If
                                    End If

                                Catch ex As Exception
                                    Helper.log("Role Check: " & ex.Message)
                                    Helper.log("Role Check: " & ex.StackTrace)
                                End Try
                                Dim dt = s.datatable.Split(";")
                                Dim mmid = Guid.Parse(Helper.GetFieldValue("modules", "id", "database_table", dt(0), m))
                                Dim mm = db.modules.Single(Function(f) f.id = mmid)

                                For Each r In row(s.database_column).ToString.Split(",")



                                    Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(mm, "id = '" & r & "'").Rows
                                    Dim rr = data(0)
                                    html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mm.module_pages.First(Function(f) f.page_type_id = 3), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, rr, Nothing, Nothing, IsReadyOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

                                Next







                            End If

                        End If




                        html = html & "</div>"
                        countA = countA + 1
                    Catch ex As Exception

                    End Try
                Next



                html = html & "</div>"



                'html = html & "</div>"
                'html = html & "</div>"
                html = html & "</div>"







                html = html & "</div>"


                html = html & "</div>"





            Else
                Dim where As String = ""
                Try

                    If pg.hide_until_search Then
                        datatable = Nothing
                        If Not Session(m.id.ToString() & "SearchWhere") Is Nothing And Session(m.id.ToString() & "SearchWhere") <> "" Then
                            where = Session(m.id.ToString() & "SearchWhere")
                        End If
                    Else
                        If Not Session(m.id.ToString() & "SearchWhere") Is Nothing And Session(m.id.ToString() & "SearchWhere") <> "" Then
                            where = Session(m.id.ToString() & "SearchWhere")
                        End If
                    End If
                Catch ex As Exception
                End Try
                Dim count = BSAB_RegulatGen.DatabaseHelp.GetAllModuleDataCount(m, "")
                datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(m, where, 0, count)



                html = html & "<div class='card'>"

                Dim page = m.module_pages.First(Function(f) f.page_type_id = 4)
                html = html & "<div class='card-header header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>"
                html = html & "<p>" & page.module.description & "</p>"
                html = html & "<div class='header-elements'><div class='list-icons'>"
                ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                'html = html & html)
                If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then
                    If Session(page.module.id.ToString() & "SearchWhere") <> "" Then
                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"
                    End If
                End If



                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='list-icons-item' ><i class='icon-sync'></i></a>"
                End If


                'html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-target='#modal_add_module'> <i class='icon-add ml-2'></i> Add " & m.name & " </button>"
                'html = html & "<div id='modal_add_module' class='modal modal-blur fade' tabindex='-1'>"
                'html = html & "<div class='modal-dialog'>"
                'html = html & "<div class='modal-content'>"
                'html = html & "<div class='modal-header'>"
                'html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & m.name & " </h5>"
                'html = html & "<button type='button' class='close' data-dismiss='modal'>&times;</button>"
                'html = html & "</div>"
                'html = html & "<div class='modal-body'>"
                'html = html & BSAB_RegulatGen.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 1), "_add_module", return_url.Substring(0, return_url.LastIndexOf("?")) & "?id=[id]", Nothing))
                'html = html & "</div>"
                'html = html & "<div class='modal-footer'>"
                'html = html & "<button class='btn btn-link' data-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
                'html = html & "</div>"
                'html = html & "</div>"
                'html = html & "</div>"
                'html = html & "</div>"

                html = html & "<a class='list-icons-item' data-action='collapse'></a>"
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                        If BSAB_RegulatGen.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                            html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id.ToString() & "' class='list-icons-item' ><i class='icon-cogs'></i></a>"
                        End If
                    End If

                End If


                html = html & "<a class='list-icons-item' data-action='fullscreen'></a>"
                html = html & "</div></div></div>"




                html = html & "<div class='card-body'>"

                html = html & BSAB_RegulatGen.BuilderHelper.ShowTablehtml(m.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, return_url, datatable, datatable, Session, Form, Nothing, True, True, Nothing, False, False, total, False, Nothing, "PostAjax/", True)


                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"


            End If










        Catch ex As Exception
            html = html & ex.Message
            html = html & ex.StackTrace
        End Try


        db.Database.Connection.Close()
        Return html
    End Function



    Public Shared Function GetModuleData(ByVal id As String, ByVal Session As Dictionary(Of String, Object)) As DataRow
        Dim html = ""

        Dim m As [module]
        Dim module_id As String
        Dim data_id As String
        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Dim edit As Boolean
        Dim row As DataRow
        Dim pg As module_pages
        Dim total As Integer = 0
        Try
            Dim isbase = False

            If Not id Is Nothing Then
                isbase = True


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
                    If ll(0) = "data" Then
                        data_id = ll(1)
                    End If


                Next
            End If


            Dim uid = Guid.Parse(module_id)
            m = db.modules.Single(Function(f) f.id = uid)
            m.data_source = Helper.GetDataSessionConnectionString(Session)
            Try
                pg = m.module_pages.First(Function(f) f.page_type_id = 4)
            Catch ex As Exception
                pg = m.module_pages.First(Function(f) f.page_type_id = 2)
            End Try


            If Not data_id Is Nothing Then
                edit = True
                m.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim rows = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                row = rows.Rows(0)
            End If
        Catch ex As Exception
        End Try


        db.Database.Connection.Close()
        Return row
    End Function

    Public Shared Function ShowBuilderPortal(ByVal id As Guid, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String) As String
        Dim html = ""

        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Dim m As [module]
        Dim builder As [module]
        Dim builder_item As [module]
        Dim add As module_pages
        Dim edit_page As module_pages
        Dim edit_module_page As module_pages
        Dim edit As Boolean
        Dim bid = Guid.Parse("52FD89AA-B4A4-418D-9D1A-93FC09079EB8")
        builder = db.modules.Single(Function(f) f.name = "Module Builder")
        Dim iid = Guid.Parse("B1272CAF-C811-4241-B902-C0A10467DAC2")
        builder_item = db.modules.Single(Function(f) f.name = "Module Items")


        builder.data_source = Helper.GetDataSessionConnectionString(Session)
        builder_item.data_source = Helper.GetDataSessionConnectionString(Session)
        If IsNothing(id) Then
            html = html & "<div class='card-body'>"
            html = html & "<div class='row'>"
            html = html & "<div class='col-xl-12'>"
            html = html & "<div class='card'>"

            Dim datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(builder, "", 0, 0)
            Dim page = builder.module_pages.First(Function(f) f.page_type_id = 2)
            page.layout = "TABLE"
            html = html & BSAB_RegulatGen.BuilderHelper.ShowTablehtml(page, builder.id.ToString, return_url, datatable, datatable, Session, Form, Nothing, True, True, Nothing, False, False, 0, False, "table table-striped table-hover table-framed datatable-button-html5-basic")

            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
        Else

            m = db.modules.Single(Function(f) f.id = id)
            m.data_source = Helper.GetDataSessionConnectionString(Session)
            edit = True


            html = html & "<div class='card-body'>"
            html = html & "<div class='row'>"
            'html = html & "<div class='col-xl-6'>"
            'html = html & "<div class='card'>"

            'Dim row = BSAB_RegulatGen.DatabaseHelp.GetModuleData(builder, m.id.ToString).Rows
            'Dim r = row(0)
            'html = html & BSAB_RegulatGen.BuilderHelper.Form2html(builder.module_pages.First(Function(f) f.page_type_id = 2), m.id.ToString, return_url, Form, Session, r)

            'html = html & "</div>"
            'html = html & "</div>"


            html = html & "<div class='col-xl-12' id='builder-items-container'>"

            ''Load Ajax here
            html = html & "<script>loadViewAjax('/Ajax/BuilderItems?id=" & m.id.ToString() & "&tab=none','builder-items-container');</script>"

            html = html & "</div>"

            html = html & "</div>"
            html = html & "</div>"

        End If





        db.Database.Connection.Close()
        Return html
    End Function

    Public Shared Function ShowBuilderPortal(ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String) As String
        Dim html = ""

        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Dim m As [module]
        Dim builder As [module]
        Dim builder_item As [module]
        Dim add As module_pages
        Dim edit_page As module_pages
        Dim edit_module_page As module_pages
        Dim edit As Boolean
        Dim bid = Guid.Parse("52FD89AA-B4A4-418D-9D1A-93FC09079EB8")
        builder = db.modules.Single(Function(f) f.name = "Module Builder")
        Dim iid = Guid.Parse("B1272CAF-C811-4241-B902-C0A10467DAC2")
        builder_item = db.modules.Single(Function(f) f.name = "Module Items")


        builder.data_source = Helper.GetDataSessionConnectionString(Session)
        builder_item.data_source = Helper.GetDataSessionConnectionString(Session)
        html = html & "<div class='card-body'>"
        html = html & "<div class='row'>"
        html = html & "<div class='col-xl-12'>"
        html = html & "<div class='card'>"

        Dim datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(builder, "", 0, 0)
        Dim page = builder.module_pages.First(Function(f) f.page_type_id = 2)
        page.layout = "TABLE"
        html = html & BSAB_RegulatGen.BuilderHelper.ShowTablehtml(page, builder.id.ToString, return_url, datatable, datatable, Session, Form, Nothing, True, True, Nothing, False, False, 0, False, "table table-striped table-hover table-framed datatable-button-html5-basic")

        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"



        db.Database.Connection.Close()
        Return html
    End Function

    Public Shared Function GetModules(ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String) As DataTable
        Dim html = ""

        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Dim m As [module]
        Dim builder As [module]
        Dim builder_item As [module]
        Dim add As module_pages
        Dim edit_page As module_pages
        Dim edit_module_page As module_pages
        Dim edit As Boolean
        Dim bid = Guid.Parse("52FD89AA-B4A4-418D-9D1A-93FC09079EB8")
        builder = db.modules.Single(Function(f) f.name = "Module Builder")
        Dim iid = Guid.Parse("B1272CAF-C811-4241-B902-C0A10467DAC2")
        builder_item = db.modules.Single(Function(f) f.name = "Module Items")
        builder.data_source = Helper.GetDataSessionConnectionString(Session)
        builder_item.data_source = Helper.GetDataSessionConnectionString(Session)
        Dim datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(builder, "", 0, 0)




        db.Database.Connection.Close()
        Return datatable
    End Function

    Public Shared Function RenderMenu(ByVal menu As system_menus, ByVal sessions As Dictionary(Of String, Object), ByVal row As DataRow, ByVal db As BSABEntities) As String
        Dim html = ""
        Dim hasQuery = False
        If Not menu.source_query Is Nothing Then
            If menu.source_query <> "" Then
                hasQuery = True
            End If
        End If
        If db.system_menus.Where(Function(f) f.parent_menu = menu.id And f.status = "Active" And f.menu_type = "Navigation").ToList.Count > 0 Or hasQuery Then

            html = html & " <li class='nav-item nav-item-submenu'>" & vbCrLf
            html = html & " <a href='" & menu.url & "' class='nav-link'>" & vbCrLf
            html = html & "  <i class='" & menu.icon & "'></i>" & vbCrLf
            html = html & "  <span>" & vbCrLf
            html = html & menu.menu_label & vbCrLf
            'If Not menu.menu_sub_label Is Nothing Thenf
            '    If menu.menu_sub_label <> "" Then
            '        html = html & "<span class='d-block fw-normal opacity-50'>" & menu.menu_sub_label & "'</span>" & vbCrLf
            '    End If
            'End If
            html = html & "  </span>" & vbCrLf
            html = html & "  </a>" & vbCrLf


            html = html & "<ul class='nav-group-sub collapse'>" & vbCrLf



            If hasQuery Then
                Dim query = BSAB_RegulatGen.Helper.ParseQueryHtml(menu.source_query, sessions, Nothing)
                If Not row Is Nothing Then
                    For Each c As DataColumn In row.Table.Columns
                        query = query.Replace("{{" & c.ColumnName & "}}", row(c.ColumnName).ToString)
                    Next
                End If
                Dim menuData = BSAB_RegulatGen.Helper.GetQueryDataTable(query)

                If Not menuData Is Nothing Then
                    If Not menuData.Rows Is Nothing Then
                        For Each menuItem As DataRow In menuData.Rows
                            Dim menuValue = menuItem(0).ToString()
                            Dim menuLabel = menuItem(1).ToString()

                            Dim menuLink = menu.url
                            menuLink = BSAB_RegulatGen.Helper.ReplaceChar(menuLink, "{{menuValue}}", menuValue)
                            menuLink = BSAB_RegulatGen.Helper.ReplaceChar(menuLink, "{{menuLabel}}", menuLabel)

                            If menuLink.Contains("{{encodedModuleID}") Then
                                Dim moduleID = ""
                                Dim dataID = ""

                                If menuItem.Table.Columns.Contains("module") Then
                                    moduleID = menuItem("module").ToString()
                                End If

                                If menuItem.Table.Columns.Contains("data") Then
                                    dataID = menuItem("data").ToString()
                                End If

                                If moduleID <> "" And dataID <> "" Then
                                    menuLink = BSAB_RegulatGen.Helper.ReplaceChar(menuLink, "{{encodedModuleID}}", BSAB_RegulatGen.Helper.Getbase64Url(moduleID, dataID))
                                End If
                            End If



                            If db.system_menus.Where(Function(f) f.parent_menu = menu.id And f.status = "Active").ToList.Count > 0 Then
                                html = html & " <li class='nav-item nav-item-submenu'>" & vbCrLf
                                html = html & " <a href='" & menuLink & "' class='nav-link'>" & vbCrLf
                                html = html & "  <i class='" & menu.icon & "'></i>" & vbCrLf
                                html = html & "  <span>" & vbCrLf
                                html = html & menuLabel & vbCrLf
                                'If Not menu.menu_sub_label Is Nothing Then
                                '    If menu.menu_sub_label <> "" Then
                                '        html = html & "<span class='d-block fw-normal opacity-50'>" & menu.menu_sub_label & "'</span>" & vbCrLf
                                '    End If
                                'End If
                                html = html & "  </span>" & vbCrLf
                                html = html & "  </a>" & vbCrLf


                                html = html & "<ul class='nav-group-sub collapse'>" & vbCrLf
                                For Each mm In db.system_menus.Where(Function(f) f.parent_menu = menu.id And f.status = "Active")
                                    html = html & RenderMenu(mm, sessions, menuItem, db)
                                Next
                                html = html & "  </ul>" & vbCrLf

                                html = html & "  </li>" & vbCrLf
                            Else
                                html = html & " <li class='nav-item'>" & vbCrLf
                                html = html & " <a href='" & menuLink & "' class='nav-link'>" & vbCrLf
                                html = html & "  <i class='" & menu.icon & "'></i>" & vbCrLf
                                html = html & "  <span>" & vbCrLf
                                html = html & menuLabel & vbCrLf
                                'If Not menu.menu_sub_label Is Nothing Then
                                '    If menu.menu_sub_label <> "" Then
                                '        html = html & "<span class='d-block fw-normal opacity-50'>" & menu.menu_sub_label & "'</span>" & vbCrLf
                                '    End If
                                'End If
                                html = html & "  </span>" & vbCrLf
                                html = html & "  </a>" & vbCrLf
                                html = html & "  </li>" & vbCrLf
                            End If





                        Next
                    End If
                End If

            Else
                For Each mm In db.system_menus.Where(Function(f) f.parent_menu = menu.id And f.status = "Active")
                    Try
                        Dim m = db.modules.Single(Function(f) f.id = mm.route_module)
                        If sessions.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                            Dim upid = CInt(sessions("CURRENT_USER_PROFILE_ID"))
                            Dim up = db.user_profiles.Single(Function(f) f.id = upid)
                            Dim entity = db.entities.Single(Function(f) f.id = up.entity)
                            If Helper.IsSubscribed(entity, m, db) Then
                                html = html & RenderMenu(mm, sessions, row, db)
                            End If

                        End If

                    Catch ex As Exception

                    End Try

                Next
            End If


            html = html & "  </ul>" & vbCrLf

            html = html & "  </li>" & vbCrLf


        Else


            Dim link = menu.url

            If Not menu.route_module Is Nothing And Not menu.route_action Is Nothing And Not menu.route_page Is Nothing Then
                Dim mid = menu.route_module
                Dim pid = menu.route_page
                Dim m = db.modules.Single(Function(f) f.id = mid)
                Dim p = m.module_pages.Single(Function(f) f.id = pid)

                link = "/Module/" & menu.route_action & "/?name=" & m.slug & "&page=" & p.name & "&menu=" & menu.id.ToString()
            End If



            html = html & " <li class='nav-item'>" & vbCrLf
            html = html & " <a href='" & link & "' class='nav-link'>" & vbCrLf
            html = html & "  <i class='" & menu.icon & "'></i>" & vbCrLf
            html = html & "  <span>" & vbCrLf
            html = html & menu.menu_label & vbCrLf
            If Not menu.menu_sub_label Is Nothing Then
                If menu.menu_sub_label <> "" Then
                    html = html & "<span class='d-block fw-normal opacity-50'>" & menu.menu_sub_label & "</span>" & vbCrLf
                End If
            End If
            html = html & "  </span>" & vbCrLf
            html = html & "  </a>" & vbCrLf
            html = html & "  </li>" & vbCrLf
        End If

        Return html
    End Function

End Class

Public Class MenuItem
    Public menuValue As String
    Public menuLabel As String
    Public menuLink As String
    Public menuIcon As String

End Class
