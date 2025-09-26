<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class QuenMK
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
        Me.txtemail = New System.Windows.Forms.TextBox()
        Me.btnok = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtmatkhau = New System.Windows.Forms.TextBox()
        Me.btnhuy = New System.Windows.Forms.Button()
        Me.cmb = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'txtemail
        '
        Me.txtemail.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtemail.Location = New System.Drawing.Point(421, 163)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(344, 37)
        Me.txtemail.TabIndex = 0
        '
        'btnok
        '
        Me.btnok.Location = New System.Drawing.Point(246, 369)
        Me.btnok.Name = "btnok"
        Me.btnok.Size = New System.Drawing.Size(156, 60)
        Me.btnok.TabIndex = 1
        Me.btnok.Text = "OK"
        Me.btnok.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(186, 170)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(143, 30)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Nhập email"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(142, 254)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(249, 30)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Mật khẩu của bạn là:"
        '
        'txtmatkhau
        '
        Me.txtmatkhau.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmatkhau.Location = New System.Drawing.Point(421, 247)
        Me.txtmatkhau.Name = "txtmatkhau"
        Me.txtmatkhau.Size = New System.Drawing.Size(344, 37)
        Me.txtmatkhau.TabIndex = 3
        '
        'btnhuy
        '
        Me.btnhuy.Location = New System.Drawing.Point(609, 369)
        Me.btnhuy.Name = "btnhuy"
        Me.btnhuy.Size = New System.Drawing.Size(156, 60)
        Me.btnhuy.TabIndex = 5
        Me.btnhuy.Text = "Hủy"
        Me.btnhuy.UseVisualStyleBackColor = True
        '
        'cmb
        '
        Me.cmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb.FormattingEnabled = True
        Me.cmb.Items.AddRange(New Object() {"Khách hàng", "Nhân viên"})
        Me.cmb.Location = New System.Drawing.Point(819, 12)
        Me.cmb.Name = "cmb"
        Me.cmb.Size = New System.Drawing.Size(165, 38)
        Me.cmb.TabIndex = 6
        '
        'QuenMK
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(996, 573)
        Me.Controls.Add(Me.cmb)
        Me.Controls.Add(Me.btnhuy)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtmatkhau)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnok)
        Me.Controls.Add(Me.txtemail)
        Me.Name = "QuenMK"
        Me.Text = "QuenMK"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtemail As TextBox
    Friend WithEvents btnok As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtmatkhau As TextBox
    Friend WithEvents btnhuy As Button
    Friend WithEvents cmb As ComboBox
End Class
