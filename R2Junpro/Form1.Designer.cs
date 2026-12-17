namespace R2Junpro
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            comboBox1 = new System.Windows.Forms.ComboBox();
            comboBox2 = new System.Windows.Forms.ComboBox();
            comboBox3 = new System.Windows.Forms.ComboBox();
            textBox1 = new System.Windows.Forms.TextBox();
            textBox2 = new System.Windows.Forms.TextBox();
            dataGridView1 = new System.Windows.Forms.DataGridView();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            groupBox1 = new System.Windows.Forms.GroupBox();
            groupBox2 = new System.Windows.Forms.GroupBox();
            groupBox3 = new System.Windows.Forms.GroupBox();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();

            label3.Text = "Nama Developer:"; label3.Location = new System.Drawing.Point(20, 28); label3.AutoSize = true;
            label4.Text = "Pilih Proyek:"; label4.Location = new System.Drawing.Point(20, 58); label4.AutoSize = true;
            label5.Text = "Status Kontrak:"; label5.Location = new System.Drawing.Point(20, 88); label5.AutoSize = true;
            comboBox3.Location = new System.Drawing.Point(140, 25); comboBox3.Width = 160;
            comboBox1.Location = new System.Drawing.Point(140, 55); comboBox1.Width = 160;
            comboBox2.Location = new System.Drawing.Point(140, 85); comboBox2.Width = 160;
            button3.Text = "LOAD"; button3.Location = new System.Drawing.Point(330, 54); button3.Click += button3_Click;
            groupBox1.Text = "DATA DEVELOPER"; groupBox1.Location = new System.Drawing.Point(20, 20); groupBox1.Size = new System.Drawing.Size(720, 125);
            groupBox1.Controls.AddRange(new System.Windows.Forms.Control[] { label3, label4, label5, comboBox1, comboBox2, comboBox3, button3 });

            label6.Text = "Fitur Selesai"; label6.Location = new System.Drawing.Point(20, 28); label6.AutoSize = true;
            label7.Text = "Jumlah Bug"; label7.Location = new System.Drawing.Point(20, 58); label7.AutoSize = true;
            textBox1.Location = new System.Drawing.Point(140, 25); textBox1.Width = 100;
            textBox2.Location = new System.Drawing.Point(140, 55); textBox2.Width = 100;
            button1.Text = "INSERT"; button1.Location = new System.Drawing.Point(300, 25); button1.Click += button1_Click;
            button2.Text = "UPDATE"; button2.Location = new System.Drawing.Point(390, 25); button2.Click += button2_Click;
            button4.Text = "DELETE"; button4.Location = new System.Drawing.Point(480, 25); button4.Click += button4_Click;
            groupBox2.Text = "Data Kinerja"; groupBox2.Location = new System.Drawing.Point(20, 155); groupBox2.Size = new System.Drawing.Size(720, 95);
            groupBox2.Controls.AddRange(new System.Windows.Forms.Control[] { label6, label7, textBox1, textBox2, button1, button2, button4 });

            dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            dataGridView1.AllowUserToAddRows = false;
            groupBox3.Text = "DATA PERFORMA TEAM"; groupBox3.Location = new System.Drawing.Point(20, 260); groupBox3.Size = new System.Drawing.Size(720, 210);
            groupBox3.Controls.Add(dataGridView1);

            label1.Text = "Dev App"; label1.Location = new System.Drawing.Point(20, 485); label1.AutoSize = true;
            label2.Text = "Developer Team Performance Tracker"; label2.Location = new System.Drawing.Point(20, 505); label2.AutoSize = true;
            label8.Visible = false; label9.Visible = false; pictureBox1.Visible = false;
            Controls.AddRange(new System.Windows.Forms.Control[] { groupBox1, groupBox2, groupBox3, label1, label2 });
            ClientSize = new System.Drawing.Size(760, 540);
            Text = "Developer Team Performance Tracker";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false); groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false); groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false); ResumeLayout(false); PerformLayout();
        }
    }
}
