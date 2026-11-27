<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="Form.aspx.vb" Inherits="BSAB_Regulat.FormPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-12">

               <div class="card">
                <div class="card-header header-elements-inline">
                    <h5 class="card-title">
                       <i class="<%=formType.icon %>"></i> <%=formType.name %>
                    </h5>
                    <div class="header-elements">
                        <div class="list-icons">
                        </div>
                    </div>
                </div>
                <div class="card-footer d-sm-flex justify-content-sm-between align-items-sm-center border-left-3 border-left-seconadry-400">
                    <div class="col-md-4 align-items-sm-left">
                        <p>
                            <span>Module: <span class="font-weight-semibold"></span></span>
                        </p>

                        <p>
                            <span>Form Reference: <span class="font-weight-semibold"></span></span>
                        </p>
                    </div>
                    
                    <div class="col-md-4 align-items-sm-right">
                        <span>Created By: <span class="font-weight-semibold"></span>
                            </span>
                        <p>
                            <span>Date Created: <span class="font-weight-semibold"></span>
                            </span>
                        </p>
                    </div>
                    <div class="col-md-4 align-items-sm-right">
                        <p>
                            <span>  <span class="font-weight-semibold"></span></span>
                        </p>
                        <p>
                            <span>Last Updated By: <span class="font-weight-semibold"></span>
                            </span>
                        </p>
                        <p>
                            <span>Last Date Updated: <span class="font-weight-semibold"></span>
                            </span>
                        </p>


                    </div>

                </div>
                <div class="card-body">
                    <%=formType.summary %>
                </div>


            </div>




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
                            Dim m = db.modules.Single(Function(f) f.id = s.form.module)
                %>
                <tr>
                    <td>
                        <a href="FormView.aspx?id=<%=s.formSubmission.id.ToString %>" id=""><i class="icon-forward"></i></a>
                        <a href="Viewer.aspx?id=<%=BSAB_Regulat.Helper.Getbase64Url(m, db.form_submission_data.FirstOrDefault(Function(f) f.submission_version = s.formSubmissionVersion.id).data) %>" id=""><i class="icon-enter"></i></a>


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
    </div>
    <script>


        // A $( document ).ready() block.
        $(document).ready(function () {
            $(".table").DataTable();
        });

    </script>
</asp:Content>
