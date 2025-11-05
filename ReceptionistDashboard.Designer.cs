namespace HMS
{
    partial class ReceptionistDashboard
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.cmbPeople = new System.Windows.Forms.ComboBox();
            this.flowRooms = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.label1.Location = new System.Drawing.Point(55, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search Rooms";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmbRoomType
            // 
            this.cmbRoomType.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.cmbRoomType.FormattingEnabled = true;
            this.cmbRoomType.Items.AddRange(new object[] {
            "Any",
            "Luxury",
            "Deluxe",
            "Standard"});
            this.cmbRoomType.Location = new System.Drawing.Point(231, 18);
            this.cmbRoomType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbRoomType.Name = "cmbRoomType";
            this.cmbRoomType.Size = new System.Drawing.Size(162, 37);
            this.cmbRoomType.TabIndex = 1;
            this.cmbRoomType.Text = "Room Type";
            this.cmbRoomType.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // cmbPeople
            // 
            this.cmbPeople.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.cmbPeople.FormattingEnabled = true;
            this.cmbPeople.Items.AddRange(new object[] {
            "Any",
            "1",
            "2",
            "4",
            "6"});
            this.cmbPeople.Location = new System.Drawing.Point(410, 18);
            this.cmbPeople.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPeople.Name = "cmbPeople";
            this.cmbPeople.Size = new System.Drawing.Size(181, 37);
            this.cmbPeople.TabIndex = 2;
            this.cmbPeople.Text = "No Of People";
            this.cmbPeople.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // flowRooms
            // 
            this.flowRooms.AutoScroll = true;
            this.flowRooms.AutoSize = true;
            this.flowRooms.Location = new System.Drawing.Point(3, 101);
            this.flowRooms.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.flowRooms.Name = "flowRooms";
            this.flowRooms.Size = new System.Drawing.Size(1038, 631);
            this.flowRooms.TabIndex = 3;
            this.flowRooms.Paint += new System.Windows.Forms.PaintEventHandler(this.flowRooms_Paint);
            // 
            // btnSearch
            // 
            this.btnSearch.AutoSize = true;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.btnSearch.Location = new System.Drawing.Point(608, 17);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(99, 39);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // ReceptionistDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1042, 761);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.flowRooms);
            this.Controls.Add(this.cmbPeople);
            this.Controls.Add(this.cmbRoomType);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ReceptionistDashboard";
            this.Text = "ReceptionistDashboard";
            this.Load += new System.EventHandler(this.ReceptionistDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbRoomType;
        private System.Windows.Forms.ComboBox cmbPeople;
        private System.Windows.Forms.FlowLayoutPanel flowRooms;
        private System.Windows.Forms.Button btnSearch;
    }
}