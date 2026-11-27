


Imports System.Data
Imports Newtonsoft.Json
Imports System.Data.SqlClient
Imports System.Web
Imports System.Configuration
Imports BSAB_Regulat.Helper
Imports System.Web.UI.WebControls.WebParts
Imports Newtonsoft.Json.Linq

Partial Public Class BuilderHelper

    Public Shared Function Label(ByVal target As String, ByVal text As String) As String
        Return String.Format("<label for='{0}'>{1}</label> ", target, text)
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

    Public Shared Function DeleteButton(ByVal label As String, ByVal module_id As String, ByVal data_id As String, ByVal return_url As String) As String
        Return String.Format("<a onclick=" & Chr(34) & "deleteAjax('{0}','{1}','{2}')" & Chr(34) & "  class='  btn-sx' href='#' ><i class=' icon-bin ml-2'></i> {3}</a>", module_id, data_id, return_url, label)
    End Function
    Public Shared Function DeleteButtonStraight(ByVal label As String, ByVal module_id As String, ByVal data_id As String, ByVal return_url As String) As String
        Return String.Format("<a href='Action.aspx/?action=delete&module={0}&data={1}&return_url={2}/'  class='btn btn-danger btn-xs btn-icon' href='#' ><i class='icon-bin ml-2'></i> {3}</a>", module_id, data_id, return_url, label)
    End Function

    Public Shared Function ModalForm(ByVal page As module_pages, ByVal ModalTitle As String, ByVal Id As String, ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True) As String

        Dim row As DataRow = Nothing
        For Each r In data.Rows
            row = r
        Next
        Return ModalForm(page, ModalTitle, Id, modalID, return_url, ButtonLabrl, ButtonIcon, ButtonCssClass, row, hiddens, defaults, show_button, showSubModule)
    End Function

    Public Shared Function ModalForm(ByVal page As module_pages, ByVal ModalTitle As String, ByVal Id As String, ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True, Optional empty As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional autoSave As Boolean = True) As String

        Dim html As String = ""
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
        html = html & BuilderHelper.Form2(page, Id, return_url, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule, showTitle, action, modalID)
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


    Public Shared Function ModalFormHtml(ByVal page As module_pages, ByVal ModalTitle As String, ByVal Id As String, ByVal Form As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True, Optional empty As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional autoSave As Boolean = True) As String

        Dim html As String = ""
        If show_button Then
            html = html & "<a type='button' class='" & ButtonCssClass & "' data-bs-toggle='modal' data-bs-target='#" & modalID & "'><i class='" & ButtonIcon & " ml-2'></i> " & ButtonLabrl & " </a>"

        End If
        html = html & "<div id='" & modalID & "' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog  modal-lg' role='document'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>" & ModalTitle & "</h5>"
        html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
        html = html & "</div>"

        html = html & "<div class='modal-body'>"
        html = html & BuilderHelper.Form2html(page, Id, return_url, Form, Session, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule, showTitle, action, modalID, False, False, False)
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



    Public Shared Function Form(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True) As String


        Dim row As DataRow = Nothing
        Try
            For Each r In data.Rows
                row = r
            Next
        Catch ex As Exception

        End Try


        Return Form2(page, Id, return_url, row, hiddens, defaults, IsReadOnly, parent, note, showSubModule, showTitle, "/PostAjax/")



    End Function


    Public Shared Function FormHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional Form As Dictionary(Of String, String) = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True) As String


        Dim row As DataRow = Nothing
        Try
            For Each r In data.Rows
                row = r
            Next
        Catch ex As Exception

        End Try


        Return Form2html(page, Id, return_url, Form, Session, row, hiddens, defaults, IsReadOnly, parent, note, showSubModule, showTitle, "/PostAjax/", "", silentSave, silentAdd)



    End Function


    Public Shared Function Form3(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True) As String

        Dim html As String = ""
        Dim action As String = "PostData/"




        If showTitle Then
            html = html & "<div class='card'>"
            html = html & "<div class='card-header border-purple header-elements-inline'><h6> " & page.name & "</h6>"
            html = html & "<div class='header-elements'><div class='list-icons'>"

            html = html & "<a target='' href='Viewer?module=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-list-unordered '></i> " & "</a>"

            'If Not System.Web.HttpContext.Current.Session("USER") Is Nothing Then
            '    Dim user = System.Web.HttpContext.Current.Session("USER")
            '    Try
            '        If user("is_admin") = "1" Then
            '            html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a><a href'#' data-popup='tooltip' title=" & page.module.database_table & "><i class='icon-database ml-2'></i> " & "</a>"

            '        Else

            '        End If
            '    Catch ex As Exception

            '    End Try

            'End If

            html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

            html = html & "</div>"
            html = html & "</div>"
            html = html & "</div>"
        End If



        html = html & "<div runat='server' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-body' class='card-body'>"
        If IsReadOnly = False Then
            html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "' onSubmit='event.preventDefault(); return postFormAjax(this);'>"

        End If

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
        Dim data_row As DataRow = Nothing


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
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
                    html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                    Dim value = ""

                    If Not data Is Nothing Then
                        data_row = data
                        Try
                            Dim v = data_row(i.module_items.database_column)
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data_row("id").ToString
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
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

                    Dim onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','modal-" & Id & "','" & page.id & "','" & data("id").ToString() & "');"" "

                    If hide = False Then
                        Try
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange, Nothing, data_row)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange, Nothing, data_row)

                            ElseIf i.control_types.name = "PASSWORD" Then
                                html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, data_row, True, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, data_row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True, data_row, onchange)
                            ElseIf i.control_types.name = "IMAGE" Then
                                html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "WYSIWYG" Then
                                html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DOCUMENT" Then

                                html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, data_row("id").ToString, True, parent, note)
                            ElseIf i.control_types.name = "HTML-CODE" Then
                                html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "SUB-MODULE" Then
                                html = html & GetLabel(i, value, data_row, )


                            End If
                        Catch ex As Exception
                            log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                        End Try

                    End If



                    html = html & "</div>"
                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button></div>"

            html = html + "</form>"
        End If


        html = html & "</div>"





        If showTitle Then
            html = html & "</div>"
        End If

        If showSubModule Then
            If Not data_row Is Nothing Then
                Try
                    If Not IsDBNull(data_row("note")) Then
                        If Not data_row("note") Is Nothing And data_row("note") <> "" Then
                            Helper.log("Data row: " & data_row("note"))
                            Dim n As String = data_row("note")
                            Dim reference = JsonConvert.DeserializeObject(Of List(Of SubReference))(data_row("note"))

                            If Not reference Is Nothing Then
                                For Each i In reference

                                    If Not i.field Is Nothing And Not i.module Is Nothing And Not i.data Is Nothing Then
                                        Try
                                            Dim db As New BSABEntities
                                            Try
                                                Dim ref_mod = db.modules.Single(Function(f) f.id = i.module)
                                                Dim ref_page = ref_mod.module_pages.First(Function(f) f.page_type_id = 2)
                                                Dim ref_data = DatabaseHelp.GetModuleData(ref_mod, i.data)


                                                'html = html & "<div class='card-body'>"
                                                html = html & BuilderHelper.Form(ref_page, i.data & "_" & i.module.ToString, HttpContext.Current.Request.Url.AbsoluteUri, ref_data, Nothing, Nothing, IsReadOnly, reference, n)
                                                'html = html & "</div>"
                                            Catch ex As Exception
                                                Helper.log("Sub Reference Error 2: " & ex.Message)
                                            End Try

                                        Catch ex As Exception
                                            Helper.log("Sub Reference Error 2: " & ex.Message)
                                        End Try
                                    End If



                                Next
                            End If

                        End If
                    End If
                Catch ex As Exception
                    Helper.log("Sub Reference Error 2: " & ex.Message)
                End Try

            End If

        End If

        Return html
    End Function

    Public Shared Function GetValidation(ByVal i As module_page_items, ByVal name As String, ByVal value As String, Optional row As DataRow = Nothing) As List(Of Validation)
        Dim validations As New List(Of Validation)
        If Not i.validation Is Nothing Then
            If i.validation <> "" Then
                Try
                    validations = JsonConvert.DeserializeObject(Of List(Of Validation))(i.validation)

                    If Not row Is Nothing Then
                        For Each v In validations
                            v.Condition = ParseQuery(i.module_items.module, row, v.Condition)
                            v.Display = ParseQuery(i.module_items.module, row, v.Display)
                            v.Validated = ExecuteCondition(v.Condition)
                        Next
                    Else
                        For Each v In validations
                            v.Condition = ParseQueryFromForm(i.module_items.module, HttpContext.Current.Request, v.Condition, name.Replace(i.module_items.database_column, ""))
                            v.Display = ParseQueryFromForm(i.module_items.module, HttpContext.Current.Request, v.Display, name.Replace(i.module_items.database_column, ""))
                            v.Validated = ExecuteCondition(v.Condition)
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
                            v.Validated = ExecuteCondition(v.Condition)
                        Next
                    Else
                        For Each v In validations
                            v.Condition = ParseQueryFromFormHtml(i.module_items.module, Session, Form, v.Condition, name.Replace(i.module_items.database_column, ""))
                            v.Display = ParseQueryFromFormHtml(i.module_items.module, Session, Form, v.Display, name.Replace(i.module_items.database_column, ""))
                            v.Validated = ExecuteCondition(v.Condition)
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

    Public Shared Function Form4(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "") As String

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
        Dim data_row As DataRow = Nothing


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
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

                    Dim value = ""

                    If Not data Is Nothing Then
                        data_row = data
                        Try
                            Dim v = data_row(i.module_items.database_column).ToString
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data_row("id").ToString
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If
                    Try

                        If i.control_types.name = "CHECKBOX" Then
                            onchange = " onclick=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "
                        Else
                            onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                        End If
                    Catch ex As Exception

                        If i.control_types.name = "CHECKBOX" Then
                            onchange = " onclick=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "

                        Else
                            onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "

                        End If

                    End Try


                    Dim display = True
                    If Not i.condition Is Nothing Then
                        If i.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.module_items.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If

                    End If
                    Dim displayCondition = ""

                    If Not i.default_value Is Nothing And i.default_value <> "" And i.readonly Then
                        value = DatabaseHelp.GetDefaultQueryValue(ParseQuery(page.module, data_row, i.default_value))
                    End If
                    'If Not display Then
                    '    displayCondition = " readonly='readonly' "
                    'End If




                    Dim vv = GetValidation(i, i.module_items.slug & "" & Id, value, data_row)



                    If display Then
                        If hide = False Then
                            html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition, vv)

                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DROPDOWN" Then
                                    html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, data_row("id").ToString, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True, data_row, onchange & displayCondition)
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, data_row("id").ToString, True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabel(i, value, data_row, )


                                End If
                            Catch ex As Exception
                                log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                            End Try
                            html = html & "</div>"
                        End If

                    Else
                        html = html & BuilderHelper.Hidden2(i.slug & "" & Id, value)
                    End If




                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button></div>"

        End If


        Return html
    End Function

    Public Shared Function Form4Html(ByVal page As module_pages, ByVal formID As String, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional silentSave As Boolean = True, Optional autoCols As Boolean = False) As String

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
        Dim data_row As DataRow = Nothing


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



        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, data_row)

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
                        data_row = data
                        Try
                            Dim v = data_row(i.module_items.database_column).ToString
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data_row("id").ToString
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If
                    Try

                        If i.control_types.name = "CHECKBOX" Then
                            If silentSave Then
                                onchange = " onclick=""return silentSave('" & formID & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

                            End If
                        Else
                            If silentSave Then
                                onchange = " onchange=""return silentSave('" & formID & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

                            End If

                        End If
                    Catch ex As Exception

                        If i.control_types.name = "CHECKBOX" Then
                            onchange = " onclick=""return silentAdd('" & formID & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

                        Else
                            onchange = " onchange=""return silentAdd('" & formID & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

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
                            Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.condition, Session, Form)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQueryHtml(i.module_items.module, data_row, i.module_items.condition, Session, Form)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If

                    End If
                    Dim displayCondition = ""

                    If Not i.default_value Is Nothing And i.default_value <> "" And i.readonly Then
                        value = DatabaseHelp.GetDefaultQueryValue(ParseQueryHtml(page.module, data_row, i.default_value, Session, Form))
                    End If
                    'If Not display Then
                    '    displayCondition = " readonly='readonly' "
                    'End If

                    If page.page_type_id = 1 Then
                        If Helper.HasInitialValue(i.module_items) Then
                            value = DatabaseHelp.GetItemInitialValue(i.module_items, Form, Id, Session)
                        End If
                    Else
                        If Helper.HasCalculatedValue(i.module_items) Then

                            value = DatabaseHelp.GetItemCalculatedValue(i.module_items, data_row, Session, Form)
                        End If
                    End If


                    Dim vv = GetValidationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, data_row)



                    If display Then
                        If hide = False Then
                            html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition, vv)
                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DROPDOWN" Then
                                    html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, data_row("id").ToString, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, return_url, True, data_row, onchange & displayCondition)
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, data_row("id").ToString, True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabel(i, value, data_row, )


                                End If
                            Catch ex As Exception
                                'log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                            End Try
                            html = html & "<br/></div>"
                        End If

                    Else
                        html = html & BuilderHelper.Hidden2(i.slug & "" & Id, value)
                    End If




                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & formID & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button> </div>"
            html = html & "<div class='card-footer' id='container-" & Id & "'></div>"
        End If


        Return html
    End Function



    Public Shared Function FormAdd(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As HttpRequest = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "") As String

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
        If Not data.Form("parent_module" & Id) Is Nothing Then
            html = html & BuilderHelper.Hidden2("parent_module" & Id, data.Form("parent_module" & Id))
        End If
        If Not data.Form("parent_data" & Id) Is Nothing Then
            html = html & BuilderHelper.Hidden2("parent_data" & Id, data.Form("parent_data" & Id))
        End If
        If Not data.Form("parent_field" & Id) Is Nothing Then
            html = html & BuilderHelper.Hidden2("parent_field" & Id, data.Form("parent_field" & Id))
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

        Dim dm As Integer = 12
        Try
            dm = 12 / cols
        Catch ex As Exception

        End Try
        For Each fi In data.Form
            Dim found = False


            log("Form: " & fi & " - " & data(fi))

        Next

        For indexr As Integer = 1 To rows
            html = html & "<div class='row'>"
            For indexc As Integer = 1 To cols

                Dim ic = indexc
                Dim ir = indexr





                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
                    html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                    Dim value = ""

                    If i.control_types.name = "MULTIPLE-DROPDOWN" Then
                        value = data.Form(i.module_items.database_column & Id & "[]")
                    Else
                        value = data.Form(i.module_items.database_column & Id)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If
                    Try
                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    Catch ex As Exception
                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "

                    End Try
                    If i.module_items.data_types.name = "Boolean" Then
                        log("Boolean Checking 1: Value: " & value)
                    End If
                    If value = "" Then
                        If Not i.default_value Is Nothing And i.default_value <> "" Then
                            value = DatabaseHelp.GetDefaultQueryValue(ParseQuery(page.module, Nothing, i.default_value))
                        End If
                    End If

                    If i.module_items.data_types.name = "Boolean" Then
                        log("Boolean Checking 2: Value: " & value)
                    End If

                    Dim display = True
                    If Not i.condition Is Nothing Then
                        If i.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, Nothing, i.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, Nothing, i.module_items.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If

                    End If


                    Dim vv = GetValidation(i, i.module_items.slug & "" & Id, value)
                    If display Then
                        If hide = False Then
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True)

                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DROPDOWN" Then

                                    html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, Nothing, True, onchange)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, Nothing, True, onchange)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, Nothing, True, onchange)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, "", i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True, Nothing, onchange)
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, "", True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabel(i, value, Nothing, )


                                End If
                            Catch ex As Exception
                                log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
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






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button></div>"

        End If


        Return html
    End Function


    Public Shared Function FormAddHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional autoCols As Boolean = False) As String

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



        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, Nothing)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If
                    Try
                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & Form("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

                    Catch ex As Exception
                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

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
                    If Not i.condition Is Nothing Then
                        If i.condition <> "" Then
                            Dim condition = Helper.ParseQueryFromFormHtml(page.module, Session, Form, i.module_items.initial_value_expression, Id)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQueryFromFormHtml(page.module, Session, Form, i.module_items.initial_value_expression, Id)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If

                    End If


                    Dim vv = GetValidationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, return_url)
                    If display Then
                        If hide = False Then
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
                                    html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, return_url, True, Nothing, "")
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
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


                                End If
                                html = html & "<br/>"
                            Catch ex As Exception
                                log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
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






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button> </div>"
            html = html & "<div class='card-footer' id='container-" & Id & "'></div>"
        End If


        Return html
    End Function

    Public Shared Function FormFormRepeat(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "") As String

        Dim html As String = ""




        If showTitle Then
            ' html = html & "<div class='card'>"
            'html = html & "<div class='card-header border-purple header-elements-inline'>"
            'html = html & "<div class='header-elements'><div class='list-icons'>"

            'html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

            'html = html & "</div>"


            'html = html & "</div>"
            'html = html & "</div>"
        End If



        html = html & "<div runat='server' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-body' class='card-body'>"
        If IsReadOnly = False Then
            html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "' onSubmit='event.preventDefault(); return postFormAjax(this);'>"

        End If

        Dim data_id = ""
        'For Each i In page.module.module_items
        '    If Not hiddens Is Nothing Then
        '        For Each h In hiddens
        '            If h.Name = i.database_column Then
        '                html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

        '            End If
        '        Next
        '    End If
        'Next
        If Not hiddens Is Nothing Then
            For Each h In hiddens
                html = html & BuilderHelper.Hidden2(h.Name & "" & Id, h.Value)
            Next
        End If
        Dim data_row As DataRow = Nothing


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
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
                    html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                    Dim value = ""

                    If Not data Is Nothing Then
                        data_row = data
                        Try
                            Dim v = data_row(i.module_items.database_column).ToString
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data_row("id").ToString()
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If

                    If Not IsReadOnly Then
                        Try

                            If i.control_types.name = "CHECKBOX" Then
                                onchange = " onclick=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "
                            Else
                                onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                            End If
                        Catch ex As Exception

                            If i.control_types.name = "CHECKBOX" Then
                                onchange = " onclick=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "

                            Else
                                onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "

                            End If

                        End Try
                    End If


                    If IsReadOnly Then
                        onchange = onchange & " readonly='readonly'  "
                    End If

                    If i.disabled Then
                        onchange = onchange & " disabled='disabled' "
                    End If
                    If i.is_required Then
                        onchange = onchange & " required='required' "
                    End If

                    If value Is Nothing Or value = "" Then
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.readonly Then
                            value = DatabaseHelp.GetDefaultQueryValue(ParseQuery(page.module, data_row, i.default_value))
                        End If
                    End If


                    Dim display = True
                    If Not i.condition Is Nothing Then
                        If i.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.module_items.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If

                    End If
                    Dim displayCondition = ""
                    'If Not display Then
                    '    displayCondition = " disabled='disabled'"
                    'End If

                    If i.is_required Then
                        displayCondition = displayCondition & " required='required' "
                    End If

                    Dim vv = GetValidation(i, i.module_items.slug & "" & Id, value, data_row)

                    If display Then

                        If hide = False Then
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)

                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DROPDOWN" Then
                                    html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, data_row("id").ToString, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True, data_row, onchange & displayCondition)
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, data_row("id").ToString, True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabel(i, value, data_row, )


                                End If
                            Catch ex As Exception
                                log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                                log("Rendering Error: " & i.module_items.name & " : " & ex.StackTrace)
                            End Try

                        End If
                    Else
                        html = html & BuilderHelper.Hidden2(i.slug & "" & Id, value)
                    End If


                    html = html & "</div>"
                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button></div>"

            html = html + "</form>"
        End If


        'html = html & "</div>"





        If showTitle Then
            html = html & "</div>"
        End If

        If showSubModule Then
            If Not data_row Is Nothing Then
                Try
                    If Not IsDBNull(data_row("note")) Then
                        If Not data_row("note") Is Nothing And data_row("note") <> "" Then
                            Helper.log("Data row: " & data_row("note"))
                            Dim n As String = data_row("note")
                            Dim reference = JsonConvert.DeserializeObject(Of List(Of SubReference))(data_row("note"))

                            If Not reference Is Nothing Then
                                For Each i In reference

                                    If Not i.field Is Nothing And Not i.module Is Nothing And Not i.data Is Nothing Then
                                        Try
                                            Dim db As New BSABEntities
                                            Try
                                                Dim ref_mod = db.modules.Single(Function(f) f.id = i.module)
                                                Dim ref_page = ref_mod.module_pages.First(Function(f) f.page_type_id = 2)
                                                Dim ref_data = DatabaseHelp.GetModuleData(ref_mod, i.data)


                                                'html = html & "<div class='card-body'>"
                                                html = html & BuilderHelper.Form(ref_page, i.data & "_" & i.module.ToString, HttpContext.Current.Request.Url.AbsoluteUri, ref_data, Nothing, Nothing, IsReadOnly, reference, n)
                                                'html = html & "</div>"
                                            Catch ex As Exception
                                                Helper.log("Sub Reference Error 2: " & ex.Message)
                                            End Try

                                        Catch ex As Exception
                                            Helper.log("Sub Reference Error 2: " & ex.Message)
                                        End Try
                                    End If



                                Next
                            End If

                        End If
                    End If
                Catch ex As Exception
                    Helper.log("Sub Reference Error 2: " & ex.Message)
                End Try

            End If

        End If

        Return html
    End Function


    Public Shared Function FormForm(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "") As String

        Dim html As String = ""




        If showTitle Then
            html = html & "<div class='card'>"
            html = html & "<div class='card-header border-purple header-elements-inline'>"
            html = html & "<h6> <i class='" & page.module.icon & "'></i> <span>" & page.name & "</span></h6>"
            html = html & "<div class='header-elements'>"
            html = html & "<div class='list-icons'>"

            html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

            html = html & "</div>"


            html = html & "</div>"
            html = html & "</div>"
        End If



        html = html & "<div runat='server' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-body' class='card-body'>"
        If IsReadOnly = False Then
            html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "' onSubmit='event.preventDefault(); return postFormAjax(this);'>"

        End If

        Dim data_id = ""
        'For Each i In page.module.module_items
        '    If Not hiddens Is Nothing Then
        '        For Each h In hiddens
        '            If h.Name = i.database_column Then
        '                html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

        '            End If
        '        Next
        '    End If
        'Next
        If Not hiddens Is Nothing Then
            For Each h In hiddens
                html = html & BuilderHelper.Hidden2(h.Name & "" & Id, h.Value)
            Next
        End If
        Dim data_row As DataRow = Nothing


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
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
                    html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                    Dim value = ""

                    If Not data Is Nothing Then
                        data_row = data
                        Try
                            Dim v = data_row(i.module_items.database_column).ToString
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data_row("id").ToString()
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If
                    Try

                        If i.control_types.name = "CHECKBOX" Then
                            onchange = " onclick=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "
                        Else
                            onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                        End If
                    Catch ex As Exception

                        If i.control_types.name = "CHECKBOX" Then
                            onchange = " onclick=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "

                        Else
                            onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "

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

                    If value Is Nothing Or value = "" Then
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.readonly Then
                            value = DatabaseHelp.GetDefaultQueryValue(ParseQuery(page.module, data_row, i.default_value))
                        End If
                    End If


                    Dim display = True
                    If Not i.condition Is Nothing Then
                        If i.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.module_items.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If

                    End If
                    Dim displayCondition = ""
                    'If Not display Then
                    '    displayCondition = " disabled='disabled'"
                    'End If

                    If i.is_required Then
                        displayCondition = displayCondition & " required='required' "
                    End If

                    Dim vv = GetValidation(i, i.module_items.slug & "" & Id, value, data_row)

                    If display Then

                        If hide = False Then
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition, vv, data_row)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition, vv, data_row)

                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DROPDOWN" Then
                                    html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, data_row("id").ToString, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True, data_row, onchange & displayCondition)
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, data_row("id").ToString, True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabel(i, value, data_row, )


                                End If
                            Catch ex As Exception
                                log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                                log("Rendering Error: " & i.module_items.name & " : " & ex.StackTrace)
                            End Try

                        End If
                    Else
                        html = html & BuilderHelper.Hidden2(i.slug & "" & Id, value)
                    End If


                    html = html & "</div>"
                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button></div>"

            html = html + "</form>"
        End If


        html = html & "</div>"





        If showTitle Then
            html = html & "</div>"
        End If


        Return html
    End Function

    Public Shared Function Form2(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional autoSave As Boolean = True) As String

        Dim html As String = ""




        If showTitle Then
            html = html & "<div class='card'>"
            html = html & "<div class='card-header border-purple header-elements-inline'><h6> <i class='" & page.module.icon & "'></i> <a href='Viewer?module=" & page.module.id & "'>" & page.module.name & "</a> <span>" & page.name & "</span></h6>"
            html = html & "<div class='header-elements'><div class='list-icons'>"

            html = html & "<a target='' href='Viewer?module=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-list-unordered '></i> " & "</a>"


            If BSAB_Regulat.Helper.IsInRole("1", HttpContext.Current.Session("CURRENT_USER_ROLES")) Then
                html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a><a href'#' data-popup='tooltip' title=" & page.module.database_table & "><i class='icon-database ml-2'></i> " & "</a>"
            End If

            html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

            html = html & "</div>"

            Try
                Dim u = Helper.GetUser(data("created_by"))
                'html = html & "<p>Created by: " & u("first_name") & " " & u("last_name") & " Date Created: " & data("date_created") & "</p>"
            Catch ex As Exception

            End Try

            html = html & "</div>"
            html = html & "</div>"
        End If



        html = html & "<div runat='server' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-body' class='card-body'>"
        If IsReadOnly = False Then
            html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "' onSubmit='event.preventDefault(); return postFormAjax(this);'>"

        End If

        Dim data_id = ""
        'For Each i In page.module.module_items
        '    If Not hiddens Is Nothing Then
        '        For Each h In hiddens
        '            If h.Name = i.database_column Then
        '                html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

        '            End If
        '        Next
        '    End If
        'Next
        If Not hiddens Is Nothing Then
            For Each h In hiddens
                html = html & BuilderHelper.Hidden2(h.Name & "" & Id, h.Value)
            Next
        End If
        Dim data_row As DataRow = Nothing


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
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
                    html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
                    Dim value = ""

                    If Not data Is Nothing Then
                        data_row = data
                        Try
                            Dim v = data_row(i.module_items.database_column).ToString
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data_row("id").ToString()
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If

                    If autoSave Then
                        Try
                            onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                        Catch ex As Exception
                            onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "');"" "



                        End Try
                    End If


                    If IsReadOnly Then
                        onchange = onchange & " readonly='readonly' disabled='disabled' "
                    End If

                    If i.disabled Then
                        onchange = onchange & " disabled='disabled' "
                    End If
                    If i.is_required Then
                        onchange = onchange & " required='required' "
                    End If

                    If value Is Nothing Or value = "" Then
                        If Not i.default_value Is Nothing And i.default_value <> "" And i.readonly Then
                            value = DatabaseHelp.GetDefaultQueryValue(ParseQuery(page.module, data_row, i.default_value))
                        End If
                    End If


                    Dim display = True
                    If Not i.condition Is Nothing Then
                        If i.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If
                    ElseIf Not i.module_items.condition Is Nothing Then
                        If i.module_items.condition <> "" Then
                            Dim condition = Helper.ParseQuery(i.module_items.module, data_row, i.module_items.condition)
                            display = BuilderHelper.EvaluateSQL(condition, i.module_items.module)
                        End If

                    End If
                    Dim displayCondition = ""
                    'If Not display Then
                    '    displayCondition = " disabled='disabled'"
                    'End If

                    Dim vv = GetValidation(i, i.module_items.slug & "" & Id, value, data_row)

                    If display Then

                        If hide = False Then
                            Try
                                If i.control_types.name = "SHORT-TEXT" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition, vv)
                                ElseIf i.control_types.name = "COLOR-PICKER" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)

                                ElseIf i.control_types.name = "PASSWORD" Then
                                    html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "LONG-TEXT" Then
                                    html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DROPDOWN" Then
                                    html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                    html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "MODULE" Then
                                    html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, data_row, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "ENUMERATION" Then
                                    html = html & BuilderHelper.ModalEnumerationAjax(i, data_row("id").ToString, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "CHECKBOX" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "RADIO-GROUP" Then
                                    html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "DATETIME" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                    html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True, data_row, onchange & displayCondition)
                                ElseIf i.control_types.name = "IMAGE" Then
                                    html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
                                ElseIf i.control_types.name = "DATE" Then
                                    html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                                ElseIf i.control_types.name = "WYSIWYG" Then
                                    html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                                ElseIf i.control_types.name = "DOCUMENT" Then

                                    html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, data_row("id").ToString, True, parent, note)
                                ElseIf i.control_types.name = "HTML-CODE" Then
                                    html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                                ElseIf i.control_types.name = "SUB-MODULE" Then
                                    html = html & GetLabel(i, value, data_row, )


                                End If
                            Catch ex As Exception
                                log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                                log("Rendering Error: " & i.module_items.name & " : " & ex.StackTrace)
                            End Try

                        End If
                    Else
                        html = html & BuilderHelper.Hidden2(i.slug & "" & Id, value)
                    End If


                    html = html & "</div>"
                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)
        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button></div>"

            html = html + "</form>"
        End If


        html = html & "</div>"





        If showTitle Then
            html = html & "</div>"
        End If

        If showSubModule Then
            If Not data_row Is Nothing Then
                Try
                    If Not IsDBNull(data_row("note")) Then
                        If Not data_row("note") Is Nothing And data_row("note") <> "" Then
                            Helper.log("Data row: " & data_row("note"))
                            Dim n As String = data_row("note")
                            Dim reference = JsonConvert.DeserializeObject(Of List(Of SubReference))(data_row("note"))

                            If Not reference Is Nothing Then
                                For Each i In reference

                                    If Not i.field Is Nothing And Not i.module Is Nothing And Not i.data Is Nothing Then
                                        Try
                                            Dim db As New BSABEntities
                                            Try
                                                Dim ref_mod = db.modules.Single(Function(f) f.id = i.module)
                                                Dim ref_page = ref_mod.module_pages.First(Function(f) f.page_type_id = 2)
                                                Dim ref_data = DatabaseHelp.GetModuleData(ref_mod, i.data)


                                                'html = html & "<div class='card-body'>"
                                                html = html & BuilderHelper.Form(ref_page, i.data & "_" & i.module.ToString, HttpContext.Current.Request.Url.AbsoluteUri, ref_data, Nothing, Nothing, IsReadOnly, reference, n)
                                                'html = html & "</div>"
                                            Catch ex As Exception
                                                Helper.log("Sub Reference Error 2: " & ex.Message)
                                            End Try

                                        Catch ex As Exception
                                            Helper.log("Sub Reference Error 2: " & ex.Message)
                                        End Try
                                    End If



                                Next
                            End If

                        End If
                    End If
                Catch ex As Exception
                    Helper.log("Sub Reference Error 2: " & ex.Message)
                End Try

            End If

        End If

        Return html
    End Function


    Public Shared Function Form2html(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional Form As Dictionary(Of String, String) = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True, Optional showTitle As Boolean = True, Optional action As String = "/PostAjax/", Optional modalID As String = "", Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True, Optional autoCols As Boolean = False) As String

        Dim html As String = ""


        html = html & "<div class='card'>"

        If showTitle Then

            html = html & "<div class='card-header border-purple  text-white d-flex justify-content-between'><h6> <i class='" & page.module.icon & "'></i> <a href='Viewer?module=" & page.module.id & "'>" & page.module.name & "</a> <span>" & page.name & "</span></h6>"
            html = html & "<div class='header-elements'><div class='list-icons text-white' >"


            'If Not db Is Nothing Then
            '    For Each s In db.module_items.Where(Function(f) f.foreign_module_id = page.module.id)
            '        If s.module1.module_type_id = 2 And Not data(s.database_column) Is Nothing Then
            '            html = html & "<a href='#' data-bs-target='#View-Sub-" & s.id & "' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='modal'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a>"
            '        End If
            '    Next
            'End If



            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                    html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
                    html = html & "<a onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-" & Id & "'  href='#' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer'></i>&nbsp; Design</a>"
                End If
            End If


            html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

            html = html & "</div>"

            Try
                Dim u = Helper.GetUser(data("created_by"))
                'html = html & "<p>Created by: " & u("first_name") & " " & u("last_name") & " Date Created: " & data("date_created") & "</p>"
            Catch ex As Exception

            End Try

            html = html & "</div>"
            html = html & "</div>"
        End If



        html = html & "<div runat='server' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-body' class='card-body'>"
        If IsReadOnly = False Then
            html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "' onSubmit='event.preventDefault(); return postFormAjax(this,""" & return_url & """,""container-" & Id & """);'>"

        End If

        Dim data_id = ""
        'For Each i In page.module.module_items
        '    If Not hiddens Is Nothing Then
        '        For Each h In hiddens
        '            If h.Name = i.database_column Then
        '                html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

        '            End If
        '        Next
        '    End If
        'Next
        If Not hiddens Is Nothing Then
            For Each h In hiddens
                html = html & BuilderHelper.Hidden2(h.Name & "" & Id, h.Value)
            Next
        End If
        Dim data_row As DataRow = Nothing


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



        Dim listItem = Helper.GetFormItems(page, autoCols, cols, Session, Form, data_row)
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

                    If Not data Is Nothing Then
                        data_row = data
                        Try
                            Dim v = data_row(i.module_items.database_column).ToString
                            If Not IsDBNull(v) Then
                                value = v
                            End If
                        Catch ex As Exception

                        End Try


                        data_id = data_row("id").ToString()
                    End If
                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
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
                    '    onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "');"" "

                    'End If

                    If silentSave And page.page_type_id = 2 Then
                        onchange = " onchange=""return silentSave('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','" & data("id").ToString() & "','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

                    End If

                    If silentAdd And page.page_type_id = 1 Then
                        onchange = " onchange=""return silentAdd('form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "','" & page.id & "','','" & Id & "','" & return_url & "','" & autoCols.ToString() & "','" & Id & "');"" "

                    End If


                    If IsReadOnly Then
                        onchange = onchange & " readonly='readonly' disabled='disabled' "
                    End If

                    If i.disabled Then
                        onchange = onchange & " disabled='disabled' "
                    End If
                    If i.is_required Then
                        onchange = onchange & " required='required' "
                    End If

                    If value Is Nothing Or value = "" Then
                        If Not i.default_value Is Nothing And i.default_value <> "" Then
                            value = DatabaseHelp.GetDefaultQueryValue(ParseQueryHtml(page.module, data_row, i.default_value, Session, Form))
                        End If
                    End If

                    ''Parse InitialValue
                    If page.page_type_id = 1 Then
                        If Helper.HasInitialValue(i.module_items) Then
                            If Not Form Is Nothing Then
                                value = DatabaseHelp.GetItemInitialValue(i.module_items, Form, Id, Session)
                            End If

                        End If
                    Else
                        If Helper.HasCalculatedValue(i.module_items) Then
                            If Not data_row Is Nothing Then
                                value = DatabaseHelp.GetItemCalculatedValue(i.module_items, data_row, Session, Form)
                            End If

                        End If
                    End If




                    Dim displayCondition = ""
                    'If Not display Then
                    '    displayCondition = " disabled='disabled'"
                    'End If

                    If Not i.module_items.data_source Is Nothing Then
                        If i.module_items.data_source <> "" Then
                            Try
                                Dim source = JsonConvert.DeserializeObject(Of ModuleItemSource)(i.module_items.data_source)
                                value = Helper.GetModuleItemValueFromSource(source)
                            Catch ex As Exception

                            End Try
                        End If
                    End If

                    If i.module_items.data_types.name = "Decimal" Then
                        Try
                            Dim dp = Decimal.Parse(value)
                            value = dp.ToString("N2")
                        Catch ex As Exception

                        End Try

                    End If


                    Dim vv = GetValidationHtml(i, i.module_items.slug & "" & Id, value, Session, Form, return_url, data_row)

                    If hide = False Then
                        Try
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition, vv)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)

                            ElseIf i.control_types.name = "PASSWORD" Then
                                html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.DropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data_row, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdownHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data_row, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControlHtml(i, i.module_items.slug & "" & Id, value, Session, Form, data_row, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, data_row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, return_url, True, data_row, onchange & displayCondition)
                            ElseIf i.control_types.name = "IMAGE" Then
                                html = html & Controls.Imagehtml(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, return_url, True)
                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id, value, Session, Form, True, onchange & displayCondition)
                            ElseIf i.control_types.name = "WYSIWYG" Then
                                html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DOCUMENT" Then
                                html = html & Controls.DOCUMENTHtml(i, i.module_items.slug & "" & Id, data_row("id").ToString, Session, data_row, True, parent, note)
                            ElseIf i.control_types.name = "HTML-CODE" Then
                                html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "SUB-MODULE" Then
                                html = html & GetLabelHtml(i, value, data_row, Session, Form, return_url)


                            End If

                            html = html & "<br/>" & vbCrLf
                        Catch ex As Exception
                            log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
                            log("Rendering Error: " & i.module_items.name & " : " & ex.StackTrace)
                        End Try
                    Else
                        html = html & BuilderHelper.Hidden2(i.slug & "" & Id, value)
                    End If


                    html = html & "</div>"
                Next

            Next
            If showTitle Then

            End If
            html = html & "</div>"

        Next






        html = html & BuilderHelper.Hidden2("page_id", page.id)
        html = html & BuilderHelper.Hidden2("data_id", data_id)
        html = html & BuilderHelper.Hidden2("prefix", Id)

        html = html & BuilderHelper.Hidden2("return_url", return_url)
        If IsReadOnly = False Then
            html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button> </div>"
            html = html & "<div class='card-footer' id='container-" & Id & "'></div>"
            html = html + "</form>"
        End If


        html = html & "</div>"





        If showTitle Then

        End If
        html = html & "</div>"
        If showSubModule Then
            If Not data_row Is Nothing Then
                Try
                    Try
                        If Not IsDBNull(data_row("note")) Then
                            If Not data_row("note") Is Nothing And data_row("note") <> "" Then
                                Helper.log("Data row: " & data_row("note"))
                                Dim n As String = data_row("note")
                                Dim reference = JsonConvert.DeserializeObject(Of List(Of SubReference))(data_row("note"))

                                If Not reference Is Nothing Then
                                    For Each i In reference

                                        If Not i.field Is Nothing And Not i.module Is Nothing And Not i.data Is Nothing Then
                                            Try
                                                Dim db As New BSABEntities
                                                Try
                                                    Dim ref_mod = db.modules.Single(Function(f) f.id = i.module)
                                                    Dim ref_page = ref_mod.module_pages.First(Function(f) f.page_type_id = 2)
                                                    Dim ref_data = DatabaseHelp.GetModuleData(ref_mod, i.data)
                                                    Dim rdr = ref_data.Rows

                                                    'html = html & "<div class='card-body'>"
                                                    html = html & BuilderHelper.Form2html(ref_page, i.data & "_" & i.module.ToString, return_url, Form, Session, rdr(0), Nothing, Nothing, IsReadOnly, reference, n)
                                                    'html = html & "</div>"
                                                Catch ex As Exception
                                                    Helper.log("Sub Reference Error 2: " & ex.Message)
                                                End Try

                                            Catch ex As Exception
                                                Helper.log("Sub Reference Error 2: " & ex.Message)
                                            End Try
                                        End If



                                    Next
                                End If

                            End If
                        End If
                    Catch ex As Exception

                    End Try

                Catch ex As Exception
                    Helper.log("Sub Reference Error 2: " & ex.Message)
                End Try

            End If

        End If

        If Session.ContainsKey("CURRENT_USER_ROLES") Then
            If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                html = html & "<div id='EditDesigner-" & Id & "' class='modal fade'>" & vbCrLf
                html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
                html = html & "<div class='modal-content '>" & vbCrLf
                html = html & "<div class='modal-header'>" & vbCrLf
                html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
                html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>& times;</button>" & vbCrLf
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





        Return html
    End Function

    'Public Shared Function FilterForm2(ByVal page As [module], ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional IsReadOnly As Boolean = False, Optional parent As List(Of SubReference) = Nothing, Optional note As String = Nothing, Optional showSubModule As Boolean = True) As String

    '    Dim html As String = ""
    '    Dim action As String = "/PostAjax/"


    '    html = html & "<div class='card'><div class='card-header border-purple header-elements-inline'><h6> " & page.name & "</h6>"
    '    html = html & "<div class='header-elements'><div class='list-icons'>"
    '    
    '    html = html & "<a target='' href='Viewer?module=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-list-unordered '></i> " & "</a>"

    '    If Not System.Web.HttpContext.Current.Session("USER") Is Nothing Then
    '        Dim user = System.Web.HttpContext.Current.Session("USER")
    '        Try
    '            If user("is_admin") = "1" Then
    '                html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a><a href'#' data-popup='tooltip' title=" & page.module.database_table & "><i class='icon-database ml-2'></i> " & "</a>"

    '            Else

    '            End If
    '        Catch ex As Exception

    '        End Try

    '    End If

    '    html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"

    '    html = html & "</div></div></div>"

    '    html = html & "<div runat='server' id='form-" & page.id.ToString & "-" & page.id.ToString & Id & "-body' class='card-body'>"
    '    If IsReadOnly = False Then
    '        html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.id.ToString & "-" & page.id.ToString & "-" & page.id.ToString & "-" & Id & "' onSubmit='event.preventDefault(); return postFormAjax(this);'>"

    '    End If

    '    Dim data_id = ""
    '    For Each i In page.module_items
    '        If Not hiddens Is Nothing Then
    '            For Each h In hiddens
    '                If h.Name = i.database_column Then
    '                    html = html & BuilderHelper.Hidden2(i.slug & "" & Id, h.Value)

    '                End If
    '            Next
    '        End If
    '    Next
    '    Dim data_row As DataRow = Nothing


    '    Dim rows As Integer = 0
    '    Dim cols As Integer = 0
    '    Try
    '        rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
    '    Catch ex As Exception
    '        rows = page.module_page_items.Count
    '    End Try
    '    Try
    '        cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
    '    Catch ex As Exception
    '        cols = 1
    '    End Try

    '    Dim dm As Integer = 12
    '    Try
    '        dm = 12 / cols
    '    Catch ex As Exception

    '    End Try

    '    For indexr As Integer = 1 To rows
    '        html = html & "<div class='row'>"
    '        For indexc As Integer = 1 To cols

    '            Dim ic = indexc
    '            Dim ir = indexr
    '            For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)
    '                html = html & "<div class='col-md-" & (dm * i.colspan) & "'>"
    '                Dim value = ""

    '                If Not data Is Nothing Then
    '                    data_row = data
    '                    Try
    '                        Dim v = data_row(i.module_items.database_column)
    '                        If Not IsDBNull(v) Then
    '                            value = v
    '                        End If
    '                    Catch ex As Exception

    '                    End Try


    '                    data_id = data_row("id")
    '                End If
    '                Dim hide As Boolean = False
    '                If Not hiddens Is Nothing Then
    '                    For Each h In hiddens
    '                        If h.Name = i.module_items.database_column Then
    '                            'html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value)
    '                            hide = True
    '                        End If
    '                    Next
    '                End If

    '                If Not defaults Is Nothing Then
    '                    For Each d In defaults
    '                        If d.Name = i.module_items.name Then
    '                            value = d.Value
    '                        End If
    '                    Next
    '                End If

    '                If hide = False Then
    '                    Try
    '                        If i.control_types.name = "SHORT-TEXT" Then
    '                            html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "LONG-TEXT" Then
    '                            html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "DROPDOWN" Then
    '                            html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, data_row, True)
    '                        ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
    '                            html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, data_row, True)
    '                        ElseIf i.control_types.name = "MODULE" Then
    '                            html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, data_row, True)
    '                        ElseIf i.control_types.name = "CHECKBOX" Then
    '                            html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "RADIO-GROUP" Then
    '                            html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "DATETIME" Then
    '                            html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "FILE-UPLOAD" Then
    '                            html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
    '                        ElseIf i.control_types.name = "IMAGE" Then
    '                            html = html & Image(i, i.module_items.slug & "" & Id, value, page.module_id, data_id, True)
    '                        ElseIf i.control_types.name = "DATE" Then
    '                            html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "WYSIWYG" Then
    '                            html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
    '                        ElseIf i.control_types.name = "DOCUMENT" Then

    '                            html = html & DOCUMENT(i, i.module_items.slug & "" & Id, data_row("id"), True, parent, note)
    '                        ElseIf i.control_types.name = "HTML-CODE" Then
    '                            html = html & HTMLCode(i, i.module_items.slug & "" & Id, value)
    '                        ElseIf i.control_types.name = "SUB-MODULE" Then
    '                            html = html & GetLabel(i, value, data_row, )


    '                        End If
    '                    Catch ex As Exception
    '                        log("Rendering Error: " & i.module_items.name & " : " & ex.Message)
    '                    End Try

    '                End If



    '                html = html & "</div>"
    '            Next

    '        Next
    '        html = html & "</div>"
    '    Next






    '    html = html & BuilderHelper.Hidden2("page_id", page.id)
    '    html = html & BuilderHelper.Hidden2("data_id", data_id)
    '    html = html & BuilderHelper.Hidden2("prefix", Id)
    '    html = html & BuilderHelper.Hidden2("return_url", return_url)
    '    If IsReadOnly = False Then
    '        html = html & "<div class='card-footer d-flex justify-content-between align-items-center  border-top-0'><button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'>Save <i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-paperplane ml-2'></i></button></div>"

    '        html = html + "</form>"
    '    End If


    '    html = html & "</div>"






    '    html = html & "</div>"
    '    If showSubModule Then
    '        If Not data_row Is Nothing Then
    '            Try
    '                If Not IsDBNull(data_row("note")) Then
    '                    If Not data_row("note") Is Nothing And data_row("note") <> "" Then
    '                        Helper.log("Data row: " & data_row("note"), True)
    '                        Dim n As String = data_row("note")
    '                        Dim reference = JsonConvert.DeserializeObject(Of List(Of SubReference))(data_row("note"))

    '                        If Not reference Is Nothing Then
    '                            For Each i In reference

    '                                If Not i.field Is Nothing And Not i.module Is Nothing And Not i.data Is Nothing Then
    '                                    Try
    '                                        Dim db As New BusinessSuiteEntities
    '                                        Try
    '                                            Dim ref_mod = db.modules.Single(Function(f) f.id = i.module)
    '                                            Dim ref_page = ref_mod.module_pages.First(Function(f) f.page_type_id = 2)
    '                                            Dim ref_data = DatabaseHelp.GetModuleData(ref_mod, i.data)


    '                                            'html = html & "<div class='card-body'>"
    '                                            html = html & BuilderHelper.Form(ref_page, i.data & "_" & i.module.ToString, HttpContext.Current.Request.Url.AbsoluteUri, ref_data, Nothing, Nothing, IsReadOnly, reference, n)
    '                                            'html = html & "</div>"
    '                                        Catch ex As Exception
    '                                            Helper.log("Sub Reference Error 2: " & ex.Message, True)
    '                                        End Try

    '                                    Catch ex As Exception
    '                                        Helper.log("Sub Reference Error 2: " & ex.Message, True)
    '                                    End Try
    '                                End If



    '                            Next
    '                        End If

    '                    End If
    '                End If
    '            Catch ex As Exception
    '                Helper.log("Sub Reference Error 2: " & ex.Message, True)
    '            End Try

    '        End If

    '    End If

    '    Return html
    'End Function

    Public Shared Function EditTable(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""

        html = html & "<div class='table-responsive'><table class='table text-nowrap'>"
        html = html & "<thead><tr><th>Action</th>"
        html = html & "<th><div><table><tbody><tr>"
        'For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
        '    html = html & "<td>" & i.module_items.name & "</td>"
        'Next
        html = html & "</tr></tbody></table></div></th>"
        html = html & "<th></th>"
        html = html & "</tr></thead>"
        html = html & "<tbody>"
        For Each row As DataRow In data.Rows
            Dim al As String = ""
            If page.module.alias <> "" Or Not page.module.alias Is Nothing Then
                Dim a = row(page.module.alias)
                If Not IsDBNull(a) Then
                    al = a
                Else
                    al = "Record " & row("id")
                End If
            End If
            html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>"

            html = html & "<tr>"

            html = html & "<td>"
            If Not page.edit_page Is Nothing Then


            End If
            html = html & "<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>"
            html = html & "<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='btn btn-light btn-xs'  ><i class='ph-binoculars ml-2'></i></a> "
            '' html = html & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-light btn-xs", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, True)

            html = html & "</td>"
            html = html & "<td>"
            html = html & "<div class=''>"
            html = html & "<div class=''>"

            Dim rows As Integer = 0
            Dim cols As Integer = 0

            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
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
                    Dim colspan = page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).Max(Function(f) f.colspan)

                    If colspan > 0 Then
                        dm = dm * colspan
                    End If

                    html = html & "<div class='col-md-" & dm & "'>"

                    For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If IsDBNull(v) = False Then
                            value = v
                        End If


                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id"), h.Value)
                                    hide = True
                                End If
                            Next
                        End If

                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

                        If hide = False Then
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)

                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, True)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True, row, onchange)

                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange)
                            ElseIf i.control_types.name = "LABEL" Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), value)
                                html = html & BuilderHelper.GetLabel(i, value, row)
                            End If
                        End If


                    Next
                    html = html & "</div>"
                Next
                html = html & "</div>"
            Next



            'html = html & "<table><tbody><tr>"
            '    For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
            '        html = html & "<td>"
            '        Dim value = ""
            '        Dim v = row(i.module_items.database_column)
            '        If IsDBNull(v) = False Then
            '            value = v
            '        End If


            '        Dim hide As Boolean = False
            '        If Not hiddens Is Nothing Then
            '            For Each h In hiddens
            '                If h.Name = i.module_items.database_column Then
            '                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id"), h.Value)
            '                    hide = True
            '                End If
            '            Next
            '        End If

            '        If hide = False Then
            '            If i.control_types.name = "SHORT-TEXT" Then
            '                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "LONG-TEXT" Then
            '                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "DROPDOWN" Then
            '                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, False)
            '            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
            '                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, False)
            '            ElseIf i.control_types.name = "MODULE" Then
            '                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id & row("id"), value, row, False)
            '            ElseIf i.control_types.name = "CHECKBOX" Then
            '                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "RADIO-GROUP" Then
            '                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "DATETIME" Then
            '                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "FILE-UPLOAD" Then
            '                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"))

            '            ElseIf i.control_types.name = "DATE" Then
            '                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "LABEL" Then
            '                html = html & BuilderHelper.GetLabel(i, value, row)
            '            End If
            '        End If

            '        html = html & "</td>"
            '    Next

            '    html = html & "<td>"
            '    html = html & "<button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-floppy ml-2'></i></button>"
            '    html = html & "</td>"
            '    html = html & "</tr></tbody></table>"
            '    html = html & BuilderHelper.Hidden2("page_id", page.id)
            '    html = html & BuilderHelper.Hidden2("data_id", row("id"))
            '    html = html & BuilderHelper.Hidden2("prefix", page.id & row("id"))
            '    html = html & BuilderHelper.Hidden2("return_url", return_url)
            '    html = html & "</form>"
            '    html = html & "</div>"
            '    html = html & "</div>"
            '    html = html & "</div>"
            '    html = html & "</td>"

            html = html & "</tr>"
            html = html & BuilderHelper.Hidden2("page_id", page.id)
            html = html & BuilderHelper.Hidden2("data_id", row("id"))
            html = html & BuilderHelper.Hidden2("prefix", page.id & row("id"))
            html = html & BuilderHelper.Hidden2("return_url", return_url)
            html = html & "</form>"

        Next row





        html = html & "</tbody>"
        html = html & "</table>"
        html = html & "</div>"

        Return html
    End Function



    Public Shared Sub EditTable2(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByRef Response As HttpResponse, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing)




        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""
        Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button>")
        Response.Write("<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>")
        Response.Write("<div class='modal-dialog'>")
        Response.Write("<div class='modal-content'>")
        Response.Write("<div class='modal-header'>")
        Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>")
        Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
        Response.Write("</div>")
        Response.Write("<div class='modal-body'>")
        Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, hiddens))
        Response.Write("</div>")
        Response.Write("<div class='modal-footer'>")
        Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
        Response.Write("</div>")
        Response.Write("</div>")
        Response.Write("</div>")
        Response.Write("</div>")

        Response.Write("<div class='table-responsive'><table class='table text-nowrap'>")
        Response.Write("<thead><tr><th>Action</th>")
        Response.Write("<th><div><table><tbody><tr>")
        'For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
        '    Response.Write("<td>" & i.module_items.name & "</td>")
        'Next
        Response.Write("</tr></tbody></table></div></th>")
        Response.Write("<th></th>")
        Response.Write("</tr></thead>")
        Response.Write("<tbody>")
        For Each row As DataRow In data.Rows
            Dim al As String = ""
            If page.module.alias <> "" Or Not page.module.alias Is Nothing Then
                Dim a = row(page.module.alias)
                If Not IsDBNull(a) Then
                    al = a
                Else
                    al = "Record " & row("id")
                End If
            End If
            Response.Write("<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>")

            Response.Write("<tr>")

            Response.Write("<td>")
            If Not page.edit_page Is Nothing Then


            End If
            Response.Write("<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>")
            Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='btn btn-light btn-xs'  ><i class='ph-binoculars ml-2'></i></a> ")
            '' html = html & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn btn-light btn-xs", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, True)

            Response.Write("</td>")
            Response.Write("<td>")
            Response.Write("<div class=''>")
            Response.Write("<div class=''>")

            Dim rows As Integer = 0
            Dim cols As Integer = 0

            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
            Dim dm As Integer = 12
            Try
                dm = 12 / cols
            Catch ex As Exception

            End Try


            For indexr As Integer = 1 To rows
                Response.Write("<div class='row'>")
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
                        Response.Write("<div class='col-md-" & cdm & "'>")
                    End If


                    For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If IsDBNull(v) = False Then
                            value = v
                        End If


                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id"), h.Value)
                                    hide = True
                                End If
                            Next
                        End If

                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

                        If hide = False Then
                            If i.control_types.name = "SHORT-TEXT" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange))

                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                Response.Write(BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                Response.Write(BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange))
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                Response.Write(BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange))
                            ElseIf i.control_types.name = "MODULE" Then
                                Response.Write(BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange))
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                Response.Write(BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                Response.Write(BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, True))
                            ElseIf i.control_types.name = "DATETIME" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                Response.Write(BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True, row, onchange))

                            ElseIf i.control_types.name = "DATE" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf i.control_types.name = "LABEL" Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), value)
                                Response.Write(BuilderHelper.GetLabel(i, value, row))
                            End If
                        End If


                    Next


                    If itemNumber > 0 Then
                        Response.Write("</div>")
                    End If
                Next
                Response.Write("</div>")
            Next



            'html = html & "<table><tbody><tr>"
            '    For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
            '        html = html & "<td>"
            '        Dim value = ""
            '        Dim v = row(i.module_items.database_column)
            '        If IsDBNull(v) = False Then
            '            value = v
            '        End If


            '        Dim hide As Boolean = False
            '        If Not hiddens Is Nothing Then
            '            For Each h In hiddens
            '                If h.Name = i.module_items.database_column Then
            '                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id"), h.Value)
            '                    hide = True
            '                End If
            '            Next
            '        End If

            '        If hide = False Then
            '            If i.control_types.name = "SHORT-TEXT" Then
            '                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "LONG-TEXT" Then
            '                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "DROPDOWN" Then
            '                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, False)
            '            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
            '                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, False)
            '            ElseIf i.control_types.name = "MODULE" Then
            '                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id & row("id"), value, row, False)
            '            ElseIf i.control_types.name = "CHECKBOX" Then
            '                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "RADIO-GROUP" Then
            '                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "DATETIME" Then
            '                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "FILE-UPLOAD" Then
            '                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"))

            '            ElseIf i.control_types.name = "DATE" Then
            '                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, False)
            '            ElseIf i.control_types.name = "LABEL" Then
            '                html = html & BuilderHelper.GetLabel(i, value, row)
            '            End If
            '        End If

            '        html = html & "</td>"
            '    Next

            '    html = html & "<td>"
            '    html = html & "<button type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-button-icon' class='icon-floppy ml-2'></i></button>"
            '    html = html & "</td>"
            '    html = html & "</tr></tbody></table>"
            '    html = html & BuilderHelper.Hidden2("page_id", page.id)
            '    html = html & BuilderHelper.Hidden2("data_id", row("id"))
            '    html = html & BuilderHelper.Hidden2("prefix", page.id & row("id"))
            '    html = html & BuilderHelper.Hidden2("return_url", return_url)
            '    html = html & "</form>"
            '    html = html & "</div>"
            '    html = html & "</div>"
            '    html = html & "</div>"
            '    html = html & "</td>"

            Response.Write("</tr>")
            Response.Write(BuilderHelper.Hidden2("page_id", page.id))
            Response.Write(BuilderHelper.Hidden2("data_id", row("id")))
            Response.Write(BuilderHelper.Hidden2("prefix", page.id & row("id")))
            Response.Write(BuilderHelper.Hidden2("return_url", return_url))
            Response.Write("</form>")

        Next row





        Response.Write("</tbody>")
        Response.Write("</table>")
        Response.Write("</div>")

    End Sub



    Public Shared Function EditTableHtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional autoCols As Boolean = False) As String




        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""
        'html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button>"
        'html = html & "<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>"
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

        html = html & BSAB_Regulat.BuilderHelper.ModalFormAjaxHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), page.module.module_pages.First(Function(f) f.page_type_id = 1).name, "modal_add_module_" & page.id, Form, Session, "modal_add_module_" & page.id, return_url, page.module.module_pages.First(Function(f) f.page_type_id = 1).name, "icon-plus", "btn btn-primary", Nothing, hiddens, defaults, True, False, False, True, False, False, False)


        html = html & "<div class='table-responsive'>"
        html = html & "<table class='table' style='width: 100%;'>"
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
            html = html & "<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button> "
            html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module.id, row("id").ToString()) & "'  class='btn btn-light btn-xs'  ><i class='ph-binoculars ml-2'></i></a> "
            html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='btn btn-danger btn-xs' href='#' ><i class=' icon-bin ml-2'></i></a> "
            html = html & "</div>"


            html = html & "<div class='card-body'>"
            html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>"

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

                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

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
                                html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id, row("id").ToString, return_url, True, row, onchange)

                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, True, onchange)
                            ElseIf i.control_types.name = "LABEL" Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), value)
                                html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url)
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
            html = html & BuilderHelper.Hidden2("page_id", page.id)
            html = html & BuilderHelper.Hidden2("data_id", row("id").ToString)
            html = html & BuilderHelper.Hidden2("prefix", page.id & row("id").ToString)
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

    Public Shared Function EditTableHtmlMeta(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing) As String




        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""


        html = html & "<div class='table-responsive'>" & vbCrLf
        Dim countR = 0
        For Each row As DataRow In data.Rows

            ''html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>" & vbCrLf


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

            html = html & "<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>" & vbCrLf


            html = html & "<div class='row'>" & vbCrLf


            html = html & "<div class='col-md-1'>" & vbCrLf
            html = html & "<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>" & vbCrLf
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

                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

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
                                html = html & BuilderHelper.FileUploadHtml(i, i.module_items.slug & "" & Id, value, page.module_id, row("id").ToString, return_url, False, row, onchange)

                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortTextHtml(i, i.module_items.slug & "" & Id & row("id").ToString, value, Session, Form, False, onchange)
                            ElseIf i.control_types.name = "LABEL" Then
                                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id").ToString(), value)
                                html = html & BuilderHelper.GetLabelHtml(i, value, row, Session, Form, return_url)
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
            html = html & BuilderHelper.Hidden2("page_id", page.id)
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

    Public Shared Sub EditTableForm(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByRef Response As HttpResponse, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional db As BSABEntities = Nothing)




        Dim html As String = ""
        Dim action As String = "/PostAjax/"

        Dim data_id = ""
        Response.Write("<p><button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button></p>")
        Response.Write("<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>")
        Response.Write("<div class='modal-dialog'>")
        Response.Write("<div class='modal-content'>")
        Response.Write("<div class='modal-header'>")
        Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>")
        Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
        Response.Write("</div>")
        Response.Write("<div class='modal-body'>")
        Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, hiddens))
        Response.Write("</div>")
        Response.Write("<div class='modal-footer'>")
        Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
        Response.Write("</div>")
        Response.Write("</div>")
        Response.Write("</div>")
        Response.Write("</div>")

        Response.Write("<div class='table-responsive'>")

        For Each row As DataRow In data.Rows
            Dim al As String = ""
            If page.module.alias <> "" Or Not page.module.alias Is Nothing Then
                Dim a = row(page.module.alias)
                If Not IsDBNull(a) Then
                    al = a
                Else
                    al = "Record " & row("id")
                End If
            End If




            Response.Write("<form action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableRowFormAjax(this);'>")

            Response.Write("<div class='row'>")


            Response.Write("<div class='col-md-1' valign='middle'>")
            Response.Write("<button  id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>")

            Response.Write("</div>")
            Response.Write("<div class='col-md-11'>")

            Dim rows As Integer = 0
            Dim cols As Integer = 0

            rows = page.module_page_items.OrderByDescending(Function(f) f.row).First.row
            cols = page.module_page_items.OrderByDescending(Function(f) f.col).First.col
            Dim dm As Integer = 12
            Try
                dm = 12 / cols
            Catch ex As Exception

            End Try


            For indexr As Integer = 1 To rows
                Response.Write("<div class='row'>")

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
                        Response.Write("<div class='col-md-" & cdm & "'>")
                    End If


                    For Each i In page.module_page_items.Where(Function(f) f.is_show = True And f.col = ic And f.row = ir).OrderBy(Function(f) f.row)

                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If IsDBNull(v) = False Then
                            value = v
                        End If

                        Dim control = Helper.ParseCustomControls(i, row, db)
                        i.module_items.dataenum = Helper.ParseCustomControlEnam(i, row, db)
                        i.module_items.datatable = Helper.ParseCustomControlDataTable(i, row, db)

                        Dim hide As Boolean = False
                        If Not hiddens Is Nothing Then
                            For Each h In hiddens
                                If h.Name = i.module_items.database_column Then
                                    html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id & row("id"), h.Value)
                                    hide = True
                                End If
                            Next
                        End If

                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "

                        If hide = False Then
                            If control = "SHORT-TEXT" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange, Nothing, row))
                            ElseIf control = "COLOR-PICKER" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange, Nothing, row))

                            ElseIf control = "LONG-TEXT" Then
                                Response.Write(BuilderHelper.LongText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf control = "DROPDOWN" Then
                                Response.Write(BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange))
                            ElseIf control = "MULTIPLE-DROPDOWN" Then
                                Response.Write(BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange))
                            ElseIf control = "MODULE" Then
                                Response.Write(BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id & row("id"), value, row, True, onchange))
                            ElseIf control = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf control = "CHECKBOX" Then
                                Response.Write(BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf control = "RADIO-GROUP" Then
                                Response.Write(BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id & row("id"), value, True))
                            ElseIf control = "DATETIME" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf control = "FILE-UPLOAD" Then
                                Response.Write(BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id & row("id"), value, page.module_id, row("id"), True, row, onchange))

                            ElseIf control = "DATE" Then
                                Response.Write(BuilderHelper.ShortText(i, i.module_items.slug & "" & Id & row("id"), value, True, onchange))
                            ElseIf control = "LABEL" Then
                                Response.Write(BuilderHelper.GetLabel(i, value, row))
                            End If
                        End If


                    Next


                    If itemNumber > 0 Then
                        Response.Write("</div>")
                    End If
                Next
                Response.Write("</div>")
            Next




            Response.Write("</div>")
            Response.Write("</div>")
            Response.Write(BuilderHelper.Hidden2("page_id", page.id))
            Response.Write(BuilderHelper.Hidden2("data_id", row("id")))
            Response.Write(BuilderHelper.Hidden2("prefix", Id & row("id")))
            Response.Write(BuilderHelper.Hidden2("return_url", return_url))
            Response.Write("</form>")

        Next row




        Response.Write("</div>")

    End Sub






    Public Shared Sub ShowTable3(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByRef Response As HttpResponse, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = "datatable-button-html5-columns", Optional subModules As Boolean = False)
        Dim html As String = ""
        Dim action As String = "PostAjax.aspx/"

        Dim items As New List(Of module_page_items)
        For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
            items.Add(i)
        Next
        Dim drows As DataTable = Nothing
        Dim drowCount = 0
        If showRowsOnly = False Then
            Dim data_id = ""
            Response.Write("<div  class='card'><div class='card-header border-purple header-elements-inline'><h6>" & page.name & "</h6>")
            Response.Write("<div class='header-elements'><div class='list-icons'>")
            'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
            Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
            Response.Write(html)
            If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")
            End If
            If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
            End If
            Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
            Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
            Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
            Response.Write("</div></div></div>")
            Response.Write("<div class='card-body' >")
            If autoPage Then
                Response.Write(" <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-columns-dashboard'>")
            Else
                Response.Write(" <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-columns'>")
                'Response.Write(" <table id=''  class='table table-striped table-hover table-framed " & tableCSS & "'>")
            End If
            Response.Write("<thead><tr>")

            If showAction Then
                Response.Write("<th>#</th>")
                Response.Write("<th>Actions</th>")
            End If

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
                        Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")
                    End If
                Else
                    Dim widht As String = "style='"
                    If Not i.width Is Nothing And i.width > 0 Then
                        widht = "width:" & i.width & "%;"
                    End If
                    widht = widht & "'"

                    'If i.module_item_id Is Nothing Then
                    '    If Not i.module_page Is Nothing Then
                    '        '' Dim tpage = 

                    '        Dim where = ParseQuery(i.module_pages1.module, data.Rows(0), i.where_query)
                    '        drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")
                    '        For Each dr In drows.Rows
                    '            drowCount = drowCount + 1
                    '            For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)




                    '                Response.Write("<th " & widht & ">" & ii.module_items.name & "</th>")
                    '            Next
                    '        Next

                    '    End If

                    'Else
                    '    Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")
                    'End If

                    Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")

                End If

            Next
            Response.Write("</tr></thead>")
            Response.Write("<tbody id='card-table-body'>")
        Else
            'For Each i In items
            '    If i.module_item_id Is Nothing Then
            '        If Not i.module_page Is Nothing Then
            '            '' Dim tpage = 
            '            Dim where = ParseQuery(i.module_pages1.module, data.Rows(0), i.where_query)
            '            drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")
            '            For Each dr In drows.Rows
            '                drowCount = drowCount + 1
            '            Next
            '        End If
            '    End If

            'Next
        End If

        If Not data Is Nothing Then
            For Each row As DataRow In data.Rows
                Response.Write("<tr>")
                Dim al As String = page.module.name
                If page.module.alias <> "" Then
                    If Not IsDBNull(row(page.module.alias)) Then
                        al = row(page.module.alias)
                    End If

                End If
                If showAction Then
                    Response.Write("<td>")
                    Response.Write(row("id"))
                    Response.Write("</td>")
                    Response.Write("<td>")
                    If Not operationLink Is Nothing Then
                        Response.Write("<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                    End If

                    If Not page.module.url Is Nothing And page.module.url <> "" Then
                        Response.Write("<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                    End If

                    If go_to_edit Then

                        If page.type = "STANDARD" Then
                            Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                        ElseIf page.type = "MODAL" Then
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id"), "Edit_" & row("id"), return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, subModules, True))
                            Catch ex As Exception
                                Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id"), "Edit_" & row("id"), return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, subModules))

                            End Try
                        End If



                    Else
                        Try
                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            Response.Write(BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id"), "Edit_" & row("id"), return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, subModules, True))
                        Catch ex As Exception
                            Response.Write(BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id"), "Edit_" & row("id"), return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, subModules, True))

                        End Try
                        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        'Response.Write(BuilderHelper.ModalFormAjax(add_page, add_page.name, "Copy_" & row("id"), "Copy_" & row("id"), return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False))

                    End If
                    ''html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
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
                        Response.Write(BuilderHelper.ModalFormAjax(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, False, True))

                    Next

                    Response.Write("</td>")
                End If
                For Each i In items

                    ''GET ALL RELATED
                    Dim dataStore As New List(Of DataCollection)
                    If style Then

                    End If

                    'If style Then
                    '    Try
                    '        CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                    '    Catch ex As Exception

                    '    End Try
                    'End If


                    'Try
                    '    CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                    'Catch ex As Exception

                    'End Try


                    Dim value = ""
                    Dim v = row(i.module_items.database_column)
                    If Not IsDBNull(v) Then
                        value = v
                    End If



                    Dim hide As Boolean = False
                    If Not hiddens Is Nothing Then
                        For Each h In hiddens
                            If h.Name = i.module_items.database_column Then
                                Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                                hide = True
                            End If
                        Next
                    End If

                    If hide = False Then
                        Response.Write("<td>")
                        Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                        Response.Write("</td>")
                    End If

                    'If i.module_item_id Is Nothing Then
                    '    If Not i.module_page Is Nothing Then
                    '        Try
                    '            'Dim where = ParseQuery(i.module_pages1.module, row, i.where_query)
                    '            'drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")

                    '            For index As Integer = 0 To drowCount - 1
                    '                For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)

                    '                    Dim dataStore As New List(Of DataCollection)
                    '                    If style Then

                    '                    End If

                    '                    Dim dr = drows(index)

                    '                    If Not dr Is Nothing Then
                    '                        ''CollectDataStore(ii.module_items.module, dr("id").ToString, ii.module_items.module.database_table, dataStore)
                    '                        Dim value = ""
                    '                        Dim v = dr(ii.module_items.database_column)
                    '                        If Not IsDBNull(v) Then
                    '                            value = v
                    '                        End If

                    '                        Response.Write("<td>" & BuilderHelper.GetLabel(ii, value, row, dataStore) & "</td>")
                    '                    Else
                    '                        Response.Write("<td></td>")
                    '                    End If



                    '                Next
                    '            Next
                    '        Catch ex As Exception

                    '        End Try
                    '        '' Dim tpage = 


                    '    End If

                    'Else
                    '    ''GET ALL RELATED
                    '    Dim dataStore As New List(Of DataCollection)
                    '    If style Then

                    '    End If


                    '    Try
                    '        CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                    '    Catch ex As Exception

                    '    End Try



                    '    Dim value = ""
                    '    Dim v = row(i.module_items.database_column)
                    '    If Not IsDBNull(v) Then
                    '        value = v
                    '    End If



                    '    Dim hide As Boolean = False
                    '    If Not hiddens Is Nothing Then
                    '        For Each h In hiddens
                    '            If h.Name = i.module_items.database_column Then
                    '                Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                    '                hide = True
                    '            End If
                    '        Next
                    '    End If

                    '    If hide = False Then
                    '        Response.Write("<td>")
                    '        Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                    '        Response.Write("</td>")
                    '    End If
                    'End If




                Next


                Response.Write("</tr>")
            Next row
        End If

        If showRowsOnly = False Then
            Response.Write("</tbody>")
            Response.Write("</table></div></div>")




        End If




        ''Return html
    End Sub



    Public Shared Function ModalFormAjax(ByVal page As module_pages, ByVal ModalTitle As String, ByVal Id As String, ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True, Optional empty As Boolean = True, Optional showTitle As Boolean = True) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"
        If show_button Then
            html = html & "<a   type='button' class='" & ButtonCssClass & "' data-bs-toggle='modal' data-bs-target='#" & modalID & "'><i class='" & ButtonIcon & " ml-2'></i> " & ButtonLabrl & " </a>"

        End If
        html = html & "<div id='" & modalID & "' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header'>"
        html = html & "<h5 class='modal-title'>" & ModalTitle & "</h5>"
        html = html & "<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>"
        html = html & "</div>"

        html = html & "<div class='modal-body' id='modal-" & Id & "'>"
        'html = html & BuilderHelper.Form2(page, Id, return_url, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule, showTitle)

        html = html & "<h1 style='text-align: centre;'>Loading, Please wait...</h1>"
        html = html & "<script > $('#" & modalID & "').on('shown.bs.modal', function(){ getModal(""" & page.id.ToString & """,""" & data("id").ToString() & """,""modal-" & modalID & """,""" & modalID & """,""" & return_url & """); }); </script>"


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


    Public Shared Function ModalFormAjaxHtml(ByVal page As module_pages, ByVal ModalTitle As String, ByVal Id As String, ByVal Form As Dictionary(Of String, String), ByVal Session As Dictionary(Of String, Object), ByVal modalID As String, ByVal return_url As String, ByVal ButtonLabrl As String, ByVal ButtonIcon As String, ByVal ButtonCssClass As String, Optional ByVal data As DataRow = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional defaults As List(Of FormValue) = Nothing, Optional show_button As Boolean = True, Optional showSubModule As Boolean = True, Optional empty As Boolean = True, Optional showTitle As Boolean = True, Optional autoCols As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"
        If show_button Then
            html = html & "<a   type='button' class='" & ButtonCssClass & "' data-bs-toggle='modal' data-bs-target='#" & modalID & "'><i class='" & ButtonIcon & " ml-2'></i> " & ButtonLabrl & " </a>"

        End If
        html = html & "<div id='" & modalID & "' class='modal modal-blur fade'>"
        html = html & "<div class='modal-dialog  modal-lg' role='document'>"
        html = html & "<div class='modal-content'>"
        html = html & "<div class='modal-header card-header bg-primary text-white d-flex justify-content-between'>"
        html = html & "<h5 class='modal-title'>" & ModalTitle & "</h5>"
        html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
        html = html & "</div>"

        html = html & "<div class='modal-body' id='modal-" & Id & "'>"
        'html = html & BuilderHelper.Form2(page, Id, return_url, data, hiddens, defaults, Nothing, Nothing, Nothing, showSubModule, showTitle)
        Dim dataID = ""
        If Not data Is Nothing Then
            dataID = data("id").ToString()
        End If
        html = html & "<h1 style='text-align: centre;'>Loading, Please wait...</h1>"
        html = html & "<script > $('#" & modalID & "').on('shown.bs.modal', function(){ getModal(""" & page.id.ToString & """,""" & dataID & """,""modal-" & modalID & """,""" & modalID & """,""" & return_url & """,""" & autoCols.ToString() & """,""" & Helper.ConvertToBase64(JsonConvert.SerializeObject(hiddens)) & """,""" & silentSave.ToString() & """,""" & silentAdd.ToString() & """); }); </script>"


        html = html & "</div>"

        html = html & "<div class='modal-footer card-footer  text-white d-flex justify-content-between'>"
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
        html = html & "<script > $('#" & name & "-modal').on('shown.bs.modal', function(){ getEnumModal(""" & item.id & """,""" & data & """,""" & name & ""","""",""modal-" & name & ""","""","""",""show""); }); </script>"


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


    Public Shared Sub ShowTableForm(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByRef Response As HttpResponse, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False)
        Dim html As String = ""





        If page.layout = "TABLE" Or isTable Then
            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            If showRowsOnly = False Then
                Dim data_id = ""
                Response.Write("<div class='card-header border-purple header-elements-inline'>")
                Response.Write("<div class='header-elements'><div class='list-icons'>")
                Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button>")
                Response.Write("<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>")
                Response.Write("<div class='modal-dialog'>")
                Response.Write("<div class='modal-content'>")
                Response.Write("<div class='modal-header'>")
                Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>")
                Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                Response.Write("</div>")
                Response.Write("<div class='modal-body'>")
                Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, return_url, Nothing, hiddens))
                Response.Write("</div>")
                Response.Write("<div class='modal-footer'>")
                Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")

                'Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_default_module_" & page.id & "'> <i class='icon-cog2 ml-2'></i> Set Default " & page.module.name & " </button>")
                'Response.Write("<div id='modal_default_module_" & page.id & "' class='modal modal-blur fade'>")
                'Response.Write("<div class='modal-dialog'>")
                'Response.Write("<div class='modal-content'>")
                'Response.Write("<div class='modal-header'>")
                'Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Default Value:  " & page.module.name & " </h5>")
                'Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                'Response.Write("</div>")
                'Response.Write("<div class='modal-body'>")
                'Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Nothing, hiddens))
                'Response.Write("</div>")
                'Response.Write("<div class='modal-footer'>")
                'Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")



                'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                Response.Write(html)

                Response.Write("</div></div></div>")
                Response.Write("<div class='card-body' >")
                If autoPage Then
                    Response.Write(" <table id=''  class='table nowrap' style=' white-space: word-wrap: break-word;' cellspacing='0'>")
                Else
                    If tableCSS Is Nothing Then

                        Response.Write(" <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-columns'>")
                    Else
                        Response.Write(" <table id=''  class='" & tableCSS & "'>")
                    End If

                End If

                Response.Write("<thead><tr>")

                If showAction Then
                    Response.Write("<th></th>")
                    'Response.Write("<th>Actions</th>")
                End If


                'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                '        Response.Write("<th></th>")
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
                            Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")
                        End If
                    Else
                        Dim widht As String = "style='"
                        If Not i.width Is Nothing And i.width > 0 Then
                            widht = "width:" & i.width & "%;"
                        End If
                        widht = widht & "'"



                        Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")

                    End If

                Next
                Response.Write("</tr></thead>")
                Response.Write("<tbody id='card-table-body'>")
            Else

            End If

            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows




                    Response.Write("<tr>")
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
                        Response.Write("<td>")


                        Response.Write("<div class='list-icons'>")
                        Response.Write("<div class='dropdown'>")
                        Response.Write("<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown'><i class='icon-menu7'></i> </a>")




                        Response.Write("<div class='dropdown-menu dropdown-menu-left'>")

                        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                        Response.Write("<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i> Go to Record</a> ")
                        Response.Write("<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i> Edit</a> ")
                        Response.Write("<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i> Copy</a> ")


                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                            Response.Write("<div class='dropdown-divider'></div>")
                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQuery(mp.module, row, mp.condition)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        Response.Write("<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i> " & mp.name & "</a> ")

                                    End If
                                Else
                                    Response.Write("<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i> " & mp.name & "</a> ")
                                End If
                            Next

                        End If


                        Response.Write("<div class='dropdown-divider'></div>")
                        Response.Write("<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i> Delete</a>")
                        Response.Write("</div>")
                        Response.Write("</div>")
                        Response.Write("</div>")
                        Response.Write("")

                        Try
                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False))
                        Catch ex As Exception
                            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False))

                        End Try



                        Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, action))




                        Response.Write("")
                        'If Not operationLink Is Nothing Then
                        '    Response.Write("<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If Not page.module.url Is Nothing And page.module.url <> "" Then
                        '    Response.Write("<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If go_to_edit Then

                        '    If page.type = "STANDARD" Then
                        '        Response.Write("<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try

                        '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    ElseIf page.type = "MODAL" Then
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try
                        '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    End If



                        'Else
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


                        '    Catch ex As Exception
                        '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '        Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '    End Try
                        '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '    'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        'End If



                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQuery(mp.module, row, mp.condition)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        Response.Write(BuilderHelper.ModalFormAjax(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True))
                                    End If
                                Else
                                    Response.Write(BuilderHelper.ModalFormAjax(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True))
                                End If

                            Next

                        End If

                        Response.Write("</td>")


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
                                    Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                                    hide = True
                                End If
                            Next
                        End If
                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
                        If hide = False Then
                            Response.Write("<td>")
                            Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                            Response.Write("</td>")
                        End If



                    Next


                    Response.Write("</tr>")
                Next row
            End If

            If showRowsOnly = False Then

                Response.Write("</tbody>")
                Response.Write("</table>")
            End If
            Response.Write("</div>")

        End If

        If page.layout = "CARDS" And isTable = False Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            Response.Write("<div class='row' >")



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


                    Response.Write("<div class='col-md-3'>")
                    Response.Write("<div class='card' style='padding-top: 20px;'>")
                    Response.Write("<div class='card-header border-purple header-elements-inline'>")
                    Try
                        Response.Write("<h6><i class='fa " & page.module.icon & "'></i> " & row("alias_value") & "</h6>")
                    Catch ex As Exception
                        Response.Write("<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>")
                    End Try


                    Response.Write("<div class='header-elements'><div class='list-icons'>")
                    ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                    ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                    'Response.Write(html)

                    If showAction Then
                        If Not operationLink Is Nothing Then
                            Response.Write("<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            Response.Write("<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        End If

                        If go_to_edit Then

                            If page.type = "STANDARD" Then
                                Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    Response.Write(" " & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    Response.Write(" " & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                                End Try

                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            ElseIf page.type = "MODAL" Then
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    Response.Write(" " & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    Response.Write(" " & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                                End Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            End If



                        Else
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                Response.Write(BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                Response.Write(BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            End Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        End If


                        html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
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
                            Dim condition = ParseQuery(mp.module, row, mp.condition)
                            If Not condition Is Nothing And condition <> "" Then
                                condition = condition.Replace("'", "")
                                If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                    Response.Write(BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action))
                                End If
                            Else
                                Response.Write(BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action))
                            End If

                        Next

                    End If
                    If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                        Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                    End If
                    Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                    End If
                    Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                    Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                    Response.Write("</div></div></div>")
                    Response.Write("<div class='card-body'>")
                    Response.Write("<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableCardFormAjax(this);'>")
                    html = ""
                    html = html & BuilderHelper.Hidden2("page_id", page.id)
                    html = html & BuilderHelper.Hidden2("data_id", row("id"))
                    html = html & BuilderHelper.Hidden2("prefix", page.id & row("id"))
                    html = html & BuilderHelper.Hidden2("return_url", return_url)

                    Response.Write(html)
                    For Each i In items

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If

                        If style Then
                            'Try
                            '    CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                            'Catch ex As Exception

                            'End Try
                        End If





                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then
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

                        If hide = False Then
                            Response.Write("<div class='content-container'>")
                            'Response.Write("<label class='label' style='font-size: 12px;color: #ccc;'>" & i.module_items.name & "</label><br/>")
                            'Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                            Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "



                            html = ""
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)

                            ElseIf i.control_types.name = "PASSWORD" Then
                                html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True, row, onchange)
                            ElseIf i.control_types.name = "IMAGE" Then
                                html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True)
                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "WYSIWYG" Then
                                html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DOCUMENT" Then

                                html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, row("id"), True, Nothing, Nothing)
                            ElseIf i.control_types.name = "HTML-CODE" Then
                                html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                            Else
                                html = html & GetLabel(i, value, row, )

                            End If

                            Response.Write(html)
                            Response.Write("</div>")
                        End If

                        'If i.module_item_id Is Nothing Then
                        '    If Not i.module_page Is Nothing Then
                        '        Try
                        '            'Dim where = ParseQuery(i.module_pages1.module, row, i.where_query)
                        '            'drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")

                        '            For index As Integer = 0 To drowCount - 1
                        '                For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)

                        '                    Dim dataStore As New List(Of DataCollection)
                        '                    If style Then

                        '                    End If

                        '                    Dim dr = drows(index)

                        '                    If Not dr Is Nothing Then
                        '                        ''CollectDataStore(ii.module_items.module, dr("id").ToString, ii.module_items.module.database_table, dataStore)
                        '                        Dim value = ""
                        '                        Dim v = dr(ii.module_items.database_column)
                        '                        If Not IsDBNull(v) Then
                        '                            value = v
                        '                        End If

                        '                        Response.Write("<td>" & BuilderHelper.GetLabel(ii, value, row, dataStore) & "</td>")
                        '                    Else
                        '                        Response.Write("<td></td>")
                        '                    End If



                        '                Next
                        '            Next
                        '        Catch ex As Exception

                        '        End Try
                        '        '' Dim tpage = 


                        '    End If

                        'Else
                        '    ''GET ALL RELATED
                        '    Dim dataStore As New List(Of DataCollection)
                        '    If style Then

                        '    End If


                        '    Try
                        '        CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                        '    Catch ex As Exception

                        '    End Try



                        '    Dim value = ""
                        '    Dim v = row(i.module_items.database_column)
                        '    If Not IsDBNull(v) Then
                        '        value = v
                        '    End If



                        '    Dim hide As Boolean = False
                        '    If Not hiddens Is Nothing Then
                        '        For Each h In hiddens
                        '            If h.Name = i.module_items.database_column Then
                        '                Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                        '                hide = True
                        '            End If
                        '        Next
                        '    End If

                        '    If hide = False Then
                        '        Response.Write("<td>")
                        '        Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                        '        Response.Write("</td>")
                        '    End If
                        'End If




                    Next
                    Response.Write("<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>")


                    Response.Write("</form>")
                    Response.Write("<div id='TableCard-" & Id & "'>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                Next row

            End If

            Response.Write("</div>")

        End If


        ''Return html
    End Sub

    Public Shared Sub ShowTable2(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByRef Response As HttpResponse, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False)
        Dim html As String = ""





        If page.layout = "TABLE" Or isTable Then
            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            If showRowsOnly = False Then
                Dim data_id = ""
                Response.Write("<div  class='card'>")
                Response.Write("<div class='card-header border-purple header-elements-inline'><h6>" & page.name & "</h6>")
                Response.Write("<div class='header-elements'><div class='list-icons'>")

                Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button>")
                Response.Write("<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>")
                Response.Write("<div class='modal-dialog'>")
                Response.Write("<div class='modal-content'>")
                Response.Write("<div class='modal-header'>")
                Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>")
                Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                Response.Write("</div>")
                Response.Write("<div class='modal-body'>")
                Try
                    Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, hiddens))

                Catch ex As Exception

                End Try
                Response.Write("</div>")
                Response.Write("<div class='modal-footer'>")
                Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")

                'Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_default_module_" & page.id & "'> <i class='icon-cog2 ml-2'></i> Set Default " & page.module.name & " </button>")
                'Response.Write("<div id='modal_default_module_" & page.id & "' class='modal modal-blur fade'>")
                'Response.Write("<div class='modal-dialog'>")
                'Response.Write("<div class='modal-content'>")
                'Response.Write("<div class='modal-header'>")
                'Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Default Value:  " & page.module.name & " </h5>")
                'Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                'Response.Write("</div>")
                'Response.Write("<div class='modal-body'>")
                'Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Nothing, hiddens))
                'Response.Write("</div>")
                'Response.Write("<div class='modal-footer'>")
                'Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")



                'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                Response.Write(html)
                If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                    Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                End If
                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                End If
                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                Response.Write("</div></div></div>")
                Response.Write("<div class='card-body' >")
                If autoPage Then
                    Response.Write(" <table id=''  class='table nowrap' style=' white-space: word-wrap: break-word;' cellspacing='0'>")
                Else
                    If tableCSS Is Nothing Then

                        Response.Write(" <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-columns'>")
                    Else
                        Response.Write(" <table id=''  class='" & tableCSS & "'>")
                    End If

                End If

                Response.Write("<thead><tr>")

                If showAction Then
                    Response.Write("<th></th>")
                    'Response.Write("<th>Actions</th>")
                End If


                'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                '        Response.Write("<th></th>")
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
                            Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")
                        End If
                    Else
                        Dim widht As String = "style='"
                        If Not i.width Is Nothing And i.width > 0 Then
                            widht = "width:" & i.width & "%;"
                        End If
                        widht = widht & "'"



                        Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")

                    End If

                Next
                Response.Write("</tr></thead>")
                Response.Write("<tbody id='card-table-body'>")
            Else

            End If

            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows




                    Response.Write("<tr>")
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
                        Response.Write("<td>")


                        Response.Write("<div class='list-icons'>")
                        Response.Write("<div class='dropdown'>")
                        Response.Write("<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown'><i class='icon-menu7'></i> </a>")




                        Response.Write("<div class='dropdown-menu dropdown-menu-right'>")




                        Response.Write("<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i> Go to Record</a> ")
                        Response.Write("<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i> Edit</a> ")

                        Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                            Response.Write("<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i> Copy</a> ")
                        Catch ex As Exception

                        End Try

                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                            Response.Write("<div class='dropdown-divider'></div>")
                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQuery(mp.module, row, mp.condition)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        Response.Write("<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i> " & mp.name & "</a> ")

                                    End If
                                Else
                                    Response.Write("<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i> " & mp.name & "</a> ")
                                End If
                            Next

                        End If


                        Response.Write("<div class='dropdown-divider'></div>")
                        Response.Write("<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i> Delete</a>")
                        Response.Write("</div>")
                        Response.Write("</div>")
                        Response.Write("</div>")
                        Response.Write("")

                        Try
                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False))
                        Catch ex As Exception
                            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False))

                        End Try





                        Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                            Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, action))

                        Catch ex As Exception

                        End Try

                        Response.Write("")
                        'If Not operationLink Is Nothing Then
                        '    Response.Write("<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If Not page.module.url Is Nothing And page.module.url <> "" Then
                        '    Response.Write("<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If go_to_edit Then

                        '    If page.type = "STANDARD" Then
                        '        Response.Write("<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try

                        '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    ElseIf page.type = "MODAL" Then
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try
                        '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    End If



                        'Else
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


                        '    Catch ex As Exception
                        '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '        Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '    End Try
                        '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '    'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        'End If



                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQuery(mp.module, row, mp.condition)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        Response.Write(BuilderHelper.ModalFormAjax(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True))
                                    End If
                                Else
                                    Response.Write(BuilderHelper.ModalFormAjax(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True))
                                End If

                            Next

                        End If

                        Response.Write("</td>")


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
                                    Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                                    hide = True
                                End If
                            Next
                        End If
                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
                        If hide = False Then
                            Response.Write("<td>")
                            Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                            Response.Write("</td>")
                        End If



                    Next


                    Response.Write("</tr>")
                Next row
            End If

            If showRowsOnly = False Then

                Response.Write("</tbody>")
                Response.Write("</table>")
            End If
            Response.Write("</div>")
            Response.Write("</div>")

        End If

        If page.layout = "CARDS" And isTable = False Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            Response.Write("<div class='row' >")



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


                    Response.Write("<div class='col-md-3'>")
                    Response.Write("<div class='card' style='padding-top: 20px;'>")
                    Response.Write("<div class='card-header border-purple header-elements-inline'>")
                    Try
                        Response.Write("<h6><i class='fa " & page.module.icon & "'></i> " & row("alias_value") & "</h6>")
                    Catch ex As Exception
                        Response.Write("<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>")
                    End Try


                    Response.Write("<div class='header-elements'><div class='list-icons'>")
                    ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                    ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                    'Response.Write(html)

                    If showAction Then
                        If Not operationLink Is Nothing Then
                            Response.Write("<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            Response.Write("<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        End If

                        If go_to_edit Then

                            If page.type = "STANDARD" Then
                                Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    Response.Write(" " & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    Response.Write(" " & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                                End Try

                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            ElseIf page.type = "MODAL" Then
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    Response.Write(" " & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    Response.Write(" " & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                                End Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            End If



                        Else
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                Response.Write(BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                Response.Write(BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            End Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        End If


                        html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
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
                            Dim condition = ParseQuery(mp.module, row, mp.condition)
                            If Not condition Is Nothing And condition <> "" Then
                                condition = condition.Replace("'", "")
                                If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                    Response.Write(BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action))
                                End If
                            Else
                                Response.Write(BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action))
                            End If

                        Next

                    End If
                    If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                        Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                    End If
                    Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                    End If
                    Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                    Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                    Response.Write("</div></div></div>")
                    Response.Write("<div class='card-body'>")
                    Response.Write("<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableCardFormAjax(this);'>")
                    html = ""
                    html = html & BuilderHelper.Hidden2("page_id", page.id)
                    html = html & BuilderHelper.Hidden2("data_id", row("id"))
                    html = html & BuilderHelper.Hidden2("prefix", page.id & row("id"))
                    html = html & BuilderHelper.Hidden2("return_url", return_url)

                    Response.Write(html)
                    For Each i In items

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If

                        If style Then
                            'Try
                            '    CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                            'Catch ex As Exception

                            'End Try
                        End If





                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then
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

                        If hide = False Then
                            Response.Write("<div class='content-container'>")
                            'Response.Write("<label class='label' style='font-size: 12px;color: #ccc;'>" & i.module_items.name & "</label><br/>")
                            'Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                            Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "



                            html = ""
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)

                            ElseIf i.control_types.name = "PASSWORD" Then
                                html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True, row, onchange)
                            ElseIf i.control_types.name = "IMAGE" Then
                                html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True)
                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "WYSIWYG" Then
                                html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DOCUMENT" Then

                                html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, row("id"), True, Nothing, Nothing)
                            ElseIf i.control_types.name = "HTML-CODE" Then
                                html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                            Else
                                html = html & GetLabel(i, value, row, )

                            End If

                            Response.Write(html)
                            Response.Write("</div>")
                        End If

                        'If i.module_item_id Is Nothing Then
                        '    If Not i.module_page Is Nothing Then
                        '        Try
                        '            'Dim where = ParseQuery(i.module_pages1.module, row, i.where_query)
                        '            'drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")

                        '            For index As Integer = 0 To drowCount - 1
                        '                For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)

                        '                    Dim dataStore As New List(Of DataCollection)
                        '                    If style Then

                        '                    End If

                        '                    Dim dr = drows(index)

                        '                    If Not dr Is Nothing Then
                        '                        ''CollectDataStore(ii.module_items.module, dr("id").ToString, ii.module_items.module.database_table, dataStore)
                        '                        Dim value = ""
                        '                        Dim v = dr(ii.module_items.database_column)
                        '                        If Not IsDBNull(v) Then
                        '                            value = v
                        '                        End If

                        '                        Response.Write("<td>" & BuilderHelper.GetLabel(ii, value, row, dataStore) & "</td>")
                        '                    Else
                        '                        Response.Write("<td></td>")
                        '                    End If



                        '                Next
                        '            Next
                        '        Catch ex As Exception

                        '        End Try
                        '        '' Dim tpage = 


                        '    End If

                        'Else
                        '    ''GET ALL RELATED
                        '    Dim dataStore As New List(Of DataCollection)
                        '    If style Then

                        '    End If


                        '    Try
                        '        CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                        '    Catch ex As Exception

                        '    End Try



                        '    Dim value = ""
                        '    Dim v = row(i.module_items.database_column)
                        '    If Not IsDBNull(v) Then
                        '        value = v
                        '    End If



                        '    Dim hide As Boolean = False
                        '    If Not hiddens Is Nothing Then
                        '        For Each h In hiddens
                        '            If h.Name = i.module_items.database_column Then
                        '                Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                        '                hide = True
                        '            End If
                        '        Next
                        '    End If

                        '    If hide = False Then
                        '        Response.Write("<td>")
                        '        Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                        '        Response.Write("</td>")
                        '    End If
                        'End If




                    Next
                    Response.Write("<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>")


                    Response.Write("</form>")
                    Response.Write("<div id='TableCard-" & Id & "'>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                Next row

            End If

            Response.Write("</div>")

        End If


        ''Return html
    End Sub



    Public Shared Function ShowTablehtml(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False, Optional silentSave As Boolean = True, Optional silentAdd As Boolean = True, Optional IsReadOnly As Boolean = False, Optional autoCols As Boolean = False) As String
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
                html = html & "<h4 class='card-title'>" & page.name & "</h4>"
                html = html & "<div class='header-elements'><div class='list-icons'>"

                html = html & "<button type='button' class='btn btn-outline-primary' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i>&nbsp; Add " & page.module.name & " </button>"
                html = html & "<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>"
                html = html & "<div class='modal-dialog  modal-lg' role='document'>"
                html = html & "<div class='modal-content'>"
                html = html & "<div class='modal-header'>"
                html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
                html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
                html = html & "</div>"
                html = html & "<div class='modal-body'>"
                Try
                    html = html & BSAB_Regulat.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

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
                ''Controls.FilterModalHtml(page.module, Session, Form, page.id.ToString, html, return_url, filter)
                ''html = html & html
                If Session.ContainsKey(page.module.id & "SearchWhere") Then

                    If Session(page.module.id & "SearchWhere") <> "" Then
                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i>&nbsp; Clear Filter</a>"

                    End If



                End If
                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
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
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

                                    End If
                                Else
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
                                End If
                            Next

                        End If


                        html = html & "<div class='dropdown-divider'></div>"
                        html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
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

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
                                    End If
                                Else
                                    html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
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
            html = html & "</div>"
            html = html & "</div>"

        End If

        If page.layout = "CARDS" Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            html = html & "<p><button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button><br/></p>"
            html = html & "<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>"
            html = html & "<div class='modal-dialog  modal-lg' role='document'>"
            html = html & "<div class='modal-content'>"
            html = html & "<div class='modal-header'>"
            html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
            html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
            html = html & "</div>"
            html = html & "<div class='modal-body'>"
            Try
                html = html & BSAB_Regulat.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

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
                            html = html & "<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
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


                        html = html & BuilderHelper.DeleteButton("", page.module_id, row("id").ToString(), return_url)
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
                                If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                    html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                                End If
                            Else
                                html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                            End If

                        Next

                    End If
                    If Session.ContainsKey(page.module.id & "SearchWhere") Then
                        If Not Session(page.module.id & "SearchWhere") Is Nothing And Session(page.module.id & "SearchWhere") <> "" Then
                            html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



                        End If
                    End If

                    html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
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

                html = html & "<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i>&nbsp; Add " & page.module.name & " </button>&nbsp;"



                html = html & "<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>"
                html = html & "<div class='modal-dialog  modal-lg' role='document'>"
                html = html & "<div class='modal-content'>"
                html = html & "<div class='modal-header'>"
                html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
                html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
                html = html & "</div>"
                html = html & "<div class='modal-body'>"
                Try
                    html = html & BSAB_Regulat.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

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
                If Session.ContainsKey(page.module.id & "SearchWhere") Then

                    If Session(page.module.id & "SearchWhere") <> "" Then
                        html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-danger' ><i class='icon-filter3 '></i>&nbsp; Clear Filter</a>"

                    End If



                End If

                If Session.ContainsKey("CURRENT_USER_ROLES") Then
                    If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                        html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-hammer-wrench'></i>&nbsp; Build</a> "
                        html = html & "<a onclick=""return loadPageDesigner('" & page.id.ToString() & "','" & return_url & "');"" data-bs-toggle='modal' data-bs-target='#EditDesigner-TableRecord-" & Id & "'  href='#' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer'></i>&nbsp; Design</a>"
                    End If
                End If



                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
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
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

                                    End If
                                Else
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
                                End If
                            Next

                        End If


                        html = html & "<div class='dropdown-divider'></div>"
                        html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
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

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQueryHtml(mp.module, row, mp.condition, Session, Form)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
                                    End If
                                Else
                                    html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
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
            html = html & "</div>"
            html = html & "</div>"


            If Session.ContainsKey("CURRENT_USER_ROLES") Then
                If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                    html = html & "<div id='EditDesigner-TableRecord-" & Id & "' class='modal fade'>" & vbCrLf
                    html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
                    html = html & "<div class='modal-content '>" & vbCrLf
                    html = html & "<div class='modal-header'>" & vbCrLf
                    html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
                    html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>& times;</button>" & vbCrLf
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

            html = html & "<p><button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button><br/></p>"
            html = html & "<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>"
            html = html & "<div class='modal-dialog  modal-lg' role='document'>"
            html = html & "<div class='modal-content'>"
            html = html & "<div class='modal-header'>"
            html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>"
            html = html & "<button type='button' class='btn-close' data-bs-dismiss='modal' aria-label='Close'></button>"
            html = html & "</div>"
            html = html & "<div class='modal-body'>"
            Try
                html = html & BSAB_Regulat.BuilderHelper.FormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, return_url, Form, Session, Nothing, hiddens, Nothing, False, Nothing, Nothing, False, True, True, False)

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
                            html = html & "<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class=' btn btn-primary btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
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


                        html = html & BuilderHelper.DeleteButton("", page.module_id, row("id").ToString(), return_url)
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
                                If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                    html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                                End If
                            Else
                                html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                            End If

                        Next

                    End If
                    If Session.ContainsKey(page.module.id & "SearchWhere") Then
                        If Not Session(page.module.id & "SearchWhere") Is Nothing And Session(page.module.id & "SearchWhere") <> "" Then
                            html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



                        End If
                    End If

                    html = html & "<a href='/Module/Details/?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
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
                    If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                        html = html & "<a target='_blank' href='/Module/Developer/?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-equalizer3'></i>&nbsp; Build</a> "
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



                                If BSAB_Regulat.Helper.IsInRole(Session, mp) And BSAB_Regulat.Helper.ExecuteCondition(ParseQueryHtml(mp.module, row, mp.condition, Session, Form)) Then
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "

                                Else
                                    html = html & "<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i>&nbsp; " & mp.name & "</a> "
                                End If
                            Next

                        End If


                        html = html & "<div class='dropdown-divider'></div>"
                        html = html & "<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i>&nbsp; Delete</a>"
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

                                If BSAB_Regulat.Helper.IsInRole(Session, mp) And BSAB_Regulat.Helper.ExecuteCondition(ParseQueryHtml(mp.module, row, mp.condition, Session, Form)) Then

                                    html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)

                                Else
                                    html = html & BuilderHelper.ModalFormAjaxHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True)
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
                If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                    html = html & "<div id='EditDesigner-Table-" & Id & "' class='modal fade'>" & vbCrLf
                    html = html & " <div class='modal-dialog modal-full' > " & vbCrLf
                    html = html & "<div class='modal-content '>" & vbCrLf
                    html = html & "<div class='modal-header'>" & vbCrLf
                    html = html & "<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>Design Form: " & page.name & "</h5>" & vbCrLf
                    html = html & "<button type='button' Class='close' data-bs-dismiss='modal'>& times;</button>" & vbCrLf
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

        If page.layout = "CARDS" And isTable = False Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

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


                    html = html & "<div class='col-md-3'>"
                    html = html & "<div class='card' style='padding-top: 20px;'>"
                    html = html & "<div class='card-header border-purple header-elements-inline'>"
                    Try
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & row("alias_value") & "</h6>"
                    Catch ex As Exception
                        html = html & "<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>"
                    End Try


                    html = html & "<div class='header-elements'><div class='list-icons'>"
                    ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                    ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                    'html = html & html

                    If showAction Then
                        If Not operationLink Is Nothing Then
                            html = html & "<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            html = html & "<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
                        End If

                        If go_to_edit Then

                            If page.type = "STANDARD" Then
                                html = html & "<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

                                End Try

                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

                            ElseIf page.type = "MODAL" Then
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    html = html & " " & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    html = html & " " & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

                                End Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

                            End If



                        Else
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                html = html & BuilderHelper.ModalFormHtml(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                html = html & BuilderHelper.ModalFormHtml(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, Form, Session, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

                            End Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            html = html & BuilderHelper.ModalFormHtml(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, Form, Session, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action)

                        End If


                        html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), return_url)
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
                                If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                    html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                                End If
                            Else
                                html = html & BuilderHelper.ModalFormHtml(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, Form, Session, "Action_" & row("id").ToString() & "_" & mp.id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action)
                            End If

                        Next

                    End If
                    If Session.ContainsKey(page.module.id & "SearchWhere") Then
                        If Not Session(page.module.id & "SearchWhere") Is Nothing And Session(page.module.id & "SearchWhere") <> "" Then
                            html = html & "<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



                        End If
                    End If

                    html = html & "<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
                    End If

                    html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>"
                    html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
                    html = html & "</div></div></div>"
                    html = html & "<div class='card-body'>"
                    html = html & "<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableCardFormAjax(this);'>"
                    html = ""
                    html = html & BuilderHelper.Hidden2("page_id", page.id)
                    html = html & BuilderHelper.Hidden2("data_id", row("id"))
                    html = html & BuilderHelper.Hidden2("prefix", page.id & row("id"))
                    html = html & BuilderHelper.Hidden2("return_url", return_url)

                    html = html & html
                    For Each i In items

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If

                        If style Then
                            'Try
                            '    CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                            'Catch ex As Exception

                            'End Try
                        End If





                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then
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

                        If hide = False Then
                            html = html & "<div class='content-container'>"
                            'html = html & "<label class='label' style='font-size: 12px;color: #ccc;'>" & i.module_items.name & "</label><br/>"
                            'html = html & BuilderHelper.GetLabel(i, value, row, dataStore))
                            Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "



                            html = ""
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)

                            ElseIf i.control_types.name = "PASSWORD" Then
                                html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True, row, onchange)
                            ElseIf i.control_types.name = "IMAGE" Then
                                html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True)
                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "WYSIWYG" Then
                                html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DOCUMENT" Then

                                html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, row("id"), True, Nothing, Nothing)
                            ElseIf i.control_types.name = "HTML-CODE" Then
                                html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                            Else
                                html = html & GetLabel(i, value, row, )

                            End If

                            html = html & html
                            html = html & "</div>"
                        End If

                        'If i.module_item_id Is Nothing Then
                        '    If Not i.module_page Is Nothing Then
                        '        Try
                        '            'Dim where = ParseQuery(i.module_pages1.module, row, i.where_query)
                        '            'drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")

                        '            For index As Integer = 0 To drowCount - 1
                        '                For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)

                        '                    Dim dataStore As New List(Of DataCollection)
                        '                    If style Then

                        '                    End If

                        '                    Dim dr = drows(index)

                        '                    If Not dr Is Nothing Then
                        '                        ''CollectDataStore(ii.module_items.module, dr("id").ToString, ii.module_items.module.database_table, dataStore)
                        '                        Dim value = ""
                        '                        Dim v = dr(ii.module_items.database_column)
                        '                        If Not IsDBNull(v) Then
                        '                            value = v
                        '                        End If

                        '                        html = html & "<td>" & BuilderHelper.GetLabel(ii, value, row, dataStore) & "</td>"
                        '                    Else
                        '                        html = html & "<td></td>"
                        '                    End If



                        '                Next
                        '            Next
                        '        Catch ex As Exception

                        '        End Try
                        '        '' Dim tpage = 


                        '    End If

                        'Else
                        '    ''GET ALL RELATED
                        '    Dim dataStore As New List(Of DataCollection)
                        '    If style Then

                        '    End If


                        '    Try
                        '        CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                        '    Catch ex As Exception

                        '    End Try



                        '    Dim value = ""
                        '    Dim v = row(i.module_items.database_column)
                        '    If Not IsDBNull(v) Then
                        '        value = v
                        '    End If



                        '    Dim hide As Boolean = False
                        '    If Not hiddens Is Nothing Then
                        '        For Each h In hiddens
                        '            If h.Name = i.module_items.database_column Then
                        '                html = html & BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                        '                hide = True
                        '            End If
                        '        Next
                        '    End If

                        '    If hide = False Then
                        '        html = html & "<td>"
                        '        html = html & BuilderHelper.GetLabel(i, value, row, dataStore))
                        '        html = html & "</td>"
                        '    End If
                        'End If




                    Next
                    html = html & "<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>"


                    html = html & "</form>"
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


    Public Shared Sub ShowTableMeta(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, ByRef Response As HttpResponse, Optional ByVal data As DataTable = Nothing, Optional ByVal filter As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False, Optional tableCSS As String = Nothing, Optional action As String = "/PostAjax/", Optional isTable As Boolean = False)
        Dim html As String = ""





        If page.layout = "TABLE" Or isTable Then
            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            If showRowsOnly = False Then
                Dim data_id = ""
                Response.Write("<div  class='card'>")
                Response.Write("<div class='card-header border-purple header-elements-inline'><h6>" & page.name & "</h6>")
                Response.Write("<div class='header-elements'><div class='list-icons'>")

                Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & page.id & "'> <i class='icon-add ml-2'></i> Add " & page.module.name & " </button>")
                Response.Write("<div id='modal_add_module_" & page.id & "' class='modal modal-blur fade'>")
                Response.Write("<div class='modal-dialog'>")
                Response.Write("<div class='modal-content'>")
                Response.Write("<div class='modal-header'>")
                Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & page.module.name & " </h5>")
                Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                Response.Write("</div>")
                Response.Write("<div class='modal-body'>")
                Try
                    Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, return_url, Nothing, hiddens))

                Catch ex As Exception

                End Try
                Response.Write("</div>")
                Response.Write("<div class='modal-footer'>")
                Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")

                'Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_default_module_" & page.id & "'> <i class='icon-cog2 ml-2'></i> Set Default " & page.module.name & " </button>")
                'Response.Write("<div id='modal_default_module_" & page.id & "' class='modal modal-blur fade'>")
                'Response.Write("<div class='modal-dialog'>")
                'Response.Write("<div class='modal-content'>")
                'Response.Write("<div class='modal-header'>")
                'Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Default Value:  " & page.module.name & " </h5>")
                'Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                'Response.Write("</div>")
                'Response.Write("<div class='modal-body'>")
                'Response.Write(BSAB_Regulat.BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & page.id, HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Nothing, hiddens))
                'Response.Write("</div>")
                'Response.Write("<div class='modal-footer'>")
                'Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")



                'Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                Response.Write(html)
                If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                    Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                End If
                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                End If
                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                Response.Write("</div></div></div>")
                Response.Write("<div class='card-body' >")
                If autoPage Then
                    Response.Write(" <table id=''  class='table nowrap' style=' white-space: word-wrap: break-word;' cellspacing='0'>")
                Else
                    If tableCSS Is Nothing Then

                        Response.Write(" <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-columns'>")
                    Else
                        Response.Write(" <table id=''  class='" & tableCSS & "'>")
                    End If

                End If

                Response.Write("<thead><tr>")

                If showAction Then
                    Response.Write("<th></th>")
                    'Response.Write("<th>Actions</th>")
                End If


                'If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                '    For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                '        Response.Write("<th></th>")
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
                            Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")
                        End If
                    Else
                        Dim widht As String = "style='"
                        If Not i.width Is Nothing And i.width > 0 Then
                            widht = "width:" & i.width & "%;"
                        End If
                        widht = widht & "'"



                        Response.Write("<th " & widht & ">" & i.module_items.name & "</th>")

                    End If

                Next
                Response.Write("</tr></thead>")
                Response.Write("<tbody id='card-table-body'>")
            Else

            End If

            If Not data Is Nothing Then

                For Each row As DataRow In data.Rows




                    Response.Write("<tr>")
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
                        Response.Write("<td>")


                        Response.Write("<div class='list-icons'>")
                        Response.Write("<div class='dropdown'>")
                        Response.Write("<a href='#' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='dropdown'><i class='icon-menu7'></i> </a>")




                        Response.Write("<div class='dropdown-menu dropdown-menu-right'>")

                        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
                        Response.Write("<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id").ToString()) & "'  class='dropdown-item'  ><i class='ph-binoculars  ml-2'></i> Go to Record</a> ")
                        Response.Write("<a href='#' data-bs-target='#Edit_" & row("id").ToString() & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-pencil  ml-2'></i> Edit</a> ")
                        Response.Write("<a href='#' data-bs-target='#Copy_" & row("id").ToString() & "_" & add_page.id.ToString & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='icon-copy  ml-2'></i> Copy</a> ")


                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then
                            Response.Write("<div class='dropdown-divider'></div>")
                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQuery(mp.module, row, mp.condition)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        Response.Write("<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i> " & mp.name & "</a> ")

                                    End If
                                Else
                                    Response.Write("<a href='#' data-bs-target='#Action_" & row("id").ToString() & "_" & mp.id & "_" & Id & "' data-bs-toggle='modal' class='dropdown-item'  ><i class='" & mp.icon & "  ml-2'></i> " & mp.name & "</a> ")
                                End If
                            Next

                        End If


                        Response.Write("<div class='dropdown-divider'></div>")
                        Response.Write("<a onclick=" & Chr(34) & "deleteAjax('" & page.module_id & "','" & row("id").ToString() & "','" & return_url & "')" & Chr(34) & "  class='dropdown-item' href='#' ><i class=' icon-bin ml-2'></i> Delete</a>")
                        Response.Write("</div>")
                        Response.Write("</div>")
                        Response.Write("</div>")
                        Response.Write("")

                        Try
                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, False, False))
                        Catch ex As Exception
                            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, False, False))

                        End Try



                        Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, "Copy_" & row("id").ToString() & "_" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, False, False, True, True, action))




                        Response.Write("")
                        'If Not operationLink Is Nothing Then
                        '    Response.Write("<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If Not page.module.url Is Nothing And page.module.url <> "" Then
                        '    Response.Write("<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        'End If

                        'If go_to_edit Then

                        '    If page.type = "STANDARD" Then
                        '        Response.Write("<a href='Viewer.aspx?id=" & Helper.Getbase64Url(page.module, row("id")) & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, Nothing, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try

                        '        'Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    ElseIf page.type = "MODAL" Then
                        '        Try
                        '            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))
                        '        Catch ex As Exception
                        '            Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)

                        '            Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '        End Try
                        '        Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '        'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        '    End If



                        'Else
                        '    Try
                        '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                        '        Response.Write(" " & BuilderHelper.ModalFormAjax(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False, True))


                        '    Catch ex As Exception
                        '        Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                        '        Response.Write(" " & BuilderHelper.ModalFormAjax(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "_" & Id, "Edit_" & row("id").ToString() & "_" & Id, return_url, "", "icon-pencil ml-2", "btn-light", row, hiddens, Nothing, True, False))

                        '    End Try
                        '    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                        '    'Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        'End If



                        If page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                            For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                                ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                                Dim condition = ParseQuery(mp.module, row, mp.condition)
                                If Not condition Is Nothing And condition <> "" Then
                                    'condition = condition.Replace("'", "")
                                    If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                        Response.Write(BuilderHelper.ModalFormAjax(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True))
                                    End If
                                Else
                                    Response.Write(BuilderHelper.ModalFormAjax(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, "Action_" & row("id").ToString() & "_" & mp.id & "_" & Id, return_url, mp.label, mp.icon, "btn btn-light btn-xs", row, hiddens, Nothing, False, False, True, True))
                                End If

                            Next

                        End If

                        Response.Write("</td>")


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
                                    Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                                    hide = True
                                End If
                            Next
                        End If
                        Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "
                        If hide = False Then
                            Response.Write("<td>")
                            Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                            Response.Write("</td>")
                        End If



                    Next


                    Response.Write("</tr>")
                Next row
            End If

            If showRowsOnly = False Then

                Response.Write("</tbody>")
                Response.Write("</table>")
            End If
            Response.Write("</div>")
            Response.Write("</div>")

        End If

        If page.layout = "CARDS" And isTable = False Then

            page = page.module.module_pages.Where(Function(f) f.page_type_id = 3).First


            Dim items As New List(Of module_page_items)
            For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                items.Add(i)
            Next
            Dim drows As DataTable = Nothing
            Dim drowCount = 0

            Response.Write("<div class='row' >")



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


                    Response.Write("<div class='col-md-3'>")
                    Response.Write("<div class='card' style='padding-top: 20px;'>")
                    Response.Write("<div class='card-header border-purple header-elements-inline'>")
                    Try
                        Response.Write("<h6><i class='fa " & page.module.icon & "'></i> " & row("alias_value") & "</h6>")
                    Catch ex As Exception
                        Response.Write("<h6><i class='fa " & page.module.icon & "'></i> " & ex.Message & "</h6>")
                    End Try


                    Response.Write("<div class='header-elements'><div class='list-icons'>")
                    ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                    ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                    'Response.Write(html)

                    If showAction Then
                        If Not operationLink Is Nothing Then
                            Response.Write("<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        End If

                        If Not page.module.url Is Nothing And page.module.url <> "" Then
                            Response.Write("<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> ")
                        End If

                        If go_to_edit Then

                            If page.type = "STANDARD" Then
                                Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    Response.Write(" " & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline   ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    Response.Write(" " & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                                End Try

                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            ElseIf page.type = "MODAL" Then
                                Try
                                    Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                    Response.Write(" " & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                                Catch ex As Exception
                                    Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                    Response.Write(" " & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                                End Try
                                Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                                Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            End If



                        Else
                            Try
                                Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
                                Response.Write(BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))
                            Catch ex As Exception
                                Dim edit_page = page.module.module_pages.First(Function(f) f.page_type_id = 2)
                                Response.Write(BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                            End Try
                            Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)

                            Response.Write(BuilderHelper.ModalForm(add_page, add_page.name, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, "Copy_" & row("id").ToString() & "-" & add_page.id.ToString, return_url, "", "icon-copy ml-2", "btn-light", row, Nothing, Nothing, True, False, True, True, action))

                        End If


                        html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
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
                            Dim condition = ParseQuery(mp.module, row, mp.condition)
                            If Not condition Is Nothing And condition <> "" Then
                                condition = condition.Replace("'", "")
                                If BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                    Response.Write(BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action))
                                End If
                            Else
                                Response.Write(BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", row, Nothing, Nothing, True, True, True, True, action))
                            End If

                        Next

                    End If
                    If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                        Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                    End If
                    Response.Write("<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> ")

                    If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                        Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & return_url & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                    End If
                    Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                    Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                    Response.Write("</div></div></div>")
                    Response.Write("<div class='card-body'>")
                    Response.Write("<form enctype='multipart/form-data' action='" & action & "' method='POST' id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "' onSubmit='event.preventDefault(); return postTableCardFormAjax(this);'>")
                    html = ""
                    html = html & BuilderHelper.Hidden2("page_id", page.id)
                    html = html & BuilderHelper.Hidden2("data_id", row("id"))
                    html = html & BuilderHelper.Hidden2("prefix", page.id & row("id"))
                    html = html & BuilderHelper.Hidden2("return_url", return_url)

                    Response.Write(html)
                    For Each i In items

                        ''GET ALL RELATED
                        Dim dataStore As New List(Of DataCollection)
                        If style Then

                        End If

                        If style Then
                            'Try
                            '    CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                            'Catch ex As Exception

                            'End Try
                        End If





                        Dim value = ""
                        Dim v = row(i.module_items.database_column)
                        If Not IsDBNull(v) Then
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

                        If hide = False Then
                            Response.Write("<div class='content-container'>")
                            'Response.Write("<label class='label' style='font-size: 12px;color: #ccc;'>" & i.module_items.name & "</label><br/>")
                            'Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                            Dim onchange = " onchange=""$('#form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit').click();"" "



                            html = ""
                            If i.control_types.name = "SHORT-TEXT" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "COLOR-PICKER" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)

                            ElseIf i.control_types.name = "PASSWORD" Then
                                html = html & BuilderHelper.Password(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "LONG-TEXT" Then
                                html = html & BuilderHelper.LongText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "DROPDOWN" Then
                                html = html & BuilderHelper.Dropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MULTIPLE-DROPDOWN" Then
                                html = html & BuilderHelper.MultipleDropdown(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "MODULE" Then
                                html = html & BuilderHelper.ModuleControl(i, i.module_items.slug & "" & Id, value, row, True, onchange)
                            ElseIf i.control_types.name = "ENUMERATION" Then
                                html = html & BuilderHelper.ModalEnumerationAjax(i, row("id").ToString, i.module_items.slug & "" & Id, value)
                            ElseIf i.control_types.name = "CHECKBOX" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "RADIO-GROUP" Then
                                html = html & BuilderHelper.Checkbox(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DATETIME" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "FILE-UPLOAD" Then
                                html = html & BuilderHelper.FileUpload(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True, row, onchange)
                            ElseIf i.control_types.name = "IMAGE" Then
                                html = html & Controls.Image(i, i.module_items.slug & "" & Id, value, page.module_id, row("id"), True)
                            ElseIf i.control_types.name = "DATE" Then
                                html = html & BuilderHelper.ShortText(i, i.module_items.slug & "" & Id, value, True, onchange)
                            ElseIf i.control_types.name = "WYSIWYG" Then
                                html = html & BuilderHelper.WYSIWYG(i, i.module_items.slug & "" & Id, value, True)
                            ElseIf i.control_types.name = "DOCUMENT" Then

                                html = html & Controls.DOCUMENT(i, i.module_items.slug & "" & Id, row("id"), True, Nothing, Nothing)
                            ElseIf i.control_types.name = "HTML-CODE" Then
                                html = html & Controls.HTMLCode(i, i.module_items.slug & "" & Id, value)
                            Else
                                html = html & GetLabel(i, value, row, )

                            End If

                            Response.Write(html)
                            Response.Write("</div>")
                        End If

                        'If i.module_item_id Is Nothing Then
                        '    If Not i.module_page Is Nothing Then
                        '        Try
                        '            'Dim where = ParseQuery(i.module_pages1.module, row, i.where_query)
                        '            'drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")

                        '            For index As Integer = 0 To drowCount - 1
                        '                For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)

                        '                    Dim dataStore As New List(Of DataCollection)
                        '                    If style Then

                        '                    End If

                        '                    Dim dr = drows(index)

                        '                    If Not dr Is Nothing Then
                        '                        ''CollectDataStore(ii.module_items.module, dr("id").ToString, ii.module_items.module.database_table, dataStore)
                        '                        Dim value = ""
                        '                        Dim v = dr(ii.module_items.database_column)
                        '                        If Not IsDBNull(v) Then
                        '                            value = v
                        '                        End If

                        '                        Response.Write("<td>" & BuilderHelper.GetLabel(ii, value, row, dataStore) & "</td>")
                        '                    Else
                        '                        Response.Write("<td></td>")
                        '                    End If



                        '                Next
                        '            Next
                        '        Catch ex As Exception

                        '        End Try
                        '        '' Dim tpage = 


                        '    End If

                        'Else
                        '    ''GET ALL RELATED
                        '    Dim dataStore As New List(Of DataCollection)
                        '    If style Then

                        '    End If


                        '    Try
                        '        CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
                        '    Catch ex As Exception

                        '    End Try



                        '    Dim value = ""
                        '    Dim v = row(i.module_items.database_column)
                        '    If Not IsDBNull(v) Then
                        '        value = v
                        '    End If



                        '    Dim hide As Boolean = False
                        '    If Not hiddens Is Nothing Then
                        '        For Each h In hiddens
                        '            If h.Name = i.module_items.database_column Then
                        '                Response.Write(BuilderHelper.Hidden2(i.module_items.slug & "" & Id, h.Value))
                        '                hide = True
                        '            End If
                        '        Next
                        '    End If

                        '    If hide = False Then
                        '        Response.Write("<td>")
                        '        Response.Write(BuilderHelper.GetLabel(i, value, row, dataStore))
                        '        Response.Write("</td>")
                        '    End If
                        'End If




                    Next
                    Response.Write("<button id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-submit' type='button' onclick='PostForm(" & Chr(34) & "form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & Chr(34) & ");' class='btn btn-primary  text-white border-white border-2'><i id='form-" & page.module_id.ToString & "-" & page.id.ToString & "-" & page.page_type_id.ToString & "-" & Id & "-" & row("id").ToString() & "-icon' class='icon-floppy-disk ml-2'></i></button>")


                    Response.Write("</form>")
                    Response.Write("<div id='TableCard-" & Id & "'>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                    Response.Write("</div>")
                Next row

            End If

            Response.Write("</div>")

        End If


        ''Return html
    End Sub


    'Public Shared Function ShowTable(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True, Optional go_to_edit As Boolean = False, Optional operationLink As String = Nothing, Optional style As Boolean = True, Optional showRowsOnly As Boolean = False, Optional total As Integer = 0, Optional autoPage As Boolean = False) As String
    '    Dim html As String = ""
    '    Dim action As String = "/PostAjax/"

    '    Dim items As New List(Of module_page_items)
    '    For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
    '        items.Add(i)
    '    Next
    '    Dim drows As DataTable = Nothing
    '    Dim drowCount = 0





    '    If showRowsOnly = False Then
    '        Dim data_id = ""
    '        html = html & "<div  class='card'><div class='card-header border-purple header-elements-inline'><h6>" & page.name & "</h6>"
    '        html = html & "<div class='header-elements'><div class='list-icons'>"
    '        Controls.ImportModal(page.module, page.id.ToString, html, return_url)
    '        Controls.FilterModal(page.module, page.id.ToString, html, return_url)
    '        If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
    '            html = html & "<a  target='_blank' href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>"



    '        End If
    '        If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
    '            html = html & "<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>"
    '        End If
    '        
    '        html = html & "<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>"
    '        html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
    '        html = html & "</div></div></div>"
    '        html = html & "<div class='card-body' >"
    '        If autoPage Then
    '            html = html & " <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-columns-dashboard'>"
    '        Else
    '            html = html & " <table id=''  class='table table-striped table-hover table-framed datatable-button-html5-columns'>"
    '        End If

    '        html = html & "<thead><tr>"

    '        If showAction Then
    '            html = html & "<th>Actions</td>"
    '        End If

    '        For Each i In items
    '            If Not hiddens Is Nothing Then
    '                Dim hide = False
    '                For Each h In hiddens
    '                    If h.Name = i.module_items.database_column Then
    '                        hide = True
    '                    End If
    '                Next
    '                If hide = False Then
    '                    Dim widht As String = "style='"
    '                    If Not i.width Is Nothing And i.width > 0 Then
    '                        widht = "width:" & i.width & "%;"
    '                    End If
    '                    widht = widht & "'"
    '                    html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
    '                End If
    '            Else
    '                Dim widht As String = "style='"
    '                If Not i.width Is Nothing And i.width > 0 Then
    '                    widht = "width:" & i.width & "%;"
    '                End If
    '                widht = widht & "'"

    '                If i.module_item_id Is Nothing Then
    '                    If Not i.module_page Is Nothing Then
    '                        '' Dim tpage = 

    '                        Dim where = ParseQuery(i.module_pages1.module, data.Rows(0), i.where_query)
    '                        drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")
    '                        For Each dr In drows.Rows
    '                            drowCount = drowCount + 1
    '                            For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)




    '                                html = html & "<th " & widht & ">" & ii.module_items.name & "</th>"
    '                            Next
    '                        Next

    '                    End If

    '                Else
    '                    html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
    '                End If



    '            End If

    '        Next
    '        html = html & "</tr></thead>"
    '        html = html & "<tbody id='card-table-body'>"
    '    Else
    '        For Each i In items
    '            If i.module_item_id Is Nothing Then
    '                If Not i.module_page Is Nothing Then
    '                    '' Dim tpage = 
    '                    Dim where = ParseQuery(i.module_pages1.module, data.Rows(0), i.where_query)
    '                    drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")
    '                    For Each dr In drows.Rows
    '                        drowCount = drowCount + 1
    '                    Next
    '                End If
    '            End If

    '        Next
    '    End If

    '    If Not data Is Nothing Then

    '        For Each row As DataRow In data.Rows




    '            html = html & "<tr>"
    '            Dim al As String = page.module.name
    '            If page.module.alias <> "" Then
    '                If Not IsDBNull(row(page.module.alias)) Then
    '                    al = row(page.module.alias)
    '                End If

    '            End If
    '            If showAction Then
    '                html = html & "<td>"
    '                If Not operationLink Is Nothing Then
    '                    html = html & "<a href='" & operationLink & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
    '                End If

    '                If Not page.module.url Is Nothing And page.module.url <> "" Then
    '                    html = html & "<a href='" & page.module.url & "?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='icon-grid5  ml-2'></i></a> "
    '                End If

    '                If go_to_edit Then

    '                    If page.type = "STANDARD" Then
    '                        html = html & "<a href='Viewer.aspx?module=" & page.module.id & "&data=" & row("id").ToString() & "'  class='  btn-xs '  ><i class='ph-binoculars  ml-2'></i></a> "
    '                    ElseIf page.type = "MODAL" Then
    '                        Try
    '                            Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                            html = html & " " & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, False)
    '                        Catch ex As Exception
    '                            html = html & " " & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, False)

    '                        End Try
    '                    End If
    '                    Dim add_page = page.module.module_pages.First(Function(f) f.page_type_id = 1)
    '                    html = html & " " & BuilderHelper.ModalForm(add_page, add_page.name, row("id").ToString, "_copy_" & row("id").ToString & Id, HttpContext.Current.Request.Url.AbsoluteUri, "", "icon-copy", "btn-xs ", data, hiddens)



    '                Else
    '                    Try
    '                        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                        html = html & BuilderHelper.ModalForm(edit_page, edit_page.name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, False)
    '                    Catch ex As Exception
    '                        html = html & BuilderHelper.ModalForm(page.module.module_pages.First(Function(f) f.page_type_id = 2), page.module.module_pages.First(Function(f) f.page_type_id = 2).name, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, "Edit_" & row("id").ToString() & "-" & edit_page.id.ToString & Id, return_url, "", "icon-pencil mdi mdi-pencil-outline  ml-2", "btn-light", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, False)

    '                    End Try

    '                End If

    '                html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
    '                'html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
    '                'Try
    '                '    Try
    '                '        Dim edit_page = page.module.module_pages.Single(Function(f) f.id = page.edit_page)
    '                '        html = html & BuilderHelper.Form(edit_page, row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
    '                '    Catch ex As Exception
    '                '        html = html & BuilderHelper.Form(page.module.module_pages.First(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
    '                '    End Try



    '                'Catch ex As Exception

    '                'End Try
    '                'html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"



    '                For Each mp In page.module.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
    '                    ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
    '                    Dim condition = BuilderHelper.ParseQuery(mp.module, row, DatabaseHelp.GetFieldValue("module_pages", "condition", "id", mp.id))
    '                    If Not condition Is Nothing And condition <> "" Then
    '                        condition = condition.Replace("'", "")
    '                        If BuilderHelper.EvaluateSQL(condition, mp.module) Then
    '                            html = html & BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, True)
    '                        End If
    '                    Else
    '                        html = html & BuilderHelper.ModalForm(mp, mp.name, "Action_" & row("id").ToString() & "_" & mp.id, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, mp.label, mp.icon, "btn btn-light btn-xs", DatabaseHelp.GetModuleData(page.module, row("id")), Nothing, Nothing, True, True)
    '                    End If

    '                Next

    '                html = html & "</td>"
    '            End If
    '            For Each i In items

    '                If i.module_item_id Is Nothing Then
    '                    If Not i.module_page Is Nothing Then
    '                        Try
    '                            Dim where = ParseQuery(i.module_pages1.module, row, i.where_query)
    '                            drows = DatabaseHelp.GetAllModuleData(i.module_pages1.module, "WHERE " & where, total, "")

    '                            For index As Integer = 0 To drowCount - 1
    '                                For Each ii In i.module_pages1.module_page_items.Where(Function(f) f.is_show).OrderBy(Function(f) f.row).OrderBy(Function(f) f.col)

    '                                    Dim dataStore As New List(Of DataCollection)
    '                                    If style Then

    '                                    End If

    '                                    Dim dr = drows(index)

    '                                    If Not dr Is Nothing Then
    '                                        Helper.CollectDataStore(ii.module_items.module, dr("id").ToString, ii.module_items.module.database_table, dataStore)
    '                                        Dim value = ""
    '                                        Dim v = dr(ii.module_items.database_column)
    '                                        If Not IsDBNull(v) Then
    '                                            value = v
    '                                        End If

    '                                        html = html & "<td>" & BuilderHelper.GetLabel(ii, value, row, dataStore) & "</td>"
    '                                    Else
    '                                        html = html & "<td></td>"
    '                                    End If



    '                                Next
    '                            Next
    '                        Catch ex As Exception

    '                        End Try
    '                        '' Dim tpage = 


    '                    End If

    '                Else
    '                    ''GET ALL RELATED
    '                    Dim dataStore As New List(Of DataCollection)
    '                    If style Then

    '                    End If


    '                    Try
    '                        Helper.CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)
    '                    Catch ex As Exception

    '                    End Try



    '                    Dim value = ""
    '                    Dim v = row(i.module_items.database_column)
    '                    If Not IsDBNull(v) Then
    '                        value = v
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

    '                    If hide = False Then
    '                        html = html & "<td>"
    '                        html = html & BuilderHelper.GetLabel(i, value, row, dataStore)
    '                        html = html & "</td>"
    '                    End If
    '                End If




    '            Next


    '            html = html & "</tr>"
    '        Next row
    '    End If

    '    If showRowsOnly = False Then
    '        'html = html + "</form>"

    '        html = html & "</tbody>"
    '        html = html & "</table></div></div>"

    '        If total <> 0 And Not data Is Nothing Then
    '            Dim pagination As Integer = 1
    '            If data.Rows.Count > 0 Then
    '                Dim first = data.Rows(0)
    '                pagination = CInt(first("pagination").ToString)
    '            End If
    '            html = html & "<p style='text-align: center;'>"
    '            Dim figure = 0
    '            Dim max = CInt(Helper.GetAppSetting("PAGINATION_MAX"))
    '            For i = 1 To Math.Ceiling(total / data.Rows.Count)
    '                figure = i * max
    '                If pagination = i Then
    '                    html = html & "<button id='button-" & page.module.id & "-" & (figure - max + 1) & "-" & figure & "' onclick='searchAjaxPagination(this," & Chr(34) & page.module.id & Chr(34) & "," & Chr(34) & (figure - max + 1) & Chr(34) & "," & Chr(34) & figure & Chr(34) & "," & Chr(34) & i & Chr(34) & ");' class='btn btn-primary filter-pagination' >" & i & "</button>"

    '                Else
    '                    html = html & "<button id='button-" & page.module.id & "-" & (figure - max + 1) & "-" & figure & "' onclick='searchAjaxPagination(this," & Chr(34) & page.module.id & Chr(34) & "," & Chr(34) & (figure - max + 1) & Chr(34) & "," & Chr(34) & figure & Chr(34) & "," & Chr(34) & i & Chr(34) & ");' class='btn btn-light filter-pagination' >" & i & "</button>"

    '                End If

    '            Next
    '            html = html & "</p>"
    '        End If


    '    End If




    '    Return html
    'End Function

    Public Shared Function ShowWorkboardTable(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""
        html = html & "<div class='card'><div class='card-header border-purple header-elements-inline'>"
        html = html & "<div class='header-elements'><div class='list-icons'>"

        html = html & "<a class='btn btn-sm btn-xs btn-outline-primary' data-action='move'></a>"
        html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
        html = html & "</div></div></div>"
        html = html & "<div class='card-body responsive-table'><table class=' table  no-wrap  table-striped table-hover table-framed table datatable-button-html5-columns'>"
        html = html & "<thead><tr class=''>"
        If showAction Then
            html = html & "<th>Actions</th>"
        End If

        For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
            Dim widht As String = "style='"
            If Not i.width Is Nothing And i.width > 0 Then
                widht = "width:" & i.width & "%;"
            End If
            widht = widht & "'"
            html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
        Next
        html = html & "</tr></thead>"
        html = html & "<tbody>"
        Try
            For Each row As DataRow In data.Rows
                html = html & "<tr>"
                Dim al As String = page.module.name
                If page.module.alias <> "" Then
                    al = row(page.module.alias)
                End If
                If showAction Then
                    html = html & "<td> "
                    html = html & "<div class='list-icons'>"
                    html = html & "<a type='button' class='btn btn-sm btn-xs btn-outline-primary' href='Workboard?id=" & row("id").ToString() & "'><i class='ph-binoculars ml-2'></i></a> "
                    html = html & "<a type='button' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='modal' data-bs-target='#modal_edit_module_" & row("id").ToString() & "'><i class='icon-pencil mdi mdi-pencil-outline  ml-2'></i></a> "
                    html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
                    html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
                    html = html & BuilderHelper.Form(page.module.module_pages.Single(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                    html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"
                    html = html & "</div>"
                    html = html & "</td>"
                End If

                For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)

                    Dim dataStore As New List(Of DataCollection)
                    Helper.CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)


                    html = html & "<td>"
                    Dim value = ""
                    Dim v = row(i.module_items.database_column)
                    If Not IsDBNull(v) Then
                        value = v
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

                    If hide = False Then
                        html = html & BuilderHelper.GetLabel(i, value, row, dataStore)
                    End If

                    html = html & "</td>"
                Next


                html = html & "</tr>"
            Next row


        Catch ex As Exception

        End Try


        'html = html + "</form>"

        html = html & "</tbody>"
        html = html & "</table></div></div>"

        Return html
    End Function

    Public Shared Function ShowModuleTable(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing, Optional showAction As Boolean = True) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""
        html = html & "<div class='card'><div class='card-header border-purple header-elements-inline'>"
        html = html & "<div class='header-elements'><div class='list-icons'>"

        html = html & "<a class='btn btn-sm btn-xs btn-outline-primary' data-action='move'></a>"
        html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
        html = html & "</div></div></div>"
        html = html & "<div class='card-body responsive-table'><table class=' table  no-wrap  table-striped table-hover table-framed table datatable-button-html5-columns'>"
        html = html & "<thead><tr class=''>"
        If showAction Then
            html = html & "<th>Actions</th>"
        End If

        For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
            Dim widht As String = "style='"
            If Not i.width Is Nothing And i.width > 0 Then
                widht = "width:" & i.width & "%;"
            End If
            widht = widht & "'"
            html = html & "<th " & widht & ">" & i.module_items.name & "</th>"
        Next
        html = html & "</tr></thead>"
        html = html & "<tbody>"
        Try
            For Each row As DataRow In data.Rows
                html = html & "<tr>"
                Dim al As String = page.module.name
                If page.module.alias <> "" Then
                    al = row(page.module.alias)
                End If
                If showAction Then
                    html = html & "<td> "
                    html = html & "<div class='list-icons'>"
                    html = html & "<a type='button' class='btn btn-sm btn-xs btn-outline-primary' href='Workboard?id=" & row("id").ToString() & "'><i class='ph-binoculars ml-2'></i></a> "
                    html = html & "<a type='button' class='btn btn-sm btn-xs btn-outline-primary' data-bs-toggle='modal' data-bs-target='#modal_edit_module_" & row("id").ToString() & "'><i class='icon-pencil mdi mdi-pencil-outline  ml-2'></i></a> "
                    html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
                    html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
                    html = html & BuilderHelper.Form(page.module.module_pages.Single(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                    html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"
                    html = html & "</div>"
                    html = html & "</td>"
                End If

                For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)

                    Dim dataStore As New List(Of DataCollection)
                    Helper.CollectDataStore(i.module_items.module, row("id").ToString, i.module_items.module.database_table, dataStore)


                    html = html & "<td>"
                    Dim value = ""
                    Dim v = row(i.module_items.database_column)
                    If Not IsDBNull(v) Then
                        value = v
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

                    If hide = False Then
                        html = html & BuilderHelper.GetLabel(i, value, row, dataStore)
                    End If

                    html = html & "</td>"
                Next


                html = html & "</tr>"
            Next row


        Catch ex As Exception

        End Try


        'html = html + "</form>"

        html = html & "</tbody>"
        html = html & "</table></div></div>"

        Return html
    End Function

    Public Shared Function ShowProcessBuilderTable(ByVal page As module_pages, ByVal Id As String, ByVal return_url As String, Optional ByVal data As DataTable = Nothing, Optional hiddens As List(Of FormValue) = Nothing) As String

        Dim html As String = ""
        Dim action As String = "/PostAjax/"


        Dim data_id = ""
        html = html & "<div class=''><table class='table text-nowrap  datatable-show-all'>"
        html = html & "<thead><tr>"
        html = html & "<th>Actions</th>"
        For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
            html = html & "<th>" & i.module_items.name & "</th>"
        Next
        html = html & "</tr></thead>"
        html = html & "<tbody>"
        Try
            For Each row As DataRow In data.Rows
                html = html & "<tr>"
                Dim al As String = page.module.name
                If page.module.alias <> "" Then
                    al = row(page.module.alias)
                End If
                html = html & "<td> "
                html = html & "<a type='button' class='btn btn-light btn-sx' href='ProcessBuilder?id=" & row("id").ToString() & "'><i class='ph-binoculars ml-2'></i></a> "
                html = html & "<a type='button' class='btn btn-primary btn-sx' data-bs-toggle='modal' data-bs-target='#modal_edit_module_" & row("id").ToString() & "'><i class='icon-pencil mdi mdi-pencil-outline  ml-2'></i></a> "
                html = html & BuilderHelper.DeleteButton("", page.module_id, row("id"), HttpContext.Current.Request.Url.AbsoluteUri)
                html = html & "<div id='modal_edit_module_" & row("id").ToString() & "' class='modal modal-blur fade'><div class='modal-dialog'><div class='modal-content'><div class='modal-header'><h5 class='modal-title'><i class='" & page.module.icon & " mr-2'></i>&nbsp;Edit " & al & " </h5><button type='button' class='close' data-bs-dismiss='modal'>&times;</button></div><div class='modal-body'></div>"
                html = html & BuilderHelper.Form(page.module.module_pages.Single(Function(f) f.page_type_id = 2), row("id"), return_url, DatabaseHelp.GetModuleData(page.module, row("id")))
                html = html & "<div class='modal-footer'><button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button><button class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Save</button></div></div></div></div>"
                html = html & "</td>"
                For Each i In page.module_page_items.Where(Function(f) f.is_show = True).OrderBy(Function(f) f.row)
                    html = html & "<td>"
                    Dim value = ""
                    Dim v = row(i.module_items.database_column)
                    If Not IsDBNull(v) Then
                        value = v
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

                    If hide = False Then
                        html = html & BuilderHelper.GetLabel(i, value, row)
                    End If

                    html = html & "</td>"
                Next


                html = html & "</tr>"
            Next row


        Catch ex As Exception

        End Try


        'html = html + "</form>"

        html = html & "</tbody>"
        html = html & "</table></div>"

        Return html
    End Function

    Public Shared Function WidgetPieChart(ByVal title As String, ByVal id As String, ByVal data As String, ByVal legend As String) As String

        Dim html = DatabaseHelp.GetAppSetting("PIE_CHART").ToString
        html = html.Replace("{0}", title)
        html = html.Replace("{1}", id)
        html = html.Replace("{2}", id)
        html = html.Replace("{3}", data)
        html = html.Replace("{4}", legend)

        Return html
    End Function

    'Public Shared Function GetStatistic(ByVal user As user, ByVal m As [module], ByVal database As DataTable) As String
    '    Dim html As String = ""
    '    Try
    '        If user.statisticsses.Where(Function(f) f.is_active = 1 And f.module = m.id And f.is_deleted = False).Count <> 0 Then
    '            Dim col As Integer = 12
    '            If user.statisticsses.Where(Function(f) f.module = m.id And f.is_active = 1 And f.is_deleted = False).Count > 1 Then
    '                col = 12 / user.statisticsses.Where(Function(f) f.module = m.id And f.is_deleted = False And f.is_active = 1).Count
    '            End If
    '            html = html & ""
    '            html = html & "<div  class='card'><div class='card-header border-purple header-elements-inline'>Statistics</h6>"
    '            html = html & "<div class='header-elements'><div class='list-icons'>"
    '            
    '            html = html & "&nbsp;<a class='text-body' data-card-action='fullscreen'><i class='ph-corners-out'></i></a>"
    '            html = html & "</div></div></div>"
    '            html = html & "<div class='card-body' ><div class='row'>"
    '            For Each statistic In user.statisticsses.Where(Function(f) f.is_active = 1 And f.module = m.id And f.is_deleted = False)

    '                html = html & "<div class='col-md-" & col & "'>"
    '                Dim data As New List(Of ChartData)
    '                Dim legend As New List(Of String)
    '                '    Dim distinctCounts As IEnumerable(Of Int32) = database.AsEnumerable().
    '                'Select(Function(row) row.Field(Of String)(statistic.module_items.database_column)).
    '                'Distinct()

    '                Dim counts = (From row In database
    '                              Select row.Item(statistic.module_items.database_column)).Distinct()


    '                For Each i In counts

    '                    Try
    '                        Dim c = ""
    '                        If statistic.module_items.data_types.code = "bigint" Or statistic.module_items.data_types.code = "int" Then
    '                            c = database.Select(statistic.module_items.database_column & "=" & i.ToString).Count
    '                        Else
    '                            c = database.Select(statistic.module_items.database_column & "='" & i.ToString & "'").Count
    '                        End If

    '                        Dim name As String = i
    '                        If statistic.module_items.control_types.name = "DROPDOWN" Then
    '                            Dim item = statistic.module_items
    '                            If item.datatable <> "" Then
    '                                For Each row As DataRow In DatabaseHelp.GetDataTable(item.datatable, "id=" & i).Rows
    '                                    name = row("datavalue")
    '                                Next
    '                            End If
    '                            If item.dataenum <> "" Then
    '                                For Each o In item.dataenum.Split(";")
    '                                    Dim id As String = ""
    '                                    Dim v As String = ""
    '                                    If o.Contains("|") Then
    '                                        Dim oo = o.Split("|")
    '                                        id = oo(0)
    '                                        v = oo(1)
    '                                    Else
    '                                        id = o
    '                                        v = o
    '                                    End If
    '                                    If id = i Then
    '                                        name = v
    '                                    End If
    '                                Next
    '                            End If

    '                        ElseIf statistic.module_items.control_types.name = "MODULE" Then
    '                            Dim datatable = ""
    '                            Dim item = statistic.module_items
    '                            If Not item.foreign_module_id Is Nothing Then
    '                                datatable = item.module1.database_table & ";" & item.module1.alias
    '                            End If


    '                            If datatable = "" And item.datatable <> "" Then
    '                                datatable = item.datatable
    '                            End If
    '                            If datatable <> "" Then
    '                                Try
    '                                    Dim data1 As DataTable
    '                                    data1 = DatabaseHelp.GetDataTable(datatable, "id=" & i)
    '                                    For Each row As DataRow In data1.Rows
    '                                        name = row("datavalue")
    '                                    Next
    '                                Catch ex As Exception

    '                                End Try

    '                            End If
    '                        End If



    '                        Dim cd As New ChartData(name, c)
    '                        data.Add(cd)
    '                        legend.Add(name)
    '                    Catch ex As Exception

    '                    End Try

    '                Next
    '                html = html & statistic.widget1.scripts
    '                html = html.Replace("{0}", statistic.title)
    '                html = html.Replace("{1}", "stats_" & statistic.id)
    '                html = html.Replace("{2}", "stats_" & statistic.id)
    '                html = html.Replace("{3}", Newtonsoft.Json.JsonConvert.SerializeObject(data))
    '                html = html.Replace("{4}", Newtonsoft.Json.JsonConvert.SerializeObject(legend))
    '                html = html & "</div>"
    '            Next
    '            html = html & "</div></div></div>"
    '        End If
    '    Catch ex As Exception

    '    End Try






    '    Return html
    'End Function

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
        Return String.Format("<input id='{0}' type='hidden' name='{0}' value='{1}' />", name, value)

    End Function
    Public Shared Function ShortText(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True, Optional properties As String = "", Optional validations As List(Of Validation) = Nothing, Optional row As DataRow = Nothing) As String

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

            If item.control_types.name = "DATE" Then
                css = css & " pickadate-selectors "
            End If

            If item.control_types.name = "COLOR-PICKER" Then
                css = css & " colorpicker-flat-palette "
                properties = properties & " data-show-input='true' "
            End If

            If item.readonly Then
                properties = properties & " readonly='readonly' "
            End If


            Dim html = "<div class='form-group'>" & GetLabel(item, label, value) & " <input name='" & name & "' value='" & value & "' placeholder='" & Helper.ParseQuery(item.module_items.module, row, item.placeholder) & "' type='text' class='form-control " & css & " ' " & properties & "  > <div class='form-group-help'>" & validationLabel & " </div></div>"

            Return html
        Catch ex As Exception
            Return ex.Message & ""
        End Try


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

    Public Shared Function FileUpload(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal m As String, ByVal data As String, Optional label As Boolean = True, Optional original As DataRow = Nothing, Optional properties As String = Nothing) As String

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
                Dim db As New BSABEntities
                Dim file = db.files.Single(Function(f) f.id = id)

                Return "<div class='form-group'><p>" & BuilderHelper.Link(file.filename, "Action.aspx?action=view-image&param=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href='Action?action=delete-file&module=" & item.module_items.module.id & "&item=" & item.module_items.id & " &data=" & original("id") & "&file=" & value & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "'><i class='icon-bin'></i></a></p></div>"


                'Return "<div class='form-group'>" & item.module_items.name & " <p>" & BuilderHelper.Link(file.filename, "Action.aspx?action=view-image&param=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href=''><i class='icon-bin'></i></a></p></div>"

            Catch ex As Exception
                If item.readonly Then
                    Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
                Else
                    Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
                End If
            End Try


        End If


    End Function



    Public Shared Function FileUploadHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal m As String, ByVal data As String, ByVal return_url As String, Optional label As Boolean = True, Optional original As DataRow = Nothing, Optional properties As String = Nothing) As String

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
                Dim db As New BSABEntities
                Dim file = db.files.Single(Function(f) f.id = id)


                Dim fileHidden = Hidden2(name, value)

                Return "<div class='form-group'><p>" & BuilderHelper.Link(file.filename, "/Action/Download/?id=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href='/Action/DeleteFile/?id=" & value & "&module=" & item.module_items.module.id & "&item=" & item.module_items.id & " &data=" & original("id").ToString() & "&file=" & value & "&return_url=" & return_url & "'><i class='icon-bin'></i></a></p></div>" & fileHidden


                'Return "<div class='form-group'>" & item.module_items.name & " <p>" & BuilderHelper.Link(file.filename, "Action.aspx?action=view-image&param=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href=''><i class='icon-bin'></i></a></p></div>"

            Catch ex As Exception
                If item.readonly Then
                    Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
                Else
                    Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "", "Action.aspx/?action=uploadAjax&module=" & m & "&data=" & data, name, properties)
                End If
            End Try


        End If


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
                    html = "<div class='form-group'><p>" & BuilderHelper.Link(file.filename, "Action.aspx?action=view-image&param=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href='Action?action=delete-file&module=" & item.module_items.module.id & "&item=" & item.module_items.id & " &data=" & original("id") & "&file=" & value & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "'><i class='icon-bin'></i></a></p></div>"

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
                    html = "<div class='form-group'><p>" & BuilderHelper.Link(file.filename, "/Action/Download/?id=" & value, "btn btn-light", BuilderHelper.predixFileExternsion(file.filename)) & " <a href='/Action/?actionName=delete-file&module=" & item.module_items.module.id & "&item=" & item.module_items.id & " &data=" & original("id") & "&file=" & value & "&return_url=" & return_url & "'><i class='icon-bin'></i></a></p></div>"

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

            html = html & "<div class='img-thumbnail' ><img style='width: 100px;' alt='' src='/Action/Download?id=" & value & "' /></div>"

        ElseIf item.control_types.name = "IMAGE-LABEL" Then

            html = html & String.Format(item.control_types.template, "/Action/Download/?id=" & value & "")


        Else

            html = value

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

    Public Shared Function EvaluateSQL(ByVal query As String, ByVal m As [module]) As Boolean
        Dim evaluated As Boolean = False
        Try

            If query.StartsWith("SELECT ") Or query.StartsWith("Select ") Or query.StartsWith("select ") Then
            Else
                query = "SELECT 1 WHERE " & query
            End If

            For Each r In Helper.GetDataByWhere(query, m).Rows
                evaluated = True
            Next
        Catch ex As Exception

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
    '            'query = query.Replace("[module_id]", m.id)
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

    Public Shared Function Dropdown(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional data As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String

        Try
            If value Is Nothing Or value = "" Then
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
                    query = ParseQueryFromForm(item.module_items.module, HttpContext.Current.Request, item.where_query, name.Replace(item.module_items.database_column, ""))


                Else
                    query = ParseQuery(item.module_items.module, data, item.where_query)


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
            If item.module_items.dataenum <> "" Then

                options = options & "<option value=''> -- Select -- </option>"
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
                Next
            End If



            Return "<div class='form-group'>" & GetLabel(item, label, value) & "<br/><select name='" & name & "'  placeholder='" & item.placeholder & "' type='text' class='form-control select' " & properties & " >" & options & "</select></div>"



        Catch ex As Exception
            Return ex.Message & ex.StackTrace
        End Try

    End Function



    Public Shared Function DropdownHtml(ByVal item As module_page_items, ByVal name As String, ByVal value As String, ByVal Session As Dictionary(Of String, Object), ByVal Form As Dictionary(Of String, String), Optional data As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String

        Try
            If value Is Nothing Or value = "" Then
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
            If item.module_items.dataenum <> "" Then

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



            Return "<div class='form-group'>" & GetLabel(item, label, value) & " <select name='" & name & "'  placeholder='" & item.placeholder & "' type='text' class='form-control select' " & properties & " >" & options & "</select></div>"



        Catch ex As Exception
            Return ex.Message & ex.StackTrace
        End Try

    End Function

    Public Shared Function MultipleDropdown(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional data As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String
        If value Is Nothing Or value = "" Then
            value = item.default_value
        End If
        Dim options As String = ""
        If Not item.module_items.datatable Is Nothing And item.module_items.datatable <> "" Then
            Dim query = ""
            If data Is Nothing Then
                query = ParseQueryFromForm(item.module_items.module, HttpContext.Current.Request, item.where_query, name.Replace(item.module_items.database_column, ""))
            Else
                query = ParseQuery(item.module_items.module, data, item.where_query)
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

        Dim html = "<div class='form-group'>" & GetLabel(item, label, value) & "<br/><select name='" & name & "[]'  placeholder='" & item.placeholder & "' type='text' class='form-control select select2 mb-3 select2-multiple' multiple='multiple' data-fouc  " & properties & ">" & options & "</select></div>"

        Return html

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

        Dim html = "<div class='form-group'>" & GetLabel(item, label, value) & "<br/><select name='" & name & "[]'  placeholder='" & item.placeholder & "' type='text' class='form-control select select2 mb-3 select2-multiple' multiple='multiple' data-fouc  " & properties & ">" & options & "</select></div>"

        Return html

    End Function

    Public Shared Function ModuleControl(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional data_row As DataRow = Nothing, Optional label As Boolean = True, Optional properties As String = "") As String
        'If value Is Nothing Or value = "" Then
        '    value = item.default_value
        'End If
        Dim options As String = ""
        Dim datatable As String = ""

        If item.readonly Then
            item.show_options = False
        End If


        If item.show_options Then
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
                If item.where_query <> "" Or Not item.where_query Is Nothing Then
                    log("Query: " & item.where_query)

                    If Not data_row Is Nothing Then
                        data = DatabaseHelp.GetDataTable(datatable, item.module_items.module, ParseQuery(item.module_items.module, data_row, item.where_query))
                    Else
                        data = DatabaseHelp.GetDataTable(datatable, item.module_items.module, ParseQueryFromForm(item.module_items.module, HttpContext.Current.Request, item.where_query, name.Replace(item.module_items.database_column, "")))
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



                    If item.show_options Then
                        options = options & "<option " & selected & " value='" & id & "'>" & v & "</option>"
                    Else
                        If value = id Then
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
        If item.readonly Then
            html = String.Format(item.control_types.template, GetLabel(item, label, value), name, options, item.placeholder, "readonly='readonly' " & is_required, item.validation, properties)
        Else
            html = String.Format(item.control_types.template, GetLabel(item, label, value), name, options, item.placeholder, is_required, item.validation, properties)
        End If

        ''html = html & BuilderHelper.ModalForm(item.module_items.module1, "Add " & item.module_items.module1.name, item.id, item.id, "")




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


        If item.show_options Then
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
                If item.where_query <> "" Or Not item.where_query Is Nothing Then
                    log("Query: " & item.where_query)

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

        Dim addModal = "<button class='btn btn-light ' type='button'><i class='icon-plus22'></i></button>"


        Return "<div class='form-group'>" & GetLabel(item, label, value) & " <div class='row'><div class='col-md-10'><select name='" & name & "'  placeholder='" & item.placeholder & "' type='text' class='form-control ' " & properties & " >" & options & "</select></div><div class='col-md-2'> " & addModal & " </div></div></div>"

        ''html = html & BuilderHelper.ModalForm(item.module_items.module1, "Add " & item.module_items.module1.name, item.id, item.id, "")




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

    Public Shared Function LongText(ByVal item As module_page_items, ByVal name As String, ByVal value As String, Optional label As Boolean = True, Optional properties As String = "") As String
        Try
            If value Is Nothing Or value = "" Then
                value = item.default_value
            End If
            Dim is_required = ""
            If item.is_required Then
                is_required = "required='required'"

            End If
            If item.readonly Then
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, "readonly='readonly' " & is_required, item.validation & " " & properties)
            Else
                Return String.Format(item.control_types.template, GetLabel(item, label, value), name, value, item.placeholder, is_required, item.validation & " " & properties)
            End If
        Catch ex As Exception
            Return ""
        End Try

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
            If Not item.help Is Nothing Then
                If item.help <> "" Then
                    label = "<div class='form-label'><label>" & item.help & " " & required & "</label><br/> </div><br/>"
                Else
                    label = "<div class='form-label'><label>" & item.module_items.name & " " & required & "</label></div>"
                End If
            ElseIf Not item.module_items.help Is Nothing Then
                If item.module_items.help <> "" Then
                    label = "<div class='form-label'><label>" & item.module_items.help & " " & required & "</label><br/> </div><br/>"
                Else
                    label = "<div class='form-label'><label>" & item.module_items.name & " " & required & "</label></div>"
                End If

            End If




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


    Public Shared Sub ShowSubmissions()
        Dim Request = HttpContext.Current.Request
        Dim Response = HttpContext.Current.Response
        Dim Session = HttpContext.Current.Session

        Dim m As [module]
        Dim module_id As Integer
        Dim data_id As Integer
        Dim db As New BSABEntities
        Dim edit As Boolean
        Dim datatable As DataTable
        Dim pg As module_pages
        Dim total As Integer = 0

        data_id = 0





        Try
            Dim isbase = False

            If Not Request.QueryString("id") Is Nothing Then
                isbase = True

                Dim b As Byte() = Convert.FromBase64String(Request.QueryString("id"))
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

            If Not isbase Then

                If Not Request.QueryString("module") Is Nothing Then
                    module_id = CInt(Request.QueryString("module"))
                End If
                If Not Request.QueryString("data") Is Nothing Then
                    data_id = CInt(Request.QueryString("data"))
                End If
            End If


            m = db.modules.Single(Function(f) f.id = module_id)
            pg = m.module_pages.First(Function(f) f.page_type_id = 4)





            If data_id > 0 Then
                edit = True
                Dim rows = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "' ")
                Dim row = rows.Rows(0)

                Response.Write("<div class='row'>")
                Response.Write("<div class='col-md-3'>")
                Response.Write(BSAB_Regulat.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 2), data_id, HttpContext.Current.Request.Url.AbsoluteUri, rows))
                Response.Write("</div>")



                Response.Write("<div class='col-md-9'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body'>")
                Response.Write("<div class='d-lg-flex'>")
                Response.Write("<ul class='nav nav-tabs nav-tabs-vertical flex-column mr-lg-3 wmin-lg-200 mb-lg-0 border-bottom-0'>")

                Dim countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-" & mp.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-" & mp.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>")
                        End If
                        countA = countA + 1
                    Next

                End If
                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>")
                        End If
                        countA = countA + 1
                    End If
                Next
                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>")
                        End If
                        countA = countA + 1
                    Catch ex As Exception
                        Helper.log("MULTIPLE-DROPDOWN: " & ex.Message)
                    End Try

                Next
                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)

                '    If countA = 0 Then
                '        Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                '    Else
                '        Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                '    End If
                '    countA = countA + 1
                'Next


                Response.Write("</ul>")
                Response.Write("<div class='tab-content flex-lg-fill' style='width: 100%;'>")
                countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                        Dim IsReadOnly = True
                        ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                        Dim condition = mp.condition
                        If Not condition Is Nothing And condition <> "" Then
                            'condition = condition.Replace("'", "")
                            If BSAB_Regulat.BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                IsReadOnly = False
                            Else
                                IsReadOnly = True
                            End If
                        Else
                            IsReadOnly = False


                        End If


                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-" & mp.id & "'>")
                        End If
                        Response.Write(BSAB_Regulat.BuilderHelper.Form(mp, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'"), Nothing, Nothing, IsReadOnly))
                        Response.Write("</div>")

                        countA = countA + 1


                    Next

                End If

                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>")
                        End If

                        If Not IsDBNull(row(s.database_column)
                                        ) Then

                            If row(s.database_column) <> 0 Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                Try
                                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                                        IsReadyOnly = False
                                    End If
                                Catch ex As Exception
                                    log("Role Check: " & ex.Message)
                                    log("Role Check: " & ex.StackTrace)
                                End Try





                                Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column) & "'"), Nothing, Nothing, IsReadyOnly))

                            Else
                                Dim h As New List(Of FormValue)
                                h.Add(New FormValue("parent_module", s.module.id))
                                h.Add(New FormValue("parent_field", s.database_column))
                                h.Add(New FormValue("parent_data", row("id")))


                                For Each i In m.module_items
                                    For Each ii In s.module1.module_items
                                        If i.database_column = ii.database_column Then
                                            If Not IsDBNull(row(i.database_column)) Then
                                                h.Add(New FormValue(ii.database_column, row(i.database_column)))
                                            End If

                                        End If
                                    Next

                                Next


                                Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, h, Nothing))

                            End If
                        Else
                            Dim h As New List(Of FormValue)
                            h.Add(New FormValue("parent_module", s.module.id))
                            h.Add(New FormValue("parent_field", s.database_column))
                            h.Add(New FormValue("parent_data", row("id")))
                            For Each i In m.module_items
                                For Each ii In s.module1.module_items
                                    If i.database_column = ii.database_column Then
                                        If Not IsDBNull(row(i.database_column)) Then
                                            h.Add(New FormValue(ii.database_column, row(i.database_column)))
                                        End If

                                    End If
                                Next

                            Next
                            Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, h, Nothing))

                        End If




                        Response.Write("</div>")
                        countA = countA + 1
                    End If
                Next

                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>")
                        End If

                        If Not IsDBNull(row(s.database_column)
                                            ) Then

                            If row(s.database_column) <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                Try
                                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module.permissions) Then
                                        IsReadyOnly = False
                                    End If
                                Catch ex As Exception
                                    log("Role Check: " & ex.Message)
                                    log("Role Check: " & ex.StackTrace)
                                End Try
                                Dim dt = s.datatable.Split(";")
                                Dim mmid = Helper.GetFieldValue("modules", "id", "database_table", dt(0), m)
                                Dim mm = db.modules.Single(Function(f) f.id = mmid)

                                For Each r In row(s.database_column).ToString.Split(",")




                                    Response.Write(BSAB_Regulat.BuilderHelper.Form(mm.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(mm, "id = '" & r & "'"), Nothing, Nothing, IsReadyOnly))

                                Next







                            End If

                        End If




                        Response.Write("</div>")
                        countA = countA + 1
                    Catch ex As Exception

                    End Try
                Next



                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                '    Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                '    Dim foreign = New BSAB_Regulat.FormValue(s.database_column, data_id.ToString)
                '    hiddens.Add(foreign)
                '    If countA = 0 Then
                '        Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub2-" & s.id & "'>")
                '    Else
                '        Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub2-" & s.id & "'>")
                '    End If


                '    'Response.Write("<div class='card-header border-purple header-elements-inline'>")

                '    'Response.Write("<a href='Viewer?module=" & m.id & "'> <i class='" & s.module.icon & " ml-2'></i><h5 class='card-title'></h5></a>")

                '    'Response.Write("<div class='header-elements'>")
                '    'Response.Write("<div class='list-icons'>")

                '    'Response.Write(BSAB_Regulat.BuilderHelper.ModalForm(s.module.module_pages.Where(Function(f) f.page_type_id = 1).First, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "Add_" & s.id, "Add_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "icon-plus3", "btn btn-light", Nothing, hiddens, Nothing, True, False, True))

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a><a class='btn btn-sm btn-xs btn-outline-primary' data-action='reload'></a><a class='btn btn-sm btn-xs btn-outline-primary' data-action='remove'></a>")
                '    'Response.Write("</div>")
                '    'Response.Write("</div>")

                '    'Response.Write("</div>")

                '    'BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString & "_Table", HttpContext.Current.Request.Url.AbsoluteUri, Response, BSAB_Regulat.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), BSAB_Regulat.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), hiddens, True, False, Nothing, False, False, 0, False, Nothing, "/PostAjax/", False)


                '    Dim count1 = BSAB_Regulat.DatabaseHelp.GetAllModuleDataCount(s.module, "")
                '    datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, count1)




                '    Dim page = s.module.module_pages.First(Function(f) f.page_type_id = 4)
                '    Response.Write("<div class='card-header border-purple header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>")
                '    Response.Write("<p>" & page.module.description & "</p>")
                '    Response.Write("<div class='header-elements'>")
                '    Response.Write("<div class='list-icons'>")


                '    Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & s.id & "'> <i class='icon-add ml-2'></i> Add " & s.module.name & " </button>")
                '    Response.Write("<div id='modal_add_module_" & s.id & "' class='modal modal-blur fade'>")
                '    Response.Write("<div class='modal-dialog'>")
                '    Response.Write("<div class='modal-content'>")
                '    Response.Write("<div class='modal-header'>")
                '    Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & s.module.name & " </h5>")
                '    Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                '    Response.Write("</div>")
                '    Response.Write("<div class='modal-body'>")
                '    Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing))
                '    Response.Write("</div>")
                '    Response.Write("<div class='modal-footer'>")
                '    Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                '    'If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                '    '    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                '    'End If

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                '    'Response.Write("</div></div></div>")


                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")



                '    BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, datatable, hiddens, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)









                '    Response.Write("</div>")
                'Next





                Response.Write("</div>")



                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")







                Response.Write("<div class='row'>")
                Response.Write("<div class='col-md-12'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body'>")

                Response.Write("<ul class='nav nav-tabs rounded-top'>")
                Dim count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)

                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        If count = 0 Then
                            Response.Write("<li class='nav-item'><a href='#bottom-divided-tab" & s.id & "' class='nav-link  active ' data-bs-toggle='tab'> <i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#bottom-divided-tab" & s.id & "' class='nav-link   ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        End If
                        count = count + 1
                    End If

                Next
                Response.Write("</ul>")




                Response.Write("<div class='tab-content'>")
                count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                        Dim foreign = New BSAB_Regulat.FormValue(s.database_column, data_id.ToString)
                        hiddens.Add(foreign)
                        If count = 0 Then
                            Response.Write("<div class='tab-pane fade  show active' id='bottom-divided-tab" & s.id & "'>")
                        Else
                            Response.Write("<div class='tab-pane fade ' id='bottom-divided-tab" & s.id & "'>")
                        End If
                        datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, 0)








                        BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, datatable, hiddens, True, True, "Submissions", False, False, total, False, Nothing, "/PostAjax/", True)




                        Response.Write("</div>")
                        count = count + 1
                    End If
                Next
                Response.Write("</div>")





                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")




                Response.Write("</div>")


                Response.Write("</div>")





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



                Response.Write("<div class='card'>")

                Dim page = m.module_pages.First(Function(f) f.page_type_id = 4)
                Response.Write("<div class='card-header border-purple header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>")
                Response.Write("<p>" & page.module.description & "</p>")
                Response.Write("<div class='header-elements'><div class='list-icons'>")
                ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                'Response.Write(html)
                If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                    Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                End If
                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                End If


                'Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module'> <i class='icon-add ml-2'></i> Add " & m.name & " </button>")
                'Response.Write("<div id='modal_add_module' class='modal modal-blur fade'>")
                'Response.Write("<div class='modal-dialog'>")
                'Response.Write("<div class='modal-content'>")
                'Response.Write("<div class='modal-header'>")
                'Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & m.name & " </h5>")
                'Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                'Response.Write("</div>")
                'Response.Write("<div class='modal-body'>")
                'Response.Write(BSAB_Regulat.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 1), "_add_module", HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Nothing))
                'Response.Write("</div>")
                'Response.Write("<div class='modal-footer'>")
                'Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")

                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                End If

                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                Response.Write("</div></div></div>")




                Response.Write("<div class='card-body'>")


                BSAB_Regulat.BuilderHelper.ShowTable2(m.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Response, datatable, datatable, Nothing, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)

                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")


            End If










        Catch ex As Exception

        End Try


        db.Database.Connection.Close()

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

                        If f.Key = "filter_" & report.id & "_" & c.ColumnName Then
                            If f.Value <> "" Then
                                where = where & " AND " & filter & " = '" & f.Value & "' "
                                filtered = True
                            End If

                        End If

                        If f.Key = "filter_" & report.id & "_" & c.ColumnName & "_to" Then
                            If f.Value <> "" And Session("filter_" & report.id & "_" & c.ColumnName & "_from").ToString <> "" Then

                                where = where & " AND ( " & filter & " BETWEEN '" & Session("filter_" & report.id & "_" & c.ColumnName & "_from").ToString & "' AND '" & Session("filter_" & report.id & "_" & c.ColumnName & "_to").ToString & "' ) "


                                filtered = True
                            End If

                        End If




                        If f.Key = "filter_" & report.id & "_" & c.ColumnName & "[]" Then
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

                        If f.Key = "filter_" & report.id & "_" & c.ColumnName Then

                            If Session(f.Key).ToString <> "" Then
                                where = where & " AND " & filter & " = '" & Session(f.Key) & "' "
                                filtered = True
                            End If

                        End If

                        If f.Key = "filter_" & report.id & "_" & c.ColumnName & "_to" Then
                            If Session("filter_" & report.id & "_" & c.ColumnName & "_to").ToString <> "" And Session("filter_" & report.id & "_" & c.ColumnName & "_from").ToString <> "" Then
                                where = where & " AND ( " & filter & " BETWEEN '" & Session("filter_" & report.id & "_" & c.ColumnName & "_from").ToString & "' AND '" & Session("filter_" & report.id & "_" & c.ColumnName & "_to").ToString & "' ) "
                                filtered = True
                            End If

                        End If




                        If f.Key = "filter_" & report.id & "_" & c.ColumnName & "[]" Then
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


                'query = query.Replace("[module_id]", m.id)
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


    Public Shared Sub ShowViewPortal()
        Dim Request = HttpContext.Current.Request
        Dim Response = HttpContext.Current.Response
        Dim Session = HttpContext.Current.Session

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

            If Not Request.QueryString("id") Is Nothing Then
                isbase = True

                Dim b As Byte() = Convert.FromBase64String(Request.QueryString("id"))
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

            If Not isbase Then

                If Not Request.QueryString("module") Is Nothing Then
                    module_id = CInt(Request.QueryString("module"))
                End If
                If Not Request.QueryString("data") Is Nothing Then
                    data_id = Request.QueryString("data")
                End If
            End If


            m = db.modules.Single(Function(f) f.id = module_id)
            pg = m.module_pages.First(Function(f) f.page_type_id = 4)




            If Not data_id Is Nothing Then
                edit = True
                Dim rows = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                Dim row = rows.Rows(0)

                Response.Write("<div class='row'>")




                Response.Write("<div class='col-md-12'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body'>")
                Response.Write("<div class='d-lg-flex'>")
                Response.Write("<ul class='nav nav-tabs nav-tabs-vertical flex-column mr-lg-3 wmin-lg-200 mb-lg-0 border-bottom-0'>")

                Dim countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-" & mp.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-" & mp.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>")
                        End If
                        countA = countA + 1
                    Next

                End If
                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>")
                        End If
                        countA = countA + 1
                    End If
                Next
                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>")
                        End If
                        countA = countA + 1
                    Catch ex As Exception
                        Helper.log("MULTIPLE-DROPDOWN: " & ex.Message)
                    End Try

                Next
                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)

                '    If countA = 0 Then
                '        Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                '    Else
                '        Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                '    End If
                '    countA = countA + 1
                'Next


                Response.Write("</ul>")
                Response.Write("<div class='tab-content flex-lg-fill' style='width: 100%;'>")
                countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                        Dim IsReadOnly = True
                        ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                        Dim condition = mp.condition
                        If Not condition Is Nothing And condition <> "" Then
                            'condition = condition.Replace("'", "")
                            If BSAB_Regulat.BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                IsReadOnly = False
                            Else
                                IsReadOnly = True
                            End If
                        Else
                            IsReadOnly = False


                        End If


                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-" & mp.id & "'>")
                        End If
                        Response.Write(BSAB_Regulat.BuilderHelper.Form(mp, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri & "&tab=vertical-left-tab-sub-" & mp.id, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'"), Nothing, Nothing, IsReadOnly))
                        Response.Write("</div>")

                        countA = countA + 1


                    Next

                End If

                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>")
                        End If

                        If Not IsDBNull(row(s.database_column)
                                        ) Then

                            If row(s.database_column).ToString <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                Try
                                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                                        IsReadyOnly = False
                                    End If
                                Catch ex As Exception
                                    log("Role Check: " & ex.Message)
                                    log("Role Check: " & ex.StackTrace)
                                End Try





                                Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri & "&tab=vertical-left-tab-sub-" & s.id & "", BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString & "'"), Nothing, Nothing, IsReadyOnly))

                            Else
                                Dim h As New List(Of FormValue)
                                h.Add(New FormValue("parent_module", s.module.id))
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


                                Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, h, Nothing))

                            End If
                        Else
                            Dim h As New List(Of FormValue)
                            h.Add(New FormValue("parent_module", s.module.id))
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
                            Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, h, Nothing))

                        End If




                        Response.Write("</div>")
                        countA = countA + 1
                    End If
                Next

                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>")
                        End If

                        If Not IsDBNull(row(s.database_column)
                                            ) Then

                            If row(s.database_column) <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                Try
                                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module.permissions) Then
                                        IsReadyOnly = False
                                    End If
                                Catch ex As Exception
                                    log("Role Check: " & ex.Message)
                                    log("Role Check: " & ex.StackTrace)
                                End Try
                                Dim dt = s.datatable.Split(";")
                                Dim mmid = Helper.GetFieldValue("modules", "id", "database_table", dt(0), m)
                                Dim mm = db.modules.Single(Function(f) f.id = mmid)

                                For Each r In row(s.database_column).ToString.Split(",")




                                    Response.Write(BSAB_Regulat.BuilderHelper.Form(mm.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(mm, "id = '" & r & "'"), Nothing, Nothing, IsReadyOnly))

                                Next







                            End If

                        End If




                        Response.Write("</div>")
                        countA = countA + 1
                    Catch ex As Exception

                    End Try
                Next



                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                '    Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                '    Dim foreign = New BSAB_Regulat.FormValue(s.database_column, data_id.ToString)
                '    hiddens.Add(foreign)
                '    If countA = 0 Then
                '        Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub2-" & s.id & "'>")
                '    Else
                '        Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub2-" & s.id & "'>")
                '    End If


                '    'Response.Write("<div class='card-header border-purple header-elements-inline'>")

                '    'Response.Write("<a href='Viewer?module=" & m.id & "'> <i class='" & s.module.icon & " ml-2'></i><h5 class='card-title'></h5></a>")

                '    'Response.Write("<div class='header-elements'>")
                '    'Response.Write("<div class='list-icons'>")

                '    'Response.Write(BSAB_Regulat.BuilderHelper.ModalForm(s.module.module_pages.Where(Function(f) f.page_type_id = 1).First, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "Add_" & s.id, "Add_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "icon-plus3", "btn btn-light", Nothing, hiddens, Nothing, True, False, True))

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a><a class='btn btn-sm btn-xs btn-outline-primary' data-action='reload'></a><a class='btn btn-sm btn-xs btn-outline-primary' data-action='remove'></a>")
                '    'Response.Write("</div>")
                '    'Response.Write("</div>")

                '    'Response.Write("</div>")

                '    'BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString & "_Table", HttpContext.Current.Request.Url.AbsoluteUri, Response, BSAB_Regulat.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), BSAB_Regulat.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), hiddens, True, False, Nothing, False, False, 0, False, Nothing, "/PostAjax/", False)


                '    Dim count1 = BSAB_Regulat.DatabaseHelp.GetAllModuleDataCount(s.module, "")
                '    datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, count1)




                '    Dim page = s.module.module_pages.First(Function(f) f.page_type_id = 4)
                '    Response.Write("<div class='card-header border-purple header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>")
                '    Response.Write("<p>" & page.module.description & "</p>")
                '    Response.Write("<div class='header-elements'>")
                '    Response.Write("<div class='list-icons'>")


                '    Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & s.id & "'> <i class='icon-add ml-2'></i> Add " & s.module.name & " </button>")
                '    Response.Write("<div id='modal_add_module_" & s.id & "' class='modal modal-blur fade'>")
                '    Response.Write("<div class='modal-dialog'>")
                '    Response.Write("<div class='modal-content'>")
                '    Response.Write("<div class='modal-header'>")
                '    Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & s.module.name & " </h5>")
                '    Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                '    Response.Write("</div>")
                '    Response.Write("<div class='modal-body'>")
                '    Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing))
                '    Response.Write("</div>")
                '    Response.Write("<div class='modal-footer'>")
                '    Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                '    'If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                '    '    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                '    'End If

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                '    'Response.Write("</div></div></div>")


                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")



                '    BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, datatable, hiddens, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)









                '    Response.Write("</div>")
                'Next





                Response.Write("</div>")



                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")







                Response.Write("<div class='row'>")
                Response.Write("<div class='col-md-12'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body'>")

                Response.Write("<ul class='nav nav-tabs rounded-top'>")
                Dim count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id And f.module.module_type_id = 3)

                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        If count = 0 Then
                            Response.Write("<li class='nav-item'><a href='#bottom-divided-tab" & s.id & "' class='nav-link  active ' data-bs-toggle='tab'> <i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#bottom-divided-tab" & s.id & "' class='nav-link   ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        End If
                        count = count + 1
                    End If

                Next
                Response.Write("</ul>")




                Response.Write("<div class='tab-content'>")
                count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id And f.module.module_type_id = 3)
                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                        Dim foreign = New BSAB_Regulat.FormValue(s.database_column, data_id.ToString)
                        hiddens.Add(foreign)
                        If count = 0 Then
                            Response.Write("<div class='tab-pane fade  show active' id='bottom-divided-tab" & s.id & "'>")
                        Else
                            Response.Write("<div class='tab-pane fade ' id='bottom-divided-tab" & s.id & "'>")
                        End If
                        datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, 0)








                        BSAB_Regulat.BuilderHelper.ShowTableMeta(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri & "&tab=bottom-divided-tab" & s.id, Response, datatable, datatable, hiddens, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)




                        Response.Write("</div>")
                        count = count + 1
                    End If
                Next
                Response.Write("</div>")





                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")




                Response.Write("</div>")


                Response.Write("</div>")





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



                Response.Write("<div class='card'>")

                Dim page = m.module_pages.First(Function(f) f.page_type_id = 4)
                Response.Write("<div class='card-header border-purple header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>")
                Response.Write("<p>" & page.module.description & "</p>")
                Response.Write("<div class='header-elements'><div class='list-icons'>")
                ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                'Response.Write(html)
                If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                    Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                End If
                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                End If


                'Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module'> <i class='icon-add ml-2'></i> Add " & m.name & " </button>")
                'Response.Write("<div id='modal_add_module' class='modal modal-blur fade'>")
                'Response.Write("<div class='modal-dialog'>")
                'Response.Write("<div class='modal-content'>")
                'Response.Write("<div class='modal-header'>")
                'Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & m.name & " </h5>")
                'Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                'Response.Write("</div>")
                'Response.Write("<div class='modal-body'>")
                'Response.Write(BSAB_Regulat.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 1), "_add_module", HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Nothing))
                'Response.Write("</div>")
                'Response.Write("<div class='modal-footer'>")
                'Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")

                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                End If

                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                Response.Write("</div></div></div>")




                Response.Write("<div class='card-body'>")

                BSAB_Regulat.BuilderHelper.ShowTable2(m.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, datatable, Nothing, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)


                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")


            End If










        Catch ex As Exception
            Response.Write(ex.Message)
            Response.Write(ex.StackTrace)
        End Try


        db.Database.Connection.Close()

    End Sub


    Public Shared Sub ShowView()
        Dim Request = HttpContext.Current.Request
        Dim Response = HttpContext.Current.Response
        Dim Session = HttpContext.Current.Session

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

            If Not Request.QueryString("id") Is Nothing Then
                isbase = True

                Dim b As Byte() = Convert.FromBase64String(Request.QueryString("id"))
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

            If Not isbase Then

                If Not Request.QueryString("module") Is Nothing Then
                    module_id = CInt(Request.QueryString("module"))
                End If
                If Not Request.QueryString("data") Is Nothing Then
                    data_id = Request.QueryString("data")
                End If
            End If


            m = db.modules.Single(Function(f) f.id = module_id)
            pg = m.module_pages.First(Function(f) f.page_type_id = 4)




            If Not data_id Is Nothing Then
                edit = True
                Dim rows = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                Dim row = rows.Rows(0)

                Response.Write("<div class='row'>")
                Response.Write("<div class='col-md-3'>")
                Response.Write(BSAB_Regulat.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 2), data_id, HttpContext.Current.Request.Url.AbsoluteUri, rows))
                Response.Write("</div>")



                Response.Write("<div class='col-md-9'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body'>")
                Response.Write("<div class='d-lg-flex'>")
                Response.Write("<ul class='nav nav-tabs nav-tabs-vertical flex-column mr-lg-3 wmin-lg-200 mb-lg-0 border-bottom-0'>")

                Dim countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")

                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-" & mp.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-" & mp.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & mp.icon & " mr-2'></i> " & mp.name & "</a></li>")
                        End If
                        countA = countA + 1
                    Next

                End If
                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module1.icon & " mr-2'></i> " & s.name & "</a></li>")
                        End If
                        countA = countA + 1
                    End If
                Next
                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.icon & " mr-2'></i> " & s.name & "</a></li>")
                        End If
                        countA = countA + 1
                    Catch ex As Exception
                        Helper.log("MULTIPLE-DROPDOWN: " & ex.Message)
                    End Try

                Next
                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)

                '    If countA = 0 Then
                '        Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link active' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                '    Else
                '        Response.Write("<li class='nav-item'><a href='#vertical-left-tab-sub2-" & s.id & "' class='nav-link ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                '    End If
                '    countA = countA + 1
                'Next


                Response.Write("</ul>")
                Response.Write("<div class='tab-content flex-lg-fill' style='width: 100%;'>")
                countA = 0


                If m.module_pages.Where(Function(f) f.type = "MODAL-ACTION").Count > 0 Then

                    For Each mp In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                        Dim IsReadOnly = True
                        ''html = html & "<button type='button' class='btn btn-light' data-bs-dismiss='modal'>" & mp.label & "</button>"
                        Dim condition = mp.condition
                        If Not condition Is Nothing And condition <> "" Then
                            'condition = condition.Replace("'", "")
                            If BSAB_Regulat.BuilderHelper.EvaluateSQL(condition, mp.module) Then
                                IsReadOnly = False
                            Else
                                IsReadOnly = True
                            End If
                        Else
                            IsReadOnly = False


                        End If


                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-" & mp.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-" & mp.id & "'>")
                        End If
                        Response.Write(BSAB_Regulat.BuilderHelper.Form(mp, "Action_" & row("id").ToString() & "_" & mp.id, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id & "'"), Nothing, Nothing, IsReadOnly))
                        Response.Write("</div>")

                        countA = countA + 1


                    Next

                End If

                For Each s In m.module_items.Where(Function(f) Not f.foreign_module_id Is Nothing And f.control_types.name = "MODULE")
                    If s.module1.module_type_id = 2 Then
                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>")
                        End If

                        If Not IsDBNull(row(s.database_column)
                                        ) Then

                            If row(s.database_column).ToString <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                Try
                                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                                        IsReadyOnly = False
                                    End If
                                Catch ex As Exception
                                    log("Role Check: " & ex.Message)
                                    log("Role Check: " & ex.StackTrace)
                                End Try





                                Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(s.module1, "id = '" & row(s.database_column).ToString & "'"), Nothing, Nothing, IsReadyOnly))

                            Else
                                Dim h As New List(Of FormValue)
                                h.Add(New FormValue("parent_module", s.module.id))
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


                                Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, h, Nothing))

                            End If
                        Else
                            Dim h As New List(Of FormValue)
                            h.Add(New FormValue("parent_module", s.module.id))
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
                            Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module1.module_pages.First(Function(f) f.page_type_id = 1), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing, h, Nothing))

                        End If




                        Response.Write("</div>")
                        countA = countA + 1
                    End If
                Next

                For Each s In m.module_items.Where(Function(f) f.control_types.name = "MULTIPLE-DROPDOWN")
                    Try
                        If countA = 0 Then
                            Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub-" & s.id & "'>")
                        Else
                            Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub-" & s.id & "'>")
                        End If

                        If Not IsDBNull(row(s.database_column)
                                            ) Then

                            If row(s.database_column) <> "" Then

                                Dim IsReadyOnly = True

                                'If s.module1.module_type_id = 2 Then
                                '    IsReadyOnly = False
                                'End If
                                Try
                                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module.permissions) Then
                                        IsReadyOnly = False
                                    End If
                                Catch ex As Exception
                                    log("Role Check: " & ex.Message)
                                    log("Role Check: " & ex.StackTrace)
                                End Try
                                Dim dt = s.datatable.Split(";")
                                Dim mmid = Helper.GetFieldValue("modules", "id", "database_table", dt(0), m)
                                Dim mm = db.modules.Single(Function(f) f.id = mmid)

                                For Each r In row(s.database_column).ToString.Split(",")




                                    Response.Write(BSAB_Regulat.BuilderHelper.Form(mm.module_pages.First(Function(f) f.page_type_id = 2), "Action_" & row("id").ToString() & "_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(mm, "id = '" & r & "'"), Nothing, Nothing, IsReadyOnly))

                                Next







                            End If

                        End If




                        Response.Write("</div>")
                        countA = countA + 1
                    Catch ex As Exception

                    End Try
                Next



                'For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                '    Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                '    Dim foreign = New BSAB_Regulat.FormValue(s.database_column, data_id.ToString)
                '    hiddens.Add(foreign)
                '    If countA = 0 Then
                '        Response.Write(" <div class='tab-pane fade  show active' id='vertical-left-tab-sub2-" & s.id & "'>")
                '    Else
                '        Response.Write(" <div class='tab-pane fade' id='vertical-left-tab-sub2-" & s.id & "'>")
                '    End If


                '    'Response.Write("<div class='card-header border-purple header-elements-inline'>")

                '    'Response.Write("<a href='Viewer?module=" & m.id & "'> <i class='" & s.module.icon & " ml-2'></i><h5 class='card-title'></h5></a>")

                '    'Response.Write("<div class='header-elements'>")
                '    'Response.Write("<div class='list-icons'>")

                '    'Response.Write(BSAB_Regulat.BuilderHelper.ModalForm(s.module.module_pages.Where(Function(f) f.page_type_id = 1).First, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "Add_" & s.id, "Add_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, s.module.module_pages.Where(Function(f) f.page_type_id = 1).First.name, "icon-plus3", "btn btn-light", Nothing, hiddens, Nothing, True, False, True))

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a><a class='btn btn-sm btn-xs btn-outline-primary' data-action='reload'></a><a class='btn btn-sm btn-xs btn-outline-primary' data-action='remove'></a>")
                '    'Response.Write("</div>")
                '    'Response.Write("</div>")

                '    'Response.Write("</div>")

                '    'BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString & "_Table", HttpContext.Current.Request.Url.AbsoluteUri, Response, BSAB_Regulat.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), BSAB_Regulat.DatabaseHelp.GetAllModuleData(s.module, "WHERE " & s.database_column & " = " & data_id, 0), hiddens, True, False, Nothing, False, False, 0, False, Nothing, "/PostAjax/", False)


                '    Dim count1 = BSAB_Regulat.DatabaseHelp.GetAllModuleDataCount(s.module, "")
                '    datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, count1)




                '    Dim page = s.module.module_pages.First(Function(f) f.page_type_id = 4)
                '    Response.Write("<div class='card-header border-purple header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>")
                '    Response.Write("<p>" & page.module.description & "</p>")
                '    Response.Write("<div class='header-elements'>")
                '    Response.Write("<div class='list-icons'>")


                '    Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module_" & s.id & "'> <i class='icon-add ml-2'></i> Add " & s.module.name & " </button>")
                '    Response.Write("<div id='modal_add_module_" & s.id & "' class='modal modal-blur fade'>")
                '    Response.Write("<div class='modal-dialog'>")
                '    Response.Write("<div class='modal-content'>")
                '    Response.Write("<div class='modal-header'>")
                '    Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & s.module.name & " </h5>")
                '    Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                '    Response.Write("</div>")
                '    Response.Write("<div class='modal-body'>")
                '    Response.Write(BSAB_Regulat.BuilderHelper.Form(s.module.module_pages.First(Function(f) f.page_type_id = 1), "_add_module_" & s.id, HttpContext.Current.Request.Url.AbsoluteUri, Nothing))
                '    Response.Write("</div>")
                '    Response.Write("<div class='modal-footer'>")
                '    Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                '    'If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                '    '    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                '    'End If

                '    'Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                '    'Response.Write("</div></div></div>")


                '    Response.Write("</div>")
                '    Response.Write("</div>")
                '    Response.Write("</div>")



                '    BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, datatable, hiddens, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)









                '    Response.Write("</div>")
                'Next





                Response.Write("</div>")



                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")







                Response.Write("<div class='row'>")
                Response.Write("<div class='col-md-12'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body'>")

                Response.Write("<ul class='nav nav-tabs rounded-top'>")
                Dim count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)

                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        If count = 0 Then
                            Response.Write("<li class='nav-item'><a href='#bottom-divided-tab" & s.id & "' class='nav-link  active ' data-bs-toggle='tab'> <i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a href='#bottom-divided-tab" & s.id & "' class='nav-link   ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        End If
                        count = count + 1
                    End If

                Next
                Response.Write("</ul>")




                Response.Write("<div class='tab-content'>")
                count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                        Dim foreign = New BSAB_Regulat.FormValue(s.database_column, data_id.ToString)
                        hiddens.Add(foreign)
                        If count = 0 Then
                            Response.Write("<div class='tab-pane fade  show active' id='bottom-divided-tab" & s.id & "'>")
                        Else
                            Response.Write("<div class='tab-pane fade ' id='bottom-divided-tab" & s.id & "'>")
                        End If
                        datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = " & data_id, 0, 0)








                        BSAB_Regulat.BuilderHelper.ShowTable2(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, datatable, hiddens, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)




                        Response.Write("</div>")
                        count = count + 1
                    End If
                Next
                Response.Write("</div>")





                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")




                Response.Write("</div>")


                Response.Write("</div>")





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



                Response.Write("<div class='card'>")

                Dim page = m.module_pages.First(Function(f) f.page_type_id = 4)
                Response.Write("<div class='card-header border-purple header-elements-inline'><h6><i class='fa " & page.module.icon & "'></i> " & page.module.name & "</h6>")
                Response.Write("<p>" & page.module.description & "</p>")
                Response.Write("<div class='header-elements'><div class='list-icons'>")
                ''Controls.ImportModal(page.module, page.id.ToString, html, return_url)
                ''Controls.FilterModal(page.module, page.id.ToString, html, return_url, filter)
                'Response.Write(html)
                If Not HttpContext.Current.Session(page.module.id & "SearchWhere") Is Nothing And HttpContext.Current.Session(page.module.id & "SearchWhere") <> "" Then
                    Response.Write("<a  href='Action?action=reset-filter&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-danger btn-xs' ><i class='icon-filter3 '></i> Clear Filter</a>")



                End If
                If Not page.module.data_source Is Nothing And page.module.data_source <> "" Then
                    Response.Write("<a target='' href='Action?action=load-data&module_id=" & page.module.id & "&return_url=" & HttpContext.Current.Request.Url.AbsoluteUri & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-sync'></i></a>")
                End If


                'Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module'> <i class='icon-add ml-2'></i> Add " & m.name & " </button>")
                'Response.Write("<div id='modal_add_module' class='modal modal-blur fade'>")
                'Response.Write("<div class='modal-dialog'>")
                'Response.Write("<div class='modal-content'>")
                'Response.Write("<div class='modal-header'>")
                'Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Add " & m.name & " </h5>")
                'Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                'Response.Write("</div>")
                'Response.Write("<div class='modal-body'>")
                'Response.Write(BSAB_Regulat.BuilderHelper.Form(m.module_pages.First(Function(f) f.page_type_id = 1), "_add_module", HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Nothing))
                'Response.Write("</div>")
                'Response.Write("<div class='modal-footer'>")
                'Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i> Close</button>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")
                'Response.Write("</div>")

                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
                If BSAB_Regulat.Helper.IsInRole("1", Session("CURRENT_USER_ROLES")) Then
                    Response.Write("<a target='_blank' href='ModuleBuilder?id=" & page.module.id & "' class='btn btn-sm btn-xs btn-outline-primary' ><i class='icon-cogs'></i></a>")
                End If

                Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='fullscreen'></a>")
                Response.Write("</div></div></div>")




                Response.Write("<div class='card-body'>")

                BSAB_Regulat.BuilderHelper.ShowTable2(m.module_pages.First(Function(f) f.page_type_id = 4), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri.Substring(0, HttpContext.Current.Request.Url.AbsoluteUri.LastIndexOf("?")) & "?id=[id]", Response, datatable, datatable, Nothing, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)


                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")


            End If










        Catch ex As Exception
            Response.Write(ex.Message)
            Response.Write(ex.StackTrace)
        End Try


        db.Database.Connection.Close()

    End Sub


    Public Shared Sub ShowRelatedTableView(ByVal m As [module], ByVal id As String, ByVal db As BSABEntities)
        Dim Request = HttpContext.Current.Request
        Dim Response = HttpContext.Current.Response
        Dim Session = HttpContext.Current.Session
        Dim module_id As Integer = m.id
        Dim data_id As String = id
        Dim edit As Boolean
        Dim datatable As DataTable
        Dim pg As module_pages
        Dim total As Integer = 0







        Try
            Dim isbase = False



            If Not data_id Is Nothing Then
                edit = True
                Dim rows = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(m, "id = '" & data_id.ToUpper & "'")
                Dim row = rows.Rows(0)


                Response.Write("<div class='row'>")
                Response.Write("<div class='col-md-12'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body'>")

                Response.Write("<ul class='nav nav-tabs rounded-top'>")
                Dim count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)

                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        If count = 0 Then
                            Response.Write("<li class='nav-item'><a id='bottom-divided-tab" & s.id & "-link' href='#bottom-divided-tab" & s.id & "' class='nav-link  active ' data-bs-toggle='tab'> <i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        Else
                            Response.Write("<li class='nav-item'><a id='bottom-divided-tab" & s.id & "-link' href='#bottom-divided-tab" & s.id & "' class='nav-link   ' data-bs-toggle='tab'><i class='" & s.module.icon & " mr-2'></i> " & s.module.name & "</a></li>")
                        End If
                        count = count + 1
                    End If

                Next
                Response.Write("</ul>")




                Response.Write("<div class='tab-content'>")
                count = 0
                For Each s In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                    If Helper.IsInRole(Session("CURRENT_USER_ROLES"), s.module1.permissions) Then
                        Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                        Dim foreign = New BSAB_Regulat.FormValue(s.database_column, data_id.ToString)
                        hiddens.Add(foreign)
                        If count = 0 Then
                            Response.Write("<div class='tab-pane fade  show active' id='bottom-divided-tab" & s.id & "'>")
                        Else
                            Response.Write("<div class='tab-pane fade ' id='bottom-divided-tab" & s.id & "'>")
                        End If
                        datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(s.module, s.database_column & " = '" & data_id & "'", 0, 0)






                        Try
                            Dim h As New List(Of FormValue)
                            h.Add(New FormValue(s.database_column, data_id))
                            'BSAB_Regulat.BuilderHelper.EditTableForm(s.module.module_pages.First(Function(f) f.page_type_id = 5), s.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, h)

                            BSAB_Regulat.BuilderHelper.ShowTableForm(s.module.module_pages.First(Function(f) f.page_type_id = 4), s.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri & "&tab=bottom-divided-tab" & s.id & "-link", Response, datatable, datatable, h, True, True, Nothing, False, False, total, False, Nothing, "/PostAjax/", True)

                        Catch ex As Exception
                            Response.Write(ex.Message)
                            Response.Write(ex.StackTrace)
                        End Try




                        Response.Write("</div>")
                        count = count + 1
                    End If
                Next
                Response.Write("</div>")





                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")

            End If










        Catch ex As Exception
            Response.Write(ex.Message)
            Response.Write(ex.StackTrace)
        End Try



    End Sub



    Public Shared Sub ShowDefault()
        Dim Request = HttpContext.Current.Request
        Dim Response = HttpContext.Current.Response
        Dim Session = HttpContext.Current.Session

        Dim db As New BSABEntities

        Response.Write("<div class='content'>")
        Response.Write("<ul class='nav nav-tabs'>")

        Dim active = True

        For Each sc In db.system_components
            If active Then
                Response.Write("<li Class='nav-item'><a href='#basic-" & sc.code & "' class='nav-link active' data-bs-toggle='tab'>" & sc.name & "</a></li>")
            Else
                Response.Write("<li Class='nav-item'><a href='#basic-" & sc.code & "' class='nav-link ' data-bs-toggle='tab'>" & sc.name & "</a></li>")
            End If
            active = False

        Next




        Response.Write("")
        Response.Write("</ul>")




        Response.Write("<div class='tab-content' style='height: 50vh;'>")
        active = True

        For Each sc In db.system_components
            If active Then
                Response.Write("<div Class='tab-pane fade show active ' id='basic-" & sc.code & "'>")
            Else
                Response.Write("<div Class='tab-pane fade  ' id='basic-" & sc.code & "'>")
            End If
            Response.Write("<div class='row'>")
            For Each m In db.modules.Where(Function(f) f.system_component = sc.id And f.module_type_id = 2)
                Response.Write("<div class='col-md-3' style='height: 250px;'>")
                Response.Write("<div class='card'>")
                Response.Write("<div class='card-body text-center'>")
                Response.Write("<div class='media-body text-right'>")
                Response.Write("<h3 class='font-weight-semibold mb-0'> " & BSAB_Regulat.DatabaseHelp.GetQueryValue("Select COUNT(*) As 'fieldValue' FROM " & m.database_table & " WHERE is_deleted = 0", "fieldValue", Nothing) & "</h3>")
                Response.Write("<span class='text-uppercase font-size-sm text-muted'>Records</span>")
                Response.Write("</div>")
                Response.Write("<i class='" & m.icon & " icon-2x text-success border-success border-3 rounded-pill p-3 mb-3 mt-1'></i>")
                Response.Write("<h5 class='card-title'>" & m.name & "</h5>")
                Response.Write("<a href='#' class='btn btn-success' data-bs-toggle='modal' data-bs-target='#create-" & sc.id & "-" & m.id & "'><i class='icon-add'></i> Create</a> ")
                Response.Write("<a href='Viewer.aspx?module=" & m.id & "' class='btn btn-success'><i class='icon-list2'></i> Show</a> ")
                Response.Write("</div>")
                Response.Write("</div>")



                Response.Write("<div id='create-" & sc.id & "-" & m.id & "' class='modal modal-blur fade'>")
                Response.Write("<div class='modal-dialog'>")
                Response.Write("<div class='modal-content'>")
                Response.Write(" <div class='modal-header'>")
                Response.Write("<h5 class='modal-title'><i class='" & m.icon & " mr-2'></i>&nbsp;Craete: <%=m.name %> Record</h5>")
                Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
                Response.Write("</div>")
                Response.Write("<div class='modal-body'>")
                Response.Write(BSAB_Regulat.BuilderHelper.Form(m.module_pages.Where(Function(f) f.page_types.id = 1).First, "add_" & m.id, HttpContext.Current.Request.Url.AbsoluteUri.Replace("Default", "Viewer") & "?id=[id]", Nothing, Nothing, Nothing, False, Nothing, Nothing, False, True))
                Response.Write("</div>")
                Response.Write("<div class='modal-footer'>")
                Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("</div>")
                Response.Write("")
                Response.Write("")
                Response.Write("")
                Response.Write("")
                Response.Write("")
            Next

            Response.Write("</div>")
            Response.Write("</div>")
            active = False
        Next

        Response.Write("</div>")





        Response.Write("</div>")






        Response.Write("")




        Response.Write("")


    End Sub



    Public Shared Sub ShowBuilder()
        Dim Request = HttpContext.Current.Request
        Dim Response = HttpContext.Current.Response
        Dim Session = HttpContext.Current.Session

        Dim db As New BSABEntities
        Dim m As [module]
        Dim builder As [module]
        Dim builder_item As [module]
        Dim add As module_pages
        Dim edit_page As module_pages
        Dim edit_module_page As module_pages
        Dim edit As Boolean
        Dim id As Integer

        edit = False
        builder = db.modules.Single(Function(f) f.id = 1)


        Try
            If Not Request.QueryString("id") Is Nothing Then
                Try
                    id = CInt(Request.QueryString("id"))
                    m = db.modules.Single(Function(f) f.id = id)
                    edit = True
                Catch ex As Exception

                End Try

            End If

        Catch ex As Exception

        End Try

        Response.Write("<div class='card'>")
        Response.Write("<div class='card-header border-purple header-elements-inline'>")
        Response.Write("<h5 class='card-title'>Modules</h5>")
        Response.Write("<div class='header-elements'>")
        Response.Write("<div class='list-icons'>")


        If edit Then
            Response.Write("<input type='hidden' name='module_id' value='" & m.id.ToString & "' />")
            Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_item'>Add Item <i class='icon-add ml-2'></i></button>
                    ")
        Else
            Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_add_module'>Add Module <i class='icon-add ml-2'></i></button>
                    ")
        End If

        Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='collapse'></a>")
        Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='reload'></a>")
        Response.Write("<a class='btn btn-sm btn-xs btn-outline-primary' data-action='remove'></a>")

        Response.Write("</div>")
        Response.Write("</div>")
        Response.Write("</div>")
        Response.Write("</div>")

        Response.Write("<div class='card-body'>")

        If edit Then


            Response.Write("<div class='row'>")
            Response.Write("<div class='col-xl-6'>")
            Response.Write("<div class='card'>")


            Response.Write(BSAB_Regulat.BuilderHelper.Form(builder.module_pages.First(Function(f) f.page_type_id = 2), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleData(builder, m.id.ToString())))


            Response.Write("</div")
            Response.Write("</div")
            Response.Write("<div class='col-xl-6'>")

            Response.Write("<div class='card'>")

            Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_copy_module_items'><i class='icon-copy ml-2'></i> Copy Module Schema</button>")
            Response.Write("<button type='button' class='btn btn-light' data-bs-toggle='modal' data-bs-target='#modal_update_module_items'><i class='icon-copy ml-2'></i> Update Module Schema</button>")


            Response.Write("<div id='modal_copy_module_items' class='modal modal-blur fade'>")
            Response.Write("<div class='modal-dialog'>")
            Response.Write("<div class='modal-content'>")
            Response.Write("<div class='modal-header'>")
            Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Copy Module Schema</h5>")
            Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
            Response.Write("</div")
            Response.Write("</div")


            Response.Write("<div class='modal-body'>")
            Response.Write("<div class='form-group'>")
            Response.Write("<select class='form-control' id='module'>")
            Response.Write("<option> -- Select Module to Copy From -- </option>")
            For Each i In db.modules.Where(Function(f) f.module_types.module_type_name = "Functional Module" And f.is_active And Not f.is_deleted).OrderBy(Function(f) f.name)

                Response.Write("<option value ='" & i.id & "'>" & i.name & "</option>")

            Next
            Response.Write("</select>")
            Response.Write("</div>")
            Response.Write("</div>")
            Response.Write("<div class='modal-footer'>")
            Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button>")
            Response.Write("<button onclick='copyModuleSchema();' class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Copy Module Schema</button>")
            Response.Write("</div>")


            Response.Write("</div")
            Response.Write("</div")
            Response.Write("</div")

            ''Modal
            Response.Write("<div id='modal_update_module_items' class='modal modal-blur fade'>")
            Response.Write("<div class='modal-dialog'>")
            Response.Write("<div class='modal-content'>")
            Response.Write("<div class='modal-header'>")
            Response.Write("<h5 class='modal-title'><i class='icon-menu7 mr-2'></i>&nbsp;Updae Module Schema</h5>")
            Response.Write("<button type='button' class='close' data-bs-dismiss='modal'>&times;</button>")
            Response.Write("</div")
            Response.Write("</div")


            Response.Write("<div class='modal-body'>")
            Response.Write("<div class='form-group'>")
            Response.Write("<select class='form-control' id='module2'>")
            Response.Write("<option> -- Select Module to Update From -- </option>")
            For Each i In db.modules.Where(Function(f) f.module_types.module_type_name = "Functional Module" And f.is_active And Not f.is_deleted).OrderBy(Function(f) f.name)

                Response.Write("<option value ='" & i.id & "'>" & i.name & "</option>")

            Next
            Response.Write("</select>")
            Response.Write("</div>")
            Response.Write("</div>")
            Response.Write("<div class='modal-footer'>")
            Response.Write("<button class='btn btn-link' data-bs-dismiss='modal'><i class='icon-cross2 font-size-base mr-1'></i>Close</button>")
            Response.Write("<button onclick='UpdateModuleSchema();' class='btn '><i class='icon-checkmark3 font-size-base mr-1'></i>Update Module Schema</button>")
            Response.Write("</div>")


            Response.Write("</div")
            Response.Write("</div")
            Response.Write("</div")



            Response.Write("</div")



            Response.Write("</div")
            Response.Write("</div")
        End If


        Response.Write("")
        Response.Write("</div>")


    End Sub


    Public Shared Function ParseReportQuery(ByVal datatable As DataTable, ByVal report As module_pages, ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As String

        If Not query Is Nothing And query <> "" Then
            If Session.ContainsKey("filter_page_" & report.id) Then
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

                        If f.Key = "filter_page_" & report.id & "_" & c.ColumnName Then
                            If f.Value.ToString <> "" Then
                                query = query & " AND " & c.ColumnName & " = '" & f.Value & "' "
                            End If

                        End If

                        If f.Key = "filter_page_" & report.id & "_" & c.ColumnName & "_to" Then
                            If Session("filter_page_" & report.id & "_" & c.ColumnName & "_to").ToString <> "" And Session("filter_page_" & report.id & "_" & c.ColumnName & "_from").ToString <> "" Then
                                query = query & " AND ( " & c.ColumnName & " BETWEEN '" & Session("filter_page_" & report.id & "_" & c.ColumnName & "_from").ToString & "' AND '" & Session("filter_page_" & report.id & "_" & c.ColumnName & "_to").ToString & "' ) "
                            End If

                        End If




                        If f.Key = "filter_page_" & report.id & "_" & c.ColumnName & "[]" Then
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
                'query = query.Replace("[module_id]", m.id)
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
                Response = Response & ("<a href='/Action/Index?actionName=clear-filter&data=" & report.id & "&return_url=" & return_url & "'  type='button' class='btn btn-sm btn-danger'> Clear Filter</a> ")
            End If

            'If IsAdmin(db) Then
            '    Response = Response & ("<button data-toggle='modal' data-target='#about_report_" & report.id & "' role='button' aria-expanded='false' aria-controls='collapseExample' type='button' class='btn btn-sm btn-primary'> SQL</button> ")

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
                '    Response = Response & ("<button type='button' class='btn btn-primary' data-toggle='modal' data-target='#show_record_" & report.id & "_" & count & "'> <i class='icon-eye2  ml-2'></i></button>")

                '    Response = Response & ("<div id='show_record_" & report.id & "_" & count & "' class='modal fade' tabindex='-1'>")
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
