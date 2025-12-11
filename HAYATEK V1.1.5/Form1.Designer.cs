namespace HAYATEK_V1._1._5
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textname = new System.Windows.Forms.TextBox();
            this.textlastname = new System.Windows.Forms.TextBox();
            this.textuserR = new System.Windows.Forms.TextBox();
            this.texpass = new System.Windows.Forms.TextBox();
            this.textUser = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblsesion = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.textPass = new System.Windows.Forms.TextBox();
            this.lblreg = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "NOMBRE:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "APELLIDO:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(40, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 32);
            this.label3.TabIndex = 2;
            this.label3.Text = "REGISTRAR";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 214);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "USUARIO:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(527, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "USUARIO:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // textname
            // 
            this.textname.Location = new System.Drawing.Point(138, 86);
            this.textname.Name = "textname";
            this.textname.Size = new System.Drawing.Size(157, 22);
            this.textname.TabIndex = 5;
            // 
            // textlastname
            // 
            this.textlastname.Location = new System.Drawing.Point(138, 146);
            this.textlastname.Name = "textlastname";
            this.textlastname.Size = new System.Drawing.Size(157, 22);
            this.textlastname.TabIndex = 8;
            // 
            // textuserR
            // 
            this.textuserR.Location = new System.Drawing.Point(138, 208);
            this.textuserR.Name = "textuserR";
            this.textuserR.Size = new System.Drawing.Size(157, 22);
            this.textuserR.TabIndex = 9;
            // 
            // texpass
            // 
            this.texpass.Location = new System.Drawing.Point(639, 195);
            this.texpass.Name = "texpass";
            this.texpass.Size = new System.Drawing.Size(157, 22);
            this.texpass.TabIndex = 10;
            // 
            // textUser
            // 
            this.textUser.Location = new System.Drawing.Point(639, 130);
            this.textUser.Name = "textUser";
            this.textUser.Size = new System.Drawing.Size(157, 22);
            this.textUser.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(28, 280);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 16);
            this.label6.TabIndex = 12;
            this.label6.Text = "CONTRASEÑA:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(527, 198);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 16);
            this.label7.TabIndex = 13;
            this.label7.Text = "CONTRASEÑA:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(87, 357);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 37);
            this.button1.TabIndex = 14;
            this.button1.Text = "REGISTAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(603, 357);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(134, 37);
            this.button2.TabIndex = 15;
            this.button2.Text = "INICIAR";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // lblsesion
            // 
            this.lblsesion.AutoSize = true;
            this.lblsesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsesion.ForeColor = System.Drawing.Color.Red;
            this.lblsesion.Location = new System.Drawing.Point(526, 321);
            this.lblsesion.Name = "lblsesion";
            this.lblsesion.Size = new System.Drawing.Size(292, 20);
            this.lblsesion.TabIndex = 16;
            this.lblsesion.Text = "CREDENCIALES INCORRECTAS..!   ";
            this.lblsesion.Click += new System.EventHandler(this.lblsesion_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(524, 21);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(272, 32);
            this.label9.TabIndex = 17;
            this.label9.Text = "INICIO DE SESION";
            // 
            // textPass
            // 
            this.textPass.Location = new System.Drawing.Point(138, 274);
            this.textPass.Name = "textPass";
            this.textPass.Size = new System.Drawing.Size(157, 22);
            this.textPass.TabIndex = 18;
            // 
            // lblreg
            // 
            this.lblreg.AutoSize = true;
            this.lblreg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblreg.ForeColor = System.Drawing.Color.Blue;
            this.lblreg.Location = new System.Drawing.Point(42, 321);
            this.lblreg.Name = "lblreg";
            this.lblreg.Size = new System.Drawing.Size(212, 20);
            this.lblreg.TabIndex = 19;
            this.lblreg.Text = "USUARIO REGISTRADO..!";
            this.lblreg.Click += new System.EventHandler(this.label10_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 450);
            this.Controls.Add(this.lblreg);
            this.Controls.Add(this.textPass);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lblsesion);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textUser);
            this.Controls.Add(this.texpass);
            this.Controls.Add(this.textuserR);
            this.Controls.Add(this.textlastname);
            this.Controls.Add(this.textname);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "LOGIN";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textname;
        private System.Windows.Forms.TextBox textlastname;
        private System.Windows.Forms.TextBox textuserR;
        private System.Windows.Forms.TextBox texpass;
        private System.Windows.Forms.TextBox textUser;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblsesion;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textPass;
        private System.Windows.Forms.Label lblreg;
    }
}

