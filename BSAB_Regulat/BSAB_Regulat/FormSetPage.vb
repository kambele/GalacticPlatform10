

Imports System.Data.SqlClient
Imports System.Web

Public Class FormSetPage
    Inherits System.Web.UI.Page


    Public id As Integer
    Public formSubmissionVersion As form_submission_versions
    Public formSubmission As form_submissions
    Public formData As form_submission_data
    Public formStatus As form_status
    Public formType As form
    Public creator As user
    Public entity As entity
    Public entityGroup As entity_groups
    Public db As New BSABEntities
    Public statusStyle As String
    Public statusMessage As String
    Public IsReadOnly As Boolean
    Public UserLogginProfile As UserLoginProfile
    Public mainModule As [module]
    Public mainModuleDataID As String
    Public fm As form

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            id = CInt(Request.QueryString("id"))
            Dim fmid = Guid.Parse(Request.QueryString("formsetid").ToUpper)

            fm = db.forms.Single(Function(f) f.id = fmid)
            formSubmission = db.form_submissions.Single(Function(f) f.id = id)
            formType = db.forms.Single(Function(f) f.id = formSubmission.form)
            IsReadOnly = False
            formSubmissionVersion = db.form_submission_versions.Where(Function(f) f.form_submission = formSubmission.id And f.is_deleted = False).OrderByDescending(Function(f) f.id).First
            If Not formType.module Is Nothing Then
                Try
                    mainModule = db.modules.Single(Function(f) f.id = formType.module)
                    Dim dd = db.form_submission_data.Where(Function(f) f.form = formType.id And f.form_module = mainModule.id And f.submission_version = formSubmissionVersion.id).First
                    mainModuleDataID = dd.data
                Catch ex As Exception

                End Try

            End If

        Catch ex As Exception
            Response.Write(ex.Message)
            Response.Write(ex.StackTrace)
        End Try


    End Sub

End Class