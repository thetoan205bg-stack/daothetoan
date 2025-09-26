<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DangNhap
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmb = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtmatkhau = New System.Windows.Forms.TextBox()
        Me.lbquenmatkhau = New System.Windows.Forms.Label()
        Me.lbtaotaikhoan = New System.Windows.Forms.Label()
        Me.btndn = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtemail
        '
        Me.txtemail.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtemail.Location = New System.Drawing.Point(450, 187)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(343, 37)
        Me.txtemail.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(275, 194)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 30)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Email"
        '
        'cmb
        '
        Me.cmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb.FormattingEnabled = True
        Me.cmb.Items.AddRange(New Object() {"Khách hàng", "Nhân viên"})
        Me.cmb.Location = New System.Drawing.Point(974, 12)
        Me.cmb.Name = "cmb"
        Me.cmb.Size = New System.Drawing.Size(187, 38)
        Me.cmb.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(260, 297)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(118, 30)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Mật khẩu"
        '
        'txtmatkhau
        '
        Me.txtmatkhau.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmatkhau.Location = New System.Drawing.Point(450, 290)
        Me.txtmatkhau.Name = "txtmatkhau"
        Me.txtmatkhau.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtmatkhau.Size = New System.Drawing.Size(343, 37)
        Me.txtmatkhau.TabIndex = 3
        '
        'lbquenmatkhau
        '
        Me.lbquenmatkhau.AutoSize = True
        Me.lbquenmatkhau.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbquenmatkhau.Location = New System.Drawing.Point(543, 356)
        Me.lbquenmatkhau.Name = "lbquenmatkhau"
        Me.lbquenmatkhau.Size = New System.Drawing.Size(127, 20)
        Me.lbquenmatkhau.TabIndex = 5
        Me.lbquenmatkhau.Text = "Quên mật khẩu?"
        '
        'lbtaotaikhoan
        '
        Me.lbtaotaikhoan.AutoSize = True
        Me.lbtaotaikhoan.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbtaotaikhoan.Location = New System.Drawing.Point(464, 416)
        Me.lbtaotaikhoan.Name = "lbtaotaikhoan"
        Me.lbtaotaikhoan.Size = New System.Drawing.Size(290, 20)
        Me.lbtaotaikhoan.TabIndex = 6
        Me.lbtaotaikhoan.Text = "Bạn chưa có tài khoản? Hãy tạo một cái"
        '
        'btndn
        '
        Me.btndn.Location = New System.Drawing.Point(280, 478)
        Me.btndn.Name = "btndn"
        Me.btndn.Size = New System.Drawing.Size(155, 61)
        Me.btndn.TabIndex = 7
        Me.btndn.Text = "Đăng nhập"
        Me.btndn.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Location = New System.Drawing.Point(717, 478)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(155, 61)
        Me.btnthoat.TabIndex = 8
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'DangNhap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1173, 572)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btndn)
        Me.Controls.Add(Me.lbtaotaikhoan)
        Me.Controls.Add(Me.lbquenmatkhau)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtmatkhau)
        Me.Controls.Add(Me.cmb)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtemail)
        Me.Name = "DangNhap"
        Me.Text = "DangNhap"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtemail As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmb As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtmatkhau As TextBox
    Friend WithEvents lbquenmatkhau As Label
    Friend WithEvents lbtaotaikhoan As Label
    Friend WithEvents btndn As Button
    Friend WithEvents btnthoat As Button
End Class
