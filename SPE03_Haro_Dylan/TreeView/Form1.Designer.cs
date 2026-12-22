namespace TreeView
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
            tvAsignaturas = new System.Windows.Forms.TreeView();
            txtAsignatura = new TextBox();
            btnAgregar = new Button();
            btnExpandir = new Button();
            btnContraer = new Button();
            lblSeleccion = new Label();
            lblNombre = new Label();
            btnARaiz = new Button();
            SuspendLayout();
            // 
            // tvAsignaturas
            // 
            tvAsignaturas.Location = new Point(24, 27);
            tvAsignaturas.Name = "tvAsignaturas";
            tvAsignaturas.Size = new Size(233, 215);
            tvAsignaturas.TabIndex = 0;
            tvAsignaturas.AfterSelect += tvAsignaturas_AfterSelect;
            // 
            // txtAsignatura
            // 
            txtAsignatura.Location = new Point(415, 27);
            txtAsignatura.Name = "txtAsignatura";
            txtAsignatura.Size = new Size(100, 23);
            txtAsignatura.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(415, 84);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnExpandir
            // 
            btnExpandir.Location = new Point(415, 135);
            btnExpandir.Name = "btnExpandir";
            btnExpandir.Size = new Size(75, 23);
            btnExpandir.TabIndex = 3;
            btnExpandir.Text = "Expandir";
            btnExpandir.UseVisualStyleBackColor = true;
            btnExpandir.Click += btnExpandir_Click;
            // 
            // btnContraer
            // 
            btnContraer.Location = new Point(415, 194);
            btnContraer.Name = "btnContraer";
            btnContraer.Size = new Size(75, 23);
            btnContraer.TabIndex = 4;
            btnContraer.Text = "Contraer";
            btnContraer.UseVisualStyleBackColor = true;
            btnContraer.Click += btnContraer_Click;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Location = new Point(24, 264);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(188, 15);
            lblSeleccion.TabIndex = 5;
            lblSeleccion.Text = "Elemento seleccionado: (ninguno)";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(286, 35);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(123, 15);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre del elemento";
            // 
            // btnARaiz
            // 
            btnARaiz.Location = new Point(547, 89);
            btnARaiz.Name = "btnARaiz";
            btnARaiz.Size = new Size(104, 23);
            btnARaiz.TabIndex = 7;
            btnARaiz.Text = "Agregar Raiz";
            btnARaiz.UseVisualStyleBackColor = true;
            btnARaiz.Click += btnARaiz_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnARaiz);
            Controls.Add(lblNombre);
            Controls.Add(lblSeleccion);
            Controls.Add(btnContraer);
            Controls.Add(btnExpandir);
            Controls.Add(btnAgregar);
            Controls.Add(txtAsignatura);
            Controls.Add(tvAsignaturas);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TreeView tvAsignaturas;
        private TextBox txtAsignatura;
        private Button btnAgregar;
        private Button btnExpandir;
        private Button btnContraer;
        private Label lblSeleccion;
        private Label lblNombre;
        private Button btnARaiz;
    }
}
