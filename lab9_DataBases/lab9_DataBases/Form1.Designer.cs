namespace lab9_DataBases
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
            textBoxdb = new TextBox();
            createdb = new Button();
            textBoxTable = new TextBox();
            textBoxDT = new TextBox();
            textBoxCol = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            Delcolumn2 = new Button();
            Addcolumn2 = new Button();
            AddTable = new Button();
            SuspendLayout();
            // 
            // textBoxdb
            // 
            textBoxdb.Location = new Point(12, 50);
            textBoxdb.Name = "textBoxdb";
            textBoxdb.Size = new Size(159, 23);
            textBoxdb.TabIndex = 0;
            // 
            // createdb
            // 
            createdb.Location = new Point(12, 79);
            createdb.Name = "createdb";
            createdb.Size = new Size(159, 51);
            createdb.TabIndex = 1;
            createdb.Text = "create database";
            createdb.UseVisualStyleBackColor = true;
            createdb.Click += createdb_Click;
            // 
            // textBoxTable
            // 
            textBoxTable.Location = new Point(342, 50);
            textBoxTable.Name = "textBoxTable";
            textBoxTable.Size = new Size(159, 23);
            textBoxTable.TabIndex = 0;
            // 
            // textBoxDT
            // 
            textBoxDT.Location = new Point(177, 50);
            textBoxDT.Name = "textBoxDT";
            textBoxDT.Size = new Size(159, 23);
            textBoxDT.TabIndex = 0;
            // 
            // textBoxCol
            // 
            textBoxCol.Location = new Point(177, 107);
            textBoxCol.Name = "textBoxCol";
            textBoxCol.Size = new Size(159, 23);
            textBoxCol.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 2;
            label1.Text = "База данных";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(342, 32);
            label2.Name = "label2";
            label2.Size = new Size(110, 15);
            label2.TabIndex = 2;
            label2.Text = "Название таблицы";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(177, 32);
            label3.Name = "label3";
            label3.Size = new Size(71, 15);
            label3.TabIndex = 2;
            label3.Text = "Тип данных";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(177, 89);
            label4.Name = "label4";
            label4.Size = new Size(109, 15);
            label4.TabIndex = 2;
            label4.Text = "Название колонки";
            // 
            // Delcolumn2
            // 
            Delcolumn2.Location = new Point(423, 105);
            Delcolumn2.Name = "Delcolumn2";
            Delcolumn2.Size = new Size(75, 25);
            Delcolumn2.TabIndex = 3;
            Delcolumn2.Text = "Delcolumn";
            Delcolumn2.UseVisualStyleBackColor = true;
            Delcolumn2.Click += Delcolumn_Click;
            // 
            // Addcolumn2
            // 
            Addcolumn2.Location = new Point(342, 105);
            Addcolumn2.Name = "Addcolumn2";
            Addcolumn2.Size = new Size(75, 25);
            Addcolumn2.TabIndex = 4;
            Addcolumn2.Text = "Addcolumn";
            Addcolumn2.UseVisualStyleBackColor = true;
            Addcolumn2.Click += Addcolumn_Click;
            // 
            // AddTable
            // 
            AddTable.Location = new Point(342, 79);
            AddTable.Name = "AddTable";
            AddTable.Size = new Size(75, 20);
            AddTable.TabIndex = 5;
            AddTable.Text = "AddTable";
            AddTable.UseVisualStyleBackColor = true;
            AddTable.Click += AddTable_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 178);
            Controls.Add(AddTable);
            Controls.Add(Addcolumn2);
            Controls.Add(Delcolumn2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(createdb);
            Controls.Add(textBoxDT);
            Controls.Add(textBoxCol);
            Controls.Add(textBoxTable);
            Controls.Add(textBoxdb);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxdb;
        private Button createdb;
        private TextBox textBoxTable;
        private TextBox textBoxDT;
        private TextBox textBoxCol;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button Delcolumn2;
        private Button Addcolumn2;
        private Button AddTable;
    }
}
