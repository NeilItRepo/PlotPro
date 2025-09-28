using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Plot.Modules.Input.Behaviors
{
    public static class NumericTextBehavior
    {
        // Simple culture-invariant numeric pattern: optional leading -, digits, optional .digits
        private static readonly Regex _numRegex = new(@"^-?\d*([.]\d*)?$", RegexOptions.Compiled);

        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(NumericTextBehavior),
                new PropertyMetadata(false, OnIsEnabledChanged));

        public static readonly DependencyProperty AllowNegativeProperty =
            DependencyProperty.RegisterAttached("AllowNegative", typeof(bool), typeof(NumericTextBehavior),
                new PropertyMetadata(true));

        public static readonly DependencyProperty AllowDecimalProperty =
            DependencyProperty.RegisterAttached("AllowDecimal", typeof(bool), typeof(NumericTextBehavior),
                new PropertyMetadata(true));

        public static void SetIsEnabled(DependencyObject o, bool v) => o.SetValue(IsEnabledProperty, v);
        public static bool GetIsEnabled(DependencyObject o) => (bool)o.GetValue(IsEnabledProperty);

        public static void SetAllowNegative(DependencyObject o, bool v) => o.SetValue(AllowNegativeProperty, v);
        public static bool GetAllowNegative(DependencyObject o) => (bool)o.GetValue(AllowNegativeProperty);

        public static void SetAllowDecimal(DependencyObject o, bool v) => o.SetValue(AllowDecimalProperty, v);
        public static bool GetAllowDecimal(DependencyObject o) => (bool)o.GetValue(AllowDecimalProperty);

        private static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not TextBox tb) return;

            if ((bool)e.NewValue)
            {
                tb.PreviewTextInput += OnPreviewTextInput;
                DataObject.AddPastingHandler(tb, OnPaste);
            }
            else
            {
                tb.PreviewTextInput -= OnPreviewTextInput;
                DataObject.RemovePastingHandler(tb, OnPaste);
            }
        }

        private static void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox tb) return;

            bool allowNeg = GetAllowNegative(tb);
            bool allowDec = GetAllowDecimal(tb);

            // Simulate the text after input
            var proposed = tb.Text.Remove(tb.SelectionStart, tb.SelectionLength)
                                  .Insert(tb.SelectionStart, e.Text);

            if (!IsTextValid(proposed, allowNeg, allowDec))
                e.Handled = true;
        }

        private static void OnPaste(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox tb) return;
            if (!e.SourceDataObject.GetDataPresent(DataFormats.Text)) { e.CancelCommand(); return; }

            string pasted = e.SourceDataObject.GetData(DataFormats.Text) as string ?? string.Empty;
            bool allowNeg = GetAllowNegative(tb);
            bool allowDec = GetAllowDecimal(tb);

            var proposed = tb.Text.Remove(tb.SelectionStart, tb.SelectionLength)
                                  .Insert(tb.SelectionStart, pasted);

            if (!IsTextValid(proposed, allowNeg, allowDec))
                e.CancelCommand();
        }

        private static bool IsTextValid(string text, bool allowNeg, bool allowDec)
        {
            // Disallow empty "-" or ".", but allow intermediate states like "" while typing
            if (string.IsNullOrEmpty(text)) return true;

            // Quickly reject non-matching characters
            if (!_numRegex.IsMatch(text)) return false;

            if (!allowNeg && text.Contains("-")) return false;
            if (!allowDec && text.Contains(".")) return false;

            // Only one '-' and only at start if present
            if (text.IndexOf('-') > 0) return false;
            if (text.Count(c => c == '.') > 1) return false;

            return true;
        }

        private static int Count(this string s, char c)
        {
            int n = 0;
            foreach (var ch in s) if (ch == c) n++;
            return n;
        }
    }
}
