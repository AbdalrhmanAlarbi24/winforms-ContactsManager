using System;
using System.Data;
using System.Runtime.InteropServices;
using Contact_DataAccessLayer;

namespace ContactsBuisnessLayer
{
    public class clsContact
    {

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string ImagePath { get; set; }
        public DateTime DateOfBirth { set; get; }
        public int CountryID { set; get; }


        public clsContact()
        {
            this.ID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Email = "";
            this.Phone = "";
            this.Address = "";
            this.ImagePath = "";
            this.CountryID = -1;
            this.DateOfBirth = DateTime.Now;

            Mode = enMode.AddNew;
        }


        private clsContact(int ID, string FirstName, string LastName, string Email, string Phone, string Address, string ImagePath, int CountryID, DateTime DateOfBirth)
        {
            this.ID = ID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Phone = Phone;
            this.Address = Address;
            this.ImagePath = ImagePath;
            this.CountryID = CountryID;
            this.DateOfBirth = DateOfBirth;


            Mode = enMode.Update;
        }


        private bool _AddNewContact()
        {
        
            this.ID = clsContactDataAccess.AddNewContact(this.FirstName, this.LastName, this.Phone, this.Email, this.Address, this.CountryID, this.ImagePath, this.DateOfBirth);

            return (this.ID != -1);
        }


        private bool _UpdateContact()
        {
            // call Data Access layer

            return clsContactDataAccess.UpdateContact(this.ID, this.FirstName, this.LastName, this.Email, this.Phone, this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);
        }

        public static clsContact Find(int ID)
        {
            string FirstName = "";
            string LastName = "";
            string Email = "";
            string Phone = "";
            string Address = "";
            string ImagePath = "";
            int CountryID = -1;
            DateTime DateOfBirth = DateTime.Now;


            if (clsContactDataAccess.GetContactInfoByID(ID, ref FirstName, ref LastName, ref Email, ref Phone, ref Address, ref ImagePath, ref CountryID, ref DateOfBirth))
            {
                return new clsContact(ID, FirstName, LastName, Email, Phone, Address, ImagePath, CountryID, DateOfBirth);
            }
            else
            {
                return null;
            }
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                {
                        if(_AddNewContact())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                }

                case enMode.Update:
                {
                        return _UpdateContact();
                }
            }
            
            return false;
        }

        
        public static bool DeleteContact(int ID)
        {
            return clsContactDataAccess.DeleteContact(ID);
        }


        public static DataTable GetAllContacts()
        {
            return clsContactDataAccess.GetAllContacts();
        }


        public static bool isContactExist(int ID)
        {
            return clsContactDataAccess.IsContactExist(ID);
        }

    }
}
