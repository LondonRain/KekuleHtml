// SPDX-License-Identifier: AGPL-3.0-or-later
// Copyright (C) 2026 Tim

namespace KekuleHtml.Tests;

/// <summary>
/// Tests the file name of the report, which is built from the name and the year of birth of the start person.
/// </summary>
[TestClass]
public sealed class ReportFileNameTests
{
    #region Setup

    /// <summary>
    /// Pins culture and UI culture to German before each test.
    /// </summary>
    [TestInitialize]
    public void PinCulture() => UnitTestHelper.PinCulture();

    #endregion

    #region Tests

    // Letters, digits and hyphens stay, every run of anything else becomes a single "_".
    [TestMethod]
    [DataRow("Muster, Anna", 1900, "kekule_Muster_Anna_1900.html")]
    [DataRow("Muster, Anna", null, "kekule_Muster_Anna.html")]
    [DataRow("Müller-Łukasz, Änne (geb. O'Neil)", null, "kekule_Müller-Łukasz_Änne_geb_O_Neil.html")]
    [DataRow("A/B\\C:D*E?F\"G<H>I|J", null, "kekule_A_B_C_D_E_F_G_H_I_J.html")]
    [DataRow(" .Muster. ", null, "kekule_Muster.html")]
    [DataRow("N.N.", 1900, "kekule_N_N_1900.html")]
    [DataRow("?", 1900, "kekule.html")]
    [DataRow("---", null, "kekule.html")]
    [DataRow(null, 1900, "kekule.html")]
    public void The_name_is_reduced_to_safe_characters(string? name, int? year, string expected)
    {
        var fileName = ReportFileNameHelper.Create(name, year);

        Assert.AreEqual(expected, fileName);
    }

    // The name is cut after 100 characters, the year stays.
    [TestMethod]
    public void A_long_name_is_cut_and_keeps_the_year()
    {
        var fileName = ReportFileNameHelper.Create(new string('a', 150), 1900);

        Assert.AreEqual($"kekule_{new string('a', 100)}_1900.html", fileName);
    }

    // The year is that of the birth, else that of the baptism.
    [TestMethod]
    [DataRow("1 BIRT\n2 DATE 1 FEB 1900\n1 CHR\n2 DATE 3 FEB 1901", "kekule_Test_Anna_1900.html")]
    [DataRow("1 CHR\n2 DATE 3 FEB 1901", "kekule_Test_Anna_1901.html")]
    [DataRow("1 DEAT\n2 DATE 4 MAR 1970", "kekule_Test_Anna.html")]
    public async Task The_surname_comes_first_and_the_year_of_birth_last(string events, string expected)
    {
        var person = (await UnitTestHelper.ReadAdapterAsync(events)).Individuals.Single();

        var fileName = ReportFileNameHelper.Create(person);

        Assert.AreEqual(expected, fileName);
    }

    #endregion
}
