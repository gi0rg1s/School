namespace dbArte
{
    partial class FormQuadri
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
            dataGridViewQuadri = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewQuadri).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewQuadri
            // 
            dataGridViewQuadri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewQuadri.Location = new Point(12, 122);
            dataGridViewQuadri.Name = "dataGridViewQuadri";
            dataGridViewQuadri.RowHeadersWidth = 51;
            dataGridViewQuadri.Size = new Size(970, 288);
            dataGridViewQuadri.TabIndex = 2;
            // 
            // FormQuadri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 488);
            Controls.Add(dataGridViewQuadri);
            Name = "FormQuadri";
            Text = "FormQuadri";
            ((System.ComponentModel.ISupportInitialize)dataGridViewQuadri).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewQuadri;
    }
}