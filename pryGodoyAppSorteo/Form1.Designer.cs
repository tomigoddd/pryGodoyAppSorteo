namespace pryGodoyAppSorteo
{
    partial class frmSorteo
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
            lblNombre = new Label();
            lblFecha = new Label();
            lblCantidad = new Label();
            txtNombre = new TextBox();
            txtCantidad = new TextBox();
            cmdRegistrar = new Button();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.DarkSlateGray;
            lblNombre.ForeColor = SystemColors.ButtonFace;
            lblNombre.Location = new Point(85, 57);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(106, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del sorteo";
            lblNombre.Click += label1_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.BackColor = Color.DarkSlateGray;
            lblFecha.ForeColor = SystemColors.ButtonFace;
            lblFecha.Location = new Point(85, 97);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(93, 15);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha del sorteo";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.BackColor = Color.DarkSlateGray;
            lblCantidad.ForeColor = SystemColors.ButtonFace;
            lblCantidad.Location = new Point(85, 143);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(142, 15);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad de participantes";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(271, 49);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 3;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(271, 135);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 23);
            txtCantidad.TabIndex = 5;
            // 
            // cmdRegistrar
            // 
            cmdRegistrar.Location = new Point(296, 202);
            cmdRegistrar.Name = "cmdRegistrar";
            cmdRegistrar.Size = new Size(75, 23);
            cmdRegistrar.TabIndex = 6;
            cmdRegistrar.Text = "Registrar";
            cmdRegistrar.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(271, 89);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(100, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // frmSorteo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSlateGray;
            ClientSize = new Size(542, 282);
            Controls.Add(dateTimePicker1);
            Controls.Add(cmdRegistrar);
            Controls.Add(txtCantidad);
            Controls.Add(txtNombre);
            Controls.Add(lblCantidad);
            Controls.Add(lblFecha);
            Controls.Add(lblNombre);
            Name = "frmSorteo";
            Text = "Sorteo";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblFecha;
        private Label lblCantidad;
        private TextBox txtNombre;
        private TextBox txtCantidad;
        private Button cmdRegistrar;
        private DateTimePicker dateTimePicker1;
    }
}
