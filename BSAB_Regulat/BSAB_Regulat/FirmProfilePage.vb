

Imports System.Data.SqlClient
Imports System.Web

Public Class FirmProfilePage
    Inherits System.Web.UI.Page

    Public db As New BSABEntities
    Public data As DataRow
    Public m As [module]
    Public userProfile As user_profiles
    Public creator As user
    Public updator As user
    Public modulePages As List(Of module_pages)


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim userProfileId = CInt(Session("USER_PROFILE_ID"))

            userProfile = db.user_profiles.Single(Function(f) f.id = userProfileId)
            m = db.modules.Single(Function(f) f.name = "Entities")
            data = Helper.GetModuleData(m, "id = '" & userProfile.entity & "'").Rows(0)

            Try
                Dim creatorId = CInt(data("created_by").ToString)
                creator = db.users.Single(Function(f) f.id = creatorId)
            Catch ex As Exception

            End Try

            Try
                Dim updatorId = CInt(data("updated_by").ToString)
                updator = db.users.Single(Function(f) f.id = updatorId)
            Catch ex As Exception

            End Try

            modulePages = New List(Of module_pages)
            For Each p In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                modulePages.Add(p)
            Next



        Catch ex As Exception
            Response.Redirect("AccessDenied")
        End Try


    End Sub

End Class