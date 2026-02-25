using System.Xml.Linq;

namespace ArchivoXML
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private XDocument currentDoc;
        private string currentFilePath;

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = openFileDialog.FileName;
                LoadXml(openFileDialog.FileName);
            }
        }

        private void btnLeer_Click(object sender, EventArgs e)
        {
            var path = txtFilePath.Text.Trim();
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Especifique la ruta del archivo XML.");
                return;
            }

            LoadXml(path);
        }

        private void LoadXml(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    MessageBox.Show("El archivo no existe.");
                    return;
                }

                currentDoc = XDocument.Load(path);
                currentFilePath = path;
                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer XML: " + ex.Message);
            }
        }

        private void RefreshList()
        {
            lstRecords.Items.Clear();
            if (currentDoc == null) return;

            
            var persons = currentDoc.Root?.Elements();
            if (persons == null) return;

            foreach (var p in persons)
            {
             
                var name = (string)p.Element("Nombre") ?? p.Attribute("Nombre")?.Value ?? p.Name.LocalName;
                var age = (string)p.Element("Edad") ?? p.Attribute("Edad")?.Value;
                var item = new ListViewItemPlaceholder { Display = name + (age != null ? $" ({age})" : ""), Element = p };
                lstRecords.Items.Add(item);
            }
        }

        private void lstRecords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRecords.SelectedItem is ListViewItemPlaceholder item)
            {
                var el = item.Element;
                txtNombre.Text = (string)el.Element("Nombre") ?? el.Attribute("Nombre")?.Value ?? "";
                txtEdad.Text = (string)el.Element("Edad") ?? el.Attribute("Edad")?.Value ?? "";
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtEdad.Text = "";
            lstRecords.ClearSelected();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Nombre es requerido para guardar.");
                return;
            }

            if (saveFileDialog.ShowDialog() != DialogResult.OK) return;

            var doc = new XDocument(new XElement("Personas",
                new XElement("Persona",
                    new XElement("Nombre", txtNombre.Text.Trim()),
                    new XElement("Edad", txtEdad.Text.Trim())
                )));

            try
            {
                doc.Save(saveFileDialog.FileName);
                MessageBox.Show("Archivo guardado.");
                LoadXml(saveFileDialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
          
                txtNombre.Text = "";
                txtEdad.Text = "";

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (currentDoc == null)
            {
                MessageBox.Show("Cargue un archivo XML primero.");
                return;
            }

            if (lstRecords.SelectedItem is not ListViewItemPlaceholder item)
            {
                MessageBox.Show("Seleccione un registro para modificar.");
                return;
            }

            var el = item.Element;
            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                SetOrCreateElement(el, "Nombre", txtNombre.Text.Trim());
            else
                el.Element("Nombre")?.Remove();

            if (!string.IsNullOrWhiteSpace(txtEdad.Text))
                SetOrCreateElement(el, "Edad", txtEdad.Text.Trim());
            else
                el.Element("Edad")?.Remove();

            try
            {
                currentDoc.Save(currentFilePath);
                MessageBox.Show("Modificado correctamente.");
                RefreshList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (currentDoc == null)
            {
                MessageBox.Show("Cargue un archivo XML primero.");
                return;
            }

            if (lstRecords.SelectedItem is not ListViewItemPlaceholder item)
            {
                MessageBox.Show("Seleccione un registro para eliminar.");
                return;
            }

            var el = item.Element;
            var confirm = MessageBox.Show("¿Eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            el.Remove();
            try
            {
                currentDoc.Save(currentFilePath);
                MessageBox.Show("Eliminado correctamente.");
                RefreshList();
                txtNombre.Text = "";
                txtEdad.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void SetOrCreateElement(XElement parent, string name, string value)
        {
            var el = parent.Element(name);
            if (el == null)
            {
                parent.Add(new XElement(name, value));
            }
            else
            {
                el.Value = value;
            }
        }

        private class ListViewItemPlaceholder
        {
            public string Display { get; set; }
            public XElement Element { get; set; }
            public override string ToString() => Display;
        }
    }
}
