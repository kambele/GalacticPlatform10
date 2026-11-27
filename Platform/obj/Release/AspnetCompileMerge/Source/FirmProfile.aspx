<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="FirmProfile.aspx.vb" Inherits="BSAB_Regulat.FirmProfilePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row">
        <div class="col-12">
            <div class="card">
                <div class="card-header header-elements-inline">
                    <h5 class="card-title"><%=data(m.alias) %>
                    </h5>
                    <div class="header-elements">
                        <div class="list-icons">
                        </div>
                    </div>
                </div>
                <div class="card-footer d-sm-flex justify-content-sm-between align-items-sm-center border-left-3 border-left-seconadry-400">
                    <div class="col-md-4 align-items-sm-left">
                        <p>
                            <span>Module: <span class="font-weight-semibold"><%=m.name %></span></span>
                        </p>

                        <p>
                            <span>Form Reference: <span class="font-weight-semibold"></span></span>
                        </p>
                    </div>
                    
                    <div class="col-md-4 align-items-sm-right">
                        <span>Created By: <span class="font-weight-semibold"><%
                                                                                          If not creator Is Nothing Then
                            %><%= creator.first_name %> <%= creator.last_name %>  <%
                                                                                      End If%></span>
                            </span>
                        <p>
                            <span>Date Created: <span class="font-weight-semibold"><%
                                                                                       If Not IsDBNull(data("date_created")) Then
                            %><%=Date.Parse(data("date_created")).ToString("dd MMM yyyy") %> at <%=Date.Parse(data("date_created")).ToString("hh:mm") %>  <%
                                                                                                                                                              End If%></span>
                            </span>
                        </p>
                    </div>
                    <div class="col-md-4 align-items-sm-right">
                        <p>
                            <span>  <span class="font-weight-semibold"></span></span>
                        </p>
                        <p>
                            <span>Last Updated By: <span class="font-weight-semibold"><%
                                                                                          If Not updator Is Nothing Then
                            %><%= updator.first_name %> <%= updator.last_name %>  <%
                                                                                      End If%></span>
                            </span>
                        </p>
                        <p>
                            <span>Last Date Updated: <span class="font-weight-semibold"><%
                                                                                            If Not IsDBNull(data("date_updated")) Then
                            %><%=Date.Parse(data("date_updated")).ToString("dd MMM yyyy") %> at <%=Date.Parse(data("date_updated")).ToString("hh:mm") %>  <%
                                                                                                                                                              End If%></span>
                            </span>
                        </p>


                    </div>

                </div>
                <div class="card-body">
                    <p>This data was created on <%=Date.Parse(data("date_created").ToString).ToString("dddd") %>, <%=Date.Parse(data("date_created").ToString).ToString("dd MMM yyyy") %> at <%=Date.Parse(data("date_created").ToString).ToString("hh:mm") %></p>

                </div>


            </div>

            <%
                For Each p In modulePages
                    If p.icon Is Nothing Or p.icon = "" Then
                        p.icon = p.module.icon
                    End If
            %>
            <div class="card-group-control card-group-control-right" id="accordion-control-right">

                <div class="card">
                    <div class="card-header header-elements-inline  border-left-3  rounded-left-0">
                        <h6 class="card-title">
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-group<%=p.id.ToString %>"> <i class="<%=p.icon%> ml-2"></i>  <%=p.name %></a>

                        </h6>
                        <div class="header-elements">
                            <div class="list-icons">
                            </div>
                        </div>
                    </div>

                    <div class="card-group-control card-group-control-right" id="accordion-control-right-inner">

                        <div id="accordion-control-right-group<%=p.id.ToString %>" class="collapse  " data-parent="#accordion-control-right">

                            <div class="card-body">

                                <%= BSAB_Regulat.BuilderHelper.FormFormRepeat(p, "Firm" & data("id").ToString, HttpContext.Current.Request.Url.AbsoluteUri, data, Nothing, Nothing, False) %>
                            </div>
                        </div>
                    </div>

                </div>

            </div>
            <%
                Next

            %>



        </div>

    </div>




</asp:Content>
