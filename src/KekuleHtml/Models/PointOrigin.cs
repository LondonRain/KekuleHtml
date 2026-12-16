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
    /// A marriage of the person, taken from the family in which the person is a spouse.
    /// </summary>
    Marriage,

    /// <summary>
    /// A divorce of the person, taken from the family in which the person is a spouse.
    /// </summary>
    Divorce,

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
    /// An occupation of the person.
    /// </summary>
    Occupation,

    /// <summary>
    /// The religion of the person.
    /// </summary>
    Religion,

    /// <summary>
    /// The death of the person.
    /// </summary>
    Death,

    /// <summary>
    /// The burial of the person.
    /// </summary>
    Burial
}
