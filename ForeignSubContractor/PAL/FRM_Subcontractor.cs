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
    public partial class FRM_Subcontractor : DevExpress.XtraEditors.XtraForm
    {
        BLL.BLL_CS_Foreignsub bll = new BLL.BLL_CS_Foreignsub();


        public static string subcontractorcode = "";
        public static string subcontractorname = "";


        public FRM_Subcontractor()
        {
            InitializeComponent();

        }


        private void FRM_Subcontractor_Load(object sender, EventArgs e)
        {
            gc_subcontractor.DataSource = bll.getsubcontractor();

        }

        private void gv_subcontractor_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {

            subcontractorcode = gv_subcontractor.GetFocusedRowCellDisplayText("Sub Contractor Code").ToString();
            subcontractorname = gv_subcontractor.GetFocusedRowCellDisplayText("Sub Contractor Name").ToString();


            this.Close();

        }
    }
}


