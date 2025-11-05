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
    public partial class BookingForm : Form
    {
        private string _roomID;
        private decimal _fbPrice;
        private decimal _hbPrice;
        private string _roomType;

        public BookingForm(string roomID, string roomType, decimal fbPrice, decimal hbPrice)
        {
            InitializeComponent();

            _roomID = roomID;
            _roomType = roomType;
            _fbPrice = fbPrice;
            _hbPrice = hbPrice;

            lblRoomID.Text = roomID;
            lblRoomType.Text = roomType;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void BookingForm_Load(object sender, EventArgs e)
        {
            cmbBoardType.Items.Add("Full Board");
            cmbBoardType.Items.Add("Half Board");
            cmbBoardType.SelectedIndex = 0;

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            DateTime checkIn = dtCheckIn.Value;
            DateTime checkOut = dtCheckOut.Value;

            int days = (checkOut - checkIn).Days;
            if (days <= 0)
            {
                MessageBox.Show("Check-out date must be after check-in date.");
                return;
            }

            decimal pricePerDay = 0;

            

            if (cmbBoardType.Text == "Full Board")
                pricePerDay = _fbPrice;
            else if (cmbBoardType.Text == "Half Board")
                pricePerDay = _hbPrice;

            decimal total = pricePerDay * days;
            lblTotalPrice.Text = total.ToString();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-RF3VHJ2;Initial Catalog=HMS-DB;Integrated Security=True;TrustServerCertificate=True"))
            {
                con.Open();

                //add customer data to customer table
                string insertCustomer = @"INSERT INTO CustomerDetails (FullName, PhoneNumber, Email, NIC_Passport)
                                  VALUES (@Name, @Phone, @Email, @NIC);
                                  SELECT SCOPE_IDENTITY();";
                SqlCommand cmdCust = new SqlCommand(insertCustomer, con);
                cmdCust.Parameters.AddWithValue("@Name", txtCustomerName.Text);
                cmdCust.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmdCust.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmdCust.Parameters.AddWithValue("@NIC", txtNIC.Text);

                int customerId = Convert.ToInt32(cmdCust.ExecuteScalar());

                // add booking data to booking table
                string insertBooking = @"INSERT INTO Booking (CustomerID, RoomID, CheckInDate, CheckOutDate, BoardType, TotalPrice)
                                 VALUES (@CustomerID, @RoomID, @CheckIn, @CheckOut, @BoardType, @TotalPrice)";
                SqlCommand cmdBook = new SqlCommand(insertBooking, con);
                cmdBook.Parameters.AddWithValue("@CustomerID", customerId);
                cmdBook.Parameters.AddWithValue("@RoomID", lblRoomID.Text);
                cmdBook.Parameters.AddWithValue("@CheckIn", dtCheckIn.Value);
                cmdBook.Parameters.AddWithValue("@CheckOut", dtCheckOut.Value);
                cmdBook.Parameters.AddWithValue("@BoardType", cmbBoardType.Text);
                cmdBook.Parameters.AddWithValue("@TotalPrice", decimal.Parse(lblTotalPrice.Text));

                cmdBook.ExecuteNonQuery();

                //Mark room as unavailable
                SqlCommand cmdUpdate = new SqlCommand("UPDATE RoomDetails SET Available = 0 WHERE RoomID = @RoomID", con);
                cmdUpdate.Parameters.AddWithValue("@RoomID", lblRoomID.Text);
                cmdUpdate.ExecuteNonQuery();

                MessageBox.Show("Booking confirmed successfully!");
                this.Close();
            }
        }
    }
}
