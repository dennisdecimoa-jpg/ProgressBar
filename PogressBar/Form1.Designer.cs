namespace PogressBar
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
            components = new System.ComponentModel.Container();
            progressBar1 = new ProgressBar();
            label1 = new Label();
            btniniciar = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            btndetener = new Button();
            txttimer = new TextBox();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(25, 199);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(487, 32);
            progressBar1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(78, 97);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 1;
            label1.Text = "Contador";
            // 
            // btniniciar
            // 
            btniniciar.Location = new Point(103, 140);
            btniniciar.Name = "btniniciar";
            btniniciar.Size = new Size(75, 32);
            btniniciar.TabIndex = 2;
            btniniciar.Text = "Iniciar";
            btniniciar.UseVisualStyleBackColor = true;
            btniniciar.Click += btniniciar_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // btndetener
            // 
            btndetener.Location = new Point(194, 140);
            btndetener.Name = "btndetener";
            btndetener.Size = new Size(75, 32);
            btndetener.TabIndex = 3;
            btndetener.Text = "Detener";
            btndetener.UseVisualStyleBackColor = true;
            btndetener.Click += btndetener_Click;
            // 
            // txttimer
            // 
            txttimer.Location = new Point(141, 94);
            txttimer.Name = "txttimer";
            txttimer.ReadOnly = true;
            txttimer.Size = new Size(100, 23);
            txttimer.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 322);
            Controls.Add(txttimer);
            Controls.Add(btndetener);
            Controls.Add(btniniciar);
            Controls.Add(label1);
            Controls.Add(progressBar1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private Label label1;
        private Button btniniciar;
        private System.Windows.Forms.Timer timer1;
        private Button btndetener;
        private TextBox txttimer;
    }
}
