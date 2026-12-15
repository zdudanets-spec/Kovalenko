namespace лаба1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblDriver = new System.Windows.Forms.Label();
            this.txtDriver = new System.Windows.Forms.TextBox();
            this.lblCar = new System.Windows.Forms.Label();
            this.cmbCar = new System.Windows.Forms.ComboBox();
            this.lblTrack = new System.Windows.Forms.Label();
            this.cmbTrack = new System.Windows.Forms.ComboBox();
            this.lblSeconds = new System.Windows.Forms.Label();
            this.txtSeconds = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilterTrack = new System.Windows.Forms.Label();
            this.cmbTrackFilter = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrack = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLapSeconds = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source = new System.Windows.Forms.BindingSource(this.components);
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnSaveJson = new System.Windows.Forms.Button();
            this.btnLoadJson = new System.Windows.Forms.Button();
            this.btnSaveXml = new System.Windows.Forms.Button();
            this.btnLoadXml = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStorage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.source)).BeginInit();
            this.SuspendLayout();

            this.lblDriver.AutoSize = true;
            this.lblDriver.Location = new System.Drawing.Point(24, 12);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(60, 20);
            this.lblDriver.TabIndex = 0;
            this.lblDriver.Text = "Пилот:";

            this.txtDriver.Location = new System.Drawing.Point(24, 36);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(200, 27);
            this.txtDriver.TabIndex = 1;

            this.lblCar.AutoSize = true;
            this.lblCar.Location = new System.Drawing.Point(244, 12);
            this.lblCar.Name = "lblCar";
            this.lblCar.Size = new System.Drawing.Size(95, 20);
            this.lblCar.TabIndex = 2;
            this.lblCar.Text = "Автомобиль:";

            this.cmbCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCar.FormattingEnabled = true;
            this.cmbCar.Location = new System.Drawing.Point(244, 36);
            this.cmbCar.Name = "cmbCar";
            this.cmbCar.Size = new System.Drawing.Size(170, 28);
            this.cmbCar.TabIndex = 3;

            this.lblTrack.AutoSize = true;
            this.lblTrack.Location = new System.Drawing.Point(434, 12);
            this.lblTrack.Name = "lblTrack";
            this.lblTrack.Size = new System.Drawing.Size(66, 20);
            this.lblTrack.TabIndex = 4;
            this.lblTrack.Text = "Трасса:";

            this.cmbTrack.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrack.FormattingEnabled = true;
            this.cmbTrack.Location = new System.Drawing.Point(434, 36);
            this.cmbTrack.Name = "cmbTrack";
            this.cmbTrack.Size = new System.Drawing.Size(200, 28);
            this.cmbTrack.TabIndex = 5;

            this.lblSeconds.AutoSize = true;
            this.lblSeconds.Location = new System.Drawing.Point(654, 12);
            this.lblSeconds.Name = "lblSeconds";
            this.lblSeconds.Size = new System.Drawing.Size(76, 20);
            this.lblSeconds.TabIndex = 6;
            this.lblSeconds.Text = "Время, с:";

            this.txtSeconds.Location = new System.Drawing.Point(654, 36);
            this.txtSeconds.Name = "txtSeconds";
            this.txtSeconds.Size = new System.Drawing.Size(120, 27);
            this.txtSeconds.TabIndex = 7;

            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(24, 82);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(113, 20);
            this.lblSearch.TabIndex = 8;
            this.lblSearch.Text = "Поиск пилота:";

            this.txtSearch.Location = new System.Drawing.Point(24, 106);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 27);
            this.txtSearch.TabIndex = 9;

            this.lblFilterTrack.AutoSize = true;
            this.lblFilterTrack.Location = new System.Drawing.Point(244, 82);
            this.lblFilterTrack.Name = "lblFilterTrack";
            this.lblFilterTrack.Size = new System.Drawing.Size(66, 20);
            this.lblFilterTrack.TabIndex = 10;
            this.lblFilterTrack.Text = "Трасса:";

            this.cmbTrackFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrackFilter.FormattingEnabled = true;
            this.cmbTrackFilter.Location = new System.Drawing.Point(244, 106);
            this.cmbTrackFilter.Name = "cmbTrackFilter";
            this.cmbTrackFilter.Size = new System.Drawing.Size(200, 28);
            this.cmbTrackFilter.TabIndex = 11;

            this.btnFilter.Location = new System.Drawing.Point(464, 100);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(110, 38);
            this.btnFilter.TabIndex = 12;
            this.btnFilter.Text = "Найти";
            this.btnFilter.UseVisualStyleBackColor = true;

            this.btnResetFilter.Location = new System.Drawing.Point(584, 100);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(150, 38);
            this.btnResetFilter.TabIndex = 13;
            this.btnResetFilter.Text = "Сброс поиска";
            this.btnResetFilter.UseVisualStyleBackColor = true;

            this.gridResults.AllowUserToAddRows = false;
            this.gridResults.AllowUserToDeleteRows = false;
            this.gridResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colDriver,
            this.colCar,
            this.colTrack,
            this.colLapSeconds});
            this.gridResults.Location = new System.Drawing.Point(24, 152);
            this.gridResults.MultiSelect = false;
            this.gridResults.Name = "gridResults";
            this.gridResults.ReadOnly = true;
            this.gridResults.RowHeadersVisible = false;
            this.gridResults.RowHeadersWidth = 51;
            this.gridResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResults.Size = new System.Drawing.Size(952, 340);
            this.gridResults.TabIndex = 14;

            this.colId.DataPropertyName = "Id";
            this.colId.FillWeight = 40F;
            this.colId.HeaderText = "Id";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.colDriver.DataPropertyName = "Driver";
            this.colDriver.HeaderText = "Пилот";
            this.colDriver.MinimumWidth = 6;
            this.colDriver.Name = "colDriver";
            this.colDriver.ReadOnly = true;
            this.colDriver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.colCar.DataPropertyName = "Car";
            this.colCar.HeaderText = "Автомобиль";
            this.colCar.MinimumWidth = 6;
            this.colCar.Name = "colCar";
            this.colCar.ReadOnly = true;
            this.colCar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.colTrack.DataPropertyName = "Track";
            this.colTrack.HeaderText = "Трасса";
            this.colTrack.MinimumWidth = 6;
            this.colTrack.Name = "colTrack";
            this.colTrack.ReadOnly = true;
            this.colTrack.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.colLapSeconds.DataPropertyName = "LapSeconds";
            this.colLapSeconds.HeaderText = "Время, с";
            this.colLapSeconds.MinimumWidth = 6;
            this.colLapSeconds.Name = "colLapSeconds";
            this.colLapSeconds.ReadOnly = true;
            this.colLapSeconds.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAdd.Location = new System.Drawing.Point(24, 506);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 40);
            this.btnAdd.TabIndex = 15;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;

            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUpdate.Location = new System.Drawing.Point(154, 506);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(180, 40);
            this.btnUpdate.TabIndex = 16;
            this.btnUpdate.Text = "Сохранить правку";
            this.btnUpdate.UseVisualStyleBackColor = true;

            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.Location = new System.Drawing.Point(344, 506);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 40);
            this.btnDelete.TabIndex = 17;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;

            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClear.Location = new System.Drawing.Point(474, 506);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.TabIndex = 18;
            this.btnClear.Text = "Очистить поля";
            this.btnClear.UseVisualStyleBackColor = true;

            this.btnReload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReload.Location = new System.Drawing.Point(634, 506);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(120, 40);
            this.btnReload.TabIndex = 19;
            this.btnReload.Text = "Обновить";
            this.btnReload.UseVisualStyleBackColor = true;

            this.btnSaveJson.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveJson.Location = new System.Drawing.Point(24, 556);
            this.btnSaveJson.Name = "btnSaveJson";
            this.btnSaveJson.Size = new System.Drawing.Size(120, 40);
            this.btnSaveJson.TabIndex = 20;
            this.btnSaveJson.Text = "В JSON";
            this.btnSaveJson.UseVisualStyleBackColor = true;

            this.btnLoadJson.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLoadJson.Location = new System.Drawing.Point(154, 556);
            this.btnLoadJson.Name = "btnLoadJson";
            this.btnLoadJson.Size = new System.Drawing.Size(120, 40);
            this.btnLoadJson.TabIndex = 21;
            this.btnLoadJson.Text = "Из JSON";
            this.btnLoadJson.UseVisualStyleBackColor = true;

            this.btnSaveXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveXml.Location = new System.Drawing.Point(344, 556);
            this.btnSaveXml.Name = "btnSaveXml";
            this.btnSaveXml.Size = new System.Drawing.Size(120, 40);
            this.btnSaveXml.TabIndex = 22;
            this.btnSaveXml.Text = "В XML";
            this.btnSaveXml.UseVisualStyleBackColor = true;

            this.btnLoadXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLoadXml.Location = new System.Drawing.Point(474, 556);
            this.btnLoadXml.Name = "btnLoadXml";
            this.btnLoadXml.Size = new System.Drawing.Size(120, 40);
            this.btnLoadXml.TabIndex = 23;
            this.btnLoadXml.Text = "Из XML";
            this.btnLoadXml.UseVisualStyleBackColor = true;

            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.AutoSize = false;
            this.lblStatus.Location = new System.Drawing.Point(24, 612);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(952, 24);
            this.lblStatus.TabIndex = 24;

            this.lblStorage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStorage.AutoSize = false;
            this.lblStorage.Location = new System.Drawing.Point(24, 646);
            this.lblStorage.Name = "lblStorage";
            this.lblStorage.Size = new System.Drawing.Size(952, 24);
            this.lblStorage.TabIndex = 25;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.lblDriver);
            this.Controls.Add(this.txtDriver);
            this.Controls.Add(this.lblCar);
            this.Controls.Add(this.cmbCar);
            this.Controls.Add(this.lblTrack);
            this.Controls.Add(this.cmbTrack);
            this.Controls.Add(this.lblSeconds);
            this.Controls.Add(this.txtSeconds);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblFilterTrack);
            this.Controls.Add(this.cmbTrackFilter);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.btnResetFilter);
            this.Controls.Add(this.gridResults);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnSaveJson);
            this.Controls.Add(this.btnLoadJson);
            this.Controls.Add(this.btnSaveXml);
            this.Controls.Add(this.btnLoadXml);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblStorage);
            this.MinimumSize = new System.Drawing.Size(1020, 760);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Журнал заездов";
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.source)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.TextBox txtDriver;
        private System.Windows.Forms.Label lblCar;
        private System.Windows.Forms.ComboBox cmbCar;
        private System.Windows.Forms.Label lblTrack;
        private System.Windows.Forms.ComboBox cmbTrack;
        private System.Windows.Forms.Label lblSeconds;
        private System.Windows.Forms.TextBox txtSeconds;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilterTrack;
        private System.Windows.Forms.ComboBox cmbTrackFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.DataGridView gridResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriver;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrack;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLapSeconds;
        private System.Windows.Forms.BindingSource source;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnSaveJson;
        private System.Windows.Forms.Button btnLoadJson;
        private System.Windows.Forms.Button btnSaveXml;
        private System.Windows.Forms.Button btnLoadXml;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStorage;
    }
}