using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OracleClient;

namespace ForeignSubContractor.DAL
{
   class DAL_CS_Foreignsub
    {
        public DataTable GetEWO_Details( string startDate, string endDate  , string scode )
        {
            DataSourse.DAL_DS_Foreignsub ds = new DataSourse.DAL_DS_Foreignsub();
            DataTable dt = ds.tbl_ewo_details;
            DBconnect.connect();

            string getewodetails = @"SELECT  
                                sed_ewo_no,
                                sed_contractor_code,
                                smspack.Get_contract_name(sed_contractor_code) AS CONTRACTOR_NAME,
                                sed_currency_code,
                                sed_exchange_rate,  
                                sed_foreign_estimate_amount,  
                                sed_wdestimated_amount,  
                                sed_foreign_billed_amount,  
                                sed_billed_amount,  
                                sed_foreign_approved_amount,  
                                sed_approved_amount,  
                                sed_invoice_no,  
                                TO_CHAR(sed_invoice_date, 'RRRR-MM-DD') AS sed_invoice_date,             
                                sed_jcat,
                                sed_jmain,
                                sed_sub,
                                sed_spec,
                                sed_extc,
                                pmspack.Get_mainjob_description(sed_jcat, sed_jmain) AS JOB_NAME,
                                sed_ewo_spec,
                                sed_loc_code,
                                sed_dep_code,
                                sed_div_code,
                                TO_CHAR(sed_start_date, 'RRRR-MM-DD') AS sed_start_date,             
                                TO_CHAR(sed_end_date, 'RRRR-MM-DD') AS sed_end_date,                 
                                sed_authorized_by,
                                hrmpack.Get_vname(sed_authorized_by) AS AUTHORIZED_NAME,
                                TO_CHAR(sed_authorized_date, 'RRRR-MM-DD') AS sed_authorized_date,   
                                sed_contractor_type,
                                DECODE(sed_ewo_status, 
                                    'B', 'Forward for Billing',
                                    'C', 'Forwarded for Costing',
                                    'D', 'Job Cancelled',
                                    'I', 'Billing in Progress',
                                    'P', 'Pending',
                                    'E', 'Costing Completed',
                                    'A', 'Accepted by Service Procurement',
                                    'W', 'Work done Submitted',
                                    'V', 'Evaluation Completed',
                                    'R', 'Return by Service Procurement'
                                ) AS SED_EWO_STATUS,
                                TO_CHAR(created_date, 'RRRR-MM-DD') AS created_date,                             
                                TO_CHAR(sed_billregistered_date, 'RRRR-MM-DD') AS sed_billregistered_date,       
                                TO_CHAR(sed_billapproved_date, 'RRRR-MM-DD') AS sed_billapproved_date,           
                                TO_CHAR(sed_tax_date, 'RRRR-MM-DD') AS sed_tax_date,
                                SED_BILLAPPROVED_BY
                            FROM sms_ewo_details
                            WHERE sed_ewo_status <> 'D'
                            AND TO_CHAR(created_date,'RRRR-MM-DD') BETWEEN '" + startDate + @"' AND '" + endDate + @"' ";



            OracleDataReader odrYr = DBconnect.readtable(getewodetails);

                while (odrYr.Read())
                {
                    DataRow r = dt.NewRow();

                    r["EWO No"] = odrYr["sed_ewo_no"].ToString();
                    r["Contractor Code"] = odrYr["sed_contractor_code"].ToString();
                    r["Contractor Name"] = odrYr["CONTRACTOR_NAME"].ToString();
                    r["Currency Code"] = odrYr["sed_currency_code"].ToString();
                    r["Exchange Rate"] = odrYr["sed_exchange_rate"].ToString();
                    r["Foreign Estimate Amount"] = Convert.ToDouble(String.IsNullOrEmpty(odrYr["sed_foreign_estimate_amount"].ToString()) ? "0" : odrYr["sed_foreign_estimate_amount"].ToString());
                    r["Local WD Estimated Amount"] = Convert.ToDouble(String.IsNullOrEmpty(odrYr["sed_wdestimated_amount"].ToString()) ? "0" : odrYr["sed_wdestimated_amount"].ToString());
                    r["Foreign Billed Amount"] = Convert.ToDouble(String.IsNullOrEmpty(odrYr["sed_foreign_billed_amount"].ToString()) ? "0" : odrYr["sed_foreign_billed_amount"].ToString());
                    r["Local Billed Amount"] = Convert.ToDouble(String.IsNullOrEmpty(odrYr["sed_billed_amount"].ToString()) ? "0" : odrYr["sed_billed_amount"].ToString());
                    r["Foreign Approved Amount"] = Convert.ToDouble(String.IsNullOrEmpty(odrYr["sed_foreign_approved_amount"].ToString()) ? "0" : odrYr["sed_foreign_approved_amount"].ToString());
                    r["Local Approved Amount"] = Convert.ToDouble(String.IsNullOrEmpty(odrYr["sed_approved_amount"].ToString()) ? "0" : odrYr["sed_approved_amount"].ToString());
                    r["Invoice No"] = odrYr["sed_invoice_no"].ToString();
                    r["Invoice Date"] = odrYr["sed_invoice_date"].ToString();
                    r["Jcat"] = odrYr["sed_jcat"].ToString();
                    r["Main Job"] = odrYr["sed_jmain"].ToString();
                    r["Sub"] = odrYr["sed_sub"].ToString();
                    r["Spec"] = odrYr["sed_spec"].ToString();
                    r["Extc"] = odrYr["sed_extc"].ToString();
                    r["Job Name"] = odrYr["JOB_NAME"].ToString();
                    r["EWO Spec"] = odrYr["sed_ewo_spec"].ToString();
                    r["Location Code"] = odrYr["sed_loc_code"].ToString();
                    r["Department Code"] = odrYr["sed_dep_code"].ToString();
                    r["Division Code"] = odrYr["sed_div_code"].ToString();
                    r["Start Date"] = odrYr["sed_start_date"].ToString();
                    r["End Date"] = odrYr["sed_end_date"].ToString();
                    r["Authorized By"] = odrYr["sed_authorized_by"].ToString();
                    r["Authorized Name"] = odrYr["AUTHORIZED_NAME"].ToString();
                    r["Authorized Date"] = odrYr["sed_authorized_date"].ToString();
                    r["Contractor Type"] = odrYr["sed_contractor_type"].ToString();
                    r["EWO Status"] = odrYr["SED_EWO_STATUS"].ToString();
                    r["Created Date"] = odrYr["created_date"].ToString();
                    r["Bill Registered Date"] = odrYr["sed_billregistered_date"].ToString();
                    r["Bill Approved Date"] = odrYr["sed_billapproved_date"].ToString();
                    r["Tax Date"] = odrYr["sed_tax_date"].ToString();
                    r["Bill Approved By"] = odrYr["SED_BILLAPPROVED_BY"].ToString();

                dt.Rows.Add(r);
                }

                odrYr.Close();
            
           
            DBconnect.disconnect();
            return dt;
        }
        
        public DataTable GetSubcontractors()
        {
            DataSourse.DAL_DS_Foreignsub ds = new DataSourse.DAL_DS_Foreignsub();
            DBconnect.connect();
            DataTable dt = ds.tbl_sms_ewo_details;

                string query = @"SELECT
                                    scd_contractor_name,
                                    scd_contractor_code
                                FROM
                                    sms_contractor_details
                                WHERE
                                    scd_contractor_status = 'F' ";

            OracleDataReader odrYr = DBconnect.readtable(query);
            while (odrYr.Read())
            {
                DataRow r = dt.NewRow();
                r["Sub Contractor Code"] = odrYr["scd_contractor_code"].ToString();
                r["Sub Contractor Name"] = odrYr["scd_contractor_name"].ToString();

                dt.Rows.Add(r);
            }
            odrYr.Close();
            DBconnect.disconnect();
            return dt;
        }
        public DataTable GetCurrencydetails()
        {
            DataSourse.DAL_DS_Foreignsub ds = new DataSourse.DAL_DS_Foreignsub();
            DBconnect.connect();
            DataTable dt = ds.tbl_currency_details;

            string query = @"SELECT
                                fcd_currency_code,
                                fcd_currency_description
                            FROM
                                fms_currency_details
                            WHERE
                                fcd_status = 'A'
                            ORDER BY fcd_currency_description";

            OracleDataReader odrYr = DBconnect.readtable(query);
            while (odrYr.Read())
            {
                DataRow r = dt.NewRow();
                r["Currency Code"] = odrYr["fcd_currency_code"].ToString();
                r["Currency Name"] = odrYr["fcd_currency_description"].ToString();

                dt.Rows.Add(r);
            }
            odrYr.Close();
            DBconnect.disconnect();
            return dt;
        }
        internal string GetCurrencycodevalidate (string curcode)
        {
            string exrate = "";
            DBconnect.connect();
            string queryString = @"    SELECT (nvl(fcm_buying_price,0.00)+nvl(fcm_selling_price,0.00))/2 AS sed_exchange_rate
                                       FROM   fms_currency_monthlyrates
                                      WHERE  fcm_currency_code ='"+ curcode + @"'
                                       --AND    fcm_year=to_char(sysdate,'RRRR')
                                       --AND    fcm_month=to_char(sysdate,'MM') 
                                        ORDER BY fcm_year DESC, fcm_month DESC
                                            FETCH FIRST 1 ROWS ONLY";

            OracleDataReader odr = DBconnect.readtable(queryString);

            while (odr.Read())
            {
                exrate = odr["sed_exchange_rate"].ToString();
            }
            odr.Close();
            DBconnect.disconnect();

            return exrate;
        }

        internal string GetUserCategory ()
        {
            string usercategory = "";
            DBconnect.connect();
            string queryString = @"SELECT ced_report_name   AS username,
                                           ced_division_code AS div_code,
                                           ced_division_code AS division_code,
                                           ced_work_category AS usercategory
                                      FROM   employee_details emp
                                      WHERE  emp.ced_service_no = user ";

            OracleDataReader odr = DBconnect.readtable(queryString);

            while (odr.Read())
            {
                usercategory = odr["usercategory"].ToString();
            }
            odr.Close();
            DBconnect.disconnect();

            return usercategory;
        }
        internal string GetInvoiceDetails(string invoiceNo) // invoice no
        {
            string invoiceno = "";
            DBconnect.connect();
            string queryString = @"  SELECT Count(*) AS mem_count
                                          FROM   sms_ewo_details
                                          WHERE  sed_invoice_no = sed_invoice_no
                                          AND    sed_ewo_no = sed_ewo_no
                                          AND    sed_contractor_code IN (sed_contractor_code)
                                          AND    sed_ewo_status <> 'D'
                                        ";

            OracleDataReader odr = DBconnect.readtable(queryString);

            while (odr.Read())
            {
                invoiceno = odr["mem_count"].ToString();
            }
            odr.Close();
            DBconnect.disconnect();

            return invoiceno;
        }
        //public void UpdateInvoiceNo(string newInvoiceNo, string ewoNo, string contractorCode)
        //{
        //    DBconnect.connect();

        //    string updateQuery = @"UPDATE sms_ewo_details SET
        //                                sed_invoice_no = '" + newInvoiceNo + @"'
        //                            WHERE
        //                                sed_ewo_no = '" + ewoNo + @"'
        //                                AND sed_contractor_code = '" + contractorCode + @"'
        //                                AND sed_ewo_status <> 'D'";

        //    DBconnect.AddEditDel(updateQuery);
        //    DBconnect.disconnect();
        //}

        internal string GetEwostatus()
        {
            string ewostatus = "";
            DBconnect.connect();
            string queryString = @" SELECT 'Y' AS mem_ewo_status
                                          FROM   sms_ewo_details
                                          WHERE  sed_ewo_no = sed_ewo_no
                                          AND    sed_contractor_code IN (sed_contractor_code)
                                          AND    sed_ewo_status = 'D'  ";

            OracleDataReader odr = DBconnect.readtable(queryString);

            while (odr.Read())
            {
                ewostatus = odr["mem_ewo_status"].ToString();
            }
            odr.Close();
            DBconnect.disconnect();

            return ewostatus;
        }

        internal void UpdateEWO_Details(
                string ewoNo, string invoiceNO,  string contractorCode, string localWDEstimated, string localBilled, string localApproved, 
                string billApprovedBy, string billApprovedDate, string currencyCode, string exchangeRate)
        {
            DBconnect.connect();

            string updateewodetails = @"UPDATE sms_ewo_details SET
                            sed_wdestimated_amount =     " + localWDEstimated + @",
                            sed_billed_amount =          " + localBilled + @",
                            sed_approved_amount =        " + localApproved + @",
                            sed_billapproved_by =        '" + billApprovedBy + @"',
                            sed_billapproved_date = TO_DATE('" + billApprovedDate + @"', 'yyyy-MM-dd'), 
                            sed_currency_code =          '" + currencyCode + @"',
                            sed_exchange_rate =          " + exchangeRate + @"
                    WHERE sed_invoice_no =      '" + invoiceNO + @"'
                      AND sed_ewo_no =          '" + ewoNo + @"'
                      AND sed_contractor_code = '" + contractorCode + @"'
                      AND sed_ewo_status <> 'D'";

            DBconnect.AddEditDel(updateewodetails);
            DBconnect.disconnect();

        }


            // none code
            // 5. Update Invoice Details
            internal bool UpdateInvoiceDetails(string ewoNo, string invoiceNo, DateTime invoiceDate, string userCode)
        {
            DBconnect.connect();
            string updateQuery = @"
        UPDATE sms_ewo_details
        SET sed_invoice_no = '" + invoiceNo + @"',
            sed_invoice_date = TO_DATE('" + invoiceDate.ToString("yyyy-MM-dd") + @"','YYYY-MM-DD'),
            modified_by = '" + userCode + @"',
            modified_date = SYSDATE
        WHERE sed_ewo_no = '" + ewoNo + @"'
          AND sed_ewo_status <> 'D'";
            OracleCommand odrYr = new OracleCommand(updateQuery, DBconnect.conn_new);
            int rowsAffected = odrYr.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        // 6. Update EWO Status
        internal bool UpdateEWOStatus(string ewoNo, string statusCode, string userCode)
        {
            DBconnect.connect();
            string updateQuery = @"
        UPDATE sms_ewo_details
        SET sed_ewo_status = '" + statusCode + @"',
            modified_by = '" + userCode + @"',
            modified_date = SYSDATE
        WHERE sed_ewo_no = '" + ewoNo + "'";
            OracleCommand odrYr = new OracleCommand(updateQuery, DBconnect.conn_new);
            int rowsAffected = odrYr.ExecuteNonQuery();
            return rowsAffected > 0;
        }

    }
}