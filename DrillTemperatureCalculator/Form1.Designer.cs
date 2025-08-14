namespace DrillTemperatureCalculator
{
    partial class DrillTemperatureCalculator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DrillTemperatureCalculator));
            this.SelectProjectBtn = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tempTxtBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // SelectProjectBtn
            // 
            this.SelectProjectBtn.Location = new System.Drawing.Point(498, 536);
            this.SelectProjectBtn.Name = "SelectProjectBtn";
            this.SelectProjectBtn.Size = new System.Drawing.Size(82, 23);
            this.SelectProjectBtn.TabIndex = 0;
            this.SelectProjectBtn.Text = "Select Project";
            this.SelectProjectBtn.UseVisualStyleBackColor = true;
            this.SelectProjectBtn.Click += new System.EventHandler(this.SelectProjectBtn_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 13);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(567, 499);
            this.dataGridView1.TabIndex = 1;
            // 
            // tempTxtBox
            // 
            this.tempTxtBox.Location = new System.Drawing.Point(15, 536);
            this.tempTxtBox.Name = "tempTxtBox";
            this.tempTxtBox.Size = new System.Drawing.Size(100, 20);
            this.tempTxtBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 520);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Previous Day Air temp : ";
            // 
            // DrillTemperatureCalculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 571);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tempTxtBox);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.SelectProjectBtn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DrillTemperatureCalculator";
            this.Text = "DrillTemperatureCalculator";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button SelectProjectBtn;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox tempTxtBox;
        private System.Windows.Forms.Label label1;
    }
}

