namespace ForeignSubContractor.PAL
{
    partial class FRM_CurrenyCode
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gc_currencydetails = new DevExpress.XtraGrid.GridControl();
            this.gv_currencydetails = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCurrencyCode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCurrencyName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.dAL_DS_Foreignsub = new ForeignSubContractor.DAL.DataSourse.DAL_DS_Foreignsub();
            this.tblcurrencydetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.gc_currencydetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_currencydetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Foreignsub)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblcurrencydetailsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // gc_currencydetails
            // 
            this.gc_currencydetails.DataSource = this.tblcurrencydetailsBindingSource;
            this.gc_currencydetails.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.gc_currencydetails.Location = new System.Drawing.Point(4, 2);
            this.gc_currencydetails.MainView = this.gv_currencydetails;
            this.gc_currencydetails.Margin = new System.Windows.Forms.Padding(4);
            this.gc_currencydetails.Name = "gc_currencydetails";
            this.gc_currencydetails.Size = new System.Drawing.Size(699, 356);
            this.gc_currencydetails.TabIndex = 0;
            this.gc_currencydetails.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gv_currencydetails});
            this.gc_currencydetails.Load += new System.EventHandler(this.gc_currencydetails_Load);
            // 
            // gv_currencydetails
            // 
            this.gv_currencydetails.ColumnPanelRowHeight = 40;
            this.gv_currencydetails.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCurrencyCode,
            this.colCurrencyName});
            this.gv_currencydetails.DetailHeight = 458;
            this.gv_currencydetails.GridControl = this.gc_currencydetails;
            this.gv_currencydetails.Name = "gv_currencydetails";
            this.gv_currencydetails.OptionsBehavior.Editable = false;
            this.gv_currencydetails.OptionsFind.AlwaysVisible = true;
            this.gv_currencydetails.OptionsView.ShowGroupPanel = false;
            this.gv_currencydetails.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            this.gv_currencydetails.OptionsView.ShowIndicator = false;
            this.gv_currencydetails.RowHeight = 26;
            this.gv_currencydetails.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gv_currencydetails_RowCellClick);
            // 
            // colCurrencyCode
            // 
            this.colCurrencyCode.AppearanceCell.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.colCurrencyCode.AppearanceCell.Options.UseFont = true;
            this.colCurrencyCode.AppearanceCell.Options.UseTextOptions = true;
            this.colCurrencyCode.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colCurrencyCode.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colCurrencyCode.AppearanceHeader.Options.UseFont = true;
            this.colCurrencyCode.AppearanceHeader.Options.UseTextOptions = true;
            this.colCurrencyCode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colCurrencyCode.Caption = "Currency Code";
            this.colCurrencyCode.FieldName = "Currency Code";
            this.colCurrencyCode.MinWidth = 27;
            this.colCurrencyCode.Name = "colCurrencyCode";
            this.colCurrencyCode.Visible = true;
            this.colCurrencyCode.VisibleIndex = 0;
            this.colCurrencyCode.Width = 476;
            // 
            // colCurrencyName
            // 
            this.colCurrencyName.AppearanceCell.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.colCurrencyName.AppearanceCell.Options.UseFont = true;
            this.colCurrencyName.AppearanceCell.Options.UseTextOptions = true;
            this.colCurrencyName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.colCurrencyName.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colCurrencyName.AppearanceHeader.Options.UseFont = true;
            this.colCurrencyName.AppearanceHeader.Options.UseTextOptions = true;
            this.colCurrencyName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colCurrencyName.Caption = "Currency Name";
            this.colCurrencyName.FieldName = "Currency Name";
            this.colCurrencyName.MinWidth = 27;
            this.colCurrencyName.Name = "colCurrencyName";
            this.colCurrencyName.Visible = true;
            this.colCurrencyName.VisibleIndex = 1;
            this.colCurrencyName.Width = 1127;
            // 
            // dAL_DS_Foreignsub
            // 
            this.dAL_DS_Foreignsub.DataSetName = "DAL_DS_Foreignsub";
            this.dAL_DS_Foreignsub.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblcurrencydetailsBindingSource
            // 
            this.tblcurrencydetailsBindingSource.DataMember = "tbl_currency_details";
            this.tblcurrencydetailsBindingSource.DataSource = this.dAL_DS_Foreignsub;
            // 
            // FRM_CurrenyCode
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(732, 380);
            this.Controls.Add(this.gc_currencydetails);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.LookAndFeel.SkinName = "Metropolis";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FRM_CurrenyCode";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Curreny Details";
            this.Load += new System.EventHandler(this.FRM_CurrenyCode_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gc_currencydetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_currencydetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Foreignsub)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblcurrencydetailsBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gc_currencydetails;
        private DevExpress.XtraGrid.Views.Grid.GridView gv_currencydetails;
        private DevExpress.XtraGrid.Columns.GridColumn colCurrencyCode;
        private DevExpress.XtraGrid.Columns.GridColumn colCurrencyName;
        private System.Windows.Forms.BindingSource tblcurrencydetailsBindingSource;
        private DAL.DataSourse.DAL_DS_Foreignsub dAL_DS_Foreignsub;
    }
}