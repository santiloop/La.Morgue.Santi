namespace Santiproyecto
{
    partial class frmmorgue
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
            botonbuscar = new Button();
            botonborrar = new Button();
            this.botondatos = new Button();
            label1 = new Label();
            this.textnombre = new TextBox();
            label2 = new Label();
            this.textfechas = new TextBox();
            textBox3 = new TextBox();
            textmuerte = new Label();
            label4 = new Label();
            this.textid = new TextBox();
            DGV = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DGV).BeginInit();
            SuspendLayout();
            // 
            // botonbuscar
            // 
            botonbuscar.Location = new Point(613, 12);
            botonbuscar.Name = "botonbuscar";
            botonbuscar.Size = new Size(175, 51);
            botonbuscar.TabIndex = 1;
            botonbuscar.Text = "buscar";
            botonbuscar.UseVisualStyleBackColor = true;
            // 
            // botonborrar
            // 
            botonborrar.Location = new Point(613, 69);
            botonborrar.Name = "botonborrar";
            botonborrar.Size = new Size(175, 51);
            botonborrar.TabIndex = 2;
            botonborrar.Text = "cremar";
            botonborrar.UseVisualStyleBackColor = true;
            // 
            // botondatos
            // 
            this.botondatos.Location = new Point(432, 12);
            this.botondatos.Name = "botondatos";
            this.botondatos.Size = new Size(175, 51);
            this.botondatos.TabIndex = 3;
            this.botondatos.Text = "cargar datos";
            this.botondatos.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(163, 12);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 4;
            label1.Text = "nombre completo";
            // 
            // textnombre
            // 
            this.textnombre.Location = new Point(12, 40);
            this.textnombre.Name = "textnombre";
            this.textnombre.Size = new Size(365, 23);
            this.textnombre.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 69);
            label2.Name = "label2";
            label2.Size = new Size(115, 15);
            label2.TabIndex = 6;
            label2.Text = "fecha de nacimiento\r\n";
            // 
            // textfechas
            // 
            this.textfechas.Location = new Point(12, 87);
            this.textfechas.Name = "textfechas";
            this.textfechas.Size = new Size(118, 23);
            this.textfechas.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(550, 320);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(238, 118);
            textBox3.TabIndex = 8;
            // 
            // textmuerte
            // 
            textmuerte.AutoSize = true;
            textmuerte.Location = new Point(613, 302);
            textmuerte.Name = "textmuerte";
            textmuerte.Size = new Size(94, 15);
            textmuerte.TabIndex = 9;
            textmuerte.Text = "causa de muerte";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(266, 69);
            label4.Name = "label4";
            label4.Size = new Size(17, 15);
            label4.TabIndex = 10;
            label4.Text = "id";
            // 
            // textid
            // 
            this.textid.Location = new Point(222, 85);
            this.textid.Name = "textid";
            this.textid.Size = new Size(138, 23);
            this.textid.TabIndex = 11;
            // 
            // DGV
            // 
            DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV.Location = new Point(3, 143);
            DGV.Name = "DGV";
            DGV.Size = new Size(478, 303);
            DGV.TabIndex = 12;
            // 
            // frmmorgue
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DGV);
            Controls.Add(this.textid);
            Controls.Add(label4);
            Controls.Add(textmuerte);
            Controls.Add(textBox3);
            Controls.Add(this.textfechas);
            Controls.Add(label2);
            Controls.Add(this.textnombre);
            Controls.Add(label1);
            Controls.Add(this.botondatos);
            Controls.Add(botonborrar);
            Controls.Add(botonbuscar);
            Name = "frmmorgue";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)DGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listView1;
        private Button botonbuscar;
        private Button botonborrar;
        private Button button3;
        private Label label1;
        private TextBox textBox1;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox4;
        private Label label4;
        private Label textmuerte;
        private DataGridView DGV;
    }
}
