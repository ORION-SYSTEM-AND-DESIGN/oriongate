
namespace APITester
{
    partial class Form1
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
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.button2 = new System.Windows.Forms.Button();
            this.cmdHGenerateToken = new System.Windows.Forms.Button();
            this.txtHHeaderToken = new System.Windows.Forms.TextBox();
            this.txtHAppKey = new System.Windows.Forms.TextBox();
            this.txtHappId = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.txtXml = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdsignaturevalid = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsignature = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtRSwitchData = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmdSendRswitch = new System.Windows.Forms.Button();
            this.tabControl2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage3);
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Controls.Add(this.tabPage1);
            this.tabControl2.Controls.Add(this.tabPage2);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(0, 0);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1073, 521);
            this.tabControl2.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.button2);
            this.tabPage3.Controls.Add(this.cmdHGenerateToken);
            this.tabPage3.Controls.Add(this.txtHHeaderToken);
            this.tabPage3.Controls.Add(this.txtHAppKey);
            this.tabPage3.Controls.Add(this.txtHappId);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1065, 492);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "Generate Header";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(600, 126);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 7;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // cmdHGenerateToken
            // 
            this.cmdHGenerateToken.Location = new System.Drawing.Point(214, 127);
            this.cmdHGenerateToken.Name = "cmdHGenerateToken";
            this.cmdHGenerateToken.Size = new System.Drawing.Size(275, 23);
            this.cmdHGenerateToken.TabIndex = 6;
            this.cmdHGenerateToken.Text = "Generate Header";
            this.cmdHGenerateToken.UseVisualStyleBackColor = true;
            this.cmdHGenerateToken.Click += new System.EventHandler(this.cmdHGenerateToken_Click);
            // 
            // txtHHeaderToken
            // 
            this.txtHHeaderToken.Location = new System.Drawing.Point(214, 166);
            this.txtHHeaderToken.Multiline = true;
            this.txtHHeaderToken.Name = "txtHHeaderToken";
            this.txtHHeaderToken.Size = new System.Drawing.Size(640, 256);
            this.txtHHeaderToken.TabIndex = 5;
            // 
            // txtHAppKey
            // 
            this.txtHAppKey.Location = new System.Drawing.Point(214, 86);
            this.txtHAppKey.Name = "txtHAppKey";
            this.txtHAppKey.Size = new System.Drawing.Size(640, 22);
            this.txtHAppKey.TabIndex = 4;
            // 
            // txtHappId
            // 
            this.txtHappId.Location = new System.Drawing.Point(214, 37);
            this.txtHappId.Name = "txtHappId";
            this.txtHappId.Size = new System.Drawing.Size(640, 22);
            this.txtHappId.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(46, 172);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(99, 17);
            this.label6.TabIndex = 2;
            this.label6.Text = "Header Token";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(46, 86);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 17);
            this.label5.TabIndex = 1;
            this.label5.Text = "App Key";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(46, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 17);
            this.label4.TabIndex = 0;
            this.label4.Text = "App Id";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.txtXml);
            this.tabPage4.Controls.Add(this.button1);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1065, 492);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // txtXml
            // 
            this.txtXml.Location = new System.Drawing.Point(8, 23);
            this.txtXml.Multiline = true;
            this.txtXml.Name = "txtXml";
            this.txtXml.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtXml.Size = new System.Drawing.Size(770, 443);
            this.txtXml.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(857, 331);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.cmdsignaturevalid);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.txtsignature);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1065, 492);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "Signature";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(118, 421);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(46, 17);
            this.label8.TabIndex = 6;
            this.label8.Text = "label8";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(121, 383);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 17);
            this.label7.TabIndex = 5;
            this.label7.Text = "label7";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(121, 338);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 17);
            this.label3.TabIndex = 4;
            this.label3.Text = "label3";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(118, 304);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "label2";
            // 
            // cmdsignaturevalid
            // 
            this.cmdsignaturevalid.Location = new System.Drawing.Point(199, 230);
            this.cmdsignaturevalid.Name = "cmdsignaturevalid";
            this.cmdsignaturevalid.Size = new System.Drawing.Size(290, 29);
            this.cmdsignaturevalid.TabIndex = 2;
            this.cmdsignaturevalid.Text = "Validate Signature";
            this.cmdsignaturevalid.UseVisualStyleBackColor = true;
            this.cmdsignaturevalid.Click += new System.EventHandler(this.cmdsignaturevalid_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Signature";
            // 
            // txtsignature
            // 
            this.txtsignature.Location = new System.Drawing.Point(199, 29);
            this.txtsignature.Multiline = true;
            this.txtsignature.Name = "txtsignature";
            this.txtsignature.Size = new System.Drawing.Size(834, 186);
            this.txtsignature.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.cmdSendRswitch);
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.txtRSwitchData);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1065, 492);
            this.tabPage2.TabIndex = 3;
            this.tabPage2.Text = "Rswitch Requests";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtRSwitchData
            // 
            this.txtRSwitchData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRSwitchData.Location = new System.Drawing.Point(25, 39);
            this.txtRSwitchData.Multiline = true;
            this.txtRSwitchData.Name = "txtRSwitchData";
            this.txtRSwitchData.Size = new System.Drawing.Size(850, 432);
            this.txtRSwitchData.TabIndex = 0;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(22, 3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(168, 17);
            this.label9.TabIndex = 1;
            this.label9.Text = "Paste XML Request Here";
            // 
            // cmdSendRswitch
            // 
            this.cmdSendRswitch.Location = new System.Drawing.Point(904, 59);
            this.cmdSendRswitch.Name = "cmdSendRswitch";
            this.cmdSendRswitch.Size = new System.Drawing.Size(153, 63);
            this.cmdSendRswitch.TabIndex = 2;
            this.cmdSendRswitch.Text = "Send to Rswitch";
            this.cmdSendRswitch.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1073, 521);
            this.Controls.Add(this.tabControl2);
            this.Name = "Form1";
            this.tabControl2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button cmdHGenerateToken;
        private System.Windows.Forms.TextBox txtHHeaderToken;
        private System.Windows.Forms.TextBox txtHAppKey;
        private System.Windows.Forms.TextBox txtHappId;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtXml;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtsignature;
        private System.Windows.Forms.Button cmdsignaturevalid;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button cmdSendRswitch;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtRSwitchData;
    }
}

