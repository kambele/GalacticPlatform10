

Imports System.Web

Public Class Submissions
    Inherits System.Web.UI.Page

    Public m As [module]
    Public module_id As Integer
    Public data_id As Integer
    Public db As New BSABEntities
    Public edit As Boolean
    Public datatable As DataTable
    Public datatableStat As DataTable
    Public pg As module_pages
    Public total As Integer = 0

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



    End Sub

End Class