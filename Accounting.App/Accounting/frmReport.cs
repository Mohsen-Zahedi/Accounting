using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Accounting.DataLayer;
using Accounting.DataLayer.Context;
using Accounting.utility;
using Accounting.ViewModels.Customers;

namespace Accounting.App
{
    public partial class frmReport : Form
    {
        public int TypeID = 0;
        public frmReport()
        {
            InitializeComponent();
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            using (UnitOfWork db = new UnitOfWork())
            {
                List<ListCustomerViewModel> list = new List<ListCustomerViewModel>();
                list.Add(new ListCustomerViewModel()
                {
                    CustomerID = 0,
                    FullName = "انتخاب کنید"
                });
                list.AddRange(db.CustomerRepository.GetNameCustomers());
                cbCustomer.DataSource = list;
                cbCustomer.DisplayMember = "FullName";
                cbCustomer.ValueMember = "CustomerID";
            }
            if (TypeID == 1)
            {
                this.Text = "گزارش دریافتی ها";
            }
            else
            {
                this.Text = "گزارش پرداختی ها";
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //null
        }
        private void btnFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }

        void Filter()
        {
            using (UnitOfWork db = new UnitOfWork())
            {
                var result = (db.AccountingRepository.Get(a => a.TypeID == TypeID));

                dgReport.Rows.Clear();
                foreach (var accounting in result)
                {
                    string customerName = db.CustomerRepository.GetCustomerNameById(accounting.CustomerID);
                    dgReport.Rows.Add(accounting.ID, customerName, accounting.Amount, accounting.DateTitle.ToShamsi(), accounting.Description);
                }
            }

        }

        /*void Filter()
        {
            using (UnitOfWork db = new UnitOfWork())
            {

                try
                {
                    List<DataLayer.Accounting> result = new List<DataLayer.Accounting>();
                    DateTime? startDate;
                    DateTime? endDate;
                    if ((int)cbCustomer.SelectedValue != 0)
                    {
                        int customerId = int.Parse(cbCustomer.SelectedValue.ToString());
                        result.AddRange(db.AccountingRepository.Get(a => a.TypeID == TypeID && a.CustomerID == customerId));
                    }
                    else
                    {
                        result.AddRange(db.AccountingRepository.Get(a => a.TypeID == TypeID));
                    }

                    if (txtFromDate.Text != "    /  /")
                    {
                        startDate = Convert.ToDateTime(txtFromDate.Text);
                        startDate = DateConvertor.ToMiladi(startDate.Value);
                        result = result.Where(r => r.DateTitle >= startDate.Value).ToList();
                    }
                    if (txtToDate.Text != "    /  /")
                    {
                        endDate = Convert.ToDateTime(txtToDate.Text);
                        endDate = DateConvertor.ToMiladi(endDate.Value);
                        result = result.Where(r => r.DateTitle <= endDate.Value).ToList();
                    }

                    dgReport.Rows.Clear();
                    foreach (var accounting in result)
                    {
                        string customerName = db.CustomerRepository.GetCustomerNameById(accounting.CustomerID);
                        dgReport.Rows.Add(accounting.ID, customerName, accounting.Amount, accounting.DateTitle.ToShamsi(), accounting.Description);
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

        }*/
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgReport.CurrentRow != null)
            {
                int id = int.Parse(dgReport.CurrentRow.Cells[0].Value.ToString());
                if (RtlMessageBox.Show("آیا از حذف مطمعن هستید ؟ ","هشدار",MessageBoxButtons.YesNo)
                    == DialogResult.Yes)
                {
                    using (UnitOfWork db = new UnitOfWork())
                    {
                        db.AccountingRepository.Delete(id);
                        db.Save();
                        Filter();
                    }
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Filter();
        }
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (dgReport.CurrentRow != null)
            {
                int id = int.Parse(dgReport.CurrentRow.Cells[0].Value.ToString());
                frmNewAccounting frmNewAccounting = new frmNewAccounting();
                frmNewAccounting.AccountID = id;
                if (frmNewAccounting.ShowDialog() == DialogResult.OK)
                {
                    Filter();
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //null
        }

        private void btnFilter_Click_1(object sender, EventArgs e)
        {
            Filter();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtPrint = new DataTable();
                dtPrint.Columns.Add("ID");
                dtPrint.Columns.Add("Amount");
                dtPrint.Columns.Add("Date");
                dtPrint.Columns.Add("Description");
                foreach (DataGridViewRow item in dgReport.Rows)
                {
                    dtPrint.Rows.Add(
                        item.Cells[0].Value.ToString(),
                        item.Cells[1].Value.ToString(),
                        item.Cells[2].Value.ToString(),
                        item.Cells[3].Value.ToString()
                        );
                }
                stiPrint.Load(Application.StartupPath + "/Report.mrt");
                stiPrint.RegData("DT", dtPrint);
                stiPrint.Show();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFilter_Click_2(object sender, EventArgs e)
        {
            Filter();
        }
       
    }
}
