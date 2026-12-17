namespace Simulator
{
    partial class AssemblyLineEditor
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
            this.textBoxAsLine = new System.Windows.Forms.TextBox();
            this.buttonCompile = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.labelResults = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBoxAsLine
            // 
            this.textBoxAsLine.Location = new System.Drawing.Point(20, 25);
            this.textBoxAsLine.Name = "textBoxAsLine";
            this.textBoxAsLine.Size = new System.Drawing.Size(249, 20);
            this.textBoxAsLine.TabIndex = 0;
            // 
            // buttonCompile
            // 
            this.buttonCompile.Location = new System.Drawing.Point(20, 83);
            this.buttonCompile.Name = "buttonCompile";
            this.buttonCompile.Size = new System.Drawing.Size(70, 30);
            this.buttonCompile.TabIndex = 5;
            this.buttonCompile.Text = "Compile";
            this.buttonCompile.UseVisualStyleBackColor = true;
            this.buttonCompile.Click += new System.EventHandler(this.buttonCompile_Click);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(199, 83);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(70, 30);
            this.buttonAdd.TabIndex = 6;
            this.buttonAdd.Text = "Add Line";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // labelResults
            // 
            this.labelResults.AutoSize = true;
            this.labelResults.Location = new System.Drawing.Point(22, 56);
            this.labelResults.Name = "labelResults";
            this.labelResults.Size = new System.Drawing.Size(0, 13);
            this.labelResults.TabIndex = 7;
            // 
            // AssemblyLineEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(281, 135);
            this.Controls.Add(this.labelResults);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonCompile);
            this.Controls.Add(this.textBoxAsLine);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AssemblyLineEditor";
            this.Text = "Assembly Line Editor";
            this.Load += new System.EventHandler(this.AssemblyLineEditor_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonCompile;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Label labelResults;
        public System.Windows.Forms.TextBox textBoxAsLine;
    }
}