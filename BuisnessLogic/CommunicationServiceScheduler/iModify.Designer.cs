namespace CommunicationServiceScheduler
{
    partial class iModify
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
            this.btnRefreshToken = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnRefreshToken
            // 
            this.btnRefreshToken.Location = new System.Drawing.Point(172, 143);
            this.btnRefreshToken.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRefreshToken.Name = "btnRefreshToken";
            this.btnRefreshToken.Size = new System.Drawing.Size(121, 28);
            this.btnRefreshToken.TabIndex = 0;
            this.btnRefreshToken.Text = "Dump Files";
            this.btnRefreshToken.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnRefreshToken.UseVisualStyleBackColor = true;
            this.btnRefreshToken.Click += new System.EventHandler(this.btnRefreshToken_Click);
            // 
            // iModify
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 622);
            this.Controls.Add(this.btnRefreshToken);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "iModify";
            this.Text = "iModify";
            this.Load += new System.EventHandler(this.iModify_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRefreshToken;
    }
}