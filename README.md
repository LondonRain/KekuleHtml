# Einleitung

[![en](https://img.shields.io/badge/lang-en-red.svg)](docs/README.en.md)
[![de](https://img.shields.io/badge/lang-de-green.svg)](README.md)

[![Licence](https://img.shields.io/github/license/LondonRain/KekuleHtml)](licence.txt)
[![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
[![Windows](https://img.shields.io/badge/Windows-10%2B-steelblue)](https://www.microsoft.com/windows)
[![macOS](https://img.shields.io/badge/macOS-lightsteelblue?logo=apple&logoColor=black)](#macos-und-linux)
[![Linux](https://img.shields.io/badge/Linux-lightsteelblue?logo=linux&logoColor=black)](#macos-und-linux)
[![Release](https://img.shields.io/github/v/release/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/releases/latest)
[![Last Commit](https://img.shields.io/github/last-commit/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/commits/main)
[![Downloads](https://img.shields.io/github/downloads/LondonRain/KekuleHtml/total)](https://github.com/LondonRain/KekuleHtml/releases/latest)

<p align="center">
  <img src="docs/img/KekuleHtmlBanner.png" width="640" />
</p>

1. [Beschreibung](#beschreibung)
2. [Installation](#installation)
3. [Erste Schritte](#erste-schritte)
   - [Oberfläche](#oberfläche)
   - [Ahnenblatt](#ahnenblatt)
4. [Funktionen](#funktionen)
   - [Inhalt & Zeitliche Einordnung der Generationen](#inhalt--zeitliche-einordnung-der-generationen)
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

**KekuleHtml** ist entstanden, um persönliche Ahnenforschungsdaten auszuwerten.

Basierend auf einer [GEDCOM](https://de.wikipedia.org/wiki/Gedcom)-Datei erstellt es eine kompakte **HTML-Ahnenliste** nach [Kekule](https://de.wikipedia.org/wiki/Kekule-Nummer), die bspw. bei der Orientierung in den eigenen Daten und Verzeichnisstrukturen der Quellen helfen kann.

Zusätzlich erstellt es eine **Generationenstatistik** und - so dafür Geodaten vorhanden sind - eine **Karte**, die es erlaubt Migrationsbewegungen über die verschiedenen Generationen und Familienzweige hinweg zu visualisieren. Ein weiterer Abschnitt fasst pro Familienzweig die **häufigsten Orte und Familiennamen** zusammen und zeigt so auf einen Blick, wo die eigenen Forschungsdaten schwerpunktmäßig liegen.

## Installation

Benötigt werden Windows ab Version 10 und die [.NET Desktop Runtime 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) für x64. Die Runtime muss nicht vorab installiert werden, bei Bedarf meldet sich das Programm beim ersten Start.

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

![Bedienoberfläche](docs/img/ui.png)

1. Die GEDCOM-Datei über **Durchsuchen ...** auswählen oder auf das Fenster ziehen.
2. Unter **Startperson auswählen ...** die Startperson festlegen, Tippen filtert die Liste. Unter **Generationen** lässt sich die Ausgabe begrenzen.
3. **HTML-Datei erstellen** anklicken, auf Wunsch öffnet sich die Datei direkt im Browser. Ein Klick auf den Pfad unter **Ausgabe** öffnet ihren Ordner.

Die HTML-Datei liegt neben der GEDCOM-Datei, ist nach der Startperson benannt, zum Beispiel `kekule_KENNEDY_John_Fitzgerald_1917.html`, und überschreibt eine vorhandene Datei gleichen Namens.

### Ahnenblatt

Für eine Integration in die Software [Ahnenblatt](https://www.ahnenblatt.de/) siehe [hier](docs/ReadmeAB.md).

## Funktionen

### Inhalt & Zeitliche Einordnung der Generationen

Es wird ein **Inhaltsverzeichnis** mit Links zu jeder Generation ausgegeben.

![Inhalt & Zeitliche Einordnung der Generationen](docs/img/toc.png)

Außerdem wird ein **Zeitleistendiagramm** erzeugt, welches die Lebensspanne der einzelnen Generationen darstellt. Die grauen Balken gehen vom kleinsten Geburts- bis zum größten Sterbedatum. Gibt es in der Generation nicht bei jeder Person Sterbedaten und ist mindestens eines der Geburtsjahre 110 oder weniger Jahre her, wird angenommen, dass die Generation noch lebt und der Balken erstreckt sich bis ins aktuelle Jahr. Die blauen Balken stellen die jeweilige Zeitspanne vom Median der Geburts- und Sterbejahre dar. Die Balken sind ebenfalls klickbar und springen dann zur Auflistung der jeweiligen Generation.

### Geographische Verteilung der Ahnenlinien

Haben die Orte [Koordinaten](https://gedcom.io/specifications/FamilySearchGEDCOMv7.html#latitude), wird eine **Karte** ausgegeben. Aus den Ortsnamen selbst werden keine ermittelt.

![Karte der geographischen Verteilung der Ahnenlinien](docs/img/migration_map.png)

Die Ereignisse werden nach Ort und Familienzweig zu **Clustern** zusammengefasst. Die Farben der vier Zweige, ausgehend von den Großeltern nach [Mary Hill](http://www.genrootsorganizer.com/p/13-steps.html), bleiben auch bei einer Rot-Grün-Sehschwäche unterscheidbar. Je größer ein Kreis, desto mehr Ereignisse haben dort stattgefunden. Je heller er ist, desto älter ist das erste davon.

Kreise mehrerer Familienzweige am selben Ort liegen leicht versetzt nebeneinander.

![Cluster mit Offset](docs/img/migration_map_offset.png)

Einzelne **Familienzweige** lassen sich über das Ebenen-Symbol in der Karte oder mit einem Klick auf die Legende ausblenden. Gedruckt wird die Karte so, wie sie gerade angezeigt wird.

Der Schalter **Nur Geburtsorte** beschränkt die Karte und die Orte in den Kacheln auf die Geburten und zeigt so die Herkunft der Vorfahren. Fehlen bei einer Geburt Ort oder Jahr, zählt stattdessen die Taufe. Die Kreise haben dann einen größeren Maßstab, ihre Größen sind deshalb nur innerhalb einer Ansicht vergleichbar.

Ein Klick auf einen Kreis zeigt Ortsname, Anzahl und Zeitraum der Ereignisse, unter **Details** auch die Personen mit den Jahren.

Die Karte zeigt die folgenden Ereignisse einer Person und ihrer Familie, sofern der Ort Koordinaten hat:

| Zeichen | Ereignis |
|:---:|---|
| `*` | Geburt |
| ≈ | Taufe |
| ✦ | Konfirmation, Firmung, Erstkommunion, Bar oder Bat Mizwa |
| ⚭ | Heirat, standesamtlich oder kirchlich |
| ⚮ | Scheidung |
| ⌂ | Wohnort oder Volkszählung |
| → | Auswanderung |
| ← | Einwanderung |
| ⚒︎ | Beruf |
| ✦ | Religionszugehörigkeit |
| † | Tod |
| ⚰︎ | Bestattung |

![Cluster-Details](docs/img/migration_map_details.png)

### Häufigste Orte und Familiennamen der Ahnenlinien

Direkt unter der Karte zeigen **Kacheln** für die vier Familienzweige und eine Gesamtleiste, wo die eigenen Forschungsdaten schwerpunktmäßig liegen und welche Familiennamen am häufigsten vorkommen.

![Kacheln der häufigsten Orte und Familiennamen](docs/img/research_focus_cards.png)

Orte werden nach Ereignissen gezählt, Familiennamen nach Personen. Anders als bei der Karte zählen auch Orte ohne Koordinaten, und Personen werden über [Ahnenschwund](https://de.wikipedia.org/wiki/Ahnenschwund) hinweg nur einmal gezählt.

Der **Kopieren-Knopf** neben der Überschrift legt den Abschnitt als reinen Text in die Zwischenablage, etwa zum Teilen in einem Forum oder Chat.

### Kekule-Liste

In der **Ahnenliste** stehen pro Generation alle Personen in kompakter Form, farbig nach Familienzweig, dazu der Zeitraum der Geburten und Todesfälle sowie Durchschnitt und Median der Lebensspanne.

Fehlt das Geburts- oder Sterbedatum, tritt das Datum der Taufe (≈) oder der Bestattung (⚰︎) an seine Stelle, auch in Zeitleiste und Statistik.

Der Schalter **Details anzeigen** rechts neben der Überschrift blendet unter jeder Person ihre Ereignisse, Berufe und Religion ein, mit denselben Zeichen wie in den [Popups der Karte](#geographische-verteilung-der-ahnenlinien).

![Ahnenliste](docs/img/kekule.png)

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

| Parameter (mit Beispiel) | Beschreibung |
| ------------------------ | ------------ |
| `kennedy.ged` | Pfad zur GEDCOM-Datei. Die Oberfläche lädt sie direkt. |
| `-filterNames kennedy` | Zeigt nur Personen, deren Name den Suchbegriff enthält. Groß- und Kleinschreibung sind egal. Mehrere Wörter gehören in Anführungszeichen, etwa `-filterNames "John Kennedy"`. Dann müssen alle Wörter im Namen vorkommen. |
| `-maxGenerations 12` | Anzahl der Generationen. Standard ist 20, höchstens 63. |
| `-lang en` | Sprache, `de` oder `en`. Ohne oder bei unbekannter Angabe gilt die Systemsprache. |

### macOS und Linux

Die Konsolenapplikation läuft grundsätzlich auch unter macOS und Linux. Eine Bedienoberfläche gibt es hier allerdings nicht, da diese auf WPF basiert und ausschließlich unter Windows läuft. So richtet sich diese Version an erfahrenere Anwender, die wissen wie ein Terminal zu bedienen ist.

Vorausgesetzt wird die [.NET-10-Laufzeitumgebung](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Hier genügt die einfache Variante ".NET Runtime" in der zum Gerät passenden Architektur. Für Apple Silicon (M1 und neuer) ist das Arm64, für ältere Macs mit Intel-Prozessor x64.

Das passende Archiv hat den Namenszusatz **`macOS-Linux-Console`**, siehe [Installation](#installation).

Der Start erfolgt im Terminal über `dotnet`:

`dotnet KekuleHtml.dll kennedy.ged`

## Lizenz und Dank

Wie [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom) steht **KekuleHtml** unter der [AGPL 3.0](licence.txt).

- **KekuleHtml** nutzt [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom) zum Parsen der GEDCOM-Datei.
- [Leaflet](https://leafletjs.com/) wird mit [OpenStreetMap.de](https://www.openstreetmap.de/)-Daten zur Kartendarstellung verwendet.
- [Leaflet Control FullScreen](https://github.com/brunob/leaflet.fullscreen) ergänzt einen Vollbildknopf für die Karte.
- Die [Kennedy Family](https://github.com/D-Jeffrey/gedcom-samples/tree/main#kennedy)-Beispiel-GEDCOM-Datei von [gedcom-samples](https://github.com/D-Jeffrey/gedcom-samples) wurde zum Erstellen der Dokumentation genutzt.

Herzlichen Dank an alle!