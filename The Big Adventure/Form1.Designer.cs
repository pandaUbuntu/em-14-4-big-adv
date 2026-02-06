namespace The_Big_Adventure
{
    partial class Form1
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
            this.Event = new System.Windows.Forms.Label();
            this.Next = new System.Windows.Forms.Button();
            this.Status = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Event
            // 
            this.Event.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(47)))), ((int)(((byte)(46)))));
            this.Event.Location = new System.Drawing.Point(12, 9);
            this.Event.Name = "Event";
            this.Event.Size = new System.Drawing.Size(1207, 321);
            this.Event.TabIndex = 0;
            this.Event.Text = "Подія";
            this.Event.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Next
            // 
            this.Next.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(39)))));
            this.Next.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Next.Font = new System.Drawing.Font("v_CCMeanwhileDoubled", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Next.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(29)))));
            this.Next.Location = new System.Drawing.Point(925, 467);
            this.Next.Name = "Next";
            this.Next.Size = new System.Drawing.Size(294, 89);
            this.Next.TabIndex = 1;
            this.Next.Text = "ДАЛІ";
            this.Next.UseVisualStyleBackColor = false;
            // 
            // Status
            // 
            this.Status.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(47)))), ((int)(((byte)(46)))));
            this.Status.Location = new System.Drawing.Point(12, 345);
            this.Status.Name = "Status";
            this.Status.Size = new System.Drawing.Size(443, 211);
            this.Status.TabIndex = 2;
            this.Status.Text = "Характеристики";
            this.Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(29)))));
            this.ClientSize = new System.Drawing.Size(1231, 568);
            this.Controls.Add(this.Status);
            this.Controls.Add(this.Next);
            this.Controls.Add(this.Event);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Form1";
            this.Text = "The Big Adventure";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label Event;
        private System.Windows.Forms.Button Next;
        private System.Windows.Forms.Label Status;
    }
}

