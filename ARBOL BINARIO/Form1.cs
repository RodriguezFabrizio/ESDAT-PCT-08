namespace ARBOL_BINARIO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            RadioIzquierda.Checked = true;
        }
        Arbol a = new Arbol();
        Nodo raiz;
        Nodo seleccionado;
        private void BtnInsertarRaiz_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int num) && num >= 0)
            {
                raiz = a.insertar(null, num);
                treeView1.Nodes.Clear();
                a.mostrar(raiz, treeView1, null);
                textBox1.Clear();
            }
            else MessageBox.Show("Solo se permiten números enteros positivos");
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            seleccionado = (Nodo)e.Node.Tag;
        }

        private void BtnInsertarRamas_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int num) && num >= 0)
            {
                if (seleccionado != null)
                {
                    if (RadioIzquierda.Checked == true)
                        seleccionado.izquierda = a.insertar(seleccionado.izquierda, num);
                    if (RadioDerecha.Checked == true)
                        seleccionado.derecha = a.insertar(seleccionado.derecha, num);

                    treeView1.Nodes.Clear();
                    a.mostrar(raiz, treeView1, null);
                    treeView1.ExpandAll();
                    textBox1.Clear();
                }
                else MessageBox.Show("Seleccione un nodo!");

            }
            else MessageBox.Show("Solo se permiten números enteros positivos");
        }

        private void BtnAltura_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Altura : " + a.Altura(raiz));
        }
    }
}
