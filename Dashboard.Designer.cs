namespace Hospital_Management_System
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblClock = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.cardPatients = new System.Windows.Forms.Panel();
            this.lblcount1 = new System.Windows.Forms.Label();
            this.lblPatientIcon = new System.Windows.Forms.Label();
            this.lblPatientTitle = new System.Windows.Forms.Label();
            this.cardDoctors = new System.Windows.Forms.Panel();
            this.lblcount2 = new System.Windows.Forms.Label();
            this.lblDoctorIcon = new System.Windows.Forms.Label();
            this.lblDoctorTitle = new System.Windows.Forms.Label();
            this.cardNurses = new System.Windows.Forms.Panel();
            this.lblcount3 = new System.Windows.Forms.Label();
            this.lblNurseIcon = new System.Windows.Forms.Label();
            this.lblNurseTitle = new System.Windows.Forms.Label();
            this.cardAppointments = new System.Windows.Forms.Panel();
            this.lblcount4 = new System.Windows.Forms.Label();
            this.lblApptIcon = new System.Windows.Forms.Label();
            this.lblApptTitle = new System.Windows.Forms.Label();
            this.cardBills = new System.Windows.Forms.Panel();
            this.lblcount5 = new System.Windows.Forms.Label();
            this.lblBillIcon = new System.Windows.Forms.Label();
            this.lblBillTitle = new System.Windows.Forms.Label();
            this.cardRecords = new System.Windows.Forms.Panel();
            this.lblcount6 = new System.Windows.Forms.Label();
            this.lblRecordIcon = new System.Windows.Forms.Label();
            this.lblRecordTitle = new System.Windows.Forms.Label();
            this.pnlActivity = new System.Windows.Forms.Panel();
            this.lblActivityTitle = new System.Windows.Forms.Label();
            this.lstActivity = new System.Windows.Forms.ListBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.cardPatients.SuspendLayout();
            this.cardDoctors.SuspendLayout();
            this.cardNurses.SuspendLayout();
            this.cardAppointments.SuspendLayout();
            this.cardBills.SuspendLayout();
            this.cardRecords.SuspendLayout();
            this.pnlActivity.SuspendLayout();
            this.SuspendLayout();

            // timerClock
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 30, 48);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 90);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDate);
            this.pnlHeader.Controls.Add(this.lblClock);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 22);
            this.lblTitle.Text = "🏥  Life Care Hospital — Dashboard";

            // lblClock
            this.lblClock.AutoSize = true;
            this.lblClock.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblClock.ForeColor = System.Drawing.Color.FromArgb(0, 210, 190);
            this.lblClock.Location = new System.Drawing.Point(870, 18);
            this.lblClock.Name = "lblClock";
            this.lblClock.Text = "00:00:00";

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDate.ForeColor = System.Drawing.Color.Silver;
            this.lblDate.Location = new System.Drawing.Point(875, 50);
            this.lblDate.Name = "lblDate";
            this.lblDate.Text = "";

            // pnlCards
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlCards.Location = new System.Drawing.Point(0, 90);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Size = new System.Drawing.Size(1100, 220);
            this.pnlCards.TabIndex = 1;
            this.pnlCards.Controls.Add(this.cardPatients);
            this.pnlCards.Controls.Add(this.cardDoctors);
            this.pnlCards.Controls.Add(this.cardNurses);
            this.pnlCards.Controls.Add(this.cardAppointments);
            this.pnlCards.Controls.Add(this.cardBills);
            this.pnlCards.Controls.Add(this.cardRecords);

            // Helper: card positions
            int cardW = 160, cardH = 160, cardTop = 30, cardGap = 20, cardStart = 20;

            // cardPatients
            this.cardPatients.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.cardPatients.Location = new System.Drawing.Point(cardStart, cardTop);
            this.cardPatients.Size = new System.Drawing.Size(cardW, cardH);
            this.cardPatients.TabIndex = 0;
            this.cardPatients.Controls.Add(this.lblPatientIcon);
            this.cardPatients.Controls.Add(this.lblcount1);
            this.cardPatients.Controls.Add(this.lblPatientTitle);

            this.lblPatientIcon.AutoSize = true;
            this.lblPatientIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 26F);
            this.lblPatientIcon.ForeColor = System.Drawing.Color.White;
            this.lblPatientIcon.Location = new System.Drawing.Point(55, 15);
            this.lblPatientIcon.Text = "🧑‍⚕️";

            this.lblcount1.AutoSize = true;
            this.lblcount1.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblcount1.ForeColor = System.Drawing.Color.White;
            this.lblcount1.Location = new System.Drawing.Point(55, 75);
            this.lblcount1.Text = "0";

            this.lblPatientTitle.AutoSize = true;
            this.lblPatientTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPatientTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblPatientTitle.Location = new System.Drawing.Point(30, 125);
            this.lblPatientTitle.Text = "Total Patients";

            // cardDoctors
            this.cardDoctors.BackColor = System.Drawing.Color.FromArgb(33, 97, 140);
            this.cardDoctors.Location = new System.Drawing.Point(cardStart + (cardW + cardGap), cardTop);
            this.cardDoctors.Size = new System.Drawing.Size(cardW, cardH);
            this.cardDoctors.TabIndex = 1;
            this.cardDoctors.Controls.Add(this.lblDoctorIcon);
            this.cardDoctors.Controls.Add(this.lblcount2);
            this.cardDoctors.Controls.Add(this.lblDoctorTitle);

            this.lblDoctorIcon.AutoSize = true;
            this.lblDoctorIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 26F);
            this.lblDoctorIcon.ForeColor = System.Drawing.Color.White;
            this.lblDoctorIcon.Location = new System.Drawing.Point(55, 15);
            this.lblDoctorIcon.Text = "👨‍⚕️";

            this.lblcount2.AutoSize = true;
            this.lblcount2.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblcount2.ForeColor = System.Drawing.Color.White;
            this.lblcount2.Location = new System.Drawing.Point(55, 75);
            this.lblcount2.Text = "0";

            this.lblDoctorTitle.AutoSize = true;
            this.lblDoctorTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDoctorTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblDoctorTitle.Location = new System.Drawing.Point(30, 125);
            this.lblDoctorTitle.Text = "Total Doctors";

            // cardNurses
            this.cardNurses.BackColor = System.Drawing.Color.FromArgb(118, 68, 138);
            this.cardNurses.Location = new System.Drawing.Point(cardStart + 2 * (cardW + cardGap), cardTop);
            this.cardNurses.Size = new System.Drawing.Size(cardW, cardH);
            this.cardNurses.TabIndex = 2;
            this.cardNurses.Controls.Add(this.lblNurseIcon);
            this.cardNurses.Controls.Add(this.lblcount3);
            this.cardNurses.Controls.Add(this.lblNurseTitle);

            this.lblNurseIcon.AutoSize = true;
            this.lblNurseIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 26F);
            this.lblNurseIcon.ForeColor = System.Drawing.Color.White;
            this.lblNurseIcon.Location = new System.Drawing.Point(55, 15);
            this.lblNurseIcon.Text = "👩‍⚕️";

            this.lblcount3.AutoSize = true;
            this.lblcount3.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblcount3.ForeColor = System.Drawing.Color.White;
            this.lblcount3.Location = new System.Drawing.Point(55, 75);
            this.lblcount3.Text = "0";

            this.lblNurseTitle.AutoSize = true;
            this.lblNurseTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNurseTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblNurseTitle.Location = new System.Drawing.Point(35, 125);
            this.lblNurseTitle.Text = "Total Nurses";

            // cardAppointments
            this.cardAppointments.BackColor = System.Drawing.Color.FromArgb(211, 84, 0);
            this.cardAppointments.Location = new System.Drawing.Point(cardStart + 3 * (cardW + cardGap), cardTop);
            this.cardAppointments.Size = new System.Drawing.Size(cardW, cardH);
            this.cardAppointments.TabIndex = 3;
            this.cardAppointments.Controls.Add(this.lblApptIcon);
            this.cardAppointments.Controls.Add(this.lblcount4);
            this.cardAppointments.Controls.Add(this.lblApptTitle);

            this.lblApptIcon.AutoSize = true;
            this.lblApptIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 26F);
            this.lblApptIcon.ForeColor = System.Drawing.Color.White;
            this.lblApptIcon.Location = new System.Drawing.Point(55, 15);
            this.lblApptIcon.Text = "📅";

            this.lblcount4.AutoSize = true;
            this.lblcount4.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblcount4.ForeColor = System.Drawing.Color.White;
            this.lblcount4.Location = new System.Drawing.Point(55, 75);
            this.lblcount4.Text = "0";

            this.lblApptTitle.AutoSize = true;
            this.lblApptTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApptTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblApptTitle.Location = new System.Drawing.Point(20, 125);
            this.lblApptTitle.Text = "Appointments";

            // cardBills
            this.cardBills.BackColor = System.Drawing.Color.FromArgb(23, 160, 134);
            this.cardBills.Location = new System.Drawing.Point(cardStart + 4 * (cardW + cardGap), cardTop);
            this.cardBills.Size = new System.Drawing.Size(cardW, cardH);
            this.cardBills.TabIndex = 4;
            this.cardBills.Controls.Add(this.lblBillIcon);
            this.cardBills.Controls.Add(this.lblcount5);
            this.cardBills.Controls.Add(this.lblBillTitle);

            this.lblBillIcon.AutoSize = true;
            this.lblBillIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 26F);
            this.lblBillIcon.ForeColor = System.Drawing.Color.White;
            this.lblBillIcon.Location = new System.Drawing.Point(55, 15);
            this.lblBillIcon.Text = "💰";

            this.lblcount5.AutoSize = true;
            this.lblcount5.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblcount5.ForeColor = System.Drawing.Color.White;
            this.lblcount5.Location = new System.Drawing.Point(55, 75);
            this.lblcount5.Name = "lblcount5";
            this.lblcount5.Text = "0";

            this.lblBillTitle.AutoSize = true;
            this.lblBillTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBillTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBillTitle.Location = new System.Drawing.Point(45, 125);
            this.lblBillTitle.Text = "Total Bills";

            // cardRecords
            this.cardRecords.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.cardRecords.Location = new System.Drawing.Point(cardStart + 5 * (cardW + cardGap), cardTop);
            this.cardRecords.Size = new System.Drawing.Size(cardW, cardH);
            this.cardRecords.TabIndex = 5;
            this.cardRecords.Controls.Add(this.lblRecordIcon);
            this.cardRecords.Controls.Add(this.lblcount6);
            this.cardRecords.Controls.Add(this.lblRecordTitle);

            this.lblRecordIcon.AutoSize = true;
            this.lblRecordIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 26F);
            this.lblRecordIcon.ForeColor = System.Drawing.Color.White;
            this.lblRecordIcon.Location = new System.Drawing.Point(55, 15);
            this.lblRecordIcon.Text = "📋";

            this.lblcount6.AutoSize = true;
            this.lblcount6.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblcount6.ForeColor = System.Drawing.Color.White;
            this.lblcount6.Location = new System.Drawing.Point(55, 75);
            this.lblcount6.Name = "lblcount6";
            this.lblcount6.Text = "0";

            this.lblRecordTitle.AutoSize = true;
            this.lblRecordTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRecordTitle.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblRecordTitle.Location = new System.Drawing.Point(25, 125);
            this.lblRecordTitle.Text = "Med. Records";

            // pnlActivity
            this.pnlActivity.BackColor = System.Drawing.Color.FromArgb(22, 33, 62);
            this.pnlActivity.Location = new System.Drawing.Point(20, 330);
            this.pnlActivity.Name = "pnlActivity";
            this.pnlActivity.Size = new System.Drawing.Size(1060, 300);
            this.pnlActivity.TabIndex = 2;
            this.pnlActivity.Controls.Add(this.lblActivityTitle);
            this.pnlActivity.Controls.Add(this.lstActivity);
            this.pnlActivity.Controls.Add(this.btnRefresh);

            // lblActivityTitle
            this.lblActivityTitle.AutoSize = true;
            this.lblActivityTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblActivityTitle.ForeColor = System.Drawing.Color.FromArgb(0, 210, 190);
            this.lblActivityTitle.Location = new System.Drawing.Point(15, 12);
            this.lblActivityTitle.Text = "📌  Recent Appointments";

            // lstActivity
            this.lstActivity.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lstActivity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstActivity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstActivity.ForeColor = System.Drawing.Color.White;
            this.lstActivity.ItemHeight = 22;
            this.lstActivity.Location = new System.Drawing.Point(15, 50);
            this.lstActivity.Name = "lstActivity";
            this.lstActivity.Size = new System.Drawing.Size(940, 220);
            this.lstActivity.TabIndex = 1;

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(960, 50);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(85, 35);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "⟳ Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // Dashboard Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(1100, 660);
            this.Controls.Add(this.pnlActivity);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.cardPatients.ResumeLayout(false);
            this.cardPatients.PerformLayout();
            this.cardDoctors.ResumeLayout(false);
            this.cardDoctors.PerformLayout();
            this.cardNurses.ResumeLayout(false);
            this.cardNurses.PerformLayout();
            this.cardAppointments.ResumeLayout(false);
            this.cardAppointments.PerformLayout();
            this.cardBills.ResumeLayout(false);
            this.cardBills.PerformLayout();
            this.cardRecords.ResumeLayout(false);
            this.cardRecords.PerformLayout();
            this.pnlActivity.ResumeLayout(false);
            this.pnlActivity.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel cardPatients;
        private System.Windows.Forms.Label lblcount1;
        private System.Windows.Forms.Label lblPatientIcon;
        private System.Windows.Forms.Label lblPatientTitle;
        private System.Windows.Forms.Panel cardDoctors;
        private System.Windows.Forms.Label lblcount2;
        private System.Windows.Forms.Label lblDoctorIcon;
        private System.Windows.Forms.Label lblDoctorTitle;
        private System.Windows.Forms.Panel cardNurses;
        private System.Windows.Forms.Label lblcount3;
        private System.Windows.Forms.Label lblNurseIcon;
        private System.Windows.Forms.Label lblNurseTitle;
        private System.Windows.Forms.Panel cardAppointments;
        private System.Windows.Forms.Label lblcount4;
        private System.Windows.Forms.Label lblApptIcon;
        private System.Windows.Forms.Label lblApptTitle;
        private System.Windows.Forms.Panel cardBills;
        private System.Windows.Forms.Label lblcount5;
        private System.Windows.Forms.Label lblBillIcon;
        private System.Windows.Forms.Label lblBillTitle;
        private System.Windows.Forms.Panel cardRecords;
        private System.Windows.Forms.Label lblcount6;
        private System.Windows.Forms.Label lblRecordIcon;
        private System.Windows.Forms.Label lblRecordTitle;
        private System.Windows.Forms.Panel pnlActivity;
        private System.Windows.Forms.Label lblActivityTitle;
        private System.Windows.Forms.ListBox lstActivity;
        private System.Windows.Forms.Button btnRefresh;
    }
}
