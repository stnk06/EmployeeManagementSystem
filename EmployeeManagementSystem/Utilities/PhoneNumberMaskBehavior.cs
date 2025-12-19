using Microsoft.Xaml.Behaviors;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmployeeManagementSystem.Utilities
{
    public class PhoneNumberMaskBehavior : Behavior<TextBox>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.TextChanged += OnTextChanged;
            AssociatedObject.PreviewTextInput += OnPreviewTextInput;
            FormatPhoneNumber(AssociatedObject.Text);
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.TextChanged -= OnTextChanged;
            AssociatedObject.PreviewTextInput -= OnPreviewTextInput;
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "[0-9]");
        }

        private bool _isFormatting;

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isFormatting) return;

            _isFormatting = true;
            FormatPhoneNumber(AssociatedObject.Text);
            _isFormatting = false;
        }

        private void FormatPhoneNumber(string input)
        {
            if (string.IsNullOrEmpty(input)) return;

            string digits = Regex.Replace(input, @"[^\d]", "");

            if (digits.Length > 0 && !digits.StartsWith("7"))
            {
                if (digits.StartsWith("8")) digits = "7" + digits.Substring(1);
                else digits = "7" + digits;
            }

            if (digits.Length > 11) digits = digits.Substring(0, 11);

            string formatted = "";

            if (digits.Length > 0)
            {
                formatted = "+7";
                if (digits.Length > 1)
                {
                    formatted += "(" + digits.Substring(1, Math.Min(3, digits.Length - 1));
                }
                if (digits.Length > 4)
                {
                    formatted += ")" + digits.Substring(4, Math.Min(3, digits.Length - 4));
                }
                if (digits.Length > 7)
                {
                    formatted += "-" + digits.Substring(7, Math.Min(2, digits.Length - 7));
                }
                if (digits.Length > 9)
                {
                    formatted += "-" + digits.Substring(9, Math.Min(2, digits.Length - 9));
                }
            }

            if (AssociatedObject.Text != formatted)
            {
                AssociatedObject.Text = formatted;
                AssociatedObject.CaretIndex = formatted.Length;
            }
        }
    }
}