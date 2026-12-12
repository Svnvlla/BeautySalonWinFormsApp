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
    public partial class FormServiceAdd : Form
    {
        private readonly BeautySalonContext _context;
        private readonly Service _service;

        public FormServiceAdd(BeautySalonContext context, int? serviceId = null)
        {
            InitializeComponent();
            _context = context;
            if (serviceId != null)
            {
                _service = _context.Services.FirstOrDefault(x => x.id == serviceId);
            }
        }

        private void FormServiceAdd_Load(object sender, EventArgs e)
        {
            if (_service != null)
            {
                textBoxTitle.Text = _service.Title;
                textBoxDescription.Text = _service.Description;
                numericUpDownPrice.Value = _service.Price;
                numericUpDownDuration.Value = _service.Duration;
            }
        }

        private void numericUpDownPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelDuration_Click(object sender, EventArgs e)
        {

        }

        private void labelDescription_Click(object sender, EventArgs e)
        {

        }

        private void labelPrice_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDownPrice_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBoxDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text) ||
                string.IsNullOrWhiteSpace(textBoxDescription.Text) ||
                numericUpDownPrice.Value <= 0 ||
                numericUpDownDuration.Value <= 0)
            {
                MessageBox.Show(
                    "Заполните все обязательные поля услуги (стоимость и длительность должны быть больше 0).",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_service == null)
            {
                var service = new Service
                {
                    Title = textBoxTitle.Text,
                    Description = textBoxDescription.Text,
                    Price = (int)numericUpDownPrice.Value,
                    Duration = (int)numericUpDownDuration.Value
                };

                _context.Services.Add(service);
            }
            else
            {
                _service.Title = textBoxTitle.Text;
                _service.Description = textBoxDescription.Text;
                _service.Price = (int)numericUpDownPrice.Value;
                _service.Duration = (int)numericUpDownDuration.Value;

                _context.Services.Update(_service);
            }

            _context.SaveChanges();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ButtonResetTitle_Click(object sender, EventArgs e)
        {
            textBoxTitle.Clear();
        }

        private void ButtonResetDescription_Click(object sender, EventArgs e)
        {
            textBoxDescription.Clear();
        }

        private void ButtonResetPrice_Click(object sender, EventArgs e)
        {
            numericUpDownPrice.Value = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            numericUpDownDuration.Value = 0;
        }

        private void FormServiceAdd_Load_1(object sender, EventArgs e)
        {
            if (_service != null)
            {
                textBoxTitle.Text = _service.Title;
                textBoxDescription.Text = _service.Description;
                numericUpDownPrice.Value = _service.Price;
                numericUpDownDuration.Value = _service.Duration;
            }
        }
    }
}
