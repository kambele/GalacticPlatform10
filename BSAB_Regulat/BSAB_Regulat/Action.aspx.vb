Imports System.Data.SqlClient
Imports SelectPdf
Imports BSAB_Regulat
Imports BSAB_Regulat.Helper
Imports System.Configuration
Imports BSAB_Regulat.DatabaseHelp
Imports Newtonsoft.Json
Imports System.Net
Imports System.Text
Imports System.Net.Http
Imports System.IO

Public Class Action
    Inherits System.Web.UI.Page
    Public db As New BSABEntities
    Public p As module_pages
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            Dim action = Request.QueryString("action")
            Dim param = Request.QueryString("param")
            If action = "change-daterange" Then
                Session("ReportingStartDate") = Request.QueryString("start")
                Session("ReportingEndDate") = Request.QueryString("end")
                Response.Redirect(param)
            End If

            If action = "auto-sort-page" Then
                Dim pid = CInt(param)

                Dim page = db.module_pages.Find(pid)

                Dim count = 1
                For Each i In page.module_page_items.OrderBy(Function(f) f.row)

                    i.row = count

                    i.col = 1
                    i.rowspan = 1
                    i.colspan = 1

                    count = count + 1
                Next
                db.SaveChanges()
                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "inherit" Then
                Dim fromID = CInt(Request.QueryString("from"))
                Dim from = db.module_pages.Find(fromID)

                Dim pageID = CInt(Request.QueryString("page"))
                Dim page = db.module_pages.Find(pageID)

                If Request.QueryString("what") = "Visibility" Then
                    For Each i In from.module_page_items
                        For Each ii In page.module_page_items
                            If i.module_item_id = ii.module_item_id Then
                                ii.is_show = i.is_show
                                ii.readonly = i.readonly
                            End If
                        Next
                    Next
                    db.SaveChanges()
                End If

                If Request.QueryString("what") = "Layout" Then
                    For Each i In from.module_page_items
                        For Each ii In page.module_page_items
                            If i.module_item_id = ii.module_item_id Then
                                ii.row = i.row
                                ii.rowspan = i.rowspan
                                ii.col = i.col
                                ii.colspan = i.colspan
                            End If
                        Next
                    Next
                    db.SaveChanges()
                End If

                If Request.QueryString("what") = "Control" Then
                    For Each i In from.module_page_items
                        For Each ii In page.module_page_items
                            If i.module_item_id = ii.module_item_id Then
                                ii.control_type_id = i.control_type_id
                            End If
                        Next
                    Next
                    db.SaveChanges()
                End If


                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "deploy-module-all" Then

                For Each m In db.modules.Where(Function(f) f.module_type_id <> 1 And f.is_active = True And Not f.is_deleted)
                    DeployModule(m.id)
                Next
                db.SaveChanges()
                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "sync" Then


                SyncSystem()



                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "tasks-refresh" Then






                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "deploy-module" Then
                Dim id = CInt(param)
                Try
                    DeployModule(id)
                Catch ex As Exception
                    Helper.log("Module Deployment: Error: " & ex.Message)
                    Helper.log("Module Deployment: Error: " & ex.StackTrace)
                End Try

                db.SaveChanges()
                Response.Redirect(Request.QueryString("return_url"))
            End If
            If action = "delete" Then
                Dim module_id = CInt(Request.QueryString("module"))
                Dim data_id = CInt(Request.QueryString("data"))
                Dim m = db.modules.Single(Function(f) f.id = module_id)
                ''Helper.DeleteModule(m, data_id)

            End If

            If action = "delete-module" Then

                Try
                    Dim db As New BSABEntities
                    'Dim dm = db.DeleteModule(CInt(Request.QueryString("param")))


                    Dim id = CInt(Request.QueryString("param"))
                    Dim m = db.modules.Single(Function(f) f.id = id)

                    db.DeleteModule(m.id)

                    ''Delete Module Page Items

                    'For Each mp In m.module_pages
                    '    mp.parent_page_id = Nothing
                    '    mp.add_page = Nothing
                    '    mp.edit_page = Nothing
                    '    mp.show_page = Nothing
                    'Next
                    'db.SaveChanges()

                    'For Each mp In m.module_pages
                    '    For Each mpi In mp.module_page_items
                    '        mpi.module_page = Nothing
                    '    Next
                    'Next
                    'db.SaveChanges()

                    'Dim mps As New List(Of Integer)
                    'For Each mp In m.module_pages
                    '    mps.Add(mp.id)
                    'Next

                    'For Each mpid In mps
                    '    For Each mpi In db.module_page_items.Where(Function(f) f.module_page_id = mpid)
                    '        db.module_page_items.Remove(mpi)
                    '    Next
                    'Next

                    'db.SaveChanges()


                    'For Each mpid In mps
                    '    Dim mp = db.module_pages.Single(Function(f) f.id = mpid)
                    '    db.module_pages.Remove(mp)

                    'Next
                    'db.SaveChanges()

                    'Dim mis As New List(Of Integer)
                    'For Each mi In m.module_items
                    '    mis.Add(mi.id)
                    '    'mi.foreign_module_id = Nothing
                    'Next
                    'db.SaveChanges()

                    'For Each miid In mis
                    '    Dim mi = db.module_items.Single(Function(f) f.id = miid)
                    '    db.module_items.Remove(mi)

                    'Next
                    'db.SaveChanges()

                    ''m.parent_module_id = Nothing
                    'db.SaveChanges()

                    'db.modules.Remove(m)

                    'db.SaveChanges()




                    Response.Redirect(Request.QueryString("return_url"))
                Catch ex As Exception
                    Response.Write(ex.Message)
                    Response.Write(ex.InnerException.InnerException.Message)
                    Response.Write(ex.StackTrace)
                End Try


            End If

            If action = "delete-module-item" Then

                Helper.DeleteModuleItem(CInt(Request.QueryString("item")))
            End If

            If action = "delete-module-page" Then
                Dim mp As module_pages = db.module_pages.Single(Function(f) f.id = CInt(param))


                For Each i In mp.module_page_items.Where(Function(f) f.is_deleted = False).OrderBy(Function(f) f.row)
                    db.module_page_items.Remove(i)
                Next
                db.module_pages.Remove(mp)
                db.SaveChanges()
                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "load-data" Then
                Dim mid = CInt(Request.QueryString("module_id"))

                Dim m = db.modules.Single(Function(f) f.id = mid)

                If Not m.data_source Is Nothing And m.data_source <> "" Then
                    ''SQL
                    If m.data_source.StartsWith("SQL:") Then
                        Dim query = m.data_source.Replace("SQL:", "")
                        Helper.log("Executing: " & query)
                        Dim conn As New SqlConnection(GetConnectionString())
                        Dim cmd As SqlCommand = New SqlCommand(query, conn)

                        conn.Open()
                        Dim id = cmd.ExecuteNonQuery()
                        If id = 1 Then
                            Helper.log("Executed: " & query)
                        Else
                            Helper.log("Not Executed: " & query)
                        End If
                        conn.Close()

                    End If

                End If

                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "reset-filter" Then
                Dim mid = CInt(Request.QueryString("module_id"))

                Session.Remove(mid & "SearchWhere")
                Session.Remove(mid & "Page")

                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "copy-module-page" Then
                Dim mp As module_pages = db.module_pages.Single(Function(f) f.id = CInt(param))

                Dim mpc As New module_pages
                mpc.name = mp.name & " (Copy)"
                mpc.page_type_id = mp.page_type_id
                mpc.type = mp.type
                mpc.layout = mp.layout
                mpc.module_id = mp.module_id
                mpc.permissions = mp.permissions
                mpc.update_trigger = mp.update_trigger
                mpc.insert_trigger = mp.insert_trigger
                mpc.delete_trigger = mp.delete_trigger
                mpc.where_query = mp.where_query

                db.module_pages.Add(mpc)
                db.SaveChanges()

                For Each i In mp.module_page_items.Where(Function(f) f.is_deleted = False).OrderBy(Function(f) f.row)

                    For Each mpic In mpc.module_page_items
                        If i.module_item_id = mpic.module_item_id Then
                            'mpic.module_page_id = mpc.id
                            mpic.is_show = i.is_show
                            mpic.col = i.col
                            mpic.colspan = i.colspan
                            mpic.row = i.row
                            mpic.rowspan = i.rowspan
                            mpic.control_type_id = i.control_type_id
                            'mpic.module_item_id = i.module_item_id
                            mpic.placeholder = i.placeholder
                            mpic.help = i.help
                            mpic.height = i.height
                            mpic.width = i.width
                            mpic.default_value = i.default_value
                            mpic.where_query = i.where_query
                            mpic.validation = i.validation
                            mpic.show_options = i.show_options
                            mpic.disabled = i.disabled
                            mpic.readonly = i.readonly
                            mpic.slug = i.slug
                            mpic.style = i.style
                            mpic.icon = i.icon
                        End If


                    Next





                Next
                db.SaveChanges()
                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "auto-sort-module-item" Then

                Dim id = CInt(param)
                Dim m = db.modules.Single(Function(f) f.id = id)
                Dim count = 1
                For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                    i.sort_order = count


                    For Each p In m.module_pages
                        For Each pi In p.module_page_items
                            If pi.module_item_id = i.id Then
                                pi.row = count
                            End If
                        Next
                    Next
                    count = count + 1

                Next

                db.SaveChanges()
                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "view-image" Then
                Try
                    Dim id As Integer = 0
                    If Not Request.QueryString("image") Is Nothing Then
                        id = CInt(Request.QueryString("image"))
                    Else
                        id = CInt(param)
                    End If


                    Dim image_file = db.files.Single(Function(f) f.id = id)

                    Response.ContentType = image_file.content_type
                    Response.AddHeader("Content-Disposition", "attachment; filename=" & image_file.filename)
                    Response.BinaryWrite(image_file.content)
                Catch ex As Exception
                    Helper.log("No Image", True)
                End Try


            End If

            If action = "delete-file" Then
                Try
                    Dim id As Integer = 0
                    If Not Request.QueryString("file") Is Nothing Then
                        id = CInt(Request.QueryString("file"))
                    Else
                        id = CInt(param)
                    End If

                    Dim mid = CInt(Request.QueryString("module"))
                    Dim fid = CInt(Request.QueryString("item"))
                    Dim dataid = Request.QueryString("data")

                    Try
                        Dim m = db.modules.Single(Function(f) f.id = mid)
                        Dim ff = db.module_items.Single(Function(f) f.id = fid)

                        If Helper.DeleteFile(m, ff, dataid) Then
                            Dim image_file = db.files.Single(Function(f) f.id = id)
                            db.files.Remove(image_file)
                            db.SaveChanges()
                        End If


                    Catch ex As Exception
                        Helper.log("No File: " & ex.Message)
                        Helper.log("No File: " & ex.StackTrace)
                    End Try



                Catch ex As Exception
                    Helper.log("No File: " & ex.Message)
                    Helper.log("No File: " & ex.StackTrace)
                End Try

                Response.Redirect(Request.QueryString("return_url") & "&data=" & Request.QueryString("data"))
            End If

            If action = "view-document" Then
                Try
                    ' read parameters from the webpage
                    Dim m = CInt(Request.QueryString("module"))
                    Dim field = CInt(Request.QueryString("field"))
                    Dim pfield = CInt(Request.QueryString("pfield"))
                    Dim data = CInt(Request.QueryString("data"))

                    Dim mm = db.modules.Single(Function(f) f.id = m)
                    Dim ff = db.module_items.Single(Function(f) f.id = field)
                    Dim pff = db.module_page_items.Single(Function(f) f.id = pfield)
                    Dim html = GetFieldValue(mm.database_table, ff.database_column, "id", data)

                    Dim i = pff
                    Dim value = ""

                    If Not i.module_items.default_value Is Nothing And i.module_items.default_value <> "" Then
                        value = ParseDefaults(i.module_items.default_value)

                        Helper.log("Attempting Recursive Parseing...")
                        value = ParseModuleDocument(i.module_pages.module, data, value)
                    End If

                    Dim row = GetDataByWhereA(mm, "id = '" & data & "'")
                    Try
                        For Each r In row.Rows
                            If Not IsDBNull(r("module") And Not IsDBNull(r("data"))) Then
                                Try
                                    Dim parent_module_id = CInt(r("module"))
                                    Dim parent_module = db.modules.Single(Function(f) f.id = parent_module_id)
                                    Helper.log(" -- Parsing Parent" & parent_module.name, True)


                                    value = ParseModuleDocument(parent_module, r("data").ToString, value)


                                Catch ex As Exception
                                    Helper.log(ex.Message, True)
                                End Try
                            End If
                        Next
                    Catch ex As Exception

                    End Try



                    'If Not Request.QueryString("parents") Is Nothing Then
                    '    Dim pcount = CInt(Request.QueryString("parents"))

                    '    For pp = 1 To pcount
                    '        Helper.log("Parent = " & pp, True)
                    '        Dim parent_module_id = CInt(Request.QueryString("parent_module" & pp.ToString))
                    '        Dim parent_field_id = CInt(Request.QueryString("parent_field" & pp.ToString))
                    '        Dim parent_data_id = CInt(Request.QueryString("parent_data" & pp.ToString))

                    '        Helper.log("Parent module = " & parent_module_id & " - ", True)
                    '        Helper.log("Parent field = " & parent_field_id, True)
                    '        Helper.log("Parent data = " & parent_data_id, True)

                    '        Try
                    '            Dim parent_module = db.modules.Single(Function(f) f.id = parent_module_id)
                    '            Helper.log(" -- Parsing Parent" & parent_module.name, True)


                    '            value = ParseModuleDocument(parent_module, parent_data_id, value)


                    '        Catch ex As Exception
                    '            Helper.log(ex.Message, True)
                    '        End Try

                    '    Next


                    'End If



                    Helper.log("Parsing Document = " & value)

                    Dim header = db.system_application_settings.Single(Function(f) f.name = "DOCUMENT_HEADER").app_value
                    Dim footer = db.system_application_settings.Single(Function(f) f.name = "DOCUMENT_FOOTER").app_value

                    Dim htmlString As String = "<div style='height:378mm;width: 265mm;border: 2px solid #967B22; '><div style='margin: 20px;'><div class='header'>" & header & "</div>" & value & "<div class='footer'>" & footer & "</div></div></div>"
                    Dim baseUrl As String = ""

                    Dim pdf_page_size As String = "A4"
                    Dim pageSize As SelectPdf.PdfPageSize = 1024

                    Dim pdf_orientation As String = "Portrait"
                    Dim pdfOrientation As SelectPdf.PdfPageOrientation = DirectCast(
                            [Enum].Parse(GetType(SelectPdf.PdfPageOrientation),
                            pdf_orientation, True), SelectPdf.PdfPageOrientation)

                    Dim webPageWidth As Integer = 1024


                    Dim webPageHeight As Integer = 0


                    ' instantiate a html to pdf converter object
                    Dim converter As New HtmlToPdf()

                    ' set converter options
                    converter.Options.PdfPageSize = pageSize
                    converter.Options.PdfPageOrientation = pdfOrientation
                    converter.Options.WebPageWidth = webPageWidth
                    converter.Options.WebPageHeight = webPageHeight

                    ' create a new pdf document converting an url
                    Dim doc As PdfDocument = converter.ConvertHtmlString(htmlString, baseUrl)

                    ' save pdf document
                    doc.Save(Response, False, ff.name & ".pdf")

                    ' close pdf document
                    doc.Close()
                Catch ex As Exception
                    Helper.log("Parsing Document Error: " & ex.Message & " " & vbCrLf & ex.StackTrace)
                End Try


            End If

            If action = "remove-image" Then
                Dim item = CInt(Request.QueryString("item"))
                Dim data = CInt(Request.QueryString("data_id"))

                Dim i = db.module_page_items.Single(Function(f) f.id = item)

                Try

                    Dim query As String = ""
                    Dim conn As New SqlConnection(GetConnectionString(i.module_items.module))
                    Dim cmd As SqlCommand = New SqlCommand(query, conn)



                    query = "UPDATE " & i.module_items.module.database_table & " SET " & i.module_items.database_column & " = '' WHERE " & i.module_items.database_column & " = " & data
                    Helper.log(query)
                    cmd = New SqlCommand(query, conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                    conn.Close()
                Catch ex As Exception
                    Helper.log(ex.ToString)
                End Try

                Response.Redirect(Request.QueryString("return_url"))
            End If

            If action = "copy-module-schema" Then
                Dim did = CInt(Request.QueryString("destination"))
                Dim sid = CInt(Request.QueryString("source"))
                Try
                    Dim source = db.modules.Single(Function(f) f.id = sid)
                    Dim destnamtion = db.modules.Single(Function(f) f.id = did)


                    For Each i In source.module_items

                        'destnamtion.module_items.Add(i)

                        Dim ii As New module_items

                        ii.database_column = i.database_column
                        ii.control_type_id = i.control_type_id
                        ii.dataenum = i.dataenum
                        ii.datatable = i.datatable
                        ii.data_source = i.data_source
                        ii.default_value = i.default_value
                        ii.data_type_id = i.data_type_id
                        ii.is_deleted = i.is_deleted
                        ii.disabled = i.disabled
                        ii.foreign_module_id = i.foreign_module_id
                        ii.where_query = i.where_query
                        ii.validation = i.validation
                        ii.style = i.style
                        ii.sort_order = i.sort_order
                        ii.slug = i.slug
                        ii.readonly = i.readonly
                        ii.placeholder = i.placeholder
                        ii.parsable = i.parsable
                        ii.name = i.name
                        ii.module_id = destnamtion.id
                        ii.length = i.length
                        ii.is_deleted = i.is_deleted

                        db.module_items.Add(ii)
                    Next

                    db.SaveChanges()
                    destnamtion = db.modules.Single(Function(f) f.id = did)
                    For Each i In destnamtion.module_pages
                        For Each ii In i.module_page_items
                            ii.is_show = True
                        Next
                    Next
                    db.SaveChanges()
                Catch ex As Exception

                End Try

                Response.Redirect(Request.QueryString("return_url"))
            End If


            If action = "update-module-schema" Then
                Dim did = CInt(Request.QueryString("destination"))
                Dim sid = CInt(Request.QueryString("source"))
                Try
                    Dim source = db.modules.Single(Function(f) f.id = sid)
                    Dim destnamtion = db.modules.Single(Function(f) f.id = did)
                    For Each i In source.module_items
                        'destnamtion.module_items.Add(i)
                        For Each ii In destnamtion.module_items.Where(Function(f) f.database_column = i.database_column)
                            ii.control_type_id = i.control_type_id
                            ii.dataenum = i.dataenum
                            ii.datatable = i.datatable
                            ii.data_source = i.data_source
                            ii.default_value = i.default_value
                            ii.data_type_id = i.data_type_id
                            ii.is_deleted = i.is_deleted
                            ii.disabled = i.disabled
                            ii.foreign_module_id = i.foreign_module_id
                            ii.where_query = i.where_query
                            ii.validation = i.validation
                            ii.style = i.style
                            ii.sort_order = i.sort_order
                            ii.slug = i.slug
                            ii.readonly = i.readonly
                            ii.placeholder = i.placeholder
                            ii.parsable = i.parsable
                            ii.name = i.name
                            ii.module_id = destnamtion.id
                            ii.length = i.length
                            ii.is_deleted = i.is_deleted
                        Next
                    Next
                    For Each p In source.module_pages
                        For Each pi In p.module_page_items
                            For Each dp In destnamtion.module_pages
                                For Each dpi In dp.module_page_items
                                    If pi.slug = dpi.slug Then
                                        dpi.col = pi.col
                                        dpi.row = pi.row
                                        dpi.rowspan = pi.rowspan
                                        dpi.colspan = pi.colspan
                                        dpi.control_type_id = pi.control_type_id
                                        dpi.default_value = pi.default_value
                                        dpi.disabled = pi.disabled
                                        dpi.readonly = pi.readonly
                                        dpi.is_show = pi.is_show
                                        dpi.show_options = pi.show_options
                                        dpi.where_query = pi.where_query
                                    End If
                                Next
                            Next

                        Next
                    Next
                    db.SaveChanges()
                Catch ex As Exception
                End Try
                Response.Redirect(Request.QueryString("return_url"))
            End If

            If Request.QueryString("action") = "getModal" Then
                Try
                    Dim pid = CInt(Request.QueryString("page"))
                    Dim data As String = Request.QueryString("data")
                    Dim modalID = Request.QueryString("modalID")
                    Dim p = db.module_pages.Single(Function(f) f.id = pid)
                    Dim row = BSAB_Regulat.DatabaseHelp.GetModuleData(p.module, data)
                    Dim r = row.Rows(0)
                    Response.Write(BSAB_Regulat.BuilderHelper.Form2(p, data, Request.QueryString("return_url"), r, Nothing, Nothing, False, Nothing, Nothing, False, True, "PostAjax", modalID))
                Catch ex As Exception
                    Response.Write(ex.Message)
                    Response.Write(ex.StackTrace)
                End Try


            End If



            If Request.QueryString("action") = "getEnumModal" Then
                Try
                    Dim item = CInt(Request.QueryString("item"))
                    Dim id = Request.QueryString("id")
                    Dim name = Request.QueryString("name")
                    Dim values = Request.QueryString("values")
                    Dim key = Request.QueryString("key")
                    Dim value = Request.QueryString("value")
                    Dim container = Request.QueryString("container")
                    Dim a = Request.QueryString("a")
                    Dim ii = db.module_page_items.Single(Function(f) f.id = item)
                    values = Helper.GetFieldValue(ii.module_items.module.database_table, ii.module_items.database_column, "id", id, ii.module_items.module)

                    Dim options = JsonConvert.DeserializeObject(Of List(Of DataEnumeration))(values)
                    If options Is Nothing Then
                        options = New List(Of DataEnumeration)
                    End If

                    If a = "add" Then
                        If Not Request.QueryString("key") Is Nothing And Request.QueryString("key") <> "" And Not Request.QueryString("value") Is Nothing And Request.QueryString("value") <> "" Then
                            Dim en As New DataEnumeration
                            en.Key = Request.QueryString("key")
                            en.Value = Request.QueryString("value")

                            options.Add(en)
                        End If
                    End If

                    If a = "remove" Then
                        Dim removeIndex = 0
                        Dim countRemove = 0
                        If Not Request.QueryString("key") Is Nothing And Request.QueryString("key") <> "" And Not Request.QueryString("value") Is Nothing And Request.QueryString("value") <> "" Then
                            For Each o In options
                                If o.Key = Request.QueryString("key") And o.Value = Request.QueryString("value") Then
                                    removeIndex = countRemove
                                End If

                                countRemove = countRemove + 1
                            Next
                        End If

                        options.RemoveAt(removeIndex)
                    End If



                    Try

                        Helper.ExecuteQuery("UPDATE " & ii.module_items.module.database_table & " SET " & ii.module_items.database_column & " = '" & JsonConvert.SerializeObject(options) & "' WHERE id = '" & id.ToUpper & "'", "")
                    Catch ex As Exception

                    End Try

                    Dim count = 1
                    Response.Write("<div class='col-md-12'>")
                    If Not options Is Nothing Then
                        If options.Count > 0 Then
                            For Each i In options
                                Response.Write("<div class='row'>")

                                Response.Write("<div class='col-md-4'>")
                                 Response.Write("<div class='form-group'>")
                                Response.Write("<input placeholder='Key' class='form-control' type='text' name='" & name & "_" & count & "' value='" & i.Key & "'>")

                                Response.Write("</div>")
                                Response.Write("</div>")

                                Response.Write("<div class='col-md-6'>")
                                Response.Write("<div class='form-group'>")
                                Response.Write("<input placeholder='Value' class='form-control' type='text' name='" & name & "_" & count & "' value='" & i.Value & "'>")

                                Response.Write("</div>")
                                Response.Write("</div>")

                                Response.Write("<div class='col-md-2'>")
                                Response.Write("<div class='form-group'>")
                                Response.Write("<button onclick='return getEnumModal(""" & item & """,""" & id & """,""" & name & ""","""",""" & container & """,""" & i.Key & """,""" & i.Value & """,""remove"");' class='btn btn-danger' type='button'><i class='icon-bin ml-2'></i></button>")

                                Response.Write("</div>")
                                Response.Write("</div>")


                                Response.Write("</div>")


                                count = count + 1
                            Next
                        End If
                    End If

                    Response.Write("<div class='row'>")

                    Response.Write("<div class='col-md-4'>")
                    Response.Write("<div class='form-group'>")

                    Response.Write("<input placeholder='Key' class='form-control' type='text' name='" & name & "_key_add' id='" & name & "_key_add' >")

                    Response.Write("</div>")
                    Response.Write("</div>")

                    Response.Write("<div class='col-md-6'>")
                    Response.Write("<div class='form-group'>")
                    Response.Write("<input placeholder='Value' class='form-control' type='text' name='" & name & "_value_add' id='" & name & "_value_add' >")

                    Response.Write("</div>")
                    Response.Write("</div>")

                    Response.Write("<div class='col-md-2'>")
                    Response.Write("<div class='form-group'>")
                    Response.Write("<button onclick='return getEnumModal(""" & item & """,""" & id & """,""" & name & ""","""",""" & container & """,document.getElementById(""" & name & "_key_add"").value,document.getElementById(""" & name & "_value_add"").value,""add"");' type='button' class='btn btn-primary' type='button'><i class='icon-add ml-2'></i></button>")

                    Response.Write("</div>")
                    Response.Write("</div>")


                    Response.Write("</div>")

                    Response.Write("</div>")
                Catch ex As Exception
                    Response.Write(ex.Message)
                    Response.Write(ex.StackTrace)
                End Try
            End If

            If Not Request.Form("page") Is Nothing And Request.Form("page") = "create-form" Then
                Dim sId As String = ""
                Try

                    Dim name As String = Request.Form("name")
                    Dim reference As String = Request.Form("reference")
                    Dim entities = Request.Form("entity[]")
                    Dim entityGroups = Request.Form("entityGroup[]")
                    Dim forms = Request.Form("form[]")
                    Dim formDate = Request.Form("formDate")
                    Dim formDueDate = Request.Form("formDueDate")


                    ''Loop Forms
                    For Each fm In forms.Split(",")

                        Try
                            Dim formID = Guid.Parse(fm)

                            Dim formType = db.forms.Single(Function(f) f.id = formID)

                            If Not entities Is Nothing And entities <> "" Then

                                For Each entity In entities.Split(",")

                                    Dim formSubmission As New form_submissions
                                    formType.current_seq_number = formType.current_seq_number + 1
                                    Dim cr = 100000 + formType.current_seq_number
                                    Dim cr1 = cr.ToString.Substring(1)
                                    formSubmission.form = formType.id
                                    formSubmission.entity = CInt(entity)
                                    formSubmission.name = name
                                    formSubmission.reporting_date = Date.Parse(formDate)
                                    formSubmission.due_date = Date.Parse(formDueDate)
                                    formSubmission.creator = CInt(Session("CURRENT_USER_ID"))
                                    formSubmission.status = 1
                                    formSubmission.created_on = Date.Now
                                    formSubmission.date_created = Date.Now
                                    formSubmission.is_deleted = 0
                                    If Not Request.Form("formDefaults") Is Nothing And Request.Form("formDefaults") <> "" Then
                                        Dim df = Request.Form("formDefaults")
                                        formSubmission.system_defaults = df
                                    End If
                                    formSubmission.reference = formType.form_prefix & "" & cr1

                                    db.form_submissions.Add(formSubmission)
                                    db.SaveChanges()

                                    sId = formSubmission.id.ToString



                                    Dim formSubmissionVersion As New form_submission_versions
                                    formSubmissionVersion.is_deleted = 0
                                    formSubmissionVersion.date_created = Date.Now
                                    formSubmissionVersion.created_by = CInt(Session("CURRENT_USER_ID"))
                                    formSubmissionVersion.created_on = Date.Now
                                    formSubmissionVersion.form_submission = formSubmission.id
                                    formSubmissionVersion.status = 1
                                    formSubmissionVersion.version = 1
                                    formSubmissionVersion.version_name = "Version 1.0"
                                    formSubmissionVersion.creator = CInt(Session("CURRENT_USER_ID"))


                                    db.form_submission_versions.Add(formSubmissionVersion)
                                    db.SaveChanges()


                                    For Each module_page In formType.forms.Split(",")
                                        Try
                                            Dim ft1ID = Guid.Parse(module_page)
                                            Dim formType1 = db.forms.Single(Function(f) f.id = ft1ID)


                                            For Each mm In formType1.form_modules.Split(",")
                                                Dim mpid = CInt(mm)

                                                Dim mp = db.module_pages.Single(Function(f) f.id = mpid)

                                                If mp.page_types.name = "Edit" Then
                                                    Dim conn As New SqlConnection(GetConnectionString(mp.module))

                                                    Dim defaultFields = ""
                                                    Dim defaultValues = ""
                                                    If Not formSubmission.system_defaults Is Nothing And formSubmission.system_defaults <> "" Then
                                                        Try
                                                            Dim df = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of FormValue))(formSubmission.system_defaults)
                                                            If Not df Is Nothing Then
                                                                If df.Count > 0 Then
                                                                    For Each ddff In df
                                                                        defaultFields = defaultFields & "" & ddff.Name & ","
                                                                        defaultValues = defaultValues & "'" & ddff.Value & "',"
                                                                    Next
                                                                End If
                                                            End If
                                                        Catch ex1 As Exception
                                                            Helper.log("Default: " & ex1.Message)
                                                            Helper.log("" & ex1.StackTrace)
                                                        End Try
                                                    End If


                                                    Helper.log("Inserting:  " & formSubmission.system_defaults)
                                                    Dim query = "INSERT INTO  " & mp.module.database_table & " (" & defaultFields & "created_by, is_deleted, date_created) VALUES(" & defaultValues & "" & formSubmission.creator & ", 0, GETDATE()); SELECT SCOPE_IDENTITY();"
                                                    Helper.log(query)
                                                    Dim cmd As SqlCommand = New SqlCommand(query, conn)

                                                    conn.Open()
                                                    Dim iidentity = cmd.ExecuteScalar()
                                                    conn.Close()

                                                    Dim formData As New form_submission_data
                                                    formData.is_deleted = 0
                                                    formData.date_created = Date.Now
                                                    formData.created_by = CInt(Session("CURRENT_USER_ID"))
                                                    formData.form = formType.id
                                                    formData.form_module = mp.module_id
                                                    formData.form_module_page = mpid
                                                    formData.data = CInt(iidentity)
                                                    formData.submission_version = formSubmissionVersion.id

                                                    db.form_submission_data.Add(formData)

                                                    db.SaveChanges()
                                                End If






                                            Next
                                        Catch ex As Exception
                                            Response.Write(ex.Message)
                                            Response.Write(ex.StackTrace)
                                        End Try


                                    Next



                                Next

                            Else

                                If Not entityGroups Is Nothing And entityGroups <> "" Then
                                    For Each entityGroup In entityGroups.Split(",")

                                    Next
                                End If


                            End If


                        Catch ex As Exception
                            Helper.log("Create Form: " & ex.Message)
                            ''Response.Write("Create Form: " & ex.StackTrace)
                            ''Response.Write("Create Form: Looping Form: " & ex.Message)
                        End Try




                    Next

                    If sId <> "" Then
                        Response.Write("FormView?id=" & sId)
                    Else

                    End If



                Catch ex As Exception

                    Helper.log("Create Form: " & ex.Message)
                    Response.Write("Create Form: " & ex.StackTrace)
                    Response.Write("Create Form: " & ex.Message)

                End Try


            End If

            If Not Request.Form("page") Is Nothing And Request.Form("page") = "create-repeatable" Then
                Try

                    Dim submissionVersionID As Integer = CInt(Request.Form("submissionVersionID"))
                    Dim formID = Guid.Parse(Request.Form("formID"))

                    Dim formSubmissionVersion = db.form_submission_versions.Single(Function(f) f.id = submissionVersionID)
                    Dim formSubmission = db.form_submissions.Single(Function(f) f.id = formSubmissionVersion.form_submission)
                    db.SaveChanges()

                    Dim formType1 = db.forms.Single(Function(f) f.id = formID)


                    For Each mm In formType1.form_modules.Split(",")
                        Dim mpid = CInt(mm)

                        Dim mp = db.module_pages.Single(Function(f) f.id = mpid)
                        Try
                            Dim conn As New SqlConnection(GetConnectionString(mp.module))
                            Dim query = "INSERT INTO  " & mp.module.database_table & " (created_by, is_deleted, date_created) VALUES(" & formSubmission.creator & ", 0, GETDATE()); SELECT SCOPE_IDENTITY();"
                            Helper.log(query)
                            Dim cmd As SqlCommand = New SqlCommand(query, conn)

                            conn.Open()
                            Dim iidentity = cmd.ExecuteScalar()
                            conn.Close()

                            Dim formData As New form_submission_data
                            formData.is_deleted = 0
                            formData.date_created = Date.Now
                            formData.created_by = CInt(Session("CURRENT_USER_ID"))
                            formData.form = formType1.id
                            formData.form_module = mp.module_id
                            formData.form_module_page = mpid
                            formData.data = CInt(iidentity)
                            formData.submission_version = formSubmissionVersion.id

                            db.form_submission_data.Add(formData)

                            db.SaveChanges()

                            Try
                                Dim data As String = formData.data.ToString
                                Dim row = BSAB_Regulat.DatabaseHelp.GetModuleData(mp.module, data)
                                Dim r = row.Rows(0)



                                Response.Write(BSAB_Regulat.BuilderHelper.FormFormRepeat(mp, data, Request.QueryString("return_url"), r, Nothing, Nothing, False, Nothing, Nothing, False, True))




                            Catch ex As Exception
                                Response.Write(ex.Message)
                                Response.Write(ex.StackTrace)
                            End Try


                        Catch ex As Exception
                            Response.Write(ex.Message)
                            Response.Write(ex.StackTrace)
                        End Try



                        ''Response.Write("Form Created for : Reference: " & reference & " Name: " & name & "<br/>")
                    Next




                Catch ex As Exception

                    Helper.log("Create Form: " & ex.Message)
                    Response.Write("Create Form: " & ex.StackTrace)
                    Response.Write("Create Form: " & ex.Message)

                End Try


            End If

            If Request.Form("page") = "submit-form" Then
                Try
                    Dim id = CInt(Request.Form("id"))
                    Dim loggin As UserLoginProfile = Helper.GetUserLoginProfile(db)
                    Dim submissionVersion = db.form_submission_versions.Single(Function(f) f.id = id)
                    Dim submission = db.form_submissions.Single(Function(f) f.id = submissionVersion.form_submission And f.entity = loggin.entity.id)
                    submission.status = 4
                    submissionVersion.status = 4
                    submissionVersion.last_state_changed_by = CInt(Session("CURRENT_USER_ID"))
                    submissionVersion.last_state_changed_on = Date.Now
                    submissionVersion.submitted_by = CInt(Session("CURRENT_USER_ID"))
                    submissionVersion.submitted_on = Date.Now

                    db.SaveChanges()

                    Helper.SetSweetNotifySuccess("The application has been submitted successfully.")

                Catch ex As Exception
                    Helper.SetSweetNotifyDanger("Submission not found or Access Denied!: " & ex.Message)
                End Try

                Response.Write(Request.Form("return_url"))
            End If

            If Not Request.Form("page") Is Nothing And Request.Form("page") = "delete-repeatable" Then
                Try

                    Dim submissionDataID As Integer = CInt(Request.Form("submissionDataID"))

                    Dim formSubmissionData = db.form_submission_data.Single(Function(f) f.id = submissionDataID)
                    formSubmissionData.is_deleted = True
                    formSubmissionData.date_deleted = Date.Now
                    formSubmissionData.deleted_by = CInt(Session("CURRENT_USER_ID"))
                    db.SaveChanges()

                    Dim mp = db.module_pages.Single(Function(f) f.id = formSubmissionData.form_module_page)

                    Dim conn As New SqlConnection(GetConnectionString(mp.module))
                    Dim query = "UPDATE  " & mp.module.database_table & " SET is_deleted = 1, date_deleted = GETDATE(), deleted_by = " & CInt(Session("CURRENT_USER_ID")) & " WHERE id = '" & formSubmissionData.data & "' "
                    Helper.log(query)
                    Dim cmd As SqlCommand = New SqlCommand(query, conn)

                    conn.Open()
                    If cmd.ExecuteNonQuery = 1 Then
                        Helper.SetSweetNotifySuccess("Record has been deleted successfully")

                    Else
                        Helper.SetSweetNotifyDanger("Record deletion failed.")
                    End If
                    conn.Close()

                Catch ex As Exception

                    Helper.log("Create Form: " & ex.Message)
                    Response.Write("Create Form: " & ex.StackTrace)
                    Response.Write("Create Form: " & ex.Message)

                End Try


            End If

            If Not Request.Form("page") Is Nothing And Request.Form("page") = "delete-form" Then
                Try

                    Dim submissionID As Integer = CInt(Request.Form("submissionId"))
                    Dim UserLogginProfile = Helper.GetUserLoginProfile(db)

                    Dim submission = db.form_submissions.Single(Function(f) f.id = submissionID And f.entity = UserLogginProfile.entity.id)
                    submission.is_deleted = True
                    submission.date_deleted = Date.Now
                    submission.deleted_by = CInt(Session("CURRENT_USER_ID"))
                    For Each sv In db.form_submission_versions.Where(Function(f) f.form_submission = submission.id)


                        sv.is_deleted = True
                        sv.date_deleted = Date.Now
                        sv.deleted_by = CInt(Session("CURRENT_USER_ID"))

                        For Each sd In db.form_submission_data.Where(Function(f) f.submission_version = sv.id)
                            sd.is_deleted = True
                            sd.date_deleted = Date.Now
                            sd.deleted_by = CInt(Session("CURRENT_USER_ID"))


                            Dim mpage = db.module_pages.Single(Function(f) f.id = sd.form_module_page)

                            Dim conn As New SqlConnection(GetConnectionString(mpage.module))
                            Dim query = "UPDATE  " & mpage.module.database_table & " SET is_deleted = 1, date_deleted = GETDATE(), deleted_by = " & CInt(Session("CURRENT_USER_ID")) & " WHERE id = '" & sd.data & "' "
                            Helper.log(query)
                            Dim cmd As SqlCommand = New SqlCommand(query, conn)

                            conn.Open()
                            If cmd.ExecuteNonQuery = 1 Then
                                Helper.SetSweetNotifySuccess("Deletion operation successfully")

                            Else
                                Helper.SetSweetNotifyDanger("Deletion operation failed.")
                            End If
                            conn.Close()

                        Next

                    Next
                    db.SaveChanges()
                Catch ex As Exception
                    Helper.SetSweetNotifyDanger("Deletion operation failed. " & ex.Message)
                End Try

                If Not Request.Form("return_url") Is Nothing And Request.Form("return_url") <> "" Then
                    Response.Write(Request.Form("return_url"))
                Else
                    Response.Write("Default")
                End If


            End If




            If Request.QueryString("action") = "get-form" Then
                Try
                    Dim pid = CInt(Request.QueryString("page"))
                    Dim data = Request.QueryString("data")
                    Dim prefix As String = Request.QueryString("prefix")
                    Dim p = db.module_pages.Single(Function(f) f.id = pid)
                    Dim row = BSAB_Regulat.DatabaseHelp.GetModuleData(p.module, data)
                    Dim r = row.Rows(0)






                    Response.Write(BSAB_Regulat.BuilderHelper.Form4(p, prefix, Request.Form("return_url"), r, Nothing, Nothing, False, Nothing, Nothing, False, True))
                Catch ex As Exception
                    Dim pid = CInt(Request.QueryString("page"))
                    Dim prefix As String = Request.QueryString("prefix")
                    Dim p = db.module_pages.Single(Function(f) f.id = pid)
                    Response.Write(BSAB_Regulat.BuilderHelper.FormAdd(p, prefix, Request.Form("return_url"), Nothing, Nothing, Nothing, False, Nothing, Nothing, False, True))
                End Try


            End If

            If Request.QueryString("action") = "get-form-add" Then
                Try
                    Dim pid = CInt(Request.QueryString("page"))
                    Dim prefix As String = Request.QueryString("prefix")
                    Dim p = db.module_pages.Single(Function(f) f.id = pid)


                    Response.Write(BSAB_Regulat.BuilderHelper.FormAdd(p, prefix, Request.Form("return_url"), Request, Nothing, Nothing, False, Nothing, Nothing, False, True))
                Catch ex As Exception
                    Response.Write(ex.Message)
                End Try


            End If

            If Request.QueryString("action") = "get-edit-table" Then


                Try
                    Dim pid = CInt(Request.QueryString("page"))
                    Dim field = Request.QueryString("field")
                    Dim data = Request.QueryString("data")
                    Dim order = Request.QueryString("order")

                    Dim edit_table = db.module_pages.Single(Function(f) f.id = pid)

                    Response.Write(BSAB_Regulat.BuilderHelper.EditTable(edit_table, edit_table.id.ToString, "", BSAB_Regulat.DatabaseHelp.GetAllModuleData(edit_table.module, " WHERE " & field & " = " & data & " ", 0, " ORDER BY " & order)))
                Catch ex As Exception

                End Try
            End If


        Catch ex As Exception
            Helper.log(ex.ToString, True)
            Response.Write(ex.Message)
        End Try





    End Sub

    Public Sub SyncSystem()
        Helper.log("Initialising Sync....")

        For Each m In db.modules.Where(Function(f) f.module_type_id = 2 And f.is_deleted = False)
            Try
                Helper.log("Checking " & m.name & "....")

                For Each row In Helper.GetDataByWhere(m, "is_sync = 0").Rows
                    Helper.log("   >> Found:  " & row("id") & "....")


                    Try
                        Dim forms As New List(Of FormValue)

                        Dim add_page = m.module_pages.First(Function(f) f.page_type_id = 1)

                        For Each pi In add_page.module_page_items
                            Try
                                forms.Add(New FormValue(pi.module_items.database_column, row(pi.module_items.database_column)))
                            Catch ex As Exception

                            End Try

                        Next

                        forms.Add(New FormValue("page_id", add_page.id))
                        Try
                            forms.Add(New FormValue("created_by", row("created_by")))
                        Catch ex As Exception

                        End Try
                        Try
                            forms.Add(New FormValue("date_created", Date.Parse(row("date_created")).ToString("yyyy-MM-dd hh:mm:ss")))
                        Catch ex As Exception

                        End Try
                        Try
                            forms.Add(New FormValue("updated_by", row("updated_by")))
                        Catch ex As Exception

                        End Try
                        Try
                            forms.Add(New FormValue("date_updated", row("date_updated")))
                        Catch ex As Exception

                        End Try









                        forms.Add(New FormValue("prefix", ""))
                        forms.Add(New FormValue("return_url", "[data]"))
                        Dim vs As New List(Of String)


                        Dim param = New Dictionary(Of String, String)
                        For Each v In forms
                            Try
                                param.Add(v.Name, v.Value)
                            Catch ex As Exception

                            End Try

                        Next

                        Helper.log(JsonConvert.SerializeObject(param))
                        Helper.log("")
                        Helper.log("")
                        Dim sr As HttpWebRequest
                        Dim enc As UTF8Encoding
                        Dim postdatabytes As Byte()
                        sr = HttpWebRequest.Create(BSAB_Regulat.Application.SystemSetting.online_system_url & "/PostAjax")
                        enc = New System.Text.UTF8Encoding()

                        postdatabytes = New FormUrlEncodedContent(param).ReadAsByteArrayAsync.Result
                        sr.Method = "POST"
                        sr.ContentType = "application/x-www-form-urlencoded"
                        sr.ContentLength = postdatabytes.Length

                        Dim Cache = New CredentialCache()
                        ''Cache.Add(New Uri(BSAB_Regulat.Application.SystemSetting.online_system_url & "/PostAjax"), "Basic", New NetworkCredential("Administrator", "NmfsL0cal@dm1n"))
                        'sr.Credentials = New NetworkCredential("ERS-DB-02\Administrator", "#RsMcAc3ss")
                        sr.Credentials = CredentialCache.DefaultCredentials
                        sr.PreAuthenticate = True

                        'sr.Headers.Add()
                        Using stream = sr.GetRequestStream()
                            stream.Write(postdatabytes, 0, postdatabytes.Length)
                        End Using
                        Dim result = sr.GetResponse()

                        Dim reader = New StreamReader(result.GetResponseStream)
                        Dim content = reader.ReadToEnd()

                        Helper.log(content)


                        Try
                            Dim recordID = CInt(content)
                            Dim oldRecordID = CInt(row("id"))

                            Helper.log("New Record ID: " & recordID)
                            Helper.log("Old Record ID: " & oldRecordID)

                            If recordID <> oldRecordID Then
                                Helper.log("  >> Require IDs Caliberation")


                                'Try
                                '    Dim conn As New SqlConnection(GetConnectionString(m))


                                '    Dim query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
                                '    query = query & "UPDATE " & m.database_table & " SET id = " & recordID & ", is_sync = 1 WHERE id = " & oldRecordID & ";"
                                '    query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "

                                '    Dim cmd As SqlCommand = New SqlCommand(query, conn)

                                '    conn.Open()
                                '    Try

                                '        cmd.ExecuteNonQuery()

                                '    Catch ex As Exception
                                '        Helper.log("Error Updating ID Records: " & query & "" & vbCrLf)
                                '        Helper.log("Error Updating ID Records: " & ex.Message & "" & vbCrLf)
                                '    End Try
                                '    conn.Close()
                                'Catch ex As Exception
                                '    Helper.log("Error Updating ID Records: " & ex.StackTrace & "" & vbCrLf)
                                'End Try

                                ''Caliberate Record

                                For Each sm In db.module_items.Where(Function(f) f.foreign_module_id = m.id)
                                    Helper.log("  >> Relationship Found: " & m.name & " >> " & sm.module.name)


                                    Try
                                        Dim conn As New SqlConnection(GetConnectionString(m))


                                        Dim query = "SET IDENTITY_INSERT " & sm.module.database_table & " ON; "
                                        query = query & "UPDATE " & sm.module.database_table & " SET " & sm.database_column & " = " & recordID & " WHERE " & sm.database_column & " = " & oldRecordID & ";"
                                        query = query & "SET IDENTITY_INSERT " & sm.module.database_table & " OFF; "

                                        Dim cmd As SqlCommand = New SqlCommand(query, conn)

                                        conn.Open()
                                        Try

                                            cmd.ExecuteNonQuery()

                                        Catch ex As Exception
                                            Helper.log("Error Updating ID Records: " & query & "" & vbCrLf)
                                            Helper.log("Error Updating ID Records: " & ex.Message & "" & vbCrLf)
                                        End Try
                                        conn.Close()
                                    Catch ex As Exception
                                        Helper.log("Error Updating ID Records: " & ex.StackTrace & "" & vbCrLf)
                                    End Try



                                Next

                            End If




                        Catch ex As Exception

                        End Try




                    Catch ex As Exception
                        Helper.log("      ---- Error: ")
                        Helper.log("           >> To be added: " & row("id"))
                        Helper.log("      ---- Error: " & ex.StackTrace)
                    End Try







                Next
            Catch ex As Exception
                Helper.log(" Error: " & ex.Message)
            End Try


        Next



        Helper.log("Ending Sync....")
    End Sub


    Public Shared Function GetFieldValue(ByVal table As String, ByVal select_column As String, ByVal where_column As String, ByVal where_value As String) As String
        Dim value As String = ""
        Try
            Dim conn As New SqlConnection(GetConnectionString())
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT " & select_column & " FROM " & table & " WHERE " & where_column & " = '" & where_value & "' ", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(select_column)
                If Not IsDBNull(v) Then
                    value = v
                End If

            Next row

            conn.Close()

            Return value
        Catch ex As Exception
            Return Nothing
        End Try

    End Function
    Private Shared Function GetConnectionString(Optional m As [module] = Nothing) As String

        If m Is Nothing Then
            Return ConfigurationManager.AppSettings("DB")

        Else
            If m.data_source Is Nothing Then

                Return ConfigurationManager.AppSettings("DB")
            Else

                If m.data_source.StartsWith("Server=") Then
                    Return m.data_source
                Else
                    Return ConfigurationManager.AppSettings("DB")
                End If

            End If
        End If

    End Function
    Private Sub DeploySubModule()

    End Sub

    Private Sub RenameTable(ByVal m As [module])

    End Sub

    Private Sub DeployModule(ByVal id As Integer)
        Try


            Dim m = db.modules.Single(Function(f) f.id = id)
            Dim conn As New SqlConnection(ConfigurationManager.AppSettings("DB"))

            Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
            'Dim cmd As SqlCommand = New SqlCommand("sp_rename 'entities', 'temp_entities'", conn)

            conn.Open()
            Try

                cmd.ExecuteNonQuery()

            Catch ex As Exception
                System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            Dim dropped = False
            'DROP IF EXISTS
            Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
            conn.Open()
            Try
                If cmddrop.ExecuteNonQuery() = 1 Then
                    Helper.log("Table Dropped...")
                    dropped = True
                Else
                    Helper.log("Table Not Dropped...")
                    dropped = False
                End If

            Catch ex As Exception
                System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            Dim query As String = "CREATE TABLE [dbo].[" & m.database_table & "]( "
            If m.unique_type = 1 Then
                query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
            End If
            If m.unique_type = 2 Then
                query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
            End If
            For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
                Dim type As String = i.data_types.code
                type = type.Replace("[length]", i.length)

                query = query & "[" & i.database_column & "] " & type & " NULL,"
            Next
            query = query & "[note] [varchar](MAX) NULL ,"

            If m.module_type_id = 4 Then
                query = query & "[module] [bigint] NULL,"
                query = query & "[data] [bigint] NULL,"
            Else
                query = query & "[child_module] [bigint] NULL,"
                query = query & "[child_data] [bigint] NULL,"
            End If

            query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
            query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
            query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
            query = query & "[created_by] [bigint] NULL,"
            query = query & "[date_updated] [datetime] NULL,"
            query = query & "[updated_by] [bigint] NULL,"
            query = query & "[date_deleted] [datetime] NULL,"
            query = query & "[deleted_by] [bigint] NULL"

            If m.unique_type = 1 Then
                query = query & ",Constraint [PK_" & m.database_table & "_" & m.version.ToString & "] PRIMARY KEY CLUSTERED ([id] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If
            If m.unique_type = 2 Then
                query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            End If


            m.version = m.version + 1
            db.SaveChanges()


            conn.Open()

            Try
                Helper.log("Attemping Table Creation...")
                Helper.log("SQL: " & query)
                Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
                Dim exec = cmd2.ExecuteNonQuery()
                Helper.log("Table Creation...Success result: " & exec)
            Catch ex As Exception
                Helper.log("Table Creation...Failed")
                Helper.log("Table Creation...Error: " & ex.Message)
                Helper.log("Table Creation...Error: " & ex.StackTrace)
            End Try

            conn.Close()
            Helper.log("Attemping Migration...")
            query = ""
            Dim migrated = False
            conn.Open()
            Try
                'Temp table
                Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = 'temp_" & m.database_table & "'", conn)

                Dim dt As DataTable = New DataTable()
                a.Fill(dt)
                Dim c As List(Of String) = New List(Of String)

                For Each row As DataRow In dt.Rows
                    c.Add(row("Column"))
                    Helper.log("Adding Temp: " & row("Column"))
                Next row

                'Current table
                Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

                Dim dtt As DataTable = New DataTable()
                aa.Fill(dtt)
                Dim cc As List(Of String) = New List(Of String)

                For Each row As DataRow In dtt.Rows
                    cc.Add(row("Column").ToString)
                    Helper.log("Adding Cur: " & row("Column").ToString)
                Next row

                'Migrate Data
                If m.unique_type = 1 Then
                    query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
                End If
                query = query & "INSERT INTO  " & m.database_table & " ("
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", ")")
                query = query & "SELECT "
                For Each i In c
                    For Each ii In cc
                        If i = ii Then
                            query = query & "[" & i & "], "
                        End If
                    Next

                Next
                query = query & ") "
                query = query.Replace(", )", " ")
                query = query & "FROM temp_" & m.database_table & ";"
                If m.unique_type = 1 Then
                    query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
                End If
                System.IO.File.AppendAllText("C:/Debug/BS.txt", query & vbCrLf)
                Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
                Helper.log("Migration Query: " & query)
                cmd4.ExecuteNonQuery()

                migrated = True
            Catch ex As Exception
                System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            If migrated Then
                conn.Open()
                Try
                    Dim cmd3 As SqlCommand = New SqlCommand("DROP TABLE temp_" & m.database_table, conn)

                    cmd3.ExecuteNonQuery()

                Catch ex As Exception
                    System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
                End Try
                conn.Close()
            End If

            'Drop Temp table

        Catch ex As Exception
            Helper.log("Deploy Module: Error 2: " & ex.Message)
            Helper.log("Deploy Module: Error 2: " & ex.StackTrace)
        End Try
    End Sub



    Private Sub DeployModule2(ByVal id As Integer)
        Dim m = db.modules.Single(Function(f) f.id = id)
        Dim conn As New SqlConnection(GetConnectionString(m))

        Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)

        conn.Open()
        Try

            cmd.ExecuteNonQuery()

        Catch ex As Exception
            Helper.log("Error Renaming: " & ex.Message & "" & vbCrLf)
        End Try
        conn.Close()

        'DROP IF EXISTS
        Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
        conn.Open()
        Try
            cmddrop.ExecuteNonQuery()

        Catch ex As Exception
            Helper.log("Error Dropping: " & ex.Message & "" & vbCrLf)
        End Try
        conn.Close()

        conn.Open()
        Dim query As String = "CREATE TABLE [dbo].[" & m.database_table & "]( "
        If m.unique_type = 1 Then
            query = query & "[id] [bigint] IDENTITY(1,1) NOT NULL,"
        End If
        If m.unique_type = 2 Then
            query = query & "[id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),"
        End If
        For Each i In m.module_items.OrderBy(Function(f) f.sort_order)
            Dim type As String = i.data_types.code
            type = type.Replace("[length]", i.length)
            If i.data_types.name = "Decimal" Then
                query = query & "[" & i.database_column & "] " & type & " NOT NULL DEFAULT(0) ,"
            Else
                query = query & "[" & i.database_column & "] " & type & " NULL,"
            End If

        Next
        query = query & "[note] [varchar](MAX) NULL ,"

        If m.module_type_id = 4 Then
            query = query & "[module] [bigint] NULL,"
            query = query & "[data] [bigint] NULL,"
        Else
            query = query & "[child_module] [bigint] NULL,"
            query = query & "[child_data] [bigint] NULL,"
        End If

        query = query & "[is_deleted] [bit] NOT NULL DEFAULT(0),"
        query = query & "[is_sync] [bit] NOT NULL DEFAULT(1),"
        query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
        query = query & "[created_by] [bigint] NULL,"
        query = query & "[date_updated] [datetime] NULL,"
        query = query & "[updated_by] [bigint] NULL,"
        query = query & "[date_deleted] [datetime] NULL,"
        query = query & "[deleted_by] [bigint] NULL"
        query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
        m.version = m.version + 1


        ''System.IO.File.AppendAllText("Creating : " & query & vbCrLf)



        Try

            Helper.log("Execute: " & query & vbCrLf)
            Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
            Dim exec = cmd2.ExecuteNonQuery()
            Helper.log("Execute: " & exec & vbCrLf)



            ''Add Constraints
            'For Each i In m.module_items.Where(Function(f) f.control_types.name = "MODULE" And f.foreign_module_id > 0).OrderBy(Function(f) f.sort_order)
            '    query = ""
            'Next



        Catch ex As Exception
            Helper.log("Error: Creating Table: " & ex.InnerException.StackTrace & "" & vbCrLf)
        End Try
        conn.Close()

        Dim migrated = False
        conn.Open()
        Try
            'Temp table
            Dim a As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = 'temp_" & m.database_table & "'", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            Dim c As List(Of String) = New List(Of String)

            For Each row As DataRow In dt.Rows
                c.Add(row("Column").ToString)
                ''log("Adding Temp: " & row("Column"))
            Next row

            'Current table
            Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

            Dim dtt As DataTable = New DataTable()
            aa.Fill(dtt)
            Dim cc As List(Of String) = New List(Of String)

            For Each row As DataRow In dtt.Rows
                cc.Add(row("Column").ToString)
                ''log("Adding Cur: " & row("Column"))
            Next row

            'Migrate Data


            If m.unique_type = 1 Then
                query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
            End If

            query = query & "INSERT INTO  " & m.database_table & " ("
            For Each i In c
                For Each ii In cc
                    If i = ii Then
                        query = query & "[" & i & "], "
                    End If
                Next

            Next
            query = query & ") "
            query = query.Replace(", )", ")")
            query = query & "SELECT "
            For Each i In c
                For Each ii In cc
                    If i = ii Then
                        query = query & "[" & i & "], "
                    End If
                Next

            Next
            query = query & ") "
            query = query.Replace(", )", " ")
            query = query & "FROM temp_" & m.database_table & ";"

            If m.unique_type = 1 Then
                query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
            End If

            Helper.log(query & vbCrLf)
            Dim cmd4 As SqlCommand = New SqlCommand(query, conn)
            Helper.log("Migration Query: " & query)
            cmd4.ExecuteNonQuery()

            migrated = True
        Catch ex As Exception
            Helper.log(ex.Message & "" & vbCrLf)
        End Try
        conn.Close()

        If migrated Then
            conn.Open()
            Try
                Dim cmd3 As SqlCommand = New SqlCommand("DROP TABLE temp_" & m.database_table, conn)

                cmd3.ExecuteNonQuery()

            Catch ex As Exception
                Helper.log(ex.Message & "" & vbCrLf)
            End Try
            conn.Close()
        End If
    End Sub


End Class