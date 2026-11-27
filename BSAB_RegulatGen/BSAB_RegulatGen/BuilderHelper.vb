


Imports System.ComponentModel.DataAnnotations
Imports System.Configuration
Imports System.Data
Imports System.Data.Entity.Migrations
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Web
Imports System.Web.UI.WebControls.WebParts
Imports System.Windows
Imports BSAB_RegulatGen.Helper
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports SelectPdf



Partial Public Class BuilderHelper

    Public Shared Function Label(ByVal target As String, ByVal text As String) As String
        Return String.Format("<label for='{0}'>{1}</label> ", target, text)
    End Function
    Public Shared Function ShowTablehtmlSearch(ByVal page As module_pages, ByVal menu As system_menus, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True) As String
        Dim html As String = ""





        If page.layout = "TABLE" Or isTable Then
            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name <> "FILE-UPLOAD" Or f.control_types.name <> "LONG-TEXT")).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            If showRowsOnly = False Then
                Dim data_id = ""





                'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModalHtml(page.module, Session, Form, page.id.ToString, html, return_url, filter)
                ''html = html & html
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                        html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer3'></i>&nbsp; Build</a> "
                        html = html & "<a onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-Table-" & Id & "'  href='#' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer'></i>&nbsp; Design</a>"
                    End If
                End If

                html = html & "<div class='table-responsive' >"
                If autoPage Then
                    html = html & " <table id=''  class='table nowrap' style=' white-space: word-wrap: break-word;' cellspacing='0'>"
                Else
                    If tableCSS Is Nothing Then

                        html = html & " <table id=''  class='table'>"
                    Else
                        html = html & " <table id=''  class='" & tableCSS & "'>"
                    End If

                End If

                html = html & "<thead><tr>"

                If showAction Then

                    If Not menu Is Nothing Then
                        If Not menu.search_redirect_url Is Nothing Then
                            If menu.search_redirect_url <> "" Then
                                html = html & "<th></th>"
                            End If
                        End If
                    End If



                    html = html & "<th></th>"
                    'html = html & "<th>Actions</th>"
                End If


                'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                '        html = html & "<th></th>"
                '    Next

                'End If

                For Each i In items.Where(Function(f) f.control_types.name <> "LONG-TEXT")
                    If Not hiddens Is Nothing Then
                        Dim hide = False
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                hide = True
                            End If
                        Next
                        If hide = False Then
                            Dim widht As String = "style='"
                            If Not i.width Is Nothing And i.width > 0 Then
                                widht = "width:" & i.width & "%;"
                            End If
                            widht = widht & "'"
                            html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
                        End If
                    Else
                        Dim widht As String = "style='"
                        If Not i.width Is Nothing And i.width > 0 Then
                            widht = "width:" & i.width & "%;"
                        End If
                        widht = widht & "'"



                        html = html & "<th " & widht & ">" & i.module_items.name & "</th>"

                    End If

                Next
                html = html & "</tr></thead>"
                html = html & "<tbody id='card-table-body'>"
            Else

            End If

            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows




                    html = html & "<tr>"
                    Dim al As String = page.module.name
                    If page.module.alias <> "" Then
                        Try
                            If Not IsDBNull(row(page.module.alias)) Then
                                al = row(page.module.alias)
                            End If
                        Catch ex As Exception

                        End Try


                    End If
                    If Not menu Is Nothing Then
                        If Not menu.search_redirect_url Is Nothing Then
                            If menu.search_redirect_url <> "" Then
                                html = html & "<td><a class='btn btn-primary btn-sm btn-xs' href='" & Helper.ParseQueryHtml(menu.search_redirect_url, Session, Form, row) & "'>Select </a></td>"
                            End If
                        End If
                    End If
                    If showAction Then
                        html = html & "<td>"


                        html = html & "<div class='list-icons'>"
                        html = html & "<div class='dropdown'>"
                        html = html & "<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown' data-bs-auto-close='outside' role='button' aria-expanded='false'><i class='icon-menu5'></i></a>"




                        html = html & "<div class='dropdown-menu dropdown-menu-left'>"





                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='/" & page.module.url.Replace("[id]", row("id").ToString) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "
                        Else
                            html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "

                        End If

                        html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i>&nbsp; Edit</a> "

                        Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                            html = html & "<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i>&nbsp; Copy</a> "
                        Catch ex As Exception

                        End Try

                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                            html = html & "<div class='dropdown-divider'></div>"
                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")



                                If BSAB_RegulatGen.Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecuteCondition(ParseQueryHtml(mp.module, row, mp.condition, Session, Form), Session) Then
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

                                Else
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
                                End If
                            Next

                        End If


                        html = html & "<div class='dropdown-divider'></div>"
                        html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
                        html = html & "</div>"
                        html = html & "</div>"
                        html = html & "</div>"
                        html = html & ""

                        Try
                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            html = html & " " & BuilderHelper.ModalFormAjaxHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False)
                        Catch ex As Exception
                            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            html = html & " " & BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False)

                        End Try





                        Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, action)

                        Catch ex As Exception

                        End Try

                        html = html & ""
                        'If Not operationLink Is Nothing Then
                        '    html = html & "<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If Not page.module.url Is Nothing And page.module.url <> "" Then
                        '    html = html & "<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If go_to_edit Then

                        '    If page.type = "STANDARD" Then
                        '        html = html & "<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try

                        '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    ElseIf page.type = "MODAL" Then
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

                        '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try
                        '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    End If



                        'Else
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


                        '    Catch ex As Exception
                        '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '        html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '    End Try
                        '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '    'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        'End If



                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                If BSAB_RegulatGen.Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecuteCondition(ParseQueryHtml(mp.module, row, mp.condition, Session, Form), Session) Then

                                    html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)

                                Else
                                    html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
                                End If

                            Next

                        End If

                        html = html & "</td>"


                    End If
                    For Each i In items.Where(Function(f) f.control_types.name <> "LONG-TEXT")

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If




                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then

                            If row.Table.Columns(i.module_items.database_column).DataType.Name = "System.Date" Or row.Table.Columns(i.module_items.database_column).DataType.Name = "Date" Then
                                value = Date.Parse(v.ToString).ToString("dd MMM yyyy")
                            ElseIf row.Table.Columns(i.module_items.database_column).DataType.Name = "System.DateTime" Or row.Table.Columns(i.module_items.database_column).DataType.Name = "DateTime" Then
                                value = Date.Parse(v.ToString).ToString("dd MMM yyyy HH:mm")

                                If value.EndsWith("00:00") Then
                                    value = value.Substring(0, value.Length - 6)
                                End If
                            Else
                                value = v.ToString
                            End If

                        End If



                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
                                    hide = True
                                End If
                            Next
                        End If
                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
                        If hide = False Then
                            html = html & "<td>"
                            html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url, dataStore)
                            html = html & "</td>"
                        End If



                    Next


                    html = html & "</tr>"
                Next row
            End If

            If showRowsOnly = False Then

                html = html & "</tbody>"
                html = html & "</table>"
            End If
            html = html & "</div>"


            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                    html = html & "<div id='EditDesigner-Table-" & Id & "' class='modal fade'>" & vbCrLf
                    html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
                    html = html & "<div class='modal-content '>" & vbCrLf
                    html = html & "<div class='modal-header'>" & vbCrLf
                    html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
                    html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>&times;</button>" & vbCrLf
                    html = html & "</div>" & vbCrLf

                    html = html & "<div class='modal-body' id='Design-Container-" & page.id.ToString() & "'>" & vbCrLf


                    html = html & "<h2>Loading, Please wait...</h2>" & vbCrLf


                    html = html & "</div>" & vbCrLf


                    html = html & "<div class='modal-footer'>" & vbCrLf


                    html = html & "</div>" & vbCrLf

                    html = html & "</div>" & vbCrLf
                    html = html & "</div>" & vbCrLf
                    html = html & "</div>" & vbCrLf
                End If
            End If

        End If


        Return html
    End Function


    Public Shared Function ActionButton(ByVal label As String, ByVal action As String, ByVal param As String, ByVal return_url As String, Optional btnCss As String = "", Optional btnIcon As String = "") As String

        If btnCss = "" Then
            btnCss = "btn btn-primary"
        End If
        If btnIcon = "" Then
            btnIcon = ""
        Else
            btnIcon = "<i class=' " & btnIcon & " ml-2 '></i>"
        End If
        Return String.Format("<a class='" & btnCss & "' href='/Action?actionName={0}&param={1}&return_url={2}' > " & btnIcon & " {3}</a>", action, param, return_url, label)
    End Function

    Public Shared Function Link(ByVal label As String, ByVal url As String, ByVal CssClass As String, ByVal Icon As String) As String
        Return String.Format("<a class='{0}' href='{1}' ><i class='{2}'></i> {3}</a>", CssClass, url, Icon, label)
    End Function

    Public Shared Function DeleteButton(ByVal label As String, ByVal module_id As String, ByVal data_id As String, ByVal return_url As String, Optional Css As String = "btn-sx") As String
        Return String.Format("<a type='button' onclick=" & Chr(34) & "deleteAjax('{0}','{1}','{2}')" & Chr(34) & "  class='" & Css & "' href='#' ><i class=' icon-bin ml-2'></i> {3}</a>", module_id, data_id, return_url, label)
    End Function
    Public Shared Function DeleteButtonStraight(ByVal label As String, ByVal module_id As String, ByVal data_id As String, ByVal return_url As String) As String
        Return String.Format("<a href='Action.aspx/?action=delete&module={0}&data={1}&return_url={2}/'  class='btn btn-danger btn-xs btn-icon' href='#' ><i class='icon-bin ml-2'></i> {3}</a>", module_id, data_id, return_url, label)
    End Function



    Public Shared Function FilterModalFormHtml(ByVal page As module_pages, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal ModalTitle As String, ByVal Id As String, ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True, Optional empty As Boolean = True) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"
        If show_button Then
            html = html & "<a type='button' class='" & ButtonCssClass & "' data-bs-toggle='modal' data-bs-target='#" & modalID & "'><i class='" & ButtonIcon & " ml-2'></i> " & ButtonLabrl & " </a>"

        End If
        html = html & "<div id='" & modalID & "' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>" & ModalTitle & "</h5>"
        html = html & "<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"
        ''html = html & BuilderHelper.FilterForm2(page, Id, return_url, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule)
        html = html & "</div>"

        html = html & "<div class='modal-footer'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        ''Action Modals




        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"






        Return html
    End Function





    Public Shared Function FormHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional Form As Dictionary(Of String, String) = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional silentSave As Boolean = True,
                                    Optional silentAdd As Boolean = True, Optional autoCols As Boolean = False, Optional showCard As Boolean = True, Optional colSize As Integer = 1) As String


        Dim row As DataRow = Nothing
        Try
            For Each r In data.Rows
                row = r
            Next
        Catch ex As Exception

        End Try


        Return Form2html(page, Id, return_url, Form, Session, row, hiddens, defaults, IsReadOnly, parent, note, showSubModule, showTitle, "/PostAjax/", "", silentSave, silentAdd, autoCols, showCard, colSize)



    End Function



    Public Shared Function GetValidationHtml(ByVal i As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String, Optional row As DataRow = Nothing) As List(Of Validation)
        Dim validations As New List(Of Validation)
        If Not i.validation Is Nothing Then
            If i.validation <> "" Then
                Try
                    validations = JsonConvert.DeserializeObject(Of List(Of Validation))(i.validation)

                    If Not row Is Nothing Then
                        For Each v In validations
                            v.Condition = ParseQueryHtml(i.module_items.module, row, v.Condition, Session, Form)
                            v.Display = ParseQueryHtml(i.module_items.module, row, v.Display, Session, Form)
                            v.Validated = ExecuteCondition(v.Condition, Session)
                        Next
                    Else
                        For Each v In validations
                            v.Condition = ParseQueryFromFormHtml(i.module_items.module, Session, Form, v.Condition, name.Replace(i.module_items.database_column, ""))
                            v.Display = ParseQueryFromFormHtml(i.module_items.module, Session, Form, v.Display, name.Replace(i.module_items.database_column, ""))
                            v.Validated = ExecuteCondition(v.Condition, Session)
                        Next
                    End If

                    log("Validation: " & JsonConvert.SerializeObject(validations))
                Catch ex As Exception
                    log("Validation Check Error: " & ex.Message)
                End Try
            End If
        End If
        Return validations
    End Function


    Public Shared Function Form4Html(ByVal page As module_pages, ByVal formID As String, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional silentSave As Boolean = True, Optional autoCols As Boolean = False, Optional size As Integer = 1) As String

        Dim html As String = ""
        Dim data_id = ""
        For Each i In page.module.module_items
            If Not hiddens Is Nothing Then
                For Each h In hiddens
                    If h.Name = i.database_column Then
                        ''html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

                    End If
                Next
            End If
        Next

        Dim rows As Integer = 0
        Dim cols As Integer = 0
        Try
            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
        Catch ex As Exception
            rows = page.module_page_items.Count
        End Try
        Try
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
        Catch ex As Exception
            cols = 1
        End Try



        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, data, Id, size, hiddens)

        Try
            rows = listItem.OrderByDescending(Function(f) f.row).First.row
        Catch ex As Exception
            rows = listItem.Count
        End Try
        Try
            cols = listItem.OrderByDescending(Function(f) f.col).First.col
        Catch ex As Exception
            cols = 1
        End Try
        Dim dm As Integer = 12
        Try
            dm = 12 / cols
        Catch ex As Exception

        End Try

        For indexr As Integer = 1 To rows
            html = html & "<div class='row'>"
            For indexc As Integer = 1 To cols

                Dim ic = indexc
                Dim ir = indexr
                For Each i In listItem.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

                    Dim value = ""

                    If Not data Is Nothing Then
                        Try
                            Dim v = data(i.module_items.database_column).ToString
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data("id").ToString
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
                                hide = True
                            End If
                        Next
                    End If

                    If Not defaults Is Nothing Then
                        For Each d In defaults
                            If d.Name = i.module_items.name Then
                                value = d.Value
                            End If
                        Next
                    End If
                    Dim onchange = ""
                    'If page.page_type_id = 2 Then
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If
                    Try

                        If i.control_types.name = "CHECKBOX" Then
                            If silentSave Then
                                onchange = " onclick=""return silentSave('" & formID & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','" & data("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

                            End If
                        Else
                            If silentSave Then
                                onchange = " onchange=""return silentSave('" & formID & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','" & data("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

                            End If

                        End If
                    Catch ex As Exception

                        If i.control_types.name = "CHECKBOX" Then
                            onchange = " onclick=""return silentAdd('" & formID & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

                        Else
                            onchange = " onchange=""return silentAdd('" & formID & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

                        End If

                    End Try

                    If IsReadOnly Then
                        onchange = onchange & " readonly='readonly' disabled='disabled' "
                    End If

                    If i.disabled Then
                        onchange = onchange & " disabled='disabled' "
                    End If
                    If i.is_required Then
                        onchange = onchange & " required='required' "
                    End If
                    Dim display = True
                    If Not i.condition Is Nothing Then
                        If i.condition <> "" Then
                            Dim condition = Helper.ParseQueryHtml(i.module_items.module, data, i.condition, Session, Form)
                            Helper.SystemLog("Form Display Condition: " & i.module_items.name, condition, "Info", Session)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQueryHtml(i.module_items.module, data, i.module_items.condition, Session, Form)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
                        End If

                    End If
                    Dim displayCondition = ""

                    If Not i.default_value Is Nothing And i.default_value <> "" And i.readonly Then
                        value = DatabaseHelp.GetDefaultQueryValue(ParseQueryHtml(page.module, data, i.default_value, Session, Form))
                    End If
                    'If Not display Then
                    '    displayCondition = " readonly='readonly' "
                    'End If

                    If page.page_type_id = 1 Then
                        If Helper.HasInitialValue(i.module_items) Then
                            value = DatabaseHelp.GetItemInitialValue(i.module_items, Form, Id, Session)
                        Else

                        End If
                    Else
                        If Helper.HasCalculatedValue(i.module_items) Then

                            value = DatabaseHelp.GetItemCalculatedValue(i.module_items, data, Session, Form)
                        End If
                    End If


                    Dim vv = GetValidationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, data)



                    If display Then
                        If hide = False Then
                            html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition, vv)
                                ElseIf i.control_types.name = "GEOLOCATION" Then
                                    html = html & BuilderHelper.GeoLocationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition, vv, data)
                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DROPDOWN" Then
                                    html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, data("id").ToString, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), data_id, return_url, Session, True, data, onchange & displayCondition)
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Imagehtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, data("id").ToString, True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabel(i, value, data, )
                                ElseIf i.control_types.name = "PAYMENT" Then
                                    html = html & Controls.Payment(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, True, onchange & displayCondition, vv, data)

                                End If
                            Catch ex As Exception
                                'log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                            End Try
                            html = html & "</div>"
                        End If

                    Else
                        ''html = html & BuilderHelper.Hidden2(i.slug & "" & Id, value)
                    End If




                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
        html = html & BuilderHelper.Hidden2("slug", page.module.database_table)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & formID & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button> </div>"
            html = html & "<div class='card-footer' id='container-" & Id & "'></div>"
        End If


        Return html
    End Function




    Public Shared Function FormAddHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional autoCols As Boolean = False, Optional size As Integer = 1) As String

        Dim html As String = ""
        Dim data_id = ""
        For Each i In page.module.module_items
            If Not hiddens Is Nothing Then
                For Each h In hiddens
                    If h.Name = i.database_column Then
                        html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

                    End If
                Next
            End If
        Next

        If Not Form Is Nothing Then
            If Form.ContainsKey("parent_module" & Id) Then
                html = html & BuilderHelper.Hidden2("parent_module" & Id, Form("parent_module" & Id))
            End If
            If Form.ContainsKey("parent_data" & Id) Then
                html = html & BuilderHelper.Hidden2("parent_data" & Id, Form("parent_data" & Id))
            End If
            If Form.ContainsKey("parent_field" & Id) Then
                html = html & BuilderHelper.Hidden2("parent_field" & Id, Form("parent_field" & Id))
            End If

        End If


        Dim rows As Integer = 0
        Dim cols As Integer = 0
        Try
            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
        Catch ex As Exception
            rows = page.module_page_items.Count
        End Try
        Try
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
        Catch ex As Exception
            cols = 1
        End Try



        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, Nothing, Id, size, hiddens)
        Try
            rows = listItem.OrderByDescending(Function(f) f.row).First.row
        Catch ex As Exception
            rows = listItem.Count
        End Try
        Try
            cols = listItem.OrderByDescending(Function(f) f.col).First.col
        Catch ex As Exception
            cols = 1
        End Try
        Dim dm As Integer = 12
        Try
            dm = 12 / cols
        Catch ex As Exception

        End Try

        For Each fi In Form
            Dim found = False


            log("Form: " & fi.Key & " - " & fi.Value)

        Next

        For indexr As Integer = 1 To rows
            html = html & "<div class='row'>"
            For indexc As Integer = 1 To cols

                Dim ic = indexc
                Dim ir = indexr





                For Each i In listItem.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
                    html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                    Dim value = ""

                    If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                        If Form.ContainsKey(i.module_items.database_column & Id & "[]") Then
                            value = Form(i.module_items.database_column & Id & "[]")
                        End If

                    Else
                        If Form.ContainsKey(i.module_items.database_column & Id) Then
                            value = Form(i.module_items.database_column & Id)
                        End If

                    End If


                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
                                hide = True
                            End If
                        Next
                    End If

                    If Not defaults Is Nothing Then
                        For Each d In defaults
                            If d.Name = i.module_items.name Then
                                value = d.Value
                            End If
                        Next
                    End If
                    Dim onchange = ""
                    'If page.page_type_id = 2 Then
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If
                    Try
                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','" & Form("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

                    Catch ex As Exception
                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

                    End Try
                    If i.module_items.data_types.name = "Boolean" Then
                        log("Boolean Checking 1: Value: " & value)
                    End If


                    ''Parse InitialValue
                    If page.page_type_id = 1 Then
                        If Helper.HasInitialValue(i.module_items) Then
                            value = DatabaseHelp.GetItemInitialValue(i.module_items, Form, Id, Session)
                        Else
                            If value = "" Then
                                If Not i.default_value Is Nothing And i.default_value <> "" Then
                                    value = DatabaseHelp.GetDefaultQueryValue(ParseQueryFromFormHtml(page.module, Session, Form, i.module_items.initial_value_expression, Id))
                                End If
                            End If
                        End If

                    End If

                    If i.module_items.data_types.name = "Boolean" Then
                        log("Boolean Checking 2: Value: " & value)
                    End If

                    Dim display = True
                    'If Not i.condition Is Nothing And i.condition <> "" Then
                    '    Dim condition = i.condition
                    '    display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session, Form, Id)

                    'End If


                    Dim vv = GetValidationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, return_url)
                    If display Then
                        If hide = False Then
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True)
                                ElseIf i.control_types.name = "GEOLOCATION" Then
                                    html = html & BuilderHelper.GeoLocationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange, vv, Nothing)

                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DROPDOWN" Then

                                    html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, Nothing, True, onchange)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, Nothing, True, onchange)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id, value, Session, Form, Nothing, True, onchange)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, "", i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), data_id, return_url, Session, True, Nothing, "")
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange)
                                ElseIf i.control_types.name = "TIME" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, "", True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabelHtml(i, value, Nothing, Session, Form, return_url)

                                ElseIf i.control_types.name = "PAYMENT" Then
                                    html = html & Controls.Payment(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, True, onchange, vv)
                                End If
                                'html = html & "<br/>"
                            Catch ex As Exception
                                Helper.SystemLog("FormAddHtml", "Rendering Error: " & i.module_items.name & " : " & ex.Message, "Error", Session)
                            End Try

                        End If

                    End If

                    html = html & "</div>"
                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
        html = html & BuilderHelper.Hidden2("slug", page.module.database_table)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button> </div>"
            html = html & "<div class='card-footer' id='container-" & Id & "'></div>"
        End If


        Return html
    End Function



    Public Shared Function FormAddInlineHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional autoCols As Boolean = False, Optional size As Integer = 1) As String


        Dim html = ""
        Try
            Dim rows As Integer = 0
            Dim cols As Integer = 0
            Try
                rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
            Catch ex As Exception
                rows = page.module_page_items.Count
            End Try
            Try
                cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
            Catch ex As Exception
                cols = 1
            End Try



            Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, Nothing, Id, size, hiddens)
            Try
                rows = listItem.OrderByDescending(Function(f) f.row).First.row
            Catch ex As Exception
                rows = listItem.Count
            End Try
            Try
                cols = listItem.OrderByDescending(Function(f) f.col).First.col
            Catch ex As Exception
                cols = 1
            End Try
            Dim dm As Integer = 12
            Try
                dm = 12 / cols
            Catch ex As Exception

            End Try

            For indexr As Integer = 1 To rows
                html = html & "<div class='row'>"
                For indexc As Integer = 1 To cols

                    Dim ic = indexc
                    Dim ir = indexr





                    For Each i In listItem.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
                        html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                        Dim value = ""

                        If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                            If Form.ContainsKey(i.module_items.database_column & Id & "[]") Then
                                value = Form(i.module_items.database_column & Id & "[]")
                            End If

                        Else
                            If Form.ContainsKey(i.module_items.database_column & Id) Then
                                value = Form(i.module_items.database_column & Id)
                            End If

                        End If

                        Dim onchange = ""


                        Dim display = True



                        Dim vv = GetValidationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, return_url)
                        If display Then
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True)

                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DROPDOWN" Then

                                    html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, Nothing, True, onchange)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, Nothing, True, onchange)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id, value, Session, Form, Nothing, True, onchange)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, "", i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange)
                                ElseIf i.control_types.name = "TIME" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, "", True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabelHtml(i, value, Nothing, Session, Form, return_url)

                                ElseIf i.control_types.name = "PAYMENT" Then
                                    html = html & Controls.Payment(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, True, onchange, vv)
                                End If
                                html = html & "<br/>"
                            Catch ex As Exception
                                Helper.SystemLog("FormAddInlineHtml", "Rendering Error: " & i.module_items.name & " : " & ex.Message, "Error", Session)
                            End Try


                        End If

                        html = html & "</div>"
                    Next

                Next
                If showTitle Then

                End If
                html = html & "</div>"

            Next






            html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
            html = html & BuilderHelper.Hidden2("slug", page.module.database_table)
            html = html & BuilderHelper.Hidden2("prefix", Id)
            html = html & BuilderHelper.Hidden2("return_url", return_url)
            If IsReadOnly = False Then
                html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button> </div>"
                html = html & "<div class='card-footer' id='container-" & Id & "'></div>"
            End If

        Catch ex As Exception
            '' html = html & ex.Message & "<br/>"
            ''html = html & ex.StackTrace & "<br/>"
        End Try



        Return html
    End Function



    '    Public Shared Function Form2html(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional Form As Dictionary(Of String, String) = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True, Optional autoCols As Boolean = False, Optional showCard As Boolean = True, Optional size As Integer = 1) As String

    '        Dim html As String = ""

    '        'Id = Id & Guid.NewGuid.ToString()

    '        'html = html & "<div class='d-inline-flex ms-auto' id='MenuSection" & page.id.ToString() & "'></div>"
    '        If showCard Then
    '            html = html & "<div class='card'>"
    '        End If


    '        If showTitle Then

    '            html = html & "<div class='card-header bg-primary text-white text-white d-flex justify-content-between'><h6> <i class='" & page.module.icon & "'></i> <span>" & page.name & "</span></h6>"
    '            html = html & "<div class='header-elements'><div class='list-icons text-white' >"


    '            'If Not db Is Nothing Then
    '            '    For Each s In db.module_items.Where(Function(f) f.foreign_module_id = page.module.id.ToString())
    '            '        If s.module1.module_type_id = 2 And Not data(s.database_column) Is Nothing Then
    '            '            html = html & "<a href='#' data-bs-target='#View-Sub-" & s.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='modal'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a>"
    '            '        End If
    '            '    Next
    '            'End If



    '            If Session.ContainsKey("CURRENT_USER_ROLES") Then
    '                If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
    '                    html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
    '                    html = html & "<a onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "'  href='#' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer'></i>&nbsp; Design</a>"
    '                End If
    '            End If

    '            If page.page_type_id = 3 Then
    '                html = html & "&nbsp;<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, data("id").ToString()) & "' class='btn btn-success btn-sm btn-xm' ><i class='" & page.module.icon & "'></i> &nbsp; Go to Record </a>"
    '            End If

    '            html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

    '            html = html & "</div>"

    '            Try
    '                Dim u = Helper.GetUser(data("created_by"))
    '                'html = html & "<p>Created by: " & u("first_name") & " " & u("last_name") & " Date Created: " & data("date_created") & "</p>"
    '            Catch ex As Exception

    '            End Try

    '            html = html & "</div>"
    '            html = html & "</div>"
    '        End If

    '        html = html & "<div runat='server' id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-body' class='card-body tab-content'>"

    '        'TAB 1
    '        html = html & "<div class='tab-pane fade active show' id='card-bottom-tab1-" & Id & "' role='tabpanel'>"
    '        If IsReadOnly = False Then
    '            html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "' onSubmit='event.preventDefault(); return postFormAjax(this,""" & return_url & """,""container-" & Id & """);'>"

    '        End If

    '        Dim data_id = ""
    '        'For Each i In page.module.module_items
    '        '    If Not hiddens Is Nothing Then
    '        '        For Each h In hiddens
    '        '            If h.Name = i.database_column Then
    '        '                html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

    '        '            End If
    '        '        Next
    '        '    End If
    '        'Next
    '        If Not hiddens Is Nothing Then
    '            For Each h In hiddens
    '                html = html & BuilderHelper.Hidden2(h.Name & "" & Id, h.Value)
    '            Next
    '        End If
    '        Dim data_row As DataRow = Nothing


    '        Dim rows As Integer = 0
    '        Dim cols As Integer = 0
    '        Try
    '            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
    '        Catch ex As Exception
    '            rows = page.module_page_items.Count
    '        End Try
    '        Try
    '            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
    '        Catch ex As Exception
    '            cols = 1
    '        End Try



    '        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, data, Id, size, hiddens)
    '        Try
    '            rows = listItem.OrderByDescending(Function(f) f.row).First.row
    '        Catch ex As Exception
    '            rows = listItem.Count
    '        End Try
    '        Try
    '            cols = listItem.OrderByDescending(Function(f) f.col).First.col
    '        Catch ex As Exception
    '            cols = 1
    '        End Try
    '        Dim dm As Integer = 12
    '        Try
    '            dm = 12 / cols
    '        Catch ex As Exception

    '        End Try
    '        For indexr As Integer = 1 To rows
    '            html = html & "<div class='row'>"
    '            For indexc As Integer = 1 To cols

    '                Dim ic = indexc
    '                Dim ir = indexr
    '                For Each i In listItem.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

    '                    html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
    '                    Dim value = ""

    '                    If Not data Is Nothing Then
    '                        data_row = data
    '                        Try
    '                            Dim v = data_row(i.module_items.database_column).ToString
    '                            If Not IsDBNull(v) Then
    '                                value = v
    '                            End If
    '                        Catch ex As Exception

    '                        End Try


    '                        data_id = data_row("id").ToString()
    '                    End If


    '                    If Not defaults Is Nothing Then
    '                        For Each d In defaults
    '                            If d.Name = i.module_items.name Then
    '                                value = d.Value
    '                            End If
    '                        Next
    '                    End If
    '                    Dim onchange = ""
    '                    'If page.page_type_id = 2 Then
    '                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','" & data("id").ToString() & "','" & Id & "');"" "

    '                    'End If

    '                    If silentSave And page.page_type_id = 2 Then
    '                        onchange = " onchange=""return silentSave('form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','" & data("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

    '                    End If

    '                    If silentAdd And page.page_type_id = 1 Then
    '                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id.ToString() & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & i.module_items.slug & "" & Id & "','" & Helper.ConvertToBase64(Newtonsoft.Json.JsonConvert.SerializeObject(hiddens)) & "','" & page.module.database_table & "');"" "

    '                    End If


    '                    If IsReadOnly Then
    '                        onchange = onchange & " readonly='readonly' disabled='disabled' "
    '                    End If

    '                    If i.disabled Then
    '                        onchange = onchange & " disabled='disabled' "
    '                    End If
    '                    If i.is_required Then
    '                        onchange = onchange & " required='required' "
    '                    End If

    '                    If value Is Nothing Or value = "" Then
    '                        If Not i.default_value Is Nothing And i.default_value <> "" Then
    '                            value = DatabaseHelp.GetDefaultQueryValue(ParseQueryHtml(page.module, data, i.default_value, Session, Form))
    '                        End If
    '                    End If

    '                    ''Parse InitialValue
    '                    If page.page_type_id = 1 Then
    '                        If Helper.HasInitialValue(i.module_items) Then
    '                            If Not Form Is Nothing Then
    '                                value = DatabaseHelp.GetItemInitialValue(i.module_items, Form, Id, Session)
    '                            End If

    '                        End If
    '                    Else
    '                        If Helper.HasCalculatedValue(i.module_items) Then
    '                            If Not data_row Is Nothing Then
    '                                value = DatabaseHelp.GetItemCalculatedValue(i.module_items, data, Session, Form)
    '                            End If

    '                        End If
    '                    End If




    '                    Dim displayCondition = ""
    '                    'If Not display Then
    '                    '    displayCondition = " disabled='disabled'"
    '                    'End If

    '                    If Not i.module_items.data_source Is Nothing Then
    '                        If i.module_items.data_source <> "" Then
    '                            Try
    '                                Dim source = JsonConvert.DeserializeObject(Of ModuleItemSource)(i.module_items.data_source)
    '                                value = Helper.GetModuleItemValueFromSource(source)
    '                            Catch ex As Exception

    '                            End Try
    '                        End If
    '                    End If

    '                    If i.module_items.data_types.name = "Decimal" Then
    '                        Try
    '                            Dim dp = Decimal.Parse(value)
    '                            value = dp.ToString("N2")
    '                        Catch ex As Exception

    '                        End Try

    '                    End If


    '                    Dim vv = GetValidationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, data)

    '                    Dim display = True
    '                    If Not i.condition Is Nothing Then
    '                        If i.condition <> "" Then
    '                            Dim condition = Helper.ParseQueryHtml(i.module_items.module, data, i.condition, Session, Form)
    '                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
    '                        End If
    '                    ElseIf Not i.module_items.condition Is Nothing Then
    '                        If i.module_items.condition <> "" Then
    '                            Dim condition = Helper.ParseQueryHtml(i.module_items.module, data, i.module_items.condition, Session, Form)
    '                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module, Session)
    '                        End If

    '                    End If
    '                    If display Then
    '                        Try
    '                            If i.control_types.name = "SHORT-TEXT" Then
    '                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition, vv)
    '                            ElseIf i.control_types.name = "COLOR-PICKER" Then
    '                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)

    '                            ElseIf i.control_types.name = "PASSWORD" Then
    '                                html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "LONG-TEXT" Then
    '                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "DROPDOWN" Then
    '                                html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
    '                                html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "MODULE" Then
    '                                html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "ENUMERATION" Then
    '                                html = html & BuilderHelper.ModalEnumerationAjax(i, data("id").ToString, i.module_items.slug & "" & Id, value)
    '                            ElseIf i.control_types.name = "CHECKBOX" Then
    '                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "RADIO-GROUP" Then
    '                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "DATETIME" Then
    '                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
    '                                html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), data_id, return_url, Session, True, data, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "IMAGE" Then
    '                                html = html & Controls.Imagehtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), data_id, return_url, True)
    '                            ElseIf i.control_types.name = "DATE" Then
    '                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
    '                            ElseIf i.control_types.name = "WYSIWYG" Then
    '                                html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
    '                            ElseIf i.control_types.name = "DOCUMENT" Then
    '                                html = html & Controls.DOCUMENTHtml(i, i.module_items.slug & "" & Id, data("id").ToString, Session, data, True, parent, note)
    '                            ElseIf i.control_types.name = "HTML-CODE" Then
    '                                html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
    '                            ElseIf i.control_types.name = "SUB-MODULE" Then
    '                                html = html & GetLabelHtml(i, value, data, Session, Form, return_url)

    '                            ElseIf i.control_types.name = "PAYMENT" Then
    '                                html = html & Controls.Payment(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, True, onchange & displayCondition, vv, data)

    '                            End If


    '                        Catch ex As Exception

    '                        End Try

    '                    End If


    '                    html = html & "</div>"



    '                Next

    '            Next
    '            If showTitle Then

    '            End If
    '            html = html & "</div>"

    '        Next






    '        html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
    '        html = html & BuilderHelper.Hidden2("slug", page.module.database_table)
    '        html = html & BuilderHelper.Hidden2("data_id", data_id)
    '        html = html & BuilderHelper.Hidden2("prefix", Id)

    '        html = html & BuilderHelper.Hidden2("return_url", return_url)
    '        If IsReadOnly = False Then
    '            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button> </div>"
    '            html = html & "<div class='card-footer' id='container-" & Id & "'></div>"
    '            html = html + "</form>"
    '        End If


    '        html = html & "</div>"
    '        'TAB 1 END
    '        'TAB DOC START
    '        html = html & "<div class='tab-pane fade' id='card-bottom-tab-doc-" & Id & "' role='tabpanel'>"
    '        html = html & "Documents"

    '        html = html & "</div>"
    '        html = html & "<div class='tab-pane fade' id='card-bottom-tab-image-" & Id & "' role='tabpanel'>"
    '        html = html & "Images"

    '        html = html & "</div>"
    '        'TAB DOC END
    '        If Helper.getSystemSetting("system_type", Session) = "Intelligent" Then
    '            'TAB 2 START
    '            html = html & "<div class='tab-pane fade' id='card-bottom-tab2-" & Id & "' role='tabpanel'>"
    '            html = html & "Audit Log"

    '            html = html & "</div>"
    '            'TAB 2 END
    '            'TAB 4 START
    '            html = html & "<div class='tab-pane fade' id='card-bottom-tab4-" & Id & "' role='tabpanel'>"
    '            html = html & "<div id='card-bottom-tab4-" & Id & "-body'>"
    '            'html = html & "Classification"

    '            html = html & "</div>"
    '            html = html & "</div>"
    '            'TAB 4 END
    '        End If

    '        html = html & "</div>"
    '        If Helper.getSystemSetting("system_type", Session) = "Intelligent" Then

    '            Dim classification_level = ""
    '            Dim clearance_level_name = ""
    '            Dim rank = 0

    '            Dim recordNote = ""
    '            If Not data Is Nothing Then
    '                Try
    '                    If Not IsDBNull(data("note")) Then
    '                        recordNote = data("note").ToString()

    '                        Dim recordNoteObj = JsonConvert.DeserializeObject(Of RecordNote)(recordNote)
    '                        If Not recordNoteObj Is Nothing Then
    '                            If Not recordNoteObj.Classification Is Nothing Then
    '                                classification_level = recordNoteObj.Classification.Name
    '                            End If
    '                            If Not recordNoteObj.Clearance Is Nothing Then
    '                                rank = recordNoteObj.Clearance.Rank
    '                                clearance_level_name = recordNoteObj.Clearance.Name
    '                            End If
    '                        End If
    '                    End If
    '                Catch ex As Exception

    '                End Try

    '            End If



    '            html = html & "<div class='card-footer d-sm-flex justify-content-sm-between align-items-sm-center'>
    '<ul class='nav nav-tabs nav-tabs-overline border-0' role='tablist'>
    '										<li class='nav-item' role='presentation'>
    '											<a href='#card-bottom-tab1-" & Id & "' class='nav-link active' data-bs-toggle='tab' aria-selected='true' role='tab'>
    '												<i class='icon-database  me-2'></i>
    '												Record
    '											</a>
    '										</li>
    '                                            <li class='nav-item' role='presentation'>
    '											<a href='#card-bottom-doc-" & Id & "' class='nav-link' data-bs-toggle='tab' aria-selected='false' role='tab' tabindex='-1'>
    '												<i class='icon-file-text3  me-2'></i>
    '												Documents
    '											</a>
    '										</li>
    '										<li class='nav-item' role='presentation'>
    '											<a href='#card-bottom-image-" & Id & "' class='nav-link' data-bs-toggle='tab' aria-selected='false' role='tab' tabindex='-1'>
    '												<i class='icon-images2  me-2'></i>
    '												Images
    '											</a>
    '										</li>
    '                                            <li class='nav-item' role='presentation'>
    '											<a onclick='return loadViewAjax(""/Action/?actionName=load-classifications&page=" & page.id.ToString() & "&data=" & data_id & "&prefix=" & Id & "&return_url=" & return_url & """,""card-bottom-tab4-" & Id & "-body"");'  href='#card-bottom-tab4-" & Id & "' class='nav-link' data-bs-toggle='tab' aria-selected='false' role='tab' tabindex='-1'>
    '												<i class='icon-user-lock me-2'></i>
    '												Classify
    '											</a>
    '										</li>

    '									</ul>
    '									<div class='hstack gap-2 justify-content-between'>
    '										<span class='text-muted'>Clearance Level:</span>
    '										<div class='hstack gap-1'>"
    '            For r = 1 To rank
    '                html = html & "<i class='ph-star fs-base text-warning'></i>"
    '            Next
    '            html = html & "
    '											<span class='text-muted ms-1'>" & rank & "</span>
    '										</div>
    '									</div>
    '<div class='hstack gap-2 justify-content-between'>
    '										<span class='text-muted'>Classification:</span>
    '										<div class='hstack gap-1'>

    '											<span class='text-muted ms-1'>" & classification_level & "</span>
    '										</div>
    '									</div>

    '								</div>"
    '        End If


    '        If showTitle Then

    '        End If


    '        If showCard Then
    '            html = html & "</div>"
    '        End If

    '        If showSubModule Then
    '            If Not data_row Is Nothing Then
    '                Try
    '                    Try
    '                        If Not IsDBNull(data_row("note")) Then
    '                            If Not data_row("note") Is Nothing And data_row("note") <> "" Then
    '                                Helper.log("Data row: " & data_row("note"))
    '                                Dim n As String = data_row("note")
    '                                Dim reference = JsonConvert.DeserializeObject(Of List(Of SubReference))(data_row("note"))

    '                                If Not reference Is Nothing Then
    '                                    For Each i In reference

    '                                        If Not i.field Is Nothing And Not i.module Is Nothing And Not i.data Is Nothing Then
    '                                            Try
    '                                                Dim db As New BSABEntities
    '                                                Try
    '                                                    Dim uid = Guid.Parse(i.module)
    '                                                    Dim ref_mod = db.modules.Single(Function(f) f.id = uid)
    '                                                    Dim ref_page = ref_mod.module_pages.First(Function(f) f.page_type_id = 2)
    '                                                    Dim ref_data = DatabaseHelp.GetModuleData(ref_mod, i.data)
    '                                                    Dim rdr = ref_data.Rows

    '                                                    'html = html & "<div class='card-body'>"
    '                                                    html = html & BuilderHelper.Form2html(ref_page, i.data & "_" & i.module.ToString, return_url, Form, Session, rdr(0), Nothing, Nothing, IsReadOnly, reference, n)
    '                                                    'html = html & "</div>"
    '                                                Catch ex As Exception
    '                                                    Helper.log("Sub Reference Error 2: " & ex.Message)
    '                                                End Try

    '                                            Catch ex As Exception
    '                                                Helper.log("Sub Reference Error 2: " & ex.Message)
    '                                            End Try
    '                                        End If



    '                                    Next
    '                                End If

    '                            End If
    '                        End If
    '                    Catch ex As Exception

    '                    End Try

    '                Catch ex As Exception
    '                    Helper.log("Sub Reference Error 2: " & ex.Message)
    '                End Try

    '            End If

    '        End If

    '        If Session.ContainsKey("CURRENT_USER_ROLES") Then
    '            If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
    '                html = html & "<div id='EditDesigner-" & Id & "' class='modal fade'>" & vbCrLf
    '                html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
    '                html = html & "<div class='modal-content '>" & vbCrLf
    '                html = html & "<div class='modal-header'>" & vbCrLf
    '                html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
    '                html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>&times;</button>" & vbCrLf
    '                html = html & "</div>" & vbCrLf

    '                html = html & "<div class='modal-body' id='Design-Container-" & page.id.ToString() & "'>" & vbCrLf


    '                html = html & "<h2>Loading, Please wait...</h2>" & vbCrLf


    '                html = html & "</div>" & vbCrLf


    '                html = html & "<div class='modal-footer'>" & vbCrLf


    '                html = html & "</div>" & vbCrLf

    '                html = html & "</div>" & vbCrLf
    '                html = html & "</div>" & vbCrLf
    '                html = html & "</div>" & vbCrLf
    '            End If
    '        End If





    '        Return html
    '    End Function




    Public Shared Function Form2html(ByVal page As module_pages,
                                 ByVal Id As String,
                                 ByVal return_url As String,
                                 Optional Form As Dictionary(Of String, String) = Nothing,
                                 Optional Session As Dictionary(Of String, Object) = Nothing,
                                 Optional ByVal data As DataRow = Nothing,
                                 Optional hiddens As List(Of FormValue) = Nothing,
                                 Optional defaults As List(Of FormValue) = Nothing,
                                 Optional IsReadOnly As Boolean = False,
                                 Optional parent As List(Of SubReference) = Nothing,
                                 Optional note As String = Nothing,
                                 Optional showSubModule As Boolean = True,
                                 Optional showTitle As Boolean = True,
                                 Optional action As String = "/PostAjax/",
                                 Optional modalID As String = "",
                                 Optional silentSave As Boolean = True,
                                 Optional silentAdd As Boolean = True,
                                 Optional autoCols As Boolean = False,
                                 Optional showCard As Boolean = True,
                                 Optional size As Integer = 1) As String

        ' ---------------------------
        ' Small local helpers
        ' ---------------------------
        Dim sb As New StringBuilder(32 * 1024)

        Dim Enc As Func(Of Object, String) =
        Function(v As Object)
            If v Is Nothing OrElse TypeOf v Is DBNull Then Return ""
            Return HttpUtility.HtmlEncode(v.ToString())
        End Function

        Dim SafeStr As Func(Of Object, String) =
        Function(v As Object)
            If v Is Nothing OrElse TypeOf v Is DBNull Then Return ""
            Return v.ToString()
        End Function

        Dim Hidden As Func(Of String, String, String) =
        Function(n As String, v As String)
            Return $"<input type='hidden' name='{Enc(n)}' id='{Enc(n)}' value='{Enc(v)}' />"
        End Function

        Dim AddAttr As Func(Of IDictionary(Of String, String), String) =
        Function(attrs As IDictionary(Of String, String))
            If attrs Is Nothing OrElse attrs.Count = 0 Then Return ""
            Dim parts As New List(Of String)
            For Each kv In attrs
                If Not String.IsNullOrWhiteSpace(kv.Value) Then
                    parts.Add($"{kv.Key}=""{Enc(kv.Value)}""")
                Else
                    parts.Add($"{kv.Key}")
                End If
            Next
            Return If(parts.Count > 0, " " & String.Join(" ", parts), "")
        End Function

        Dim data_id As String = ""
        Dim data_row As DataRow = data
        If showCard = False And showTitle = True Then
            showTitle = False
        End If
        ' ---------------------------
        ' Card start
        ' ---------------------------
        If showCard Then sb.AppendLine("<div class='card'>")

        ' ---------------------------
        ' Header (title + actions)
        ' ---------------------------
        If showTitle Then
            sb.Append("<div class='card-header bg-primary text-white d-flex justify-content-between'>")
            sb.Append("<h6>")
            sb.Append("<i class='").Append(Enc(page.module.icon)).Append("'></i> ")
            sb.Append("<span>").Append(Enc(page.name)).Append("</span></h6>")
            sb.Append("<div class='header-elements'><div class='list-icons text-white'>")
            If Not data_row Is Nothing Then
                Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
                Dim module_file = db.modules.Single(Function(f) f.database_table = "module_files")
                module_file.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim mfhiddens As New List(Of FormValue)
                mfhiddens.Add(New FormValue("module", page.module.id.ToString()))
                mfhiddens.Add(New FormValue("data", data_row("id").ToString()))
                Dim mfp = module_file.module_pages.First(Function(f) f.page_type_id = 1)
                mfp.name = "Upload File"
                Dim addForm = BuilderHelper.ModalFormHtml(mfp, "Upload File ", module_file.id.ToString & "-" & page.id.ToString, Form, Session, module_file.id.ToString & "-" & page.id.ToString, return_url, "Upload File", "icon-upload", "btn btn-sm btn-xs btn-outline-light", Nothing, mfhiddens, Nothing, True, False, True, True, "/PostAjax/", False, False, 1, "sm")
                addForm = addForm & "&nbsp;"
                sb.Append(addForm)
                db.Database.Connection.Close()
            End If
            If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                sb.Append("<a target='_blank' href='/Module/Developer/?id=").Append(Enc(page.module.id.ToString())).Append("' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-hammer-wrench'></i>&nbsp; Build</a> ")
                sb.Append("<a onclick=""return loadPageDesigner('").Append(Enc(page.id.ToString())).Append("','").Append(Enc(return_url)).Append("');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-").Append(Enc(Id)).Append("' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-equalizer'></i>&nbsp; Design</a>")
            End If

            If page.page_type_id = 3 AndAlso data_row IsNot Nothing AndAlso Not IsDBNull(data_row("id")) Then
                sb.Append("&nbsp;<a href='/Module/Details/?id=").Append(Enc(Helper.Getbase64Url(page.module, data_row("id").ToString()))).Append("' class='btn btn-success btn-sm btn-xm'><i class='").Append(Enc(page.module.icon)).Append("'></i>&nbsp; Go to Record</a>")
            End If

            sb.Append("&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>")
            sb.Append("</div></div>") ' header-elements/list-icons + card-header right
            sb.Append("</div>") ' card-header
        End If

        ' ---------------------------
        ' Body / Tabs
        ' ---------------------------
        sb.Append("<div runat='server' id='form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append("-body' class='card-body tab-content'>")

        ' Tab 1
        sb.Append("<div class='tab-pane fade active show' id='card-bottom-tab1-").Append(Enc(Id)).Append("' role='tabpanel'>")

        ' Form open (unless readonly)
        If Not IsReadOnly Then
            sb.Append("<form enctype='multipart/form-data' action='").Append(Enc(action)).Append("' method='POST' id='form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append("' onSubmit='event.preventDefault(); return postFormAjax(this,""").Append(Enc(return_url)).Append(""",""container-").Append(Enc(Id)).Append(""");'>")
        End If

        ' Hidden values first
        If hiddens IsNot Nothing Then
            For Each h In hiddens
                sb.Append(Hidden(h.Name & Id, SafeStr(h.Value)))
            Next
        End If

        ' Compute grid (rows/cols)
        Dim rows As Integer = 0
        Dim cols As Integer = 0
        Try
            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First().row
        Catch
            rows = page.module_page_items.Count
        End Try
        Try
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First().col
        Catch
            cols = 1
        End Try

        ' Resolve final layout list
        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, data, Id, size, hiddens)

        Try
            rows = listItem.OrderByDescending(Function(f) f.row).First().row
        Catch
            rows = listItem.Count
        End Try
        Try
            cols = listItem.OrderByDescending(Function(f) f.col).First().col
        Catch
            cols = 1
        End Try

        Dim dm As Integer = 12
        Try : dm = 12 \ Math.Max(1, cols) : Catch : End Try

        ' Track record id if editing
        If data_row IsNot Nothing AndAlso data_row.Table.Columns.Contains("id") AndAlso Not IsDBNull(data_row("id")) Then
            data_id = data_row("id").ToString()
        End If

        ' ---------------------------
        ' Render grid cells & controls
        ' ---------------------------
        For r As Integer = 1 To rows
            sb.Append("<div class='row'>")

            For c As Integer = 1 To cols
                For Each i In listItem.Where(Function(f) f.is_show AndAlso f.col = c AndAlso f.row = r).OrderBy(Function(f) f.row)

                    sb.Append("<div class='col-md-").Append((dm * Math.Max(1, CInt(If(i.colspan, 1))))).Append("'>")

                    ' Determine value precedence: data -> defaults -> data_source -> computed/initial -> default_value
                    Dim value As String = ""

                    ' From data row
                    If data_row IsNot Nothing AndAlso i.module_items IsNot Nothing Then
                        Dim colName = i.module_items.database_column
                        If Not String.IsNullOrWhiteSpace(colName) AndAlso data_row.Table.Columns.Contains(colName) Then
                            Dim raw = data_row(colName)
                            If Not IsDBNull(raw) Then value = SafeStr(raw)
                        End If
                    End If

                    ' From defaults (by item name)
                    If defaults IsNot Nothing Then
                        For Each d In defaults
                            If d.Name = i.module_items.database_column Then
                                value = SafeStr(d.Value)
                                Exit For
                            End If
                        Next
                    End If

                    ' From module item custom data_source
                    If i.module_items IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(i.module_items.data_source) Then
                        Try
                            Dim source = JsonConvert.DeserializeObject(Of ModuleItemSource)(i.module_items.data_source)
                            Dim srcVal = Helper.GetModuleItemValueFromSource(source)
                            If Not String.IsNullOrEmpty(srcVal) Then value = srcVal
                        Catch
                            ' ignore data_source parse errors
                        End Try
                    End If

                    ' Formatting for decimals (if current value is decimal)
                    If i.module_items IsNot Nothing AndAlso i.module_items.data_types IsNot Nothing AndAlso i.module_items.data_types.name = "Decimal" Then
                        Dim decVal As Decimal
                        If Decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, decVal) Then
                            value = decVal.ToString("N2")
                        End If
                    End If

                    ' Default value (DB-side or query)
                    If String.IsNullOrWhiteSpace(value) AndAlso Not String.IsNullOrWhiteSpace(i.default_value) Then
                        Try
                            value = DatabaseHelp.GetDefaultQueryValue(ParseQueryHtml(i.module_items.module, data_row, i.default_value, Session, Form))
                        Catch
                        End Try
                    End If

                    ' Initial/calculated values based on page type
                    If page.page_type_id = 1 Then
                        If Helper.HasInitialValue(i.module_items) AndAlso Form IsNot Nothing Then
                            value = DatabaseHelp.GetItemInitialValue(i.module_items, Form, Id, Session)
                        End If
                    Else
                        If Helper.HasCalculatedValue(i.module_items) AndAlso data_row IsNot Nothing Then
                            value = DatabaseHelp.GetItemCalculatedValue(i.module_items, data_row, Session, Form)
                        End If
                    End If

                    ' Visibility condition
                    Dim display As Boolean = True
                    Try
                        Dim cond As String = Nothing
                        If Not String.IsNullOrWhiteSpace(i.condition) Then
                            cond = Helper.ParseQueryHtml(i.module_items.module, data_row, i.condition, Session, Form)
                        ElseIf i.module_items IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(i.module_items.condition) Then
                            cond = Helper.ParseQueryHtml(i.module_items.module, data_row, i.module_items.condition, Session, Form)
                        End If
                        If Not String.IsNullOrWhiteSpace(cond) Then
                            display = BuilderHelper.EvaluateSQL(cond, i.module_items.module, Session)
                        End If
                    Catch
                        display = True
                    End Try

                    ' Compose common attributes / behaviors
                    Dim extraAttrs As New Dictionary(Of String, String)

                    If IsReadOnly Then
                        extraAttrs("readonly") = "readonly"
                        extraAttrs("disabled") = "disabled"
                    End If
                    If i.disabled Then
                        extraAttrs("disabled") = "disabled"
                    End If
                    If i.is_required Then
                        extraAttrs("required") = "required"
                    End If

                    ' Silent save/add onchange hooks
                    Dim onchangeJs As New StringBuilder()
                    If page.page_type_id = 2 AndAlso silentSave AndAlso data_row IsNot Nothing AndAlso data_row.Table.Columns.Contains("id") Then
                        onchangeJs.Append("return silentSave('form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','").Append(page.id.ToString()) _
                              .Append("','").Append(data_row("id").ToString()) _
                              .Append("','").Append(Id) _
                              .Append("','").Append(return_url) _
                              .Append("','").Append(autoCols.ToString()) _
                              .Append("','").Append(i.module_items.slug & Id) _
                              .Append("','").Append(Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens))) _
                              .Append("','").Append(page.module.database_table) _
                              .Append("');")
                    ElseIf page.page_type_id = 1 AndAlso silentAdd Then
                        onchangeJs.Append("return silentAdd('form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','").Append(page.id.ToString()) _
                              .Append("','','").Append(Id) _
                              .Append("','").Append(return_url) _
                              .Append("','").Append(autoCols.ToString()) _
                              .Append("','").Append(i.module_items.slug & Id) _
                              .Append("','").Append(Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens))) _
                              .Append("','").Append(page.module.database_table) _
                              .Append("');")
                    End If

                    If onchangeJs.Length > 0 Then
                        extraAttrs("onchange") = onchangeJs.ToString()
                    End If

                    ' Validation HTML (unchanged)
                    Dim vv = GetValidationHtml(i, i.module_items.slug & Id, value, Session, Form, return_url, data_row)

                    ' Render control (only if displayed)
                    If display Then
                        Try
                            Select Case i.control_types.name
                                Case "SHORT-TEXT", "COLOR-PICKER", "DATETIME", "DATE"
                                    sb.Append(BuilderHelper.ShortTextHtml(i, i.module_items.slug & Id, value, Session, Form, True, AddAttr(extraAttrs), vv))

                                Case "GEOLOCATION"
                                    sb.Append(BuilderHelper.GeoLocationHtml(i, i.module_items.slug & Id, value, Session, Form, True, AddAttr(extraAttrs), vv, data_row))

                                Case "PASSWORD"
                                    sb.Append(BuilderHelper.Password(i, i.module_items.slug & Id, value, True, AddAttr(extraAttrs)))

                                Case "LONG-TEXT"
                                    sb.Append(BuilderHelper.LongText(i, i.module_items.slug & Id, value, True, AddAttr(extraAttrs)))

                                Case "DROPDOWN"
                                    sb.Append(BuilderHelper.DropdownHtml(i, i.module_items.slug & Id, value, Session, Form, data_row, True, AddAttr(extraAttrs)))

                                Case "MULTIPLE-DROPDOWN"
                                    sb.Append(BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & Id, value, Session, Form, data_row, True, AddAttr(extraAttrs)))

                                Case "MODULE"
                                    sb.Append(BuilderHelper.ModuleControlHtml(i, i.module_items.slug & Id, value, Session, Form, data_row, True, AddAttr(extraAttrs)))

                                Case "ENUMERATION"
                                    sb.Append(BuilderHelper.ModalEnumerationAjax(i, SafeStr(If(data_row Is Nothing, "", data_row("id"))), i.module_items.slug & Id, value))

                                Case "CHECKBOX", "RADIO-GROUP"
                                    sb.Append(BuilderHelper.Checkbox(i, i.module_items.slug & Id, value, True, AddAttr(extraAttrs)))

                                Case "FILE-UPLOAD"
                                    sb.Append(BuilderHelper.FileUploadHtml(i, i.module_items.slug & Id, value, page.module_id.ToString(), data_id, return_url, Session, True, data_row, AddAttr(extraAttrs)))

                                Case "IMAGE"
                                    sb.Append(Controls.Imagehtml(i, i.module_items.slug & Id, value, page.module_id.ToString(), data_id, return_url, True))

                                Case "WYSIWYG"
                                    sb.Append(BuilderHelper.WYSIWYG(i, i.module_items.slug & Id, value, True))

                                Case "DOCUMENT"
                                    sb.Append(Controls.DOCUMENTHtml(i, i.module_items.slug & Id, SafeStr(If(data_row Is Nothing, "", data_row("id"))), Session, data_row, True, parent, note))

                                Case "HTML-CODE"
                                    sb.Append(Controls.HTMLCode(i, i.module_items.slug & Id, value))

                                Case "SUB-MODULE"
                                    sb.Append(GetLabelHtml(i, value, data_row, Session, Form, return_url))

                                Case "PAYMENT"
                                    sb.Append(Controls.Payment(i, i.module_items.slug & Id, value, Session, Form, return_url, True, AddAttr(extraAttrs), vv, data_row))
                            End Select
                        Catch
                            ' swallow control-render errors to avoid blocking the rest of the form
                        End Try
                    End If

                    sb.Append("</div>") ' col
                Next
            Next

            sb.Append("</div>") ' row
        Next

        ' Hidden meta fields
        sb.Append(BuilderHelper.Hidden2("page_id", page.id.ToString()))
        sb.Append(BuilderHelper.Hidden2("slug", page.module.database_table))
        sb.Append(BuilderHelper.Hidden2("data_id", data_id))
        sb.Append(BuilderHelper.Hidden2("prefix", Id))
        sb.Append(BuilderHelper.Hidden2("return_url", return_url))

        ' Footer (actions + result container)
        If Not IsReadOnly Then
            sb.Append("<div class='card-footer d-flex justify-content-between align-items-center border-top-0'>")
            sb.Append("<button type='button' onclick='PostForm(""form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append(""");' class='btn btn-primary text-white border-white border-2'>")
            sb.Append("Save <i id='form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append("-button-icon' class='icon-paperplane ml-2'></i></button></div>")
            sb.Append("<div class='card-footer' id='container-").Append(Enc(Id)).Append("'></div>")
            sb.Append("</form>")
        End If

        sb.Append("</div>") ' tab1 end

        ' Documents tab placeholder
        sb.Append("<div class='tab-pane fade' id='card-bottom-tab-doc-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-doc-").Append(Enc(Id)).Append("-body'></div></div>")
        ' Images tab placeholder
        sb.Append("<div class='tab-pane fade' id='card-bottom-tab-image-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-image-").Append(Enc(Id)).Append("-body'></div></div>")

        ' Intelligent system extra tabs
        If Helper.getSystemSetting("system_type", Session) = "Intelligent" Then
            ' Audit tab
            sb.Append("<div class='tab-pane fade' id='card-bottom-audit-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-audit-").Append(Enc(Id)).Append("-body'></div></div>")
            ' Classify tab
            sb.Append("<div class='tab-pane fade' id='card-bottom-tab4-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-tab4-").Append(Enc(Id)).Append("-body'></div></div>")
        End If

        sb.Append("</div>") ' card-body tab-content

        ' Intelligent footer bar with badges
        If Helper.getSystemSetting("system_type", Session) = "Intelligent" Then
            Dim classification_level As String = ""
            Dim clearance_level_name As String = ""
            Dim rank As Integer = 0

            If data_row IsNot Nothing AndAlso data_row.Table.Columns.Contains("note") AndAlso Not IsDBNull(data_row("note")) Then
                Try
                    Dim recordNoteObj = JsonConvert.DeserializeObject(Of RecordNote)(data_row("note").ToString())
                    If recordNoteObj IsNot Nothing Then
                        If recordNoteObj.Classification IsNot Nothing Then classification_level = SafeStr(recordNoteObj.Classification.Name)
                        If Not recordNoteObj.Clearance Is Nothing Then
                            rank = recordNoteObj.Clearance.Rank
                            clearance_level_name = SafeStr(recordNoteObj.Clearance.Name)
                        End If
                    End If
                Catch
                End Try
            End If

            sb.Append("<div class='card-footer d-sm-flex justify-content-sm-between align-items-sm-center'>")
            If page.page_type_id <> 1 Then
                sb.Append("<ul class='nav nav-tabs nav-tabs-overline border-0' role='tablist'>")
                sb.Append("<li class='nav-item' role='presentation'><a href='#card-bottom-tab1-").Append(Enc(Id)).Append("' class='nav-link active' data-bs-toggle='tab' aria-selected='true' role='tab'><i class='icon-database me-2'></i>Record</a></li>")
                sb.Append("<li class='nav-item' role='presentation'><a onclick='return loadViewAjax(""/Action/?actionName=load-module-files&Param=Documents&page=").Append(Enc(page.id.ToString())).Append("&data=").Append(Enc(data_id)).Append("&prefix=").Append(Enc(Id)).Append("&return_url=").Append(Enc(return_url)).Append(""",""card-bottom-doc-").Append(Enc(Id)).Append("-body"");' href='#card-bottom-tab-doc-").Append(Enc(Id)).Append("' class='nav-link' data-bs-toggle='tab' aria-selected='false' role='tab'><i class='icon-file-text3 me-2'></i>Documents</a></li>")
                sb.Append("<li class='nav-item' role='presentation'><a onclick='return loadViewAjax(""/Action/?actionName=load-module-files&Param=Images&page=").Append(Enc(page.id.ToString())).Append("&data=").Append(Enc(data_id)).Append("&prefix=").Append(Enc(Id)).Append("&return_url=").Append(Enc(return_url)).Append(""",""card-bottom-image-").Append(Enc(Id)).Append("-body"");' href='#card-bottom-tab-image-").Append(Enc(Id)).Append("' class='nav-link' data-bs-toggle='tab' aria-selected='false' role='tab'><i class='icon-images2 me-2'></i>Images</a></li>")
                sb.Append("<li class='nav-item' role='presentation'><a onclick='return loadViewAjax(""/Action/?actionName=load-classifications&page=").Append(Enc(page.id.ToString())).Append("&data=").Append(Enc(data_id)).Append("&prefix=").Append(Enc(Id)).Append("&return_url=").Append(Enc(return_url)).Append(""",""card-bottom-tab4-").Append(Enc(Id)).Append("-body"");' href='#card-bottom-tab4-").Append(Enc(Id)).Append("' class='nav-link' data-bs-toggle='tab' aria-selected='false' role='tab'><i class='icon-user-lock me-2'></i>Classify</a></li>")
                sb.Append("</ul>")
            End If

            If page.page_type_id <> 1 Then
                ' Clearance stars
                sb.Append("<div class='hstack gap-2 justify-content-between'><span class='text-muted'>Clearance Level:</span><div class='hstack gap-1'>")
                If rank > 0 Then
                    For s = 1 To rank
                        sb.Append("<i class='ph-star fs-base text-warning'></i>")
                    Next
                End If
                sb.Append("<span class='text-muted ms-1'>").Append(Enc(rank)).Append("</span></div></div>")

                ' Classification name
                sb.Append("<div class='hstack gap-2 justify-content-between'><span class='text-muted'>Classification:</span><div class='hstack gap-1'><span class='text-muted ms-1'>").Append(Enc(classification_level)).Append("</span></div></div>")
            End If
            sb.Append("</div>") ' footer
        End If

        ' Sub-module rendering (unchanged behavior)
        If showSubModule AndAlso data_row IsNot Nothing Then
            Try
                If data_row.Table.Columns.Contains("note") AndAlso Not IsDBNull(data_row("note")) Then
                    Dim n As String = data_row("note").ToString()
                    Dim reference = JsonConvert.DeserializeObject(Of List(Of SubReference))(n)
                    If reference IsNot Nothing Then
                        For Each ref In reference
                            If Not (ref Is Nothing OrElse String.IsNullOrWhiteSpace(ref.field) OrElse String.IsNullOrWhiteSpace(ref.module) OrElse String.IsNullOrWhiteSpace(ref.data)) Then
                                Try
                                    Using db As New BSABEntities
                                        Dim uid = Guid.Parse(ref.module)
                                        Dim ref_mod = db.modules.Single(Function(f) f.id = uid)
                                        Dim ref_page = ref_mod.module_pages.First(Function(f) f.page_type_id = 2)
                                        Dim ref_data = DatabaseHelp.GetModuleData(ref_mod, ref.data)
                                        If ref_data IsNot Nothing AndAlso ref_data.Rows.Count > 0 Then
                                            sb.Append(BuilderHelper.Form2html(ref_page, ref.data & "_" & ref.module.ToString(), return_url, Form, Session, ref_data.Rows(0), Nothing, Nothing, IsReadOnly, reference, n))
                                        End If
                                    End Using
                                Catch ex As Exception
                                    Helper.log("Sub Reference Error: " & ex.Message)
                                End Try
                            End If
                        Next
                    End If
                End If
            Catch ex As Exception
                Helper.log("Sub Reference Error 2: " & ex.Message)
            End Try
        End If

        ' Admin modal (Design)
        If Session IsNot Nothing AndAlso Session.ContainsKey("CURRENT_USER_ROLES") AndAlso BSAB_RegulatGen.Helper.IsAdmin(Session) Then
            sb.AppendLine($"<div id='EditDesigner-{Enc(Id)}' class='modal fade'>
 <div class='modal-dialog modal-full'>
  <div class='modal-content'>
   <div class='modal-header'>
    <h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: {Enc(page.name)}</h5>
    <button type='button' class='close' data-bs-dismiss='modal'>&times;</button>
   </div>
   <div class='modal-body' id='Design-Container-{Enc(page.id.ToString())}'>
    <h2>Loading, Please wait...</h2>
   </div>
   <div class='modal-footer'></div>
  </div>
 </div>
</div>"
)
        End If

        ' Close card
        If showCard Then sb.Append("</div>")

        Return sb.ToString()
    End Function

    Public Shared Function Form3html(ByVal page As module_pages,
                                 ByVal Id As String,
                                 ByVal return_url As String,
                                 Optional Form As Dictionary(Of String, String) = Nothing,
                                 Optional Session As Dictionary(Of String, Object) = Nothing,
                                 Optional ByVal data As DataRow = Nothing,
                                 Optional hiddens As List(Of FormValue) = Nothing,
                                 Optional defaults As List(Of FormValue) = Nothing,
                                 Optional IsReadOnly As Boolean = False,
                                 Optional parent As List(Of SubReference) = Nothing,
                                 Optional note As String = Nothing,
                                 Optional showSubModule As Boolean = True,
                                 Optional showTitle As Boolean = True,
                                 Optional action As String = "/PostAjax/",
                                 Optional modalID As String = "",
                                 Optional silentSave As Boolean = True,
                                 Optional silentAdd As Boolean = True,
                                 Optional autoCols As Boolean = False,
                                 Optional showCard As Boolean = True,
                                 Optional size As Integer = 1) As String

        ' ---------------------------
        ' Small local helpers
        ' ---------------------------
        Dim sb As New StringBuilder(32 * 1024)

        Dim Enc As Func(Of Object, String) =
        Function(v As Object)
            If v Is Nothing OrElse TypeOf v Is DBNull Then Return ""
            Return HttpUtility.HtmlEncode(v.ToString())
        End Function

        Dim SafeStr As Func(Of Object, String) =
        Function(v As Object)
            If v Is Nothing OrElse TypeOf v Is DBNull Then Return ""
            Return v.ToString()
        End Function

        Dim Hidden As Func(Of String, String, String) =
        Function(n As String, v As String)
            Return $"<input type='hidden' name='{Enc(n)}' id='{Enc(n)}' value='{Enc(v)}' />"
        End Function

        Dim AddAttr As Func(Of IDictionary(Of String, String), String) =
        Function(attrs As IDictionary(Of String, String))
            If attrs Is Nothing OrElse attrs.Count = 0 Then Return ""
            Dim parts As New List(Of String)
            For Each kv In attrs
                If Not String.IsNullOrWhiteSpace(kv.Value) Then
                    parts.Add($"{kv.Key}=""{Enc(kv.Value)}""")
                Else
                    parts.Add($"{kv.Key}")
                End If
            Next
            Return If(parts.Count > 0, " " & String.Join(" ", parts), "")
        End Function

        Dim data_id As String = ""
        Dim data_row As DataRow = data

        If showCard = False And showTitle = True Then
            showTitle = False
        End If

        ' ---------------------------
        ' Card start
        ' ---------------------------
        If showCard Then sb.AppendLine("<div class='card'>")

        ' ---------------------------
        ' Header (title + actions)
        ' ---------------------------
        If showTitle Then
            sb.Append("<div class='card-header bg-primary text-white d-flex justify-content-between'>")
            sb.Append("<h6>")
            sb.Append("<i class='").Append(Enc(page.module.icon)).Append("'></i> ")
            sb.Append("<span>").Append(Enc(page.name)).Append("</span></h6>")
            sb.Append("<div class='header-elements'><div class='list-icons text-white'>")
            If Not data_row Is Nothing Then
                Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
                Dim module_file = db.modules.Single(Function(f) f.database_table = "module_files")
                module_file.data_source = Helper.GetDataSessionConnectionString(Session)
                Dim mfhiddens As New List(Of FormValue)
                mfhiddens.Add(New FormValue("module", page.module.id.ToString()))
                mfhiddens.Add(New FormValue("data", data_row("id").ToString()))
                Dim mfp = module_file.module_pages.First(Function(f) f.page_type_id = 1)
                mfp.name = "Upload File"
                Dim addForm = BuilderHelper.ModalFormHtml(mfp, "Upload File ", module_file.id.ToString & "-" & page.id.ToString, Form, Session, module_file.id.ToString & "-" & page.id.ToString, return_url, "Upload File", "icon-upload", "btn btn-sm btn-xs btn-outline-light", Nothing, mfhiddens, Nothing, True, False, True, True, "/PostAjax/", False, False, 1, "sm")
                addForm = addForm & "&nbsp;"
                sb.Append(addForm)
                db.Database.Connection.Close()
            End If
            If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                sb.Append("<a target='_blank' href='/Module/Developer/?id=").Append(Enc(page.module.id.ToString())).Append("' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-hammer-wrench'></i>&nbsp; Build</a> ")
                sb.Append("<a onclick=""return loadPageDesigner('").Append(Enc(page.id.ToString())).Append("','").Append(Enc(return_url)).Append("');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-").Append(Enc(Id)).Append("' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-equalizer'></i>&nbsp; Design</a>")
            End If

            If page.page_type_id = 3 AndAlso data_row IsNot Nothing AndAlso Not IsDBNull(data_row("id")) Then
                sb.Append("&nbsp;<a href='/Module/Details/?id=").Append(Enc(Helper.Getbase64Url(page.module, data_row("id").ToString()))).Append("' class='btn btn-success btn-sm btn-xm'><i class='").Append(Enc(page.module.icon)).Append("'></i>&nbsp; Go to Record</a>")
            End If

            sb.Append("&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>")
            sb.Append("</div></div>") ' header-elements/list-icons + card-header right
            sb.Append("</div>") ' card-header
        End If

        ' ---------------------------
        ' Body / Tabs
        ' ---------------------------
        sb.Append("<div runat='server' id='form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append("-body' class='card-body tab-content'>")

        ' Tab 1
        sb.Append("<div class='tab-pane fade active show' id='card-bottom-tab1-").Append(Enc(Id)).Append("' role='tabpanel'>")

        ' Form open (unless readonly)
        If Not IsReadOnly Then
            sb.Append("<form enctype='multipart/form-data' action='").Append(Enc(action)).Append("' method='POST' id='form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append("' onSubmit='event.preventDefault(); return postFormAjax(this,""").Append(Enc(return_url)).Append(""",""container-").Append(Enc(Id)).Append(""");'>")
        End If

        ' Hidden values first
        If hiddens IsNot Nothing Then
            For Each h In hiddens
                sb.Append(Hidden(h.Name & Id, SafeStr(h.Value)))
            Next
        End If

        ' Compute grid (rows/cols)
        Dim rows As Integer = 0
        Dim cols As Integer = 0
        Try
            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First().row
        Catch
            rows = page.module_page_items.Count
        End Try
        Try
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First().col
        Catch
            cols = 1
        End Try

        ' Resolve final layout list
        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, data, Id, size, hiddens)

        Try
            rows = listItem.OrderByDescending(Function(f) f.row).First().row
        Catch
            rows = listItem.Count
        End Try
        Try
            cols = listItem.OrderByDescending(Function(f) f.col).First().col
        Catch
            cols = 1
        End Try

        Dim dm As Integer = 12
        Try : dm = 12 \ Math.Max(1, cols) : Catch : End Try

        ' Track record id if editing
        If data_row IsNot Nothing AndAlso data_row.Table.Columns.Contains("id") AndAlso Not IsDBNull(data_row("id")) Then
            data_id = data_row("id").ToString()
        End If

        ' ---------------------------
        ' Render grid cells & controls
        ' ---------------------------
        For r As Integer = 1 To rows
            sb.Append("<div class='row'>")

            For c As Integer = 1 To cols
                For Each i In listItem.Where(Function(f) f.is_show AndAlso f.col = c AndAlso f.row = r).OrderBy(Function(f) f.row)

                    sb.Append("<div class='col-md-").Append((dm * Math.Max(1, CInt(If(i.colspan, 1))))).Append("'>")

                    ' Determine value precedence: data -> defaults -> data_source -> computed/initial -> default_value
                    Dim value As String = ""

                    ' From data row
                    If data_row IsNot Nothing AndAlso i.module_items IsNot Nothing Then
                        Dim colName = i.module_items.database_column
                        If Not String.IsNullOrWhiteSpace(colName) AndAlso data_row.Table.Columns.Contains(colName) Then
                            Dim raw = data_row(colName)
                            If Not IsDBNull(raw) Then value = SafeStr(raw)
                        End If
                    End If

                    ' From defaults (by item name)
                    If defaults IsNot Nothing Then
                        For Each d In defaults
                            If d.Name = i.module_items.database_column Then
                                value = SafeStr(d.Value)
                                Exit For
                            End If
                        Next
                    End If

                    ' From module item custom data_source
                    If i.module_items IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(i.module_items.data_source) Then
                        Try
                            Dim source = JsonConvert.DeserializeObject(Of ModuleItemSource)(i.module_items.data_source)
                            Dim srcVal = Helper.GetModuleItemValueFromSource(source)
                            If Not String.IsNullOrEmpty(srcVal) Then value = srcVal
                        Catch
                            ' ignore data_source parse errors
                        End Try
                    End If

                    ' Formatting for decimals (if current value is decimal)
                    If i.module_items IsNot Nothing AndAlso i.module_items.data_types IsNot Nothing AndAlso i.module_items.data_types.name = "Decimal" Then
                        Dim decVal As Decimal
                        If Decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, decVal) Then
                            value = decVal.ToString("N2")
                        End If
                    End If

                    ' Default value (DB-side or query)
                    If String.IsNullOrWhiteSpace(value) AndAlso Not String.IsNullOrWhiteSpace(i.default_value) Then
                        Try
                            value = DatabaseHelp.GetDefaultQueryValue(ParseQueryHtml(i.module_items.module, data_row, i.default_value, Session, Form))
                        Catch
                        End Try
                    End If

                    ' Initial/calculated values based on page type
                    If page.page_type_id = 1 Then
                        If Helper.HasInitialValue(i.module_items) AndAlso Form IsNot Nothing Then
                            value = DatabaseHelp.GetItemInitialValue(i.module_items, Form, Id, Session)
                        End If
                    Else
                        If Helper.HasCalculatedValue(i.module_items) AndAlso data_row IsNot Nothing Then
                            value = DatabaseHelp.GetItemCalculatedValue(i.module_items, data_row, Session, Form)
                        End If
                    End If

                    ' Visibility condition
                    Dim display As Boolean = True
                    Try
                        Dim cond As String = Nothing
                        If Not String.IsNullOrWhiteSpace(i.condition) Then
                            cond = Helper.ParseQueryHtml(i.module_items.module, data_row, i.condition, Session, Form)
                        ElseIf i.module_items IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(i.module_items.condition) Then
                            cond = Helper.ParseQueryHtml(i.module_items.module, data_row, i.module_items.condition, Session, Form)
                        End If
                        If Not String.IsNullOrWhiteSpace(cond) Then
                            display = BuilderHelper.EvaluateSQL(cond, i.module_items.module, Session)
                        End If
                    Catch
                        display = True
                    End Try

                    ' Compose common attributes / behaviors
                    Dim extraAttrs As New Dictionary(Of String, String)

                    If IsReadOnly Then
                        extraAttrs("readonly") = "readonly"
                        extraAttrs("disabled") = "disabled"
                    End If
                    If i.disabled Then
                        extraAttrs("disabled") = "disabled"
                    End If
                    If i.is_required Then
                        extraAttrs("required") = "required"
                    End If

                    ' Silent save/add onchange hooks
                    Dim onchangeJs As New StringBuilder()
                    If page.page_type_id = 2 AndAlso silentSave AndAlso data_row IsNot Nothing AndAlso data_row.Table.Columns.Contains("id") Then
                        onchangeJs.Append("return silentSave('form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','").Append(page.id.ToString()) _
                              .Append("','").Append(data_row("id").ToString()) _
                              .Append("','").Append(Id) _
                              .Append("','").Append(return_url) _
                              .Append("','").Append(autoCols.ToString()) _
                              .Append("','").Append(i.module_items.slug & Id) _
                              .Append("','").Append(Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens))) _
                              .Append("','").Append(page.module.database_table) _
                              .Append("');")
                    ElseIf page.page_type_id = 1 AndAlso silentAdd Then
                        onchangeJs.Append("return silentAdd('form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','form-").Append(page.module_id.ToString()) _
                              .Append("-").Append(page.id.ToString()) _
                              .Append("-").Append(page.page_type_id.ToString()) _
                              .Append("-").Append(Id) _
                              .Append("','").Append(page.id.ToString()) _
                              .Append("','','").Append(Id) _
                              .Append("','").Append(return_url) _
                              .Append("','").Append(autoCols.ToString()) _
                              .Append("','").Append(i.module_items.slug & Id) _
                              .Append("','").Append(Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens))) _
                              .Append("','").Append(page.module.database_table) _
                              .Append("');")
                    End If

                    If onchangeJs.Length > 0 Then
                        extraAttrs("onchange") = onchangeJs.ToString()
                    End If

                    ' Validation HTML (unchanged)
                    Dim vv = GetValidationHtml(i, i.module_items.slug & Id, value, Session, Form, return_url, data_row)

                    ' Render control (only if displayed)
                    If display Then
                        Try
                            Select Case i.control_types.name
                                Case "SHORT-TEXT", "COLOR-PICKER", "DATETIME", "DATE"
                                    sb.Append(BuilderHelper.ShortTextHtml(i, i.module_items.slug & Id, value, Session, Form, True, AddAttr(extraAttrs), vv))

                                Case "GEOLOCATION"
                                    sb.Append(BuilderHelper.GeoLocationHtml(i, i.module_items.slug & Id, value, Session, Form, True, AddAttr(extraAttrs), vv, data_row))

                                Case "PASSWORD"
                                    sb.Append(BuilderHelper.Password(i, i.module_items.slug & Id, value, True, AddAttr(extraAttrs)))

                                Case "LONG-TEXT"
                                    sb.Append(BuilderHelper.LongText(i, i.module_items.slug & Id, value, True, AddAttr(extraAttrs)))

                                Case "DROPDOWN"
                                    sb.Append(BuilderHelper.DropdownHtml(i, i.module_items.slug & Id, value, Session, Form, data_row, True, AddAttr(extraAttrs)))

                                Case "MULTIPLE-DROPDOWN"
                                    sb.Append(BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & Id, value, Session, Form, data_row, True, AddAttr(extraAttrs)))

                                Case "MODULE"
                                    sb.Append(BuilderHelper.ModuleControlHtml(i, i.module_items.slug & Id, value, Session, Form, data_row, True, AddAttr(extraAttrs)))

                                Case "ENUMERATION"
                                    sb.Append(BuilderHelper.ModalEnumerationAjax(i, SafeStr(If(data_row Is Nothing, "", data_row("id"))), i.module_items.slug & Id, value))

                                Case "CHECKBOX", "RADIO-GROUP"
                                    sb.Append(BuilderHelper.Checkbox(i, i.module_items.slug & Id, value, True, AddAttr(extraAttrs)))

                                Case "FILE-UPLOAD"
                                    sb.Append(BuilderHelper.FileUploadHtml(i, i.module_items.slug & Id, value, page.module_id.ToString(), data_id, return_url, Session, True, data_row, AddAttr(extraAttrs)))

                                Case "IMAGE"
                                    sb.Append(Controls.Imagehtml(i, i.module_items.slug & Id, value, page.module_id.ToString(), data_id, return_url, True))

                                Case "WYSIWYG"
                                    sb.Append(BuilderHelper.WYSIWYG(i, i.module_items.slug & Id, value, True))

                                Case "DOCUMENT"
                                    sb.Append(Controls.DOCUMENTHtml(i, i.module_items.slug & Id, SafeStr(If(data_row Is Nothing, "", data_row("id"))), Session, data_row, True, parent, note))

                                Case "HTML-CODE"
                                    sb.Append(Controls.HTMLCode(i, i.module_items.slug & Id, value))

                                Case "SUB-MODULE"
                                    sb.Append(GetLabelHtml(i, value, data_row, Session, Form, return_url))

                                Case "PAYMENT"
                                    sb.Append(Controls.Payment(i, i.module_items.slug & Id, value, Session, Form, return_url, True, AddAttr(extraAttrs), vv, data_row))
                            End Select
                        Catch
                            ' swallow control-render errors to avoid blocking the rest of the form
                        End Try
                    End If

                    sb.Append("</div>") ' col
                Next
            Next

            sb.Append("</div>") ' row
        Next

        ' Hidden meta fields
        sb.Append(BuilderHelper.Hidden2("page_id", page.id.ToString()))
        sb.Append(BuilderHelper.Hidden2("slug", page.module.database_table))
        sb.Append(BuilderHelper.Hidden2("data_id", data_id))
        sb.Append(BuilderHelper.Hidden2("prefix", Id))
        sb.Append(BuilderHelper.Hidden2("return_url", return_url))

        ' Footer (actions + result container)
        If Not IsReadOnly Then
            sb.Append("<div class='card-footer d-flex justify-content-between align-items-center border-top-0'>")
            sb.Append("<button type='button' onclick='PostForm(""form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append(""");' class='btn btn-primary text-white border-white border-2'>")
            sb.Append("Save <i id='form-").Append(Enc(page.module_id.ToString())).Append("-").Append(Enc(page.id.ToString())).Append("-").Append(Enc(page.page_type_id.ToString())).Append("-").Append(Enc(Id)).Append("-button-icon' class='icon-paperplane ml-2'></i></button></div>")
            sb.Append("<div class='card-footer' id='container-").Append(Enc(Id)).Append("'></div>")
            sb.Append("</form>")
        End If

        sb.Append("</div>") ' tab1 end

        ' Documents tab placeholder
        sb.Append("<div class='tab-pane fade' id='card-bottom-tab-doc-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-doc-").Append(Enc(Id)).Append("-body'></div></div>")
        ' Images tab placeholder
        sb.Append("<div class='tab-pane fade' id='card-bottom-tab-image-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-image-").Append(Enc(Id)).Append("-body'></div></div>")

        ' Intelligent system extra tabs
        If Helper.getSystemSetting("system_type", Session) = "Intelligent" Then
            ' Audit tab
            sb.Append("<div class='tab-pane fade' id='card-bottom-audit-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-audit-").Append(Enc(Id)).Append("-body'></div></div>")
            ' Classify tab
            sb.Append("<div class='tab-pane fade' id='card-bottom-tab4-").Append(Enc(Id)).Append("' role='tabpanel'><div id='card-bottom-tab4-").Append(Enc(Id)).Append("-body'></div></div>")
        End If

        sb.Append("</div>") ' card-body tab-content



        ' Admin modal (Design)
        If Session IsNot Nothing AndAlso Session.ContainsKey("CURRENT_USER_ROLES") AndAlso BSAB_RegulatGen.Helper.IsAdmin(Session) Then
            sb.AppendLine($"<div id='EditDesigner-{Enc(Id)}' class='modal fade'>
 <div class='modal-dialog modal-full'>
  <div class='modal-content'>
   <div class='modal-header'>
    <h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: {Enc(page.name)}</h5>
    <button type='button' class='close' data-bs-dismiss='modal'>&times;</button>
   </div>
   <div class='modal-body' id='Design-Container-{Enc(page.id.ToString())}'>
    <h2>Loading, Please wait...</h2>
   </div>
   <div class='modal-footer'></div>
  </div>
 </div>
</div>"
)
        End If

        ' Close card
        If showCard Then sb.Append("</div>")

        Return sb.ToString()
    End Function



    Public Shared Function EditTableHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional autoCols As Boolean = False) As String




        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""
        'html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button>"
        'html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
        'html = html & "<div class='modal-dialog'>"
        'html = html & "<div class='modal-content'>"
        'html = html & "<div class='modal-header'>"
        'html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
        'html = html & "<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        'html = html & "</div>"
        'html = html & "<div class='modal-body'>"
        'html = html & BuilderHelper.Form2html(page, "Add" & page.name, return_url, Form, Session, Nothing, hiddens, defaults, False, Nothing, Nothing, False, True, "/PostAjax/", "", False, False, False)
        'html = html & "</div>"
        'html = html & "<div class='modal-footer'>"
        'html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
        'html = html & "</div>"
        'html = html & "</div>"
        'html = html & "</div>"
        'html = html & "</div>"

        html = html & BSAB_RegulatGen.BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), page.module.module_pages.First(Function(f) f.page_type_id = 1).name, "modal_add_module_" & page.id.ToString(), Form, Session, "modal_add_module_" & page.id.ToString(), return_url, page.module.module_pages.First(Function(f) f.page_type_id = 1).name, "icon-plus", "btn btn-primary", Nothing, hiddens, defaults, True, False, False, True, False, False, False)
        html = html & "<div class=''>"
        html = html & "<table class='' style='width: 100%;'>"
        html = html & "<thead><tr><th></th></tr></thead><tbody>"
        'html = html & "<thead><tr><th>Action</th>"
        'html = html & "<th><div><table><tbody><tr>"
        ''For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
        ''    html = html & "<td>" & i.module_items.name & "</td>"
        ''Next
        'html = html & "</tr></tbody></table></div></th>"
        'html = html & "<th></th>"
        'html = html & "</tr></thead>"
        'html = html & "<tbody>"
        For Each row As DataRow In data.Rows
            html = html & "<tr><td>"
            html = html & "<div class='card border-start border-start-width-2 border-start-indigo border-end border-end-width-2 border-end-indigo rounded-0'>"

            html = html & "<div class='card-header border-purple'>"
            html = html & "<button id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button> "
            html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module.id.ToString(), row("id").ToString()) & "'  class='btn btn-light btn-xs'  ><i class='ph-binoculars ml-2'></i></a> "
            html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='btn btn-danger btn-xs' href='#' ><i class=' icon-bin ml-2'></i></a> "
            html = html & "</div>"


            html = html & "<div class='card-body'>"
            html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>"

            'html = html & "<tr>"

            'html = html & "<td>"
            If Not page.edit_page Is Nothing Then


            End If
            html = html & "<div class='row'>"

            'html = html & "</td>"


            'html = html & "<td>"

            Dim rows As Integer = 0
            Dim cols As Integer = 0
            Try
                rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
            Catch ex As Exception
                rows = page.module_page_items.Count
            End Try
            Try
                cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
            Catch ex As Exception
                cols = 1
            End Try



            Dim listItem As New List(Of module_page_items)
            If autoCols And cols = 1 Then
                Dim c = 1
                Dim r = 1
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name <> "LONG-TEXT" And f.control_types.name <> "WYSIWYG"))

                    If Not hiddens Is Nothing Then
                        For Each ii In hiddens
                            If ii.Name <> i.slug Then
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


                    Else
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
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name = "LONG-TEXT" Or f.control_types.name = "WYSIWYG"))
                    i.col = 1
                    i.row = r
                    i.colspan = 3
                    r = r + 1
                    listItem.Add(i)
                Next
            Else
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True)
                    listItem.Add(i)
                Next
            End If
            Try
                rows = listItem.OrderByDescending(Function(f) f.row).First.row
            Catch ex As Exception
                rows = listItem.Count
            End Try
            Try
                cols = listItem.OrderByDescending(Function(f) f.col).First.col
            Catch ex As Exception
                cols = 1
            End Try
            Dim dm As Integer = 12
            Try
                dm = 12 / cols
            Catch ex As Exception

            End Try
            html = html & "<div class='col-md-12'>"

            For indexr As Integer = 1 To rows
                html = html & "<div class='row'>"
                For indexc As Integer = 1 To cols

                    Dim cdm = dm
                    Dim ic = indexc
                    Dim ir = indexr
                    Dim colspan = 1
                    Dim colspanprev = 1
                    Try
                        colspan = page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderByDescending(Function(f) f.colspan).First.colspan

                        If colspan > 0 Then
                            cdm = dm * colspan
                        End If
                    Catch ex As Exception

                    End Try


                    Dim itemNumber = page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row).Count

                    If itemNumber > 0 Or colspan < 1 Then
                        html = html & "<div class='col-md-" & cdm & "'>"
                    End If


                    For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

                        Dim value = ""
                        Dim v = row(i.module_items.database_column).ToString()
                        If IsDBNull(v) = False Then
                            value = v
                        End If


                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), h.Value)
                                    hide = True
                                End If
                            Next
                        End If

                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

                        If hide = False Then
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, True, onchange)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, True, onchange)

                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id").ToString, value, True, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, True, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, True, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, True, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id").ToString, value, True, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id").ToString, value, True)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, True, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), row("id").ToString, return_url, Session, True, row, onchange)

                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, True, onchange)
                            ElseIf i.control_types.name = "LABEL" Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), value)
                                html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url)
                            ElseIf i.control_types.name = "PAYMENT" Then
                                html = html & Controls.Payment(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, True, onchange, Nothing, row)
                            End If
                        End If


                    Next


                    If itemNumber > 0 Then
                        html = html & "</div>"
                    End If
                Next
                html = html & "</div>"
            Next


            html = html & "</div>"
            html = html & "</div>"

            'html = html & "</tr>"
            html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
            html = html & BuilderHelper.Hidden2("slug", page.module.database_table)
            html = html & BuilderHelper.Hidden2("data_id", row("id").ToString)
            html = html & BuilderHelper.Hidden2("prefix", page.id.ToString() & row("id").ToString)
            html = html & BuilderHelper.Hidden2("return_url", return_url)
            html = html & "</form>"
            html = html & "</div>"
            html = html & "</div>"

            html = html & "</td></tr>"
        Next row





        html = html & "</tbody>"
        html = html & "</table>"
        html = html & "</div>"

        Return html

    End Function

    Public Shared Function EditTableSimpleHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional autoCols As Boolean = False) As String




        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""
        'html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button>"
        'html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
        'html = html & "<div class='modal-dialog'>"
        'html = html & "<div class='modal-content'>"
        'html = html & "<div class='modal-header'>"
        'html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
        'html = html & "<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        'html = html & "</div>"
        'html = html & "<div class='modal-body'>"
        'html = html & BuilderHelper.Form2html(page, "Add" & page.name, return_url, Form, Session, Nothing, hiddens, defaults, False, Nothing, Nothing, False, True, "/PostAjax/", "", False, False, False)
        'html = html & "</div>"
        'html = html & "<div class='modal-footer'>"
        'html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
        'html = html & "</div>"
        'html = html & "</div>"
        'html = html & "</div>"
        'html = html & "</div>"

        html = html & BSAB_RegulatGen.BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), page.module.module_pages.First(Function(f) f.page_type_id = 1).name, "modal_add_module_" & page.id.ToString(), Form, Session, "modal_add_module_" & page.id.ToString(), return_url, page.module.module_pages.First(Function(f) f.page_type_id = 1).name, "icon-plus", "btn btn-primary", Nothing, hiddens, defaults, True, False, False, True, False, False, False)
        html = html & "<div class=''>"
        html = html & "<table class='table' style='width: 100%;'>"
        'html = html & "<thead><tr><th></th></tr></thead><tbody>"
        html = html & "<thead><tr><th>Action</th>"
        For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
            html = html & "<th>" & i.module_items.name & "</th>"
        Next
        html = html & "</tr></thead>"
        html = html & "<tbody>"
        For Each row As DataRow In data.Rows
            html = html & "<tr>"
            html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>"

            html = html & "<td>"
            html = html & "<button id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button> "
            html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module.id.ToString(), row("id").ToString()) & "'  class='btn btn-light btn-xs'  ><i class='ph-binoculars ml-2'></i></a> "
            html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='btn btn-danger btn-xs' href='#' ><i class=' icon-bin ml-2'></i></a> "
            html = html & "</td>"

            For Each i In page.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row)

                Dim value = ""
                Dim v = row(i.module_items.database_column).ToString()
                If IsDBNull(v) = False Then
                    value = v
                End If


                Dim hide As Boolean = False
                If Not hiddens Is Nothing Then
                    For Each h In hiddens
                        If h.Name = i.module_items.database_column Then
                            html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), h.Value)
                            hide = True
                        End If
                    Next
                End If
                Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

                If hide = False Then
                    html = html & "<td>"
                    If i.control_types.name = "SHORT-TEXT" Then
                        html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)
                    ElseIf i.control_types.name = "COLOR-PICKER" Then
                        html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)

                    ElseIf i.control_types.name = "LONG-TEXT" Then
                        html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id").ToString, value, False, onchange)
                    ElseIf i.control_types.name = "DROPDOWN" Then
                        html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, False, onchange)
                    ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                        html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, False, onchange)
                    ElseIf i.control_types.name = "MODULE" Then
                        html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, False, onchange)
                    ElseIf i.control_types.name = "ENUMERATION" Then
                        html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                    ElseIf i.control_types.name = "CHECKBOX" Then
                        html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id").ToString, value, False, onchange)
                    ElseIf i.control_types.name = "RADIO-GROUP" Then
                        html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id").ToString, value, False)
                    ElseIf i.control_types.name = "DATETIME" Then
                        html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)
                    ElseIf i.control_types.name = "FILE-UPLOAD" Then
                        html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), row("id").ToString, return_url, Session, False, row, onchange)

                    ElseIf i.control_types.name = "DATE" Then
                        html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)
                    ElseIf i.control_types.name = "LABEL" Then
                        html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), value)
                        html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url)
                    ElseIf i.control_types.name = "PAYMENT" Then
                        html = html & Controls.Payment(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, False, onchange, Nothing, row)
                    End If
                    html = html & "</td>"
                End If
            Next




            html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
            html = html & BuilderHelper.Hidden2("slug", page.module.database_table)
            html = html & BuilderHelper.Hidden2("data_id", row("id").ToString)
            html = html & BuilderHelper.Hidden2("prefix", page.id.ToString() & row("id").ToString)
            html = html & BuilderHelper.Hidden2("return_url", return_url)
            html = html & "</form>"

            html = html & "</tr>"

        Next row





        html = html & "</tbody>"
        html = html & "</table>"
        html = html & "</div>"

        Return html

    End Function

    Public Shared Function EditTableHtmlMeta(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing) As String




        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""


        html = html & "<div class='table-responsive'>" & vbCrLf
        Dim countR = 0
        For Each row As DataRow In data.Rows

            ''html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>" & vbCrLf


            html = html & "<div class='row' style=""font-weight: bold;"">" & vbCrLf


            html = html & "<div class='col-md-1'>" & vbCrLf
            html = html & "</div>" & vbCrLf


            Dim rows As Integer = 0
            Dim cols As Integer = 0

            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
            Dim dm As Integer = 12
            Try
                dm = 12 / cols
            Catch ex As Exception
            End Try
            html = html & "<div class='col-md-11'>"

            For indexr As Integer = 1 To rows
                html = html & "<div class='row'>"
                For indexc As Integer = 1 To cols

                    Dim cdm = dm
                    Dim ic = indexc
                    Dim ir = indexr
                    Dim colspan = 1
                    Dim colspanprev = 1
                    Try
                        colspan = page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderByDescending(Function(f) f.colspan).First.colspan

                        If colspan > 0 Then
                            cdm = dm * colspan
                        End If
                    Catch ex As Exception

                    End Try


                    Dim itemNumber = page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row).Count

                    If itemNumber > 0 Or colspan < 1 Then
                        html = html & "<div class='col-md-" & cdm & "'>"
                    End If


                    For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)



                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then

                                    hide = True
                                End If
                            Next
                        End If


                        If hide = False Then
                            html = html & GetLabel(i, True, "show")
                        End If


                    Next


                    If itemNumber > 0 Then
                        ''col
                        html = html & "</div>"
                    End If
                Next
                ''row 11
                html = html & "</div>"
            Next

            ''row
            html = html & "</div>"


            html = html & "</div>"

            'html = html & "</tr>"




            '' html = html & "</form>"
            Exit For
        Next row

        For Each row As DataRow In data.Rows

            html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>" & vbCrLf


            html = html & "<div class='row'>" & vbCrLf


            html = html & "<div class='col-md-1'>" & vbCrLf
            html = html & "<button id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>" & vbCrLf
            html = html & "</div>" & vbCrLf


            Dim rows As Integer = 0
            Dim cols As Integer = 0

            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
            Dim dm As Integer = 12
            Try
                dm = 12 / cols
            Catch ex As Exception
            End Try
            html = html & "<div class='col-md-11'>"

            For indexr As Integer = 1 To rows
                html = html & "<div class='row'>"
                For indexc As Integer = 1 To cols

                    Dim cdm = dm
                    Dim ic = indexc
                    Dim ir = indexr
                    Dim colspan = 1
                    Dim colspanprev = 1
                    Try
                        colspan = page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderByDescending(Function(f) f.colspan).First.colspan

                        If colspan > 0 Then
                            cdm = dm * colspan
                        End If
                    Catch ex As Exception

                    End Try


                    Dim itemNumber = page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row).Count

                    If itemNumber > 0 Or colspan < 1 Then
                        html = html & "<div class='col-md-" & cdm & "'>"
                    End If


                    For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

                        Dim value = ""
                        Dim v = row(i.module_items.database_column).ToString()
                        If IsDBNull(v) = False Then
                            value = v
                        End If


                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    hide = True
                                End If
                            Next
                        End If

                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

                        If hide = False Then
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)

                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id").ToString, value, False, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, False, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, False, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, row, False, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id").ToString, value, False, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id").ToString, value, False)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), row("id").ToString, return_url, Session, False, row, onchange)

                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)
                            ElseIf i.control_types.name = "LABEL" Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), value)
                                html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url)
                            ElseIf i.control_types.name = "PAYMENT" Then
                                html = html & Controls.Payment(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, True, onchange, Nothing, row)
                            End If
                        End If


                    Next


                    If itemNumber > 0 Then
                        ''col
                        html = html & "</div>"
                    End If
                Next
                ''row 11
                html = html & "</div>"
            Next

            ''row
            html = html & "</div>"


            html = html & "</div>"

            'html = html & "</tr>"
            html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
            html = html & BuilderHelper.Hidden2("slug", page.module.database_table)
            html = html & BuilderHelper.Hidden2("data_id", row("id").ToString)
            html = html & BuilderHelper.Hidden2("prefix", Id & row("id").ToString())
            html = html & BuilderHelper.Hidden2("return_url", return_url)

            For Each h In hiddens
                html = html & BuilderHelper.Hidden2(h.Name & "" & Id & row("id").ToString(), h.Value)
            Next


            html = html & "</form>"
            countR = countR + 1
        Next row





        'html = html & "</tbody>"
        'html = html & "</table>"
        html = html & "</div>"

        Return html

    End Function



    Public Shared Function ModalFormAjaxHtml(ByVal page As module_pages, ByVal ModalTitle As String, ByVal Id As String, ByVal Form As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True, Optional empty As Boolean = True, Optional showTitle As Boolean = True, Optional autoCols As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True, Optional size As String = "lg", Optional colSize As Integer = 1, Optional IsReadyOnly As Boolean = False) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"
        If show_button Then
            html = html & "<a   type='button' class='" & ButtonCssClass & "' data-bs-toggle='modal' data-bs-target='#" & modalID & "'><i class='" & ButtonIcon & " ml-2'></i> " & ButtonLabrl & " </a>"

        End If
        html = html & "<div id='" & modalID & "' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog  modal-" & size & "' role='document' data-modal-original-size='modal-" & size & "'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header card-header bg-primary text-white d-flex justify-content-between'>"
        html = html & "<h5 class='modal-title'>" & ModalTitle & "</h5>"
        html = html & "<div class='d-flex align-items-center gap-2'>"
        html = html & "<button type='button' class='btn btn-light btn-icon btn-sm' data-modal-fullscreen-toggle aria-label='Maximize modal' title='Maximize modal'><i class='ph-corners-out'></i></button>"
        html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
        html = html & "</div>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"

        html = html & "<ul class='nav nav-tabs mb-3' role='tablist'>"

        html = html & "							<li class='nav-item' role='presentation'>
										<a href='#js-dropdown-pill-" & Id & "-" & page.id.ToString() & "' class='nav-link active' data-bs-toggle='tab' aria-selected='true' role='tab'>
											<i class='" & page.module.icon & " '></i> &nbsp; Record
										</a>
									</li>"
        For Each s In page.module.module_items
            If Not s.module1 Is Nothing Then
                Dim vv = data(s.database_column)
                If Not IsDBNull(vv) Then
                    If Not String.IsNullOrEmpty(vv.ToString) Then
                        Dim showPage = s.module1.module_pages.FirstOrDefault(Function(f) f.page_type_id = 2)
                        html = html & "							<li class='nav-item' role='presentation'>
										<a onclick='return getModal(""" & showPage.id.ToString & """,""" & data(s.database_column).ToString() & """,""modal-" & modalID & "-" & Id & "-" & s.module1.id.ToString() & """,""" & modalID & """,""" & return_url & """,""" & autoCols.ToString() & """,""" & Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens)) & """,""" & silentSave.ToString() & """,""" & silentAdd.ToString() & """,""" & s.module1.database_table & """,""" & colSize & """,""" & IsReadyOnly & """);' href='#js-dropdown-pill-" & Id & "-" & s.module1.id.ToString() & "' class='nav-link' data-bs-toggle='tab' aria-selected='true' role='tab'>
											<i class='" & s.module1.icon & " '></i> &nbsp; " & s.name & "
										</a>
									</li>"
                    End If

                End If

            End If
        Next

        html = html & "</ul>"
        html = html & "<div class='tab-content'>"

        html = html & "<div class='tab-pane fade show active' id='js-dropdown-pill-" & Id & "-" & page.id.ToString() & "' role='tabpanel'>"
        html = html & "<div id='modal-" & modalID & "-" & Id & "-" & page.id.ToString() & "'>"
        'html = html & BuilderHelper.Form2(page, Id, return_url, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule, showTitle)
        Dim dataID = ""
        If Not data Is Nothing Then
            dataID = data("id").ToString()
        End If
        html = html & "<h1 style='text-align: centre;'>Loading, Please wait...</h1>"


        html = html & "</div>"
        html = html & "</div>"
        For Each s In page.module.module_items
            If Not s.module1 Is Nothing Then
                Dim vv = data(s.database_column)
                If Not IsDBNull(vv) Then
                    html = html & "<div class='tab-pane fade ' id='js-dropdown-pill-" & Id & "-" & s.module1.id.ToString() & "' role='tabpanel'>"
                    html = html & "<div id='modal-" & modalID & "-" & Id & "-" & s.module1.id.ToString() & "'>"

                    html = html & "<h1 style='text-align: centre;'>Loading, Please wait...</h1>"


                    html = html & "</div>"
                    html = html & "</div>"
                End If

            End If
        Next
        html = html & "</div>"


        'html = html & "<script > $('#" & modalID & "').on('shown.bs.modal', function(){ getModal(""" & page.id.ToString & """,""" & dataID & """,""modal-" & modalID & """,""" & modalID & """,""" & return_url & """,""" & autoCols.ToString() & """,""" & Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens)) & """,""" & silentSave.ToString() & """,""" & silentAdd.ToString() & """); }); </script>"
        html = html & "<script > $('#" & modalID & "').on('shown.bs.modal', function(){ getModal(""" & page.id.ToString & """,""" & dataID & """,""modal-" & modalID & "-" & Id & "-" & page.id.ToString() & """,""" & modalID & """,""" & return_url & """,""" & autoCols.ToString() & """,""" & Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens)) & """,""" & silentSave.ToString() & """,""" & silentAdd.ToString() & """,""" & page.module.database_table & """,""" & colSize & """,""" & IsReadyOnly & """); }); $('#" & modalID & "').on('hidden.bs.modal', function(){ var dialog = $(this).find('.modal-dialog'); var toggle = $(this).find('[data-modal-fullscreen-toggle]'); dialog.removeClass('modal-fullscreen').addClass(dialog.data('modal-original-size')); toggle.attr('aria-label', 'Maximize modal').attr('title', 'Maximize modal').find('i').removeClass('ph-corners-in').addClass('ph-corners-out'); }); $('#" & modalID & "').find('[data-modal-fullscreen-toggle]').off('click').on('click', function(){ var button = $(this); var dialog = button.closest('.modal').find('.modal-dialog'); var isFullscreen = dialog.hasClass('modal-fullscreen'); if (isFullscreen) { dialog.removeClass('modal-fullscreen').addClass(dialog.data('modal-original-size')); button.attr('aria-label', 'Maximize modal').attr('title', 'Maximize modal').find('i').removeClass('ph-corners-in').addClass('ph-corners-out'); } else { dialog.removeClass(dialog.data('modal-original-size')).addClass('modal-fullscreen'); button.attr('aria-label', 'Restore modal').attr('title', 'Restore modal').find('i').removeClass('ph-corners-out').addClass('ph-corners-in'); } }); </script>"


        html = html & "</div>"

        html = html & "<div class='modal-footer card-footer bg-primary text-white d-flex justify-content-between'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        ''Action Modals




        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"






        Return html
    End Function

    Public Shared Function ModalEnumerationAjax(ByVal item As module_page_items, ByVal data As String, ByVal name As String, ByVal value As String) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"
        name = name.Replace("-", "_")

        html = html & "<a   type='button' class='btn btn-primary ' data-bs-toggle='modal' data-bs-target='#" & name & "-modal'><i class='icon-list2 ml-2'></i> " & item.module_items.name & " </a>"


        html = html & "<div id='" & name & "-modal' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>" & item.module_items.name & "</h5>"
        html = html & "<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        html = html & "</div>"

        html = html & "<div class='modal-body' id='modal-" & name & "'>"
        'html = html & BuilderHelper.Form2(page, Id, return_url, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule, showTitle)

        html = html & "<h1 style='text-align: centre;'>Loading, Please wait...</h1>"
        html = html & "<script > $('#" & name & "-modal').on('shown.bs.modal', function(){ getEnumModal(""" & item.id.ToString() & """,""" & data & """,""" & name & ""","""",""modal-" & name & ""","""","""",""show""); }); </script>"


        html = html & "</div>"

        html = html & "<div class='modal-footer'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        ''Action Modals




        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"






        Return html
    End Function


    Public Shared Function ModalFormHtml(ByVal page As module_pages, ByVal ModalTitle As String, ByVal Id As String, ByVal Form As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True, Optional empty As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional autoSave As Boolean = True, Optional autoCols As Boolean = False, Optional size As Integer = 1, Optional modalSize As String = "lg", Optional showCard As Boolean = True) As String

        Dim html As String = ""
        If show_button Then
            html = html & "<a type='button' class='" & ButtonCssClass & "' data-bs-toggle='modal' data-bs-target='#" & modalID & "'><i class='" & ButtonIcon & " ml-2'></i>  &nbsp;" & ButtonLabrl & " </a>"

        End If
        html = html & "<div id='" & modalID & "' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog modal-" & modalSize & " ' role='document'>"
        html = html & "<div class='modal-content'>"

        html = html & "<div class='modal-header card-header bg-primary text-white d-flex justify-content-between'>"
        html = html & "<h5 class='modal-title'>" & ModalTitle & "</h5>"
        html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"
        html = html & BuilderHelper.Form2html(page, Id, return_url, Form, Session, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule, showTitle, action, modalID, autoSave, autoSave, autoCols, showCard)
        html = html & "</div>"

        html = html & "<div class='modal-footer bg-primary text-white d-flex justify-content-between'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        ''Action Modals




        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"






        Return html
    End Function
    Public Shared Function ModalFormAddInlineHtml(ByVal page As module_pages, ByVal Id As String, ByVal Form As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal modalID As String, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional autoSave As Boolean = True) As String

        Dim html As String = ""
        html = html & "<a type='button' class='btn  btn-sm btn-xm' data-bs-toggle='modal' data-bs-target='#" & modalID & "'><i class='icon-add ml-2'></i> </a>"

        html = html & "<div id='" & modalID & "' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog  modal-lg' role='document'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>" & page.name & "</h5>"
        html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"
        Try
            html = html & FormAddInlineHtml(page, Id, "", Session, Form)
        Catch ex As Exception
            html = html & ex.Message & "<br/>"
            html = html & ex.StackTrace & "<br/>"
        End Try

        html = html & "</div>"

        html = html & "<div class='modal-footer'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        ''Action Modals




        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"






        Return html
    End Function

    Public Shared Function ShowTablehtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True, Optional IsReadOnly As Boolean = False, Optional autoCols As Boolean = False, Optional editPage As module_pages = Nothing, Optional addPage As module_pages = Nothing, Optional showCard As Boolean = False, Optional sizeCol As Integer = 1, Optional modalSize As String = "lg") As String
        Dim html As String = ""





        If page.layout = "TABLE" Then
            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name <> "IMAGE" Or f.control_types.name = "FILE-UPLOAD" Or f.control_types.name = "LONG-TEXT")).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            If showRowsOnly = False Then
                Dim data_id = ""
                If showCard Then
                    html = html & "<div  class='card'>"
                End If

                html = html & "<div class='card-header border-purple card-header border-purple d-flex justify-content-between'>"
                'html = html & "<h4 class='card-title'>" & page.name & "</h4>"
                html = html & "<div class='header-elements w-100'><div class='list-icons d-flex align-items-center gap-2 w-100'>"
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                        html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
                        html = html & "<a onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "'  href='#' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer'></i>&nbsp; Design</a>"
                    End If
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                        html = html & "<div id='EditDesigner-" & Id & "' class='modal fade'>" & vbCrLf
                        html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
                        html = html & "<div class='modal-content '>" & vbCrLf
                        html = html & "<div class='modal-header'>" & vbCrLf
                        html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
                        html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>&times;</button>" & vbCrLf
                        html = html & "</div>" & vbCrLf

                        html = html & "<div class='modal-body' id='Design-Container-" & page.id.ToString() & "'>" & vbCrLf


                        html = html & "<h2>Loading, Please wait...</h2>" & vbCrLf


                        html = html & "</div>" & vbCrLf


                        html = html & "<div class='modal-footer'>" & vbCrLf


                        html = html & "</div>" & vbCrLf

                        html = html & "</div>" & vbCrLf
                        html = html & "</div>" & vbCrLf
                        html = html & "</div>" & vbCrLf
                    End If
                End If
                html = html & "<button type='button' class='btn btn-secondary' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i>&nbsp; Add " & page.module.name & " </button>"
                html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
                html = html & "<div class='modal-dialog  modal-" & modalSize & "' role='document' data-modal-original-size='modal-" & modalSize & "'>"
                html = html & "<div class='modal-content'>"
                html = html & "<div class='modal-header d-flex justify-content-between'>"
                html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
                html = html & "<div class='d-flex align-items-center gap-2'>"
                html = html & "<button type='button' class='btn btn-light btn-icon btn-sm' data-modal-fullscreen-toggle aria-label='Maximize modal' title='Maximize modal'><i class='ph-corners-out'></i></button>"
                html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
                html = html & "</div>"
                html = html & "</div>"
                html = html & "<div class='modal-body'>"
                Try
                    html = html & BSAB_RegulatGen.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id.ToString(), return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False, autoCols, True, sizeCol)

                Catch ex As Exception

                End Try
                html = html & "</div>"
                html = html & "<div class='modal-footer'>"
                html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"
                html = html & "<script>$('#modal_add_module_" & page.id.ToString() & "').on('hidden.bs.modal', function(){ var dialog = $(this).find('.modal-dialog'); var toggle = $(this).find('[data-modal-fullscreen-toggle]'); dialog.removeClass('modal-fullscreen').addClass(dialog.data('modal-original-size')); toggle.attr('aria-label', 'Maximize modal').attr('title', 'Maximize modal').find('i').removeClass('ph-corners-in').addClass('ph-corners-out'); }); $('#modal_add_module_" & page.id.ToString() & "').find('[data-modal-fullscreen-toggle]').off('click').on('click', function(){ var button = $(this); var dialog = button.closest('.modal').find('.modal-dialog'); var isFullscreen = dialog.hasClass('modal-fullscreen'); if (isFullscreen) { dialog.removeClass('modal-fullscreen').addClass(dialog.data('modal-original-size')); button.attr('aria-label', 'Maximize modal').attr('title', 'Maximize modal').find('i').removeClass('ph-corners-in').addClass('ph-corners-out'); } else { dialog.removeClass(dialog.data('modal-original-size')).addClass('modal-fullscreen'); button.attr('aria-label', 'Restore modal').attr('title', 'Restore modal').find('i').removeClass('ph-corners-out').addClass('ph-corners-in'); } });</script>"
                html = html & "</div>"




                'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModalHtml(page.module, Session, Form, page.id.ToString, html, return_url, filter)
                ''html = html & html
                If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then

                    If Session(page.module.id.ToString() & "SearchWhere") <> "" Then
                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i>&nbsp; Clear Filter</a>"

                    End If



                End If



                html = html & "<a href='#' class='btn btn-sm btn-xs btn-outline-primary ms-auto' data-card-action='fullscreen' aria-label='Maximize table' title='Maximize table'><i class='ph-corners-out'></i></a>"
                html = html & "</div></div></div>"
                html = html & "<div class='card-body' >"
                html = html & "<div class='table-responsive' >"
                If autoPage Then
                    html = html & " <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-basic' style=' white-space: word-wrap: break-word;width: 100%;border-collapse:separate;  border-spacing: 0 3px;' cellspacing='0'>"
                Else
                    If tableCSS Is Nothing Then

                        html = html & " <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-basic' style=' white-space: word-wrap: break-word;width: 100%;border-collapse:separate;  border-spacing: 0 3px;' cellspacing='0'>"
                    Else
                        html = html & " <table id=''  class='" & tableCSS & "'>"
                    End If

                End If

                html = html & "<thead><tr>"

                If showAction Then
                    html = html & "<th></th>"
                    'html = html & "<th>Actions</th>"
                End If


                'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                '        html = html & "<th></th>"
                '    Next

                'End If

                For Each i In items
                    If Not hiddens Is Nothing Then
                        Dim hide = False
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                hide = True
                            End If
                        Next
                        If hide = False Then
                            Dim widht As String = "style='"
                            If Not i.width Is Nothing And i.width > 0 Then
                                widht = "width:" & i.width & "%;"
                            End If
                            widht = widht & "'"
                            html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
                        End If
                    Else
                        Dim widht As String = "style='"
                        If Not i.width Is Nothing And i.width > 0 Then
                            widht = "width:" & i.width & "%;"
                        End If
                        widht = widht & "'"



                        html = html & "<th " & widht & ">" & i.module_items.name & "</th>"

                    End If

                Next
                html = html & "</tr></thead>"
                html = html & "<tbody id='card-table-body'>"
            Else

            End If

            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows




                    html = html & "<tr style='background-color: white;cursor: pointer;' onclick='location.href = '/Module/Details/" & Id & "';'>"
                    Dim al As String = page.module.name
                    If page.module.alias <> "" Then
                        Try
                            If Not IsDBNull(row(page.module.alias)) Then
                                al = row(page.module.alias)
                            End If
                        Catch ex As Exception

                        End Try


                    End If
                    If showAction Then

                        If editPage Is Nothing Then
                            html = html & "<td>"


                            html = html & "<div class='list-icons'>"
                            html = html & "<div class='dropdown'>"
                            html = html & "<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown' data-bs-auto-close='outside' role='button' aria-expanded='false'><i class='icon-menu5'></i></a>"
                            html = html & "<div class='dropdown-menu dropdown-menu-left'>"
                            If Not page.module.url Is Nothing And page.module.url <> "" Then
                                html = html & "<a href='/" & page.module.url.Replace("[id]", row("id").ToString) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "
                            Else
                                html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "

                            End If
                            html = html & "<a href='#' data-bs-target='#Show_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='ph-binoculars   ml-2'></i>&nbsp; Show</a> "
                            html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i>&nbsp; Edit</a> "

                            Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                                html = html & "<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i>&nbsp; Copy</a> "
                            Catch ex As Exception

                            End Try
                            If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                                html = html & "<div class='dropdown-divider'></div>"
                                For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                    ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                    Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                    If Not condition Is Nothing And condition <> "" Then
                                        'condition = condition.Replace("'", "")
                                        If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                            html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

                                        End If
                                    Else
                                        html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
                                    End If
                                Next

                            End If
                            html = html & "<div class='dropdown-divider'></div>"
                            html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
                            html = html & "</div>"
                            html = html & "</div>"
                            html = html & "</div>"
                            html = html & ""
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)

                            End Try
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.show_page)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(edit_page, edit_page.name, "Show_" & row("id").ToString() & "_" & Id, Form, Session, "Show_" & row("id").ToString() & "_" & Id, return_url, "", "ph-binoculars  ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol, True)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 3)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 3), page.module.module_pages.First(Function(f) f.page_type_id = 3).name, "Show_" & row("id").ToString() & "_" & Id, Form, Session, "Show_" & row("id").ToString() & "_" & Id, return_url, "", "ph-binoculars ml-2", "btn-light", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol, True)

                            End Try
                            Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, action, True, True, sizeCol, modalSize)

                            Catch ex As Exception

                            End Try

                            html = html & ""
                            'If Not operationLink Is Nothing Then
                            '    html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                            'End If

                            'If Not page.module.url Is Nothing And page.module.url <> "" Then
                            '    html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                            'End If

                            'If go_to_edit Then

                            '    If page.type = "STANDARD" Then
                            '        html = html & "<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                            '        Try
                            '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
                            '        Catch ex As Exception
                            '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                            '        End Try

                            '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            '    ElseIf page.type = "MODAL" Then
                            '        Try
                            '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
                            '        Catch ex As Exception
                            '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

                            '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                            '        End Try
                            '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            '    End If



                            'Else
                            '    Try
                            '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            '        html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


                            '    Catch ex As Exception
                            '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            '        html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                            '    End Try
                            '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            '    'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            'End If



                            If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                                For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                    ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                    Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                    If Not condition Is Nothing And condition <> "" Then
                                        'condition = condition.Replace("'", "")
                                        If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                            html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)
                                        End If
                                    Else
                                        html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)
                                    End If

                                Next

                            End If

                            html = html & "</td>"
                        Else
                            html = html & "<td>"
                            html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i>&nbsp; Edit</a> "
                            html = html & " " & BuilderHelper.ModalFormAjaxHtml(editPage, editPage.name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False, False, False, True, True, True, modalSize, sizeCol)

                            html = html & "</td>"
                        End If



                    End If
                    For Each i In items

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If




                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then

                            If row.Table.Columns(i.module_items.database_column).DataType.Name.ToString() = "System.Date" Then
                                value = Date.Parse(v.ToString).ToString("dd MMM yyyy")
                            ElseIf row.Table.Columns(i.module_items.database_column).DataType.Name.ToString() = "System.DateTime" Then
                                value = Date.Parse(v.ToString).ToString("dd MMM yyyy HH:mm")
                            Else
                                value = v.ToString
                            End If

                        End If



                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
                                    hide = True
                                End If
                            Next
                        End If
                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
                        If hide = False Then
                            html = html & "<td>"
                            html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url, dataStore)
                            html = html & "</td>"
                        End If



                    Next


                    html = html & "</tr>"
                Next row
            End If

            If showRowsOnly = False Then

                html = html & "</tbody>"
                html = html & "</table>"
            End If
            html = html & "</div>"
            html = html & "</div>"

            If showCard Then
                html = html & "</div>"
            End If


        End If

        If page.layout = "CARDS" Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            html = html & "<p><button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button><br/></p>"
            html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
            html = html & "<div class='modal-dialog  modal-lg' role='document' data-modal-original-size='modal-lg'>"
            html = html & "<div class='modal-content'>"
            html = html & "<div class='modal-header d-flex justify-content-between'>"
            html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
            html = html & "<div class='d-flex align-items-center gap-2'>"
            html = html & "<button type='button' class='btn btn-light btn-icon btn-sm' data-modal-fullscreen-toggle aria-label='Maximize modal' title='Maximize modal'><i class='ph-corners-out'></i></button>"
            html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "<div class='modal-body'>"
            Try
                html = html & BSAB_RegulatGen.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id.ToString(), return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

            Catch ex As Exception

            End Try
            html = html & "</div>"
            html = html & "<div class='modal-footer'>"
            html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "<script>$('#modal_add_module_" & page.id.ToString() & "').on('hidden.bs.modal', function(){ var dialog = $(this).find('.modal-dialog'); var toggle = $(this).find('[data-modal-fullscreen-toggle]'); dialog.removeClass('modal-fullscreen').addClass(dialog.data('modal-original-size')); toggle.attr('aria-label', 'Maximize modal').attr('title', 'Maximize modal').find('i').removeClass('ph-corners-in').addClass('ph-corners-out'); }); $('#modal_add_module_" & page.id.ToString() & "').find('[data-modal-fullscreen-toggle]').off('click').on('click', function(){ var button = $(this); var dialog = button.closest('.modal').find('.modal-dialog'); var isFullscreen = dialog.hasClass('modal-fullscreen'); if (isFullscreen) { dialog.removeClass('modal-fullscreen').addClass(dialog.data('modal-original-size')); button.attr('aria-label', 'Maximize modal').attr('title', 'Maximize modal').find('i').removeClass('ph-corners-in').addClass('ph-corners-out'); } else { dialog.removeClass(dialog.data('modal-original-size')).addClass('modal-fullscreen'); button.attr('aria-label', 'Restore modal').attr('title', 'Restore modal').find('i').removeClass('ph-corners-out').addClass('ph-corners-in'); } });</script>"

            html = html & "<div class='row' >"



            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows

                    'Dim al As String = page.module.name
                    'If page.module.alias <> "" Then
                    '    Try
                    '        If Not IsDBNull(row(page.module.alias)) Then
                    '            al = DatabaseHelp.GetAliasValue(page.module, row, i)
                    '        End If
                    '    Catch ex As Exception

                    '    End Try


                    'End If



                    html = html & "<div class='col-md-4'>"
                    html = html & "<div class='card' style='padding-top: 20px;'>"
                    html = html & "<div class='card-header border-purple header-elements-inline'>"
                    Try
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & row(page.module.alias) & "</h6>"
                    Catch ex As Exception
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>"
                    End Try


                    html = html & "<div class='header-elements'><div class='list-icons'>"
                    ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                    ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                    'html = html & html

                    If showAction Then
                        If Not operationLink Is Nothing Then
                            html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If go_to_edit Then

                            If page.type = "STANDARD" Then
                                html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='btn btn-primary  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                                End Try

                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            ElseIf page.type = "MODAL" Then
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                                End Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            End If



                        Else
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                html = html & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                html = html & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            End Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                        End If


                        html = html & BuilderHelper.DeleteButton("", page.module_id.ToString(), row("id").ToString(), return_url)
                        'html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
                        'Try
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        html = html & BuilderHelper.Form(edit_page, row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                        '    Catch ex As Exception
                        '        html = html & BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                        '    End Try



                        'Catch ex As Exception

                        'End Try
                        'html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"



                        For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                            ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                            Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                            If Not condition Is Nothing And condition <> "" Then
                                condition = condition.Replace("'", "")
                                If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                    html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                                End If
                            Else
                                html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                            End If

                        Next

                    End If
                    If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then
                        If Not Session(page.module.id.ToString() & "SearchWhere") Is Nothing And Session(page.module.id.ToString() & "SearchWhere") <> "" Then
                            html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



                        End If
                    End If

                    html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
                    End If

                    html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
                    html = html & "</div></div></div>"
                    html = html & "<div class='card-body'>"
                    html = html & BuilderHelper.Form2html(page.module.module_pages.First(Function(f) f.page_type_id = 3), row("id").ToString(), return_url, Form, Session, row, hiddens, Nothing, False, Nothing, Nothing, False, False, action, "", True, False, False)
                    html = html & "<div id='TableCard-" & Id & "'>"
                    html = html & "</div>"
                    html = html & "</div>"
                    html = html & "</div>"
                    html = html & "</div>"
                Next row

            End If

            html = html & "</div>"

        End If


        Return html
    End Function



    Public Shared Function ShowTablehtmlSimple(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True, Optional IsReadOnly As Boolean = False, Optional autoCols As Boolean = False, Optional editPage As module_pages = Nothing, Optional addPage As module_pages = Nothing, Optional showCard As Boolean = False, Optional sizeCol As Integer = 1, Optional modalSize As String = "lg") As String
        Dim html As String = ""





        If page.layout = "TABLE" Then
            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.control_types.name <> "LONG-TEXT").OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            Dim data_id = ""
            Dim dynamicViewId = "show-table-simple-" & page.id.ToString() & "-" & If(Id, "").Replace(" ", "").Replace("_", "-")
            If showCard Then
                html = html & "<div  class='card'>"
            End If


            html = html & "<button type='button' class='btn btn-secondary' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i>&nbsp; Add " & page.module.name & " </button>"
            html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
            html = html & "<div class='modal-dialog  modal-" & modalSize & "' role='document'>"
            html = html & "<div class='modal-content'>"
            html = html & "<div class='modal-header'>"
            html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
            'If Session IsNot Nothing AndAlso Session.ContainsKey("CURRENT_USER_ROLES") AndAlso BSAB_RegulatGen.Helper.IsAdmin(Session) Then
            '    html = html & "<a type='button' target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
            '    html = html & "<a type='button' onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-equalizer'></i>&nbsp; Design</a>"

            'End If
            'If True Then
            '    html = html & "<a type='button' target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
            '    html = html & "<a type='button' onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-equalizer'></i>&nbsp; Design</a>"

            'End If
            html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
            html = html & "</div>"
            html = html & "<div class='modal-body'>"
            Try
                html = html & BSAB_RegulatGen.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id.ToString(), return_url, Form, Session, Nothing, hiddens, defaults, False, Nothing, Nothing, False, True, silentSave, silentAdd, autoCols, True, sizeCol)

            Catch ex As Exception

            End Try
            html = html & "</div>"
            html = html & "<div class='modal-footer'>"
            html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"

            'html = html & "&nbsp; <button type='button' class='btn btn-outline-secondary' data-bs-toggle='modal' data-bs-target='#modal_filter_" & page.id.ToString() & "'> <i class='icon-search4  ml-2'></i>&nbsp; Search</button>"
            'html = html & "<div id='modal_filter_" & page.id.ToString() & "' class='modal modal-blur fade'>"
            'html = html & "<div class='modal-dialog  modal-" & modalSize & "' role='document'>"
            'html = html & "<div class='modal-content'>"
            'html = html & "<div class='modal-header'>"
            'html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Search " & page.module.name & " </h5>"
            ''If Session IsNot Nothing AndAlso Session.ContainsKey("CURRENT_USER_ROLES") AndAlso BSAB_RegulatGen.Helper.IsAdmin(Session) Then
            ''    html = html & "<a type='button' target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
            ''    html = html & "<a type='button' onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-equalizer'></i>&nbsp; Design</a>"

            ''End If
            ''If True Then
            ''    html = html & "<a type='button' target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
            ''    html = html & "<a type='button' onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-equalizer'></i>&nbsp; Design</a>"

            ''End If
            'html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
            'html = html & "</div>"
            'html = html & "<div class='modal-body'>"
            'Try
            '    Controls.FilterForm2Block(page.module, page, Session, Nothing, page.name, html, return_url, data)
            'Catch ex As Exception

            'End Try
            'html = html & "</div>"
            'html = html & "<div class='modal-footer'>"
            'html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
            'html = html & "</div>"
            'html = html & "</div>"
            'html = html & "</div>"
            'html = html & "</div>"

            html = html & "&nbsp; <a onclick='return loadViewAjax(""/Module/DynamicVisual?name=" & page.module.slug & "&return_url=" & return_url & """,""module-visual-container-" & page.module.id.ToString() & "-body"");' data-bs-toggle='modal' data-bs-target='#module-visual-container-" & page.module.id.ToString() & "' type='button' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-graph'></i>&nbsp; Visuals</a> "

            If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                html = html & "&nbsp; <a type='button' target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
                html = html & "<a type='button' onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "' href='#' class='btn btn-sm btn-xs btn-outline-light'><i class='icon-equalizer'></i>&nbsp; Design</a>"

            End If

            html = html & "<div id='" & dynamicViewId & "' class='galactic-dynamic-view' data-view='table'>"
            html = html & "<div class='d-flex justify-content-end align-items-center my-2'>"
            html = html & "<div class='btn-group btn-group-sm shadow-sm' role='group' aria-label='View mode'>"
            html = html & "<button type='button' class='btn btn-primary active' data-galactic-view-mode='table' aria-pressed='true'><i class='ph-table'></i>&nbsp; Table</button>"
            html = html & "<button type='button' class='btn btn-light' data-galactic-view-mode='grid' aria-pressed='false'><i class='ph-squares-four'></i>&nbsp; Grid</button>"
            html = html & "</div>"
            html = html & "</div>"

            html = html & "<div class='table-responsive' data-galactic-table-view='true'>"
            If autoPage Then
                html = html & " <table  id=''  class='table table-striped table-hover table-framed datatable-button-html5-basic' style=' white-space: word-wrap: break-word;width: 100%;border-collapse:separate;  border-spacing: 0 3px;' cellspacing='0'>"
            Else
                If tableCSS Is Nothing Then

                    html = html & " <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-basic' style=' white-space: word-wrap: break-word;width: 100%;border-collapse:separate;  border-spacing: 0 3px;' cellspacing='0'>"
                Else
                    html = html & " <table id=''  class='" & tableCSS & "' style=' white-space: word-wrap: break-word;width: 100%;border-collapse:separate;  border-spacing: 0 3px;' cellspacing='0'>"
                End If

            End If

            html = html & "<thead><tr>"

            If showAction Then
                html = html & "<th data-filter='false'></th>"
                'html = html & "<th>Actions</th>"
            End If


            'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

            '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
            '        html = html & "<th></th>"
            '    Next

            'End If

            For Each i In items
                If Not hiddens Is Nothing Then
                    Dim hide = False
                    For Each h In hiddens
                        If h.Name = i.module_items.database_column Then
                            hide = True
                        End If
                    Next
                    If hide = False Then
                        Dim widht As String = "style='"
                        If Not i.width Is Nothing And i.width > 0 Then
                            widht = "width:" & i.width & "%;"
                        End If
                        widht = widht & "'"
                        html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
                    End If
                Else
                    Dim widht As String = "style='"
                    If Not i.width Is Nothing And i.width > 0 Then
                        widht = "width:" & i.width & "%;"
                    End If
                    widht = widht & "'"



                    html = html & "<th " & widht & ">" & i.module_items.name & "</th>"

                End If

            Next
            html = html & "</tr></thead>"
            html = html & "<tbody id='card-table-body'>"


            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows




                    html = html & "<tr style='background-color: white;cursor: pointer;' onclick='location.href = '/Module/Details/" & Id & "';'>"
                    Dim al As String = page.module.name
                    If page.module.alias <> "" Then
                        Try
                            If Not IsDBNull(row(page.module.alias)) Then
                                al = row(page.module.alias)
                            End If
                        Catch ex As Exception

                        End Try


                    End If
                    If showAction Then

                        If editPage Is Nothing Then
                            html = html & "<td>"


                            html = html & "<div class='list-icons'>"
                            html = html & "<div class='dropdown'>"
                            html = html & "<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown' data-bs-auto-close='outside' role='button' aria-expanded='false'><i class='icon-menu5'></i></a>"
                            html = html & "<div class='dropdown-menu dropdown-menu-left'>"
                            If Not page.module.url Is Nothing And page.module.url <> "" Then
                                html = html & "<a href='/" & page.module.url.Replace("[id]", row("id").ToString) & "'  class='dropdown-item'  ><i class='ph-diamonds-four  ml-2'></i>&nbsp; View Record</a> "
                            Else
                                html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-diamonds-four   ml-2'></i>&nbsp; View Record</a> "

                            End If
                            html = html & "<a href='#' data-bs-target='#Show_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='ph-binoculars   ml-2'></i>&nbsp; Show</a> "
                            html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i>&nbsp; Edit</a> "
                            Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                                html = html & "<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i>&nbsp; Copy</a> "
                            Catch ex As Exception

                            End Try
                            If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                                html = html & "<div class='dropdown-divider'></div>"
                                For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                    ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                    Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                    If Not condition Is Nothing And condition <> "" Then
                                        'condition = condition.Replace("'", "")
                                        If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                            html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

                                        End If
                                    Else
                                        html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
                                    End If
                                Next

                            End If
                            html = html & "<div class='dropdown-divider'></div>"
                            html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
                            html = html & "</div>"
                            html = html & "</div>"
                            html = html & "</div>"
                            html = html & ""
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(edit_page, edit_page.name & ": " & row(page.module.alias).ToString() & "(ID: " & row("id").ToString() & ")", "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name & ": " & row(page.module.alias).ToString() & "(ID: " & row("id").ToString() & ")", "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)

                            End Try
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(edit_page, edit_page.name & ": " & row(page.module.alias).ToString() & "(ID: " & row("id").ToString() & ")", "Show_" & row("id").ToString() & "_" & Id, Form, Session, "Show_" & row("id").ToString() & "_" & Id, return_url, "", "ph-binoculars  ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol, True)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 3)
                                html = html & " " & BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 3), page.module.module_pages.First(Function(f) f.page_type_id = 3).name & ": " & row(page.module.alias).ToString() & "(ID: " & row("id").ToString() & ")", "Show_" & row("id").ToString() & "_" & Id, Form, Session, "Show_" & row("id").ToString() & "_" & Id, return_url, "", "ph-binoculars  ml-2", "btn-light", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol, True)

                            End Try
                            Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, False, action, True, True, sizeCol, modalSize)

                            Catch ex As Exception

                            End Try

                            html = html & ""
                            'If Not operationLink Is Nothing Then
                            '    html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                            'End If

                            'If Not page.module.url Is Nothing And page.module.url <> "" Then
                            '    html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                            'End If

                            'If go_to_edit Then

                            '    If page.type = "STANDARD" Then
                            '        html = html & "<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                            '        Try
                            '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
                            '        Catch ex As Exception
                            '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                            '        End Try

                            '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            '    ElseIf page.type = "MODAL" Then
                            '        Try
                            '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
                            '        Catch ex As Exception
                            '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

                            '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                            '        End Try
                            '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            '    End If



                            'Else
                            '    Try
                            '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            '        html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


                            '    Catch ex As Exception
                            '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            '        html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                            '    End Try
                            '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            '    'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            'End If



                            If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                                For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                    ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                    Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                    If Not condition Is Nothing And condition <> "" Then
                                        'condition = condition.Replace("'", "")
                                        If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                            html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)
                                        End If
                                    Else
                                        html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True, True, True, True, modalSize, sizeCol)
                                    End If

                                Next

                            End If

                            html = html & "</td>"
                        Else
                            html = html & "<td>"
                            html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i>&nbsp; Edit</a> "
                            html = html & " " & BuilderHelper.ModalFormAjaxHtml(editPage, editPage.name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False, False, False, True, True, True, modalSize, sizeCol)

                            html = html & "</td>"
                        End If



                    End If
                    For Each i In items

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If




                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then

                            If row.Table.Columns(i.module_items.database_column).DataType.Name = "System.Date" Or row.Table.Columns(i.module_items.database_column).DataType.Name = "Date" Then
                                value = Date.Parse(v.ToString).ToString("dd MMM yyyy")
                            ElseIf row.Table.Columns(i.module_items.database_column).DataType.Name = "System.DateTime" Or row.Table.Columns(i.module_items.database_column).DataType.Name = "DateTime" Then
                                value = Date.Parse(v.ToString).ToString("dd MMM yyyy HH:mm")

                                If value.EndsWith("00:00") Then
                                    value = Date.Parse(v.ToString).ToString("dd MMM yyyy")
                                End If
                            Else
                                value = v.ToString
                            End If

                        End If



                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
                                    hide = True
                                End If
                            Next
                        End If
                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
                        If hide = False Then
                            html = html & "<td>"
                            html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url, dataStore)
                            html = html & "</td>"
                        End If



                    Next


                    html = html & "</tr>"
                Next row
            End If

            html = html & "</tbody>"
            html = html & "</table>"
            html = html & "</div>"

            html = html & "<div class='galactic-simple-grid' data-galactic-grid-view='true' style='display:none;'>"
            If Not data Is Nothing Then
                For Each row As DataRow In data.Rows
                    Dim cardTitle As String = page.module.name
                    If page.module.alias <> "" Then
                        Try
                            If Not IsDBNull(row(page.module.alias)) Then
                                cardTitle = row(page.module.alias).ToString()
                            End If
                        Catch ex As Exception

                        End Try
                    End If

                    html = html & "<article class='galactic-simple-grid-card' role='button' tabindex='0' aria-label='Maximise " & HttpUtility.HtmlAttributeEncode(cardTitle) & "'>"
                    html = html & "<button type='button' class='btn btn-sm btn-light galactic-simple-grid-close' data-galactic-grid-close aria-label='Restore card'><i class='ph-x'></i></button>"
                    html = html & "<div class='galactic-simple-grid-card-top'>"
                    html = html & "<div class='galactic-simple-grid-icon'><i class='" & page.module.icon & "'></i></div>"
                    html = html & "<div class='galactic-simple-grid-title'>"
                    html = html & "<div class='galactic-simple-grid-eyebrow'>" & page.module.name & "</div>"
                    html = html & "<h6>" & HttpUtility.HtmlEncode(cardTitle) & "</h6>"
                    html = html & "</div>"
                    If showAction Then
                        html = html & "<div class='dropdown'>"
                        html = html & "<a href='#' class='btn btn-sm btn-light galactic-simple-grid-menu' data-bs-toggle='dropdown' data-bs-auto-close='outside' role='button' aria-expanded='false'><i class='icon-menu5'></i></a>"
                        html = html & "<div class='dropdown-menu dropdown-menu-end'>"
                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='/" & page.module.url.Replace("[id]", row("id").ToString) & "' class='dropdown-item'><i class='ph-diamonds-four ml-2'></i>&nbsp; View Record</a>"
                        Else
                            html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "' class='dropdown-item'><i class='ph-diamonds-four ml-2'></i>&nbsp; View Record</a>"
                        End If
                        html = html & "<a href='#' data-bs-target='#Show_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'><i class='ph-binoculars ml-2'></i>&nbsp; Show</a>"
                        html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'><i class='icon-pencil ml-2'></i>&nbsp; Edit</a>"
                        Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                            html = html & "<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'><i class='icon-copy ml-2'></i>&nbsp; Copy</a>"
                        Catch ex As Exception

                        End Try
                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                            html = html & "<div class='dropdown-divider'></div>"
                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                                Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                If Not condition Is Nothing And condition <> "" Then
                                    If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                        html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'><i class='" & mp.icon & " ml-2'></i>&nbsp; " & mp.name & "</a>"
                                    End If
                                Else
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'><i class='" & mp.icon & " ml-2'></i>&nbsp; " & mp.name & "</a>"
                                End If
                            Next
                        End If
                        html = html & "<div class='dropdown-divider'></div>"
                        html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & " class='dropdown-item text-danger' href='#'><i class='icon-bin ml-2'></i>&nbsp; Delete</a>"
                        html = html & "</div>"
                        html = html & "</div>"
                    End If
                    html = html & "</div>"
                    html = html & "<div class='galactic-simple-grid-fields'>"

                    For Each i In items
                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    hide = True
                                End If
                            Next
                        End If
                        If hide = False Then
                            Dim dataStore As New List(Of DataCollection)
                            Dim value = ""
                            Dim v = row(i.module_items.database_column)
                            If Not IsDBNull(v) Then
                                If row.Table.Columns(i.module_items.database_column).DataType.Name = "System.Date" Or row.Table.Columns(i.module_items.database_column).DataType.Name = "Date" Then
                                    value = Date.Parse(v.ToString).ToString("dd MMM yyyy")
                                ElseIf row.Table.Columns(i.module_items.database_column).DataType.Name = "System.DateTime" Or row.Table.Columns(i.module_items.database_column).DataType.Name = "DateTime" Then
                                    value = Date.Parse(v.ToString).ToString("dd MMM yyyy HH:mm")
                                    If value.EndsWith("00:00") Then
                                        value = Date.Parse(v.ToString).ToString("dd MMM yyyy")
                                    End If
                                Else
                                    value = v.ToString
                                End If
                            End If
                            html = html & "<div class='galactic-simple-grid-field'>"
                            html = html & "<span>" & HttpUtility.HtmlEncode(i.module_items.name) & "</span>"
                            If i.control_types.name = "IMAGE" Then
                                If value IsNot Nothing AndAlso value <> "" AndAlso value <> "0" Then
                                    html = html & "<strong class='galactic-simple-grid-image'><img src='/Action/Download/?id=" & HttpUtility.UrlEncode(value) & "' alt='" & HttpUtility.HtmlAttributeEncode(i.module_items.name) & "' /></strong>"
                                Else
                                    html = html & "<strong></strong>"
                                End If
                            Else
                                html = html & "<strong>" & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url, dataStore) & "</strong>"
                            End If
                            html = html & "</div>"
                        End If
                    Next

                    html = html & "</div>"
                    html = html & "</article>"
                Next row
            End If
            html = html & "</div>"
            html = html & "</div>"
            html = html & "<style>.galactic-simple-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:1rem;margin-top:.75rem;overflow:visible;padding:.25rem .25rem 1rem}.galactic-simple-grid-card{position:relative;overflow:hidden;aspect-ratio:1/1;min-width:0;border:1px solid rgba(15,23,42,.08);border-radius:8px;background:linear-gradient(180deg,#fff 0%,#f8fafc 100%);box-shadow:0 12px 28px rgba(15,23,42,.08);padding:1rem;transition:transform .18s ease,box-shadow .18s ease,border-color .18s ease;cursor:pointer}.galactic-simple-grid-card:hover{transform:translateY(-2px);box-shadow:0 18px 42px rgba(15,23,42,.14);border-color:rgba(59,130,246,.28)}.galactic-simple-grid-card:before{content:'';position:absolute;inset:0 0 auto 0;height:4px;background:linear-gradient(90deg,#0ea5e9,#22c55e,#f59e0b)}.galactic-simple-grid-card.is-maximised{position:fixed;inset:1rem;z-index:1090;aspect-ratio:auto;min-width:0;width:auto;height:auto;overflow:auto;border-color:rgba(59,130,246,.34);box-shadow:0 30px 90px rgba(15,23,42,.35);transform:none}.galactic-simple-grid-card.is-maximised:after{content:'';position:fixed;inset:0;z-index:-1;background:rgba(15,23,42,.56)}.galactic-simple-grid-close{display:none;position:absolute;top:.75rem;right:.75rem;z-index:2;border-radius:8px}.galactic-simple-grid-card.is-maximised .galactic-simple-grid-close{display:inline-flex}.galactic-simple-grid-card-top{display:flex;align-items:flex-start;gap:.6rem;margin-bottom:1rem;padding-right:2.25rem}.galactic-simple-grid-icon{order:1;width:42px;height:42px;border-radius:8px;display:flex;align-items:center;justify-content:center;background:#eef6ff;color:#0f6cbd;font-size:1.1rem;flex:0 0 auto}.galactic-simple-grid-card-top>.dropdown{order:2;flex:0 0 auto}.galactic-simple-grid-title{order:3;min-width:0;flex:1 1 auto}.galactic-simple-grid-eyebrow{font-size:.68rem;text-transform:uppercase;color:#64748b;font-weight:700;letter-spacing:0}.galactic-simple-grid-title h6{margin:.15rem 0 0;font-weight:700;color:#0f172a;line-height:1.25;overflow-wrap:anywhere}.galactic-simple-grid-menu{border-radius:8px}.galactic-simple-grid-fields{display:grid;grid-template-columns:1fr;gap:.55rem;max-height:calc(100% - 4.25rem);overflow:auto;padding-right:.15rem}.galactic-simple-grid-card.is-maximised .galactic-simple-grid-fields{grid-template-columns:repeat(3,minmax(0,1fr));max-height:none;overflow:visible}.galactic-simple-grid-field{border:1px solid rgba(148,163,184,.22);border-radius:8px;background:rgba(255,255,255,.78);padding:.65rem;min-width:0}.galactic-simple-grid-field span{display:block;font-size:.68rem;text-transform:uppercase;color:#64748b;font-weight:700;margin-bottom:.25rem;letter-spacing:0}.galactic-simple-grid-field strong{display:block;color:#1e293b;font-weight:600;line-height:1.25;overflow-wrap:anywhere}.galactic-simple-grid-image img{display:block;width:72px;height:72px;max-width:100%;object-fit:cover;border-radius:8px;border:1px solid rgba(148,163,184,.35);background:#fff}.galactic-simple-grid-card.is-maximised .galactic-simple-grid-image img{width:120px;height:120px}.galactic-simple-grid-field a{font-weight:600}.galactic-dynamic-view .modal{z-index:1125}.galactic-dynamic-view .modal-backdrop,.modal-backdrop.galactic-dynamic-view-backdrop{z-index:1115}@media (max-width:1199.98px){.galactic-simple-grid{grid-template-columns:repeat(3,minmax(0,1fr))}}@media (max-width:767.98px){.galactic-simple-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.galactic-simple-grid-card.is-maximised{inset:.5rem}.galactic-simple-grid-card.is-maximised .galactic-simple-grid-fields{grid-template-columns:1fr}}@media (max-width:575.98px){.galactic-simple-grid{grid-template-columns:1fr}}</style>"
            html = html & "<script>(function(){window.GalacticDynamicView=window.GalacticDynamicView||{init:function(root){root=root||document;root.querySelectorAll('.galactic-dynamic-view').forEach(function(view){if(view.dataset.dynamicReady)return;view.dataset.dynamicReady='1';var table=view.querySelector('[data-galactic-table-view]');var grid=view.querySelector('[data-galactic-grid-view]');var buttons=view.querySelectorAll('[data-galactic-view-mode]');function closeCards(){view.querySelectorAll('.galactic-simple-grid-card.is-maximised').forEach(function(card){card.classList.remove('is-maximised');});document.body.classList.remove('overflow-hidden');}function liftModals(){setTimeout(function(){document.querySelectorAll('.modal.show').forEach(function(modal,i){modal.style.zIndex=String(1125+(i*20));});document.querySelectorAll('.modal-backdrop').forEach(function(backdrop,i){backdrop.classList.add('galactic-dynamic-view-backdrop');backdrop.style.zIndex=String(1115+(i*20));});},0);}function setMode(mode){view.dataset.view=mode;if(table)table.style.display=mode==='table'?'block':'none';if(grid)grid.style.display=mode==='grid'?'grid':'none';if(mode!=='grid')closeCards();buttons.forEach(function(btn){var active=btn.dataset.galacticViewMode===mode;btn.classList.toggle('active',active);btn.classList.toggle('btn-primary',active);btn.classList.toggle('btn-light',!active);btn.setAttribute('aria-pressed',active?'true':'false');});}buttons.forEach(function(btn){btn.addEventListener('click',function(){setMode(btn.dataset.galacticViewMode||'table');});});view.addEventListener('show.bs.modal',function(e){if(e.target&&e.target.classList&&e.target.classList.contains('modal')){e.target.style.zIndex='1125';liftModals();}});view.addEventListener('shown.bs.modal',liftModals);view.querySelectorAll('.galactic-simple-grid-card').forEach(function(card){card.addEventListener('click',function(e){if(e.target.closest('a,button,.dropdown-menu,.modal'))return;closeCards();card.classList.add('is-maximised');document.body.classList.add('overflow-hidden');});card.addEventListener('keydown',function(e){if(e.key==='Enter'||e.key===' '){e.preventDefault();closeCards();card.classList.add('is-maximised');document.body.classList.add('overflow-hidden');}});var close=card.querySelector('[data-galactic-grid-close]');if(close)close.addEventListener('click',function(e){e.preventDefault();e.stopPropagation();card.classList.remove('is-maximised');document.body.classList.remove('overflow-hidden');});});document.addEventListener('keydown',function(e){if(e.key==='Escape')closeCards();});setMode(view.dataset.view||'table');});}};GalacticDynamicView.init(document);})();</script>"

            If showCard Then
                html = html & "</div>"
            End If

            If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                html = html & "<div id='EditDesigner-" & Id & "' class='modal fade'>
 <div class='modal-dialog modal-full'>
  <div class='modal-content'>
   <div class='modal-header'>
    <h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form:" & page.name & "</h5>
    <button type='button' class='close' data-bs-dismiss='modal'>&times;</button>
   </div>
   <div class='modal-body' id='Design-Container-" & page.id.ToString() & "'>
    <h2>Loading, Please wait...</h2>
   </div>
   <div class='modal-footer'></div>
  </div>
 </div>
</div>"

            End If
        End If

        If page.layout = "CARDS" Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            html = html & "<p><button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button><br/></p>"
            html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
            html = html & "<div class='modal-dialog  modal-lg' role='document'>"
            html = html & "<div class='modal-content'>"
            html = html & "<div class='modal-header'>"
            html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
            html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
            html = html & "</div>"
            html = html & "<div class='modal-body'>"
            Try
                html = html & BSAB_RegulatGen.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id.ToString(), return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

            Catch ex As Exception

            End Try
            html = html & "</div>"
            html = html & "<div class='modal-footer'>"
            html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"

            html = html & "<div class='row' >"



            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows

                    'Dim al As String = page.module.name
                    'If page.module.alias <> "" Then
                    '    Try
                    '        If Not IsDBNull(row(page.module.alias)) Then
                    '            al = DatabaseHelp.GetAliasValue(page.module, row, i)
                    '        End If
                    '    Catch ex As Exception

                    '    End Try


                    'End If



                    html = html & "<div class='col-md-4'>"
                    html = html & "<div class='card' style='padding-top: 20px;'>"
                    html = html & "<div class='card-header border-purple header-elements-inline'>"
                    Try
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & row(page.module.alias) & "</h6>"
                    Catch ex As Exception
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>"
                    End Try


                    html = html & "<div class='header-elements'><div class='list-icons'>"
                    ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                    ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                    'html = html & html

                    If showAction Then
                        If Not operationLink Is Nothing Then
                            html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If go_to_edit Then

                            If page.type = "STANDARD" Then
                                html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='btn btn-primary  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                                End Try

                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            ElseIf page.type = "MODAL" Then
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                                End Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            End If



                        Else
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                html = html & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                html = html & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            End Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                        End If


                        html = html & BuilderHelper.DeleteButton("", page.module_id.ToString(), row("id").ToString(), return_url)
                        'html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
                        'Try
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        html = html & BuilderHelper.Form(edit_page, row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                        '    Catch ex As Exception
                        '        html = html & BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                        '    End Try



                        'Catch ex As Exception

                        'End Try
                        'html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"



                        For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                            ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                            Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                            If Not condition Is Nothing And condition <> "" Then
                                condition = condition.Replace("'", "")
                                If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                    html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                                End If
                            Else
                                html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                            End If

                        Next

                    End If
                    If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then
                        If Not Session(page.module.id.ToString() & "SearchWhere") Is Nothing And Session(page.module.id.ToString() & "SearchWhere") <> "" Then
                            html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



                        End If
                    End If

                    html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
                    End If

                    html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
                    html = html & "</div></div></div>"
                    html = html & "<div class='card-body'>"
                    html = html & BuilderHelper.Form2html(page.module.module_pages.First(Function(f) f.page_type_id = 3), row("id").ToString(), return_url, Form, Session, row, hiddens, Nothing, False, Nothing, Nothing, False, False, action, "", True, False, False)
                    html = html & "<div id='TableCard-" & Id & "'>"
                    html = html & "</div>"
                    html = html & "</div>"
                    html = html & "</div>"
                    html = html & "</div>"
                Next row

            End If

            html = html & "</div>"

        End If


        Return html
    End Function

    Public Shared Function ShowTableRecordhtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True, Optional IsReadOnly As Boolean = False, Optional autoCols As Boolean = False) As String
        Dim html As String = ""





        If page.layout = "TABLE" Then
            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name <> "IMAGE" Or f.control_types.name = "FILE-UPLOAD" Or f.control_types.name = "LONG-TEXT")).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            If showRowsOnly = False Then
                Dim data_id = ""
                html = html & "<div  class='card'>"
                html = html & "<div class='card-header border-purple card-header border-purple   d-flex justify-content-between'>"

                html = html & "<div class='header-elements'><div class='list-icons'>"

                html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i>&nbsp; Add " & page.module.name & " </button>&nbsp;"



                html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
                html = html & "<div class='modal-dialog  modal-lg' role='document'>"
                html = html & "<div class='modal-content'>"
                html = html & "<div class='modal-header'>"
                html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
                html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
                html = html & "</div>"
                html = html & "<div class='modal-body'>"
                Try
                    html = html & BSAB_RegulatGen.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id.ToString(), return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

                Catch ex As Exception

                End Try
                html = html & "</div>"
                html = html & "<div class='modal-footer'>"
                html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"
                html = html & "</div>"




                'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                Controls.FilterModalHtml(page.module, Session, Form, page.id.ToString, html, return_url, filter)
                html = html & "&nbsp;"
                If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then

                    If Session(page.module.id.ToString() & "SearchWhere") <> "" Then
                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-danger' ><i class='icon-filter3 '></i>&nbsp; Clear Filter</a>"

                    End If



                End If

                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                        html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
                        html = html & "<a onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-TableRecord-" & Id & "'  href='#' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer'></i>&nbsp; Design</a>"
                    End If
                End If





                html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

                html = html & "</div></div></div>"
                html = html & "<div class='card-body' >"
                html = html & "<div class='table-responsive' >"
                If autoPage Then
                    html = html & " <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-basic' style=' white-space: word-wrap: break-word;' cellspacing='0'>"
                Else
                    If tableCSS Is Nothing Then

                        html = html & " <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-basic'>"
                    Else
                        html = html & " <table id=''  class='" & tableCSS & "'>"
                    End If

                End If

                html = html & "<thead><tr>"

                If showAction Then
                    html = html & "<th></th>"
                    'html = html & "<th>Actions</th>"
                End If


                'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                '        html = html & "<th></th>"
                '    Next

                'End If

                For Each i In items
                    If Not hiddens Is Nothing Then
                        Dim hide = False
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                hide = True
                            End If
                        Next
                        If hide = False Then
                            Dim widht As String = "style='"
                            If Not i.width Is Nothing And i.width > 0 Then
                                widht = "width:" & i.width & "%;"
                            End If
                            widht = widht & "'"
                            html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
                        End If
                    Else
                        Dim widht As String = "style='"
                        If Not i.width Is Nothing And i.width > 0 Then
                            widht = "width:" & i.width & "%;"
                        End If
                        widht = widht & "'"



                        html = html & "<th " & widht & ">" & i.module_items.name & "</th>"

                    End If

                Next
                html = html & "</tr></thead>"
                html = html & "<tbody id='card-table-body'>"
            Else

            End If

            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows




                    html = html & "<tr>"
                    Dim al As String = page.module.name
                    If page.module.alias <> "" Then
                        Try
                            If Not IsDBNull(row(page.module.alias)) Then
                                al = row(page.module.alias)
                            End If
                        Catch ex As Exception

                        End Try


                    End If
                    If showAction Then
                        html = html & "<td>"


                        html = html & "<div class='list-icons'>"
                        html = html & "<div class='dropdown'>"
                        html = html & "<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown' data-bs-auto-close='outside' role='button' aria-expanded='false'><i class='icon-menu5'></i></a>"




                        html = html & "<div class='dropdown-menu dropdown-menu-left'>"





                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='/" & page.module.url.Replace("[id]", row("id").ToString) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "
                        Else
                            html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "

                        End If

                        html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i>&nbsp; Edit</a> "

                        Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                            html = html & "<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i>&nbsp; Copy</a> "
                        Catch ex As Exception

                        End Try

                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                            html = html & "<div class='dropdown-divider'></div>"
                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                        html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

                                    End If
                                Else
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
                                End If
                            Next

                        End If


                        html = html & "<div class='dropdown-divider'></div>"
                        html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
                        html = html & "</div>"
                        html = html & "</div>"
                        html = html & "</div>"
                        html = html & ""

                        Try
                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            html = html & " " & BuilderHelper.ModalFormAjaxHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False)
                        Catch ex As Exception
                            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            html = html & " " & BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False)

                        End Try





                        Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, action)

                        Catch ex As Exception

                        End Try

                        html = html & ""
                        'If Not operationLink Is Nothing Then
                        '    html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If Not page.module.url Is Nothing And page.module.url <> "" Then
                        '    html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If go_to_edit Then

                        '    If page.type = "STANDARD" Then
                        '        html = html & "<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try

                        '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    ElseIf page.type = "MODAL" Then
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

                        '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try
                        '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    End If



                        'Else
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


                        '    Catch ex As Exception
                        '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '        html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '    End Try
                        '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '    'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        'End If



                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                        html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
                                    End If
                                Else
                                    html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
                                End If

                            Next

                        End If

                        html = html & "</td>"


                    End If
                    For Each i In items

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If




                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then
                            value = v.ToString
                        End If



                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
                                    hide = True
                                End If
                            Next
                        End If
                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
                        If hide = False Then
                            html = html & "<td>"
                            html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url, dataStore)
                            html = html & "</td>"
                        End If



                    Next


                    html = html & "</tr>"
                Next row
            End If

            If showRowsOnly = False Then

                html = html & "</tbody>"
                html = html & "</table>"
            End If
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"


            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                If BSAB_RegulatGen.Helper.IsAdmin(Session) Then
                    html = html & "<div id='EditDesigner-TableRecord-" & Id & "' class='modal fade'>" & vbCrLf
                    html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
                    html = html & "<div class='modal-content '>" & vbCrLf
                    html = html & "<div class='modal-header'>" & vbCrLf
                    html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
                    html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>&times;</button>" & vbCrLf
                    html = html & "</div>" & vbCrLf

                    html = html & "<div class='modal-body' id='Design-Container-" & page.id.ToString() & "'>" & vbCrLf


                    html = html & "<h2>Loading, Please wait...</h2>" & vbCrLf


                    html = html & "</div>" & vbCrLf


                    html = html & "<div class='modal-footer'>" & vbCrLf


                    html = html & "</div>" & vbCrLf

                    html = html & "</div>" & vbCrLf
                    html = html & "</div>" & vbCrLf
                    html = html & "</div>" & vbCrLf
                End If
            End If

        End If

        If page.layout = "CARDS" Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            html = html & "<p><button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id.ToString() & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button><br/></p>"
            html = html & "<div id='modal_add_module_" & page.id.ToString() & "' class='modal modal-blur fade'>"
            html = html & "<div class='modal-dialog  modal-lg' role='document'>"
            html = html & "<div class='modal-content'>"
            html = html & "<div class='modal-header'>"
            html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
            html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
            html = html & "</div>"
            html = html & "<div class='modal-body'>"
            Try
                html = html & BSAB_RegulatGen.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id.ToString(), return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

            Catch ex As Exception

            End Try
            html = html & "</div>"
            html = html & "<div class='modal-footer'>"
            html = html & "<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"

            html = html & "<div class='row' >"



            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows

                    'Dim al As String = page.module.name
                    'If page.module.alias <> "" Then
                    '    Try
                    '        If Not IsDBNull(row(page.module.alias)) Then
                    '            al = DatabaseHelp.GetAliasValue(page.module, row, i)
                    '        End If
                    '    Catch ex As Exception

                    '    End Try


                    'End If



                    html = html & "<div class='col-md-4'>"
                    html = html & "<div class='card' style='padding-top: 20px;'>"
                    html = html & "<div class='card-header border-purple header-elements-inline'>"
                    Try
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & row(page.module.alias) & "</h6>"
                    Catch ex As Exception
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>"
                    End Try


                    html = html & "<div class='header-elements'><div class='list-icons'>"
                    ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                    ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                    'html = html & html

                    If showAction Then
                        If Not operationLink Is Nothing Then
                            html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If go_to_edit Then

                            If page.type = "STANDARD" Then
                                html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='btn btn-primary  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                                End Try

                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            ElseIf page.type = "MODAL" Then
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                                End Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            End If



                        Else
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                html = html & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                html = html & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                            End Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn btn-primary  btn-xs", row, Nothing, Nothing, True, False, True, True, action)

                        End If


                        html = html & BuilderHelper.DeleteButton("", page.module_id.ToString(), row("id").ToString(), return_url)
                        'html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
                        'Try
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        html = html & BuilderHelper.Form(edit_page, row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                        '    Catch ex As Exception
                        '        html = html & BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                        '    End Try



                        'Catch ex As Exception

                        'End Try
                        'html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"



                        For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                            ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                            Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                            If Not condition Is Nothing And condition <> "" Then
                                condition = condition.Replace("'", "")
                                If BuilderHelper.EvaluateSQL(condition, mp.module, Session) Then
                                    html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                                End If
                            Else
                                html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                            End If

                        Next

                    End If
                    If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then
                        If Not Session(page.module.id.ToString() & "SearchWhere") Is Nothing And Session(page.module.id.ToString() & "SearchWhere") <> "" Then
                            html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



                        End If
                    End If

                    html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
                    End If

                    html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
                    html = html & "</div></div></div>"
                    html = html & "<div class='card-body'>"
                    html = html & BuilderHelper.Form2html(page.module.module_pages.First(Function(f) f.page_type_id = 3), row("id").ToString(), return_url, Form, Session, row, hiddens, Nothing, False, Nothing, Nothing, False, False, action, "", True, False, False)
                    html = html & "<div id='TableCard-" & Id & "'>"
                    html = html & "</div>"
                    html = html & "</div>"
                    html = html & "</div>"
                    html = html & "</div>"
                Next row

            End If

            html = html & "</div>"

        End If


        Return html
    End Function


    'Public Shared Function ShowTablehtmlSearch(ByVal page As module_pages, ByVal menu As system_menus, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True) As String
    '    Dim html As String = ""





    '    If page.layout = "TABLE" Or isTable Then
    '        Dim items As New List(Of module_page_items)
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show = True And (f.control_types.name <> "FILE-UPLOAD" Or f.control_types.name <> "LONG-TEXT")).OrderBy(Function(f) f.row)
    '            items.Add(i)
    '        Next
    '        Dim drows As DataTable = Nothing
    '        Dim drowCount = 0

    '        If showRowsOnly = False Then
    '            Dim data_id = ""





    '            'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
    '            ''Controls.FilterModalHtml(page.module, Session, Form, page.id.ToString, html, return_url, filter)
    '            ''html = html & html
    '            If Session.ContainsKey("CURRENT_USER_ROLES") Then
    '                If BSAB_RegulatGen.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
    '                    html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer3'></i>&nbsp; Build</a> "
    '                    html = html & "<a onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-Table-" & Id & "'  href='#' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer'></i>&nbsp; Design</a>"
    '                End If
    '            End If

    '            html = html & "<div class='table-responsive' >"
    '            If autoPage Then
    '                html = html & " <table id=''  class='table nowrap' style=' white-space: word-wrap: break-word;' cellspacing='0'>"
    '            Else
    '                If tableCSS Is Nothing Then

    '                    html = html & " <table id=''  class='table'>"
    '                Else
    '                    html = html & " <table id=''  class='" & tableCSS & "'>"
    '                End If

    '            End If

    '            html = html & "<thead><tr>"

    '            If showAction Then

    '                If Not menu Is Nothing Then
    '                    If Not menu.search_redirect_url Is Nothing Then
    '                        If menu.search_redirect_url <> "" Then
    '                            html = html & "<th></th>"
    '                        End If
    '                    End If
    '                End If



    '                html = html & "<th></th>"
    '                'html = html & "<th>Actions</th>"
    '            End If


    '            'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

    '            '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
    '            '        html = html & "<th></th>"
    '            '    Next

    '            'End If

    '            For Each i In items
    '                If Not hiddens Is Nothing Then
    '                    Dim hide = False
    '                    For Each h In hiddens
    '                        If h.Name = i.module_items.database_column Then
    '                            hide = True
    '                        End If
    '                    Next
    '                    If hide = False Then
    '                        Dim widht As String = "style='"
    '                        If Not i.width Is Nothing And i.width > 0 Then
    '                            widht = "width:" & i.width & "%;"
    '                        End If
    '                        widht = widht & "'"
    '                        html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
    '                    End If
    '                Else
    '                    Dim widht As String = "style='"
    '                    If Not i.width Is Nothing And i.width > 0 Then
    '                        widht = "width:" & i.width & "%;"
    '                    End If
    '                    widht = widht & "'"



    '                    html = html & "<th " & widht & ">" & i.module_items.name & "</th>"

    '                End If

    '            Next
    '            html = html & "</tr></thead>"
    '            html = html & "<tbody id='card-table-body'>"
    '        Else

    '        End If

    '        If Not data Is Nothing Then

    '            For Each row As DataRow In data.Rows




    '                html = html & "<tr>"
    '                Dim al As String = page.module.name
    '                If page.module.alias <> "" Then
    '                    Try
    '                        If Not IsDBNull(row(page.module.alias)) Then
    '                            al = row(page.module.alias)
    '                        End If
    '                    Catch ex As Exception

    '                    End Try


    '                End If
    '                If Not menu Is Nothing Then
    '                    If Not menu.search_redirect_url Is Nothing Then
    '                        If menu.search_redirect_url <> "" Then
    '                            html = html & "<td><a class='btn btn-primary btn-sm btn-xs' href='" & Helper.ParseQueryHtml(menu.search_redirect_url, Session, Form, row) & "'>Select </a></td>"
    '                        End If
    '                    End If
    '                End If
    '                If showAction Then
    '                    html = html & "<td>"


    '                    html = html & "<div class='list-icons'>"
    '                    html = html & "<div class='dropdown'>"
    '                    html = html & "<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown' data-bs-auto-close='outside' role='button' aria-expanded='false'><i class='icon-menu5'></i></a>"




    '                    html = html & "<div class='dropdown-menu dropdown-menu-left'>"





    '                    If Not page.module.url Is Nothing And page.module.url <> "" Then
    '                        html = html & "<a href='/" & page.module.url.Replace("[id]", row("id").ToString) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "
    '                    Else
    '                        html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i>&nbsp; View Record</a> "

    '                    End If

    '                    html = html & "<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i>&nbsp; Edit</a> "

    '                    Try
    '                        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
    '                        html = html & "<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i>&nbsp; Copy</a> "
    '                    Catch ex As Exception

    '                    End Try

    '                    If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
    '                        html = html & "<div class='dropdown-divider'></div>"
    '                        For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")



    '                            If BSAB_RegulatGen.Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecuteCondition(ParseQueryHtml(mp.module, row, mp.condition, Session, Form)) Then
    '                                html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

    '                            Else
    '                                html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
    '                            End If
    '                        Next

    '                    End If


    '                    html = html & "<div class='dropdown-divider'></div>"
    '                    html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id.ToString() & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
    '                    html = html & "</div>"
    '                    html = html & "</div>"
    '                    html = html & "</div>"
    '                    html = html & ""

    '                    Try
    '                        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                        html = html & " " & BuilderHelper.ModalFormAjaxHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False)
    '                    Catch ex As Exception
    '                        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
    '                        html = html & " " & BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, Form, Session, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False)

    '                    End Try





    '                    Try
    '                        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
    '                        html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, action)

    '                    Catch ex As Exception

    '                    End Try

    '                    html = html & ""
    '                    'If Not operationLink Is Nothing Then
    '                    '    html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
    '                    'End If

    '                    'If Not page.module.url Is Nothing And page.module.url <> "" Then
    '                    '    html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
    '                    'End If

    '                    'If go_to_edit Then

    '                    '    If page.type = "STANDARD" Then
    '                    '        html = html & "<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
    '                    '        Try
    '                    '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                    '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
    '                    '        Catch ex As Exception
    '                    '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
    '                    '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

    '                    '        End Try

    '                    '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

    '                    '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

    '                    '    ElseIf page.type = "MODAL" Then
    '                    '        Try
    '                    '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                    '            html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
    '                    '        Catch ex As Exception
    '                    '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

    '                    '            html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

    '                    '        End Try
    '                    '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

    '                    '        'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

    '                    '    End If



    '                    'Else
    '                    '    Try
    '                    '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                    '        html = html & " " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


    '                    '    Catch ex As Exception
    '                    '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
    '                    '        html = html & " " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

    '                    '    End Try
    '                    '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

    '                    '    'html = html & BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

    '                    'End If



    '                    If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

    '                        For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

    '                            If BSAB_RegulatGen.Helper.IsInRole(Session, mp) And BSAB_RegulatGen.Helper.ExecuteCondition(ParseQueryHtml(mp.module, row, mp.condition, Session, Form)) Then

    '                                html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)

    '                            Else
    '                                html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString() & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
    '                            End If

    '                        Next

    '                    End If

    '                    html = html & "</td>"


    '                End If
    '                For Each i In items

    '                    ''GET ALL RELATED
    '                    Dim dataStore As New List(Of DataCollection)
    '                    If style Then

    '                    End If




    '                    Dim value = ""
    '                    Dim v = row(i.module_items.database_column)
    '                    If Not IsDBNull(v) Then
    '                        value = v.ToString
    '                    End If



    '                    Dim hide As Boolean = False
    '                    If Not hiddens Is Nothing Then
    '                        For Each h In hiddens
    '                            If h.Name = i.module_items.database_column Then
    '                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
    '                                hide = True
    '                            End If
    '                        Next
    '                    End If
    '                    Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
    '                    If hide = False Then
    '                        html = html & "<td>"
    '                        html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url, dataStore)
    '                        html = html & "</td>"
    '                    End If



    '                Next


    '                html = html & "</tr>"
    '            Next row
    '        End If

    '        If showRowsOnly = False Then

    '            html = html & "</tbody>"
    '            html = html & "</table>"
    '        End If
    '        html = html & "</div>"


    '        If Session.ContainsKey("CURRENT_USER_ROLES") Then
    '            If BSAB_RegulatGen.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
    '                html = html & "<div id='EditDesigner-Table-" & Id & "' class='modal fade'>" & vbCrLf
    '                html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
    '                html = html & "<div class='modal-content '>" & vbCrLf
    '                html = html & "<div class='modal-header'>" & vbCrLf
    '                html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
    '                html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>&times;</button>" & vbCrLf
    '                html = html & "</div>" & vbCrLf

    '                html = html & "<div class='modal-body' id='Design-Container-" & page.id.ToString() & "'>" & vbCrLf


    '                html = html & "<h2>Loading, Please wait...</h2>" & vbCrLf


    '                html = html & "</div>" & vbCrLf


    '                html = html & "<div class='modal-footer'>" & vbCrLf


    '                html = html & "</div>" & vbCrLf

    '                html = html & "</div>" & vbCrLf
    '                html = html & "</div>" & vbCrLf
    '                html = html & "</div>" & vbCrLf
    '            End If
    '        End If

    '    End If

    '    If page.layout = "CARDS" And isTable = False Then

    '        page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


    '        Dim items As New List(Of module_page_items)
    '        For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
    '            items.Add(i)
    '        Next
    '        Dim drows As DataTable = Nothing
    '        Dim drowCount = 0

    '        html = html & "<div class='row' >"



    '        If Not data Is Nothing Then

    '            For Each row As DataRow In data.Rows

    '                'Dim al As String = page.module.name
    '                'If page.module.alias <> "" Then
    '                '    Try
    '                '        If Not IsDBNull(row(page.module.alias)) Then
    '                '            al = DatabaseHelp.GetAliasValue(page.module, row, i)
    '                '        End If
    '                '    Catch ex As Exception

    '                '    End Try


    '                'End If


    '                html = html & "<div class='col-md-3'>"
    '                html = html & "<div class='card' style='padding-top: 20px;'>"
    '                html = html & "<div class='card-header border-purple header-elements-inline'>"
    '                Try
    '                    html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & row("alias_value") & "</h6>"
    '                Catch ex As Exception
    '                    html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>"
    '                End Try


    '                html = html & "<div class='header-elements'><div class='list-icons'>"
    '                ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
    '                ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
    '                'html = html & html

    '                If showAction Then
    '                    If Not operationLink Is Nothing Then
    '                        html = html & "<a href='" & operationLink & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
    '                    End If

    '                    If Not page.module.url Is Nothing And page.module.url <> "" Then
    '                        html = html & "<a href='" & page.module.url & "?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
    '                    End If

    '                    If go_to_edit Then

    '                        If page.type = "STANDARD" Then
    '                            html = html & "<a href='Viewer.aspx?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "
    '                            Try
    '                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                                html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)
    '                            Catch ex As Exception
    '                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
    '                                html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

    '                            End Try

    '                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

    '                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

    '                        ElseIf page.type = "MODAL" Then
    '                            Try
    '                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                                html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)
    '                            Catch ex As Exception
    '                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
    '                                html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

    '                            End Try
    '                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

    '                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

    '                        End If



    '                    Else
    '                        Try
    '                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                            html = html & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)
    '                        Catch ex As Exception
    '                            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
    '                            html = html & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

    '                        End Try
    '                        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

    '                        html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

    '                    End If


    '                    html = html & BuilderHelper.DeleteButton("", page.module_id.ToString(), row("id"), return_url)
    '                    'html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
    '                    'Try
    '                    '    Try
    '                    '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                    '        html = html & BuilderHelper.Form(edit_page, row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
    '                    '    Catch ex As Exception
    '                    '        html = html & BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
    '                    '    End Try



    '                    'Catch ex As Exception

    '                    'End Try
    '                    'html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"



    '                    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
    '                        ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
    '                        Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
    '                        If Not condition Is Nothing And condition <> "" Then
    '                            condition = condition.Replace("'", "")
    '                            If BuilderHelper.EvaluateSQL(condition, mp.module) Then
    '                                html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
    '                            End If
    '                        Else
    '                            html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), Form, Session, "Action_" & row("id").ToString() & "_" & mp.id.ToString(), return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
    '                        End If

    '                    Next

    '                End If
    '                If Session.ContainsKey(page.module.id.ToString() & "SearchWhere") Then
    '                    If Not Session(page.module.id.ToString() & "SearchWhere") Is Nothing And Session(page.module.id.ToString() & "SearchWhere") <> "" Then
    '                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



    '                    End If
    '                End If

    '                html = html & "<a href='Viewer.aspx?module=" & page.module.id.ToString() & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "

    '                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
    '                    html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
    '                End If

    '                html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id.ToString() & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>"
    '                html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
    '                html = html & "</div></div></div>"
    '                html = html & "<div class='card-body'>"
    '                html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableCardFormAjax(this);'>"
    '                html = ""
    '                html = html & BuilderHelper.Hidden2("page_id", page.id.ToString())
    '                html = html & BuilderHelper.Hidden2("data_id", row("id"))
    '                html = html & BuilderHelper.Hidden2("prefix", page.id.ToString() & row("id"))
    '                html = html & BuilderHelper.Hidden2("return_url", return_url)

    '                html = html & html
    '                For Each i In items

    '                    ''GET ALL RELATED
    '                    Dim dataStore As New List(Of DataCollection)
    '                    If style Then

    '                    End If

    '                    If style Then
    '                        'Try
    '                        '    CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
    '                        'Catch ex As Exception

    '                        'End Try
    '                    End If





    '                    Dim value = ""
    '                    Dim v = row(i.module_items.database_column)
    '                    If Not IsDBNull(v) Then
    '                        value = v
    '                    End If



    '                    Dim hide As Boolean = False
    '                    If Not hiddens Is Nothing Then
    '                        For Each h In hiddens
    '                            If h.Name = i.module_items.database_column Then

    '                                hide = True
    '                            End If
    '                        Next
    '                    End If

    '                    If hide = False Then
    '                        html = html & "<div class='content-container'>"
    '                        'html = html & "<label class='label' style='font-size: 12px;color: #ccc;'>" & i.module_items.name & "</label><br/>"
    '                        'html = html & BuilderHelper.GetLabel(i, value, row, dataStore))
    '                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "



    '                        html = ""
    '                        If i.control_types.name = "SHORT-TEXT" Then
    '                            html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
    '                        ElseIf i.control_types.name = "COLOR-PICKER" Then
    '                            html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)

    '                        ElseIf i.control_types.name = "PASSWORD" Then
    '                            html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange)
    '                        ElseIf i.control_types.name = "LONG-TEXT" Then
    '                            html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange)
    '                        ElseIf i.control_types.name = "DROPDOWN" Then
    '                            html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
    '                        ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
    '                            html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
    '                        ElseIf i.control_types.name = "MODULE" Then
    '                            html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, row, True, onchange)
    '                        ElseIf i.control_types.name = "ENUMERATION" Then
    '                            html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
    '                        ElseIf i.control_types.name = "CHECKBOX" Then
    '                            html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange)
    '                        ElseIf i.control_types.name = "RADIO-GROUP" Then
    '                            html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "DATETIME" Then
    '                            html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
    '                        ElseIf i.control_types.name = "FILE-UPLOAD" Then
    '                            html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), row("id"), True, row, onchange)
    '                        ElseIf i.control_types.name = "IMAGE" Then
    '                            html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id.ToString(), row("id"), True)
    '                        ElseIf i.control_types.name = "DATE" Then
    '                            html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
    '                        ElseIf i.control_types.name = "WYSIWYG" Then
    '                            html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "DOCUMENT" Then

    '                            html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, row("id"), True, Nothing, Nothing)
    '                        ElseIf i.control_types.name = "HTML-CODE" Then
    '                            html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
    '                        Else
    '                            html = html & GetLabel(i, value, row, )

    '                        End If

    '                        html = html & html
    '                        html = html & "</div>"
    '                    End If

    '                    'If i.module_item_id Is Nothing Then
    '                    '    If Not i.module_page Is Nothing Then
    '                    '        Try
    '                    '            'Dim where = ParseQuery(i.module_pages1.module, row, i.where_query)
    '                    '            'drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")

    '                    '            For index As Integer = 0 To drowCount - 1
    '                    '                For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)

    '                    '                    Dim dataStore As New List(Of DataCollection)
    '                    '                    If style Then

    '                    '                    End If

    '                    '                    Dim dr = drows(index)

    '                    '                    If Not dr Is Nothing Then
    '                    '                        ''CollectDataStore(ii.module_items.module, dr("id").ToString, ii.module_items.module.database_table, dataStore)
    '                    '                        Dim value = ""
    '                    '                        Dim v = dr(ii.module_items.database_column)
    '                    '                        If Not IsDBNull(v) Then
    '                    '                            value = v
    '                    '                        End If

    '                    '                        html = html & "<td>" & BuilderHelper.GetLabel(ii, value, row, dataStore) & "</td>"
    '                    '                    Else
    '                    '                        html = html & "<td></td>"
    '                    '                    End If



    '                    '                Next
    '                    '            Next
    '                    '        Catch ex As Exception

    '                    '        End Try
    '                    '        '' Dim tpage = 


    '                    '    End If

    '                    'Else
    '                    '    ''GET ALL RELATED
    '                    '    Dim dataStore As New List(Of DataCollection)
    '                    '    If style Then

    '                    '    End If


    '                    '    Try
    '                    '        CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
    '                    '    Catch ex As Exception

    '                    '    End Try



    '                    '    Dim value = ""
    '                    '    Dim v = row(i.module_items.database_column)
    '                    '    If Not IsDBNull(v) Then
    '                    '        value = v
    '                    '    End If



    '                    '    Dim hide As Boolean = False
    '                    '    If Not hiddens Is Nothing Then
    '                    '        For Each h In hiddens
    '                    '            If h.Name = i.module_items.database_column Then
    '                    '                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
    '                    '                hide = True
    '                    '            End If
    '                    '        Next
    '                    '    End If

    '                    '    If hide = False Then
    '                    '        html = html & "<td>"
    '                    '        html = html & BuilderHelper.GetLabel(i, value, row, dataStore))
    '                    '        html = html & "</td>"
    '                    '    End If
    '                    'End If




    '                Next
    '                html = html & "<button id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString().ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>"


    '                html = html & "</form>"
    '                html = html & "<div id='TableCard-" & Id & "'>"
    '                html = html & "</div>"
    '                html = html & "</div>"
    '                html = html & "</div>"
    '                html = html & "</div>"
    '            Next row

    '        End If

    '        html = html & "</div>"

    '    End If


    '    Return html
    'End Function




    Public Shared Function WidgetPieChart(ByVal title As String, ByVal id As String, ByVal data As String, ByVal legend As String) As String

        Dim html = DatabaseHelp.GetAppSetting("PIE_CHART").ToString
        html = html.Replace("{0}", title)
        html = html.Replace("{1}", id)
        html = html.Replace("{2}", id)
        html = html.Replace("{3}", data)
        html = html.Replace("{4}", legend)

        Return html
    End Function



    Public Shared Function WidgetDonutChart(ByVal title As String, ByVal subtitle As String, ByVal id As String, ByVal data As String) As String

        Dim html = DatabaseHelp.GetAppSetting("DONUT_CHART").ToString
        html = html.Replace("{title}", title)
        html = html.Replace("{subtitle}", subtitle)
        html = html.Replace("{id}", id)
        html = html.Replace("{data}", data)

        Return html
    End Function

    Public Shared Function WidgetD3BarChart(ByVal title As String, ByVal subtitle As String, ByVal id As String, ByVal data As String, ByVal height As String) As String

        Dim html = DatabaseHelp.GetAppSetting("D3-BAR_CHART").ToString
        html = html.Replace("{title}", title)
        html = html.Replace("{subtitle}", subtitle)
        html = html.Replace("{id}", id)
        html = html.Replace("{data}", data)
        html = html.Replace("{height}", height)

        Return html
    End Function


    Public Shared Function Hidden2(ByVal name As String, ByVal value As String) As String
        Return String.Format("<input type='hidden' name='{0}' value='{1}' />", name, value)

    End Function


    Public Shared Function ShortTextHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional label As Boolean = True, Optional properties As String = "", Optional validations As List(Of Validation) = Nothing, Optional row As DataRow = Nothing) As String

        Try
            If value Is Nothing Or value = "" Then
                value = item.default_value
            End If

            Dim validationLabel = ""
            Dim css = ""
            If Not validations Is Nothing Then
                For Each v In validations
                    If v.Validated Then
                        css = "is-valid "
                    Else
                        validationLabel = validationLabel & "<br/><label class='validation-label " & v.Type & " is-invalid'> " & v.Display & "</label>"
                        css = "is-invalid "
                    End If
                Next
            End If
            Dim calender = ""
            If item.control_types.name = "DATE" Then
                css = css & " date form-icon-trailing "
                properties = properties & "  "
                calender = "<span class='input-group-text'><i class='icon-calendar3'></i></span>"
            End If

            If item.control_types.name = "DATETIME" Then
                css = css & " datetime form-icon-trailing "
                properties = properties & "  "
                calender = "<span class='input-group-text'><i class='icon-calendar3'></i></span>"
            End If

            If item.control_types.name = "COLOR-PICKER" Then
                css = css & " colorpicker "
                properties = properties & " data-show-input='true' data-preferred-format='rgb' "
            End If

            If item.readonly Then
                properties = properties & " readonly='readonly' "
            End If



            Dim html = ""

            If item.control_types.name = "DATE" Or item.control_types.name = "DATETIME" Then
                html = "<div class='form-group'>" & GetLabel(item, label, value) & " <div class='input-group'><span class='input-group-text'><i class='icon-calendar3'></i></span><input name='" & name & "' value='" & value & "' placeholder='" & Helper.ParseQueryHtml(item.module_items.module, row, item.placeholder, Session, Form) & "' type='text' class='form-control " & css & " ' " & properties & "  > <div class='form-group-help'>" & validationLabel & " </div></div></div>"

            Else

                Dim placeholder = item.placeholder
                If placeholder Is Nothing Or placeholder = "" Then
                    placeholder = item.module_items.placeholder
                End If

                html = "<div class='form-group'>" & GetLabel(item, label, value) & " <input name='" & name & "' value='" & value & "' placeholder='" & Helper.ParseQueryHtml(item.module_items.module, row, placeholder, Session, Form) & "' type='text' class='form-control " & css & " ' " & properties & "  > <div class='form-group-help'>" & validationLabel & " </div></div>"

            End If

            Return html
        Catch ex As Exception
            Return ex.Message & ""
        End Try


    End Function

    Public Shared Function GeoLocationHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional label As Boolean = True, Optional properties As String = "", Optional validations As List(Of Validation) = Nothing, Optional row As DataRow = Nothing) As String

        Try
            If value Is Nothing Or value = "" Then
                value = item.default_value
            End If

            Dim validationLabel = ""
            Dim css = ""
            If Not validations Is Nothing Then
                For Each v In validations
                    If v.Validated Then
                        css = "is-valid "
                    Else
                        validationLabel = validationLabel & "<br/><label class='validation-label " & v.Type & " is-invalid'> " & v.Display & "</label>"
                        css = "is-invalid "
                    End If
                Next
            End If

            If item.readonly Then
                properties = properties & " readonly='readonly' "
            End If

            Dim placeholder = item.placeholder
            If placeholder Is Nothing Or placeholder = "" Then
                placeholder = item.module_items.placeholder
            End If

            Dim inputId = "geo-" & Regex.Replace(name, "[^A-Za-z0-9_-]", "_")
            Dim modalId = inputId & "-modal"
            Dim mapId = inputId & "-map"
            Dim searchId = inputId & "-search"
            Dim latId = inputId & "-lat"
            Dim lngId = inputId & "-lng"
            Dim displayId = inputId & "-display"
            Dim buttonDisabled = ""
            If item.readonly OrElse properties.ToLowerInvariant().Contains("disabled") OrElse properties.ToLowerInvariant().Contains("readonly") Then
                buttonDisabled = " disabled='disabled' "
            End If

            Dim html As New StringBuilder()
            html.Append("<div class='form-group geolocation-control'>")
            html.Append(GetLabel(item, label, value))
            html.Append("<div class='input-group'>")
            html.Append("<button type='button' class='btn input-group-text btn-primary' data-bs-toggle='modal' data-bs-target='#").Append(HttpUtility.HtmlAttributeEncode(modalId)).Append("' title='Pick location' aria-label='Pick location'").Append(buttonDisabled).Append("><i class='ph-map-pin'></i></button>")
            html.Append("<input id='").Append(HttpUtility.HtmlAttributeEncode(inputId)).Append("' name='").Append(HttpUtility.HtmlAttributeEncode(name)).Append("' value='").Append(HttpUtility.HtmlAttributeEncode(value)).Append("' placeholder='").Append(HttpUtility.HtmlAttributeEncode(Helper.ParseQueryHtml(item.module_items.module, row, placeholder, Session, Form))).Append("' type='text' class='form-control geolocation-value ").Append(css).Append("' ").Append(properties).Append(">")
            html.Append("</div>")
            html.Append("<div class='form-group-help'>").Append(validationLabel).Append("</div>")
            html.Append("</div>")

            html.Append("<div class='modal fade geolocation-modal' id='").Append(HttpUtility.HtmlAttributeEncode(modalId)).Append("' tabindex='-1' aria-hidden='true'>")
            html.Append("<div class='modal-dialog modal-xl modal-dialog-centered modal-dialog-scrollable'>")
            html.Append("<div class='modal-content'>")
            html.Append("<div class='modal-header'>")
            html.Append("<h5 class='modal-title'>Pick ").Append(HttpUtility.HtmlEncode(item.module_items.name)).Append("</h5>")
            html.Append("<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>")
            html.Append("</div>")
            html.Append("<div class='modal-body'>")
            html.Append("<div class='input-group mb-3'>")
            html.Append("<input id='").Append(HttpUtility.HtmlAttributeEncode(searchId)).Append("' type='text' class='form-control' placeholder='Search place or address'>")
            html.Append("<button type='button' class='btn btn-light' data-geo-search='").Append(HttpUtility.HtmlAttributeEncode(inputId)).Append("'><i class='ph-magnifying-glass me-1'></i> Search</button>")
            html.Append("<button type='button' class='btn btn-light' data-geo-current='").Append(HttpUtility.HtmlAttributeEncode(inputId)).Append("'><i class='ph-navigation-arrow me-1'></i> Current</button>")
            html.Append("</div>")
            html.Append("<div id='").Append(HttpUtility.HtmlAttributeEncode(mapId)).Append("' class='border rounded' style='height:420px; min-height:320px;'></div>")
            html.Append("<div class='row g-2 mt-3'>")
            html.Append("<div class='col-md-6'><label class='form-label text-muted'>Latitude</label><input id='").Append(HttpUtility.HtmlAttributeEncode(latId)).Append("' type='text' class='form-control' inputmode='decimal'></div>")
            html.Append("<div class='col-md-6'><label class='form-label text-muted'>Longitude</label><input id='").Append(HttpUtility.HtmlAttributeEncode(lngId)).Append("' type='text' class='form-control' inputmode='decimal'></div>")
            html.Append("</div>")
            html.Append("</div>")
            html.Append("<div class='modal-footer'>")
            html.Append("<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Cancel</button>")
            html.Append("<button type='button' class='btn btn-primary' data-geo-apply='").Append(HttpUtility.HtmlAttributeEncode(inputId)).Append("'><i class='ph-check me-1'></i> Use Location</button>")
            html.Append("</div>")
            html.Append("</div></div></div>")

            html.Append("<script>")
            html.Append("(function(){")
            html.Append("window.GalacticGeoLocation=window.GalacticGeoLocation||{items:{},init:function(id){var cfg=this.items[id];if(!cfg||cfg.ready)return;cfg.ready=true;var input=document.getElementById(cfg.inputId),lat=document.getElementById(cfg.latId),lng=document.getElementById(cfg.lngId),modal=document.getElementById(cfg.modalId),mapEl=document.getElementById(cfg.mapId);function parse(v){var m=(v||'').match(/-?\d+(\.\d+)?/g);return m&&m.length>=2?[parseFloat(m[0]),parseFloat(m[1])]:null;}function setPoint(a,b,move){if(isNaN(a)||isNaN(b))return;lat.value=Number(a).toFixed(6);lng.value=Number(b).toFixed(6);if(cfg.marker&&move!==false){cfg.marker.setLatLng([a,b]);cfg.map.setView([a,b],15);}}function apply(){if(!lat.value||!lng.value)return;input.value=lat.value+','+lng.value;input.dispatchEvent(new Event('change',{bubbles:true}));var inst=window.bootstrap&&bootstrap.Modal?bootstrap.Modal.getInstance(modal):null;if(inst)inst.hide();}var current=parse(input.value)||[-22.5609,17.0658];setPoint(current[0],current[1],false);if(window.L&&mapEl){cfg.map=L.map(mapEl).setView(current,13);L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png',{maxZoom:19,attribution:'&copy; OpenStreetMap'}).addTo(cfg.map);cfg.marker=L.marker(current,{draggable:true}).addTo(cfg.map);cfg.marker.on('dragend',function(){var p=cfg.marker.getLatLng();setPoint(p.lat,p.lng,false);});cfg.map.on('click',function(e){setPoint(e.latlng.lat,e.latlng.lng,true);});if(modal){modal.addEventListener('shown.bs.modal',function(){setTimeout(function(){cfg.map.invalidateSize();},150);});}}else if(mapEl){mapEl.innerHTML='<div class=""d-flex h-100 align-items-center justify-content-center text-muted"">Map provider unavailable. Enter latitude and longitude manually.</div>';}lat.addEventListener('change',function(){setPoint(parseFloat(lat.value),parseFloat(lng.value),true);});lng.addEventListener('change',function(){setPoint(parseFloat(lat.value),parseFloat(lng.value),true);});document.querySelectorAll('[data-geo-apply=""'+id+'""]').forEach(function(b){b.addEventListener('click',apply);});document.querySelectorAll('[data-geo-current=""'+id+'""]').forEach(function(b){b.addEventListener('click',function(){if(navigator.geolocation){navigator.geolocation.getCurrentPosition(function(pos){setPoint(pos.coords.latitude,pos.coords.longitude,true);});}});});document.querySelectorAll('[data-geo-search=""'+id+'""]').forEach(function(b){b.addEventListener('click',function(){var q=document.getElementById(cfg.searchId).value;if(!q)return;fetch('https://nominatim.openstreetmap.org/search?format=json&limit=1&q='+encodeURIComponent(q)).then(function(r){return r.json();}).then(function(rows){if(rows&&rows.length){setPoint(parseFloat(rows[0].lat),parseFloat(rows[0].lon),true);}}).catch(function(){});});});}};")
            html.Append("GalacticGeoLocation.items['").Append(HttpUtility.JavaScriptStringEncode(inputId)).Append("']={inputId:'").Append(HttpUtility.JavaScriptStringEncode(inputId)).Append("',modalId:'").Append(HttpUtility.JavaScriptStringEncode(modalId)).Append("',mapId:'").Append(HttpUtility.JavaScriptStringEncode(mapId)).Append("',searchId:'").Append(HttpUtility.JavaScriptStringEncode(searchId)).Append("',latId:'").Append(HttpUtility.JavaScriptStringEncode(latId)).Append("',lngId:'").Append(HttpUtility.JavaScriptStringEncode(lngId)).Append("',displayId:'").Append(HttpUtility.JavaScriptStringEncode(displayId)).Append("'};")
            html.Append("if(document.readyState==='loading'){document.addEventListener('DOMContentLoaded',function(){GalacticGeoLocation.init('").Append(HttpUtility.JavaScriptStringEncode(inputId)).Append("');});}else{GalacticGeoLocation.init('").Append(HttpUtility.JavaScriptStringEncode(inputId)).Append("');}")
            html.Append("})();")
            html.Append("</script>")

            Return html.ToString()
        Catch ex As Exception
            Return ex.Message & ""
        End Try

    End Function

    Public Shared Function Password(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True, Optional properties As String = "") As String

        Try
            If value Is Nothing Or value = "" Then
                value = item.default_value
            End If
            If item.readonly Then
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "readonly='readonly'", item.validation & " " & properties)
            Else
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", item.validation & " " & properties)
            End If
        Catch ex As Exception
            Return ex.Message & ""
        End Try


    End Function

    Public Shared Function WYSIWYG(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True) As String
        Try
            If value Is Nothing Or value = "" Then
                value = item.default_value
            End If
            If item.readonly Then
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value)
            Else
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value)
            End If
        Catch ex As Exception
            Return ""
        End Try


    End Function





    Public Shared Function predixFileExternsion(ByVal filename As String) As String
        If filename.EndsWith(".doc") Or filename.EndsWith(".docx") Then
            Return "icon-file-word"
        ElseIf filename.EndsWith(filename.EndsWith(".pdf")) Then
            Return "icon-file-pdf"
        ElseIf filename.EndsWith(".xls") Or filename.EndsWith(".xlsx") Or filename.EndsWith(".csv") Then
            Return "icon-file-excel"
        ElseIf filename.EndsWith(".jpeg") Or filename.EndsWith(".png") Or filename.EndsWith(".gif") Or filename.EndsWith(".jpg") Or filename.EndsWith(".bmp") Then
            Return "icon-image2"
        Else
            Return "icon-file-text"
        End If
    End Function



    Public Shared Function FileUploadHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal m As String, ByVal data As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), Optional label As Boolean = True, Optional original As DataRow = Nothing, Optional properties As String = Nothing) As String

        If value Is Nothing Then
            value = item.default_value


            If item.readonly Then
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
            Else
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
            End If

        Else

            Try
                Dim id = CInt(value)
                Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
                Dim file = db.files.Single(Function(f) f.id = id)


                Dim fileHidden = Hidden2(name, value)
                Dim url = "/Action/Download/?id=" & value

                Dim control = "<div class='form-group'><label>" & item.module_items.name & "</label><p>" & BuilderHelper.Link(file.filename, "/Action/Download/?id=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href='/Action/DeleteFile/?id=" & value & "&module=" & item.module_items.module.id.ToString() & "&item=" & item.module_items.id.ToString() & " &data=" & original("id").ToString() & "&file=" & value & "&return_url=" & return_url & "'><i class='icon-bin'></i></a></p><br/></div>"


                Dim script = "
            $('." & name & "-control').fileinput({
                        browseLabel: 'Change File',
                        browseIcon: '<i class=""ph-file-plus me-2""></i>',
                        uploadIcon: '<i class=""ph-file-arrow-up me-2""></i>',
                        removeIcon: '<i class=""ph-x fs-base me-2""></i>',
                        layoutTemplates: {
                            icon: '<i class=""ph-check""></i>'
                        },
                        uploadClass: 'btn btn-light',
                        removeClass: 'btn btn-light',
                        initialPreview: [
                            '" & Helper.getSystemSetting("base_url", Session) & url & "'
                        ],
                        initialPreviewConfig: [
                            {caption: '" & file.filename & "', size: " & file.content_length & ", key: 1, url: '{$url}'},
                        ],
                        initialPreviewAsData: true,
                        overwriteInitial: true,
                        previewZoomButtonClasses: {
                            rotate: 'btn btn-light btn-icon btn-sm',
                            toggleheader: 'btn btn-light btn-icon btn-header-toggle btn-sm',
                            fullscreen: 'btn btn-light btn-icon btn-sm',
                            borderless: 'btn btn-light btn-icon btn-sm',
                            close: 'btn btn-light btn-icon btn-sm'
                        },
                        previewZoomButtonIcons: {
                            prev: document.dir == 'rtl' ? '<i class=""ph-arrow-right""></i>' : '<i class=""ph-arrow-left""></i>',
                            next: document.dir == 'rtl' ? '<i class=""ph-arrow-left""></i>' : '<i class=""ph-arrow-right""></i>',
                            rotate: '<i class=""ph-arrow-clockwise""></i>',
                            toggleheader: '<i class=""ph-arrows-down-up""></i>',
                            fullscreen: '<i class=""ph-corners-out""></i>',
                            borderless: '<i class=""ph-frame-corners""></i>',
                            close: '<i class=""ph-x""></i>'
                        },
                        fileActionSettings: {
                            zoomClass: '',
                            zoomIcon: '<i class=""ph-magnifying-glass-plus""></i>',
                            dragClass: 'p-2',
                            dragIcon: '<i class=""ph-dots-six""></i>',
                            removeClass: '',
                            removeErrorClass: 'text-danger',
                            removeIcon: '<i class=""ph-trash""></i>',
                            indicatorNew: '<i class=""ph-file-plus text-success""></i>',
                            indicatorSuccess: '<i class=""ph-check file-icon-large text-success""></i>',
                            indicatorError: '<i class=""ph-x text-danger""></i>',
                            indicatorLoading: '<i class=""ph-spinner spinner text-muted""></i>'

                        }
                    });
"

                db.Database.Connection.Close()


                Return control & vbCrLf & "<script>" & script & "</script>"
                'Return control & vbCrLf

            Catch ex As Exception
                If item.readonly Then
                    Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
                Else
                    Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
                End If
            End Try


        End If


    End Function

    Shared Function GetReadableFileSize(lengthInBytes As Long) As String
        Dim size As Double = lengthInBytes
        Dim unitIndex As Integer = 0
        Dim units() As String = {"bytes", "KB", "MB", "GB", "TB"}

        While size >= 1024 AndAlso unitIndex < units.Length - 1
            size /= 1024
            unitIndex += 1
        End While

        Return String.Format("{0:0.##} {1}", size, units(unitIndex))
    End Function


    Public Shared Function Checkbox(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True, Optional properties As String = "") As String
        'If value Is Nothing Or value = "" Then
        '    value = item.default_value
        'End If

        If value = "1" Or value = "True" Then
            value = "checked='checked'"
        End If


        If item.readonly Then
            Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "readonly='readonly'", item.validation, properties)
        Else
            Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", item.validation, properties)
        End If

    End Function

    Public Shared Function GetStyle(ByVal item As module_page_items, ByVal value As String, ByVal data As DataRow, ByVal dataStore As List(Of DataCollection)) As String
        Dim html As String = ""
        If Not item.style Is Nothing And item.style <> "" Then
            html = item.style
        ElseIf item.module_items.style Is Nothing And item.module_items.style <> "" Then
            html = item.module_items.style
        Else

        End If

        If html <> "" Then


            'Parse 


            ''html = ParseLabel(html, dataStore)




            Return html
        Else

            Return value
        End If

    End Function

    Public Shared Function GetLabel(ByVal item As module_page_items, ByVal value As String, ByVal original As DataRow, Optional dataStore As List(Of DataCollection) = Nothing) As String

        Dim html As String = ""
        If item.module_items.control_types.name = "MODULE" Then
            If Not item.module_items.foreign_module_id Is Nothing Then
                Try
                    html = "<p class='' ><a class='' href='Viewer.aspx?id=" & Helper.Getbase64Url(item.module_items.module, value) & "'>" & DatabaseHelp.GetAliasValue(item.module_items.module1, original, item.module_items) & "</a></p>"
                    log("Label No ERROR Now: " & html, False)
                Catch ex As Exception
                    log("Label Error Now: " & ex.Message, False)
                End Try

            ElseIf Not item.module_items.datatable Is Nothing Then
                For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module).Rows
                    Dim selected As String = ""

                    Dim id As String = row("id").ToString
                    Dim v As String = row("datavalue")


                    If value = id Then
                        html = "<a class='btn btn-default' href='Viewer.aspx?id=" & Helper.Getbase64Url(item.module_items.module, id) & "'>" & v & "</a>"
                    End If
                Next
            End If
        ElseIf item.module_items.control_types.name = "SUB-MODULE" Then
            Try
                If value <> 0 Then
                    html = Link("Build", "ModuleBuilder?id=" & value, "btn btn-label", "icon-hammer-wrench")
                End If
            Catch ex As Exception

            End Try


        ElseIf item.control_types.name = "DROPDOWN" Then

            If item.module_items.data_types.name = "Boolean" Then
                If value = "True" Then
                    html = "<span class='label label-success' href='#'>Yes</span>"
                Else
                    html = "<span class='label label-danger' href='#'>No</span>"
                End If
            Else
                If Not item.module_items.datatable Is Nothing And item.module_items.datatable <> "" Then
                    Try
                        For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module).Rows
                            Dim selected As String = ""

                            Dim id As String = row("id").ToString
                            Dim v As String = row("datavalue")


                            If value = id Then
                                html = "<a class='' href='Viewer.aspx?id=" & Helper.Getbase64Url(item.module_items.module, id) & "'>" & GetStyle(item, v, row, dataStore) & "</a>"
                            End If
                        Next
                    Catch ex As Exception
                        log("Dropdown Label: " & ex.Message)
                        log(ex.StackTrace)
                    End Try

                ElseIf Not item.module_items.dataenum Is Nothing And item.module_items.dataenum <> "" Then
                    Dim selected As String = ""
                    For Each o In item.module_items.dataenum.Split(";")


                        Dim id As String = ""
                        Dim v As String = ""


                        If o.Contains("|") Then
                            Dim oo = o.Split("|")
                            id = oo(0)
                            v = oo(1)

                        Else
                            id = o
                            v = o

                        End If
                        If value = id Then
                            html = "<a class='' href='#'>" & v & "</a>"
                        End If

                    Next
                End If
            End If


        ElseIf item.control_types.name = "FILE-UPLOAD" Then
            Try
                If Not value Is Nothing And value <> "" Then
                    Dim id = CInt(value)
                    Dim db As New BSABEntities
                    Dim file = db.files.Single(Function(f) f.id = id)
                    html = "<div class='form-group'><p>" & BuilderHelper.Link(file.filename, "Action.aspx?action=view-image&param=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href='Action?action=delete-file&module=" & item.module_items.module.id.ToString() & "&item=" & item.module_items.id.ToString() & " &data=" & original("id") & "&file=" & value & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "'><i class='icon-bin'></i></a></p></div>"

                End If
            Catch ex As Exception

            End Try



        ElseIf item.control_types.name = "MULTIPLE-DROPDOWN" Then
            Try
                If Not item.module_items.datatable Is Nothing And item.module_items.datatable <> "" Then
                    For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module).Rows
                        Dim selected As String = ""

                        For Each ii In value.ToString.Split(",")
                            Dim id As String = row("id").ToString
                            Dim v As String = row("datavalue")


                            If ii = id Then
                                html = html & "<a style='margin: 5px;'  href='Viewer.aspx?module=" & item.module_items.module_id.ToString & "&data=" & id & "'>" & v & "</a> "
                            End If
                        Next


                    Next
                ElseIf Not item.module_items.dataenum Is Nothing And item.module_items.dataenum <> "" Then
                    For Each o In item.module_items.dataenum.Split(";")
                        Dim selected As String = ""

                        Dim id As String = ""
                        Dim v As String = ""
                        If o.Contains("|") Then
                            Dim oo = o.Split("|")
                            id = oo(0)
                            v = oo(1)

                        Else
                            id = o
                            v = o

                        End If

                        For Each ii In value.ToString.Split(",")


                            If ii = id Then
                                html = html & "<a class='btn btn-default' href='#'>" & v & "</a> "
                            End If
                        Next




                    Next
                End If
            Catch ex As Exception

            End Try

        ElseIf item.control_types.name = "IMAGE" Then

            html = html & "<div class='img-thumbnail' ><img style='width: 100px;' alt='' src='Action.aspx?action=view-image&param=" & value & "' /></div>"

        ElseIf item.control_types.name = "IMAGE-LABEL" Then

            html = html & String.Format(item.control_types.template, "Action.aspx?action=view-image&param=" & value & "")


        Else
            html = value

        End If

        Return html

    End Function

    Public Shared Function GetLabelHtml(ByVal item As module_page_items, ByVal value As String, ByVal original As DataRow, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String, Optional dataStore As List(Of DataCollection) = Nothing) As String

        Dim html As String = ""
        item.module_items.module.data_source = Helper.GetDataSessionConnectionString(Session)
        If item.module_items.control_types.name = "MODULE" Then
            If Not item.module_items.foreign_module_id Is Nothing Then
                Try
                    item.module_items.module1.data_source = Helper.GetDataSessionConnectionString(Session)
                    html = "<p class='' ><a class='' href='/Module/Details/?id=" & Helper.Getbase64Url(item.module_items.module1, value) & "'>" & DatabaseHelp.GetAliasValue(item.module_items.module1, original, item.module_items) & "</a></p>"
                    log("Label No ERROR Now: " & html, False)
                Catch ex As Exception
                    log("Label Error Now: " & ex.Message, False)
                End Try

            ElseIf Not item.module_items.datatable Is Nothing Then
                For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module).Rows
                    Dim selected As String = ""

                    Dim id As String = row("id").ToString
                    Dim v As String = row("datavalue")


                    If value = id Then
                        html = "<a class='btn btn-default' href='/Module/Details/?id=" & Helper.Getbase64Url(item.module_items.module, id) & "'>" & v & "</a>"
                    End If
                Next
            End If
        ElseIf item.module_items.control_types.name = "SUB-MODULE" Then
            Try
                If value <> 0 Then
                    html = Link("Build", "ModuleBuilder?id=" & value, "btn btn-label", "icon-hammer-wrench")
                End If
            Catch ex As Exception

            End Try


        ElseIf item.control_types.name = "DROPDOWN" Then

            If item.module_items.data_types.name = "Boolean" Then
                If value = "True" Then
                    html = "<span class='label label-success' href='#'>Yes</span>"
                Else
                    html = "<span class='label label-danger' href='#'>No</span>"
                End If
            Else
                If Not item.module_items.datatable Is Nothing And item.module_items.datatable <> "" Then
                    Try
                        For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module).Rows
                            Dim selected As String = ""

                            Dim id As String = row("id").ToString
                            Dim v As String = row("datavalue")


                            If value = id Then
                                html = "<a class='' href='/Module/Details/?id=" & Helper.Getbase64Url(item.module_items.module, id) & "'>" & GetStyle(item, v, row, dataStore) & "</a>"
                            End If
                        Next
                    Catch ex As Exception
                        log("Dropdown Label: " & ex.Message)
                        log(ex.StackTrace)
                    End Try

                ElseIf Not item.module_items.dataenum Is Nothing And item.module_items.dataenum <> "" Then
                    Dim selected As String = ""
                    For Each o In item.module_items.dataenum.Split(";")


                        Dim id As String = ""
                        Dim v As String = ""


                        If o.Contains("|") Then
                            Dim oo = o.Split("|")
                            id = oo(0)
                            v = oo(1)

                        Else
                            id = o
                            v = o

                        End If
                        If value = id Then
                            html = "<a class='' href='#'>" & v & "</a>"
                        End If

                    Next
                End If
            End If


        ElseIf item.control_types.name = "FILE-UPLOAD" Then
            Try
                If Not value Is Nothing And value <> "" Then
                    Dim id = CInt(value)
                    Dim db As New BSABEntities(Helper.GetDataSessionConnectionString(Session))
                    Dim file = db.files.Single(Function(f) f.id = id)
                    html = "<div class='form-group'><p>" & BuilderHelper.Link(file.filename, "/Action/Download/?id=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href='/Action/?actionName=delete-file&module=" & item.module_items.module.id.ToString() & "&item=" & item.module_items.id.ToString() & " &data=" & original("id") & "&file=" & value & "&return_url=" & return_url & "'><i class='icon-bin'></i></a></p></div>"

                End If
            Catch ex As Exception

            End Try



        ElseIf item.control_types.name = "MULTIPLE-DROPDOWN" Then
            Try
                If Not item.module_items.datatable Is Nothing And item.module_items.datatable <> "" Then
                    For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module).Rows
                        Dim selected As String = ""

                        For Each ii In value.ToString.Split(",")
                            Dim id As String = row("id").ToString
                            Dim v As String = row("datavalue")


                            If ii = id Then
                                html = html & "<a style='margin: 5px;'  href='/Module/Details/?id=" & Helper.Getbase64Url(item.module_items.module, id) & "'>" & v & "</a> "
                            End If
                        Next


                    Next
                ElseIf Not item.module_items.dataenum Is Nothing And item.module_items.dataenum <> "" Then
                    For Each o In item.module_items.dataenum.Split(";")
                        Dim selected As String = ""

                        Dim id As String = ""
                        Dim v As String = ""
                        If o.Contains("|") Then
                            Dim oo = o.Split("|")
                            id = oo(0)
                            v = oo(1)

                        Else
                            id = o
                            v = o

                        End If

                        For Each ii In value.ToString.Split(",")


                            If ii = id Then
                                html = html & "<a class='btn btn-default' href='#'>" & v & "</a> "
                            End If
                        Next




                    Next
                End If
            Catch ex As Exception

            End Try

        ElseIf item.control_types.name = "IMAGE" Then

            html = html & "<div class='img-thumbnail' ><img style='width: 100px;' alt='' src='/Action/Download?id=" & value & "' /></div>"

        ElseIf item.control_types.name = "IMAGE-LABEL" Then

            html = html & String.Format(item.control_types.template, "/Action/Download/?id=" & value & "")


        Else
            If item.module_items.database_column = "icon" Then
                html = "<span><i class='" & value & " icon-x2'></i></span> &nbsp;" & value
            Else
                html = value
            End If




        End If

        Return html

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
            If condtition = "=" Then
                evaluated = True
            End If
        End Try
        Return evaluated
    End Function

    Public Shared Function EvaluateSQL(ByVal query As String, ByVal m As [module], ByVal Session As Dictionary(Of String, Object)) As Boolean
        Dim evaluated As Boolean = False
        Helper.SystemLog("EvaluateSQL", query, "Info", Session)
        Try

            If query.StartsWith("SELECT ") Or query.StartsWith("Select ") Or query.StartsWith("select ") Then
            Else
                query = "SELECT 1 WHERE " & query
            End If
            Helper.SystemLog("Form Display Condition", query, "Info", Session)
            For Each r In Helper.GetDataByWhere(query, m).Rows
                evaluated = True
            Next
            Helper.SystemLog("EvaluateSQL", "Evaluated: " & query, "Info", Session)
        Catch ex As Exception
            Helper.SystemLog("EvaluateSQL", ex.Message, "Error", Session)
        End Try


        Return evaluated
    End Function

    Public Shared Function EvaluateSQL(ByVal query As String, ByVal m As [module], ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal prefix As String) As Boolean
        Dim evaluated As Boolean = False
        Helper.SystemLog("EvaluateSQL", query, "Info", Session)
        Try

            If query.StartsWith("SELECT ") Or query.StartsWith("Select ") Or query.StartsWith("select ") Then
            Else
                query = "SELECT 1 WHERE " & query
            End If
            query = ParseQueryFromFormHtml(m, Session, Form, query, prefix)
            Helper.SystemLog("Form Display Condition", query, "Info", Session)
            For Each r In Helper.GetDataByWhere(query, m).Rows
                evaluated = True
            Next
            Helper.SystemLog("EvaluateSQL", "Evaluated: " & query, "Info", Session)
        Catch ex As Exception
            Helper.SystemLog("EvaluateSQL", ex.Message, "Error", Session)
        End Try


        Return evaluated
    End Function

    'Public Shared Function ParseQuery(ByVal m As [module], ByVal row As DataRow, ByVal query As String) As String
    '    If query <> "" Or Not query Is Nothing Then

    '        Try
    '            Dim id = row("id")
    '            If Not IsDBNull(id) Then
    '                query = query.Replace("[id]", "'" & id & "'")
    '            Else
    '            End If
    '            For Each i In m.module_items
    '                If query.Contains("[" & i.database_column & "]") Then
    '                    log("RUNTIME Check: " & "[" & i.database_column & "]" & vbCrLf)
    '                    Dim v = row(i.database_column)

    '                    If Not IsDBNull(v) Then
    '                        query = query.Replace("[" & i.database_column & "]", "'" & v & "'")
    '                        log("RUNTIME Check: " & "[" & i.database_column & "] VALID" & vbCrLf)
    '                    Else
    '                        log("RUNTIME Check: " & "[" & i.database_column & "] is NULL" & vbCrLf)
    '                    End If

    '                End If
    '            Next

    '            query = query.Replace("[CURRENT_USER_ID]", System.Web.HttpContext.Current.Session("CURRENT_USER_ID"))
    '            query = query.Replace("[CURRENT_USER_ROLES]", System.Web.HttpContext.Current.Session("CURRENT_USER_ROLES"))
    '            query = query.Replace("[NOW]", DateTime.Now.ToString)
    '            query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
    '            'query = query.Replace("[module_id]", m.id.ToString())
    '            'query = query.Replace("[]", "")
    '            'query = query.Replace("[]", "")
    '            'query = query.Replace("[]", "")
    '            'query = query.Replace("[]", "")
    '            'query = query.Replace("[]", "")


    '            log("RUNTIME Query: " & query & vbCrLf)
    '        Catch ex As Exception

    '        End Try

    '        Return query
    '    Else
    '        Return Nothing
    '    End If

    'End Function

    'Public Shared Function ParseQuery(ByVal query As String) As String
    '    query = query.Replace("[CURRENT_USER_ID]", System.Web.HttpContext.Current.Session("CURRENT_USER_ID"))
    '    query = query.Replace("[CURRENT_USER_ROLES]", System.Web.HttpContext.Current.Session("CURRENT_USER_ROLES"))
    '    query = query.Replace("[NOW]", DateTime.Now.ToString)
    '    query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)
    '    Return query
    'End Function




    Public Shared Function DropdownHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional data As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String

        Try
            If String.IsNullOrEmpty(value) Then
                value = item.default_value
            End If
            Dim options As String = ""

            If item.module_items.data_types.name = "Boolean" Then
                item.module_items.datatable = "yes_no;name"
            End If


            If item.module_items.datatable <> "" Then

                'If item.readonly Then
                '    item.show_options = False
                'End If

                If item.show_options Then
                    options = options & "<option value=''> -- Select -- </option>"
                End If
                Dim query = ""
                If data Is Nothing Then
                    query = ParseQueryFromFormHtml(item.module_items.module, Session, Form, item.where_query, name.Replace(item.module_items.database_column, ""))


                Else
                    query = ParseQueryHtml(item.module_items.module, data, item.where_query, Session, Form)


                End If
                For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module, query).Rows
                    Dim selected As String = ""

                    Dim v As String = ""
                    If Not IsDBNull(row("datavalue")) Then
                        v = row("datavalue").ToString
                    Else
                        v = "ID: " & row("id").ToString
                    End If

                    Dim id As String = row("id").ToString

                    If item.module_items.data_types.name = "Boolean" Then

                        log("Boolean: Form: " & value)

                        If (value = "True" And row("id") = 1) Or (value = "1" And row("id") = 1) Then

                            selected = "selected='selected'"
                        End If

                        If (value = "False" And row("id") = 0) Or (value = "0" And row("id") = 0) Then

                            selected = "selected='selected'"
                        End If
                    Else
                        If value = id Then
                            selected = "selected='selected'"
                        End If
                    End If

                    'If item.show_options Then
                    '    options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                    'Else
                    '    If value = id Then
                    '        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                    '    End If
                    'End If
                    options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"

                Next

            End If
            If item.module_items.dataenum <> "" And options = "" Then

                options = options & "<option value=''> -- Select -- </option>"
                For Each o In item.module_items.dataenum.Split(";")


                    Dim show = True




                    Dim selected As String = ""

                    Dim id As String = ""
                    Dim v As String = ""


                    If o.Contains("|") Then
                        Dim oo = o.Split("|")
                        id = oo(0)
                        v = oo(1)

                    Else
                        id = o
                        v = o

                    End If

                    If Not item.where_query Is Nothing And item.where_query <> "" Then

                    End If
                    If Not item.where_query Is Nothing And item.where_query <> "" And show Then

                        For Each wo In item.where_query.Split(",")
                            If wo = v Then
                                If value = id Then
                                    selected = "selected='selected'"
                                End If

                                If item.show_options Then
                                    options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                                Else
                                    If value = id Then
                                        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                                    End If
                                End If
                            End If
                        Next



                    Else
                        If value = id Then
                            selected = "selected='selected'"
                        End If

                        If item.show_options Then
                            options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                        Else
                            If value = id Then
                                options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                            End If
                        End If
                    End If

                Next
            End If



            Return "<div class='form-group'>" & GetLabel(item, label, value) & " <select name='" & name & "'  placeholder='" & item.placeholder & "' type='text' class='form-control select2' " & properties & " >" & options & "</select></div>"



        Catch ex As Exception
            Return item.module_items.name & "<br/>" & ex.Message & ex.StackTrace
        End Try

    End Function

    Public Shared Function MultipleDropdownHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional data As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String
        If value Is Nothing Or value = "" Then
            value = item.default_value
        End If
        Dim options As String = ""
        If Not item.module_items.datatable Is Nothing And item.module_items.datatable <> "" Then
            Dim query = ""
            If data Is Nothing Then
                query = ParseQueryFromFormHtml(item.module_items.module, Session, Form, item.where_query, name.Replace(item.module_items.database_column, ""))
            Else
                query = ParseQueryHtml(item.module_items.module, data, item.where_query, Session, Form)
            End If

            For Each row As DataRow In DatabaseHelp.GetDataTable(item.module_items.datatable, item.module_items.module, query).Rows
                Dim selected As String = ""

                Dim id As String = row("id").ToString
                Dim v As String = row("datavalue")

                For Each ii In value.Split(",")
                    If ii = id Then
                        selected = "selected='selected'"
                    End If
                Next


                options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
            Next
        End If
        If Not item.module_items.dataenum Is Nothing And item.module_items.dataenum <> "" Then
            For Each o In item.module_items.dataenum.Split(";")
                Dim selected As String = ""

                Dim id As String = ""
                Dim v As String = ""


                If o.Contains("|") Then
                    Dim oo = o.Split("|")
                    id = oo(0)
                    v = oo(1)

                    For Each ii In value.Split(",")
                        If ii = id Then
                            selected = "selected='selected'"
                        End If
                    Next

                Else
                    id = o
                    v = o
                    For Each ii In value.Split(",")
                        If ii = o Then
                            selected = "selected='selected'"
                        End If
                    Next

                End If

                options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
            Next
        End If

        Dim is_required = ""
        If item.is_required Then
            is_required = "required='required' "

        End If

        If item.readonly Then
            is_required = is_required & " disabled='disabled' "

        End If

        Dim html = "<div class='form-group'>" & GetLabel(item, label, value) & "<select name='" & name & "[]'  placeholder='" & item.placeholder & "' type='text' class='form-control select select2 mb-3 select2-multiple' multiple='multiple' data-fouc  " & properties & ">" & options & "</select></div>"

        Return html

    End Function



    Public Shared Function ModuleControlHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional data_row As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String
        'If value Is Nothing Or value = "" Then
        '    value = item.default_value
        'End If
        Dim options As String = ""
        Dim datatable As String = ""

        If item.readonly Then
            item.show_options = False
        End If


        If item.show_options And (item.where_query Is Nothing Or item.where_query = "") Then
            options = options & "<option value=''> -- Select -- </option>"
        End If


        If Not item.module_items.foreign_module_id Is Nothing Then
            datatable = item.module_items.module1.database_table & ";" & item.module_items.module1.alias
        End If


        If datatable = "" And item.module_items.datatable <> "" Then
            datatable = item.module_items.datatable
        End If
        If datatable <> "" Then
            Try
                Dim data As DataTable
                If Not item.where_query Is Nothing And item.where_query <> "" Then

                    If Not data_row Is Nothing Then
                        data = DatabaseHelp.GetDataTable(datatable, item.module_items.module, ParseQueryHtml(item.module_items.module, data_row, item.where_query, Session, Form))
                    Else
                        data = DatabaseHelp.GetDataTable(datatable, item.module_items.module, ParseQueryFromFormHtml(item.module_items.module, Session, Form, item.where_query, name.Replace(item.module_items.database_column, "")))
                    End If

                Else
                    data = DatabaseHelp.GetDataTable(datatable, item.module_items.module)
                End If
                For Each row As DataRow In data.Rows
                    Dim selected As String = ""
                    Dim v As String = ""
                    If Not IsDBNull(row("datavalue")) Then
                        v = row("datavalue").ToString
                    Else
                        v = "ID: " & row("id").ToString
                    End If

                    Dim id As String = row("id").ToString

                    If Not value Is Nothing And Not id Is Nothing Then

                        If value.ToLower = id.ToLower Then
                            selected = "selected='selected'"
                        End If
                    End If

                    If Not value Is Nothing And value <> "" Then
                        If item.show_options Then

                            options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                        Else
                            If value = id Then
                                options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                            End If
                        End If
                    Else
                        If item.show_options Then

                            options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                        Else
                            options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                        End If
                    End If




                Next
            Catch ex As Exception
                log("Error: Item:  " & item.module_items.name & " database: " & datatable)
                log(ex.Message)
                log(ex.StackTrace)
            End Try

        End If

        Dim html As String = ""

        Dim is_required = ""
        If item.is_required Then
            is_required = "required='required'"

        End If
        'If item.readonly Then
        '    html = String.Format(item.control_types.template, GetLabel(item, label, value), name, options, item.placeholder, "readonly='readonly' " & is_required, item.validation, properties)
        'Else
        '    html = String.Format(item.control_types.template, GetLabel(item, label, value), name, options, item.placeholder, is_required, item.validation, properties)
        'End If

        'Dim addModal = ""
        'Dim addPage = item.module_items.module1.module_pages.First(Function(p) p.page_type_id = 1)
        'addPage.module.data_source = Helper.GetDataSessionConnectionString(Session)
        'Try
        '    addModal = addModal & ModalFormAddInlineHtml(addPage, "AddInform_" & item.id.ToString(), Form, Session, "AddInformModal_" & item.id.ToString())

        'Catch ex As Exception
        '    addModal = ex.Message
        'End Try


        Return "<div class='form-group'>" & GetLabel(item, label, value) & " <div class='row'><div class='col-md-12'><select name='" & name & "'  placeholder='" & item.placeholder & "' type='text' class='form-control select2 ' " & properties & " >" & options & "</select></div></div></div>"

        ''html = html & BuilderHelper.ModalForm(item.module_items.module1, "Add " & item.module_items.module1.name, item.id.ToString(), item.id.ToString(), "")




        Return html
    End Function


    Public Shared Function EnumControl(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional data_row As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String
        Dim enums As New List(Of DataEnumeration)
        If Not value Is Nothing And value <> "" Then
            Try
                enums = JsonConvert.DeserializeObject(Of List(Of DataEnumeration))(value)
            Catch ex As Exception
            End Try
        End If
        Dim html = item.control_types.template

        Dim options As String = ""

        html = html.Replace("{0}", GetLabel(item, label)).Replace("{1}", name.Replace("-", "_")).Replace("{2}", options).Replace("{3}", name)


        Return html
    End Function

    'Public Shared Sub log(ByVal text As String, Optional debug As Boolean = False)
    '    If ConfigurationManager.AppSettings.Get("DEBUG") = "1" Or debug = True Then
    '        System.IO.File.AppendAllText("C:/Debug/BS.txt", text & vbCrLf & vbCrLf)
    '    End If



    'End Sub



    Public Shared Function RadioGroup(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True) As String
        If value Is Nothing Or value = "" Then
            value = item.default_value
        End If
        Dim options As String = ""
        If item.module_items.datatable <> "" Then

        End If
        If item.module_items.dataenum <> "" Then
            For Each o In item.module_items.dataenum.Split(";")
                Dim selected As String = ""
                If value = o Then
                    selected = "selected='selected'"
                End If
                Dim id As String = ""
                Dim v As String = ""


                If o.Contains("|") Then
                    Dim oo = o.Split("|")
                    id = oo(0)
                    v = oo(1)
                Else
                    id = o
                    v = o
                End If
                options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
            Next
        End If

        Dim is_required = ""
        If item.is_required Then
            is_required = "required='required'"

        End If

        If item.readonly Then
            Return String.Format(item.control_types.template, GetLabel(item, label, value), name, options, item.placeholder, "readonly='readonly' " & is_required, item.validation)
        Else
            Return String.Format(item.control_types.template, GetLabel(item, label, value), name, options, item.placeholder, is_required, item.validation)
        End If

    End Function

    Public Shared Function LongText(ByVal item As module_page_items,
                                ByVal name As String,
                                ByVal value As String,
                                Optional label As Boolean = True,
                                Optional properties As String = "") As String
        Try
            If item Is Nothing OrElse item.control_types Is Nothing Then
                Return ""
            End If

            If String.IsNullOrWhiteSpace(value) Then
                value = If(item.default_value, "")
            End If

            Dim contentType As String = DetectLongTextContentType(value)
            Dim themeClass As String = GetLongTextThemeClass(contentType)
            Dim mode As String = GetEditorMode(contentType)
            Dim placeholder As String = If(String.IsNullOrWhiteSpace(item.placeholder),
                                       GetSmartPlaceholder(contentType),
                                       item.placeholder)

            Dim baseAttributes As New List(Of String)

            If item.readonly Then
                baseAttributes.Add("readonly='readonly'")
            End If

            If item.is_required Then
                baseAttributes.Add("required='required'")
            End If

            If Not String.IsNullOrWhiteSpace(item.validation) Then
                baseAttributes.Add(item.validation.Trim())
            End If

            If Not String.IsNullOrWhiteSpace(properties) Then
                baseAttributes.Add(properties.Trim())
            End If

            baseAttributes.Add("class='form-control longtext-dynamic " & themeClass & "'")
            baseAttributes.Add("data-content-type='" & HttpUtility.HtmlAttributeEncode(contentType) & "'")
            baseAttributes.Add("data-editor-mode='" & HttpUtility.HtmlAttributeEncode(mode) & "'")
            baseAttributes.Add("data-smart-ui='true'")
            baseAttributes.Add("data-rows='" & GetSuggestedRows(contentType).ToString() & "'")
            baseAttributes.Add("spellcheck='" & If(IsCodeLikeContent(contentType), "false", "true") & "'")
            baseAttributes.Add("autocomplete='off'")
            baseAttributes.Add("autocorrect='off'")
            baseAttributes.Add("autocapitalize='off'")

            Dim finalAttributes As String = String.Join(" ", baseAttributes)

            Return String.Format(
            item.control_types.template,
            GetLabel(item, label, value),
            name,
            HttpUtility.HtmlEncode(value),
            HttpUtility.HtmlAttributeEncode(placeholder),
            finalAttributes
        )

        Catch ex As Exception
            Return ""
        End Try
    End Function

    Private Shared Function DetectLongTextContentType(ByVal value As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return "text"
        End If

        Dim trimmed As String = value.Trim()

        If IsJson(trimmed) Then Return "json"
        If IsXml(trimmed) Then Return "xml"
        If IsHtml(trimmed) Then Return "html"
        If IsSql(trimmed) Then Return "sql"
        If IsJavaScript(trimmed) Then Return "javascript"
        If IsCSharp(trimmed) Then Return "csharp"
        If IsVBNet(trimmed) Then Return "vb"
        If IsCss(trimmed) Then Return "css"

        If trimmed.Contains(vbCrLf) OrElse trimmed.Contains(vbLf) Then
            Return "multiline-text"
        End If

        Return "text"
    End Function

    Private Shared Function GetLongTextThemeClass(ByVal contentType As String) As String
        Select Case contentType.ToLower()
            Case "json"
                Return "longtext-theme-code longtext-theme-json"
            Case "xml"
                Return "longtext-theme-code longtext-theme-xml"
            Case "html"
                Return "longtext-theme-code longtext-theme-html"
            Case "sql"
                Return "longtext-theme-code longtext-theme-sql"
            Case "javascript"
                Return "longtext-theme-code longtext-theme-js"
            Case "csharp"
                Return "longtext-theme-code longtext-theme-csharp"
            Case "vb"
                Return "longtext-theme-code longtext-theme-vb"
            Case "css"
                Return "longtext-theme-code longtext-theme-css"
            Case "multiline-text"
                Return "longtext-theme-document"
            Case Else
                Return "longtext-theme-plain"
        End Select
    End Function

    Private Shared Function GetEditorMode(ByVal contentType As String) As String
        Select Case contentType.ToLower()
            Case "json" : Return "application/json"
            Case "xml" : Return "application/xml"
            Case "html" : Return "text/html"
            Case "sql" : Return "text/x-sql"
            Case "javascript" : Return "text/javascript"
            Case "csharp" : Return "text/x-csharp"
            Case "vb" : Return "text/x-vb"
            Case "css" : Return "text/css"
            Case Else : Return "text/plain"
        End Select
    End Function

    Private Shared Function GetSmartPlaceholder(ByVal contentType As String) As String
        Select Case contentType.ToLower()
            Case "json"
                Return "Enter or paste JSON content..."
            Case "xml"
                Return "Enter or paste XML content..."
            Case "html"
                Return "Enter or paste HTML markup..."
            Case "sql"
                Return "Enter or paste SQL query..."
            Case "javascript", "csharp", "vb", "css"
                Return "Enter or paste code..."
            Case "multiline-text"
                Return "Enter detailed text..."
            Case Else
                Return "Enter text..."
        End Select
    End Function

    Private Shared Function GetSuggestedRows(ByVal contentType As String) As Integer
        Select Case contentType.ToLower()
            Case "json", "xml", "html", "sql", "javascript", "csharp", "vb", "css"
                Return 18
            Case "multiline-text"
                Return 10
            Case Else
                Return 6
        End Select
    End Function

    Private Shared Function IsCodeLikeContent(ByVal contentType As String) As Boolean
        Select Case contentType.ToLower()
            Case "json", "xml", "html", "sql", "javascript", "csharp", "vb", "css"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Private Shared Function IsJson(ByVal input As String) As Boolean
        Try
            Dim token = JToken.Parse(input)
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Shared Function IsXml(ByVal input As String) As Boolean
        Try
            If Not input.StartsWith("<") Then Return False
            Dim doc As New System.Xml.XmlDocument()
            doc.LoadXml(input)
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Shared Function IsHtml(ByVal input As String) As Boolean
        If String.IsNullOrWhiteSpace(input) Then Return False

        Dim htmlPattern As String = "<(html|head|body|div|span|table|tr|td|form|input|textarea|select|script|style|p|a|ul|li|section|article|header|footer)\b"
        Return Regex.IsMatch(input, htmlPattern, RegexOptions.IgnoreCase)
    End Function

    Private Shared Function IsSql(ByVal input As String) As Boolean
        Dim sqlPattern As String =
        "\b(SELECT|INSERT|UPDATE|DELETE|CREATE|ALTER|DROP|WITH|MERGE|EXEC|BEGIN|COMMIT|ROLLBACK|FROM|WHERE|JOIN|GROUP BY|ORDER BY)\b"
        Return Regex.IsMatch(input, sqlPattern, RegexOptions.IgnoreCase)
    End Function

    Private Shared Function IsJavaScript(ByVal input As String) As Boolean
        Dim jsPattern As String =
        "\b(function|const|let|var|document\.|window\.|=>|JSON\.|console\.log|addEventListener)\b"
        Return Regex.IsMatch(input, jsPattern, RegexOptions.IgnoreCase)
    End Function

    Private Shared Function IsCSharp(ByVal input As String) As Boolean
        Dim csPattern As String =
        "\b(public|private|protected|class|namespace|using|async|await|string|int|bool|var|get;|set;)\b"
        Return Regex.IsMatch(input, csPattern, RegexOptions.IgnoreCase)
    End Function

    Private Shared Function IsVBNet(ByVal input As String) As Boolean
        Dim vbPattern As String =
        "\b(Public|Private|Friend|Class|Module|Function|Sub|ByVal|ByRef|End Function|End Sub|Dim|As String|As Integer|Then|End If)\b"
        Return Regex.IsMatch(input, vbPattern, RegexOptions.IgnoreCase)
    End Function

    Private Shared Function IsCss(ByVal input As String) As Boolean
        Dim cssPattern As String =
        "(\.[a-zA-Z0-9\-_]+\s*\{)|(\#[a-zA-Z0-9\-_]+\s*\{)|([a-zA-Z][a-zA-Z0-9\-_]*\s*\{)|(:\s*[^;]+;)"
        Return Regex.IsMatch(input, cssPattern, RegexOptions.IgnoreCase)
    End Function
    Private Shared Function BeautifyJsonIfNeeded(ByVal value As String) As String
        Try
            If IsJson(value) Then
                Dim parsed = JToken.Parse(value)
                Return parsed.ToString(Formatting.Indented)
            End If
        Catch
        End Try

        Return value
    End Function
    Public Shared Function GetFormControl(ByVal template As String) As String
        Return ""
    End Function

    Public Shared Function GetLabel(ByVal item As module_page_items, ByVal show As Boolean, Optional value As String = Nothing) As String
        Dim label = ""
        Dim required = ""
        If item.is_required Then

            If value Is Nothing Or value = "" Then
                required = " <span style='color: red;'>*</span>"
            End If



        End If
        If show Then
            'If Not item.help Is Nothing Then
            '    If item.help <> "" Then
            '        label = "<div class='form-label'><label class='text-muted'>" & item.help & " " & required & "</label><br/> </div><br/>"
            '    Else
            '        label = "<div class='form-label'><label class='text-muted'>" & item.module_items.name & " " & required & "</label></div>"
            '    End If
            'ElseIf Not item.module_items.help Is Nothing Then
            '    If item.module_items.help <> "" Then
            '        label = "<div class='form-label'><label class='text-muted'>" & item.module_items.help & " " & required & "</label><br/> </div><br/>"
            '    Else
            '        label = "<div class='form-label'><label class='text-muted'>" & item.module_items.name & " " & required & "</label></div>"
            '    End If

            'End If
            label = "<div class='form-label'><label class='text-muted'>" & item.module_items.name & " " & required & "</label></div>"



        End If
        Return label
    End Function

    Public Shared Function CalCulateTime(ByVal postDate As DateTime) As String
        Dim message As String = ""
        Dim currentDate As DateTime = DateTime.Now
        Dim timegap As TimeSpan = currentDate - postDate
        message = String.Concat("", postDate.ToString("MMMM dd, yyyy"), " at ", postDate.ToString("hh:mm tt"))
        If timegap.Days > 365 Then
            message = String.Concat("", (((timegap.Days) / 30) / 12), " years/s ago")
        ElseIf timegap.Days > 31 Then
            message = String.Concat("", ((timegap.Days) / 30), " month/s ago")
        ElseIf timegap.Days > 1 Then
            message = String.Concat("", timegap.Days, " day/s ago")
        ElseIf timegap.Days = 1 Then
            message = "Yesterday"
        ElseIf timegap.Hours >= 2 Then
            message = String.Concat("", timegap.Hours, " hour/s ago")
        ElseIf timegap.Hours >= 1 Then
            message = "An hour ago"
        ElseIf timegap.Minutes >= 60 Then
            message = "More than an hour ago"
        ElseIf timegap.Minutes >= 5 Then
            message = String.Concat("", timegap.Minutes, " minute/s ago")
        ElseIf timegap.Minutes >= 1 Then
            message = "A few minute/s ago"
        Else
            message = "Less than a minute ago"
        End If

        Return message
    End Function

    Public Shared Function GetDate(ByVal d As Object) As String

        Return Date.Parse(d.ToString).ToString("dd MMMM yyyy HH:mm")
    End Function
    Public Shared Function ReguireDelopyment(ByVal m As [module]) As Boolean
        Dim deloy = False
        Dim count = 0
        Try

            Dim conn As New SqlConnection(GetConnectionString(m))
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)

            For Each i In m.module_items
                Dim indb = False
                For Each row As DataRow In dt.Rows
                    If i.database_column = row("Column") Then
                        indb = True
                    End If
                Next row
                If Not indb Then
                    count = count + 1
                End If
            Next i



            conn.Close()
        Catch ex As Exception

        End Try
        If count > 0 Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Shared Function GetConnectionString(Optional m As [module] = Nothing) As String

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
    Public Shared Sub GetModuleReportItem(ByVal m As [module], ByRef html As List(Of String), ByVal db As BSABEntities)

        For Each i In m.module_items
            html.Add(i.name)

            If i.control_types.name = "MODULE" And i.parsable Then
                If Not i.foreign_module_id Is Nothing Then
                    GetModuleReportItem(db.modules.Find(i.foreign_module_id), html, db)
                End If
            End If

        Next

    End Sub



    Public Shared Sub FilterFormForDataTable(ByVal report As system_reports, ByRef html As String, ByVal return_url As String, ByVal session As Dictionary(Of String, Object), ByVal form As Dictionary(Of String, String), ByRef datatable As DataTable)
        Controls.FilterFormForDataTable(report, html, return_url, session, form, datatable)
    End Sub
    Public Shared Function GetFilterFromColumnName(ByVal columnName As String, ByVal filters As List(Of ReportFilter)) As String
        Dim name = columnName
        If Not filters Is Nothing Then
            For Each f In filters
                If f.AliasName = columnName Then
                    name = f.Filter
                End If
            Next
        End If
        Return name
    End Function
    Public Shared Function ParseReportQuery(ByVal datatable As DataTable, ByVal report As system_reports, ByVal query As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As String

        If Not query Is Nothing And query <> "" Then

            Dim where = ""




            If Session.ContainsKey("filter_" & report.id) Then
                where = where & " AND 1=1 "
            Else
                If report.hide_until_search Then
                    where = where & " AND  1=0 "

                Else
                    where = where & " AND  1=1 "
                End If
            End If
            Try
                Dim filters = JsonConvert.DeserializeObject(Of List(Of ReportFilter))(report.filter_fields)
                Dim filtered = False
                For Each c As DataColumn In datatable.Columns

                    Dim filter = GetFilterFromColumnName(c.ColumnName, filters)


                    For Each f In Session

                        If f.Key = "filter_" & report.id.ToString() & "_" & c.ColumnName Then
                            If f.Value <> "" Then
                                where = where & " AND " & filter & " = '" & f.Value & "' "
                                filtered = True
                            End If

                        End If

                        If f.Key = "filter_" & report.id.ToString() & "_" & c.ColumnName & "_to" Then
                            If f.Value <> "" And Session("filter_" & report.id.ToString() & "_" & c.ColumnName & "_from").ToString <> "" Then

                                where = where & " AND ( " & filter & " BETWEEN '" & Session("filter_" & report.id.ToString() & "_" & c.ColumnName & "_from").ToString & "' AND '" & Session("filter_" & report.id.ToString() & "_" & c.ColumnName & "_to").ToString & "' ) "


                                filtered = True
                            End If

                        End If




                        If f.Key = "filter_" & report.id.ToString() & "_" & c.ColumnName & "[]" Then
                            If f.Value <> "" Then
                                where = where & " AND " & filter & " IN("
                                Dim count = 1
                                For Each v In f.Value.ToString.Split(",")
                                    If count = f.Value.ToString.Split(",").Length Then
                                        where = where & "'" & v & "'"
                                    Else
                                        where = where & "'" & v & "',"
                                    End If

                                    count = count + 1
                                Next
                                where = where & ") "
                                filtered = True
                            End If

                        End If

                    Next




                Next


                'If filtered = False Then
                '    If Not report.report_daterange_field Is Nothing Then
                '        If report.report_daterange_field <> "" Then
                '            For Each c As DataColumn In datatable.Columns
                '                If report.report_daterange_field = c.ColumnName Then
                '                    If Not HttpContext.Current.Session("ReportReportingStartDate") Is Nothing And Not HttpContext.Current.Session("ReportReportingEndDate") Is Nothing Then
                '                        Dim filter = GetFilterFromColumnName(c.ColumnName, filters)
                '                        where = where & " AND ( " & filter & " BETWEEN '" & Date.Parse(HttpContext.Current.Session("ReportReportingStartDate")).ToString("yyyy-MM-dd 00:00") & "' AND '" & Date.Parse(HttpContext.Current.Session("ReportReportingEndDate")).ToString("yyyy-MM-dd 23:59") & "' ) "
                '                    End If
                '                End If
                '            Next

                '        End If
                '    End If
                'End If





                If Session.ContainsKey("CURRENT_USER_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                    query = query.Replace("[CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                    query = query.Replace("[CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                End If

                If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                    query = query.Replace("[CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                    query = query.Replace("[CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                End If
                query = query.Replace("[NOW]", DateTime.Now.ToString)
                query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)

                query = query.Replace("[QUERY]", where)

                If Not report.order_by_fields Is Nothing And report.order_by_fields <> "" Then
                    query = query & " ORDER BY " & report.order_by_fields
                End If

                log("RUNTIME Query: " & query & vbCrLf)

                ''Session("CurrentReportQuery") = query

            Catch ex As Exception
                ''log("RUNTIME Query Error: " & ex.Message & vbCrLf)
            End Try

        End If


        Return query

    End Function

    Public Shared Function ParseReportFilterQuery(ByVal datatable As DataTable, ByVal report As system_reports, ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As String

        If Not query Is Nothing And query <> "" Then
            Dim where = " AND 1=1 "
            Try
                Dim filters = JsonConvert.DeserializeObject(Of List(Of ReportFilter))(report.filter_fields)
                Dim filtered = False
                For Each c As DataColumn In datatable.Columns

                    Dim filter = GetFilterFromColumnName(c.ColumnName, filters)


                    For Each f In Session

                        If f.Key = "filter_" & report.id.ToString() & "_" & c.ColumnName Then

                            If Session(f.Key).ToString <> "" Then
                                where = where & " AND " & filter & " = '" & Session(f.Key) & "' "
                                filtered = True
                            End If

                        End If

                        If f.Key = "filter_" & report.id.ToString() & "_" & c.ColumnName & "_to" Then
                            If Session("filter_" & report.id.ToString() & "_" & c.ColumnName & "_to").ToString <> "" And Session("filter_" & report.id.ToString() & "_" & c.ColumnName & "_from").ToString <> "" Then
                                where = where & " AND ( " & filter & " BETWEEN '" & Session("filter_" & report.id.ToString() & "_" & c.ColumnName & "_from").ToString & "' AND '" & Session("filter_" & report.id.ToString() & "_" & c.ColumnName & "_to").ToString & "' ) "
                                filtered = True
                            End If

                        End If




                        If f.Key = "filter_" & report.id.ToString() & "_" & c.ColumnName & "[]" Then
                            If Session(f.Key).ToString <> "" Then
                                where = where & " AND " & filter & " IN("
                                Dim count = 1
                                For Each v In Session(f.Key).ToString.Split(",")
                                    If count = Session(f.Key).ToString.Split(",").Length Then
                                        where = where & "'" & v & "'"
                                    Else
                                        where = where & "'" & v & "',"
                                    End If

                                    count = count + 1
                                Next
                                where = where & ") "
                                filtered = True
                            End If

                        End If

                    Next




                Next



                If filtered = False Then

                End If




                If Session.ContainsKey("CURRENT_USER_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                    query = query.Replace("[CURRENT_USER_ID]", Session("CURRENT_USER_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                    query = query.Replace("[CURRENT_USER_ROLES]", Session("CURRENT_USER_ROLES"))
                End If

                If Session.ContainsKey("CURRENT_USER_PROFILE_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                    query = query.Replace("[CURRENT_USER_PROFILE_ID]", Session("CURRENT_USER_PROFILE_ID"))
                End If
                If Session.ContainsKey("CURRENT_USER_ENTITY_ID") Then
                    query = query.Replace("[RUNTIME:CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                    query = query.Replace("[CURRENT_USER_ENTITY_ID]", Session("CURRENT_USER_ENTITY_ID"))
                End If
                query = query.Replace("[NOW]", DateTime.Now.ToString)
                query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)


                'query = query.Replace("[module_id]", m.id.ToString())
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")
                'query = query.Replace("[]", "")

                query = query.Replace("[QUERY]", where)

                log("RUNTIME Filter Query: " & query & vbCrLf)



            Catch ex As Exception
                log("RUNTIME Query Error: " & ex.Message & vbCrLf)
                log("RUNTIME Query Error: " & ex.StackTrace & vbCrLf)
            End Try

        End If


        Return query

    End Function








    Public Shared Function ParseReportQuery(ByVal datatable As DataTable, ByVal report As module_pages, ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As String

        If Not query Is Nothing And query <> "" Then
            If Session.ContainsKey("filter_page_" & report.id.ToString()) Then
                query = query & " WHERE 1=1 "
            Else
                If report.hide_until_search Then
                    query = query & " WHERE 1=0 "

                Else
                    query = query & " WHERE 1=1 "

                    ''Apply Portal Dealer Filter

                End If
            End If
            Try

                For Each c As DataColumn In datatable.Columns
                    For Each f In Session

                        If f.Key = "filter_page_" & report.id.ToString() & "_" & c.ColumnName Then
                            If f.Value.ToString <> "" Then
                                query = query & " AND " & c.ColumnName & " = '" & f.Value & "' "
                            End If

                        End If

                        If f.Key = "filter_page_" & report.id.ToString() & "_" & c.ColumnName & "_to" Then
                            If Session("filter_page_" & report.id.ToString() & "_" & c.ColumnName & "_to").ToString <> "" And Session("filter_page_" & report.id.ToString() & "_" & c.ColumnName & "_from").ToString <> "" Then
                                query = query & " AND ( " & c.ColumnName & " BETWEEN '" & Session("filter_page_" & report.id.ToString() & "_" & c.ColumnName & "_from").ToString & "' AND '" & Session("filter_page_" & report.id.ToString() & "_" & c.ColumnName & "_to").ToString & "' ) "
                            End If

                        End If




                        If f.Key = "filter_page_" & report.id.ToString() & "_" & c.ColumnName & "[]" Then
                            If f.Value.ToString <> "" Then
                                query = query & " AND " & c.ColumnName & " IN("
                                Dim count = 1
                                For Each v In f.Value.ToString.Split(",")
                                    If count = f.Value.ToString.Split(",").Length Then
                                        query = query & "'" & v & "'"
                                    Else
                                        query = query & "'" & v & "',"
                                    End If

                                    count = count + 1
                                Next
                                query = query & ") "
                            End If

                        End If

                    Next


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
                log("RUNTIME Query Error: " & ex.Message & vbCrLf)
            End Try

        End If


        query = query.Replace("[RUNTIME:CURRENT_USER_ID]", System.Web.HttpContext.Current.Session("CURRENT_USER_ID"))
        query = query.Replace("[RUNTIME:CURRENT_USER_ROLES]", System.Web.HttpContext.Current.Session("CURRENT_USER_ROLES"))
        query = query.Replace("[NOW]", DateTime.Now.ToString)
        query = query.Replace("[RUNTIME:NOW]", DateTime.Now.ToString)



        Return query

    End Function



    Public Shared Sub ShowReportTable(ByVal db As BSABEntities, ByVal title As String, ByVal report As system_reports, ByVal return_url As String, ByRef Response As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional tableCC As String = "table table-striped table-hover table-framed datatable-button-html5-columns")
        Dim html As String = ""


        Dim items As New List(Of DataColumn)
        Dim dick As New List(Of String)
        dick.Add("created_by")
        dick.Add("date_created")
        dick.Add("updated_by")
        dick.Add("date_updated")
        dick.Add("is_sync")
        dick.Add("is_deleted")
        dick.Add("entity_id")
        dick.Add("note")
        dick.Add("date_deleted")
        dick.Add("deleted_by")
        dick.Add("child_data")
        dick.Add("child_module")
        For Each i As DataColumn In data.Columns

            Dim show = True
            For Each ii In dick
                If i.ColumnName = ii Then
                    show = False
                End If

            Next
            If show Then
                items.Add(i)
            End If

        Next
        Dim drows As DataTable = Nothing
        Dim drowCount = 0

        Dim matrixGroups As New List(Of String)
        Dim matrixGroupsCount = 0
        If True Then
            Dim data_id = ""

            If Session.ContainsKey("filter_" & report.id.ToString()) Then
                Response = Response & ("<a href='/Action/Index?actionName=clear-filter&data=" & report.id.ToString() & "&return_url=" & return_url & "'  type='button' class='btn btn-sm btn-danger'> Clear Filter</a> ")
            End If

            'If IsAdmin(db) Then
            '    Response = Response & ("<button data-toggle='modal' data-target='#about_report_" & report.id.ToString() & "' role='button' aria-expanded='false' aria-controls='collapseExample' type='button' class='btn btn-sm btn-primary'> SQL</button> ")

            '    Response = Response & (ModalForm(db.module_pages.FirstOrDefault(Function(f) f.name = "Query Designer"), "Report Editor: " & report.report_name, "Editor_" & report.id, "Editor_" & report.id, HttpContext.Current.Request.Url.AbsoluteUri, "Report Editor", "icon-database-edit2", "btn btn-sm btn-primary", DatabaseHelp.GetModuleData(db.module_pages.FirstOrDefault(Function(f) f.name = "Query Designer").module, report.id)))

            'End If
            'Response = Response  & ("<button  data-toggle='collapse' data-target='#collapseExample' role='button' aria-expanded='false' aria-controls='collapseExample' type='button' class='btn btn-sm btn-primary'>Filter</button> ")
            Response = Response & (" <a href='/Action/DownloadReport/?data=" & report.id.ToString() & "' type='button' class='btn btn-sm btn-primary csv'><i class='icon-file-excel'></i> Export </a> ")



            Response = Response & ("" & vbCrLf)


            Response = Response & ("<div class='table-responsive'>" & vbCrLf)
            Response = Response & (" <table id='report'  class='table table-striped table-hover table-framed'>" & vbCrLf)
            Dim rowspan = ""
            If Not report.matrix_query Is Nothing And Not report.matrix_group_columns Is Nothing Then
                If report.matrix_query <> "" And report.matrix_group_columns <> "" Then
                    matrixGroups = GetMatrixColumGroup(data, report, Session, Form)
                    matrixGroupsCount = GetMatrixColumGroupNumber(data, report, Session, Form)
                    rowspan = "rowspan='2'"
                End If

            End If

            Response = Response & ("<thead>" & vbCrLf)
            Response = Response & ("<tr>" & vbCrLf)
            'If report.show_details = True Then
            '    Response = Response & ("<th rowspan='" & rowspan & "'></th>")
            'End If




            For Each i In items

                If Not report.table_display_fields Is Nothing And report.table_display_fields <> "" Then
                    For Each dt In report.table_display_fields.Split(",")
                        If i.ToString = dt Then
                            Response = Response & ("<th " & rowspan & ">" & Helper.GetColumnLabel(i.ToString) & "</th>" & vbCrLf)
                        End If
                    Next
                Else
                    Response = Response & ("<th " & rowspan & ">" & Helper.GetColumnLabel(i.ToString) & "</th>" & vbCrLf)
                End If
            Next

            If Not report.matrix_query Is Nothing And Not report.matrix_group_columns Is Nothing Then
                If report.matrix_query <> "" And report.matrix_group_columns <> "" Then
                    For Each mr In matrixGroups
                        Response = Response & ("<th style='color: white;background-color: #967B22' rowspan='1' colspan=" & matrixGroupsCount.ToString() & ">" & Helper.GetColumnLabel(mr) & "</th>" & vbCrLf)
                    Next
                End If
            End If



            Response = Response & ("</tr>" & vbCrLf)


            If Not report.matrix_query Is Nothing And Not report.matrix_group_columns Is Nothing Then
                If report.matrix_query <> "" And report.matrix_group_columns <> "" Then
                    Response = Response & ("<tr>" & vbCrLf)
                    For Each mr In matrixGroups
                        For Each mrd In GetMatrixDataColum(data, report, Session, Form)
                            Response = Response & ("<th rowspan='1'>" & Helper.GetColumnLabel(mrd) & "</th>" & vbCrLf)
                        Next
                    Next
                    Response = Response & ("</tr>" & vbCrLf)

                End If
            End If






            Response = Response & ("</thead>" & vbCrLf)
            Response = Response & ("<tbody id='card-table-body'>" & vbCrLf)
        Else

        End If

        If Not data Is Nothing Then
            Dim count = 0
            For Each row As DataRow In data.Rows
                count = count + 1

                Dim link = ""
                If Not report.report_link Is Nothing And report.report_link <> "" Then
                    link = report.report_link

                    For Each ic As DataColumn In items
                        If Not IsDBNull(row(ic.ColumnName)) Then
                            link = link.Replace("[" & ic.ColumnName & "]", row(ic.ColumnName).ToString)
                        End If

                    Next



                End If

                Response = Response & ("<tr>" & vbCrLf)

                'If report.show_details = True Then
                '    Response = Response & ("<td>")
                '    Response = Response & ("<button type='button' class='btn btn-primary' data-toggle='modal' data-target='#show_record_" & report.id.ToString() & "_" & count & "'> <i class='icon-eye2  ml-2'></i></button>")

                '    Response = Response & ("<div id='show_record_" & report.id.ToString() & "_" & count & "' class='modal fade' tabindex='-1'>")
                '    Response = Response & ("<div class='modal-dialog modal-dialog-centered'>")
                '    Response = Response & ("<div class='modal-content'>")
                '    Response = Response & ("<div class='modal-header'>")
                '    Response = Response & ("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Show Record: " & report.report_name & " </h5>")
                '    Response = Response & ("<button type='button' class='close' data-dismiss='modal'>&times;</button>")
                '    Response = Response & ("</div>")
                '    Response = Response & ("<div class='modal-body'>")
                '    For Each i As DataColumn In items
                '        Dim value = ""
                '        Dim v = row(i.ColumnName)
                '        If Not IsDBNull(v) Then

                '            Dim vv = v.ToString()

                '            If i.DataType.ToString = "System.Decimal" Then
                '                value = Decimal.Parse(vv).ToString("N2")
                '            ElseIf i.DataType.ToString = "System.Date" Then
                '                value = Date.Parse(vv).ToString("dd MMM yyyy")
                '            ElseIf i.DataType.ToString = "System.DateTime" Then
                '                value = Date.Parse(vv).ToString("dd MMM yyyy hh:mm:ss")

                '            Else
                '                value = vv
                '            End If

                '        End If

                '        Response = Response & ("<div>")
                '        Response = Response & ("<label class='' style='font-color: #ccc;font-size: 11px;'>" & Helper.GetColumnLabel(i.ColumnName) & "</label><br/>")
                '        Response = Response & ("<h6 class='hstack gap-2 justify-content-between mb-1'>" & value & "</h6>")


                '        Response = Response & ("</div>")




                '    Next
                '    Response = Response & ("</div>")
                '    Response = Response & ("<div class='modal-footer'>")
                '    Response = Response & ("<button class='btn btn-link' data-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                '    Response = Response & ("</div>")
                '    Response = Response & ("</div>")
                '    Response = Response & ("</div>")
                '    Response = Response & ("</div>")
                '    Response = Response & ("</td>")
                'End If




                Dim linked = False
                For Each i As DataColumn In items
                    Dim value = ""
                    Dim v = row(i.ColumnName)
                    If Not IsDBNull(v) Then
                        Dim vv = v.ToString()
                        If i.DataType.ToString = "System.Decimal" Then
                            value = Decimal.Parse(vv).ToString("N2")
                        ElseIf i.DataType.ToString = "System.Date" Then
                            value = Date.Parse(vv).ToString("dd MMM yyyy")
                        ElseIf i.DataType.ToString = "System.DateTime" Then
                            value = Date.Parse(vv).ToString("dd MMM yyyy hh:mm:ss")

                        Else
                            value = vv
                        End If

                    End If
                    If Not report.table_display_fields Is Nothing And report.table_display_fields <> "" Then
                        For Each dt In report.table_display_fields.Split(",")
                            If i.ToString = dt Then
                                Response = Response & ("<td class='report-table-value'>")

                                If linked = False Then
                                    Response = Response & ("<a target='_blank' href='" & link & "'><strong>" & value & "</strong></a>")
                                    linked = True
                                Else
                                    Response = Response & (GetStyling(value, i.ColumnName, report))
                                End If



                                Response = Response & ("</td>" & vbCrLf)
                            End If
                        Next
                    Else
                        Response = Response & ("<td class='report-table-value'>")
                        If linked = False Then
                            Response = Response & ("<a target='_blank' href='" & link & "'><strong>" & value & "</strong></a>")
                            linked = True
                        Else
                            Response = Response & (GetStyling(value, i.ColumnName, report))
                        End If


                        Response = Response & ("</td>" & vbCrLf)
                    End If






                Next


                ''Parse Matrix Query
                If Not report.matrix_query Is Nothing And report.matrix_query <> "" Then

                    If Not matrixGroups Is Nothing Then
                        Dim mgCount = 0
                        For Each mg In matrixGroups
                            Dim mq = Helper.ParseQueryHtml(Nothing, row, report.matrix_query, Session, Form)

                            Dim matrixData = DatabaseHelp.GetQueryDatatable(mq)

                            If Not matrixData Is Nothing Then
                                Dim rows = matrixData.Rows
                                Try
                                    Dim r = rows(mgCount)
                                    For Each c As DataColumn In r.Table.Columns

                                        If c.ColumnName <> report.matrix_group_columns Then

                                            If mg = r(report.matrix_group_columns) Then
                                                Dim value = ""
                                                Dim v = r(c.ColumnName)

                                                If Not IsDBNull(v) Then
                                                    Dim vv = v.ToString()
                                                    If c.DataType.ToString = "System.Decimal" Then
                                                        value = Decimal.Parse(vv).ToString("N2")
                                                    ElseIf c.DataType.ToString = "System.Date" Then
                                                        value = Date.Parse(vv).ToString("dd MMM yyyy")
                                                    ElseIf c.DataType.ToString = "System.DateTime" Then
                                                        value = Date.Parse(vv).ToString("dd MMM yyyy hh:mm:ss")

                                                    Else
                                                        value = vv
                                                    End If

                                                    Response = Response & ("<td>" & GetStyling(value, c.ColumnName, report) & "</td>")
                                                Else
                                                    Response = Response & ("<td></td>")

                                                End If
                                            End If

                                        End If


                                    Next
                                Catch ex As Exception
                                    For mrg = 0 To matrixGroupsCount
                                        Response = Response & ("<td></td>")
                                    Next
                                End Try





                            End If

                            mgCount = mgCount + 1
                        Next


                    End If





                End If


                Response = Response & ("</tr>" & vbCrLf)
            Next row
        End If

        Response = Response & ("</tbody>" & vbCrLf)

        Response = Response & ("</table>" & vbCrLf)
        Response = Response & ("</div>" & vbCrLf)

    End Sub

    Public Shared Function ShowDataTable(ByVal db As BSABEntities, ByVal m As [module], ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional tableCC As String = "table table-striped table-hover table-framed datatable-button-html5-columns") As String
        Dim Response As String = ""


        Dim items As New List(Of DataColumn)
        Dim dick As New List(Of String)
        dick.Add("id")
        dick.Add("created_by")
        dick.Add("date_created")
        dick.Add("updated_by")
        dick.Add("date_updated")
        dick.Add("is_sync")
        dick.Add("is_deleted")
        dick.Add("entity_id")
        dick.Add("note")
        dick.Add("date_deleted")
        dick.Add("deleted_by")
        dick.Add("child_data")
        dick.Add("child_module")
        For Each i As DataColumn In data.Columns

            Dim show = True
            For Each ii In dick
                If i.ColumnName = ii Then
                    show = False
                End If

            Next
            If show Then
                items.Add(i)
            End If

        Next
        Dim drows As DataTable = Nothing
        Dim drowCount = 0

        Dim matrixGroups As New List(Of String)
        Dim matrixGroupsCount = 0
        If True Then
            Dim data_id = ""

            'If IsAdmin(db) Then
            '    Response = Response & ("<button data-toggle='modal' data-target='#about_report_" & report.id.ToString() & "' role='button' aria-expanded='false' aria-controls='collapseExample' type='button' class='btn btn-sm btn-primary'> SQL</button> ")

            '    Response = Response & (ModalForm(db.module_pages.FirstOrDefault(Function(f) f.name = "Query Designer"), "Report Editor: " & report.report_name, "Editor_" & report.id, "Editor_" & report.id, HttpContext.Current.Request.Url.AbsoluteUri, "Report Editor", "icon-database-edit2", "btn btn-sm btn-primary", DatabaseHelp.GetModuleData(db.module_pages.FirstOrDefault(Function(f) f.name = "Query Designer").module, report.id)))

            'End If
            'Response = Response  & ("<button  data-toggle='collapse' data-target='#collapseExample' role='button' aria-expanded='false' aria-controls='collapseExample' type='button' class='btn btn-sm btn-primary'>Filter</button> ")


            Response = Response & ("" & vbCrLf)


            Response = Response & ("<div class='table-responsive' style='overflow: scroll;'>" & vbCrLf)
            Response = Response & (" <table id='report'  class='table table-striped table-hover table-framed'>" & vbCrLf)
            Dim rowspan = ""
            Response = Response & ("<thead>" & vbCrLf)
            Response = Response & ("<tr>" & vbCrLf)

            For Each i In items
                Response = Response & ("<th " & rowspan & ">" & Helper.GetColumnLabel(i.ToString) & "</th>" & vbCrLf)
            Next

            Response = Response & ("</tr>" & vbCrLf)
            Response = Response & ("</thead>" & vbCrLf)
            Response = Response & ("<tbody id='card-table-body'>" & vbCrLf)
        Else

        End If

        If Not data Is Nothing Then
            Dim count = 0
            For Each row As DataRow In data.Rows
                count = count + 1

                Dim link = ""
                Response = Response & ("<tr>" & vbCrLf)

                Dim linked = False
                For Each i As DataColumn In items
                    Dim value = ""
                    Dim v = row(i.ColumnName)
                    If Not IsDBNull(v) Then
                        Dim vv = v.ToString()
                        If i.DataType.ToString = "System.Decimal" Then
                            value = Decimal.Parse(vv).ToString("N2")
                        ElseIf i.DataType.ToString = "System.Date" Then
                            value = Date.Parse(vv).ToString("dd MMM yyyy")
                        ElseIf i.DataType.ToString = "System.DateTime" Then
                            value = Date.Parse(vv).ToString("dd MMM yyyy hh:mm:ss")

                        Else
                            value = vv
                        End If

                    End If
                    Response = Response & ("<td class='report-table-value'>")
                    If linked = False Then
                        Response = Response & ("<a target='_blank' href='/Module/Details/?id=" & Helper.Getbase64Url(m.id.ToString(), row("id").ToString()) & "'><strong>" & value & "</strong></a>")
                        linked = True
                    Else
                        Response = Response & (value)
                    End If


                    Response = Response & ("</td>" & vbCrLf)






                Next



                Response = Response & ("</tr>" & vbCrLf)
            Next row
        End If

        Response = Response & ("</tbody>" & vbCrLf)

        Response = Response & ("</table>" & vbCrLf)
        Response = Response & ("</div>" & vbCrLf)


        Return Response
    End Function

    Public Shared Function GetMatrixColumGroup(ByVal datatable As DataTable, ByVal report As system_reports, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As List(Of String)
        Dim list As New List(Of String)

        For Each r As DataRow In datatable.Rows

            Dim matrixDataTable = Helper.GetQueryDataTable(Helper.ParseQueryHtml(Nothing, r, report.matrix_query, Session, Form))

            If Not matrixDataTable Is Nothing Then
                For Each mr In matrixDataTable.Rows
                    If Not IsDBNull(mr(report.matrix_group_columns)) Then
                        list.Add(mr(report.matrix_group_columns).ToString())
                    End If

                Next
            End If

            Exit For
        Next

        Return list
    End Function
    Public Shared Function GetMatrixDataColum(ByVal datatable As DataTable, ByVal report As system_reports, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As List(Of String)
        Dim list As New List(Of String)

        For Each r As DataRow In datatable.Rows

            Dim matrixDataTable = Helper.GetQueryDataTable(Helper.ParseQueryHtml(Nothing, r, report.matrix_query, Session, Form))

            If Not matrixDataTable Is Nothing Then
                For Each c As DataColumn In matrixDataTable.Columns
                    If c.ColumnName <> report.matrix_group_columns Then
                        list.Add(c.ColumnName)
                    End If

                Next
            End If

            Exit For
        Next

        Return list
    End Function

    Public Shared Function GetMatrixColumGroupNumber(ByVal datatable As DataTable, ByVal report As system_reports, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As Integer
        Dim count = 0

        For Each r As DataRow In datatable.Rows

            Dim matrixDataTable = Helper.GetQueryDataTable(Helper.ParseQueryHtml(Nothing, r, report.matrix_query, Session, Form))

            If Not matrixDataTable Is Nothing Then

                count = matrixDataTable.Columns.Count


            End If

            Exit For
        Next

        Return count - 1
    End Function

    Public Shared Function GetStyling(ByVal value As String, ByVal columnName As String, ByVal report As system_reports) As String
        If Not report.report_styling Is Nothing And report.report_styling <> "" Then
            Try
                Dim styles = JsonConvert.DeserializeObject(Of List(Of ReportStyle))(report.report_styling)
                If Not styles Is Nothing Then
                    If styles.Count > 0 Then
                        For Each s In styles
                            If s.ColumnName = columnName Then
                                For Each ss In s.Styling
                                    If ss.Value = value Then

                                        value = ss.Style.Replace("[Value]", value)
                                    End If
                                Next
                            End If
                        Next
                    End If
                End If
            Catch ex As Exception
                value = value & ": " & ex.Message
            End Try
        End If
        Return value
    End Function


End Class

Public Class Validation
    Public Condition As String
    Public Display As String
    Public Type As String
    <JsonIgnore>
    Public Validated As Boolean
End Class

Public Class DataEnumeration
    Public Key As String
    Public Value As String
End Class
