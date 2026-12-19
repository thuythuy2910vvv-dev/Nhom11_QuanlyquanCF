using Nhom11_QuanlyquanCF._Form.Trangchu;
using Nhom11_QuanlyquanCF.Quanlydouong;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nhom11_QuanlyquanCF
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new _Form.Quanlyhoadon.FrmThanhToan());
        }
    }
}
