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
  <img src="docs/img/KekuleHtmlBanner.png" />
</p>

1. [Beschreibung](#beschreibung)
2. [Voraussetzungen](#voraussetzungen)
3. [Aufruf](#aufruf)
   - [Oberfläche](#oberfläche)
   - [macOS und Linux](#macos-und-linux)
   - [Parameter](#parameter)
   - [Ahnenblatt](#ahnenblatt)
4. [Funktionen](#funktionen)
   - [Inhalt & Zeitliche Einordnung der Generationen](#inhalt--zeitliche-einordnung-der-generationen)
   - [Geographische Verteilung der Ahnenlinien](#geographische-verteilung-der-ahnenlinien)
   - [Häufigste Orte und Familiennamen der Ahnenlinien](#häufigste-orte-und-familiennamen-der-ahnenlinien)
   - [Kekule-Liste](#kekule-liste)
   - [Drucken](#drucken)
5. [Abhängigkeiten](#abhängigkeiten)
   - [Lizenz](#lizenz)

## Beschreibung

**KekuleHtml** ist entstanden, um persönliche Ahnenforschungsdaten auszuwerten.

Basierend auf einer [GEDCOM](https://de.wikipedia.org/wiki/Gedcom)-Datei erstellt es eine kompakte HTML-Ahnenliste nach [Kekule](https://de.wikipedia.org/wiki/Kekule-Nummer), die bspw. bei der Orientierung in den eigenen Daten und Verzeichnisstrukturen der Quellen helfen kann.

Zusätzlich erstellt es eine Generationenstatistik und - so dafür Geodaten vorhanden sind - eine Karte, die es erlaubt Migrationsbewegungen über die verschiedenen Generationen und Familienzweige hinweg zu visualisieren. Ein weiterer Abschnitt fasst pro Familienzweig die häufigsten Orte und Familiennamen zusammen und zeigt so auf einen Blick, wo die eigenen Forschungsdaten schwerpunktmäßig liegen.

## Voraussetzungen

- > ℹ️ Die Anwendung setzt die [.NET-10-Laufzeitumgebung](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) voraus. Für Windows wird üblicherweise die Variante **".NET Desktop Runtime für Windows x64"** von der .NET-Downloadseite benötigt. Zur Nutzung unter macOS siehe den Abschnitt ["macOS und Linux"](#macos-und-linux).
- Für die Kartenfunktionalität müssen die Orte georeferenziert worden sein. Eine eigene Georeferenzierung auf Basis der Ortsnamen findet nicht statt. Siehe Abschnitt ["Geographische Verteilung der Ahnenlinien"](#geographische-verteilung-der-ahnenlinien).

## Aufruf

Als Kommandozeilenparameter muss die eigene GEDCOM-Datei angegeben werden:
`KekuleHtml.exe kennedy.ged`

Eine alphabetisch sortierte Liste aller in der Datei existierenden Personen wird ausgegeben. Die Startperson (Kekule-Nummer 0) muss durch Eingabe ihrer vorstehenden Nummer ausgewählt werden.

![Startperson auswählen](docs/img/select_start_person.png)

Anschließend wird im selben Verzeichnis wie die GEDCOM-Datei eine HTML-Datei erzeugt. Diese wird nicht automatisch im Browser geöffnet.

Der Dateiname setzt sich aus Nachname, Vornamen und Geburtsjahr der Startperson zusammen, zum Beispiel `kekule_KENNEDY_John_Fitzgerald_1917.html`. Ohne Geburtsjahr zählt das Taufjahr, und fehlt beides, entfällt die Jahreszahl. Leerzeichen und Sonderzeichen werden durch `_` ersetzt und sehr lange Namen gekürzt. Hat die Startperson keinen Namen, heißt die Datei `kekule.html`. Eine vorhandene Datei mit demselben Namen wird überschrieben.

### Oberfläche

Es gibt aber auch eine Bedienoberfläche. Dazu die `KekuleHtmlUi.exe` starten.

![Bedienoberfläche](docs/img/ui.png)

Über "Durchsuchen ..." kann eine GEDCOM-Datei ausgewählt werden. Alternativ lässt sich diese per Drag and Drop (etwa aus dem Windows Explorer heraus) auf das Fenster ziehen und so öffnen. Unter "Startperson auswählen ..." lässt sich eine Auswahlliste öffnen, um diese festzulegen. Wenn man in das Textfeld tippt, wird die Auswahlliste entsprechend gefiltert. Unter "Generationen" lässt sich die Ausgabe auf eine festgelegte Anzahl an Generationen begrenzen. Über ein Häkchen lässt sich festlegen, ob die nach einem Klick auf "HTML-Datei erstellen" generierte Datei direkt geöffnet werden soll. Unter "Ausgabe" steht danach der Pfad der Datei. Ein Klick darauf öffnet den Ordner im Windows Explorer und markiert die Datei.

### macOS und Linux

Die Konsolenapplikation läuft grundsätzlich auch unter macOS und Linux. Eine Bedienoberfläche gibt es hier allerdings nicht, da diese auf WPF basiert und ausschließlich unter Windows läuft. So richtet sich diese Version an erfahrenere Anwender, die wissen wie ein Terminal zu bedienen ist.

Vorausgesetzt wird die [.NET-10-Laufzeitumgebung](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Hier genügt die einfache Variante ".NET Runtime" in der zum Gerät passenden Architektur. Für Apple Silicon (M1 und neuer) ist das Arm64, für ältere Macs mit Intel-Prozessor x64.

Im [Release](https://github.com/LondonRain/KekuleHtml/releases/latest) liegt ein eigenes Archiv bereit, erkennbar am Namenszusatz **`macOS-Linux-Console`**. Die beiden anderen Archive sind reine Windows-Pakete und funktionieren auf einem Mac oder unter Linux nicht.

Der Start erfolgt im Terminal über `dotnet`:

`dotnet KekuleHtml.dll kennedy.ged`

Das Archiv enthält bewusst keine direkt ausführbare Datei. Eine solche wäre nicht bei Apple signiert und müsste unter macOS je nach Systemeinstellung erst manuell freigegeben werden. Der Start über `dotnet` erspart diesen Schritt. Davon abgesehen verhält sich das Programm wie unter Windows.

### Parameter

Sowohl die Konsolenapplikation als auch die Anwendung mit Bedienoberfläche unterstützen folgende Kommandozeilenparameter.

| Parameter (mit Beispiel) | Beschreibung |
| ------------------------ | ------------ |
| kennedy.ged | Ein relativer oder absoluter Pfad zu einer Gedcomdatei. In der Oberfläche wird diese dann direkt geladen. Üblicherweise ist es aber bequemer die Datei selber über die Oberfläche auszuwählen. |
| -filterNames kennedy | Filtert die Namensliste. In der Konsole wird nur die gefilterte Auswahl ausgegeben. In der Oberfläche wird das Filterfeld der Auswahlliste vorbelegt. Mehrere Suchbegriffe müssen alle im Namen vorkommen. Die Suche unterscheidet nicht zwischen Groß- und Kleinschreibung. Enthält der Filter Leerzeichen, muss er in Anführungszeichen stehen, etwa -filterNames "John Kennedy". |
| -maxGenerations 12 | Anzahl an in die Ausgabe aufgenommenen Generationen. 20 ist der Standardwert, wenn dieser Parameter nicht gesetzt wird. Maximal sind 63 möglich. |
| -lang en | Erzwingt die angegebene Sprache. Zurzeit werden `de` (Deutsch) und `en` (Englisch) unterstützt. Wird keine Sprache per Parameter angegeben oder ist diese unbekannt, wird die Systemsprache verwendet. |

### Ahnenblatt

Für eine Integration in die Software [Ahnenblatt](https://www.ahnenblatt.de/) siehe [hier](docs/ReadmeAB.md).

## Funktionen

### Inhalt & Zeitliche Einordnung der Generationen

Es wird ein Inhaltsverzeichnis mit Links zu jeder Generation ausgegeben.

![Inhalt & Zeitliche Einordnung der Generationen](docs/img/toc.png)

Außerdem wird ein Zeitleistendiagramm erzeugt, welches die Lebensspanne der einzelnen Generationen darstellt. Die grauen Balken gehen vom kleinsten Geburts- bis zum größten Sterbedatum. Gibt es in der Generation nicht bei jeder Person Sterbedaten und ist mindestens eines der Geburtsjahre 110 oder weniger Jahre her, wird angenommen, dass die Generation noch lebt und der Balken erstreckt sich bis ins aktuelle Jahr. Die blauen Balken stellen die jeweilige Zeitspanne vom Median der Geburts- und Sterbejahre dar. Die Balken sind ebenfalls klickbar und springen dann zur Auflistung der jeweiligen Generation.

### Geographische Verteilung der Ahnenlinien

Liegen für Personen geolokalisierte Orte vor ([LATI- und LONG-Tag](https://gedcom.io/specifications/FamilySearchGEDCOMv7.html#latitude) in GEDCOM), so wird eine Karte ausgegeben.

![Karte der geographischen Verteilung der Ahnenlinien](docs/img/migration_map.png)

#### Datengrundlage

Als Grundlage der Karte werden für jede Person folgende Ereignisse samt Name, Zeitpunkt, Familienzweig und Ort eingesammelt - wenn ein Ort mit Koordinaten vorhanden ist:
- Geburtsort
- Taufort
- Orte von Konfirmation, Firmung, Erstkommunion, Bar und Bat Mizwa
- Heiratsorte
- Scheidungsorte
- Sterbeort
- Bestattungsort
- Wohnorte und Volkszählungen einer Person
- Wohnorte und Volkszählungen einer Heirat/Familie
- Orte der Aus- und Einwanderung
- Orte eines Berufs oder einer Religionszugehörigkeit

#### Cluster

Diese Punkte werden gesammelt und in Cluster nach Ort und Familienzweig aufgeteilt. Dabei wird von den vier Großeltern aus die Farbkodierung der jeweiligen Familienlinien nach [Mary Hill](http://www.genrootsorganizer.com/p/13-steps.html) verwendet.

> ℹ️ Die vier Farbwerte sind so gewählt, dass sie auch bei einer Rot-Grün-Sehschwäche (Deuteranopie und Protanopie) unterscheidbar bleiben. Deshalb ist das Grün türkisstichig. Bei diesen Sehschwächen fällt die Rot-Grün-Achse aus, während die Blau-Gelb-Achse erhalten bleibt. Ein Grün mit Blauanteil bleibt dadurch von Rot unterscheidbar.

Jeder farbige Kreis auf der Karte stellt eines dieser Cluster dar. Je größer der Kreis, desto mehr Ereignisse haben an dem Ort stattgefunden. Der Durchmesser eines Kreises wird nicht kleiner als 14 und nicht größer als 100 Pixel. Je heller der Kreis, desto älter ist das erste dortige Ereignis, je dunkler, desto neuer. Die Schattierung nach Ereignisalter ist relativ für jeden der 4 Familienzweige.

Existieren an einem Ort Ereignis-Cluster mehrerer Familienzweige, überlagern sich diese nicht, sondern werden leicht zueinander versetzt dargestellt, wie in folgendem Screenshot ersichtlich.

![Cluster mit Offset](docs/img/migration_map_offset.png)

Ein Klick auf eines der Cluster öffnet ein Popup mit dem Ortsnamen, der Ereignisanzahl und dem Ereigniszeitraum. Unter Details findet sich eine alphabetisch sortierte Liste der dort vorkommenden Personen mit den Jahren ihrer Ereignisse. Die Ereignisse einer Person stehen in zeitlicher Reihenfolge, Geburt und Taufe vorn, Tod und Bestattung hinten:

| Zeichen | Ereignis |
|:---:|---|
| `*` | Geburt |
| ≈ | Taufe |
| ✦ | Konfirmation, Firmung, Erstkommunion, Bar oder Bat Mizwa, benannt in Klammern |
| ⚭ | Heirat, mit "standesamtlich" oder "kirchlich", wenn die Datei die Art nennt |
| ⚮ | Scheidung |
| ⌂ | Wohnort oder Volkszählung, zusammengefasst zu einer Zeitspanne |
| → | Auswanderung |
| ← | Einwanderung |
| ⚒ | Beruf, mit Bezeichnung |
| ✦ | Religionszugehörigkeit, wie sie in der Datei steht |
| † | Tod |
| ⚰ | Bestattung |

![Cluster-Details](docs/img/migration_map_details.png)

#### Familienzweige ein- und ausblenden

Einzelne Familienzweige lassen sich auf der Karte ein- und ausblenden. Das geht über das Ebenen-Symbol oben rechts in der Karte, das auch im Vollbildmodus zur Verfügung steht, oder mit einem Klick auf den jeweiligen Eintrag der Legende über der Karte. Ausgeblendete Zweige erscheinen in der Legende blasser. Der Kartenausschnitt bleibt dabei unverändert. Beim Drucken wird die Karte so ausgegeben, wie sie gerade angezeigt wird. Ausgeblendete Zweige fehlen dann auch in der gedruckten Legende. Beim Öffnen der Seite sind immer alle Familienzweige sichtbar.

#### Nur Geburtsorte

Mit dem Schalter "Nur Geburtsorte" zeigt die Karte statt aller Ereignisse nur die Geburtsorte, also die Herkunft der Vorfahren. Kreisgrößen, Schattierung und Popups gelten dann allein für die Geburten, sodass die Größe eines Kreises für die Zahl der dort geborenen Personen eines Familienzweigs steht. Die Kreise haben dort einen eigenen, größeren Maßstab, damit sie trotz der wenigeren Ereignisse nicht klein ausfallen. Ihre Größen lassen sich deshalb nur innerhalb einer Ansicht vergleichen. Fehlen bei der Geburt Ort oder Jahr, zählt stattdessen die Taufe mit ihrem eigenen Ort und Jahr. Der Schalter steht rechts in der Legende über der Karte und im Menü hinter dem Ebenen-Symbol, also auch im Vollbildmodus. Beim Umschalten bleiben die ausgeblendeten Familienzweige und der Kartenausschnitt erhalten. Der Schalter gilt zugleich für die Kacheln unter der Karte.

Beim Öffnen der Seite ist der Schalter ausgeschaltet. Er erscheint nur, wenn mindestens ein Geburtsort mit Koordinaten vorhanden ist. Beim Drucken ist er nur zu sehen, wenn er eingeschaltet ist.

### Häufigste Orte und Familiennamen der Ahnenlinien

Direkt unter der Karte fasst ein Dashboard zusammen, wo die eigenen Forschungsdaten schwerpunktmäßig liegen und welche Familiennamen am häufigsten vorkommen. Für jeden der vier Familienzweige nach Mary Hill gibt es eine Kachel, darüber eine schmale Gesamtleiste über alle Zweige hinweg.

![Kacheln der häufigsten Orte und Familiennamen](docs/img/research_focus_cards.png)

Jede Kachel zeigt in der Kopfzeile einen farbigen Punkt des Familienzweigs sowie den Familiennamen des jeweiligen Großelternteils. Darunter stehen drei Kennzahlen und zwei Ranglisten:

- **Kennzahlen:** Anzahl der verschiedenen Orte, Familiennamen und Personen des Familienzweigs.
- **Top-Orte (Ereignisse):** die häufigsten Orte, gezählt nach Ereignissen (wie bei der Karte), so dass eine Person an einem Ort mehrfach vorkommen kann.
- **Top-Familiennamen (Personen):** die häufigsten Familiennamen, gezählt nach Personen - jede Person genau einmal.

Beide Ranglisten zeigen bis zu fünf Einträge.

Anders als bei der Karte fließen hier auch Orte **ohne** Koordinaten in die Zählung ein - es zählt allein der Ortsname. Personen werden über [Ahnenschwund](https://de.wikipedia.org/wiki/Ahnenschwund) hinweg nur einmal gezählt. Übliche Platzhalter für unbekannte Familiennamen werden ausgelassen.

Rechts neben der Überschrift gibt es einen Kopieren-Knopf. Er kopiert den gesamten Abschnitt (die Gesamtleiste und alle vier Kacheln) als reinen Text in die Zwischenablage. So lassen sich die eigenen Forschungsschwerpunkte etwa in einem Forum, einer Mail oder einem Chat teilen, ohne einen Screenshot verschicken zu müssen.

Auch hier gibt es einen Schalter "Nur Geburtsorte", rechts in der Gesamtleiste. Er ist mit dem der Karte gekoppelt, beide zeigen also immer dieselbe Auswahl. Eingeschaltet zählen die Ortszahlen und die Top-Orte nur die Geburten, die Familiennamen und Personen bleiben gleich. Der Kopieren-Knopf kopiert dann diese Ansicht und kennzeichnet die Orts-Ranglisten mit "Nur Geburtsorte". Der Schalter erscheint, sobald mindestens ein Geburtsort vorhanden ist, auch ohne Koordinaten.

### Kekule-Liste

In der eigentlichen Ahnenliste werden pro Generation alle vorhandenen Personen in einer kompakten Form ausgegeben. Auch hier findet die farbliche Kodierung nach Mary Hill Anwendung.

Fehlt bei einer Person das Geburtsdatum, steht stattdessen das Taufdatum mit einer doppelten Tilde (≈) da, auch bei der Auswahl der Startperson. Zeitleiste und Statistik rechnen dann mit dem Taufjahr. Ebenso steht ohne Sterbedatum das Datum der Bestattung mit einem Sarg (⚰) da, und Zeitleiste und Statistik rechnen mit dem Jahr der Bestattung.

Mit dem Schalter "Details anzeigen" rechts neben der Überschrift stehen unter jeder Person ihre Ereignisse mit Datum und Ort, dazu Berufe und Religionszugehörigkeit. Zeichen und Reihenfolge entsprechen den [Popups der Karte](#cluster). Als Ort erscheint der Kurzname, wenn die Datei einen hat, etwa aus der Ortsverwaltung von Ahnenblatt, sonst der Teil vor dem ersten Komma.

Pro Generation wird der Zeitraum der vorkommenden Geburten und Todesfälle ausgegeben, außerdem wird jeweils der Durchschnitt und Median der Lebensspanne der Generation berechnet.

![Ahnenliste](docs/img/kekule.png)

### Drucken

Rechts neben jeder Abschnittsüberschrift gibt es einen Drucken-Knopf. Er druckt nur diesen einen Abschnitt, zum Beispiel die Karte oder eine einzelne Generation. Über die Überschrift "Ahnenliste nach Generationen" lassen sich alle Generationen zusammen drucken.

Druckt man die Zeitleiste oder die Karte einzeln, kommen sie im Querformat aufs Papier. Die Karte zeigt dabei den Ausschnitt, der gerade auf dem Bildschirm zu sehen ist.

Der Drucken-Knopf an der obersten Überschrift druckt das gesamte Dokument.

## Abhängigkeiten

- **KekuleHtml** nutzt [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom) zum Parsen der GEDCOM-Datei.
- [Leaflet](https://leafletjs.com/) wird mit [OpenStreetMap.de](https://www.openstreetmap.de/)-Daten zur Kartendarstellung verwendet.
- [Leaflet Control FullScreen](https://github.com/brunob/leaflet.fullscreen) ergänzt einen Vollbildknopf für die Karte.
- Die [Kennedy Family](https://github.com/D-Jeffrey/gedcom-samples/tree/main#kennedy)-Beispiel-GEDCOM-Datei von [gedcom-samples](https://github.com/D-Jeffrey/gedcom-samples) wurde zum Erstellen der Dokumentation genutzt.

Herzlichen Dank an alle!

### Lizenz

Wie [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom) steht **KekuleHtml** unter der [AGPL 3.0](licence.txt).