<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Menstration
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Menstration))
        Me.rdateDatePicker = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.rlabStartDate = New Telerik.WinControls.UI.RadLabel()
        Me.rtxtNextStart = New Telerik.WinControls.UI.RadTextBox()
        Me.rlabNextStart = New Telerik.WinControls.UI.RadLabel()
        Me.rgvDates = New Telerik.WinControls.UI.RadGridView()
        Me.rbtnSave = New Telerik.WinControls.UI.RadButton()
        Me.rbtnLogout = New Telerik.WinControls.UI.RadButton()
        Me.rlabUsername = New Telerik.WinControls.UI.RadLabel()
        CType(Me.rdateDatePicker, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rlabStartDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rtxtNextStart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rlabNextStart, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgvDates, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgvDates.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbtnSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbtnLogout, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rlabUsername, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rdateDatePicker
        '
        Me.rdateDatePicker.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rdateDatePicker.CalendarSize = New System.Drawing.Size(290, 320)
        Me.rdateDatePicker.Location = New System.Drawing.Point(274, 9)
        Me.rdateDatePicker.Name = "rdateDatePicker"
        Me.rdateDatePicker.Size = New System.Drawing.Size(164, 24)
        Me.rdateDatePicker.TabIndex = 0
        Me.rdateDatePicker.TabStop = False
        Me.rdateDatePicker.Text = "Monday, April 22, 2024"
        Me.rdateDatePicker.Value = New Date(2024, 4, 22, 0, 0, 0, 0)
        '
        'rlabStartDate
        '
        Me.rlabStartDate.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rlabStartDate.Location = New System.Drawing.Point(212, 12)
        Me.rlabStartDate.Name = "rlabStartDate"
        Me.rlabStartDate.Size = New System.Drawing.Size(56, 18)
        Me.rlabStartDate.TabIndex = 1
        Me.rlabStartDate.Text = "Start Date"
        '
        'rtxtNextStart
        '
        Me.rtxtNextStart.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rtxtNextStart.Location = New System.Drawing.Point(170, 103)
        Me.rtxtNextStart.Name = "rtxtNextStart"
        Me.rtxtNextStart.ReadOnly = True
        Me.rtxtNextStart.Size = New System.Drawing.Size(168, 24)
        Me.rtxtNextStart.TabIndex = 2
        Me.rtxtNextStart.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'rlabNextStart
        '
        Me.rlabNextStart.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rlabNextStart.Location = New System.Drawing.Point(212, 79)
        Me.rlabNextStart.Name = "rlabNextStart"
        Me.rlabNextStart.Size = New System.Drawing.Size(83, 18)
        Me.rlabNextStart.TabIndex = 3
        Me.rlabNextStart.Text = "Next Start Date"
        '
        'rgvDates
        '
        Me.rgvDates.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rgvDates.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.rgvDates.Cursor = System.Windows.Forms.Cursors.Default
        Me.rgvDates.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.rgvDates.ForeColor = System.Drawing.Color.Black
        Me.rgvDates.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.rgvDates.Location = New System.Drawing.Point(13, 136)
        '
        '
        '
        Me.rgvDates.MasterTemplate.AllowAddNewRow = False
        Me.rgvDates.MasterTemplate.AllowColumnReorder = False
        Me.rgvDates.MasterTemplate.AllowColumnResize = False
        Me.rgvDates.MasterTemplate.AllowDeleteRow = False
        Me.rgvDates.MasterTemplate.AllowEditRow = False
        Me.rgvDates.MasterTemplate.AllowRowResize = False
        Me.rgvDates.MasterTemplate.AutoSizeColumnsMode = Telerik.WinControls.UI.GridViewAutoSizeColumnsMode.Fill
        Me.rgvDates.MasterTemplate.EnableAlternatingRowColor = True
        Me.rgvDates.MasterTemplate.MultiSelect = True
        Me.rgvDates.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.rgvDates.Name = "rgvDates"
        Me.rgvDates.ReadOnly = True
        Me.rgvDates.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.rgvDates.Size = New System.Drawing.Size(675, 468)
        Me.rgvDates.TabIndex = 4
        '
        'rbtnSave
        '
        Me.rbtnSave.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbtnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.rbtnSave.Location = New System.Drawing.Point(356, 103)
        Me.rbtnSave.Name = "rbtnSave"
        Me.rbtnSave.Size = New System.Drawing.Size(110, 24)
        Me.rbtnSave.TabIndex = 5
        Me.rbtnSave.Text = "Save"
        '
        'rbtnLogout
        '
        Me.rbtnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.rbtnLogout.Location = New System.Drawing.Point(565, 64)
        Me.rbtnLogout.Name = "rbtnLogout"
        Me.rbtnLogout.Size = New System.Drawing.Size(109, 41)
        Me.rbtnLogout.TabIndex = 6
        Me.rbtnLogout.Text = "Logout"
        '
        'rlabUsername
        '
        Me.rlabUsername.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rlabUsername.Location = New System.Drawing.Point(27, 12)
        Me.rlabUsername.Name = "rlabUsername"
        Me.rlabUsername.Size = New System.Drawing.Size(56, 18)
        Me.rlabUsername.TabIndex = 7
        Me.rlabUsername.Text = "Username"
        '
        'Menstration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(700, 607)
        Me.Controls.Add(Me.rlabUsername)
        Me.Controls.Add(Me.rbtnLogout)
        Me.Controls.Add(Me.rbtnSave)
        Me.Controls.Add(Me.rgvDates)
        Me.Controls.Add(Me.rlabNextStart)
        Me.Controls.Add(Me.rtxtNextStart)
        Me.Controls.Add(Me.rlabStartDate)
        Me.Controls.Add(Me.rdateDatePicker)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Menstration"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Menstration Tracker"
        CType(Me.rdateDatePicker, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rlabStartDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rtxtNextStart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rlabNextStart, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgvDates.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgvDates, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbtnSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbtnLogout, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rlabUsername, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents rdateDatePicker As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents rlabStartDate As Telerik.WinControls.UI.RadLabel
    Friend WithEvents rtxtNextStart As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents rlabNextStart As Telerik.WinControls.UI.RadLabel
    Friend WithEvents rgvDates As Telerik.WinControls.UI.RadGridView
    Friend WithEvents rbtnSave As Telerik.WinControls.UI.RadButton
    Friend WithEvents rbtnLogout As Telerik.WinControls.UI.RadButton
    Friend WithEvents rlabUsername As Telerik.WinControls.UI.RadLabel
End Class
