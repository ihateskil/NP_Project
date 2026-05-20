namespace NP_Project_Client
{
    partial class Form1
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
            folderBrowserDialog1 = new FolderBrowserDialog();
            btn_Connect = new Button();
            rtxt_Log = new RichTextBox();
            txt_Conn = new TextBox();
            label1 = new Label();
            txt_File = new TextBox();
            btn_Browse = new Button();
            btn_Send = new Button();
            btn_Save = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // btn_Connect
            // 
            btn_Connect.Location = new Point(427, 67);
            btn_Connect.Name = "btn_Connect";
            btn_Connect.Size = new Size(102, 32);
            btn_Connect.TabIndex = 0;
            btn_Connect.Text = "Connect";
            btn_Connect.UseVisualStyleBackColor = true;
            btn_Connect.Click += btn_Connect_Click;
            // 
            // rtxt_Log
            // 
            rtxt_Log.Location = new Point(28, 117);
            rtxt_Log.Name = "rtxt_Log";
            rtxt_Log.Size = new Size(544, 251);
            rtxt_Log.TabIndex = 2;
            rtxt_Log.Text = "";
            // 
            // txt_Conn
            // 
            txt_Conn.Location = new Point(161, 72);
            txt_Conn.Name = "txt_Conn";
            txt_Conn.Size = new Size(260, 23);
            txt_Conn.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 75);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 6;
            label1.Text = "Connection Status: ";
            // 
            // txt_File
            // 
            txt_File.Location = new Point(142, 397);
            txt_File.Name = "txt_File";
            txt_File.Size = new Size(260, 23);
            txt_File.TabIndex = 7;
            // 
            // btn_Browse
            // 
            btn_Browse.Location = new Point(408, 391);
            btn_Browse.Name = "btn_Browse";
            btn_Browse.Size = new Size(102, 32);
            btn_Browse.TabIndex = 8;
            btn_Browse.Text = "Browse";
            btn_Browse.UseVisualStyleBackColor = true;
            btn_Browse.Click += btn_Browse_Click;
            // 
            // btn_Send
            // 
            btn_Send.Location = new Point(161, 465);
            btn_Send.Name = "btn_Send";
            btn_Send.Size = new Size(135, 52);
            btn_Send.TabIndex = 9;
            btn_Send.Text = "Send";
            btn_Send.UseVisualStyleBackColor = true;
            btn_Send.Click += btn_Send_Click;
            // 
            // btn_Save
            // 
            btn_Save.Location = new Point(313, 465);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(135, 52);
            btn_Save.TabIndex = 10;
            btn_Save.Text = "Save";
            btn_Save.UseVisualStyleBackColor = true;
            btn_Save.Click += btn_Save_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(95, 397);
            label2.Name = "label2";
            label2.Size = new Size(41, 21);
            label2.TabIndex = 11;
            label2.Text = "File: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(589, 543);
            Controls.Add(label2);
            Controls.Add(btn_Save);
            Controls.Add(btn_Send);
            Controls.Add(btn_Browse);
            Controls.Add(txt_File);
            Controls.Add(label1);
            Controls.Add(txt_Conn);
            Controls.Add(rtxt_Log);
            Controls.Add(btn_Connect);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FolderBrowserDialog folderBrowserDialog1;
        private Button btn_Connect;
        private RichTextBox rtxt_Log;
        private TextBox txt_Conn;
        private Label label1;
        private TextBox txt_File;
        private Button btn_Browse;
        private Button btn_Send;
        private Button btn_Save;
        private Label label2;
    }
}
