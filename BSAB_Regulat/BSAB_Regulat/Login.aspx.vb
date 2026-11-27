
Imports System.Web
Imports System.Web.UI
Public Class LoginPage
    Inherits System.Web.UI.Page

    Public my As New BSAB_Regulat.BSABEntities
    Public UserLoginProfile As UserLoginProfile
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Request.HttpMethod = "POST" Then
            Dim emailAddress As String = Request.Form("Username")
            Dim password As String = Request.Form("Password")
            Dim hashed = BSAB_Regulat.Helper.GetHash(password).ToUpper
            Dim loggedIn = False
            Try
                Dim user = my.users.Where(Function(f) f.email_address = emailAddress And f.password_hash = hashed).First
                user.last_login = Date.Now
                my.SaveChanges()
                Session("Login") = "1"
                Session("UserID") = user.id
                Session("CURRENT_USER_ID") = user.id
                Session("UserName") = user.email_address
                Session("User") = user
                Session("ROLES") = user.roles
                Session("CURRENT_USER_ROLES") = user.roles


                loggedIn = True



            Catch ex As Exception
                loggedIn = False
            End Try

            If loggedIn Then


                If Not Request.QueryString("return_url") Is Nothing And Request.QueryString("return_url") <> "" Then
                    Response.Redirect("SelectProfile?return_url=" & Request.QueryString("return_url"))
                Else
                    Response.Redirect("SelectProfile")
                End If


            End If

        End If
    End Sub

End Class