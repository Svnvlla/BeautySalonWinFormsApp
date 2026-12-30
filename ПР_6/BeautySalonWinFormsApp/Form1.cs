using BeautySalonWinFormsApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BeautySalonWinFormsApp
{
    public partial class FormBeautySalon : Form
    {
        private BeautySalonContext _context = new BeautySalonContext();

        public FormBeautySalon()
        {
            InitializeComponent();
            LoadSearchComboBoxes();
            _context = new BeautySalonContext();
            _context.Database.EnsureCreated();
            dataGridViewServices.AutoGenerateColumns = false;
            dataGridViewMasters.AutoGenerateColumns = false;
            dataGridViewClients.AutoGenerateColumns = false;
            dataGridViewAppointments.AutoGenerateColumns = false;
            LoadServices();
            LoadMasters();
            LoadClients();
            LoadAppointments();
        }

        private void LoadSearchComboBoxes()
        {
            var clientList = new List<Client> { new Client { id = 0, Surname = "(Все)" } };
            clientList.AddRange(_context.Clients.ToList());
            comboBoxSearchClient.DataSource = clientList;
            comboBoxSearchClient.DisplayMember = "Surname";
            comboBoxSearchClient.ValueMember = "id";

            var masterList = new List<Master> { new Master { id = 0, Surname = "(Все)" } };
            masterList.AddRange(_context.Masters.ToList());
            comboBoxSearchMaster.DataSource = masterList;
            comboBoxSearchMaster.DisplayMember = "Surname";
            comboBoxSearchMaster.ValueMember = "id";

            var serviceList = new List<Service> { new Service { id = 0, Title = "(Все)" } };
            serviceList.AddRange(_context.Services.ToList());
            comboBoxSearchService.DataSource = serviceList;
            comboBoxSearchService.DisplayMember = "Title";
            comboBoxSearchService.ValueMember = "id";
        }
        private void LoadServices()
        {
            dataGridViewServices.DataSource = _context.Services.ToList();
        }
        private void LoadMasters()
        {
            dataGridViewMasters.DataSource = _context.Masters.ToList();
        }
        private void LoadClients()
        {
            dataGridViewClients.DataSource = _context.Clients.ToList();
        }
        private void LoadAppointments()
        {
            dataGridViewAppointments.DataSource = _context.Appointments
                .Include(a => a.Client)
                .Include(a => a.Master)
                .Include(a => a.Service)
                .ToList();
        }


        ~FormBeautySalon()
        {
            _context.Dispose();
        }
        private void menuItemExit_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void buttonAddService_Click(object sender, EventArgs e)
        {
            var form = new FormServiceAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadServices();
            }
        }

        private void labelSearchServiceTitle_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSearchServiceTitle_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonSearchService_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.Services.AsQueryable();

                if (!string.IsNullOrWhiteSpace(textBoxSearchServiceTitle.Text))
                {
                    query = query.Where(s => s.Title == textBoxSearchServiceTitle.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchServiceDescription.Text))
                {
                    query = query.Where(s => s.Description == textBoxSearchServiceDescription.Text);
                }

                if (numericUpDownSearchServicePrice.Value > 0)
                {
                    query = query.Where(s => s.Price == (int)numericUpDownSearchServicePrice.Value);
                }

                if (numericUpDownSearchServiceDuration.Value > 0)
                {
                    query = query.Where(s => s.Duration == (int)numericUpDownSearchServiceDuration.Value);
                }

                dataGridViewServices.DataSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при выполнении поиска: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dataGridViewServices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var service = (Service)dataGridViewServices.Rows[e.RowIndex].DataBoundItem;

            if (dataGridViewServices.Columns[e.ColumnIndex].Name == "ButtonEdit")
            {
                var form = new FormServiceAdd(_context, service.id);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadServices();
                }
            }

            if (dataGridViewServices.Columns[e.ColumnIndex].Name == "ButtonDelete")
            {
                _context.Services.Remove(service);
                _context.SaveChanges();
                LoadServices();
            }
        }

        private void MenuItemHelp_Click(object sender, EventArgs e)
        {

        }

        private void MenuItemAbout_Click(object sender, EventArgs e)
        {
            var form = new FormAbout();
            form.ShowDialog();
        }

        private void MenuItemExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonDeleteMaster_Click(object sender, EventArgs e)
        {

        }

        private void tabPageServices_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePickerSearchClientBirthDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewAppointments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var appointment = (Appointment)dataGridViewAppointments.Rows[e.RowIndex].DataBoundItem;

            if (dataGridViewAppointments.Columns[e.ColumnIndex].Name == "buttonEditAppointmentColumn")
            {
                var form = new FormappointmentAdd(_context, appointment.id);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadAppointments();
                }
            }

            if (dataGridViewAppointments.Columns[e.ColumnIndex].Name == "buttonDeleteAppointmentColumn")
            {
                _context.Appointments.Remove(appointment);
                _context.SaveChanges();
                LoadAppointments();
            }
        }

        private void buttonAddMaster_Click(object sender, EventArgs e)
        {
            var form = new FormMasterAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadMasters();
            }
        }

        private void buttonAddClient_Click(object sender, EventArgs e)
        {
            var form = new FormClientAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadClients();
            }
        }

        private void buttonAddAppointment_Click(object sender, EventArgs e)
        {
            var form = new FormappointmentAdd(_context);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadAppointments();
            }
        }

        private void buttonResetMasterFirstName_Click(object sender, EventArgs e)
        {
            textBoxSearchMasterFirstName.Clear();
        }

        private void buttonResetMasterLastName_Click(object sender, EventArgs e)
        {
            textBoxSearchMasterLastName.Clear();
        }

        private void buttonResetMasterPatronymic_Click(object sender, EventArgs e)
        {
            textBoxSearchMasterPatronymic.Clear();
        }

        private void buttonResetMasterSpecialization_Click(object sender, EventArgs e)
        {
            textBoxSearchMasterSpecialization.Clear();
        }

        private void buttonResetMasterPhone_Click(object sender, EventArgs e)
        {
            textBoxSearchMasterPhone.Clear();
        }

        private void buttonResetClientFirstName_Click(object sender, EventArgs e)
        {
            textBoxSearchClientFirstName.Clear();
        }

        private void buttonResetClientSurname_Click(object sender, EventArgs e)
        {
            textBoxSearchClientSurname.Clear();
        }

        private void buttonResetClientPatronymic_Click(object sender, EventArgs e)
        {
            textBoxSearchClientPatronymic.Clear();
        }

        private void buttonResetClientPhoneNumber_Click(object sender, EventArgs e)
        {
            textBoxSearchClientPhoneNumber.Clear();
        }

        private void buttonResetAppointmentClientId_Click(object sender, EventArgs e)
        {
            numericUpDownSearchAppointmentClientId.Value = 0;
        }

        private void buttonResetAppointmentMasterId_Click(object sender, EventArgs e)
        {
            numericUpDownSearchAppointmentMasterId.Value = 0;
        }

        private void buttonResetAppointmentServiceId_Click(object sender, EventArgs e)
        {
            numericUpDownSearchAppointmentServiceId.Value = 0;
        }

        private void tabPageClients_Click(object sender, EventArgs e)
        {

        }

        private void MenuItemFile_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonResetSearchServiceTitle_Click(object sender, EventArgs e)
        {
            textBoxSearchServiceTitle.Clear();
        }

        private void buttonResetSearchServiceDescription_Click(object sender, EventArgs e)
        {
            textBoxSearchServiceDescription.Clear();
        }

        private void buttonResetService_Click(object sender, EventArgs e)
        {
            textBoxSearchServiceTitle.Clear();
            textBoxSearchServiceDescription.Clear();
            numericUpDownSearchServicePrice.Value = 0;
            numericUpDownSearchServiceDuration.Value = 0;
            LoadServices();
        }

        private void buttonResetMaster_Click_Click(object sender, EventArgs e)
        {
            textBoxSearchMasterFirstName.Clear();
            textBoxSearchMasterLastName.Clear();
            textBoxSearchMasterPatronymic.Clear();
            textBoxSearchMasterSpecialization.Clear();
            textBoxSearchMasterPhone.Clear();
            LoadMasters();
        }

        private void buttonResetClient_Click_Click(object sender, EventArgs e)
        {
            textBoxSearchClientFirstName.Clear();
            textBoxSearchClientSurname.Clear();
            textBoxSearchClientPatronymic.Clear();
            textBoxSearchClientPhoneNumber.Clear();
            comboBoxSearchClientGender.SelectedIndex = -1;
            dateTimePickerSearchClientBirthDate.Value = DateTime.Now;
            LoadClients();
        }

        private void buttonResetAppointment_Click_Click(object sender, EventArgs e)
        {
            comboBoxSearchClient.SelectedIndex = 0;
            comboBoxSearchMaster.SelectedIndex = 0;
            comboBoxSearchService.SelectedIndex = 0;
            comboBoxSearchAppointmentStatus.SelectedIndex = -1;
            dateTimePickerSearchAppointmentDate.Value = DateTime.Now;
            numericUpDownSearchAppointmentPrice.Value = 0;
            LoadAppointments();
        }

        private void buttonSearchMaster_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.Masters.AsQueryable();

                if (!string.IsNullOrWhiteSpace(textBoxSearchMasterFirstName.Text))
                {
                    query = query.Where(m => m.FirstName == textBoxSearchMasterFirstName.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchMasterLastName.Text))
                {
                    query = query.Where(m => m.Surname == textBoxSearchMasterLastName.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchMasterPatronymic.Text))
                {
                    query = query.Where(m => m.Patronymic == textBoxSearchMasterPatronymic.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchMasterSpecialization.Text))
                {
                    query = query.Where(m => m.Specialization == textBoxSearchMasterSpecialization.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchMasterPhone.Text))
                {
                    query = query.Where(m => m.PhoneNumber == textBoxSearchMasterPhone.Text);
                }

                dataGridViewMasters.DataSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при выполнении поиска: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dataGridViewMasters_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var master = (Master)dataGridViewMasters.Rows[e.RowIndex].DataBoundItem;

            if (dataGridViewMasters.Columns[e.ColumnIndex].Name == "buttonEditMasterColumn")
            {
                var form = new FormMasterAdd(_context, master.id);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadMasters();
                }
            }

            if (dataGridViewMasters.Columns[e.ColumnIndex].Name == "buttonDeleteMasterColumn")
            {
                _context.Masters.Remove(master);
                _context.SaveChanges();
                LoadMasters();
            }
        }

        private void buttonSearchAppointment_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.Appointments
                    .Include(a => a.Client)
                    .Include(a => a.Master)
                    .Include(a => a.Service)
                    .AsQueryable();

                int selectedClientId = comboBoxSearchClient.SelectedValue != null ? (int)comboBoxSearchClient.SelectedValue : 0;
                int selectedMasterId = comboBoxSearchMaster.SelectedValue != null ? (int)comboBoxSearchMaster.SelectedValue : 0;
                int selectedServiceId = comboBoxSearchService.SelectedValue != null ? (int)comboBoxSearchService.SelectedValue : 0;

                if (selectedClientId > 0)
                {
                    query = query.Where(a => a.ClientId == selectedClientId);
                }

                if (selectedMasterId > 0)
                {
                    query = query.Where(a => a.MasterId == selectedMasterId);
                }

                if (selectedServiceId > 0)
                {
                    query = query.Where(a => a.ServiceId == selectedServiceId);
                }

                if (!string.IsNullOrWhiteSpace(comboBoxSearchAppointmentStatus.Text))
                {
                    query = query.Where(a => a.Status == comboBoxSearchAppointmentStatus.Text);
                }

                if (dateTimePickerSearchAppointmentDate.Value.Date != DateTime.Today)
                {
                    query = query.Where(a => a.Date == dateTimePickerSearchAppointmentDate.Value.ToShortDateString());
                }

                if (numericUpDownSearchAppointmentPrice.Value > 0)
                {
                    query = query.Where(a => a.BookedPrice == (int)numericUpDownSearchAppointmentPrice.Value);
                }

                dataGridViewAppointments.DataSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при выполнении поиска: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void buttonSearchClient_Click(object sender, EventArgs e)
        {
            try
            {
                var query = _context.Clients.AsQueryable();

                if (!string.IsNullOrWhiteSpace(textBoxSearchClientFirstName.Text))
                {
                    query = query.Where(c => c.FirstName == textBoxSearchClientFirstName.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchClientSurname.Text))
                {
                    query = query.Where(c => c.Surname == textBoxSearchClientSurname.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchClientPatronymic.Text))
                {
                    query = query.Where(c => c.Patronymic == textBoxSearchClientPatronymic.Text);
                }

                if (!string.IsNullOrWhiteSpace(textBoxSearchClientPhoneNumber.Text))
                {
                    query = query.Where(c => c.PhoneNumber == textBoxSearchClientPhoneNumber.Text);
                }

                if (!string.IsNullOrWhiteSpace(comboBoxSearchClientGender.Text))
                {
                    query = query.Where(c => c.Gender == comboBoxSearchClientGender.Text);
                }

                if (dateTimePickerSearchClientBirthDate.Value.Date != DateTime.Today)
                {
                    query = query.Where(c => c.BirthDate == dateTimePickerSearchClientBirthDate.Value.ToShortDateString());
                }

                dataGridViewClients.DataSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при выполнении поиска: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void dataGridViewClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var client = (Client)dataGridViewClients.Rows[e.RowIndex].DataBoundItem;

            if (dataGridViewClients.Columns[e.ColumnIndex].Name == "buttonEditClientColumn")
            {
                var form = new FormClientAdd(_context, client.id);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadClients();
                }
            }

            if (dataGridViewClients.Columns[e.ColumnIndex].Name == "buttonDeleteClientColumn")
            {
                _context.Clients.Remove(client);
                _context.SaveChanges();
                LoadClients();
            }
        }

        private void dataGridViewAppointments_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _context != null)
            {
                _context.SaveChanges();
            }
        }

        private void dataGridViewClients_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && _context != null)
            {
                _context.SaveChanges();
            }
        }

        private void groupBoxSearchService_Enter(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItemStatistics_Click(object sender, EventArgs e)
        {
            var form = new FormChart(_context);
            form.ShowDialog();
        }

        private void toolStripMenuItemReports_Click(object sender, EventArgs e)
        {
            var form = new FormReport(_context);
            form.ShowDialog();

        }

        private void menuItemReportMaster_Click(object sender, EventArgs e)
        {
            var form = new FormReport(_context);
            form.ShowDialog();
        }

        private void menuItemReportPriceList_Click(object sender, EventArgs e)
        {
            FormReport.GeneratePriceList(_context);
        }

        private void menuItemCompletedRevenue_Click(object sender, EventArgs e)
        {
            FormReport.GenerateRevenueReport(_context);
        }
    }
}