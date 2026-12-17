// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using KekuleHtml;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace KekuleHtmlUi;

/// <summary>
/// The main window: choose the GEDCOM file, the start person and the number of generations, then create the report.
/// </summary>
public partial class MainWindow : Window
{
    #region Variables

    /// <summary>
    /// Holds the state of the window and does the work, bound as the data context.
    /// </summary>
    private readonly MainPresenter _Presenter;

    #endregion

    #region Constructor

    /// <summary>
    /// Creates the main window. An optional <paramref name="gedcomFilePath"/> (e.g. from the command line)
    /// is loaded directly,  <paramref name="filterNames"/> pre-fills the person filter on the first load
    /// and <paramref name="maxGenerations"/> pre-fills the generations field.
    /// </summary>
    public MainWindow(string? gedcomFilePath = null, string? filterNames = null, int maxGenerations = KekuleConsts.Parameters.DefaultMaxGenerations)
    {
        InitializeComponent();

        // Setting up DataContext.
        _Presenter = new MainPresenter
        {
            InitialFilterNames = filterNames,
            MaxGenerations = maxGenerations
        };
        DataContext = _Presenter;

        // Optionally load a GEDCOM file passed on the command line.
        if (!string.IsNullOrWhiteSpace(gedcomFilePath))
            _Presenter.GedcomFilePath = gedcomFilePath;
    }

    #endregion

    #region Buttons

    /// <summary>
    /// GEDCOM File selection via dialog.
    /// </summary>
    private async void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = KekuleHtmlUi.Resources.OpenFileDialogTitle,
            Filter = KekuleHtmlUi.Resources.OpenFileDialogFilter
        };

        if (dialog.ShowDialog(this) == true)
        {
            // Setting the file path will cause the presenter to parse it.
            _Presenter.GedcomFilePath = dialog.FileName;
        }
    }

    /// <summary>
    /// Generating HTML file.
    /// </summary>
    private async void OkButton_Click(object sender, RoutedEventArgs e)
    {
        await _Presenter.GenerateHtmlAsync();
    }

    /// <summary>
    /// Opens the folder of the report in the Explorer, with the file selected. Called by the path in the status line.
    /// </summary>
    private void OutputPathLink_Click(object sender, RoutedEventArgs e)
    {
        var path = _Presenter.OutputPath;
        if (path is null)
            return;

        try
        {
            // the Explorer needs the full path, a file given on the command line may have brought a relative one
            var explorerPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
            using var explorer = Process.Start(explorerPath, $"/select,\"{Path.GetFullPath(path)}\"");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// Copies the details of the error to the clipboard and shows a check mark on the button for a second.
    /// </summary>
    private async void CopyErrorButton_Click(object sender, RoutedEventArgs e)
    {
        var details = _Presenter.ErrorDetails;
        if (details is null)
            return;

        try
        {
            Clipboard.SetText(details);
        }
        catch (ExternalException)
        {
            // another program holds the clipboard. a failure stays silent on purpose: nothing was copied, and nothing is reported
            return;
        }

        CopyErrorButton.Content = $"{CommonResources.CopyButton} ✓";
        await Task.Delay(TimeSpan.FromSeconds(1));
        CopyErrorButton.Content = CommonResources.CopyButton;
    }

    #endregion

    #region Menu

    /// <summary>
    /// Looks for a newer version, shows the result and offers to open the download page if there is one.
    /// </summary>
    private async void CheckForUpdatesMenuItem_Click(object sender, RoutedEventArgs e)
    {
        CheckForUpdatesMenuItem.IsEnabled = false;

        try
        {
            var newerVersion = await UpdateHelper.GetNewerVersionAsync();

            // already up to date: only say so
            if (newerVersion is null)
            {
                var upToDate = string.Format(KekuleHtmlUi.Resources.UpdateNotAvailable, AppOptions.Version);
                MessageBox.Show(this, upToDate, Title, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // newer version available: the user decides whether to open the download page, nothing is downloaded or installed here
            var question = string.Format(KekuleHtmlUi.Resources.UpdateAvailable, newerVersion, AppOptions.Version);
            if (MessageBox.Show(this, question, Title, MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
                OpenDownloadPage();
        }
        catch (Exception ex)
        {
            // check failed, e.g. no connection or no answer in time: the user asked for the result, so this is not kept silent
            MessageBox.Show(this, string.Format(KekuleHtmlUi.Resources.UpdateCheckFailed, ex.Message), Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            CheckForUpdatesMenuItem.IsEnabled = true;
        }
    }

    /// <summary>
    /// Opens the page of the latest release in the user's default browser.
    /// </summary>
    private void OpenDownloadPage()
    {
        try
        {
            Process.Start(new ProcessStartInfo(KekuleConsts.GitHub.LatestReleaseUrl) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// Shows the info window with copyright, version and project links.
    /// </summary>
    private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
    {
        var about = new AboutWindow { Owner = this };
        about.ShowDialog();
    }

    #endregion

    #region Drag & drop

    // Files are taken on the way down (preview events), before any control sees them. A TextBox, which is also inside
    // the person filter and the generations field, marks every drag event as handled and refuses anything but text.

    /// <summary>
    /// Enable overlay for files, leave everything else to the controls.
    /// </summary>
    private void Window_PreviewDragEnter(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            return;

        if (!_Presenter.IsBusy)
        {
            e.Effects = DragDropEffects.Copy;
            DropOverlay.Visibility = Visibility.Visible;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }

        e.Handled = true;
    }

    /// <summary>
    /// Refuse what is no file and was not taken by a control (e.g. a text box takes dropped text).
    /// Without this, WPF would allow moving it, and the source would delete it on drop.
    /// </summary>
    private void Window_DragEnter(object sender, DragEventArgs e)
    {
        e.Effects = DragDropEffects.None;
        e.Handled = true;
    }

    /// <summary>
    /// Disable overlay.
    /// </summary>
    private void Window_DragLeave(object sender, DragEventArgs e)
    {
        DropOverlay.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// Handle dropped GEDCOM file.
    /// </summary>
    private async void Window_Drop(object sender, DragEventArgs e)
    {
        DropOverlay.Visibility = Visibility.Collapsed;

        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            // keeps a text box from getting the drop as well, it would try to paste it
            e.Handled = true;

            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            var gedcomFile = files.FirstOrDefault(GedcomAdapter.HasGedcomExtension);

            var fileToLoad = gedcomFile ?? files.FirstOrDefault();
            if (fileToLoad is not null)
            {
                _Presenter.GedcomFilePath = fileToLoad;
            }
        }
    }

    #endregion
}
