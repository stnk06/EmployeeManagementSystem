using Microsoft.Xaml.Behaviors;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmployeeManagementSystem.Utilities
{
    public class EmploymentBookMaskBehavior : Behavior<TextBox>
    {
        private const string Prefix = "ТК-";
        private const int MaxDigits = 7;
        private const int MaxLength = 3 + MaxDigits;

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.TextChanged += OnTextChanged;
            AssociatedObject.PreviewTextInput += OnPreviewTextInput;
            AssociatedObject.GotFocus += OnGotFocus;

            if (string.IsNullOrEmpty(AssociatedObject.Text))
            {
                AssociatedObject.Text = Prefix;
            }

            AssociatedObject.MaxLength = MaxLength;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.TextChanged -= OnTextChanged;
            AssociatedObject.PreviewTextInput -= OnPreviewTextInput;
            AssociatedObject.GotFocus -= OnGotFocus;
        }

        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(AssociatedObject.Text) || !AssociatedObject.Text.StartsWith(Prefix))
            {
                AssociatedObject.Text = Prefix;
            }

            AssociatedObject.CaretIndex = AssociatedObject.Text.Length;
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!Regex.IsMatch(e.Text, @"^\d+$"))
            {
                e.Handled = true;
                return;
            }

            var textBox = (TextBox)sender;
            string currentText = textBox.Text;

            string proposedText = currentText.Remove(textBox.SelectionStart, textBox.SelectionLength)
                                             .Insert(textBox.SelectionStart, e.Text);

            if (proposedText.Length > MaxLength)
            {
                e.Handled = true;
            }
        }

        private bool _isFormatting;

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isFormatting) return;

            _isFormatting = true;

            string currentText = AssociatedObject.Text;

            if (!currentText.StartsWith(Prefix))
            {
                string digitsOnly = Regex.Replace(currentText, @"[^\d]", "");

                if (digitsOnly.Length > MaxDigits)
                    digitsOnly = digitsOnly.Substring(0, MaxDigits);

                AssociatedObject.Text = Prefix + digitsOnly;
                AssociatedObject.CaretIndex = AssociatedObject.Text.Length;
            }
            else
            {
                string afterPrefix = currentText.Substring(Prefix.Length);
                if (!Regex.IsMatch(afterPrefix, @"^\d*$"))
                {
                    string cleanDigits = Regex.Replace(afterPrefix, @"[^\d]", "");
                    if (cleanDigits.Length > MaxDigits) cleanDigits = cleanDigits.Substring(0, MaxDigits);

                    AssociatedObject.Text = Prefix + cleanDigits;
                    AssociatedObject.CaretIndex = AssociatedObject.Text.Length;
                }
            }

            _isFormatting = false;
        }
    }
}