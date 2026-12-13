// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
using GeneGenie.Gedcom;
using GeneGenie.Gedcom.Enums;
using System.Diagnostics;

namespace KekuleHtml;

/// <summary>
/// One kind of event the report evaluates: where it is found in a GEDCOM file and how it is shown.
/// </summary>
/// <remarks>
/// To evaluate another event, add its <see cref="PointOrigin"/>, declare its vocabulary below and add it to <see cref="All"/>.
/// Nothing else has to change.
/// </remarks>
[DebuggerDisplay("{DebuggerDisplay}")]
internal sealed class EventVocabulary
{
    #region Consts

    /// <summary>
    /// The TYPE under which Ahnenblatt writes the Catholic confirmation.
    /// </summary>
    private const string FIRMUNG_TYPE = "Firmung";

    /// <summary>
    /// The TYPE of a civil marriage.
    /// </summary>
    private const string CIVIL_MARRIAGE_TYPE = "CIVIL";

    /// <summary>
    /// The TYPE of a religious marriage.
    /// </summary>
    private const string RELIGIOUS_MARRIAGE_TYPE = "RELI";

    #endregion

    #region Constructor

    /// <summary>
    /// The events of <paramref name="types"/>, the first type counting before the following ones.
    /// </summary>
    private EventVocabulary(PointOrigin origin, string symbol, params GedcomEventType[] types)
    {
        Origin = origin;
        Symbol = symbol;
        Types = types;
    }

    #endregion

    #region Vocabularies

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Birth"/>
    public static readonly EventVocabulary Birth = new(PointOrigin.Birth, KekuleConsts.Symbols.Birth, GedcomEventType.Birth) { IsSingle = true };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Baptism"/>
    /// <remarks>
    /// The christening (CHR) counts before the baptism (BAPM). Left out on purpose: CHRA is the christening of an adult, so its date
    /// says nothing about the birth, and BLES is a blessing, which is no baptism.
    /// </remarks>
    public static readonly EventVocabulary Baptism = new(PointOrigin.Baptism, KekuleConsts.Symbols.Baptism, GedcomEventType.CHR, GedcomEventType.BAPM) { IsSingle = true };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Confirmation"/>
    public static readonly EventVocabulary Confirmation = new(PointOrigin.Confirmation, KekuleConsts.Symbols.Religious, GedcomEventType.CONF)
    {
        Describe = _ => Resources.HtmlEventConfirmation
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.CatholicConfirmation"/>
    /// <remarks>
    /// Special treatment for Ahnenblatt: it does not write this as CONF but as a freely defined event (EVEN) with the TYPE "Firmung".
    /// The TYPE is German in every file, because Ahnenblatt offers the event only while its language is German, see
    /// <see href="https://www.ahnenblattportal.de/viewtopic.php?p=71139#p71139"/>.
    /// </remarks>
    public static readonly EventVocabulary CatholicConfirmation = new(PointOrigin.CatholicConfirmation, KekuleConsts.Symbols.Religious, GedcomEventType.GenericEvent)
    {
        TypeText = FIRMUNG_TYPE,
        Describe = _ => Resources.HtmlEventCatholicConfirmation
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.FirstCommunion"/>
    public static readonly EventVocabulary FirstCommunion = new(PointOrigin.FirstCommunion, KekuleConsts.Symbols.Religious, GedcomEventType.FCOM)
    {
        Describe = _ => Resources.HtmlEventFirstCommunion
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.BarMitzvah"/>
    public static readonly EventVocabulary BarMitzvah = new(PointOrigin.BarMitzvah, KekuleConsts.Symbols.Religious, GedcomEventType.BARM)
    {
        Describe = _ => Resources.HtmlEventBarMitzvah
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.BatMitzvah"/>
    public static readonly EventVocabulary BatMitzvah = new(PointOrigin.BatMitzvah, KekuleConsts.Symbols.Religious, GedcomEventType.BASM)
    {
        Describe = _ => Resources.HtmlEventBatMitzvah
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Marriage"/>
    /// <remarks>
    /// Its kind is told in parentheses, if the file knows it.
    /// </remarks>
    public static readonly EventVocabulary Marriage = new(PointOrigin.Marriage, KekuleConsts.Symbols.Marriage, GedcomEventType.MARR)
    {
        Describe = DescribeMarriage
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Divorce"/>
    public static readonly EventVocabulary Divorce = new(PointOrigin.Divorce, KekuleConsts.Symbols.Divorce, GedcomEventType.DIV);

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Residence"/>
    /// <remarks>
    /// All of them are shown as one span of years.
    /// </remarks>
    public static readonly EventVocabulary Residence = new(PointOrigin.Residence, KekuleConsts.Symbols.Residence, GedcomEventType.RESIFact, GedcomEventType.RESI, GedcomEventType.CENS, GedcomEventType.CENS_FAM)
    {
        HasPeriod = true,
        MergesYears = true
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Emigration"/>
    public static readonly EventVocabulary Emigration = new(PointOrigin.Emigration, KekuleConsts.Symbols.Emigration, GedcomEventType.EMIG)
    {
        Describe = _ => Resources.HtmlEventEmigration
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Immigration"/>
    public static readonly EventVocabulary Immigration = new(PointOrigin.Immigration, KekuleConsts.Symbols.Immigration, GedcomEventType.IMMI)
    {
        Describe = _ => Resources.HtmlEventImmigration
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Occupation"/>
    public static readonly EventVocabulary Occupation = new(PointOrigin.Occupation, KekuleConsts.Symbols.Occupation, GedcomEventType.OCCUFact)
    {
        HasPeriod = true,
        IsDetailSubject = true,
        Describe = GetName
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Religion"/>
    public static readonly EventVocabulary Religion = new(PointOrigin.Religion, KekuleConsts.Symbols.Religious, GedcomEventType.RELIFact)
    {
        HasPeriod = true,
        IsDetailSubject = true,
        Describe = GetName
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Death"/>
    public static readonly EventVocabulary Death = new(PointOrigin.Death, KekuleConsts.Symbols.Death, GedcomEventType.DEAT) { IsSingle = true };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Burial"/>
    public static readonly EventVocabulary Burial = new(PointOrigin.Burial, KekuleConsts.Symbols.Burial, GedcomEventType.BURI) { IsSingle = true };

    /// <summary>
    /// All evaluated kinds of events. The events of a person are shown by time, see <see cref="EventHtmlBuilder"/>: this order only
    /// decides between those which have the same date or none.
    /// </summary>
    public static readonly IReadOnlyList<EventVocabulary> All =
    [
        Birth,
        Baptism,
        Confirmation,
        CatholicConfirmation,
        FirstCommunion,
        BarMitzvah,
        BatMitzvah,
        Marriage,
        Divorce,
        Residence,
        Emigration,
        Immigration,
        Occupation,
        Religion,
        Death,
        Burial
    ];

    #endregion

    #region Properties

    /// <summary>
    /// The kind of the points made of these events.
    /// </summary>
    public PointOrigin Origin { get; }

    /// <summary>
    /// The symbol in front of the year.
    /// </summary>
    public string Symbol { get; }

    /// <summary>
    /// The GEDCOM events which count, in the order of their priority.
    /// </summary>
    public IReadOnlyList<GedcomEventType> Types { get; }

    /// <summary>
    /// The TYPE an event has to carry to count, <see langword="null"/> if every event of the <see cref="Types"/> does.
    /// </summary>
    public string? TypeText { get; private init; }

    /// <summary>
    /// What is told about an event besides its date and place, <see langword="null"/> or blank for nothing.
    /// </summary>
    public Func<GedcomEvent, string?> Describe { get; private init; } = _ => null;

    /// <summary>
    /// Whether only the first of these events counts, as a person is born once.
    /// </summary>
    public bool IsSingle { get; private init; }

    /// <summary>
    /// Whether these events may last from one year to another.
    /// </summary>
    public bool HasPeriod { get; private init; }

    /// <summary>
    /// Whether all these events of a person at a place are shown as one span of years.
    /// </summary>
    public bool MergesYears { get; private init; }

    /// <summary>
    /// Whether the detail is what an event is about, like the name of an occupation. It then stands without parentheses.
    /// </summary>
    public bool IsDetailSubject { get; private init; }

    /// <summary>
    /// The text the debugger shows for this vocabulary.
    /// </summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public string DebuggerDisplay => $"{Origin}, {Symbol}, {string.Join("/", Types)} {TypeText}";

    #endregion

    #region Methods

    /// <summary>
    /// The vocabulary of the events of the <paramref name="origin"/>.
    /// </summary>
    public static EventVocabulary Of(PointOrigin origin) => All.Single(kind => kind.Origin == origin);

    /// <summary>
    /// Those of <paramref name="events"/> which are of this kind.
    /// </summary>
    public IEnumerable<T> Select<T>(IEnumerable<T> events) where T : GedcomEvent
    {
        // the order of the types is their priority, so look for one type after the other
        var matches = Types
            .SelectMany(type => events.Where(e => e.EventType == type))
            .Where(e => TypeText == null || string.Equals(e.Classification?.Trim(), TypeText, StringComparison.OrdinalIgnoreCase));

        return IsSingle ? matches.Take(1) : matches;
    }

    #endregion

    #region Helpers

    /// <summary>
    /// The name of the attribute, e.g. of an occupation or a religion, as written in its line.
    /// </summary>
    private static string? GetName(GedcomEvent attribute) => (attribute as GedcomIndividualEvent)?.EventName;

    /// <summary>
    /// The kind of <paramref name="marriage"/> by its TYPE: civil or religious. <see langword="null"/> for any other.
    /// </summary>
    private static string? DescribeMarriage(GedcomEvent marriage) => marriage.Classification?.Trim().ToUpperInvariant() switch
    {
        CIVIL_MARRIAGE_TYPE => Resources.HtmlEventCivilMarriage,
        RELIGIOUS_MARRIAGE_TYPE => Resources.HtmlEventReligiousMarriage,
        _ => null
    };

    #endregion
}
