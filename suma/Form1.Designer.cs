namespace suma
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
            this.btnSumar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.texbNum1 = new System.Windows.Forms.TextBox();
            this.texbNumero2 = new System.Windows.Forms.TextBox();
            this.tnLimpiar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSumar
            // 
            this.btnSumar.Location = new System.Drawing.Point(64, 147);
            this.btnSumar.Name = "btnSumar";
            this.btnSumar.Size = new System.Drawing.Size(156, 23);
            this.btnSumar.TabIndex = 0;
            this.btnSumar.Text = "Sumar";
            this.btnSumar.UseVisualStyleBackColor = true;
            this.btnSumar.Click += new System.EventHandler(this.btnSumar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Numero 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Numero 2";
            // 
            // texbNum1
            // 
            this.texbNum1.Location = new System.Drawing.Point(120, 69);
            this.texbNum1.Name = "texbNum1";
            this.texbNum1.Size = new System.Drawing.Size(100, 20);
            this.texbNum1.TabIndex = 3;
            this.texbNum1.TextChanged += new System.EventHandler(this.texbNum1_TextChanged);
            // 
            // texbNumero2
            // 
            this.texbNumero2.Location = new System.Drawing.Point(120, 107);
            this.texbNumero2.Name = "texbNumero2";
            this.texbNumero2.Size = new System.Drawing.Size(100, 20);
            this.texbNumero2.TabIndex = 4;
            this.texbNumero2.TextChanged += new System.EventHandler(this.texbNumero2_TextChanged);
            // 
            // tnLimpiar
            // 
            this.tnLimpiar.Location = new System.Drawing.Point(64, 176);
            this.tnLimpiar.Name = "tnLimpiar";
            this.tnLimpiar.Size = new System.Drawing.Size(156, 23);
            this.tnLimpiar.TabIndex = 5;
            this.tnLimpiar.Text = "Limpiar";
            this.tnLimpiar.UseVisualStyleBackColor = true;
            this.tnLimpiar.Click += new System.EventHandler(this.tnLimpiar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(276, 300);
            this.Controls.Add(this.tnLimpiar);
            this.Controls.Add(this.texbNumero2);
            this.Controls.Add(this.texbNum1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSumar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSumar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox texbNum1;
        private System.Windows.Forms.TextBox texbNumero2;
        private System.Windows.Forms.Button tnLimpiar;
    }
}

