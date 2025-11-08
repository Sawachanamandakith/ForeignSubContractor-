using ForeignSubContractor.DAL;
using ForeignSubContractor.DAL.DataSourse;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForeignSubContractor.BLL
{
    class BLL_CS_Foreignsub
    {
        DAL_CS_Foreignsub dal = new DAL_CS_Foreignsub();

        public DataTable getewodetails(string startDate,  string endDate , string scode)
        {
            return dal.GetEWO_Details(startDate, endDate , scode);
        }

        public DataTable getsubcontractor()
        {
            return dal.GetSubcontractors(); 
        }
        public DataTable getcurrencydetails()
        {
            return dal.GetCurrencydetails();
        }
        internal string GetCurrencycodevalidate(string curcode)
        {
            return dal.GetCurrencycodevalidate(curcode);
        }
        internal string GetUserCategory ()
        {
            return dal.GetUserCategory();
        }
        internal string GetInvoiceDetails(string invoiceNo) 
        {
            return dal.GetInvoiceDetails(invoiceNo);
        }
        internal void UpdateEWO_Details(
                string ewoNo,
                string invoiceNO,
                string contractorCode,
                string localWDEstimated,
                string localBilled,
                string localApproved,
                string billApprovedBy,
                string billApprovedDate,
                string currencyCode,
                string exchangeRate)
        {

            dal.UpdateEWO_Details(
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
        internal string getewostatus()
        {
            return dal.GetEwostatus();
        }

    }
}


