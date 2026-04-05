namespace CountriesMiniProject
{
    partial class AddCountry
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCountryName = new System.Windows.Forms.TextBox();
            this.txtCountryCode = new System.Windows.Forms.TextBox();
            this.txtPhoneCode = new System.Windows.Forms.TextBox();
            this.lblNameHolder = new System.Windows.Forms.Label();
            this.lblCodeHolder = new System.Windows.Forms.Label();
            this.lblPhoneHolder = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // ── panel1 (top header bar) ───────────────────────────
            this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(760, 90);
            this.panel1.Controls.Add(this.lblMode);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblID);

            // ── lblMode ───────────────────────────────────────────
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblMode.ForeColor = System.Drawing.Color.White;
            this.lblMode.Location = new System.Drawing.Point(30, 24);
            this.lblMode.Name = "lblMode";
            this.lblMode.Text = "Add New Country";

            // ── label4 (ID prefix) ────────────────────────────────
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(160, 160, 200);
            this.label4.Location = new System.Drawing.Point(600, 32);
            this.label4.Name = "label4";
            this.label4.Text = "ID:";

            // ── lblID ─────────────────────────────────────────────
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblID.ForeColor = System.Drawing.Color.White;
            this.lblID.Location = new System.Drawing.Point(630, 32);
            this.lblID.Name = "lblID";
            this.lblID.Text = "--";

            // ── panel2 (white content area) ───────────────────────
            this.panel2.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.panel2.Location = new System.Drawing.Point(0, 90);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(760, 430);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.txtCountryName);
            this.panel2.Controls.Add(this.txtCountryCode);
            this.panel2.Controls.Add(this.txtPhoneCode);
            this.panel2.Controls.Add(this.lblNameHolder);
            this.panel2.Controls.Add(this.lblCodeHolder);
            this.panel2.Controls.Add(this.lblPhoneHolder);
            this.panel2.Controls.Add(this.btnEdit);
            this.panel2.Controls.Add(this.button1);

            // ── label1 (Country Name field label) ────────────────
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(80, 80, 110);
            this.label1.Location = new System.Drawing.Point(50, 40);
            this.label1.Name = "label1";
            this.label1.Text = "Country Name  *";

            // ── txtCountryName ────────────────────────────────────
            this.txtCountryName.BackColor = System.Drawing.Color.White;
            this.txtCountryName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCountryName.Font = new System.Drawing.Font("Tahoma", 13F);
            this.txtCountryName.ForeColor = System.Drawing.Color.FromArgb(30, 30, 50);
            this.txtCountryName.Location = new System.Drawing.Point(50, 70);
            this.txtCountryName.Name = "txtCountryName";
            this.txtCountryName.Size = new System.Drawing.Size(660, 38);
            this.txtCountryName.TabIndex = 0;
            this.txtCountryName.TextChanged += new System.EventHandler(this.txtPlaceHolder_TextChanged);

            // ── lblNameHolder ─────────────────────────────────────
            this.lblNameHolder.AutoSize = true;
            this.lblNameHolder.BackColor = System.Drawing.Color.White;
            this.lblNameHolder.Enabled = false;
            this.lblNameHolder.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblNameHolder.ForeColor = System.Drawing.Color.FromArgb(180, 180, 200);
            this.lblNameHolder.Location = new System.Drawing.Point(58, 77);
            this.lblNameHolder.Name = "lblNameHolder";
            this.lblNameHolder.Text = "e.g. Jordan";

            // ── label2 (Country Code field label) ─────────────────
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(80, 80, 110);
            this.label2.Location = new System.Drawing.Point(50, 150);
            this.label2.Name = "label2";
            this.label2.Text = "Country Code  *";

            // ── txtCountryCode ────────────────────────────────────
            this.txtCountryCode.BackColor = System.Drawing.Color.White;
            this.txtCountryCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCountryCode.Font = new System.Drawing.Font("Tahoma", 13F);
            this.txtCountryCode.ForeColor = System.Drawing.Color.FromArgb(30, 30, 50);
            this.txtCountryCode.Location = new System.Drawing.Point(50, 180);
            this.txtCountryCode.Name = "txtCountryCode";
            this.txtCountryCode.Size = new System.Drawing.Size(300, 38);
            this.txtCountryCode.TabIndex = 1;
            this.txtCountryCode.TextChanged += new System.EventHandler(this.txtPlaceHolder_TextChanged);

            // ── lblCodeHolder ─────────────────────────────────────
            this.lblCodeHolder.AutoSize = true;
            this.lblCodeHolder.BackColor = System.Drawing.Color.White;
            this.lblCodeHolder.Enabled = false;
            this.lblCodeHolder.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblCodeHolder.ForeColor = System.Drawing.Color.FromArgb(180, 180, 200);
            this.lblCodeHolder.Location = new System.Drawing.Point(58, 187);
            this.lblCodeHolder.Name = "lblCodeHolder";
            this.lblCodeHolder.Text = "e.g. JO";

            // ── label3 (Phone Code field label) ───────────────────
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(80, 80, 110);
            this.label3.Location = new System.Drawing.Point(410, 150);
            this.label3.Name = "label3";
            this.label3.Text = "Phone Code  (optional)";

            // ── txtPhoneCode ──────────────────────────────────────
            this.txtPhoneCode.BackColor = System.Drawing.Color.White;
            this.txtPhoneCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhoneCode.Font = new System.Drawing.Font("Tahoma", 13F);
            this.txtPhoneCode.ForeColor = System.Drawing.Color.FromArgb(30, 30, 50);
            this.txtPhoneCode.Location = new System.Drawing.Point(410, 180);
            this.txtPhoneCode.Name = "txtPhoneCode";
            this.txtPhoneCode.Size = new System.Drawing.Size(300, 38);
            this.txtPhoneCode.TabIndex = 2;
            this.txtPhoneCode.TextChanged += new System.EventHandler(this.txtPlaceHolder_TextChanged);

            // ── lblPhoneHolder ────────────────────────────────────
            this.lblPhoneHolder.AutoSize = true;
            this.lblPhoneHolder.BackColor = System.Drawing.Color.White;
            this.lblPhoneHolder.Enabled = false;
            this.lblPhoneHolder.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lblPhoneHolder.ForeColor = System.Drawing.Color.FromArgb(180, 180, 200);
            this.lblPhoneHolder.Location = new System.Drawing.Point(418, 187);
            this.lblPhoneHolder.Name = "lblPhoneHolder";
            this.lblPhoneHolder.Text = "e.g. +962";

            // ── btnEdit (Save) ────────────────────────────────────
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(50, 310);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(460, 50);
            this.btnEdit.TabIndex = 3;
            this.btnEdit.Text = "Save";
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // ── button1 (Close) ───────────────────────────────────
            this.button1.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(530, 310);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(180, 50);
            this.button1.TabIndex = 4;
            this.button1.Text = "Close";
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // ── errorProvider1 ────────────────────────────────────
            this.errorProvider1.ContainerControl = this;

            // ── AddCountry (form) ─────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Country Details";
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Load += new System.EventHandler(this.AddCountry_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCountryName;
        private System.Windows.Forms.TextBox txtCountryCode;
        private System.Windows.Forms.TextBox txtPhoneCode;
        private System.Windows.Forms.Label lblNameHolder;
        private System.Windows.Forms.Label lblCodeHolder;
        private System.Windows.Forms.Label lblPhoneHolder;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}