
Imports System.Net.Mail
Imports System.Web
Imports System.Web.UI
Public Class RecoverPasswordPage
    Inherits System.Web.UI.Page

    Public my As New BSAB_Regulat.BSABEntities

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim token = Request.QueryString("token")

        If Request.HttpMethod = "POST" Then

            Dim emailAddress As String = Request.Form("Username")

            Try
                Dim user = my.users.Where(Function(f) f.token = token).First

                'my.SaveChanges()

                'Session("Login") = "1"
                'Session("UserID") = user.id
                'Session("CURRENT_USER_ID") = user.id
                'Session("UserName") = user.email_address
                'Session("User") = user
                'Session("ROLES") = user.roles
                'Session("CURRENT_USER_ROLES") = user.roles

                '' Response.Redirect("ForgotPassword")
                Session("msg") = "recovered"
            Catch ex As Exception
                Session("msg") = "not-found"
                '' Response.Redirect("ForgotPassword")
            End Try
            ''Response.Flush()

        Else
            Try
                Dim user = my.users.Where(Function(f) f.token = token).First

                'my.SaveChanges()

                'Session("Login") = "1"
                'Session("UserID") = user.id
                'Session("CURRENT_USER_ID") = user.id
                'Session("UserName") = user.email_address
                'Session("User") = user
                'Session("ROLES") = user.roles
                'Session("CURRENT_USER_ROLES") = user.roles

                '' Response.Redirect("ForgotPassword")
                Session("msg") = "recovered"
            Catch ex As Exception
                Session("msg") = "not-found"
                '' Response.Redirect("ForgotPassword")
            End Try
            ''Response.Flush()

        End If
    End Sub

End Class