
Imports System.Data
Imports System.Web
Imports BSAB_RegulatGen.Helper
Imports BSAB_RegulatGen.BuilderHelper
Imports Microsoft
Imports System.Web.UI
Imports System.Data.Entity.Core
Imports Newtonsoft.Json

Public Class Controls


    Public Shared Sub FilterModal(ByVal m As [module], ByVal page As String, ByRef html As String, ByVal return_url As String, ByRef datatablase As DataTable, ByVal Session As Dictionary(Of String, Object))
        Dim action As String = "PostAjax/"
        html = html & "<a type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#filter-" & m.id.ToString() & "'><i class='icon-filter3 ml-2'></i> Filter</a>"
        html = html & "<div id='filter-" & m.id.ToString() & "' class='modal fade' tabindex='-1'>"
        html = html & "<div class='modal-dialog'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>Filter " & m.name & "</h5>"
        html = html & "<button id='modal-form-" & m.id.ToString() & "' type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"
        FilterForm2(m, page, html, return_url, datatablase, Session)
        html = html & "</div>"

        html = html & "<div class='modal-footer'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"

    End Sub
    Public Shared Sub FilterModalHtml(ByVal m As [module], ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal page As String, ByRef html As String, ByVal return_url As String, ByVal datatablase As DataTable)
        Dim action As String = "PostAjax/"
        html = html & "<a type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#filter-" & m.id.ToString() & "'><i class='icon-filter3 ml-2'></i> Filter</a>"
        html = html & "<div id='filter-" & m.id.ToString() & "' class='modal fade' tabindex='-1'>"
        html = html & "<div class='modal-dialog'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>Filter " & m.name & "</h5>"
        html = html & "<button id='modal-form-" & m.id.ToString() & "' type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"
        FilterForm2Html(m, Session, Form, page, html, return_url, datatablase)
        html = html & "</div>"

        html = html & "<div class='modal-footer'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"

    End Sub

    Public Shared Sub ImportModal(ByVal m As [module], ByVal page As String, ByRef html As String, ByVal return_url As String)
        Dim action As String = "PostAjax/"
        html = html & "<a type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#import-" & m.id.ToString() & "'><i class='icon-download4  ml-2'></i> Import</a>"
        html = html & "<div id='import-" & m.id.ToString() & "' class='modal fade' tabindex='-1'>"
        html = html & "<div class='modal-dialog'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>Filter " & m.name & "</h5>"
        html = html & "<button id='modal-form-" & m.id.ToString() & "' type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"
        ImportForm2(m, page, html, return_url)
        html = html & "</div>"

        html = html & "<div class='modal-footer'>"
        html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>Close</button>"

        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"

    End Sub



    Public Shared Sub FilterForm(ByVal m As [module], ByVal page As String, ByRef html As String, ByVal return_url As String, ByRef datatable As DataTable, ByVal Session As Dictionary(Of String, Object))
        Dim action As String = "SearchAjax/"
        html = html & "<div class='card'><div class='card-header header-elements-inline'><h6> " & m.name & "</h6>"
        html = html & "<div class='header-elements'><div class='list-icons'>"
        html = html & "<a class='list-icons-item' data-action='collapse'></a>"
        html = html & "<a target='' href='Viewer?filter&module=" & m.id.ToString() & "' class='list-icons-item' ><i class='icon-list-unordered '></i> " & "</a>"


        html = html & "<a class='list-icons-item' data-action='fullscreen'></a>"

        html = html & "</div></div></div>"

        html = html & "<div runat='server' id='form-" & m.id.ToString() & "' class='card-body'>"

        html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & m.id.ToString() & "' onSubmit='event.preventDefault(); return searchAjax(this, """ & m.id.ToString() & """, ""modal-form-" & m.id.ToString() & """);'>"


        For Each i In m.module_items
            If i.control_types.name = "MODULE" Then
                html = html & ModuleControlFilter(i, i.slug & "" & i.id.ToString(), "", Session, datatable, Nothing, True)
            End If
            If i.control_types.name = "DROPDOWN" Then
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), "", Nothing, True)
            End If

            If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), "", Nothing, True)
            End If

            If i.control_types.name = "DATE" Then
                html = html & DateControlFilter(i, i.slug & "" & i.id.ToString(), "", Nothing, True)
            End If

            If i.control_types.name = "SHORT-TEXT" Then
                html = html & ShortTextControlFilter(i, i.database_column, "", True, True)
            End If
        Next

        html = html & BuilderHelper.Hidden2("module", m.id.ToString())
        html = html & BuilderHelper.Hidden2("page", page)
        html = html & BuilderHelper.Hidden2("start", "")
        html = html & BuilderHelper.Hidden2("end", Helper.GetAppSetting("PAGINATION_MAX"))
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='filter-submit-" & m.id.ToString() & "' type='submit'  class='btn btn-light   border-2'> <i id='form-" & m.id.ToString() & "-button-icon' class='icon-search4 ml-2'></i> Search " & m.name & " </button></div>"

        html = html + "</form>"


        html = html & "</div>"






        html = html & "</div>"


    End Sub


    Public Shared Sub FilterForm2(ByVal m As [module], ByVal page As String, ByRef html As String, ByVal return_url As String, ByRef datatablase As DataTable, ByVal Session As Dictionary(Of String, Object))
        Dim action As String = "SearchAjax/"
        html = html & "<div class='card'><div class='card-header header-elements-inline'><h6> " & m.name & "</h6>"
        html = html & "<div class='header-elements'><div class='list-icons'>"
        html = html & "<a class='list-icons-item' data-action='collapse'></a>"
        html = html & "<a target='' href='Viewer?filter&module=" & m.id.ToString() & "' class='list-icons-item' ><i class='icon-list-unordered '></i> " & "</a>"


        html = html & "<a class='list-icons-item' data-action='fullscreen'></a>"

        html = html & "</div></div></div>"

        html = html & "<div runat='server' id='form-" & m.id.ToString() & "' class='card-body'>"

        html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & m.id.ToString() & "' >"


        For Each i In m.module_items
            Dim value = ""


            If i.control_types.name = "MODULE" Then
                If Not HttpContext.Current.Session("Search_" & i.database_column & "[]") Is Nothing Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = HttpContext.Current.Session("Search_" & i.database_column & "[]")
                End If
                html = html & ModuleControlFilter(i, i.slug & "" & i.id.ToString(), value, Session, datatablase)
            End If
            If i.control_types.name = "DROPDOWN" Then
                If Not HttpContext.Current.Session("Search_" & i.database_column & "[]") Is Nothing Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = HttpContext.Current.Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                If Not HttpContext.Current.Session("Search_" & i.database_column & "[]") Is Nothing Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = HttpContext.Current.Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "DATE" Then
                log("Search_" & i.database_column & "1" & " found in session")
                value = HttpContext.Current.Session("Search_" & i.database_column & "1")
                log("Search_" & i.database_column & "2" & " found in session")
                value = HttpContext.Current.Session("Search_" & i.database_column & "2")
                html = html & DateControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "SHORT-TEXT" Then
                log("Search_" & i.database_column & "" & " found in session")
                value = HttpContext.Current.Session("Search_" & i.database_column & "")
                html = html & ShortTextControlFilter(i, i.database_column, value, True, True)
            End If
        Next

        html = html & BuilderHelper.Hidden2("module", m.id.ToString())
        html = html & BuilderHelper.Hidden2("page", page)
        html = html & BuilderHelper.Hidden2("pagination", "1")
        html = html & BuilderHelper.Hidden2("start", "")
        html = html & BuilderHelper.Hidden2("end", Helper.GetAppSetting("PAGINATION_MAX"))
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='filter-submit-" & m.id.ToString() & "' type='submit'  class='btn btn-light   border-2'> <i id='form-" & m.id.ToString() & "-button-icon' class='icon-search4 ml-2'></i> Search " & m.name & " </button></div>"

        html = html + "</form>"


        html = html & "</div>"






        html = html & "</div>"


    End Sub


    Public Shared Sub FilterForm2Html(ByVal m As [module], ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal page As String, ByRef html As String, ByVal return_url As String, ByVal datatablase As DataTable)
        Dim action As String = "/SearchAjax/"
        html = html & "<div class='card'>"

        html = html & "<div runat='server' id='form-" & m.id.ToString() & "' class='card-body'>"

        html = html & "<form  action='" & action & "' method='POST' id='form-" & m.id.ToString() & "' >"


        For Each i In m.module_items
            Dim value = ""


            If i.control_types.name = "MODULE" Then
                If Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & ModuleControlFilter(i, i.slug & "" & i.id.ToString(), value, Session, datatablase)
            End If
            If i.control_types.name = "DROPDOWN" Then
                If Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                If Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "DATE" Then
                log("Search_" & i.database_column & "1" & " found in session")
                If Session.ContainsKey("Search_" & i.database_column & "1") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "1")
                End If

                log("Search_" & i.database_column & "2" & " found in session")
                If Session.ContainsKey("Search_" & i.database_column & "2") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "2")
                End If
                html = html & DateControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "SHORT-TEXT" Then
                log("Search_" & i.database_column & "" & " found in session")
                If Session.ContainsKey("Search_" & i.database_column & "") Then
                    value = Session("Search_" & i.database_column & "")
                End If

                html = html & ShortTextControlFilter(i, i.database_column, value, True, True)
            End If
        Next

        html = html & BuilderHelper.Hidden2("module", m.id.ToString())
        html = html & BuilderHelper.Hidden2("page", page)
        html = html & BuilderHelper.Hidden2("pagination", "1")
        html = html & BuilderHelper.Hidden2("start", "")
        html = html & BuilderHelper.Hidden2("end", Helper.GetAppSetting("PAGINATION_MAX"))
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='filter-submit-" & m.id.ToString() & "' type='submit'  class='btn btn-light   border-2'> <i id='form-" & m.id.ToString() & "-button-icon' class='icon-search4 ml-2'></i> Search " & m.name & " </button></div>"

        html = html + "</form>"


        html = html & "</div>"






        html = html & "</div>"


    End Sub

    Public Shared Sub FilterForm2HtmlOnly(ByVal m As [module], ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal page As String, ByRef html As String, ByVal return_url As String, ByVal datatablase As DataTable)
        Dim action As String = "/SearchAjax/"
        html = html & "<div class='card'>"

        html = html & "<div runat='server' id='form-" & m.id.ToString() & "' class='card-body'>"

        html = html & "<form  action='" & action & "' method='POST' id='form-" & m.id.ToString() & "' onSubmit='event.preventDefault(); return searchFormAjax(this,""SearchContainer"",""" & return_url.Replace("Search", "SearchResult") & """);'>"


        For Each i In m.module_items
            Dim value = ""


            If i.control_types.name = "MODULE" Then
                If Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & ModuleControlFilter(i, i.slug & "" & i.id.ToString(), value, Session, datatablase)
            End If
            If i.control_types.name = "DROPDOWN" Then
                If Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                If Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "DATE" Then
                log("Search_" & i.database_column & "1" & " found in session")
                If Session.ContainsKey("Search_" & i.database_column & "1") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "1")
                End If

                log("Search_" & i.database_column & "2" & " found in session")
                If Session.ContainsKey("Search_" & i.database_column & "2") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "2")
                End If
                html = html & DateControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
            End If

            If i.control_types.name = "SHORT-TEXT" Then
                log("Search_" & i.database_column & "" & " found in session")
                If Session.ContainsKey("Search_" & i.database_column & "") Then
                    value = Session("Search_" & i.database_column & "")
                End If

                html = html & ShortTextControlFilter(i, i.database_column, value, True, True)
            End If
        Next

        html = html & BuilderHelper.Hidden2("module", m.id.ToString())
        html = html & BuilderHelper.Hidden2("page", page)
        html = html & BuilderHelper.Hidden2("pagination", "1")
        html = html & BuilderHelper.Hidden2("start", "")
        html = html & BuilderHelper.Hidden2("end", Helper.GetAppSetting("PAGINATION_MAX"))
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='filter-submit-" & m.id.ToString() & "' type='submit'  class='btn btn-light   border-2'> <i id='form-" & m.id.ToString() & "-button-icon' class='icon-search4 ml-2'></i> Search " & m.name & " </button></div>"

        html = html + "</form>"


        html = html & "</div>"






        html = html & "</div>"


    End Sub

    Public Shared Sub FilterForm2Block(ByVal m As [module], ByVal p As module_pages, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal page As String, ByRef html As String, ByVal return_url As String, ByVal datatablase As DataTable)
        Dim action As String = "/SearchAjax/"
        html = html & "<div class='card'>"

        html = html & "<div runat='server' id='form-" & m.id.ToString() & "' class='card-body'>"

        html = html & "<form  action='" & action & "' method='POST' id='form-" & m.id.ToString() & "' onSubmit='event.preventDefault(); return searchFormAjax(this,""SearchContainer"",""" & return_url.Replace("Search", "SearchResult") & """,""" & m.id.ToString() & """);'>"
        html = html & "<div class='col-md-12'>"
        html = html & "<div class='row'>"

        For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
            Dim value = ""


            If i.control_types.name = "MODULE" Then
                html = html & "<div class='col-md-4'>"
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & ModuleControlFilter(i, i.slug & "" & i.id.ToString(), value, Session, datatablase)
                html = html & "<br/></div>"
            End If
            If i.control_types.name = "DROPDOWN" Then
                html = html & "<div class='col-md-4'>"
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
                html = html & "<br/></div>"
            End If

            If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                html = html & "<div class='col-md-4'>"
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "[]") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    value = Session("Search_" & i.database_column & "[]")
                End If
                html = html & DropdownControlFilter(i, i.slug & "" & i.id.ToString(), value, Nothing, True)
                html = html & "<br/></div>"
            End If

            If i.control_types.name = "DATE" Or i.control_types.name = "DATETIME" Then
                Dim v1 = ""
                Dim v2 = ""
                html = html & "<div class='col-md-4'>"
                log("Search_" & i.database_column & "1" & " found in session")
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "1") Then
                    log("Search_" & i.database_column & "" & " found in session")
                    v1 = Session("Search_" & i.database_column & "1")
                End If

                log("Search_" & i.database_column & "2" & " found in session")
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "2") Then
                    log("Search_" & i.database_column & "" & " found in session")
                    v2 = Session("Search_" & i.database_column & "2")
                End If
                html = html & DateControlFilter(i, i.slug & "" & i.id.ToString(), v1, v2, Nothing, True)
                html = html & "<br/></div>"
            End If

            If i.control_types.name = "SHORT-TEXT" And (i.data_types.name = "Text" Or i.data_types.name = "String") Then

                html = html & "<div class='col-md-4'>"
                log("Search_" & i.database_column & "" & " found in session")
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "") Then
                    value = Session("Search_" & i.database_column & "")
                End If

                Dim properties = " data-url='/Ajax/AutoComplete?table=" & i.module.database_table & "&columnName=" & i.database_column & "' autocomplete='off' data-noresults-text='No " + i.name + " found!' "

                html = html & ShortTextControlFilter(i, i.database_column, value, True, properties)
                html = html & "<br/></div>"
            End If
            If i.control_types.name = "SHORT-TEXT" And (i.data_types.name = "Integer" Or i.data_types.name = "Decimal") Then
                Dim v1 = ""
                Dim v2 = ""
                html = html & "<div Class='col-md-4'>"
                log("Search_" & i.database_column & "1" & " found in session")
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "1") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    v1 = Session("Search_" & i.database_column & "1")
                End If

                log("Search_" & i.database_column & "2" & " found in session")
                If Session.ContainsKey(m.id.ToString() & "SearchWhere") And Session.ContainsKey("Search_" & i.database_column & "2") Then
                    log("Search_" & i.database_column & "[]" & " found in session")
                    v2 = Session("Search_" & i.database_column & "2")
                End If

                html = html & IntegerControlFilter(i, i.database_column, v1, v2, False, True)
                html = html & "<br/></div>"
            End If

        Next

        html = html & BuilderHelper.Hidden2("module", m.id.ToString())
        html = html & BuilderHelper.Hidden2("page", page)
        html = html & BuilderHelper.Hidden2("pagination", "1")
        html = html & BuilderHelper.Hidden2("start", "")
        html = html & BuilderHelper.Hidden2("end", Helper.GetAppSetting("PAGINATION_MAX"))
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='filter-submit-" & m.id.ToString() & "' type='submit'  class='btn btn-light   border-2'> <i id='form-" & m.id.ToString() & "-button-icon' class='icon-search4 ml-2'></i> Search " & m.name & " </button>"
        Dim display = ""
        If Session.ContainsKey(p.module.id.ToString() & "SearchWhere") Then
            display = "block"
        Else
            display = "none"
        End If


        html = html & "<a style='display: " & display & "' id='filter-clear-" & m.id.ToString() & "' type='submit'  href='/Action?actionName=reset-filter&module=" & p.module.id.ToString() & "&return_url=" & return_url & "' class='btn btn-danger btn-xs btn-sm' ><i class='icon-filter3 '></i> Clear Filter</a>"


        html = html & "</div>"
        html = html & "</div>"
        html = html & "</div>"
        html = html + "</form>"


        html = html & "</div>"






        html = html & "</div>"


    End Sub


    Public Shared Sub ImportForm2(ByVal m As [module], ByVal page As String, ByRef html As String, ByVal return_url As String)
        Dim action As String = "ImportAjax/"
        html = html & "<div class='card'><div class='card-header header-elements-inline'><h6> " & m.name & "</h6>"
        html = html & "<div class='header-elements'><div class='list-icons'>"
        html = html & "<a class='list-icons-item' data-action='collapse'></a>"
        html = html & "<a target='' href='Viewer?filter&module=" & m.id.ToString() & "' class='list-icons-item' ><i class='icon-list-unordered '></i> " & "</a>"


        html = html & "<a class='list-icons-item' data-action='fullscreen'></a>"

        html = html & "</div></div></div>"

        html = html & "<div runat='server' id='form-" & m.id.ToString() & "' class='card-body'>"

        html = html & "<form  enctype='multipart/form-data' action='" & action & "' method='POST' id='form-import-" & m.id.ToString() & "' onSubmit=""event.preventDefault(); return importDataAjax(this,'form-" & m.id.ToString() & "');"" >"


        html = html & "<input name=""importFile"" type=""file"" /><div class=""form-check form-check-inline""><input name=""FirstRow"" type=""checkbox"" Class=""form-check-input"" id=""dc_li_c"" checked><label Class=""form-check-label"" For=""dc_li_c"">First Row containing headers</label></div>"

        html = html & "<div ></div>"
        html = html & BuilderHelper.Hidden2("Module", m.id.ToString())
        html = html & BuilderHelper.Hidden2("page", page)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & "<div Class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='import-submit-" & m.id.ToString() & "' type='submit'  class='btn btn-light   border-2'> <i id='form-" & m.id.ToString() & "-button-icon' class='icon-search4 ml-2'></i> Import " & m.name & " </button></div>"

        html = html + "</form>"


        html = html & "</div>"






        html = html & "</div>"


    End Sub

    Public Shared Function ShortTextControlFilter(ByVal item As module_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True, Optional properties As String = "") As String

        Return String.Format(item.control_types.template.Replace("form-control", "form-control autoComplete"), GetFilterLabel(item, label), name, value, item.placeholder, "", item.validation & " " & properties)


    End Function

    Public Shared Function DateControlFilter(ByVal item As module_items, ByVal name As String, ByVal value1 As String, ByVal value2 As String, Optional label As Boolean = True, Optional properties As String = "") As String
        Dim html = ""
        html = html & "<div class='control-group'>"
        html = html & "<label class='text-muted'>" & item.name & " From to To</label><br/>"
        html = html & "<div class='row'>"
        html = html & "<div class='col-md-6'>"
        html = html & String.Format(item.control_types.template.Replace("datetime", "date"), GetFilterLabel(item, label), item.database_column & "1", value1, item.placeholder, "", item.validation & " " & properties)
        html = html & "</div>"
        'html = html & "<div class='col-md-2' style='text-align: center;'>"
        'html = html & " - "
        'html = html & "</div>"
        html = html & "<div class='col-md-6'>"
        html = html & String.Format(item.control_types.template.Replace("datetime", "date"), GetFilterLabel(item, label), item.database_column & "2", value2, item.placeholder, "", item.validation & " " & properties)
        html = html & "</div>"
        html = html & "<br/></div>"
        html = html & "</div>"

        Return html

    End Function

    Public Shared Function IntegerControlFilter(ByVal item As module_items, ByVal name As String, ByVal value1 As String, ByVal value2 As String, Optional label As Boolean = True, Optional properties As String = "") As String
        Dim html = ""
        html = html & "<div class='control-group'>"
        html = html & "<label class='text-muted'>" & item.name & "</label><br/>"
        html = html & "<div class='row'>"


        html = html & "<div class='col-md-5'>"
        html = html & String.Format(item.control_types.template, GetFilterLabel(item, label), item.database_column & "1", value1, item.placeholder, "", item.validation & " " & properties)
        html = html & "</div>"

        html = html & "<div class='col-md-2' style='text-align: center;'>"
        html = html & " - "
        html = html & "</div>"

        html = html & "<div class='col-md-5'>"
        html = html & String.Format(item.control_types.template, GetFilterLabel(item, label), item.database_column & "2", value2, item.placeholder, "", item.validation & " " & properties)
        html = html & "</div>"


        html = html & "<br/></div>"
        html = html & "</div>"

        Return html

    End Function

    Public Shared Function DropdownControlFilter(ByVal item As module_items, ByVal name As String, ByVal value As String, Optional data_row As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String
        Try
            If value Is Nothing Then
                value = ""
            End If
            Dim options As String = ""
            options = options & "<option value=''> -- Select -- </option>"
            If Not item.datatable Is Nothing And item.datatable <> "" Then


                Dim query = Nothing
                Try
                    query = ParseQuery(item.module, data_row, item.where_query)
                Catch ex As Exception

                End Try

                For Each row As DataRow In DatabaseHelp.GetDataTable(item.datatable, query).Rows
                    Dim selected As String = ""

                    Dim id As String = row("id")
                    Dim v As String = row("datavalue")

                    If item.data_types.name = "Boolean" Then

                        If value = "True" And row("datavalue") = 1 Then

                            selected = "selected='selected'"
                        End If
                    Else


                        For Each vv In value.Split(",")
                            If vv = id Then
                                selected = "selected='selected'"
                            End If
                        Next
                    End If

                    'If item.show_options = True Then
                    '    options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                    'Else
                    '    If value = id Then
                    '        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                    '    End If
                    'End If
                    options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"

                Next
            End If
            If Not item.dataenum Is Nothing And item.dataenum <> "" Then
                For Each o In item.dataenum.Split(";")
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

                    For Each vv In value.Split(",")
                        If vv = id Then
                            selected = "selected='selected'"
                        End If
                    Next

                    options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"


                Next
            End If

            Return "<div class='form-group'><label class='text-muted'>" & item.name & "</label><br/><select name='" & item.database_column & "[]' data-placeholder='Search " & item.name & " ' class='form-control select2' data-fouc multiple='multiple'>" & options & "</select></div>"

            ''Return String.Format(item.control_types.template, GetFilterLabel(item, label), name & "[]", options, item.placeholder, "multiple='multiple'", "")

        Catch ex As Exception

        End Try


    End Function


    Public Shared Function ModuleControlFilter2(ByVal item As module_items, ByVal name As String, ByRef data As DataTable, Optional data_row As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String

        Dim options As String = ""
        Dim datatable As String = ""

        options = options & "<option value=''></option>"

        If Not item.foreign_module_id Is Nothing Then
            datatable = item.module1.database_table & ";" & item.module1.alias
        End If


        If datatable = "" And item.datatable <> "" Then
            datatable = item.datatable
        End If
        If datatable <> "" Then
            Try


                Dim distinctDT As DataTable = data.DefaultView.ToTable(True, item.database_column)
                Dim query = "  id IN("
                Dim where = False
                For Each d In distinctDT.Rows
                    query = query & d(item.database_column) & ","
                    where = True
                Next
                query = query.Substring(0, query.Length - 1)
                query = query & ") "
                log("Query: " & item.where_query, True)
                If where Then
                    Dim list = DatabaseHelp.GetDataTable(datatable, query)



                    Dim count = 0
                    For Each row As DataRow In list.Rows
                        Dim id As String = row("id")
                        Dim v As String = row("datavalue")
                        options = options & "<option value='" & id & "'>" & v & "</option>"
                        count = count + 1
                        If count = 200 Then
                            Exit For
                        End If
                    Next
                End If

            Catch ex As Exception
                log("Error: Item:  " & item.name & " database: " & datatable)
                log(ex.Message)
            End Try

        End If

        Return "<div class='form-group'><label class='text-muted'>" & item.name & "</label><select name='" & item.database_column & "[]' data-placeholder='Search " & item.module.name & " ' class='form-control select2' data-fouc multiple='multiple'>" & options & "</select></div>"

        ''Return String.Format(item.control_types.template, GetFilterLabel(item, label), name & "[]", options, item.placeholder, "multiple='multiple'", options)

    End Function

    Public Shared Function ModuleControlFilter(ByVal item As module_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), Optional data As DataTable = Nothing, Optional data_row As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String
        If value Is Nothing Or value = "" Then
            value = item.default_value
        End If
        Dim options As String = ""
        Dim datatable As String = ""

        options = options & "<option value=''></option>"

        If Not item.foreign_module_id Is Nothing Then
            datatable = item.module1.database_table & ";" & item.module1.alias
        End If


        If datatable = "" And item.datatable <> "" Then
            datatable = item.datatable
        End If
        'Dim query = "  id IN("
        If datatable <> "" Then
            Try
                'Dim distinctDT As DataTable = data.DefaultView.ToTable(True, item.database_column)

                'Dim where = False
                'For Each d In distinctDT.Rows
                '    query = query & "'" & d(item.database_column).ToString() & "',"
                '    where = True
                'Next
                'query = query.Substring(0, query.Length - 1)
                'query = query & ") "
                'log("Query: " & item.where_query, True)
                'Helper.SystemLog("Search Filter Control:Query", datatable & ";" & query, "Error", Session)

                'If where And item.module1.module_type_id = 2 Then
                '    Dim list = DatabaseHelp.GetDataTable(datatable, Helper.GetDataSessionConnectionString(Session), query)
                '    For Each row As DataRow In list.Rows
                '        Dim selected As String = ""

                '        Dim id As String = row("id").ToString()
                '        Dim v As String = row("datavalue").ToString()

                '        For Each vv In value.Split(",")
                '            If vv = id Then
                '                selected = "selected='selected'"
                '            End If
                '        Next


                '        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                '    Next
                'Else
                '    Dim list = DatabaseHelp.GetDataTable(datatable, Helper.GetDataSessionConnectionString(Session))
                '    For Each row As DataRow In list.Rows
                '        Dim selected As String = ""

                '        Dim id As String = row("id").ToString()
                '        Dim v As String = row("datavalue").ToString()

                '        For Each vv In value.Split(",")
                '            If vv = id Then
                '                selected = "selected='selected'"
                '            End If
                '        Next


                '        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                '    Next
                'End If

                Dim list = DatabaseHelp.GetDataTable(datatable, Helper.GetDataSessionConnectionString(Session), Session, Nothing)
                For Each row As DataRow In list.Rows
                    Try
                        Dim selected As String = ""

                        Dim id As String = row(0).ToString()
                        Dim v As String = row(1).ToString()

                        If Not value Is Nothing Then
                            For Each vv In value.Split(",")
                                If vv = id Then
                                    selected = "selected='selected'"
                                End If
                            Next
                        End If



                        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                    Catch ex As Exception
                        Helper.SystemLog("Search Filter Control Data", "Error: " & JsonConvert.SerializeObject(row), "Error", Session)
                    End Try

                Next


            Catch ex As Exception
                'options = options & ("Error: Item:  " & item.name & " database: " & datatable & " SQL: " & query & ex.Message & " - " & ex.StackTrace)
                Helper.SystemLog("Search Filter Control", "Error: " & datatable, "Error", Session)
                Helper.SystemLog("Search Filter Control", "Error: " & ex.Message, "Error", Session)
                Helper.SystemLog("Search Filter Control", "Error: " & ex.StackTrace, "Error", Session)
                Helper.SystemLog("Search Filter Control", "Error: " & JsonConvert.SerializeObject(ex), "Error", Session)
            End Try

        End If

        Return "<div class='form-group'><label class='text-muted'>" & item.name & "</label><br/><select name='" & item.database_column & "[]' data-placeholder='Search " & item.name & " ' class='form-control select2' data-fouc multiple='multiple'>" & options & "</select></div>"

        ''Return String.Format(item.control_types.template, GetFilterLabel(item, label), name & "[]", options, item.placeholder, "multiple='multiple'", options)

    End Function

    Public Shared Function GetFilterLabel(ByVal item As module_items, ByVal show As Boolean) As String
        If show Then
            Return "<label class='text-muted'>" & item.name & "</label>"
        Else
            Return ""
        End If

    End Function
    Public Shared Function HTMLCode(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True) As String
        Try
            If value Is Nothing Or value = "" Then
                value = item.default_value
            End If
            If item.readonly Then
                Return String.Format(item.control_types.template, GetLabel(item, label), name, value)
            Else
                Return String.Format(item.control_types.template, GetLabel(item, label), name, value)
            End If
        Catch ex As Exception
            log(ex.Message & " - " & item.control_types.template, True)
            Return ""
        End Try


    End Function

    Public Shared Function Payment(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal return_url As String, Optional label As Boolean = True, Optional properties As String = "", Optional validations As List(Of Validation) = Nothing, Optional row As DataRow = Nothing) As String
        Try
            If value Is Nothing Or value = "" Then
                value = item.default_value
            End If
            Dim html As String = ""


            If Not row Is Nothing Then



                Dim paymentObj As Payment = Nothing
                Dim transactionRow As DataRow = Nothing
                Dim isReadOnly As Boolean = True
                If Not row(item.module_items.database_column & "_details") Is Nothing Then
                    Try
                        paymentObj = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Payment)(row(item.module_items.database_column & "_details").ToString())
                        transactionRow = DatabaseHelp.GetQueryDataRow("SELECT * FROM system_invoices WHERE id = '" & paymentObj.TransactionID & "'", Helper.GetDataSessionConnectionString(Session), Session)
                        paymentObj.Status = transactionRow("invoice_status").ToString()
                        If paymentObj.Status = "Unpaid" Then
                            isReadOnly = False
                        End If

                    Catch ex As Exception
                        isReadOnly = False
                    End Try
                End If

                html = html & "<div class='form-group'>"
                If isReadOnly Then
                    If Not properties.Contains("readonly='readonly'") Then
                        properties = properties & " readonly='readonly' "
                    End If

                End If
                html = html & ShortTextHtml(item, name, value, Session, Form, label, properties, validations, row)
                html = html & "<br/>"
                If Not transactionRow Is Nothing Then


                    Dim uploadPOP As String = ""
                    Try
                        If transactionRow("payment_method").ToString() = "EFT" And transactionRow("invoice_status") = "Unpaid" Then
                            Dim db As New BSABEntities(Helper.GetSessionConnectionString(Session))
                            Dim tmodule = db.modules.Single(Function(f) f.slug = "system_invoices")
                            Dim tpage = tmodule.module_pages.Single(Function(f) f.name = "Upload Proof of Payment")
                            tpage.module.data_source = Helper.GetDataSessionConnectionString(Session)
                            uploadPOP = BuilderHelper.ModalFormAjaxHtml(tpage, tpage.name, "Upload-" & name & "-" & row("id").ToString(), Form, Session, "ModalUpload-" & name & "-" & row("id").ToString(), return_url, "", tpage.icon, tpage.style, transactionRow, Nothing, Nothing, True, False, True, True, False, False, False)
                            db.Database.Connection.Close()
                        End If
                    Catch ex As Exception
                        Helper.SystemLog("Controls.Payment", ex.Message, "Info", Session)
                    End Try






                    html = html & "<div class='card'>
										<div class='card-body'>
											<div class='d-sm-flex align-item-sm-center flex-sm-nowrap'>
												<div>
													<h6>" & transactionRow("description").ToString() & "</h6>
													<ul class='list list-unstyled mb-0'>
														<li>Invoice #: <a href='#'>" & transactionRow("reference").ToString() & "</a></li>
														<li>Issued on: <span class='fw-semibold'>" & Date.Parse(transactionRow("date_created").ToString()).ToString("dd MMM yyyy") & "</span></li>
													</ul>
												</div>

												<div class='text-sm-end mb-0 mt-3 mt-sm-0 ms-auto'>
													<h6>" & Convert.ToDecimal(transactionRow("total_amount").ToString()).ToString("C2") & "</h6>
													<ul class='list list-unstyled mb-0'>
														<li>Method: <span class='fw-semibold'>" & transactionRow("payment_method").ToString() & "</span></li>
														<li class='dropdown'>
															Status:
															<a href='#' class='link-primary fw-semibold d-inline-flex align-items-center dropdown-toggle ms-1' data-bs-toggle='dropdown'>" & transactionRow("invoice_status").ToString() & "</a>
															
														</li>
													</ul>
												</div>
											</div>
										</div>

										<div class='card-footer d-flex justify-content-between align-items-center'>
											<span>
												<i class='icon-cash3'></i>
												<label>Payment Method</label>
											</span>

											<div class='d-inline-flex'>
												
												<div class='d-inline-flex  ms-3'>"
                    If transactionRow("invoice_status").ToString() = "Unpaid" Then
                        Dim changeMethod = "/Action/?actionName=changeTransactionMethod&data=" & transactionRow("id").ToString()

                        html = html & "
                                                    <div class='form-group'>
                                                            
														<select onchange='return postSelectGet(this,""" & changeMethod & """,""" & return_url & """);' class='form-control select' name='' id='select-transaction-method-" & paymentObj.TransactionID.ToString() & "' >
<option>-- Select Payment Method --</option>"
                        Dim methods = DatabaseHelp.GetQueryDatatable("SELECT * FROM transaction_methods ORDER BY name", Helper.GetDataSessionConnectionString(Session), Session)
                        For Each m In methods.Rows
                            Dim selected As String = ""
                            If transactionRow("payment_method").ToString() = m("name").ToString() Then
                                selected = "selected='selected'"
                            End If
                            html = html & "<option " & selected & " value='" & m("name").ToString() & "'>" & m("name").ToString() & "</option>"
                        Next
                        html = html & "</select></div>"
                    End If

                    html = html & uploadPOP & "
													
												</div>
											</div>
										</div>
									</div>"

                End If
                html = html & "</div>"
            Else
                html = html & ShortTextHtml(item, name, value, Session, Form, label, properties, validations, row)
            End If



            Return html
        Catch ex As Exception
            Helper.SystemLog("Controls.Payment", "Error rending " & item.module_items.name, "Error", Session)
            Helper.SystemLog("Controls.Payment", ex.Message, "Error", Session)
            Helper.SystemLog("Controls.Payment", ex.StackTrace, "Error", Session)
            Return ""
        End Try


    End Function

    Public Shared Function Image(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal m As String, ByVal data As String, Optional label As Boolean = True) As String
        Try
            If value Is Nothing Or value = "" Or value = "0" Then
                value = item.default_value
                If item.readonly Then
                    Return String.Format(item.control_types.template, GetLabel(item, label), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name)
                Else
                    Return String.Format(item.control_types.template, GetLabel(item, label), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name)
                End If

            Else

                Return "<p>" & item.module_items.name & "</p><p><img class='img img-thumbnail' src='Action.aspx?action=view-image&image=" & value & "' / ><br/><br/>" & BuilderHelper.Link("Remove", "Action.aspx?action=remove-image&item=" & item.id.ToString().ToString & "&data_id=" & value & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri, "btn btn-danger", "icon-bin") & "</p>"
            End If

        Catch ex As Exception

        End Try


    End Function
    Public Shared Function Imagehtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal m As String, ByVal data As String, ByVal return_url As String, Optional label As Boolean = True) As String
        Try
            If value Is Nothing Or value = "" Or value = "0" Then
                value = item.default_value
                If item.readonly Then
                    Return String.Format(item.control_types.template, GetLabel(item, label), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name)
                Else
                    Return String.Format(item.control_types.template, GetLabel(item, label), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name)
                End If

            Else

                Dim imageUrl = "/Action/Download/?id=" & HttpUtility.UrlEncode(value)
                Dim controlId = "image-preview-" & item.id.ToString() & "-" & value.Replace("-", "").Replace(" ", "")
                Dim modalId = controlId & "-modal"
                Dim imageId = controlId & "-full"
                Dim html As New System.Text.StringBuilder()

                html.Append("<div class='form-group galactic-image-render'>")
                html.Append("<label class='text-muted'>").Append(HttpUtility.HtmlEncode(item.module_items.name)).Append("</label>")
                html.Append("<br/>")
                html.Append("<div class=' h-auto'>")
                html.Append("<button type='button' class='p-0 border-0 bg-transparent galactic-image-preview-trigger text-start' data-galactic-image-preview='").Append(HttpUtility.HtmlAttributeEncode(modalId)).Append("' aria-label='Preview ").Append(HttpUtility.HtmlAttributeEncode(item.module_items.name)).Append("' style='max-width:100%;'>")
                html.Append("<img class='img img-thumbnail' src='").Append(imageUrl).Append("' alt='").Append(HttpUtility.HtmlAttributeEncode(item.module_items.name)).Append("' style='display:block; width:auto; height:auto; max-width:100%; max-height:260px; object-fit:contain;' />")
                html.Append("</button><br/>")
                html.Append(BuilderHelper.Link("Remove", "/Action/?actionName=remove-image&param=" & item.id.ToString().ToString & "&data=" & value & "&return_url=" & return_url, "btn btn-danger btn-sm", "icon-bin"))
                html.Append("</div>")
                html.Append("<div id='").Append(HttpUtility.HtmlAttributeEncode(modalId)).Append("' class='galactic-image-preview-modal' data-galactic-image-scale='1' style='display:none; position:fixed; inset:0; z-index:1085; align-items:center; justify-content:center; background:rgba(15,23,42,.88); padding:4rem 1.5rem;'>")
                html.Append("<div class='position-absolute top-0 start-50 translate-middle-x mt-3 d-flex gap-2 rounded bg-white shadow-sm p-2'>")
                html.Append("<button type='button' class='btn btn-sm btn-light' data-galactic-image-zoom='out' aria-label='Zoom out'><i class='ph-minus'></i></button>")
                html.Append("<button type='button' class='btn btn-sm btn-light' data-galactic-image-zoom='reset' aria-label='Reset zoom'><i class='ph-arrows-counter-clockwise'></i></button>")
                html.Append("<button type='button' class='btn btn-sm btn-light' data-galactic-image-zoom='in' aria-label='Zoom in'><i class='ph-plus'></i></button>")
                html.Append("<button type='button' class='btn btn-sm btn-light' data-galactic-image-close aria-label='Close preview'><i class='ph-x'></i></button>")
                html.Append("</div>")
                html.Append("<img id='").Append(HttpUtility.HtmlAttributeEncode(imageId)).Append("' src='").Append(imageUrl).Append("' alt='").Append(HttpUtility.HtmlAttributeEncode(item.module_items.name)).Append("' style='max-width:95vw; max-height:82vh; object-fit:contain; transform:scale(1); transition:transform .15s ease; transform-origin:center center; box-shadow:0 24px 80px rgba(0,0,0,.35); background:#fff;' />")
                html.Append("</div>")
                html.Append("</div>")
                html.Append("<script>")
                html.Append("(function(){window.GalacticImagePreview=window.GalacticImagePreview||{init:function(root){root=root||document;root.querySelectorAll('[data-galactic-image-preview]').forEach(function(trigger){if(trigger.dataset.previewReady)return;trigger.dataset.previewReady='1';var modal=document.getElementById(trigger.dataset.galacticImagePreview);if(!modal)return;var img=modal.querySelector('img');function scale(v){v=Math.max(.5,Math.min(4,v));modal.dataset.galacticImageScale=String(v);if(img)img.style.transform='scale('+v+')';}function show(){modal.style.display='flex';scale(parseFloat(modal.dataset.galacticImageScale||'1')||1);}function hide(){modal.style.display='none';}trigger.addEventListener('click',function(e){e.preventDefault();show();});modal.addEventListener('click',function(e){if(e.target===modal)hide();});modal.addEventListener('wheel',function(e){e.preventDefault();scale((parseFloat(modal.dataset.galacticImageScale||'1')||1)+(e.deltaY < 0 ? .15 : -.15));},{passive:false});modal.querySelectorAll('[data-galactic-image-zoom]').forEach(function(btn){btn.addEventListener('click',function(e){e.preventDefault();e.stopPropagation();var current=parseFloat(modal.dataset.galacticImageScale||'1')||1;var action=btn.dataset.galacticImageZoom;if(action==='in')scale(current+.25);else if(action==='out')scale(current-.25);else scale(1);});});var close=modal.querySelector('[data-galactic-image-close]');if(close)close.addEventListener('click',function(e){e.preventDefault();e.stopPropagation();hide();});});}};GalacticImagePreview.init(document);})();")
                html.Append("</script>")

                Return html.ToString()
            End If

        Catch ex As Exception

        End Try


    End Function
    Public Shared Function DOCUMENT(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing) As String
        Dim p As String = ""
        If Not parent Is Nothing Then
            p = p & "&parents=" & parent.Count.ToString
            Dim count = 1
            For Each i In parent
                p = p & "&parent_field" & count & "=" & i.field
                p = p & "&parent_module" & count & "=" & i.module
                p = p & "&parent_data" & count & "=" & i.data
                p = p & "&note" & count & "=" & note
                count = count + 1
            Next

        End If
        Try

            'Dim preview = "<button type='button' class='btn btn-default' onclick='PreviewDocument(""Action/?action=view-document&module=" & item.module_pages.module.id.ToString() & "&field=" & item.module_item_id.ToString & "&data=" & value & "&pfield=" & item.id.ToString().ToString & p & ") ' ><i class='icon-display4 '></i> Preview</button>"
            Dim preview As String = "/Action/Preview/?module=" & item.module_pages.module.id.ToString() & "&field=" & item.module_item_id.ToString & "&data=" & value & "&pfield=" & item.id.ToString().ToString
            Dim html = item.control_types.template
            html = html.Replace("{0}", GetLabel(item, label).ToString)
            html = html.Replace("{1}", Link("Download " & item.module_items.name, "/Action/Document/?module=" & item.module_pages.module.id.ToString() & "&field=" & item.module_item_id.ToString & "&data=" & value & "&pfield=" & item.id.ToString().ToString & p, "btn btn-sm btn-xs btn-outline-primary", "icon-download").ToString)
            html = html.Replace("{2}", preview)
            html = html.Replace("{3}", item.id.ToString().ToString)


            Return html

        Catch ex As Exception
            Return ex.Message
        End Try


    End Function


    Public Shared Function DOCUMENTHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal row As DataRow, Optional label As Boolean = True, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing) As String
        Dim p As String = ""
        If Not parent Is Nothing Then
            p = p & "&parents=" & parent.Count.ToString
            Dim count = 1
            For Each i In parent
                p = p & "&parent_field" & count & "=" & i.field
                p = p & "&parent_module" & count & "=" & i.module
                p = p & "&parent_data" & count & "=" & i.data
                p = p & "&note" & count & "=" & note
                count = count + 1
            Next

        End If
        Try

            'Dim preview = "<button type='button' class='btn btn-default' onclick='PreviewDocument(""Action/?action=view-document&module=" & item.module_pages.module.id.ToString() & "&field=" & item.module_item_id.ToString & "&data=" & value & "&pfield=" & item.id.ToString().ToString & p & ") ' ><i class='icon-display4 '></i> Preview</button>"
            Dim preview As String = "/Action/Preview/?module=" & item.module_pages.module.id.ToString() & "&field=" & item.module_item_id.ToString & "&data=" & value & "&pfield=" & item.id.ToString().ToString
            Dim html = item.control_types.template
            html = html.Replace("{0}", GetLabel(item, label).ToString)
            ''html = html.Replace("{1}", Link("Download " & item.module_items.name, "/Action/Document/?module=" & item.module_pages.module.id.ToString() & "&field=" & item.module_item_id.ToString & "&data=" & value & "&pfield=" & item.id.ToString().ToString & p, "btn btn-sm btn-xs btn-outline-primary", "icon-download").ToString)
            'html = html.Replace("{1}", "<button type='button' onclick='return PostForm(""Download-" & item.module_pages.id.ToString() & "-" & item.id.ToString().ToString() & "-" & row("id").ToString() & """)' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-download'></i> Download</button>")
            html = html.Replace("{1}", "<a type='button' href='https://pdf.galactictech.online/index.php?filename=" & item.module_items.name & " - " & row(item.module_items.module.alias).ToString() & "&template=" & Helper.ConvertToBase64(Helper.ProcessDocument(item.module_pages.module.id, item.module_item_id, item.id, CInt(value), New BSABEntities, Session)) & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-download'></i> Download</a>")
            html = html.Replace("{2}", preview)
            html = html.Replace("{3}", item.id.ToString().ToString)

            'Dim downloadForm = "<form action='http://pdf.galactictech.online/' method='POST' id='Download-" & item.module_pages.id.ToString() & "-" & item.id.ToString().ToString() & "-" & row("id").ToString() & "' >" & vbCrLf
            'downloadForm = downloadForm & "<input type='hidden' name='template' value='" & Helper.ProcessDocument(item.module_pages.module.id.ToString(), item.module_item_id, item.id.ToString(), CInt(value), New BSABEntities, Session) & "'/>"
            'downloadForm = downloadForm & "<input type='hidden' name='filename' value='" & item.module_items.name & " - " & row(item.module_items.module.alias).ToString() & "'/>"
            'downloadForm = downloadForm & "</form>"

            'html = html.Replace("{4}", downloadForm)
            html = html.Replace("{4}", "")

            Return html

        Catch ex As Exception
            Return ex.Message
        End Try


    End Function

    Public Shared Function ShortTextControlFilterForReport(ByVal report As system_reports, ByVal item As String, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional label As Boolean = True, Optional properties As String = "") As String

        Try

            Dim validationLabel = ""
            Dim css = ""
            Dim html = "<label class='text-muted'>" & Helper.GetColumnLabel(item) & "</label><br/><div class='form-group'><input data-url='Action/?action=filter-report&data=" & report.id.ToString() & "&field=" & name & "' autocomplete='off' id='" & name & "' name='" & name & "' value='" & value & "' placeholder='Type to search " & Helper.GetColumnLabel(item) & "' type='text' class='form-control " & css & " ' " & properties & "  > <br/></div>"
            html = html & "<script>"
            html = html & "$(function () {"
            html = html & "$('#" & name & "').autoComplete({  minLength: 4 });"
            html = html & "});"
            html = html & "</script>"
            Return html
        Catch ex As Exception
            Return ex.Message & ""
        End Try

    End Function

    Public Shared Function ShortTextControlFilterForReport(ByVal ws As Workspace, ByVal item As String, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional label As Boolean = True, Optional properties As String = "") As String

        Try

            Dim validationLabel = ""
            Dim css = ""
            Dim html = "<label class='text-muted'>" & Helper.GetColumnLabel(item) & "</label><br/><div class='form-group'><input data-url='Action/?action=filter-report&data=" & ws.Id.ToString() & "&field=" & name & "' autocomplete='off' id='" & name & "' name='" & name & "' value='" & value & "' placeholder='Type to search " & Helper.GetColumnLabel(item) & "' type='text' class='form-control " & css & " ' " & properties & "  > <br/></div>"
            html = html & "<script>"
            html = html & "$(function () {"
            html = html & "$('#" & name & "').autoComplete({  minLength: 4 });"
            html = html & "});"
            html = html & "</script>"
            Return html
        Catch ex As Exception
            Return ex.Message & ""
        End Try

    End Function

    Public Shared Function DropdownMultipleDropdownFilterForReport(ByVal item As String, ByVal name As String, ByVal optionTable As IEnumerable(Of String), ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As String
        Try

            Dim options As String = ""
            For Each row In optionTable
                Dim selected As String = ""

                Dim v As String = row



                For Each vv In value.Split(",")
                    If vv = v And v <> "" Then
                        selected = "selected='selected'"
                    End If
                Next

                'If item.show_options = True Then
                '    options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                'Else
                '    If value = id Then
                '        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                '    End If
                'End If
                options = options & "<option " & selected & " value='" & v & "'>" & v & "</option>"

            Next
            Return "<label class='text-muted'>" & Helper.GetColumnLabel(item) & "</label><br/><div class='form-group'><select placeholder='Select " & Helper.GetColumnLabel(item) & "' style='width:100%;' name='" & name & "[]' data-placeholder='Search " & item & " ' class='form-control select select2 mb-3 select2-multiple' data-fouc multiple='multiple'>" & options & "</select></div>"


        Catch ex As Exception
            Return ex.Message & vbCrLf & ex.StackTrace
        End Try


    End Function
    Public Shared Function DateTimeControlFilterForReport(ByVal item As String, ByVal name As String, ByVal value1 As String, ByVal value2 As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional label As Boolean = True, Optional properties As String = "", Optional IsReadOnly As Boolean = False) As String

        Try

            Dim validationLabel = ""
            Dim css = ""
            Dim readOnlyHtml = ""
            If IsReadOnly Then
                readOnlyHtml = "readonly='readonly' "
            End If
            Dim html = "<div class='form-group'> <label class='text-muted'>" & Helper.GetColumnLabel(item) & "</label>"
            'html = html & "<div class='form-inline'> "
            html = html & "<table style='width: 100%;'>"
            'html = html & "<tr>"
            'html = html & "<td>"
            'html = html & "<label>From</label>"
            'html = html & "</td>"
            'html = html & "<td>"
            'html = html & "<label>To</label>"
            'html = html & "</td>"
            'html = html & "</tr>"
            html = html & "<tr>"
            html = html & "<td style='width: 50%;'>"
            html = html & "<input " & readOnlyHtml & " placeholder='Pick " & Helper.GetColumnLabel(item) & " From' name='" & name & "_from' value='" & value1 & "' type='text' class='form-control date " & css & " ' " & properties & "  > "
            html = html & "</td>"
            html = html & "<td style='width: 50%;'>"
            html = html & "<input " & readOnlyHtml & " placeholder='Pick " & Helper.GetColumnLabel(item) & " To' name='" & name & "_to' value='" & value2 & "' type='text' class='form-control date " & css & " ' " & properties & "  > "
            html = html & "</td>"
            'html = html & "</div>"
            html = html & "</tr>"
            html = html & "</table>"
            html = html & "</div>"

            Return html
        Catch ex As Exception
            Return ex.Message & ""
        End Try

    End Function

    Public Shared Function DecimalControlFilterForReport(ByVal item As String, ByVal name As String, ByVal value1 As String, ByVal value2 As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional label As Boolean = True, Optional properties As String = "") As String

        Try

            Dim validationLabel = ""
            Dim css = ""
            'Dim html = "<div class='form-group'> <label class='text-muted'>" & Helper.GetColumnLabel(item) & "</label>"
            Dim html = "<div class='form-group'> <label class='text-muted'>" & Helper.GetColumnLabel(item) & "</label>"
            'html = html & "<div class='form-inline'> "
            html = html & "<table>"
            'html = html & "<tr>"
            'html = html & "<td>"
            'html = html & "<label>From</label>"
            'html = html & "</td>"
            'html = html & "<td>"
            'html = html & "<label>To</label>"
            'html = html & "</td>"
            'html = html & "</tr>"
            html = html & "<tr>"
            html = html & "<td>"
            html = html & "<input placeholder='Enter " & Helper.GetColumnLabel(item) & " From' name='" & name & "_from' value='" & value1 & "' type='text' class='form-control  " & css & " ' " & properties & "  > "
            html = html & "</td>"
            html = html & "<td>"
            html = html & "<input placeholder='Enter " & Helper.GetColumnLabel(item) & " To' name='" & name & "_to' value='" & value2 & "' type='text' class='form-control  " & css & " ' " & properties & "  > "
            html = html & "</td>"
            'html = html & "</div>"
            html = html & "</tr>"
            html = html & "</table>"
            html = html & "</div>"

            Return html
        Catch ex As Exception
            Return ex.Message & ""
        End Try

    End Function

    Public Shared Function BooleanFilterForReport(ByVal item As String, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String)) As String
        Try

            Dim options As String = ""
            Dim fselected As String = ""
            Dim tselected As String = ""
            If value = "0" Then
                fselected = "selected='selected'"
            End If
            If value = "1" Then
                tselected = "selected='selected'"
            End If
            options = options & "<option value=''> -- Select -- </option>"
            options = options & "<option " & tselected & " value='1'>True</option>"
            options = options & "<option " & fselected & " value='0'>False</option>"
            Return "<label class='text-muted'>" & Helper.GetColumnLabel(item) & "</label><br/><div class='form-group'><select placeholder='Select " & Helper.GetColumnLabel(item) & "' style='width:100%;' name='" & name & "' data-placeholder='Select " & item & " ' class='form-control select select2 mb-3 ' >" & options & "</select></div>"


        Catch ex As Exception
            Return ex.Message & vbCrLf & ex.StackTrace
        End Try


    End Function

    Public Shared Sub RenderFilterControls(ByVal report As system_reports, ByVal i As DataColumn, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal datatable As DataTable, ByRef html As String)
        Dim value = ""
        Dim name = ""
        If i.DataType.ToString = "System.String" Then
            Dim items = (From p In datatable.AsEnumerable()
                         Select New With {
                                            .ColumnValue = p.Field(Of String)(i.ColumnName)}).ToList()
            Dim ff = (From row In items.AsEnumerable()
                      Select row.ColumnValue).Distinct()

            name = "filter_" & report.id.ToString() & "_" & i.ColumnName

            If ff.Count > 50 Then
                If Session.ContainsKey(name) Then
                    value = Session(name)
                End If

                html = html & ShortTextControlFilterForReport(report, Helper.GetColumnLabel(i.ColumnName), name, value, Session, Form, True)
            Else
                If Session.ContainsKey(name & "[]") Then
                    value = Session(name & "[]")
                End If
                html = html & DropdownMultipleDropdownFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, ff, value, Session, Form)
            End If

        End If

        If i.DataType.ToString = "System.DateTime" Or i.DataType.ToString = "System.Date" Then
            name = "filter_" & report.id.ToString() & "_" & i.ColumnName
            Dim v1 = ""
            Dim v2 = ""
            Dim IsReadOnly = False
            If Session.ContainsKey(name & "_from") Then
                v1 = Session(name & "_from")
            Else

            End If
            If Session.ContainsKey(name & "_to") Then
                v2 = Session(name & "_to")
            Else

            End If



            html = html & DateTimeControlFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, v1, v2, Session, Form, IsReadOnly)

        End If

        If i.DataType.ToString = "System.Decimal" Then
            name = "filter_" & report.id.ToString() & "_" & i.ColumnName
            Dim v1 = ""
            Dim v2 = ""
            If Session.ContainsKey(name & "_from") Then
                v1 = Session(name & "_from")
            End If
            If Session.ContainsKey(name & "_to") Then
                v2 = Session(name & "_to")
            End If
            html = html & DecimalControlFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, v1, v2, Session, Form)

        End If

        If i.DataType.ToString = "System.Boolean" Then

            name = "filter_" & report.id.ToString() & "_" & i.ColumnName

            If Session.ContainsKey(name) Then
                value = Session(name)
            End If
            html = html & BooleanFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, value, Session, Form)

        End If


    End Sub

    Public Shared Sub RenderFilterControls(ByVal ws As Workspace, ByVal i As DataColumn, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal datatable As DataTable, ByRef html As String)
        Dim value = ""
        Dim name = ""
        If i.DataType.ToString = "System.String" Then
            Dim items = (From p In datatable.AsEnumerable()
                         Select New With {
                                            .ColumnValue = p.Field(Of String)(i.ColumnName)}).ToList()
            Dim ff = (From row In items.AsEnumerable()
                      Select row.ColumnValue).Distinct()

            name = "filter_" & ws.Id.ToString() & "_" & i.ColumnName

            If ff.Count > 50 Then
                If Session.ContainsKey(name) Then
                    value = Session(name)
                End If

                html = html & ShortTextControlFilterForReport(ws, Helper.GetColumnLabel(i.ColumnName), name, value, Session, Form, True)
            Else
                If Session.ContainsKey(name & "[]") Then
                    value = Session(name & "[]")
                End If
                html = html & DropdownMultipleDropdownFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, ff, value, Session, Form)
            End If

        End If

        If i.DataType.ToString = "System.DateTime" Or i.DataType.ToString = "System.Date" Then
            name = "filter_" & ws.Id.ToString() & "_" & i.ColumnName
            Dim v1 = ""
            Dim v2 = ""
            Dim IsReadOnly = False
            If Session.ContainsKey(name & "_from") Then
                v1 = Session(name & "_from")
            Else

            End If
            If Session.ContainsKey(name & "_to") Then
                v2 = Session(name & "_to")
            Else

            End If



            html = html & DateTimeControlFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, v1, v2, Session, Form, IsReadOnly)

        End If

        If i.DataType.ToString = "System.Decimal" Then
            name = "filter_" & ws.Id.ToString() & "_" & i.ColumnName
            Dim v1 = ""
            Dim v2 = ""
            If Session.ContainsKey(name & "_from") Then
                v1 = Session(name & "_from")
            End If
            If Session.ContainsKey(name & "_to") Then
                v2 = Session(name & "_to")
            End If
            html = html & DecimalControlFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, v1, v2, Session, Form)

        End If

        If i.DataType.ToString = "System.Boolean" Then

            name = "filter_" & ws.Id.ToString() & "_" & i.ColumnName

            If Session.ContainsKey(name) Then
                value = Session(name)
            End If
            html = html & BooleanFilterForReport(Helper.GetColumnLabel(i.ColumnName), name, value, Session, Form)

        End If


    End Sub

    Public Shared Sub FilterFormForDataTable(ByVal report As system_reports, ByRef html As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByRef datatable As DataTable)
        Dim action As String = "/Reports/ReportFilter/"
        html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-filter' onSubmit='event.preventDefault(); return searchFormAjax(this,""SearchContainer"",""" & return_url.Replace("Render", "RenderResult") & """,""" & report.id.ToString() & """);'>"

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
        html = html & "<div class='row'>"
        For Each i As DataColumn In datatable.Columns


            If Not report.filter_fields Is Nothing And report.filter_fields <> "" Then

                Dim filters = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of ReportFilter))(report.filter_fields)


                For Each fl In filters
                    If i.ColumnName = fl.AliasName Then
                        html = html & "<div class='col-md-3'>"
                        RenderFilterControls(report, i, Session, Form, datatable, html)
                        html = html & "</div>"
                    End If
                Next

            Else
                Dim show = True

                For Each ii In dick
                    If ii = i.ColumnName Then
                        show = False
                    End If
                Next

                If show Then
                    html = html & "<div class='col-md-3'>"
                    RenderFilterControls(report, i, Session, Form, datatable, html)
                    html = html & "</div>"
                End If

            End If


        Next

        html = html & "</div>"

        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & BuilderHelper.Hidden2("filter_" & report.id, report.id)
        html = html & BuilderHelper.Hidden2("data", report.id)
        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='filter-submit' type='submit'  class='btn btn-light   border-2'> <i id='form-filter-button-icon' class='icon-search4 ml-2'></i> Search</button></div>"
        html = html + "</form>"
    End Sub

    Public Shared Sub FilterFormForDataTable(ByVal db As BSABEntities, ByVal ws As Workspace, ByRef html As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), ByVal datatable As DataTable)
        Dim action As String = "/Reports/ReportFilter/"
        html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-filter' onSubmit='event.preventDefault(); return searchFormAjax(this,""SearchContainer"",""" & return_url.Replace("Render", "RenderResult") & """,""" & ws.Id.ToString() & """);'>"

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
        html = html & "<div class='row'>"
        For Each i As DataColumn In datatable.Columns


            Dim show = True

            For Each ii In dick
                If ii = i.ColumnName Then
                    show = False
                End If
            Next

            If show Then
                html = html & "<div class='col-md-3'>"
                RenderFilterControls(ws, i, Session, Form, datatable, html)
                html = html & "</div>"
            End If


        Next

        html = html & "</div>"

        html = html & BuilderHelper.Hidden2("return_url", return_url)
        html = html & BuilderHelper.Hidden2("filter_" & ws.Id, ws.Id)
        html = html & BuilderHelper.Hidden2("data", ws.Id)
        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button id='filter-submit' type='submit'  class='btn btn-light   border-2'> <i id='form-filter-button-icon' class='icon-search4 ml-2'></i> Search</button></div>"
        html = html + "</form>"
    End Sub



End Class

Public Class ReportFilter
    Public AliasName As String
    Public Filter As String
End Class

Public Class ReportStyle
    Public ColumnName As String
    Public Styling As List(Of StyleOption)
End Class

Public Class StyleOption
    Public Value As String
    Public Style As String
End Class
