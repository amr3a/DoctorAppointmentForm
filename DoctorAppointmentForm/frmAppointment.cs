using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Windows.Forms;

namespace DoctorAppointmentForm
{
    public partial class frmAppointment : Form
    {
        private readonly static  HttpClient client = new HttpClient();

        public frmAppointment()
        {
            InitializeComponent();
        }
        private void ShowMessageBox(String Title, String Description, MessageBoxIcon Icon)
        {
            MessageBox.Show(Description, Title, MessageBoxButtons.OK, Icon);
        }
        private void CheckTelegramResponse(string jsonResponse)
        {
            JObject json = JObject.Parse(jsonResponse);
            bool isSuccess = (bool)json["ok"];
            string description = (string)json["description"];

            if (isSuccess)
            {
                ShowMessageBox("Confirmed",
                    "Your Information Was Sent Successfully.",
                    MessageBoxIcon.Information);
            }
            else
            {
                ShowMessageBox("Error",
                    description,
                    MessageBoxIcon.Error);
            }
        }
        private async Task SendMessageToTelegram(String message)
        {
            String token = "9280969386:AAGWuAWs0TSt0N4PVRI5sz9ZYLqhU6l3nN4";
            String chatID = "7270591112";

            string url = $"https://api.telegram.org/bot{token}/sendMessage";

            Dictionary<string, string> data = new Dictionary<string, string>
            {
                { "chat_id", chatID },
                 { "text", message }
            };

            FormUrlEncodedContent content = new FormUrlEncodedContent(data);
            try
            {
                HttpResponseMessage respone = await client.PostAsync(url, content);

                respone.EnsureSuccessStatusCode();
                string jsonResponse = await respone.Content.ReadAsStringAsync();
                CheckTelegramResponse(jsonResponse);
            }
            catch
            {
                ShowMessageBox("Error",
                    "Error Occured While Sending Your Booking,\nPlease Try Again Or Contact The Doctor.",
                    MessageBoxIcon.Error);
            }
        }
        private void LoadDataFromFileIntoCmbDoctor(String fileName)
        {
            cmbDoctor.Items.Clear();
            string FilePath = @"..\..\Data\" + fileName + ".txt";
            using (StreamReader reader = new StreamReader(FilePath))
            {
                string Line;
                while ((Line = reader.ReadLine()) != null)
                {
                    cmbDoctor.Items.Add(Line.Trim());
                }


            }

        }
        private string GetBookingMessage()
        {
            string message =
                "NEW APPOINTMENT BOOKING\n" +
                 "━━━━━━━━━━━━━━━━━━\n" +

                    "Patient Information\n" +
                    "Name: " + txtPatientName.Text + "\n" +
                    "Phone: " + txtPhoneNumber.Text + "\n\n" +

                    "Appointment Details\n" +
                    "Specialty: " + cmbSpecialty.SelectedItem.ToString() + "\n" +
                    "Doctor: " + cmbDoctor.SelectedItem.ToString() + "\n" +
                    "Date: " + dtmDate.Value.ToString("dd MMMM yyyy") + "\n" +
                    "Time: " + cmbTime.SelectedItem.ToString() + "\n\n" +

                   "Additional Notes\n" +
                        (string.IsNullOrWhiteSpace(txtNotes.Text) ? "No additional notes." : txtNotes.Text) +

                "\n━━━━━━━━━━━━━━━━━━\n\n Thank you";


            return message;
        }
        void LoadDefualtData()
        {
            txtPatientName.Select();
            txtNotes.Text = "";
            txtPatientName.Text = "";
            txtPhoneNumber.Text = "";
            cmbSpecialty.SelectedItem = cmbSpecialty.Items[0];
            cmbTime.SelectedItem = cmbTime.Items[0];
            dtmDate.MinDate = DateTime.Today;
            dtmDate.Value = DateTime.Today;
        }
        private void frmAppointment_Load(object sender, EventArgs e)
        {
            LoadDefualtData();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadDefualtData();
        }

        private void cmbSpecialty_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDoctor.Text = "";
            LoadDataFromFileIntoCmbDoctor(cmbSpecialty.SelectedItem.ToString());
            cmbDoctor.SelectedItem = cmbDoctor.Items[0];
        }

        private async void btnBookAppointment_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are You Sure You Want To Complete This Operation", "Confirmation",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (result == DialogResult.OK)
            {
                try
                {
                    await SendMessageToTelegram(GetBookingMessage());
                }
                catch
                {
                    ShowMessageBox("Error",
                        "Check Your Internet Connection,\nWe Couldn`t Connect Telegram Server.",
                        MessageBoxIcon.Error);
                }
            }
        }
        private void ValidatingTextBox(object sender, CancelEventArgs e)
        {
            TextBox txtBox = (TextBox)sender;
            if (string.IsNullOrEmpty(txtBox.Text))
            {
              
                txtBox.Focus();
                errErorrProvider.SetError(txtBox, "You Should Enter Your " + txtBox.Tag.ToString());
            }
            else
            {
             
                errErorrProvider.SetError(txtBox, "");
            }
        }
    }
}
