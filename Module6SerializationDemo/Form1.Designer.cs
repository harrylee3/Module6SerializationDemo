namespace Module6SerializationDemo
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
            idLabel = new Label();
            lNameLabel = new Label();
            ageLabel = new Label();
            majorLabel = new Label();
            majorTextBox = new TextBox();
            createStudentButton = new Button();
            jsonSerializeButton = new Button();
            jsonDeserializeButton = new Button();
            firstNameLabel = new Label();
            ageTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            studentIdTextBox = new TextBox();
            xmlSerializeButton = new Button();
            xmlDeserializeButton = new Button();
            studentListDataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)studentListDataGridView).BeginInit();
            SuspendLayout();
            // 
            // idLabel
            // 
            idLabel.AutoSize = true;
            idLabel.Location = new Point(738, 124);
            idLabel.Name = "idLabel";
            idLabel.Size = new Size(127, 32);
            idLabel.TabIndex = 0;
            idLabel.Text = "Student ID";
            // 
            // lNameLabel
            // 
            lNameLabel.AutoSize = true;
            lNameLabel.Location = new Point(738, 369);
            lNameLabel.Name = "lNameLabel";
            lNameLabel.Size = new Size(216, 32);
            lNameLabel.TabIndex = 2;
            lNameLabel.Text = "Student Last Name";
            // 
            // ageLabel
            // 
            ageLabel.AutoSize = true;
            ageLabel.Location = new Point(738, 484);
            ageLabel.Name = "ageLabel";
            ageLabel.Size = new Size(146, 32);
            ageLabel.TabIndex = 3;
            ageLabel.Text = "Student Age";
            // 
            // majorLabel
            // 
            majorLabel.AutoSize = true;
            majorLabel.Location = new Point(738, 600);
            majorLabel.Name = "majorLabel";
            majorLabel.Size = new Size(166, 32);
            majorLabel.TabIndex = 4;
            majorLabel.Text = "Student Major";
            // 
            // majorTextBox
            // 
            majorTextBox.Location = new Point(1069, 600);
            majorTextBox.Name = "majorTextBox";
            majorTextBox.Size = new Size(306, 39);
            majorTextBox.TabIndex = 9;
            // 
            // createStudentButton
            // 
            createStudentButton.Location = new Point(882, 754);
            createStudentButton.Name = "createStudentButton";
            createStudentButton.Size = new Size(259, 46);
            createStudentButton.TabIndex = 10;
            createStudentButton.Text = "Create Student";
            createStudentButton.UseVisualStyleBackColor = true;
            createStudentButton.Click += createStudentButton_Click;
            // 
            // jsonSerializeButton
            // 
            jsonSerializeButton.Location = new Point(698, 860);
            jsonSerializeButton.Name = "jsonSerializeButton";
            jsonSerializeButton.Size = new Size(259, 46);
            jsonSerializeButton.TabIndex = 11;
            jsonSerializeButton.Text = "JSON Serialize";
            jsonSerializeButton.UseVisualStyleBackColor = true;
            jsonSerializeButton.Click += jsonSerializeButton_Click;
            // 
            // jsonDeserializeButton
            // 
            jsonDeserializeButton.Location = new Point(698, 974);
            jsonDeserializeButton.Name = "jsonDeserializeButton";
            jsonDeserializeButton.Size = new Size(259, 46);
            jsonDeserializeButton.TabIndex = 12;
            jsonDeserializeButton.Text = "JSON DeSerialize";
            jsonDeserializeButton.UseVisualStyleBackColor = true;
            jsonDeserializeButton.Click += jsonDeserializeButton_Click;
            // 
            // firstNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(738, 243);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(219, 32);
            firstNameLabel.TabIndex = 13;
            firstNameLabel.Text = "Student First Name";
            // 
            // ageTextBox
            // 
            ageTextBox.Location = new Point(1069, 477);
            ageTextBox.Name = "ageTextBox";
            ageTextBox.Size = new Size(306, 39);
            ageTextBox.TabIndex = 14;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(1069, 362);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(306, 39);
            lastNameTextBox.TabIndex = 15;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(1069, 236);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(306, 39);
            firstNameTextBox.TabIndex = 16;
            // 
            // studentIdTextBox
            // 
            studentIdTextBox.Location = new Point(1069, 117);
            studentIdTextBox.Name = "studentIdTextBox";
            studentIdTextBox.Size = new Size(306, 39);
            studentIdTextBox.TabIndex = 17;
            // 
            // xmlSerializeButton
            // 
            xmlSerializeButton.Location = new Point(1069, 860);
            xmlSerializeButton.Name = "xmlSerializeButton";
            xmlSerializeButton.Size = new Size(259, 46);
            xmlSerializeButton.TabIndex = 18;
            xmlSerializeButton.Text = "XML Serialize";
            xmlSerializeButton.UseVisualStyleBackColor = true;
            xmlSerializeButton.Click += xmlSerializeButton_Click;
            // 
            // xmlDeserializeButton
            // 
            xmlDeserializeButton.Location = new Point(1069, 974);
            xmlDeserializeButton.Name = "xmlDeserializeButton";
            xmlDeserializeButton.Size = new Size(259, 46);
            xmlDeserializeButton.TabIndex = 19;
            xmlDeserializeButton.Text = "XML DeSerialize";
            xmlDeserializeButton.UseVisualStyleBackColor = true;
            xmlDeserializeButton.Click += xmlDeserializeButton_Click;
            // 
            // studentListDataGridView
            // 
            studentListDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            studentListDataGridView.Location = new Point(1418, 117);
            studentListDataGridView.Name = "studentListDataGridView";
            studentListDataGridView.RowHeadersWidth = 82;
            studentListDataGridView.Size = new Size(580, 903);
            studentListDataGridView.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2278, 1283);
            Controls.Add(studentListDataGridView);
            Controls.Add(xmlDeserializeButton);
            Controls.Add(xmlSerializeButton);
            Controls.Add(studentIdTextBox);
            Controls.Add(firstNameTextBox);
            Controls.Add(lastNameTextBox);
            Controls.Add(ageTextBox);
            Controls.Add(firstNameLabel);
            Controls.Add(jsonDeserializeButton);
            Controls.Add(jsonSerializeButton);
            Controls.Add(createStudentButton);
            Controls.Add(majorTextBox);
            Controls.Add(majorLabel);
            Controls.Add(ageLabel);
            Controls.Add(lNameLabel);
            Controls.Add(idLabel);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)studentListDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label idLabel;
        private Label fnameLabel;
        private Label lNameLabel;
        private Label ageLabel;
        private Label majorLabel;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox majorTextBox;
        private Button createStudentButton;
        private Button jsonSerializeButton;
        private Button jsonDeserializeButton;
        private Label firstNameLabel;
        private TextBox ageTextBox;
        private TextBox lastNameTextBox;
        private TextBox firstNameTextBox;
        private TextBox studentIdTextBox;
        private Button xmlSerializeButton;
        private Button xmlDeserializeButton;
        private DataGridView studentListDataGridView;
    }
}
