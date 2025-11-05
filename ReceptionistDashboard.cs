using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HMS
{
    public partial class ReceptionistDashboard : Form
    {
        public ReceptionistDashboard()
        {
            InitializeComponent();
        }

        private void ReceptionistDashboard_Load(object sender, EventArgs e)
        {
            //set default selections as Any (indexof any is 0)
            cmbRoomType.SelectedIndex = 0;
            cmbPeople.SelectedIndex = 0;

            LoadRoomDetails(); //load room details on form load default to get all available rooms
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void LoadRoomDetails()
        {

            flowRooms.Controls.Clear(); // Clear old cards

            // Get filter values from combo boxes
            string selectedType = cmbRoomType.SelectedItem?.ToString() ?? "Any";
            string selectedPeople = cmbPeople.SelectedItem?.ToString() ?? "Any";

            //make the connection and query
            string connectionString = "Data Source=DESKTOP-RF3VHJ2;Initial Catalog=HMS-DB;Integrated Security=True;TrustServerCertificate=True";
            string query = "SELECT RoomID, RoomType, NoOfPeople, Bathroom, FB_Price, HB_Price, [A/C] FROM RoomDetails WHERE Available = 1";

            // Add conditions only if user chose specific filters
            if (selectedType != "Any")
                query += " AND RoomType = @RoomType";
            if (selectedPeople != "Any")
                query += " AND NoOfPeople = @NoOfPeople";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(query, con);

                //pass parameters only if specific filters are chosen
                if (selectedType != "Any")
                    cmd.Parameters.AddWithValue("@RoomType", selectedType);
                if (selectedPeople != "Any")
                    cmd.Parameters.AddWithValue("@NoOfPeople", selectedPeople);

                SqlDataReader reader = cmd.ExecuteReader();

                // Check if there are any rows returned
                if (!reader.HasRows)
                {
                    Label lblNoRooms = new Label();
                    lblNoRooms.Text = "No available rooms found for selected filters.";
                    lblNoRooms.Font = new Font("Segoe UI", 10, FontStyle.Italic);
                    lblNoRooms.AutoSize = true;
                    lblNoRooms.ForeColor = Color.DarkRed;
                    lblNoRooms.Location = new Point(20, 20);
                    flowRooms.Controls.Add(lblNoRooms);
                    return;
                }
                // Create room cards dynamically row by row
                while (reader.Read())
                {
                    //template for room card
                    Panel roomCard = new Panel();
                    roomCard.Size = new Size(250, 200);
                    roomCard.BorderStyle = BorderStyle.FixedSingle;
                    roomCard.BackColor = Color.WhiteSmoke;
                    roomCard.Margin = new Padding(10);

                    Label lblRoomId = new Label();
                    lblRoomId.Text = $"Room ID: {reader["RoomID"]}";
                    lblRoomId.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    lblRoomId.Location = new Point(10, 10);

                    Label lblType = new Label();
                    lblType.Text = $"Type: {reader["RoomType"]}";
                    lblType.Location = new Point(10, 35);

                    Label lblPeople = new Label();
                    lblPeople.Text = $"Capacity: {reader["NoOfPeople"]} People";
                    lblPeople.Location = new Point(10, 60);

                    Label lblBath = new Label();
                    lblBath.Text = $"Bathroom: {reader["Bathroom"]}";
                    lblBath.Location = new Point(10, 85);

                    string ac = (bool)reader["A/C"] ? "Yes" : "No";
                    Label lblAC = new Label();
                    lblAC.Text = $"A/C: {ac}";
                    lblAC.Location = new Point(10, 110);

                    Label lblFBPrice = new Label();
                    lblFBPrice.Text = $"FB Price: {reader["FB_Price"]} LKR";
                    lblFBPrice.ForeColor = Color.DarkGreen;
                    lblFBPrice.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    lblFBPrice.Location = new Point(10, 135);

                    Label lblHBPrice = new Label();
                    lblHBPrice.Text = $"HB Price: {reader["HB_Price"]} LKR";
                    lblHBPrice.ForeColor = Color.DarkBlue;
                    lblHBPrice.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    lblHBPrice.Location = new Point(10, 135);

                    Button btnBook = new Button();
                    btnBook.Text = "Book Now";
                    btnBook.Size = new Size(100, 30);
                    btnBook.Location = new Point(10, 160);
                    btnBook.Tag = new
                    {
                        RoomID = reader["RoomID"].ToString(),
                        RoomType = reader["RoomType"].ToString(),
                        FBPrice = Convert.ToDecimal(reader["FB_Price"]),
                        HBPrice = Convert.ToDecimal(reader["HB_Price"])
                    };
                    btnBook.Click += BtnBook_Click;


                    roomCard.Controls.Add(lblRoomId);
                    roomCard.Controls.Add(lblType);
                    roomCard.Controls.Add(lblPeople);
                    roomCard.Controls.Add(lblBath);
                    roomCard.Controls.Add(lblAC);
                    roomCard.Controls.Add(lblFBPrice);
                    roomCard.Controls.Add(lblFBPrice);
                    roomCard.Controls.Add(btnBook);

                    flowRooms.Controls.Add(roomCard);
                }
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        
        private void BtnBook_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            dynamic data = btn.Tag;

            string roomId = data.RoomID;
            string roomType = data.RoomType;
            decimal fbPrice = data.FBPrice;
            decimal hbPrice = data.HBPrice;

            // open booking form with selected details
            BookingForm bookingForm = new BookingForm(roomId, roomType, fbPrice, hbPrice);
            bookingForm.ShowDialog();
        }

        private void flowRooms_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            // Reload room details based on selected filters when search button is clicked
            LoadRoomDetails();
        }
    }
}
