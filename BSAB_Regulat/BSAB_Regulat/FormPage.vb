

Imports System.Web

Public Class FormPage
    Inherits System.Web.UI.Page
    Public id As Guid
    Public formSubmissionVersion As form_submission_versions
    Public formSubmission As List(Of SubmittedForms)
    Public formData As form_submission_data
    Public formStatus As form_status
    Public formType As form
    Public creator As user
    Public entity As entity
    Public entityGroup As entity_groups
    Public db As New BSABEntities
    Public statusStyle As String
    Public statusMessage As String
    Public UserLoginProfile As UserLoginProfile

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            id = Guid.Parse(Request.QueryString("id").ToUpper)

            UserLoginProfile = Helper.GetUserLoginProfile(db)
            Dim ffss = db.form_submissions.Where(Function(f) f.form = id And f.is_deleted = False).ToList
            formType = db.forms.Single(Function(f) f.id = id)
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

        Catch ex As Exception

        End Try
    End Sub

End Class
Public Class SubmittedForms
    Public formSubmission As form_submissions
    Public formSubmissionVersion As form_submission_versions
    Public form As form
    Public formStatus As form_status
    Public entity As entity
End Class