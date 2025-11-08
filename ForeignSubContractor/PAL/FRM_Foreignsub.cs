using DevExpress.XtraEditors;
using ForeignSubContractor.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ForeignSubContractor
{
    public partial class FRM_SubContractor : DevExpress.XtraEditors.XtraForm
    {
        BLL_CS_Foreignsub bll = new BLL_CS_Foreignsub();


        public FRM_SubContractor()
        {
            InitializeComponent();
        }
        private void FRM_SubContractor_Load(object sender, EventArgs e)
        {

        }

        private void gc_Foreignsubcontractor_Load(object sender, EventArgs e)
        {

        }

        private void FRM_SubContractor_Load_1(object sender, EventArgs e)
        {
            //gc_Foreignsubcontractor.DataSource = bll.getewodetails();


            dtpStartdate.EditValue = new DateTimeOffset(DateTime.Today.AddMonths(-1));
            dtpEnddate.EditValue = new DateTimeOffset(DateTime.Today);

            string startDate = dtpStartdate.Text;
            string endDate = dtpEnddate.Text;
            string scode = txtconcode.Text;

            gc_Foreignsubcontractor.DataSource = bll.getewodetails(startDate, endDate ,scode);

        }

        private void gc_Foreignsubcontractor_Click(object sender, EventArgs e)
        {

        }

        private void txtconcode_DoubleClick(object sender, EventArgs e)
        {
            //PAL.FRM_Subcontractor fRM_Subcontractor = new PAL.FRM_Subcontractor();
            //fRM_Subcontractor.ShowDialog();

            PAL.FRM_Subcontractor.subcontractorcode = "";
            PAL.FRM_Subcontractor.subcontractorname = "";

            new PAL.FRM_Subcontractor().ShowDialog();

            if (PAL.FRM_Subcontractor.subcontractorcode != "")
            {
                txtconcode.Text = PAL.FRM_Subcontractor.subcontractorcode;
                txtconname.Text = PAL.FRM_Subcontractor.subcontractorname;
            }


        }

        private void txtconname_DoubleClick(object sender, EventArgs e)
        {

            PAL.FRM_Subcontractor.subcontractorcode = "";
            PAL.FRM_Subcontractor.subcontractorname = "";

            new PAL.FRM_Subcontractor().ShowDialog();

            if (PAL.FRM_Subcontractor.subcontractorcode != "")
            {
                txtconcode.Text = PAL.FRM_Subcontractor.subcontractorcode;
                txtconname.Text = PAL.FRM_Subcontractor.subcontractorname;
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dtpStartdate.EditValue = DateTime.Now;
            dtpEnddate.EditValue = DateTime.Now;
            txtconcode.Text = string.Empty;
            txtconname.Text = string.Empty;
        }

        private void dtpEnddate_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpStartdate_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpStartdate.EditValue != null && dtpEnddate.EditValue != null)
                {
                    string startDate = dtpStartdate.Text;
                    string endDate = dtpEnddate.Text;
                    string scode = txtconcode.Text;

                    gc_Foreignsubcontractor.DataSource = bll.getewodetails(startDate, endDate , scode );
                }
                else
                {
                    MessageBox.Show("Please select Start Date and End Date");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void txtconcode_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < gv_Foreignsubcontractor.RowCount; i++)
            {
                string update = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "updated");
                if (update == "Done") // y 
                {
                    string invoiceNo = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Invoice No");
                    if (string.IsNullOrWhiteSpace(invoiceNo))
                    {
                        XtraMessageBox.Show(this.LookAndFeel,
                            "Invoice No cannot be null - Please check",
                            "Validation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation
                        );
                        gv_Foreignsubcontractor.FocusedRowHandle = i;
                        gv_Foreignsubcontractor.FocusedColumn = gv_Foreignsubcontractor.Columns["Invoice No"];
                        return;

                    }

                    string countStr = bll.GetInvoiceDetails(invoiceNo);
                    int count = 0;
                    int.TryParse(countStr, out count);

                    if (count == 1)  // c > 1 
                    {
                        XtraMessageBox.Show(this.LookAndFeel,
                            "Invoice no cannot be duplicate - Please check",
                            "Validation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation
                        );
                        gv_Foreignsubcontractor.FocusedRowHandle = i;
                        gv_Foreignsubcontractor.FocusedColumn = gv_Foreignsubcontractor.Columns["Invoice No"];
                        return;
                    }
                    object invoiceDateObj = gv_Foreignsubcontractor.GetRowCellValue(i, "Invoice Date");
                    if (invoiceDateObj == null || invoiceDateObj == DBNull.Value || string.IsNullOrWhiteSpace(invoiceDateObj.ToString()))
                    {
                        XtraMessageBox.Show(this.LookAndFeel,
                            "Invoice Date cannot be null - Please check",
                            "Validation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation
                        );
                        gv_Foreignsubcontractor.FocusedRowHandle = i;
                        gv_Foreignsubcontractor.FocusedColumn = gv_Foreignsubcontractor.Columns["Invoice Date"];
                        return;
                    } //1

                    //string jcat = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Jcat");
                    //if (jcat == "NC")
                    ////if (jcat.Equals("NC", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    XtraMessageBox.Show(this.LookAndFeel,
                    //        "JCAT cannot be 'NC' - Please check",
                    //        "Validation Error",
                    //        MessageBoxButtons.OK,
                    //        MessageBoxIcon.Exclamation
                    //    );
                    //    gv_Foreignsubcontractor.FocusedRowHandle = i;
                    //    gv_Foreignsubcontractor.FocusedColumn = gv_Foreignsubcontractor.Columns["Jcat"];
                    //    return;
                    //} //2

                    // today part

                    string wdamount = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Local WD Estimated Amount");
                    if (wdamount == "0.00")
                    {
                        gv_Foreignsubcontractor.SetRowCellValue(i, "Local WD Estimated Amount", null);
                    }

                    string billamount = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Local Billed Amount");
                    if (billamount == "0.00")
                    {
                        gv_Foreignsubcontractor.SetRowCellValue(i, "Local Billed Amount", null);
                    }

                    string approvedamount = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Local Approved Amount");
                    if (approvedamount == "0.00")
                    {
                        gv_Foreignsubcontractor.SetRowCellValue(i, "Local Approved Amount", null);
                    }

                    double exchangeRateVal = Convert.ToDouble(gv_Foreignsubcontractor.GetRowCellValue(i, "Exchange Rate") ?? "");
                    string currencyCodeVal = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Currency Code");

                    if (exchangeRateVal == 0 && !currencyCodeVal.Equals("LKR", StringComparison.OrdinalIgnoreCase))
                    {
                        XtraMessageBox.Show(this.LookAndFeel,
                            "Exchange Rate cannot be null - Please check",
                            "Validation Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation
                        );
                        gv_Foreignsubcontractor.FocusedRowHandle = i;
                        gv_Foreignsubcontractor.FocusedColumn = gv_Foreignsubcontractor.Columns["Exchange Rate"];
                        return;
                    }

                    double foreignApproved = Convert.ToDouble(gv_Foreignsubcontractor.GetRowCellValue(i, "Foreign Approved Amount") ?? 0);
                    string BillApprovedBy = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Bill Approved By");
                    string userCategory = bll.GetUserCategory();

                    if (foreignApproved > 0 && string.IsNullOrWhiteSpace(BillApprovedBy) &&
                        (userCategory == "I" || userCategory == "S" || userCategory == "C"))
                    {
                        XtraMessageBox.Show(this.LookAndFeel, "You are not allowed to enter approved amount - Please refer to authorized executive",
                                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        gv_Foreignsubcontractor.FocusedRowHandle = i;
                        gv_Foreignsubcontractor.FocusedColumn = gv_Foreignsubcontractor.Columns["Foreign Approved Amount"];
                        return;
                    }
                    //update func

                    string ewoNo = gv_Foreignsubcontractor.GetRowCellValue(i, "EWO No").ToString(); 
                    string invoiceNO = gv_Foreignsubcontractor.GetRowCellValue(i, "Invoice No").ToString();
                    string contractorCode = gv_Foreignsubcontractor.GetRowCellValue(i, "Contractor Code").ToString();
                    string localWDEstimated = gv_Foreignsubcontractor.GetRowCellValue(i, "Local WD Estimated Amount").ToString();
                    string localBilled = gv_Foreignsubcontractor.GetRowCellValue(i, "Local Billed Amount").ToString();
                    string localApproved = gv_Foreignsubcontractor.GetRowCellValue(i, "Local Approved Amount").ToString();
                    string billApprovedBy = gv_Foreignsubcontractor.GetRowCellValue(i, "Bill Approved By").ToString();
                    string billApprovedDate = gv_Foreignsubcontractor.GetRowCellValue(i, "Bill Approved Date").ToString();
                    string currencyCode = gv_Foreignsubcontractor.GetRowCellValue(i, "Currency Code").ToString();
                    string exchangeRate = gv_Foreignsubcontractor.GetRowCellValue(i, "Exchange Rate").ToString();
                    //string exchangeRate = gv_Foreignsubcontractor.GetRowCellDisplayText(i, "Exchange Rate");

                    bll.UpdateEWO_Details(
                        ewoNo,
                        invoiceNO,
                        contractorCode,
                        localWDEstimated,
                        localBilled,
                        localApproved,
                        billApprovedBy,
                        billApprovedDate,
                        currencyCode,
                        exchangeRate
                    );

                }

            }

            XtraMessageBox.Show(this.LookAndFeel, "Data cleaned and ready to save.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


        private void gv_Foreignsubcontractor_DoubleClick(object sender, EventArgs e)
        {

        }

        private void gv_Foreignsubcontractor_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            if(e.Clicks == 2)
            {
                if(e.Column.FieldName == "Currency Code")
                {
                    string subcon = gv_Foreignsubcontractor.GetFocusedRowCellDisplayText("Contractor Type").ToString();
                    string tax_Date = gv_Foreignsubcontractor.GetFocusedRowCellDisplayText("Tax Date").ToString();

                    if(subcon == "F" && tax_Date == "")

                        using (PAL.FRM_CurrenyCode frm = new PAL.FRM_CurrenyCode())
                        {
                            if (frm.ShowDialog() == DialogResult.OK)
                            {
                                gv_Foreignsubcontractor.SetFocusedRowCellValue("Currency Code", frm.SelectedCurrencyCode);
                            }
                        }
                    else
                    {
                        MessageBox.Show("Already have Contractor type and Tax Date");
                    }
                }
            }

        }

        private void gv_Foreignsubcontractor_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            string curcode = gv_Foreignsubcontractor.GetFocusedRowCellDisplayText("Currency Code");
            string estimate_amt = gv_Foreignsubcontractor.GetFocusedRowCellDisplayText("Foreign Estimate Amount").ToString() ?? "0";
            string billed_amt = gv_Foreignsubcontractor.GetFocusedRowCellDisplayText("Foreign Billed Amount").ToString() ?? "0";
            string approved_amt = gv_Foreignsubcontractor.GetFocusedRowCellDisplayText("Foreign Approved Amount").ToString() ?? "0";
            string bilapproved_by = gv_Foreignsubcontractor.GetFocusedRowCellDisplayText("Bill Approved By"); // pass null


            if (e.Column.FieldName == "Currency Code" || e.Column.FieldName == "Foreign Billed Amount")
            {
                
                if (!string.IsNullOrEmpty(curcode))
                {
                    string exrate = bll.GetCurrencycodevalidate(curcode);
                    string usercategory = bll.GetUserCategory();

                    double exrateVal = Convert.ToDouble(string.IsNullOrEmpty(exrate) ? "0" : exrate);
                    double estimateamtVal = Convert.ToDouble(string.IsNullOrEmpty(estimate_amt) ? "0" : estimate_amt);
                    double billedamtVal = Convert.ToDouble(string.IsNullOrEmpty(billed_amt) ? "0" : billed_amt);
                    double approvedamtVal = Convert.ToDouble(string.IsNullOrEmpty(approved_amt) ? "0" : approved_amt);


                    double Estimatetotal = estimateamtVal * exrateVal;
                    double billtotal = billedamtVal * exrateVal;
                    double approvedtotal = approvedamtVal * exrateVal;


                    if (billtotal > Estimatetotal)
                    {
     
                        XtraMessageBox.Show(this.LookAndFeel, "You can not allow entering bill amount - due to bill amount exceeding estimated amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                      

                        gv_Foreignsubcontractor.SetFocusedRowCellValue("Foreign Billed Amount", 0);
                        gv_Foreignsubcontractor.SetFocusedRowCellValue("Local Billed Amount", 0);

                        return;
                    }

                    if (approvedtotal > billtotal)
                    {
                        XtraMessageBox.Show(this.LookAndFeel,
                            "You can not allow entering approved amount - due to approved amount exceeding billed amount.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                        gv_Foreignsubcontractor.SetFocusedRowCellValue("Foreign Approved Amount", 0);
                        gv_Foreignsubcontractor.SetFocusedRowCellValue("Local Approved Amount", 0);
                        return;
                    }

                    if (approvedamtVal > 0 && string.IsNullOrEmpty(bilapproved_by))
                    {
                        if (usercategory == "I" || usercategory == "S" || usercategory == "C")
                        {
                            XtraMessageBox.Show(this.LookAndFeel, "You are not allowed to enter approved amount - Please refer to authorized executive",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                            gv_Foreignsubcontractor.SetFocusedRowCellValue("Foreign Approved Amount", 0);
                            gv_Foreignsubcontractor.SetFocusedRowCellValue("Local Approved Amount", 0);

                            return;
                        }
                    }
                    if (approvedamtVal > 0 && (usercategory == "E" || usercategory == "D")) // now add
                    {
                        gv_Foreignsubcontractor.SetFocusedRowCellValue("Local Approved Amount", approvedtotal);

                        gv_Foreignsubcontractor.SetFocusedRowCellValue("Bill Approved By", Connection.UserName);
                        gv_Foreignsubcontractor.SetFocusedRowCellValue("Bill Approved Date", DateTime.Now.ToString("yyyy-MM-dd"));
                        //gv_Foreignsubcontractor.SetFocusedRowCellValue("Bill Approved Date", DateTime.Now);

                    }

                    gv_Foreignsubcontractor.SetFocusedRowCellValue("Local WD Estimated Amount", Estimatetotal);
                    gv_Foreignsubcontractor.SetFocusedRowCellValue("Local Billed Amount", billtotal);
                    gv_Foreignsubcontractor.SetFocusedRowCellValue("Local Approved Amount", approvedtotal);

                    if (e.Column.FieldName == "Currency Code")
                    {
                        string updatecol = "Done";
                        gv_Foreignsubcontractor.SetFocusedRowCellValue("updated", updatecol);

                    }
                }
            }

        }



    }
}