using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactsBuisnessLayer;

namespace Contacts_Project
{
    public partial class FormListContacts : Form
    {
        public FormListContacts()
        {
            InitializeComponent();
        }

        private void FindByID_Or_FirstName(int ID)
        {
             _RefreshContactList();

            foreach (DataGridViewRow row in DgvAllContacts.Rows)
            {
                // Ensure that the "ContactID" cell is not null and can be converted to an integer
                if (row.Cells["ContactID"].Value != null && int.TryParse(row.Cells["ContactID"].Value.ToString(), out int contactID))
                {
                    // Compare the parsed contact ID with the given ID
                    if (contactID == ID)
                    {
                        row.Selected = true;
                        DgvAllContacts.CurrentCell = row.Cells[0];  // Set the current cell to the first column of the matched row
                        DgvAllContacts.FirstDisplayedScrollingRowIndex = row.Index;  // Scroll to the row index
                        break;  // Exit the loop once the match is found
                    }
                }
            }
        }

        private void _RefreshContactList()
        {
            DgvAllContacts.DataSource = clsContact.GetAllContacts();
        }

        private bool IsDataGridViewEmpty()
        {
            if (DgvAllContacts.CurrentRow == null || DgvAllContacts.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("No contact is selected.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return true;
            }
            else
            {
                return false;
            }
        }


        private void FormListContacts_Load(object sender, EventArgs e)
        {
            _RefreshContactList();
        }

        private void Bt_Add_Click(object sender, EventArgs e)
        {
            FormAdd_EditContact Form = new FormAdd_EditContact(-1);
            Form.ShowDialog();
            _RefreshContactList();
        }

        private void Bt_SearchContact_Click(object sender, EventArgs e)
        {
            string Text = Tb_SearchContact.Text.Trim();
            string NullCheckMsg = "The Search TextBox Can not be Empty";
            string NotFoundMsg = "The Contact ID is not found in the DataBase";

            // Check if the TextBox is empty
            if (string.IsNullOrEmpty(Text))
            {
                errorProvider1.SetError(Tb_SearchContact, NullCheckMsg);
                return;  // Exit early if the input is empty
            }

            // Parse the contact ID from the textbox value
            int ContactID = Convert.ToInt16(Text);

            // Check if the contact exists
            if (clsContact.isContactExist(ContactID))
            {
                FindByID_Or_FirstName(ContactID);
            }
            else
            {
                errorProvider1.SetError(Tb_SearchContact, NotFoundMsg);
                return;  // Exit if contact is not found
            }

            // Clear any previous error messages if everything is valid
            errorProvider1.Clear();
        }

        private void Tb_SearchContact_Validating(object sender, CancelEventArgs e)
        {
            string text = Tb_SearchContact.Text.Trim();  // Get the trimmed text from the TextBox
            string validMsg = "You can only enter numbers.";  // Error message if validation fails


            // Try to parse the input string 'text' to an integer
            // The 'out' keyword allows us to pass a variable by reference
            // However, we don't need the parsed value itself, we only care whether it was successful
            // The underscore '_' is a discard, meaning we don't store the result of the parse

            if (!int.TryParse(text, out _))
            {
                // If parsing failed (i.e., the input is not a valid integer), cancel the validation
                e.Cancel = true;

                errorProvider1.SetError(Tb_SearchContact, validMsg);
            }
            else
            {
                // If parsing succeeded (i.e., the input is a valid integer), clear any previous error message
                errorProvider1.SetError(Tb_SearchContact, "");
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (IsDataGridViewEmpty())
                return;

            int ContactID = Convert.ToInt32(DgvAllContacts.CurrentRow.Cells[0].Value);


            FormAdd_EditContact Form = new FormAdd_EditContact(ContactID);
            Form.ShowDialog();
            _RefreshContactList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (IsDataGridViewEmpty())
                return;


            int ContactID = Convert.ToInt32(DgvAllContacts.CurrentRow.Cells[0].Value);

            string DeleteMsg = $"Are you sure you want Delete Contact [{ContactID}] ?";


            DialogResult DeleteResult = MessageBox.Show(DeleteMsg, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (DeleteResult == DialogResult.Yes)
            {

                if (clsContact.DeleteContact(ContactID))
                {
                    MessageBox.Show("Contact deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshContactList();
                }
                else
                {
                    MessageBox.Show("Contact could not be deleted.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }

    }
}
