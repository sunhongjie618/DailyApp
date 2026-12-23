using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DailyApp.Views
{
    /// <summary>
    /// MainWin.xaml 的交互逻辑
    /// </summary>
    public partial class MainWin : Window
    {
        private bool IsChanged { get; set; } = true;
        public MainWin()
        {
            InitializeComponent();
        }


        //最小化
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        //最大化
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (IsChanged)
            {
                IsChanged = false;
                this.WindowState = WindowState.Maximized;
            }
            else
            {
                IsChanged = true;
                this.WindowState = WindowState.Normal;
            }
            
        }

        //关闭
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void ColorZone_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
            else
            {
                WindowState = WindowState.Maximized;
            }
        }

        private void lbMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //菜单移开
            drawerHost.IsLeftDrawerOpen = false;
        }
    }
}
