<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.title = New System.Windows.Forms.TextBox()
        Me.name = New System.Windows.Forms.TextBox()
        Me.php = New System.Windows.Forms.TextBox()
        Me.ComboBox = New System.Windows.Forms.ComboBox()
        Me.btnAddArt = New System.Windows.Forms.Button()
        Me.btnAnalyze = New System.Windows.Forms.Button()
        Me.DataGridView = New System.Windows.Forms.DataGridView()
        Me.btnclear = New System.Windows.Forms.Button()
        CType(Me.DataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'title
        '
        Me.title.Location = New System.Drawing.Point(48, 12)
        Me.title.Name = "title"
        Me.title.Size = New System.Drawing.Size(100, 20)
        Me.title.TabIndex = 0
        Me.title.Text = "title"
        '
        'name
        '
        Me.name.Location = New System.Drawing.Point(48, 38)
        Me.name.Name = "name"
        Me.name.Size = New System.Drawing.Size(100, 20)
        Me.name.TabIndex = 1
        Me.name.Text = "name"
        '
        'php
        '
        Me.php.Location = New System.Drawing.Point(48, 64)
        Me.php.Name = "php"
        Me.php.Size = New System.Drawing.Size(100, 20)
        Me.php.TabIndex = 2
        Me.php.Text = "php"
        '
        'ComboBox
        '
        Me.ComboBox.FormattingEnabled = True
        Me.ComboBox.Items.AddRange(New Object() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
        Me.ComboBox.Location = New System.Drawing.Point(48, 90)
        Me.ComboBox.Name = "ComboBox"
        Me.ComboBox.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox.TabIndex = 3
        '
        'btnAddArt
        '
        Me.btnAddArt.Location = New System.Drawing.Point(48, 127)
        Me.btnAddArt.Name = "btnAddArt"
        Me.btnAddArt.Size = New System.Drawing.Size(75, 23)
        Me.btnAddArt.TabIndex = 4
        Me.btnAddArt.Text = "addArtWork"
        Me.btnAddArt.UseVisualStyleBackColor = True
        '
        'btnAnalyze
        '
        Me.btnAnalyze.Location = New System.Drawing.Point(48, 156)
        Me.btnAnalyze.Name = "btnAnalyze"
        Me.btnAnalyze.Size = New System.Drawing.Size(115, 23)
        Me.btnAnalyze.TabIndex = 5
        Me.btnAnalyze.Text = "Analyze Exhibit"
        Me.btnAnalyze.UseVisualStyleBackColor = True
        '
        'DataGridView
        '
        Me.DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView.Location = New System.Drawing.Point(186, 0)
        Me.DataGridView.Name = "DataGridView"
        Me.DataGridView.Size = New System.Drawing.Size(240, 150)
        Me.DataGridView.TabIndex = 7
        '
        'btnclear
        '
        Me.btnclear.Location = New System.Drawing.Point(48, 185)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(75, 23)
        Me.btnclear.TabIndex = 8
        Me.btnclear.Text = "clear"
        Me.btnclear.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.DataGridView)
        Me.Controls.Add(Me.btnAnalyze)
        Me.Controls.Add(Me.btnAddArt)
        Me.Controls.Add(Me.ComboBox)
        Me.Controls.Add(Me.php)
        Me.Controls.Add(Me.name)
        Me.Controls.Add(Me.title)
        Me.name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents title As TextBox
    Friend WithEvents name As TextBox
    Friend WithEvents php As TextBox
    Friend WithEvents ComboBox As ComboBox
    Friend WithEvents btnAddArt As Button
    Friend WithEvents btnAnalyze As Button
    Friend WithEvents DataGridView As DataGridView
    Friend WithEvents btnclear As Button
End Class
