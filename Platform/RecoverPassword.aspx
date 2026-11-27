<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="RecoverPassword.aspx.vb" Inherits="BSAB_Regulat.RecoverPasswordPage" %>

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
	<div class="page-content login-cover">

		<!-- Main content -->
		<div class="content-wrapper">

			<!-- Inner content -->
			<div class="content-inner">

				<!-- Content area -->
				<div class="content d-flex justify-content-center align-items-center">

					<% If Not Session("msg") Is Nothing And Session("msg") = "recovered" Then
							%>
										<!-- Login form -->
					<form id="login-form" class="login-form wmin-sm-400" action="" enctype="multipart/form-data" method="post"  >
						<div class="card mb-0">
							<ul class="nav nav-tabs nav-justified bg-light rounded-top mb-0">
								<li class="nav-item"><a href="#login-tab1" class="nav-link border-y-0 border-left-0 active" data-toggle="tab"><h6 class="my-1">Recover Password</h6></a></li>
							</ul>

							<div class="tab-content card-body">
								<div class="tab-pane fade show active" id="login-tab1">
									<div class="text-center mb-3">
										<a href="Default" class="d-inline-block">
                <img src="Action?action=view-image&param=<%=BSAB_Regulat.Application.SystemSetting.logo %>" alt="">
            </a>
										<h5 class="mb-0">Recover your password</h5>
										<span class="d-block text-muted">Enter your email address</span>
									</div>
									<input type="hidden" name="operation" value="login" />
									<input type="hidden" name="return_url" value="<%=Request.QueryString("return_url") %>" id="return_url"/>
 									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="password" class="form-control" placeholder="Password" name="Password" required>
										<div class="form-control-feedback">
											<i class="icon-lock2 text-muted"></i>
										</div>
									</div>
									<div class="form-group form-group-feedback form-group-feedback-left">
										<input type="password" class="form-control" placeholder="Confirm Password" name="Password2" required>
										<div class="form-control-feedback">
											<i class="icon-lock2 text-muted"></i>
										</div>
									</div>


									<div class="form-group">
										<button type="submit" class="btn btn-primary btn-block">Make Password</button>
									</div>
                                    <div class="form-group">
										Or <a href="Login" class="ml-auto"> Sign In</a>
									</div>
									
								</div>

								
							</div>
						</div>
					</form>
					<!-- /login form -->

			
					
					<%
						End If

							%>
					
					<% If Not Session("msg") Is Nothing And Session("msg") = "not-found" Then
							%>
										<!-- Login form -->
					<form id="login-form" class="login-form wmin-sm-400" action="" enctype="multipart/form-data" method="post"  >
						<div class="card mb-0">
							<ul class="nav nav-tabs nav-justified bg-light rounded-top mb-0">
								<li class="nav-item"><a href="#login-tab1" class="nav-link border-y-0 border-left-0 active" data-toggle="tab"><h6 class="my-1">Recover Password</h6></a></li>
							</ul>

							<div class="tab-content card-body">
								<div class="tab-pane fade show active" id="login-tab1">
									<div class="text-center mb-3">
										<a href="Default" class="d-inline-block">
                <img src="Action?action=view-image&param=<%=BSAB_Regulat.Application.SystemSetting.logo %>" alt="">
            </a>
										<h5 class="mb-0">Password recovery failure</h5>
									</div>
									
                                    <div class="form-group">
										<a href="Login" class="ml-auto">Sign In</a>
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

	<%
		Session.Remove("msg")

		%>
</body>
</html>
