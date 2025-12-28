using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


using Accounting.DataLayer;
using Accounting.DataLayer.Context;
using ValidationComponents;


namespace Accounting.App
{
    
    public partial class frmAddOrEditNewCustomer : Form
    {
        public int customerId = 0;
        public frmAddOrEditNewCustomer()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //null
        }

        private void label2_Click(object sender, EventArgs e)
        {
            //null
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                pcCustomer.ImageLocation = openFile.FileName;
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (UnitOfWork db = new UnitOfWork())
            {
                if (BaseValidator.IsFormValid(this.components))
                {
                    string imagename = Guid.NewGuid().ToString() + Path.GetExtension(pcCustomer.ImageLocation);
                    string path = Application.StartupPath + "/image/";
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    pcCustomer.Image.Save(path + imagename);
                    Customers customers = new Customers()
                    {
                        Address = txtAddress.Text,
                        Email = txtEmail.Text,
                        FullName = txtName.Text,
                        Mobile = txtMobile.Text,
                        Image = imagename
                    };
                    if (customerId == 0)
                    {
                        db.CustomerRepository.InsertCustomer(customers);
                    }
                    else
                    {

                        customers.CustomerID = customerId;
                        db.CustomerRepository.UpdateCustomer(customers);
                    }

                    db.Save();
                    DialogResult = DialogResult.OK;
                }
            }  
        }

        private void frmAddOrEditNewCustomer_Load(object sender, EventArgs e)
        {
            using (UnitOfWork db = new UnitOfWork())
            {
                if (customerId != 0)
                {
                    this.Text = "ویرایش شخص";
                    btnSave.Text = "ویرایش";
                    var customer = db.CustomerRepository.GetCustomerById(customerId);
                    txtEmail.Text = customer.Email;
                    txtName.Text = customer.FullName;
                    txtMobile.Text = customer.Mobile;
                    txtAddress.Text = customer.Address;
                    pcCustomer.ImageLocation = Application.StartupPath + "/image/" + customer.Image;
                }
            }
        }
    }
}
