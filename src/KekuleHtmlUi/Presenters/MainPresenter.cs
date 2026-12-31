// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using KekuleHtml;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace KekuleHtmlUi;

/// <summary>
/// Presenter for the main window.
/// Contains the workflow logic (load file, generate HTML) as async methods that are called directly by the view (code-behind).
/// </summary>
public class MainPresenter : BindableBase
{
    #region Variables

    /// <summary>
    /// The most recently loaded GEDCOM file, <see langword="null"/> until one is loaded and again as soon as the path changes to a file which cannot be loaded.
    /// </summary>
    private GedcomAdapter? _GedcomAdapter;

    #endregion

    #region Properties

    private string _GedcomFilePath = string.Empty;
    /// <summary>
    /// File path of the GEDCOM file to path. Setting it will trigger <see cref="LoadGedcomFileAsync"/>.
    /// A new path is ignored while <see cref="IsBusy"/>, like all other input: the file must not change under a load or a report in progress.
    /// </summary>
    public string GedcomFilePath
    {
        get => _GedcomFilePath;
        set
        {
            if (IsBusy)
                return;

            if (SetProperty(ref _GedcomFilePath, value))
            {
                _ = LoadGedcomFileAsync();
                RaisePropertyChanged(nameof(CanGenerateHtml));
            }
        }
    }

    /// <summary>
    /// Persons from the most recently loaded GEDCOM file, bound to the SuggestionComboBox.
    /// </summary>
    public ObservableCollection<PersonPresenter> Persons { get; } = [];

    private PersonPresenter? _SelectedPerson;
    /// <summary>
    /// The currently selected person in the SuggestionComboBox.
    /// </summary>
    public PersonPresenter? SelectedPerson
    {
        get => _SelectedPerson;
        set
        {
            if (SetProperty(ref _SelectedPerson, value))
                RaisePropertyChanged(nameof(CanGenerateHtml));
        }
    }

    private string? _Text;
    /// <summary>
    /// Current filter text typed by user.
    /// </summary>
    public string? Text
    {
        get => _Text;
        set
        {
            if (SetProperty(ref _Text, value))
                RaisePropertyChanged(nameof(CanGenerateHtml));
        }
    }

    /// <summary>
    /// Filter text (from the <c>-filterNames</c> command-line option) that pre-fills <see cref="Text"/>
    /// the first time a GEDCOM file is loaded. If only one person matches, it is selected as well.
    /// Cleared afterwards so later file changes start empty.
    /// </summary>
    public string? InitialFilterNames { get; set; }

    /// <summary>
    /// Whether HTML can be generated.
    /// </summary>
    public bool CanGenerateHtml => !IsBusy && SelectedPerson is not null && !string.IsNullOrEmpty(GedcomFilePath);

    private int _MaxGenerations = KekuleConsts.Parameters.DefaultMaxGenerations;
    /// <summary>
    /// Number of generations to traverse (excluding the proband). Clamped to the supported range.
    /// </summary>
    public int MaxGenerations
    {
        get => _MaxGenerations;
        set => SetProperty(ref _MaxGenerations, Math.Clamp(value, KekuleConsts.Parameters.MinGenerations, KekuleConsts.Parameters.MaxGenerations));
    }

    private bool _OpenFileAfterGeneration = true;
    /// <summary>
    /// Whether the generated HTML file should be opened in browser after generation.
    /// </summary>
    public bool OpenFileAfterGeneration
    {
        get => _OpenFileAfterGeneration;
        set => SetProperty(ref _OpenFileAfterGeneration, value);
    }

    private bool _IsBusy;
    /// <summary>
    /// Whether an async operation is currently running and UI needs to be disabled.
    /// </summary>
    public bool IsBusy
    {
        get => _IsBusy;
        private set
        {
            if (SetProperty(ref _IsBusy, value))
                RaisePropertyChanged(nameof(CanGenerateHtml));
        }
    }

    private string _StatusText = string.Empty;
    /// <summary>
    /// Current status of things going on.
    /// </summary>
    public string StatusText
    {
        get => _StatusText;
        private set => SetProperty(ref _StatusText, value);
    }

    private string? _OutputPath;
    /// <summary>
    /// Path of the report just written, shown as a link behind <see cref="StatusText"/>.
    /// <see langword="null"/> as soon as the status is about something else.
    /// </summary>
    public string? OutputPath
    {
        get => _OutputPath;
        private set => SetProperty(ref _OutputPath, value);
    }

    private bool _HasError;
    /// <summary>
    /// Drives the <see cref="StatusText"/> text color via a DataTrigger in XAML.
    /// </summary>
    public bool HasError
    {
        get => _HasError;
        private set => SetProperty(ref _HasError, value);
    }

    private string? _ErrorDetails;
    /// <summary>
    /// Everything about the exception behind <see cref="StatusText"/>, to be copied to the clipboard.
    /// <see langword="null"/> if there is none, and the copy button is only shown while it is set.
    /// </summary>
    public string? ErrorDetails
    {
        get => _ErrorDetails;
        private set => SetProperty(ref _ErrorDetails, value);
    }

    #endregion

    #region Methods

    /// <summary>
    /// Loads and parses the given GEDCOM file. Triggered when _GedcomFilePath changes.
    /// </summary>
    private async Task LoadGedcomFileAsync()
    {
        // --- Reset

        // the adapter and the persons belong to the file loaded before. none of them may outlive a change of the path,
        // whether the new file can be loaded or not, or the report of the old file would be written next to the new one.
        _GedcomAdapter = null;
        SelectedPerson = null;
        Persons.Clear();

        // --- Checks

        var path = _GedcomFilePath;

        if (string.IsNullOrWhiteSpace(path))
            return;

        // first stage of the error handling: a file which does not exist or is no GEDCOM file is named as such
        var pathError = GedcomAdapter.GetPathError(path);
        if (pathError is not null)
        {
            SetStatus(pathError, isError: true);
            return;
        }

        // second stage: whatever fails while reading, see the catch
        try
        {
            IsBusy = true;
            SetStatus(Resources.StatusReadingFile);

            // the adapter is handed back instead of being assigned on the background thread, so all the state changes here, on the UI thread.
            var (adapter, presenters) = await Task.Run(() =>
            {
                var loaded = new GedcomAdapter(path);

                var loadedPresenters = loaded.GetSortedIndividuals()
                    .Select(person => new PersonPresenter(person))
                    .ToList();

                return (loaded, loadedPresenters);
            });

            _GedcomAdapter = adapter;

            foreach (var presenter in presenters)
            {
                Persons.Add(presenter);
            }

            SelectedPerson = null;

            if (InitialFilterNames is not null)
            {
                // Pre-fill the person filter once, then forget it so later file changes start with an empty filter.
                Text = InitialFilterNames;
                SelectedPerson = GetSingleMatch(InitialFilterNames);
                InitialFilterNames = null;
            }
            else
            {
                Text = null;
            }

            SetStatus(string.Format(Resources.StatusPersonsFound, Persons.Count));
        }
        catch (Exception ex)
        {
            SetErrorStatus(ex, CommonResources.ErrorReadingGedcom);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Returns the person matching <paramref name="filterNames"/> if there is exactly one,
    /// otherwise or without a filter <see langword="null"/>.
    /// </summary>
    private PersonPresenter? GetSingleMatch(string filterNames)
    {
        if (string.IsNullOrWhiteSpace(filterNames))
            return null;

        var matches = Persons.Where(person => FilterHelper.Matches(person.DisplayName, filterNames)).ToList();

        return matches.Count == 1 ? matches[0] : null;
    }

    /// <summary>
    /// Generates the HTML file for the currently <see cref="SelectedPerson"/> and optionally opens it in the default application. Called by the OK button in the code-behind.
    /// </summary>
    public async Task GenerateHtmlAsync()
    {
        var person = SelectedPerson;
        if (person is null || string.IsNullOrWhiteSpace(GedcomFilePath) || _GedcomAdapter is null)
            return;

        try
        {
            IsBusy = true;
            SetStatus(Resources.StatusGeneratingHtml);

            var outputPath = await ReportGenerator.CreateAsync(person.Person, MaxGenerations, GedcomFilePath, _GedcomAdapter);

            SetStatus(CommonResources.HtmlFileGenerated);
            OutputPath = outputPath;

            if (OpenFileAfterGeneration && File.Exists(outputPath))
            {
                Process.Start(new ProcessStartInfo(outputPath) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            SetErrorStatus(ex, CommonResources.ErrorGeneratingReport);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Shows <paramref name="message"/> in the status line, in the error colour if <paramref name="isError"/>.
    /// </summary>
    private void SetStatus(string message, bool isError = false)
    {
        StatusText = message;
        OutputPath = null;
        HasError = isError;
        ErrorDetails = null;
    }

    /// <summary>
    /// Shows <paramref name="message"/> as an error in the status line, with the messages of <paramref name="ex"/> filled into its placeholder.
    /// The stack traces go into <see cref="ErrorDetails"/> only, headed by the versions of this program and of Windows.
    /// </summary>
    private void SetErrorStatus(Exception ex, string message)
    {
        StatusText = string.Format(message, KekuleHtml.ExceptionHelper.GetShortMessageText(ex));
        OutputPath = null;
        HasError = true;
        ErrorDetails = $"KekuleHtml {AppOptions.Version}, {RuntimeInformation.OSDescription}{Environment.NewLine}"
            + string.Format(message, KekuleHtml.ExceptionHelper.GetMessageText(ex));
    }

    #endregion
}
