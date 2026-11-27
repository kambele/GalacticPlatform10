
Imports System.Web
Imports System.Web.UI
Public Class SelectProfilePage
    Inherits System.Web.UI.Page

    Public my As New BSAB_Regulat.BSABEntities
    Public profiles As List(Of UserLoginProfile)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Helper.IsLoggedIn Then
            If Request.HttpMethod = "POST" Then

                Dim userProfile As String = Request.Form("UserProfile")
                Session("USER_PROFILE_ID") = userProfile
                If Not Request.Form("return_url") Is Nothing And Request.Form("return_url") <> "" Then
                    Response.Redirect(Request.Form("return_url"))
                Else
                    Response.Redirect("default")
                End If
            Else
                Dim userId = CInt(Session("CURRENT_USER_ID"))
                profiles = New List(Of UserLoginProfile)
                For Each up In my.user_profiles.Where(Function(f) f.user = userId)
                    Dim p As New UserLoginProfile
                    p.user = my.users.Single(Function(f) f.id = up.user)
                    p.userProfile = up
                    p.entity = my.entities.Single(Function(f) f.id = up.entity)

                    profiles.Add(p)
                Next


                If profiles.Count = 0 Then
                    Response.Redirect("CreateProfile")
                ElseIf profiles.Count = 1 Then
                    Session("USER_PROFILE_ID") = profiles(0).userProfile.id
                    If Not Request.QueryString("return_url") Is Nothing And Request.QueryString("return_url") <> "" Then
                        Response.Redirect(Request.QueryString("return_url"))
                    Else
                        Response.Redirect("default")
                    End If
                Else

                End If

            End If
        Else
            Response.Redirect("Login")
        End If

    End Sub

End Class

Public Class UserLoginProfile
    Public user As user
    Public userProfile As user_profiles
    Public entity As entity
    Public forms As List(Of form)
    Public portalForms As List(Of form)
    Public formSubmissions As List(Of FormSubmissionPack)
End Class

Public Class FormSubmissionPack
    Public formSubmission As form_submissions
    Public formSubmissionVersion As form_submission_versions
    Public formSubmissionData As form_submission_data
    Public form As form
    Public entity As entity
End Class