<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteRevised.Master" CodeBehind="CreateProfile.aspx.vb" Inherits="BSAB_Regulat.CreateProfilePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row">
        <div class="col-12">
            <div class="card">
                <div class="card-header header-elements-inline">
                    <h5 class="card-title">Create your profile
                    </h5>
                    <div class="header-elements">
                        <div class="list-icons">
                        </div>
                    </div>
                </div>
                <div class="card-body">
                    <p>You may create either an Individual or Company Profile, fill in the form below.</p>

                </div>


            </div>

             <div class="card-group-control card-group-control-right" id="accordion-control-right">

                <div class="card">
                    <div class="card-header header-elements-inline  border-left-3  rounded-left-0">
                        <h6 class="card-title">
                            <a data-toggle="collapse" class="text-body" href="#accordion-control-right-group"> <i class="<%=add_entity_page.icon%> ml-2"></i>  Create a Company or Individual Profile</a>

                        </h6>
                        <div class="header-elements">
                            <div class="list-icons">
                            </div>
                        </div>
                    </div>

                    <div class="card-group-control card-group-control-right" id="accordion-control-right-inner">

                        <div id="accordion-control-right-group" class="collapse  " data-parent="#accordion-control-right">

                            <div class="card-body">

                                <%=BSAB_Regulat.BuilderHelper.FormForm(add_entity_page, "CreateProfile", "Default", Nothing, Nothing, Nothing, False)%>
                            </div>
                        </div>
                    </div>

                </div>

            </div>
          
        </div>

    </div>




</asp:Content>
