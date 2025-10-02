using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;
using ContactsBuisnessLayer;

namespace Contacts_Project
{
    public partial class FormAdd_EditContact : Form
    {
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }

        private enMode _Mode;
        int _ContactID;
        clsContact _Contact;
        bool IsInputValid = true;

        public FormAdd_EditContact(int ContactID)
        {
            InitializeComponent();

            _ContactID = ContactID;

            _Mode = (_ContactID == -1) ? enMode.AddNew : enMode.Update;
        }



        ///////////////////////////////////////////////////////////////////////////////////////
        //these are the methods for validation

        private void Tb_FirstName_Validating(object sender, CancelEventArgs e)
        {
            string text = Tb_FirstName.Text;
            string nullMsg = "First name should not be empty.";
            string upperMsg = "First name should start with a capital letter.";
            string validMsg = "First name should have only letters.";

            // Null or empty check
            if (string.IsNullOrWhiteSpace(text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_FirstName, nullMsg);
                IsInputValid = false;
                return;
            }

            // Capital letter check
            if (!char.IsUpper(text[0]))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_FirstName, upperMsg);
                IsInputValid = false;
                return;
            }

            // Character check
            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(Tb_FirstName, validMsg);
                    IsInputValid = false;
                    return;
                }
            }

            // Clear if valid
            errorProvider1.SetError(Tb_FirstName, "");
        }

        private void Tb_LastName_Validating(object sender, CancelEventArgs e)
        {
            string text = Tb_LastName.Text;
            string nullMsg = "Last name should not be empty.";
            string upperMsg = "Last name should start with a capital letter.";
            string validMsg = "Last name should have only letters.";

            // Null or empty check
            if (string.IsNullOrWhiteSpace(text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_LastName, nullMsg);
                IsInputValid = false;
                return;
            }

            // Capital letter check
            if (!char.IsUpper(text[0]))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_LastName, upperMsg);
                IsInputValid = false;
                return;
            }

            // Character check
            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(Tb_LastName, validMsg);
                    IsInputValid = false;
                    return;
                }
            }

            // Clear if valid
            errorProvider1.SetError(Tb_LastName, "");
        }

        private bool IsValidEmailFormat(string text, out string formatError)
        {
            // Initialize the error message to be empty
            formatError = "";

            // Check if there is more than one '@' or '.' in the email
            int atCount = 0;
            int dotCount = 0;

            foreach (char c in text)
            {
                if (c == '@')
                {
                    atCount++;
                }
                else if (c == '.')
                {
                    dotCount++;
                }
                else if (!char.IsLetterOrDigit(c) && c != '@' && c != '.' && c != '-' && c != '_' && c != '+')
                {
                    // If any invalid characters are found, set the error message and return false
                    formatError = "Email can only contain letters, digits, '@', '.', '-', '_', '+'.";
                    return false;
                }
            }

            if (atCount > 1 || dotCount > 1)
            {
                formatError = "Email should not have more than one '@' or '.' in the text.";
                return false;  // Invalid email format
            }

            // If email is valid
            return true;
        }

        private void Tb_Email_Validating(object sender, CancelEventArgs e)
        {

            string text = Tb_Email.Text;
            string nullMsg = "Email should not be empty.";
            string formatError = " ";

            // Null or empty check
            if (string.IsNullOrWhiteSpace(text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_Email, nullMsg);
                IsInputValid = false;
                return;
            }

            if (!IsValidEmailFormat(text, out formatError))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_Email, formatError);
                IsInputValid = false;
                return;
            }

            // Clear if valid
            errorProvider1.SetError(Tb_Email, "");
        }

        private void Tb_Phone_Validating(object sender, CancelEventArgs e)
        {

            string text = Tb_Phone.Text;
            string nullMsg = "Phone Number should not be empty.";
            string validMsg = "Phone Number should have only Numbers.";

            // Null or empty check
            if (string.IsNullOrWhiteSpace(text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_Phone, nullMsg);
                IsInputValid = false;
                return;
            }

            // Numbers check
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(Tb_Phone, validMsg);
                    IsInputValid = false;
                    return;
                }
            }

            // Clear if valid
            errorProvider1.SetError(Tb_Phone, "");
        }

        private void Cb_Country_Validating(object sender, CancelEventArgs e)
        {

            string text = Cb_Country.Text;
            string nullMsg = "Country Choice should not be empty.";

            // Null or empty check
            if (string.IsNullOrWhiteSpace(text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Cb_Country, nullMsg);
                IsInputValid = false;
                return;
            }

            // Clear if valid
            errorProvider1.SetError(Cb_Country, "");
        }

        private void Tb_Address_Validating(object sender, CancelEventArgs e)
        {

            string text = Tb_Address.Text;
            string nullMsg = "Address should not be empty.";
            string validMsg = "Address should have Letter and Numbers only.";

            // Null or empty check
            if (string.IsNullOrWhiteSpace(text))
            {
                e.Cancel = true;
                errorProvider1.SetError(Tb_Address, nullMsg);
                IsInputValid = false;
                return;
            }

            // Numbers and Letters and Space check
            foreach (char c in text)
            {
                if (!char.IsLetterOrDigit(c) && c != ' ')
                {
                    e.Cancel = true;
                    errorProvider1.SetError(Tb_Address, validMsg);
                    IsInputValid = false;
                    return;
                }
            }

            // Clear if valid
            errorProvider1.SetError(Tb_Address, "");
        }

        ///////////////////////////////////////////////////////////////////////////////////////

        // These are Helper Methods

        private void _PrepareFormForAddMode()
        {
            Lb_Mode.Text = "Add New Contact";
            _Contact = new clsContact();
        }

        private void _PrepareFormForEditMode()
        {
            _Contact = clsContact.Find(_ContactID);

            if (_Contact == null)
            {
                MessageBox.Show("This form will be closed because there is not any contact with ID [ " + _ContactID + " ] ");
                this.Close();
                return;
            }

            Lb_Mode.Text = $"Edit Contact ID [ {_ContactID} ]";
            Lb_ContactID.Text = _ContactID.ToString();
            Tb_FirstName.Text = _Contact.FirstName;
            Tb_LastName.Text = _Contact.LastName;
            Tb_Email.Text = _Contact.Email;
            Tb_Phone.Text = _Contact.Phone;
            Tb_Address.Text = _Contact.Address;
            Dtp_DateOfBirth.Value = _Contact.DateOfBirth;


            if (!string.IsNullOrEmpty(_Contact.ImagePath)) // Check if the ImagePath is not null or empty (the image path exists)
            {
                try
                {
                    if (File.Exists(_Contact.ImagePath)) // Check if the image file actually exists on disk
                    {
                        pictureBox1.Load(_Contact.ImagePath); // Load the image into the PictureBox if the file exists
                        Llb_Remove.Visible = true; // Make the "Remove" link visible because the image exists
                    }
                    else
                    {
                        MessageBox.Show("Image file does not exist on disk.", "Image Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Inform the user if the image file is missing
                        Llb_Remove.Visible = false; // Hide the "Remove" link if the image is missing
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error id : " + ex.Message, "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); // Catch and display any errors during image loading (e.g., file corruption, permissions issue)
                    Llb_Remove.Visible = false; // Hide the "Remove" link in case of an error
                }
            }
            else
            {
                Llb_Remove.Visible = false; // If no image path exists, hide the "Remove" link since there's no image
            }


            clsCountry country = clsCountry.Find(_Contact.CountryID);

            if (country != null)
            {
                if (Cb_Country.Items.Contains(country.CountryName))
                {
                    Cb_Country.SelectedItem = country.CountryName;
                }
                else
                {
                    MessageBox.Show("The contact's country was not found in the list.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("The country object was not found in the database.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void _FillCountriesInComboBox()
        {
            DataTable DtCountries = clsCountry.GetAllCountries();

            foreach (DataRow row in DtCountries.Rows)
            {

                Cb_Country.Items.Add(row["CountryName"]);

            }
        }

        private void _LoadData()
        {
            _FillCountriesInComboBox();

            if (_Mode == enMode.AddNew)
            {
                Cb_Country.SelectedIndex = 0;
                _PrepareFormForAddMode();
                ActiveControl = Tb_FirstName;
                return;
            }

            _PrepareFormForEditMode();
            ActiveControl = Bt_Close;
        }

        ///////////////////////////////////////////////////////////////////////////////////////

        private void FormAdd_EditContact_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void Bt_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Bt_Save_Click(object sender, EventArgs e)
        {
            IsInputValid = true;
            this.ValidateChildren();

            

            if (!IsInputValid)
            {
                MessageBox.Show("You must fill all Input Fields", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            clsCountry SelectedCountry= clsCountry.Find(Cb_Country.Text);

            if (SelectedCountry == null)
            {
                MessageBox.Show("Selected country Does not Exist.");
                return;
            }


            _Contact.FirstName = Tb_FirstName.Text;
            _Contact.LastName = Tb_LastName.Text;
            _Contact.Email = Tb_Email.Text;
            _Contact.Phone = Tb_Phone.Text;
            _Contact.Address = Tb_Address.Text;
            _Contact.DateOfBirth = Dtp_DateOfBirth.Value;
            _Contact.CountryID = SelectedCountry.CountryID;


            if (!string.IsNullOrEmpty(pictureBox1.ImageLocation))
                _Contact.ImagePath = pictureBox1.ImageLocation;
            else
                _Contact.ImagePath = null;



            if (_Contact.Save())
                MessageBox.Show("Data Saved Successfully.");
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.");


            _Mode = enMode.Update;
            Lb_Mode.Text = $"Edit Contact ID [ {_Contact.ID} ]"; 
            Lb_ContactID.Text = _Contact.ID.ToString();
        }

        private void Llb_Remove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            Llb_Remove.Visible = false;
        }

        private void Llb_SetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Set filter for image files
            openFileDialog1.Title = "Select an Image";
            openFileDialog1.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;
            openFileDialog1.CheckFileExists = true;
            openFileDialog1.CheckPathExists = true;

            // Show dialog and process result
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;

                // Double-check the file exists before loading
                if (File.Exists(selectedFilePath))
                {
                    try
                    {
                        pictureBox1.Load(selectedFilePath);
                        Llb_Remove.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not load the selected image.\n\nError: " + ex.Message,
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("The selected file was not found.", "File Not Found",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Tb_FirstName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
