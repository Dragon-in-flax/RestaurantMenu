using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using RestaurantMenu.Forms;

namespace RestaurantMenu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                GlobalData.LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить сохранённые данные.\n" + ex.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            Application.ApplicationExit += (sender, e) =>
            {
                try
                {
                    GlobalData.SaveData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Не удалось сохранить данные.\n" + ex.Message,
                        "Ошибка сохранения",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            Application.Run(new FormRoleSelection());
        }
    }
}
