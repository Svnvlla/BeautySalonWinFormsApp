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
    public partial class FormMasterAdd : Form
    {
        private readonly BeautySalonContext _context;
        private readonly Master _master;

        public FormMasterAdd(BeautySalonContext context, int? masterId = null)
        {
            InitializeComponent();
            _context = context;
            if (masterId != null)
            {
                _master = _context.Masters.FirstOrDefault(x => x.id == masterId);
            }
        }

        private void labelMasterSurname_Click(object sender, EventArgs e)
        {

        }

        private void FormMasterAdd_Load(object sender, EventArgs e)
        {
            if (_master != null)
            {
                textBoxMasterFirstName.Text = _master.FirstName;
                textBoxMasterSurname.Text = _master.Surname;
                textBoxMasterPatronymic.Text = _master.Patronymic;
                textBoxMasterSpecialization.Text = _master.Specialization;
                textBoxMasterPhoneNumber.Text = _master.PhoneNumber;
            }
        }

        private void buttonResetMasterFirstName_Click(object sender, EventArgs e)
        {
            textBoxMasterFirstName.Clear();
        }

        private void buttonResetMasterSurname_Click(object sender, EventArgs e)
        {
            textBoxMasterSurname.Clear();
        }

        private void buttonResetMasterPatronymic_Click(object sender, EventArgs e)
        {
            textBoxMasterPatronymic.Clear();
        }

        private void buttonResetMasterSpecialization_Click(object sender, EventArgs e)
        {
            textBoxMasterSpecialization.Clear();
        }

        private void buttonResetMasterPhoneNumber_Click(object sender, EventArgs e)
        {
            textBoxMasterPhoneNumber.Clear();
        }

        private void buttonCancelMaster_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSaveMaster_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxMasterFirstName.Text) ||
                string.IsNullOrWhiteSpace(textBoxMasterSurname.Text) ||
                string.IsNullOrWhiteSpace(textBoxMasterSpecialization.Text) ||
                string.IsNullOrWhiteSpace(textBoxMasterPhoneNumber.Text))
            {
                MessageBox.Show(
                    "Заполните все обязательные поля мастера.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_master == null)
            {
                var master = new Master
                {
                    FirstName = textBoxMasterFirstName.Text,
                    Surname = textBoxMasterSurname.Text,
                    Patronymic = textBoxMasterPatronymic.Text,
                    Specialization = textBoxMasterSpecialization.Text,
                    PhoneNumber = textBoxMasterPhoneNumber.Text
                };

                _context.Masters.Add(master);
            }
            else
            {
                _master.FirstName = textBoxMasterFirstName.Text;
                _master.Surname = textBoxMasterSurname.Text;
                _master.Patronymic = textBoxMasterPatronymic.Text;
                _master.Specialization = textBoxMasterSpecialization.Text;
                _master.PhoneNumber = textBoxMasterPhoneNumber.Text;

                _context.Masters.Update(_master);
            }

            _context.SaveChanges();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
