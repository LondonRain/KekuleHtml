// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using System.Globalization;
using System.Windows.Data;

namespace KekuleHtmlUi;

/// <summary>
/// Negates a <see cref="bool"/> for a one-way binding, e.g. to disable a control while something is busy.
/// </summary>
public class BoolToNotBoolConverter : IValueConverter
{
    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see langword="false"/>, otherwise <see langword="false"/>.
    /// </summary>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is bool b && !b;
    }

    /// <summary>
    /// Not supported, the binding is one-way: leaves the source as it is.
    /// </summary>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}
