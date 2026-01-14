namespace Aplikasi_Pendaftaran
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textNoAnggota = new TextBox();
            textNamaAnggota = new TextBox();
            textTelepon = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            label4 = new Label();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(24, 22);
            label1.Name = "label1";
            label1.Size = new Size(104, 22);
            label1.TabIndex = 0;
            label1.Text = "No Anggota";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(24, 60);
            label2.Name = "label2";
            label2.Size = new Size(127, 22);
            label2.TabIndex = 1;
            label2.Text = "Nama Anggota";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(24, 98);
            label3.Name = "label3";
            label3.Size = new Size(73, 22);
            label3.TabIndex = 2;
            label3.Text = "Telepon";
            // 
            // textNoAnggota
            // 
            textNoAnggota.Location = new Point(168, 22);
            textNoAnggota.Name = "textNoAnggota";
            textNoAnggota.Size = new Size(386, 32);
            textNoAnggota.TabIndex = 3;
            textNoAnggota.TextChanged += textBox1_TextChanged;
            // 
            // textNamaAnggota
            // 
            textNamaAnggota.Location = new Point(168, 60);
            textNamaAnggota.Name = "textNamaAnggota";
            textNamaAnggota.Size = new Size(386, 32);
            textNamaAnggota.TabIndex = 4;
            // 
            // textTelepon
            // 
            textTelepon.Location = new Point(168, 98);
            textTelepon.Name = "textTelepon";
            textTelepon.Size = new Size(386, 32);
            textTelepon.TabIndex = 5;
            // 
            // button1
            // 
            button1.Font = new Font("Tahoma", 10.8F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(168, 136);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 8;
            button1.Text = "Simpan";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point);
            button2.Location = new Point(294, 136);
            button2.Name = "button2";
            button2.Size = new Size(115, 29);
            button2.TabIndex = 8;
            button2.Text = "Hapus";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Tahoma", 11F, FontStyle.Regular, GraphicsUnit.Point);
            button3.Location = new Point(439, 136);
            button3.Name = "button3";
            button3.Size = new Size(115, 29);
            button3.TabIndex = 8;
            button3.Text = "Batal";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listView1.GridLines = true;
            listView1.Location = new Point(12, 189);
            listView1.Name = "listView1";
            listView1.Size = new Size(542, 236);
            listView1.TabIndex = 9;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "No Anggota";
            columnHeader1.Width = 116;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Nama Anggota";
            columnHeader2.Width = 225;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Telepon";
            columnHeader3.Width = 175;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 444);
            label4.Name = "label4";
            label4.Size = new Size(107, 24);
            label4.TabIndex = 10;
            label4.Text = "Cari Data :";
            label4.Click += label4_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "no_anggota", "nama_anggota" });
            comboBox1.Location = new Point(137, 441);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 32);
            comboBox1.TabIndex = 11;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(294, 441);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(260, 32);
            textBox1.TabIndex = 12;
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(566, 489);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(label4);
            Controls.Add(listView1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textTelepon);
            Controls.Add(textNamaAnggota);
            Controls.Add(textNoAnggota);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textNoAnggota;
        private TextBox textNamaAnggota;
        private TextBox textTelepon;
        private Button button1;
        private Button button2;
        private Button button3;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private Label label4;
        private ComboBox comboBox1;
        private TextBox textBox1;
    }
}