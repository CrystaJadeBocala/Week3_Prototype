namespace FormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblPrompt = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            lblQueueHeader = new Label();
            lstQueue = new ListBox();
            btnRemove = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(30, 21);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(71, 15);
            lblPrompt.TabIndex = 4;
            lblPrompt.Text = "Enter Name:";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(30, 42);
            txtName.Name = "txtName";
            txtName.Size = new Size(430, 23);
            txtName.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(485, 41);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 25);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lblQueueHeader
            // 
            lblQueueHeader.AutoSize = true;
            lblQueueHeader.Location = new Point(30, 95);
            lblQueueHeader.Name = "lblQueueHeader";
            lblQueueHeader.Size = new Size(86, 15);
            lblQueueHeader.TabIndex = 5;
            lblQueueHeader.Text = "Current Queue:";
            // 
            // lstQueue
            // 
            lstQueue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstQueue.FormattingEnabled = true;
            lstQueue.ItemHeight = 15;
            lstQueue.Location = new Point(30, 118);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(595, 199);
            lstQueue.TabIndex = 2;
            // 
            // btnRemove
            // 
            btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemove.Location = new Point(30, 345);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(150, 28);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 405);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(76, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status: Ready.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(657, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnRemove);
            Controls.Add(lstQueue);
            Controls.Add(lblQueueHeader);
            Controls.Add(btnAdd);
            Controls.Add(txtName);
            Controls.Add(lblPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Service Queue Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private TextBox txtName;
        private Button btnAdd;
        private Label lblQueueHeader;
        private ListBox lstQueue;
        private Button btnRemove;
        private Label lblStatus;
    }
}