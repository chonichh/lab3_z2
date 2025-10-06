namespace lab3_z2
{
    partial class frmMass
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
            txtn = new TextBox();
            txtm = new TextBox();
            label3 = new Label();
            txtRez = new TextBox();
            dgvMass = new DataGridView();
            cmdStart = new Button();
            cmdExit = new Button();
            cmdClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMass).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(141, 21);
            label1.TabIndex = 0;
            label1.Text = "Кількість строк n=";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 112);
            label2.Name = "label2";
            label2.Size = new Size(146, 21);
            label2.TabIndex = 1;
            label2.Text = "Кількість строк m=";
            // 
            // txtn
            // 
            txtn.Location = new Point(12, 47);
            txtn.Name = "txtn";
            txtn.Size = new Size(182, 29);
            txtn.TabIndex = 2;
            // 
            // txtm
            // 
            txtm.Location = new Point(12, 154);
            txtm.Name = "txtm";
            txtm.Size = new Size(182, 29);
            txtm.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 226);
            label3.Name = "label3";
            label3.Size = new Size(83, 21);
            label3.TabIndex = 4;
            label3.Text = "Результат:";
            // 
            // txtRez
            // 
            txtRez.Location = new Point(12, 264);
            txtRez.Multiline = true;
            txtRez.Name = "txtRez";
            txtRez.Size = new Size(260, 158);
            txtRez.TabIndex = 5;
            // 
            // dgvMass
            // 
            dgvMass.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMass.Location = new Point(319, 12);
            dgvMass.Name = "dgvMass";
            dgvMass.Size = new Size(394, 410);
            dgvMass.TabIndex = 6;
            // 
            // cmdStart
            // 
            cmdStart.Location = new Point(12, 451);
            cmdStart.Name = "cmdStart";
            cmdStart.Size = new Size(123, 45);
            cmdStart.TabIndex = 7;
            cmdStart.Text = "Розрахувати";
            cmdStart.UseVisualStyleBackColor = true;
            cmdStart.Click += cmdStart_Click;
            // 
            // cmdExit
            // 
            cmdExit.Location = new Point(277, 451);
            cmdExit.Name = "cmdExit";
            cmdExit.Size = new Size(179, 45);
            cmdExit.TabIndex = 8;
            cmdExit.Text = "Завершити роботу";
            cmdExit.UseVisualStyleBackColor = true;
            cmdExit.Click += cmdExit_Click;
            // 
            // cmdClear
            // 
            cmdClear.Location = new Point(590, 451);
            cmdClear.Name = "cmdClear";
            cmdClear.Size = new Size(123, 45);
            cmdClear.TabIndex = 9;
            cmdClear.Text = "Очистка полів";
            cmdClear.UseVisualStyleBackColor = true;
            cmdClear.Click += cmdClear_Click;
            // 
            // frmMass
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 506);
            Controls.Add(cmdClear);
            Controls.Add(cmdExit);
            Controls.Add(cmdStart);
            Controls.Add(dgvMass);
            Controls.Add(txtRez);
            Controls.Add(label3);
            Controls.Add(txtm);
            Controls.Add(txtn);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "frmMass";
            Text = "Двовимірні масиви";
            ((System.ComponentModel.ISupportInitialize)dgvMass).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtn;
        private TextBox txtm;
        private Label label3;
        private TextBox txtRez;
        private DataGridView dgvMass;
        private Button cmdStart;
        private Button cmdExit;
        private Button cmdClear;
    }
}
