namespace CountriesMiniProject
{
    partial class Form1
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblPlaceHolder = new System.Windows.Forms.Label();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.clmID = new System.Windows.Forms.ColumnHeader();
            this.clmCountryName = new System.Windows.Forms.ColumnHeader();
            this.clmCountryCode = new System.Windows.Forms.ColumnHeader();
            this.clmPhoneCode = new System.Windows.Forms.ColumnHeader();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblCountryName = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lblCountryCode = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblPhoneCode = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.panelDetail.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();

            // ── panelHeader (dark top bar) ────────────────────────
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 80;
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            // ── lblTitle ──────────────────────────────────────────
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Countries";

            // ── lblSubtitle ───────────────────────────────────────
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(160, 160, 200);
            this.lblSubtitle.Location = new System.Drawing.Point(34, 52);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Manage your countries list";

            // ── panelSearch (search bar + add button) ─────────────
            this.panelSearch.BackColor = System.Drawing.Color.FromArgb(235, 235, 245);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Height = 70;
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.lblPlaceHolder);
            this.panelSearch.Controls.Add(this.btnAddNew);

            // ── txtSearch ─────────────────────────────────────────
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Tahoma", 12F);
            this.txtSearch.Location = new System.Drawing.Point(20, 18);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(500, 34);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // ── lblPlaceHolder ────────────────────────────────────
            this.lblPlaceHolder.AutoSize = true;
            this.lblPlaceHolder.BackColor = System.Drawing.Color.White;
            this.lblPlaceHolder.Enabled = false;
            this.lblPlaceHolder.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblPlaceHolder.ForeColor = System.Drawing.Color.FromArgb(180, 180, 200);
            this.lblPlaceHolder.Location = new System.Drawing.Point(28, 24);
            this.lblPlaceHolder.Name = "lblPlaceHolder";
            this.lblPlaceHolder.Text = "Search by country name...";

            // ── btnAddNew ─────────────────────────────────────────
            this.btnAddNew.BackColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.btnAddNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNew.FlatAppearance.BorderSize = 0;
            this.btnAddNew.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnAddNew.ForeColor = System.Drawing.Color.White;
            this.btnAddNew.Location = new System.Drawing.Point(540, 18);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(160, 34);
            this.btnAddNew.TabIndex = 1;
            this.btnAddNew.Text = "+ Add New";
            this.btnAddNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);

            // ── listView1 ─────────────────────────────────────────
            this.listView1.BackColor = System.Drawing.Color.White;
            this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.clmID, this.clmCountryName, this.clmCountryCode, this.clmPhoneCode });
            this.listView1.Font = new System.Drawing.Font("Tahoma", 11F);
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 150);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(820, 592);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);

            // ── column headers ────────────────────────────────────
            this.clmID.Text = "#";
            this.clmID.Width = 60;
            this.clmCountryName.Text = "Country Name";
            this.clmCountryName.Width = 340;
            this.clmCountryCode.Text = "Code";
            this.clmCountryCode.Width = 200;
            this.clmPhoneCode.Text = "Phone Code";
            this.clmPhoneCode.Width = 200;

            // ── panelDetail (right info panel) ────────────────────
            this.panelDetail.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.panelDetail.Location = new System.Drawing.Point(820, 80);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Size = new System.Drawing.Size(360, 500);
            this.panelDetail.Controls.Add(this.lblDetailTitle);
            this.panelDetail.Controls.Add(this.label16);
            this.panelDetail.Controls.Add(this.lblCountryName);
            this.panelDetail.Controls.Add(this.label13);
            this.panelDetail.Controls.Add(this.lblCountryCode);
            this.panelDetail.Controls.Add(this.label11);
            this.panelDetail.Controls.Add(this.lblPhoneCode);
            this.panelDetail.Controls.Add(this.panelButtons);

            // ── lblDetailTitle ────────────────────────────────────
            this.lblDetailTitle.AutoSize = true;
            this.lblDetailTitle.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.lblDetailTitle.Location = new System.Drawing.Point(20, 20);
            this.lblDetailTitle.Name = "lblDetailTitle";
            this.lblDetailTitle.Text = "Country Info";

            // ── label16 (Country Name — static) ──────────────────
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.FromArgb(120, 120, 150);
            this.label16.Location = new System.Drawing.Point(20, 80);
            this.label16.Name = "label16";
            this.label16.Text = "COUNTRY NAME";

            // ── lblCountryName (value) ────────────────────────────
            this.lblCountryName.AutoSize = true;
            this.lblCountryName.Font = new System.Drawing.Font("Tahoma", 13F);
            this.lblCountryName.ForeColor = System.Drawing.Color.FromArgb(30, 30, 50);
            this.lblCountryName.Location = new System.Drawing.Point(20, 108);
            this.lblCountryName.Name = "lblCountryName";
            this.lblCountryName.Text = "—";

            // ── label13 (Country Code — static) ──────────────────
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.FromArgb(120, 120, 150);
            this.label13.Location = new System.Drawing.Point(20, 170);
            this.label13.Name = "label13";
            this.label13.Text = "COUNTRY CODE";

            // ── lblCountryCode (value) ────────────────────────────
            this.lblCountryCode.AutoSize = true;
            this.lblCountryCode.Font = new System.Drawing.Font("Tahoma", 13F);
            this.lblCountryCode.ForeColor = System.Drawing.Color.FromArgb(30, 30, 50);
            this.lblCountryCode.Location = new System.Drawing.Point(20, 198);
            this.lblCountryCode.Name = "lblCountryCode";
            this.lblCountryCode.Text = "—";

            // ── label11 (Phone Code — static) ────────────────────
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(120, 120, 150);
            this.label11.Location = new System.Drawing.Point(20, 260);
            this.label11.Name = "label11";
            this.label11.Text = "PHONE CODE";

            // ── lblPhoneCode (value) ──────────────────────────────
            this.lblPhoneCode.AutoSize = true;
            this.lblPhoneCode.Font = new System.Drawing.Font("Tahoma", 13F);
            this.lblPhoneCode.ForeColor = System.Drawing.Color.FromArgb(30, 30, 50);
            this.lblPhoneCode.Location = new System.Drawing.Point(20, 288);
            this.lblPhoneCode.Name = "lblPhoneCode";
            this.lblPhoneCode.Text = "—";

            // ── panelButtons ──────────────────────────────────────
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.panelButtons.Location = new System.Drawing.Point(0, 420);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(360, 60);
            this.panelButtons.Controls.Add(this.btnEdit);
            this.panelButtons.Controls.Add(this.btnDelete);

            // ── btnEdit ───────────────────────────────────────────
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(20, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(150, 40);
            this.btnEdit.TabIndex = 0;
            this.btnEdit.Text = "Edit";
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // ── btnDelete ─────────────────────────────────────────
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(190, 10);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 40);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // ── Form1 ─────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 742);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Countries Manager";
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.panelDetail);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblPlaceHolder;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader clmID;
        private System.Windows.Forms.ColumnHeader clmCountryName;
        private System.Windows.Forms.ColumnHeader clmCountryCode;
        private System.Windows.Forms.ColumnHeader clmPhoneCode;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblCountryName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblCountryCode;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblPhoneCode;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
    }
}