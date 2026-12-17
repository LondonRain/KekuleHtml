# Einleitung

[![en](https://img.shields.io/badge/lang-en-red.svg)](docs/README.en.md)
[![de](https://img.shields.io/badge/lang-de-green.svg)](README.md)

[![Licence](https://img.shields.io/github/license/LondonRain/KekuleHtml)](licence.txt)
[![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
[![Windows](https://img.shields.io/badge/Windows-10%2B-steelblue)](#installation)
[![macOS](https://img.shields.io/badge/macOS-lightsteelblue?logo=apple&logoColor=black)](#macos-und-linux)
[![Linux](https://img.shields.io/badge/Linux-lightsteelblue?logo=linux&logoColor=black)](#macos-und-linux)
[![Release](https://img.shields.io/github/v/release/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/releases/latest)
[![Last Commit](https://img.shields.io/github/last-commit/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/commits/main)
[![Downloads](https://img.shields.io/github/downloads/LondonRain/KekuleHtml/total)](https://github.com/LondonRain/KekuleHtml/releases/latest)

<p align="center">
  <img src="docs/img/KekuleHtmlBanner.png" />
</p>

1. [Beschreibung](#beschreibung)
2. [Installation](#installation)
3. [Erste Schritte](#erste-schritte)
   - [Oberfläche](#oberfläche)
   - [Ahnenblatt](#ahnenblatt)
4. [Funktionen](#funktionen)
   - [Inhalt & Zeitliche Einordnung der Generationen](#inhalt--zeitliche-einordnung-der-generationen)
   - [Ereignisse](#ereignisse)
   - [Geographische Verteilung der Ahnenlinien](#geographische-verteilung-der-ahnenlinien)
   - [Häufigste Orte und Familiennamen der Ahnenlinien](#häufigste-orte-und-familiennamen-der-ahnenlinien)
   - [Kekule-Liste](#kekule-liste)
   - [Drucken](#drucken)
5. [Für Fortgeschrittene](#für-fortgeschrittene)
   - [Konsole](#konsole)
   - [Parameter](#parameter)
   - [macOS und Linux](#macos-und-linux)
6. [Lizenz und Dank](#lizenz-und-dank)

## Beschreibung

**KekuleHtml** wertet die eigene Ahnenforschung aus. Aus einer GEDCOM-Datei erstellt es eine kompakte **HTML-Ahnenliste** nach [Kekule](https://de.wikipedia.org/wiki/Kekule-Nummer). Sie erleichtert die Orientierung in den eigenen Daten und zeigt auf Wunsch zu jeder Person **Ereignisse, Berufe und Religion**.

Dazu kommen eine **Generationenstatistik** und, sofern Geodaten vorhanden sind, eine **Karte**, mit der sich Migrationsbewegungen über die verschiedenen Generationen und Familienzweige hinweg nachvollziehen lassen. Die **häufigsten Orte und Familiennamen** je Zweig zeigen auf einen Blick, wo die Schwerpunkte der Forschung liegen.

Das Ergebnis ist eine einzige HTML-Datei zum Ansehen, Drucken und Weitergeben. Die Daten werden dabei nirgends hochgeladen.

https://github.com/user-attachments/assets/49f4d2fc-cb64-41e7-9494-76ca027ab4a1

<sub>The video and the screenshots are in German. The program is also available in [English](docs/README.en.md) and follows the system language.</sub>

## Installation

> [!NOTE]
> Benötigt werden Windows ab Version 10 und die [.NET Desktop Runtime 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) für x64. Die Runtime muss nicht vorab installiert werden, bei Bedarf meldet sich das Programm beim ersten Start.

1. Beim [neuesten Release](https://github.com/LondonRain/KekuleHtml/releases/latest) unter **Assets** das passende Archiv herunterladen:

   | Archiv | Wofür |
   |---|---|
   | `KekuleHtml-v<Version>.zip` | Windows |
   | `KekuleHtml-v<Version>-AhnenblattPlugin.zip` | [Plugin für Ahnenblatt](docs/ReadmeAB.md) |
   | `KekuleHtml-v<Version>-macOS-Linux-Console.zip` | [macOS und Linux](#macos-und-linux) |

2. Für Windows: Rechtsklick auf das Archiv und **Alle extrahieren** wählen.
3. Im entpackten Ordner `KekuleHtmlUi.exe` doppelklicken.

Beim ersten Start können zwei Meldungen erscheinen:

- **"Der Computer wurde durch Windows geschützt"**: Das Programm ist nicht signiert. Auf **Weitere Informationen** und dann auf **Trotzdem ausführen** klicken.
- **"You must install .NET Desktop Runtime to run this application."**: Auf **Download it now** klicken. Der Browser lädt dann von Microsoft die Datei `windowsdesktop-runtime-<Version>-win-x64.exe` herunter. Diese ausführen und KekuleHtml erneut starten.

## Erste Schritte

### Oberfläche

Die `KekuleHtmlUi.exe` starten.

<img src="docs/img/ui.png" width="450" alt="Bedienoberfläche" />

1. Die GEDCOM-Datei über **Durchsuchen ...** auswählen oder auf das Fenster ziehen.
2. Unter **Startperson auswählen ...** die Startperson festlegen, Tippen filtert die Liste. Unter **Generationen** lässt sich die Ausgabe begrenzen.
3. **HTML-Datei erstellen** anklicken, auf Wunsch öffnet sich die Datei direkt im Browser. Ein Klick auf den Pfad unter **Ausgabe** öffnet ihren Ordner.

Die HTML-Datei liegt neben der GEDCOM-Datei, ist nach der Startperson benannt, zum Beispiel `kekule_KENNEDY_John_Fitzgerald_1917.html`, und überschreibt eine vorhandene Datei gleichen Namens.

Über **Hilfe** und **Nach Updates suchen** lässt sich prüfen, ob es eine neuere Version gibt.

### Ahnenblatt

Für eine Integration in die Software [Ahnenblatt](https://www.ahnenblatt.de/) siehe [hier](docs/ReadmeAB.md).

## Funktionen

### Inhalt & Zeitliche Einordnung der Generationen

Es wird ein **Inhaltsverzeichnis** mit Links zu jeder Generation ausgegeben.

![Inhalt & Zeitliche Einordnung der Generationen](docs/img/toc.png)

Außerdem wird ein **Zeitleistendiagramm** erzeugt, welches die Lebensspanne der einzelnen Generationen darstellt. Die grauen Balken gehen vom kleinsten Geburts- bis zum größten Sterbedatum. Gibt es in der Generation nicht bei jeder Person Sterbedaten und ist mindestens eines der Geburtsjahre 110 oder weniger Jahre her, wird angenommen, dass die Generation noch lebt und der Balken erstreckt sich bis ins aktuelle Jahr. Die blauen Balken stellen die jeweilige Zeitspanne vom Median der Geburts- und Sterbejahre dar. Die Balken sind ebenfalls klickbar und springen dann zur Auflistung der jeweiligen Generation.

### Ereignisse

Karte, Kacheln und Ahnenliste beruhen auf denselben **Ereignissen** einer Person und ihrer Familie. Die [Karte](#geographische-verteilung-der-ahnenlinien) braucht dafür Ort, Jahr und Koordinaten, die [Kacheln](#häufigste-orte-und-familiennamen-der-ahnenlinien) Ort und Jahr. Die [Ahnenliste](#kekule-liste) zeigt auch Ereignisse, denen Ort oder Jahr fehlt.

| Zeichen | Ereignis |
|:---:|---|
| \* | Geburt |
| ≈ | Taufe |
| ✦ | Konfirmation, Firmung, Erstkommunion, Bar oder Bat Mizwa, Erwachsenentaufe, Segnung, Ordination, Religionszugehörigkeit |
| ⚬ | Verlobung |
| ⚭ | Heirat, standesamtlich oder kirchlich |
| ⚮ | Scheidung |
| § | Aufgebot, Heiratserlaubnis, Ehevertrag, Ehevergleich, Scheidungsantrag, Annullierung, Einbürgerung, Adoption, Testament, Nachlass |
| 🎓︎ | Ausbildung oder Abschluss |
| ⌂ | Wohnort oder Volkszählung |
| → | Auswanderung |
| ← | Einwanderung |
| ⚒︎ | Beruf oder Ruhestand |
| • | Selbst angelegte Ereignisse |
| † | Tod |
| ⚰︎ | Bestattung |
| ⚱︎ | Einäscherung |

### Geographische Verteilung der Ahnenlinien

Haben die Orte [Koordinaten](https://gedcom.io/specifications/FamilySearchGEDCOMv7.html#latitude), wird eine **Karte** ausgegeben. Aus den Ortsnamen selbst werden keine ermittelt.

<img src="docs/img/migration_map.png" width="838" alt="Karte der geographischen Verteilung der Ahnenlinien" />

Die Ereignisse werden nach Ort und Familienzweig zu **Clustern** zusammengefasst. Die Farben der vier Zweige, ausgehend von den Großeltern nach [Mary Hill](http://www.genrootsorganizer.com/p/13-steps.html), bleiben auch bei einer Rot-Grün-Sehschwäche unterscheidbar. Je größer ein Kreis, desto mehr Ereignisse haben dort stattgefunden. Je heller er ist, desto älter ist das erste davon. Kreise mehrerer Familienzweige am selben Ort liegen leicht versetzt nebeneinander.

Einzelne **Familienzweige** lassen sich über das Ebenen-Symbol in der Karte oder mit einem Klick auf die Legende ausblenden. Gedruckt wird die Karte so, wie sie gerade angezeigt wird.

Der Schalter **Nur Geburtsorte** beschränkt die Karte und die Orte in den Kacheln auf die Geburten und zeigt so die Herkunft der Vorfahren. Fehlen bei einer Geburt Ort oder Jahr, zählt stattdessen die Taufe. Die Kreise haben dann einen größeren Maßstab, ihre Größen sind deshalb nur innerhalb einer Ansicht vergleichbar.

Ein Klick auf einen Kreis zeigt Ortsname, Familienzweig, Anzahl und Zeitraum der [Ereignisse](#ereignisse), unter **Details** auch die Personen mit den Jahren.

<img src="docs/img/migration_map_details.png" width="400" alt="Cluster-Details" />

### Häufigste Orte und Familiennamen der Ahnenlinien

Direkt unter der Karte zeigen **Kacheln** für die vier Familienzweige und eine Gesamtleiste, wo die eigenen Forschungsdaten schwerpunktmäßig liegen und welche Familiennamen am häufigsten vorkommen.

<img src="docs/img/research_focus_cards.png" width="838" alt="Kacheln der häufigsten Orte und Familiennamen" />

Orte werden nach [Ereignissen](#ereignisse) gezählt, Familiennamen nach Personen. Anders als bei der Karte zählen auch Orte ohne Koordinaten, und Personen werden über [Ahnenschwund](https://de.wikipedia.org/wiki/Ahnenschwund) hinweg nur einmal gezählt.

Der **Kopieren-Knopf** neben der Überschrift legt den Abschnitt als reinen Text in die Zwischenablage, etwa zum Teilen in einem Forum oder Chat.

### Kekule-Liste

In der **Ahnenliste** stehen pro Generation alle Personen in kompakter Form, farbig nach Familienzweig, dazu der Zeitraum der Geburten und Todesfälle sowie Durchschnitt und Median der Lebensspanne.

Fehlt das Geburts- oder Sterbedatum, tritt das Datum der Taufe (≈) oder der Bestattung (⚰︎) an seine Stelle, auch in Zeitleiste und Statistik.

![Ahnenliste](docs/img/kekule.png)

Der Schalter **Details anzeigen** rechts neben der Überschrift blendet unter jeder Person ihre [Ereignisse](#ereignisse) ein.

![Ahnenliste mit Details](docs/img/kekule_details.png)

### Drucken

Der **Drucken-Knopf** neben einer Überschrift druckt nur diesen Abschnitt, der an der obersten Überschrift das gesamte Dokument. Einzeln gedruckt kommen Zeitleiste und Karte im Querformat, die Karte im gerade sichtbaren Ausschnitt.

## Für Fortgeschrittene

### Konsole

Als Kommandozeilenparameter muss die eigene GEDCOM-Datei angegeben werden:
`KekuleHtml.exe kennedy.ged`

Eine alphabetisch sortierte Liste aller in der Datei existierenden Personen wird ausgegeben. Die Startperson (Kekule-Nummer 0) muss durch Eingabe ihrer vorstehenden Nummer ausgewählt werden.

![Startperson auswählen](docs/img/select_start_person.png)

Anschließend wird die HTML-Datei erzeugt, wie unter ["Oberfläche"](#oberfläche) beschrieben. Sie wird nicht automatisch im Browser geöffnet.

### Parameter

Diese Parameter gelten für Konsole und Oberfläche.

| Parameter&nbsp;(mit&nbsp;Beispiel) | Beschreibung |
| ------------------------ | ------------ |
| `kennedy.ged` | Pfad zur GEDCOM-Datei. Die Oberfläche lädt sie direkt. |
| `-filterNames kennedy` | Zeigt nur Personen, deren Name den Suchbegriff enthält. Groß- und Kleinschreibung sind egal. Mehrere Wörter gehören in Anführungszeichen, etwa `-filterNames "John Kennedy"`. Dann müssen alle Wörter im Namen vorkommen. |
| `-maxGenerations 12` | Anzahl der Generationen. Standard ist 20, höchstens 63. |
| `-lang en` | Sprache, `de` oder `en`. Ohne oder bei unbekannter Angabe gilt die Systemsprache. |

### macOS und Linux

Die Konsolenapplikation läuft grundsätzlich auch unter macOS und Linux. Eine Bedienoberfläche gibt es hier allerdings nicht, da diese auf WPF basiert und ausschließlich unter Windows läuft. So richtet sich diese Version an erfahrenere Anwender, die wissen wie ein Terminal zu bedienen ist.

Vorausgesetzt wird die [.NET-10-Laufzeitumgebung](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Hier genügt die einfache Variante ".NET Runtime" in der zum Gerät passenden Architektur.

Das passende Archiv hat den Namenszusatz **`macOS-Linux-Console`**, siehe [Installation](#installation).

Der Start erfolgt im Terminal über `dotnet`:

`dotnet KekuleHtml.dll kennedy.ged`

## Lizenz und Dank

**KekuleHtml** liest GEDCOM-Dateien mit [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom) und steht deshalb ebenfalls unter der [AGPL 3.0](licence.txt).

Herzlichen Dank an alle, deren [Bibliotheken und Daten](docs/THIRD-PARTY-NOTICES.md) KekuleHtml nutzt!