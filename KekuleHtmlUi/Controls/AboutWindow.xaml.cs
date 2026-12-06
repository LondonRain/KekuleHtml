// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using KekuleHtml;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Navigation;

namespace KekuleHtmlUi;

/// <summary>
/// Small info window showing copyright, the application version and links to the project on GitHub (license, documentation, third-party notices, releases).
/// </summary>
public partial class AboutWindow : Window
{
    #region Constants

    /// <summary>Base URL of the project on GitHub; every link below is derived from it.</summary>
    private const string RepoBaseUrl = "https://github.com/LondonRain/KekuleHtml";

    /// <summary>The licence of the project.</summary>
    private const string LicenseUrl = RepoBaseUrl + "/blob/main/licence.txt";

    /// <summary>The licences of the libraries the project uses.</summary>
    private const string ThirdPartyUrl = RepoBaseUrl + "/blob/main/KekuleHtml/Externals/THIRD-PARTY-NOTICES.md";

    /// <summary>The downloads of all versions.</summary>
    private const string ReleasesUrl = RepoBaseUrl + "/releases";

    /// <summary>The German documentation.</summary>
    private const string DocumentationUrlDe = RepoBaseUrl + "/blob/main/README.md";

    /// <summary>The English documentation.</summary>
    private const string DocumentationUrlEn = RepoBaseUrl + "/blob/main/README.en.md";

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the window and sets the version and the links, the documentation in the language of the UI.
    /// </summary>
    public AboutWindow()
    {
        InitializeComponent();

        VersionText.Text = string.Format(KekuleHtmlUi.Resources.AboutVersionLabel, AppOptions.Version);

        LicenseLink.NavigateUri = new Uri(LicenseUrl);
        ThirdPartyLink.NavigateUri = new Uri(ThirdPartyUrl);
        ReleasesLink.NavigateUri = new Uri(ReleasesUrl);

        // German documentation only when the UI actually runs in German, English otherwise.
        var isGerman = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("de", StringComparison.OrdinalIgnoreCase);
        DocumentationLink.NavigateUri = new Uri(isGerman ? DocumentationUrlDe : DocumentationUrlEn);
    }

    #endregion

    #region Events

    /// <summary>
    /// Opens the clicked link in the user's default browser.
    /// </summary>
    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        e.Handled = true;
    }

    /// <summary>
    /// Closes the window.
    /// </summary>
    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    #endregion
}
