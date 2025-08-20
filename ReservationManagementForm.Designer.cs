namespace TravelAgency
{
    partial class ReservationManagementForm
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
            this.grpSearch = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtReservationCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbAirline = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTravelerName = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.lstReservations = new System.Windows.Forms.ListView();
            this.Code = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Flight = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Airline = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.NameColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSelectedCode = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSelectedFlightCode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSelectedAirline = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSelectedCost = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSelectedName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSelectedCitizenship = new System.Windows.Forms.TextBox();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.grpSearch.SuspendLayout();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();
            //
            // grpSearch
            //
            this.grpSearch.Controls.Add(this.btnClearSearch);
            this.grpSearch.Controls.Add(this.btnSearch);
            this.grpSearch.Controls.Add(this.txtTravelerName);
            this.grpSearch.Controls.Add(this.label3);
            this.grpSearch.Controls.Add(this.cmbAirline);
            this.grpSearch.Controls.Add(this.label2);
            this.grpSearch.Controls.Add(this.txtReservationCode);
            this.grpSearch.Controls.Add(this.label1);
            this.grpSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSearch.Location = new System.Drawing.Point(0, 0);
            this.grpSearch.Name = "grpSearch";
            this.grpSearch.Size = new System.Drawing.Size(882, 100);
            this.grpSearch.TabIndex = 0;
            this.grpSearch.TabStop = false;
            this.grpSearch.Text = "Search Criteria";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reservation Code:";
            //
            // txtReservationCode
            //
            this.txtReservationCode.Location = new System.Drawing.Point(130, 22);
            this.txtReservationCode.Name = "txtReservationCode";
            this.txtReservationCode.Size = new System.Drawing.Size(150, 20);
            this.txtReservationCode.TabIndex = 1;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Airline:";
            //
            // cmbAirline
            //
            this.cmbAirline.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAirline.FormattingEnabled = true;
            this.cmbAirline.Location = new System.Drawing.Point(130, 52);
            this.cmbAirline.Name = "cmbAirline";
            this.cmbAirline.Size = new System.Drawing.Size(150, 21);
            this.cmbAirline.TabIndex = 3;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(320, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Traveler Name";
            //
            // txtTravelerName
            //
            this.txtTravelerName.Location = new System.Drawing.Point(430, 22);
            this.txtTravelerName.Name = "txtTravelerName";
            this.txtTravelerName.Size = new System.Drawing.Size(150, 20);
            this.txtTravelerName.TabIndex = 5;
            //
            // btnSearch
            //
            this.btnSearch.Location = new System.Drawing.Point(430, 52);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            //
            // btnClearSearch
            //
            this.btnClearSearch.Location = new System.Drawing.Point(540, 52);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(100, 30);
            this.btnClearSearch.TabIndex = 7;
            this.btnClearSearch.Text = "Clear";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            //
            // lstReservations
            //
            this.lstReservations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstReservations.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
        this.Code,
        this.Flight,
        this.Airline,
        this.NameColumn,
        this.Status});
            this.lstReservations.FullRowSelect = true;
            this.lstReservations.GridLines = true;
            this.lstReservations.HideSelection = false;
            this.lstReservations.Location = new System.Drawing.Point(12, 118);
            this.lstReservations.MultiSelect = false;
            this.lstReservations.Name = "lstReservations";
            this.lstReservations.Size = new System.Drawing.Size(858, 250);
            this.lstReservations.TabIndex = 1;
            this.lstReservations.UseCompatibleStateImageBehavior = false;
            this.lstReservations.View = System.Windows.Forms.View.Details;
            //
            // Code
            //
            this.Code.Text = "Code";
            this.Code.Width = 100;
            //
            // Flight
            //
            this.Flight.Text = "Flight";
            this.Flight.Width = 100;
            //
            // Airline
            //
            this.Airline.Text = "Airline";
            this.Airline.Width = 150;
            //
            // NameColumn
            //
            this.NameColumn.Text = "Name";
            this.NameColumn.Width = 200;
            //
            // Status
            //
            this.Status.Text = "Status";
            this.Status.Width = 100;
            //
            // grpDetails
            //
            this.grpDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDetails.Controls.Add(this.btnUpdate);
            this.grpDetails.Controls.Add(this.chkActive);
            this.grpDetails.Controls.Add(this.txtSelectedCitizenship);
            this.grpDetails.Controls.Add(this.label9);
            this.grpDetails.Controls.Add(this.txtSelectedName);
            this.grpDetails.Controls.Add(this.label8);
            this.grpDetails.Controls.Add(this.txtSelectedCost);
            this.grpDetails.Controls.Add(this.label7);
            this.grpDetails.Controls.Add(this.txtSelectedAirline);
            this.grpDetails.Controls.Add(this.label6);
            this.grpDetails.Controls.Add(this.txtSelectedFlightCode);
            this.grpDetails.Controls.Add(this.label5);
            this.grpDetails.Controls.Add(this.txtSelectedCode);
            this.grpDetails.Controls.Add(this.label4);
            this.grpDetails.Location = new System.Drawing.Point(12, 380);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(858, 170);
            this.grpDetails.TabIndex = 2;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Reservation Details";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "Code:";
            //
            // txtSelectedCode
            //
            this.txtSelectedCode.Location = new System.Drawing.Point(120, 27);
            this.txtSelectedCode.Name = "txtSelectedCode";
            this.txtSelectedCode.ReadOnly = true;
            this.txtSelectedCode.Size = new System.Drawing.Size(150, 20);
            this.txtSelectedCode.TabIndex = 1;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 60);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 15);
            this.label5.TabIndex = 2;
            this.label5.Text = "Flight:";
            //
            // txtSelectedFlightCode
            //
            this.txtSelectedFlightCode.Location = new System.Drawing.Point(120, 57);
            this.txtSelectedFlightCode.Name = "txtSelectedFlightCode";
            this.txtSelectedFlightCode.ReadOnly = true;
            this.txtSelectedFlightCode.Size = new System.Drawing.Size(150, 20);
            this.txtSelectedFlightCode.TabIndex = 3;
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 15);
            this.label6.TabIndex = 4;
            this.label6.Text = "Airline:";
            //
            // txtSelectedAirline
            //
            this.txtSelectedAirline.Location = new System.Drawing.Point(120, 87);
            this.txtSelectedAirline.Name = "txtSelectedAirline";
            this.txtSelectedAirline.ReadOnly = true;
            this.txtSelectedAirline.Size = new System.Drawing.Size(150, 20);
            this.txtSelectedAirline.TabIndex = 5;
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 120);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 15);
            this.label7.TabIndex = 6;
            this.label7.Text = "Cost:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            //
            // txtSelectedCost
            //
            this.txtSelectedCost.Location = new System.Drawing.Point(120, 117);
            this.txtSelectedCost.Name = "txtSelectedCost";
            this.txtSelectedCost.ReadOnly = true;
            this.txtSelectedCost.Size = new System.Drawing.Size(150, 20);
            this.txtSelectedCost.TabIndex = 7;
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(320, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 15);
            this.label8.TabIndex = 8;
            this.label8.Text = "Name:";
            //
            // txtSelectedName
            //
            this.txtSelectedName.Location = new System.Drawing.Point(420, 27);
            this.txtSelectedName.Name = "txtSelectedName";
            this.txtSelectedName.Size = new System.Drawing.Size(200, 20);
            this.txtSelectedName.TabIndex = 9;
            //
            // label9
            //
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(320, 60);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 15);
            this.label9.TabIndex = 10;
            this.label9.Text = "Citizenship:";
            //
            // txtSelectedCitizenship
            //
            this.txtSelectedCitizenship.Location = new System.Drawing.Point(420, 57);
            this.txtSelectedCitizenship.Name = "txtSelectedCitizenship";
            this.txtSelectedCitizenship.Size = new System.Drawing.Size(200, 20);
            this.txtSelectedCitizenship.TabIndex = 11;
            //
            // chkActive
            //
            this.chkActive.Location = new System.Drawing.Point(320, 90);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(100, 24);
            this.chkActive.TabIndex = 12;
            this.chkActive.Text = "Active";
            this.chkActive.UseVisualStyleBackColor = true;
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(420, 120);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 30);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.Text = "Update Reservation";
            this.btnUpdate.UseVisualStyleBackColor = true;
            //
            // ReservationManagementForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.lstReservations);
            this.Controls.Add(this.grpSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ReservationManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reservation Management";
            this.grpSearch.ResumeLayout(false);
            this.grpSearch.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSearch;
        private System.Windows.Forms.TextBox txtReservationCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtTravelerName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbAirline;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView lstReservations;
        private System.Windows.Forms.ColumnHeader Code;
        private System.Windows.Forms.ColumnHeader Flight;
        private System.Windows.Forms.ColumnHeader Airline;
        private System.Windows.Forms.ColumnHeader NameColumn;
        private System.Windows.Forms.ColumnHeader Status;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.TextBox txtSelectedFlightCode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSelectedCode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSelectedAirline;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSelectedName;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSelectedCost;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.TextBox txtSelectedCitizenship;
        private System.Windows.Forms.Label label9;
    }
}