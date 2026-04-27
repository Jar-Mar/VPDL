namespace Sample
{
    partial class DLRuntimeApp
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
            this.txtInfoBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txtInfoBox
            // 
            this.txtInfoBox.Location = new System.Drawing.Point(146, 313);
            this.txtInfoBox.Multiline = true;
            this.txtInfoBox.Name = "txtInfoBox";
            this.txtInfoBox.Size = new System.Drawing.Size(583, 98);
            this.txtInfoBox.TabIndex = 0;
            // 
            // DLRuntimeApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1243, 618);
            this.Controls.Add(this.txtInfoBox);
            this.Name = "DLRuntimeApp";
            this.Text = "DLRuntimeApp";
            this.Load += new System.EventHandler(this.OnMainFormLoad);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtInfoBox;
    }
}

