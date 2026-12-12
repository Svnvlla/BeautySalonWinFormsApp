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
    public partial class FormappointmentAdd : Form
    {
        private readonly BeautySalonContext _context;
        private readonly Appointment _appointment;

        public FormappointmentAdd(BeautySalonContext context, int? appointmentId = null)
        {
            InitializeComponent();
            _context = context;
            if (appointmentId != null)
            {
                _appointment = _context.Appointments.FirstOrDefault(x => x.id == appointmentId);
            }
        }

        private void FormappointmentAdd_Load(object sender, EventArgs e)
        {
            if (_appointment != null)
            {
                numericUpDownAppointmentClientId.Value = _appointment.ClientId;
                numericUpDownAppointmentMasterId.Value = _appointment.MasterId;
                numericUpDownAppointmentServiceId.Value = _appointment.ServiceId;
                comboBoxAppointmentStatus.Text = _appointment.Status;
                dateTimePickerAppointmentDate.Value = DateTime.Parse(_appointment.Date);
                textBoxAppointmentStartTime.Text = _appointment.StartTime;
                textBoxAppointmentEndTime.Text = _appointment.EndTime;
                numericUpDownAppointmentBookedPrice.Value = _appointment.BookedPrice;
            }
        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void buttonResetAppointmentServiceId_Click(object sender, EventArgs e)
        {
            numericUpDownAppointmentServiceId.Value = 0;
        }

        private void buttonResetAppointmentClientId_Click(object sender, EventArgs e)
        {
            numericUpDownAppointmentClientId.Value = 0;
        }

        private void buttonResetAppointmentMasterId_Click(object sender, EventArgs e)
        {
            numericUpDownAppointmentMasterId.Value = 0;
        }

        private void buttonResetAppointmentStartTime_Click(object sender, EventArgs e)
        {
            textBoxAppointmentStartTime.Clear();
        }

        private void buttonResetAppointmentEndTime_Click(object sender, EventArgs e)
        {
            textBoxAppointmentEndTime.Clear();
        }

        private void buttonResetAppointmentBookedPrice_Click(object sender, EventArgs e)
        {
            numericUpDownAppointmentBookedPrice.Value = 0;
        }

        private void buttonCancelAppointment_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSaveAppointment_Click(object sender, EventArgs e)
        {
            if (numericUpDownAppointmentClientId.Value <= 0 ||
                numericUpDownAppointmentMasterId.Value <= 0 ||
                numericUpDownAppointmentServiceId.Value <= 0 ||
                string.IsNullOrWhiteSpace(comboBoxAppointmentStatus.Text) ||
                string.IsNullOrWhiteSpace(textBoxAppointmentStartTime.Text) ||
                string.IsNullOrWhiteSpace(textBoxAppointmentEndTime.Text))
            {
                MessageBox.Show(
                    "Заполните все обязательные поля записи.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_appointment == null)
                {
                    var appointment = new Appointment
                    {
                        ClientId = (int)numericUpDownAppointmentClientId.Value,
                        MasterId = (int)numericUpDownAppointmentMasterId.Value,
                        ServiceId = (int)numericUpDownAppointmentServiceId.Value,
                        Status = comboBoxAppointmentStatus.Text,
                        Date = dateTimePickerAppointmentDate.Value.ToShortDateString(),
                        StartTime = textBoxAppointmentStartTime.Text,
                        EndTime = textBoxAppointmentEndTime.Text,
                        BookedPrice = (int)numericUpDownAppointmentBookedPrice.Value
                    };

                    _context.Appointments.Add(appointment);
                }
                else
                {
                    _appointment.ClientId = (int)numericUpDownAppointmentClientId.Value;
                    _appointment.MasterId = (int)numericUpDownAppointmentMasterId.Value;
                    _appointment.ServiceId = (int)numericUpDownAppointmentServiceId.Value;
                    _appointment.Status = comboBoxAppointmentStatus.Text;
                    _appointment.Date = dateTimePickerAppointmentDate.Value.ToShortDateString();
                    _appointment.StartTime = textBoxAppointmentStartTime.Text;
                    _appointment.EndTime = textBoxAppointmentEndTime.Text;
                    _appointment.BookedPrice = (int)numericUpDownAppointmentBookedPrice.Value;

                    _context.Appointments.Update(_appointment);
                }

                _context.SaveChanges();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при сохранении (проверьте, существуют ли указанные ID клиента, мастера и услуги): " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dateTimePickerAppointmentDate_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
