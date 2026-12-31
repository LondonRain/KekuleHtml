// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim
namespace KekuleHtml;

/// <summary>
/// The kind of event a <see cref="PersonEvent"/> was taken from.
/// </summary>
public enum PointOrigin
{
    /// <summary>
    /// The birth of the person.
    /// </summary>
    Birth,

    /// <summary>
    /// The baptism of the person.
    /// </summary>
    Baptism,

    /// <summary>
    /// The confirmation of the person.
    /// </summary>
    /// <remarks>
    /// Protestant: mostly at about 14, the young person affirms the faith of the infant baptism and becomes a full member of the
    /// congregation. CONF is the GEDCOM tag for a confirmation of any denomination, Ahnenblatt uses it for this one.
    /// </remarks>
    Confirmation,

    /// <summary>
    /// The Catholic confirmation ("Firmung") of the person.
    /// </summary>
    /// <remarks>
    /// Catholic: a sacrament, mostly for teenagers and given by a bishop, which completes the baptism with the gift of the
    /// Holy Spirit.
    /// </remarks>
    CatholicConfirmation,

    /// <summary>
    /// The first communion of the person.
    /// </summary>
    /// <remarks>
    /// Catholic: the first time a child receives the Eucharist, mostly at about nine.
    /// </remarks>
    FirstCommunion,

    /// <summary>
    /// The bar mitzvah of the person.
    /// </summary>
    /// <remarks>
    /// Jewish: at 13 a boy comes of age religiously and is bound by the commandments from then on.
    /// </remarks>
    BarMitzvah,

    /// <summary>
    /// The bat mitzvah of the person.
    /// </summary>
    /// <remarks>
    /// Jewish: the same coming of age for a girl, at 12.
    /// </remarks>
    BatMitzvah,

    /// <summary>
    /// The christening of the person as an adult.
    /// </summary>
    /// <remarks>
    /// It says nothing about the birth, so it never stands in for it.
    /// </remarks>
    AdultChristening,

    /// <summary>
    /// A blessing of the person.
    /// </summary>
    /// <remarks>
    /// A religious wish for God's favour, which is no baptism.
    /// </remarks>
    Blessing,

    /// <summary>
    /// The ordination of the person.
    /// </summary>
    /// <remarks>
    /// Being admitted to a religious office, for example as a priest or a pastor.
    /// </remarks>
    Ordination,

    /// <summary>
    /// An engagement of the person.
    /// </summary>
    Engagement,

    /// <summary>
    /// The banns of a marriage of the person.
    /// </summary>
    /// <remarks>
    /// The public announcement before the wedding, so that objections can be raised.
    /// </remarks>
    MarriageBanns,

    /// <summary>
    /// The licence to marry which the person was given.
    /// </summary>
    MarriageLicence,

    /// <summary>
    /// A marriage contract of the person.
    /// </summary>
    MarriageContract,

    /// <summary>
    /// A marriage of the person, taken from the family in which the person is a spouse.
    /// </summary>
    Marriage,

    /// <summary>
    /// A marriage settlement of the person.
    /// </summary>
    /// <remarks>
    /// An agreement on property made for a marriage.
    /// </remarks>
    MarriageSettlement,

    /// <summary>
    /// The filing for a divorce of the person.
    /// </summary>
    DivorceFiled,

    /// <summary>
    /// A divorce of the person, taken from the family in which the person is a spouse.
    /// </summary>
    Divorce,

    /// <summary>
    /// The annulment of a marriage of the person.
    /// </summary>
    /// <remarks>
    /// The marriage is declared to have never been valid.
    /// </remarks>
    Annulment,

    /// <summary>
    /// An education of the person.
    /// </summary>
    Education,

    /// <summary>
    /// A graduation of the person.
    /// </summary>
    Graduation,

    /// <summary>
    /// A residence or census of the person, either of the person alone or of a family in which the person is a spouse.
    /// </summary>
    Residence,

    /// <summary>
    /// An emigration of the person.
    /// </summary>
    Emigration,

    /// <summary>
    /// An immigration of the person.
    /// </summary>
    Immigration,

    /// <summary>
    /// The naturalisation of the person.
    /// </summary>
    Naturalisation,

    /// <summary>
    /// An occupation of the person.
    /// </summary>
    Occupation,

    /// <summary>
    /// The retirement of the person.
    /// </summary>
    Retirement,

    /// <summary>
    /// The religion of the person.
    /// </summary>
    Religion,

    /// <summary>
    /// The adoption of the person.
    /// </summary>
    Adoption,

    /// <summary>
    /// An event the file describes itself (EVEN), of the person or of a family in which the person is a spouse.
    /// </summary>
    FreeEvent,

    /// <summary>
    /// A will of the person.
    /// </summary>
    Will,

    /// <summary>
    /// The probate of the estate of the person.
    /// </summary>
    /// <remarks>
    /// A court proves the will and settles what the person left behind.
    /// </remarks>
    Probate,

    /// <summary>
    /// The death of the person.
    /// </summary>
    Death,

    /// <summary>
    /// The burial of the person.
    /// </summary>
    Burial,

    /// <summary>
    /// The cremation of the person.
    /// </summary>
    Cremation
}
