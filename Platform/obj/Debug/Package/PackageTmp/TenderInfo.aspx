<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="TenderInfo.aspx.vb" Inherits="BSAB_Regulat.TenderPage" %>
<%@ Import Namespace="BSAB_Regulat" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row">
        <div class="col-12">
            <div class="card">
                <div class="card-header header-elements-inline">
                    <h5 class="card-title"><%=data("reference") %> - <strong><%=data(m.alias) %></strong> 
                    </h5>
                    <div class="header-elements">
                        <div class="list-icons">
                            <% If IsFree = False And IsPaid = False Then
                                    If payment Is Nothing Then
                                    %>
                              <%=BuilderHelper.ModalForm(pp, pp.name, "_action_" & pp.id & "_" & data("id").ToString, "action_" & pp.id & "_" & data("id").ToString, HttpContext.Current.Request.Url.AbsoluteUri, "Bid Payment", pp.icon, pp.style, Nothing, ppdefault, pphiddens, True, False, False, False, "PostAjax/", False) %>
                            <%
                                Else
                                        %>
                            <%=BuilderHelper.ModalForm(pp, pp.name, "_action_" & pp.id & "_" & data("id").ToString, "action_" & pp.id & "_" & data("id").ToString, HttpContext.Current.Request.Url.AbsoluteUri, "View Bid Payment", pp.icon, pp.style, DatabaseHelp.GetModuleData(pp.module, tender.id.ToString).Rows(0), ppdefault, pphiddens, True, False, False, False, "PostAjax/", False) %>
                            <%
                                    End If
                                End If

                                    %>                          
                            <%
                                Dim s = data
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
                                If applied = False Then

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
                                            
                                        </form>



                                        <%
                                            Else



                                                %>
                                         <a class="btn btn-primary" href="Submissions.aspx?id=<%=sid %>" id=""><i class="icon-make-group"></i> My Application  </a>
                                        <%

                                            End If %>
                        </div>
                    </div>
                </div>
                <div class="card-footer d-sm-flex justify-content-sm-between align-items-sm-center border-left-3 border-left-seconadry-400">
                    <div class="col-md-4 align-items-sm-left">
                        <p>
                            <span>Tender Reference: <span class="font-weight-semibold"><%=data("reference") %></span></span>
                        </p>

                        <p>
                            <span>Closing Date: <span class="font-weight-semibold"><%
                                                                                       If Not IsDBNull(data("closing_date")) Then
                            %><%=Date.Parse(data("date_created")).ToString("dd MMM yyyy") %> at <%=Date.Parse(data("date_created")).ToString("hh:mm") %>  <%
                                                                                                                                                              End If%></span></span>
                        </p>
                    </div>

                    <div class="col-md-4 align-items-sm-right">
                        <span>Procurement Category: <span class="font-weight-semibold"><%=data("procurement_category")%></span>
                        </span>
                        <p>
                            <span>Procurement Method: <span class="font-weight-semibold"><%=data("procurement_method")%></span>
                            </span>
                        </p>
                    </div>
                    <div class="col-md-4 align-items-sm-right">
                        <p>
                            <span><span class="font-weight-semibold"></span></span>
                        </p>
                        <p>
                            <span>Last Updated By: <span class="font-weight-semibold"><%
                                                                                          If Not updator Is Nothing Then
                            %><%= updator.first_name %> <%= updator.last_name %>  <%
                                                                                      End If%></span>
                            </span>
                        </p>
                        <p>
                            <span>Bid Cost: <span class="font-weight-semibold"><%
                                                                                   If Not IsDBNull(data("bid_cost")) Then
                            %><%=Decimal.Parse(data("bid_cost")).ToString("N2") %>  <%
                                                                                        End If%></span>
                            </span>
                        </p>


                    </div>

                </div>
                <div class="card-body">
                    <%=data("summary").ToString %>
                </div>



            </div>

            <div class="card-group-control card-group-control-right" id="accordion-control-right">

                <div class="card">
                    <div class="card-header header-elements-inline  border-left-3  rounded-left-0">
                        <h6 class="card-title">
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-groupA"><i class="icon-versions ml-2"></i>Tender Details</a>

                        </h6>
                        <div class="header-elements">
                            <div class="list-icons">
                            </div>
                        </div>
                    </div>

                    <div class="card-group-control card-group-control-right" id="accordion-control-right-inner">

                        <div id="accordion-control-right-groupA" class="  " data-parent="#accordion-control-right">

                            <div class="card-body">
                                <%=data("description") %>
                            </div>
                        </div>
                    </div>

                </div>

            </div>
            <% If IsTenderDocument = True Then
                    %>
              <div class="card-group-control card-group-control-right" id="accordion-control-rightC">

                <div class="card">
                    <div class="card-header header-elements-inline  border-left-3  rounded-left-0">
                        <h6 class="card-title">
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-groupA"><i class="icon-files ml-2"></i> Bid Documents</a>

                        </h6>
                        <div class="header-elements">
                            <div class="list-icons">
                            </div>
                        </div>
                    </div>

                    <div class="card-group-control card-group-control-right" id="accordion-control-right-innerC">

                        <div id="accordion-control-right-groupC" class="  " data-parent="#accordion-control-rightC">

                            <div class="card-body">
                                <% If IsFree = False And IsPaid = False Then
                                        %>
                                <div style="text-align:center;">
                                    <h5>Bid Levy not paid. Documents are not available</h5>
                                    <p>
                                        <%=data("bid_payment_instructions") %>
                                    </p>
                                </div>
                                <%
                                    End If

                                        %>

                                 <% If IsFree = True Or IsPaid = True Then
                                        %>
                                
                                <%
                                    End If

                                        %>




                            </div>
                        </div>
                    </div>

                </div>

            </div>
            <%

                    End If


                    %>
          
            <div class="card-group-control card-group-control-right" id="accordion-control-rightA">

                <div class="card">
                    <div class="card-header header-elements-inline  border-left-3  rounded-left-0">
                        <h6 class="card-title">
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-groupA"><i class="icon-users ml-2"></i>Contact Details</a>

                        </h6>
                        <div class="header-elements">
                            <div class="list-icons">
                            </div>
                        </div>
                    </div>

                    <div class="card-group-control card-group-control-right" id="accordion-control-right-innerB">

                        <div id="accordion-control-right-groupB " class="  " data-parent="#accordion-control-rightB">

                            <div class="card-body" style="text-align: center;">
                                <div class="row">
                                    <div class="col-md-6">
                                    <h4>Procurement Inquries</h4>
                                    <p><strong><%=data("procuremt_enquiry_person") %></strong><br />
                                        Tel: <%=data("procurement_enquiry_telephone") %><br />
                                        Email: <%=data("procurement_enquiry_email") %></p>

                                </div>
                                <div class="col-md-6">
                                    <h4>Technical Inquries</h4>
                                    <p><strong><%=data("technical_enquiry_person") %></strong><br />
                                        Tel: <%=data("technical_enquiry_telephone") %><br />
                                        Email: <%=data("technical_enquiry_email") %></p>

                                </div>

                                </div>
                                

                            </div>
                        </div>
                    </div>

                </div>

            </div>
        </div>

    </div>




</asp:Content>
