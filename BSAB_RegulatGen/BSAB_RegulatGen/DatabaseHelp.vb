Imports System.Configuration
Imports System.Data
Imports System.Data.Entity.Core
Imports System.Data.Entity.Infrastructure
Imports System.Data.SqlClient
Imports Newtonsoft.Json


Public Class DatabaseHelp

    Public Shared Function GetDataTable(ByVal datatable As String, Optional where As String = Nothing) As DataTable
        'Try
        '    Dim conn As New SqlConnection(GetConnectionString())
        '    conn.Open()
        '    Dim s = datatable.Split(";")
        '    Dim query As String = ""
        '    If Not where Is Nothing Then
        '        If Not where Is Nothing Or where <> "" Then
        '            query = "SELECT TOP 100 id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE is_deleted = 0 AND " & where
        '        End If
        '    Else
        '        query = "SELECT TOP 100 id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE is_deleted = 0 "
        '    End If
        '    If s.Length = 3 Then
        '        query = query & " ORDER BY " & s(2)
        '    Else
        '        query = query & " ORDER BY " & s(1)
        '    End If
        '    Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
        '    Utils.log("" & query & vbCrLf)
        '    Dim dt As DataTable = New DataTable()
        '    a.Fill(dt)
        '    conn.Close()
        '    Return dt
        'Catch ex As Exception
        '    Try
        '        Dim conn As New SqlConnection(GetConnectionString())
        '        conn.Open()
        '        Dim s = datatable.Split(";")
        '        Dim query As String = ""
        '        If Not where Is Nothing Then
        '            If Not where Is Nothing Or where <> "" Then
        '                query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE " & where
        '            End If
        '        Else
        '            query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & "  "
        '        End If
        '        If s.Length = 3 Then
        '            query = query & " ORDER BY " & s(2)
        '        Else
        '            query = query & " ORDER BY " & s(1)
        '        End If
        '        Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
        '        Utils.log("" & query & vbCrLf)
        '        Dim dt As DataTable = New DataTable()
        '        a.Fill(dt)
        '        conn.Close()
        '        Return dt
        '    Catch ex1 As Exception
        '        Return Nothing
        '    End Try
        'End Try
        Dim conn As New SqlConnection(GetConnectionString())
        Try

            conn.Open()
            Dim s = datatable.Split(";")
            Dim query As String = ""
            If Not where Is Nothing Then
                If Not where Is Nothing Or where <> "" Then
                    query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE " & where
                End If
            Else
                query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & "  "
            End If
            If s.Length = 3 Then
                query = query & " ORDER BY " & s(2)
            Else
                query = query & " ORDER BY " & s(1)
            End If
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
            Utils.log("" & query & vbCrLf)
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)

            Return dt
        Catch ex1 As Exception
            Return Nothing
        Finally
            conn.Close()
        End Try


    End Function


    Public Shared Function GetDataTable(ByVal datatable As String, ByVal connectionString As String, ByVal Session As Dictionary(Of String, Object), Optional where As String = Nothing) As DataTable
        'Try
        '    Dim conn As New SqlConnection(GetConnectionString())
        '    conn.Open()
        '    Dim s = datatable.Split(";")
        '    Dim query As String = ""
        '    If Not where Is Nothing Then
        '        If Not where Is Nothing Or where <> "" Then
        '            query = "SELECT TOP 100 id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE is_deleted = 0 AND " & where
        '        End If
        '    Else
        '        query = "SELECT TOP 100 id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE is_deleted = 0 "
        '    End If
        '    If s.Length = 3 Then
        '        query = query & " ORDER BY " & s(2)
        '    Else
        '        query = query & " ORDER BY " & s(1)
        '    End If
        '    Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
        '    Utils.log("" & query & vbCrLf)
        '    Dim dt As DataTable = New DataTable()
        '    a.Fill(dt)
        '    conn.Close()
        '    Return dt
        'Catch ex As Exception
        '    Try
        '        Dim conn As New SqlConnection(GetConnectionString())
        '        conn.Open()
        '        Dim s = datatable.Split(";")
        '        Dim query As String = ""
        '        If Not where Is Nothing Then
        '            If Not where Is Nothing Or where <> "" Then
        '                query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE " & where
        '            End If
        '        Else
        '            query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & "  "
        '        End If
        '        If s.Length = 3 Then
        '            query = query & " ORDER BY " & s(2)
        '        Else
        '            query = query & " ORDER BY " & s(1)
        '        End If
        '        Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
        '        Utils.log("" & query & vbCrLf)
        '        Dim dt As DataTable = New DataTable()
        '        a.Fill(dt)
        '        conn.Close()
        '        Return dt
        '    Catch ex1 As Exception
        '        Return Nothing
        '    End Try
        'End Try
        Dim conn As New SqlConnection(connectionString)
        Try

            conn.Open()
            Dim s = datatable.Split(";")
            Dim query As String = ""
            If Not where Is Nothing Then
                If Not where Is Nothing Or where <> "" Then
                    query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE " & where
                End If
            Else
                query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & "  "
            End If
            If s.Length = 3 Then
                query = query & " ORDER BY " & s(2)
            Else
                query = query & " ORDER BY " & s(1)
            End If
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
            Helper.SystemLog("Datatable Query", query & vbCrLf, "Info", Session)
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)

            Return dt
        Catch ex1 As Exception
            Helper.SystemLog("Datatable Query", ex1.Message, "Error", Session)
            Return Nothing
        Finally
            conn.Close()
        End Try


    End Function

    Public Shared Function GetModuleDataViewer(ByVal m As [module], ByVal where As String, ByVal page As String, ByVal count As Integer) As DataTable


        If where = "" Then
            where = " WHERE is_deleted = 0 "
        Else
            where = " WHERE " & where & " AND is_deleted = 0 "
        End If

        Dim sql = "SELECT  * FROM " & m.database_table & " " & where & " "

        Helper.log("SQL : " & sql, False)
        Dim conn As New SqlConnection(GetConnectionString(m))
        Try

            conn.Open()


            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)

            Return dt
        Catch ex As Exception
            Return Nothing
        Finally
            conn.Close()
        End Try



    End Function


    Public Shared Function GetData(ByVal m As [module], ByVal where As String) As DataTable
        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing
        Try
            where = where.Replace("WHERE", "")


            conn.Open()

            If where = "" Then
                where = " WHERE is_deleted = 0 "
            Else
                where = " WHERE " & where & " AND is_deleted = 0 "
            End If





            Dim sql = "SELECT *, " & m.alias & " as 'alias_value' FROM " & m.database_table & " " & where

            Helper.log("SQL : " & sql, True)
            Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

            dt = New DataTable()
            a.Fill(dt)

        Catch ex As Exception
        Finally
            conn.Close()
        End Try



        Return dt
    End Function


    Public Shared Function GetData(ByVal query As String) As DataTable
        Dim conn As New SqlConnection(GetConnectionString())
        Dim dt As DataTable = Nothing
        Try


            Helper.log("SQL : " & query, True)
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

            dt = New DataTable()
            a.Fill(dt)

        Catch ex As Exception
        Finally
            conn.Close()
        End Try



        Return dt
    End Function



    Public Shared Function GetModuleData(ByVal m As [module], ByVal id As String) As DataTable
        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing
        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT * FROM " & m.database_table & " WHERE id = '" & id.ToString & "'", conn)
            dt = New DataTable
            a.Fill(dt)
        Catch ex As Exception
        Finally
            conn.Close()
        End Try
        Return dt
    End Function

    Public Shared Function GetModuleDataRow(ByVal m As [module], ByVal id As String) As DataRow
        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing
        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT * FROM " & m.database_table & " WHERE id = '" & id.ToString & "'", conn)
            dt = New DataTable
            a.Fill(dt)
            conn.Close()
        Catch ex As Exception
        End Try
        If Not dt Is Nothing Then
            If Not dt.Rows Is Nothing Then
                Dim r = dt.Rows

                Return r(0)
            Else
                Return Nothing
            End If
        Else
            Return Nothing
        End If


    End Function
    'Public Shared Function GetModuleData(ByVal m As [module], ByVal id As String) As DataTable
    '    Dim conn As New SqlConnection(GetConnectionString(m))
    '    Dim dt As DataTable = Nothing
    '    Try
    '        conn.Open()
    '        Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT * FROM " & m.database_table & " WHERE id = '" & id & "'", conn)
    '        dt = New DataTable
    '        a.Fill(dt)
    '    Catch ex As Exception

    '    Finally
    '        conn.Close()
    '    End Try





    '    Return dt
    'End Function
    Public Shared Function GetModuleSingleData(ByVal m As [module], ByVal id As Integer) As DataRow
        Dim row As DataRow
        Dim conn As New SqlConnection(GetConnectionString(m))
        conn.Open()
        Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT * FROM " & m.database_table & " WHERE id = '" & id.ToString & "'", conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        For Each r In dt.Rows
            row = r
        Next



        conn.Close()
        If Not row Is Nothing Then
            Return row
        Else
            Return Nothing
        End If

    End Function
    Public Shared Function GetQueryDatatable(ByVal query As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim conn As New SqlConnection(GetConnectionString())

        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)


            a.Fill(dt)

        Catch ex As Exception
        Finally
            conn.Close()
        End Try




        Return dt
    End Function
    Public Shared Function GetQueryDatatable(ByVal query As String, ByVal connString As String, Optional Session As Dictionary(Of String, Object) = Nothing) As DataTable

        If Not Session Is Nothing Then
            Helper.SystemLog("GetQueryDatatable", query, "Info", Session)
        End If
        Dim dt As DataTable = New DataTable()
        Dim conn As New SqlConnection(connString)

        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)


            a.Fill(dt)

        Catch ex As Exception
        Finally
            conn.Close()
        End Try




        Return dt
    End Function
    Public Shared Function GetQueryDataRow(ByVal query As String, ByVal connString As String, Optional Session As Dictionary(Of String, Object) = Nothing) As DataRow

        If Not Session Is Nothing Then
            Helper.SystemLog("GetQueryDatatable", query, "Info", Session)
        End If
        Dim dr As DataRow = Nothing
        Dim dt As DataTable = New DataTable()
        Dim conn As New SqlConnection(connString)

        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)


            a.Fill(dt)
            For Each r In dt.Rows
                dr = r
            Next

        Catch ex As Exception
        Finally
            conn.Close()
        End Try




        Return dr
    End Function
    Public Shared Function GetAllModuleData(ByVal m As [module], ByVal where As String, ByVal total As Integer, Optional orderBy As String = "", Optional limit As String = "100") As DataTable



        Dim conn As New SqlConnection(GetConnectionString(m))
        conn.Open()

        If where = "" Then
            where = " WHERE is_deleted = 0 "
        Else

            where = where & " AND is_deleted = 0 "
        End If
        where = where & " " & orderBy
        Helper.log("Query: SELECT  * FROM " & m.database_table & " " & where & " " & orderBy)
        Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT *," & m.alias & " as 'alias_value' FROM [" & m.database_table & "] " & where, conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        conn.Close()


        Return dt
    End Function

    Public Shared Function GetAllModuleStatData(ByVal m As [module], ByVal where As String) As DataTable

        Dim conn As New SqlConnection(GetConnectionString(m))
        conn.Open()

        If where = "" Then
            where = " WHERE is_deleted = 0 "
        Else
            where = " WHERE " & where & " AND is_deleted = 0 "
        End If






        Dim sql = "SELECT  *, (SELECT COUNT(*) FROM " & m.database_table & " " & where & ") as 'total', '1' as 'pagination' FROM " & m.database_table & " " & where
        Helper.log("SQL : " & sql)
        Dim a As SqlDataAdapter = New SqlDataAdapter(sql, conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        conn.Close()


        Return dt
    End Function

    Public Shared Function GetAllModuleDataCount(ByVal m As [module], ByVal where As String) As Integer

        Dim count = 0

        Try
            Dim conn As New SqlConnection(GetConnectionString(m))
            conn.Open()

            If where = "" Then
                where = " WHERE is_deleted = 0 "
            Else
                where = where & " AND is_deleted = 0 "
            End If


            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT COUNT(*) as 'total' FROM [" & m.database_table & "] " & where & " ", conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            conn.Close()

            For Each r In dt.Rows
                count = r("total")
            Next
        Catch ex As Exception

        End Try



        Return count
    End Function

    Public Shared Function GetModuleDataWhere(ByVal m As [module], ByVal where As String) As DataTable
        Return Helper.GetDataByWhere(m, where)

    End Function
    Public Shared Function GetModuleDataWhereHtml(ByVal m As [module], ByVal where As String, ByVal Session As Dictionary(Of String, Object)) As DataTable
        Return Helper.GetDataByWhereHtml(m, where, Session)

    End Function
    Public Shared Function GetModuleDataWhere(ByVal m As [module], ByVal where As String, ByVal orderBy As String) As DataTable
        Return Helper.GetDataByWhere(m, where, orderBy)

    End Function
    Public Shared Function GetDataTable(ByVal datatable As String, ByVal m As [module], Optional where As String = Nothing) As DataTable
        Dim conn As New SqlConnection(GetConnectionString(m))
        Dim dt As DataTable = Nothing
        Try

            conn.Open()
            Dim s = datatable.Split(";")
            Dim query As String = ""
            If Not where Is Nothing Then
                If Not where Is Nothing Or where <> "" Then
                    query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0) & " WHERE " & where

                End If
            Else
                query = "SELECT id, " & s(1) & " as datavalue FROM " & s(0)
            End If

            If query.EndsWith("WHERE ") Then
                query = query.Replace("WHERE ", "")
            End If

            If s.Length = 3 Then
                query = query & " ORDER BY " & s(2)
            Else
                query = query & " ORDER BY " & s(1)
            End If
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
            ''Utils.log("" & query & vbCrLf)
            dt = New DataTable()
            a.Fill(dt)



        Catch ex As Exception
        Finally
            conn.Close()
        End Try

        Return dt

    End Function

    Public Shared Function GetAliasValue(ByVal m As [module], ByVal row As DataRow, ByVal item As module_items) As String
        Dim value = ""
        Dim conn As New SqlConnection(GetConnectionString(m))
        Try

            conn.Open()
            Dim query = "SELECT " & m.alias & " as datavalue FROM " & m.database_table & " WHERE id = '" & row(item.database_column).ToString & "'"
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each r As DataRow In dt.Rows
                Dim v = r(0)
                If Not IsDBNull(v) Then
                    value = v.ToString
                End If

            Next




        Catch ex As Exception
        Finally
            conn.Close()
        End Try

        Return value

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





    Public Shared Sub RenameDatabaseTable(ByVal m As [module])
        Dim conn As New SqlConnection(GetConnectionString())
        Dim cmd As SqlCommand = New SqlCommand("sp_rename '" & m.database_table & "', 'temp_" & m.database_table & "'", conn)
    End Sub

    Public Shared Function GetAppSetting(ByVal name As String) As String
        Dim value As String = ""
        Dim conn As New SqlConnection(GetConnectionString())
        conn.Open()
        Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT app_value FROM system_application_settings WHERE name = '" & name & "'", conn)

        Dim dt As DataTable = New DataTable()
        a.Fill(dt)
        For Each row As DataRow In dt.Rows
            Dim v = row("app_value")
            If Not IsDBNull(v) Then
                value = v
            End If

        Next row

        conn.Close()

        Return value
    End Function

    Public Shared Function GetFieldValue(ByVal table As String, ByVal select_column As String, ByVal where_column As String, ByVal where_value As String) As String
        Dim value As String = ""
        Dim conn As New SqlConnection(GetConnectionString())

        Try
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
        Catch ex As Exception
        Finally
            conn.Close()
        End Try




        Return value
    End Function
    Public Shared Function GetFieldValue(ByVal table As String, ByVal select_column As String, ByVal where_column As String, ByVal where_value As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim value As String = ""
        Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))

        Try
            conn.Open()
            Dim query = "SELECT " & select_column & " FROM " & table & " WHERE " & where_column & " = '" & where_value & "' "
            Helper.SystemLog("GetFieldValue", query, "Info", Session)
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(select_column)
                If Not IsDBNull(v) Then
                    value = v.ToString()
                End If

            Next row
        Catch ex As Exception
            Helper.SystemLog("GetFieldValue", ex.Message, "Info", Session)
        Finally
            conn.Close()
        End Try


        Helper.SystemLog("GetFieldValue", value, "Info", Session)

        Return value
    End Function
    Public Shared Function GetUser(ByVal id As String) As DataRow
        Dim value As String = ""
        Dim conn As New SqlConnection(GetConnectionString())
        Dim user As DataRow
        Try
            Dim a As SqlDataAdapter = New SqlDataAdapter("SELECT * FROM users WHERE id = '" & id & "' ", conn)
            conn.Open()
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)

            For Each row As DataRow In dt.Rows
                user = row

            Next row
        Catch ex As Exception
        Finally
            conn.Close()
        End Try





        Return user


    End Function

    Public Shared Function GetQueryValue(ByVal query As String, ByVal return_column As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim value As String = ""
        Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
        Helper.SystemLog("GetQueryValue", query, "Info", Session)
        Try
            conn.Open()
            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(return_column)
                If Not IsDBNull(v) Then
                    value = v
                End If

            Next row
        Catch ex As Exception
            Helper.SystemLog("GetQueryValue", query, "Error", Session)
            Helper.SystemLog("GetQueryValue", ex.Message, "Error", Session)
        Finally
            conn.Close()
        End Try



        Helper.SystemLog("GetQueryValue", "Value: " & value, "Info", Session)
        Return value
    End Function

    Public Shared Function GetQueryValue(ByVal query As String, ByVal Session As Dictionary(Of String, Object)) As String
        Dim value As String = ""
        Helper.SystemLog("GetQueryValue", query, "Info", Session)
        Dim conn As New SqlConnection(Helper.GetDataSessionConnectionString(Session))
        conn.Open()
        Try

            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)

            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(0)
                If Not IsDBNull(v) Then
                    value = v.ToString()
                End If
            Next row
            Helper.SystemLog("GetQueryValue", "Value: " & value, "Info", Session)
        Catch ex As Exception
            Helper.SystemLog("GetQueryValue", "Exception: " & ex.Message, "Error", Session)
            Helper.SystemLog("GetQueryValue", ex.StackTrace, "Error", Session)
            ''value = query
        End Try
        conn.Close()
        Return value
    End Function


    Public Shared Function GetItemInitialValue(ByVal item As module_items, ByVal row As Dictionary(Of String, String), ByVal prefix As String, Optional Session As Dictionary(Of String, Object) = Nothing) As String
        Dim value = ""
        If Not item.initial_value_expression Is Nothing And item.initial_value_expression <> "" Then
            Dim q = Helper.ParseQueryFromFormHtml(item.module, Session, row, item.initial_value_expression, prefix)
            If Not q.StartsWith("SELECT") Or Not q.StartsWith("select") Or Not q.StartsWith("Select") Then
                q = "SELECT " & q
            End If
            value = DatabaseHelp.GetQueryValue(q, Session)
        Else
            Dim sourceTable = DatabaseHelp.GetQueryValue("SELECT database_table FROM modules WHERE id = " & item.initial_value_module.ToString, "database_table", Session)
            Dim sourceColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.initial_value_item.ToString, "database_column", Session)
            Dim whereColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.initial_value_where_item.ToString, "database_column", Session)

            If row.ContainsKey(whereColumn & prefix) Then
                value = DatabaseHelp.GetQueryValue("SELECT [" & sourceColumn & "] FROM [" & sourceTable & "] WHERE [id] = '" & row(whereColumn & prefix) & "'", sourceColumn, Session)
            End If
        End If
        Return value
    End Function

    Public Shared Function GetItemCalculatedValue(ByVal item As module_items, ByVal row As DataRow, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing) As String
        Dim value = ""
        If item.calculated_value_expression Is Nothing Or item.calculated_value_expression = "" Then
            Dim sourceTable = DatabaseHelp.GetQueryValue("SELECT database_table FROM modules WHERE id = " & item.calculated_value_module.ToString, "database_table", Session)
            Dim sourceColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.calculated_value_item.ToString, "database_column", Session)
            Dim whereColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.calculated_value_where_item.ToString, "database_column", Session)


            Try
                value = DatabaseHelp.GetQueryValue("SELECT [" & sourceColumn & "] FROM [" & sourceTable & "] WHERE [id] = '" & row(whereColumn).ToString() & "'", sourceColumn, Session)
                Helper.ExecuteQuery("UPDATE [" & item.module.database_table & "] SET [" & item.database_column & "] = '" & value & "' WHERE id = '" & row("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))

            Catch ex As Exception
                value = ex.Message
            End Try
        Else
            value = DatabaseHelp.GetQueryValue(Helper.ParseQueryHtml(item.module, row, item.calculated_value_expression, Session, Form), Session)
            Helper.ExecuteQuery("UPDATE [" & item.module.database_table & "] SET [" & item.database_column & "] = '" & value & "' WHERE id = '" & row("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))

        End If


        Return value
    End Function

    Public Shared Function GetItemBillToValue(ByVal item As module_items, ByVal row As DataRow, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing) As String
        Dim value = ""
        If Not item.bill_to_expression Is Nothing And item.bill_to_expression <> "" Then

            value = DatabaseHelp.GetQueryValue(Helper.ParseQueryHtml(item.module, row, item.bill_to_expression, Session, Form), Session)



        Else
            'Helper.ExecuteQuery("UPDATE [" & item.module.database_table & "] SET [" & item.database_column & "] = '" & value & "' WHERE id = '" & row("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))
            Dim sourceTable = DatabaseHelp.GetQueryValue("SELECT database_table FROM modules WHERE id = " & item.bill_to_module.ToString, "database_table", Session)
            Dim sourceColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.bill_to_item.ToString, "database_column", Session)
            Dim whereColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.bill_to_where_value_item.ToString, "database_column", Session)


            Try
                value = DatabaseHelp.GetQueryValue("SELECT [" & sourceColumn & "] FROM [" & sourceTable & "] WHERE [id] = '" & row(whereColumn).ToString() & "'", sourceColumn, Session)
                'Helper.ExecuteQuery("UPDATE [" & item.module.database_table & "] SET [" & item.database_column & "] = '" & value & "' WHERE id = '" & row("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))

            Catch ex As Exception
                'value = ex.Message
            End Try
        End If


        Return value
    End Function
    Public Shared Function GetItemBillFromValue(ByVal item As module_items, ByVal row As DataRow, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing) As String
        Dim value = ""
        If Not item.bill_from_expression Is Nothing And item.bill_from_expression <> "" Then
            Helper.SystemLog("CreateModulePageDataAPI:Payment", "Bill From: " & item.bill_from_expression, "Info", Session)
            value = DatabaseHelp.GetQueryValue(Helper.ParseQueryHtml(item.module, row, item.bill_from_expression, Session, Form), Session)



        Else
            'Helper.ExecuteQuery("UPDATE [" & item.module.database_table & "] SET [" & item.database_column & "] = '" & value & "' WHERE id = '" & row("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))
            Dim sourceTable = DatabaseHelp.GetQueryValue("SELECT database_table FROM modules WHERE id = " & item.bill_from_module.ToString, "database_table", Session)
            Dim sourceColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.bill_from_item.ToString, "database_column", Session)
            Dim whereColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.bill_from_where_value_item.ToString, "database_column", Session)


            Try
                value = DatabaseHelp.GetQueryValue("SELECT [" & sourceColumn & "] FROM [" & sourceTable & "] WHERE [id] = '" & row(whereColumn).ToString() & "'", sourceColumn, Session)
                'Helper.ExecuteQuery("UPDATE [" & item.module.database_table & "] SET [" & item.database_column & "] = '" & value & "' WHERE id = '" & row("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))

            Catch ex As Exception
                'value = ex.Message
            End Try
        End If


        Return value
    End Function

    Public Shared Function GetItemInitialValue(ByVal item As module_items, ByVal row As DataRow, Optional Session As Dictionary(Of String, Object) = Nothing, Optional Form As Dictionary(Of String, String) = Nothing) As String
        Dim value = ""
        If item.initial_value_expression Is Nothing Or item.initial_value_expression = "" Then
            Dim sourceTable = DatabaseHelp.GetQueryValue("SELECT database_table FROM modules WHERE id = " & item.initial_value_module.ToString, "database_table", Session)
            Dim sourceColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.initial_value_item.ToString, "database_column", Session)
            Dim whereColumn = DatabaseHelp.GetQueryValue("SELECT database_column FROM module_items WHERE id = " & item.initial_value_where_item.ToString, "database_column", Session)


            Try
                value = DatabaseHelp.GetQueryValue("SELECT [" & sourceColumn & "] FROM [" & sourceTable & "] WHERE [id] = '" & row(whereColumn).ToString() & "'", sourceColumn, Session)
            Catch ex As Exception
            End Try
        Else
            value = DatabaseHelp.GetQueryValue(Helper.ParseQueryHtml(item.module, row, item.initial_value_expression, Session, Form), Session)
            Helper.ExecuteQuery("UPDATE [" & item.module.database_table & "] SET [" & item.database_column & "] = '" & value & "' WHERE id = '" & row("id").ToString() & "'", Helper.GetDataSessionConnectionString(Session))

        End If


        Return value
    End Function
    Public Shared Function GetDefaultQueryValue(ByVal query As String) As String
        Dim value As String = ""
        Dim conn As New SqlConnection(GetConnectionString())

        Try

            Dim a As SqlDataAdapter = New SqlDataAdapter(query, conn)
            conn.Open()
            Dim dt As DataTable = New DataTable()
            a.Fill(dt)
            For Each row As DataRow In dt.Rows
                Dim v = row(0)
                If Not IsDBNull(v) Then
                    value = v
                End If

            Next row


            log("Default Value: Ok: " & query)

        Catch ex As Exception
            log("Default Value: Error: " & query)
            log("Default Value: Error: " & ex.Message)
        Finally
            conn.Close()
        End Try

        Return value

    End Function
    Public Shared Sub log(ByVal text As String)
        System.IO.File.AppendAllText("C:/Debug/BS.txt", text & vbCrLf & vbCrLf)

    End Sub
End Class



