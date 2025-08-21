namespace EmpCURD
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
            label1 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            txtJob1 = new Label();
            txtJob = new TextBox();
            Salary = new Label();
            txtSalary = new TextBox();
            AddButton = new Button();
            UpdateButton = new Button();
            DelButton = new Button();
            listNames = new ComboBox();
            label3 = new Label();
            txtSearch = new TextBox();
            SearchButton = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(80, 40);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 80);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(140, 80);
            txtName.Name = "txtName";
            txtName.Size = new Size(206, 27);
            txtName.TabIndex = 2;
            // 
            // txtJob1
            // 
            txtJob1.AutoSize = true;
            txtJob1.Location = new Point(80, 120);
            txtJob1.Name = "txtJob1";
            txtJob1.Size = new Size(32, 20);
            txtJob1.TabIndex = 3;
            txtJob1.Text = "Job";
            // 
            // txtJob
            // 
            txtJob.Location = new Point(140, 120);
            txtJob.Name = "txtJob";
            txtJob.Size = new Size(206, 27);
            txtJob.TabIndex = 4;
            // 
            // Salary
            // 
            Salary.AutoSize = true;
            Salary.Location = new Point(80, 160);
            Salary.Name = "Salary";
            Salary.Size = new Size(49, 20);
            Salary.TabIndex = 5;
            Salary.Text = "Salary";
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(140, 160);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(206, 27);
            txtSalary.TabIndex = 6;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(80, 260);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(94, 29);
            AddButton.TabIndex = 7;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // UpdateButton
            // 
            UpdateButton.Location = new Point(200, 260);
            UpdateButton.Name = "UpdateButton";
            UpdateButton.Size = new Size(94, 29);
            UpdateButton.TabIndex = 8;
            UpdateButton.Text = "Update";
            UpdateButton.UseVisualStyleBackColor = true;
            UpdateButton.Click += UpdateButton_Click;
            // 
            // DelButton
            // 
            DelButton.Location = new Point(320, 260);
            DelButton.Name = "DelButton";
            DelButton.Size = new Size(94, 29);
            DelButton.TabIndex = 9;
            DelButton.Text = "Delete";
            DelButton.UseVisualStyleBackColor = true;
            DelButton.Click += DelButton_Click;
            // 
            // listNames
            // 
            listNames.FormattingEnabled = true;
            listNames.Location = new Point(140, 200);
            listNames.Name = "listNames";
            listNames.Size = new Size(206, 28);
            listNames.TabIndex = 10;
            listNames.SelectedIndexChanged += listNames_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 200);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 11;
            label3.Text = "Names";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Location = new Point(440, 260);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Enter Name";
            txtSearch.Size = new Size(158, 27);
            txtSearch.TabIndex = 12;
            // 
            // SearchButton
            // 
            SearchButton.Location = new Point(610, 260);
            SearchButton.Name = "SearchButton";
            SearchButton.Size = new Size(94, 29);
            SearchButton.TabIndex = 13;
            SearchButton.Text = "Search";
            SearchButton.UseVisualStyleBackColor = true;
            SearchButton.Click += SearchButton_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(32, 312);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(844, 302);
            dataGridView1.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 626);
            Controls.Add(dataGridView1);
            Controls.Add(SearchButton);
            Controls.Add(txtSearch);
            Controls.Add(label3);
            Controls.Add(listNames);
            Controls.Add(DelButton);
            Controls.Add(UpdateButton);
            Controls.Add(AddButton);
            Controls.Add(txtSalary);
            Controls.Add(Salary);
            Controls.Add(txtJob);
            Controls.Add(txtJob1);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Employee";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtName;
        private Label txtJob1;
        private TextBox txtJob;
        private Label Salary;
        private TextBox txtSalary;
        private Button AddButton;
        private Button UpdateButton;
        private Button DelButton;
        private ComboBox listNames;
        private Label label3;
        private TextBox txtSearch;
        private Button SearchButton;
        private DataGridView dataGridView1;
    }
}
