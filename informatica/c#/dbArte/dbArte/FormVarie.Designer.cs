namespace dbArte
{
    partial class FormVarie
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridViewVarie = new DataGridView();
            textBoxNome = new TextBox();
            numericUpDownAnno1 = new NumericUpDown();
            label1 = new Label();
            numericUpDownAnno2 = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            comboBoxMusei = new ComboBox();
            comboBoxTecnica = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            numericUpDownAnnoRealizzazione = new NumericUpDown();
            buttonArtistaAnno = new Button();
            buttonArtistaNome = new Button();
            buttonMuseiCitta = new Button();
            buttonQuadriTecnica = new Button();
            buttonQuadriAnno = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVarie).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAnno1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAnno2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAnnoRealizzazione).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewVarie
            // 
            dataGridViewVarie.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVarie.Location = new Point(12, 224);
            dataGridViewVarie.Name = "dataGridViewVarie";
            dataGridViewVarie.RowHeadersWidth = 51;
            dataGridViewVarie.Size = new Size(772, 214);
            dataGridViewVarie.TabIndex = 0;
            // 
            // textBoxNome
            // 
            textBoxNome.Location = new Point(197, 47);
            textBoxNome.Name = "textBoxNome";
            textBoxNome.Size = new Size(308, 27);
            textBoxNome.TabIndex = 1;
            // 
            // numericUpDownAnno1
            // 
            numericUpDownAnno1.Location = new Point(197, 12);
            numericUpDownAnno1.Name = "numericUpDownAnno1";
            numericUpDownAnno1.Size = new Size(127, 27);
            numericUpDownAnno1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(133, 20);
            label1.TabIndex = 3;
            label1.Text = "Artista vissuto tra /";
            // 
            // numericUpDownAnno2
            // 
            numericUpDownAnno2.Location = new Point(378, 12);
            numericUpDownAnno2.Name = "numericUpDownAnno2";
            numericUpDownAnno2.Size = new Size(127, 27);
            numericUpDownAnno2.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 47);
            label2.Name = "label2";
            label2.Size = new Size(111, 20);
            label2.TabIndex = 5;
            label2.Text = "Artista di nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 80);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 6;
            label3.Text = "Musei a";
            // 
            // comboBoxMusei
            // 
            comboBoxMusei.FormattingEnabled = true;
            comboBoxMusei.Location = new Point(197, 80);
            comboBoxMusei.Name = "comboBoxMusei";
            comboBoxMusei.Size = new Size(308, 28);
            comboBoxMusei.TabIndex = 7;
            // 
            // comboBoxTecnica
            // 
            comboBoxTecnica.FormattingEnabled = true;
            comboBoxTecnica.Location = new Point(197, 114);
            comboBoxTecnica.Name = "comboBoxTecnica";
            comboBoxTecnica.Size = new Size(308, 28);
            comboBoxTecnica.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 120);
            label4.Name = "label4";
            label4.Size = new Size(133, 20);
            label4.TabIndex = 8;
            label4.Text = "Quadri con tecnica";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 167);
            label5.Name = "label5";
            label5.Size = new Size(142, 20);
            label5.TabIndex = 10;
            label5.Text = "Quadri realizzati nel";
            // 
            // numericUpDownAnnoRealizzazione
            // 
            numericUpDownAnnoRealizzazione.Location = new Point(197, 160);
            numericUpDownAnnoRealizzazione.Name = "numericUpDownAnnoRealizzazione";
            numericUpDownAnnoRealizzazione.Size = new Size(127, 27);
            numericUpDownAnnoRealizzazione.TabIndex = 11;
            // 
            // buttonArtistaAnno
            // 
            buttonArtistaAnno.Location = new Point(575, 12);
            buttonArtistaAnno.Name = "buttonArtistaAnno";
            buttonArtistaAnno.Size = new Size(185, 28);
            buttonArtistaAnno.TabIndex = 12;
            buttonArtistaAnno.Text = "Cerca";
            buttonArtistaAnno.UseVisualStyleBackColor = true;
            buttonArtistaAnno.Click += buttonArtistaAnno_Click;
            // 
            // buttonArtistaNome
            // 
            buttonArtistaNome.Location = new Point(575, 47);
            buttonArtistaNome.Name = "buttonArtistaNome";
            buttonArtistaNome.Size = new Size(185, 28);
            buttonArtistaNome.TabIndex = 13;
            buttonArtistaNome.Text = "Cerca";
            buttonArtistaNome.UseVisualStyleBackColor = true;
            buttonArtistaNome.Click += buttonArtistaNome_Click;
            // 
            // buttonMuseiCitta
            // 
            buttonMuseiCitta.Location = new Point(575, 81);
            buttonMuseiCitta.Name = "buttonMuseiCitta";
            buttonMuseiCitta.Size = new Size(185, 28);
            buttonMuseiCitta.TabIndex = 14;
            buttonMuseiCitta.Text = "Cerca";
            buttonMuseiCitta.UseVisualStyleBackColor = true;
            buttonMuseiCitta.Click += buttonMuseiCitta_Click;
            // 
            // buttonQuadriTecnica
            // 
            buttonQuadriTecnica.Location = new Point(575, 116);
            buttonQuadriTecnica.Name = "buttonQuadriTecnica";
            buttonQuadriTecnica.Size = new Size(185, 28);
            buttonQuadriTecnica.TabIndex = 15;
            buttonQuadriTecnica.Text = "Cerca";
            buttonQuadriTecnica.UseVisualStyleBackColor = true;
            buttonQuadriTecnica.Click += buttonQuadriTecnica_Click;
            // 
            // buttonQuadriAnno
            // 
            buttonQuadriAnno.Location = new Point(575, 160);
            buttonQuadriAnno.Name = "buttonQuadriAnno";
            buttonQuadriAnno.Size = new Size(185, 28);
            buttonQuadriAnno.TabIndex = 16;
            buttonQuadriAnno.Text = "Cerca";
            buttonQuadriAnno.UseVisualStyleBackColor = true;
            buttonQuadriAnno.Click += buttonQuadriAnno_Click;
            // 
            // FormVarie
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonQuadriAnno);
            Controls.Add(buttonQuadriTecnica);
            Controls.Add(buttonMuseiCitta);
            Controls.Add(buttonArtistaNome);
            Controls.Add(buttonArtistaAnno);
            Controls.Add(numericUpDownAnnoRealizzazione);
            Controls.Add(label5);
            Controls.Add(comboBoxTecnica);
            Controls.Add(label4);
            Controls.Add(comboBoxMusei);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(numericUpDownAnno2);
            Controls.Add(label1);
            Controls.Add(numericUpDownAnno1);
            Controls.Add(textBoxNome);
            Controls.Add(dataGridViewVarie);
            Name = "FormVarie";
            Text = "FormVarie";
            ((System.ComponentModel.ISupportInitialize)dataGridViewVarie).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAnno1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAnno2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAnnoRealizzazione).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewVarie;
        private TextBox textBoxNome;
        private NumericUpDown numericUpDownAnno1;
        private Label label1;
        private NumericUpDown numericUpDownAnno2;
        private Label label2;
        private Label label3;
        private ComboBox comboBoxMusei;
        private ComboBox comboBoxTecnica;
        private Label label4;
        private Label label5;
        private NumericUpDown numericUpDownAnnoRealizzazione;
        private Button buttonArtistaAnno;
        private Button buttonArtistaNome;
        private Button buttonMuseiCitta;
        private Button buttonQuadriTecnica;
        private Button buttonQuadriAnno;
    }
}