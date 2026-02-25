namespace ArchivoXML
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private TextBox txtFilePath;
        private Button btnBrowse;
        private Button btnLeer;
        private ListBox lstRecords;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnEliminar;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;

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
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Text = "Gestor XML";

            // Controls
            txtFilePath = new TextBox();
            txtFilePath.Location = new Point(12, 12);
            txtFilePath.Size = new Size(620, 23);
            Controls.Add(txtFilePath);

            btnBrowse = new Button();
            btnBrowse.Text = "Abrir...";
            btnBrowse.Location = new Point(640, 12);
            btnBrowse.Size = new Size(75, 23);
            btnBrowse.Click += btnBrowse_Click;
            Controls.Add(btnBrowse);

            btnLeer = new Button();
            btnLeer.Text = "Leer";
            btnLeer.Location = new Point(720, 12);
            btnLeer.Size = new Size(60, 23);
            btnLeer.Click += btnLeer_Click;
            Controls.Add(btnLeer);

            lstRecords = new ListBox();
            lstRecords.Location = new Point(12, 50);
            lstRecords.Size = new Size(360, 300);
            lstRecords.SelectedIndexChanged += lstRecords_SelectedIndexChanged;
            Controls.Add(lstRecords);

            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(390, 50);
            lblNombre.AutoSize = true;
            Controls.Add(lblNombre);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(390, 70);
            txtNombre.Size = new Size(200, 23);
            Controls.Add(txtNombre);

            Label lblEdad = new Label();
            lblEdad.Text = "Edad:";
            lblEdad.Location = new Point(390, 105);
            lblEdad.AutoSize = true;
            Controls.Add(lblEdad);

            txtEdad = new TextBox();
            txtEdad.Location = new Point(390, 125);
            txtEdad.Size = new Size(100, 23);
            Controls.Add(txtEdad);

            btnNuevo = new Button();
            btnNuevo.Text = "Nuevo";
            btnNuevo.Location = new Point(390, 170);
            btnNuevo.Size = new Size(75, 25);
            btnNuevo.Click += btnNuevo_Click;
            Controls.Add(btnNuevo);

            btnGuardar = new Button();
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(475, 170);
            btnGuardar.Size = new Size(75, 25);
            btnGuardar.Click += btnGuardar_Click;
            Controls.Add(btnGuardar);

            btnModificar = new Button();
            btnModificar.Text = "Modificar";
            btnModificar.Location = new Point(560, 170);
            btnModificar.Size = new Size(75, 25);
            btnModificar.Click += btnModificar_Click;
            Controls.Add(btnModificar);

            btnEliminar = new Button();
            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(645, 170);
            btnEliminar.Size = new Size(75, 25);
            btnEliminar.Click += btnEliminar_Click;
            Controls.Add(btnEliminar);

            saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";

            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "XML files (*.xml)|*.xml|All files (*.*)|*.*";
        }

        #endregion
    }
}
