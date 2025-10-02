namespace Contacts_Project
{
    partial class FormListContacts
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
            this.components = new System.ComponentModel.Container();
            this.DgvAllContacts = new System.Windows.Forms.DataGridView();
            this.Bt_Add = new System.Windows.Forms.Button();
            this.Tb_SearchContact = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Bt_SearchContact = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.DgvAllContacts)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // DgvAllContacts
            // 
            this.DgvAllContacts.AllowUserToAddRows = false;
            this.DgvAllContacts.AllowUserToDeleteRows = false;
            this.DgvAllContacts.AllowUserToOrderColumns = true;
            this.DgvAllContacts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DgvAllContacts.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.DgvAllContacts.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.DgvAllContacts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvAllContacts.ContextMenuStrip = this.contextMenuStrip1;
            this.DgvAllContacts.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.DgvAllContacts.Location = new System.Drawing.Point(0, 291);
            this.DgvAllContacts.Name = "DgvAllContacts";
            this.DgvAllContacts.RowHeadersWidth = 51;
            this.DgvAllContacts.RowTemplate.Height = 24;
            this.DgvAllContacts.Size = new System.Drawing.Size(1113, 488);
            this.DgvAllContacts.TabIndex = 0;
            // 
            // Bt_Add
            // 
            this.Bt_Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bt_Add.Location = new System.Drawing.Point(859, 103);
            this.Bt_Add.Name = "Bt_Add";
            this.Bt_Add.Size = new System.Drawing.Size(177, 62);
            this.Bt_Add.TabIndex = 1;
            this.Bt_Add.Text = "Add Contact";
            this.Bt_Add.UseVisualStyleBackColor = true;
            this.Bt_Add.Click += new System.EventHandler(this.Bt_Add_Click);
            // 
            // Tb_SearchContact
            // 
            this.Tb_SearchContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tb_SearchContact.Location = new System.Drawing.Point(382, 119);
            this.Tb_SearchContact.Name = "Tb_SearchContact";
            this.Tb_SearchContact.Size = new System.Drawing.Size(176, 30);
            this.Tb_SearchContact.TabIndex = 2;
            this.Tb_SearchContact.Validating += new System.ComponentModel.CancelEventHandler(this.Tb_SearchContact_Validating);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(211, 80);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // Bt_SearchContact
            // 
            this.Bt_SearchContact.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bt_SearchContact.Location = new System.Drawing.Point(186, 103);
            this.Bt_SearchContact.Name = "Bt_SearchContact";
            this.Bt_SearchContact.Size = new System.Drawing.Size(179, 62);
            this.Bt_SearchContact.TabIndex = 5;
            this.Bt_SearchContact.Text = "Search Contact";
            this.Bt_SearchContact.UseVisualStyleBackColor = true;
            this.Bt_SearchContact.Click += new System.EventHandler(this.Bt_SearchContact_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FormListContacts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 779);
            this.Controls.Add(this.Bt_SearchContact);
            this.Controls.Add(this.Tb_SearchContact);
            this.Controls.Add(this.Bt_Add);
            this.Controls.Add(this.DgvAllContacts);
            this.Name = "FormListContacts";
            this.Text = "FormListContact";
            this.Load += new System.EventHandler(this.FormListContacts_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgvAllContacts)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DgvAllContacts;
        private System.Windows.Forms.Button Bt_Add;
        private System.Windows.Forms.TextBox Tb_SearchContact;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.Button Bt_SearchContact;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}