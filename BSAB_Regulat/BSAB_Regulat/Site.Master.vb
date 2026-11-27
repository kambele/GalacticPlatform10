Imports System.Web
Imports System.Web.UI

Public Class SiteMaster
    Inherits MasterPage

    Public db As New BSAB_Regulat.BSABEntities
    Public Shadows user As BSAB_Regulat.user
    Public roles_name As List(Of String)
    Public UserLoginProfile As UserLoginProfile
    Public edit_entity_page As module_pages

    Protected Sub Page_Init(sender As Object, e As EventArgs)


        'If Not Session("UserID") Is Nothing Then
        '    AddHandler Page.PreLoad, AddressOf master_Page_PreLoad
        'Else
        '    Response.Redirect("~/Account/Logout")
        'End If


    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

        If Not Helper.IsLoggedIn Then
            Response.Redirect("Login?return_url=" & HttpContext.Current.Request.Url.AbsoluteUri)
        Else
            Dim id = CInt(HttpContext.Current.Session("UserID"))
            user = db.users.Find(id)

            If Not Helper.IsAdmin(db) Then
                If Helper.HasUserProfile() Then
                    edit_entity_page = db.module_pages.Single(Function(f) f.name = "My Firm Profile")
                    UserLoginProfile = Helper.GetUserLoginProfile(db)
                End If

            End If
        End If
    End Sub
End Class