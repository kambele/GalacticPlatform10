Imports System.Web
Imports System.Web.UI

Public Class _Default
    Inherits Page


    Public db As New BSAB_Regulat.BSABEntities
    Public UserLoginProfile As UserLoginProfile
    Public formSubmission As List(Of SubmittedForms)
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load


        If Not Helper.IsAdmin(db) Then
            If Not HttpContext.Current.Session("USER_PROFILE_ID") Is Nothing Then
                Dim upid = CInt(HttpContext.Current.Session("USER_PROFILE_ID"))
                Dim up = db.user_profiles.Single(Function(f) f.id = upid)

                UserLoginProfile = New UserLoginProfile()
                UserLoginProfile.userProfile = up
                UserLoginProfile.user = db.users.Single(Function(f) f.id = up.user)
                UserLoginProfile.entity = db.entities.Single(Function(f) f.id = up.entity)
                UserLoginProfile.forms = db.forms.Where(Function(f) f.entity = up.entity And f.is_deleted = False And f.type = 2).ToList
                UserLoginProfile.portalForms = db.forms.Where(Function(f) f.is_deleted = False And f.type = 2 And f.status = "Active" And f.is_portal).ToList
                UserLoginProfile.formSubmissions = New List(Of FormSubmissionPack)
                For Each fs In db.form_submissions.Where(Function(f) f.entity = UserLoginProfile.entity.id And f.is_deleted = False)
                    Dim s As New FormSubmissionPack
                    s.form = db.forms.Single(Function(f) f.id = fs.form)
                    s.formSubmission = fs
                    s.formSubmissionVersion = db.form_submission_versions.Where(Function(f) f.form_submission = fs.id).OrderByDescending(Function(f) f.date_created).First
                    s.entity = db.entities.Single(Function(f) f.id = fs.entity)
                    UserLoginProfile.formSubmissions.Add(s)

                Next

                Dim ffss = db.form_submissions.Where(Function(f) f.entity = UserLoginProfile.entity.id And f.is_deleted = False).ToList

                formSubmission = New List(Of SubmittedForms)
                For Each fs In ffss
                    Dim s As New SubmittedForms
                    s.formSubmission = fs
                    s.entity = db.entities.Single(Function(f) f.id = fs.entity)
                    s.form = db.forms.Single(Function(f) f.id = fs.form)
                    s.formStatus = db.form_status.Single(Function(f) f.id = fs.status)
                    s.formSubmissionVersion = db.form_submission_versions.Where(Function(f) f.form_submission = fs.id And f.status = fs.status).OrderByDescending(Function(f) f.date_created).First
                    formSubmission.Add(s)
                Next



                Session("UserLoginProfile") = UserLoginProfile
            Else
                Response.Redirect("SelectProfile?return_url=" & HttpContext.Current.Request.Url.AbsoluteUri)
            End If

        End If

    End Sub
End Class