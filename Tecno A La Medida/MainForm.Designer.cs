namespace Tecno_A_La_Medida
{
    partial class MainForm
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
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnEquipos = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Cotizacion = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnHistorial = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnServicio = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnClientes
            // 
            this.btnClientes.Location = new System.Drawing.Point(65, 246);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(105, 53);
            this.btnClientes.TabIndex = 0;
            this.btnClientes.Text = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = true;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnEquipos
            // 
            this.btnEquipos.Location = new System.Drawing.Point(323, 246);
            this.btnEquipos.Name = "btnEquipos";
            this.btnEquipos.Size = new System.Drawing.Size(105, 53);
            this.btnEquipos.TabIndex = 1;
            this.btnEquipos.Text = "Equipos";
            this.btnEquipos.UseVisualStyleBackColor = true;
            this.btnEquipos.Click += new System.EventHandler(this.btnEquipos_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 322);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(181, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ver, Editar y Eliminar Clientes";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(279, 322);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(183, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ver, Editar y Eliminar Equipos";
            // 
            // btn_Cotizacion
            // 
            this.btn_Cotizacion.Location = new System.Drawing.Point(615, 250);
            this.btn_Cotizacion.Name = "btn_Cotizacion";
            this.btn_Cotizacion.Size = new System.Drawing.Size(105, 53);
            this.btn_Cotizacion.TabIndex = 5;
            this.btn_Cotizacion.Text = "Cotizaciones";
            this.btn_Cotizacion.UseVisualStyleBackColor = true;
            this.btn_Cotizacion.Click += new System.EventHandler(this.btn_Cotizacion_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(566, 322);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Ver, Editar y Eliminar Cotizaciones";
            // 
            // btnHistorial
            // 
            this.btnHistorial.Location = new System.Drawing.Point(831, 250);
            this.btnHistorial.Name = "btnHistorial";
            this.btnHistorial.Size = new System.Drawing.Size(150, 61);
            this.btnHistorial.TabIndex = 7;
            this.btnHistorial.Text = "Historial de Cotizaciones";
            this.btnHistorial.UseVisualStyleBackColor = true;
            this.btnHistorial.Click += new System.EventHandler(this.btnHistorial_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(812, 322);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Ver el historial de cotizaciones";
            // 
            // btnServicio
            // 
            this.btnServicio.Location = new System.Drawing.Point(1168, 258);
            this.btnServicio.Name = "btnServicio";
            this.btnServicio.Size = new System.Drawing.Size(105, 53);
            this.btnServicio.TabIndex = 9;
            this.btnServicio.Text = "Servicios";
            this.btnServicio.UseVisualStyleBackColor = true;
            this.btnServicio.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1063, 322);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(290, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Ver, Editar y Eliminar los servicios y sus precios";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1395, 485);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnServicio);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnHistorial);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_Cotizacion);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnEquipos);
            this.Controls.Add(this.btnClientes);
            this.Name = "MainForm";
            this.Text = "Benvenido, seleccione alguno de los modulos disponibles.";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnEquipos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Cotizacion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnHistorial;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnServicio;
        private System.Windows.Forms.Label label5;
    }
}

