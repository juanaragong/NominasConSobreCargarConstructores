namespace NominasCOnSObreCargarCOnstructores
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtNumeroEmpleado = new TextBox();
            label2 = new Label();
            txtNombreEmpleado = new TextBox();
            label3 = new Label();
            cbDepartamento = new ComboBox();
            label4 = new Label();
            txtHoraTrabajadas = new TextBox();
            label5 = new Label();
            txtBono = new TextBox();
            dgvDatos = new DataGridView();
            button1 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txtBono);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtHoraTrabajadas);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cbDepartamento);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtNombreEmpleado);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtNumeroEmpleado);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(33, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(531, 493);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del empleado";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 65);
            label1.Name = "label1";
            label1.Size = new Size(191, 25);
            label1.TabIndex = 0;
            label1.Text = "Numero del empleado";
            // 
            // txtNumeroEmpleado
            // 
            txtNumeroEmpleado.Location = new Point(214, 59);
            txtNumeroEmpleado.Name = "txtNumeroEmpleado";
            txtNumeroEmpleado.Size = new Size(228, 31);
            txtNumeroEmpleado.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 124);
            label2.Name = "label2";
            label2.Size = new Size(192, 25);
            label2.TabIndex = 2;
            label2.Text = "Nombre del empleado";
            // 
            // txtNombreEmpleado
            // 
            txtNombreEmpleado.Location = new Point(214, 118);
            txtNombreEmpleado.Name = "txtNombreEmpleado";
            txtNombreEmpleado.Size = new Size(228, 31);
            txtNombreEmpleado.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(56, 197);
            label3.Name = "label3";
            label3.Size = new Size(127, 25);
            label3.TabIndex = 4;
            label3.Text = "Departamento";
            // 
            // cbDepartamento
            // 
            cbDepartamento.FormattingEnabled = true;
            cbDepartamento.Items.AddRange(new object[] { "Ventas", "Administrativo" });
            cbDepartamento.Location = new Point(214, 189);
            cbDepartamento.Name = "cbDepartamento";
            cbDepartamento.Size = new Size(228, 33);
            cbDepartamento.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 262);
            label4.Name = "label4";
            label4.Size = new Size(147, 25);
            label4.TabIndex = 6;
            label4.Text = "Horas Trabajadas";
            // 
            // txtHoraTrabajadas
            // 
            txtHoraTrabajadas.Location = new Point(214, 256);
            txtHoraTrabajadas.Name = "txtHoraTrabajadas";
            txtHoraTrabajadas.Size = new Size(130, 31);
            txtHoraTrabajadas.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(129, 321);
            label5.Name = "label5";
            label5.Size = new Size(54, 25);
            label5.TabIndex = 8;
            label5.Text = "Bono";
            // 
            // txtBono
            // 
            txtBono.Location = new Point(214, 315);
            txtBono.Name = "txtBono";
            txtBono.Size = new Size(130, 31);
            txtBono.TabIndex = 9;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(599, 54);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.Size = new Size(882, 464);
            dgvDatos.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(17, 431);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 10;
            button1.Text = "Registrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1530, 599);
            Controls.Add(dgvDatos);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtNumeroEmpleado;
        private Label label1;
        private TextBox txtNombreEmpleado;
        private Label label2;
        private Button button1;
        private TextBox txtBono;
        private Label label5;
        private TextBox txtHoraTrabajadas;
        private Label label4;
        private ComboBox cbDepartamento;
        private Label label3;
        private DataGridView dgvDatos;
    }
}
