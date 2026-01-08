
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;
using WWImpCustomers.Application.Services;
using WWImpCustomers.Application.DTOs;
using WWImpCustomers.Application.Paging;
using WWImpCustomers.Application.Queries;
using WWImpCustomers.Application.Services;

namespace WWImpCustomers.Presentation
{
    public  sealed partial class MainForm : Form
    {
        private readonly ICustomerService _service;

        private readonly TextBox _txtSearch = new() { Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        private readonly Button _btnSearch = new() { Text = "Search" };
        private readonly NumericUpDown _numPageSize = new() { Minimum = 5, Maximum = 200, Value = 25 };
        private readonly Button _btnPrev = new() { Text = "◀ Prev" };
        private readonly Button _btnNext = new() { Text = "Next ▶" };
        private readonly Label _lblPage = new() { AutoSize = true };
        private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false };
        private readonly BindingSource _binding = new();

        private int _currentPage = 1;
        private CancellationTokenSource? _cts;

        public MainForm(ICustomerService service)
        {
            _service = service;
            Text = "Wide World Importers – Customers";
            Width = 1000;
            Height = 650;

            InitializeUi();
            WireEvents();

            // Initial load
            _ = LoadPageAsync();
        }

        private void InitializeUi()
        {
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 48 };
            _txtSearch.PlaceholderText = "Search name, phone, website...";
            _txtSearch.Width = 500;

            var lblPageSize = new Label { Text = "Page size:", AutoSize = true, Left = 520, Top = 15 };
            _numPageSize.Left = 590; _numPageSize.Top = 12; _numPageSize.Width = 60;
            _btnSearch.Left = 660; _btnSearch.Top = 10;
            _btnPrev.Left = 740; _btnPrev.Top = 10;
            _btnNext.Left = 820; _btnNext.Top = 10;
            _lblPage.Left = 900; _lblPage.Top = 15;

            _txtSearch.Left = 10; _txtSearch.Top = 10;

            topPanel.Controls.AddRange(new Control[] { _txtSearch, lblPageSize, _numPageSize, _btnSearch, _btnPrev, _btnNext, _lblPage });

            // Grid columns
            _grid.DataSource = _binding;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CustomerDto.Id), HeaderText = "ID", Width = 60 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CustomerDto.Name), HeaderText = "Name", Width = 250 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CustomerDto.Phone), HeaderText = "Phone", Width = 120 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CustomerDto.Fax), HeaderText = "Fax", Width = 120 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CustomerDto.Website), HeaderText = "Website", Width = 200 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CustomerDto.Address1), HeaderText = "Address 1", Width = 200 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CustomerDto.PostalCode), HeaderText = "Postal", Width = 80 });

            var container = new Panel { Dock = DockStyle.Fill };
            container.Controls.Add(_grid);

            Controls.Add(container);
            Controls.Add(topPanel);
        }

        private void WireEvents()
        {
            _btnSearch.Click += async (_, __) =>
            {
                _currentPage = 1;
                await LoadPageAsync();
            };

            _btnPrev.Click += async (_, __) =>
            {
                if (_currentPage > 1)
                {
                    _currentPage--;
                    await LoadPageAsync();
                }
            };

            _btnNext.Click += async (_, __) =>
            {
                _currentPage++;
                await LoadPageAsync();
            };

            _numPageSize.ValueChanged += async (_, __) =>
            {
                _currentPage = 1;
                await LoadPageAsync();
            };

            // Optional: press Enter to search
            _txtSearch.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _currentPage = 1;
                    await LoadPageAsync();
                }
            };
        }

        private async Task LoadPageAsync()
        {
            try
            {
                _cts?.Cancel();
                _cts = new CancellationTokenSource();

                var query = new CustomerQuery
                {
                    SearchText = _txtSearch.Text,
                    Page = new PageRequest(_currentPage, (int)_numPageSize.Value)
                };

                var result = await _service.SearchAsync(query, _cts.Token);

                // Clamp page if we moved past total pages (e.g., as filters changed)
                if (_currentPage > result.TotalPages && result.TotalPages > 0)
                {
                    _currentPage = result.TotalPages;
                    query = new CustomerQuery
                    {
                        SearchText = _txtSearch.Text,
                        Page = new PageRequest(_currentPage, (int)_numPageSize.Value)
                    };
                    result = await _service.SearchAsync(query, _cts.Token);
                }

                _binding.DataSource = result.Items;
                _lblPage.Text = $"Page {result.PageNumber}/{Math.Max(1, result.TotalPages)}  •  {result.TotalCount} customers";

                _btnPrev.Enabled = _currentPage > 1;
                _btnNext.Enabled = _currentPage < Math.Max(1, result.TotalPages);
            }
            catch (OperationCanceledException)
            {
                // Swallow: a newer request superseded this one
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Failed to load customers.\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
    }
}
