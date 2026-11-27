<%@ Page Title="Home Page" Language="VB" MasterPageFile="~/SiteRevised.Master" AutoEventWireup="true" CodeBehind="Default.aspx.vb" Inherits="BSAB_Regulat._Default" %>

<%@ Import Namespace="BSAB_Regulat" %>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Content area -->
    <div class="content">

        <%
            If Not Helper.IsAdmin(db) Then
        %>
        <ul class="nav nav-tabs">

            <li class="nav-item"><a id="default-tab-available" onclick="return RenderDataTable();" href="#basic-tenders" class="nav-link active " data-toggle="tab">Available Tenders</a></li>

            <li class="nav-item"><a id="default-tab-application" href="#basic-all" class="nav-link  " data-toggle="tab">My Applications</a></li>
        </ul>

        <div class="tab-content" style="height: 50vh;">

            <div class="tab-pane fade show  " id="basic-all">
                <div class="card">
                    <div class="card-body table-responsive">

                        <table class="table">
                            <thead>
                                <tr>
                                    <th></th>
                                    <th>Reference</th>
                                    <th>Name</th>
                                    <th>Entity</th>
                                    <%--<th>Date Created</th>--%>
                                    <th>End Date</th>
                                    <th>Submitted On</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                <%
                                    If Not formSubmission Is Nothing Then


                                        For Each s In formSubmission
                                %>
                                <tr>
                                    <td>
                                       
                                        <a class="btn btn-secondary" href="FormView.aspx?id=<%=s.formSubmission.id.ToString %>" ><i class="icon-forward"></i></a>
                                        <a class="btn btn-secondary" href="Submissions.aspx?id=<%=s.formSubmission.id.ToString %>" ><i class="icon-forward"></i></a>
                                        <%
                                            If s.formSubmission.status = 1 Or s.formSubmission.status = 2 Or s.formSubmission.status = 3 Then
                                                %>
                                        <form style="display: inline-block;" class="form-inline" method="post" action="Action/" onsubmit='event.preventDefault(); return postFormAjaxMsg(this,"Delete Application","Delete application for : <%=s.formSubmission.name %>","Yes, Delete","No, Cancel");'>
                                            <input name="page" value="delete-form" type="hidden" />
                                            <input type="hidden" value="<%=s.formSubmission.id.ToString %>"  name="submissionId">
                                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri%>?tab=default-tab-application"  name="return_url">
                                           
                                             
                                            <button class="btn btn-danger"> <i class="icon-bin"></i>
                                                
                                            </button>
                                        </form>
                                        <%
                                            End If

                                            If s.formSubmission.status = 3 Then
                                                  %>
                                        <form style="display: inline-block;" class="form-inline" method="post" action="Action/" onsubmit='event.preventDefault(); return postFormAjaxMsg(this,"Submit Application","You are about to submit application : <%=s.formSubmission.name %> for review","Yes, Submit","No, Cancel");'>
                                            <input name="page" value="submit-form" type="hidden" />
                                            <input type="hidden" value="<%=s.formSubmissionVersion.id.ToString %>"  name="id">
                                            <input type="hidden" value="<%=HttpContext.Current.Request.Url.AbsoluteUri%>?tab=default-tab-application"  name="return_url">
                                           
                                             <button class="btn btn-primary"> <i class="icon-share"></i>
                                                Submit
                                            </button>
                                        </form>
                                        <%
                                           
                                            End If

                                            %>
                                    </td>
                                    <td><%=s.formSubmission.reference %></td>
                                    <td><%=s.formSubmission.name %></td>
                                    <td><%=s.entity.entity_name %></td>
                                    <%--<td><%=s.created_on %></td>--%>
                                    <td><%=s.formSubmission.reporting_date.Value.ToString("dd MMM yyyy") %></td>
                                    <td>
                                        <% If not s.formSubmissionVersion.submitted_on Is Nothing Then
                                        %>
                                        <%=s.formSubmissionVersion.submitted_on.Value.ToString("dd MMM yyyy") %>
                                        <%
                                            Else
                                        %>
                        Not Submitted 
                        <%
                            End If %>


                                    </td>

                                    <td><span class="bg-secondary py-1 px-2 rounded">

                                        <span class="text-<%=s.formStatus.style.Replace("flat-", "").Replace("btn-", "") %>"><%=s.formStatus.form_status_name %></span>

                                    </span>

                                    </td>

                                </tr>


                                <%
                                        Next
                                    End If

                                %>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>

            <div class="tab-pane fade show active " id="basic-tenders">
                <div class="card">
                    <div class="card-body table-responsive">

                        <table class="table">
                            <thead>
                                <tr>
                                    <th></th>
                                    <th>Reference</th>
                                    <th>Name</th>
                                    <th>Procurement Category</th>
                                    <th>Procurement Method</th>
                                    <th>Closing Date</th>
                                </tr>
                            </thead>
                            <tbody>
                                <%
                                    Dim tenders = Helper.GetModuleData(db.modules.Single(Function(f) f.slug = "tenders"), " is_deleted = 0 AND status = 'Active' AND closing_date IS NOT NULL")
                                    If Not tenders Is Nothing Then

                                        For Each s In tenders.Rows

                                            Dim form = db.forms.Single(Function(f) f.name = "Tender Applications")
                                            Dim applied = False
                                            'Dim applications = Helper.GetModuleData(db.modules.Single(Function(f) f.slug = "tender_applications"), " is_deleted = 0 AND entity = '" & UserLoginProfile.entity.id & "' AND tender = '" & s("id").ToString & "' ").Rows
                                            Dim applications = Helper.ExecuteCondition("SELECT * FROM tender_applications WHERE entity = '" & UserLoginProfile.entity.id.ToString & "' AND tender = '" & s("id").ToString & "' AND is_deleted = 0")
                                            Dim sid = ""
                                            If applications = True Then
                                                applied = True
                                                Dim app = Helper.GetData("SELECT TOP 1 * FROM form_submissions fs INNER JOIN form_submission_versions sv ON sv.form_submission = fs.id INNER JOIN form_submission_data sd ON sd.submission_version = sv.id INNER JOIN tender_applications ta on ta.id = sd.data WHERE ta.tender = '" & s("id").ToString & "' AND ta.entity = '" & UserLoginProfile.entity.id.ToString & "' ORDER BY sv.id DESC")
                                                Dim sr = app.Rows(0)
                                                sid = sr("submission_version").ToString
                                            End If


                                            Dim hiddens As New List(Of FormValue)
                                            hiddens.Add(New FormValue("entity", UserLoginProfile.entity.id.ToString))
                                            hiddens.Add(New FormValue("tender", s("id").ToString))
                                            hiddens.Add(New FormValue("reference", s("reference") & "/" & s("id").ToString))
                                            hiddens.Add(New FormValue("status", "No Data"))
                                %>
                                <tr>
                                    <td>
                                        <% If applied = False Then

                                                %>
                                        <form method="post" action="Action/" onsubmit='event.preventDefault(); return postFormAjaxMsg(this,"Tender Application","Apply for Tender: <%=s("reference") %>: <%=s("tender_name") %>","Yes, Apply Now","No, Cancel");'>
                                            <input name="page" value="create-form" type="hidden" />
                                            <input type="hidden" value="<%=s("reference") %> - <%=UserLoginProfile.entity.entity_name %>" id="create-name" name="name">
                                            <input type="hidden" value="<%=s("reference") %>/<%=s("id").ToString %>" id="create-reference" name="reference">
                                            <input type="hidden" value="<%=form.id.ToString %>" name="form[]" />
                                            <input type="hidden" value="<%=UserLoginProfile.entity.id.ToString %>" name="entity[]" />
                                            <input type="hidden" value="<%=UserLoginProfile.entity.entity_group.ToString %>" name="entityGroup[]" />
                                            <input type="hidden" value="<%=Date.Parse(s("closing_date")).ToString("yyyy-MM-dd") %>" name="formDate" />
                                            <input type="hidden" value="<%=Date.Parse(s("closing_date")).ToString("yyyy-MM-dd") %>" name="formDueDate" />



                                            <input type="hidden" value='<%=Newtonsoft.Json.JsonConvert.SerializeObject(hiddens) %>' name="formDefaults" />


                                            <button type="submit" class="btn btn-primary"> <i class="icon-checkmark-circle "></i>
                                                Apply Now
                                            </button>
                                            <a class="btn btn-secondary" href="Tender.aspx?id=<%=Helper.Getbase64Url(db.modules.Single(Function(f) f.slug = "tenders"), s("id").ToString) %>" id=""><i class="icon-forward"></i></a>
                                        </form>



                                        <%
                                            Else



                                                %>
                                         <a class="btn btn-primary" href="Submissions.aspx?id=<%=sid %>" id=""><i class="icon-make-group"></i> </a>
                                        <a class="btn btn-secondary" href="Tender.aspx?id=<%=Helper.Getbase64Url(db.modules.Single(Function(f) f.slug = "tenders"), s("id").ToString) %>" id=""><i class="icon-forward"></i></a>
                                        <a class="btn btn-secondary" href="TenderInfo.aspx?id=<%=Helper.Getbase64Url(db.modules.Single(Function(f) f.slug = "tenders"), s("id").ToString) %>" id=""><i class="icon-forward"></i></a>
                                        <%

                                            End If %>

                                        


                                    </td>
                                    <td><%=s("reference") %></td>
                                    <td><%=s("tender_name") %></td>
                                    <td><%=s("procurement_category") %></td>
                                    <td><%=s("procurement_method") %></td>
                                    <td>

                                        <%
                                            If not IsDBNull(s("closing_date")) Then
                                        %>
                                        <%=Date.Parse(s("closing_date")).ToString("dd MMM yyyy") %>
                                        <%
                                            End If
                                        %>


                                    </td>


                                </tr>


                                <%
                                        Next
                                    End If

                                %>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>


        </div>



        <%
            End If

        %>
    </div>
    <!-- /content area -->
    <script>


        // A $( document ).ready() block.
        $(document).ready(function () {
            $(".table").DataTable();
        });

        function RenderDataTable() {
            $(".table").DataTable();
        }

    </script>

</asp:Content>
