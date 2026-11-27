
Imports System.Web
Imports System.Web.UI
Public Class RegisterPage
    Inherits System.Web.UI.Page

    Public my As New BSAB_Regulat.BSABEntities

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Request.HttpMethod = "POST" Then
            Dim email_address As String = Request.Form("email_address")
            Session("ErrorMsg") = ""
            If my.users.Where(Function(f) f.username = email_address).Count > 0 Then
                Session("ErrorMsg") = "Email address '" & email_address & "' is already taken. Please use a different email address.<br/>"
            End If
            If Request.Form("Password") <> Request.Form("Password2") Then
                Session("ErrorMsg") += "Password do not match.<br/>"
            End If
            If Session("ErrorMsg") = "" Then

                Dim first_name As String = Request.Form("first_name")
                Dim last_name As String = Request.Form("last_name")
                Dim contact_number As String = Request.Form("contact_number")
                'Dim email_address As String = Request.Form("email_address")
                Dim password As String = Request.Form("Password")
                Dim hashed = BSAB_Regulat.Helper.GetHash(password).ToUpper



                Try

                    Dim user As New user

                    user.first_name = first_name
                    user.last_name = last_name
                    user.mobile_number = contact_number
                    user.email_address = email_address
                    user.username = email_address
                    user.password_hash = hashed
                    user.last_login = Date.Now

                    user.date_created = Date.Now
                    user.is_deleted = False
                    user.login_attempts = 0
                    user.status = "Not Confirmed"
                    user.roles = "3"
                    my.users.Add(user)
                    my.SaveChanges()

                    'Session("Login") = "1"
                    'Session("UserID") = user.id
                    'Session("CURRENT_USER_ID") = user.id
                    'Session("UserName") = user.email_address
                    'Session("User") = user
                    'Session("ROLES") = user.roles
                    'Session("CURRENT_USER_ROLES") = user.roles
                    Session("msg") = "registered"
                    'Response.Redirect("")
                Catch ex As Exception
                    Session("msg") = "not-registered"
                    'Response.Redirect("")
                End Try
                ''Response.Flush()
            Else
                'Session("msg") = "not-registered"
            End If
            ''Response.Redirect("")


        End If
    End Sub

End Class