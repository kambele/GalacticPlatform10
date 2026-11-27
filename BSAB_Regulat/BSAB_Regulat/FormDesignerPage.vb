

Imports System.Web

Public Class FormDesignerPage
    Inherits System.Web.UI.Page


    Public id As Guid
    Public form As form
    Public formStatus As String
    Public db As New BSABEntities
    Public UserLoginProfile As UserLoginProfile
    Public formEdit As module_pages
    Public formRow As DataRow

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            id = Guid.Parse(Request.QueryString("id"))
            UserLoginProfile = Session("UserLoginProfile")
            form = db.forms.Single(Function(f) f.id = id And f.entity = UserLoginProfile.entity.id)

            If form.status = "Active" Then
                formStatus = "btn-success"
            End If
            If form.status = "In Draft" Then
                formStatus = "btn-primary"
            End If
            If form.status = "In-Active" Then
                formStatus = "btn-seconadry"
            End If

            formEdit = db.module_pages.Single(Function(f) f.name = "Form Designer")
            Dim data = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(formEdit.module, "id = '" & id.ToString & "'")
            formRow = data.Rows(0)

        Catch ex As Exception

        End Try


    End Sub

End Class