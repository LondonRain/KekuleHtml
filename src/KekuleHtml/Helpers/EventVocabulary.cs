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

    /// <inheritdoc cref="KekuleHtml.PointOrigin.AdultChristening"/>
    public static readonly EventVocabulary AdultChristening = new(PointOrigin.AdultChristening, KekuleConsts.Symbols.Religious, GedcomEventType.CHRA)
    {
        Describe = _ => Resources.HtmlEventAdultChristening
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Blessing"/>
    public static readonly EventVocabulary Blessing = new(PointOrigin.Blessing, KekuleConsts.Symbols.Religious, GedcomEventType.BLES)
    {
        Describe = _ => Resources.HtmlEventBlessing
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Ordination"/>
    public static readonly EventVocabulary Ordination = new(PointOrigin.Ordination, KekuleConsts.Symbols.Religious, GedcomEventType.ORDN)
    {
        Describe = _ => Resources.HtmlEventOrdination
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Engagement"/>
    public static readonly EventVocabulary Engagement = new(PointOrigin.Engagement, KekuleConsts.Symbols.Engagement, GedcomEventType.ENGA)
    {
        Describe = _ => Resources.HtmlEventEngagement
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.MarriageBanns"/>
    public static readonly EventVocabulary MarriageBanns = new(PointOrigin.MarriageBanns, KekuleConsts.Symbols.Legal, GedcomEventType.MARB)
    {
        Describe = _ => Resources.HtmlEventMarriageBanns
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.MarriageLicence"/>
    public static readonly EventVocabulary MarriageLicence = new(PointOrigin.MarriageLicence, KekuleConsts.Symbols.Legal, GedcomEventType.MARL)
    {
        Describe = _ => Resources.HtmlEventMarriageLicence
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.MarriageContract"/>
    public static readonly EventVocabulary MarriageContract = new(PointOrigin.MarriageContract, KekuleConsts.Symbols.Legal, GedcomEventType.MARC)
    {
        Describe = _ => Resources.HtmlEventMarriageContract
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Marriage"/>
    /// <remarks>
    /// Its kind is told, if the file knows it. MRCI is the civil marriage as MacFamilyTree writes it.
    /// </remarks>
    public static readonly EventVocabulary Marriage = new(PointOrigin.Marriage, KekuleConsts.Symbols.Marriage, GedcomEventType.MRCI, GedcomEventType.MARR)
    {
        Describe = DescribeMarriage
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.MarriageSettlement"/>
    public static readonly EventVocabulary MarriageSettlement = new(PointOrigin.MarriageSettlement, KekuleConsts.Symbols.Legal, GedcomEventType.MARS)
    {
        Describe = _ => Resources.HtmlEventMarriageSettlement
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.DivorceFiled"/>
    public static readonly EventVocabulary DivorceFiled = new(PointOrigin.DivorceFiled, KekuleConsts.Symbols.Legal, GedcomEventType.DIVF)
    {
        Describe = _ => Resources.HtmlEventDivorceFiled
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Divorce"/>
    public static readonly EventVocabulary Divorce = new(PointOrigin.Divorce, KekuleConsts.Symbols.Divorce, GedcomEventType.DIV);

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Annulment"/>
    public static readonly EventVocabulary Annulment = new(PointOrigin.Annulment, KekuleConsts.Symbols.Legal, GedcomEventType.ANUL)
    {
        Describe = _ => Resources.HtmlEventAnnulment
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Education"/>
    public static readonly EventVocabulary Education = new(PointOrigin.Education, KekuleConsts.Symbols.Education, GedcomEventType.EDUCFact)
    {
        HasPeriod = true,
        Describe = DescribeEducation
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Graduation"/>
    public static readonly EventVocabulary Graduation = new(PointOrigin.Graduation, KekuleConsts.Symbols.Education, GedcomEventType.GRAD)
    {
        Describe = _ => Resources.HtmlEventGraduation
    };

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

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Naturalisation"/>
    public static readonly EventVocabulary Naturalisation = new(PointOrigin.Naturalisation, KekuleConsts.Symbols.Legal, GedcomEventType.NATU)
    {
        Describe = _ => Resources.HtmlEventNaturalisation
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Occupation"/>
    public static readonly EventVocabulary Occupation = new(PointOrigin.Occupation, KekuleConsts.Symbols.Occupation, GedcomEventType.OCCUFact)
    {
        HasPeriod = true,
        Describe = GetName
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Retirement"/>
    public static readonly EventVocabulary Retirement = new(PointOrigin.Retirement, KekuleConsts.Symbols.Occupation, GedcomEventType.RETI)
    {
        Describe = _ => Resources.HtmlEventRetirement
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Religion"/>
    public static readonly EventVocabulary Religion = new(PointOrigin.Religion, KekuleConsts.Symbols.Religious, GedcomEventType.RELIFact)
    {
        HasPeriod = true,
        Describe = GetName
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Adoption"/>
    public static readonly EventVocabulary Adoption = new(PointOrigin.Adoption, KekuleConsts.Symbols.Legal, GedcomEventType.ADOP)
    {
        Describe = _ => Resources.HtmlEventAdoption
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.FreeEvent"/>
    /// <remarks>
    /// All but the Catholic confirmation of Ahnenblatt, which has its own vocabulary.
    /// </remarks>
    public static readonly EventVocabulary FreeEvent = new(PointOrigin.FreeEvent, KekuleConsts.Symbols.FreeEvent, GedcomEventType.GenericEvent)
    {
        ExceptTypeText = FIRMUNG_TYPE,
        HasPeriod = true,
        Describe = DescribeFreeEvent
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Will"/>
    public static readonly EventVocabulary Will = new(PointOrigin.Will, KekuleConsts.Symbols.Legal, GedcomEventType.WILL)
    {
        Describe = _ => Resources.HtmlEventWill
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Probate"/>
    public static readonly EventVocabulary Probate = new(PointOrigin.Probate, KekuleConsts.Symbols.Legal, GedcomEventType.PROB)
    {
        Describe = _ => Resources.HtmlEventProbate
    };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Death"/>
    public static readonly EventVocabulary Death = new(PointOrigin.Death, KekuleConsts.Symbols.Death, GedcomEventType.DEAT) { IsSingle = true };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Burial"/>
    public static readonly EventVocabulary Burial = new(PointOrigin.Burial, KekuleConsts.Symbols.Burial, GedcomEventType.BURI) { IsSingle = true };

    /// <inheritdoc cref="KekuleHtml.PointOrigin.Cremation"/>
    /// <remarks>
    /// Unlike the burial it does not stand in for a missing date of death.
    /// </remarks>
    public static readonly EventVocabulary Cremation = new(PointOrigin.Cremation, KekuleConsts.Symbols.Cremation, GedcomEventType.CREM);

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
        AdultChristening,
        Blessing,
        Ordination,
        Engagement,
        MarriageBanns,
        MarriageLicence,
        MarriageContract,
        Marriage,
        MarriageSettlement,
        DivorceFiled,
        Divorce,
        Annulment,
        Education,
        Graduation,
        Residence,
        Emigration,
        Immigration,
        Naturalisation,
        Occupation,
        Retirement,
        Religion,
        Adoption,
        FreeEvent,
        Will,
        Probate,
        Death,
        Burial,
        Cremation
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
    /// The TYPE with which an event does not count, because another vocabulary takes it. <see langword="null"/> for none.
    /// </summary>
    public string? ExceptTypeText { get; private init; }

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
            .Where(e => (TypeText == null || HasType(e, TypeText))
                     && (ExceptTypeText == null || !HasType(e, ExceptTypeText)));

        return IsSingle ? matches.Take(1) : matches;
    }

    /// <summary>
    /// The first and the last year of an event of this kind with the <paramref name="date"/>, both the same unless these events
    /// may last, see <see cref="HasPeriod"/>. <see langword="null"/> without a year.
    /// </summary>
    public (int From, int To)? GetYears(GedcomDate? date)
    {
        if (date?.TryGetYear1(out var from) != true)
            return null;

        var to = from;

        if (HasPeriod && date.TryGetYear2(out var last))
            to = last;

        return (from!.Value, to!.Value);
    }

    /// <summary>
    /// Whether the TYPE of <paramref name="marriage"/> allows that it is a civil one: it says so or it says nothing.
    /// </summary>
    public static bool MayBeCivilMarriage(GedcomEvent marriage) =>
        string.IsNullOrWhiteSpace(marriage.Classification) || HasType(marriage, CIVIL_MARRIAGE_TYPE);

    #endregion

    #region Helpers

    /// <summary>
    /// Whether the TYPE of <paramref name="evt"/> is <paramref name="type"/>, no matter how it is capitalised.
    /// </summary>
    private static bool HasType(GedcomEvent evt, string type) => string.Equals(evt.Classification?.Trim(), type, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The text written in the line of <paramref name="evt"/>, e.g. the name of an occupation or of a religion.
    /// </summary>
    private static string? GetName(GedcomEvent evt) => (evt as GedcomIndividualEvent)?.EventName ?? (evt as GedcomFamilyEvent)?.EventName;

    /// <summary>
    /// What the file says about the <paramref name="education"/>, like the name of a school, else just that it is one.
    /// </summary>
    private static string DescribeEducation(GedcomEvent education)
    {
        var name = GetName(education);

        return string.IsNullOrWhiteSpace(name) ? Resources.HtmlEventEducation : name;
    }

    /// <summary>
    /// The text and the TYPE the file gives <paramref name="freeEvent"/>: both as "text (type)", else the one there is.
    /// The parentheses keep the two apart, both being free text.
    /// </summary>
    private static string? DescribeFreeEvent(GedcomEvent freeEvent)
    {
        var text = GetName(freeEvent)?.Trim();
        var type = freeEvent.Classification?.Trim();

        if (string.IsNullOrEmpty(text))
            return type;

        return string.IsNullOrEmpty(type) ? text : $"{text} ({type})";
    }

    /// <summary>
    /// The kind of <paramref name="marriage"/> by its tag or TYPE: civil or religious. <see langword="null"/> for any other.
    /// </summary>
    private static string? DescribeMarriage(GedcomEvent marriage)
    {
        if (marriage.EventType == GedcomEventType.MRCI)
            return Resources.HtmlEventCivilMarriage;

        return marriage.Classification?.Trim().ToUpperInvariant() switch
        {
            CIVIL_MARRIAGE_TYPE => Resources.HtmlEventCivilMarriage,
            RELIGIOUS_MARRIAGE_TYPE => Resources.HtmlEventReligiousMarriage,
            _ => null
        };
    }

    #endregion
}
