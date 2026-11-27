<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Register.aspx.vb" Inherits="BSAB_Regulat.RegisterPage" %>

<!DOCTYPE html>
<html lang="en">
<head>
	<meta charset="utf-8">
	<meta http-equiv="X-UA-Compatible" content="IE=edge">
	<meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
	<title>Login - <%=BSAB_Regulat.Application.SystemSetting.application_name %></title>

	<!-- Global stylesheets -->
	<link href="https://fonts.googleapis.com/css?family=Roboto:400,300,100,500,700,900" rel="stylesheet" type="text/css">
	<link href="Content/Template/global_assets/css/icons/icomoon/styles.min.css" rel="stylesheet" type="text/css">
	<link href="Content/all.min.css" rel="stylesheet" type="text/css">
	<!-- /global stylesheets -->

	<!-- Core JS files -->
	<script src="Content/Template/global_assets/js/main/jquery.min.js"></script>
	<script src="Content/Template/global_assets/js/main/bootstrap.bundle.min.js"></script>
	
    <script src="Content/Template/global_assets/js/plugins/notifications/jgrowl.min.js"></script>
    <script src="Content/Template/global_assets/js/plugins/notifications/sweet_alert.min.js"></script>
	<!-- /core JS files -->

	<!-- Theme JS files -->
	<!-- /theme JS files -->

</head>

<body>

	<!-- Page content -->
	<div class="page-content login-cover" style="background-image: url(banner_sample.jpg)">

		<!-- Main content -->
		<div class="content-wrapper">

			<!-- Inner content -->
			<div class="content-inner">

				<!-- Content area -->
				<div class="content d-flex justify-content-center align-items-center">
					<%

						If Session("msg") Is Nothing Then
							%>
							<!-- Login form -->
					<form id="login-form" class="login-form wmin-sm-400" action="" enctype="multipart/form-data" method="post"  >
						<div class="card mb-0">
							<ul class="nav nav-tabs nav-justified bg-light rounded-top mb-0">
								<li class="nav-item"><a href="#login-tab1" class="nav-link border-y-0 border-left-0 active" data-toggle="tab"><h6 class="my-1">Sign Up</h6></a></li>
							</ul>

							<div class="tab-content card-body">
								<div class="tab-pane fade show active" id="login-tab1">
									<div class="text-center mb-3">
										<a href="Default" class="d-inline-block">
                <img style="width: 100%;" src="Action?action=view-image&param=<%=BSAB_Regulat.Application.SystemSetting.logo %>" alt="">
            </a>
										<h5 class="mb-0">Register an account</h5>
										<span class="d-block text-muted">Fill in form below</span>
									</div>
									<input type="hidden" name="operation" value="login" />
									<input type="hidden" name="return_url" value="<%=Request.QueryString("return_url") %>" id="return_url"/>

									<% If not Session("ErrorMsg") Is Nothing Then
											%>
									<div class="form-group form-group-feedback form-group-feedback-left text-center">
										<span class="d-block text-danger"><%=Session("ErrorMsg") %></span>
									</div>
									<%
										End If%>
									


									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="text" class="form-control" placeholder="First Name" name="first_name" required value="<%=Request.Form("first_name") %>">
										<div class="form-control-feedback">
											<i class="icon-user text-muted"></i>
										</div>
									</div>
 									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="text" class="form-control" placeholder="Last Name" name="last_name" required value="<%=Request.Form("last_name") %>">
										<div class="form-control-feedback">
											<i class="icon-user text-muted"></i>
										</div>
									</div>
									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="text" class="form-control" placeholder="Contact Number" name="contact_number" required value="<%=Request.Form("contact_number") %>">
										<div class="form-control-feedback">
											<i class="icon-user text-muted"></i>
										</div>
									</div>

 									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="text" class="form-control" placeholder="Email Address" name="email_address" required value="<%=Request.Form("email_address") %>">
										<div class="form-control-feedback">
											<i class="icon-user text-muted"></i>
										</div>
									</div>

									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="password" class="form-control" placeholder="Password" name="Password" required value="<%=Request.Form("Password") %>">
										<div class="form-control-feedback">
											<i class="icon-lock2 text-muted"></i>
										</div>
									</div>

									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="password" class="form-control" placeholder="Confirm Password" name="Password2" required value="<%=Request.Form("Password2") %>">
										<div class="form-control-feedback">
											<i class="icon-lock2 text-muted"></i>
										</div>
									</div>


									<div class="form-group">
										<button type="submit" class="btn btn-primary btn-block">Register</button>
									</div>
                                    <div class="form-group">
										Already having an account?<a href="Login" class="ml-auto"> Login</a>
									</div>
									
								</div>

								
							</div>
						</div>
					</form>
					<!-- /login form -->
							<%
								End If
						%>
			
					<%

						If not Session("msg") Is Nothing And Session("msg") = "registered" Then
							%>
							<!-- Login form -->
					<form id="login-form" class="login-form wmin-sm-400" action="" enctype="multipart/form-data" method="post"  >
						<div class="card mb-0">
							<ul class="nav nav-tabs nav-justified bg-light rounded-top mb-0">
								<li class="nav-item"><a href="#login-tab1" class="nav-link border-y-0 border-left-0 active" data-toggle="tab"><h6 class="my-1">Sign Up</h6></a></li>
							</ul>

							<div class="tab-content card-body">
								<div class="tab-pane fade show active" id="login-tab1">
									<div class="text-center mb-3">
										<a href="Default" class="d-inline-block">
                <img src="Action?action=view-image&param=<%=BSAB_Regulat.Application.SystemSetting.logo %>" alt="">
            </a>
										<h5 class="mb-0">Account Registration</h5>
										<span class="d-block text-muted">Hello ,your account has been successfully created. You will receive an activation email, follow the link to activate your account.</span>
									 <div class="form-group">
										<a href="Login" class="ml-auto"> Login</a>
									</div>
									
									</div>
									
                                   
									
								</div>

								
							</div>
						</div>
					</form>
					<!-- /login form -->
							<%
								End If
						%>
				</div>
				<!-- /content area -->

			</div>
			<!-- /inner content -->

		</div>
		<!-- /main content -->

	</div>
	<!-- /page content -->
	<%If Not Session("SweetStatus") Is Nothing Then
    %>
    <script>
        $(document).ready(function () {
            Swal.fire({

                icon: '<%=Session("SweetStatus") %>',
                title: '<%=Session("SweetMessage") %>',
                showConfirmButton: false,
                timer: 1500
            })
        });




    </script>
    <%
			Session.Remove("SweetStatus")
			Session.Remove("SweetMessage")
		End If %>

	<% Session.RemoveAll() %>
</body>
</html>
