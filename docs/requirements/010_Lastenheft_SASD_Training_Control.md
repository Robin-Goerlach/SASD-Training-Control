# Lastenheft: SASD-Training-Control

**Projektname:** SASD-Training-Control / SASD-Weiterbildungsverwaltung  
**Dokumenttyp:** Lastenheft  
**Stand:** 2026-07-03  
**Zielsystem:** Verwaltung von externen Weiterbildungen, Kursen, Lernressourcen, Skills, Nachweisen, Bewerbungsbezügen und SASD-Projektbezügen  
**Ausgangsbasis:** Funktionsanalyse verschiedener Open-Source-Programme für Kurs-, Link-, Wissens-, Aufgaben- und Dokumentationsverwaltung

---

## 1. Zweck des Dokuments

Dieses Lastenheft beschreibt die fachlichen Anforderungen an ein System zur Verwaltung von Weiterbildungen für die SASD-GmbH bzw. für eine technisch arbeitende Einzelperson mit professionellem Anspruch.

Das System soll keine klassische Lernplattform wie Moodle ersetzen und keine eigenen Kurse an Lernende ausliefern. Stattdessen soll es externe Lernangebote und Lernressourcen strukturiert verwalten, bewerten, kommentieren und mit konkreten beruflichen Zielen verknüpfen.

Typische Quellen sind:

- O'Reilly Learning
- LinkedIn Learning
- Udemy
- Coursera oder ähnliche Plattformen
- Herstellerdokumentationen
- GitHub-Repositories
- technische Blogartikel
- Whitepaper, PDFs und Bücher
- YouTube-/Videokurse
- interne SASD-Dokumentation
- Notizen aus Bewerbungsgesprächen und Projektanforderungen

Das Lastenheft beschreibt **was** das System leisten soll. Es legt noch nicht fest, **wie** es technisch umgesetzt wird. Technische Umsetzung, Architektur, Datenbankwahl, Programmiersprache und konkrete UI-Entscheidungen gehören später in ein Pflichtenheft.

---

## 2. Ausgangssituation

Die SASD-GmbH bzw. der Nutzer arbeitet in vielen technischen Themenfeldern, unter anderem Linux, C#, Datenbanken, DevOps, Security, KI/LLM, Softwareentwicklung und Dokumentation. Es existieren viele Lernressourcen, Kurslinks, Projektideen, Bewerbungsanforderungen und persönliche Notizen.

Bisher fehlt ein zentrales System, um diese Informationen belastbar zu verwalten. Einzelne Informationen liegen vermutlich verteilt in Browser-Bookmarks, Chatverläufen, GitHub-Repositories, lokalen Dateien, PDFs, Notizen und Erinnerungen.

Dadurch entstehen typische Probleme:

- Gute Kurse und Links werden wieder vergessen.
- Kursinhalte sind nicht sauber mit Projekten oder Bewerbungen verknüpft.
- Es ist schwer zu erkennen, welche Weiterbildung für welche Stelle oder welches Projekt wichtig ist.
- Nachweise, Zertifikate und Screenshots sind nicht zentral auffindbar.
- Es fehlt eine Übersicht über begonnene, geplante, pausierte und abgeschlossene Kurse.
- Es fehlt eine Skill-Gap-Analyse: Welche Kenntnisse fehlen für eine bestimmte Stelle oder ein Projekt?
- Es fehlt ein nachvollziehbares Lernjournal.
- Es ist schwer, Weiterbildungsaktivitäten später im Lebenslauf, Anschreiben oder Bewerbungsgespräch zu nutzen.

Das geplante System soll diese Lücke schließen.

---

## 3. Zielsetzung

Ziel ist ein kleines, robustes und erweiterbares System zur Verwaltung von Weiterbildungen, Lernressourcen und Qualifikationsnachweisen.

Das System soll insbesondere ermöglichen:

1. Kurse und Lernressourcen strukturiert zu erfassen.
2. Kurslinks und weiterführende Links geordnet zu speichern.
3. Kursinhalte, Module, Kapitel und Lektionen zu dokumentieren.
4. Eigene Notizen, Kommentare, Bewertungen und Zusammenfassungen zu hinterlegen.
5. Kurse mit Skills, Projekten und Bewerbungen zu verknüpfen.
6. Lernstatus, Priorität, Zeitaufwand, Kosten und Nutzen zu verwalten.
7. Zertifikate, Teilnahmebestätigungen, PDFs und Screenshots als Nachweise abzulegen.
8. Lernaufgaben, Fristen und Wiedervorlagen zu planen.
9. Übersichten, Filter, Dashboards und Exporte bereitzustellen.
10. Eine spätere technische Umsetzung als eigenes SASD-Portfolio-Projekt vorzubereiten.

Das System soll bewusst nicht als große Enterprise-Plattform starten. Es soll zunächst für eine Einzelperson bzw. kleine SASD-Struktur funktionieren, aber fachlich so sauber modelliert sein, dass es später erweitert werden kann.

---

## 4. Nicht-Ziele und Abgrenzung

Das System soll **kein Learning-Management-System** im klassischen Sinne sein.

Nicht Ziel der ersten Version ist:

- eigene Kurse an Teilnehmer ausliefern
- Schüler, Kunden oder Mitarbeiter als Lernende verwalten
- Prüfungen oder Quizze bereitstellen
- automatische Zertifikate für eigene Lernende erzeugen
- SCORM/xAPI-Lernpakete ausführen
- komplexe Klassen-, Schul- oder Akademieverwaltung
- Zahlungsabwicklung für Kurse
- öffentliche Kursplattform oder Academy
- vollständiger Ersatz für Moodle, Frappe Learning, LearnHouse oder ClassroomIO

Ebenfalls nicht Ziel der ersten Version ist:

- vollständiger Ersatz für eine professionelle Dokumentationsplattform
- vollständiger Ersatz für einen Bookmark-Archivdienst
- vollständiger Ersatz für ein Projektmanagementsystem
- KI-gestützte automatische Kursanalyse als Pflichtfunktion
- Team- und Mandantenfähigkeit als Startvoraussetzung

Das System darf sich an Funktionen aus Baserow, Grist, NocoBase, Linkwarden, Karakeep, Joplin, TriliumNext, BookStack, Vikunja, OpenProject, Docmost, AFFiNE und AppFlowy orientieren. Es soll aber nicht alle diese Systeme nachbauen.

---

## 5. Zielgruppen und Benutzerrollen

### 5.1 Hauptnutzer

Der Hauptnutzer ist eine technisch erfahrene Person bzw. die SASD-GmbH als kleine Firma. Der Nutzer möchte Weiterbildung nicht nur konsumieren, sondern strategisch verwalten.

Typische Ziele des Hauptnutzers:

- fachliche Weiterentwicklung planen
- Kurse für konkrete Bewerbungen auswählen
- Skills für Projekte systematisch aufbauen
- Lernfortschritt dokumentieren
- Nachweise griffbereit halten
- eigene Wissensbasis aufbauen
- berufliche Positionierung verbessern

### 5.2 Rollen im System

Für die erste Version reicht grundsätzlich eine Einzelbenutzerrolle. Dennoch soll das fachliche Modell spätere Rollen nicht ausschließen.

#### Muss-Rolle: Administrator / Eigentümer

Der Administrator darf:

- alle Daten anlegen, bearbeiten und löschen
- Kurse, Anbieter, Skills, Projekte und Bewerbungen verwalten
- Nachweise hochladen und löschen
- Exporte erzeugen
- Backups erstellen und wiederherstellen
- Systemeinstellungen ändern

#### Soll-Rolle: Leser

Eine spätere Leserrolle kann sinnvoll sein, wenn ausgewählte Informationen geteilt werden sollen. Der Leser darf Daten sehen, aber nicht verändern.

#### Soll-Rolle: Bewerbungsmodus

Ein besonderer Lesemodus soll später möglich sein. In diesem Modus werden nur bewerbungsrelevante, vorzeigbare Informationen angezeigt. Private Kommentare, kritische Notizen oder persönliche Bewertungen werden ausgeblendet.

#### Kann-Rolle: Teammitglied

Falls SASD später mit weiteren Personen arbeitet, soll eine Rolle für Teammitglieder möglich sein. Teammitglieder könnten Kurse und Notizen pflegen, aber eventuell keine privaten Bewerbungsnotizen sehen.

---

## 6. Grundsätzliche fachliche Anforderungen

### 6.1 Zentrale Verwaltung

Das System muss eine zentrale Stelle bieten, an der Kurse, Lernressourcen, Notizen, Nachweise und Zuordnungen gepflegt werden.

Es soll vermieden werden, dass dieselben Informationen mehrfach und widersprüchlich in verschiedenen Listen, Notizen oder Dateisystemordnern liegen.

### 6.2 Struktur statt Bookmark-Friedhof

Das System darf nicht nur eine Linkliste sein. Jeder Link soll fachlich eingeordnet werden können:

- zu welchem Kurs gehört er?
- welches Thema behandelt er?
- für welches Projekt ist er relevant?
- hilft er bei einer konkreten Bewerbung?
- ist er Pflicht, optional oder nur später interessant?
- wurde er bereits gelesen oder bearbeitet?
- ist er noch aktuell?

### 6.3 Weiterbildung als Qualifikationsbestand

Weiterbildungen sollen nicht isoliert betrachtet werden. Das System soll zeigen, welche Qualifikationen aufgebaut, aufgefrischt oder nachgewiesen werden.

Daher müssen Kurse mit Skills, Projekten, Bewerbungen und Nachweisen verbunden werden können.

### 6.4 Lerninhalte und eigene Erkenntnisse

Das System soll nicht nur speichern, dass ein Kurs existiert. Es soll auch erfassen, was daraus gelernt wurde:

- Module und Kapitel
- wichtige Stichpunkte
- eigene Kommentare
- Übungsnotizen
- Zusammenfassungen
- weiterführende Links
- offene Fragen
- Bewertung der Qualität und Tiefe

### 6.5 Bewerbungs- und Projektbezug

Ein zentrales Ziel ist, Weiterbildung nutzbar für reale berufliche Entscheidungen zu machen.

Das System soll beantworten können:

- Welche Kurse helfen mir bei einer bestimmten Stelle?
- Welche Skills fehlen für eine Bewerbung?
- Welche Kurse stützen ein SASD-Projekt?
- Welche abgeschlossenen Kurse kann ich im Anschreiben oder Gespräch erwähnen?
- Welche Nachweise kann ich beilegen oder nachreichen?

---

## 7. Datenobjekte

Die folgenden fachlichen Datenobjekte sind für das System notwendig.

### 7.1 Kurs / Weiterbildung

Der Kurs ist das zentrale Objekt des Systems.

Ein Kurs kann ein klassischer Onlinekurs sein, aber auch ein Buch, ein Lernpfad, eine Herstellerdokumentation, ein Workshop, ein Video-Kurs, ein Tutorial oder eine strukturierte Eigenrecherche.

#### Notwendige Felder

- eindeutige interne ID
- Titel
- Kurzbeschreibung
- Anbieter
- Haupt-URL
- Kurstyp
- Status
- Priorität
- Startdatum
- geplantes Abschlussdatum
- tatsächliches Abschlussdatum
- geschätzter Aufwand in Stunden
- tatsächlicher Aufwand in Stunden
- Kosten
- Währung
- Sprache
- Schwierigkeitsgrad
- Aktualität / Stand
- Nutzenbewertung
- Qualitätsbewertung
- persönliche Relevanz
- öffentlicher/vertraulicher Charakter
- Archivierungsstatus
- Bemerkung
- Erstellungsdatum
- Änderungsdatum

#### Mögliche Kurstypen

- Onlinekurs
- Videokurs
- Buch
- Dokumentation
- Herstellertraining
- Tutorial
- Workshop
- Webinar
- Konferenzvortrag
- Zertifizierungsvorbereitung
- selbst zusammengestellter Lernpfad
- interne SASD-Schulung

#### Mögliche Statuswerte

- Idee
- geplant
- vorgemerkt
- begonnen
- aktiv in Bearbeitung
- pausiert
- abgeschlossen
- wiederholen
- verworfen
- veraltet
- archiviert

### 7.2 Anbieter

Anbieter sind Quellen oder Plattformen, auf denen Kurse oder Lernressourcen liegen.

#### Beispiele

- O'Reilly Learning
- LinkedIn Learning
- Udemy
- Coursera
- Microsoft Learn
- Red Hat
- SUSE
- Linux Foundation
- GitHub
- YouTube
- Herstellerdokumentation
- Fachbuch
- interne SASD-Quelle

#### Notwendige Felder

- Name
- Anbieterart
- Website
- Login-/Zugangsart als Notiz, ohne Passwörter
- Qualitätseinschätzung
- Kostenmodell
- Bemerkung

Passwörter, API-Keys oder Zugangstoken dürfen nicht in diesem System gespeichert werden, außer es gibt später ein ausdrücklich dafür vorgesehenes, sicheres Secret-Management.

### 7.3 Skill / Kompetenz

Skills bilden fachliche Kompetenzen ab.

#### Beispiele

- Linux Administration
- Debian Paketbau
- systemd
- Bash
- Perl
- C#
- WPF
- WinForms
- SQL
- PostgreSQL
- MariaDB
- Security Basics
- Ansible
- Docker
- Kubernetes Grundlagen
- Monitoring
- KI/LLM
- Dokumentation
- Bewerbungsgespräch Linux Engineer

#### Notwendige Felder

- Name
- Beschreibung
- Skill-Kategorie
- aktuelles Niveau
- Zielniveau
- Priorität
- Nachweisbarkeit
- Bemerkung

#### Mögliche Skill-Kategorien

- Betriebssysteme
- Softwareentwicklung
- Datenbanken
- DevOps
- Security
- Cloud/Container
- KI/LLM
- Dokumentation
- Bewerbung/Soft Skills
- Projektmanagement

### 7.4 Projekt

Projekte sind interne oder externe Vorhaben, für die Weiterbildung relevant ist.

#### Beispiele

- SASD Linux Client Management
- SASD-Training-Control
- SASD Prompt Manager
- LogSink
- TaskHost
- Auth-API
- SASD Workbench
- Bewerbungsportfolio Linux Engineer

#### Notwendige Felder

- Projektname
- Beschreibung
- Projektstatus
- GitHub-/Repository-Link
- relevante Skills
- relevante Kurse
- Bemerkung

### 7.5 Bewerbung / Jobanforderung

Bewerbungen oder Stellenanforderungen sind ein zentrales Objekt, weil Weiterbildung häufig auf konkrete Stellen zielt.

#### Notwendige Felder

- Stellenbezeichnung
- Firma / Auftraggeber
- Quelle / Link zur Anzeige
- Bewerbungsstatus
- Ort / Remote-Anteil
- fachliche Anforderungen
- Muss-Kenntnisse
- Soll-Kenntnisse
- fehlende Skills
- passende Kurse
- abgeschlossene Nachweise
- Gesprächsnotizen
- Bewertung der Passung
- Bemerkung

#### Mögliche Bewerbungsstatuswerte

- interessant
- prüfen
- Bewerbung geplant
- beworben
- Gespräch geplant
- Gespräch geführt
- Rückmeldung offen
- Absage
- Angebot
- verworfen
- archiviert

### 7.6 Kursinhalt / Modul / Kapitel

Ein Kurs kann in Inhalte gegliedert werden.

#### Notwendige Felder

- zugehöriger Kurs
- Modul-/Kapitelnummer
- Titel
- Beschreibung
- Status
- Dauer
- wichtige Stichpunkte
- eigene Zusammenfassung
- offene Fragen
- zugehörige Links
- Übungsnotizen

#### Mögliche Statuswerte

- offen
- begonnen
- verstanden
- nacharbeiten
- abgeschlossen
- übersprungen

### 7.7 Link / Ressource

Links sind externe oder interne Ressourcen, die zu Kursen, Skills, Projekten oder Bewerbungen gehören können.

#### Notwendige Felder

- Titel
- URL
- Linktyp
- Beschreibung
- zugehöriger Kurs
- zugehöriger Skill
- zugehöriges Projekt
- zugehörige Bewerbung
- Tags
- Status
- Wichtigkeit
- Archivierungsstatus
- letzter Prüfzeitpunkt
- Kommentar

#### Mögliche Linktypen

- Kursseite
- Dokumentation
- GitHub-Repository
- Blogartikel
- Whitepaper
- PDF
- Video
- Stellenanzeige
- Forum/Discussion
- Herstellerseite
- Übungsrepository
- internes Dokument

#### Mögliche Linkstatuswerte

- ungelesen
- gelesen
- teilweise bearbeitet
- ausgewertet
- wichtig
- später prüfen
- defekt
- veraltet
- archiviert

### 7.8 Notiz / Kommentar

Notizen halten eigene Gedanken, Bewertungen, Zusammenfassungen und Lernbeobachtungen fest.

#### Notwendige Felder

- Titel
- Notiztext
- Bezug zu Kurs, Link, Skill, Projekt oder Bewerbung
- Notiztyp
- Sichtbarkeit
- Tags
- Erstellungsdatum
- Änderungsdatum

#### Mögliche Notiztypen

- Kursnotiz
- Kapitelnotiz
- Zusammenfassung
- Bewertung
- offene Frage
- Übungsnotiz
- Bewerbungskommentar
- Projektbezug
- technische Erkenntnis
- Lernjournal-Eintrag

#### Sichtbarkeit

- privat
- intern
- bewerbungstauglich
- öffentlich geeignet

Diese Sichtbarkeit ist wichtig, damit private oder kritische Kommentare später nicht versehentlich in Bewerbungsunterlagen oder öffentliche Exporte geraten.

### 7.9 Nachweis / Zertifikat

Nachweise belegen absolvierte Weiterbildungen oder relevante Lernleistungen.

#### Notwendige Felder

- Titel
- zugehöriger Kurs
- Nachweistyp
- Datei / Link
- Aussteller
- Ausstellungsdatum
- Ablaufdatum
- Gültigkeitsstatus
- Sichtbarkeit
- Kommentar

#### Mögliche Nachweistypen

- Zertifikat
- Teilnahmebestätigung
- Screenshot
- PDF
- Badge
- Prüfungsnachweis
- eigenes Abschlussdokument
- GitHub-Repository als praktischer Nachweis

### 7.10 Lernaufgabe

Lernaufgaben dienen der operativen Planung.

#### Notwendige Felder

- Titel
- Beschreibung
- Bezug zu Kurs, Kapitel, Skill, Projekt oder Bewerbung
- Status
- Priorität
- Fälligkeitsdatum
- geschätzter Aufwand
- tatsächlicher Aufwand
- Wiedervorlage
- Bemerkung

#### Mögliche Statuswerte

- offen
- geplant
- in Arbeit
- wartet
- erledigt
- verworfen

### 7.11 Lernjournal

Das Lernjournal dokumentiert den tatsächlichen Lernverlauf.

#### Notwendige Felder

- Datum
- Thema
- Kurs / Skill / Projekt
- bearbeitete Inhalte
- Dauer
- Erkenntnisse
- Probleme
- nächste Schritte
- Stimmung / Belastung optional

Das Lernjournal soll nicht medizinisch oder psychologisch werden. Es dient der fachlichen Nachvollziehbarkeit und Selbstorganisation.

### 7.12 Tag / Kategorie

Tags und Kategorien dienen der flexiblen Ordnung.

#### Beispiele

- linux
- csharp
- datenbanken
- security
- bewerbung
- sasd
- oreilly
- linkedin
- grundlagen
- advanced
- projekt
- zertifikat
- wichtig
- später

Tags sollen frei verwendbar sein. Kategorien können zusätzlich kontrollierte Werte bieten.

---

## 8. Beziehungen zwischen Datenobjekten

Das System muss fachliche Beziehungen abbilden können.

### 8.1 Mindestbeziehungen

- Ein Anbieter kann viele Kurse haben.
- Ein Kurs gehört zu einem Anbieter.
- Ein Kurs kann mehrere Skills abdecken.
- Ein Skill kann durch mehrere Kurse unterstützt werden.
- Ein Kurs kann mehreren Projekten zugeordnet werden.
- Ein Projekt kann mehrere Kurse benötigen.
- Ein Kurs kann mehreren Bewerbungen zugeordnet werden.
- Eine Bewerbung kann mehrere Kurse und Skills erfordern.
- Ein Kurs kann mehrere Module/Kapitel haben.
- Ein Kurs kann mehrere Links enthalten.
- Ein Kurs kann mehrere Notizen enthalten.
- Ein Kurs kann mehrere Nachweise enthalten.
- Ein Link kann zu Kurs, Skill, Projekt oder Bewerbung gehören.
- Eine Notiz kann zu Kurs, Kapitel, Link, Skill, Projekt oder Bewerbung gehören.
- Eine Lernaufgabe kann zu Kurs, Kapitel, Skill, Projekt oder Bewerbung gehören.

### 8.2 Beispielhafte Relation

```text
Anbieter 1---n Kurs
Kurs n---m Skill
Kurs n---m Projekt
Kurs n---m Bewerbung
Kurs 1---n Kursinhalt
Kurs 1---n Link
Kurs 1---n Notiz
Kurs 1---n Nachweis
Bewerbung n---m Skill
Projekt n---m Skill
Skill 1---n Lernaufgabe
```

---

## 9. Funktionale Anforderungen

Die Anforderungen sind nach Priorität gegliedert:

- **Muss:** notwendig für eine sinnvolle erste Version
- **Soll:** wichtig, aber nicht zwingend für den ersten arbeitsfähigen Stand
- **Kann:** spätere Erweiterung oder Komfortfunktion

---

## 10. Kursverwaltung

### 10.1 Kurse erfassen

**Priorität:** Muss

Das System muss neue Kurse und Weiterbildungen erfassen können.

Der Nutzer muss mindestens Titel, Anbieter, URL, Status, Skill-Zuordnung und kurze Beschreibung speichern können.

### 10.2 Kurse bearbeiten

**Priorität:** Muss

Bereits erfasste Kurse müssen nachträglich geändert werden können. Änderungen an Status, Priorität, Aufwand, Bewertung, Links und Notizen müssen jederzeit möglich sein.

### 10.3 Kurse löschen oder archivieren

**Priorität:** Muss

Kurse müssen gelöscht oder archiviert werden können. Archivieren ist dem Löschen vorzuziehen, wenn ein Kurs nur nicht mehr aktiv genutzt wird.

Das System soll Löschvorgänge nicht leichtfertig durchführen. Mindestens bei Kursen mit Notizen, Nachweisen oder Bewerbungsbezug soll eine Warnung erscheinen.

### 10.4 Kursstatus verwalten

**Priorität:** Muss

Das System muss den Bearbeitungsstatus eines Kurses verwalten.

Notwendige Statuswerte:

- Idee
- geplant
- begonnen
- pausiert
- abgeschlossen
- verworfen
- archiviert

Weitere Statuswerte wie „wiederholen“ oder „veraltet“ sind sinnvoll.

### 10.5 Priorität verwalten

**Priorität:** Muss

Kurse müssen priorisiert werden können. Eine einfache Priorität reicht aus, z.B. niedrig, mittel, hoch, kritisch.

Priorität soll nicht nur persönliche Lust abbilden, sondern beruflichen Nutzen, Bewerbungsrelevanz und Projektbezug berücksichtigen können.

### 10.6 Aufwand und Kosten erfassen

**Priorität:** Muss

Das System muss geschätzten und tatsächlichen Aufwand in Stunden erfassen können.

Kosten sollen ebenfalls erfasst werden können, auch wenn viele Kurse über bestehende Abos laufen.

### 10.7 Kursqualität bewerten

**Priorität:** Soll

Der Nutzer soll Kurse bewerten können.

Bewertungsdimensionen:

- fachliche Tiefe
- Aktualität
- Praxisnutzen
- Verständlichkeit
- Relevanz für Bewerbung
- Relevanz für SASD-Projekte
- persönliche Empfehlung

### 10.8 Kurse als veraltet markieren

**Priorität:** Soll

Technische Kurse können veralten. Das System soll Kurse als veraltet markieren können, etwa bei alten Kubernetes-, Linux-, C#- oder Security-Inhalten.

### 10.9 Kursduplikate erkennen

**Priorität:** Kann

Das System kann warnen, wenn ein Kurs mit gleichem oder sehr ähnlichem Titel bzw. gleicher URL bereits existiert.

---

## 11. Anbieter- und Quellenverwaltung

### 11.1 Anbieter erfassen

**Priorität:** Muss

Das System muss Anbieter verwalten können.

Zu jedem Anbieter sollen Name, Website, Anbieterart, Kostenmodell und Qualitätseinschätzung gespeichert werden.

### 11.2 Anbieter mit Kursen verknüpfen

**Priorität:** Muss

Jeder Kurs soll einem Anbieter zugeordnet werden können.

### 11.3 Anbieter bewerten

**Priorität:** Soll

Der Nutzer soll Anbieter bewerten können, z.B. nach Qualität, Aktualität, Praxisnähe, Preis-Leistung und Nutzbarkeit für Bewerbungen.

### 11.4 Zugangsdaten ausschließen

**Priorität:** Muss

Das System darf keine Passwörter, Tokens oder geheimen Zugangsdaten als normale Textfelder speichern.

Falls Zugangsinformationen notiert werden, dürfen es nur ungefährliche Hinweise sein, z.B. „über O'Reilly-Abo“, „über LinkedIn“, „frei verfügbar“.

---

## 12. Skill- und Kompetenzverwaltung

### 12.1 Skills erfassen

**Priorität:** Muss

Das System muss Skills und Kompetenzbereiche erfassen können.

Skills sollen nicht nur Schlagworte sein, sondern eigene Objekte mit Beschreibung, Kategorie, aktuellem Niveau, Zielniveau und Priorität.

### 12.2 Kurse mit Skills verknüpfen

**Priorität:** Muss

Ein Kurs muss einem oder mehreren Skills zugeordnet werden können.

Ein Skill muss anzeigen können, welche Kurse ihn unterstützen.

### 12.3 Skill-Niveau erfassen

**Priorität:** Soll

Für Skills soll ein aktuelles und ein angestrebtes Niveau erfasst werden können.

Eine einfache Skala reicht, z.B.:

- keine Kenntnisse
- Grundlagen
- praktisch nutzbar
- fortgeschritten
- professionell
- Experte

### 12.4 Skill-Gap anzeigen

**Priorität:** Soll

Das System soll zeigen, wo zwischen aktuellem Niveau und Zielniveau eine Lücke besteht.

Diese Lücke soll besonders im Kontext von Bewerbungen und Projekten sichtbar werden.

### 12.5 Skills als nachweisbar markieren

**Priorität:** Soll

Es soll möglich sein zu markieren, ob ein Skill durch Zertifikat, Kursnachweis, GitHub-Projekt, Berufserfahrung oder Dokumentation belegbar ist.

---

## 13. Projektbezug

### 13.1 Projekte erfassen

**Priorität:** Muss

Das System muss Projekte erfassen können, für die Weiterbildungen relevant sind.

### 13.2 Kurse mit Projekten verknüpfen

**Priorität:** Muss

Ein Kurs muss einem oder mehreren Projekten zugeordnet werden können.

Beispiel:

- Kurs „Linux Client Management“ gehört zu Projekt „SASD Linux Client Management“.
- Kurs „WPF MVVM“ gehört zu Projekt „AurisDesk“ oder „SASD Workbench“.

### 13.3 Projektbezogene Lernübersicht

**Priorität:** Soll

Das System soll pro Projekt anzeigen:

- relevante Skills
- geplante Kurse
- laufende Kurse
- abgeschlossene Kurse
- offene Lernaufgaben
- wichtige Links
- Nachweise oder Projektergebnisse

### 13.4 GitHub-Repository-Bezug

**Priorität:** Soll

Projekte sollen optional mit GitHub-Repositories oder lokalen Pfaden verknüpft werden können.

Dadurch kann Weiterbildung mit realer Projektarbeit verbunden werden.

---

## 14. Bewerbungsbezug

### 14.1 Bewerbungen und Stellen erfassen

**Priorität:** Muss

Das System muss Bewerbungen, Stellenanzeigen oder Projektanfragen erfassen können.

Dabei sollen mindestens Stellenbezeichnung, Firma, Link, Status, Anforderungen und Notizen gespeichert werden.

### 14.2 Anforderungen erfassen

**Priorität:** Muss

Zu einer Bewerbung müssen fachliche Anforderungen erfasst werden können.

Dabei soll unterschieden werden können zwischen:

- Muss-Anforderungen
- Soll-Anforderungen
- Nice-to-have
- unklare Anforderungen

### 14.3 Bewerbungen mit Skills verknüpfen

**Priorität:** Muss

Eine Bewerbung muss mit Skills verknüpft werden können.

Dadurch soll sichtbar werden, welche Kenntnisse vorhanden sind und welche noch aufgebaut oder aufgefrischt werden müssen.

### 14.4 Bewerbungen mit Kursen verknüpfen

**Priorität:** Muss

Eine Bewerbung muss mit Kursen verknüpft werden können.

Beispiel: Für eine Linux-Engineer-Stelle werden Kurse zu Ansible, Bash, systemd, Monitoring und PostgreSQL markiert.

### 14.5 Bewerbungsansicht

**Priorität:** Soll

Das System soll eine Ansicht pro Bewerbung bereitstellen:

- Stelleninformationen
- Anforderungen
- passende Skills
- passende Kurse
- abgeschlossene Nachweise
- offene Lernlücken
- Gesprächsnotizen
- mögliche Argumente für Anschreiben oder Interview

### 14.6 Bewerbungsfähige Zusammenfassung

**Priorität:** Soll

Das System soll aus Kursen, Skills und Nachweisen eine bewerbungstaugliche Zusammenfassung erzeugen können.

Dabei müssen private Notizen ausgeschlossen werden.

### 14.7 Stellenanzeigen archivieren

**Priorität:** Soll

Da Stellenanzeigen verschwinden können, soll das System Links zu Stellenanzeigen mit Archivhinweis speichern können. Eine echte Webseitenarchivierung kann später über Linkwarden/Karakeep-Integration erfolgen.

---

## 15. Kursinhalte, Module und Kapitel

### 15.1 Kursstruktur erfassen

**Priorität:** Muss

Das System muss Kursinhalte in Module, Kapitel oder Lektionen gliedern können.

Mindestens soll eine einfache Liste von Inhalten pro Kurs möglich sein.

### 15.2 Fortschritt pro Kursinhalt

**Priorität:** Soll

Für einzelne Module/Kapitel soll ein Status gepflegt werden können:

- offen
- begonnen
- verstanden
- nacharbeiten
- abgeschlossen
- übersprungen

### 15.3 Zusammenfassung pro Kursinhalt

**Priorität:** Soll

Zu jedem Modul oder Kapitel soll eine kurze eigene Zusammenfassung gespeichert werden können.

### 15.4 Offene Fragen verwalten

**Priorität:** Soll

Zu Kursinhalten sollen offene Fragen erfasst werden können.

Beispiele:

- „Muss ich bpftrace praktisch üben?“
- „Welche systemd-Features sind in RHEL anders?“
- „Ist diese C#-Technik noch aktuell?“

### 15.5 Übungsnotizen erfassen

**Priorität:** Soll

Das System soll Übungsnotizen speichern können, z.B. Befehle, Code-Snippets, Laborversuche oder Fehlermeldungen.

---

## 16. Link- und Ressourcenverwaltung

### 16.1 Links erfassen

**Priorität:** Muss

Das System muss Links speichern können.

Links sollen nicht nur als URL, sondern mit Titel, Beschreibung, Typ, Status, Kommentar und Zuordnung gespeichert werden.

### 16.2 Links mehreren Objekten zuordnen

**Priorität:** Muss

Ein Link soll einem Kurs, Skill, Projekt oder einer Bewerbung zugeordnet werden können.

Ein Link kann mehrere Bezüge haben.

### 16.3 Linkstatus verwalten

**Priorität:** Muss

Für Links soll ein Status gepflegt werden:

- ungelesen
- gelesen
- teilweise ausgewertet
- vollständig ausgewertet
- wichtig
- später prüfen
- defekt
- veraltet

### 16.4 Linktypen unterscheiden

**Priorität:** Muss

Das System soll verschiedene Linktypen unterscheiden, z.B. Kursseite, Dokumentation, GitHub-Repository, Video, PDF, Blogartikel, Stellenanzeige oder Herstellerseite.

### 16.5 Linkkommentare erfassen

**Priorität:** Muss

Zu jedem Link soll ein Kommentar gespeichert werden können.

Beispiele:

- „Gute Einführung, aber nicht tief genug.“
- „Relevant für Bewerbung Linux Engineer.“
- „Später für SASD-Client-Management prüfen.“
- „Kursinhalt teilweise veraltet.“

### 16.6 Linkprüfung

**Priorität:** Soll

Das System soll speichern können, wann ein Link zuletzt geprüft wurde und ob er erreichbar war.

Eine automatische Prüfung ist für später sinnvoll, aber nicht zwingend für Version 1.

### 16.7 Archivierungsstatus

**Priorität:** Soll

Zu Links soll gespeichert werden können, ob sie archiviert wurden.

Mögliche Werte:

- nicht archiviert
- Screenshot vorhanden
- PDF vorhanden
- lokale Kopie vorhanden
- in Linkwarden archiviert
- in Karakeep archiviert
- extern archiviert

### 16.8 Webseitenarchivierung

**Priorität:** Kann

Das System kann später mit Linkwarden, Karakeep oder ähnlichen Tools integriert werden, um Webseiten als PDF, Screenshot oder lesbare Kopie zu archivieren.

### 16.9 Browser-Schnellerfassung

**Priorität:** Kann

Langfristig wäre eine Browser-Erweiterung oder ein kleines Eingabeformular hilfreich, um neue Kurs- und Ressourcenlinks schnell zu speichern.

---

## 17. Notizen, Kommentare und Wissensbasis

### 17.1 Notizen erfassen

**Priorität:** Muss

Das System muss eigene Notizen speichern können.

Notizen sollen zu Kursen, Kursinhalten, Links, Skills, Projekten oder Bewerbungen gehören können.

### 17.2 Markdown-Unterstützung

**Priorität:** Soll

Notizen sollen Markdown unterstützen, damit technische Inhalte sauber erfasst werden können.

Notwendig sind insbesondere:

- Überschriften
- Listen
- Codeblöcke
- Links
- Zitate
- Tabellen in einfacher Form

### 17.3 Notiztypen

**Priorität:** Soll

Notizen sollen typisiert werden können, z.B. Zusammenfassung, Bewertung, offene Frage, Übungsnotiz, Lernjournal, Bewerbungskommentar oder technische Erkenntnis.

### 17.4 Private und öffentliche Notizen unterscheiden

**Priorität:** Muss

Das System muss unterscheiden können, ob eine Notiz privat, intern, bewerbungstauglich oder öffentlich verwendbar ist.

Das ist wichtig, damit kritische oder persönliche Kommentare nicht versehentlich exportiert werden.

### 17.5 Lange Kursnotizen

**Priorität:** Soll

Das System soll längere Notizen sinnvoll speichern können.

Falls das eigene System dies nicht komfortabel leisten kann, soll es externe Notizsysteme wie Joplin, TriliumNext, BookStack oder Docmost referenzieren können.

### 17.6 Wissensseiten

**Priorität:** Kann

Langfristig soll das System aus Kursnotizen strukturierte Wissensseiten erzeugen oder verlinken können.

Beispiel:

- Kursnotiz wird später zu einer SASD-Dokumentationsseite.
- Mehrere Kursnotizen werden zu einem „Linux Performance“-Wissensdokument zusammengeführt.

### 17.7 Versionierung von Notizen

**Priorität:** Kann

Das System kann spätere Versionierung oder Änderungshistorie für wichtige Notizen unterstützen.

---

## 18. Nachweise, Zertifikate und Dateien

### 18.1 Nachweise erfassen

**Priorität:** Muss

Das System muss Nachweise zu Kursen speichern können.

Nachweise können Dateien oder externe Links sein.

### 18.2 Dateiablage

**Priorität:** Muss

Das System muss Dateien zu Kursen, Nachweisen, Links oder Bewerbungen referenzieren oder speichern können.

Mindestens erforderlich:

- PDF
- Bild/Screenshot
- Text-/Markdown-Datei
- Office-Dokument optional

### 18.3 Zertifikatsdaten

**Priorität:** Muss

Zu Nachweisen sollen Aussteller, Ausstellungsdatum und optional Ablaufdatum erfasst werden.

### 18.4 Ablauf und Wiedervorlage

**Priorität:** Soll

Wenn ein Nachweis abläuft oder erneuert werden sollte, soll eine Wiedervorlage möglich sein.

### 18.5 Nachweise für Bewerbungen filtern

**Priorität:** Soll

Das System soll anzeigen können, welche Nachweise für eine bestimmte Bewerbung relevant und vorzeigbar sind.

### 18.6 Sichtbarkeit von Nachweisen

**Priorität:** Muss

Nachweise sollen eine Sichtbarkeit erhalten:

- privat
- intern
- bewerbungstauglich
- öffentlich geeignet

---

## 19. Lernaufgaben, Planung und Fristen

### 19.1 Lernaufgaben erstellen

**Priorität:** Soll

Das System soll Lernaufgaben verwalten können.

Beispiele:

- „Kapitel 1–3 ansehen“
- „Übung im Labor nachbauen“
- „Notizen konsolidieren“
- „Zertifikat herunterladen“
- „Kurs für Bewerbung auswerten“

### 19.2 Fälligkeiten und Wiedervorlagen

**Priorität:** Soll

Lernaufgaben sollen Fälligkeitstermine und Wiedervorlagen haben können.

### 19.3 Kanban-Ansicht

**Priorität:** Soll

Für Kurse oder Lernaufgaben soll eine Kanban-artige Sicht möglich sein.

Spalten können sein:

- Backlog
- geplant
- in Arbeit
- nacharbeiten
- abgeschlossen
- verworfen

### 19.4 Kalenderansicht

**Priorität:** Soll

Das System soll Termine, Zieltermine und Wiedervorlagen in einer Kalenderansicht anzeigen können.

### 19.5 Wiederkehrende Lernaufgaben

**Priorität:** Kann

Das System kann wiederkehrende Aufgaben unterstützen, z.B. wöchentliches Nacharbeiten oder monatliche Skill-Matrix-Aktualisierung.

### 19.6 Gantt-/Timeline-Ansicht

**Priorität:** Kann

Für größere Lernpfade kann eine Timeline- oder Gantt-Ansicht sinnvoll sein.

---

## 20. Suche, Filter und Ansichten

### 20.1 Volltextsuche

**Priorität:** Muss

Das System muss eine Suche über Kurstitel, Beschreibungen, Links, Notizen, Anbieter, Skills, Projekte und Bewerbungen bieten.

### 20.2 Filter

**Priorität:** Muss

Das System muss Daten filtern können, mindestens nach:

- Status
- Anbieter
- Skill
- Projekt
- Bewerbung
- Priorität
- Kategorie
- Nachweis vorhanden/nicht vorhanden
- Sprache
- Kosten
- Zeitraum

### 20.3 Sortierung

**Priorität:** Muss

Listen sollen sortierbar sein, z.B. nach Priorität, Startdatum, Abschlussdatum, Anbieter, Nutzen oder Aufwand.

### 20.4 Gruppierung

**Priorität:** Soll

Daten sollen gruppiert werden können, z.B. Kurse nach Status, Skill, Anbieter oder Bewerbung.

### 20.5 Gespeicherte Ansichten

**Priorität:** Soll

Das System soll gespeicherte Ansichten unterstützen.

Beispiele:

- „Aktuelle Kurse“
- „Kurse für Bewerbungen“
- „Abgeschlossene Kurse mit Nachweis“
- „Linux Engineer Vorbereitung“
- „SASD-Projekte“
- „Links später lesen“
- „veraltete Kurse prüfen“

### 20.6 Dashboard

**Priorität:** Soll

Das System soll eine Übersichtsseite bieten.

Mögliche Kennzahlen:

- Anzahl geplanter Kurse
- Anzahl laufender Kurse
- Anzahl abgeschlossener Kurse
- Kurse ohne Nachweis
- offene Lernaufgaben
- Kurse je Skill-Bereich
- abgeschlossene Kurse pro Jahr
- Bewerbungen mit offenen Skill-Gaps
- Links, die noch nicht ausgewertet wurden

---

## 21. Bewertungen und Entscheidungsunterstützung

### 21.1 Nutzenbewertung

**Priorität:** Soll

Kurse sollen nach Nutzen bewertet werden können.

Bewertungskriterien:

- Nutzen für aktuelle Bewerbung
- Nutzen für SASD-Projekt
- allgemeine fachliche Relevanz
- Aktualität
- Praxisnähe
- Zeitaufwand
- Kosten

### 21.2 Aufwand-Nutzen-Betrachtung

**Priorität:** Soll

Das System soll sichtbar machen, welche Kurse bei begrenzter Zeit den größten Nutzen bringen.

Beispiel:

- hoher Nutzen, geringer Aufwand: zuerst bearbeiten
- hoher Nutzen, hoher Aufwand: planen
- geringer Nutzen, hoher Aufwand: kritisch prüfen

### 21.3 Empfehlungen aus Daten

**Priorität:** Kann

Später kann das System einfache Empfehlungen anzeigen:

- „Dieser Kurs passt zu drei aktuellen Bewerbungen.“
- „Dieser Skill hat hohe Priorität, aber keine abgeschlossenen Nachweise.“
- „Dieser Kurs ist begonnen, aber seit 30 Tagen nicht bearbeitet.“

### 21.4 Skill-Gap pro Bewerbung

**Priorität:** Soll

Für eine Bewerbung soll sichtbar sein:

- vorhandene Skills
- teilweise vorhandene Skills
- fehlende Skills
- passende Kurse
- schnelle Nachholkurse
- belegbare Nachweise

---

## 22. Import, Export und Berichte

### 22.1 CSV-Import

**Priorität:** Soll

Das System soll Daten aus CSV importieren können.

Das ist wichtig, wenn zunächst mit Baserow, Grist oder Tabellen gearbeitet wird.

### 22.2 CSV-Export

**Priorität:** Muss

Das System muss zentrale Daten als CSV exportieren können.

Mindestens:

- Kurse
- Anbieter
- Skills
- Links
- Nachweise
- Bewerbungszuordnungen

### 22.3 Markdown-Export

**Priorität:** Muss

Das System muss ausgewählte Informationen als Markdown exportieren können.

Markdown ist besonders wichtig für:

- GitHub-Dokumentation
- Portfolio-Dokumente
- technische Lernnotizen
- Bewerbungsvorbereitung
- spätere PDF-Erzeugung

### 22.4 PDF-Export

**Priorität:** Soll

Das System soll später PDF-Berichte erzeugen können.

Mögliche Berichte:

- Weiterbildungsübersicht
- abgeschlossene Kurse mit Nachweisen
- Skill-Profil
- Bewerbungsbezogene Lernübersicht
- Jahresbericht Weiterbildung

### 22.5 Bewerbungsexport

**Priorität:** Soll

Das System soll eine gefilterte, bewerbungstaugliche Zusammenfassung erzeugen können.

Dabei dürfen nur Informationen exportiert werden, die als bewerbungstauglich oder öffentlich geeignet markiert sind.

### 22.6 Backup-Export

**Priorität:** Muss

Das System muss alle relevanten Daten in einem Backup-Format exportieren können.

---

## 23. Datenschutz, Sicherheit und Vertraulichkeit

### 23.1 Lokale oder selbst kontrollierte Datenhaltung

**Priorität:** Muss

Das System soll so betrieben werden können, dass sensible Daten unter eigener Kontrolle bleiben.

Bewerbungsnotizen, persönliche Kommentare und Qualifikationsbewertungen können vertraulich sein.

### 23.2 Keine Secrets in normalen Feldern

**Priorität:** Muss

Passwörter, Tokens, API-Keys und geheime Zugangsdaten dürfen nicht in normalen Textfeldern gespeichert werden.

### 23.3 Sichtbarkeit und Exportkontrolle

**Priorität:** Muss

Das System muss verhindern, dass private Notizen versehentlich in bewerbungstaugliche oder öffentliche Exporte geraten.

Daher müssen Objekte wie Notizen, Nachweise und Kommentare eine Sichtbarkeit erhalten.

### 23.4 Lösch- und Archivierungskonzept

**Priorität:** Soll

Daten sollen archiviert werden können, ohne sofort gelöscht zu werden.

Löschen soll bewusst erfolgen und möglichst nachvollziehbar sein.

### 23.5 Änderungsprotokoll

**Priorität:** Kann

Später kann eine Änderungshistorie sinnvoll sein, z.B. wann ein Kurs abgeschlossen oder eine Bewertung geändert wurde.

### 23.6 Verschlüsselung sensibler Notizen

**Priorität:** Kann

Für besonders vertrauliche Notizen kann eine Verschlüsselung sinnvoll sein. Für Version 1 ist eine klare Sichtbarkeitstrennung wichtiger als komplexe Verschlüsselung.

---

## 24. Bedienbarkeit und Oberflächenanforderungen

### 24.1 Einfache Haupteinstiege

**Priorität:** Muss

Das System soll klar erkennbare Hauptbereiche bieten:

- Kurse
- Links
- Skills
- Projekte
- Bewerbungen
- Nachweise
- Aufgaben
- Auswertungen

### 24.2 Schnellerfassung

**Priorität:** Soll

Neue Kurse und Links sollen schnell erfasst werden können.

Ein Minimalformular soll reichen:

- Titel
- URL
- Anbieter
- Kategorie
- Status
- kurze Notiz

### 24.3 Detailansicht für Kurse

**Priorität:** Muss

Jeder Kurs braucht eine Detailansicht mit:

- Stammdaten
- Status und Priorität
- Anbieter
- Skills
- Projektbezug
- Bewerbungsbezug
- Kursinhalte
- Links
- Notizen
- Nachweise
- Aufgaben

### 24.4 Listenansicht

**Priorität:** Muss

Kurse und Links müssen in Listen-/Tabellenform angezeigt werden können.

### 24.5 Kanban-Ansicht

**Priorität:** Soll

Kurse oder Aufgaben sollen nach Status als Kanban-Board angezeigt werden können.

### 24.6 Kalenderansicht

**Priorität:** Soll

Termine, Fälligkeiten und Wiedervorlagen sollen kalendarisch sichtbar sein.

### 24.7 Dashboard

**Priorität:** Soll

Eine Startseite soll wichtige Kennzahlen und offene Punkte zeigen.

### 24.8 Mobile Erfassung

**Priorität:** Kann

Später soll eine einfache mobile Erfassung möglich sein, mindestens für neue Links und kurze Notizen.

---

## 25. Integrationen

### 25.1 Import aus Baserow/Grist/CSV

**Priorität:** Soll

Da ein praktischer Start mit Baserow oder Grist sinnvoll sein kann, soll das spätere eigene System CSV-Importe unterstützen.

### 25.2 Linkwarden/Karakeep-Integration

**Priorität:** Kann

Eine spätere Integration mit Linkwarden oder Karakeep soll möglich sein, um archivierte Links zu referenzieren.

Mögliche Funktionen:

- Link in Linkwarden/Karakeep öffnen
- Archivstatus anzeigen
- archivierte PDF-/Screenshot-Referenz speichern
- Tags synchronisieren

### 25.3 Joplin/Trilium/BookStack-Referenzen

**Priorität:** Kann

Das System soll langfristig externe Notiz- oder Wissenssysteme referenzieren können.

Beispiel:

- Kursdatensatz verweist auf ausführliche Joplin-Notiz.
- Skill verweist auf BookStack-Seite.
- Projekt verweist auf Trilium-Wissensbaum.

### 25.4 GitHub-Integration

**Priorität:** Kann

Projekte und praktische Nachweise können mit GitHub-Repositories verknüpft werden.

Eine direkte API-Integration ist nicht zwingend, aber Links zu Repositories, Commits, Releases oder Dokumentation sollen gepflegt werden können.

### 25.5 Kalenderintegration

**Priorität:** Kann

Lernfristen und Wiedervorlagen können später mit einem Kalender exportiert oder synchronisiert werden.

---

## 26. Qualitätsanforderungen

### 26.1 Einfachheit

Das System soll einfach genug sein, um regelmäßig genutzt zu werden.

Ein System, das zu viel Pflegeaufwand erzeugt, verfehlt sein Ziel.

### 26.2 Nachvollziehbarkeit

Entscheidungen über Kurspriorität, Kursbewertung und Bewerbungsrelevanz sollen nachvollziehbar dokumentiert werden können.

### 26.3 Wartbarkeit

Das fachliche Modell soll sauber genug sein, um später technisch wartbar umgesetzt zu werden.

### 26.4 Erweiterbarkeit

Das System soll spätere Erweiterungen erlauben, ohne dass die Grundstruktur sofort neu gebaut werden muss.

### 26.5 Datenportabilität

Daten müssen exportierbar sein. Der Nutzer darf nicht in einem einzelnen Tool gefangen sein.

### 26.6 Offline-/lokale Nutzbarkeit

Eine lokale oder selbst gehostete Nutzung ist wünschenswert. Mindestens müssen Exporte und Backups lokal gesichert werden können.

### 26.7 Performance

Für Version 1 genügt Performance für einige hundert bis wenige tausend Datensätze. Das System muss nicht für große Organisationen optimiert sein.

### 26.8 Robustheit

Das System soll Datenverlust vermeiden. Backup und Wiederherstellung sind wichtiger als viele Komfortfunktionen.

---

## 27. Priorisierung für Version 1

### 27.1 Muss-Funktionen Version 1

Die erste sinnvolle Version muss folgende Funktionen enthalten:

1. Kurse erfassen, bearbeiten, archivieren.
2. Anbieter verwalten.
3. Skills verwalten.
4. Kurse mit Skills verknüpfen.
5. Projekte verwalten.
6. Kurse mit Projekten verknüpfen.
7. Bewerbungen/Stellen verwalten.
8. Kurse und Skills mit Bewerbungen verknüpfen.
9. Links mit Titel, URL, Typ, Status und Kommentar erfassen.
10. Links Kursen, Skills, Projekten oder Bewerbungen zuordnen.
11. Notizen zu Kursen und Links erfassen.
12. Sichtbarkeit von Notizen unterscheiden.
13. Nachweise/Zertifikate speichern oder referenzieren.
14. Kursstatus und Priorität verwalten.
15. Suche und Filter bieten.
16. CSV-Export bereitstellen.
17. Markdown-Export bereitstellen.
18. Backup-Export bereitstellen.
19. Keine Secrets in normalen Feldern speichern.
20. Detailansicht pro Kurs bereitstellen.

### 27.2 Soll-Funktionen Version 1 oder 1.x

Wichtige Erweiterungen:

1. Kursmodule/Kapitel mit Fortschritt.
2. Lernaufgaben mit Fälligkeit.
3. Kanban-Ansicht für Kursstatus.
4. Kalenderansicht für Zieltermine.
5. Dashboard mit Kennzahlen.
6. Skill-Gap-Anzeige.
7. Bewerbungsansicht mit passenden Kursen und offenen Lücken.
8. Nachweisfilter für Bewerbungen.
9. Kursbewertung nach Nutzen, Aufwand und Qualität.
10. Linkprüfung und Archivierungsstatus.
11. PDF-Bericht.
12. CSV-Import.

### 27.3 Kann-Funktionen für spätere Versionen

Spätere Erweiterungen:

1. Integration mit Linkwarden oder Karakeep.
2. Integration mit Joplin, TriliumNext, BookStack oder Docmost.
3. GitHub-Integration.
4. Browser-Erweiterung zur Schnellerfassung.
5. Automatische Linkprüfung.
6. Automatische Empfehlungen.
7. Timeline-/Gantt-Ansicht.
8. wiederkehrende Lernaufgaben.
9. Änderungshistorie.
10. Verschlüsselung einzelner Notizen.
11. KI-gestützte Zusammenfassung von Links oder Kursnotizen.
12. Mehrbenutzer- und Rollenmodell.
13. öffentliche Portfolio-Ansicht.

---

## 28. Beispielhafte Kern-Workflows

### 28.1 Neuen Kurs erfassen

1. Nutzer findet einen Kurs bei O'Reilly oder LinkedIn Learning.
2. Nutzer öffnet Schnellerfassung.
3. Nutzer gibt Titel, URL, Anbieter, Skill und kurze Notiz ein.
4. System speichert Kurs mit Status „geplant“ oder „vorgemerkt“.
5. Nutzer ordnet Kurs optional einem Projekt oder einer Bewerbung zu.

### 28.2 Kurs für Bewerbung bewerten

1. Nutzer legt eine Bewerbung/Stelle an.
2. Nutzer erfasst Anforderungen aus der Stellenanzeige.
3. Nutzer verknüpft Anforderungen mit Skills.
4. System zeigt passende vorhandene Kurse.
5. Nutzer markiert relevante Kurse als „für Bewerbung wichtig“.
6. Nutzer erkennt offene Skill-Gaps.

### 28.3 Kurs bearbeiten und abschließen

1. Nutzer startet Kurs und setzt Status auf „begonnen“.
2. Nutzer erfasst Module/Kapitel.
3. Nutzer schreibt Notizen und speichert weiterführende Links.
4. Nutzer schließt Module ab.
5. Nutzer lädt Zertifikat oder Screenshot hoch.
6. Nutzer setzt Kurs auf „abgeschlossen“.
7. System zeigt Kurs als nachweisbare Qualifikation an.

### 28.4 Link auswerten

1. Nutzer speichert einen technischen Link.
2. Link erhält Status „ungelesen“.
3. Nutzer liest den Link und ergänzt Kommentar.
4. Nutzer setzt Status auf „ausgewertet“.
5. Nutzer ordnet Link einem Skill, Kurs oder Projekt zu.

### 28.5 Bewerbungsfähige Übersicht erzeugen

1. Nutzer öffnet eine Bewerbung.
2. System zeigt relevante Skills, Kurse und Nachweise.
3. Private Notizen werden ausgeblendet.
4. Nutzer exportiert eine Markdown- oder PDF-Zusammenfassung.
5. Die Zusammenfassung kann als Grundlage für Anschreiben, Lebenslauf oder Gesprächsvorbereitung dienen.

---

## 29. Empfohlene Startlösung vor Eigenentwicklung

Bevor eine eigene Software entwickelt wird, soll die fachliche Struktur praktisch erprobt werden.

Empfohlene Startlösung:

- **Baserow** oder **Grist** als strukturierte Hauptverwaltung
- optional **Linkwarden** oder **Karakeep** als Linkarchiv
- optional **Joplin** oder **TriliumNext** für lange Kursnotizen

Vorgehen:

1. Tabellen für Kurse, Anbieter, Skills, Projekte, Bewerbungen, Links, Notizen und Nachweise anlegen.
2. 20 bis 50 echte Kurse und Links erfassen.
3. Zwei bis drei reale Bewerbungen oder Projektideen einpflegen.
4. Nach einigen Wochen prüfen, welche Felder wirklich genutzt werden.
5. Daraus ein Pflichtenheft für eine eigene Anwendung ableiten.

Diese Vorgehensweise reduziert das Risiko, eine eigene Anwendung an der Praxis vorbei zu entwickeln.

---

## 30. Akzeptanzkriterien für eine erste arbeitsfähige Version

Eine erste Version gilt als fachlich arbeitsfähig, wenn folgende Punkte erfüllt sind:

1. Mindestens 20 Kurse können vollständig erfasst werden.
2. Jeder Kurs kann Anbieter, Status, Priorität, Skills und Links besitzen.
3. Kurse können Projekten und Bewerbungen zugeordnet werden.
4. Zu Kursen können Notizen und Nachweise gespeichert werden.
5. Links können mit Kommentaren und Status verwaltet werden.
6. Es gibt eine Suche über Kurse, Links und Notizen.
7. Es gibt Filter nach Status, Skill, Projekt und Bewerbung.
8. Eine Bewerbung kann mit Anforderungen, Skills und Kursen dargestellt werden.
9. Abgeschlossene Kurse mit Nachweis können angezeigt werden.
10. Private Notizen werden von bewerbungstauglichen Exporten getrennt.
11. Ein Markdown-Export ist möglich.
12. Ein CSV-Export ist möglich.
13. Ein Backup-Export ist möglich.
14. Das System speichert keine Passwörter oder Secrets in normalen Feldern.
15. Die Datenstruktur ist nachvollziehbar dokumentiert.

---

## 31. Offene fachliche Entscheidungen

Vor dem Pflichtenheft sollten folgende Punkte entschieden werden:

1. Soll zuerst Baserow oder Grist als Prototyp genutzt werden?
2. Soll die spätere eigene Anwendung Desktop, Web oder hybrid sein?
3. Soll SQLite als lokale Datenbank genügen?
4. Sollen Dateien intern gespeichert oder nur referenziert werden?
5. Wie streng soll die Trennung zwischen privaten und bewerbungstauglichen Notizen sein?
6. Wie detailliert sollen Kursmodule gepflegt werden?
7. Soll Linkarchivierung intern erfolgen oder über Linkwarden/Karakeep?
8. Soll Joplin/Trilium/BookStack integriert oder nur verlinkt werden?
9. Welche Exporte sind für Bewerbungen wirklich notwendig?
10. Soll das Projekt primär praktisches Werkzeug oder Portfolio-Projekt sein?

---

## 32. Zusammenfassung

SASD-Training-Control soll eine strukturierte Weiterbildungsverwaltung werden, die Kurse, Links, Notizen, Skills, Projekte, Bewerbungen und Nachweise zusammenführt.

Die notwendige Kernidee lautet:

> Nicht nur Kurse sammeln, sondern Weiterbildung als verwaltbaren Qualifikationsbestand behandeln.

Das System soll helfen, Lernressourcen sinnvoll zu ordnen, fachliche Entwicklung zu planen, Bewerbungen besser vorzubereiten und SASD-Projekte gezielt durch Weiterbildung zu unterstützen.

Für den ersten Schritt ist keine große Enterprise-Software erforderlich. Entscheidend sind ein sauberes Datenmodell, gute Filter, klare Statuswerte, nachvollziehbare Notizen, sichere Sichtbarkeit und zuverlässiger Export.

