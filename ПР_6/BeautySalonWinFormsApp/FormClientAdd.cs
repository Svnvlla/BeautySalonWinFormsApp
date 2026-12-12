using BeautySalonWinFormsApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BeautySalonWinFormsApp
{
    public partial class FormClientAdd : Form
    {
        private readonly BeautySalonContext _context;
        private readonly Client _client;

        public FormClientAdd(BeautySalonContext context, int? clientId = null)
        {
            InitializeComponent();
            _context = context;
            if (clientId != null)
            {
                _client = _context.Clients.FirstOrDefault(x => x.id == clientId);
            }
        }

        private void FormClientAdd_Load(object sender, EventArgs e)
        {
            if (_client != null)
            {
                textBoxClientFirstName.Text = _client.FirstName;
                textBoxClientSurname.Text = _client.Surname;
                textBoxClientPatronymic.Text = _client.Patronymic;
                textBoxClientPhoneNumber.Text = _client.PhoneNumber;
                comboBoxClientGender.Text = _client.Gender;
                dateTimePickerClientDateBirth.Value = DateTime.Parse(_client.BirthDate);
            }
        }

        private void labelMasterFirstName_Click(object sender, EventArgs e)
        {

        }

        private void labelClientPatronymic_Click(object sender, EventArgs e)
        {

        }

        private void buttonResetClientFirstName_Click(object sender, EventArgs e)
        {
            textBoxClientFirstName.Clear();
        }

        private void buttonResetClientSurname_Click(object sender, EventArgs e)
        {
            textBoxClientSurname.Clear();
        }

        private void buttonResetClientPatronymic_Click(object sender, EventArgs e)
        {
            textBoxClientPatronymic.Clear();
        }

        private void buttonResetClientPhoneNumber_Click(object sender, EventArgs e)
        {
            textBoxClientPhoneNumber.Clear();
        }

        private void buttonResetClientGender_Click(object sender, EventArgs e)
        {
        }

        private void buttonCancelClient_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormClientAdd_Load_1(object sender, EventArgs e)
        {
            if (_client != null)
            {
                textBoxClientFirstName.Text = _client.FirstName;
                textBoxClientSurname.Text = _client.Surname;
                textBoxClientPatronymic.Text = _client.Patronymic;
                textBoxClientPhoneNumber.Text = _client.PhoneNumber;
                comboBoxClientGender.Text = _client.Gender;
                dateTimePickerClientDateBirth.Value = DateTime.Parse(_client.BirthDate);
            }
        }

        private void buttonSaveClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxClientFirstName.Text) ||
                string.IsNullOrWhiteSpace(textBoxClientSurname.Text) ||
                string.IsNullOrWhiteSpace(textBoxClientPhoneNumber.Text) ||
                string.IsNullOrWhiteSpace(comboBoxClientGender.Text))
            {
                MessageBox.Show(
                    "Заполните все обязательные поля клиента.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (comboBoxClientGender.Text != "Женский" && comboBoxClientGender.Text != "Мужской")
            {
                MessageBox.Show("Выберите пол из списка: Женский или Мужской.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_client == null)
            {
                var client = new Client
                {
                    FirstName = textBoxClientFirstName.Text,
                    Surname = textBoxClientSurname.Text,
                    Patronymic = textBoxClientPatronymic.Text,
                    PhoneNumber = textBoxClientPhoneNumber.Text,
                    Gender = comboBoxClientGender.Text,
                    BirthDate = dateTimePickerClientDateBirth.Value.ToShortDateString()
                };

                _context.Clients.Add(client);
            }
            else
            {
                _client.FirstName = textBoxClientFirstName.Text;
                _client.Surname = textBoxClientSurname.Text;
                _client.Patronymic = textBoxClientPatronymic.Text;
                _client.PhoneNumber = textBoxClientPhoneNumber.Text;
                _client.Gender = comboBoxClientGender.Text;
                _client.BirthDate = dateTimePickerClientDateBirth.Value.ToShortDateString();

                _context.Clients.Update(_client);
            }

            _context.SaveChanges();

            this.DialogResult = DialogResult.OK;
            this.Close();

        }
    }
}
