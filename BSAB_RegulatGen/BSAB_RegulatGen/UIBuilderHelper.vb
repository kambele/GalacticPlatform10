Imports System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder
Imports System.Web
Imports System.Web.UI.WebControls
Imports BSAB_RegulatGen
Imports Microsoft.VisualBasic.Devices

Public Class UIBuilderHelper

    Public Shared Function ShowBuilderPortal(ByVal id As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String) As String
        Dim html = ""

        Dim m As [module]
        Dim module_id As Integer
        Dim data_id As String
        Dim db As New BSABEntities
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
            m = db.modules.Single(Function(f) f.id = uid)
            pg = m.module_pages.First(Function(f) f.page_type_id = 4)




            If Not data_id Is Nothing Then
                edit = True
                Dim rows = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                Dim row = rows.Rows(0)

                html = html & "<div class='row'>"




                html = html & "<div class='col-md-12'>"
                html = html & "<div class='card'>"
                html = html & "<div class='card-body'>"
                html = html & "<div class='d-lg-flex'>"
                html = html & "<ul class='nav nav-tabs nav-tabs-vertical flex-column mr-lg-3 wmin-lg-200 mb-lg-0 border-bottom-0'>"

                Dim countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        If countA = 0 Then
                            html = html & "<li class='nav-item'><a href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>"
                        Else
                            html = html & "<li class='nav-item'><a href='#vertical-left-tab-" & mp.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>"
                        End If
                        countA = countA + 1
                    Next

                End If
                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
                        If countA = 0 Then
                            html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>"
                        Else
                            html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>"
                        End If
                        countA = countA + 1
                    End If
                Next
                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>"
                        Else
                            html = html & "<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id.ToString() & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>"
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
                html = html & "<div class='tab-content flex-lg-fill' style='width: 100%;'>"
                countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                        Dim IsReadOnly = True
                        ''html = html & "<button type='button' class='btn btn-light' data-dismiss='modal'>" & mp.label & "</button>"
                        Dim condition = mp.condition
                        If Not condition Is Nothing And condition <> "" Then
                            'condition = condition.Replace("'", "")
                            If BSAB_RegulatGen.BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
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
                        html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mp, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url & "&tab=vertical-left-tab-sub-" & mp.id.ToString(), Form, Session, r, Nothing, Nothing, IsReadOnly)
                        html = html & "</div>"

                        countA = countA + 1


                    Next

                End If

                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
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
                                Try
                                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                                        If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                                            IsReadyOnly = False
                                        End If
                                    End If

                                Catch ex As Exception
                                    Helper.log("Role Check: " & ex.Message)
                                    Helper.log("Role Check: " & ex.StackTrace)
                                End Try



                                Dim data = BSAB_RegulatGen.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString & "'").Rows
                                Dim r = data(0)

                                html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url & "&tab=vertical-left-tab-sub-" & s.id.ToString() & "", Form, Session, r, Nothing, Nothing, IsReadyOnly)

                            Else
                                Dim h As New List(Of FormValue)
                                h.Add(New FormValue("parent_module", s.module.id.ToString()))
                                h.Add(New FormValue("parent_field", s.database_column))
                                h.Add(New FormValue("parent_data", row("id")))


                                For Each i In m.module_items
                                    For Each ii In s.module1.module_items
                                        If i.database_column = ii.database_column Then
                                            If Not IsDBNull(row(i.database_column)) Then
                                                h.Add(New FormValue(ii.database_column, row(i.database_column).ToString))
                                            End If

                                        End If
                                    Next

                                Next


                                html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, Nothing, h, Nothing)

                            End If
                        Else
                            Dim h As New List(Of FormValue)
                            h.Add(New FormValue("parent_module", s.module.id.ToString()))
                            h.Add(New FormValue("parent_field", s.database_column))
                            h.Add(New FormValue("parent_data", row("id")))
                            For Each i In m.module_items
                                For Each ii In s.module1.module_items
                                    If i.database_column = ii.database_column Then
                                        If Not IsDBNull(row(i.database_column)) Then
                                            h.Add(New FormValue(ii.database_column, row(i.database_column).ToString))
                                        End If

                                    End If
                                Next

                            Next
                            html = html & BSAB_RegulatGen.BuilderHelper.Form2html(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, Nothing, h, Nothing)

                        End If




                        html = html & "</div>"
                        countA = countA + 1
                    End If
                Next

                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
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
                                    html = html & BSAB_RegulatGen.BuilderHelper.Form2html(mm.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id.ToString(), return_url, Form, Session, rr, Nothing, Nothing, IsReadyOnly)

                                Next







                            End If

                        End If




                        html = html & "</div>"
                        countA = countA + 1
                    Catch ex As Exception

                    End Try
                Next



                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id.ToString())
                '    Dim hiddens As New List(Of BSAB_RegulatGen.FormValue)
                '    Dim foreign = New BSAB_RegulatGen.FormValue(s.database_column, data_id.ToString)
                '    hiddens.Add(foreign)
                '    If countA = 0 Then
                '        html = html & " <div class='tab-pane fade  show active' id='vertical-left-tab-sub2-" & s.id.ToString() & "'>"
                '    Else
                '        html = html & " <div class='tab-pane fade' id='vertical-left-tab-sub2-" & s.id.ToString() & "'>"
                '    End If


                '    'html = html & "<div class='card-header header-elements-inline'>"

                '    'html = html & "<a href='Viewer?module=" & m.id.ToString() & "'> <i class='" & s.module.icon & " ml-2'></i><h5 class='card-title'></h5></a>"

                '    'html = html & "<div class='header-elements'>"
                '    'html = html & "<div class='list-icons'>"

                '    'html = html & BSAB_RegulatGen.BuilderHelper.ModalForm(s.module.module_pages.Where(Function(f) f.page_type_id = 1).First, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "Add_" & s.id.ToString(), "Add_" & s.id.ToString(), return_url, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "icon-plus3", "btn btn-light", Nothing, hiddens, Nothing, True, False, True))

                '    'html = html & "<a class='list-icons-item' data-action='collapse'></a><a class='list-icons-item' data-action='reload'></a><a class='list-icons-item' data-action='remove'></a>"
                '    'html = html & "</div>"
                '    'html = html & "</div>"

                '    'html = html & "</div>"

                '    'BSAB_RegulatGen.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString & "_Table", return_url, Response, BSAB_RegulatGen.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), BSAB_RegulatGen.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), hiddens, True, False, Nothing, False, False, 0, False, Nothing, "PostAjax/", False)


                '    Dim count1 = BSAB_RegulatGen.DatabaseHelp.GetAllModuleDataCount(s.module, "")
                '    datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, count1)




                '    Dim page = s.module.module_pages.First(Function(f) f.page_type_id = 4)
                '    html = html & "<div class='card-header header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>"
                '    html = html & "<p>" & page.module.description & "</p>"
                '    html = html & "<div class='header-elements'>"
                '    html = html & "<div class='list-icons'>"


                '    html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-target='#modal_add_module_" & s.id.ToString() & "'> <i class='icon-add ml-2'></i> Add " & s.module.name & " </button>"
                '    html = html & "<div id='modal_add_module_" & s.id.ToString() & "' class='modal modal-blur fade' tabindex='-1'>"
                '    html = html & "<div class='modal-dialog'>"
                '    html = html & "<div class='modal-content'>"
                '    html = html & "<div class='modal-header'>"
                '    html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & s.module.name & " </h5>"
                '    html = html & "<button type='button' class='close' data-dismiss='modal'>&times;</button>"
                '    html = html & "</div>"
                '    html = html & "<div class='modal-body'>"
                '    html = html & BSAB_RegulatGen.BuilderHelper.Form(s.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & s.id.ToString(), return_url, Nothing))
                '    html = html & "</div>"
                '    html = html & "<div class='modal-footer'>"
                '    html = html & "<button class='btn btn-link' data-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
                '    html = html & "</div>"
                '    html = html & "</div>"
                '    html = html & "</div>"
                '    html = html & "</div>"

                '    'html = html & "<a class='list-icons-item' data-action='collapse'></a>"
                '    'If BSAB_RegulatGen.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                '    '    html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id.ToString() & "' class='list-icons-item' ><i class='icon-cogs'></i></a>"
                '    'End If

                '    'html = html & "<a class='list-icons-item' data-action='fullscreen'></a>"
                '    'html = html & "</div></div></div>"


                '    html = html & "</div>"
                '    html = html & "</div>"
                '    html = html & "</div>"



                '    BSAB_RegulatGen.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, return_url, Response, datatable, datatable, hiddens, True, True, Nothing, False, False, total, False, Nothing, "PostAjax/", True)









                '    html = html & "</div>"
                'Next





                html = html & "</div>"



                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"







                html = html & "<div class='row'>"
                html = html & "<div class='col-md-12'>"
                html = html & "<div class='card'>"
                html = html & "<div class='card-body'>"

                html = html & "<ul class='nav nav-tabs rounded-top'>"
                Dim count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id And f.module.module_type_id = 3)
                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                        If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                            If count = 0 Then
                                html = html & "<li class='nav-item'><a href='#bottom-divided-tab" & s.id.ToString() & "' class='nav-link  active ' data-bs-toggle='tab'> <i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>"
                            Else
                                html = html & "<li class='nav-item'><a href='#bottom-divided-tab" & s.id.ToString() & "' class='nav-link   ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>"
                            End If
                            count = count + 1
                        End If
                    End If


                Next
                html = html & "</ul>"




                html = html & "<div class='tab-content'>"
                count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id And f.module.module_type_id = 3)
                    If Session.ContainsKey("CURRENT_USER_ROLES") Then
                        If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                            Dim hiddens As New List(Of BSAB_RegulatGen.FormValue)
                            Dim foreign = New BSAB_RegulatGen.FormValue(s.database_column, data_id.ToString)
                            hiddens.Add(foreign)
                            If count = 0 Then
                                html = html & "<div class='tab-pane fade  show active' id='bottom-divided-tab" & s.id.ToString() & "'>"
                            Else
                                html = html & "<div class='tab-pane fade ' id='bottom-divided-tab" & s.id.ToString() & "'>"
                            End If
                            datatable = BSAB_RegulatGen.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, 0)








                            html = html & BSAB_RegulatGen.BuilderHelper.ShowTablehtml(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString, return_url & "&tab=bottom-divided-tab" & s.id.ToString(), datatable, datatable, Session, Form, hiddens, True, True, Nothing, False, False, total, False, Nothing, "PostAjax/", True)




                            html = html & "</div>"
                            count = count + 1
                        End If
                    End If

                Next
                html = html & "</div>"





                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"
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


    Public Shared Function AppRenderListView(ByVal header As String, ByVal row As String, ByVal footer As String, ByVal data As DataTable, ByVal appKey As String, ByVal menuKey As String)
        Dim html = ""

        html = html & header
        For Each r As DataRow In data.Rows
            Dim rowHtml = "<div style='cursor: pointer;' onclick='return RenderApp(""" & appKey & """,""" & menuKey & """,""" & r("id").ToString() & """);'>"
            rowHtml = rowHtml & row
            For Each c As DataColumn In r.Table.Columns
                rowHtml = rowHtml.Replace("{" & c.ColumnName & "}", r(c.ColumnName).ToString())
            Next
            rowHtml = rowHtml & "</div>"
            html = html & rowHtml & vbCrLf
        Next
        html = html & footer
        Return html
    End Function

    Public Shared Function AppRenderTableView(ByVal header As String, ByVal row As String, ByVal footer As String, ByVal css As String, ByVal data As DataTable, ByVal appKey As String, ByVal menuKey As String, ByVal childrens As Dictionary(Of String, String))


        If css Is Nothing Then
            If css = "" Then
                css = "table"
            End If
        End If


        Dim html = "<table class='" & css & "' >"
        html = html & "<thead> "

        html = html & header

        html = html & "</thead> "
        html = html & "<tbody> "
        For Each r As DataRow In data.Rows
            Dim rowHtml = "<tr >"
            rowHtml = rowHtml & row
            For Each c As DataColumn In r.Table.Columns
                rowHtml = rowHtml.Replace("{" & c.ColumnName & "}", r(c.ColumnName).ToString())

                If rowHtml.Contains("{{") And rowHtml.Contains("}}") Then
                    For Each cc In childrens
                        If rowHtml.Contains("{{" & cc.Key & "}}") Then
                            Dim link = "<button onclick='return RenderApp(""" & appKey & """,""" & cc.Value & """,""" & r("id").ToString() & """);' class='btn btn-primary'>" & cc.Key & "</button>"
                            rowHtml = rowHtml.Replace("{{" & cc.Key & "}}", link)
                        End If
                    Next
                Else
                    rowHtml = rowHtml.Replace("<td>", "<td style='cursor: pointer;' onclick='return RenderApp(""" & appKey & """,""" & menuKey & """,""" & r("id").ToString() & """);'>")
                End If








            Next
            rowHtml = rowHtml & "</tr>"
            html = html & rowHtml & vbCrLf
        Next
        html = html & "</tbody> "
        html = html & "<tfoot> "
        html = html & footer
        html = html & "</tfoot> "

        html = html & "</table> "
        Return html
    End Function
    Public Shared Function AppRenderScrollView(ByVal view As String, ByVal data As DataRow, ByVal appKey As String, ByVal menuKey As String)
        Dim html = ""

        'Dim rowHtml = "<div style='cursor: pointer;' onclick='location.href=""/App/Launch/" & appKey & "?key=" & menuKey & "dataID=" & r("id").ToString() & """'>"
        Dim rowHtml = view
        For Each c As DataColumn In data.Table.Columns
            rowHtml = rowHtml.Replace("{" & c.ColumnName & "}", data(c.ColumnName).ToString())
        Next
        html = html & rowHtml & vbCrLf


        Return html
    End Function


End Class
