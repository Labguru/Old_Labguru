namespace CommunicationServiceScheduler
{
    partial class MergePDF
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
            this.components = new System.ComponentModel.Container();
            this.cmbOU = new System.Windows.Forms.ComboBox();
            this.labguruDataSet_OULIst = new CommunicationServiceScheduler.LabguruDataSet_OULIst();
            this.adminMOrganizationUnitBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.admin_MOrganizationUnitTableAdapter = new CommunicationServiceScheduler.LabguruDataSet_OULIstTableAdapters.Admin_MOrganizationUnitTableAdapter();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblOU = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnGo = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.labguruDataSet_OULIst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.adminMOrganizationUnitBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbOU
            // 
            this.cmbOU.DataSource = this.adminMOrganizationUnitBindingSource;
            this.cmbOU.DisplayMember = "LegacyCode";
            this.cmbOU.FormattingEnabled = true;
            this.cmbOU.Location = new System.Drawing.Point(83, 44);
            this.cmbOU.Name = "cmbOU";
            this.cmbOU.Size = new System.Drawing.Size(272, 21);
            this.cmbOU.TabIndex = 0;
            this.cmbOU.ValueMember = "OrganizationUnitID";
            // 
            // labguruDataSet_OULIst
            // 
            this.labguruDataSet_OULIst.DataSetName = "LabguruDataSet_OULIst";
            this.labguruDataSet_OULIst.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // adminMOrganizationUnitBindingSource
            // 
            this.adminMOrganizationUnitBindingSource.DataMember = "Admin_MOrganizationUnit";
            this.adminMOrganizationUnitBindingSource.DataSource = this.labguruDataSet_OULIst;
            // 
            // admin_MOrganizationUnitTableAdapter
            // 
            this.admin_MOrganizationUnitTableAdapter.ClearBeforeFill = true;
            // 
            // dtpDate
            // 
            this.dtpDate.Location = new System.Drawing.Point(83, 83);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(272, 20);
            this.dtpDate.TabIndex = 1;
            // 
            // lblOU
            // 
            this.lblOU.AutoSize = true;
            this.lblOU.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOU.Location = new System.Drawing.Point(12, 52);
            this.lblOU.Name = "lblOU";
            this.lblOU.Size = new System.Drawing.Size(25, 13);
            this.lblOU.TabIndex = 2;
            this.lblOU.Text = "OU";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Date";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(159, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Mege PDF";
            // 
            // btnGo
            // 
            this.btnGo.Location = new System.Drawing.Point(83, 151);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(272, 23);
            this.btnGo.TabIndex = 5;
            this.btnGo.Text = "Process Merge PDF";
            this.btnGo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnGo.UseVisualStyleBackColor = true;
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(83, 180);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(272, 23);
            this.btnDownload.TabIndex = 6;
            this.btnDownload.Text = "Download Merged PDF";
            this.btnDownload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnDownload.UseVisualStyleBackColor = true;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // MergePDF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(431, 261);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.btnGo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblOU);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.cmbOU);
            this.Name = "MergePDF";
            this.Text = "Merge PDF";
            this.Load += new System.EventHandler(this.MergePDF_Load);
            ((System.ComponentModel.ISupportInitialize)(this.labguruDataSet_OULIst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.adminMOrganizationUnitBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbOU;
        private LabguruDataSet_OULIst labguruDataSet_OULIst;
        private System.Windows.Forms.BindingSource adminMOrganizationUnitBindingSource;
        private LabguruDataSet_OULIstTableAdapters.Admin_MOrganizationUnitTableAdapter admin_MOrganizationUnitTableAdapter;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblOU;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.Button btnDownload;
    }
}