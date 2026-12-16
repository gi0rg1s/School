namespace dbArte
{
    partial class FormMusei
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
            comboBoxMusei = new ComboBox();
            dataGridViewOpere = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOpere).BeginInit();
            SuspendLayout();
            // 
            // comboBoxMusei
            // 
            comboBoxMusei.FormattingEnabled = true;
            comboBoxMusei.Location = new Point(12, 68);
            comboBoxMusei.Name = "comboBoxMusei";
            comboBoxMusei.Size = new Size(253, 28);
            comboBoxMusei.TabIndex = 0;
            comboBoxMusei.SelectedIndexChanged += comboBoxMusei_SelectedIndexChanged;
            // 
            // dataGridViewOpere
            // 
            dataGridViewOpere.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOpere.Location = new Point(12, 141);
            dataGridViewOpere.Name = "dataGridViewOpere";
            dataGridViewOpere.RowHeadersWidth = 51;
            dataGridViewOpere.Size = new Size(642, 320);
            dataGridViewOpere.TabIndex = 1;
            // 
            // FormMusei
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 615);
            Controls.Add(dataGridViewOpere);
            Controls.Add(comboBoxMusei);
            Name = "FormMusei";
            Text = "FormMusei";
            ((System.ComponentModel.ISupportInitialize)dataGridViewOpere).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox comboBoxMusei;
        private DataGridView dataGridViewOpere;
    }
}