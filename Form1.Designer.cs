namespace KediTakip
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            button1 = new Button();
            label1 = new Label();
            pbaclikgöstergesi = new ProgressBar();
            lblSonBeslenme = new Label();
            pbsugöstergesi = new ProgressBar();
            lblSonSu = new Label();
            groupBox1 = new GroupBox();
            btnsuver = new Button();
            btnmamaver = new Button();
            groupBox2 = new GroupBox();
            dtpKontrol = new DateTimePicker();
            btnislemkaydet = new Button();
            islemadi = new TextBox();
            Günlük = new ListBox();
            lblisim = new Label();
            Notlar = new GroupBox();
            notekle = new TextBox();
            btnEkle = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            Notlar.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(35, 86);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(204, 269);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Gray;
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(55, 370);
            button1.Name = "button1";
            button1.Size = new Size(166, 30);
            button1.TabIndex = 1;
            button1.Text = "Kedi Seç";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 265);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 2;
            // 
            // pbaclikgöstergesi
            // 
            pbaclikgöstergesi.ForeColor = Color.Salmon;
            pbaclikgöstergesi.Location = new Point(299, 36);
            pbaclikgöstergesi.Name = "pbaclikgöstergesi";
            pbaclikgöstergesi.Size = new Size(215, 29);
            pbaclikgöstergesi.TabIndex = 3;
            // 
            // lblSonBeslenme
            // 
            lblSonBeslenme.AutoSize = true;
            lblSonBeslenme.Location = new Point(299, 68);
            lblSonBeslenme.Name = "lblSonBeslenme";
            lblSonBeslenme.Size = new Size(91, 15);
            lblSonBeslenme.TabIndex = 4;
            lblSonBeslenme.Text = "Son Yemek --.--";
            lblSonBeslenme.Click += label2_Click;
            // 
            // pbsugöstergesi
            // 
            pbsugöstergesi.Location = new Point(299, 86);
            pbsugöstergesi.Name = "pbsugöstergesi";
            pbsugöstergesi.Size = new Size(216, 25);
            pbsugöstergesi.TabIndex = 5;
            // 
            // lblSonSu
            // 
            lblSonSu.AutoSize = true;
            lblSonSu.Location = new Point(299, 114);
            lblSonSu.Name = "lblSonSu";
            lblSonSu.Size = new Size(69, 15);
            lblSonSu.TabIndex = 6;
            lblSonSu.Text = "Son Su --.--";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Orange;
            groupBox1.Controls.Add(btnsuver);
            groupBox1.Controls.Add(btnmamaver);
            groupBox1.Location = new Point(299, 144);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(239, 142);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Beslenme";
            // 
            // btnsuver
            // 
            btnsuver.BackColor = SystemColors.ActiveCaption;
            btnsuver.ForeColor = SystemColors.ButtonHighlight;
            btnsuver.Location = new Point(16, 74);
            btnsuver.Name = "btnsuver";
            btnsuver.Size = new Size(202, 31);
            btnsuver.TabIndex = 1;
            btnsuver.Text = "Su Ver";
            btnsuver.UseVisualStyleBackColor = false;
            btnsuver.Click += btnsuver_Click;
            // 
            // btnmamaver
            // 
            btnmamaver.BackColor = Color.Brown;
            btnmamaver.ForeColor = SystemColors.ButtonHighlight;
            btnmamaver.Location = new Point(16, 29);
            btnmamaver.Name = "btnmamaver";
            btnmamaver.Size = new Size(202, 30);
            btnmamaver.TabIndex = 0;
            btnmamaver.Text = "Mama Ver";
            btnmamaver.UseVisualStyleBackColor = false;
            btnmamaver.Click += btnmamaver_Click;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Red;
            groupBox2.Controls.Add(dtpKontrol);
            groupBox2.Controls.Add(btnislemkaydet);
            groupBox2.Controls.Add(islemadi);
            groupBox2.Location = new Point(299, 306);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(239, 121);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sağlık";
            // 
            // dtpKontrol
            // 
            dtpKontrol.Location = new Point(14, 85);
            dtpKontrol.Name = "dtpKontrol";
            dtpKontrol.Size = new Size(201, 23);
            dtpKontrol.TabIndex = 2;
            // 
            // btnislemkaydet
            // 
            btnislemkaydet.Location = new Point(12, 51);
            btnislemkaydet.Name = "btnislemkaydet";
            btnislemkaydet.Size = new Size(203, 28);
            btnislemkaydet.TabIndex = 1;
            btnislemkaydet.Text = "İşlem Kaydet";
            btnislemkaydet.UseVisualStyleBackColor = true;
            btnislemkaydet.Click += btnislemkaydet_Click;
            // 
            // islemadi
            // 
            islemadi.Location = new Point(12, 22);
            islemadi.Name = "islemadi";
            islemadi.Size = new Size(203, 23);
            islemadi.TabIndex = 0;
            islemadi.Text = "İşlem Adı:";
            // 
            // Günlük
            // 
            Günlük.BackColor = Color.FromArgb(255, 192, 255);
            Günlük.FormattingEnabled = true;
            Günlük.ItemHeight = 15;
            Günlük.Location = new Point(577, 38);
            Günlük.Name = "Günlük";
            Günlük.Size = new Size(211, 484);
            Günlük.TabIndex = 9;
            // 
            // lblisim
            // 
            lblisim.AutoSize = true;
            lblisim.Location = new Point(35, 68);
            lblisim.Name = "lblisim";
            lblisim.Size = new Size(32, 15);
            lblisim.TabIndex = 10;
            lblisim.Text = "İsim:";
            // 
            // Notlar
            // 
            Notlar.BackColor = Color.FromArgb(192, 255, 192);
            Notlar.Controls.Add(btnEkle);
            Notlar.Controls.Add(notekle);
            Notlar.Location = new Point(22, 448);
            Notlar.Name = "Notlar";
            Notlar.Size = new Size(513, 81);
            Notlar.TabIndex = 11;
            Notlar.TabStop = false;
            Notlar.Text = "Notlar";
            Notlar.Enter += Notlar_Enter;
            // 
            // notekle
            // 
            notekle.Location = new Point(12, 22);
            notekle.Name = "notekle";
            notekle.Size = new Size(483, 23);
            notekle.TabIndex = 0;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(156, 51);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(212, 27);
            btnEkle.TabIndex = 1;
            btnEkle.Text = "Not Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 544);
            Controls.Add(Notlar);
            Controls.Add(lblisim);
            Controls.Add(Günlük);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblSonSu);
            Controls.Add(pbsugöstergesi);
            Controls.Add(lblSonBeslenme);
            Controls.Add(pbaclikgöstergesi);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            Notlar.ResumeLayout(false);
            Notlar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button button1;
        private Label label1;
        private ProgressBar pbaclikgöstergesi;
        private Label lblSonBeslenme;
        private ProgressBar pbsugöstergesi;
        private Label lblSonSu;
        private GroupBox groupBox1;
        private Button btnsuver;
        private Button btnmamaver;
        private GroupBox groupBox2;
        private DateTimePicker dtpKontrol;
        private Button btnislemkaydet;
        private TextBox islemadi;
        private ListBox Günlük;
        private Label lblisim;
        private GroupBox Notlar;
        private Button btnEkle;
        private TextBox notekle;
    }
}
