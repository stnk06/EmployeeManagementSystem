using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;

namespace EmployeeManagementSystem.Utilities
{
    // Класс конвертера удален, так как мы используем Attached Property ниже.
    // Если вам нужен конвертер для других целей, его можно добавить, но для текущей задачи он не требуется.

    /// <summary>
    /// Хелпер для подсветки текста в TextBlock.
    /// Использование:
    /// <TextBlock util:TextHighlighter.Text="{Binding SourceText}"
    ///            util:TextHighlighter.Selection="{Binding SearchText}"/>
    /// </summary>
    public static class TextHighlighter
    {
        public static readonly DependencyProperty SelectionProperty =
            DependencyProperty.RegisterAttached("Selection", typeof(string), typeof(TextHighlighter),
                new PropertyMetadata(new PropertyChangedCallback(OnSelectionChanged)));

        public static string GetSelection(DependencyObject obj)
        {
            return (string)obj.GetValue(SelectionProperty);
        }

        public static void SetSelection(DependencyObject obj, string value)
        {
            obj.SetValue(SelectionProperty, value);
        }

        public static readonly DependencyProperty TextProperty =
            DependencyProperty.RegisterAttached("Text", typeof(string), typeof(TextHighlighter),
                new PropertyMetadata(new PropertyChangedCallback(OnTextChanged)));

        public static string GetText(DependencyObject obj)
        {
            return (string)obj.GetValue(TextProperty);
        }

        public static void SetText(DependencyObject obj, string value)
        {
            obj.SetValue(TextProperty, value);
        }

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UpdateHighlight(d as TextBlock);
        }

        private static void OnSelectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UpdateHighlight(d as TextBlock);
        }

        private static void UpdateHighlight(TextBlock textBlock)
        {
            if (textBlock == null) return;

            string text = GetText(textBlock);
            string highlightText = GetSelection(textBlock);

            textBlock.Inlines.Clear();

            if (string.IsNullOrEmpty(text)) return;

            if (string.IsNullOrEmpty(highlightText))
            {
                textBlock.Inlines.Add(new Run(text));
                return;
            }

            int index = text.IndexOf(highlightText, StringComparison.OrdinalIgnoreCase);
            int lastIndex = 0;

            while (index >= 0)
            {
                // Текст до совпадения
                if (index > lastIndex)
                {
                    textBlock.Inlines.Add(new Run(text.Substring(lastIndex, index - lastIndex)));
                }

                // Подсвеченный текст (берем из оригинала, чтобы сохранить регистр)
                Run highlightRun = new Run(text.Substring(index, highlightText.Length));
                highlightRun.Background = Brushes.Yellow; // Цвет подсветки
                highlightRun.FontWeight = FontWeights.Bold;
                textBlock.Inlines.Add(highlightRun);

                lastIndex = index + highlightText.Length;
                index = text.IndexOf(highlightText, lastIndex, StringComparison.OrdinalIgnoreCase);
            }

            // Остаток текста
            if (lastIndex < text.Length)
            {
                textBlock.Inlines.Add(new Run(text.Substring(lastIndex)));
            }
        }
    }
}