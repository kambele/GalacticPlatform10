Imports System.Reflection
Imports System.Web
Imports BSAB_Regulat

Public Class UIHelper

    Public Shared Function ShowViewPortal(ByVal id As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String) As String
        Dim html = ""

        Dim m As [module]
        Dim module_id As Integer
        Dim data_id As String
        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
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



            m = db.modules.Single(Function(f) f.id = module_id)
            m.data_source = Helper.GetDataSessionConnectionString(Session)
            Try
                pg = m.module_pages.First(Function(f) f.page_type_id = 4)
            Catch ex As Exception
                pg = m.module_pages.First(Function(f) f.page_type_id = 2)
            End Try





            If Not data_id Is Nothing Then
                edit = True
                Dim rows = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                Dim row = rows.Rows(0)

                html = html & "<div class='row'>"




                html = html & "<div class='col-md-12'>"
                'html = html & "<div class='card'>"
                'html = html & "<div class='card-body'>"
                html = html & "<div class='d-lg-flex'>"
                'html = html & "<div class='card'>"
                html = html & "<ul class='nav nav-tabs nav-tabs-vertical nav-tabs-vertical-start wmin-lg-200 me-lg-3 mb-3 mb-lg-0'>"

                Dim countA = 0
                For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2).Take(1)
                    Dim icon = mp.icon

                    If icon Is Nothing Or icon = "" Then
                        icon = mp.module.icon
                    End If
                    If countA = 0 Then
                        html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                    Else
                        html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                    End If
                    countA = countA + 1
                Next

                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        If Helper.IsInRole(Session, mp) And BSAB_Regulat.Helper.ExecuteCondition(Helper.ParseQueryHtml(mp.module, row, mp.condition, Session, Form)) Then

                            Dim IsReadOnly = False

                            Dim icon = mp.icon

                            If icon Is Nothing Or icon = "" Then
                                icon = mp.module.icon
                            End If
                            If countA = 0 Then
                                html = html & "<li class='nav-item'><a onclick='emptyMenuBar();' href='#vertical-left-tab-" & mp.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                            Else
                                html = html & "<li class='nav-item'><a onclick='emptyMenuBar();'  href='#vertical-left-tab-" & mp.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & icon & " mr-2'></i>&nbsp; " & mp.name & "</a></li>"
                            End If
                            countA = countA + 1

                        End If

                    Next

                End If
                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 And Not row(s.database_column) Is Nothing Then
                        If countA = 0 Then
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        Else
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        End If
                        countA = countA + 1
                    End If
                Next
                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        Else
                            html = html & "<li class='nav-item'><a onclick='ShowFormMenu(""" & s.module1.id.ToString() & """,""" & row(s.database_column).ToString & """);'  href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i>&nbsp; " & s.name & "</a></li>"
                        End If
                        countA = countA + 1
                    Catch ex As Exception
                        Helper.log("MULTIPLE-DROPDOWN: " & ex.Message)
                    End Try

                Next
                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)

                '    If countA = 0 Then
                '        html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>"
                '    Else
                '        html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>"
                '    End If
                '    countA = countA + 1
                'Next


                html = html & "</ul>"
                'html = html & "</div>"
                html = html & "<div class='tab-content flex-lg-fill' style='width: 100%;'>"
                countA = 0
                For Each mp In m.module_pages.Where(Function(f) f.page_type_id = 2).Take(1)

                    Dim IsReadOnly = True
                    ''html = html & "<button type='button' class='btn btn-light' data-dismiss='modal'>" & mp.label & "</button>"
                    Dim condition = mp.condition
                    If Not condition Is Nothing And condition <> "" Then
                        'condition = condition.Replace("'", "")
                        If BSAB_Regulat.Helper.ExecuteCondition(Helper.ParseQueryHtml(condition, Session, Form)) Then
                            IsReadOnly = False
                        Else
                            IsReadOnly = True
                        End If
                    Else
                        IsReadOnly = False


                    End If


                    If countA = 0 Then
                        html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id & "'>"
                    Else
                        html = html & " <div class='tab-pane fade' id='vertical-left-tab-" & mp.id & "'>"
                    End If
                    Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'").Rows
                    Dim r = data(0)
                    html = html & BSAB_Regulat.BuilderHelper.Form2html(mp, "Action_" & row("id").ToString() & "_" & mp.id, return_url, Form, Session, r, Nothing, Nothing, IsReadOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)
                    html = html & "</div>"

                    countA = countA + 1
                Next

                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        Dim query = Helper.ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                        'html = html & query
                        If Helper.IsInRole(Session, mp) And BSAB_Regulat.Helper.ExecuteCondition(query) Then
                            Dim IsReadOnly = False
                            If countA = 0 Then
                                html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id & "'>"
                            Else
                                html = html & " <div class='tab-pane fade' id='vertical-left-tab-" & mp.id & "'>"
                            End If
                            Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'").Rows
                            Dim r = data(0)
                            html = html & BSAB_Regulat.BuilderHelper.Form2html(mp, "Action_" & row("id").ToString() & "_" & mp.id, return_url, Form, Session, r, Nothing, Nothing, IsReadOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)
                            html = html & "</div>"



                            countA = countA + 1


                        End If





                    Next

                End If

                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 And Not row(s.database_column) Is Nothing Then
                        If countA = 0 Then
                            html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>"
                        Else
                            html = html & " <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>"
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



                                Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString & "'").Rows


                                If Not data Is Nothing Then
                                    If data.Count > 0 Then
                                        Dim r = data(0)
                                        html = html & BSAB_Regulat.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 3), "Action_" & row("id").ToString() & "_" & s.id, return_url & "&tab=vertical-left-tab-sub-" & s.id & "", Form, Session, r, Nothing, Nothing, IsReadyOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

                                    End If

                                End If

                            Else

                                'Dim h As New List(Of FormValue)
                                'h.Add(New FormValue("parent_module", s.module.id))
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


                                'html = html & BSAB_Regulat.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, return_url, Form, Session, Nothing, h, Nothing, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

                            End If
                        Else
                            'Dim h As New List(Of FormValue)
                            'h.Add(New FormValue("parent_module", s.module.id))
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
                            'html = html & BSAB_Regulat.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, return_url, Form, Session, Nothing, h, Nothing, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

                        End If




                        html = html & "</div>"
                        countA = countA + 1
                    End If
                Next

                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>"
                        Else
                            html = html & " <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>"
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
                                Dim mmid = Helper.GetFieldValue("modules", "id", "database_table", dt(0), m)
                                Dim mm = db.modules.Single(Function(f) f.id = mmid)

                                For Each r In row(s.database_column).ToString.Split(",")



                                    Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(mm, "id = '" & r & "'").Rows
                                    Dim rr = data(0)
                                    html = html & BSAB_Regulat.BuilderHelper.Form2html(mm.module_pages.First(Function(f) f.page_type_id = 3), "Action_" & row("id").ToString() & "_" & s.id, return_url, Form, Session, rr, Nothing, Nothing, IsReadyOnly, Nothing, Nothing, False, True, "/PostAjax/", "", True, False, True)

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
                        If Not Session(m.id & "SearchWhere") Is Nothing And Session(m.id & "SearchWhere") <> "" Then
                            where = Session(m.id & "SearchWhere")
                        End If
                    Else
                        If Not Session(m.id & "SearchWhere") Is Nothing And Session(m.id & "SearchWhere") <> "" Then
                            where = Session(m.id & "SearchWhere")
                        End If
                    End If
                Catch ex As Exception
                End Try
                Dim count = BSAB_Regulat.DatabaseHelp.GetAllModuleDataCount(m, "")
                datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(m, where, 0, count)



                html = html & "<div class='card'>"

                Dim page = m.module_pages.First(Function(f) f.page_type_id = 4)
                html = html & "<div class='card-header header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>"
                html = html & "<p>" & page.module.description & "</p>"
                html = html & "<div class='header-elements'><div class='list-icons'>"
                ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                'html = html & html)
                If Session.ContainsKey(page.module.id & "SearchWhere") Then
                    If Session(page.module.id & "SearchWhere") <> "" Then
                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"
                    End If
                End If



                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='list-icons-item' ><i class='icon-sync'></i></a>"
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
                'html = html & BSAB_Regulat.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 1), "_add_module", return_url.Substring(0, return_url.LastIndexOf("?")) & "?id=[id]", Nothing))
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
                        If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                            html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='list-icons-item' ><i class='icon-cogs'></i></a>"
                        End If
                    End If

                End If


                html = html & "<a class='list-icons-item' data-action='fullscreen'></a>"
                html = html & "</div></div></div>"




                html = html & "<div class='card-body'>"

                html = html & BSAB_Regulat.BuilderHelper.ShowTablehtml(m.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, return_url, datatable, datatable, Session, Form, Nothing, True, True, Nothing, False, False, total, False, Nothing, "PostAjax/", True)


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
        Dim module_id As Integer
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



            m = db.modules.Single(Function(f) f.id = module_id)
            m.data_source = Helper.GetDataSessionConnectionString(Session)
            Try
                pg = m.module_pages.First(Function(f) f.page_type_id = 4)
            Catch ex As Exception
                pg = m.module_pages.First(Function(f) f.page_type_id = 2)
            End Try


            If Not data_id Is Nothing Then
                edit = True
                m.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim rows = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                row = rows.Rows(0)
            End If
        Catch ex As Exception
        End Try


        db.Database.Connection.Close()
        Return row
    End Function

    Public Shared Function ShowBuilderPortal(ByVal id As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String) As String
        Dim html = ""

        Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
        Dim m As [module]
        Dim builder As [module]
        Dim builder_item As [module]
        Dim add As module_pages
        Dim edit_page As module_pages
        Dim edit_module_page As module_pages
        Dim edit As Boolean
        builder = db.modules.Single(Function(f) f.id = 1)
        builder_item = db.modules.Single(Function(f) f.id = 10)


        builder.data_source = Helper.GetDataSessionConnectionString(Session)
        builder_item.data_source = Helper.GetDataSessionConnectionString(Session)
        If id Is Nothing Then
            html = html & "<div class='card-body'>"
            html = html & "<div class='row'>"
            html = html & "<div class='col-xl-12'>"
            html = html & "<div class='card'>"

            Dim datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(builder, "", 0, 0)
            Dim page = builder.module_pages.First(Function(f) f.page_type_id = 2)
            page.layout = "TABLE"
            html = html & BSAB_Regulat.BuilderHelper.ShowTablehtml(page, builder.id.ToString, return_url, datatable, datatable, Session, Form, Nothing, True, True, Nothing, False, False, 0, False, "table table-striped table-hover table-framed datatable-button-html5-basic")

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

            'Dim row = BSAB_Regulat.DatabaseHelp.GetModuleData(builder, m.id.ToString).Rows
            'Dim r = row(0)
            'html = html & BSAB_Regulat.BuilderHelper.Form2html(builder.module_pages.First(Function(f) f.page_type_id = 2), m.id.ToString, return_url, Form, Session, r)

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
                Dim query = BSAB_Regulat.Helper.ParseQueryHtml(menu.source_query, sessions, Nothing)
                If Not row Is Nothing Then
                    For Each c As DataColumn In row.Table.Columns
                        query = query.Replace("{{" & c.ColumnName & "}}", row(c.ColumnName).ToString)
                    Next
                End If
                Dim menuData = BSAB_Regulat.Helper.GetQueryDataTable(query)

                If Not menuData Is Nothing Then
                    If Not menuData.Rows Is Nothing Then
                        For Each menuItem As DataRow In menuData.Rows
                            Dim menuValue = menuItem(0).ToString()
                            Dim menuLabel = menuItem(1).ToString()

                            Dim menuLink = menu.url
                            menuLink = BSAB_Regulat.Helper.ReplaceChar(menuLink, "{{menuValue}}", menuValue)
                            menuLink = BSAB_Regulat.Helper.ReplaceChar(menuLink, "{{menuLabel}}", menuLabel)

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
                                    menuLink = BSAB_Regulat.Helper.ReplaceChar(menuLink, "{{encodedModuleID}}", BSAB_Regulat.Helper.Getbase64Url(moduleID, dataID))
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
