<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DonDatHang.aspx.cs" Inherits="lab01.DonDatHang" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Đơn Đặt Hàng</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
            background-color: #f5f5f5;
        }
        .container {
            width: 800px;
            margin: 0 auto;
            background-color: white;
            padding: 20px;
            border: 1px solid #ddd;
            border-radius: 5px;
        }
        h1 {
            text-align: center;
            color: #333;
            border-bottom: 2px solid #4CAF50;
            padding-bottom: 10px;
        }
        table {
            width: 100%;
            border-collapse: collapse;
            margin: 15px 0;
        }
        td {
            padding: 8px;
            vertical-align: top;
        }
        .label-cell {
            width: 30%;
            font-weight: bold;
        }
        .button-container {
            text-align: center;
            padding: 20px;
        }
        .arrow-button {
            margin: 5px;
            font-size: 18px;
            width: 40px;
            height: 40px;
            font-weight: bold;
        }
        .invoice-section {
            margin-top: 30px;
            padding: 20px;
            border: 2px solid #4CAF50;
            background-color: #f9f9f9;
            border-radius: 5px;
        }
        .invoice-title {
            text-align: center;
            color: #4CAF50;
            font-size: 20px;
            font-weight: bold;
            margin-bottom: 15px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>ĐƠN ĐẶT HÀNG</h1>
            
            <table>
                <tr>
                    <td class="label-cell">
                        <asp:Label ID="lblKhachHang" runat="server" Text="Khách hàng:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtKhachHang" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="label-cell">
                        <asp:Label ID="lblDiaChi" runat="server" Text="Địa chỉ:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtDiaChi" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="label-cell">
                        <asp:Label ID="lblMaSoThue" runat="server" Text="Mã số thuế:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtMaSoThue" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="label-cell">
                        <asp:Label ID="lblChonBanh" runat="server" Text="Chọn các loại bánh sau:"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlBanh" runat="server" Width="100%"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="label-cell">
                        <asp:Label ID="lblSoLuong" runat="server" Text="Số lượng:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtSoLuong" runat="server" Width="150px"></asp:TextBox>
                        <asp:Label ID="lblCai" runat="server" Text="cái"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="label-cell">
                        <asp:Label ID="lblDanhSachBanh" runat="server" Text="Danh sách bánh được đặt:"></asp:Label>
                    </td>
                    <td>
                        <asp:ListBox ID="lbBanhDaDat" runat="server" Width="100%" Rows="6" SelectionMode="Multiple"></asp:ListBox>
                        <div style="text-align: center; margin-top: 10px;">
                            <asp:Button ID="btnThem" runat="server" Text="&gt;" CssClass="arrow-button" OnClick="btnThem_Click" />
                            <asp:Button ID="btnXoa" runat="server" Text="&lt;" CssClass="arrow-button" OnClick="btnXoa_Click" />
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="button-container">
                        <asp:Button ID="btnInDon" runat="server" Text="In đơn đặt hàng" 
                            BackColor="#4CAF50" ForeColor="White" Font-Bold="True" 
                            Width="200px" Height="40px" OnClick="btnInDon_Click" />
                    </td>
                </tr>
            </table>

            <!-- Phần hiển thị hóa đơn -->
            <div class="invoice-section" id="invoiceSection" runat="server" visible="false">
                <div class="invoice-title">HÓA ĐƠN ĐẶT HÀNG</div>
                <asp:Label ID="lblHoaDon" runat="server"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>

