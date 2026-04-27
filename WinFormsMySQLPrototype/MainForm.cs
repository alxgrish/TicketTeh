using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;

namespace WinFormsMySQLPrototype
{
    public partial class MainForm : Form
    {
        private string connectionString = "Server=localhost;Database=testdb;User=root;Password=yourpassword;";
        
        private DataGridView dataGridView;
        private Button loadButton;
        private Button addButton;
        private TextBox nameTextBox;
        private Label nameLabel;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "WinForms MySQL Prototype";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Создаем DataGridView для отображения данных
            dataGridView = new DataGridView
            {
                Location = new System.Drawing.Point(20, 80),
                Size = new System.Drawing.Size(740, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };

            // Создаем метку и поле для ввода имени
            nameLabel = new Label
            {
                Text = "Имя:",
                Location = new System.Drawing.Point(20, 20),
                AutoSize = true
            };

            nameTextBox = new TextBox
            {
                Location = new System.Drawing.Point(70, 17),
                Size = new System.Drawing.Size(200, 23)
            };

            // Кнопка загрузки данных
            loadButton = new Button
            {
                Text = "Загрузить данные",
                Location = new System.Drawing.Point(20, 50),
                Size = new System.Drawing.Size(120, 30)
            };
            loadButton.Click += LoadButton_Click;

            // Кнопка добавления записи
            addButton = new Button
            {
                Text = "Добавить запись",
                Location = new System.Drawing.Point(150, 50),
                Size = new System.Drawing.Size(120, 30)
            };
            addButton.Click += AddButton_Click;

            // Добавляем элементы на форму
            Controls.Add(dataGridView);
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(loadButton);
            Controls.Add(addButton);
        }

        private async void LoadButton_Click(object? sender, EventArgs e)
        {
            try
            {
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void AddButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Введите имя!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await AddRecordAsync(nameTextBox.Text);
                nameTextBox.Clear();
                await LoadDataAsync();
                MessageBox.Show("Запись успешно добавлена!", "Успех", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении записи: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = "SELECT id, name, created_at FROM users ORDER BY id DESC";
            using var command = new MySqlCommand(query, connection);
            using var adapter = new MySqlDataAdapter(command);
            
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            dataGridView.DataSource = dataTable;
        }

        private async System.Threading.Tasks.Task AddRecordAsync(string name)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string query = "INSERT INTO users (name, created_at) VALUES (@name, NOW())";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", name);

            await command.ExecuteNonQueryAsync();
        }
    }
}
