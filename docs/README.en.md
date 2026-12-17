# Introduction

[![en](https://img.shields.io/badge/lang-en-red.svg)](README.en.md)
[![de](https://img.shields.io/badge/lang-de-green.svg)](../README.md)

[![Licence](https://img.shields.io/github/license/LondonRain/KekuleHtml)](../licence.txt)
[![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet)](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
[![Windows](https://img.shields.io/badge/Windows-10%2B-steelblue)](#installation)
[![macOS](https://img.shields.io/badge/macOS-lightsteelblue?logo=apple&logoColor=black)](#macos-and-linux)
[![Linux](https://img.shields.io/badge/Linux-lightsteelblue?logo=linux&logoColor=black)](#macos-and-linux)
[![Release](https://img.shields.io/github/v/release/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/releases/latest)
[![Last Commit](https://img.shields.io/github/last-commit/LondonRain/KekuleHtml)](https://github.com/LondonRain/KekuleHtml/commits/main)
[![Downloads](https://img.shields.io/github/downloads/LondonRain/KekuleHtml/total)](https://github.com/LondonRain/KekuleHtml/releases/latest)

<p align="center">
  <img src="img/KekuleHtmlBanner.png" />
</p>

1. [Description](#description)
2. [Installation](#installation)
3. [Getting Started](#getting-started)
   - [User Interface](#user-interface)
   - [Ahnenblatt](#ahnenblatt)
4. [Features](#features)
   - [Contents & Generations over Time](#contents--generations-over-time)
   - [Events](#events)
   - [Geographic Distribution of the Ancestral Lines](#geographic-distribution-of-the-ancestral-lines)
   - [Most Common Places and Family Names of the Ancestral Lines](#most-common-places-and-family-names-of-the-ancestral-lines)
   - [Kekule List](#kekule-list)
   - [Printing](#printing)
5. [For Advanced Users](#for-advanced-users)
   - [Console](#console)
   - [Parameters](#parameters)
   - [macOS and Linux](#macos-and-linux)
6. [Licence and Thanks](#licence-and-thanks)

## Description

**KekuleHtml** analyses your own genealogy research. From a GEDCOM file it creates a compact **HTML ancestor list** according to [Kekule](https://en.wikipedia.org/wiki/Ahnentafel). It makes it easier to find your way around your own data and, if you like, shows the **events, occupations and religion** of each person.

It also provides **generational statistics** and, if geodata is available, a **map** that helps you trace migration patterns across different generations and family branches. The **most common places and family names** per branch show at a glance where your research is focused.

The result is a single HTML file to view, print and pass on. Your data is not uploaded anywhere.

https://github.com/user-attachments/assets/49f4d2fc-cb64-41e7-9494-76ca027ab4a1

<sub>The video and the screenshots are in German. The program is also available in English and follows the system language.</sub>

## Installation

> [!NOTE]
> You need Windows 10 or later and the [.NET Desktop Runtime 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) for x64. The runtime does not have to be installed in advance. If it is missing, the program tells you when you first start it.

1. Download the matching archive under **Assets** of the [latest release](https://github.com/LondonRain/KekuleHtml/releases/latest):

   | Archive | For |
   |---|---|
   | `KekuleHtml-v<Version>.zip` | Windows |
   | `KekuleHtml-v<Version>-AhnenblattPlugin.zip` | [Plugin for Ahnenblatt](ReadmeAB.md#-plugin-for-ahnenblatt) |
   | `KekuleHtml-v<Version>-macOS-Linux-Console.zip` | [macOS and Linux](#macos-and-linux) |

2. On Windows: right-click the archive and choose **Extract All**.
3. Double-click `KekuleHtmlUi.exe` in the extracted folder.

When you first start it, two messages may appear:

- **"Windows protected your PC"**: The program is not signed. Click **More info** and then **Run anyway**.
- **"You must install .NET Desktop Runtime to run this application."**: Click **Download it now**. Your browser then downloads the file `windowsdesktop-runtime-<Version>-win-x64.exe` from Microsoft. Run it and start KekuleHtml again.

## Getting Started

### User Interface

Run `KekuleHtmlUi.exe`.

<img src="img/ui.png" width="450" alt="User Interface" />

1. Select the GEDCOM file using **Browse ...** or drag it onto the window.
2. Choose the start person under **Select start person ...**. Typing filters the list. Under **Generations** you can limit the output.
3. Click **Create HTML file**. If you like, the file opens directly in the browser. Clicking the path under **Output** opens its folder.

The HTML file is placed next to the GEDCOM file, is named after the start person, for example `kekule_KENNEDY_John_Fitzgerald_1917.html`, and overwrites an existing file with the same name.

Use **Help** and **Check for updates** to see whether there is a newer version.

### Ahnenblatt

For integration with the [Ahnenblatt](https://www.ahnenblatt.de/) software, see [here](ReadmeAB.md#-plugin-for-ahnenblatt).

## Features

### Contents & Generations over Time

A **table of contents** with links to each generation is displayed.

![Contents & Generations over Time](img/toc.png)

In addition, a **timeline chart** is generated that displays the lifespan of each generation. The grey bars extend from the earliest birth date to the latest death date. If not every person in the generation has a death date recorded and at least one of the birth years occurred 110 years ago or less, it is assumed that the generation is still alive, and the bar extends into the current year. The blue bars represent the respective time span between the median birth and death years. The bars are also clickable and will take you to the list for the respective generation.

### Events

The map, the cards and the ancestor list are based on the same **events** of a person and their family. For this, the [map](#geographic-distribution-of-the-ancestral-lines) needs a place, a year and coordinates, the [cards](#most-common-places-and-family-names-of-the-ancestral-lines) a place and a year. The [ancestor list](#kekule-list) also shows events that lack a place or a year.

| Symbol | Event |
|:---:|---|
| \* | Birth |
| ≈ | Baptism |
| ✦ | Confirmation, Catholic confirmation, first communion, bar or bat mitzvah, adult christening, blessing, ordination, religion |
| ⚬ | Engagement |
| ⚭ | Marriage, civil or religious |
| ⚮ | Divorce |
| § | Marriage banns, marriage licence, marriage contract, marriage settlement, filing for divorce, annulment, naturalisation, adoption, will, probate |
| 🎓︎ | Education or graduation |
| ⌂ | Residence or census |
| → | Emigration |
| ← | Immigration |
| ⚒︎ | Occupation or retirement |
| • | Custom events |
| † | Death |
| ⚰︎ | Burial |
| ⚱︎ | Cremation |

### Geographic Distribution of the Ancestral Lines

If the places have [coordinates](https://gedcom.io/specifications/FamilySearchGEDCOMv7.html#latitude), a **map** is displayed. None are derived from the place names themselves.

<img src="img/migration_map.png" width="838" alt="Map of the geographic distribution of the ancestral lines" />

The events are grouped into **clusters** by location and family branch. The colours of the four branches, starting from the grandparents according to [Mary Hill](http://www.genrootsorganizer.com/p/13-steps.html), remain distinguishable even with red-green colour vision deficiency. The larger a circle, the more events have taken place there. The lighter it is, the older the first of them. Circles of several family branches at the same location lie slightly offset next to each other.

Individual **family branches** can be hidden using the layers icon on the map or by clicking the legend. The map is printed exactly as it is currently displayed.

The **Birthplaces only** switch limits the map and the places in the cards to births and thus shows where your ancestors came from. Where a birth lacks a place or a year, the baptism counts instead. The circles are then drawn to a larger scale, so their sizes can only be compared within one view.

Clicking a circle shows the place name, the family branch, the number of [events](#events) and their period, and under **Details** also the people with the years.

<img src="img/migration_map_details.png" width="400" alt="Cluster Details" />

### Most Common Places and Family Names of the Ancestral Lines

Directly below the map, **cards** for the four family branches and a summary bar show where the bulk of your research data lies and which family names occur most frequently.

<img src="img/research_focus_cards.png" width="838" alt="Cards with the most common places and family names" />

Places are counted by [events](#events), family names by persons. Unlike on the map, places without coordinates count too, and persons are counted only once, even across [pedigree collapse](https://en.wikipedia.org/wiki/Pedigree_collapse).

The **Copy button** next to the heading puts the section on the clipboard as plain text, for example to share it in a forum or a chat.

### Kekule List

In the **ancestor list**, all individuals of each generation are shown in a compact form, coloured by family branch, along with the period of the births and deaths as well as the average and median lifespan.

Where the date of birth or death is missing, the date of baptism (≈) or of burial (⚰︎) takes its place, also in the timeline and the statistics.

![Ancestor List](img/kekule.png)

The **Show details** switch to the right of the heading adds each person's [events](#events) below their name.

![Ancestor List with Details](img/kekule_details.png)

### Printing

The **Print button** next to a heading prints only that section. The one at the top heading prints the whole document. Printed on their own, the timeline and the map come out in landscape, the map showing the area currently visible.

## For Advanced Users

### Console

You must specify your own GEDCOM file as a command-line parameter:
`KekuleHtml.exe kennedy.ged`

An alphabetically sorted list of all individuals in the file is displayed. The start person (Kekule number 0) must be selected by entering their preceding number.

![Select Start Person](img/select_start_person.png)

The HTML file is then created as described under ["User Interface"](#user-interface). It does not open automatically in the browser.

### Parameters

These parameters apply to the console and the user interface.

| Parameter&nbsp;(with&nbsp;example) | Description |
| ------------------------ | ------------ |
| `kennedy.ged` | Path to the GEDCOM file. The user interface loads it directly. |
| `-filterNames kennedy` | Shows only persons whose name contains the search term. The search is case-insensitive. Several words must be put in quotation marks, for example `-filterNames "John Kennedy"`. All words must then appear in the name. |
| `-maxGenerations 12` | Number of generations. The default is 20, the maximum 63. |
| `-lang en` | Language, `de` or `en`. Without it or with an unknown value the system language applies. |

### macOS and Linux

The console application generally runs on macOS and Linux as well. There is no user interface here, however, as it is based on WPF and runs exclusively on Windows. This version is therefore aimed at more experienced users who know how to use a terminal.

The [.NET 10 runtime environment](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) is required. The plain ".NET Runtime" in the architecture matching your device is sufficient.

The matching archive has the name suffix **`macOS-Linux-Console`**, see [Installation](#installation).

It is started from the terminal through `dotnet`:

`dotnet KekuleHtml.dll kennedy.ged`

## Licence and Thanks

**KekuleHtml** reads GEDCOM files with [GeneGenie.Gedcom](https://github.com/TheGeneGenieProject/GeneGenie.Gedcom) and is therefore also licensed under the [AGPL 3.0](../licence.txt).

Many thanks to everyone whose [libraries and data](THIRD-PARTY-NOTICES.md) KekuleHtml uses!