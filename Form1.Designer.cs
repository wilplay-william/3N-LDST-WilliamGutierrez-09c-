namespace _3N_LDST_WilliamGutierrez_09c_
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
            this.lbLimite = new System.Windows.Forms.Label();
            this.lbTemperatura = new System.Windows.Forms.Label();
            this.lbTemp = new System.Windows.Forms.Label();
            this.lbConexion = new System.Windows.Forms.Label();
            this.tbLimite = new System.Windows.Forms.TextBox();
            this.BtnDesconectar = new System.Windows.Forms.Button();
            this.BtnConectar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbLimite
            // 
            this.lbLimite.AutoSize = true;
            this.lbLimite.Location = new System.Drawing.Point(89, 77);
            this.lbLimite.Name = "lbLimite";
            this.lbLimite.Size = new System.Drawing.Size(158, 20);
            this.lbLimite.TabIndex = 0;
            this.lbLimite.Text = "limite deTemperatura";
            // 
            // lbTemperatura
            // 
            this.lbTemperatura.AutoSize = true;
            this.lbTemperatura.Location = new System.Drawing.Point(532, 77);
            this.lbTemperatura.Name = "lbTemperatura";
            this.lbTemperatura.Size = new System.Drawing.Size(100, 20);
            this.lbTemperatura.TabIndex = 1;
            this.lbTemperatura.Text = "Temperatura";
            // 
            // lbTemp
            // 
            this.lbTemp.AutoSize = true;
            this.lbTemp.BackColor = System.Drawing.Color.AliceBlue;
            this.lbTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTemp.ForeColor = System.Drawing.Color.Blue;
            this.lbTemp.Location = new System.Drawing.Point(506, 164);
            this.lbTemp.Name = "lbTemp";
            this.lbTemp.Size = new System.Drawing.Size(138, 82);
            this.lbTemp.TabIndex = 2;
            this.lbTemp.Text = "0.0";
            // 
            // lbConexion
            // 
            this.lbConexion.AutoSize = true;
            this.lbConexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbConexion.ForeColor = System.Drawing.Color.Blue;
            this.lbConexion.Location = new System.Drawing.Point(53, 202);
            this.lbConexion.Name = "lbConexion";
            this.lbConexion.Size = new System.Drawing.Size(194, 37);
            this.lbConexion.TabIndex = 3;
            this.lbConexion.Text = "sin conexion";
            // 
            // tbLimite
            // 
            this.tbLimite.Location = new System.Drawing.Point(60, 127);
            this.tbLimite.Name = "tbLimite";
            this.tbLimite.Size = new System.Drawing.Size(247, 26);
            this.tbLimite.TabIndex = 4;
            // 
            // BtnDesconectar
            // 
            this.BtnDesconectar.ForeColor = System.Drawing.Color.OrangeRed;
            this.BtnDesconectar.Location = new System.Drawing.Point(482, 283);
            this.BtnDesconectar.Name = "BtnDesconectar";
            this.BtnDesconectar.Size = new System.Drawing.Size(172, 77);
            this.BtnDesconectar.TabIndex = 5;
            this.BtnDesconectar.Text = "Desconetar";
            this.BtnDesconectar.UseVisualStyleBackColor = true;
            this.BtnDesconectar.Click += new System.EventHandler(this.BtnDesconectar_Click);
            // 
            // BtnConectar
            // 
            this.BtnConectar.BackColor = System.Drawing.Color.White;
            this.BtnConectar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.BtnConectar.Location = new System.Drawing.Point(60, 269);
            this.BtnConectar.Name = "BtnConectar";
            this.BtnConectar.Size = new System.Drawing.Size(172, 82);
            this.BtnConectar.TabIndex = 6;
            this.BtnConectar.Text = "Conectar";
            this.BtnConectar.UseVisualStyleBackColor = false;
            this.BtnConectar.Click += new System.EventHandler(this.BtnConectar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnConectar);
            this.Controls.Add(this.BtnDesconectar);
            this.Controls.Add(this.tbLimite);
            this.Controls.Add(this.lbConexion);
            this.Controls.Add(this.lbTemp);
            this.Controls.Add(this.lbTemperatura);
            this.Controls.Add(this.lbLimite);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbLimite;
        private System.Windows.Forms.Label lbTemperatura;
        private System.Windows.Forms.Label lbTemp;
        private System.Windows.Forms.Label lbConexion;
        private System.Windows.Forms.TextBox tbLimite;
        private System.Windows.Forms.Button BtnDesconectar;
        private System.Windows.Forms.Button BtnConectar;
    }
}

