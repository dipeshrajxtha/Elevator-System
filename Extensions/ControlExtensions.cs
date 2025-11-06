using System.Windows.Forms;

namespace Lift_Assignment.Extensions
{
    public static class ControlExtensions
    {
        public static void DoubleBuffered(this DataGridView dgv, bool setting)
        {
            System.Type dgvType = dgv.GetType();
            System.Reflection.PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            pi?.SetValue(dgv, setting, null);
        }
    }
}