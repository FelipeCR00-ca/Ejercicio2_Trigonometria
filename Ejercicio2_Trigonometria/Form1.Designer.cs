namespace Ejercicio2_Trigonometria
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.TXTadyacente = new System.Windows.Forms.TextBox();
            this.TXTopuesto = new System.Windows.Forms.TextBox();
            this.TXThipotenusa = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.BTNprocesar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TXTadyacente
            // 
            this.TXTadyacente.Location = new System.Drawing.Point(12, 222);
            this.TXTadyacente.Name = "TXTadyacente";
            this.TXTadyacente.Size = new System.Drawing.Size(100, 22);
            this.TXTadyacente.TabIndex = 0;
            // 
            // TXTopuesto
            // 
            this.TXTopuesto.Location = new System.Drawing.Point(12, 310);
            this.TXTopuesto.Name = "TXTopuesto";
            this.TXTopuesto.Size = new System.Drawing.Size(100, 22);
            this.TXTopuesto.TabIndex = 1;
            // 
            // TXThipotenusa
            // 
            this.TXThipotenusa.Location = new System.Drawing.Point(12, 393);
            this.TXThipotenusa.Name = "TXThipotenusa";
            this.TXThipotenusa.Size = new System.Drawing.Size(100, 22);
            this.TXThipotenusa.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 185);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Cateto adyacente:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 271);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Cateto opuesto:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 371);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Hipotenusa:";
            // 
            // BTNprocesar
            // 
            this.BTNprocesar.Location = new System.Drawing.Point(349, 393);
            this.BTNprocesar.Name = "BTNprocesar";
            this.BTNprocesar.Size = new System.Drawing.Size(178, 33);
            this.BTNprocesar.TabIndex = 6;
            this.BTNprocesar.Text = "Procesar";
            this.BTNprocesar.UseVisualStyleBackColor = true;
            this.BTNprocesar.Click += new System.EventHandler(this.BTNprocesar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTNprocesar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TXThipotenusa);
            this.Controls.Add(this.TXTopuesto);
            this.Controls.Add(this.TXTadyacente);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TXTadyacente;
        private System.Windows.Forms.TextBox TXTopuesto;
        private System.Windows.Forms.TextBox TXThipotenusa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BTNprocesar;
    }
}

