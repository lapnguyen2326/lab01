using System;
using System.Text;
using System.Web.UI.WebControls;

namespace lab01
{
    public partial class DonDatHang : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Điền sẵn thông tin khách hàng
                txtKhachHang.Text = "Nguyễn Thị Phi Giao";
                txtDiaChi.Text = "2A Đinh Tiên Hoàng, Q1";
                txtMaSoThue.Text = "0123456789";

                // Tạo danh sách bánh cho DropDownList
                ddlBanh.Items.Clear();
                ddlBanh.Items.Add(new ListItem("Bánh mì", "BanhMi"));
                ddlBanh.Items.Add(new ListItem("Bánh su que", "BanhSuQue"));
                ddlBanh.Items.Add(new ListItem("Bánh bía", "BanhBia"));
                ddlBanh.Items.Add(new ListItem("Bánh Croissant bo", "Croissant"));
                ddlBanh.Items.Add(new ListItem("Bánh bò nướng", "BoNuong"));
                ddlBanh.Items.Add(new ListItem("Patés chauds", "Pates"));
                ddlBanh.Items.Add(new ListItem("Hamburger", "Hamburger"));

                // Ẩn phần hóa đơn ban đầu
                invoiceSection.Visible = false;
            }
        }

        // Nút ">" - Thêm bánh vào danh sách đã đặt
        protected void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn bánh và nhập số lượng
            if (ddlBanh.SelectedIndex < 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng chọn loại bánh!');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng nhập số lượng!');", true);
                return;
            }

            int soLuong;
            if (!int.TryParse(txtSoLuong.Text, out soLuong) || soLuong <= 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Số lượng phải là số nguyên dương!');", true);
                return;
            }

            // Lấy tên bánh và số lượng
            string tenBanh = ddlBanh.SelectedItem.Text;
            string itemText = string.Format("{0} ({1})", tenBanh, soLuong);

            // Kiểm tra xem bánh đã có trong danh sách chưa
            bool daTonTai = false;
            foreach (ListItem item in lbBanhDaDat.Items)
            {
                // Lấy tên bánh từ item (bỏ phần số lượng trong ngoặc)
                if (item.Text.Contains("(") && item.Text.Contains(")"))
                {
                    string tenBanhTrongList = item.Text.Split('(')[0].Trim();
                    if (tenBanhTrongList == tenBanh)
                    {
                        // Nếu đã tồn tại, cập nhật số lượng
                        try
                        {
                            string soLuongStr = item.Text.Split('(')[1].Split(')')[0].Trim();
                            int soLuongCu;
                            if (int.TryParse(soLuongStr, out soLuongCu))
                            {
                                int soLuongMoi = soLuongCu + soLuong;
                                item.Text = string.Format("{0} ({1})", tenBanh, soLuongMoi);
                                daTonTai = true;
                                break;
                            }
                        }
                        catch
                        {
                            // Nếu parse lỗi, bỏ qua và thêm mới
                        }
                    }
                }
            }

            // Nếu chưa tồn tại, thêm mới
            if (!daTonTai)
            {
                lbBanhDaDat.Items.Add(new ListItem(itemText, ddlBanh.SelectedValue));
            }

            // Xóa số lượng sau khi thêm
            txtSoLuong.Text = "";
        }

        // Nút "<" - Xóa bánh khỏi danh sách đã đặt
        protected void btnXoa_Click(object sender, EventArgs e)
        {
            if (lbBanhDaDat.SelectedIndex < 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng chọn bánh cần xóa!');", true);
                return;
            }

            // Xóa các item đã chọn (có thể chọn nhiều)
            for (int i = lbBanhDaDat.Items.Count - 1; i >= 0; i--)
            {
                if (lbBanhDaDat.Items[i].Selected)
                {
                    lbBanhDaDat.Items.RemoveAt(i);
                }
            }

            // Ẩn hóa đơn nếu đã hiển thị
            invoiceSection.Visible = false;
        }

        // Nút "In đơn đặt hàng" - Hiển thị hóa đơn
        protected void btnInDon_Click(object sender, EventArgs e)
        {
            if (lbBanhDaDat.Items.Count == 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng thêm ít nhất một loại bánh vào danh sách!');", true);
                return;
            }

            // Kiểm tra thông tin khách hàng
            if (string.IsNullOrWhiteSpace(txtKhachHang.Text) || 
                string.IsNullOrWhiteSpace(txtDiaChi.Text) || 
                string.IsNullOrWhiteSpace(txtMaSoThue.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng điền đầy đủ thông tin khách hàng!');", true);
                return;
            }

            // Tạo nội dung hóa đơn
            StringBuilder sb = new StringBuilder();
            
            sb.Append("<table style='width: 100%; border-collapse: collapse;'>");
            
            // Thông tin khách hàng
            sb.Append("<tr><td style='padding: 5px;'><strong>Khách hàng:</strong> ");
            sb.Append(txtKhachHang.Text);
            sb.Append("</td></tr>");
            
            sb.Append("<tr><td style='padding: 5px;'><strong>Địa chỉ:</strong> ");
            sb.Append(txtDiaChi.Text);
            sb.Append("</td></tr>");
            
            sb.Append("<tr><td style='padding: 5px;'><strong>Mã số thuế:</strong> ");
            sb.Append(txtMaSoThue.Text);
            sb.Append("</td></tr>");
            
            sb.Append("<tr><td style='padding: 10px 5px;'><strong>Đặt các loại bánh sau:</strong></td></tr>");
            
            // Danh sách bánh đã đặt
            sb.Append("<tr><td style='padding-left: 20px;'>");
            sb.Append("<ul style='margin: 0; padding-left: 20px;'>");
            
            foreach (ListItem item in lbBanhDaDat.Items)
            {
                // Format: "Tên bánh (số lượng)" -> "Tên bánh số lượng" với định dạng số có dấu phẩy
                string itemText = item.Text;
                // Tách tên bánh và số lượng
                if (itemText.Contains("(") && itemText.Contains(")"))
                {
                    string tenBanh = itemText.Split('(')[0].Trim();
                    string soLuongStr = itemText.Split('(')[1].Split(')')[0].Trim();
                    int soLuong;
                    if (int.TryParse(soLuongStr, out soLuong))
                    {
                        // Format số với dấu phẩy
                        string soLuongFormatted = soLuong.ToString("N0").Replace(".", ",");
                        sb.AppendFormat("<li style='padding: 3px 0;'>{0} {1}</li>", tenBanh, soLuongFormatted);
                    }
                    else
                    {
                        sb.AppendFormat("<li style='padding: 3px 0;'>{0}</li>", itemText.Replace(" (", " ").Replace(")", ""));
                    }
                }
                else
                {
                    sb.AppendFormat("<li style='padding: 3px 0;'>{0}</li>", itemText);
                }
            }
            
            sb.Append("</ul>");
            sb.Append("</td></tr>");
            
            sb.Append("</table>");

            // Hiển thị hóa đơn
            lblHoaDon.Text = sb.ToString();
            invoiceSection.Visible = true;
        }
    }
}

