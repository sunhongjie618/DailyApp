using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace DailyApp
{
    public class PasswordAttach
    {

        //自定义支持绑定的密码附加属性
        public static string GetCustPwd(DependencyObject obj)
        {
            return (string)obj.GetValue(CustPwdProperty);
        }

        public static void SetCustPwd(DependencyObject obj, string value)
        {
            obj.SetValue(CustPwdProperty, value);
        }

        // Using a DependencyProperty as the backing store for CustPwd.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CustPwdProperty =
            DependencyProperty.RegisterAttached("CustPwd", typeof(string), typeof(PasswordAttach), new PropertyMetadata("",OnCustPwdChanged));

        private static void OnCustPwdChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            string newPwd = (string)e.NewValue;
            PasswordBox passwordBox = d as PasswordBox;
            if (passwordBox == null) return;

            if (passwordBox.Password == newPwd) return;

                passwordBox.Password = newPwd;

        }




        public static bool GetIsPwdChanged(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsPwdChangedProperty);
        }

        public static void SetIsPwdChanged(DependencyObject obj, bool value)
        {
            obj.SetValue(IsPwdChangedProperty, value);
        }

        // Using a DependencyProperty as the backing store for IsPwdChanged.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsPwdChangedProperty =
            DependencyProperty.RegisterAttached("IsPwdChanged", typeof(bool), typeof(PasswordAttach), new PropertyMetadata(false,OnIsPwdChanged));

        private static void OnIsPwdChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            PasswordBox passwordBox = d as PasswordBox;
            if (passwordBox != null)
            {
                passwordBox.PasswordChanged -= OnPasswordChanged;
                passwordBox.PasswordChanged += OnPasswordChanged;
            }
        }

        private static void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox passwordBox = (PasswordBox)sender;
            SetCustPwd(passwordBox, passwordBox.Password);
        }
    }
}
