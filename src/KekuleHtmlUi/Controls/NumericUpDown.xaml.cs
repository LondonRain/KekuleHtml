// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace KekuleHtmlUi;

/// <summary>
/// Minimal numeric up/down (spinner) control: a <see cref="TextBox"/> with two
/// <see cref="RepeatButton"/>s. Bind <see cref="Value"/> (two-way by default)
/// and set <see cref="Minimum"/>/<see cref="Maximum"/> to constrain it.
/// </summary>
public partial class NumericUpDown : UserControl
{
    #region Constructor

    /// <summary>
    /// Creates the control from its XAML.
    /// </summary>
    public NumericUpDown() => InitializeComponent();

    #endregion

    #region DependencyProperties

    /// <summary>
    /// The dependency property of <see cref="Value"/>, two-way by default.
    /// </summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(int), typeof(NumericUpDown),
        new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceValue));

    /// <summary>
    /// The dependency property of <see cref="Minimum"/>.
    /// </summary>
    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(int), typeof(NumericUpDown),
        new FrameworkPropertyMetadata(int.MinValue, OnLimitChanged));

    /// <summary>
    /// The dependency property of <see cref="Maximum"/>.
    /// </summary>
    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(int), typeof(NumericUpDown),
        new FrameworkPropertyMetadata(int.MaxValue, OnLimitChanged));

    /// <summary>
    /// Current value. Always coerced into <c>[<see cref="Minimum"/>, <see cref="Maximum"/>]</c>.
    /// </summary>
    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// The smallest allowed value, <see cref="int.MinValue"/> by default.
    /// </summary>
    public int Minimum
    {
        get => (int)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>
    /// The largest allowed value, <see cref="int.MaxValue"/> by default.
    /// </summary>
    public int Maximum
    {
        get => (int)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    #endregion

    #region Coercion

    /// <summary>
    /// Central clamping: every change to <see cref="Value"/> (buttons, typing, binding) passes through here.
    /// </summary>
    private static object CoerceValue(DependencyObject d, object baseValue)
    {
        var control = (NumericUpDown)d;
        return Math.Clamp((int)baseValue, control.Minimum, control.Maximum);
    }

    /// <summary>
    /// Re-clamp the value when the limits change.
    /// </summary>
    private static void OnLimitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => d.CoerceValue(ValueProperty);

    #endregion

    #region Event handling

    /// <summary>
    /// Increments the value, repeated while the button is held.
    /// </summary>
    private void Up_Click(object sender, RoutedEventArgs e) => Step(+1);

    /// <summary>
    /// Decrements the value, repeated while the button is held.
    /// </summary>
    private void Down_Click(object sender, RoutedEventArgs e) => Step(-1);

    /// <summary>
    /// Increment (wheel up) / decrement (wheel down) the value while hovering the control.
    /// </summary>
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);

        if (e.Delta != 0)
        {
            Step(e.Delta > 0 ? +1 : -1);

            // don't let the wheel also scroll a surrounding container
            e.Handled = true;
        }
    }

    /// <summary>
    /// Changes <see cref="Value"/> by <paramref name="delta"/>; the coercion callback keeps it in range.
    /// </summary>
    private void Step(int delta) => SetCurrentValue(ValueProperty, Value + delta);

    /// <summary>
    /// Allow digits only while typing.
    /// </summary>
    private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e) => e.Handled = !IsDigitsOnly(e.Text);

    /// <summary>
    /// Reject pasting non-numeric content.
    /// </summary>
    private void TextBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(typeof(string)) is string text && IsDigitsOnly(text))
            return;

        e.CancelCommand();
    }

    /// <summary>
    /// Whether <paramref name="text"/> consists of digits only, so no minus sign can be typed.
    /// </summary>
    private static bool IsDigitsOnly(string text) => DigitsOnlyRegex().IsMatch(text);

    /// <summary>
    /// One or more digits and nothing else.
    /// </summary>
    [GeneratedRegex("^[0-9]+$")]
    private static partial Regex DigitsOnlyRegex();

    #endregion
}
