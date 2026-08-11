namespace CommunicationServiceScheduler
{
    partial class Florida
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
            this.btnProcess = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.btnProcessFile = new System.Windows.Forms.Button();
            this.TestConnection = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSyncPhysicalData = new System.Windows.Forms.Button();
            this.btnSynchPhysicalFile = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnProcess
            // 
            this.btnProcess.Location = new System.Drawing.Point(32, 40);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(217, 23);
            this.btnProcess.TabIndex = 0;
            this.btnProcess.Text = "Sync Digital Data";
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(476, 226);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(217, 23);
            this.btnExit.TabIndex = 1;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(12, 131);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1212, 23);
            this.progressBar1.TabIndex = 2;
            // 
            // btnProcessFile
            // 
            this.btnProcessFile.Location = new System.Drawing.Point(255, 40);
            this.btnProcessFile.Name = "btnProcessFile";
            this.btnProcessFile.Size = new System.Drawing.Size(217, 23);
            this.btnProcessFile.TabIndex = 4;
            this.btnProcessFile.Text = "Sync Digital File";
            this.btnProcessFile.UseVisualStyleBackColor = true;
            this.btnProcessFile.Click += new System.EventHandler(this.btnProcessFile_Click);
            // 
            // TestConnection
            // 
            this.TestConnection.Location = new System.Drawing.Point(818, 40);
            this.TestConnection.Name = "TestConnection";
            this.TestConnection.Size = new System.Drawing.Size(217, 23);
            this.TestConnection.TabIndex = 5;
            this.TestConnection.Text = "Test Connection";
            this.TestConnection.UseVisualStyleBackColor = true;
            this.TestConnection.Click += new System.EventHandler(this.TestConnection_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(843, 188);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "label1";
            // 
            // btnSyncPhysicalData
            // 
            this.btnSyncPhysicalData.Location = new System.Drawing.Point(32, 160);
            this.btnSyncPhysicalData.Name = "btnSyncPhysicalData";
            this.btnSyncPhysicalData.Size = new System.Drawing.Size(217, 23);
            this.btnSyncPhysicalData.TabIndex = 7;
            this.btnSyncPhysicalData.Text = "Sync Physical Data";
            this.btnSyncPhysicalData.UseVisualStyleBackColor = true;
            this.btnSyncPhysicalData.Click += new System.EventHandler(this.btnSyncPhysicalData_Click);
            // 
            // btnSynchPhysicalFile
            // 
            this.btnSynchPhysicalFile.Location = new System.Drawing.Point(255, 160);
            this.btnSynchPhysicalFile.Name = "btnSynchPhysicalFile";
            this.btnSynchPhysicalFile.Size = new System.Drawing.Size(217, 23);
            this.btnSynchPhysicalFile.TabIndex = 8;
            this.btnSynchPhysicalFile.Text = "Sync Physical File";
            this.btnSynchPhysicalFile.UseVisualStyleBackColor = true;
            this.btnSynchPhysicalFile.Click += new System.EventHandler(this.btnSynchPhysicalFile_Click);
            // 
            // Florida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1236, 261);
            this.Controls.Add(this.btnSynchPhysicalFile);
            this.Controls.Add(this.btnSyncPhysicalData);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TestConnection);
            this.Controls.Add(this.btnProcessFile);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnProcess);
            this.Name = "Florida";
            this.Text = "Florida";
            this.Load += new System.EventHandler(this.Florida_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button btnProcessFile;
        private System.Windows.Forms.Button TestConnection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSyncPhysicalData;
        private System.Windows.Forms.Button btnSynchPhysicalFile;
    }
}