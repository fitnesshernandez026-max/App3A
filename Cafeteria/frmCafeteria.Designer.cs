namespace App3A.Cafeteria
{
    public partial class frmCafeteria
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.lblExtra = new System.Windows.Forms.Label();
            this.cmbTamano = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rdbFrio = new System.Windows.Forms.RadioButton();
            this.rdbCaliente = new System.Windows.Forms.RadioButton();
            this.gbRegistradas = new System.Windows.Forms.GroupBox();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lsbBebidas = new System.Windows.Forms.ListBox();
            this.panelAlcoholica = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.gbDatosBebida = new System.Windows.Forms.GroupBox();
            this.lblporcentajealcohol = new System.Windows.Forms.Label();
            this.cmbTipoAlcohol = new System.Windows.Forms.ComboBox();
            this.txtporcentajeAlcohol = new System.Windows.Forms.TextBox();
            this.lbltipoalcohol = new System.Windows.Forms.Label();
            this.rdbAlcoholicas = new System.Windows.Forms.RadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.txtTemperatura = new System.Windows.Forms.TextBox();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.cmboTamano = new System.Windows.Forms.ComboBox();
            this.lblTamaño = new System.Windows.Forms.Label();
            this.textPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.textNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.rdbFrias = new System.Windows.Forms.RadioButton();
            this.rdbCalientes = new System.Windows.Forms.RadioButton();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.gbRegistradas.SuspendLayout();
            this.panelAlcoholica.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.gbDatosBebida.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Controls.Add(this.btnAgregar);
            this.groupBox1.Controls.Add(this.txtExtra);
            this.groupBox1.Controls.Add(this.lblExtra);
            this.groupBox1.Controls.Add(this.cmbTamano);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtPrecio);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtNombre);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.rdbFrio);
            this.groupBox1.Controls.Add(this.rdbCaliente);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(597, 635);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "REGISTRO DE BEBIDAS";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton1.Location = new System.Drawing.Point(368, 55);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(201, 24);
            this.radioButton1.TabIndex = 11;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Bebidas Alcoholicas";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(179, 486);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(131, 59);
            this.btnAgregar.TabIndex = 10;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // txtExtra
            // 
            this.txtExtra.Location = new System.Drawing.Point(15, 408);
            this.txtExtra.Name = "txtExtra";
            this.txtExtra.Size = new System.Drawing.Size(360, 34);
            this.txtExtra.TabIndex = 9;
            // 
            // lblExtra
            // 
            this.lblExtra.AutoSize = true;
            this.lblExtra.Location = new System.Drawing.Point(10, 376);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(163, 29);
            this.lblExtra.TabIndex = 8;
            this.lblExtra.Text = "Temperatura";
            // 
            // cmbTamano
            // 
            this.cmbTamano.FormattingEnabled = true;
            this.cmbTamano.Items.AddRange(new object[] {
            "Chico",
            "Mediano",
            "Grande"});
            this.cmbTamano.Location = new System.Drawing.Point(11, 324);
            this.cmbTamano.Name = "cmbTamano";
            this.cmbTamano.Size = new System.Drawing.Size(360, 37);
            this.cmbTamano.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 281);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 29);
            this.label3.TabIndex = 6;
            this.label3.Text = "Tamaño";
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(11, 234);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(360, 34);
            this.txtPrecio.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 202);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 29);
            this.label2.TabIndex = 4;
            this.label2.Text = "Precio";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(11, 146);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(360, 34);
            this.txtNombre.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 104);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nombre";
            // 
            // rdbFrio
            // 
            this.rdbFrio.AutoSize = true;
            this.rdbFrio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbFrio.Location = new System.Drawing.Point(195, 55);
            this.rdbFrio.Name = "rdbFrio";
            this.rdbFrio.Size = new System.Drawing.Size(147, 24);
            this.rdbFrio.TabIndex = 1;
            this.rdbFrio.TabStop = true;
            this.rdbFrio.Text = "Bebidas Frias";
            this.rdbFrio.UseVisualStyleBackColor = true;
            this.rdbFrio.CheckedChanged += new System.EventHandler(this.rdbFrio_CheckedChanged);
            // 
            // rdbCaliente
            // 
            this.rdbCaliente.AutoSize = true;
            this.rdbCaliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCaliente.Location = new System.Drawing.Point(6, 55);
            this.rdbCaliente.Name = "rdbCaliente";
            this.rdbCaliente.Size = new System.Drawing.Size(183, 24);
            this.rdbCaliente.TabIndex = 0;
            this.rdbCaliente.TabStop = true;
            this.rdbCaliente.Text = "Bebidas Calientes";
            this.rdbCaliente.UseVisualStyleBackColor = true;
            this.rdbCaliente.CheckedChanged += new System.EventHandler(this.rdbCaliente_CheckedChanged);
            // 
            // gbRegistradas
            // 
            this.gbRegistradas.Controls.Add(this.lblContador);
            this.gbRegistradas.Controls.Add(this.lblDescripcion);
            this.gbRegistradas.Controls.Add(this.lsbBebidas);
            this.gbRegistradas.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbRegistradas.Location = new System.Drawing.Point(615, 12);
            this.gbRegistradas.Name = "gbRegistradas";
            this.gbRegistradas.Size = new System.Drawing.Size(450, 608);
            this.gbRegistradas.TabIndex = 1;
            this.gbRegistradas.TabStop = false;
            this.gbRegistradas.Text = "Bebidas Registradas";
            this.gbRegistradas.Enter += new System.EventHandler(this.gbRegistradas_Enter);
            // 
            // lblContador
            // 
            this.lblContador.AutoSize = true;
            this.lblContador.Location = new System.Drawing.Point(6, 501);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(277, 29);
            this.lblContador.TabIndex = 2;
            this.lblContador.Text = "0 Bebidas Registradas";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(6, 413);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(166, 29);
            this.lblDescripcion.TabIndex = 1;
            this.lblDescripcion.Text = "Descripcion: ";
            // 
            // lsbBebidas
            // 
            this.lsbBebidas.FormattingEnabled = true;
            this.lsbBebidas.ItemHeight = 29;
            this.lsbBebidas.Location = new System.Drawing.Point(6, 59);
            this.lsbBebidas.Name = "lsbBebidas";
            this.lsbBebidas.Size = new System.Drawing.Size(438, 323);
            this.lsbBebidas.TabIndex = 0;
            this.lsbBebidas.Visible = false;
            this.lsbBebidas.SelectedIndexChanged += new System.EventHandler(this.lsbBebidas_SelectedIndexChanged);
            // 
            // panelAlcoholica
            // 
            this.panelAlcoholica.BackColor = System.Drawing.Color.OldLace;
            this.panelAlcoholica.Controls.Add(this.groupBox3);
            this.panelAlcoholica.Location = new System.Drawing.Point(6, 12);
            this.panelAlcoholica.Name = "panelAlcoholica";
            this.panelAlcoholica.Size = new System.Drawing.Size(603, 819);
            this.panelAlcoholica.TabIndex = 2;
            this.panelAlcoholica.Visible = false;
            this.panelAlcoholica.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.gbDatosBebida);
            this.groupBox3.Controls.Add(this.rdbAlcoholicas);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.txtTemperatura);
            this.groupBox3.Controls.Add(this.lblTemperatura);
            this.groupBox3.Controls.Add(this.cmboTamano);
            this.groupBox3.Controls.Add(this.lblTamaño);
            this.groupBox3.Controls.Add(this.textPrecio);
            this.groupBox3.Controls.Add(this.lblPrecio);
            this.groupBox3.Controls.Add(this.textNombre);
            this.groupBox3.Controls.Add(this.lblNombre);
            this.groupBox3.Controls.Add(this.rdbFrias);
            this.groupBox3.Controls.Add(this.rdbCalientes);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(168, 45);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(603, 819);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "REGISTRO DE BEBIDAS";
            this.groupBox3.Visible = false;
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // gbDatosBebida
            // 
            this.gbDatosBebida.Controls.Add(this.button2);
            this.gbDatosBebida.Controls.Add(this.lblporcentajealcohol);
            this.gbDatosBebida.Controls.Add(this.cmbTipoAlcohol);
            this.gbDatosBebida.Controls.Add(this.txtporcentajeAlcohol);
            this.gbDatosBebida.Controls.Add(this.lbltipoalcohol);
            this.gbDatosBebida.Location = new System.Drawing.Point(11, 477);
            this.gbDatosBebida.Name = "gbDatosBebida";
            this.gbDatosBebida.Size = new System.Drawing.Size(586, 242);
            this.gbDatosBebida.TabIndex = 18;
            this.gbDatosBebida.TabStop = false;
            this.gbDatosBebida.Text = "DATOS DE LA BEBIDA";
            this.gbDatosBebida.Enter += new System.EventHandler(this.gbDatosBebida_Enter);
            // 
            // lblporcentajealcohol
            // 
            this.lblporcentajealcohol.AutoSize = true;
            this.lblporcentajealcohol.Location = new System.Drawing.Point(19, 39);
            this.lblporcentajealcohol.Name = "lblporcentajealcohol";
            this.lblporcentajealcohol.Size = new System.Drawing.Size(130, 29);
            this.lblporcentajealcohol.TabIndex = 12;
            this.lblporcentajealcohol.Text = "% Alcohol";
            // 
            // cmbTipoAlcohol
            // 
            this.cmbTipoAlcohol.FormattingEnabled = true;
            this.cmbTipoAlcohol.Items.AddRange(new object[] {
            "Chico",
            "Mediano",
            "Grande"});
            this.cmbTipoAlcohol.Location = new System.Drawing.Point(24, 168);
            this.cmbTipoAlcohol.Name = "cmbTipoAlcohol";
            this.cmbTipoAlcohol.Size = new System.Drawing.Size(360, 37);
            this.cmbTipoAlcohol.TabIndex = 17;
            this.cmbTipoAlcohol.Visible = false;
            // 
            // txtporcentajeAlcohol
            // 
            this.txtporcentajeAlcohol.Location = new System.Drawing.Point(24, 78);
            this.txtporcentajeAlcohol.Name = "txtporcentajeAlcohol";
            this.txtporcentajeAlcohol.Size = new System.Drawing.Size(360, 34);
            this.txtporcentajeAlcohol.TabIndex = 13;
            // 
            // lbltipoalcohol
            // 
            this.lbltipoalcohol.AutoSize = true;
            this.lbltipoalcohol.Location = new System.Drawing.Point(19, 130);
            this.lbltipoalcohol.Name = "lbltipoalcohol";
            this.lbltipoalcohol.Size = new System.Drawing.Size(198, 29);
            this.lbltipoalcohol.TabIndex = 16;
            this.lbltipoalcohol.Text = "Tipo de Alcohol";
            this.lbltipoalcohol.Visible = false;
            // 
            // rdbAlcoholicas
            // 
            this.rdbAlcoholicas.AutoSize = true;
            this.rdbAlcoholicas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbAlcoholicas.Location = new System.Drawing.Point(358, 55);
            this.rdbAlcoholicas.Name = "rdbAlcoholicas";
            this.rdbAlcoholicas.Size = new System.Drawing.Size(201, 24);
            this.rdbAlcoholicas.TabIndex = 11;
            this.rdbAlcoholicas.TabStop = true;
            this.rdbAlcoholicas.Text = "Bebidas Alcoholicas";
            this.rdbAlcoholicas.UseVisualStyleBackColor = true;
            this.rdbAlcoholicas.CheckedChanged += new System.EventHandler(this.rdbBebidaAlcoholica_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(240, 748);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(131, 59);
            this.button1.TabIndex = 10;
            this.button1.Text = "Agregar";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // txtTemperatura
            // 
            this.txtTemperatura.Location = new System.Drawing.Point(15, 408);
            this.txtTemperatura.Name = "txtTemperatura";
            this.txtTemperatura.Size = new System.Drawing.Size(360, 34);
            this.txtTemperatura.TabIndex = 9;
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Location = new System.Drawing.Point(10, 376);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(163, 29);
            this.lblTemperatura.TabIndex = 8;
            this.lblTemperatura.Text = "Temperatura";
            // 
            // cmboTamano
            // 
            this.cmboTamano.FormattingEnabled = true;
            this.cmboTamano.Items.AddRange(new object[] {
            "Chico",
            "Mediano",
            "Grande"});
            this.cmboTamano.Location = new System.Drawing.Point(11, 324);
            this.cmboTamano.Name = "cmboTamano";
            this.cmboTamano.Size = new System.Drawing.Size(360, 37);
            this.cmboTamano.TabIndex = 7;
            // 
            // lblTamaño
            // 
            this.lblTamaño.AutoSize = true;
            this.lblTamaño.Location = new System.Drawing.Point(6, 281);
            this.lblTamaño.Name = "lblTamaño";
            this.lblTamaño.Size = new System.Drawing.Size(108, 29);
            this.lblTamaño.TabIndex = 6;
            this.lblTamaño.Text = "Tamaño";
            // 
            // textPrecio
            // 
            this.textPrecio.Location = new System.Drawing.Point(11, 234);
            this.textPrecio.Name = "textPrecio";
            this.textPrecio.Size = new System.Drawing.Size(360, 34);
            this.textPrecio.TabIndex = 5;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(6, 202);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(89, 29);
            this.lblPrecio.TabIndex = 4;
            this.lblPrecio.Text = "Precio";
            // 
            // textNombre
            // 
            this.textNombre.Location = new System.Drawing.Point(11, 146);
            this.textNombre.Name = "textNombre";
            this.textNombre.Size = new System.Drawing.Size(360, 34);
            this.textNombre.TabIndex = 3;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(6, 104);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(107, 29);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "Nombre";
            // 
            // rdbFrias
            // 
            this.rdbFrias.AutoSize = true;
            this.rdbFrias.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbFrias.Location = new System.Drawing.Point(195, 55);
            this.rdbFrias.Name = "rdbFrias";
            this.rdbFrias.Size = new System.Drawing.Size(147, 24);
            this.rdbFrias.TabIndex = 1;
            this.rdbFrias.TabStop = true;
            this.rdbFrias.Text = "Bebidas Frias";
            this.rdbFrias.UseVisualStyleBackColor = true;
            this.rdbFrias.Visible = false;
            // 
            // rdbCalientes
            // 
            this.rdbCalientes.AutoSize = true;
            this.rdbCalientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbCalientes.Location = new System.Drawing.Point(6, 55);
            this.rdbCalientes.Name = "rdbCalientes";
            this.rdbCalientes.Size = new System.Drawing.Size(183, 24);
            this.rdbCalientes.TabIndex = 0;
            this.rdbCalientes.TabStop = true;
            this.rdbCalientes.Text = "Bebidas Calientes";
            this.rdbCalientes.UseVisualStyleBackColor = true;
            this.rdbCalientes.Visible = false;
            this.rdbCalientes.CheckedChanged += new System.EventHandler(this.rdbCalientes_CheckedChanged);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(441, 11);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(181, 40);
            this.button2.TabIndex = 3;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // frmCafeteria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(1226, 831);
            this.Controls.Add(this.panelAlcoholica);
            this.Controls.Add(this.gbRegistradas);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "frmCafeteria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCafeteria";
            this.Load += new System.EventHandler(this.frmCafeteria_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbRegistradas.ResumeLayout(false);
            this.gbRegistradas.PerformLayout();
            this.panelAlcoholica.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.gbDatosBebida.ResumeLayout(false);
            this.gbDatosBebida.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbCaliente;
        private System.Windows.Forms.RadioButton rdbFrio;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTamano;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.GroupBox gbRegistradas;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.ListBox lsbBebidas;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Panel panelAlcoholica;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtporcentajeAlcohol;
        private System.Windows.Forms.Label lblporcentajealcohol;
        private System.Windows.Forms.RadioButton rdbAlcoholicas;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtTemperatura;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.ComboBox cmboTamano;
        private System.Windows.Forms.Label lblTamaño;
        private System.Windows.Forms.TextBox textPrecio;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox textNombre;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.RadioButton rdbFrias;
        private System.Windows.Forms.RadioButton rdbCalientes;
        private System.Windows.Forms.Label lbltipoalcohol;
        private System.Windows.Forms.ComboBox cmbTipoAlcohol;
        private System.Windows.Forms.GroupBox gbDatosBebida;
        private System.Windows.Forms.Button button2;
    }
}