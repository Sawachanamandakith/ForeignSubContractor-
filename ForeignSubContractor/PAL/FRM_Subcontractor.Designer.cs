namespace ForeignSubContractor.PAL
{
    partial class FRM_Subcontractor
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
            this.gc_subcontractor = new DevExpress.XtraGrid.GridControl();
            this.tblsmsewodetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dAL_DS_Foreignsub = new ForeignSubContractor.DAL.DataSourse.DAL_DS_Foreignsub();
            this.gv_subcontractor = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colSubcontractorcode = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSubcontractorname = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gc_subcontractor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblsmsewodetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Foreignsub)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_subcontractor)).BeginInit();
            this.SuspendLayout();
            // 
            // gc_subcontractor
            // 
            this.gc_subcontractor.DataSource = this.tblsmsewodetailsBindingSource;
            this.gc_subcontractor.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(2);
            this.gc_subcontractor.Location = new System.Drawing.Point(21, 12);
            this.gc_subcontractor.LookAndFeel.SkinName = "Metropolis";
            this.gc_subcontractor.LookAndFeel.UseDefaultLookAndFeel = false;
            this.gc_subcontractor.MainView = this.gv_subcontractor;
            this.gc_subcontractor.Name = "gc_subcontractor";
            this.gc_subcontractor.Size = new System.Drawing.Size(699, 356);
            this.gc_subcontractor.TabIndex = 0;
            this.gc_subcontractor.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gv_subcontractor});
            // 
            // tblsmsewodetailsBindingSource
            // 
            this.tblsmsewodetailsBindingSource.DataMember = "tbl_sms_ewo_details";
            this.tblsmsewodetailsBindingSource.DataSource = this.dAL_DS_Foreignsub;
            // 
            // dAL_DS_Foreignsub
            // 
            this.dAL_DS_Foreignsub.DataSetName = "DAL_DS_Foreignsub";
            this.dAL_DS_Foreignsub.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gv_subcontractor
            // 
            this.gv_subcontractor.ColumnPanelRowHeight = 40;
            this.gv_subcontractor.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colSubcontractorcode,
            this.colSubcontractorname});
            this.gv_subcontractor.GridControl = this.gc_subcontractor;
            this.gv_subcontractor.Name = "gv_subcontractor";
            this.gv_subcontractor.OptionsBehavior.Editable = false;
            this.gv_subcontractor.OptionsFind.AlwaysVisible = true;
            this.gv_subcontractor.OptionsView.ShowGroupPanel = false;
            this.gv_subcontractor.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            this.gv_subcontractor.OptionsView.ShowIndicator = false;
            this.gv_subcontractor.RowHeight = 26;
            this.gv_subcontractor.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gv_subcontractor_RowCellClick);
            // 
            // colSubcontractorcode
            // 
            this.colSubcontractorcode.AppearanceCell.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.colSubcontractorcode.AppearanceCell.Options.UseFont = true;
            this.colSubcontractorcode.AppearanceCell.Options.UseTextOptions = true;
            this.colSubcontractorcode.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSubcontractorcode.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.colSubcontractorcode.AppearanceHeader.Options.UseFont = true;
            this.colSubcontractorcode.AppearanceHeader.Options.UseTextOptions = true;
            this.colSubcontractorcode.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSubcontractorcode.Caption = "Sub Contractor Code";
            this.colSubcontractorcode.FieldName = "Sub Contractor Code";
            this.colSubcontractorcode.Name = "colSubcontractorcode";
            this.colSubcontractorcode.Visible = true;
            this.colSubcontractorcode.VisibleIndex = 0;
            this.colSubcontractorcode.Width = 230;
            // 
            // colSubcontractorname
            // 
            this.colSubcontractorname.AppearanceCell.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.colSubcontractorname.AppearanceCell.Options.UseFont = true;
            this.colSubcontractorname.AppearanceCell.Options.UseTextOptions = true;
            this.colSubcontractorname.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.colSubcontractorname.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.colSubcontractorname.AppearanceHeader.Options.UseFont = true;
            this.colSubcontractorname.AppearanceHeader.Options.UseTextOptions = true;
            this.colSubcontractorname.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colSubcontractorname.Caption = "Sub Contractor Name";
            this.colSubcontractorname.FieldName = "Sub Contractor Name";
            this.colSubcontractorname.Name = "colSubcontractorname";
            this.colSubcontractorname.Visible = true;
            this.colSubcontractorname.VisibleIndex = 1;
            this.colSubcontractorname.Width = 443;
            // 
            // FRM_Subcontractor
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(732, 380);
            this.Controls.Add(this.gc_subcontractor);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.LookAndFeel.SkinName = "Metropolis";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FRM_Subcontractor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sub Contractor";
            this.Load += new System.EventHandler(this.FRM_Subcontractor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gc_subcontractor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblsmsewodetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Foreignsub)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_subcontractor)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gc_subcontractor;
        private DevExpress.XtraGrid.Views.Grid.GridView gv_subcontractor;
        private DevExpress.XtraGrid.Columns.GridColumn colSubcontractorcode;
        private DevExpress.XtraGrid.Columns.GridColumn colSubcontractorname;
        private System.Windows.Forms.BindingSource tblsmsewodetailsBindingSource;
        private DAL.DataSourse.DAL_DS_Foreignsub dAL_DS_Foreignsub;
    }
}