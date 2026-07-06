Public Class Form1
    Private Sub BtnKeluar_Click(sender As Object, e As EventArgs) Handles BtnKeluar.Click
        End
    End Sub

    Private Sub Guna2HtmlLabel6_Click(sender As Object, e As EventArgs) Handles Guna2HtmlLabel6.Click

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text.Trim() <> String.Empty AndAlso txtPassword.Text.Trim() <> String.Empty Then
            If txtUsername.Text = "admin" AndAlso txtPassword.Text = "123" Then
                MsgBox("Login Berhasil!", MsgBoxStyle.Information, "Sukses")
                Form2.Show()
                Me.Hide()
            Else
                MsgBox("Username atau Password Salah!", MsgBoxStyle.Critical, "Akses Ditolak")
                txtPassword.Clear()
                txtPassword.Focus()
            End If
        Else
            MsgBox("Username dan Password tidak boleh kosong!", MsgBoxStyle.Exclamation, "Peringatan")
        End If
    End Sub
End Class
