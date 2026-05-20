namespace NP_Project_Server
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
            button1 = new Button();
            rtxt_Log = new RichTextBox();
            label1 = new Label();
            txt_Conn = new TextBox();
            label2 = new Label();
            btn_Start = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 3;
            // 
            // rtxt_Log
            // 
            rtxt_Log.Location = new Point(12, 123);
            rtxt_Log.Name = "rtxt_Log";
            rtxt_Log.Size = new Size(483, 301);
            rtxt_Log.TabIndex = 2;
            rtxt_Log.Text = "";
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 1;
            // 
            // txt_Conn
            // 
            txt_Conn.Location = new Point(202, 67);
            txt_Conn.Name = "txt_Conn";
            txt_Conn.Size = new Size(216, 23);
            txt_Conn.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(86, 70);
            label2.Name = "label2";
            label2.Size = new Size(110, 15);
            label2.TabIndex = 4;
            label2.Text = "Connection Status: ";
            // 
            // btn_Start
            // 
            btn_Start.Location = new Point(190, 462);
            btn_Start.Name = "btn_Start";
            btn_Start.Size = new Size(150, 51);
            btn_Start.TabIndex = 5;
            btn_Start.Text = "Start";
            btn_Start.UseVisualStyleBackColor = true;
            btn_Start.Click += btn_Start_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(507, 541);
            Controls.Add(btn_Start);
            Controls.Add(label2);
            Controls.Add(txt_Conn);
            Controls.Add(label1);
            Controls.Add(rtxt_Log);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private RichTextBox rtxt_Log;
        private Label label1;
        private TextBox txt_Conn;
        private Label label2;
        private Button btn_Start;
    }
}
