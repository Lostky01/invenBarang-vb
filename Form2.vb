Imports MySql.Data.MySqlClient

Module ModKoneksi
    Public conn As MySqlConnection
    Public cmd As MySqlCommand
    Public da As MySqlDataAdapter
    Public dt As DataTable

    Sub koneksi()
        Try
            conn = New MySqlConnection("server=localhost;user id=root;password=;database=db_inventory")
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
        Catch ex As Exception
            MsgBox("Koneksi Gagal: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub
End Module

Public Class Form2

    Sub TampilBarang()
        Call koneksi()
        Try
            da = New MySqlDataAdapter("SELECT * FROM tbl_barang", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvCRUDbarang.DataSource = dt
        Catch ex As Exception
            MsgBox("Gagal menampilkan data: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Sub Bersihkan()
        txtKodeBarang.Clear()
        txtNamaBarang.Clear()
        txtKategori.Clear()
        txtStok.Clear()
        txtKodeBarang.Focus()
    End Sub


    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub TransaksiKeluarToolStripMenuItem_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub LogoutToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        Me.Close()
        Form1.Show()
    End Sub



    Private Sub Guna2DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransaksiKeluar.CellContentClick

    End Sub

    Private Sub Guna2Panel1_Paint(sender As Object, e As PaintEventArgs) Handles PanelDashboard.Paint

    End Sub

    Private Sub DgvTransaksiMasuk_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvTransaksiMasuk.CellContentClick

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PanelDashboard.Visible = True
        PanelInputBarang.Visible = False
        PanelTransaksiKeluar.Visible = False
        PanelTransaksiMasuk.Visible = False
        Call TampilBarang()
        Call TampilDashboard()
    End Sub

    Private Sub InputBarangToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputBarangToolStripMenuItem.Click
        PanelDashboard.Visible = False
        PanelInputBarang.Visible = True
        PanelTransaksiKeluar.Visible = False
        PanelTransaksiMasuk.Visible = False
        Call TampilBarang()
    End Sub

    Private Sub DashboardToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DashboardToolStripMenuItem.Click
        PanelDashboard.Visible = True
        PanelInputBarang.Visible = False
        PanelTransaksiKeluar.Visible = False
        PanelTransaksiMasuk.Visible = False
        Call TampilDashboard()
    End Sub
    Private Sub TransaksiKeluarToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles TransaksiKeluarToolStripMenuItem.Click
        PanelDashboard.Visible = False
        PanelInputBarang.Visible = False
        PanelTransaksiKeluar.Visible = True
        PanelTransaksiMasuk.Visible = False
    End Sub

    Private Sub TransaksiMasukToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TransaksiMasukToolStripMenuItem.Click
        PanelDashboard.Visible = False
        PanelInputBarang.Visible = False
        PanelTransaksiKeluar.Visible = False
        PanelTransaksiMasuk.Visible = True
    End Sub



    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtKodeBarang.Text.Trim() = String.Empty OrElse txtNamaBarang.Text.Trim() = String.Empty OrElse txtKategori.Text.Trim() = String.Empty OrElse txtStok.Text.Trim() = String.Empty Then
            MsgBox("Semua data harus diisi!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Call koneksi()
        Try
            Dim query As String = "INSERT INTO tbl_barang (kode_barang, nama_barang, kategori, stok) VALUES (@kd, @nama, @kat, @stok)"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@kd", txtKodeBarang.Text)
            cmd.Parameters.AddWithValue("@nama", txtNamaBarang.Text)
            cmd.Parameters.AddWithValue("@kat", txtKategori.Text)
            cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text))

            cmd.ExecuteNonQuery()
            MsgBox("Data barang berhasil disimpan!", MsgBoxStyle.Information, "Sukses")

            Call TampilBarang()
            Call Bersihkan()
        Catch ex As Exception
            MsgBox("Gagal menyimpan data: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Call Bersihkan()
    End Sub

    Private Sub dgvCRUDbarang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCRUDbarang.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvCRUDbarang.Rows(e.RowIndex)
            txtKodeBarang.Text = row.Cells(0).Value.ToString()
            txtNamaBarang.Text = row.Cells(1).Value.ToString()
            txtKategori.Text = row.Cells(2).Value.ToString()
            txtStok.Text = row.Cells(3).Value.ToString()
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If txtKodeBarang.Text.Trim() = String.Empty Then
            MsgBox("Pilih data yang akan diubah terlebih dahulu melalui tabel!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Call koneksi()
        Try
            Dim query As String = "UPDATE tbl_barang SET nama_barang = @nama, kategori = @kat, stok = @stok WHERE kode_barang = @kd"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@kd", txtKodeBarang.Text)
            cmd.Parameters.AddWithValue("@nama", txtNamaBarang.Text)
            cmd.Parameters.AddWithValue("@kat", txtKategori.Text)
            cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text))

            cmd.ExecuteNonQuery()
            MsgBox("Data barang berhasil diubah!", MsgBoxStyle.Information, "Sukses")

            Call TampilBarang()
            Call Bersihkan()
        Catch ex As Exception
            MsgBox("Gagal mengubah data: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub


    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If txtKodeBarang.Text.Trim() = String.Empty Then
            MsgBox("Pilih data yang akan dihapus terlebih dahulu melalui tabel!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        If MsgBox("Apakah Anda yakin ingin menghapus data ini?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Konfirmasi") = MsgBoxResult.Yes Then
            Call koneksi()
            Try
                Dim query As String = "DELETE FROM tbl_barang WHERE kode_barang = @kd"
                cmd = New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@kd", txtKodeBarang.Text)

                cmd.ExecuteNonQuery()
                MsgBox("Data barang berhasil dihapus!", MsgBoxStyle.Information, "Sukses")

                Call TampilBarang()
                Call Bersihkan()
            Catch ex As Exception
                MsgBox("Gagal menghapus data: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End If
    End Sub

    Private Sub btnSaveInput_Click(sender As Object, e As EventArgs) Handles btnSaveInput.Click
        If txtCodeInput.Text.Trim() = String.Empty OrElse txtJmlInput.Text.Trim() = String.Empty Then
            MsgBox("Semua data transaksi harus diisi!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Call koneksi()
        Dim sqlTran As MySqlTransaction = conn.BeginTransaction()

        Try
            Dim queryMasuk As String = "INSERT INTO tbl_barang_masuk (tanggal, kode_barang, jumlah) VALUES (@tgl, @kd, @jml)"
            cmd = New MySqlCommand(queryMasuk, conn, sqlTran)
            cmd.Parameters.AddWithValue("@tgl", DateTimeInput.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@kd", txtCodeInput.Text)
            cmd.Parameters.AddWithValue("@jml", Convert.ToInt32(txtJmlInput.Text))
            cmd.ExecuteNonQuery()

            Dim queryUpdateStok As String = "UPDATE tbl_barang SET stok = stok + @jml WHERE kode_barang = @kd"
            cmd = New MySqlCommand(queryUpdateStok, conn, sqlTran)
            cmd.Parameters.AddWithValue("@jml", Convert.ToInt32(txtJmlInput.Text))
            cmd.Parameters.AddWithValue("@kd", txtCodeInput.Text)
            cmd.ExecuteNonQuery()

            sqlTran.Commit()
            MsgBox("Transaksi barang masuk berhasil disimpan dan stok diperbarui!", MsgBoxStyle.Information, "Sukses")

            txtCodeInput.Clear()
            txtJmlInput.Clear()
            DateTimeInput.Value = DateTime.Now

            Call TampilBarang()
        Catch ex As Exception
            sqlTran.Rollback()
            MsgBox("Transaksi gagal: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnSaveOut_Click(sender As Object, e As EventArgs) Handles btnSaveOut.Click
        If txtKodeBrgOut.Text.Trim() = String.Empty OrElse txtJumlahOut.Text.Trim() = String.Empty Then
            MsgBox("Semua data transaksi harus diisi!", MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Call koneksi()

        Dim stokSekarang As Integer = 0
        Try
            Dim queryCek As String = "SELECT stok FROM tbl_barang WHERE kode_barang = @kd"
            cmd = New MySqlCommand(queryCek, conn)
            cmd.Parameters.AddWithValue("@kd", txtKodeBrgOut.Text)
            Dim result = cmd.ExecuteScalar()

            If result IsNot Nothing Then
                stokSekarang = Convert.ToInt32(result)
            Else
                MsgBox("Kode barang tidak ditemukan!", MsgBoxStyle.Critical, "Error")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox("Gagal memeriksa stok: " & ex.Message, MsgBoxStyle.Critical)
            Exit Sub
        End Try

        If Convert.ToInt32(txtJumlahOut.Text) > stokSekarang Then
            MsgBox("Stok tidak mencukupi! Stok saat ini: " & stokSekarang, MsgBoxStyle.Exclamation, "Peringatan")
            Exit Sub
        End If

        Dim sqlTran As MySqlTransaction = conn.BeginTransaction()

        Try
            Dim queryKeluar As String = "INSERT INTO tbl_barang_keluar (tanggal, kode_barang, jumlah) VALUES (@tgl, @kd, @jml)"
            cmd = New MySqlCommand(queryKeluar, conn, sqlTran)
            cmd.Parameters.AddWithValue("@tgl", DateTimeOut.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@kd", txtKodeBrgOut.Text)
            cmd.Parameters.AddWithValue("@jml", Convert.ToInt32(txtJumlahOut.Text))
            cmd.ExecuteNonQuery()

            Dim queryUpdateStok As String = "UPDATE tbl_barang SET stok = stok - @jml WHERE kode_barang = @kd"
            cmd = New MySqlCommand(queryUpdateStok, conn, sqlTran)
            cmd.Parameters.AddWithValue("@jml", Convert.ToInt32(txtJumlahOut.Text))
            cmd.Parameters.AddWithValue("@kd", txtKodeBrgOut.Text)
            cmd.ExecuteNonQuery()

            sqlTran.Commit()
            MsgBox("Transaksi barang keluar berhasil disimpan dan stok dikurangi!", MsgBoxStyle.Information, "Sukses")

            txtKodeBrgOut.Clear()
            txtJumlahOut.Clear()
            DateTimeOut.Value = DateTime.Now

            Call TampilBarang()
        Catch ex As Exception
            sqlTran.Rollback()
            MsgBox("Transaksi gagal: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnResetOut_Click(sender As Object, e As EventArgs) Handles btnResetOut.Click
        txtKodeBrgOut.Clear()
        txtJumlahOut.Clear()
        DateTimeOut.Value = DateTime.Now
        txtKodeBrgOut.Focus()
    End Sub

    Private Sub btnResetInput_Click(sender As Object, e As EventArgs) Handles btnResetInput.Click
        txtCodeInput.Clear()
        txtJmlInput.Clear()
        DateTimeInput.Value = DateTime.Now
        txtCodeInput.Focus()
    End Sub

    Sub TampilDashboard()
        Call koneksi()
        Try
            ' 1. Isi Data Barang di Inventory
            da = New MySqlDataAdapter("SELECT kode_barang AS 'Kode', nama_barang AS 'Nama Barang', kategori AS 'Kategori', stok AS 'Stok' FROM tbl_barang", conn)
            Dim dtBarang As New DataTable()
            da.Fill(dtBarang)
            DgvBarangDash.DataSource = dtBarang

            ' 2. Isi Data Transaksi Masuk
            da = New MySqlDataAdapter("SELECT id_masuk AS 'ID', tanggal AS 'Tanggal', kode_barang AS 'Kode', jumlah AS 'Jumlah' FROM tbl_barang_masuk ORDER BY id_masuk DESC", conn)
            Dim dtMasuk As New DataTable()
            da.Fill(dtMasuk)
            DgvTransaksiMasuk.DataSource = dtMasuk

            ' 3. Isi Data Transaksi Keluar
            da = New MySqlDataAdapter("SELECT id_keluar AS 'ID', tanggal AS 'Tanggal', kode_barang AS 'Kode', jumlah AS 'Jumlah' FROM tbl_barang_keluar ORDER BY id_keluar DESC", conn)
            Dim dtKeluar As New DataTable()
            da.Fill(dtKeluar)
            dgvTransaksiKeluar.DataSource = dtKeluar

        Catch ex As Exception
            MsgBox("Gagal memuat data dashboard: " & ex.Message, MsgBoxStyle.Critical)
        End Try


    End Sub


End Class