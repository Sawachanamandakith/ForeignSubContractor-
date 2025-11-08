using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace ForeignSubContractor.PAL
{
    public partial class FRM_CurrenyCode : DevExpress.XtraEditors.XtraForm
    {
        BLL.BLL_CS_Foreignsub bll = new BLL.BLL_CS_Foreignsub();

        public string SelectedCurrencyCode { get; private set; }
        public string SelectedCurrencyName { get; private set; }



        public FRM_CurrenyCode()
        {
            InitializeComponent();
        }

        private void gc_currencydetails_Load(object sender, EventArgs e)
        {

        }

        private void FRM_CurrenyCode_Load(object sender, EventArgs e)
        {
            gc_currencydetails.DataSource = bll.getcurrencydetails();
        }

        private void gv_currencydetails_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            SelectedCurrencyCode = gv_currencydetails.GetFocusedRowCellDisplayText("Currency Code").ToString();
            SelectedCurrencyName = gv_currencydetails.GetFocusedRowCellDisplayText("Currency Name").ToString();
            this.DialogResult = DialogResult.OK;  


            this.Close();

        }
    }
}