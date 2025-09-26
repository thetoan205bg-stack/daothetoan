Imports System.Data.SqlClient

Public Class QuenMK
    Private Sub QuenMK_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmb.SelectedIndex = 0
        ketnoi()
        txtmatkhau.ReadOnly = True
    End Sub

    Private Sub QuenMK_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        txtemail.Text = ""
        txtmatkhau.Text = ""
    End Sub

    Private Sub btnhuy_Click(sender As Object, e As EventArgs) Handles btnhuy.Click
        DangNhap.Show()
        Me.Hide()
    End Sub

    Public Function LayMatKhauKH(email As String) As String
        Dim matKhau As String = Nothing
        Dim sql As String = "select matkhaukh from khachhang where emailkh = @Email"

        Using conn As SqlConnection = ketnoi()
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Email", email)
                conn.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        matKhau = reader("matkhaukh").ToString()
                    End If
                End Using
            End Using
        End Using
        Return matKhau
    End Function

    Public Function LayMatKhauNV(email As String) As String
        Dim matKhau As String = Nothing
        Dim sql As String = "select matkhaunv from nhanvien where emailnv = @Email"

        Using conn As SqlConnection = ketnoi()
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Email", email)
                conn.Open()
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        matKhau = reader("matkhaunv").ToString()
                    End If
                End Using
            End Using
        End Using
        Return matKhau
    End Function




    Private Sub btnok_Click(sender As Object, e As EventArgs) Handles btnok.Click
        Dim email As String = txtemail.Text.Trim()
        Dim matKhaukh As String = LayMatKhauKH(email)
        Dim matkhaunv As String = LayMatKhauNV(email)
        If cmb.SelectedItem.ToString() = "Khách hàng" Then
            If matKhaukh IsNot Nothing Then
                txtmatkhau.Text = matKhaukh
            Else
                MessageBox.Show("Tài khoản không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtmatkhau.Text = ""
            End If
        ElseIf cmb.SelectedItem.ToString() = "Nhân viên" Then
            If matkhaunv IsNot Nothing Then
                txtmatkhau.Text = matkhaunv
            Else
                MessageBox.Show("Tài khoản không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtmatkhau.Text = ""
            End If
        End If

    End Sub

    Private Sub cmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb.SelectedIndexChanged
        If cmb.SelectedItem.ToString() = "Khách hàng" Then
            txtemail.Text = ""
            txtmatkhau.Text = ""
        ElseIf cmb.SelectedItem.ToString() = "Nhân viên" Then
            txtemail.Text = ""
            txtmatkhau.Text = ""
        End If
    End Sub

    Private Sub txtemail_KeyDown(sender As Object, e As KeyEventArgs) Handles txtemail.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnok.PerformClick()
        End If
    End Sub
End Class