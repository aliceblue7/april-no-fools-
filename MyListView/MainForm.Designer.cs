namespace MyListView
{
    partial class MainForm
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
            lvExplorer = new ListView();
            txtFolderPath = new TextBox();
            label1 = new Label();
            button1 = new Button();
            txtViewInfo = new TextBox();
            SuspendLayout();
            // 
            // lvExplorer
            // 
            lvExplorer.Location = new Point(26, 79);
            lvExplorer.Name = "lvExplorer";
            lvExplorer.Size = new Size(669, 255);
            lvExplorer.TabIndex = 0;
            lvExplorer.UseCompatibleStateImageBehavior = false;
            // 
            // txtFolderPath
            // 
            txtFolderPath.Location = new Point(26, 39);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.Size = new Size(564, 23);
            txtFolderPath.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(26, 21);
            label1.Name = "label1";
            label1.Size = new Size(111, 19);
            label1.TabIndex = 2;
            label1.Text = "Шлях до папки";
            // 
            // button1
            // 
            button1.ForeColor = SystemColors.HotTrack;
            button1.Location = new Point(596, 21);
            button1.Name = "button1";
            button1.Size = new Size(96, 48);
            button1.TabIndex = 3;
            button1.Text = "Показати вміст";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtViewInfo
            // 
            txtViewInfo.Location = new Point(745, 79);
            txtViewInfo.Multiline = true;
            txtViewInfo.Name = "txtViewInfo";
            txtViewInfo.Size = new Size(620, 255);
            txtViewInfo.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1403, 353);
            Controls.Add(txtViewInfo);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(txtFolderPath);
            Controls.Add(lvExplorer);
            Name = "MainForm";
            Text = "Form1";
            
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lvExplorer;
        private TextBox txtFolderPath;
        private Label label1;
        private Button button1;
        private TextBox txtViewInfo;
    }
}
