# Introduction

[![en](https://img.shields.io/badge/lang-en-red.svg)](README.en.md)
[![de](https://img.shields.io/badge/lang-de-green.svg)](README.md)

[![Licence](https://img.shields.io/github/license/LondonRain/KekuleHtml)](licence.txt)
[![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
[![Windows](https://img.shields.io/badge/Windows-10%2B-steelblue)](https://www.microsoft.com/windows)
[![macOS](https://img.shields.io/badge/macOS-lightsteelblue?logo=apple&logoColor=black)](#macos-and-linux)
[![Linux](https://img.shields.io/badge/Linux-lightsteelblue?logo=linux&logoColor=black)](#macos-and-linux)
[![Release](https://img.shields.io/github/v/release/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/releases/latest)
[![Last Commit](https://img.shields.io/github/last-commit/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/commits/main)
[![Downloads](https://img.shields.io/github/downloads/LondonRain/KekuleHtml/total)](https://github.com/LondonRain/KekuleHtml/releases/latest)

<p align="center">
  <img src="img/KekuleHtmlBanner.png" />
</p>

1. [Description](#description)
2. [Requirements](#requirements)
3. [Usage](#usage)
   - [User Interface](#user-interface)
   - [macOS and Linux](#macos-and-linux)
   - [Parameters](#parameters)
   - [Ahnenblatt](#ahnenblatt)
4. [Features](#features)
   - [Contents & Generations over Time](#contents--generations-over-time)
   - [Geographic Distribution of the Ancestral Lines](#geographic-distribution-of-the-ancestral-lines)
   - [Most Common Places and Family Names of the Ancestral Lines](#most-common-places-and-family-names-of-the-ancestral-lines)
   - [Kekule List](#kekule-list)
   - [Printing](#printing)
5. [Dependencies](#dependencies)
   - [Licence](#licence)

## Description

**KekuleHtml** was created to analyse personal genealogy data.

Based on a [GEDCOM](https://en.wikipedia.org/wiki/GEDCOM) file, it generates a compact HTML family tree according to [Kekule](https://en.wikipedia.org/wiki/Ahnentafel), which can help, for example, with navigating your own data and the directory structures of your sources.

In addition, it generates generational statistics and - provided geodata is available - a map that allows you to visualise migration patterns across different generations and family branches. A further section summarises the most common places and family names per family branch, showing at a glance where the bulk of your research data lies.

## Requirements

- > ℹ️ The application requires the [.NET 10 runtime environment](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). For Windows, the version **".NET Desktop Runtime for Windows x64"** is usually required from the .NET download page. For use on macOS, see the ["macOS and Linux"](#macos-and-linux) section.
- For the map functionality, locations must have been georeferenced. The program does not perform its own georeferencing based on place names. See the section ["Geographic Distribution of the Ancestral Lines"](#geographic-distribution-of-the-ancestral-lines).

## Usage

You must specify your own GEDCOM file as a command-line parameter:
`KekuleHtml.exe kennedy.ged`

An alphabetically sorted list of all individuals in the file is displayed. The starting person (Kekule number 0) must be selected by entering their preceding number.

![Select Starting Person](img/select_start_person.png)

An HTML file is then created in the same directory as the GEDCOM file. This file does not open automatically in the browser.

The file name is made up of the surname, the given names and the year of birth of the starting person, for example `kekule_KENNEDY_John_Fitzgerald_1917.html`. Without a year of birth the year of baptism counts, and if both are missing, there is no year. Spaces and special characters are replaced by `_` and very long names are shortened. If the starting person has no name, the file is called `kekule.html`. An existing file with the same name is overwritten.

### User Interface

There is also a user interface. To use it, run `KekuleHtmlUi.exe`.

![User Interface](img/ui.png)

You can select a GEDCOM file using "Browse ...". Alternatively, you can drag and drop the file (e.g., from Windows Explorer) onto the window to open it. Under "Select start person ...", you can open a drop-down list to specify the starting person. Typing in the text field filters the drop-down list accordingly. Under "Generations" you can limit the output to a specified number of generations. You can use the checkbox to specify whether the file generated after clicking "Create HTML file" should open directly. The path of the file then appears under "Output". Clicking it opens the folder in Windows Explorer with the file selected.

### macOS and Linux

The console application generally runs on macOS and Linux as well. However, there is no graphical user interface, as this is based on WPF and runs exclusively on Windows. This version is therefore aimed at more experienced users who know how to use a terminal.

The [.NET 10 runtime environment](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) is required. The plain ".NET Runtime" version in the architecture matching your device is sufficient. For Apple Silicon (M1 and newer), this is Arm64, for older Macs with Intel processors, it is x64.

The [release](https://github.com/LondonRain/KekuleHtml/releases/latest) includes a separate archive, identifiable by the suffix **`macOS-Linux-Console`**. The other two archives are Windows-only packages and will not work on a Mac or under Linux.

It is started from the terminal through `dotnet`:

`dotnet KekuleHtml.dll kennedy.ged`

The archive deliberately does not contain a directly executable file. Such a file would not be signed by Apple and, depending on the system settings, would first need to be manually authorised on macOS. Running the program via `dotnet` eliminates this step. Apart from that, the program behaves just as it does on Windows.

### Parameters

Both the console application and the application with a graphical user interface support the following command-line parameters.

| Parameter (with example) | Description |
| ------------------------ | ------------ |
| kennedy.ged | A relative or absolute path to a GEDCOM file. This is then loaded directly in the user interface. However, it is usually more convenient to select the file yourself via the user interface. |
| -filterNames kennedy | Filters the name list. In the console only the filtered selection is printed. In the UI the filter field of the selection list is pre-filled. Multiple search terms must all appear in the name. The search is case-insensitive. If the filter contains spaces it must be quoted, for example -filterNames "John Kennedy". |
| -maxGenerations 12 | Number of generations included in the output. 20 is the default value if this parameter is not set. The maximum is 63. |
| -lang en | Forces the specified language. Currently, `de` (German) and `en` (English) are supported. If no language is specified via a parameter or if the language is unknown, the system language is used. |

### Ahnenblatt

For integration with the [Ahnenblatt](https://www.ahnenblatt.de/) software, see [here](AhnenblattPlugin/ReadmeAB.md).

## Features

### Contents & Generations over Time

A table of contents with links to each generation is displayed.

![Contents & Generations over Time](img/toc.png)

In addition, a timeline chart is generated that displays the lifespan of each generation. The grey bars extend from the earliest birth date to the latest death date. If not every person in the generation has a death date recorded and at least one of the birth years occurred 110 years ago or less, it is assumed that the generation is still alive, and the bar extends into the current year. The blue bars represent the respective time span between the median birth and death years. The bars are also clickable and will take you to the list for the respective generation.

### Geographic Distribution of the Ancestral Lines

If geolocated places are available for individuals ([LATI and LONG tags](https://gedcom.io/specifications/FamilySearchGEDCOMv7.html#latitude) in GEDCOM), a map is displayed.

![Map of the geographic distribution of the ancestral lines](img/migration_map.png)

#### Data Basis

As the basis for the map, the following events are collected for each person, including name, date, family branch, and location - if a location with coordinates is available:
- Place of birth
- Place of baptism
- Places of confirmation, Catholic confirmation, first communion, bar and bat mitzvah
- Places of marriage
- Places of divorce
- Place of death
- Place of burial
- Places of residence and censuses for an individual
- Places of residence and censuses for a marriage/family
- Places of emigration and immigration
- Places of an occupation or a religion

#### Clusters

These points are collected and grouped into clusters by location and family branch. The colour coding of the respective family lines, based on [Mary Hill](http://www.genrootsorganizer.com/p/13-steps.html), is used starting from the four grandparents.

> ℹ️ The four colour values are chosen so that they remain distinguishable with red-green colour vision deficiency (deuteranopia and protanopia). This is why the green has a teal cast. These deficiencies knock out the red-green axis while leaving the blue-yellow axis intact. So a green carrying a blue component stays tellable apart from red.

Each coloured circle on the map represents one of these clusters. The larger the circle, the more events have taken place at that location. The diameter of a circle is no smaller than 14 and no larger than 100 pixels. The lighter the circle, the older the first event that occurred there; the darker the circle, the more recent the event. The shading based on event age is relative to each of the four family branches.

If event clusters from multiple family branches exist at a single location, they do not overlap but are displayed slightly offset from one another, as shown in the following screenshot.

![Cluster with Offset](img/migration_map_offset.png)

Clicking on one of the clusters opens a pop-up showing the place name, the number of events, and the time period of the events. Under "Details," you'll find an alphabetically sorted list of the people associated with that location, with the years of their events. The events of a person are in chronological order, with birth and baptism first and death and burial last:

| Symbol | Event |
|:---:|---|
| `*` | Birth |
| ≈ | Baptism |
| ✦ | Confirmation, Catholic confirmation, first communion, bar or bat mitzvah, named in parentheses |
| ⚭ | Marriage, with "civil" or "religious" if the file tells its kind |
| ⚮ | Divorce |
| ⌂ | Residence or census, combined into one time span |
| → | Emigration |
| ← | Immigration |
| ⚒ | Occupation, with its name |
| ✦ | Religion, as written in the file |
| † | Death |
| ⚰ | Burial |

![Cluster Details](img/migration_map_details.png)

#### Showing and Hiding Family Branches

Individual family branches can be shown or hidden on the map. This works via the layers icon in the top right corner of the map, which is also available in full screen mode, or by clicking the corresponding entry of the legend above the map. Hidden branches appear paler in the legend. The visible map area stays the same. When printing, the map is output exactly as it is currently displayed. Hidden branches are then also left out of the printed legend. When the page is opened, all family branches are always visible.

#### Birthplaces Only

The "Birthplaces only" switch makes the map show the places of birth instead of all events, in other words where your ancestors came from. The size and shading of the circles and the pop-ups then refer to births alone, so the size of a circle stands for the number of persons of a family branch born there. The circles are drawn to a larger scale of their own there, so that they do not turn out small for having fewer events. Their sizes can therefore only be compared within one view. Where the birth lacks a place or a year, the baptism counts instead, with its own place and year. The switch is at the right of the legend above the map and in the menu behind the layers icon, so it is also available in full screen mode. Switching keeps the hidden family branches and the visible map area. The switch applies to the cards below the map as well.

The switch is off when the page is opened. It only appears if there is at least one place of birth with coordinates. In print it is only shown when switched on.

### Most Common Places and Family Names of the Ancestral Lines

Directly below the map, a dashboard summarises the main focus of your research data and which family names occur most frequently. There is one card for each of the four family branches according to Mary Hill, with a narrow summary bar above them covering all branches.

![Most Common Places and Family Names of the Ancestral Lines](img/research_focus_cards.png)

Each card shows a coloured dot representing the family branch in the header, along with the family name of the respective grandparent. Below this are three key figures and two rankings:

- **Key figures:** The number of different places, family names and individuals in the family branch.
- **Top places (events):** the most common places, counted by events (as on the map), meaning that a person may appear multiple times at a single place.
- **Top family names (persons):** the most common family names, counted by people - each person is counted exactly once.

Both rankings show up to five entries.

Unlike on the map, places **without** coordinates are also included in the count here - only the place name counts. Individuals are counted only once, even across [pedigree collapse](https://en.wikipedia.org/wiki/Pedigree_collapse). Common placeholders for unknown family names are omitted.

To the right of the heading, there is a Copy button. It copies the entire section (the summary bar and all four cards) as plain text to the clipboard. This allows you to share your own research focus areas in a forum, an email or a chat, for example, without having to send a screenshot.

Here, too, there is a "Birthplaces only" switch, at the right of the summary bar. It is linked to the one on the map, so both always show the same choice. When it is on, the number of places and the top places count births only, while family names and persons stay the same. The Copy button then copies this view and marks the rankings of places with "Birthplaces only". The switch appears as soon as there is at least one place of birth, with or without coordinates.

### Kekule List

In the actual ancestor list, all individuals for each generation are displayed in a compact format. Here, too, Mary Hill's colour-coding system is used.

Where a person has no date of birth, the date of baptism is shown instead with a double tilde (≈), also when choosing the start person. The timeline and the statistics then use the year of baptism. In the same way, without a date of death the date of burial is shown with a coffin (⚰), and the timeline and the statistics use the year of burial.

The "Show details" switch to the right of the heading adds the events of each person below their name, with date and place, as well as occupations and religion. The symbols and the order are the same as in the [pop-ups of the map](#clusters). The place is given by its short name if the file has one, for example from Ahnenblatt's place management, otherwise by the part before the first comma.

For each generation, the time period covering births and deaths is displayed, and the average and median lifespans for that generation are calculated.

![Ancestor List](img/kekule.png)

### Printing

To the right of every section heading, there is a Print button. It prints only that one section, for example the map or a single generation. The heading "Ancestors by generation" lets you print all generations together.

When printed on their own, the timeline and the map come out in landscape. The map then shows the area currently visible on screen.

The Print button at the top heading prints the whole document.

## Dependencies

- **KekuleHtml** uses [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom) to parse the GEDCOM file.
- [Leaflet](https://leafletjs.com/) is used with [OpenStreetMap.de](https://www.openstreetmap.de/) data for map rendering.
- [Leaflet Control FullScreen](https://github.com/brunob/leaflet.fullscreen) adds a full-screen button for the map.
- The [Kennedy Family](https://github.com/D-Jeffrey/gedcom-samples/tree/main#kennedy) sample GEDCOM file from [gedcom-samples](https://github.com/D-Jeffrey/gedcom-samples) was used to create the documentation.

Many thanks to everyone!

### Licence

Like [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom), **KekuleHtml** is licensed under the [AGPL 3.0](licence.txt).