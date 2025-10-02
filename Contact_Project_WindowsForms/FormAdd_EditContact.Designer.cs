namespace Contacts_Project
{
    partial class FormAdd_EditContact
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
            this.Lb_Mode = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Lb_ContactID = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Tb_FirstName = new System.Windows.Forms.TextBox();
            this.Tb_Address = new System.Windows.Forms.TextBox();
            this.Tb_Email = new System.Windows.Forms.TextBox();
            this.Tb_Phone = new System.Windows.Forms.TextBox();
            this.Tb_LastName = new System.Windows.Forms.TextBox();
            this.Dtp_DateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.Cb_Country = new System.Windows.Forms.ComboBox();
            this.Llb_SetImage = new System.Windows.Forms.LinkLabel();
            this.Llb_Remove = new System.Windows.Forms.LinkLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.Bt_Close = new System.Windows.Forms.Button();
            this.Bt_Save = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // Lb_Mode
            // 
            this.Lb_Mode.AutoSize = true;
            this.Lb_Mode.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_Mode.Location = new System.Drawing.Point(245, 21);
            this.Lb_Mode.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Lb_Mode.Name = "Lb_Mode";
            this.Lb_Mode.Size = new System.Drawing.Size(324, 42);
            this.Lb_Mode.TabIndex = 0;
            this.Lb_Mode.Text = "Add New Contact";
            this.Lb_Mode.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(65, 277);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Email :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(65, 207);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Last Name :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(64, 149);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "First Name :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(65, 1089);
            this.label5.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Address";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(64, 338);
            this.label6.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 25);
            this.label6.TabIndex = 5;
            this.label6.Text = "Phone :";
            // 
            // Lb_ContactID
            // 
            this.Lb_ContactID.AutoSize = true;
            this.Lb_ContactID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_ContactID.Location = new System.Drawing.Point(247, 90);
            this.Lb_ContactID.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.Lb_ContactID.Name = "Lb_ContactID";
            this.Lb_ContactID.Size = new System.Drawing.Size(33, 25);
            this.Lb_ContactID.TabIndex = 6;
            this.Lb_ContactID.Text = "ID";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(65, 396);
            this.label8.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(155, 25);
            this.label8.TabIndex = 7;
            this.label8.Text = "Date Of Birth : ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(65, 459);
            this.label9.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 25);
            this.label9.TabIndex = 8;
            this.label9.Text = "Country :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(65, 90);
            this.label10.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(133, 25);
            this.label10.TabIndex = 9;
            this.label10.Text = "Contact ID : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(65, 530);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 25);
            this.label1.TabIndex = 10;
            this.label1.Text = "Address :";
            // 
            // Tb_FirstName
            // 
            this.Tb_FirstName.Location = new System.Drawing.Point(220, 144);
            this.Tb_FirstName.Name = "Tb_FirstName";
            this.Tb_FirstName.Size = new System.Drawing.Size(243, 30);
            this.Tb_FirstName.TabIndex = 11;
            this.Tb_FirstName.TextChanged += new System.EventHandler(this.Tb_FirstName_TextChanged);
            this.Tb_FirstName.Validating += new System.ComponentModel.CancelEventHandler(this.Tb_FirstName_Validating);
            // 
            // Tb_Address
            // 
            this.Tb_Address.Location = new System.Drawing.Point(220, 515);
            this.Tb_Address.Multiline = true;
            this.Tb_Address.Name = "Tb_Address";
            this.Tb_Address.Size = new System.Drawing.Size(243, 61);
            this.Tb_Address.TabIndex = 12;
            this.Tb_Address.Validating += new System.ComponentModel.CancelEventHandler(this.Tb_Address_Validating);
            // 
            // Tb_Email
            // 
            this.Tb_Email.Location = new System.Drawing.Point(220, 272);
            this.Tb_Email.Name = "Tb_Email";
            this.Tb_Email.Size = new System.Drawing.Size(243, 30);
            this.Tb_Email.TabIndex = 13;
            this.Tb_Email.Validating += new System.ComponentModel.CancelEventHandler(this.Tb_Email_Validating);
            // 
            // Tb_Phone
            // 
            this.Tb_Phone.Location = new System.Drawing.Point(220, 341);
            this.Tb_Phone.Name = "Tb_Phone";
            this.Tb_Phone.Size = new System.Drawing.Size(243, 30);
            this.Tb_Phone.TabIndex = 14;
            this.Tb_Phone.Validating += new System.ComponentModel.CancelEventHandler(this.Tb_Phone_Validating);
            // 
            // Tb_LastName
            // 
            this.Tb_LastName.Location = new System.Drawing.Point(220, 207);
            this.Tb_LastName.Name = "Tb_LastName";
            this.Tb_LastName.Size = new System.Drawing.Size(243, 30);
            this.Tb_LastName.TabIndex = 15;
            this.Tb_LastName.Validating += new System.ComponentModel.CancelEventHandler(this.Tb_LastName_Validating);
            // 
            // Dtp_DateOfBirth
            // 
            this.Dtp_DateOfBirth.Location = new System.Drawing.Point(220, 396);
            this.Dtp_DateOfBirth.Name = "Dtp_DateOfBirth";
            this.Dtp_DateOfBirth.Size = new System.Drawing.Size(369, 30);
            this.Dtp_DateOfBirth.TabIndex = 16;
            // 
            // Cb_Country
            // 
            this.Cb_Country.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Country.FormattingEnabled = true;
            this.Cb_Country.Location = new System.Drawing.Point(220, 459);
            this.Cb_Country.Name = "Cb_Country";
            this.Cb_Country.Size = new System.Drawing.Size(243, 33);
            this.Cb_Country.TabIndex = 18;
            this.Cb_Country.Validating += new System.ComponentModel.CancelEventHandler(this.Cb_Country_Validating);
            // 
            // Llb_SetImage
            // 
            this.Llb_SetImage.AutoSize = true;
            this.Llb_SetImage.Location = new System.Drawing.Point(508, 90);
            this.Llb_SetImage.Name = "Llb_SetImage";
            this.Llb_SetImage.Size = new System.Drawing.Size(110, 25);
            this.Llb_SetImage.TabIndex = 19;
            this.Llb_SetImage.TabStop = true;
            this.Llb_SetImage.Text = "Set Image";
            this.Llb_SetImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.Llb_SetImage_LinkClicked);
            // 
            // Llb_Remove
            // 
            this.Llb_Remove.AutoSize = true;
            this.Llb_Remove.Location = new System.Drawing.Point(691, 90);
            this.Llb_Remove.Name = "Llb_Remove";
            this.Llb_Remove.Size = new System.Drawing.Size(90, 25);
            this.Llb_Remove.TabIndex = 20;
            this.Llb_Remove.TabStop = true;
            this.Llb_Remove.Text = "Remove";
            this.Llb_Remove.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.Llb_Remove_LinkClicked);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(493, 128);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(288, 260);
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Bt_Close
            // 
            this.Bt_Close.CausesValidation = false;
            this.Bt_Close.Location = new System.Drawing.Point(200, 599);
            this.Bt_Close.Name = "Bt_Close";
            this.Bt_Close.Size = new System.Drawing.Size(135, 42);
            this.Bt_Close.TabIndex = 22;
            this.Bt_Close.Text = "Close";
            this.Bt_Close.UseVisualStyleBackColor = true;
            this.Bt_Close.Click += new System.EventHandler(this.Bt_Close_Click);
            // 
            // Bt_Save
            // 
            this.Bt_Save.Location = new System.Drawing.Point(370, 599);
            this.Bt_Save.Name = "Bt_Save";
            this.Bt_Save.Size = new System.Drawing.Size(135, 42);
            this.Bt_Save.TabIndex = 23;
            this.Bt_Save.Text = "Save";
            this.Bt_Save.UseVisualStyleBackColor = true;
            this.Bt_Save.Click += new System.EventHandler(this.Bt_Save_Click);
            // 
            // FormAdd_EditContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(814, 653);
            this.Controls.Add(this.Bt_Save);
            this.Controls.Add(this.Bt_Close);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Llb_Remove);
            this.Controls.Add(this.Llb_SetImage);
            this.Controls.Add(this.Cb_Country);
            this.Controls.Add(this.Dtp_DateOfBirth);
            this.Controls.Add(this.Tb_LastName);
            this.Controls.Add(this.Tb_Phone);
            this.Controls.Add(this.Tb_Email);
            this.Controls.Add(this.Tb_Address);
            this.Controls.Add(this.Tb_FirstName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.Lb_ContactID);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Lb_Mode);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "FormAdd_EditContact";
            this.Text = "FormAdd_EditContact";
            this.Load += new System.EventHandler(this.FormAdd_EditContact_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Lb_Mode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label Lb_ContactID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Tb_FirstName;
        private System.Windows.Forms.TextBox Tb_Address;
        private System.Windows.Forms.TextBox Tb_Email;
        private System.Windows.Forms.TextBox Tb_Phone;
        private System.Windows.Forms.TextBox Tb_LastName;
        private System.Windows.Forms.DateTimePicker Dtp_DateOfBirth;
        private System.Windows.Forms.ComboBox Cb_Country;
        private System.Windows.Forms.LinkLabel Llb_SetImage;
        private System.Windows.Forms.LinkLabel Llb_Remove;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button Bt_Save;
        private System.Windows.Forms.Button Bt_Close;
    }
}