using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;


namespace QuanLyTapHoa
{
    public partial class StatisticForm : Form
    {
        private ThongKeBL tkBL = new ThongKeBL();
        public StatisticForm()
        {
            InitializeComponent();
            LoadThongKeTheoThang();
            LoadThongKeTheoDanhMuc();
        }

        private void StatisticForm_Load(object sender, EventArgs e)
        {
            numNam.ValueChanged += (s, b) => LoadThongKeTheoThang();

        }
        private void LoadThongKeTheoThang()
        {
            int nam = 2025;
            DataTable dtThang = tkBL.LayDoanhThuChiPhiTheoThang(nam);
            dgvTheoThang.DataSource = dtThang;

            // Xử lý tổng hợp
            DataTable dtTong = tkBL.LayTongHopDoanhThuChiPhi(nam);
            decimal doanhThu = Convert.ToDecimal(dtTong.Rows[0]["TongDoanhThu"]);
            decimal chiPhi = Convert.ToDecimal(dtTong.Rows[0]["TongChiPhi"]);
            decimal lai = doanhThu - chiPhi;

            lblTongDoanhThu.Text = $"Tổng doanh thu: {doanhThu:N0} đ";
            lblTongChiPhi.Text = $"Tổng chi phí: {chiPhi:N0} đ";
            lblLaiLo.Text = $"Lãi/Lỗ: {lai:N0} đ";

            // Vẽ biểu đồ
            chartTheoThang.Series.Clear();
            var sDoanhThu = new Series("Doanh Thu") { ChartType = SeriesChartType.Column };
            var sChiPhi = new Series("Chi Phí") { ChartType = SeriesChartType.Column };

            foreach (DataRow r in dtThang.Rows)
            {
                string thang = r["Thang"].ToString();
                decimal giaTri = Convert.ToDecimal(r["GiaTri"]);
                string loai = r["Loai"].ToString();

                if (loai == "DoanhThu")
                    sDoanhThu.Points.AddXY(thang, giaTri);
                else
                    sChiPhi.Points.AddXY(thang, giaTri);
            }

            chartTheoThang.Series.Add(sDoanhThu);
            chartTheoThang.Series.Add(sChiPhi);
        }

        private void LoadThongKeTheoDanhMuc()
        {
            DataTable dtDanhMuc = tkBL.LayThongKeTheoDanhMuc();
            dgvTheoDanhMuc.DataSource = dtDanhMuc;

            chartTheoDanhMuc.Series.Clear();
            var sDanhMuc = new Series("Doanh Thu Theo Danh Mục")
            {
                ChartType = SeriesChartType.Pie
            };

            foreach (DataRow r in dtDanhMuc.Rows)
            {
                sDanhMuc.Points.AddXY(r["DanhMuc"].ToString(), Convert.ToDecimal(r["TongDoanhThu"]));
            }
            chartTheoDanhMuc.Series.Add(sDanhMuc);
        }


        //private void BtnXuatExcel_Click(object sender, EventArgs e)
        //{
        //    using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel|*.xlsx" })
        //    {
        //        if (sfd.ShowDialog() == DialogResult.OK)
        //        {
        //            using (var package = new ExcelPackage())
        //            {
        //                var ws = package.Workbook.Worksheets.Add("ThongKe");
        //                ws.Cells["A1"].Value = "Tháng";
        //                ws.Cells["B1"].Value = "Loại";
        //                ws.Cells["C1"].Value = "Giá trị";

        //                int row = 2;
        //                foreach (DataGridViewRow r in dgvTheoThang.Rows)
        //                {
        //                    if (!r.IsNewRow)
        //                    {
        //                        ws.Cells[row, 1].Value = r.Cells["Thang"].Value;
        //                        ws.Cells[row, 2].Value = r.Cells["Loai"].Value;
        //                        ws.Cells[row, 3].Value = r.Cells["GiaTri"].Value;
        //                        row++;
        //                    }
        //                }
        //                ws.Cells["A1:C1"].Style.Font.Bold = true;
        //                package.SaveAs(new FileInfo(sfd.FileName));
        //            }
        //            MessageBox.Show("Xuất Excel thành công!");
        //        }
        //    }
        //}

        //private void BtnXuatPDF_Click(object sender, EventArgs e)
        //{
        //    using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF|*.pdf" })
        //    {
        //        if (sfd.ShowDialog() == DialogResult.OK)
        //        {
        //            Document doc = new Document(PageSize.A4);
        //            PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
        //            doc.Open();

        //            doc.Add(new Paragraph("BÁO CÁO THỐNG KÊ DOANH THU / CHI PHÍ", FontFactory.GetFont("Arial", 16, iTextSharp.text.Font.BOLD)));
        //            doc.Add(new Paragraph($"Năm: {numNam.Value}\n\n"));

        //            PdfPTable table = new PdfPTable(3);
        //            table.AddCell("Tháng");
        //            table.AddCell("Loại");
        //            table.AddCell("Giá trị");

        //            foreach (DataGridViewRow r in dgvTheoThang.Rows)
        //            {
        //                if (!r.IsNewRow)
        //                {
        //                    table.AddCell(r.Cells["Thang"].Value.ToString());
        //                    table.AddCell(r.Cells["Loai"].Value.ToString());
        //                    table.AddCell(r.Cells["GiaTri"].Value.ToString());
        //                }
        //            }

        //            doc.Add(table);
        //            doc.Add(new Paragraph($"\n{lblTongDoanhThu.Text}\n{lblTongChiPhi.Text}\n{lblLaiLo.Text}"));
        //            doc.Close();
        //            MessageBox.Show("Xuất PDF thành công!");
        //        }
        //    }
    }
}
