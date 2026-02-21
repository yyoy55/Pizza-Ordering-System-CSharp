namespace Pizza_Porject
{
    partial class PizzaPorject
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PizzaPorject));
            this.HeadName = new System.Windows.Forms.Label();
            this.gbSize = new System.Windows.Forms.GroupBox();
            this.rblarge = new System.Windows.Forms.RadioButton();
            this.rbsmall = new System.Windows.Forms.RadioButton();
            this.rbmeduim = new System.Windows.Forms.RadioButton();
            this.gbCrust = new System.Windows.Forms.GroupBox();
            this.rbThin = new System.Windows.Forms.RadioButton();
            this.rbThick = new System.Windows.Forms.RadioButton();
            this.gbTopping = new System.Windows.Forms.GroupBox();
            this.chkGreenPeppers = new System.Windows.Forms.CheckBox();
            this.chkExtraChees = new System.Windows.Forms.CheckBox();
            this.chkOlives = new System.Windows.Forms.CheckBox();
            this.chkMushrooms = new System.Windows.Forms.CheckBox();
            this.chkOnion = new System.Windows.Forms.CheckBox();
            this.chkTomatoes = new System.Windows.Forms.CheckBox();
            this.gbWheretoeate = new System.Windows.Forms.GroupBox();
            this.rbTakeout = new System.Windows.Forms.RadioButton();
            this.rbeatin = new System.Windows.Forms.RadioButton();
            this.OStopping = new System.Windows.Forms.Label();
            this.LbTopping1 = new System.Windows.Forms.Label();
            this.CrustSummary = new System.Windows.Forms.Label();
            this.LBcrust = new System.Windows.Forms.Label();
            this.wheretoeatSummary = new System.Windows.Forms.Label();
            this.LBwheretoeat = new System.Windows.Forms.Label();
            this.TotalPricesumry = new System.Windows.Forms.Label();
            this.LbTotalPrice = new System.Windows.Forms.Label();
            this.btnOrderPizza = new System.Windows.Forms.Button();
            this.btnResetForm = new System.Windows.Forms.Button();
            this.LbSize = new System.Windows.Forms.Label();
            this.Lbsizechoice = new System.Windows.Forms.Label();
            this.gbOrderSummary = new System.Windows.Forms.GroupBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.gbSize.SuspendLayout();
            this.gbCrust.SuspendLayout();
            this.gbTopping.SuspendLayout();
            this.gbWheretoeate.SuspendLayout();
            this.gbOrderSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // HeadName
            // 
            resources.ApplyResources(this.HeadName, "HeadName");
            this.HeadName.BackColor = System.Drawing.Color.Transparent;
            this.HeadName.ForeColor = System.Drawing.Color.Red;
            this.HeadName.Name = "HeadName";
            // 
            // gbSize
            // 
            this.gbSize.BackColor = System.Drawing.Color.Transparent;
            this.gbSize.Controls.Add(this.rblarge);
            this.gbSize.Controls.Add(this.rbsmall);
            this.gbSize.Controls.Add(this.rbmeduim);
            this.gbSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.gbSize, "gbSize");
            this.gbSize.Name = "gbSize";
            this.gbSize.TabStop = false;
            // 
            // rblarge
            // 
            resources.ApplyResources(this.rblarge, "rblarge");
            this.rblarge.Name = "rblarge";
            this.rblarge.TabStop = true;
            this.rblarge.Tag = "40";
            this.rblarge.UseVisualStyleBackColor = true;
            this.rblarge.CheckedChanged += new System.EventHandler(this.rblarge_CheckedChanged);
            // 
            // rbsmall
            // 
            resources.ApplyResources(this.rbsmall, "rbsmall");
            this.rbsmall.Name = "rbsmall";
            this.rbsmall.TabStop = true;
            this.rbsmall.Tag = "20";
            this.rbsmall.UseVisualStyleBackColor = true;
            this.rbsmall.CheckedChanged += new System.EventHandler(this.rbsmall_CheckedChanged);
            // 
            // rbmeduim
            // 
            resources.ApplyResources(this.rbmeduim, "rbmeduim");
            this.rbmeduim.Name = "rbmeduim";
            this.rbmeduim.TabStop = true;
            this.rbmeduim.Tag = "30";
            this.rbmeduim.UseVisualStyleBackColor = true;
            this.rbmeduim.CheckedChanged += new System.EventHandler(this.rbmeduim_CheckedChanged);
            // 
            // gbCrust
            // 
            this.gbCrust.BackColor = System.Drawing.Color.Transparent;
            this.gbCrust.Controls.Add(this.rbThin);
            this.gbCrust.Controls.Add(this.rbThick);
            this.gbCrust.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.gbCrust, "gbCrust");
            this.gbCrust.Name = "gbCrust";
            this.gbCrust.TabStop = false;
            // 
            // rbThin
            // 
            resources.ApplyResources(this.rbThin, "rbThin");
            this.rbThin.Name = "rbThin";
            this.rbThin.TabStop = true;
            this.rbThin.Tag = "0";
            this.rbThin.UseVisualStyleBackColor = true;
            this.rbThin.CheckedChanged += new System.EventHandler(this.rbThin_CheckedChanged);
            // 
            // rbThick
            // 
            resources.ApplyResources(this.rbThick, "rbThick");
            this.rbThick.Name = "rbThick";
            this.rbThick.TabStop = true;
            this.rbThick.Tag = "10";
            this.rbThick.UseVisualStyleBackColor = true;
            this.rbThick.CheckedChanged += new System.EventHandler(this.rbThick_CheckedChanged);
            // 
            // gbTopping
            // 
            this.gbTopping.BackColor = System.Drawing.Color.Transparent;
            this.gbTopping.Controls.Add(this.chkGreenPeppers);
            this.gbTopping.Controls.Add(this.chkExtraChees);
            this.gbTopping.Controls.Add(this.chkOlives);
            this.gbTopping.Controls.Add(this.chkMushrooms);
            this.gbTopping.Controls.Add(this.chkOnion);
            this.gbTopping.Controls.Add(this.chkTomatoes);
            this.gbTopping.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.gbTopping, "gbTopping");
            this.gbTopping.Name = "gbTopping";
            this.gbTopping.TabStop = false;
            // 
            // chkGreenPeppers
            // 
            resources.ApplyResources(this.chkGreenPeppers, "chkGreenPeppers");
            this.chkGreenPeppers.Name = "chkGreenPeppers";
            this.chkGreenPeppers.Tag = "5";
            this.chkGreenPeppers.UseVisualStyleBackColor = true;
            this.chkGreenPeppers.CheckedChanged += new System.EventHandler(this.chkGreenPeppers_CheckedChanged);
            // 
            // chkExtraChees
            // 
            resources.ApplyResources(this.chkExtraChees, "chkExtraChees");
            this.chkExtraChees.Name = "chkExtraChees";
            this.chkExtraChees.Tag = "10";
            this.chkExtraChees.UseVisualStyleBackColor = true;
            this.chkExtraChees.CheckedChanged += new System.EventHandler(this.chkExtraChees_CheckedChanged);
            // 
            // chkOlives
            // 
            resources.ApplyResources(this.chkOlives, "chkOlives");
            this.chkOlives.Name = "chkOlives";
            this.chkOlives.Tag = "5";
            this.chkOlives.UseVisualStyleBackColor = true;
            this.chkOlives.CheckedChanged += new System.EventHandler(this.chkOlives_CheckedChanged);
            // 
            // chkMushrooms
            // 
            resources.ApplyResources(this.chkMushrooms, "chkMushrooms");
            this.chkMushrooms.Name = "chkMushrooms";
            this.chkMushrooms.Tag = "5";
            this.chkMushrooms.UseVisualStyleBackColor = true;
            this.chkMushrooms.CheckedChanged += new System.EventHandler(this.chkMushrooms_CheckedChanged);
            // 
            // chkOnion
            // 
            resources.ApplyResources(this.chkOnion, "chkOnion");
            this.chkOnion.Name = "chkOnion";
            this.chkOnion.Tag = "5";
            this.chkOnion.UseVisualStyleBackColor = true;
            this.chkOnion.CheckedChanged += new System.EventHandler(this.chkOnion_CheckedChanged);
            // 
            // chkTomatoes
            // 
            resources.ApplyResources(this.chkTomatoes, "chkTomatoes");
            this.chkTomatoes.Name = "chkTomatoes";
            this.chkTomatoes.Tag = "5";
            this.chkTomatoes.UseVisualStyleBackColor = true;
            this.chkTomatoes.CheckedChanged += new System.EventHandler(this.chkTomatoes_CheckedChanged);
            // 
            // gbWheretoeate
            // 
            this.gbWheretoeate.BackColor = System.Drawing.Color.Transparent;
            this.gbWheretoeate.Controls.Add(this.rbTakeout);
            this.gbWheretoeate.Controls.Add(this.rbeatin);
            resources.ApplyResources(this.gbWheretoeate, "gbWheretoeate");
            this.gbWheretoeate.Name = "gbWheretoeate";
            this.gbWheretoeate.TabStop = false;
            // 
            // rbTakeout
            // 
            resources.ApplyResources(this.rbTakeout, "rbTakeout");
            this.rbTakeout.BackColor = System.Drawing.Color.Transparent;
            this.rbTakeout.Name = "rbTakeout";
            this.rbTakeout.TabStop = true;
            this.rbTakeout.UseVisualStyleBackColor = false;
            this.rbTakeout.CheckedChanged += new System.EventHandler(this.rbTakeout_CheckedChanged);
            // 
            // rbeatin
            // 
            resources.ApplyResources(this.rbeatin, "rbeatin");
            this.rbeatin.Name = "rbeatin";
            this.rbeatin.TabStop = true;
            this.rbeatin.UseVisualStyleBackColor = true;
            this.rbeatin.CheckedChanged += new System.EventHandler(this.rbeatin_CheckedChanged);
            // 
            // OStopping
            // 
            resources.ApplyResources(this.OStopping, "OStopping");
            this.OStopping.BackColor = System.Drawing.Color.Transparent;
            this.OStopping.Name = "OStopping";
            // 
            // LbTopping1
            // 
            resources.ApplyResources(this.LbTopping1, "LbTopping1");
            this.LbTopping1.Name = "LbTopping1";
            // 
            // CrustSummary
            // 
            resources.ApplyResources(this.CrustSummary, "CrustSummary");
            this.CrustSummary.BackColor = System.Drawing.Color.Transparent;
            this.CrustSummary.Name = "CrustSummary";
            // 
            // LBcrust
            // 
            resources.ApplyResources(this.LBcrust, "LBcrust");
            this.LBcrust.Name = "LBcrust";
            // 
            // wheretoeatSummary
            // 
            resources.ApplyResources(this.wheretoeatSummary, "wheretoeatSummary");
            this.wheretoeatSummary.BackColor = System.Drawing.Color.Transparent;
            this.wheretoeatSummary.Name = "wheretoeatSummary";
            // 
            // LBwheretoeat
            // 
            resources.ApplyResources(this.LBwheretoeat, "LBwheretoeat");
            this.LBwheretoeat.Name = "LBwheretoeat";
            // 
            // TotalPricesumry
            // 
            resources.ApplyResources(this.TotalPricesumry, "TotalPricesumry");
            this.TotalPricesumry.BackColor = System.Drawing.Color.Transparent;
            this.TotalPricesumry.Name = "TotalPricesumry";
            // 
            // LbTotalPrice
            // 
            resources.ApplyResources(this.LbTotalPrice, "LbTotalPrice");
            this.LbTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.LbTotalPrice.Name = "LbTotalPrice";
            this.LbTotalPrice.Tag = "";
            // 
            // btnOrderPizza
            // 
            this.btnOrderPizza.BackColor = System.Drawing.Color.Silver;
            resources.ApplyResources(this.btnOrderPizza, "btnOrderPizza");
            this.btnOrderPizza.Name = "btnOrderPizza";
            this.btnOrderPizza.UseVisualStyleBackColor = false;
            this.btnOrderPizza.Click += new System.EventHandler(this.btnOrderPizza_Click);
            // 
            // btnResetForm
            // 
            this.btnResetForm.BackColor = System.Drawing.Color.Silver;
            resources.ApplyResources(this.btnResetForm, "btnResetForm");
            this.btnResetForm.Name = "btnResetForm";
            this.btnResetForm.UseVisualStyleBackColor = false;
            this.btnResetForm.Click += new System.EventHandler(this.btnResetForm_Click);
            // 
            // LbSize
            // 
            resources.ApplyResources(this.LbSize, "LbSize");
            this.LbSize.Name = "LbSize";
            // 
            // Lbsizechoice
            // 
            resources.ApplyResources(this.Lbsizechoice, "Lbsizechoice");
            this.Lbsizechoice.Name = "Lbsizechoice";
            // 
            // gbOrderSummary
            // 
            this.gbOrderSummary.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gbOrderSummary.Controls.Add(this.Lbsizechoice);
            this.gbOrderSummary.Controls.Add(this.LbSize);
            this.gbOrderSummary.Controls.Add(this.OStopping);
            this.gbOrderSummary.Controls.Add(this.CrustSummary);
            this.gbOrderSummary.Controls.Add(this.wheretoeatSummary);
            this.gbOrderSummary.Controls.Add(this.LBcrust);
            this.gbOrderSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.gbOrderSummary, "gbOrderSummary");
            this.gbOrderSummary.Name = "gbOrderSummary";
            this.gbOrderSummary.TabStop = false;
            // 
            // numericUpDown1
            // 
            resources.ApplyResources(this.numericUpDown1, "numericUpDown1");
            this.numericUpDown1.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // PizzaPorject
            // 
            this.AcceptButton = this.btnOrderPizza;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.btnResetForm);
            this.Controls.Add(this.btnOrderPizza);
            this.Controls.Add(this.LbTotalPrice);
            this.Controls.Add(this.TotalPricesumry);
            this.Controls.Add(this.LBwheretoeat);
            this.Controls.Add(this.LbTopping1);
            this.Controls.Add(this.gbOrderSummary);
            this.Controls.Add(this.gbWheretoeate);
            this.Controls.Add(this.gbTopping);
            this.Controls.Add(this.gbCrust);
            this.Controls.Add(this.gbSize);
            this.Controls.Add(this.HeadName);
            this.Name = "PizzaPorject";
            this.gbSize.ResumeLayout(false);
            this.gbSize.PerformLayout();
            this.gbCrust.ResumeLayout(false);
            this.gbCrust.PerformLayout();
            this.gbTopping.ResumeLayout(false);
            this.gbTopping.PerformLayout();
            this.gbWheretoeate.ResumeLayout(false);
            this.gbWheretoeate.PerformLayout();
            this.gbOrderSummary.ResumeLayout(false);
            this.gbOrderSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label HeadName;
        private System.Windows.Forms.GroupBox gbSize;
        private System.Windows.Forms.RadioButton rblarge;
        private System.Windows.Forms.RadioButton rbsmall;
        private System.Windows.Forms.RadioButton rbmeduim;
        private System.Windows.Forms.GroupBox gbCrust;
        private System.Windows.Forms.RadioButton rbThin;
        private System.Windows.Forms.RadioButton rbThick;
        private System.Windows.Forms.GroupBox gbTopping;
        private System.Windows.Forms.GroupBox gbWheretoeate;
        private System.Windows.Forms.CheckBox chkGreenPeppers;
        private System.Windows.Forms.CheckBox chkExtraChees;
        private System.Windows.Forms.CheckBox chkOlives;
        private System.Windows.Forms.CheckBox chkMushrooms;
        private System.Windows.Forms.CheckBox chkOnion;
        private System.Windows.Forms.CheckBox chkTomatoes;
        private System.Windows.Forms.RadioButton rbTakeout;
        private System.Windows.Forms.RadioButton rbeatin;
        private System.Windows.Forms.Label OStopping;
        private System.Windows.Forms.Label LbTopping1;
        private System.Windows.Forms.Label CrustSummary;
        private System.Windows.Forms.Label LBcrust;
        private System.Windows.Forms.Label wheretoeatSummary;
        private System.Windows.Forms.Label LBwheretoeat;
        private System.Windows.Forms.Label TotalPricesumry;
        private System.Windows.Forms.Label LbTotalPrice;
        private System.Windows.Forms.Button btnOrderPizza;
        private System.Windows.Forms.Button btnResetForm;
        private System.Windows.Forms.Label Lbsizechoice;
        private System.Windows.Forms.GroupBox gbOrderSummary;
        private System.Windows.Forms.Label LbSize;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label1;
    }
}

