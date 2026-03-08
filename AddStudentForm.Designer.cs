namespace Day7_WF
{
    partial class AddStudentForm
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
            label_id = new Label();
            Label_name = new Label();
            label_Dep = new Label();
            textId = new TextBox();
            textName = new TextBox();
            cmDepartment = new ComboBox();
            rdMale = new RadioButton();
            rdFemale = new RadioButton();
            btnName = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // label_id
            // 
            label_id.AutoSize = true;
            label_id.Location = new Point(39, 31);
            label_id.Name = "label_id";
            label_id.Size = new Size(27, 20);
            label_id.TabIndex = 0;
            label_id.Text = "ID:";
            // 
            // Label_name
            // 
            Label_name.AutoSize = true;
            Label_name.Location = new Point(32, 113);
            Label_name.Name = "Label_name";
            Label_name.Size = new Size(52, 20);
            Label_name.TabIndex = 1;
            Label_name.Text = "Name:";
            // 
            // label_Dep
            // 
            label_Dep.AutoSize = true;
            label_Dep.Location = new Point(38, 163);
            label_Dep.Name = "label_Dep";
            label_Dep.Size = new Size(89, 20);
            label_Dep.TabIndex = 2;
            label_Dep.Text = "Department";
            // 
            // textId
            // 
            textId.Location = new Point(139, 38);
            textId.Name = "textId";
            textId.Size = new Size(305, 27);
            textId.TabIndex = 3;
            // 
            // textName
            // 
            textName.Location = new Point(147, 122);
            textName.Name = "textName";
            textName.Size = new Size(326, 27);
            textName.TabIndex = 4;
            // 
            // cmDepartment
            // 
            cmDepartment.FormattingEnabled = true;
            cmDepartment.Location = new Point(158, 180);
            cmDepartment.Name = "cmDepartment";
            cmDepartment.Size = new Size(332, 28);
            cmDepartment.TabIndex = 5;
            // 
            // rdMale
            // 
            rdMale.AutoSize = true;
            rdMale.Location = new Point(37, 252);
            rdMale.Name = "rdMale";
            rdMale.Size = new Size(63, 24);
            rdMale.TabIndex = 6;
            rdMale.TabStop = true;
            rdMale.Text = "Male";
            rdMale.UseVisualStyleBackColor = true;
            // 
            // rdFemale
            // 
            rdFemale.AutoSize = true;
            rdFemale.Location = new Point(218, 263);
            rdFemale.Name = "rdFemale";
            rdFemale.Size = new Size(78, 24);
            rdFemale.TabIndex = 7;
            rdFemale.TabStop = true;
            rdFemale.Text = "Female";
            rdFemale.UseVisualStyleBackColor = true;
            // 
            // btnName
            // 
            btnName.Location = new Point(422, 395);
            btnName.Name = "btnName";
            btnName.Size = new Size(94, 29);
            btnName.TabIndex = 8;
            btnName.Text = "ADD";
            btnName.UseVisualStyleBackColor = true;
            btnName.Click += btnName_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(603, 395);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 9;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // AddStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnName);
            Controls.Add(rdFemale);
            Controls.Add(rdMale);
            Controls.Add(cmDepartment);
            Controls.Add(textName);
            Controls.Add(textId);
            Controls.Add(label_Dep);
            Controls.Add(Label_name);
            Controls.Add(label_id);
            Name = "AddStudentForm";
            Text = "AddStudentForm";
            Load += AddStudentForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_id;
        private Label Label_name;
        private Label label_Dep;
        private TextBox textId;
        private TextBox textName;
        private ComboBox cmDepartment;
        private RadioButton rdMale;
        private RadioButton rdFemale;
        private Button btnName;
        private Button btnBack;
    }
}