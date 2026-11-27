<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="FormView.aspx.vb" Inherits="BSAB_Regulat.FormViewPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <% If Not formSubmission Is Nothing Then
                formStatus = db.form_status.Single(Function(f) f.id = formSubmissionVersion.status)
        %>
        <div class="col-12">
            <div class="card">
                <div class="card-header header-elements-inline">
                    <h5 class="card-title"><%=formSubmission.name %>
                    </h5>
                    <div class="header-elements">
                        <div class="list-icons">
                            <%
                                If Not statusMessage Is Nothing Then
                            %>
                            <button onclick="return Swal.fire('<%=statusMessage %>');" class="btn <%=formStatus.style %>">
                                <%=formStatus.form_status_name %>
                            </button>
                            <%
                                Else
                                    If Not formStatus Is Nothing Then
                            %>
                            <span><%=formStatus.form_status_name %></span>
                            <%
                                    End If

                                End If

                            %>
                        </div>
                    </div>
                </div>
                <div class="card-footer d-sm-flex justify-content-sm-between align-items-sm-center border-left-3 border-left-<%=formStatus.style.Replace("btn-flat-", "").Replace("btn-", "") %>-400">
                    <div class="col-md-3 align-items-sm-left">
                        <p>
                            <span>Form Type: <span class="font-weight-semibold"><%= formType.name %></span></span>
                        </p>
                        <p>
                            <span>Form Reference: <span class="font-weight-semibold"><%= formSubmission.reference %></span></span>
                        </p>
                    </div>
                    <div class="col-md-3 align-items-sm-right">
                        <p>
                            <span>Created For: <span class="font-weight-semibold"><%= entity.entity_name %></span></span>
                        </p>
                        <p>
                            <span>Industry: <span class="font-weight-semibold"><%= entityGroup.entity_group_name %></span></span>
                        </p>
                    </div>
                    <div class="col-md-3 align-items-sm-left">
                        <p>
                            <span>Form Date: <span class="font-weight-semibold"><%= formSubmission.reporting_date.Value.ToString("dd MMM yyyy") %></span></span>
                        </p>
                        <p>
                            <span>Due Date: <span class="font-weight-semibold"><%= formSubmission.due_date.Value.ToString("dd MMM yyyy") %></span></span>
                        </p>
                    </div>
                    <div class="col-md-3 align-items-sm-right">
                        <p>
                            <span>Created By: <span class="font-weight-semibold"><%= creator.first_name %> <%= creator.last_name %></span></span>
                        </p>
                        <p>
                            <span>Version: <span class="font-weight-semibold"><%= formSubmissionVersion.version_name %></span></span>
                        </p>
                    </div>

                </div>
                <div class="card-body">
                    <p>This form was created on <%=formSubmission.created_on.Value.ToString("dddd") %>, <%=formSubmission.created_on.Value.ToString("dd MMM yyyy") %> at <%=formSubmission.created_on.Value.ToString("hh:mm") %></p>

                </div>


            </div>
            <div class="card-group-control card-group-control-right" id="accordion-control-right">

                <%

                    If formType.type = 1 Then
                        For Each ff In formType.form_modules.Split(",")
                %>
                <div class="card">
                    <div class="card-header">
                        <h6 class="card-title">
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-group1">Accordion Item #1</a>
                        </h6>
                    </div>

                    <div id="accordion-control-right-group1" class="collapse show" data-parent="#accordion-control-right">
                        <div class="card-body">
                            Anim pariatur cliche reprehenderit, enim eiusmod high life accusamus terry richardson ad squid. 3 wolf moon officia aute, non cupidatat skateboard dolor brunch.
                        </div>
                    </div>
                </div>

                <%
                        Next
                    Else
                        For Each ff In formType.forms.Split(",")
                            Dim fmi = Guid.Parse(ff)
                            Dim fm = db.forms.Single(Function(f) f.id = fmi)

                            Dim status As String = ""
                            Dim countTotal As Integer = 0
                            Dim countValid As Integer = 0
                            For Each fff In fm.form_modules.Split(",")
                                Dim pid = CInt(fff)
                                Dim page = db.module_pages.Single(Function(f) f.id = pid)

                                If page.page_types.name = "Edit" Then
                                    Try
                                        formData = db.form_submission_data.Single(Function(f) f.form = formType.id And f.form_module_page = page.id And f.submission_version = formSubmissionVersion.id)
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
                                        Response.Write(ex.StackTrace)
                                    End Try
                                End If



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

                        <div id="accordion-control-right-group<%=fm.id %>" class="collapse  " data-parent="#accordion-control-right">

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
                                            <%= BSAB_Regulat.BuilderHelper.FormFormRepeat(page, "Form" & fm.id.ToString & "-" & page.id & "-" & r("id").ToString, HttpContext.Current.Request.Url.AbsoluteUri, data.Rows(0), Nothing, Nothing, IsReadOnly) %>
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

                                %>
                                <%
                                    formData = db.form_submission_data.Single(Function(f) f.form = formType.id And f.form_module_page = page.id And f.submission_version = formSubmissionVersion.id)
                                    Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(page.module, "id = " & formData.data)
                                %>
                                <%= BSAB_Regulat.BuilderHelper.FormForm(page, "Form" & fm.id.ToString & "-" & page.id, HttpContext.Current.Request.Url.AbsoluteUri, data.Rows(0), Nothing, Nothing, IsReadOnly) %>

                                <%

                                    End If

                                    If page.page_types.name = "Edit Table" Then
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
                                        End If



                                    Next
                                %>
                            </div>
                        </div>
                    </div>

                </div>

                <%
                        Next
                    End If


                %>
            </div>

            <%

                BSAB_Regulat.BuilderHelper.ShowRelatedTableView(mainModule, mainModuleDataID, db)
            %>
            <div class="card">






                <div class="card-body">
                    <ul class="nav nav-tabs nav-tabs-highlight">
                        <li class="nav-item"><a href="#left-icon-tab1" class="nav-link active" data-toggle="tab"><i class="icon-comment-discussion mr-2"></i>Comments</a></li>
                        <li class="nav-item"><a href="#left-icon-tab2" class="nav-link " data-toggle="tab"><i class="icon-list2 mr-2"></i>Log</a></li>
                        <li class="nav-item"><a href="#left-icon-tab3" class="nav-link " data-toggle="tab"><i class="icon-menu7 mr-2"></i>Workflow</a></li>
                        <li class="nav-item"><a href="#left-icon-tab4" class="nav-link" data-toggle="tab"><i class="icon-mention mr-2"></i>Approval</a></li>

                    </ul>

                    <div class="tab-content">
                        <div class="tab-pane fade show active" id="left-icon-tab1">
                            <ul class="media-list">
                                <li class="media">
                                    <div class="mr-3">
                                        <a href="#" class="btn bg-transparent border-primary text-primary rounded-pill border-2 btn-icon">
                                            <i class="icon-spinner11"></i>
                                        </a>
                                    </div>

                                    <div class="media-body">
                                        <a href="#">David Linner</a> requested refund for a double card charge
												<div class="text-muted font-size-sm">12 minutes ago</div>
                                    </div>
                                </li>

                                <li class="media">
                                    <div class="mr-3">
                                        <a href="#" class="btn bg-transparent border-danger text-danger rounded-pill border-2 btn-icon">
                                            <i class="icon-infinite"></i>
                                        </a>
                                    </div>

                                    <div class="media-body">
                                        User <a href="#">Christopher Wallace</a> is awaiting for staff reply
												<div class="text-muted font-size-sm">16 minutes ago</div>
                                    </div>
                                </li>

                                <li class="media">
                                    <div class="mr-3">
                                        <a href="#" class="btn bg-transparent border-secondary text-secondary rounded-pill border-2 btn-icon">
                                            <i class="icon-cash3"></i>
                                        </a>
                                    </div>

                                    <div class="media-body">
                                        All sellers have received monthly payouts
												<div class="text-muted font-size-sm">4 hours ago</div>
                                    </div>
                                </li>

                                <li class="media">
                                    <div class="mr-3">
                                        <a href="#" class="btn bg-transparent border-success text-success rounded-pill border-2 btn-icon">
                                            <i class="icon-checkmark3"></i>
                                        </a>
                                    </div>

                                    <div class="media-body">
                                        Ticket #43683 has been closed by <a href="#">Victoria Wilson</a>
                                        <div class="text-muted font-size-sm">Apr 28, 21:39</div>
                                    </div>
                                </li>

                                <li class="media">
                                    <div class="mr-3">
                                        <a href="#" class="btn bg-transparent border-indigo text-indigo rounded-pill border-2 btn-icon">
                                            <i class="icon-comment"></i>
                                        </a>
                                    </div>

                                    <div class="media-body">
                                        <a href="#">Beatrix Diaz</a> left a new feedback for Camo backpack
												<div class="text-muted font-size-sm">Mar 30, 05:46</div>
                                    </div>
                                </li>
                            </ul>
                        </div>

                        <div class="tab-pane fade" id="left-icon-tab2">
                            Food truck fixie locavore, accusamus mcsweeney's marfa nulla single-origin coffee squid laeggin.
                        </div>

                        <div class="tab-pane fade" id="left-icon-tab3">
                            DIY synth PBR banksy irony. Leggings gentrify squid 8-bit cred pitchfork. Williamsburg whatever.
                        </div>

                        <div class="tab-pane fade" id="left-icon-tab4">
                            Aliquip jean shorts ullamco ad vinyl cillum PBR. Homo nostrud organic, assumenda labore aesthet.
                        </div>
                    </div>
                </div>
            </div>

        </div>
        <%
            Else
        %>
        <div class="col-9">
            <div class="card">
                <div class="card-body">

                    <table class="table ">
                        <thead>
                            <tr>
                                <th></th>
                                <th>Reference</th>
                                <th>Name</th>
                                <th>Entity</th>
                                <%--<th>Date Created</th>--%>
                                <th>End Date</th>
                                <th>Due Date</th>
                            </tr>
                        </thead>
                        <tbody>
                            <%
                                For Each s In db.form_submissions
                                    Dim entity = db.entities.Single(Function(f) f.id = s.entity)
                            %>
                            <tr>
                                <td><a href="Submissions.aspx?id=<%=s.id %>"><i class="icon-forward"></i></a></td>
                                <td><%=s.reference %></td>
                                <td><%=s.name %></td>
                                <td><%=entity.entity_name %></td>
                                <%--<td><%=s.created_on %></td>--%>
                                <td><%=s.reporting_date %></td>
                                <td><%=s.due_date %></td>
                            </tr>


                            <%
                                Next

                            %>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
        <%
            End If %>
    </div>

    <script>

        function createRepeatableRecord(form, container) {
            //var form = document.getElementById(f)
            var formdata = new FormData(form);
            //alert(formdata);
            $.ajax(form.action, {
                type: form.method,  // http method
                data: formdata,  // data to submit
                cache: false,
                contentType: false,
                processData: false,
                enctype: 'multipart/form-data',
                success: function (data, status, xhr) {
                    // alert(data);
<%--                    Swal.fire({
                        position: 'top-end',
                        icon: 'success',
                        title: 'New Record Created.',
                        showConfirmButton: false,
                        timer: 1500
                    });
                    location.href = '<%=HttpContext.Current.Request.Url.AbsoluteUri%>';--%>
                    document.getElementById(container + "-container").style.display = 'block';
                    $("#" + container).append(data);
                },
                error: function (jqXhr, textStatus, errorMessage) {
                }
            });
        }


        function deleteRepeatableRecord(form) {

            Swal.fire({
                title: 'Delete Record Confirmation',
                showDenyButton: true,
                showCancelButton: true,
                confirmButtonText: 'Delete',
                denyButtonText: `Don't delete`,
            }).then((result) => {
                /* Read more about isConfirmed, isDenied below */
                if (result.isConfirmed) {
                    //var form = document.getElementById(f)
                    var formdata = new FormData(form);
                    //alert(formdata);
                    $.ajax(form.action, {
                        type: form.method,  // http method
                        data: formdata,  // data to submit
                        cache: false,
                        contentType: false,
                        processData: false,
                        enctype: 'multipart/form-data',
                        success: function (data, status, xhr) {

                            location.href = '<%=HttpContext.Current.Request.Url.AbsoluteUri%>';
                        },
                        error: function (jqXhr, textStatus, errorMessage) {
                        }
                    });

                } else if (result.isDenied) {
                    Swal.fire('Deletion cancelled', '', 'info')
                }
            })




        }
        function clearRepeatableRecord(form, name) {

            Swal.fire({
                title: 'Clear Data Confirmation: ' + name,
                showDenyButton: true,
                showCancelButton: true,
                confirmButtonText: 'Clear',
                denyButtonText: `Don't clear`,
            }).then((result) => {
                /* Read more about isConfirmed, isDenied below */
                if (result.isConfirmed) {
                    //var form = document.getElementById(f)
                    var formdata = new FormData(form);
                    //alert(formdata);
                    $.ajax(form.action, {
                        type: form.method,  // http method
                        data: formdata,  // data to submit
                        cache: false,
                        contentType: false,
                        processData: false,
                        enctype: 'multipart/form-data',
                        success: function (data, status, xhr) {

                            location.href = '<%=HttpContext.Current.Request.Url.AbsoluteUri%>';
                        },
                        error: function (jqXhr, textStatus, errorMessage) {
                        }
                    });

                } else if (result.isDenied) {

                }
            })




        }

    </script>

</asp:Content>
