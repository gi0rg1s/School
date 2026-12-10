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
            dataGridViewQuadri = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewArtisti).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewQuadri).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewArtisti
            // 
            dataGridViewArtisti.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewArtisti.Location = new Point(24, 26);
            dataGridViewArtisti.Name = "dataGridViewArtisti";
            dataGridViewArtisti.RowHeadersWidth = 51;
            dataGridViewArtisti.Size = new Size(709, 246);
            dataGridViewArtisti.TabIndex = 0;
            dataGridViewArtisti.CellContentClick += dataGridViewArtisti_CellContentClick;
            // 
            // dataGridViewQuadri
            // 
            dataGridViewQuadri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewQuadri.Location = new Point(24, 298);
            dataGridViewQuadri.Name = "dataGridViewQuadri";
            dataGridViewQuadri.RowHeadersWidth = 51;
            dataGridViewQuadri.Size = new Size(709, 113);
            dataGridViewQuadri.TabIndex = 1;
            // 
            // Arte
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewQuadri);
            Controls.Add(dataGridViewArtisti);
            Name = "Arte";
            Text = "Arte";
            Load += Arte_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewArtisti).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewQuadri).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewArtisti;
        private DataGridView dataGridViewQuadri;
    }
}
