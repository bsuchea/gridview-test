namespace WinFormsApp7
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
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            btnRemove = new Button();
            btnSave = new Button();
            btnNew = new Button();
            txtDescription = new TextBox();
            label5 = new Label();
            txtPubDate = new DateTimePicker();
            label4 = new Label();
            txtAuthor = new TextBox();
            label3 = new Label();
            txtTitle = new TextBox();
            label2 = new Label();
            txtIsbn = new TextBox();
            label1 = new Label();
            label6 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(573, 426);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRemove);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(btnNew);
            groupBox1.Controls.Add(txtDescription);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtPubDate);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtAuthor);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtIsbn);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 49);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(303, 423);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Form";
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(185, 376);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(101, 36);
            btnRemove.TabIndex = 12;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(97, 376);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(70, 36);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(17, 376);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(60, 36);
            btnNew.TabIndex = 10;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(17, 273);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(269, 89);
            txtDescription.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 246);
            label5.Name = "label5";
            label5.Size = new Size(89, 21);
            label5.TabIndex = 8;
            label5.Text = "Description";
            // 
            // txtPubDate
            // 
            txtPubDate.Format = DateTimePickerFormat.Short;
            txtPubDate.Location = new Point(120, 198);
            txtPubDate.Name = "txtPubDate";
            txtPubDate.Size = new Size(168, 29);
            txtPubDate.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 198);
            label4.Name = "label4";
            label4.Size = new Size(97, 21);
            label4.TabIndex = 6;
            label4.Text = "Publish Date";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(97, 141);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(191, 29);
            txtAuthor.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 142);
            label3.Name = "label3";
            label3.Size = new Size(58, 21);
            label3.TabIndex = 4;
            label3.Text = "Author";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(97, 90);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(191, 29);
            txtTitle.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 91);
            label2.Name = "label2";
            label2.Size = new Size(39, 21);
            label2.TabIndex = 2;
            label2.Text = "Title";
            // 
            // txtIsbn
            // 
            txtIsbn.Location = new Point(97, 44);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(191, 29);
            txtIsbn.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 45);
            label1.Name = "label1";
            label1.Size = new Size(44, 21);
            label1.TabIndex = 0;
            label1.Text = "ISBN";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Adobe Gothic Std B", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(328, 16);
            label6.Name = "label6";
            label6.Size = new Size(198, 30);
            label6.TabIndex = 2;
            label6.Text = "Book Infomation";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(dataGridView1);
            panel1.Location = new Point(328, 53);
            panel1.Name = "panel1";
            panel1.Size = new Size(573, 426);
            panel1.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(903, 484);
            Controls.Add(panel1);
            Controls.Add(label6);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label5;
        private DateTimePicker txtPubDate;
        private Label label4;
        private TextBox txtAuthor;
        private Label label3;
        private TextBox txtTitle;
        private Label label2;
        private TextBox txtIsbn;
        private Label label1;
        private TextBox txtDescription;
        private Button btnRemove;
        private Button btnSave;
        private Button btnNew;
        private Label label6;
        private Panel panel1;
    }
}
