''
'Imports System.Data.SqlClient
'Imports System.Data
'Imports System.Globalization
'Imports System.Runtime.Remoting.Channels
'Imports Microsoft.SqlServer
'Imports Telerik.WinControls.UI
'Imports Telerik.WinControls.UI.SplashScreen
'Imports System.Runtime.Remoting.Messaging
'Imports Microsoft.VisualBasic.ApplicationServices

'Public Class Menstration
'    Private countdown As Integer
'    Private timer As Timer
'    Private currentProgress As Integer = 0
'    Public BloodLogo = My.Resources.blood
'    Private dtDates As DataTable
'    Private gblDialogResult As String

'    Private Sub ShowSplash()
'        Me.Enabled = False
'        timer = New Timer()
'        timer.Interval = 50
'        AddHandler timer.Tick, AddressOf Timer_Tick
'        timer.Start()
'        Dim splashSize As System.Drawing.Size = New System.Drawing.Size(714, 647)
'        Dim location As System.Drawing.Point = New System.Drawing.Point((Me.Width) - splashSize.Width, (Me.Height) - splashSize.Height - 25)
'        Dim img As New Bitmap(BloodLogo, Me.Width - 2, Me.Height - 100)
'        Dim settings As New RadSplashScreenSettings() With {
'            .StartPosition = SplashStartPosition.Manual,
'            .Location = Me.PointToScreen(location),
'            .Size = splashSize,
'            .Image = img,
'            .State = SplashScreenProgressIndicatorState.Determinate,
'            .Text = "Loading... 0%",
'            .FooterText = "Menstration Tracker. All Rights Reserved."
'        }
'        Telerik.WinControls.UI.RadSplashScreenManager.Show(settings)
'    End Sub

'    Private Sub Timer_Tick(ByVal sender As Object, ByVal e As EventArgs)
'        If Me.currentProgress < 100 Then
'            Me.currentProgress = Math.Min(100, Me.currentProgress + 10)
'            RadSplashScreenManager.SetProgress(currentProgress)
'            RadSplashScreenManager.SetContent(String.Format("Loading... {0}%", Me.currentProgress))

'            If Me.currentProgress = 100 Then
'                RadSplashScreenManager.SetContent("Complete")
'                System.Threading.Thread.Sleep(1000)
'            End If
'        Else
'            Me.currentProgress = 0
'            Me.timer.[Stop]()
'            RadSplashScreenManager.Close()
'            Me.Enabled = True
'        End If
'    End Sub

'    Private Sub Menstration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
'        Dim dt As New DataTable
'        Dim User(7) As String
'        Dim i As Integer = 0
'        ShowSplash()
'        gblDialogResult = InputBox("Enter you Username.", "Login", "Rhonda\Elizabeth\Eva")
'        dt = FillDataTableFromSQL("SELECT * FROM [Menstration_users].[dbo].[Menstration_user_tbl]")
'        For Each row As DataRow In dt.Rows
'            If row.Item("FName") = gblDialogResult Then
'                User(i) = row.Item("FName")
'            End If
'        Next
'        If Not IsNothing(User(0)) Then
'            rdateDatePicker.Text = Now
'            getDateGrid(gblDialogResult)
'            rgvDates.Refresh()
'        Else
'            MessageBox.Show(vbTab + vbTab + "         User Not Found." + vbCrLf + vbTab + vbTab + "           Access Denied." + vbCrLf + "If you would like Access Please contact the System Admin. TIM")
'            Me.Close()
'        End If

'    End Sub

'    Public Function FillDataTableFromSQL(ByVal sqlcmd As String) As DataTable
'        Dim connection As SqlConnection = New SqlConnection()
'        connection.ConnectionString = "Data Source = TIMSNEWPC; Initial Catalog = Menstration_DateTracker; Integrated Security = True"
'        connection.Open()
'        Dim adapt1 As SqlDataAdapter = New SqlDataAdapter(sqlcmd, connection)
'        Dim dt As New DataTable
'        adapt1.Fill(dt)
'        'rgvDates.DataSource = dt
'        Return dt
'    End Function

'    Public Function getUsers(ByVal storedProc As String, ByVal connString As String)
'        Dim dt As New DataTable
'        Try
'            Dim dadAdapter As SqlDataAdapter
'            Dim conDVS As New SqlConnection(connString)

'            dadAdapter = New SqlDataAdapter(storedProc, connString)
'            dadAdapter.SelectCommand.CommandTimeout = 3600
'            dadAdapter.SelectCommand.CommandType = CommandType.StoredProcedure

'            dadAdapter.Fill(dt)
'            dadAdapter.SelectCommand.Parameters.Clear()

'        Catch ex As Exception
'            'nothing
'        End Try
'        Return dt
'    End Function

'    Private Sub getDateGrid(ByVal User As String)
'        If User = "" Then Me.Close()

'        Try
'            If rgvDates.Columns.Count > 0 Then rgvDates.Columns.Clear()
'            Dim dt As New DataTable
'            dtDates = FillDataTableFromSQL("SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl Where [User] = '" + User + "' ORDER BY ID DESC")
'            If Not IsNothing(dtDates) AndAlso dtDates.Rows.Count > 0 Then
'                dtDates.Columns("DateStarted").ColumnName = "Date Started"
'                dtDates.Columns("EstimatedNextStartDate").ColumnName = "Estimated Next Start Date"
'                dtDates.Columns("Early").ColumnName = "Early Start"
'                dtDates.Columns("Late").ColumnName = "Late Start"
'                dtDates.Columns("User").ColumnName = "Name"

'                rgvDates.DataSource = dtDates
'                rgvDates.Columns("id").IsVisible = False
'                rgvDates.Columns("Date Started").ReadOnly = True
'                rgvDates.Columns("Estimated Next Start Date").ReadOnly = True
'                rgvDates.Columns("Early Start").ReadOnly = True
'                rgvDates.Columns("Late Start").ReadOnly = True
'                rgvDates.Columns("Name").IsVisible = False


'                For Each col In rgvDates.Columns
'                    col.TextAlignment = ContentAlignment.MiddleCenter
'                Next
'            Else Exit Sub
'            End If

'        Catch ex As Exception
'            MessageBox.Show(ex.Message.ToString)
'        End Try

'        rgvDates.Refresh()
'    End Sub

'    Private Sub rdateDatePicker_Closed(sender As Object, args As RadPopupClosedEventArgs) Handles rdateDatePicker.Closed
'        Dim nextStart As Date
'        nextStart = DateAdd("D", 27, sender.text)
'        rtxtNextStart.Text = nextStart.ToString("D")
'    End Sub

'Private Function getData()
'    Dim nextStart As Date
'    Dim oneYear As Date
'    Dim startDay As Date
'    Dim nextDay As String

'    nextStart = DateAdd("D", 27, rdateDatePicker.Value)
'    oneYear = DateAdd("yyyy", -1, rdateDatePicker.Value)
'    startDay = rdateDatePicker.Value.ToShortDateString()
'    nextDay = nextStart.ToLongDateString()
'    Dim xrow As Integer
'    Dim early As String
'    Dim late As String
'    If rgvDates.Columns.Count = 0 Then
'        early = 0
'        late = 0
'        FillDataTableFromSQL("INSERT INTO [Menstration_DateTracker].[dbo].[Menstration_Tracker_Main_tbl] VALUES ('" + startDay + "', '" + nextDay + "', '" + early + "', '" + late + "', '" + gblDialogResult + "')")
'        FillDataTableFromSQL("SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl Where [User] = '" + gblDialogResult + "' ORDER BY DateStarted DESC")
'    Else
'        xrow = rgvDates.CurrentRow.Index
'        Dim first As Date = startDay
'        Dim second As Date = rgvDates.Rows(xrow).Cells("Estimated Next Start Date").Value
'        Dim check As Integer = DateDiff("d", first, second)
'        If DateDiff("d", first, second) > 0 Then
'            early = DateDiff("d", first, second)
'            late = 0
'        Else
'            late = Math.Abs(DateDiff("d", first, second))
'            early = 0
'        End If
'        FillDataTableFromSQL("INSERT INTO Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl VALUES ('" + startDay + "', '" + nextDay + "', '" + early + "', '" + late + "', '" + gblDialogResult + "')")
'    End If
'    rgvDates.Refresh()
'End Function

'    Private Sub rbtnSave_Click(sender As Object, e As EventArgs) Handles rbtnSave.Click
'        getData()
'        getDateGrid(gblDialogResult)
'    End Sub

'    Private Sub rbtnLogout_Click(sender As Object, e As EventArgs) Handles rbtnLogout.Click
'        Dim dt As New DataTable
'        Dim User(7) As String
'        Dim i As Integer = 0
'        gblDialogResult = InputBox("Enter you Username.", "Login", "Rhonda\Elizabeth\Eva")
'        dt = FillDataTableFromSQL("SELECT * FROM [Menstration_users].[dbo].[Menstration_user_tbl]")
'        For Each row As DataRow In dt.Rows
'            If row.Item("FName") = gblDialogResult Then
'                User(i) = row.Item("FName")
'            End If
'        Next
'        If Not IsNothing(User(0)) Then
'            rdateDatePicker.Text = Now
'            getDateGrid(gblDialogResult)
'            rgvDates.Refresh()
'        Else
'            MessageBox.Show(vbTab + vbTab + "         User Not Found." + vbCrLf + vbTab + vbTab + "           Access Denied." + vbCrLf + "If you would like Access Please contact the System Admin. TIM")
'            Me.Close()
'        End If
'    End Sub
'End Class
Option Strict On
Option Explicit On

Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Globalization
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.SplashScreen

Imports System.Runtime.Remoting.Channels
Imports Microsoft.SqlServer
Imports System.Runtime.Remoting.Messaging
Imports Microsoft.VisualBasic.ApplicationServices

Public Class Menstration
    ' Use a single, well-scoped connection string.
    Private Const ConnectionString As String = "Data Source=TIMSNEWPC;Initial Catalog=Menstration_DateTracker;Integrated Security=True"

    Private countdown As Integer
    Private uiTimer As System.Windows.Forms.Timer
    Private currentProgress As Integer = 0
    Private BloodLogo As Image = My.Resources.blood
    Private dtDates As DataTable
    Private currentUser As String

    ' ---------- Form lifecycle ----------
    Private Sub Menstration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowSplash()
        currentUser = PromptForUser()
        If String.IsNullOrWhiteSpace(currentUser) Then
            MessageBox.Show("No user provided. The application will close.")
            Me.Close()
            Return
        End If

        rdateDatePicker.Value = DateTime.Now
        LoadDateGrid(currentUser)
    End Sub

    ' ---------- Splash / Progress ----------
    Private Sub ShowSplash()
        Me.Enabled = False
        uiTimer = New System.Windows.Forms.Timer() With {.Interval = 50}
        AddHandler uiTimer.Tick, AddressOf Timer_Tick
        uiTimer.Start()

        Dim splashSize As Size = New Size(714, 647)
        Dim location As Point = New Point((Me.Width) - splashSize.Width, (Me.Height) - splashSize.Height - 25)
        Dim img As New Bitmap(BloodLogo, Me.Width - 2, Me.Height - 100)

        Dim settings As New RadSplashScreenSettings() With {
            .StartPosition = SplashStartPosition.Manual,
            .location = Me.PointToScreen(location),
            .Size = splashSize,
            .Image = img,
            .State = SplashScreenProgressIndicatorState.Determinate,
            .Text = "Loading... 0%",
            .FooterText = "Menstration Tracker. All Rights Reserved."
        }

        RadSplashScreenManager.Show(settings)
    End Sub

    Private Sub Timer_Tick(ByVal sender As Object, ByVal e As EventArgs)
        If currentProgress < 100 Then
            currentProgress = Math.Min(100, currentProgress + 10)
            RadSplashScreenManager.SetProgress(currentProgress)
            RadSplashScreenManager.SetContent(String.Format("Loading... {0}%", currentProgress))

            If currentProgress = 100 Then
                RadSplashScreenManager.SetContent("Complete")
                System.Threading.Thread.Sleep(500)
            End If
        Else
            currentProgress = 0
            uiTimer?.Stop()
            uiTimer?.Dispose()
            RadSplashScreenManager.Close()
            Me.Enabled = True
        End If
    End Sub

    ' ---------- Database helpers ----------
    Private Function ExecuteQuery(sql As String, Optional parameters As IEnumerable(Of SqlParameter) = Nothing) As DataTable
        Dim dt As New DataTable()
        Try
            Using con As New SqlConnection(ConnectionString)
                Using cmd As New SqlCommand(sql, con)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters.ToArray())
                    End If
                    Using da As New SqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Consider logging. For now surface the error.
            MessageBox.Show($"Database query error: {ex.Message}")
        End Try
        Return dt
    End Function

    Private Function ExecuteNonQuery(sql As String, Optional parameters As IEnumerable(Of SqlParameter) = Nothing) As Integer
        Try
            Using con As New SqlConnection(ConnectionString)
                Using cmd As New SqlCommand(sql, con)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters.ToArray())
                    End If
                    con.Open()
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show($"Database write error: {ex.Message}")
            Return -1
        End Try
    End Function

    ' ---------- User / login ----------
    Private Function PromptForUser() As String
        Dim attempts As Integer = 0
        While attempts < 3
            Dim input As String = InputBox("Enter you Username.", "Login", "Rhonda \ Elizabeth \ Eva")
            If String.IsNullOrWhiteSpace(input) Then
                attempts += 1
                If attempts <= 3 Then Return String.Empty
                MessageBox.Show("Please enter a username.")
                Continue While
            End If

            Dim dt As DataTable = ExecuteQuery("SELECT TOP(1) FName, LName FROM [Menstration_users].[dbo].[Menstration_user_tbl] WHERE FName = @fname",
                                               New SqlParameter() {New SqlParameter("@fname", SqlDbType.NVarChar, 256) With {.Value = input}})
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                rlabUsername.Text = input & " " & dt.Rows(0).Item("LName").ToString
                Return input
            End If

            MessageBox.Show("User not found. Try again.")
            attempts += 1
        End While

        Return String.Empty
    End Function

    ' ---------- Grid load / refresh ----------
    Private Sub LoadDateGrid(userName As String)
        If String.IsNullOrEmpty(userName) Then
            Me.Close()
            Return
        End If

        Try
            If rgvDates.Columns.Count > 0 Then rgvDates.Columns.Clear()

            Dim sql As String = "SELECT * FROM Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl WHERE [User] = @user ORDER BY ID DESC"
            dtDates = ExecuteQuery(sql, New SqlParameter() {New SqlParameter("@user", SqlDbType.NVarChar, 256) With {.Value = userName}})

            If dtDates IsNot Nothing AndAlso dtDates.Rows.Count > 0 Then
                If dtDates.Columns.Contains("DateStarted") Then dtDates.Columns("DateStarted").ColumnName = "Date Started"
                If dtDates.Columns.Contains("EstimatedNextStartDate") Then dtDates.Columns("EstimatedNextStartDate").ColumnName = "Estimated Next Start Date"
                If dtDates.Columns.Contains("Early") Then dtDates.Columns("Early").ColumnName = "Early Start"
                If dtDates.Columns.Contains("Late") Then dtDates.Columns("Late").ColumnName = "Late Start"
                If dtDates.Columns.Contains("User") Then dtDates.Columns("User").ColumnName = "Name"

                rgvDates.DataSource = dtDates

                If rgvDates.Columns.Contains("id") Then rgvDates.Columns("id").IsVisible = False
                If rgvDates.Columns.Contains("Date Started") Then rgvDates.Columns("Date Started").ReadOnly = True
                If rgvDates.Columns.Contains("Estimated Next Start Date") Then rgvDates.Columns("Estimated Next Start Date").ReadOnly = True
                If rgvDates.Columns.Contains("Early Start") Then rgvDates.Columns("Early Start").ReadOnly = True
                If rgvDates.Columns.Contains("Late Start") Then rgvDates.Columns("Late Start").ReadOnly = True
                If rgvDates.Columns.Contains("Name") Then rgvDates.Columns("Name").IsVisible = False

                For Each col In rgvDates.Columns
                    col.TextAlignment = ContentAlignment.MiddleCenter
                Next
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        rgvDates.Refresh()
    End Sub

    ' ---------- Date picker / UI ----------
    Private Sub rdateDatePicker_Closed(sender As Object, args As RadPopupClosedEventArgs) Handles rdateDatePicker.Closed
        Dim selected As DateTime = rdateDatePicker.Value
        Dim nextStart As DateTime = selected.AddDays(27)
        rtxtNextStart.Text = nextStart.ToString("D", CultureInfo.CurrentCulture)
    End Sub

    ' ---------- Business logic: insert a new record ----------
    Private Sub SaveSelectedDate()
        If String.IsNullOrWhiteSpace(currentUser) Then
            MessageBox.Show("No user is logged in.")
            Return
        End If
        Dim nextStart As Date
        Dim oneYear As Date
        Dim startDay As String
        Dim nextDay As String

        nextStart = DateAdd("D", 27, rdateDatePicker.Value)
        oneYear = DateAdd("yyyy", -1, rdateDatePicker.Value)
        startDay = rdateDatePicker.Value.ToShortDateString()
        nextDay = nextStart.ToLongDateString()

        Dim startDate As DateTime = rdateDatePicker.Value.Date
        Dim estimatedNext As DateTime = startDate.AddDays(27)
        Dim early As Integer = 0
        Dim late As Integer = 0

        If rgvDates.Rows.Count > 0 AndAlso rgvDates.CurrentRow IsNot Nothing Then
            Dim xrow As Integer = rgvDates.CurrentRow.Index
            Dim prevEstimatedObj = rgvDates.Rows(xrow).Cells("Estimated Next Start Date").Value
            If prevEstimatedObj IsNot Nothing AndAlso TypeOf prevEstimatedObj Is String Then
                Dim prevEstimated As DateTime = CType(prevEstimatedObj, DateTime)
                Dim diff As Integer = CInt((startDate - prevEstimated).TotalDays)
                If diff > 0 Then
                    early = diff
                Else
                    late = Math.Abs(diff)
                End If
            Else
                ' If previous value isn't a DateTime, leave early/late as 0.
            End If
        End If

        Dim insertSql As String = "INSERT INTO Menstration_DateTracker.dbo.Menstration_Tracker_Main_tbl (DateStarted, EstimatedNextStartDate, Early, Late, [User]) VALUES (@start, @next, @early, @late, @user)"
        Dim parameters = New SqlParameter() {
            New SqlParameter("@start", SqlDbType.NVarChar, 50) With {.Value = startDay},
            New SqlParameter("@next", SqlDbType.NVarChar, 50) With {.Value = nextDay},
            New SqlParameter("@early", SqlDbType.NVarChar, 50) With {.Value = early},
            New SqlParameter("@late", SqlDbType.NVarChar, 50) With {.Value = late},
            New SqlParameter("@user", SqlDbType.NVarChar, 255) With {.Value = currentUser}
        }

        Dim rowsAffected As Integer = ExecuteNonQuery(insertSql, parameters)
        If rowsAffected > 0 Then
            LoadDateGrid(currentUser)
        End If
    End Sub

    ' ---------- Event handlers ----------
    Private Sub rbtnSave_Click(sender As Object, e As EventArgs) Handles rbtnSave.Click
        SaveSelectedDate()
    End Sub

    Private Sub rbtnLogout_Click(sender As Object, e As EventArgs) Handles rbtnLogout.Click
        ' Simple logout flow: prompt for new user and reload or close if none provided.
        Me.Hide()
        currentUser = PromptForUser()
        If String.IsNullOrWhiteSpace(currentUser) Or currentUser = "Rhonda \ Elizabeth \ Eva" Then
            MessageBox.Show("User not found. Closing.")
            Me.Close()
            Return
        Else
            Me.Show()
        End If

        rdateDatePicker.Value = DateTime.Now
        LoadDateGrid(currentUser)
    End Sub
End Class