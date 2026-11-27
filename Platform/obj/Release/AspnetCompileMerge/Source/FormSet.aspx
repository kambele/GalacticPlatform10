<%@ Page Title="" Language="vb" AutoEventWireup="false" CodeBehind="FormSet.aspx.vb" Inherits="BSAB_Regulat.FormSetPage" %>

<%
    Dim status As String = ""
    Dim countTotal As Integer = 0
    Dim countValid As Integer = 0




    For Each fff In fm.form_modules.Split(",")
        Dim pid = CInt(fff)
        Dim page = db.module_pages.Single(Function(f) f.id = pid)

        Try
            formData = db.form_submission_data.Single(Function(f) f.submission_version = formSubmissionVersion.id)
            Dim fData = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(page.module, "id = " & formData.data)
            Dim fRows = fData.Rows
            Dim fRow = fRows(0)
            For Each i In page.module_page_items.Where(Function(f) f.is_show)

                If i.is_required Then
                    If Not IsDBNull(fRow(i.module_items.database_column)) Then
                        If i.module_items.data_types.name = "Decimal" Or i.module_items.data_types.name = "Integer" Or i.module_items.data_types.name = "Big Integer" Then
                            If fRow(i.module_items.database_column) > 0 Then
                                countValid = countValid + 1
                            End If
                        ElseIf i.module_items.data_types.name = "Boolean" Then
                            If Not IsDBNull(fRow(i.module_items.database_column)) Then
                                countValid = countValid + 1
                            End If
                        Else

                            If fRow(i.module_items.database_column) <> "" Then
                                countValid = countValid + 1
                            End If
                        End If

                    End If
                Else
                    countValid = countValid + 1
                End If

                countTotal = countTotal + 1
            Next

        Catch ex As Exception
            'Response.Write(ex.StackTrace)
        End Try


    Next
    If countTotal = countValid Then
        status = "border-left-success-400"
    End If

    If countTotal > 0 And countValid <> countTotal Then
        status = "border-left-primary-400"
    End If

    If countTotal > 0 And countValid = 0 Then
        status = "border-left-light-400"
    End If



%>




<div class="card">
    <div class="card-header header-elements-inline  border-left-3 <%=status %> rounded-left-0">
        <h6 class="card-title">
            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-group<%=fm.id %>"><%=fm.name %></a>

        </h6>
        <div class="header-elements">
            <div class="list-icons">
                <%
                    If fm.is_repeatable Then
                %>
                <form action="Action" method="post" onsubmit='event.preventDefault(); return createRepeatableRecord(this, "form-body-<%fm.id.ToString %>");'>
                    <input type="hidden" name="page" value="create-repeatable" />
                    <input type="hidden" name="formID" value="<%=fm.id.ToString %>" />
                    <input type="hidden" name="submissionVersionID" value="<%=formSubmissionVersion.id.ToString %>" />
                    <button type="submit" class="btn btn-primary float-end">
                        <i class="icon-plus"></i>New Record
                    </button>
                </form>

                <%
                    End If
                %>
            </div>
        </div>
    </div>

    <div class="card-group-control card-group-control-right" id="accordion-control-right-inner">

        <div id="accordion-control-right-group<%=fm.id %>" class="  " data-parent="#accordion-control-right">

            <div class="card-body">

                <%

                    For Each fff In fm.form_modules.Split(",")
                        Dim pid = CInt(fff)
                        Dim page = db.module_pages.Single(Function(f) f.id = pid)


                        If fm.is_repeatable Then
                            Dim repeatData = db.form_submission_data.Where(Function(f) f.form = fm.id And f.form_module_page = page.id And f.submission_version = formSubmissionVersion.id And f.is_deleted = False)

                            For Each rd In repeatData

                                Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(page.module, "id = " & rd.data)
                                Dim r = data.Rows(0)
                %>
                <%

                %>

                <div class="card">
                    <div class="card-header header-elements-inline  border-left-3 <%=status %> rounded-left-0">
                        <h6 class="card-title">
                            <%
                                Dim title = r(page.module.alias)
                                If IsDBNull(title) Then
                                    title = "No Data"
                                End If
                            %>
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-group<%=fm.id %>-<%=r("id").ToString %>"><%=title %></a>

                        </h6>
                        <div class="header-elements">
                            <div class="list-icons">
                                <%
                                    If fm.is_repeatable Then
                                %>
                                <form action="Action" method="post" onsubmit='event.preventDefault(); return clearRepeatableRecord(this,"<%=title %>");'>
                                    <input type="hidden" name="page" value="clear-repeatable" />
                                    <input type="hidden" name="submissionDataID" value="<%=rd.id.ToString %>" />
                                    <button data-popup="tooltip" data-placement="top" data-original-title="Clear " type="submit" class="btn btn-sdanger float-end">
                                        <i class="icon-eraser2  ml-2"></i>
                                    </button>
                                </form>
                                <form action="Action" method="post" onsubmit='event.preventDefault(); return deleteRepeatableRecord(this);'>
                                    <input type="hidden" name="page" value="delete-repeatable" />
                                    <input type="hidden" name="submissionDataID" value="<%=rd.id.ToString %>" />
                                    <button data-popup="tooltip" data-placement="top" data-original-title="Delete " type="submit" class="btn btn-sdanger float-end">
                                        <i class="icon-bin ml-2"></i>
                                    </button>
                                </form>

                                <%
                                    End If
                                %>
                            </div>
                        </div>
                    </div>



                    <div id="accordion-control-right-group<%=fm.id %>-<%=r("id").ToString %>" class="collapse  " data-parent="#accordion-control-right-inner">

                        <div class="card-body">

                            <% If page.page_types.name = "Edit" Then
                            %>
                            <%= BSAB_Regulat.BuilderHelper.FormFormRepeat(page, "Form" & fm.id.ToString & "-" & page.id & "-" & r("id").ToString, HttpContext.Current.Request.Url.AbsoluteUri, data.Rows(0), Nothing, Nothing, IsReadOnly) %>
                            <%
                                End If


                            %>



                            <%     If page.page_types.name = "Edit Table" Then
                                    Try
                                        Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                                        'Dim ffield = page.module.module_items.Single(Function(f) f.foreign_module_id = fm.module)
                                        Dim fffied As String = ""
                                        For Each ffield In page.module.module_items
                                            If ffield.foreign_module_id = mainModule.id Then
                                                hiddens.Add(New BSAB_Regulat.FormValue(ffield.database_column, formData.data))
                                                fffied = ffield.database_column
                                            End If
                                        Next



                                        Dim datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(page.module, fffied & " = '" & formData.data & "'", 0, 0)
                            %>
                            <% BSAB_Regulat.BuilderHelper.EditTableForm(page, "Edit_" & fm.id.ToString & "-" & page.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, hiddens) %>

                            <%
                                    Catch ex As Exception
                                        Response.Write(formType.name & "<br/>")
                                        Response.Write(fm.name & "<br/>")
                                        Response.Write(page.name & "<br/>")
                                        Response.Write(ex.StackTrace & "<br/>")
                                    End Try


                                End If

                            %>
                        </div>
                    </div>
                </div>




                <%
                    Next

                %>
                <div class="card" style="display: none;" id="form-body-<%fm.id.ToString %>-container">
                    <div class="card-header header-elements-inline  border-left-3 <%=status %> rounded-left-0">
                        <h6 class="card-title">
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-groupadd">New Record</a>

                        </h6>
                        <div class="header-elements">
                        </div>
                    </div>



                    <div id="accordion-control-right-groupadd" class="collapse show " data-parent="#accordion-control-right-inner">

                        <div class="card-body" id="form-body-<%fm.id.ToString %>">
                        </div>
                    </div>
                </div>

                <%
                    Else

                        If page.page_types.name = "Edit" Then



                            Try
                                formData = db.form_submission_data.Single(Function(f) f.form = formType.id And f.form_module_page = page.id And f.submission_version = formSubmissionVersion.id)





                                Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(page.module, "id = " & formData.data)
                %>
                <%= BSAB_Regulat.BuilderHelper.FormForm(page, "Form" & fm.id.ToString & "-" & page.id, HttpContext.Current.Request.Url.AbsoluteUri, data.Rows(0), Nothing, Nothing, IsReadOnly) %>
                <%
                        Catch ex As Exception

                            Response.Write(formType.name & "<br/>")
                            Response.Write(fm.name & "<br/>")
                            Response.Write(page.name & "<br/>")
                            Response.Write("Form Data:  " & formData.data.ToString & "<br/>")
                            Response.Write("Form Version:  " & formSubmissionVersion.id.ToString & "<br/>")
                            Response.Write(ex.StackTrace & "<br/>")

                        End Try

                    End If



                %>
                <%
                    If page.page_types.name = "Edit Table" Then
                        Try

                            formData = db.form_submission_data.Where(Function(f) f.submission_version = formSubmissionVersion.id And f.is_deleted = False).OrderBy(Function(f) f.id).First


                            Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                            'Dim ffield = page.module.module_items.Single(Function(f) f.foreign_module_id = fm.module)
                            Dim fffied As String = ""
                            For Each ffield In page.module.module_items
                                If ffield.foreign_module_id = mainModule.id Then
                                    hiddens.Add(New BSAB_Regulat.FormValue(ffield.database_column, formData.data))
                                    fffied = ffield.database_column
                                End If
                            Next



                            Dim datatable = BSAB_Regulat.DatabaseHelp.GetModuleDataViewer(page.module, fffied & " = '" & formData.data & "'", 0, 0)
                %>
                <% BSAB_Regulat.BuilderHelper.EditTableForm(page, "Edit_" & fm.id.ToString & "-" & page.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, Response, datatable, hiddens, Nothing, db) %>

                <%
                        Catch ex As Exception
                            Response.Write(formType.name & "<br/>")
                            Response.Write(fm.name & "<br/>")
                            Response.Write(page.name & "<br/>")
                            Response.Write("Data:" & formSubmission.id.ToString & "<br/>")
                            Response.Write(ex.StackTrace & "<br/>")
                        End Try


                    End If
                %>

                <%



                        End If




                    Next
                %>
            </div>
        </div>
    </div>

</div>

<%

%>