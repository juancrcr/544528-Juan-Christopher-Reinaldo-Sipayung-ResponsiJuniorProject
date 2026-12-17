using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace R2Junpro
{
    public partial class Form1 : Form
    {
        private const string ConnectionString = "Host=localhost;Port=5432;Database=R2Junpro;Username=postgres;";
        private DataGridViewRow selectedRow;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                using (var adapter = new NpgsqlDataAdapter("select * from st_select()", connection))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Load FAIL!!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            selectedRow = dataGridView1.Rows[e.RowIndex];
            comboBox3.Text = GetCellValue("nama_dev");
            comboBox1.Text = GetCellValue("proyek");
            textBox1.Text = GetCellValue("fitur_selesai");
            textBox2.Text = GetCellValue("jumlah_bug");
        }

        private string GetCellValue(string columnName)
        {
            if (selectedRow == null || !dataGridView1.Columns.Contains(columnName))
            {
                return string.Empty;
            }

            object value = selectedRow.Cells[columnName].Value;
            return value == null || value == DBNull.Value ? string.Empty : value.ToString();
        }

        private bool TryGetValues(out int fiturSelesai, out int jumlahBug)
        {
            fiturSelesai = 0;
            jumlahBug = 0;
            if (!int.TryParse(textBox1.Text, out fiturSelesai) || !int.TryParse(textBox2.Text, out jumlahBug))
            {
                MessageBox.Show("Fitur selesai dan jumlah bug harus berupa angka.", "Input tidak valid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int fiturSelesai;
            int jumlahBug;
            if (!TryGetValues(out fiturSelesai, out jumlahBug))
            {
                return;
            }

            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                using (var command = new NpgsqlCommand("select * from st_insert(@nama_dev, @proyek, @fitur_selesai, @jumlah_bug)", connection))
                {
                    command.Parameters.AddWithValue("nama_dev", comboBox3.Text.Trim());
                    command.Parameters.AddWithValue("proyek", comboBox1.Text.Trim());
                    command.Parameters.AddWithValue("fitur_selesai", fiturSelesai);
                    command.Parameters.AddWithValue("jumlah_bug", jumlahBug);
                    connection.Open();
                    command.ExecuteScalar();
                }

                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message, "Insert FAIL!!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedRow == null || !dataGridView1.Columns.Contains("_id"))
            {
                MessageBox.Show("Mohon pilih baris data yang akan diupdate", "Good!",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int fiturSelesai;
            int jumlahBug;
            if (!TryGetValues(out fiturSelesai, out jumlahBug))
            {
                return;
            }

            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                using (var command = new NpgsqlCommand("select * from st_update(@id, @nama_dev, @proyek, @fitur_selesai, @jumlah_bug)", connection))
                {
                    command.Parameters.AddWithValue("id", selectedRow.Cells["_id"].Value);
                    command.Parameters.AddWithValue("nama_dev", comboBox3.Text.Trim());
                    command.Parameters.AddWithValue("proyek", comboBox1.Text.Trim());
                    command.Parameters.AddWithValue("fitur_selesai", fiturSelesai);
                    command.Parameters.AddWithValue("jumlah_bug", jumlahBug);
                    connection.Open();
                    command.ExecuteScalar();
                }

                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui data: " + ex.Message, "Update FAIL!!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (selectedRow == null || !dataGridView1.Columns.Contains("_id"))
            {
                MessageBox.Show("Mohon pilih baris data yang akan dihapus", "Good!",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                using (var command = new NpgsqlCommand("select * from st_delete(@id)", connection))
                {
                    command.Parameters.AddWithValue("id", selectedRow.Cells["_id"].Value);
                    connection.Open();
                    command.ExecuteScalar();
                }

                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus data: " + ex.Message, "Delete FAIL!!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            selectedRow = null;
            dataGridView1.ClearSelection();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
    }
}