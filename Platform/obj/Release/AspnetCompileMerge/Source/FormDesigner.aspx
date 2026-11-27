<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="FormDesigner.aspx.vb" Inherits="BSAB_Regulat.FormDesignerPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <% If Not form Is Nothing Then

        %>
        <div class="col-4">
            <div class="card">
                <div class="card-header header-elements-inline">
                    <h5 class="card-title"><%=form.name %>
                    </h5>
                    <div class="header-elements">
                        <div class="list-icons">
                            <button class="btn <%=formStatus %> ">
                                <%=form.status %>
                            </button>

                        </div>
                    </div>
                </div>
                <div class="card-footer d-sm-flex justify-content-sm-between align-items-sm-center border-left-3 border-left-<%=formStatus.Replace("btn-flat-", "").Replace("btn-", "") %>-400">

                    <%= BSAB_Regulat.BuilderHelper.FormFormRepeat(formEdit, "FormDesign" & formRow("id").ToString, HttpContext.Current.Request.Url.AbsoluteUri, formRow, Nothing, Nothing) %>
                </div>
                <div class="card-body">
                </div>
               
                <div class="card">
                </div>

            </div>
            <%
                Else
            %>
            <div class="col-9">
                <div class="card">
                    <div class="card-body">

                        <p>Not found</p>
                    </div>
                </div>
            </div>



            <%
                End If %>
        </div>



        <div class="col-8">
            <div class="card">
                <div class="card-header header-elements-inline  border-left-3 rounded-left-0">
                    <h6 class="card-title">
                        <a data-toggle="collapse" class="text-body" href="#accordion-control-right-group">Formset Design</a>

                    </h6>
                    <div class="header-elements">
                        <div class="list-icons">
                           <button data-target="#modal_add_formset" data-toggle="modal" type="button" class="btn btn-primary float-end">
                                    <i class="icon-plus"></i>New Formset
                                </button>
                        </div>
                    </div>
                    <div id="modal_add_formset" class="modal fade" tabindex="-1">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Formset </h5>
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                </div>

                                <div class="modal-body">

                                    <div class="form-group">
                                        <label>Formset Name</label>
                                        <input type="text" name="formsetName" class="form-control" />
                                    </div>
                                    <div class="form-group">
                                        <label>Sort Order</label>
                                        <input type="text" name="sortOrder  " class="form-control" />
                                    </div>
                                </div>

                                <div class="modal-footer">
                                    <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                    <button class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Create New Formset</button>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>


            </div>
            
                 <div class="card-group-control card-group-control-right" id="accordion-control-right">

                    <%
                        If not form.forms Is Nothing Then

                            For Each ff In form.forms.Split(",")
                                Dim fmi = Guid.Parse(ff)
                                Dim fm = db.forms.Single(Function(f) f.id = fmi)

                                For Each fff In fm.form_modules.Split(",")
                                    Dim pid = CInt(fff)
                                    Dim page = db.module_pages.Single(Function(f) f.id = pid)

                                     %>
                    <div class="card">
                        <div class="card-header  border-left-3  rounded-left-0">
                            <h6 class="card-title">
                                <a data-toggle="collapse" class="text-body" href="#accordion-control-right-group<%=fm.id %>"><%=fm.name %></a>
                            </h6>
                        </div>

                        <div id="accordion-control-right-group<%=fm.id %>" class="collapse show " data-parent="#accordion-control-right">
                            <div class="card-body">
                                <%
                       Dim edit_table = db.module_pages.Single(Function(f) f.id = 10007)%>

                <% BSAB_Regulat.BuilderHelper.EditTable2(edit_table, edit_table.id.ToString, "", Response, BSAB_Regulat.DatabaseHelp.GetAllModuleData(edit_table.module, " WHERE module_page_id = " & page.id.ToString & " AND is_show = 1 ", 0, " ORDER BY row")) %>
                            </div>
                        </div>
                    </div>

                    <%


                                Next




                            Next
                        End If


                    %>
                </div>


        </div>
    </div>
</asp:Content>
