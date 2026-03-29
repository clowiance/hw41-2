namespace hw41_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cbStrategy;
        private ComboBox cbPaymentType;
        private TextBox txtAmount;
        private TextBox txtExtra;
        private Label lblExtra;
        private Button btnAdd;
        private Button btnShow;
        private DataGridView dgvPayments;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cbStrategy = new ComboBox();
            cbPaymentType = new ComboBox();
            txtAmount = new TextBox();
            txtExtra = new TextBox();
            lblExtra = new Label();
            btnAdd = new Button();
            btnShow = new Button();
            dgvPayments = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();
            // 
            // cbStrategy
            // 
            cbStrategy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStrategy.Location = new Point(171, 27);
            cbStrategy.Margin = new Padding(3, 4, 3, 4);
            cbStrategy.Name = "cbStrategy";
            cbStrategy.Size = new Size(171, 28);
            cbStrategy.TabIndex = 4;
            // 
            // cbPaymentType
            // 
            cbPaymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPaymentType.Location = new Point(171, 73);
            cbPaymentType.Margin = new Padding(3, 4, 3, 4);
            cbPaymentType.Name = "cbPaymentType";
            cbPaymentType.Size = new Size(171, 28);
            cbPaymentType.TabIndex = 5;
            cbPaymentType.SelectedIndexChanged += cbPaymentType_SelectedIndexChanged;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(171, 120);
            txtAmount.Margin = new Padding(3, 4, 3, 4);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(171, 27);
            txtAmount.TabIndex = 6;
            // 
            // txtExtra
            // 
            txtExtra.Location = new Point(171, 167);
            txtExtra.Margin = new Padding(3, 4, 3, 4);
            txtExtra.Name = "txtExtra";
            txtExtra.Size = new Size(171, 27);
            txtExtra.TabIndex = 7;
            // 
            // lblExtra
            // 
            lblExtra.AutoSize = true;
            lblExtra.Location = new Point(23, 171);
            lblExtra.Name = "lblExtra";
            lblExtra.Size = new Size(86, 20);
            lblExtra.TabIndex = 3;
            lblExtra.Text = "додатково:";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(23, 227);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(137, 47);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "додати";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(171, 227);
            btnShow.Margin = new Padding(3, 4, 3, 4);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(171, 47);
            btnShow.TabIndex = 9;
            btnShow.Text = "список платежів";
            btnShow.Click += btnShow_Click;
            // 
            // dgvPayments
            // 
            dgvPayments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Location = new Point(23, 293);
            dgvPayments.Margin = new Padding(3, 4, 3, 4);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.RowHeadersWidth = 51;
            dgvPayments.Size = new Size(629, 267);
            dgvPayments.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 600);
            Controls.Add(lblExtra);
            Controls.Add(cbStrategy);
            Controls.Add(cbPaymentType);
            Controls.Add(txtAmount);
            Controls.Add(txtExtra);
            Controls.Add(btnAdd);
            Controls.Add(btnShow);
            Controls.Add(dgvPayments);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
