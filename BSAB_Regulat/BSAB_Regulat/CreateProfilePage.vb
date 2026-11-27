
Imports System.Web
Imports System.Web.UI
Public Class CreateProfilePage
    Inherits System.Web.UI.Page

    Public db As New BSAB_Regulat.BSABEntities
    Public profiles As List(Of UserLoginProfile)
    Public add_entity_page As module_pages

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        add_entity_page = db.modules.Single(Function(f) f.name = "Entities").module_pages.FirstOrDefault(Function(f) f.page_type_id = 1)
        If Not Session("CURRENT_USER_ID") Is Nothing Then

            If Helper.IsAdmin(db) Then
                Response.Redirect("default")
            End If

        Else
            Response.Redirect("Login")
        End If

    End Sub

End Class