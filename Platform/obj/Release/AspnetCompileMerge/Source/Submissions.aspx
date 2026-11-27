<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="Submissions.aspx.vb" Inherits="BSAB_Regulat.SubmissionsPage" %>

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

                            <% If formSubmissionVersion.status = 3 Then
                            %>
                            <button onclick="return confirmationAlertLink('You are about to make submission','Yes, submit','No, cancel submission','Action?action=submit-form&id=<%=formSubmissionVersion.id %>&return_url=<%= HttpContext.Current.Request.Url.AbsoluteUri %>');" class="btn btn-primary">
                                Submit 
                                <i class="icon-share2 ml-2"></i>

                            </button>
                            <%
                                End If %>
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
                <div class="wizard-form steps-enable-all" action="#" style="padding: 0; margin:0;">
                    <%

                        If formType.type = 1 Then
                            For Each ff In formType.form_modules.Split(",")

                            Next
                        Else
                            For Each ff In formType.forms.Split(",")



                                Dim fmi = Guid.Parse(ff)
                                Dim fm = db.forms.Single(Function(f) f.id = fmi)
                    %>
                    <h6><%=fm.name %></h6>
                    <fieldset data-mode="async" data-url="FormSet.aspx?id=<%=formSubmission.id.ToString %>&formsetid=<%=ff.ToString %>" style="padding: 0;">
            
        </fieldset>

                    <%



                            Next
                        End If


                    %>
                </div>
    </div>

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
