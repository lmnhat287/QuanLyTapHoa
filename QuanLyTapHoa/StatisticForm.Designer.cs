
namespace QuanLyTapHoa
{
    partial class StatisticForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartTheoDanhMuc = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvTheoThang = new System.Windows.Forms.DataGridView();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblTongChiPhi = new System.Windows.Forms.Label();
            this.lblLaiLo = new System.Windows.Forms.Label();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnXuatPDF = new System.Windows.Forms.Button();
            this.tabThongKe = new System.Windows.Forms.TabControl();
            this.tabTheoThang = new System.Windows.Forms.TabPage();
            this.chartTheoThang = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabTheoDanhMuc = new System.Windows.Forms.TabPage();
            this.dgvTheoDanhMuc = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.numNam = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.chartTheoDanhMuc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoThang)).BeginInit();
            this.tabThongKe.SuspendLayout();
            this.tabTheoThang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTheoThang)).BeginInit();
            this.tabTheoDanhMuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoDanhMuc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).BeginInit();
            this.SuspendLayout();
            // 
            // chartTheoDanhMuc
            // 
            chartArea3.Name = "ChartArea1";
            this.chartTheoDanhMuc.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartTheoDanhMuc.Legends.Add(legend3);
            this.chartTheoDanhMuc.Location = new System.Drawing.Point(30, 50);
            this.chartTheoDanhMuc.Name = "chartTheoDanhMuc";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartTheoDanhMuc.Series.Add(series3);
            this.chartTheoDanhMuc.Size = new System.Drawing.Size(819, 355);
            this.chartTheoDanhMuc.TabIndex = 0;
            this.chartTheoDanhMuc.Text = "chart1";
            // 
            // dgvTheoThang
            // 
            this.dgvTheoThang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTheoThang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoThang.Location = new System.Drawing.Point(184, 18);
            this.dgvTheoThang.Name = "dgvTheoThang";
            this.dgvTheoThang.Size = new System.Drawing.Size(654, 154);
            this.dgvTheoThang.TabIndex = 1;
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Location = new System.Drawing.Point(22, 18);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(35, 13);
            this.lblTongDoanhThu.TabIndex = 2;
            this.lblTongDoanhThu.Text = "label1";
            // 
            // lblTongChiPhi
            // 
            this.lblTongChiPhi.AutoSize = true;
            this.lblTongChiPhi.Location = new System.Drawing.Point(22, 52);
            this.lblTongChiPhi.Name = "lblTongChiPhi";
            this.lblTongChiPhi.Size = new System.Drawing.Size(35, 13);
            this.lblTongChiPhi.TabIndex = 3;
            this.lblTongChiPhi.Text = "label2";
            // 
            // lblLaiLo
            // 
            this.lblLaiLo.AutoSize = true;
            this.lblLaiLo.Location = new System.Drawing.Point(22, 89);
            this.lblLaiLo.Name = "lblLaiLo";
            this.lblLaiLo.Size = new System.Drawing.Size(35, 13);
            this.lblLaiLo.TabIndex = 4;
            this.lblLaiLo.Text = "label3";
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Location = new System.Drawing.Point(650, 19);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(93, 38);
            this.btnXuatExcel.TabIndex = 5;
            this.btnXuatExcel.Text = "Xuất PDF";
            this.btnXuatExcel.UseVisualStyleBackColor = true;
            // 
            // btnXuatPDF
            // 
            this.btnXuatPDF.Location = new System.Drawing.Point(749, 19);
            this.btnXuatPDF.Name = "btnXuatPDF";
            this.btnXuatPDF.Size = new System.Drawing.Size(93, 38);
            this.btnXuatPDF.TabIndex = 6;
            this.btnXuatPDF.Text = "Xuất Excel";
            this.btnXuatPDF.UseVisualStyleBackColor = true;
            // 
            // tabThongKe
            // 
            this.tabThongKe.Controls.Add(this.tabTheoThang);
            this.tabThongKe.Controls.Add(this.tabTheoDanhMuc);
            this.tabThongKe.Location = new System.Drawing.Point(0, 63);
            this.tabThongKe.Name = "tabThongKe";
            this.tabThongKe.SelectedIndex = 0;
            this.tabThongKe.Size = new System.Drawing.Size(914, 622);
            this.tabThongKe.TabIndex = 7;
            // 
            // tabTheoThang
            // 
            this.tabTheoThang.Controls.Add(this.numNam);
            this.tabTheoThang.Controls.Add(this.chartTheoThang);
            this.tabTheoThang.Controls.Add(this.dgvTheoThang);
            this.tabTheoThang.Controls.Add(this.lblTongDoanhThu);
            this.tabTheoThang.Controls.Add(this.lblLaiLo);
            this.tabTheoThang.Controls.Add(this.lblTongChiPhi);
            this.tabTheoThang.Location = new System.Drawing.Point(4, 22);
            this.tabTheoThang.Name = "tabTheoThang";
            this.tabTheoThang.Padding = new System.Windows.Forms.Padding(3);
            this.tabTheoThang.Size = new System.Drawing.Size(906, 596);
            this.tabTheoThang.TabIndex = 0;
            this.tabTheoThang.Text = "Tháng";
            this.tabTheoThang.UseVisualStyleBackColor = true;
            // 
            // chartTheoThang
            // 
            chartArea4.Name = "ChartArea1";
            this.chartTheoThang.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartTheoThang.Legends.Add(legend4);
            this.chartTheoThang.Location = new System.Drawing.Point(6, 198);
            this.chartTheoThang.Name = "chartTheoThang";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chartTheoThang.Series.Add(series4);
            this.chartTheoThang.Size = new System.Drawing.Size(832, 370);
            this.chartTheoThang.TabIndex = 0;
            this.chartTheoThang.Text = "chart1";
            // 
            // tabTheoDanhMuc
            // 
            this.tabTheoDanhMuc.Controls.Add(this.dgvTheoDanhMuc);
            this.tabTheoDanhMuc.Controls.Add(this.chartTheoDanhMuc);
            this.tabTheoDanhMuc.Location = new System.Drawing.Point(4, 22);
            this.tabTheoDanhMuc.Name = "tabTheoDanhMuc";
            this.tabTheoDanhMuc.Padding = new System.Windows.Forms.Padding(3);
            this.tabTheoDanhMuc.Size = new System.Drawing.Size(906, 596);
            this.tabTheoDanhMuc.TabIndex = 1;
            this.tabTheoDanhMuc.Text = "Danh mục";
            this.tabTheoDanhMuc.UseVisualStyleBackColor = true;
            // 
            // dgvTheoDanhMuc
            // 
            this.dgvTheoDanhMuc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTheoDanhMuc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTheoDanhMuc.Location = new System.Drawing.Point(40, 427);
            this.dgvTheoDanhMuc.Name = "dgvTheoDanhMuc";
            this.dgvTheoDanhMuc.Size = new System.Drawing.Size(809, 150);
            this.dgvTheoDanhMuc.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 29);
            this.label1.TabIndex = 5;
            this.label1.Text = "Thống kê báo cáo";
            // 
            // numNam
            // 
            this.numNam.Location = new System.Drawing.Point(25, 133);
            this.numNam.Name = "numNam";
            this.numNam.Size = new System.Drawing.Size(120, 20);
            this.numNam.TabIndex = 5;
            this.numNam.ValueChanged += new System.EventHandler(this.StatisticForm_Load);
            // 
            // StatisticForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 685);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabThongKe);
            this.Controls.Add(this.btnXuatPDF);
            this.Controls.Add(this.btnXuatExcel);
            this.Name = "StatisticForm";
            this.Text = "StatisticForm";
            this.Load += new System.EventHandler(this.StatisticForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartTheoDanhMuc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoThang)).EndInit();
            this.tabThongKe.ResumeLayout(false);
            this.tabTheoThang.ResumeLayout(false);
            this.tabTheoThang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTheoThang)).EndInit();
            this.tabTheoDanhMuc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoDanhMuc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNam)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartTheoDanhMuc;
        private System.Windows.Forms.DataGridView dgvTheoThang;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label lblTongChiPhi;
        private System.Windows.Forms.Label lblLaiLo;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnXuatPDF;
        private System.Windows.Forms.TabControl tabThongKe;
        private System.Windows.Forms.TabPage tabTheoThang;
        private System.Windows.Forms.TabPage tabTheoDanhMuc;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTheoThang;
        private System.Windows.Forms.DataGridView dgvTheoDanhMuc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numNam;
    }
}