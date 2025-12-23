namespace kollok
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.ButtonTrain = new System.Windows.Forms.ToolStripButton();
            this.ButtonGrup = new System.Windows.Forms.ToolStripButton();
            this.ButtonVagn = new System.Windows.Forms.ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(800, 450);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ButtonTrain,
            this.ButtonGrup,
            this.ButtonVagn});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // ButtonTrain
            // 
            this.ButtonTrain.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ButtonTrain.Image = ((System.Drawing.Image)(resources.GetObject("ButtonTrain.Image")));
            this.ButtonTrain.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ButtonTrain.Name = "ButtonTrain";
            this.ButtonTrain.Size = new System.Drawing.Size(23, 22);
            this.ButtonTrain.Text = "поезда по местам";
            this.ButtonTrain.Click += new System.EventHandler(this.ButtonTrain_Click);
            // 
            // ButtonGrup
            // 
            this.ButtonGrup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ButtonGrup.Image = ((System.Drawing.Image)(resources.GetObject("ButtonGrup.Image")));
            this.ButtonGrup.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ButtonGrup.Name = "ButtonGrup";
            this.ButtonGrup.Size = new System.Drawing.Size(23, 22);
            this.ButtonGrup.Text = "группировка";
            this.ButtonGrup.Click += new System.EventHandler(this.ButtonGrup_Click);
            // 
            // ButtonVagn
            // 
            this.ButtonVagn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ButtonVagn.Image = ((System.Drawing.Image)(resources.GetObject("ButtonVagn.Image")));
            this.ButtonVagn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ButtonVagn.Name = "ButtonVagn";
            this.ButtonVagn.Size = new System.Drawing.Size(23, 22);
            this.ButtonVagn.Text = "вагоны по местам";
            this.ButtonVagn.Click += new System.EventHandler(this.ButtonVagn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton ButtonTrain;
        private System.Windows.Forms.ToolStripButton ButtonGrup;
        private System.Windows.Forms.ToolStripButton ButtonVagn;
    }
}

