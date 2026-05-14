namespace ARBOL_BINARIO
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
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            BtnInsertarRaiz = new Button();
            BtnInsertarRamas = new Button();
            treeView1 = new TreeView();
            RadioIzquierda = new RadioButton();
            RadioDerecha = new RadioButton();
            BtnAltura = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(104, 20);
            label1.Name = "label1";
            label1.Size = new Size(156, 25);
            label1.TabIndex = 0;
            label1.Text = "ÁRBOL BINARIO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 71);
            label2.Name = "label2";
            label2.Size = new Size(93, 15);
            label2.TabIndex = 1;
            label2.Text = "Ingrese número:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(121, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(197, 23);
            textBox1.TabIndex = 2;
            // 
            // BtnInsertarRaiz
            // 
            BtnInsertarRaiz.Location = new Point(22, 111);
            BtnInsertarRaiz.Name = "BtnInsertarRaiz";
            BtnInsertarRaiz.Size = new Size(82, 23);
            BtnInsertarRaiz.TabIndex = 3;
            BtnInsertarRaiz.Text = "Insertar Raíz";
            BtnInsertarRaiz.UseVisualStyleBackColor = true;
            BtnInsertarRaiz.Click += BtnInsertarRaiz_Click;
            // 
            // BtnInsertarRamas
            // 
            BtnInsertarRamas.Location = new Point(22, 154);
            BtnInsertarRamas.Name = "BtnInsertarRamas";
            BtnInsertarRamas.Size = new Size(82, 43);
            BtnInsertarRamas.TabIndex = 4;
            BtnInsertarRamas.Text = "Insertar Ramas";
            BtnInsertarRamas.UseVisualStyleBackColor = true;
            BtnInsertarRamas.Click += BtnInsertarRamas_Click;
            // 
            // treeView1
            // 
            treeView1.Location = new Point(121, 111);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(197, 303);
            treeView1.TabIndex = 5;
            treeView1.AfterSelect += treeView1_AfterSelect;
            // 
            // RadioIzquierda
            // 
            RadioIzquierda.AutoSize = true;
            RadioIzquierda.Location = new Point(31, 217);
            RadioIzquierda.Name = "RadioIzquierda";
            RadioIzquierda.Size = new Size(73, 19);
            RadioIzquierda.TabIndex = 6;
            RadioIzquierda.TabStop = true;
            RadioIzquierda.Text = "Izquierda";
            RadioIzquierda.UseVisualStyleBackColor = true;
            // 
            // RadioDerecha
            // 
            RadioDerecha.AutoSize = true;
            RadioDerecha.Location = new Point(31, 253);
            RadioDerecha.Name = "RadioDerecha";
            RadioDerecha.Size = new Size(68, 19);
            RadioDerecha.TabIndex = 7;
            RadioDerecha.TabStop = true;
            RadioDerecha.Text = "Derecha";
            RadioDerecha.UseVisualStyleBackColor = true;
            // 
            // BtnAltura
            // 
            BtnAltura.Location = new Point(29, 391);
            BtnAltura.Name = "BtnAltura";
            BtnAltura.Size = new Size(75, 23);
            BtnAltura.TabIndex = 8;
            BtnAltura.Text = "Altura";
            BtnAltura.UseVisualStyleBackColor = true;
            BtnAltura.Click += BtnAltura_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 450);
            Controls.Add(BtnAltura);
            Controls.Add(RadioDerecha);
            Controls.Add(RadioIzquierda);
            Controls.Add(treeView1);
            Controls.Add(BtnInsertarRamas);
            Controls.Add(BtnInsertarRaiz);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Button BtnInsertarRaiz;
        private Button BtnInsertarRamas;
        private TreeView treeView1;
        private RadioButton RadioIzquierda;
        private RadioButton RadioDerecha;
        private Button BtnAltura;
    }
}
