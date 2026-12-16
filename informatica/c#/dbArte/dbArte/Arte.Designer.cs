namespace dbArte
{
    partial class Arte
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
            dataGridViewArtisti = new DataGridView();
            comboBoxArtisti = new ComboBox();
            comboBoxTecniche = new ComboBox();
            panelTop = new Panel();
            buttonMusei = new Button();
            buttonClose = new Button();
            panelCentro = new Panel();
            buttonVarie = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewArtisti).BeginInit();
            panelTop.SuspendLayout();
            panelCentro.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewArtisti
            // 
            dataGridViewArtisti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewArtisti.Dock = DockStyle.Fill;
            dataGridViewArtisti.Location = new Point(0, 0);
            dataGridViewArtisti.Name = "dataGridViewArtisti";
            dataGridViewArtisti.RowHeadersWidth = 51;
            dataGridViewArtisti.Size = new Size(1055, 421);
            dataGridViewArtisti.TabIndex = 0;
            dataGridViewArtisti.CellContentClick += dataGridViewArtisti_CellContentClick;
            // 
            // comboBoxArtisti
            // 
            comboBoxArtisti.FormattingEnabled = true;
            comboBoxArtisti.Location = new Point(605, 12);
            comboBoxArtisti.Name = "comboBoxArtisti";
            comboBoxArtisti.Size = new Size(197, 28);
            comboBoxArtisti.TabIndex = 2;
            // 
            // comboBoxTecniche
            // 
            comboBoxTecniche.FormattingEnabled = true;
            comboBoxTecniche.Location = new Point(846, 12);
            comboBoxTecniche.Name = "comboBoxTecniche";
            comboBoxTecniche.Size = new Size(197, 28);
            comboBoxTecniche.TabIndex = 3;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(buttonVarie);
            panelTop.Controls.Add(buttonMusei);
            panelTop.Controls.Add(buttonClose);
            panelTop.Controls.Add(comboBoxArtisti);
            panelTop.Controls.Add(comboBoxTecniche);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1055, 64);
            panelTop.TabIndex = 4;
            // 
            // buttonMusei
            // 
            buttonMusei.BackColor = Color.FromArgb(192, 192, 255);
            buttonMusei.ForeColor = Color.Indigo;
            buttonMusei.Location = new Point(137, 12);
            buttonMusei.Name = "buttonMusei";
            buttonMusei.Size = new Size(113, 28);
            buttonMusei.TabIndex = 5;
            buttonMusei.Text = "Mostra musei";
            buttonMusei.UseVisualStyleBackColor = false;
            buttonMusei.Click += buttonMusei_Click;
            // 
            // buttonClose
            // 
            buttonClose.BackColor = Color.FromArgb(255, 192, 255);
            buttonClose.ForeColor = Color.MediumVioletRed;
            buttonClose.Location = new Point(21, 12);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(82, 28);
            buttonClose.TabIndex = 4;
            buttonClose.Text = "Chiudi";
            buttonClose.UseVisualStyleBackColor = false;
            buttonClose.Click += buttonClose_Click;
            // 
            // panelCentro
            // 
            panelCentro.Controls.Add(dataGridViewArtisti);
            panelCentro.Dock = DockStyle.Fill;
            panelCentro.Location = new Point(0, 64);
            panelCentro.Name = "panelCentro";
            panelCentro.Size = new Size(1055, 421);
            panelCentro.TabIndex = 5;
            // 
            // buttonVarie
            // 
            buttonVarie.BackColor = Color.FromArgb(192, 192, 255);
            buttonVarie.ForeColor = Color.Indigo;
            buttonVarie.Location = new Point(276, 12);
            buttonVarie.Name = "buttonVarie";
            buttonVarie.Size = new Size(113, 28);
            buttonVarie.TabIndex = 6;
            buttonVarie.Text = "Mostra varie";
            buttonVarie.UseVisualStyleBackColor = false;
            buttonVarie.Click += buttonVarie_Click;
            // 
            // Arte
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1055, 485);
            Controls.Add(panelCentro);
            Controls.Add(panelTop);
            Name = "Arte";
            Text = "Arte";
            WindowState = FormWindowState.Maximized;
            Load += Arte_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewArtisti).EndInit();
            panelTop.ResumeLayout(false);
            panelCentro.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewArtisti;
        private ComboBox comboBoxArtisti;
        private ComboBox comboBoxTecniche;
        private Panel panelTop;
        private Button buttonClose;
        private Panel panelCentro;
        private Button buttonMusei;
        private Button buttonVarie;
    }
}
