
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace WWImpCustomers.Presentation
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblPageSizeHeader;
        private System.Windows.Forms.NumericUpDown numPageSize;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.DataGridView gridCustomers;
        private System.Windows.Forms.BindingSource bindingCustomers;

        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFax;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWebsite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPostal;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
                bindingCustomers?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelTop = new System.Windows.Forms.Panel();
            txtSearch = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            lblPageSizeHeader = new System.Windows.Forms.Label();
            numPageSize = new System.Windows.Forms.NumericUpDown();
            btnPrev = new System.Windows.Forms.Button();
            btnNext = new System.Windows.Forms.Button();
            lblPage = new System.Windows.Forms.Label();
            panelBody = new System.Windows.Forms.Panel();
            gridCustomers = new System.Windows.Forms.DataGridView();
            bindingCustomers = new System.Windows.Forms.BindingSource(components);

            colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colWebsite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colAddress1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colPostal = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)numPageSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingCustomers).BeginInit();
            SuspendLayout();

            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1000, 650);
            Text = "Wide World Importers – Customers";

            // 
            // panelTop
            // 
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Height = 52;
            panelTop.Padding = new System.Windows.Forms.Padding(8);
            panelTop.BackColor = System.Drawing.SystemColors.Control;
            Controls.Add(panelTop);

            // 
            // txtSearch
            // 
            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.Location = new System.Drawing.Point(12, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search name, phone, website...";
            txtSearch.Size = new System.Drawing.Size(520, 23);

            // 
            // lblPageSizeHeader
            // 
            lblPageSizeHeader.AutoSize = true;
            lblPageSizeHeader.Location = new System.Drawing.Point(540, 16);
            lblPageSizeHeader.Name = "lblPageSizeHeader";
            lblPageSizeHeader.Text = "Page size:";

            // 
            // numPageSize
            // 
            numPageSize.Location = new System.Drawing.Point(602, 12);
            numPageSize.Minimum = 5;
            numPageSize.Maximum = 200;
            numPageSize.Value = 25;
            numPageSize.Width = 60;

            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(670, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(70, 27);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;

            // 
            // btnPrev
            // 
            btnPrev.Location = new System.Drawing.Point(746, 10);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new System.Drawing.Size(70, 27);
            btnPrev.Text = "◀ Prev";
            btnPrev.UseVisualStyleBackColor = true;

            // 
            // btnNext
            // 
            btnNext.Location = new System.Drawing.Point(822, 10);
            btnNext.Name = "btnNext";
            btnNext.Size = new System.Drawing.Size(70, 27);
            btnNext.Text = "Next ▶";
            btnNext.UseVisualStyleBackColor = true;

            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Location = new System.Drawing.Point(900, 16);
            lblPage.Name = "lblPage";
            lblPage.Text = "Page 1/1 • 0 customers";

            // add controls to top panel
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(lblPageSizeHeader);
            panelTop.Controls.Add(numPageSize);
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(btnPrev);
            panelTop.Controls.Add(btnNext);
            panelTop.Controls.Add(lblPage);

            // 
            // panelBody
            // 
            panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            Controls.Add(panelBody);

            // 
            // gridCustomers
            // 
            gridCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            gridCustomers.ReadOnly = true;
            gridCustomers.AllowUserToAddRows = false;
            gridCustomers.AllowUserToDeleteRows = false;
            gridCustomers.AutoGenerateColumns = false;
            gridCustomers.DataSource = bindingCustomers;

            // define columns
            colId.DataPropertyName = nameof(WWImpCustomers.Application.DTOs.CustomerDto.Id);
            colId.HeaderText = "ID";
            colId.Width = 60;

            colName.DataPropertyName = nameof(WWImpCustomers.Application.DTOs.CustomerDto.Name);
            colName.HeaderText = "Name";
            colName.Width = 250;

            colPhone.DataPropertyName = nameof(WWImpCustomers.Application.DTOs.CustomerDto.Phone);
            colPhone.HeaderText = "Phone";
            colPhone.Width = 120;

            colFax.DataPropertyName = nameof(WWImpCustomers.Application.DTOs.CustomerDto.Fax);
            colFax.HeaderText = "Fax";
            colFax.Width = 120;

            colWebsite.DataPropertyName = nameof(WWImpCustomers.Application.DTOs.CustomerDto.Website);
            colWebsite.HeaderText = "Website";
            colWebsite.Width = 200;

            colAddress1.DataPropertyName = nameof(WWImpCustomers.Application.DTOs.CustomerDto.Address1);
            colAddress1.HeaderText = "Address 1";
            colAddress1.Width = 200;

            colPostal.DataPropertyName = nameof(WWImpCustomers.Application.DTOs.CustomerDto.PostalCode);
            colPostal.HeaderText = "Postal";
            colPostal.Width = 80;

            gridCustomers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                colId, colName, colPhone, colFax, colWebsite, colAddress1, colPostal
            });

            panelBody.Controls.Add(gridCustomers);

            // finalize
            ((System.ComponentModel.ISupportInitialize)numPageSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
