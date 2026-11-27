<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="AccessDenied.aspx.vb" Inherits="BSAB_Regulat.SelectProfilePage" %>

<!DOCTYPE html>
<html lang="en">
<head>
	<meta charset="utf-8">
	<meta http-equiv="X-UA-Compatible" content="IE=edge">
	<meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
	<title>Access Denied - <%=BSAB_Regulat.Application.SystemSetting.application_name %></title>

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

					<!-- Container -->
					<div class="flex-fill">

						<!-- Error title -->
						<div class="text-center mb-4">
							<img src="../../../assets/images/error_bg.svg" class="img-fluid mb-3" height="230" alt="">
							<h1 class="display-3 fw-semibold lh-1 mb-3">403</h1>
							<h6 class="w-md-25 mx-md-auto">Oops, an error has occurred. <br> Access to this resource on the server is denied.</h6>
						</div>
						<!-- /error title -->


						<!-- Error content -->
						<div class="text-center">
							<a href="Default.aspx" class="btn btn-primary">
								<i class="ph-house me-2"></i>
								Return to Home Page
							</a>
						</div>
						<!-- /error wrapper -->

					</div>
					<!-- /container -->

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
</body>
</html>
