<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="ModuleBuilder.aspx.vb" Inherits="BSAB_Regulat.ModuleBuilder" %>

    <asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="card">
        <div class="card-header header-elements-inline">
            <h5 class="card-title">Modules</h5>
            <div class="header-elements">
                <div class="list-icons">
                    <%If edit Then
                    %>
                    <input type="hidden" name="module_id" value="<%=m.id.ToString %>" />
                    <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_add_item">Add Item <i class="icon-add ml-2"></i></button>
                    <%
                        Else
                    %>
                    <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_add_module">Add Module <i class="icon-add ml-2"></i></button>
                    <%
                        End If %>

                    <a class="list-icons-item" data-action="collapse"></a>
                    <a class="list-icons-item" data-action="reload"></a>
                    <a class="list-icons-item" data-action="remove"></a>
                </div>
            </div>
        </div>


        <div class="card-body">
            <%If edit = True Then
            %>
            <div class="row">
                <div class="col-xl-6">

                    <!-- Traffic sources -->
                    <div class="card">
                        <%=BSAB_Regulat.BuilderHelper.Form(builder.module_pages.First(Function(f) f.page_type_id = 2), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleData(builder, m.id.ToString)) %>
                    </div>
                    <!-- /traffic sources -->

                </div>
                <div class="col-xl-6">

                    <!-- Traffic sources -->
                    <div class="card">


                        
                        <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_copy_module_items"><i class="icon-copy ml-2"></i> Copy Module Schema</button>
                        <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_update_module_items"><i class="icon-copy ml-2"></i> Update Module Schema</button>
                         <div id="modal_copy_module_items" class="modal fade" tabindex="-1">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Copy Module Schema</h5>
                                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                        </div>

                                                        <div class="modal-body">

                                                            <div class="form-group">
                                                                 <select class="form-control" id="module">
                                                                     <option> -- Select Module to Copy From -- </option>
                                                                     <%
                                                                         For Each i In db.modules.Where(Function(f) f.module_types.module_type_name = "Functional Module" And f.is_active And Not f.is_deleted).OrderBy(Function(f) f.name)
                                                                             %>
                                                                     <option value="<%=i.id %>"><%=i.name %></option>
                                                                     <%
                    Next
                                                                         %>
                                                                 </select>
                                                            </div>
                                                            
                                                            <% %>
                                                        
                                                        </div>

                                                        <div class="modal-footer">
                                                            <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                                            <button onclick="copyModuleSchema();" class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Copy Module Schema</button>

                                                            <script type="text/javascript">
                                                                function copyModuleSchema() {
                                                                    window.location.href = 'Action?action=copy-module-schema&destination=<%=m.id%>&source=' + document.getElementById("module").value + '&return_url=<%=HttpContext.Current.Request.Url.AbsoluteUri%>';
                                                                }
                                                            </script>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                        <div id="modal_update_module_items" class="modal fade" tabindex="-1">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Copy Module Schema</h5>
                                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                        </div>

                                                        <div class="modal-body">

                                                            <div class="form-group">
                                                                 <select class="form-control" id="module2">
                                                                     <option> -- Select Module to Copy From -- </option>
                                                                     <%
                                                                         For Each i In db.modules.Where(Function(f) f.module_types.module_type_name = "Functional Module" And f.is_active And Not f.is_deleted).OrderBy(Function(f) f.name)
                                                                             %>
                                                                     <option value="<%=i.id %>"><%=i.name %></option>
                                                                     <%
                    Next
                                                                         %>
                                                                 </select>
                                                            </div>
                                                            
                                                            <% %>
                                                        
                                                        </div>

                                                        <div class="modal-footer">
                                                            <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                                            <button onclick="UpdateModuleSchema();" class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Update Module Schema</button>

                                                            <script type="text/javascript">
                                                                function UpdateModuleSchema() {
                                                                    window.location.href = 'Action?action=update-module-schema&destination=<%=m.id%>&source=' + document.getElementById("module2").value + '&return_url=<%=HttpContext.Current.Request.Url.AbsoluteUri%>';
                                                                }
                                                            </script>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                        <div class="table-responsive">
                            <table class="table text-nowrap">
                                <thead>
                                    <tr>
                                        <th></th>
                                        <th>No</th>
                                        <th>Name</th>
                                        <th>Control Type</th>
                                        <th>Data Type</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <% Dim deploy = BSAB_Regulat.BuilderHelper.ReguireDelopyment(m)


                                        %>
                                    <%:m.module_items.Count %>
                                    <%For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                                    %>
                                    <tr>
                                        <td>
                                            <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_edit_module_item_<%=i.id.ToString %>"><i class="icon-pencil ml-2"></i></button>
                                            <%If m.module_type_id <> 1 Then
                                            %>
                                            <button type="button" class="btn btn-danger" onclick="deleteAction('Action.aspx/?action=delete-module-item&item=<%=i.id.ToString %>','<%=HttpContext.Current.Request.Url.AbsoluteUri %>')"><i class="icon-bin ml-2"></i></button>

                                            <%
                                                End If %>
                                            <div id="modal_edit_module_item_<%=i.id.ToString %>" class="modal fade" tabindex="-1">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Edit Item : <%=i.name %> </h5>
                                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                        </div>

                                                        <div class="modal-body">
                                                            <%
                                                                Dim hiddens As List(Of BSAB_Regulat.FormValue) = New List(Of BSAB_Regulat.FormValue)
                                                                hiddens.Add(New BSAB_Regulat.FormValue("module_id", m.id))

                                                                Dim defaults As New List(Of BSAB_Regulat.FormValue)
                                                                defaults.Add(New BSAB_Regulat.FormValue("sort_order", (m.module_items.Count + 1).ToString))

                                                            %>
                                                            <%=BSAB_Regulat.BuilderHelper.Form(db.modules.Single(Function(f) f.id = 10).module_pages.First(Function(f) f.page_type_id = 2), i.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleData(db.modules.Single(Function(f) f.id = 10), i.id.ToString), hiddens, defaults) %>
                                                        </div>

                                                        <div class="modal-footer">
                                                            <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                                            <button class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Save</button>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <% If i.control_types.name = "MODULE" Or i.control_types.name = "SUB-MODULE" Then
                                            %>
                                            <%If i.foreign_module_id Is Nothing Then
                                            %>
                                            <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_edit_module_item_fm_<%=i.id.ToString %>"><i class="icon-database ml-2"></i></button>
                                            <%
                                                Else
                                            %>
                                            <button type="button" class="btn btn-success" data-toggle="modal" data-target="#modal_edit_module_item_fm_<%=i.id.ToString %>"><i class="icon-database ml-2"></i></button>
                                            <%
                                                End If %>

                                            <div id="modal_edit_module_item_fm_<%=i.id.ToString %>" class="modal fade" tabindex="-1">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Edit Item : <%=i.name %> </h5>
                                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                        </div>

                                                        <div class="modal-body">
                                                            <%

                                                            %>
                                                            <%=BSAB_Regulat.BuilderHelper.Form(db.module_pages.Single(Function(f) f.id = 10049), i.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleData(db.modules.Single(Function(f) f.id = 10), i.id.ToString), hiddens) %>
                                                        </div>

                                                        <div class="modal-footer">
                                                            <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                                            <button class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Save</button>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>


                                            <%
                                                End If %>
                                            <% If i.control_types.name = "DOCUMENT" Then
                                            %>
                                            <%If i.default_value Is Nothing Or i.default_value = "" Then
                                            %>
                                            <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_edit_module_item_document_<%=i.id.ToString %>"><i class="icon-magazine  ml-2"></i></button>
                                            <%
                                                Else
                                            %>
                                            <button type="button" class="btn btn-success" data-toggle="modal" data-target="#modal_edit_module_item_document_<%=i.id.ToString %>"><i class="icon-magazine  ml-2"></i></button>
                                            <%
                                                End If %>

                                            <div id="modal_edit_module_item_document_<%=i.id.ToString %>" class="modal fade" tabindex="-1">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header">
                                                            <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Edit Document Template : <%=i.name %> </h5>
                                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                        </div>

                                                        <div class="modal-body">
                                                            <div class="form-group">
                                                                <label>Available Fields</label>
                                                                <select class="form-control" id="fields-<%=i.id.ToString %>">
                                                                    <%
                                                                        For Each iii In i.module.module_items
                                                                    %>
                                                                    <option value="[<%=iii.module.database_table %>_<%=iii.database_column %>]"><%=iii.module.name %> - <%=iii.name %></option>

                                                                    <%
                                                                        If iii.module.module_type_id = 4 Then
                                                                            Try

                                                                            Catch ex As Exception

                                                                            End Try
                                                                        End If %>

                                                                    <%
                                                                        Next

                                                                    %>
                                                                </select>

                                                            </div>
                                                            <div style="text-align: center;">
                                                                <button onclick="insertAtEditor();" class="btn btn-primary"><i class="icon-arrow-down7"></i>INSERT</button>
                                                                <script type="text/javascript">
                                                                    function insertAtEditor() {
                                                                        $('.summernote').summernote('editor.insertText', document.getElementById("fields-<%=i.id.ToString %>").value);
                                                                    }
                                                                </script>
                                                                <br />
                                                                <br />
                                                            </div>
                                                            <%=BSAB_Regulat.BuilderHelper.Form(db.module_pages.Single(Function(f) f.id = 30145), i.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, BSAB_Regulat.DatabaseHelp.GetModuleData(db.modules.Single(Function(f) f.id = 10), i.id.ToString), hiddens) %>
                                                        </div>

                                                        <div class="modal-footer">
                                                            <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                                            <button class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Save</button>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>


                                            <%
                                                End If %>

                                            <%If i.control_types.name = "SUB-MODULE" And Not i.foreign_module_id Is Nothing Then
                                            %>
                                            <%=BSAB_Regulat.BuilderHelper.Link("Build", "ModuleBuilder/?id=" & i.foreign_module_id.ToString, "btn btn-light", "icon-menu3") %>
                                            <%
                                                End If %>
                                           
                                        </td>
                                        <td><%=i.sort_order.ToString %></td>
                                        <td>
                                            <% If deploy Then
                                                                            %>
                                            <label class="btn btn-danger"><%=i.name %></label>
                                            <%
                                                Else
                                                    %>
                                            <label class="btn btn-success"><%=i.name %></label>
                                            <%
                                                End If %> 
                                            
                                        </td>
                                        <td>
                                            <%=i.control_types.name %>
                                        </td>
                                        <td>
                                            <%=i.data_types.name %>
                                        </td>


                                    </tr>
                                    <%
                                        Next %>
                                </tbody>
                                <tfoot>
                                    <tr>
                                        <th colspan="">
                                            <%If m.module_type_id <> 1 Then
                                            %>

                                            <% If deploy Then
                                                    %>
                                            >> Please Deploy
                                                    <%
                                                        End If %>

                                            <%=BSAB_Regulat.BuilderHelper.ActionButton("Deploy Schema", "deploy-module", m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri)  %></th>
                                        <%
                                            End If %>

                                        <th colspan=""><%=BSAB_Regulat.BuilderHelper.ActionButton("Auto Sort", "auto-sort-module-item", m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri)  %></th>
                                    </tr>
                                </tfoot>

                            </table>
                        </div>
                    </div>

                    <div class="card">
                        <div class="table-responsive">
                            <table class="table text-nowrap">
                                <thead>
                                    <tr>
                                        <th></th>
                                        <th>Name</th>
                                        <th>Page Type</th>
                                    </tr>
                                </thead>
                                <tbody>

                                    <%For Each i In m.module_pages
                                    %>
                                    <tr>
                                        <td>
                                            <%
                                                Dim hiddens As New List(Of BSAB_Regulat.FormValue)
                                                hiddens.Add(New BSAB_Regulat.FormValue("module_id", m.id))
                                            %>
                                            <%=BSAB_Regulat.BuilderHelper.ModalForm(db.modules.Single(Function(f) f.id = 10020).module_pages.First(Function(f) f.page_type_id = 2), "Edit: " & i.name, "_edit_module_item_" & i.id, "edit_module_item_" & i.id, HttpContext.Current.Request.Url.AbsoluteUri, "Edit", "icon-pencil", "btn btn-light btn-xs", BSAB_Regulat.DatabaseHelp.GetModuleData(db.modules.Single(Function(f) f.id = 10020), i.id.ToString), hiddens, Nothing) %>

                                            <%If m.module_type_id <> 1 Then
                                            %>
                                            <%=BSAB_Regulat.BuilderHelper.ActionButton("Copy", "copy-module-page", i.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri) %>
                                            <%=BSAB_Regulat.BuilderHelper.ActionButton("Delete", "delete-module-page", i.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri) %>
                                            <%
                                                End If %>

                                            <% If i.type = "MODAL-ACTION" Then
                                            %>
                                            <%=BSAB_Regulat.BuilderHelper.ModalForm(db.module_pages.Single(Function(f) f.id = 10133), "Edit: " & i.name, "_edit_p_item_" & i.id, "edit_p_item_" & i.id, HttpContext.Current.Request.Url.AbsoluteUri, "Edit", "icon-pencil", "btn btn-light btn-xs", BSAB_Regulat.DatabaseHelp.GetModuleData(db.modules.Single(Function(f) f.id = 10020), i.id.ToString), hiddens, Nothing) %>

                                            <%

                                                End If %>
                                           
                                        
                                        </td>
                                        <td><%=i.name %></td>
                                        <td><%=i.page_types.name %></td>


                                    </tr>
                                    <%
                                        Next %>
                                </tbody>

                            </table>
                        </div>
                    </div>
                    <!-- /traffic sources -->

                </div>


            </div>

            <%
                Else %>
            <div class="row">

                <div class="table-responsive">
  <%--                  <%=BSAB_Regulat.BuilderHelper.ShowTable(m.module_pages.Single(Function(f) f.name = "Module Builder - List"), m.id.ToString, HttpContext.Current.Request.Url.AbsoluteUri, DatabaseHelp.GetModuleDataWhere(m, "module_type_id = 2")) %>
             --%>       
                    <table class="table  no-wrap  table-striped table-hover table-framed table datatable-button-html5-columns">
                        <thead>
                            <tr>
                                <th></th>
                                <th>Name</th>
                                <th>Type</th>
                                <th>Description</th>
                            </tr>
                        </thead>
                        <tbody>
                            <%For Each m In db.modules.Where(Function(f) f.module_type_id <> 4).OrderBy(Function(f) f.name)
                            %>
                            <tr>
                                <td>
                                    <a href="ModuleBuilder.aspx?id=<%=m.id %>" class="btn bg-success-400">Build</a>
                                    <%
                        If m.module_type_id <> 1 Then
                                            %>
                                    <% =BSAB_Regulat.BuilderHelper.ActionButton("", "delete-module", m.id, HttpContext.Current.Request.Url.AbsoluteUri, "btn btn-danger btn-xs", "icon-bin") %>
                                
                                    <%
                        End If
                                        %>
                                    </td>
                                <td>
                                    <%=m.name %>

                                </td>
                                <td>
                                    <%=m.module_types.module_type_name %>
                                </td>
                                <td>
                                    <p class="mb-3"><%=m.description %></p>
                                </td>
                            </tr>

                            <%
                        Next %>
                        </tbody>
                    </table>
                </div>


            </div>

            <%End If %>
        </div>

        <div class="card-body">

            <%if m.module_type_id <> 1 Then
            %>

            <%
                End If %>
        </div>
    </div>
    <%If edit Then
    %>

    <button type="button" class="btn btn-light" data-toggle="modal" data-target="#modal_add_module_page">Add Module Page <i class="icon-add ml-2"></i></button>

    <div class="mb-3">
        <ul class="nav nav-tabs nav-tabs-highlight  mb-0">
            <%Dim count = 0 %>
            <%For Each p In m.module_pages
            %>
            <li class="nav-item"><a href="#tab-page-<%=p.id.ToString %>" class="nav-link  <%If count = 0 Then %> show active<% End If %>" data-toggle="tab"><%=p.name %></a></li>
            <%
                    count = count + 1
                Next %>
        </ul>

        <div class="tab-content card card-body border-top-0 rounded-top-0 mb-0">
            <%count = 0 %>
            <%For Each p In m.module_pages
            %>
            <div class="tab-pane fade <%If count = 0 Then %>active show <% End If %>" id="tab-page-<%=p.id.ToString %>">
                
                <button type="button" class="btn btn-light" data-toggle="modal" data-target="#inherit_<%=p.id %>">Inherit<i class="icon-paint-format ml-2"></i></button>
                <%=BSAB_Regulat.BuilderHelper.ActionButton("Auto Sort", "auto-sort-page", p.id, HttpContext.Current.Request.Url.AbsoluteUri, "btn btn-light", "icon-sort-numeric-asc ") %>
                <%
                    Dim h As New List(Of BSAB_Regulat.FormValue)
                    h.Add(New BSAB_Regulat.FormValue("module_page_id", p.id))
                    h.Add(New BSAB_Regulat.FormValue("type", "MODULE"))
                %>
                <%= BSAB_Regulat.BuilderHelper.ModalForm(db.module_pages.Find(40322), "Add Item", "Add_Item_" & p.id, "Add_Item_" & p.id, HttpContext.Current.Request.Url.AbsoluteUri, "Add Item", "icon-add", "btn btn-light", Nothing, h, Nothing, True, False, False)  %>

                <%
                       Dim edit_table = db.module_pages.Single(Function(f) f.id = 10007)%>

                <% BSAB_Regulat.BuilderHelper.EditTable2(edit_table, edit_table.id.ToString, "", Response, BSAB_Regulat.DatabaseHelp.GetAllModuleData(edit_table.module, " WHERE module_page_id = " & p.id.ToString & " ", 0, " ORDER BY row")) %>
            </div>
            <%
                    count = count + 1
                Next %>
        </div>
    </div>
    <%
                       End If %>
    <%If edit Then
    %>
            <%For Each p In m.module_pages
            %>
             <div id="inherit_<%=p.id %>" class="modal fade" tabindex="-1">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Inherit</h5>
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                            </div>

                            <div class="modal-body">
                                

                                <div class="control-group">
                                    <label>Inherit What</label>
                                    <select id="what-<%=p.id %>" class="form-control" name="inherit">
                                        <option>-- Select --</option>
                                        <option>Layout</option>
                                        <option>Control</option>
                                        <option>Visibility</option>
                                    </select>
                                </div>

                                <div class="control-group">
                                    <label>Inherit From which page</label>
                                    <select id="from-<%=p.id %>" class="form-control" name="inherit">
                                        <option>-- Select --</option>
                                        <% For Each pp In m.module_pages.Where(Function(f) f.id <> p.id)
                                                %>
                                        <option value="<%=pp.id.ToString %>"><%=pp.name %></option>
                                        <%
                       Next %>
                                    </select>
                                </div>

                            </div>

                            <div class="modal-footer">
                                <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                                <a href="javascript: inheritPage('<%=p.id %>');" class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Save</a>
                            </div>
                            <script>
                                function inheritPage(id) {
                                    location.href = 'Action?action=inherit&what=' + document.getElementById('what-' + id).value + '&from='+document.getElementById('from-'+id).value + '&page='+id + '&return_url=<%=HttpContext.Current.Request.Url.AbsoluteUri %>'
                                }
                            </script>
                        </div>
                    </div>
                </div>
            <%
                       Next %>
    <div id="modal_add_item" class="modal fade" tabindex="-1">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Add Module Item</h5>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>

                <div class="modal-body">
                    <%
                        Dim hiddens As List(Of BSAB_Regulat.FormValue) = New List(Of BSAB_Regulat.FormValue)
                        hiddens.Add(New BSAB_Regulat.FormValue("module_id", m.id))

                    %>
                    <%= BSAB_Regulat.BuilderHelper.Form(db.modules.Single(Function(f) f.id = 10).module_pages.Single(Function(f) f.page_type_id = 1), "_add_item", HttpContext.Current.Request.Url.AbsoluteUri, Nothing, hiddens) %>
                </div>

                <div class="modal-footer">
                    <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                    <button class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Save</button>
                </div>
            </div>
        </div>
    </div>
    <div id="modal_add_module_page" class="modal fade" tabindex="-1">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Add Module Page</h5>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>

                <div class="modal-body">
                    <%
                        hiddens = New List(Of BSAB_Regulat.FormValue)
                        hiddens.Add(New BSAB_Regulat.FormValue("module_id", m.id))

                    %>
                    <%= BSAB_Regulat.BuilderHelper.Form(db.module_pages.Single(Function(f) f.id = 10044), "_add_module_page", HttpContext.Current.Request.Url.AbsoluteUri, Nothing, hiddens) %>
                </div>

                <div class="modal-footer">
                    <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                    <button class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Save</button>
                </div>
            </div>
        </div>
    </div>
    <%
                       Else
    %>
    <div id="modal_add_module" class="modal fade" tabindex="-1">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title"><i class="icon-menu7 mr-2"></i>&nbsp;Add Module </h5>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>

                <div class="modal-body">

                    <%= BSAB_Regulat.BuilderHelper.Form(db.modules.Single(Function(f) f.id = 1).module_pages.Single(Function(f) f.page_type_id = 1), "_add_module", HttpContext.Current.Request.Url.AbsoluteUri, Nothing, Nothing) %>
                </div>

                <div class="modal-footer">
                    <button class="btn btn-link" data-dismiss="modal"><i class="icon-cross2 font-size-base mr-1"></i>Close</button>
                    <button class="btn bg-primary"><i class="icon-checkmark3 font-size-base mr-1"></i>Save</button>
                </div>
            </div>
        </div>
    </div>
    <%
        End If %>
</asp:Content>
