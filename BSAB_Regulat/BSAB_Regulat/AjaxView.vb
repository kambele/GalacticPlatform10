Imports System.Data.SqlClient
Imports SelectPdf
Imports BSAB
Imports BSAB.Helper
Imports System.Configuration

Public Class AjaxView
    Inherits System.Web.UI.Page
    Public db As New BSABEntities
    Public p As module_pages
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load




    End Sub

    Public Shared Sub log(ByVal text As String)
        System.IO.File.AppendAllText("C:/Debug/BS.txt", text & vbCrLf & vbCrLf)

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

    Private Sub DeployModule(ByVal id As Integer)
        Try


            Dim m = db.modules.Single(Function(f) f.id = id)
            Dim conn As New SqlConnection(GetConnectionString(m))

            Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
            'Dim cmd As SqlCommand = New SqlCommand("sp_rename 'entities', 'temp_entities'", conn)

            conn.Open()
            Try

                cmd.ExecuteNonQuery()

            Catch ex As Exception
                System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            'DROP IF EXISTS
            Dim cmddrop As SqlCommand = New SqlCommand("DROP TABLE [dbo].[" & m.database_table & "];", conn)
            conn.Open()
            Try
                cmddrop.ExecuteNonQuery()

            Catch ex As Exception
                System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
            End Try
            conn.Close()

            Try

            Catch ex As Exception

            End Try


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
            query = query & "[date_created] [datetime] NOT NULL DEFAULT(GetDate()),"
            query = query & "[created_by] [bigint] NULL,"
            query = query & "[date_updated] [datetime] NULL,"
            query = query & "[updated_by] [bigint] NULL"
            query = query & ") ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
            m.version = m.version + 1
            db.SaveChanges()


            conn.Open()

            Try

                System.IO.File.AppendAllText("C:/Debug/BS.txt", "Execute: " & query & vbCrLf)
                Dim cmd2 As SqlCommand = New SqlCommand(query, conn)
                Dim exec = cmd2.ExecuteNonQuery()
                System.IO.File.AppendAllText("C:/Debug/BS.txt", "Execute: " & exec & vbCrLf)



                ''Add Constraints
                'For Each i In m.module_items.Where(Function(f) f.control_types.name = "MODULE" And f.foreign_module_id > 0).OrderBy(Function(f) f.sort_order)
                '    query = ""
                'Next




            Catch ex As Exception
                System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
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
                    c.Add(row("Column"))
                    log("Adding Temp: " & row("Column"))
                Next row

                'Current table
                Dim aa As SqlDataAdapter = New SqlDataAdapter("select syscolumns.name as [Column],syscolumns.xusertype as [Type],sysobjects.xtype as [Objtype] from  sysobjects inner join syscolumns on sysobjects.id = syscolumns.id where sysobjects.xtype = 'u' and sysobjects.name = '" & m.database_table & "'", conn)

                Dim dtt As DataTable = New DataTable()
                aa.Fill(dtt)
                Dim cc As List(Of String) = New List(Of String)

                For Each row As DataRow In dtt.Rows
                    cc.Add(row("Column"))
                    log("Adding Cur: " & row("Column"))
                Next row

                'Migrate Data
                query = "SET IDENTITY_INSERT " & m.database_table & " ON; "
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
                query = query & "SET IDENTITY_INSERT " & m.database_table & " OFF; "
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
            System.IO.File.AppendAllText("C:/Debug/BS.txt", ex.Message & "" & vbCrLf)
        End Try
    End Sub


End Class